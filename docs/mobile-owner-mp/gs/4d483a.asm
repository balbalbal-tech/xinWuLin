
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>:
  4d483a:	55                                              	push   rbp
  4d483b:	48 89 e5                                        	mov    rbp,rsp
  4d483e:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4d4842:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  4d4845:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  4d4848:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4d484c:	48 63 d2                                        	movsxd rdx,edx
  4d484f:	8b 04 90                                        	mov    eax,DWORD PTR [rax+rdx*4]
  4d4852:	c9                                              	leave
  4d4853:	c3                                              	ret
