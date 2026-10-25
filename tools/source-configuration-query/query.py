#!/usr/bin/env python3
"""Thin offline source queries. No runtime, selection, cast, inventory or world access."""
from __future__ import annotations
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import stat
import subprocess
import sys
import types

BASE_COMMIT = '9cd7315f69eab6f9410865b55d7ee84274502ef3'
GS = '5988037fa7f800370581c30c23d3b12a37655a9c'
UNITY = '10997606fbcb870f23762487239e6a5fa9f7db72'
RUNTIME = 'not-evaluated-not-implied'
PINS = {
    'tools/skill-configuration-query/query.py': 'b49062a376634433c85b17992fd449f0fe3313dd854be6c2268b693bf08011de',
    'tools/source-map-relations/query_configuration.py': '5ea479bf80e4573033e53c961b43ee8b575af5c916b6ea8ebc59dd7a82442724',
    'tools/source-map-relations/chunked_evidence.py': 'aaff9678ea6827a16326ad8acd3c3ffc7685982beb0c6bae72dae279c51de318',
    'tools/source-material-contract/query_configuration.py': '638f5244f43e5d2372fe168ef9938648912ac46cf9109f1953fdb0e6981dfae6',
    'tools/source-material-contract/source_facts.py': '9dce43bc3e4c96905c2edb9ff6d1001022d175fa575d2dcb76d82789b2ae7677',
}
VIEWS = {
    'skill': ['records', 'table-default-diagnostic'],
    'map': ['gs-map', 'client-map', 'scene', 'teleport'],
    'material': ['source-facts'],
    'item': ['raw', 'restrictions', 'native-keys', 'native-initial-writes', 'usable-initial-writes', 'genre2-script-initial-writes'],
    'task': ['raw', 'references', 'finish-plan', 'finish-item-links', 'prize-targets', 'scalar-prizes', 'progress-declarations'],
    'npc': ['raw', 'behavior', 'skill-references', 'signed-slots', 'native-seeds', 'combat-seeds', 'motion-seeds', 'lifecycle-seeds', 'script-initial-hash'],
    'npc-placement': ['raw', 'script'],
}
NAMESPACES = {'skill':'source-skill', 'item':'source-item-raw-tuple',
              'task':'source-task-main', 'npc':'source-npc-template',
              'npc-placement':'source-npc-placement-origin',
              'material':'source-unity-material'}


class QueryError(ValueError):
    def __init__(self, status, reason):
        self.status = status
        super().__init__(reason)


def require(condition, reason):
    if not condition:
        raise QueryError('InvalidQuery', reason)


def decimal(value, minimum=0):
    require(isinstance(value, str) and re.fullmatch(r'0|[1-9][0-9]{0,9}', value),
            'expected-canonical-decimal-int32')
    result = int(value)
    require(minimum <= result <= 2147483647, 'integer-outside-source-key-domain')
    return result


def code_bytes(root, relative):
    path = root / relative
    current = root
    for part in Path(relative).parts:
        current /= part
        if current.is_symlink():
            raise QueryError('ConfigurationIntegrityRejected', 'reader-symlink:' + relative)
    try:
        if not stat.S_ISREG(path.lstat().st_mode):
            raise QueryError('ConfigurationIntegrityRejected', 'reader-not-regular:' + relative)
        fd = os.open(path, os.O_RDONLY | getattr(os, 'O_NOFOLLOW', 0) | getattr(os, 'O_NONBLOCK', 0))
        with os.fdopen(fd, 'rb') as stream:
            if not stat.S_ISREG(os.fstat(stream.fileno()).st_mode):
                raise QueryError('ConfigurationIntegrityRejected', 'reader-not-regular:' + relative)
            data = stream.read(128 * 1024 + 1)
    except FileNotFoundError as error:
        raise QueryError('ReaderUnavailable', 'required-reader-missing:' + relative) from error
    if hashlib.sha256(data).hexdigest() != PINS[relative]:
        raise QueryError('ConfigurationIntegrityRejected', 'reader-byte-pin:' + relative)
    return path, data


