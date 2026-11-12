"""Read-only source binding validation, no SDK/CLR/native execution."""
import argparse,hashlib,json,pathlib,re
P=pathlib.Path;T=P(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def main():
 a=argparse.ArgumentParser();a.add_argument('--source-root',type=P,default=T.parents[1]);r=a.parse_args().source_root.resolve()
 pins=json.loads((T/'SOURCE-PINS.json').read_text());changes={x['path']:x for x in pins['production_changes']}
 for row in pins['sources']:
  p=r/row['path'];b=p.read_bytes();x=changes.get(row['path']);assert len(b)==(x['new_bytes'] if x else row['bytes']) and sha(b)==(x['new_sha256'] if x else row['sha256']),p
 for x in json.loads((T/'COMPILED-SOURCES.json').read_text())['source_documents']:
  b=(T/x['path']).read_bytes();assert len(b)==x['bytes'] and sha(b)==x['sha256']
 B=json.loads((T/'BINDINGS.json').read_text())
 for path,h in B['generated'].items():assert sha((T/path).read_bytes())==h
 f=B['whole_candidate_FuhuTiming'];assert (T/'generated/FuhuTiming.Source.cs').read_bytes()==(r/f['source']).read_bytes() and sha((r/f['source']).read_bytes())==f['sha256']
 for key,target in [('whole_business_feedback','generated/Business.Feedback.cs'),('real_combat_helpers','generated/Combat.Helpers.cs')]:
  v=B[key];assert sha(v['text'].encode())==v['sha256'] and v['text'] in (r/v['source']).read_text() and v['text'] in (T/target).read_text()
 d=B['declarations_source'];b=(r/d['source']).read_bytes()[d['byte_offset']:d['byte_offset']+d['bytes']];assert sha(b)==d['sha256'];assert (T/'generated/Combat.Declarations.cs').read_bytes()==b'namespace Jianxia2.Client.Networking.MobileBootstrap;\n'+b
 c=json.loads((T/'CASES.json').read_text());p=(T/'Program.cs').read_text();labels=re.findall(r'Check\("([^\"]+)"',p);assert len(labels)==20 and labels==c['labels'] and c['expected_stdout_lines']==['CHECK:'+x for x in labels]+['PASS20'];assert 'Need(checks==20' in p
 assert len(list(T.rglob('*.cs')))==8 and 'global using MobilePacket' not in (T/'GlobalUsings.cs').read_text()
 for p in T.rglob('*.cs'):
  s=p.read_text();assert all(x not in s for x in ['BindingFlags','GetUninitializedObject','DllImport','NativeLibrary.Load','Process.Start','TcpClient','Socket(','.ConnectAsync('])
 print(json.dumps(dict(status='PASS_SOURCE_BINDING_ONLY',whole_source_pins=12,CSharp_sources=8,expected_scenarios=20,SDK_executed=False)))
if __name__=='__main__':main()
