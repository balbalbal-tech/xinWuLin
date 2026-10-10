#!/usr/bin/env python3
"""Prepare canonical, verified repository inputs in a separate directory; no SDK."""
from pathlib import Path
import argparse
import datetime
import hashlib
import json
import xml.sax.saxutils

PACKAGE = Path(__file__).resolve().parent
PACKAGE_RELATIVE = Path('tests/SourceIconsCheckpoint')


def digest(raw):
    return hashlib.sha256(raw).hexdigest()


def sha(path):
    return digest(path.read_bytes())


def git_blob(raw):
    return hashlib.sha1(f'blob {len(raw)}\0'.encode() + raw).hexdigest()


def write(path, value):
    path.write_bytes((json.dumps(value, indent=2) + '\n').encode('utf-8'))


def repository_path(repository, relative):
    path = repository / relative
    if Path(relative).is_absolute() or '..' in Path(relative).parts:
        raise RuntimeError('unsafe_relative_path:' + relative)
    if not path.is_file() or path.is_symlink() or not path.resolve().is_relative_to(repository):
        raise RuntimeError('missing_or_indirect_input:' + relative)
    return path


def verified_bytes(repository, item):
    raw = repository_path(repository, item['path']).read_bytes()

    def matches(value):
        return (len(value) == item['bytes'] and digest(value) == item['sha256']
                and git_blob(value) == item['gitBlobSha1'])

    canonical, mode = raw, 'exact'
    if not matches(canonical):
        # Only declared text may undergo exactly this one transformation.
        # Lone CR, BOM, whitespace/content changes and binary changes still fail.
        canonical, mode = raw.replace(b'\r\n', b'\n'), 'crlf-to-lf'
        if item.get('text') is not True or not matches(canonical):
            raise RuntimeError('input_hash_mismatch:' + item['path'])
    return canonical, {'path': item['path'], 'mode': mode,
                       'checkoutSha256': digest(raw), 'canonicalSha256': digest(canonical),
                       'checkoutBytesEqualCanonical': raw == canonical}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--repository-root', required=True, type=Path)
    parser.add_argument('--work-directory', required=True, type=Path)
    parser.add_argument('--dotnet', required=True, type=Path)
    parser.add_argument('--godot', required=True, type=Path)
    args = parser.parse_args()
    repository, work = args.repository_root.resolve(), args.work_directory.resolve()
    dotnet, godot = args.dotnet.resolve(), args.godot.resolve()
    if PACKAGE != repository / PACKAGE_RELATIVE:
        raise RuntimeError('execute_prepare_from_the_selected_repository')
    if work.exists() or work.is_relative_to(repository):
        raise RuntimeError('fresh_nonexistent_work_directory_outside_repository_required')
    manifest_path = PACKAGE / 'PACKAGE_FILE_BINDINGS.json'
    package_bindings = json.loads(manifest_path.read_bytes())
    canonical, normalization = {}, []
    for item in package_bindings['files']:
        value, record = verified_bytes(repository, item)
        canonical[item['path']] = value
        normalization.append(record)

    def metadata(name):
        return json.loads(canonical[str(PACKAGE_RELATIVE / name)])

    production = metadata('PRODUCTION_SOURCE_BINDING.json')
    assets = metadata('ORIGINAL_ASSET_BINDINGS.json')
    toolchain = metadata('TOOLCHAIN_BINDINGS.json')
    # Validate the real production file independently of the fixture templates.
    value, record = verified_bytes(repository, production)
    canonical[production['path']] = value
    for item in assets['files']:
        value, record = verified_bytes(repository, item)
        canonical[item['path']] = value
        normalization.append(record)
    if sha(dotnet) != toolchain['dotnetExecutableSha256']:
        raise RuntimeError('official_dotnet_binary_mismatch')
    if sha(godot) != toolchain['godotExecutableSha256']:
        raise RuntimeError('official_godot_mono_binary_mismatch')
    tool_files = []
    for item in toolchain['tools']:
        path = (dotnet.parent if item['root'] == 'dotnet' else godot.parent) / item['path']
        if not path.is_file() or path.stat().st_size != item['bytes'] or sha(path) != item['sha256']:
            raise RuntimeError('official_tool_input_mismatch:' + item['path'])
        tool_files.append({'path': str(path), 'bytes': item['bytes'], 'sha256': item['sha256']})
    # Reject inherited build inputs before creating the staging tree.
    ancestors = []
    for directory in [work / 'tree/client', *(work / 'tree/client').parents]:
        for name in ['Directory.Build.props', 'Directory.Build.targets', 'Directory.Packages.props', 'global.json']:
            path = directory / name
            if path.exists():
                raise RuntimeError('unexpected_build_ancestor:' + str(path))
            ancestors.append(str(path))
    work.mkdir(parents=True)
    prefix = str(PACKAGE_RELATIVE / 'templates') + '/'
    for relative, raw in canonical.items():
        if relative.startswith(prefix):
            suffix = relative[len(prefix):]
            destination = work / ('tree/' + suffix if suffix.startswith('client/') else suffix)
        elif relative == production['path'] or relative in {x['path'] for x in assets['files']}:
            destination = work / 'tree' / relative
        else:
            continue
        destination.parent.mkdir(parents=True, exist_ok=True)
        destination.write_bytes(raw)
    packages = godot.parent / 'GodotSharp/Tools/nupkgs'
    config = '<?xml version="1.0" encoding="utf-8"?>\n<configuration><packageSources><clear /><add key="official-godot-local" value=' + xml.sax.saxutils.quoteattr(str(packages)) + ' /></packageSources></configuration>\n'
    (work / 'tree/client/NuGet.Config').write_bytes(config.encode('utf-8'))
    write(work / 'BUILD_ANCESTOR_CHECK.json', {'allAbsent': True, 'paths': ancestors, 'defaultAnalyzersPreserved': True})
    write(work / 'PREPARATION_PROVENANCE.json', {
        'status': 'new-repository-layout-preparation-only',
        'productionSource': production, 'originalAssets': assets,
        'packageManifestCheckoutSha256': sha(manifest_path),
        'normalization': normalization,
        'checkoutModified': False, 'canonicalStageBytesHashVerified': True,
        'pdbBindsTo': 'canonical-staging-source-bytes-not-checkout-bytes',
        'sdkRun': False, 'runtimePassInherited': False})
    files = [p for p in (work / 'tree').rglob('*') if p.is_file()]
    files += [work / 'run_source_icons_checks.py', work / 'BUILD_ANCESTOR_CHECK.json', work / 'PREPARATION_PROVENANCE.json']
    binding = {'status': 'NEW-repository-layout-frozen', 'createdUtc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
               'scope': 'Real repository SourceIcons + nine original assets + independent fixture, not full client',
               'files': [{'path': str(p.relative_to(work)), 'bytes': p.stat().st_size, 'sha256': sha(p)} for p in sorted(files)],
               'tools': tool_files, 'dotnetPath': str(dotnet), 'godotPath': str(godot),
               'dotnetExecutableSha256': toolchain['dotnetExecutableSha256'], 'godotExecutableSha256': toolchain['godotExecutableSha256'],
               'oldPassInherited': False, 'runtimeTestsRun': False}
    write(work / 'SOURCE_BINDINGS.json', binding)
    print(json.dumps({'prepared': True, 'workDirectory': str(work), 'sourceBindingsSha256': sha(work / 'SOURCE_BINDINGS.json'),
                      'runnerSha256': sha(work / 'run_source_icons_checks.py'), 'sdkRun': False, 'runtimePassInherited': False}))


if __name__ == '__main__':
    main()
