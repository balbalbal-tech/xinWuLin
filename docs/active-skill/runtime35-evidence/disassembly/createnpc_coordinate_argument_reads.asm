
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000e392d7 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2da53>:
  e392d7:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e392de:	be 04 00 00 00       	mov    esi,0x4
  e392e3:	48 89 c7             	mov    rdi,rax
  e392e6:	e8 af c3 14 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e392eb:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e392ef:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  e392f2:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  e392f9:	be 05 00 00 00       	mov    esi,0x5
  e392fe:	48 89 c7             	mov    rdi,rax
  e39301:	e8 94 c3 14 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e39306:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e3930a:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
