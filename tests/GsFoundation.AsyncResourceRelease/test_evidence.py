import copy,hashlib,importlib.util,json,os,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOC=ROOT/'docs/gs-foundation/async-resource-release'
def load(path):
 s=importlib.util.spec_from_file_location(path.stem,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
class Evidence(unittest.TestCase):
 def test_exact_two_shared_changes(self):
  baseline=json.loads((DOC/'baseline.json').read_text()); changed=[]
  for row in baseline['files']:
   before=DOC/'before'/row['path'];current=ROOT/row['path']
   self.assertEqual(hashlib.sha256(before.read_bytes()).hexdigest(),row['sha256'])
   if before.read_bytes()!=current.read_bytes():changed.append(row['path'])
  self.assertEqual(sorted(changed),sorted(baseline['permittedProductionEdits']))
  name='server/GS/AsyncStream/New_UnpublishedAsyncArena.cs'
  self.assertEqual((ROOT/name).read_text(),(DOC/'before'/name).read_text().replace('if (body.Recovered_BufferAt58 is not null','if (body.NewResourceRelease is NewAsyncReleaseProgress.Pending or NewAsyncReleaseProgress.UnInitCompleted ||\n            body.Recovered_BufferAt58 is not null'))
  name='server/GS/AsyncStream/New_AsyncResourceSession.cs'; s=(DOC/'before'/name).read_text()
  s=s.replace('internal sealed class NewAsyncResourceSession : IDisposable','internal sealed partial class NewAsyncResourceSession : IDisposable').replace('private readonly KG_AsyncSocketStream body;','private readonly KG_AsyncSocketStream body;\n        private readonly NewUnpublishedAsyncObject owner;')
  s=s.replace('NewAsyncResourceSession(NewUnpublishedAsyncArena arena, KG_AsyncSocketStream body, Recovered_KgBufferAllocator buffers)','NewAsyncResourceSession(NewUnpublishedAsyncArena arena, NewUnpublishedAsyncObject owner, KG_AsyncSocketStream body, Recovered_KgBufferAllocator buffers)').replace('{ this.arena = arena; this.body = body; this.buffers = buffers; }','{ this.arena = arena; this.owner = owner; this.body = body; this.buffers = buffers; }').replace('new NewAsyncResourceSession(arena, body, arena.newResourceBuffers)','new NewAsyncResourceSession(arena, owner, body, arena.newResourceBuffers)')
  self.assertEqual((ROOT/name).read_text(),s)
 def test_internal_fixed_calls_and_drop_boundary(self):
  source=(ROOT/'server/GS/AsyncStream/New_AsyncResourceRelease.cs').read_text(); linux=(ROOT/'server/GS/SetupSendLinuxX64/New_LinuxAsyncResourceRelease.cs').read_text()
  self.assertNotIn('DllImport',source+linux);self.assertNotIn('Action<',source+linux);self.assertNotIn('Func<',source+linux)
  self.assertNotIn('Recovered_FreshCleanup',source+linux)
  finish=source[source.index('internal void NewFinishResourceRelease'):]
  self.assertLess(finish.index('body.Recovered_Destructor();'),finish.index('arena.objects.Remove(owner);'))
  self.assertLess(finish.index('arena.objects.Remove(owner);'),finish.index('body.NewDropOwnership();'))
  self.assertNotIn('body.',finish[finish.index('body.NewDropOwnership();')+len('body.NewDropOwnership();'):])
  cached=source[source.index('if (newReleaseCompleted)'):source.index('if (!ReferenceEquals(body.NewInitCandidateIdentity')]
  self.assertNotIn('body.',cached)
  self.assertIn('Interlocked.Decrement(ref Recovered_ReferenceCountAt20)',source)
  self.assertIn('NewLinuxAsyncResourceCore.Recovered_UnInit(stream, accepted);',linux)
 def test_source_proof_and_bounded_negative_evidence(self):
  if not os.environ.get('GS_ELF'):self.skipTest('requires explicitly provided data-only ELF')
  v=load(ROOT/'tools/gs_async_resource_release/verify_elf.py');e=v.reader(Path(os.environ['GS_NETWORK_VERIFIER'])).Elf(Path(os.environ['GS_ELF']));r=json.loads((DOC/'evidence/source-checks.json').read_text())
  v.verify(e,r)
  for key in ['regions','calls','functions','aliases']:
   for i in range(len(r[key])):
    bad=copy.deepcopy(r);item=bad[key][i]
    if key=='regions':item['bytes']=('00' if item['bytes'][:2]!='00' else '01')+item['bytes'][2:]
    elif key=='calls':item['target']=hex(int(item['target'],16)+1)
    elif key=='functions':item['sha256']='0'*64
    else:item['names']=[]
    with self.assertRaises(ValueError):v.verify(e,bad)
 def test_original_project_graph_unchanged(self):
  baseline=json.loads((DOC/'baseline.json').read_text())
  for row in baseline['files']:
   if row['path'].endswith('.csproj'):self.assertEqual((ROOT/row['path']).read_bytes(),(DOC/'before'/row['path']).read_bytes())
if __name__=='__main__':unittest.main()
