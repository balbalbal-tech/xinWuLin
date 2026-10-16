
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000008a9750 <_ZN12KGlobalValueD1Ev@@Base+0x625c>:
  8a9750:	ba ff eb 1a 41       	mov    edx,0x411aebff
  8a9755:	89 d5                	mov    ebp,edx
  8a9757:	49 89 c6             	mov    r14,rax
  8a975a:	48 8d 45 df          	lea    rax,[rbp-0x21]
  8a975e:	48 89 c7             	mov    rdi,rax
  8a9761:	e8 72 2b ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a9766:	4c 89 f0             	mov    rax,r14
  8a9769:	49 63 d5             	movsxd rdx,r13d
  8a976c:	eb 58                	jmp    8a97c6 <_ZN12KGlobalValueD1Ev@@Base+0x62d2>
  8a976e:	48 8d 45 df          	lea    rax,[rbp-0x21]
  8a9772:	48 89 c7             	mov    rdi,rax
  8a9775:	e8 5e 2b ba ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  8a977a:	48 8b 05 07 3f 5e 01 	mov    rax,QWORD PTR [rip+0x15e3f07]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  8a9781:	48 89 c2             	mov    rdx,rax
  8a9784:	be 00 00 00 00       	mov    esi,0x0
  8a9789:	48 8d 3d f6 a2 ff ff 	lea    rdi,[rip+0xffffffffffffa2f6]        # 8a3a86 <_ZN12KGlobalValueD1Ev@@Base+0x592>
  8a9790:	e8 63 25 ba ff       	call   44bcf8 <__cxa_atexit@plt>
  8a9795:	48 8b 05 cc 20 5e 01 	mov    rax,QWORD PTR [rip+0x15e20cc]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a979c:	48 89 c7             	mov    rdi,rax
  8a979f:	e8 2e 01 00 00       	call   8a98d2 <_ZN12KGlobalValueD1Ev@@Base+0x63de>
  8a97a4:	48 8b 05 5d 33 5e 01 	mov    rax,QWORD PTR [rip+0x15e335d]        # 1e8cb08 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x15e1ce0>
  8a97ab:	48 8b 15 d6 3e 5e 01 	mov    rdx,QWORD PTR [rip+0x15e3ed6]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  8a97b2:	48 8b 0d af 20 5e 01 	mov    rcx,QWORD PTR [rip+0x15e20af]        # 1e8b868 <Lua_mapFuncLib@@Base-0xfee678>
  8a97b9:	48 89 ce             	mov    rsi,rcx
  8a97bc:	48 89 c7             	mov    rdi,rax
  8a97bf:	e8 34 25 ba ff       	call   44bcf8 <__cxa_atexit@plt>
