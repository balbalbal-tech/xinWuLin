
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e6e18 <_ZN12KNpcTemplateD1Ev@@Base+0xe66e>:
  4e6e18:	55                                              	push   rbp
  4e6e19:	48 89 e5                                        	mov    rbp,rsp
  4e6e1c:	48 83 ec 10                                     	sub    rsp,0x10
  4e6e20:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4e6e24:	48 89 75 f0                                     	mov    QWORD PTR [rbp-0x10],rsi
  4e6e28:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6e2c:	48 8b 80 a0 00 00 00                            	mov    rax,QWORD PTR [rax+0xa0]
  4e6e33:	48 85 c0                                        	test   rax,rax
  4e6e36:	75 11                                           	jne    4e6e49 <_ZN12KNpcTemplateD1Ev@@Base+0xe69f>
  4e6e38:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6e3c:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6e40:	48 89 90 a0 00 00 00                            	mov    QWORD PTR [rax+0xa0],rdx
  4e6e47:	eb 5d                                           	jmp    4e6ea6 <_ZN12KNpcTemplateD1Ev@@Base+0xe6fc>
  4e6e49:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6e4d:	48 8b 80 a0 00 00 00                            	mov    rax,QWORD PTR [rax+0xa0]
  4e6e54:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6e58:	48 89 d1                                        	mov    rcx,rdx
  4e6e5b:	48 29 c1                                        	sub    rcx,rax
  4e6e5e:	48 89 c8                                        	mov    rax,rcx
  4e6e61:	48 83 f8 04                                     	cmp    rax,0x4
  4e6e65:	7e 3f                                           	jle    4e6ea6 <_ZN12KNpcTemplateD1Ev@@Base+0xe6fc>
  4e6e67:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6e6b:	41 b9 00 00 00 00                               	mov    r9d,0x0
  4e6e71:	41 b8 05 00 00 00                               	mov    r8d,0x5
  4e6e77:	48 8d 0d 24 ce e7 00                            	lea    rcx,[rip+0xe7ce24]        # 1363ca2 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x7a2>
  4e6e7e:	48 8d 15 28 ce e7 00                            	lea    rdx,[rip+0xe7ce28]        # 1363cad <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x7ad>
  4e6e85:	48 89 c6                                        	mov    rsi,rax
  4e6e88:	48 8b 05 59 5b 9a 01                            	mov    rax,QWORD PTR [rip+0x19a5b59]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4e6e8f:	48 89 c7                                        	mov    rdi,rax
  4e6e92:	e8 ef ad fc ff                                  	call   4b1c86 <Decrypt@@Base+0x44b7>
  4e6e97:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4e6e9b:	48 8b 55 f0                                     	mov    rdx,QWORD PTR [rbp-0x10]
  4e6e9f:	48 89 90 a0 00 00 00                            	mov    QWORD PTR [rax+0xa0],rdx
  4e6ea6:	c9                                              	leave
  4e6ea7:	c3                                              	ret
