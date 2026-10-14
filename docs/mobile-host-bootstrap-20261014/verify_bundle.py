#!/usr/bin/env python3
"""Read-only package/source/actual checks. Never invokes SDK or native binaries."""
import argparse,hashlib,importlib.util,json,pathlib,sys,xml.etree.ElementTree as ET
sys.dont_write_bytecode=True
D=pathlib.Path(__file__).resolve().parent

def require(value,message):
    if not value:raise RuntimeError(message)
def checked(root,row):
    name=pathlib.PurePosixPath(row['path'])
    require(not name.is_absolute() and '..' not in name.parts,'Unsafe manifest path')
    p=root.joinpath(*name.parts)
    require(p.is_file() and not p.is_symlink(),'Missing/nonregular file: '+str(name))
    raw=p.read_bytes()
    require(len(raw)==row['bytes'] and hashlib.sha256(raw).hexdigest()==row['sha256'],'Identity differs: '+str(name))
    return p

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--repo-root',type=pathlib.Path,default=D.parents[1])
    parser.add_argument('--overlay-only',action='store_true')
    args=parser.parse_args();root=args.repo_root.resolve()
    manifest=json.loads((D/'PUBLISH_MANIFEST.json').read_text())
    for row in manifest['files']:checked(root,row)
    require(not any(x['path']=='shared/Jianxia2.Shared.csproj' for x in manifest['files']),'Shared repeated in Host batch')
    source=json.loads((D/'INTEGRATION_MANIFEST.json').read_text())
    for row in source['files']:
        if row['delivery']=='host_overlay' or not args.overlay_only:checked(root,row)
    if not args.overlay_only:
        for row in json.loads((D/'DEPENDENCIES.json').read_text())['requiredExistingFiles']:checked(root,row)
        for name in ('client/Jianxia2.Client.csproj','server-business/Online/Jianxia2.BusinessHost.csproj','tests/MobileBootstrapHost/MobileBootstrapHost.csproj'):
            project=root/name
            for reference in ET.parse(project).getroot().iter('ProjectReference'):
                target=(project.parent/reference.attrib['Include']).resolve()
                require(target.is_relative_to(root) and target.is_file(),'Missing relative project reference')
    tests=root/'tests/MobileBootstrapHost'
    spec=importlib.util.spec_from_file_location('sealed_host_result_guard',tests/'verify_results.py')
    guard=importlib.util.module_from_spec(spec);spec.loader.exec_module(guard)
    guard.projection((tests/'projection/test-projection.json').read_bytes())
    negatives=guard.self_test()
    for configuration in ('debug','release'):
        guard.actual(json.loads((D/f'actual/host-{configuration}/RESULT.json').read_text()),'host')
        guard.actual(json.loads((D/f'actual/client-only-{configuration}.log').read_text()),'client')
        build=(D/f'actual/build-{configuration}.log').read_text()
        require('0 Warning(s)' in build and '0 Error(s)' in build,'Historical build was not clean')
    wrapper=tests/'reproduce.py'
    require(wrapper.resolve().parents[2]==root,'Wrapper-relative repository root differs')
    print(json.dumps({'status':'PASS_PACKAGE_AND_REVIEWED_ACTUAL_IDENTITIES','overlayOnly':args.overlay_only,
        'publishedListedFiles':len(manifest['files']),'reviewedSourceFiles':20,'hostPayloadSourceFiles':19,
        'actualTestsPerConfiguration':{'realHost':37,'syntheticClient':21},'guardNegativeCases':negatives['negativeCases'],
        'sdkInvoked':False,'productionCodeChangedByPackaging':False},indent=2))
if __name__=='__main__':main()
