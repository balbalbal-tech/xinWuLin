#!/usr/bin/env python3
"""Exercise the old verifier with exact accepted variants and rejected mutations, in runtime copies only."""
from pathlib import Path
import argparse,hashlib,json,shutil,subprocess,sys
p=argparse.ArgumentParser();p.add_argument('--dependencies',required=True);p.add_argument('--elf',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];deps=Path(a.dependencies);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=True);fixture=out/'fixture';checks=[]
for row in json.loads((repo/'docs/gs-foundation/lua-context-array/evidence/dependency-baseline.json').read_text())['files']:
 src=deps/row['path'];dest=fixture/row['path'];dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dest)
manifest_rel='docs/gs-foundation/lua-context-array/evidence/context-selection-compatibility.json';src=deps/manifest_rel;dest=fixture/manifest_rel;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dest)
source=fixture/'server/GS/LuaContextSelection/Recovered_ContextSelection.cs';baseline=source.read_bytes();manifest=fixture/manifest_rel;manifest_baseline=manifest.read_bytes();contract=json.loads(manifest_baseline)
verifier=deps/'tests/GsFoundation.LuaFreshTable/verify-original.py'
def run(label,accept):
 result=subprocess.run([sys.executable,'-B',str(verifier),'--elf',a.elf,'--foundation-repo',str(fixture),'--vectors',a.vectors,'--output',str(out/(label+'.json'))],text=True,capture_output=True)
 if (result.returncode==0)!=accept:raise AssertionError(label+' returned unexpected status: '+result.stdout+result.stderr)
 if not accept and 'AssertionError: unchanged or exact reviewed reversible revision server/GS/LuaContextSelection/Recovered_ContextSelection.cs' not in result.stderr:raise AssertionError('Wrong rejection reason: '+label+result.stderr)
 checks.append({'case':label,'accepted':accept,'processExitCode':result.returncode})
run('exact_after',True)
source.write_bytes(baseline.replace(bytes.fromhex(contract['afterFragmentHex']),bytes.fromhex(contract['beforeFragmentHex']),1));run('exact_original_before',True)
source.write_bytes(baseline.replace(b'if (requestedIndex < 0)',b'if (requestedIndex <= 0)',1));run('modified_old_function',False)
source.write_bytes(baseline.replace(b'SourceContextCountStoreAtF86bd6',b'SourceContextCountStoreAtF86bd7',1));run('modified_appended_enum',False)
source.write_bytes(baseline);manifest.write_bytes(manifest_baseline+b' ');run('modified_compatibility_manifest',False)
manifest.write_bytes(manifest_baseline);source.write_bytes(baseline+b'\n// unknown variant\n');run('unknown_source_variant',False)
source.write_bytes(baseline);manifest.unlink();run('missing_manifest_for_after',False)
# The original before version still requires only the unchanged prior hash, without a manifest.
source.write_bytes(baseline.replace(bytes.fromhex(contract['afterFragmentHex']),bytes.fromhex(contract['beforeFragmentHex']),1));run('original_without_compatibility_manifest',True)
(out/'compatibility-results.json').write_text(json.dumps({'status':'EXACT_COMPATIBILITY_PASS','checks':len(checks),'cases':checks,'oldFrozenBaselineRewritten':False},indent=2)+'\n');print('EXACT_COMPATIBILITY_PASS '+str(len(checks))+' cases')
