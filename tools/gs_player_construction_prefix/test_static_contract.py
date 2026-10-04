#!/usr/bin/env python3
import argparse
from pathlib import Path
import verify_elf as v
class ChangedRead:
 def __init__(self,base,at):self.base=base;self.at=at;self.data=base.data
 def read(self,at,n):
  b=bytearray(self.base.read(at,n))
  if at<=self.at<at+n:b[self.at-at]^=1
  return bytes(b)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();e=v.Elf(a.elf);c=v.verify(e)
 sites=[r['site']+1 for r in c['calls']+[c['nextCall']]]+[w['site'] for w in c['witnesses']]+[c['spans'][2]['start']]
 for site in sites:
  try:v.verify(ChangedRead(e,site),False)
  except ValueError:continue
  raise ValueError('mutation escaped '+hex(site))
 print(f'PASS: {len(sites)} local static negative checks after exact baseline identity verification')
if __name__=='__main__':main()
