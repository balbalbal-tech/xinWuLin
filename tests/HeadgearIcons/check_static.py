#!/usr/bin/env python3
"""Self-contained bounded presentation guards; full worlddb audit is separate."""
from pathlib import Path
import hashlib,json,re,sys
ROOT=Path(__file__).resolve().parents[2]
proof=json.loads((ROOT/'docs/HeadgearIcons/source-contract.json').read_text())
rows=json.loads((ROOT/'docs/HeadgearIcons/selected-display-rows.json').read_text())
runtime=json.loads((ROOT/'client/assets/ui/source/runtime-item-icons.json').read_text())
code=(ROOT/'client/UI/GameUi.StarterStory.cs').read_text()
assert runtime['presentationOnlyCatalogs'][0]['sha256']==hashlib.sha256((ROOT/'docs/HeadgearIcons/source-contract.json').read_bytes()).hexdigest()
records=proof['records']; assert proof['completeItemPrototypeRows']==14802 and len(records)==2
checks=[]
for record in records:
    gdp=record['gsGenreDetailParticular']; matches=[r for r in rows if r['itemCatalog']==gdp]
    assert sorted(r['itemTypeID'] for r in matches)==record['allMatchingItemTypeIDs']
    assert {r['itemIconId'] for r in matches}=={record['itemIconId']}
    assert record['selectedItemTypeID'] is None and record['clientDisplayOnly'] and not record['serverAuthorityFromWorlddb']
    assert not record['equipmentVisualEnabled']
    key=record['iconAtlas']['name']+':'+record['iconResource']['strFile']; icon=runtime['icons'][key]; a=record['iconAtlas']
    assert icon['rect']==a['rect'] and icon['padding']==[a['padding'][k] for k in ['left','top','right','bottom']]
    assert icon['logicalSize']==[120,120]
    assert icon['rect'][2]+icon['padding'][0]+icon['padding'][2]==120
    assert icon['rect'][3]+icon['padding'][1]+icon['padding'][3]==120
    texture=ROOT/'client'/icon['texture'].removeprefix('res://')
    assert hashlib.sha256(texture.read_bytes()).hexdigest()==icon['sourceTextureSha256']==a['texture']['sha256']
    line=f'({gdp[0]},{gdp[1]},{gdp[2]},"{record["gsCatalogSha256"]}")=>"{key}"'
    assert code.count(line)==1
    # Neither duplicate nor singleton prototype is inserted into gameplay/native items.
    assert all(str(r['itemTypeID']) not in runtime['items'] for r in matches)
    checks.append({'tuple':gdp,'allCandidates':record['allMatchingItemTypeIDs'],'iconId':record['itemIconId'],'pngUnmodified':True,'paddingPreserved':True})
assert records[0]['prototypeIdentityUnique'] is False and records[1]['prototypeIdentityUnique'] is True
assert 'item.Genre == 0 && item.Detail == 0 && item.Particular == 10015' in code
assert 'item.Genre==0&&item.Detail==103' in code and '暂不装备' in code
assert 'new Rect2(r[0].GetSingle(),r[1].GetSingle(),r[2].GetSingle(),r[3].GetSingle())' in (ROOT/'client/UI/SourceIcons.cs').read_text()
if len(sys.argv)>1:
    baseline=Path(sys.argv[1]).resolve()
    original=json.loads((baseline/'client/assets/ui/source/runtime-item-icons.json').read_text())
    expected=json.loads(json.dumps(runtime));expected.pop('presentationOnlyCatalogs')
    for record in records:expected['icons'].pop('UI_Item:'+record['iconResource']['strFile'])
    assert expected==original,'unrelated_runtime_icon_change'
    before=(baseline/'client/UI/GameUi.StarterStory.cs').read_text()
    added=[line for line in code.splitlines(keepends=True) if 'All male client candidates' in line or '(0,103,2,"d926' in line or '(0,103,38,"d926' in line]
    restored=code
    for line in added:restored=restored.replace(line,'')
    assert restored==before and len(added)==3,'non_icon_production_code_change'
    for folder in ['server','server-business','shared']:
        def source_paths(root):
            return {str(path.relative_to(root)) for path in (root/folder).rglob('*') if path.is_file() and not {'bin','obj','__pycache__'}&set(path.relative_to(root).parts)}
        assert source_paths(baseline)==source_paths(ROOT),'authority_path_set_changed:'+folder
        for path in (baseline/folder).rglob('*'):
            if path.is_file() and not {'bin','obj','__pycache__'}&set(path.relative_to(baseline).parts):
                dest=ROOT/path.relative_to(baseline)
                assert dest.read_bytes()==path.read_bytes(),'authority_changed:'+str(dest)
    checks.append({'baselineExactServerSharedAndNonIconUi':True})
print(json.dumps({'status':'PASS','scope':'presentation-only bounded static guards','checks':checks},ensure_ascii=False,indent=2))
