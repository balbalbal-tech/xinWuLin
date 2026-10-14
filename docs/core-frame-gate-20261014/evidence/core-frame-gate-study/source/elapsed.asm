
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>:
  f6299e:	55                                              	push   rbp
  f6299f:	48 89 e5                                        	mov    rbp,rsp
  f629a2:	53                                              	push   rbx
  f629a3:	48 83 ec 28                                     	sub    rsp,0x28
  f629a7:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  f629ab:	48 8d 45 e0                                     	lea    rax,[rbp-0x20]
  f629af:	be 00 00 00 00                                  	mov    esi,0x0
  f629b4:	48 89 c7                                        	mov    rdi,rax
  f629b7:	e8 8c 8b 4e ff                                  	call   44b548 <gettimeofday@plt>
  f629bc:	48 8b 55 e0                                     	mov    rdx,QWORD PTR [rbp-0x20]
  f629c0:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  f629c4:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  f629c7:	48 89 d1                                        	mov    rcx,rdx
  f629ca:	48 29 c1                                        	sub    rcx,rax
  f629cd:	48 89 c8                                        	mov    rax,rcx
  f629d0:	69 d8 e8 03 00 00                               	imul   ebx,eax,0x3e8
  f629d6:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  f629da:	48 ba cf f7 53 e3 a5 9b c4 20                   	movabs rdx,0x20c49ba5e353f7cf
  f629e4:	48 89 c8                                        	mov    rax,rcx
  f629e7:	48 f7 ea                                        	imul   rdx
  f629ea:	48 c1 fa 07                                     	sar    rdx,0x7
  f629ee:	48 89 c8                                        	mov    rax,rcx
  f629f1:	48 c1 f8 3f                                     	sar    rax,0x3f
  f629f5:	48 89 d1                                        	mov    rcx,rdx
  f629f8:	48 29 c1                                        	sub    rcx,rax
  f629fb:	48 89 c8                                        	mov    rax,rcx
  f629fe:	8d 04 03                                        	lea    eax,[rbx+rax*1]
  f62a01:	48 83 c4 28                                     	add    rsp,0x28
  f62a05:	5b                                              	pop    rbx
  f62a06:	c9                                              	leave
  f62a07:	c3                                              	ret
