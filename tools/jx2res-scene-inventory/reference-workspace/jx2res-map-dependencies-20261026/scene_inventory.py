#!/usr/bin/env python3
"""Pinned, read-only SceneInventory. Prints JSON; never writes runtime/config/save files.

Only locally retained audit Python is executed. C# schemas are parsed as text.
"""
from __future__ import annotations
import argparse
from dataclasses import asdict, dataclass
import hashlib
import importlib.util
import json
from pathlib import Path
import re
import sys

BASE = Path(__file__).resolve().parent.parent
COMMIT = '80d85636b0cd82bd5f334a2a6a360f507f4abdb7'
CATALOG = '046a492d443e277835f5acfabad0e7d1a7db40e7885a2ee4252f32fea01100c2'
WORLD = '53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7'
PINS = {
 'jx2res-map-dependencies-20261026/map-dependency-matrix.catalog-v2.json':'cf6787fac36614e0d6788f3eaa0547793116e060fec9f571481a8737655e7297',
 'jx2res-map-dependencies-20261026/catalog-decoded-index.json':'f0811be8b86184b6f27dbdee9138e247dec112f03fd31f5f5485b81b75f7c1c7',
 'jx2res-intake-20261026/tree.json':'142b04112eb01896b4a8136ed0c98ca66e0a0ac7049ab3ad62471aa3e963f892',
 'configured-world-integration-20261026/map-batch-summary-current.json':'68f7afa415a728677c6a7e908a5ef5b9e7f0b623e7e944c3e67a656da3fc03f3',
 'map-source-linkage-20261025/decoded-tables.json':'5c2f7e3d0583a9c46f16e7c4f830351bf318788206b2b03e8038a354a0670ca7',
 'map-addressable-registry-20261025/inputs/raw/ProjectSettings/EditorBuildSettings.asset':'37f4e138417054176c6f62307427e8d9e0a5dc06d7dd96ec79f2780474bc2a2a',
}
SCHEMA_BLOBS = {'Data/ResourceModel.cs':'81ee5372f734c91b4829211c9b202eba88f9c822',
 'Data/MapInfo.cs':'be88d3d8633bfab0253d4fe7ac286fc9d658f87b',
 'Data/SceneInfo.cs':'a8591d03094545f289b90efbd6becc2e7f41addd',
 'Data/DBMgr.cs':'e8de88bc0e9432e03b8c425c5f8c4f4f3fe02847',
 'Core/GameTime.cs':'bcd505767b225961ea42928eace2cdd0a2ded9cf'}
PRIOR_IDS = (1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134)
PENDING_IDS = (168,169,170,171,513,514,515,516,517,518)
EXTRA_KEYS = ('10519_yanzhixiaozhujiehun','10520_tianyahaijiaojiehun',
              '10521_dongfanghuazhujiehun','10522_yunshanzhidianjiehun')

class InventoryError(ValueError): pass
def require(condition, label):
    if not condition: raise InventoryError(label)
def sha(b): return hashlib.sha256(b).hexdigest()
def blob(b): return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def unique_json(pairs):
    out={}
    for k,v in pairs:
        require(k not in out,'duplicate_json_key:'+k)
        out[k]=v
    return out
def parse_json(b):
    def invalid(v): raise InventoryError('nonfinite_json:'+v)
    return json.loads(b,object_pairs_hook=unique_json,parse_constant=invalid)
def read_bytes(path, max_bytes=24*1024*1024):
    with Path(path).open('rb') as f: b=f.read(max_bytes+1)
    require(len(b)<=max_bytes,'input_size_limit')
    return b
def pinned_json(relative):
    b=read_bytes(BASE/relative)
    require(sha(b)==PINS[relative],'input_pin:'+relative)
    return parse_json(b)
def by_unique(rows,key):
    out={}
    for row in rows:
        require(row[key] not in out,'duplicate_row:'+key)
        out[row[key]]=row
    return out

@dataclass(frozen=True)
class OriginalMapReference:
    mapId:int
    sceneId:int
    resourceModelId:int
    displayName:str
    type:int
    typeName:str|None

