#!/usr/bin/env python3
"""Byte-only check. No SDK/CLR/native import; no fixture execution."""
import hashlib,json,pathlib,ast,argparse
T=pathlib.Path(__file__).resolve().parent
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--source-root',type=pathlib.Path,default=T.parents[1])
P=parser.parse_args().source_root.resolve()
sha=lambda b:hashlib.sha256(b).hexdigest()
m=json.loads((T/'SOURCE-PINS.json').read_text())
for r in m['source_files']:
 b=(P/r['path']).read_bytes()
 assert len(b)==r['bytes'] and sha(b)==r['sha256']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==r['git_blob']
bindings=json.loads((T/'SOURCE-BINDINGS.json').read_text()); pieces={}
for s in bindings['segments']:
 b=(P/s['source']).read_bytes()[s['byte_offset']:s['byte_offset']+s['bytes']]
 assert sha(b)==s['sha256'];pieces[s['name']]=b.decode()
header='namespace Jianxia2.Client.Networking.MobileBootstrap;\n\npublic sealed partial class MobileBootstrapClient\n{\n'
names=['BindCombatRebuildTarget','AdmitMissileImpacts','ValidateCombatLesson','RequireCombatTarget','AddCombatEvent','ReceiveCombatPracticeWorld','RetireCombatPractice']
methods=header+''.join(pieces[x]+('' if pieces[x].endswith('\n') else '\n') for x in names)+'}\n'
assert (T/'generated/Combat.Methods.cs').read_text()==methods
changed=header+'    private void ReceiveChangedExcerpt(Jianxia2.Shared.Packet packet)\n    {\n'+pieces['complete Changed branch']+'        throw new NotSupportedException("fixture_Changed_only");\n    }\n}\n'
assert (T/'generated/Changed.Branch.cs').read_text()==changed
assert (T/'generated/Combat.Declarations.cs').read_text()=='namespace Jianxia2.Client.Networking.MobileBootstrap;\n'+pieces['whole event/state declarations']
predicates=['private bool AdmitCombatSkill','private bool OwnsCombatSkill','private bool IsCombatPracticeTarget']
assert (T/'generated/Combat.Predicates.cs').read_text()==header+''.join(pieces[x] for x in predicates)+'}\n'
assert (T/'generated/Reply.Source.cs').read_text()==pieces['whole Reply partial']
health=header+pieces['whole CombatPracticeEvents getter']+'    private void ReceiveCreatureHealthExcerpt(MobilePacket packet)\n    {\n        switch (packet.Opcode)\n        {\n'+pieces['complete Creature85/87 case']+'            default: throw Outside("85/87 health only");\n        }\n    }\n}\n'
assert (T/'generated/Health.Branch.cs').read_text()==health
assert (T/'generated/NumberAdmission.Source.cs').read_text()==pieces['whole NumberAdmission.Source.cs']
assert (T/'generated/NumberQueue.Source.cs').read_text()==pieces['whole NumberQueue.Source.cs']
for name,h in bindings['generated'].items(): assert sha((T/name).read_bytes())==h
cases=json.loads((T/'CASES.json').read_text())
assert len(cases['cases'])==22 and len({x['label'] for x in cases['cases']})==22
assert cases['expected_stdout_lines']==['CHECK:'+x['label'] for x in cases['cases']]+['PASS22']
sources=sorted(T.glob('*.cs'))+sorted((T/'generated').glob('*.cs'));assert len(sources)==12
for p in sources:
 s=p.read_text()
 assert all(x not in s for x in ['BindingFlags','GetUninitializedObject','DllImport','NativeLibrary.Load','Process.Start','TcpClient','Socket(','.ConnectAsync(']),p.name
for p in T.rglob('*.py'):ast.parse(p.read_text())
for r in json.loads((T/'COMPILED-SOURCES.json').read_text())['source_documents']:
 b=(T/r['path']).read_bytes();assert len(b)==r['bytes'] and sha(b)==r['sha256']
Q=T.parents[1]/'docs/qa/mobile-combat-number-consumer-2026-11-12'
assert (Q/'consumer-run.stdout.log').read_text().splitlines()==cases['expected_stdout_lines']
program=(T/'Program.cs').read_text()
import re
labels=[f'root{x}_real_hurt_to_number_without_hp_write' for x in [38,39,41]]+re.findall(r'Check\("([^\"]+)"',program)
assert labels==[x['label'] for x in cases['cases']]
assert 'Need(checks==22' in program and 'Console.WriteLine("PASS22")' in program
fixture=(T/'Fixture.cs').read_text()
assert fixture.count('private readonly List<MobileCombatPracticeEvent> _combatEvents')==1
assert 'RemoteCombatEvents => throw Outside("remote numbers")' in fixture
assert 'CurrentRemoteCombatEvent(MobileRemoteCombatEvent receipt) => throw Outside("remote numbers")' in fixture
assert 'new MobileHeroPresentation(' in fixture
print(json.dumps({'status':'PASS_SOURCE_BINDING_ONLY','source_files':len(m['source_files']),'whole_methods':7,'whole_changed_branch':1,'actual_compiled_documents_bound':12,'whole_number_files':2,'complete_Creature85_87_case':1,'recorded_CHECK_scenarios':22,'production_changes':0,'SDK_executed_by_this_checker':False}))

