import subprocess,hashlib,json,pathlib
c='ff9cb58defe6715dafcc8ad3f86873bf86f8749c'
rows=[('server-business/Online/FieldAi/NewConfiguredMapScopedFieldCombatSession.cs',['c.TargetRevision!=t.TargetRevision','cues.Remove(id)','TryWindupImpact']),('client/Business/New_ConfiguredWorldMain.FieldAiV4.cs',['ReconcileNewFieldAiV4Health(scope,life.Generation,life.TargetRevision,life.Hp>0)','PlayNewFieldAiV4Attack']),('client/World/ActorView.NewFieldAiV4.cs',['_fieldV4TargetRevision!=revision','CancelNewFieldAiV4Presentation','active_receipt_or_training_owner']),('server-business/Online/FieldAi/NewMapScopedFieldAiController.WindupImpact.cs',['intent.ProtectedFromHit','now>=intent.Due','impact(observation,slot.Selection)'])]
out=[]
for p,terms in rows:
 b=subprocess.check_output(['git','show',c+':'+p]);s=b.decode();assert all(t in s for t in terms),p
 out.append(dict(path=p,sha256=hashlib.sha256(b).hexdigest(),anchors=[dict(text=t,lines=[i for i,l in enumerate(s.splitlines(),1) if t in l]) for t in terms]))
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(dict(status='PASS',commit=c,scope='Static same-commit call-chain anchors only; no online reproduction or test run',sources=out),indent=2)+'\n');print('PASS four fixed same-version source anchors')
