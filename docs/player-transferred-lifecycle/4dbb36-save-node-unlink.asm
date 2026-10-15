
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dbb36 <_ZN12KNpcTemplateD1Ev@@Base+0x338c>:
  4dbb36:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dbb3a:	c7 80 b8 5f 00 00 00 	mov    DWORD PTR [rax+0x5fb8],0x0
  4dbb41:	00 00 00 
  4dbb44:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dbb48:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4dbb4e:	48 89 c7             	mov    rdi,rax
  4dbb51:	e8 86 8c ff ff       	call   4d47dc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15762>
  4dbb56:	85 c0                	test   eax,eax
  4dbb58:	0f 95 c0             	setne  al
  4dbb5b:	84 c0                	test   al,al
  4dbb5d:	74 12                	je     4dbb71 <_ZN12KNpcTemplateD1Ev@@Base+0x33c7>
  4dbb5f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4dbb63:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4dbb69:	48 89 c7             	mov    rdi,rax
  4dbb6c:	e8 d3 67 01 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
