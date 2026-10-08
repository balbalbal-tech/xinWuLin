
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e393c9 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2db45>:
  e393c9:	c7 45 94 00 00 00 00 	mov    DWORD PTR [rbp-0x6c],0x0
  e393d0:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e393d7:	48 89 c7             	mov    rdi,rax
  e393da:	e8 18 b9 14 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e393df:	83 f8 07             	cmp    eax,0x7
  e393e2:	7e 1f                	jle    e39403 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2db7f>
  e393e4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e393eb:	be 08 00 00 00       	mov    esi,0x8
  e393f0:	48 89 c7             	mov    rdi,rax
  e393f3:	e8 9d c0 14 00       	call   f85495 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3b51>
  e393f8:	85 c0                	test   eax,eax
  e393fa:	74 07                	je     e39403 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2db7f>
  e393fc:	b8 01 00 00 00       	mov    eax,0x1
  e39401:	eb 05                	jmp    e39408 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2db84>
  e39403:	b8 00 00 00 00       	mov    eax,0x0
  e39408:	84 c0                	test   al,al
  e3940a:	74 1b                	je     e39427 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2dba3>
  e3940c:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e39413:	be 08 00 00 00       	mov    esi,0x8
  e39418:	48 89 c7             	mov    rdi,rax
  e3941b:	e8 7a c2 14 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e39420:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e39424:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