def load_reader(root, relative, *, helper=None):
    # Execute only the exact published offline Python reader bytes, never source GS/Lua.
    path, data = code_bytes(root, relative)
    name = '_unified_source_' + hashlib.sha256(str(path).encode()).hexdigest()
    module = types.ModuleType(name)
    module.__file__ = str(path)
    sys.modules[name] = module  # dataclass resolves its own module during definition.
    previous = sys.modules.get(helper[0]) if helper else None
    try:
        if helper:
            sys.modules[helper[0]] = load_reader(root, helper[1])
        exec(compile(data, str(path), 'exec'), module.__dict__)
    finally:
        if helper:
            if previous is None:
                sys.modules.pop(helper[0], None)
            else:
                sys.modules[helper[0]] = previous
    return module


def envelope(kind, raw_keys, view, available, reader_status, result, provenance,
             unresolved=(), status=None):
    if status is None:
        status = 'SourceDataAvailable' if available else 'NotFoundInPinnedScope'
    return dict(schemaVersion=1, authority='offline-source-configuration-query-not-runtime-admission',
                entity=dict(kind=kind, namespace=raw_keys.get('namespace', NAMESPACES.get(kind)), rawKeys=raw_keys),
                requestedView=view, status=status,
                sourceData=dict(available=available, readerStatus=reader_status),
                supportedReadOnlyViews=VIEWS.get(kind, []),
                unresolved=list(dict.fromkeys([*unresolved, 'runtime-acceptance-not-evaluated-not-implied'])),
                provenance=provenance, readerResult=result, runtimeAcceptance=RUNTIME,
                grantsRuntimeAdmission=False, gameplayExecuted=False)


