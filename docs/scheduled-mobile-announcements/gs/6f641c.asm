
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f641c <_ZN11KSortScriptD1Ev@@Base+0xb30>:
  6f641c:	55                                              	push   rbp
  6f641d:	48 89 e5                                        	mov    rbp,rsp
  6f6420:	48 83 ec 20                                     	sub    rsp,0x20
  6f6424:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6f6428:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6f642b:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6f642f:	75 07                                           	jne    6f6438 <_ZN11KSortScriptD1Ev@@Base+0xb4c>
  6f6431:	b8 00 00 00 00                                  	mov    eax,0x0
  6f6436:	eb 51                                           	jmp    6f6489 <_ZN11KSortScriptD1Ev@@Base+0xb9d>
  6f6438:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6f643c:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6f643f:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6f6442:	89 d6                                           	mov    esi,edx
  6f6444:	48 89 c7                                        	mov    rdi,rax
  6f6447:	e8 b6 1e 87 00                                  	call   f68302 <_ZN8KMemListD1Ev@@Base+0x76c0>
  6f644c:	48 89 45 f8                                     	mov    QWORD PTR [rbp-0x8],rax
  6f6450:	48 83 7d f8 00                                  	cmp    QWORD PTR [rbp-0x8],0x0
  6f6455:	75 22                                           	jne    6f6479 <_ZN11KSortScriptD1Ev@@Base+0xb8d>
  6f6457:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6f645a:	89 c2                                           	mov    edx,eax
  6f645c:	48 8d 35 1d e6 cd 00                            	lea    rsi,[rip+0xcde61d]        # 13d4a80 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0x12e20>
  6f6463:	bf 03 00 00 01                                  	mov    edi,0x1000003
  6f6468:	b8 00 00 00 00                                  	mov    eax,0x0
  6f646d:	e8 2a 9e 86 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6f6472:	b8 00 00 00 00                                  	mov    eax,0x0
  6f6477:	eb 10                                           	jmp    6f6489 <_ZN11KSortScriptD1Ev@@Base+0xb9d>
  6f6479:	48 8b 05 e0 79 79 01                            	mov    rax,QWORD PTR [rip+0x17979e0]        # 1e8de60 <g_dwLastGetScriptID@@Base-0x9644c0>
  6f6480:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  6f6483:	89 10                                           	mov    DWORD PTR [rax],edx
  6f6485:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  6f6489:	c9                                              	leave
  6f648a:	c3                                              	ret
