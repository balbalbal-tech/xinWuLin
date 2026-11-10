import pathlib,json
s=pathlib.Path(__file__).resolve().parent;c=json.loads((s/'closure.json').read_text());d=json.loads((s/'official-sdk-items.json').read_text());isolated=json.loads((s/'isolated-sdk-items.json').read_text());assert d['Properties']==isolated['Properties'],(d['Properties'],isolated['Properties'])
for key,value in {'NETCoreSdkVersion':'8.0.427','Configuration':'Release','AssemblyName':'Jianxia2.Shared','RootNamespace':'Jianxia2.Shared','TargetFramework':'net8.0','ImplicitUsings':'enable','Nullable':'enable'}.items():assert d['Properties'][key]==value,(key,d['Properties'][key])
items=d['Items'];paths=lambda name:[str(pathlib.Path(x['FullPath']).resolve()) for x in items[name]]
delta=c['candidate_delta'];expected=(set(paths('Compile'))-set(delta['replace']))|set(delta['replace'].values())|set(delta['add'])
assert len(paths('Compile'))==len(set(paths('Compile')))==264 and len(c['sources'])==266 and expected==set(c['sources'])
assert len(delta['replace'])==1 and set(delta['replace'])<=set(paths('Compile'))
assert len(delta['add'])==len(set(delta['add']))==2 and not set(delta['add'])&(set(paths('Compile'))|set(delta['replace'].values()))
assert len(set(delta['replace'].values()))==1 and not set(delta['replace'].values())&set(paths('Compile'))
ic=[str(pathlib.Path(x['FullPath']).resolve()) for x in isolated['Items']['Compile']]
assert len(ic)==len(set(ic))==266
assert len(paths('EmbeddedResource'))==11 and set(paths('EmbeddedResource'))=={x['path'] for x in c['resources']}
actual={str(pathlib.Path(x['FullPath']).resolve()):x['LogicalName'] for x in items['EmbeddedResource']};assert actual=={x['path']:x['logical_name'] for x in c['resources']}
assert paths('Content')==[x['path'] for x in c['content']]
assert items['Content'][0]['Link']==c['content'][0]['link']
print('PASS actual SDK official264 to candidate266 declared source delta/11 resource/1content closure and official assembly properties')

for name in ['Compile','EmbeddedResource','Content']:
 official={str(pathlib.Path(x['FullPath']).resolve()) for x in d['Items'][name]};actual={str(pathlib.Path(x['FullPath']).resolve()) for x in isolated['Items'][name]};assert ((official-set(delta['replace']))|set(delta['replace'].values())|set(delta['add']) if name=='Compile' else official)==actual,(name,official^actual)
print('PASS isolated explicit project has exact declared SDK evaluated source delta and unchanged resource/content sets and compiler properties')

for name,keys in [('EmbeddedResource',['LogicalName']),('Content',['Link','CopyToOutputDirectory','CopyToPublishDirectory'])]:
 def metadata(document):
  return {str(pathlib.Path(x['FullPath']).resolve()):{key:x.get(key,'') for key in keys} for x in document['Items'][name]}
 assert len(isolated['Items'][name])==len(d['Items'][name]) and metadata(isolated)==metadata(d),name
print('PASS exact delta cardinality, isolated source uniqueness and resource/content metadata')
