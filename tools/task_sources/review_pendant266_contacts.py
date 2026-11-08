#!/usr/bin/env python3
"""Exact source closure for GS100 candidates; never a live-contact grant."""
import argparse, hashlib, json, re
from pathlib import Path
from review_pendant266 import build, require

def review(repo, pins, overrides=None):
    source_pins=json.loads(Path(__file__).with_name('pendant266-source-pins.json').read_text())
    base=build({k:(repo/p['path']).read_bytes() for k,p in source_pins.items()},source_pins)
    originals={}
    for key,pin in pins.items():
        data=(overrides or {}).get(key,(repo/pin['path']).read_bytes())
        require(len(data)==pin['bytes'] and hashlib.sha256(data).hexdigest()==pin['sha256'],'contact_source_identity:'+key)
        if 'gitBlob' in pin:
            require(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==pin['gitBlob'],'original_git_blob')
        originals[key]=data.decode('gb18030')
    endpoints={}
    for task,phase,key,sale in [(266,'accept','male',42),(267,'accept','female',34),(266,'finish','ornament',39)]:
        taskrow=next(t for t in base['tasks'] if t['taskId']==task)
        rows=taskrow['contacts'][phase]['gs100CandidatesNotSelected']
        require(len(rows)==1,'exact_gs100_candidate_count')
        npc=rows[0]
        require(npc['script'].replace('\\','/').lstrip('/')==pins[key]['sourcePath'],'region_script_exact_path')
        raw_path=bytes.fromhex(npc['scriptRawHex'])
        require(raw_path.endswith(b'\0') and raw_path[:-1].decode('gb18030')==npc['script'],'region_original_path_bytes')
        match=re.search(r'function main\(\)\s*(.*?)\s*end;', originals[key], re.S)
        require(match is not None and re.fullmatch(r'Sale\('+str(sale)+r'\);?\s*(?:return\s*)?',match.group(1)) is not None,'shop_body_only')
        endpoints[key]={'task':task,'phase':phase,'candidateNotSelected':npc,'scriptProof':pins[key],'mainBody':match.group(1),'saleIndex':sale,'runtimeAdmitted':False}
    other=next(t for t in base['tasks'] if t['taskId']==267)['contacts']['finish']['gs100CandidatesNotSelected']
    require(len(other)==1 and other[0]['originKey']==endpoints['ornament']['candidateNotSelected']['originKey'],'shared_finish_origin')
    talk=originals['globalNpcTalk']
    for anchor in ['if IsNewTaskSystemOpen() ~= 1 then','local targetName = GetTargetNpcName();','local mapId,mapX,mapY = GetWorldPos();','if Map_Information[tonumber(mapId)] ~=1 then','if tGtNpcTable[targetName] == 1 then','ret = tGtNpcMain:npc_main(targetName);','CreateTrigger(4, 3110, 4000);']:
        require(anchor in talk,'global_dispatch_source_anchor')
    require('[100] = 1' in talk,'gs100_allowlist_source')
    head=(repo/source_pins['lua']['path']).read_bytes().decode('gb18030')
    for anchor in ['local script = GetNpcScript(npcId);','SetPlayerScript(script);','SendScript2VM(script,"main()");','tGtNpcMain:LevelGtask(%d)','return 1','return nil']:
        require(anchor in head,'other_business_source_anchor')
    return {'classification':'exact-original-gs100-candidate-script-closure-not-runtime-admission','sourceCommit':base['sourceCommit'],
        'endpoints':endpoints,'globalNpcTalkPin':pins['globalNpcTalk'],
        'verifiedLuaBranches':{'globalMain':'switch -> target name -> world-map allowlist -> name table -> npc_main -> trigger4000',
            'npcMain':'task menu from original active/completion/prerequisite/recipient/route checks; nonempty menu returns nil, empty returns1',
            'explicitOtherBusiness':'GetTargetNpc -> LevelGtask -> GetNpcScript -> SetPlayerScript -> SendScript2VM(main)'},
        'notProved':['native engine callback that invokes global npc_talk.lua before or instead of NPC script',
                    'engine interpretation of returned1/nil and any automatic fallback',
                    'selected exact live contact, reachability or authoritative distance in current runtime',
                    'IsNewTaskSystemOpen, actual prerequisite bitmap and task transaction state'],
        'executionEnabled':False,'automaticOriginSelection':False,'runtimeRestrictionsChanged':False}

def main():
    ap=argparse.ArgumentParser();ap.add_argument('repo',type=Path);ap.add_argument('output',type=Path);ap.add_argument('--self-test',action='store_true');args=ap.parse_args()
    pins=json.loads(Path(__file__).with_name('pendant266-contact-pins.json').read_text());result=review(args.repo,pins);checks=1
    if args.self_test:
        for key,pin in pins.items():
            try:review(args.repo,pins,{key:(args.repo/pin['path']).read_bytes()+b'changed'})
            except ValueError:checks+=1
            else:raise AssertionError('accepted source mutation')
        changed=json.loads(json.dumps(pins));changed['male']['sourcePath']=changed['female']['sourcePath']
        try:review(args.repo,changed)
        except ValueError:checks+=1
        else:raise AssertionError('accepted wrong region script binding')
        require(not result['executionEnabled'] and not result['automaticOriginSelection'],'no_authority');checks+=1
    args.output.parent.mkdir(parents=True,exist_ok=True);args.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(f'PASS {checks} exact candidate/script checks; three original shops, explicit Lua other-business branch; native hook unproved')
if __name__=='__main__':main()
