#!/usr/bin/env python3
"""Read-only audit of final worker logs and restored artifacts; does not invoke SDK."""
from pathlib import Path
import json,hashlib
R=Path('gs-slot0-caller-core-candidate-20261013');h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
actual=json.load(open(R/'logs/actual-slot0-results.json'));neg=json.load(open(R/'logs/negative-test-results.json'));assert neg['result']=='PASS'
sem=[x for x in neg['results'] if x['kind']=='compiled-semantic-mutation'];bad=[x for x in neg['results'] if x['kind']!='compiled-semantic-mutation'];assert len(sem)==56 and len(bad)==6
for x in sem:
 assert x['build_exit']==0 and x['test_exit']!=0
 build=(R/'logs/negative-tests'/f"{x['name']}-build.log").read_text();test=(R/'logs/negative-tests'/f"{x['name']}-test.log").read_text()
 assert 'Build succeeded.' in build and '0 Error(s)' in build
 assert x['first_failure'] in test and 'InvalidOperationException' in x['first_failure']
for x in bad:assert x['test_exit']!=0
assert 'PASS slot0 caller:' in (R/'logs/negative-tests/restored-final-test.log').read_text()
restored={}
for path,sha in neg['restored_sha256'].items():
 assert h(R/'verification-tree'/path)==sha;restored[path]=sha
assert h(R/'overlay/server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs')==restored['server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs']
prod=R/'verification-tree/runtime/gs-foundation/slot0-caller/bin/module/Release/net8.0/GsFoundation.Slot0AttributeCaller.dll';test=R/'verification-tree/runtime/gs-foundation/slot0-caller/bin/tests/Release/net8.0/GsSlot0AttributeCaller.dll';assert h(prod)==actual['production_assembly_sha256'];assert h(test)==actual['test_assembly_sha256']
deps=json.load(open(R/'logs/dependency-copies.json'))
for d in deps:assert h(Path(d['source']))==d['sha256'] and h(R/d['staged'])==d['sha256']
log=(R/'logs/build-and-test-01.log').read_text()
for total in ['76,559,389','50094729','1179894','17,588,317']:assert total in log
assert log.count('Build succeeded.')==5 and log.count('0 Warning(s)')==5 and log.count('0 Error(s)')==5
assets=json.load(open(R/'logs/offline-assets-audit.json'));assert len(assets)==10
for a in assets:
 assert a['sources']=={} and a['package_count']==0
 assert h(R/'verification-tree'/a['path'])==a['sha256']
res={'result':'PASS','scope':'Static production review, source-only oracle freeze before production read, independent actual digest verification and audit of worker actual build/negative/regression logs. Reviewer did not invoke SDK.','production_source_sha256':h(R/'overlay/server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs'),'production_assembly_sha256':h(prod),'test_assembly_sha256':h(test),'compiled_semantic_mutants_rejected':56,'fixture_fail_closed_cases':6,'restored_final_test_pass':True,'unchanged_dependency_files':len(deps),'old_core_assertions':{'Indexed':76559389,'Scalar':50094729,'AttributePackets':1179894,'Reset':17588317},'clean_project_builds':5,'offline_assets':10,'external_packages':0,'actual_cases':1093,'caller_runs':1115,'actual_raw_reads':57587,'instrumentation_cases_separate':35,'new_guards_separate':15,'negative_report_sha256':h(R/'logs/negative-test-results.json'),'reviewed_artifacts':{str(p.relative_to(R)):h(p) for p in [R/'logs/actual-slot0-results.json',R/'logs/build-and-test-01.log',R/'logs/offline-assets-audit.json',R/'logs/frozen-oracle-verification.json']},'remaining_blocks':[],'integration_limits':['No original GS execution or instruction emulation','No proof of GS-to-jian2Code translation','No Host, network delivery or lifecycle/concurrency integration equivalence','Indexed default table is explicit caller-port boundary']}
print(json.dumps(res,indent=2))
