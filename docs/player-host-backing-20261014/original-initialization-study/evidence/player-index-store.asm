
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dcf06 <_ZN12KNpcTemplateD1Ev@@Base+0x475c>:
  4dcf06:	55                                              	push   rbp
  4dcf07:	48 89 e5                                        	mov    rbp,rsp
  4dcf0a:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4dcf0e:	89 75 f4                                        	mov    DWORD PTR [rbp-0xc],esi
  4dcf11:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4dcf15:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  4dcf18:	89 50 0c                                        	mov    DWORD PTR [rax+0xc],edx
  4dcf1b:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4dcf1f:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  4dcf22:	89 90 60 5f 00 00                               	mov    DWORD PTR [rax+0x5f60],edx
  4dcf28:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4dcf2c:	8b 55 f4                                        	mov    edx,DWORD PTR [rbp-0xc]
  4dcf2f:	89 90 b8 5f 00 00                               	mov    DWORD PTR [rax+0x5fb8],edx
  4dcf35:	c9                                              	leave
  4dcf36:	c3                                              	ret
