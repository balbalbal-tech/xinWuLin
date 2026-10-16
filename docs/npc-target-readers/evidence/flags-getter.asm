
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>:
  4d48e2:	55                   	push   rbp
  4d48e3:	48 89 e5             	mov    rbp,rsp
  4d48e6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d48ea:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d48ed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d48f1:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  4d48f7:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4d48fa:	21 d0                	and    eax,edx
  4d48fc:	85 c0                	test   eax,eax
  4d48fe:	0f 95 c0             	setne  al
  4d4901:	0f b6 c0             	movzx  eax,al
  4d4904:	c9                   	leave
  4d4905:	c3                   	ret
