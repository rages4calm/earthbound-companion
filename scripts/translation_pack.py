#!/usr/bin/env python3
"""Create data-only Companion translation patches; never distribute the input packs.

Run --help for commands. v1 preserves asset lengths and native script addresses.
"""
import argparse
import base64
import hashlib
import json
import struct
from pathlib import Path

ALLOWED = json.loads((Path(__file__).resolve().parents[1] / 'Companion/translation-assets.json').read_text())
def sha(data): return hashlib.sha256(data).hexdigest()
def read(path):
    data = path.read_bytes()
    if len(data) < 44 or data[:8] != b'EBPK\x01\0\0\0':
        raise ValueError('Expected a native EBPK v1 pack, not a ROM.')
    count = struct.unpack_from('<I', data, 8)[0]
    start = 44 + 8 * count
    if start > len(data): raise ValueError('Truncated pack index')
    spans = []
    for i in range(count):
        offset, size = struct.unpack_from('<II', data, 44 + 8*i)
        if start + offset + size > len(data): raise ValueError('Truncated asset')
        spans.append((start+offset, size))
    return data, spans
def output(path, data):
    # Never overwrite a donor, a previous translation, or other owner data.
    with path.open('xb') as f: f.write(data)
def create(base, translated, name, language, edition):
    old, spans = read(base); new, other = read(translated)
    if old[:44] != new[:44] or spans != other or len(old) != len(new):
        raise ValueError('v1 requires identical asset layout, offsets and lengths.')
    changes = []; covered = bytearray(old)
    for asset, (start, size) in enumerate(spans):
        a, b = old[start:start+size], new[start:start+size]
        if a == b: continue
        if asset not in ALLOWED.values(): raise ValueError(f'Asset {asset} is outside the supported text/font set.')
        at = 0
        while at < size:
            if a[at] == b[at]: at += 1; continue
            end = at + 1
            while end < size and a[end] != b[end]: end += 1
            changes.append({'Asset':asset, 'Offset':at, 'BeforeSha256':sha(a[at:end]),
                            'Data':base64.b64encode(b[at:end]).decode()})
            covered[start+at:start+end] = b[at:end]
            at = end
    if covered != new: raise ValueError('Header, index, or padding was changed.')
    if not changes: raise ValueError('No translated text/font changes found.')
    changes.sort(key=lambda e: spans[e['Asset']][0]+e['Offset'])
    return {'Format':1, 'Name':name, 'Language':language, 'Edition':edition,
            'BaseSha256':sha(old), 'ResultSha256':sha(new), 'Edits':changes}
def encode(text, glyphs):
    result = bytearray()
    for ch in text:
        value = glyphs.get(ch)
        if value is None:
            if not 32 <= ord(ch) <= 126: raise ValueError(f'No font encoding for {ch!r}. Supply a glyph map and matching font assets.')
            value = ord(ch)+0x30
        if not isinstance(value,int) or not 0x50 <= value <= 0xcf: raise ValueError('Glyph values must be encoded printable bytes 0x50..0xcf (no wrapped slots).')
        result.append(value)
    return bytes(result)
