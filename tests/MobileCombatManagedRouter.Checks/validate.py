"""Source/schema and optional supplied-log verification only; no SDK/process control."""
import argparse,hashlib,json,re,xml.etree.ElementTree as ET
from pathlib import Path
T=Path(__file__).resolve().parent
p=argparse.ArgumentParser();p.add_argument('--run-log',type=Path);p.add_argument('--repo',type=Path);a=p.parse_args()
def sha(b):return hashlib.sha256(b).hexdigest()
identity=json.loads((T/'SOURCE-IDENTITY.json').read_text())
for x in identity['sources']:
 b=(T/x['local']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['official_blob']
 if a.repo:assert(a.repo/x['path']).read_bytes()==b
b=(T/'Program.cs').read_bytes();assert len(b)==identity['fixture']['bytes'] and sha(b)==identity['fixture']['sha256']
s=b.decode();expected=json.loads((T/'EXPECTED.json').read_text());matrix=json.loads((T/'RESULT-MATRIX.json').read_text());lines=[];assertions=[]
for m in re.finditer(r'Group\("([^"]+)"\)|Check\(([^;]+?),\s*"([a-z][a-z_0-9]+)"\);',s):
 if m.group(1):lines.append('GROUP SIX_SKILL_ROUTER '+m.group(1))
 else:lines.append('CHECK SIX_SKILL_ROUTER '+m.group(3));assertions.append(m)
lines.append('PASS SIX_SKILL_ROUTER 10 24');assert lines==expected['ordered_lines'] and len(assertions)==24
assert len(matrix['rows'])==24 and matrix['source_sha256']==sha(b)
for row,m in zip(matrix['rows'],assertions):
 x=row['assertion_source'];fragment=b[x['byte_start']:x['byte_end']]
 assert row['label']==m.group(3)and sha(fragment)==x['sha256']and fragment.decode()==m.group(2)
 assert row['execution_status']=='PASSED' and row['observed_line']==row['expected_line'] and row['actual_run_identity']['log_sha256']==matrix['actual_log']['sha256']
project=ET.parse(T/'MobileCombatManagedRouter.Checks.csproj').getroot();includes=[x.attrib['Include']for x in project.findall('.//Compile')]
assert sorted(includes)==sorted(['Program.cs']+[x['local']for x in identity['sources']])
assert not project.findall('.//PackageReference')and not project.findall('.//ProjectReference')
for key in ['EnableDefaultCompileItems','GenerateAssemblyInfo','GenerateTargetFrameworkAttribute','EnableNETAnalyzers','RunAnalyzersDuringBuild','UseSharedCompilation']:assert project.find('.//'+key).text=='false'
assert project.find('.//ImplicitUsings').text=='disable'and project.find('.//LangVersion').text=='12'
assert ET.parse(T/'NuGet.Config').getroot().find('packageSources/clear')is not None
actual=json.loads((T/'ACTUAL-RESULT.json').read_text());assert actual['compile_exit']==actual['run_exit']==actual['supervisor_exit']==actual['outer_exit']==0 and actual['checks']==24 and actual['groups']==10
assert (T/'ACTUAL-COMPILE.log').read_bytes()==b''
recorded=(T/'ACTUAL-RUN.log').read_bytes();assert sha(recorded)==actual['run_log']['sha256'] and len(recorded)==actual['run_log']['bytes'] and recorded==('\n'.join(lines)+'\n').encode()
meta=json.loads((T/'ACTUAL-PE-PDB.json').read_text())['metadata'];assert meta['pe']['mvid']==actual['new_binary']['mvid']
docs=meta['pdb_metadata']['documents'];embedded=meta['pdb_metadata']['embedded_sources'];assert len(docs)==len(embedded)==4
for entry in docs+embedded:
 relative=entry['name'].replace('<fixture-source>/','');assert sha((T/relative).read_bytes())==entry['sha256']
for row in matrix['rows']:assert row['actual_run_identity']['dll_sha256']==actual['new_binary']['dll']['sha256'] and row['actual_run_identity']['mvid']==actual['new_binary']['mvid']
assert meta['type_boundary']['local_input_types'] and meta['type_boundary']['no_Main_cctor']and meta['type_boundary']['no_PInvoke']
assert actual['cleanup']['independent_three_empty_scans']and actual['cleanup']['all_observed_original_identities_gone']and actual['cleanup']['lock_reacquired_released_closed']
if a.run_log:assert a.run_log.read_bytes()==('\n'.join(lines)+'\n').encode()
print('RECORDED_SOURCE_LOG_IDENTITY_AND_PORTABLE_CLOSURE_VALIDATED; NO NEW EXECUTION'+('; supplied log bytes match, not execution provenance'if a.run_log else ''))
