#!/usr/bin/env python3
import json, os, subprocess, unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
DOTNET=os.environ.get('DOTNET','dotnet')
DLL=ROOT/'runtime/gs-foundation/raw-ingress/bin/cli/Release/net8.0/GsRawIngressInspect.dll'
class Cli(unittest.TestCase):
    def run_cli(self,args=(),**kwargs):return subprocess.run([DOTNET,str(DLL),*args],capture_output=True,text=True,timeout=75,**kwargs)
    def test_success_profiles(self):
        for count,capacity,queue,frames in [(1,6,1,1),(4,256,2,4),(32,64,2,20),(2,65536,8,64)]:
            with self.subTest(count=count,capacity=capacity,queue=queue):
                p=self.run_cli(['--connections',str(count),'--capacity',str(capacity),'--queue',str(queue),'--frames',str(frames)])
                self.assertEqual(p.returncode,0,p.stderr);r=json.loads(p.stdout)
                self.assertEqual(r['ActualAcceptedConnections'],count);self.assertEqual(r['PeakActualOwnedConnections'],count);self.assertEqual(r['UnverifiedEnvelopesObserved'],count*frames)
                for field in ['ListenerClosed','AllOwnedStreamsClosed','LocalPoolReleased']:self.assertIs(r[field],True)
                for field in ['NativeExecuted','AuthenticationEstablished','NativeDisconnectCompleted','ServerReady']:self.assertIs(r[field],False)
    def test_refusals(self):
        for args in [ ['--connections',str(n)] for n in [0,33,999999,1000000]]+[['--capacity','5'],['--capacity','65537'],['--queue','0'],['--queue','9'],['--frames','0'],['--frames','65'],['--timeout-seconds','0'],['--timeout-seconds','61'],['--port','1234'],['--connections'],['--connections','x'],['--queue','1','--queue','2']]:
            with self.subTest(args=args):
                p=self.run_cli(args);self.assertEqual(p.returncode,2);self.assertEqual(p.stdout,'');self.assertIn('probe stopped',p.stderr)
    def test_output_failure(self):
        with open('/dev/full','wb') as out:
            p=subprocess.run([DOTNET,str(DLL),'--connections','2'],stdout=out,stderr=subprocess.PIPE,text=True,timeout=30)
            self.assertNotEqual(p.returncode,0)
if __name__=='__main__':unittest.main(verbosity=2)
