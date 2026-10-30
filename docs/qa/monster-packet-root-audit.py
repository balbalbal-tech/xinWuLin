import pathlib,json,hashlib,collections,math
B=pathlib.Path('recovery-2350');P=B/'server/monster-pose-packet-trace';R=P/'live2/aggregate';O=B/'store/monster-packet-audit';H=lambda b:hashlib.sha256(b).hexdigest();m=json.loads((R/'combat-quest.profile.json').read_text());ss=[];hashes=[];prev='0'*64
for i,c in enumerate(sorted(R.glob('commit-*.json'))):
 cb=c.read_bytes();v=json.loads(cb);assert v['sequence']==i and v['previousCommitSha256']==prev
 if i==0:assert H(cb)==m['genesisCommitSha256']
 raw=(R/v['aggregateFile']).read_bytes();assert H(raw)==v['aggregateSha256'];s=json.loads(raw);assert s['storeRevision']==i and s['schemaVersion']==12
 for h in s['mapHashes'].values():assert H((R/('map-'+h+'.json')).read_bytes())==h
 assert s['questSnapshot']['experience']==0 and s['inventory']=={}
 ss.append(s);hashes.append(H(raw));prev=H(cb)
trace=json.loads((P/'live2/pose-packet-trace.redacted.json').read_text());packets=trace['Packets'];assert [p['Ordinal'] for p in packets]==sorted(set(p['Ordinal'] for p in packets))
assert [p['RelativeMilliseconds'] for p in packets]==sorted(p['RelativeMilliseconds'] for p in packets)
health={};partial={};baseline={};delta=[];life=[];fulls=0;pendingFull=[];lastFull=[]
for p in packets:
 op=p['Opcode'];v=p['Payload'];assert op in (63029,63057,63003,63056,63030)
 if op==63029:
  k=(v['mapEpoch'],v['combatRevision'],v['checkpoint']);pages=partial.setdefault(k,{})
  pages[v['page']]=v
  if len(pages)==v['pages']:
   rows=[r for i in range(v['pages']) for r in pages[i]['rows']];assert len(rows)==v['totalRows'];health[k]={r['entityId']:r for r in rows}
 if op==63057:
  k=(v['mapEpoch'],v['combatRevision'],v['checkpoint']);assert k in health
  for row in v['rows']:
   hp=health[k][row['entityId']]
   assert all(row[z]==hp[z] for z in ('generation','lifeId','targetRevision'))
   assert not row['moving'] or hp['hp']>0
  scope=(v['connectionGeneration'],v['mapEpoch'],v['instanceId'])
  if v['full']:
   assert v['basePoseRevision']==0
   if v['page']==0:pendingFull=[]
   assert v['page']==len(pendingFull)
   pendingFull.append(v)
   if v['page']==v['pages']-1:
    assert len(pendingFull)==v['pages']
    assert all((z['mapEpoch'],z['poseRevision'],z['checkpoint'])==(v['mapEpoch'],v['poseRevision'],v['checkpoint']) for z in pendingFull)
    lastFull=[row for z in pendingFull for row in z['rows']];assert len(lastFull)==v['total'];pendingFull=[]
    baseline[scope]=v['poseRevision'];fulls+=1
  else:
   assert baseline[scope]==v['basePoseRevision'] and v['poseRevision']>v['basePoseRevision'];baseline[scope]=v['poseRevision']
   candidates=[]
   for s in ss:
    q=s.get('ordinaryPoses');
    if q is None:continue
    if q['instanceId']==v['instanceId'] and q['mapEpoch']==v['mapEpoch'] and q['poseRevision']==v['poseRevision']:
     entries={e['entityId']:e for e in q['entries']}
     if all(row['entityId'] in entries and all(entries[row['entityId']][z]==row[z] for z in ('generation','x','y','z','heading','moving')) for row in v['rows']):candidates.append(s['storeRevision'])
   assert candidates,(p['Ordinal'],v['poseRevision']);at=min(candidates);q0=ss[at-1]['ordinaryPoses'];assert q0['poseRevision']==v['basePoseRevision']
   for row in v['rows']:
    old=next((e for e in q0['entries'] if e['entityId']==row['entityId']),None)
    if old:assert math.hypot(row['x']-old['x'],row['z']-old['z'])<=.400001
   delta.append({'ordinal':p['Ordinal'],'pose':v['poseRevision'],'root':at,'world':v['worldRevision']})
 if op==63056:
  st=v['state'];at=st['storeRevision'];assert hashes[at]==st['aggregateSha256'];pl=ss[at]['playerLife']
  assert pl['hp']==st['hp'] and pl['lifeSequence']==st['lifeSequence'];life.append([p['Ordinal'],at,v['code'],st['hp'],st['lifeSequence']])
assert not pendingFull and fulls==10
finalTarget=next(r for r in lastFull if r['entityId']==trace['Target']);assert finalTarget['generation']==2 and not finalTarget['moving']
finalMap=json.loads((R/('map-'+ss[-1]['mapHashes']['1']+'.json')).read_text());target=next(t for t in finalMap['after']['targets'] if t['identity']['entityId']==trace['Target']);assert target['generation']==2 and target['hp']==100
assert len(ss)==48 and ss[-1]['playerLife']['hp']==75
out={'passed':True,'roots':len(ss),'packetCounts':dict(collections.Counter(p['Opcode'] for p in packets)),'completeFullPoseBatches':fulls,'deltaRootMappings':delta,'lifeRootMappings':life,'scope':'Final run2: all 10 full batches complete, final target generation2 idle/HP100 paired with durable target state. Sanitized actual TCP only. Complete health checkpoints paired before pose pages; exact persisted pose delta rows and Base chain verified, each known prior step <=.400001. Full world revision not assumed equal persisted owner position. No Join/request/token or original nonce reads. No independent nav or inner canonical digest recalculation.'}
(O/'AUDIT.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out))
