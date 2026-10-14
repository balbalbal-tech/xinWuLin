
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca324 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb2aa>:
  4ca324:	55                                              	push   rbp
  4ca325:	48 89 e5                                        	mov    rbp,rsp
  4ca328:	53                                              	push   rbx
  4ca329:	48 83 ec 38                                     	sub    rsp,0x38
  4ca32d:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  4ca331:	89 75 c4                                        	mov    DWORD PTR [rbp-0x3c],esi
  4ca334:	89 55 c0                                        	mov    DWORD PTR [rbp-0x40],edx
  4ca337:	83 7d c4 00                                     	cmp    DWORD PTR [rbp-0x3c],0x0
  4ca33b:	0f 8e d4 01 00 00                               	jle    4ca515 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb49b>
  4ca341:	48 8b 05 08 0f 9c 01                            	mov    rax,QWORD PTR [rip+0x19c0f08]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4ca348:	8b 40 08                                        	mov    eax,DWORD PTR [rax+0x8]
  4ca34b:	3b 45 c4                                        	cmp    eax,DWORD PTR [rbp-0x3c]
  4ca34e:	0f 8e c4 01 00 00                               	jle    4ca518 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb49e>
  4ca354:	48 8b 05 6d 41 9c 01                            	mov    rax,QWORD PTR [rip+0x19c416d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca35b:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  4ca362:	8b 55 c4                                        	mov    edx,DWORD PTR [rbp-0x3c]
  4ca365:	89 d6                                           	mov    esi,edx
  4ca367:	48 89 c7                                        	mov    rdi,rax
  4ca36a:	e8 bf 10 ff ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4ca36f:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  4ca373:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  4ca378:	0f 84 9b 01 00 00                               	je     4ca519 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb49f>
  4ca37e:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca382:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  4ca385:	85 c0                                           	test   eax,eax
  4ca387:	0f 88 36 01 00 00                               	js     4ca4c3 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb449>
  4ca38d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca391:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  4ca394:	85 c0                                           	test   eax,eax
  4ca396:	0f 88 27 01 00 00                               	js     4ca4c3 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb449>
  4ca39c:	83 7d c0 00                                     	cmp    DWORD PTR [rbp-0x40],0x0
  4ca3a0:	0f 84 1d 01 00 00                               	je     4ca4c3 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb449>
  4ca3a6:	c6 45 d0 29                                     	mov    BYTE PTR [rbp-0x30],0x29
  4ca3aa:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca3ae:	48 89 c7                                        	mov    rdi,rax
  4ca3b1:	e8 14 fb fe ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  4ca3b6:	89 45 d1                                        	mov    DWORD PTR [rbp-0x2f],eax
  4ca3b9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca3bd:	48 8d 55 d0                                     	lea    rdx,[rbp-0x30]
  4ca3c1:	41 b8 64 00 00 00                               	mov    r8d,0x64
  4ca3c7:	b9 09 00 00 00                                  	mov    ecx,0x9
  4ca3cc:	48 89 c6                                        	mov    rsi,rax
  4ca3cf:	48 8b 05 12 26 9c 01                            	mov    rax,QWORD PTR [rip+0x19c2612]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca3d6:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  4ca3dd:	e8 68 e0 17 00                                  	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  4ca3e2:	48 8b 05 7f 3b 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3b7f]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4ca3e9:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  4ca3ec:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca3f0:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  4ca3f3:	48 98                                           	cdqe
  4ca3f5:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  4ca3fc:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  4ca400:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  4ca404:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca408:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  4ca40b:	48 98                                           	cdqe
  4ca40d:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  4ca414:	48 01 c2                                        	add    rdx,rax
  4ca417:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  4ca41a:	89 c6                                           	mov    esi,eax
  4ca41c:	48 89 d7                                        	mov    rdi,rdx
  4ca41f:	e8 ae 4c 20 00                                  	call   6cf0d2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4dc8>
  4ca424:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca428:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  4ca42e:	83 f8 04                                        	cmp    eax,0x4
  4ca431:	74 10                                           	je     4ca443 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb3c9>
  4ca433:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca437:	48 89 c7                                        	mov    rdi,rax
  4ca43a:	e8 eb a4 00 00                                  	call   4d492a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x158b0>
  4ca43f:	85 c0                                           	test   eax,eax
  4ca441:	75 07                                           	jne    4ca44a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb3d0>
  4ca443:	b8 01 00 00 00                                  	mov    eax,0x1
  4ca448:	eb 05                                           	jmp    4ca44f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb3d5>
  4ca44a:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca44f:	84 c0                                           	test   al,al
  4ca451:	74 70                                           	je     4ca4c3 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb449>
  4ca453:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca457:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  4ca45d:	83 f8 04                                        	cmp    eax,0x4
  4ca460:	75 07                                           	jne    4ca469 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb3ef>
  4ca462:	b8 02 00 00 00                                  	mov    eax,0x2
  4ca467:	eb 05                                           	jmp    4ca46e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb3f4>
  4ca469:	b8 00 00 00 00                                  	mov    eax,0x0
  4ca46e:	48 8b 55 e8                                     	mov    rdx,QWORD PTR [rbp-0x18]
  4ca472:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  4ca478:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  4ca47c:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  4ca482:	48 8b 0d df 3a 9c 01                            	mov    rcx,QWORD PTR [rip+0x19c3adf]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4ca489:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  4ca48c:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  4ca490:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  4ca493:	48 63 c9                                        	movsxd rcx,ecx
  4ca496:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  4ca49d:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  4ca4a1:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  4ca4a5:	48 8b 4d e8                                     	mov    rcx,QWORD PTR [rbp-0x18]
  4ca4a9:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  4ca4ac:	48 63 c9                                        	movsxd rcx,ecx
  4ca4af:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  4ca4b6:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  4ca4ba:	89 c1                                           	mov    ecx,eax
  4ca4bc:	89 de                                           	mov    esi,ebx
  4ca4be:	e8 c9 5f 20 00                                  	call   6d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>
  4ca4c3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca4c7:	48 89 c7                                        	mov    rdi,rax
  4ca4ca:	e8 fb f9 fe ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  4ca4cf:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  4ca4d2:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4ca4d6:	48 8d 90 80 a8 12 00                            	lea    rdx,[rax+0x12a880]
  4ca4dd:	48 8d 45 e4                                     	lea    rax,[rbp-0x1c]
  4ca4e1:	48 89 c6                                        	mov    rsi,rax
  4ca4e4:	48 89 d7                                        	mov    rdi,rdx
  4ca4e7:	e8 ee aa 00 00                                  	call   4d4fda <_ZN9KBlueBossD1Ev@@Base+0x4f4>
  4ca4ec:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4ca4f0:	48 89 c7                                        	mov    rdi,rax
  4ca4f3:	e8 94 f4 0d 00                                  	call   5a998c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x780be>
  4ca4f8:	48 8b 05 c9 3f 9c 01                            	mov    rax,QWORD PTR [rip+0x19c3fc9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4ca4ff:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  4ca506:	8b 55 c4                                        	mov    edx,DWORD PTR [rbp-0x3c]
  4ca509:	89 d6                                           	mov    esi,edx
  4ca50b:	48 89 c7                                        	mov    rdi,rax
  4ca50e:	e8 ed aa 00 00                                  	call   4d5000 <_ZN9KBlueBossD1Ev@@Base+0x51a>
  4ca513:	eb 04                                           	jmp    4ca519 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb49f>
  4ca515:	90                                              	nop
  4ca516:	eb 01                                           	jmp    4ca519 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb49f>
  4ca518:	90                                              	nop
  4ca519:	48 83 c4 38                                     	add    rsp,0x38
  4ca51d:	5b                                              	pop    rbx
  4ca51e:	c9                                              	leave
  4ca51f:	c3                                              	ret