def main():
    p=argparse.ArgumentParser(description=__doc__); sub=p.add_subparsers(dest='command',required=True)
    c=sub.add_parser('create',help='Diff a privately edited native pack into a shareable translation manifest')
    c.add_argument('--base',type=Path,required=True);c.add_argument('--translated',type=Path,required=True)
    c.add_argument('--name',required=True);c.add_argument('--language',required=True)
    c.add_argument('--edition',choices=['earthbound-usa','maternalbound-redux-897d0083'],required=True)
    c.add_argument('--output',type=Path,required=True)
    e=sub.add_parser('edit',help='Apply reviewed UTF-8 text edits and optional font replacements to a private pack')
    e.add_argument('--base',type=Path,required=True);e.add_argument('--edits',type=Path,required=True);e.add_argument('--output',type=Path,required=True)
    f=sub.add_parser('find',help='Find an ASCII literal and print candidate asset-relative offsets')
    f.add_argument('--base',type=Path,required=True);f.add_argument('--text',required=True);f.add_argument('--output',type=Path)
    x=sub.add_parser('extract',help='Extract one supported native text/font asset for private editing')
    x.add_argument('--base',type=Path,required=True);x.add_argument('--asset',choices=sorted(ALLOWED),required=True);x.add_argument('--output',type=Path,required=True)
    a=p.parse_args()
    if a.command=='extract':
        raw,spans=read(a.base);start,size=spans[ALLOWED[a.asset]];output(a.output,raw[start:start+size])
    elif a.command=='find':
        raw,spans=read(a.base);needle=encode(a.text,{})
        if not needle: raise ValueError('Enter some source text.')
        matches=[]
        for asset,index in ALLOWED.items():
            if asset.startswith('US/fonts/'): continue
            start,size=spans[index];data=raw[start:start+size];at=0
            while (at:=data.find(needle,at))>=0:
                matches.append({'Asset':asset,'Offset':at,'Source':a.text,'Translation':a.text});at+=1
        result=json.dumps({'Text':matches,'Glyphs':{},'Fonts':{}},ensure_ascii=False,indent=2)+'\n'
        if a.output: output(a.output,result.encode('utf-8'));print(f'{len(matches)} candidate matches written; unchanged translations are safe defaults.')
        else: print(result,end='')
    elif a.command=='create':
        manifest=create(a.base,a.translated,a.name,a.language,a.edition)
        raw=(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n').encode('utf-8')
        if len(raw)>16*1024*1024: raise ValueError('Translation exceeds the supported 16 MB limit.')
        output(a.output,raw);print(f'Created {a.output.name}: {len(manifest["Edits"])} edits; no base pack included.')
    else:
        raw,spans=read(a.base); data=bytearray(raw); spec=json.loads(a.edits.read_text(encoding='utf-8'));glyphs=spec.get('Glyphs',{})
        capacity=min(spans[ALLOWED[f'US/fonts/{font}.bin']][1] for font in ('main','battle','mrsaturn','tiny','large'))
        if any(not isinstance(value,int) or not 0x50<=value<0x50+capacity for value in glyphs.values()):
            raise ValueError('Glyph map references a slot outside this edition\'s fonts.')
        used=[]
        for edit in spec.get('Text',[]):
            asset=edit['Asset'];off=edit['Offset'];source=encode(edit['Source'],glyphs);target=encode(edit['Translation'],glyphs)
            if asset not in ALLOWED or asset.startswith('US/fonts/'): raise ValueError('Choose a supported text asset.')
            start,size=spans[ALLOWED[asset]]
            if not source or off<0 or off+len(source)>size or raw[start+off:start+off+len(source)]!=source: raise ValueError('Source text does not match the specified asset offset.')
            if len(target)>len(source): raise ValueError('v1 translation exceeds this literal span. Shorten it; do not move script addresses.')
            lo,hi=start+off,start+off+len(source)
            if any(lo<y and hi>x for x,y in used): raise ValueError('Text edits overlap.')
            used.append((lo,hi));data[lo:hi]=target+encode(' ',{})*(len(source)-len(target))
        for asset,filename in spec.get('Fonts',{}).items():
            if asset not in ALLOWED or not asset.startswith('US/fonts/'): raise ValueError('Unsupported font asset.')
            start,size=spans[ALLOWED[asset]];font=(a.edits.parent/filename).read_bytes()
            if len(font)!=size: raise ValueError('Font dimensions/length must match the base asset.')
            data[start:start+size]=font
        output(a.output,data);print('Private translated pack written. Use create to produce the distributable delta.')
if __name__=='__main__':
    try: main()
    except (ValueError,KeyError,OSError) as error: raise SystemExit(str(error))