def execute(root, kind, options, host_reader=None):
    """One explicitly selected reader only. Return fresh JSON; do not reinterpret its payload."""
    root = Path(root).absolute()
    keys = dict(options)
    view = options.get('view', options.get('namespace', 'source-facts'))
    provenance = {'adapterBaseCommit': BASE_COMMIT}
    try:
        require(kind in VIEWS, 'unsupported-entity-kind')
        if kind == 'skill':
            view = options.get('view', 'records')
            require(view in VIEWS[kind], 'unsupported-skill-view')
            sid = decimal(options.get('id'), 1)
            profile = options.get('profile', 'v4')
            require(profile in ('v1','v2','v3','v4'), 'unsupported-skill-profile')
            level = options.get('level'); version = options.get('version')
            if view == 'records':
                level = decimal(level, 1); require(level <= 1000, 'skill-level-budget')
                if version is not None:
                    version = decimal(version, 1)
                    require(1 <= version <= int(profile[1]), 'skill-layer-not-declared')
            else:
                require(level is None and version is None, 'row-diagnostic-has-no-level-or-version')
            keys = dict(sourceRevision=GS, sourceSkillId=sid)
            if view == 'records': keys.update(level=level, profile=profile, requestedVersion=version)
            path = 'tools/skill-configuration-query/query.py'
            provenance.update(readerPath=path, readerSha256=PINS[path],
                              inputCatalog='tools/skill-configuration-query/input-catalog.v1.json')
            reader = load_reader(root, path)
            if not any((root/'config'/p).exists() for p in ('skill-configuration','skills')):
                raise QueryError('BundleUnavailable', 'skill-source-bundle-absent')
            index = reader.load(root, profile, table_defaults=view == 'table-default-diagnostic')
            result = index.query(sid, level, version) if view == 'records' else index.table_default_diagnostic(sid)
            available = result['status'] != 'unknown-source-skill-id'
            unresolved = [result['reason']] if result.get('reason') else []
            if result.get('readable') is False or result.get('available') is False:
                unresolved.append(result['status'])
            return envelope(kind,keys,view,available,result['status'],result,provenance,unresolved)
        if kind == 'map':
            namespace = options.get('namespace'); key = options.get('key')
            require(namespace in VIEWS[kind], 'unknown-source-map-namespace')
            revision = GS if namespace == 'gs-map' else UNITY
            require(isinstance(key,str) and key.startswith(revision+':'), 'expected-exact-source-revision-key')
            decimal(key[len(revision)+1:])
            keys = dict(namespace=namespace,key=key)
            path = 'tools/source-map-relations/query_configuration.py'
            provenance.update(readerPath=path, readerSha256=PINS[path], configurationRoot='config')
            reader = load_reader(root,path,helper=('chunked_evidence','tools/source-map-relations/chunked_evidence.py'))
            if not (root/'config').is_dir() or not any(p.name.startswith('source-map-') for p in (root/'config').iterdir()):
                raise QueryError('BundleUnavailable','map-source-bundle-absent')
            result = reader.MapConfiguration(root/'config').query(namespace,key)
            return envelope(kind,keys,namespace,result['status']!='NotFoundInPinnedCatalog',
                            result['status'],result,provenance,result.get('unresolved',()))
        if kind == 'material':
            key = options.get('key')
            require(isinstance(key,str) and re.fullmatch(re.escape(UNITY)+r':[0-9a-f]{32}',key),
                    'expected-exact-unity-revision-and-lowercase-material-guid')
            keys = dict(key=key)
            path = 'tools/source-material-contract/query_configuration.py'
            provenance.update(readerPath=path,readerSha256=PINS[path],
                              scope='Map134RecoveredSourceSnapshotOnly',
                              configurationPath='config/source-material-contract')
            reader = load_reader(root,path,helper=('source_facts','tools/source-material-contract/source_facts.py'))
            result = reader.MaterialSourceFacts(root/'config').query(key)
            absent = result['status']=='MaterialCatalogUnavailable'
            return envelope(kind,keys,'source-facts',result['status']=='VerifiedPinnedSourceFacts',
                            result['status'],result,provenance,
                            ['source-material-facts-are-not-render-or-material-admission'],
                            status='BundleUnavailable' if absent else None)
        view = options.get('view','raw')
        require(view in VIEWS[kind], 'unsupported-read-only-view')
        if kind == 'item':
            values = [decimal(options.get(k)) for k in ('genre','detail','particular')]
            keys = dict(zip(('genre','detail','particular'),values))
            keys['sourceRevision'] = GS
            args = [kind,view,*map(str,values)]
        elif kind == 'task':
            sid = decimal(options.get('id'),1); keys = dict(sourceRevision=GS,sourceTaskId=sid)
            resources = options.get('resource_root') or root/'server-business/Online/StarterStory/Resources'
            args = [kind,view,str(sid),str(Path(resources).absolute())]
        elif kind == 'npc':
            key = options.get('key')
            require(isinstance(key,str) and re.fullmatch(r'npcs:[0-9a-f]{64}:[1-9][0-9]{0,9}:[0-9a-f]{64}',key),
                    'expected-exact-npc-source-row-key')
            decimal(key.split(':')[2],2)
            keys = dict(sourceRevision=GS,sourceRowId=key)
            args = [kind,view,key,str(root/'config')]
        else:
            mid = decimal(options.get('map_id'),1); origin = options.get('origin')
            require(isinstance(origin,str) and re.fullmatch(r'gs:[1-9][0-9]*:[0-9a-f]{64}:[0-9a-f]{64}:(0|[1-9][0-9]*):(0|[1-9][0-9]*)',origin),
                    'expected-exact-npc-placement-origin-key')
            require(origin.split(':')[1]==str(mid),'placement-map-id-mismatch')
            keys = dict(sourceRevision=GS,sourceGsMapId=mid,originKey=origin)
            args = [kind,view,str(mid),origin,str(root/'config')]
        host = Path(host_reader) if host_reader else Path(__file__).parent/'bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll'
        provenance.update(readerPath='tools/source-configuration-query/HostReader.cs',
                          hostReaderPath=str(host.absolute()))
        if not host.is_file():
            raise QueryError('ReaderUnavailable','standalone-host-reader-not-built:'+str(host))
        provenance['hostReaderSha256'] = hashlib.sha256(host.read_bytes()).hexdigest()
        # Caller supplies a trusted build of this standalone adapter. Never dotnet run the Host.
        try:
            completed = subprocess.run(['dotnet',str(host.absolute()),*args],capture_output=True,timeout=90,check=False)
        except FileNotFoundError as error:
            raise QueryError('ReaderUnavailable','dotnet-runtime-not-found') from error
        except subprocess.TimeoutExpired as error:
            raise QueryError('ReaderUnavailable','standalone-reader-timeout') from error
        require(len(completed.stdout)<=16*1024*1024,'reader-output-budget')
        try:
            result = json.loads(completed.stdout)
        except (ValueError,UnicodeError) as error:
            raise QueryError('ConfigurationIntegrityRejected','standalone-reader-invalid-json') from error
        require(isinstance(result,dict) and result.get('runtimeAcceptance')==RUNTIME,
                'standalone-reader-contract')
        require(completed.returncode in (0,2),'standalone-reader-unexpected-exit')
        require(result.get('status') in ('SourceDataAvailable','NotFoundInPinnedScope','BundleUnavailable',
                                        'ConfigurationIntegrityRejected','InvalidQuery'),
                'standalone-reader-status-contract')
        require((completed.returncode == 2) == (result['status'] in ('ConfigurationIntegrityRejected','InvalidQuery')),
                'standalone-reader-exit-status-contract')
        require(result.get('sourceAvailable') is None or type(result['sourceAvailable']) is bool,
                'standalone-source-availability-contract')
        provenance['sourceReader'] = result.get('provenance')
        return envelope(kind,keys,view,result.get('sourceAvailable'),result['status'],
                        result.get('readerResult'),provenance,result.get('unresolved',()),status=result['status'])
    except QueryError as error:
        return envelope(kind,keys,view,None,error.status,None,provenance,[str(error)],status=error.status)
    except (OSError,ValueError,KeyError,TypeError,OverflowError) as error:
        return envelope(kind,keys,view,None,'ConfigurationIntegrityRejected',None,provenance,
                        [str(error)],status='ConfigurationIntegrityRejected')


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('root',type=Path,help='trusted repository/configuration root; never auto-discovered')
    parser.add_argument('--host-reader',type=Path,help='trusted build of this standalone HostReader, not BusinessHost')
    kinds = parser.add_subparsers(dest='kind',required=True)
    kinds.add_parser('views',help='list implemented read-only views without importing/loading any reader')
    skill = kinds.add_parser('skill'); skill.add_argument('--id',required=True)
    skill.add_argument('--view',choices=VIEWS['skill'],default='records')
    skill.add_argument('--level'); skill.add_argument('--version')
    skill.add_argument('--profile',choices=['v1','v2','v3','v4'],default='v4')
    maps = kinds.add_parser('map'); maps.add_argument('--namespace',choices=VIEWS['map'],required=True)
    maps.add_argument('--key',required=True)
    material = kinds.add_parser('material'); material.add_argument('--key',required=True)
    item = kinds.add_parser('item'); item.add_argument('--view',choices=VIEWS['item'],default='raw')
    for key in ('genre','detail','particular'): item.add_argument('--'+key,required=True)
    task = kinds.add_parser('task'); task.add_argument('--id',required=True)
    task.add_argument('--view',choices=VIEWS['task'],default='raw'); task.add_argument('--resource-root',type=Path)
    npc = kinds.add_parser('npc'); npc.add_argument('--key',required=True)
    npc.add_argument('--view',choices=VIEWS['npc'],default='raw')
    placement = kinds.add_parser('npc-placement'); placement.add_argument('--map-id',required=True)
    placement.add_argument('--origin',required=True)
    placement.add_argument('--view',choices=VIEWS['npc-placement'],default='raw')
    args = vars(parser.parse_args(argv)); root=args.pop('root'); host=args.pop('host_reader'); kind=args.pop('kind')
    if kind=='views':
        result = dict(schemaVersion=1,status='ReadOnlyInterfaceCatalog',views=VIEWS,
                      sourceData='not-loaded',runtimeAcceptance=RUNTIME,grantsRuntimeAdmission=False)
    else:
        result = execute(root,kind,args,host)
    print(json.dumps(result,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False))
    return 2 if result['status'] in ('ConfigurationIntegrityRejected','InvalidQuery','ReaderUnavailable') else 0


if __name__=='__main__':
    raise SystemExit(main())
