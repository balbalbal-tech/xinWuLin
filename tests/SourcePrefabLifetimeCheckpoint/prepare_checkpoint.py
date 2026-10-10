#!/usr/bin/env python3
"""Stage exact renderer inputs outside the checkout. Never execute an SDK."""
from pathlib import Path
import argparse,datetime,hashlib,json,xml.sax.saxutils
PACKAGE=Path(__file__).resolve().parent
RELATIVE=Path('tests/SourcePrefabLifetimeCheckpoint')

def sha(raw):return hashlib.sha256(raw).hexdigest()
def blob(raw):return hashlib.sha1(f'blob {len(raw)}\0'.encode()+raw).hexdigest()
def write(path,value):path.write_bytes((json.dumps(value,indent=2)+'\n').encode())
def relative(value):
    p=Path(value)
    if p.is_absolute() or '..' in p.parts or not p.parts:raise RuntimeError('unsafe_relative_path:'+value)
    return p
def verified(repository,item):
    p=repository/relative(item['path'])
    if not p.is_file() or p.is_symlink() or not p.resolve().is_relative_to(repository):raise RuntimeError('missing_or_indirect_input:'+item['path'])
    raw=p.read_bytes();canonical=raw;mode='exact'
    def matches(b):return len(b)==item['bytes'] and sha(b)==item['sha256'] and blob(b)==item['gitBlobSha1']
    if not matches(raw):
        canonical=raw.replace(b'\r\n',b'\n');mode='crlf-to-lf'
        if item.get('text') is not True or not matches(canonical):raise RuntimeError('input_hash_mismatch:'+item['path'])
    return canonical,{'path':item['path'],'mode':mode,'checkoutSha256':sha(raw),'canonicalSha256':sha(canonical),'checkoutBytesEqualCanonical':raw==canonical}
def main():
    parser=argparse.ArgumentParser()
    for name in ['repository-root','work-directory','dotnet','godot']:parser.add_argument('--'+name,type=Path,required=True)
    a=parser.parse_args();repository=a.repository_root.resolve();work=a.work_directory.resolve();dotnet=a.dotnet.resolve();godot=a.godot.resolve()
    if not repository.is_dir():raise RuntimeError('repository_directory_required')
    if PACKAGE!=repository/RELATIVE:raise RuntimeError('execute_prepare_from_selected_repository')
    if work.exists() or work.is_relative_to(repository):raise RuntimeError('fresh_work_directory_outside_repository_required')
    manifest=PACKAGE/'INPUT_BINDINGS.json';binding=json.loads(manifest.read_bytes())
    items=binding['packageFiles']+binding['repositoryDependencies']+binding['originalAssets']
    if len({x['path'] for x in items})!=len(items):raise RuntimeError('duplicate_input_path')
    staged={};normalization=[]
    for item in items:
        b,record=verified(repository,item);normalization.append(record)
        if 'stagePath' in item:
            dst=relative(item['stagePath']);kind=item.get('stageRoot','tree')
            if kind=='tree' and dst.parts[0]=='client':target=Path('tree')/dst
            elif kind=='work' and str(dst) in ['run_checkpoint.py','process_ownership.py','test_process_ownership.py']:target=dst
            else:raise RuntimeError('invalid_stage_destination:'+str(dst))
            if target in staged:raise RuntimeError('duplicate_stage_destination:'+str(target))
            staged[target]=b
    tools=binding['toolchain']
    if sha(dotnet.read_bytes())!=tools['dotnetExecutableSha256'] or sha(godot.read_bytes())!=tools['godotExecutableSha256']:raise RuntimeError('official_executable_mismatch')
    tool_files=[]
    for item in tools['tools']:
        if item['root'] not in ['dotnet','godot']:raise RuntimeError('unknown_tool_root')
        p=(dotnet.parent if item['root']=='dotnet' else godot.parent)/relative(item['path']);b=p.read_bytes()
        if len(b)!=item['bytes'] or sha(b)!=item['sha256']:raise RuntimeError('official_tool_mismatch:'+item['path'])
        tool_files.append({'path':str(p),'bytes':len(b),'sha256':sha(b)})
    ancestors=[]
    for directory in [work/'tree/client',*(work/'tree/client').parents]:
        for name in ['Directory.Build.props','Directory.Build.targets','Directory.Packages.props','global.json']:
            p=directory/name
            if p.exists():raise RuntimeError('unexpected_build_ancestor:'+str(p))
            ancestors.append(str(p))
    work.mkdir(parents=True)
    for path,b in staged.items():
        p=work/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(b)
    packages=godot.parent/'GodotSharp/Tools/nupkgs'
    config='<?xml version="1.0" encoding="utf-8"?>\n<configuration><packageSources><clear /><add key="official-godot-local" value='+xml.sax.saxutils.quoteattr(str(packages))+' /></packageSources></configuration>\n'
    (work/'tree/client/NuGet.Config').write_bytes(config.encode())
    write(work/'BUILD_ANCESTOR_CHECK.json',{'allAbsent':True,'paths':ancestors,'defaultAnalyzersPreserved':True})
    write(work/'PREPARATION_PROVENANCE.json',{'status':'NEW-public-renderer-preparation-only','inputManifestCheckoutSha256':sha(manifest.read_bytes()),'normalization':normalization,'checkoutModified':False,'pdbBindsTo':'canonical-stage-bytes-not-checkout-bytes','sourceIconsDependency':binding['sourceIconsDependency'],'sdkExecuted':False,'runtimePassInherited':False})
    files=sorted(p for p in (work/'tree').rglob('*') if p.is_file())+[work/'run_checkpoint.py',work/'process_ownership.py',work/'test_process_ownership.py',work/'BUILD_ANCESTOR_CHECK.json',work/'PREPARATION_PROVENANCE.json']
    output={'scope':'New isolated renderer public layout; current repository SourceIcons is a verified dependency','createdUtc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'files':[{'path':str(p.relative_to(work)),'bytes':p.stat().st_size,'sha256':sha(p.read_bytes())} for p in files],'tools':tool_files,'dotnetExecutableSha256':tools['dotnetExecutableSha256'],'godotExecutableSha256':tools['godotExecutableSha256'],'sdkExecuted':False,'runtimePassInherited':False}
    write(work/'SOURCE_BINDINGS.json',output)
    print(json.dumps({'prepared':True,'sourceBindingsSha256':sha((work/'SOURCE_BINDINGS.json').read_bytes()),'runnerSha256':sha((work/'run_checkpoint.py').read_bytes()),'sdkExecuted':False}))
if __name__=='__main__':main()
