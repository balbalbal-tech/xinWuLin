
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064926e <_ZN11KResListSvrD1Ev@@Base+0x1f0be>:
  64926e:	55                                              	push   rbp
  64926f:	48 89 e5                                        	mov    rbp,rsp
  649272:	53                                              	push   rbx
  649273:	48 83 ec 28                                     	sub    rsp,0x28
  649277:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  64927b:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  64927f:	c6 45 e0 8d                                     	mov    BYTE PTR [rbp-0x20],0x8d
  649283:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  649287:	8b 80 38 68 00 00                               	mov    eax,DWORD PTR [rax+0x6838]
  64928d:	89 45 e1                                        	mov    DWORD PTR [rbp-0x1f],eax
  649290:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  649294:	8b 80 3c 68 00 00                               	mov    eax,DWORD PTR [rax+0x683c]
  64929a:	89 45 e5                                        	mov    DWORD PTR [rbp-0x1b],eax
  64929d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6492a1:	8b 80 40 68 00 00                               	mov    eax,DWORD PTR [rax+0x6840]
  6492a7:	89 45 e9                                        	mov    DWORD PTR [rbp-0x17],eax
  6492aa:	48 8b 05 17 52 84 01                            	mov    rax,QWORD PTR [rip+0x1845217]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6492b1:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  6492b8:	48 85 c0                                        	test   rax,rax
  6492bb:	74 28                                           	je     6492e5 <_ZN11KResListSvrD1Ev@@Base+0x1f135>
  6492bd:	48 8b 05 04 52 84 01                            	mov    rax,QWORD PTR [rip+0x1845204]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6492c4:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  6492cb:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  6492cf:	8b 8a fc 02 00 00                               	mov    ecx,DWORD PTR [rdx+0x2fc]
  6492d5:	48 8d 5d e0                                     	lea    rbx,[rbp-0x20]
  6492d9:	ba 0d 00 00 00                                  	mov    edx,0xd
  6492de:	48 89 de                                        	mov    rsi,rbx
  6492e1:	89 cf                                           	mov    edi,ecx
  6492e3:	ff d0                                           	call   rax
  6492e5:	48 83 c4 28                                     	add    rsp,0x28
  6492e9:	5b                                              	pop    rbx
  6492ea:	c9                                              	leave
  6492eb:	c3                                              	ret
