#!/usr/bin/env python3
"""Read-only feature source checks; no C# compilation or native UI execution."""
from pathlib import Path
import argparse, hashlib, json

# Each pair is an exact additive/edit contract for this feature. No file is changed.
CHANGES = [('            AddPortalPreview(row,portal,generation,portalNotice);\n',
  '            AddPortalPreview(row,portal,generation,portalNotice);\n'
  "            // NEW: open the destination's local information, not a travel action.\n"
  '            var destinationMap=catalog.Find(portal.TargetMapId);\n'
  '            var viewDestination=new Button\n'
  '            {\n'
  '                Name="WorldMapViewPortalTarget_"+portal.SpawnId,Text="查看目的图",\n'
  '                CustomMinimumSize=new(0,46),MouseDefaultCursorShape=CursorShape.PointingHand,\n'
  '                SizeFlagsVertical=SizeFlags.ShrinkBegin,\n'
  '                Disabled=destinationMap is '
  'null||portal.TargetMapId==selected.Id||!ExperimentalMapAllowed(portal.TargetMapId)\n'
  '            };\n'
  '            viewDestination.TooltipText="NEW：只切换本地地图详情；不走近 NPC、不传送，也不表示入口可用。目的图不在当前目录或显示范围时不可查看。";\n'
  '            viewDestination.Pressed+=()=>\n'
  '            {\n'
  '                '
  'if(!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||selected.Id!=_state.SelectedMapId||\n'
  '                    '
  '!GodotObject.IsInstanceValid(row)||row.IsQueuedForDeletion()||!row.IsInsideTree()||!row.IsVisibleInTree()||\n'
  '                    '
  '!GodotObject.IsInstanceValid(viewDestination)||viewDestination.Disabled||viewDestination.IsQueuedForDeletion()||\n'
  '                    '
  '!viewDestination.IsInsideTree()||!viewDestination.IsVisibleInTree()||!row.IsAncestorOf(viewDestination)||\n'
  '                    !ExperimentalMapAllowed(selected.Id)||!ExperimentalMapAllowed(portal.TargetMapId)||\n'
  '                    portal.TargetMapId==selected.Id||catalog.Find(portal.TargetMapId) is null)return;\n'
  '                Select(portal.TargetMapId);\n'
  '            };\n'
  '            row.AddChild(viewDestination);\n'),
 ('                action.Reparent(buttons);\n',
  '                viewDestination.Reparent(buttons);\n                action.Reparent(buttons);\n'),
 ('    private bool _detail;\n',
  '    private bool _detail;\n'
  '    // One-step display breadcrumb, not a travel intent or saved viewport.\n'
  '    private (WorldMapCatalog Catalog,uint Origin,uint Destination,uint CurrentMap,long Epoch)? '
  '_portalDetailOrigin;\n'),
 ('ResetNpcMarkerLayer();_currentMapContext=null;ClearPointWalkFeedback();_experimentalMapSet=',
  'ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;ClearPointWalkFeedback();_experimentalMapSet='),
 ('public override void _ExitTree() { _portalIntentRead=null; _currentMapContext=null;',
  'public override void _ExitTree() { _portalIntentRead=null; '
  '_currentMapContext=null;_portalDetailOrigin=null;'),
 ('        _currentMapContext=null;RetireMapFacingOwner();ClearPointWalkFeedback();ResetCoordinateDraft();',
  '        '
  '_currentMapContext=null;_portalDetailOrigin=null;RetireMapFacingOwner();ClearPointWalkFeedback();ResetCoordinateDraft();'),
 ('{ResetNpcMarkerLayer();_currentMapContext=null;RetireMapFacingOwner();}',
  '{ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;RetireMapFacingOwner();}'),
 ('ResetNpcMarkerLayer();_currentMapContext=null;_detail = false;',
  'ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;_detail = false;'),
 ('bool wasOpen = IsOpen; ResetNpcMarkerLayer();_currentMapContext=null;_walkRequest=null;',
  'bool wasOpen = IsOpen; '
  'ResetNpcMarkerLayer();_currentMapContext=null;_portalDetailOrigin=null;_walkRequest=null;'),
 ('    private void SelectDetail(uint id, string? detailQuery)\n',
  '    private void SelectDetail(uint id, string? detailQuery,uint? portalOrigin=null)\n'),
 ('        string search = _search?.Text ?? ""; bool compact=CompactLayout; _state.RefreshView(); '
  'ClearWindow();\n',
  '        if(_portalDetailOrigin is{} '
  'origin&&(!ReferenceEquals(origin.Catalog,catalog)||origin.Destination!=_state.SelectedMapId||\n'
  '            '
  'origin.CurrentMap!=_state.CurrentMapId||origin.Epoch!=_state.OwnerEpoch||!ExperimentalMapAllowed(origin.Origin)))\n'
  '            _portalDetailOrigin=null;\n'
  '        string search = _search?.Text ?? ""; bool compact=CompactLayout; _state.RefreshView(); '
  'ClearWindow();\n'),
 ('        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();\n        if (!_state.Select(id)) return;\n',
  '        uint previousMap=_state.SelectedMapId;\n'
  '        if(id!=_state.CurrentMapId)CaptureCurrentMapContext();\n'
  '        if (!_state.Select(id)) return;\n'
  '        _portalDetailOrigin=portalOrigin is uint source&&source==previousMap&&source!=id&&\n'
  '            _state.Catalog is{} sourceCatalog&&sourceCatalog.Find(source) is not '
  'null&&ExperimentalMapAllowed(source)\n'
  '            ?(sourceCatalog,source,id,_state.CurrentMapId,_state.OwnerEpoch):null;\n'),
 ('        header.AddChild(selectedTitle);\n',
  '        header.AddChild(selectedTitle);\n'
  '        if(_portalDetailOrigin is{} origin&&ReferenceEquals(origin.Catalog,catalog)&&\n'
  '            '
  'origin.Destination==selected.Id&&origin.CurrentMap==_state.CurrentMapId&&origin.Epoch==_state.OwnerEpoch&&\n'
  '            ExperimentalMapAllowed(origin.Origin)&&catalog.Find(origin.Origin) is{} originMap)\n'
  '        {\n'
  '            var originContent=_content;\n'
  '            var returnOrigin=new Button{Name="WorldMapReturnPortalOrigin",Text="返回入口图",\n'
  '                CustomMinimumSize=new(0,46),MouseDefaultCursorShape=CursorShape.PointingHand,\n'
  '                SizeFlagsHorizontal=SizeFlags.ShrinkBegin};\n'
  '            returnOrigin.TooltipText=$"NEW：返回入口所在的 {originMap.Name} [{origin.Origin}] '
  '详情，沿用普通选图的缩放和筛选重置；此按钮不移动或传送，也不取消此前动作。";\n'
  '            returnOrigin.Pressed+=()=>\n'
  '            {\n'
  '                if(!Current(generation)||!_detail||_portalDetailOrigin is not{} '
  'currentOrigin||currentOrigin!=origin||\n'
  '                    '
  '!ReferenceEquals(catalog,_state.Catalog)||!ReferenceEquals(_content,originContent)||selected.Id!=_state.SelectedMapId||\n'
  '                    origin.CurrentMap!=_state.CurrentMapId||origin.Epoch!=_state.OwnerEpoch||\n'
  '                    '
  '!GodotObject.IsInstanceValid(originContent)||originContent.IsQueuedForDeletion()||!originContent.IsInsideTree()||!originContent.IsVisibleInTree()||\n'
  '                    '
  '!GodotObject.IsInstanceValid(returnOrigin)||returnOrigin.Disabled||returnOrigin.IsQueuedForDeletion()||\n'
  '                    '
  '!returnOrigin.IsInsideTree()||!returnOrigin.IsVisibleInTree()||!ReferenceEquals(returnOrigin.GetParent(),originContent)||\n'
  '                    '
  '!ExperimentalMapAllowed(selected.Id)||!ExperimentalMapAllowed(origin.Origin)||catalog.Find(origin.Origin) '
  'is null)return;\n'
  '                Select(origin.Origin);\n'
  '            };\n'
  '            originContent.AddChild(returnOrigin);\n'
  '        }\n'),
 ('                Select(portal.TargetMapId);\n',
  '                SelectDetail(portal.TargetMapId,null,selected.Id);\n')]
