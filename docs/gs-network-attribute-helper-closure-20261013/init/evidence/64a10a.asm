
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064a10a <_ZN11KResListSvrD1Ev@@Base+0x1ff5a>:
  64a10a:	55                                              	push   rbp
  64a10b:	48 89 e5                                        	mov    rbp,rsp
  64a10e:	41 54                                           	push   r12
  64a110:	53                                              	push   rbx
  64a111:	48 81 ec b0 2e 09 00                            	sub    rsp,0x92eb0
  64a118:	48 89 bd 58 d1 f6 ff                            	mov    QWORD PTR [rbp-0x92ea8],rdi
  64a11f:	48 89 b5 50 d1 f6 ff                            	mov    QWORD PTR [rbp-0x92eb0],rsi
  64a126:	48 89 95 48 d1 f6 ff                            	mov    QWORD PTR [rbp-0x92eb8],rdx
  64a12d:	48 8d 85 60 d1 f6 ff                            	lea    rax,[rbp-0x92ea0]
  64a134:	48 89 c7                                        	mov    rdi,rax
  64a137:	e8 d4 ee e8 ff                                  	call   4d9010 <_ZN12KNpcTemplateD1Ev@@Base+0x866>
  64a13c:	48 8b 85 48 d1 f6 ff                            	mov    rax,QWORD PTR [rbp-0x92eb8]
  64a143:	8b 80 50 01 00 00                               	mov    eax,DWORD PTR [rax+0x150]
  64a149:	89 85 5c d4 f6 ff                               	mov    DWORD PTR [rbp-0x92ba4],eax
  64a14f:	48 8d 95 60 d1 f6 ff                            	lea    rdx,[rbp-0x92ea0]
  64a156:	48 8b 8d 50 d1 f6 ff                            	mov    rcx,QWORD PTR [rbp-0x92eb0]
  64a15d:	48 8b 85 58 d1 f6 ff                            	mov    rax,QWORD PTR [rbp-0x92ea8]
  64a164:	48 89 ce                                        	mov    rsi,rcx
  64a167:	48 89 c7                                        	mov    rdi,rax
  64a16a:	e8 31 f4 ff ff                                  	call   6495a0 <_ZN11KResListSvrD1Ev@@Base+0x1f3f0>
  64a16f:	eb 22                                           	jmp    64a193 <_ZN11KResListSvrD1Ev@@Base+0x1ffe3>
  64a171:	89 d3                                           	mov    ebx,edx
  64a173:	49 89 c4                                        	mov    r12,rax
  64a176:	48 8d 85 60 d1 f6 ff                            	lea    rax,[rbp-0x92ea0]
  64a17d:	48 89 c7                                        	mov    rdi,rax
  64a180:	e8 17 01 e9 ff                                  	call   4da29c <_ZN12KNpcTemplateD1Ev@@Base+0x1af2>
  64a185:	4c 89 e0                                        	mov    rax,r12
  64a188:	48 63 d3                                        	movsxd rdx,ebx
  64a18b:	48 89 c7                                        	mov    rdi,rax
  64a18e:	e8 95 16 e0 ff                                  	call   44b828 <_Unwind_Resume@plt>
  64a193:	48 8d 85 60 d1 f6 ff                            	lea    rax,[rbp-0x92ea0]
  64a19a:	48 89 c7                                        	mov    rdi,rax
  64a19d:	e8 fa 00 e9 ff                                  	call   4da29c <_ZN12KNpcTemplateD1Ev@@Base+0x1af2>
  64a1a2:	48 81 c4 b0 2e 09 00                            	add    rsp,0x92eb0
  64a1a9:	5b                                              	pop    rbx
  64a1aa:	41 5c                                           	pop    r12
  64a1ac:	c9                                              	leave
  64a1ad:	c3                                              	ret
