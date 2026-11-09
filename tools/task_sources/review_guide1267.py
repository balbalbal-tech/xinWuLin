#!/usr/bin/env python3
"""Review-only extraction. Does not create a deployment, target or task authority."""
import argparse, copy, gzip, hashlib, json, importlib.util, sys
from pathlib import Path

IDS = (1267, 1268, 1269)
def require(ok, reason):
    if not ok: raise ValueError(reason)
def canonical(value):
    return json.dumps(value, ensure_ascii=False, sort_keys=True, separators=(',', ':')).encode()
def extract(catalog):
    rows = []
    for index, quest_id in enumerate(IDS):
        matches = [(n, c) for n in catalog['npcs'] for c in n['choices']
                   if c['kind'] == 'Quest' and c['sourceId'] == quest_id]
        require(len(matches) == 2 and {c['role'] for _, c in matches} == {'publisher', 'verifier'}, 'exact source roles')
        by_role = {c['role']: (n, c) for n, c in matches}
        npc, choice = by_role['publisher']; verifier, other = by_role['verifier']
        q = choice['sourceFields']
        require(q == other['sourceFields'], 'publisher verifier source equality')
        require(q['questTypeID'] == quest_id and q['questReqCareer'] == 0 and q['questReqMinLv'] == 3, 'public level3 source')
        require(q['questReqQuests'] == (None if index == 0 else [quest_id - 1]), 'exact prerequisite chain')
        require(q['questReqSect'] == q['questReqCamp'] == q['questReqGender'] == 0, 'no source faction gate')
        require(npc['mapId'] == verifier['mapId'] == 1 and npc['spawnId'] == 13548-index and verifier['spawnId'] == 13547-index, 'exact source NPC chain')
        require(q['questPublisher'] == {'objType': 2, 'objID': npc['spawnId']} and q['questVerifier'] == {'objType': 2, 'objID': verifier['spawnId']}, 'NPC role source binding')
        require(q['questConditions'] == [{'conditionType': 8, 'conditionIds': [8-index], 'conditionNum': 1, 'conditionArgs': [1], 'conditionFlags': [True, False], 'forNavInfo': {'objType': 1, 'objID': 8-index}}], 'exact Guide source fields')
        require(q['questRewardCheques'] == [{'chequeType': 1, 'chequeValue': 650, 'isExtra': False, 'chance': 0.0}] and q['questRewardItems'] is None, 'exact raw650 reward, chance retained')
        for item in [q['questReqExtra'], q['questInitExtra'], q['questRewardExtra'], *q['questScripts']]:
            require(item == {'scriptIDs': None, 'scriptArgs': None}, 'no scripted action inferred')
        groups = [g for g in choice['dialogueGroups'] if g['timing'] == 'before' and g['phase'] == 'Accept' and g['index'] == 0]
        require(len(groups) == 1, 'one acceptance source group'); group = groups[0]
        require(group['groupId'] == quest_id*1000+100 and group['status'] == 'PRESENT', 'present exact dialogue group')
        require(len(group['lines']) == (4, 2, 1)[index], 'exact page count')
        for i, line in enumerate(group['lines']):
            require(line['dialogueId'] == group['groupId']+i and (line['type'], line['who'], line['keep'], line['param']) == (0,0,0,0), 'contiguous ordinary source pages')
            require(line['textSource']['status'] == 'PRESENT' and line['text'], 'source text present')
            require(hashlib.sha256(line['text'].encode()).hexdigest() == line['textSource']['sha256'], 'dialogue text hash')
        def contact(n):
            return {key: n[key] for key in ('entityId','spawnId','prototypeId','mapId','name','sourceRecordSha256','sourcePosition')}
        rows.append({'questId':quest_id,'title':choice['label'],'titleSource':choice['labelSource'],
                     'sourceFields':q,'sourceFieldsCanonicalSha256':hashlib.sha256(canonical(q)).hexdigest(),
                     'publisher':contact(npc),'verifier':contact(verifier),'acceptanceDialogue':group,
                     'landmarkId':8-index,'landmarkCoordinatesVerified':False})
    return {'status':'review-only-not-runtime-deployment','worlddbSha256':catalog['worlddbSha256'],
            'sourceRevision':catalog['sourceRevision'],'tasks':rows,
            'unresolved':['authoritative landmark8/7/6 coordinates','runtime integration and profile/source admission','original reward chance and full GS parity'],
            'executionEnabled':False}