@dataclass(frozen=True)
class AcceptanceStage:
    status:str
    evidence:list[str]
    remainingChecks:list[str]

@dataclass(frozen=True)
class SceneInventory:
    inventoryId:str
    cohort:str
    originalMapReference:OriginalMapReference|None
    originalSceneId:int|None
    originalResourceModelId:int|None
    originalDisplayName:str|None
    sourceSceneInfo:dict|None
    catalogIdentity:dict
    sourceBuildConfiguration:dict|None
    repositorySceneBundle:dict
    staticBundleClosure:list[dict]
    sourceLookup:dict
    acceptance:dict[str,AcceptanceStage]
    retainedBaseline:dict|None
    admission:dict

def decode_world():
    """Re-derive all three source tables; do not trust generated JSON alone."""
    decoder=BASE/'map-source-linkage-20261025/decoder.py'
    require(blob(read_bytes(decoder))=='55d4d00c5d26bab549cc598d2a311576e3bec233','decoder_pin')
    spec=importlib.util.spec_from_file_location('scene_inventory_pinned_decoder',decoder)
    mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod
    old_bytecode=sys.dont_write_bytecode
    try:
        sys.dont_write_bytecode=True
        spec.loader.exec_module(mod)
    finally:
        sys.dont_write_bytecode=old_bytecode
    schema_root=BASE/'jx2res-map-dependencies-20261026/schema-root'
    for rel,pin in SCHEMA_BLOBS.items():
        require(blob(read_bytes(schema_root/'Assets/Scripts/Assembly-CSharp'/rel))==pin,'schema_pin:'+rel)
    world=read_bytes(BASE/'map-source-linkage-20261025/inputs/worlddb.bin',4*1024*1024)
    require(len(world)==3607550 and sha(world)==WORLD,'worlddb_pin')
    schemas=mod.Schemas(schema_root);tables={};receipts=[]
    for block in mod.indexed_blocks(world):
        if block['name'] not in ('map_info','scene_info','auto_resource_model'): continue
        require(block['name'] not in tables,'duplicate_source_table')
        rows,receipt=mod.decode_table(block['data'],schemas.tables[block['name']],schemas,block['name'])
        tables[block['name']]=rows
        receipts.append(dict(table=block['name'],offset=block['offset'],storedSha256=sha(block['data']),**receipt))
    require(tables==pinned_json('map-source-linkage-20261025/decoded-tables.json'),'source_rederivation_mismatch')
    require({k:len(v) for k,v in tables.items()}=={'map_info':189,'scene_info':189,'auto_resource_model':1679},'source_table_counts')
    return tables,receipts

def closure(entries,start):
    seen=set();visiting=set()
    def visit(i):
        require(i in entries,'dependency_index')
        require(i not in visiting,'dependency_cycle')
        if i in seen:return
        visiting.add(i)
        for dep in entries[i]['dependencyEntryIndices']:visit(dep)
        visiting.remove(i);seen.add(i)
    visit(start)
    return [entries[i] for i in sorted(seen) if entries[i]['resourceType']['m_ClassName'].endswith('.IAssetBundleResource')]

