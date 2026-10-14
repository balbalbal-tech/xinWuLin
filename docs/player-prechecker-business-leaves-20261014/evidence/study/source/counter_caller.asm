
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc368 <_ZN12KNpcTemplateD1Ev@@Base+0x3bbe>:
  4dc368:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc36c:	8b 80 30 68 00 00                               	mov    eax,DWORD PTR [rax+0x6830]
  4dc372:	83 f8 01                                        	cmp    eax,0x1
  4dc375:	75 1d                                           	jne    4dc394 <_ZN12KNpcTemplateD1Ev@@Base+0x3bea>
  4dc377:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4dc37b:	0f b7 80 d6 00 00 00                            	movzx  eax,WORD PTR [rax+0xd6]
  4dc382:	66 83 f8 36                                     	cmp    ax,0x36
  4dc386:	7e 0c                                           	jle    4dc394 <_ZN12KNpcTemplateD1Ev@@Base+0x3bea>
  4dc388:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc38c:	48 89 c7                                        	mov    rdi,rax
  4dc38f:	e8 ee a8 00 00                                  	call   4e6c82 <_ZN12KNpcTemplateD1Ev@@Base+0xe4d8>
