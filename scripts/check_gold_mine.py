"""Run bounded compiled Redux mine progression checks; does not play the walking route."""
import argparse,importlib.util,json,os,subprocess
from pathlib import Path

def main():
    p=argparse.ArgumentParser(description=__doc__)
    for name in ('native-source','build','assets','output'):p.add_argument('--'+name,type=Path,required=True)
    a=p.parse_args()
    if a.output.exists():raise ValueError('Choose a fresh fixture directory')
    a.output.mkdir(parents=True)
    spec=importlib.util.spec_from_file_location('fixture',Path(__file__).with_name('check_native_render_lifecycle.py'))
    f=importlib.util.module_from_spec(spec);spec.loader.exec_module(f)
    f.N=a.native_source.resolve();f.B=a.build.resolve();f.W=a.output.resolve()
    exe=f.build('driver',Path(__file__).with_name('gold_mine_driver.c').read_text());session=f.W/'session';session.mkdir()
    r=subprocess.run([str(exe),str(a.assets.resolve()),str(session)],capture_output=True,timeout=60,
        env=dict(os.environ,SDL_VIDEODRIVER='dummy',SDL_AUDIODRIVER='dummy'))
    # Full logs stay private; the receipt contains only the fixture's checks.
    (f.W/'native.log').write_bytes(r.stdout+r.stderr)
    lines=[x for x in (r.stdout+r.stderr).decode(errors='replace').splitlines() if x.startswith(('MINER','MANAGER','PASS','FAIL','Blocked'))]
    passed=r.returncode==0 and any(x.startswith('PASS six real') for x in lines)
    result={'passed':passed,'exitCode':r.returncode,'checks':lines,'fullWalkingRouteTested':False,'androidDeviceTested':False,'ownerSavesAccessed':False}
    (f.W/'result.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));raise SystemExit(0 if passed else 1)
if __name__=='__main__':main()
