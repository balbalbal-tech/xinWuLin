"""Pure report/log oracle. Does not establish native execution, PE identity or cleanup.
Actual runtime acceptance must ALSO require the pinned contract, raw/loaded identities,
exact engine exit and independent PID/start/lock cleanup. Synthetic tests are not UI.
"""
import json, math
from pathlib import Path
WAIT='伏虎气功：读条计时结束，等待服务器阶段确认。'
CONTEXT='当前目标：受控目标。'
WARNING='combat_response_waiting_for_completion'
AFFIRM='本技能：点击提交一次施放。'
DENY='本技能当前不可提交'
SCOPE='ACTUAL_FUHU_HELPER_GAMEUI_CONTROLLED_SNAPSHOT_HEADLESS_ROOT'
ROUTE=['motion','motion','down','up','motion','motion']
PHASES=['waiting','active_or_zero','active_or_zero','controlled_not_ready_warning','controlled_RootChant','waiting_again','ended_snapshot','waiting_before_reset','replacement']
STATES=[(False,7,55,633,0,True,False),(True,7,55,633,1,True,False),(False,7,55,0,0,True,False),(False,7,55,633,0,False,False),(False,7,55,633,0,True,True),(False,7,55,633,0,True,False),(False,0,0,0,0,True,False),(False,7,55,633,0,True,False),(False,0,0,0,0,True,False)]
WAITS=[True,False,False,False,False,True,False,True,False]
AWAITING=[True,False,False,True,True,True,False,True,False]
def unwrap(s):return s.replace('\r','').replace('\n','')
def finite(n):return type(n) in (int,float) and math.isfinite(n)
def business(report):
    cases=json.loads((Path(__file__).parent/'CASES.json').read_text())
    labels=[s for g in cases['groups'] for s in g['labels']]
    assert set(report)=={'scope','cases','checks','mousePairs','casts','projections','visibleEvidence','hiddenEvidence','hoverProofs','inputRoute','actualStagePackets','actualClock','actualRootChant','fullMain','serverAdmission','persistence'}
    assert report['scope']==SCOPE and type(report['cases']) is int and report['cases']==3 and report['checks']==labels
    assert type(report['mousePairs']) is int and report['mousePairs']==1 and report['casts']==[]
    for k in ['actualStagePackets','actualClock','actualRootChant','fullMain','serverAdmission','persistence']:assert report[k] is False
    assert len(report['projections'])==9 and len(report['visibleEvidence'])==8 and len(report['hiddenEvidence'])==1 and len(report['hoverProofs'])==4
    for i,p in enumerate(report['projections']):
        assert set(p)=={'phase','Active','CastSerial','CastInstance','DurationMs','RemainingMs','actualAwaitingStage','controlledReady','controlledRootChant','suppliedLearned','context','actualHelperText','slotText'}
        assert p['phase']==PHASES[i]
        for k in ['Active','actualAwaitingStage','controlledReady','controlledRootChant']:assert type(p[k]) is bool
        for k in ['CastSerial','CastInstance','DurationMs','RemainingMs']:assert type(p[k]) is int
        assert tuple(p[k] for k in ['Active','CastSerial','CastInstance','DurationMs','RemainingMs','controlledReady','controlledRootChant'])==STATES[i]
        assert p['actualAwaitingStage']==AWAITING[i]
        assert p['suppliedLearned'] is None if i==3 else type(p['suppliedLearned']) is int and p['suppliedLearned']==1
        context=WARNING if i==3 else '新受控owner。' if i==8 else CONTEXT
        assert p['context']==context and p['actualHelperText']==('\n'+WAIT if WAITS[i] else '')
        # Not-ready returns before ObserveSlot. Retained hidden text is NOT error UI.
        if i==3: assert p['slotText']==report['projections'][2]['slotText']
        else: assert context in p['slotText'] and (WAIT in p['slotText'])==WAITS[i] and AFFIRM not in p['slotText'] and DENY in p['slotText']
    for v,i in zip(report['visibleEvidence'],[0,1,2,4,5,6,7,8]):
        p=report['projections'][i]
        assert set(v)=={'projection','expectedWait','contains','slot','displayed','fullGlyphCount','fontSize','panelX','panelY','panelWidth','panelHeight','currentButton','exactHover','completeGlyphGeometryChecked'}
        assert type(v['projection']) is int and v['projection']==i+1 and type(v['expectedWait']) is bool and v['expectedWait']==WAITS[i]
        assert v['contains']==('新受控owner。' if i==8 else None)
        assert v['slot']==p['slotText'] and unwrap(v['displayed'])==unwrap(v['slot'])
        assert (WAIT in unwrap(v['displayed']))==WAITS[i] and AFFIRM not in v['displayed']
        assert type(v['fullGlyphCount']) is int and v['fullGlyphCount']==sum(not c.isspace() for c in v['displayed'])>0
        assert type(v['fontSize']) is int and v['fontSize']>=12 and type(v['currentButton']) is int and v['currentButton']>0
        assert v['exactHover'] is True and v['completeGlyphGeometryChecked'] is True
        for k in ['panelX','panelY','panelWidth','panelHeight']:assert finite(v[k])
        assert v['panelWidth']>0 and v['panelHeight']>0 and 0<=v['panelX']<=1440-v['panelWidth'] and 0<=v['panelY']<=900-v['panelHeight']
    h=report['hiddenEvidence'][0]
    assert set(h)=={'projection','hudVisible','buttonVisible','hintVisible','castableCount','castCount','retainedSlotText'}
    assert type(h['projection']) is int and h['projection']==4
    assert h['hudVisible'] is h['buttonVisible'] is h['hintVisible'] is False
    assert type(h['castableCount']) is type(h['castCount']) is int and h['castableCount']==h['castCount']==0
    assert h['retainedSlotText']==report['projections'][3]['slotText']
    assert len({v['currentButton'] for v in report['visibleEvidence'][:7]})==1
    assert report['visibleEvidence'][7]['currentButton']!=report['visibleEvidence'][0]['currentButton']
    route=report['inputRoute'];assert set(route)=={'api','osInput','submitted','observed'} and route['api']=='Input.ParseInputEvent' and route['osInput'] is False
    assert route['submitted']==route['observed'] and len(route['submitted'])==6
    last=None
    for row,kind in zip(route['submitted'],ROUTE):
        assert set(row)=={'Kind','X','Y','GlobalX','GlobalY','WindowId','Button','Pressed'} and type(row['Pressed']) is bool
        assert type(row['WindowId']) is int and row['WindowId']>=0 and type(row['Button']) is int
        assert all(finite(row[k]) for k in ['X','Y','GlobalX','GlobalY']) and row['X']==row['GlobalX'] and row['Y']==row['GlobalY']
        assert 0<=row['X']<1440 and 0<=row['Y']<900
        actual='motion' if row['Kind']=='motion' else 'down' if row['Pressed'] else 'up'
        assert actual==kind and row['Kind']==('motion' if kind=='motion' else 'button')
        if kind=='motion':assert row['Button']==0 and row['Pressed'] is False;last=(row['X'],row['Y'])
        else:assert row['Button']==1 and (row['X'],row['Y'])==last
    assert len({x['WindowId'] for x in route['submitted']})==1
    for h,count in zip(report['hoverProofs'],[1,2,5,6]):
        assert set(h)=={'target','targetId','roleId','viewport','hintViewport','rootWindow','windowId','submittedCount','observedCount','x','y','mouseX','mouseY'}
        assert h['target'].endswith('/MobileCombatCast46') and h['roleId']=='1412776099439374'
        for k in ['targetId','viewport','hintViewport','rootWindow']:assert type(h[k]) is int and h[k]>0
        assert h['viewport']==h['hintViewport']==h['rootWindow'] and h['submittedCount']==h['observedCount']==count
        e=route['submitted'][count-1];assert h['windowId']==e['WindowId'] and h['x']==h['mouseX']==e['X'] and h['y']==h['mouseY']==e['Y']
    assert len({h['rootWindow'] for h in report['hoverProofs']})==1
    assert report['hoverProofs'][0]['targetId']==report['hoverProofs'][1]['targetId']==report['hoverProofs'][2]['targetId']==report['visibleEvidence'][0]['currentButton']
    assert report['hoverProofs'][3]['targetId']==report['visibleEvidence'][7]['currentButton']
    return {'scope':'REPORT_SCHEMA_AND_EXPECTATIONS_ONLY_NOT_NATIVE_PASS','groups':3,'checks':12,'mousePairs':1,'projections':9,'visible':8,'hidden':1,'route_events':6}
def logs(stdout,engine):
    import runpy
    expected=json.loads((Path(__file__).parent/'CASES.json').read_text())['ordered_log']
    return runpy.run_path(str(Path(__file__).parent/'strict_logs.py'))['dual'](stdout,engine,expected)
