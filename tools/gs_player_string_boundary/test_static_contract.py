#!/usr/bin/env python3
"""Mutations of our own evidence model; no native program execution."""
import argparse,copy,importlib.util,sys
from pathlib import Path
sys.dont_write_bytecode=True
spec=importlib.util.spec_from_file_location('boundary',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--reader',required=True,type=Path);a=p.parse_args()
elf=v.load_reader(a.reader).Elf(a.elf);facts=v.inspect(elf);v.validate(elf,facts);count=0

def reject(name,change_facts=None,change_reloc=None,change_byte=None):
 global count
 f=copy.deepcopy(facts);e=copy.copy(elf);e.relocations=copy.deepcopy(elf.relocations)
 if change_facts:change_facts(f)
 if change_reloc:change_reloc(e.relocations)
 if change_byte:
  va=change_byte;old=e.read
  def changed_read(addr,n):
   b=bytearray(old(addr,n))
   if addr<=va<addr+n:b[va-addr]^=1
   return bytes(b)
  e.read=changed_read
 try:v.validate(e,f)
 except ValueError:count+=1;print('PASS negative:',name)
 else:raise AssertionError('mutation accepted: '+name)
reject('constructor Player offset',change_byte=0x4d90a3)
reject('constructor call target',change_byte=0x4d90ab)
reject('constructor PLT GOT',change_byte=0x44af6a)
reject('version index',lambda f:f['selectedSymbols'][0].update(versionIndex=3))
reject('version name',lambda f:f['selectedSymbols'][0].update(versionName='GLIBCXX_3.4.21'))
reject('provider soname',lambda f:f['selectedSymbols'][0].update(versionProvider='libc++.so.1'))
reject('defined constructor body claim',lambda f:f['selectedSymbols'][0].update(sectionIndex=14,address=0x500000))
reject('missing needed provider',lambda f:f['needed'].remove('libstdc++.so.6'))
reject('unrecorded runpath',lambda f:f.update(hasRunpath=True))
reject('COPY replaced by NONE',change_reloc=lambda r:r[0x1f5af40].update(type=0))
reject('empty storage size',lambda f:f['selectedSymbols'][3].update(size=24))
reject('empty storage file-backed claim',lambda f:f['emptyStorageSection'].update(type=1))
reject('later assignment source not empty',change_byte=0x136351c)
reject('later assignment skipped',change_byte=0x4d9b7e)
reject('unwind destructor target',change_byte=0x4da1d8)
reject('inline representation delta',change_byte=0x134b75e)
reject('inline atomic refcount',change_byte=0x134b778)
print(f'PASS: {count} static negative cases; no adapter/native execution')
