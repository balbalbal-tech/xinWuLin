"""Whole-file/whole-line lexer: no prefix filtering and no engine execution."""
import json,math
from pathlib import Path

BOOLS={'identityFinalTransform','identityScreenTransform','exactHover','pointerInside','hintEligible','sameOwnerSnapshot','dirty','fits','applicationFocused','windowFocused','panelVisible','panelVisibleInTree'}
INTS={'processFrame','viewportInstance','hintViewportInstance','sourceInstance','sourceNodeCount','targetInstance','hintInstance','panelInstance','fontSize','submittedCount','observedCount','resizeSignalCount'}
TEXTS={'label','phase','viewportType','sourcePath','target','displayed','raw'}
VECTORS={'rootSize':2,'viewport':4,'targetRect':4,'mouse':2,'trackedViewport':2,'panelRect':4}
KEYS=BOOLS|INTS|TEXTS|set(VECTORS)|{'hovered','elapsed','delay','textProof'}
PROOF={'ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches','FontSize','LabelRect','nonWhitespaceGlyphs'}
LABELS=['original_open','shrink_resized_before_observe','shrink_observed_stationary','shrink_current_denial','restore_resized_before_observe','restore_observed_stationary','restore_current_denial','before_retirement']
COUNTS=[1,1,1,2,9,9,10,16]
SIZES=[[1440,900],[960,540],[960,540],[960,540],[1440,900],[1440,900],[1440,900],[1440,900]]
PHASES=['setup','shrink','shrink','shrink','restore','restore','restore','restore']
RAW='快捷6 · 大须弥掌 · 1级\n公共状态（不代表各技能可提交）：\n当前目标：resize受控目标。\nNEW练习资源 Gas：1/10（受控显示输入）\nNEW大须弥窗口未确认或已关闭。\n本技能当前不可提交；请等待服务器状态并满足现有施放条件。'

def need(ok,msg):
    if not ok:raise AssertionError(msg)
def number(x):return type(x)in(int,float) and math.isfinite(x)
def vec(x,n):return type(x)is list and len(x)==n and all(number(v) for v in x)
def pairs(items):
    result={}
    for k,v in items:need(k not in result,'duplicate JSON key');result[k]=v
    return result
def loads(s):return json.loads(s,object_pairs_hook=pairs,parse_constant=lambda x:(_ for _ in ()).throw(ValueError('nonfinite JSON '+x)))
def observation(row,index):
    need(type(row)is dict and set(row)==KEYS,'exact observation keys')
    need(all(type(row[k])is bool for k in BOOLS),'observation bool type')
    need(all(type(row[k])is int and row[k]>=0 for k in INTS),'observation int type')
    need(all(type(row[k])is str for k in TEXTS),'observation string type')
    need(all(vec(row[k],n)for k,n in VECTORS.items()),'observation finite vectors')
    need(row['hovered']is None or type(row['hovered'])is str,'hovered type')
    need(number(row['elapsed']) and row['elapsed']>=0 and row['delay']==0 and type(row['delay'])is not bool,'timer data')
    need(row['label']==LABELS[index] and row['phase']==PHASES[index],'exact observation position/phase')
    need(row['rootSize']==SIZES[index] and row['viewport']==[0,0,*SIZES[index]] and row['trackedViewport']==SIZES[index],'actual resized dimensions')
    need(row['viewportType']=='Window' and row['viewportInstance']==row['hintViewportInstance']>0,'same root/hint viewport')
    need(row['identityFinalTransform'] and row['identityScreenTransform'],'identity input coordinate transform')
    need(row['sourcePath']=='Assets/Resources/MainWindow.prefab' and row['sourceNodeCount']==1085,'original prefab identity')
    need(row['target'].endswith('/MobileCombatCast41') and row['sameOwnerSnapshot'],'exact current41 identity/snapshot')
    need(row['submittedCount']==row['observedCount']==COUNTS[index],'observation event correlation')
    need(row['raw']==RAW and row['fontSize']>0 and row['resizeSignalCount']<=8,'exact currentraw/font/signal bound')
    need(all(row[k]>0 for k in ['sourceInstance','targetInstance','hintInstance','panelInstance']),'positive owned identities')
    need(row['applicationFocused'] and row['windowFocused'],'observed focus gate, no forcedfocus')
    proof=row['textProof'];needed=row['panelVisible'] and row['fits']
    need((proof is not None)==needed,'proof iff visible fitting branch')
    if proof is not None:
        need(type(proof)is dict and set(proof)==PROOF,'exact textproof summary')
        need(all(type(proof[k])is bool for k in ['ExactCurrentText','FullLabelLines','AllGlyphsBounded','FontMatches']),'proof bool types')
        need(type(proof['FontSize'])is int and proof['FontSize']==row['fontSize'],'proof font consistency')
        need(type(proof['nonWhitespaceGlyphs'])is int and 0<proof['nonWhitespaceGlyphs']<=1024 and vec(proof['LabelRect'],4),'glyph count/label bounds')
    return row

def one_log(data,contract):
    need(type(data)is bytes and len(data)<=65536 and data.endswith(b'\n'),'bounded terminated complete log')
    text=data.decode('utf-8','strict');need('\r' not in text and '\ufeff' not in text,'LF only/no BOM')
    lines=text.split('\n')[:-1];sequence=contract['sequence'];need(len(lines)==len(sequence)==28,'exact whole-file linecount')
    records=[];obs_bytes=0
    for index,(line,expected)in enumerate(zip(lines,sequence)):
        if expected['kind']!='observation':need(line==expected['text'],'unrecognized or reordered full line '+str(index))
        else:
            prefix=contract['observation_prefix'];need(line.startswith(prefix),'exact observation slot prefix')
            size=len(line.encode('utf-8'))+1;obs_bytes+=size
            need(size<=contract['observation_line_cap_including_prefix_newline'] and obs_bytes<=contract['observation_bytes_per_log'],'complete observation bytecaps')
            row=observation(loads(line[len(prefix):]),len(records));need(row['label']==expected['label'],'ordered observation label');records.append(row)
    need(len(records)==8,'observation count')
    return {'records':records,'line_count':len(lines),'nonempty_lines':sum(x!=''for x in lines),'complete_bytes':len(data),'observation_bytes':obs_bytes}

def dual_logs(a,b,contract):
    need(len(a)+len(b)<=contract['combined_dual_log_cap']==65536,'combined complete logs cap')
    left=one_log(a,contract);right=one_log(b,contract)
    need(left['records']==right['records'],'dual-log observation equality')
    return {'records':left['records'],'lines_per_log':28,'nonempty_lines_per_log':27,'combined_complete_log_bytes':len(a)+len(b),'all_lines_lexed':True,'business_checks':14,'cases':2,'mouse_pairs_intended_not_yet_report_verified':4}
