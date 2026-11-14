#!/usr/bin/env python3
"""Narrow source contract; does not execute C# or Godot."""
from pathlib import Path
import argparse

def check(text):
    start = text.index('    private void SelectDetail(')
    end = text.index('    private void BuildWorld()', start)
    method = text[start:end]
    reset = '_portalNearOrigin=null;'
    assert method.count(reset) == 1
    assert method.index('if (!_state.Select(id)) return;') < method.index(reset)
    assert method.index(reset) < method.index('BuildWindow();')
    assert 'SelectDetail(portal.TargetMapId,null,selected.Id);' in text
    assert 'Select(origin.Origin);' in text
    assert 'private void Select(uint id) => SelectDetail(id, null);' in text
    assert '_portalNearOrigin=(selected.Id,_state.OwnerEpoch,x,z);_state.RefreshView();BuildWindow(sortDraft);' in text

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--repo', type=Path, default=Path(__file__).resolve().parents[2])
    args = parser.parse_args()
    text = (args.repo/'client/UI/ConfiguredWorldMapView.cs').read_text()
    check(text)
    altered = text.replace('        _portalNearOrigin=null;\n        ResetNpcMarkerLayer();', '        ResetNpcMarkerLayer();', 1)
    assert altered != text
    try:
        check(altered)
    except AssertionError:
        pass
    else:
        raise AssertionError('missing reset accepted')
    print('PASS: successful selection clears stale sort; removed-reset negative rejected. Source-only; C#/native not run.')
