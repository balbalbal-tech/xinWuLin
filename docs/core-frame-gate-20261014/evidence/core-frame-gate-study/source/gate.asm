
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b2e5 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x133>:
  67b2e5:	55                                              	push   rbp
  67b2e6:	48 89 e5                                        	mov    rbp,rsp
  67b2e9:	53                                              	push   rbx
  67b2ea:	48 83 ec 58                                     	sub    rsp,0x58
  67b2ee:	89 7d dc                                        	mov    DWORD PTR [rbp-0x24],edi
  67b2f1:	c7 45 e0 00 00 00 00                            	mov    DWORD PTR [rbp-0x20],0x0
  67b2f8:	48 8b 05 c9 31 81 01                            	mov    rax,QWORD PTR [rip+0x18131c9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b2ff:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  67b302:	48 8b 05 bf 31 81 01                            	mov    rax,QWORD PTR [rip+0x18131bf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b309:	8b 40 20                                        	mov    eax,DWORD PTR [rax+0x20]
  67b30c:	89 d1                                           	mov    ecx,edx
  67b30e:	29 c1                                           	sub    ecx,eax
  67b310:	89 c8                                           	mov    eax,ecx
  67b312:	69 d0 e8 03 00 00                               	imul   edx,eax,0x3e8
  67b318:	48 8b 05 a9 31 81 01                            	mov    rax,QWORD PTR [rip+0x18131a9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b31f:	8b 80 08 ef 12 00                               	mov    eax,DWORD PTR [rax+0x12ef08]
  67b325:	0f af 45 dc                                     	imul   eax,DWORD PTR [rbp-0x24]
  67b329:	89 d1                                           	mov    ecx,edx
  67b32b:	29 c1                                           	sub    ecx,eax
  67b32d:	89 c8                                           	mov    eax,ecx
  67b32f:	85 c0                                           	test   eax,eax
  67b331:	7f 0a                                           	jg     67b33d <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x18b>
  67b333:	b8 01 00 00 00                                  	mov    eax,0x1
  67b338:	e9 fd 00 00 00                                  	jmp    67b43a <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x288>
  67b33d:	e8 96 fa dc ff                                  	call   44add8 <clock@plt>
  67b342:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  67b345:	8b 05 a5 f7 02 02                               	mov    eax,DWORD PTR [rip+0x202f7a5]        # 26aaaf0 <_ZN10TSingletonI14RequrieHandlerE12ms_pInstanceE@@Base+0x20858>
  67b34b:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  67b34e:	89 d1                                           	mov    ecx,edx
  67b350:	29 c1                                           	sub    ecx,eax
  67b352:	89 c8                                           	mov    eax,ecx
  67b354:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  67b357:	8b 05 97 f7 02 02                               	mov    eax,DWORD PTR [rip+0x202f797]        # 26aaaf4 <_ZN10TSingletonI14RequrieHandlerE12ms_pInstanceE@@Base+0x2085c>
  67b35d:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  67b360:	89 d1                                           	mov    ecx,edx
  67b362:	29 c1                                           	sub    ecx,eax
  67b364:	89 c8                                           	mov    eax,ecx
  67b366:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  67b369:	81 7d e8 3f 42 0f 00                            	cmp    DWORD PTR [rbp-0x18],0xf423f
  67b370:	0f 86 af 00 00 00                               	jbe    67b425 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x273>
  67b376:	8b 05 74 f7 02 02                               	mov    eax,DWORD PTR [rip+0x202f774]        # 26aaaf0 <_ZN10TSingletonI14RequrieHandlerE12ms_pInstanceE@@Base+0x20858>
  67b37c:	85 c0                                           	test   eax,eax
  67b37e:	0f 84 a1 00 00 00                               	je     67b425 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x273>
  67b384:	48 8b 05 3d 31 81 01                            	mov    rax,QWORD PTR [rip+0x181313d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b38b:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  67b38e:	48 8b 05 33 31 81 01                            	mov    rax,QWORD PTR [rip+0x1813133]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b395:	8b 40 20                                        	mov    eax,DWORD PTR [rax+0x20]
  67b398:	89 d1                                           	mov    ecx,edx
  67b39a:	29 c1                                           	sub    ecx,eax
  67b39c:	89 c8                                           	mov    eax,ecx
  67b39e:	69 d0 e8 03 00 00                               	imul   edx,eax,0x3e8
  67b3a4:	48 8b 05 1d 31 81 01                            	mov    rax,QWORD PTR [rip+0x181311d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b3ab:	8b 80 08 ef 12 00                               	mov    eax,DWORD PTR [rax+0x12ef08]
  67b3b1:	0f af 45 dc                                     	imul   eax,DWORD PTR [rbp-0x24]
  67b3b5:	89 d7                                           	mov    edi,edx
  67b3b7:	29 c7                                           	sub    edi,eax
  67b3b9:	48 8b 05 08 31 81 01                            	mov    rax,QWORD PTR [rip+0x1813108]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b3c0:	8b 90 08 ef 12 00                               	mov    edx,DWORD PTR [rax+0x12ef08]
  67b3c6:	48 8b 05 fb 30 81 01                            	mov    rax,QWORD PTR [rip+0x18130fb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b3cd:	8b 70 20                                        	mov    esi,DWORD PTR [rax+0x20]
  67b3d0:	48 8b 05 f1 30 81 01                            	mov    rax,QWORD PTR [rip+0x18130f1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b3d7:	8b 58 1c                                        	mov    ebx,DWORD PTR [rax+0x1c]
  67b3da:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  67b3dd:	8b 4d ec                                        	mov    ecx,DWORD PTR [rbp-0x14]
  67b3e0:	89 4c 24 20                                     	mov    DWORD PTR [rsp+0x20],ecx
  67b3e4:	8b 4d e8                                        	mov    ecx,DWORD PTR [rbp-0x18]
  67b3e7:	89 4c 24 18                                     	mov    DWORD PTR [rsp+0x18],ecx
  67b3eb:	8b 4d e4                                        	mov    ecx,DWORD PTR [rbp-0x1c]
  67b3ee:	89 4c 24 10                                     	mov    DWORD PTR [rsp+0x10],ecx
  67b3f2:	89 7c 24 08                                     	mov    DWORD PTR [rsp+0x8],edi
  67b3f6:	89 14 24                                        	mov    DWORD PTR [rsp],edx
  67b3f9:	41 89 f1                                        	mov    r9d,esi
  67b3fc:	41 89 d8                                        	mov    r8d,ebx
  67b3ff:	89 c1                                           	mov    ecx,eax
  67b401:	48 8d 15 d8 41 d3 00                            	lea    rdx,[rip+0xd341d8]        # 13af5e0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4c0e0>
  67b408:	48 8d 35 f9 25 d3 00                            	lea    rsi,[rip+0xd325f9]        # 13ada08 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4a508>
  67b40f:	bf 04 00 00 00                                  	mov    edi,0x4
  67b414:	b8 00 00 00 00                                  	mov    eax,0x0
  67b419:	e8 7e 4e 8e 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  67b41e:	c7 45 e0 01 00 00 00                            	mov    DWORD PTR [rbp-0x20],0x1
  67b425:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  67b428:	89 05 c2 f6 02 02                               	mov    DWORD PTR [rip+0x202f6c2],eax        # 26aaaf0 <_ZN10TSingletonI14RequrieHandlerE12ms_pInstanceE@@Base+0x20858>
  67b42e:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  67b431:	89 05 bd f6 02 02                               	mov    DWORD PTR [rip+0x202f6bd],eax        # 26aaaf4 <_ZN10TSingletonI14RequrieHandlerE12ms_pInstanceE@@Base+0x2085c>
  67b437:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  67b43a:	48 83 c4 58                                     	add    rsp,0x58
  67b43e:	5b                                              	pop    rbx
  67b43f:	c9                                              	leave
  67b440:	c3                                              	ret