def build_inventory():
    tables,receipts=decode_world()
    maps=by_unique(tables['map_info'],'Id');resources=by_unique(tables['auto_resource_model'],'Id');scenes=by_unique(tables['scene_info'],'sceneId')
    matrix=pinned_json('jx2res-map-dependencies-20261026/map-dependency-matrix.catalog-v2.json')
    indexed=pinned_json('jx2res-map-dependencies-20261026/catalog-decoded-index.json')
    require(indexed['catalogSha256']==CATALOG,'catalog_pin')
    entries=by_unique(indexed['entries'],'entryIndex')
    build_path='map-addressable-registry-20261025/inputs/raw/ProjectSettings/EditorBuildSettings.asset'
    build_bytes=read_bytes(BASE/build_path)
    require(sha(build_bytes)==PINS[build_path] and blob(build_bytes)=='0865104034db96d8857cb70a5fc075261731188e','editor_build_settings_pin')
    build_rows=[]
    for m in re.finditer(r'^  - enabled: ([01])\r?\n    path: ([^\r\n]+)\r?\n    guid: ([0-9a-f]{32})',build_bytes.decode(),re.M):
        build_rows.append(dict(path=m[2],enabled=m[1]=='1',guid=m[3],source=build_path,
            sourcePathLine=build_bytes.decode()[:m.start()].count('\n')+2,
            sourceUnityCommit='10997606fbcb870f23762487239e6a5fa9f7db72',
            exactPathMatchOnly=True,catalogAliasGuidEqualityNotAssumed=True,doesNotProveRuntimeCaller=True))
    build_by=by_unique(build_rows,'path')
    tree=pinned_json('jx2res-intake-20261026/tree.json')
    require(tree['sha']=='dfcf9fcf45b0d30024d8630d9b4c78aa55dbce78' and not tree['truncated'],'complete_tree_required')
    tree_names={}
    for f in tree['tree']:
        if f.get('type')=='blob':tree_names.setdefault(f['path'].split('/')[-1],[]).append(f)
    scene_names={n for n in tree_names if n.startswith('scene_scenes_') and n.endswith('.bundle')}
    require(len(scene_names)==43,'inventory_denominator_must_be_43_repo_scene_names')
    prior=pinned_json('configured-world-integration-20261026/map-batch-summary-current.json')
    prior_by=by_unique(prior['maps'],'mapId')
    require(prior['status']=='PASS_ALL_29_NATIVE_HEADLESS' and tuple(sorted(prior_by))==PRIOR_IDS,'prior29_guard')
    m_by=by_unique(matrix['rows'],'clientMapId')
    ref_by_entry=by_unique([dict(entryIndex=r['catalog']['sceneLocations'][0]['entryIndex'],row=r) for r in matrix['rows']],'entryIndex')
    alias_by_entry={}
    for key in indexed['keys']:
        for i in key['entryIndices']:alias_by_entry.setdefault(i,[]).append(key['key'])
    out=[];covered=set()
    for e in entries.values():
        if not e['resourceType']['m_ClassName'].endswith('.SceneInstance'):continue
        deps=closure(entries,e['entryIndex'])
        own=[d for d in deps if d['internalId'].split('\\')[-1].startswith('scene_scenes_')]
        require(len(own)==1,'one_scene_bundle_per_scene_required')
        b=own[0];name=b['internalId'].split('\\')[-1]
        if name not in scene_names:continue
        require(name not in covered,'repo_scene_bundle_used_by_multiple_scene_entries')
        covered.add(name)
        match=ref_by_entry.get(e['entryIndex']);r=match['row'] if match else None
        ref=None;sid=None;resource_id=None;display=None;scene_row=None;retained=None
        exact_resources=[x for x in resources.values() if Path(x['strFile'] or '').stem==e['primaryKey']]
        exact_scenes=[x for x in scenes.values() if Path(x['strSceneFile'] or '').stem==e['primaryKey']]
        if r:
            mid=r['clientMapId'];original=maps[mid];sid=original['sceneId'];resource_id=r['sourceIdentity']['resourceModelId'];display=original['strName'];scene_row=scenes[sid]
            require(original==r['originalGameplay']['sourceMapRow'],'original_map_join')
            require(len(exact_resources)==len(exact_scenes)==1 and exact_resources[0]['Id']==resource_id and exact_scenes[0]['sceneId']==sid,'source_scene_resource_join')
            ref=OriginalMapReference(mid,sid,resource_id,display,original['type'],r['originalGameplay']['typeName'])
            old=mid in prior_by
            cohort='ExistingVerified29' if old else 'ConfiguredAwaitingRecovery10'
            require(old or mid in PENDING_IDS,'unexpected_configured_cohort')
            if old:
                require(r['retainedUnityEvidence']['sceneToNavReferenceVerified'],'retained_nav_reference')
                retained=dict(runtimeMapId=r['newReconstructionBaseline']['runtimeMapId'],
                    navigationSha256=r['newReconstructionBaseline']['navigationSha256'],
                    headlessEvidence=prior_by[mid],scope=prior['scope'],gpuPixelsVerified=prior['gpuPixelsVerified'])
        else:
            old=False;cohort='CatalogOnly4'
            require(e['primaryKey'] in EXTRA_KEYS,'unexpected_catalog_only_scene')
            require(not exact_resources and not exact_scenes,'catalog_only_source_alias_found')
        prior_ev=['configured-world-integration-20261026/map-batch-summary-current.json'] if old else []
        acceptance={
          'resources':AcceptanceStage('ExistingReconstructionPreserved_BundleObjectProofPending' if old else 'DirectoryAndCatalogOnly_PayloadObjectProofPending',
              ['catalog-decoded-index.json','jx2res-intake-20261026/tree.json']+prior_ev,
              ['Verify actual scene/dependency payload identity, not LFS pointer size','Parse scene objects and verify material/texture/external references','Verify actual rendered pixels separately from headless counts']),
          'navigation':AcceptanceStage('PreservedPriorNativeNavigation29' if old else 'Blocked_NoVerifiedNavigationPayload',
              (['map-dependency-matrix.catalog-v2.json#retainedUnityEvidence']+prior_ev) if old else [],
              ['For new bundle recovery verify scene->NavMeshData or separately labeled NEW road mesh evidence','Validate reachable entry and nonempty bounded walkable geometry']),
          'movement':AcceptanceStage('PreservedPriorNEWHeadlessTraversal29' if old else 'Blocked_PayloadAndNavigationNotValidated',prior_ev,
              ['For new recovery test spawn, reachable movement, blocked boundaries, map ownership and collision']),
          'teleport':AcceptanceStage('PreservedPriorNEWGuideTraversal29_NotOriginalWeddingFlow' if old else 'Blocked_NoValidatedEntryAndExitContract',prior_ev,
              ['Validate authorized entry, safe return, disconnect/rejoin and scene ownership','Never borrow another scene mapId, NPC table or pop_map coordinates for catalog-only scenes'])}
        def bundle_info(d):
            n=d['internalId'].split('\\')[-1];opts=d['extraData']['data']
            return dict(entryIndex=d['entryIndex'],basename=n,internalId=d['internalId'],
                catalogDeclaredBytes=opts['m_BundleSize'],catalogHash128=opts['m_Hash'],catalogCrc=opts['m_Crc'],
                repositoryPaths=[dict(path=f['path'],gitBlob=f['sha'],gitBlobBytesNotPayloadBytes=f['size']) for f in tree_names.get(n,[])],
                actualPayloadVerifiedByThisTool=False)
        row=SceneInventory(
            inventoryId='catalog:'+CATALOG+':scene:'+str(e['entryIndex']),cohort=cohort,
            originalMapReference=ref,originalSceneId=sid,originalResourceModelId=resource_id,
            originalDisplayName=display,sourceSceneInfo=scene_row,
            catalogIdentity=dict(entryIndex=e['entryIndex'],key=e['primaryKey'],lookupKeys=alias_by_entry[e['entryIndex']],
                internalId=e['internalId'],provider=e['provider'],resourceType=e['resourceType']['m_ClassName']),
            sourceBuildConfiguration=build_by.get(e['internalId']),
            repositorySceneBundle=bundle_info(b),staticBundleClosure=[bundle_info(d) for d in deps],
            sourceLookup=dict(exactResourceModelMatches=len(exact_resources),exactSceneInfoMatches=len(exact_scenes),
                originalMapReferenceFound=ref is not None,filenameNumberIsNotAnOriginalSceneId=True,
                absentMapInfoReason='NotApplicable' if ref else 'Unknown_FromCurrentPinnedInputs'),
            acceptance=acceptance,retainedBaseline=retained,
            admission=dict(preserveExistingBaseline=old,newRuntimeAdmission=False,runtimeMutationAllowed=False,
                syntheticOriginalMapId=None,testAlias=None,defaultNpcInjection=False,saveMutation=False,
                blocker=None if old else ('PayloadNavigationMovementTeleportProofPending' if ref else 'NoOriginalMapReference_PayloadNavigationMovementTeleportProofPending')))
        out.append(asdict(row))
    require(covered==scene_names,'repo_scene_coverage')
    out.sort(key=lambda r:r['catalogIdentity']['key'])
    counts={c:sum(r['cohort']==c for r in out) for c in ('ExistingVerified29','ConfiguredAwaitingRecovery10','CatalogOnly4')}
    require(counts=={'ExistingVerified29':29,'ConfiguredAwaitingRecovery10':10,'CatalogOnly4':4},'cohort_counts')
    numeric_absence={str(i):dict(mapInfo=i in maps,sceneInfo=i in scenes,resourceModel=i in resources) for i in (519,520,521,522,10519,10520,10521,10522)}
    require(not any(any(v.values()) for v in numeric_absence.values()),'catalog_name_number_source_collision')
    numeric_keys=[]
    for key in indexed['keys']:
        if key['key'] not in ('519','520','521','522'):continue
        numeric_keys.append(dict(key=key['key'],keyIndex=key['keyIndex'],entries=[
            dict(entryIndex=i,internalId=entries[i]['internalId'],resourceType=entries[i]['resourceType']['m_ClassName']) for i in key['entryIndices']],
            isOriginalMapReference=False,isNavigationProof=False))
    require(len(numeric_keys)==4 and all(len(k['entries'])==1 and k['entries'][0]['resourceType']=='UnityEngine.Texture2D' for k in numeric_keys),'numeric_keys_are_mapbound_textures')
    return dict(schemaVersion=1,model='ReadOnlySceneInventory',resourceCommit=COMMIT,
        catalogSha256=CATALOG,worlddbSha256=WORLD,denominator=dict(kind='UniqueSceneBundleBasenamesPresentInPinnedTree',count=43,treePaths=44),
        cohorts=counts,mutationPolicy='Audit only: no runtime export, no admission, no aliases, no NPC defaults, no save writes',
        originalMapCountIsNotInventoryDenominator=True,newlyAdmittedSceneCount=0,
        catalogOnlySourceAudit=dict(nameNumbersAreNotSourceIds=True,numericIdLookup=numeric_absence,
            numericCatalogKeyCounterexamples=numeric_keys,
            sourceTableCounts={k:len(v) for k,v in tables.items()},absenceReason='Unknown',
            sourceName=None,specificOriginalCallerProven=False),
        sourceTableReceipts=receipts,inputPins=PINS,rows=out)

