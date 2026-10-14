
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e6ea8 <_ZN12KNpcTemplateD1Ev@@Base+0xe6fe>:
  4e6ea8:	55                                              	push   rbp
  4e6ea9:	48 89 e5                                        	mov    rbp,rsp
  4e6eac:	48 83 ec 10                                     	sub    rsp,0x10
  4e6eb0:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4e6eb4:	48 89 75 f0                                     	mov    QWORD PTR [rbp-0x10],rsi
  4e6eb8:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6ebc:	48 8b 80 a8 00 00 00                            	mov    rax,QWORD PTR [rax+0xa8]
  4e6ec3:	48 85 c0                                        	test   rax,rax
  4e6ec6:	75 11                                           	jne    4e6ed9 <_ZN12KNpcTemplateD1Ev@@Base+0xe72f>
  4e6ec8:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6ecc:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6ed0:	48 89 90 a8 00 00 00                            	mov    QWORD PTR [rax+0xa8],rdx
  4e6ed7:	eb 5d                                           	jmp    4e6f36 <_ZN12KNpcTemplateD1Ev@@Base+0xe78c>
  4e6ed9:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6edd:	48 8b 80 a8 00 00 00                            	mov    rax,QWORD PTR [rax+0xa8]
  4e6ee4:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6ee8:	48 89 d1                                        	mov    rcx,rdx
  4e6eeb:	48 29 c1                                        	sub    rcx,rax
  4e6eee:	48 89 c8                                        	mov    rax,rcx
  4e6ef1:	48 83 f8 3b                                     	cmp    rax,0x3b
  4e6ef5:	7e 3f                                           	jle    4e6f36 <_ZN12KNpcTemplateD1Ev@@Base+0xe78c>
  4e6ef7:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6efb:	41 b9 00 00 00 00                               	mov    r9d,0x0
  4e6f01:	41 b8 3c 00 00 00                               	mov    r8d,0x3c
  4e6f07:	48 8d 0d bd cd e7 00                            	lea    rcx,[rip+0xe7cdbd]        # 1363ccb <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x7cb>
  4e6f0e:	48 8d 15 67 cd e7 00                            	lea    rdx,[rip+0xe7cd67]        # 1363c7c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x77c>
  4e6f15:	48 89 c6                                        	mov    rsi,rax
  4e6f18:	48 8b 05 c9 5a 9a 01                            	mov    rax,QWORD PTR [rip+0x19a5ac9]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4e6f1f:	48 89 c7                                        	mov    rdi,rax
  4e6f22:	e8 5f ad fc ff                                  	call   4b1c86 <Decrypt@@Base+0x44b7>
  4e6f27:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6f2b:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6f2f:	48 89 90 a8 00 00 00                            	mov    QWORD PTR [rax+0xa8],rdx
  4e6f36:	c9                                              	leave
  4e6f37:	c3                                              	ret
