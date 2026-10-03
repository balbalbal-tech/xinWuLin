#!/usr/bin/env python3
"""Bounded direct-call frontier, not a claim of whole-Player readiness."""
import argparse,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/player-child-50f8/evidence'
def load(name,path):
 s=importlib.util.spec_from_file_location(name,path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def build(path):
 p=ROOT/'docs/gs-foundation/player-construction/evidence/player-construction-contract.json';j=json.loads(p.read_text());elf=load('reader',ROOT/'tools/gs_network/verify_elf.py').Elf(path)
 calls=j['normal']['calls'];assert len(calls)==90
 for c in calls:
  b=bytes.fromhex(c['hex']);assert elf.read(c['site'],len(b))==b and c['target']==c['site']+5+struct.unpack('<i',b[1:])[0]
 character=json.loads((ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text());assert character['indexNode']['entry']==0x4f24a4
 intrusive=json.loads((ROOT/'docs/gs-foundation/intrusive-lists/evidence/elf-witness.json').read_text())
 for r in intrusive['ranges']:
  if r['address'] in ['0x4b9cfa','0x4b9cc6']:assert elf.read(int(r['address'],16),r['length']).hex()==r['hex']
 available={20:0x4f24a4,21:0x4b9cfa,24:0x4b9cfa};frontier=[]
 for i,c in enumerate(calls[:61],1):
  if i<=10:status='NEW_STRING_SEMANTIC_ADAPTER' if i==7 else 'LOCAL_PREREQUISITE_SLICE_AVAILABLE'
  elif i in available:assert c['target']==available[i];status='EXISTING_EXACT_HELPER_AVAILABLE_NOT_YET_PLAYER_COMPOSED'
  else:status='UNRESOLVED_MEMBER_CONSTRUCTOR'
  frontier.append(dict(ordinal=i,call=c['site'],entry=c['target'],playerOffset=c['thisOffset'],status=status))
 unresolved=[r for r in frontier if r['status']=='UNRESOLVED_MEMBER_CONSTRUCTOR'];assert len(unresolved)==48 and len({r['entry'] for r in unresolved})==48
 later=[]
 for i,c in enumerate(calls[61:],62):
  kind='IDENTIFIED_MEMSET_FOOTPRINT' if c['target']==0x44b268 else 'NEW_STRING_ASSIGNMENT_ADAPTER' if c['target']==0x44b848 else 'LATER_LOCAL_CALL_PRECONDITIONS_AND_EFFECTS_NOT_COMPOSED'
  later.append(dict(ordinal=i,call=c['site'],entry=c['target'],playerOffset=c['thisOffset'],status=kind))
 assert sum(x['status']=='IDENTIFIED_MEMSET_FOOTPRINT' for x in later)==5 and sum(x['status']=='LATER_LOCAL_CALL_PRECONDITIONS_AND_EFFECTS_NOT_COMPOSED' for x in later)==23
 return dict(schemaVersion=1,authority='PINNED_DIRECT_CALL_FRONTIER_WITH_EXPLICIT_DELIVERY_CLASSIFICATION',elfSha256=j['elfSha256'],inventorySha256=hashlib.sha256(p.read_bytes()).hexdigest(),
  initialPhase=frontier,laterPhase=later,initialCallCount=61,afterFirstTenCallCount=51,additionalExistingHelperCallSites=3,unresolvedMemberCallSites=48,unresolvedDistinctMemberEntries=48,laterLocalCallSitesNotComposed=23,identifiedLaterMemsets=5,newStringAdaptedDirectSites=2,directRootStoresEvidenceOnly=100,
  caveat='Counts describe local prerequisites and remaining direct boundaries, not complete Player construction, transitive external rules or readiness. Later c0 reset has a proved fresh local path but its later Player preconditions are not established.',
  nextBoundedWork='Assess a small contiguous cohort for independently equal helper effects and resource boundaries; merge only fully proved closures, not names or template resemblance.',
  managedStoragePlan='Typed owned members; implicit per-template unknown spans or compact knownness, bounded history summaries, distinct logical source layout and measured CLR budget. No blanket allocation of original pool blocks.')
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.elf),indent=2)+'\n';dest=E/'player-frontier.json'
 if a.write:dest.write_text(out)
 elif dest.read_text()!=out:raise ValueError('frontier differs')
 print('PASS: pinned 90 direct calls; 48 unresolved member entries, 23 later local call sites not composed, 100 direct root stores evidence-only')
if __name__=='__main__':main()
