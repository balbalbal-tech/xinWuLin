"""Independent scalar/geometry/glyph report checks. No font renderer or UI launch."""
import collections,math,runpy
from pathlib import Path
L=runpy.run_path(str(Path(__file__).parent/'strict_logs.py'))
need=L['need'];number=L['number'];vec=L['vec'];LABELS=L['LABELS'];COUNTS=L['COUNTS'];SIZES=L['SIZES'];RAW=L['RAW']
FIELDS={'Kind','X','Y','GlobalX','GlobalY','WindowId','Button','Pressed'}
ORDER=['motion','motion','motion','down','up','motion','down','up','motion','motion','motion','down','up','motion','down','up']

def rect(r):return vec(r,4) and r[2]>0 and r[3]>0
def within(outer,inner,margin=0):return rect(outer) and rect(inner) and inner[0]>=outer[0]+margin and inner[1]>=outer[1]+margin and inner[0]+inner[2]<=outer[0]+outer[2]-margin and inner[1]+inner[3]<=outer[1]+outer[3]-margin

def route_check(route,records):
    need(type(route)is dict and set(route)=={'api','osInput','submitted','observed'} and route['api']=='Input.ParseInputEvent' and route['osInput']is False,'route header')
    for name in ['submitted','observed']:
        rows=route[name];need(type(rows)is list and len(rows)==16,'16 selected-field inputs');last=None
        for i,row in enumerate(rows):
            need(type(row)is dict and set(row)==FIELDS,'exact selected fields')
            need(type(row['Kind'])is str and row['Kind']in('motion','button') and type(row['Pressed'])is bool,'kind/pressed')
            need(type(row['WindowId'])is int and 0<=row['WindowId']<=9223372036854775807 and type(row['Button'])is int,'longwindow/button')
            need(all(number(row[k])for k in ['X','Y','GlobalX','GlobalY']),'coordinates')
            size=[1440,900]if i==0 or i>=9 else [960,540]
            need(0<=row['X']<size[0] and 0<=row['Y']<size[1] and row['X']==row['GlobalX'] and row['Y']==row['GlobalY'],'actual phase coordinates')
            kind='motion'if row['Kind']=='motion'else 'down'if row['Pressed']else'up';need(kind==ORDER[i],'exact inputorder')
            if kind=='motion':need(row['Button']==0 and not row['Pressed'],'motion button');last=[row['X'],row['Y']]
            else:need(row['Button']==1 and [row['X'],row['Y']]==last,'button coordinatepair')
        need(len({x['WindowId']for x in rows})==1,'one rootwindow id')
    need(route['submitted']==route['observed'],'all listed scalar fields equal, not objectmemory')
    for r,count in zip(records,COUNTS):
        event=route['submitted'][count-1];need(r['mouse']==[event['X'],event['Y']],'current mouse matches latest submitted position')
    need(records[1]['mouse']==records[2]['mouse']==records[0]['mouse'],'shrink stationary no input')
    need(records[4]['mouse']==records[5]['mouse'],'restore stationary no input')
    return {'events':16,'motions':8,'button_events':8,'mouse_pairs':4,'fields':sorted(FIELDS),'object_identity_compared':False}

def normalize_relation(raw,display):
    raw=raw.replace('\r\n','\n').replace('\r','\n')
    if raw.replace('\n','')!=display.replace('\n',''):return False
    def positions(s):
        n=0;r=[]
        for c in s:
            if c=='\n':r.append(n)
            else:n+=1
        return collections.Counter(r)
    return not (positions(raw)-positions(display))

