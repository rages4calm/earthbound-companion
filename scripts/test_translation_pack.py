"""ROM-free tests for the community translation author tool."""
import base64,json,struct,tempfile,unittest
from pathlib import Path
from unittest.mock import patch
import translation_pack as t

class TranslationToolTests(unittest.TestCase):
 def setUp(self):
  self.temp=tempfile.TemporaryDirectory();self.root=Path(self.temp.name)
  header=b'EBPK'+struct.pack('<II',1,199)+bytes(32);body=bytearray();index=bytearray()
  for asset in range(199):
   data=t.encode('Hello',{})+b'\x02' if asset==146 else bytes(8)
   index+=struct.pack('<II',len(body),len(data));body+=data
  self.base=self.root/'base.pak';self.base.write_bytes(header+index+body)
 def tearDown(self):self.temp.cleanup()
 def test_author_round_trip(self):
  spec=self.root/'edits.json';spec.write_text(json.dumps({'Text':[{'Asset':'dialogue/dialogue.bin','Offset':0,'Source':'Hello','Translation':'Hola'}]}))
  target=self.root/'translated.pak'
  with patch('sys.argv',['tool','edit','--base',str(self.base),'--edits',str(spec),'--output',str(target)]):t.main()
  m=t.create(self.base,target,'Example','es','earthbound-usa');old,spans=t.read(self.base);rebuilt=bytearray(old)
  for e in m['Edits']:
   data=base64.b64decode(e['Data']);at=spans[e['Asset']][0]+e['Offset'];self.assertEqual(t.sha(old[at:at+len(data)]),e['BeforeSha256']);rebuilt[at:at+len(data)]=data
  self.assertEqual(rebuilt,target.read_bytes());self.assertEqual(m['ResultSha256'],t.sha(rebuilt))
  start,_=spans[146];self.assertEqual(rebuilt[start:start+6],t.encode('Hola ',{})+b'\x02')
  with self.assertRaises(FileExistsError):t.output(target,b'overwrite')
 def test_unsupported_asset_rejected(self):
  raw,spans=t.read(self.base);new=bytearray(raw);new[spans[112][0]]=1;target=self.root/'bad.pak';target.write_bytes(new)
  with self.assertRaisesRegex(ValueError,'outside'):t.create(self.base,target,'Bad','es','earthbound-usa')
 def test_layout_change_rejected(self):
  target=self.root/'bad.pak';target.write_bytes(self.base.read_bytes()+b'\0')
  with self.assertRaisesRegex(ValueError,'layout'):t.create(self.base,target,'Bad','es','earthbound-usa')
 def test_accents_require_mapping(self):
  with self.assertRaisesRegex(ValueError,'No font'):t.encode('niño',{})
  self.assertEqual(t.encode('ñ',{'ñ':175}),b'\xaf')
  with self.assertRaisesRegex(ValueError,'printable'):t.encode('ñ',{'ñ':2})
 def test_source_and_length_guard(self):
  spec=self.root/'edits.json';target=self.root/'bad.pak'
  for source,text in [('wrong','Hola'),('Hello','demasiado largo')]:
   spec.write_text(json.dumps({'Text':[{'Asset':'dialogue/dialogue.bin','Offset':0,'Source':source,'Translation':text}]}))
   with patch('sys.argv',['tool','edit','--base',str(self.base),'--edits',str(spec),'--output',str(target)]):
    with self.assertRaises(ValueError):t.main()
   self.assertFalse(target.exists())
if __name__=='__main__':unittest.main()
