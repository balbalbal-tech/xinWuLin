#!/usr/bin/env python3
"""Link original static boundary to an explicitly NEW semantic adapter profile."""
import argparse,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/owned-byte-string/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def build(elf_path):
 v=load('boundary',ROOT/'tools/gs_player_string_boundary/verify_elf.py');elf=v.load_reader(ROOT/'tools/gs_network/verify_elf.py').Elf(elf_path);original=v.validate(elf,v.inspect(elf))
 original_path=ROOT/'docs/gs-foundation/player-string-boundary/evidence/elf-boundary.json'
 v.require(json.loads(original_path.read_text())==original,'original static boundary differs')
 return dict(schemaVersion=1,profileId='NEW_MANAGED_EMPTY_BYTE_STRING_V1',authority='EXPLICIT_NEW_MANAGED_ADAPTATION_OF_LANGUAGE_VALUE_SEMANTICS',
  elfSha256=v.PIN,originalBoundarySha256=hashlib.sha256(original_path.read_bytes()).hexdigest(),
  sourceDefault=dict(playerOffset=0x350,call=0x4d90aa,plt=0x44af68,got=0x1e8e658,symbol='_ZNSsC1Ev',version='GLIBCXX_3.4',versionProvider='libstdc++.so.6',normalCompletionValueLength=0,originalBodyImplemented=False),
  sourceAssignment=dict(playerOffset=0x350,call=0x4d9b7e,plt=0x44b848,got=0x1e8eac8,symbol='_ZNSsaSEPKc',version='GLIBCXX_3.4',versionProvider='libstdc++.so.6',argument=0x136351c,firstByte=0,normalCompletionValueLength=0,returnsSameObject=True,originalBodyImplemented=False),
  nativeUnknowns=['objectSize','objectBytes','capacity','allocatorIdentity','allocationBehavior','exceptionBehavior','globalEffects','runtimeProviderBuild','unwindRouting'],
  newManagedPolicy=dict(backingBytes=1,logicalLength=0,terminatorByte=0,freshBackingEachSuccessfulAssignment=True,assignmentIsSeparateExecutedOperation=True,returnSameObject=True,ownedBacking=True,defensiveSnapshots=True,serializedAccessRequired=True,idempotentDispose=True,disposedOperationsThrow=True,
   failure='Before allocation or after preparation before commit, no object is published by default construction and existing assignment target stays unchanged. Managed allocation exceptions propagate.',
   faultInjection='Internal deterministic test-only checkpoints; no external allocator/buffer/callback',nativeLayoutEquivalent=False,materializesPlayer=False),
  officialContract=dict(url='https://www.open-std.org/jtc1/sc22/wg21/docs/papers/2005/n1905.pdf',default='21.3.1 Table 40',assignment='21.3.1 paragraphs 17-21 and Table 45',status='Historical reference draft; no original provider/dialect claim'),
  adapterImplemented=True,originalNativeImplementationRecovered=False)
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'adapter-contract.json'
 if a.write:dest.write_text(out)
 elif dest.read_text()!=out:raise ValueError('adapter contract differs')
 print('PASS: original import/body-unknown contract unchanged; explicit NEW default and separate assignment source mapping')
if __name__=='__main__':main()