def validate(report,records,contract):
    need(type(report)is dict and set(report)=={'scope','cases','checks','mousePairs','observations','resizeSignals','visibleTextEvidence','inputRoute','cleanup','old3x16Included','fullMain','fuhuNewUi','auth','persistence'},'exact report shape')
    need(report['scope']==contract['business_result_scope'] and type(report['cases'])is int and report['cases']==2,'new reportscope/cases')
    need(report['checks']==contract['expected']['checks'] and type(report['mousePairs'])is int and report['mousePairs']==4,'14checks4pairs')
    need(all(report[x]is False for x in ['old3x16Included','fullMain','fuhuNewUi','auth','persistence']),'scope exclusions')
    need(report['observations']==records,'full logs equal report observations')
    for key in ['viewportInstance','hintViewportInstance','sourceInstance','targetInstance','hintInstance','panelInstance','target']:
        need(len({r[key]for r in records})==1,'same current identity across resize:'+key)
    need(all(records[i]['processFrame']<=records[i+1]['processFrame']for i in range(7)),'monotonic observationframes')
    route=route_check(report['inputRoute'],records)
    # No source/oracle weakening: actual target geometry must move after each real resize/reprojection.
    for previous,current in [(records[0],records[2]),(records[3],records[5])]:
        need(previous['targetRect']!=current['targetRect'] and within(current['viewport'],current['targetRect']),'current moved target fully insideviewport')
    for i in [0,3,6]:
        need(records[i]['exactHover'] and records[i]['pointerInside'] and records[i]['hintEligible'],'current exact hover/pointer')
    for i in [0,6]:need(records[i]['panelVisible'] and records[i]['fits'] and records[i]['panelVisibleInTree'],'initial AND restored visible, never hidden-pass')
    # Intermediate before-Observe observations1/4 are evidence, not an assumed notification-order oracle.
    for i in [0,2,3,5,6]:
        r=records[i]
        if not r['hintEligible']:need(not r['panelVisible'],'ineligible checked hint hidden')
        elif not r['fits']:need(not r['panelVisible'] and r['displayed']=='','genuine nofit hidden/empty')
        else:
            need(r['panelVisible'] and r['panelVisibleInTree'] and within(r['viewport'],r['panelRect'],7.5),'visible checked panel bounded')
            proof=r['textProof'];need(proof is not None and all(proof[k]for k in ['ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches']),'visible checked complete text/glyph proof')
            need('本技能当前不可提交'in r['displayed'] and '本技能：点击提交一次施放。'not in r['displayed'],'current denial, no falseaffirmation')
    signals=report['resizeSignals'];need(type(signals)is list and 2<=len(signals)<=8,'bounded resize signals')
    for row in signals:
        need(type(row)is dict and set(row)=={'phase','processFrame','size','viewport'},'signal exact fields')
        need(row['phase']in['shrink','restore'] and type(row['processFrame'])is int and row['processFrame']>=0 and vec(row['size'],2) and rect(row['viewport']),'signal scalar shapes')
    need([r['phase']for r in signals]==sorted([r['phase']for r in signals],key=lambda x:0 if x=='shrink'else 1) and {r['phase']for r in signals}=={'shrink','restore'},'both resize phases observed')
    need(records[0]['resizeSignalCount']==0 and 0<records[1]['resizeSignalCount']<=records[3]['resizeSignalCount']<records[4]['resizeSignalCount']<=len(signals),'correlated resize signalcounts')
    need(all(records[i]['resizeSignalCount']<=records[i+1]['resizeSignalCount']for i in range(7)) and records[-1]['resizeSignalCount']==len(signals),'passive signalcount monotonic')
    proofs=report['visibleTextEvidence'];need(type(proofs)is list and len(proofs)<=8,'bounded full visibleproof list')
    needed=[r for r in records if r['panelVisible']and r['fits']];need([x['label']for x in proofs]==[x['label']for x in needed],'proof iff visible/fits, exact order')
    glyph_count=0
    for proof,row in zip(proofs,needed):
        need(type(proof)is dict and set(proof)=={'label','CurrentRaw','ExpectedDisplay','Displayed','ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches','FontSize','LabelRect','glyphRects'},'complete visibleproof keys')
        need(proof['CurrentRaw']==row['raw']==RAW and proof['Displayed']==row['displayed'],'proof binds actual current/display')
        expected=proof['ExpectedDisplay'];need(type(expected)is str and len(expected)<=1024 and normalize_relation(RAW,expected),'wrap normalization preserves full current text/newlines')
        need(type(proof['ExactCurrentText'])is bool and proof['ExactCurrentText']==(proof['Displayed']==expected),'exact text bool matches equality')
        for key in ['ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches','FontSize','LabelRect']:need(proof[key]==row['textProof'][key],'proofsummary equality')
        need(all(type(proof[k])is bool for k in ['ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches']),'full proof bools')
        text=proof['Displayed'];need(len(text)<=1024 and all(ord(c)<=65535 and not 0xd800<=ord(c)<=0xdfff for c in text),'explicit BMP index scope')
        glyphs=proof['glyphRects'];indices=[i for i,c in enumerate(text)if not c.isspace()]
        need(type(glyphs)is list and len(glyphs)==len(indices)==row['textProof']['nonWhitespaceGlyphs']>0,'every nonwhitespace glyph, no omissions')
        bounded=within(row['panelRect'],proof['LabelRect']) and within(row['viewport'],proof['LabelRect'])
        for g,i in zip(glyphs,indices):
            need(vec(g,6) and g[0]==i and g[1]==ord(text[i]),'glyph index/codepoint exact')
            bounded=bounded and within(proof['LabelRect'],g[2:]) and within(row['panelRect'],g[2:]) and within(row['viewport'],g[2:])
        need(proof['AllGlyphsBounded']==bounded,'computed complete containment matches flag');glyph_count+=len(glyphs)
    clean=report['cleanup'];need(type(clean)is dict and set(clean)=={'inputUnsubscribed','resizeUnsubscribed','uiFreed','observedSourceButtonHintFreed','blanketResourceReleaseClaim'},'cleanup exactkeys')
    need(all(clean[k]is True for k in ['inputUnsubscribed','resizeUnsubscribed','uiFreed','observedSourceButtonHintFreed'])and clean['blanketResourceReleaseClaim']is False,'local cleanup scope')
    return {'cases':2,'checks':14,'mouse_pairs':4,'observations':8,'selected_field_route':route,'visible_text_proofs':len(proofs),'nonwhitespace_glyph_rects_checked':glyph_count,'restored_current_visible_required':True,'renderer_pixels_or_all_resources_proven':False}