BASE_SHA = "552ed7470e12cb7c4bddf4a989203831890c65f5b6929971da9e22bb6d4b0913"
CANDIDATE_SHA = "04dd653fbf3cfde54056d58005f7cfbd981248db8f6e41715de9d8e26501a86d"

def check(text, strict=False):
    # Validate the sequential final state by undoing edits in memory, newest first.
    current=text
    for before,after in reversed(CHANGES):
        assert current.count(after)==1, "feature source contract changed"
        current=current.replace(after,before,1)
    assert 'var returnCurrent=Ui.Button("返回本图视图",()=>{if(Current(generation))ReturnCurrentMapContext();});' in text
    assert 'returnCurrent.Name="WorldMapReturnCurrentContext";' in text
    assert 'CompactLayout?"← 地图目录":"← 世界地图"' in text
    assert 'private void Select(uint id) => SelectDetail(id, null);' in text
    assert 'private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;' in text
    assert 'SelectedMapId' in text
    if strict:
        assert hashlib.sha256(text.encode()).hexdigest()==CANDIDATE_SHA, "historical whole-source identity changed"
        assert hashlib.sha256(current.encode()).hexdigest()==BASE_SHA, "historical baseline identity changed"
    return {"source_contract":True,"strict_historical_source":strict,"compiled":False,"native_ui_tested":False}

def negatives(text):
    mutations=[text.replace('currentOrigin!=origin||','',1),
               text.replace('returnOrigin.IsQueuedForDeletion()||','',1),
               text.replace('Select(origin.Origin);','Select(0);',1),
               text.replace('_portalDetailOrigin=null;_walkRequest=null;','_walkRequest=null;',1)]
    for altered in mutations:
        assert altered!=text
        try:check(altered)
        except AssertionError:pass
        else:raise AssertionError("altered feature was accepted")
    return len(mutations)

if __name__=="__main__":
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--repo",type=Path,default=Path(__file__).resolve().parents[2])
    ap.add_argument("--strict-source",action="store_true",help="also require this historical complete View identity")
    args=ap.parse_args()
    source=args.repo/"client/UI/ConfiguredWorldMapView.cs"
    text=source.read_text(encoding="utf-8")
    result=check(text,args.strict_source)
    result["source_mutations_rejected"]=negatives(text)
    print(json.dumps(result,ensure_ascii=False,sort_keys=True,indent=2))
