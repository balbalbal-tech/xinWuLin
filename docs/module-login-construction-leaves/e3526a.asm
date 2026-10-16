
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>:
  e3526a:	55                   	push   rbp
  e3526b:	48 89 e5             	mov    rbp,rsp
  e3526e:	48 83 ec 20          	sub    rsp,0x20
  e35272:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e35276:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e3527a:	48 8d 35 1d 55 71 00 	lea    rsi,[rip+0x71551d]        # 154a79e <__lzo_copyright@@Base+0x1fc5b>
  e35281:	48 89 c7             	mov    rdi,rax
  e35284:	e8 17 0b 15 00       	call   f85da0 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x445c>
  e35289:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e3528d:	48 89 c7             	mov    rdi,rax
  e35290:	e8 62 fa 14 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e35295:	89 c2                	mov    edx,eax
  e35297:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e3529b:	89 d6                	mov    esi,edx
  e3529d:	48 89 c7             	mov    rdi,rax
  e352a0:	e8 34 01 15 00       	call   f853d9 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3a95>
  e352a5:	83 f8 01             	cmp    eax,0x1
  e352a8:	0f 94 c0             	sete   al
  e352ab:	84 c0                	test   al,al
  e352ad:	74 0a                	je     e352b9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29a35>
  e352af:	b8 ff ff ff ff       	mov    eax,0xffffffff
  e352b4:	e9 8f 00 00 00       	jmp    e35348 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29ac4>
  e352b9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e352bd:	48 89 c7             	mov    rdi,rax
  e352c0:	e8 32 fa 14 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e352c5:	89 c2                	mov    edx,eax
  e352c7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e352cb:	89 d6                	mov    esi,edx
  e352cd:	48 89 c7             	mov    rdi,rax
  e352d0:	e8 c5 03 15 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e352d5:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e352d9:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  e352dc:	81 7d f4 07 07 00 00 	cmp    DWORD PTR [rbp-0xc],0x707
  e352e3:	7f 06                	jg     e352eb <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29a67>
  e352e5:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e352e9:	7f 07                	jg     e352f2 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29a6e>
  e352eb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  e352f0:	eb 56                	jmp    e35348 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29ac4>
  e352f2:	48 8b 05 cf 91 05 01 	mov    rax,QWORD PTR [rip+0x10591cf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e352f9:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e35300:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e35303:	89 d6                	mov    esi,edx
  e35305:	48 89 c7             	mov    rdi,rax
  e35308:	e8 2f fc 69 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e3530d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e35311:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e35316:	74 2b                	je     e35343 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29abf>
  e35318:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e3531c:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e35322:	48 8b 05 27 5f 05 01 	mov    rax,QWORD PTR [rip+0x1055f27]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  e35329:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  e3532c:	39 c2                	cmp    edx,eax
  e3532e:	7d 13                	jge    e35343 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29abf>
  e35330:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e35334:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  e3533a:	85 c0                	test   eax,eax
  e3533c:	78 05                	js     e35343 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29abf>
  e3533e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  e35341:	eb 05                	jmp    e35348 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29ac4>
  e35343:	b8 ff ff ff ff       	mov    eax,0xffffffff
  e35348:	c9                   	leave
  e35349:	c3                   	ret