def landmarks(world):
    require(hashlib.sha256(world).hexdigest() == '53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7', 'original worlddb hash')
    decoder_path=Path(__file__).resolve().parents[1]/'decode_unity_worlddb.py'
    spec=importlib.util.spec_from_file_location('task_landmark_decoder',decoder_path)
    decoder=importlib.util.module_from_spec(spec);sys.modules[spec.name]=decoder;spec.loader.exec_module(decoder)
    block=next(b for b in decoder.indexed_blocks(world) if b['name']=='landmark_point')
    raw,compression=decoder.decompress(block['data'],'landmark_point')
    require(hashlib.sha256(raw).hexdigest()=='b54b572938465e8242444a992cda885c7f4710df590707a1430cd49a4ee9c298','previously audited landmark table hash')
    reader=decoder.Reader(raw,'landmark_point');count=reader.uint7();rows={}
    require(count==81,'exact81 landmarks')
    for _ in range(count):
        start=reader.pos
        row={'Id':reader.primitive('uint'),'name':reader.primitive('string'),'map_id':reader.primitive('uint'),'map_type':reader.primitive('uint'),'x':reader.primitive('float'),'y':reader.primitive('float'),'z':reader.primitive('float')}
        require(row['Id'] not in rows,'unique landmark IDs')
        rows[row['Id']]={'row':row,'originalBinaryRowSha256':hashlib.sha256(raw[start:reader.pos]).hexdigest(),'canonicalDecodedRowSha256':hashlib.sha256(canonical(row)).hexdigest()}
    reader.eof()
    return rows,{'table':'landmark_point','decodedRows':count,'unreadBytes':reader.remaining,'decodedSha256':hashlib.sha256(raw).hexdigest(),'compression':compression,'layoutReference':'tools/Quest1203IndependentReview/audit_source.py','decoderSha256':hashlib.sha256(decoder_path.read_bytes()).hexdigest()}
def main():
    p=argparse.ArgumentParser();p.add_argument('catalog');p.add_argument('output');p.add_argument('--self-test',action='store_true');p.add_argument('--worlddb',required=True);a=p.parse_args()
    raw=Path(a.catalog).read_bytes();catalog=json.loads(gzip.decompress(raw));result=extract(catalog)
    result['inputGzipSha256']=hashlib.sha256(raw).hexdigest()
    world=Path(a.worlddb).read_bytes();points,proof=landmarks(world)
    require(hashlib.sha256(world).hexdigest()==catalog['worlddbSha256'],'same original source worlddb')
    result['landmarkTableProof']=proof
    for task in result['tasks']:
        point=points[task['landmarkId']];require(point['row']['map_id']==1 and point['row']['map_type']==1,'source landmark map1/type1')
        task['landmarkCoordinatesVerified']=True;task['landmarkSource']=point
    result['unresolved'].remove('authoritative landmark8/7/6 coordinates')
    result['unresolved'].append('runtime reachability and original Guide completion semantics')
    checks=1
    if a.self_test:
        try:landmarks(world+b'changed')
        except ValueError:checks+=1
        else:raise AssertionError('foreign worlddb accepted')
        # Independent mutations of supplied source are rejected; no game state used.
        for field, value in [('questReqCareer',4),('questReqMinLv',1),('questReqQuests',[1206]),('questRewardItems',[])]:
            changed=copy.deepcopy(catalog)
            for n in changed['npcs']:
                for c in n['choices']:
                    if c['kind']=='Quest' and c['sourceId']==1267:c['sourceFields'][field]=value
            try:extract(changed)
            except ValueError:checks+=1
            else:raise AssertionError('mutation accepted: '+field)
        changed=copy.deepcopy(catalog)
        for n in changed['npcs']:
            for c in n['choices']:
                if c['kind']=='Quest' and c['sourceId']==1267 and c['role']=='publisher':
                    next(g for g in c['dialogueGroups'] if g['timing']=='before' and g['index']==0)['lines'][0]['text']+='changed'
        try:extract(changed)
        except ValueError:checks+=1
        else:raise AssertionError('corrupt source text accepted')
    Path(a.output).write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n')
    print(f'PASS {checks} source extraction/negative checks; 3 tasks, 7 source pages; runtime execution disabled')
if __name__=='__main__':main()