def validate_inventory(document):
    require(isinstance(document,dict),'inventory_object_required')
    expected=build_inventory()
    # Full canonical comparison also rejects invented IDs, extra fields, state upgrades,
    # changed evidence, duplicate rows, resource-size confusion and stale snapshots.
    canonical=lambda x:json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':'),allow_nan=False)
    require(canonical(document)==canonical(expected),'inventory_differs_from_pinned_readonly_model')
    return dict(status='PASS',sceneCount=43,cohorts=expected['cohorts'],newlyAdmittedSceneCount=0,runtimeWrites=0)

def main(argv=None):
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('command',choices=['build','validate'])
    parser.add_argument('inventory',nargs='?',help='existing audit JSON to validate; never modified')
    args=parser.parse_args(argv)
    try:
        require((args.command=='validate')==(args.inventory is not None),'validate_requires_file_build_takes_no_file')
        result=build_inventory() if args.command=='build' else validate_inventory(parse_json(read_bytes(args.inventory,4*1024*1024)))
        print(json.dumps(result,ensure_ascii=False,indent=2,allow_nan=False))
        return 0
    except (InventoryError,ValueError,OSError) as e:
        print(json.dumps(dict(status='FAIL',reason=str(e)),ensure_ascii=False),file=sys.stderr)
        return 2
if __name__=='__main__':sys.exit(main())
