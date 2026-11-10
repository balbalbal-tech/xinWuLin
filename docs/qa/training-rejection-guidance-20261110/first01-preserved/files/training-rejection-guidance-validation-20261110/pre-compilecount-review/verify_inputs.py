from pathlib import Path
import json,hashlib,os,sys,re,xml.etree.ElementTree as E
T=Path('/workspace/scratch/82170c2f696a/training-rejection-guidance-validation-20261110');D=T.parent/'training-rejection-guidance-preparation-20261110';R=T.parent/'xinwulin-clean-clone-20261108'
assert T==Path.cwd().resolve()==Path(__file__).resolve().parent
for key in('OutDir','OutputPath','BaseOutputPath','IntermediateOutputPath','BaseIntermediateOutputPath','DirectoryBuildPropsPath','DirectoryBuildTargetsPath','MSBuildProjectExtensionsPath'):assert not any(k.casefold()==key.casefold()for k in os.environ),key
for parent in(T,*T.parents):
 for name in('Directory.Build.props','Directory.Build.targets'):assert not(parent/name).exists()
def H(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
for f,h in json.loads((T/'prepared-inputs.json').read_text()).items():assert H(f)==h,f
root=E.parse(T/'Notice.csproj').getroot();assert root.attrib['Sdk']=='Microsoft.NET.Sdk';assert root.findtext('./PropertyGroup/AssemblyName')=='TrainingRejectionGuidance'
paths=[x.attrib['Include']for x in root.findall('.//Compile')];wanted=json.loads((T/'compiled-sources.json').read_text());assert len(paths)==len(set(paths))==len(wanted)==10 and set(paths)==set(wanted)
for tag in('Reference','PackageReference','ProjectReference','Import','OutputPath','OutDir','BaseOutputPath','BaseIntermediateOutputPath','IntermediateOutputPath'):assert not root.findall('.//'+tag)
base=(D/'source-basis/NewTrainingEquipmentClientState.cs').read_text();candidate=(D/'NewTrainingEquipmentClientState.cs').read_text()
before='else Status="服务端拒绝："+r.Code;';after='else Status=NewTrainingRejectionGuidance.Describe(r.Code,OutcomeUnknown);'
assert base.count(before)==candidate.count(after)==1 and candidate==base.replace(before,after) and candidate.replace(after,before)==base
server=(D/'source-basis/NewTrainingEquipmentSession.cs').read_text();codes=set(re.findall(r'Reject\(r.RequestId,"([^"\n]+)"',server))
assert codes=={'closed_or_unknown','confirm_changed','not_ready_or_ineligible','outcome_unknown','owner_scope','player_dead','pose_stale','prepare_changed','request_replay','root_conflict','root_or_pose_stale','ticket_stale_or_expired'}
helper=(D/'NewTrainingRejectionGuidance.cs').read_text();mapped=set(re.findall(r'"Rejected:([^"\n]+)"=>',helper));assert mapped==codes-{'closed_or_unknown','outcome_unknown'}
assert str(T)in(T/'SourceIdentity.cs').read_text();assert json.loads((T/'runtime-identity-path.json').read_text())=={'pe':str(T/'bin/Debug/net8.0/TrainingRejectionGuidance.dll')}
if sys.argv[1:]:
 if sys.argv[1:]==['--started','first','first01']:
  x=json.loads((T/'first01.started').read_text());assert x['target']==str(T) and x['runner']==str(T/'owner_run.py') and x['mode']=='first' and x['tag']=='first01'
 elif sys.argv[1:]==['--environment']:
  env={'HOME':'home','DOTNET_CLI_HOME':'dotnet-home','NUGET_PACKAGES':'nuget-packages','NUGET_HTTP_CACHE_PATH':'nuget-http-cache','NUGET_SCRATCH':'nuget-scratch','NUGET_PLUGINS_CACHE_PATH':'nuget-plugins-cache','XDG_CONFIG_HOME':'user-config','XDG_DATA_HOME':'user-data','XDG_CACHE_HOME':'user-cache','XDG_RUNTIME_DIR':'xdg-runtime','TMPDIR':'tmp','TEMP':'tmp','TMP':'tmp','DOTNET_BUNDLE_EXTRACT_BASE_DIR':'bundle','MSBuildUserExtensionsPath':'msbuild-user'}
  for k,v in env.items():assert os.environ.get(k)==str(T/v),k
  assert os.environ.get('DOTNET_GCHeapHardLimit')=='0x10000000' and os.environ.get('DOTNET_GENERATE_ASPNET_CERTIFICATE')=='false'
 else:raise AssertionError('unsupported verifier args')
print('REJECTION6_COMPILE_SINGLE_STATE_ASSIGNMENT_REVERSE_SOURCE12_CODES_ALL_PINS_MATCH')
