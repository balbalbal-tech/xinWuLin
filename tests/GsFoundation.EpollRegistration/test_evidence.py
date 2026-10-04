import copy,hashlib,importlib.util,json,os,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-registration'
def load(path):
 s=importlib.util.spec_from_file_location(path.stem,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
class Evidence(unittest.TestCase):
 def test_exact_five_shared_changes(self):
  b=json.loads((DOC/'baseline.json').read_text());changed=[]
  for row in b['files']:
   before=DOC/'before'/row['path'];current=ROOT/row['path']
   self.assertEqual(hashlib.sha256(before.read_bytes()).hexdigest(),row['sha256'])
   if before.read_bytes()!=current.read_bytes():changed.append(row['path'])
  self.assertEqual(sorted(changed),sorted(b['permittedProductionEdits']))
  replacements={
   'server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs': [('            if (closed) return 1;\n            closed = true;', '            if (newActiveEpollRegistrationSessions != 0) throw new InvalidOperationException("Cannot dispose acceptor while an epoll registration session is active.");\n            if (closed) return 1;\n            closed = true;\n            newEpollRegistrations?.RetireForEpollShutdown();')],
   'server/GS/SetupSendLinuxX64/NewOwnedEpoll.cs': [('internal int LastCloseResult, LastCloseError;','internal int LastCloseResult, LastCloseError;\n    internal bool CloseCallStarted, CloseReturned; // NEW preallocated actual syscall observation.'),('int result = Close(descriptor);','Volatile.Write(ref CloseCallStarted, true);\n        int result = Close(descriptor);'),('LastCloseError = result == -1 ? error : 0;','LastCloseError = result == -1 ? error : 0;\n        Volatile.Write(ref CloseReturned, true);')],
   'server/GS/SetupSendLinuxX64/New_AsyncCandidateAccess.cs':[('internal sealed class NewAsyncCandidateAccess : IDisposable','internal sealed partial class NewAsyncCandidateAccess : IDisposable')],
   'server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs':[('    private nint Resolve(string name)','    internal static void EnsureEpollControlExport() => _ = NativeLibrary.GetExport(Bound.Value.handle, "epoll_ctl");\n    private nint Resolve(string name)')],
   'server/GS/AsyncStream/New_AsyncResourceSession.cs':[('[assembly: InternalsVisibleTo("GsFoundation.AsyncInitResources.Tests")]','[assembly: InternalsVisibleTo("GsFoundation.AsyncInitResources.Tests")]\n[assembly: InternalsVisibleTo("GsFoundation.EpollRegistration.Tests")]')]
  }
  for path,changes in replacements.items():
   text=(DOC/'before'/path).read_text()
   for old,new in changes:self.assertEqual(text.count(old),1);text=text.replace(old,new)
   self.assertEqual((ROOT/path).read_text(),text)
 def test_source_and_negative_evidence(self):
  if not os.environ.get('GS_ELF'):self.skipTest('explicit data-only ELF not provided')
  v=load(ROOT/'tools/gs_epoll_registration/verify_elf.py');reader=Path(os.environ['GS_NETWORK_VERIFIER']);r=json.loads(v.EVIDENCE.read_text())
  self.assertEqual(hashlib.sha256(reader.read_bytes()).hexdigest(),r['readerSha256']);e=v.reader(reader).Elf(Path(os.environ['GS_ELF']));v.verify(e,r)
  for category in ['regions','calls','functions']:
   for i in range(len(r[category])):
    bad=copy.deepcopy(r);item=bad[category][i]
    if category=='regions':item['bytes']=('00' if item['bytes'][:2]!='00' else '01')+item['bytes'][2:]
    elif category=='calls':item['target']=hex(int(item['target'],16)+1)
    else:item['sha256']='0'*64
    with self.assertRaises(ValueError):v.verify(e,bad)
 def test_header_abi_and_fixed_native_profile(self):
  report=json.loads((DOC/'evidence/source-checks.json').read_text())
  for row in report['headers']:self.assertEqual(hashlib.sha256(Path(row['path']).read_bytes()).hexdigest(),row['sha256'])
  native=(ROOT/'server/GS/SetupSendLinuxX64/New_EpollCandidateControl.cs').read_text()
  self.assertEqual(native.count('[DllImport('),1);self.assertIn('EntryPoint = "epoll_ctl", CallingConvention = CallingConvention.Cdecl, SetLastError = true',native)
  for forbidden in ['EntryPoint = "epoll_wait"','SetHandle(', 'SetHandleAsInvalid(', 'NativeLibrary.Load', 'Action<','Func<','Recovered_ReferenceCountAt20--']:
   self.assertNotIn(forbidden,native)
  self.assertEqual(native.count('Marshal.GetLastPInvokeError()'),2)
  registry=(ROOT/'server/GS/SetupSendLinuxX64/New_EpollRegistration.cs').read_text()
  for forbidden in ['DllImport','NewDropOwnership(', 'Recovered_Destructor(', 'Recovered_FreshCleanup(', 'Recovered_UnInit(', 'Action<', 'Func<']:
   self.assertNotIn(forbidden,registry)
  self.assertIn('Interlocked.CompareExchange(ref last, next, prior)',registry);self.assertNotIn('last = 0',registry)
 def test_project_graph_and_independent_test_identity(self):
  baseline=json.loads((DOC/'baseline.json').read_text())
  for row in baseline['files']:
   if row['path'].endswith('.csproj'):self.assertEqual((ROOT/row['path']).read_bytes(),(DOC/'before'/row['path']).read_bytes())
  project=(ROOT/'tests/GsFoundation.EpollRegistration/GsFoundation.EpollRegistration.Tests.csproj').read_text()
  self.assertNotIn('GsFoundation.AsyncInitResources.Tests',project)
  self.assertIn('GsFoundation.EpollRegistration.Tests.dll',(ROOT/'tests/GsFoundation.EpollRegistration/run-tests.sh').read_text())
 def test_cleanup_has_no_callback_or_growing_log(self):
  owner=(ROOT/'server/GS/SetupSendLinuxX64/NewOwnedEpoll.cs').read_text();cleanup=owner[owner.index('protected override bool ReleaseHandle'):]
  self.assertLess(cleanup.index('handle = -1'),cleanup.index('Close(descriptor)'))
  self.assertLess(cleanup.index('Marshal.GetLastPInvokeError()'),cleanup.index('ref CloseReturned'))
  for forbidden in ['new ','.Add(','Action','Func','await ','throw ']:self.assertNotIn(forbidden,cleanup)
  self.assertIn('NewOwnedEpoll(probe)',owner);self.assertLess(owner.index('new NewOwnedEpoll(probe)'),owner.index('actualResult = EpollCreate(256)'))
if __name__=='__main__':unittest.main()
