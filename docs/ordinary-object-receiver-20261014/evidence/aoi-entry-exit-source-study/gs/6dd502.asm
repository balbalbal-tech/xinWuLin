
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006dd502 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x131f8>:
  6dd502:	55                                              	push   rbp
  6dd503:	48 89 e5                                        	mov    rbp,rsp
  6dd506:	53                                              	push   rbx
  6dd507:	48 83 ec 28                                     	sub    rsp,0x28
  6dd50b:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6dd50f:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6dd512:	89 55 e0                                        	mov    DWORD PTR [rbp-0x20],edx
  6dd515:	89 4d dc                                        	mov    DWORD PTR [rbp-0x24],ecx
  6dd518:	83 7d dc 00                                     	cmp    DWORD PTR [rbp-0x24],0x0
  6dd51c:	0f 8e a1 00 00 00                               	jle    6dd5c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132b9>
  6dd522:	81 7d dc 07 07 00 00                            	cmp    DWORD PTR [rbp-0x24],0x707
  6dd529:	0f 8f 97 00 00 00                               	jg     6dd5c6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132bc>
  6dd52f:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6dd533:	0f 88 90 00 00 00                               	js     6dd5c9 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132bf>
  6dd539:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6dd53c:	8b 4d e4                                        	mov    ecx,DWORD PTR [rbp-0x1c]
  6dd53f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd543:	89 ce                                           	mov    esi,ecx
  6dd545:	48 89 c7                                        	mov    rdi,rax
  6dd548:	e8 b3 05 00 00                                  	call   6ddb00 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f6>
  6dd54d:	83 7d e0 ff                                     	cmp    DWORD PTR [rbp-0x20],0xffffffff
  6dd551:	75 54                                           	jne    6dd5a7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1329d>
  6dd553:	48 8d 3d fe 26 cf 00                            	lea    rdi,[rip+0xcf26fe]        # 13cfc58 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xdff8>
  6dd55a:	e8 09 ea d6 ff                                  	call   44bf68 <puts@plt>
  6dd55f:	48 8b 05 62 0f 7b 01                            	mov    rax,QWORD PTR [rip+0x17b0f62]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6dd566:	48 8b 80 28 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b28]
  6dd56d:	48 85 c0                                        	test   rax,rax
  6dd570:	74 5a                                           	je     6dd5cc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c2>
  6dd572:	48 8b 05 4f 0f 7b 01                            	mov    rax,QWORD PTR [rip+0x17b0f4f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6dd579:	48 8b 98 28 0b 13 00                            	mov    rbx,QWORD PTR [rax+0x130b28]
  6dd580:	48 8b 05 41 0f 7b 01                            	mov    rax,QWORD PTR [rip+0x17b0f41]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6dd587:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6dd58e:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6dd591:	89 d6                                           	mov    esi,edx
  6dd593:	48 89 c7                                        	mov    rdi,rax
  6dd596:	e8 a1 79 df ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6dd59b:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  6dd5a1:	89 c7                                           	mov    edi,eax
  6dd5a3:	ff d3                                           	call   rbx
  6dd5a5:	eb 26                                           	jmp    6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5a7:	83 7d e0 00                                     	cmp    DWORD PTR [rbp-0x20],0x0
  6dd5ab:	78 20                                           	js     6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5ad:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6dd5b0:	8b 4d e0                                        	mov    ecx,DWORD PTR [rbp-0x20]
  6dd5b3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6dd5b7:	89 ce                                           	mov    esi,ecx
  6dd5b9:	48 89 c7                                        	mov    rdi,rax
  6dd5bc:	e8 03 04 00 00                                  	call   6dd9c4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136ba>
  6dd5c1:	eb 0a                                           	jmp    6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5c3:	90                                              	nop
  6dd5c4:	eb 07                                           	jmp    6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5c6:	90                                              	nop
  6dd5c7:	eb 04                                           	jmp    6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5c9:	90                                              	nop
  6dd5ca:	eb 01                                           	jmp    6dd5cd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x132c3>
  6dd5cc:	90                                              	nop
  6dd5cd:	48 83 c4 28                                     	add    rsp,0x28
  6dd5d1:	5b                                              	pop    rbx
  6dd5d2:	c9                                              	leave
  6dd5d3:	c3                                              	ret
