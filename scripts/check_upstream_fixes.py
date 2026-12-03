"""Run focused upstream backport fixtures against the compiled Companion runtime."""
import argparse,importlib.util,json,os,subprocess,shutil
from pathlib import Path
def main():
 p=argparse.ArgumentParser(description=__doc__)
 for key in ('native-source','build','original-assets','redux-assets','output'):p.add_argument('--'+key,type=Path,required=True)
 p.add_argument('--previous-exe',type=Path,required=True)
 a=p.parse_args();a.output.mkdir(parents=True,exist_ok=False)
 spec=importlib.util.spec_from_file_location('fixture',Path(__file__).with_name('check_native_render_lifecycle.py'))
 f=importlib.util.module_from_spec(spec);spec.loader.exec_module(f)
 f.N=a.native_source.resolve();f.B=a.build.resolve();f.W=a.output.resolve()
 exe=f.build('driver',Path(__file__).with_name('upstream_fixes_driver.c').read_text(encoding='utf-8'))
 oldbin=f.W/'previous';oldbin.mkdir();shutil.copy2(a.previous_exe,oldbin/'earthbound.exe');shutil.copy2(f.B/'SDL2.dll',oldbin/'SDL2.dll')
 results=[]
 for name,pack in [('original',a.original_assets),('redux',a.redux_assets)]:
  session=f.W/name;session.mkdir()
  r=subprocess.run([str(exe),str(pack.resolve()),str(session)],env=dict(os.environ,SDL_VIDEODRIVER='dummy',SDL_AUDIODRIVER='dummy'),capture_output=True,timeout=90)
  log=(r.stdout+r.stderr).decode(errors='replace');(session/'native.log').write_text(log,encoding='utf-8')
  checks=[x for x in log.splitlines() if x.startswith(('PASS','FAIL'))]
  results.append(dict(edition=name,passed=r.returncode==0,checks=checks));print(name,r.returncode,checks)
  old=f.W/(name+'-previous-release');old.mkdir()
  previous=subprocess.run([str(oldbin/'earthbound.exe'),'--assets',str(pack.resolve()),'--session-dir',str(old),'--headless','--allow-redux-development','--capture-state','10','--frames','15'],env=dict(os.environ,SDL_VIDEODRIVER='dummy',SDL_AUDIODRIVER='dummy'),capture_output=True,timeout=90)
  (old/'previous.log').write_bytes(previous.stdout+previous.stderr)
  assert previous.returncode==0,previous.stderr.decode(errors='replace')
  restored=subprocess.run([str(exe),str(pack.resolve()),str(old),'compatibility'],env=dict(os.environ,SDL_VIDEODRIVER='dummy',SDL_AUDIODRIVER='dummy'),capture_output=True,timeout=90)
  (old/'restore.log').write_bytes(restored.stdout+restored.stderr)
  results.append(dict(edition=name,check='previous-release-quicksave',passed=restored.returncode==0));print(name,'previous-release-quicksave',restored.returncode)
 out=dict(passed=all(x['passed'] for x in results),results=results,ownerDataTouched=False,limits=['Synthetic open collision grid; not a full courier quest or campaign playthrough.'])
 (f.W/'result.json').write_text(json.dumps(out,indent=2)+'\n');return 0 if out['passed'] else 1
if __name__=='__main__':raise SystemExit(main())
