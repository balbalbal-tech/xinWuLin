
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006401f0 <_ZN11KResListSvrD1Ev@@Base+0x16040>:
  6401f0:	55                                              	push   rbp
  6401f1:	48 89 e5                                        	mov    rbp,rsp
  6401f4:	53                                              	push   rbx
  6401f5:	48 83 ec 68                                     	sub    rsp,0x68
  6401f9:	48 89 7d b8                                     	mov    QWORD PTR [rbp-0x48],rdi
  6401fd:	48 89 75 b0                                     	mov    QWORD PTR [rbp-0x50],rsi
  640201:	89 55 ac                                        	mov    DWORD PTR [rbp-0x54],edx
  640204:	89 4d a8                                        	mov    DWORD PTR [rbp-0x58],ecx
  640207:	44 89 45 a4                                     	mov    DWORD PTR [rbp-0x5c],r8d
  64020b:	44 89 4d a0                                     	mov    DWORD PTR [rbp-0x60],r9d
  64020f:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  640213:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  640216:	48 83 c0 10                                     	add    rax,0x10
  64021a:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  64021d:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  640221:	48 89 d7                                        	mov    rdi,rdx
  640224:	ff d0                                           	call   rax
  640226:	85 c0                                           	test   eax,eax
  640228:	0f 95 c0                                        	setne  al
  64022b:	84 c0                                           	test   al,al
  64022d:	0f 84 c0 03 00 00                               	je     6405f3 <_ZN11KResListSvrD1Ev@@Base+0x16443>
  640233:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  640237:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  64023b:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64023f:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640242:	85 c0                                           	test   eax,eax
  640244:	79 0a                                           	jns    640250 <_ZN11KResListSvrD1Ev@@Base+0x160a0>
  640246:	b8 00 00 00 00                                  	mov    eax,0x0
  64024b:	e9 a8 03 00 00                                  	jmp    6405f8 <_ZN11KResListSvrD1Ev@@Base+0x16448>
  640250:	48 8b 05 11 dd 84 01                            	mov    rax,QWORD PTR [rip+0x184dd11]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640257:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  64025a:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64025e:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640261:	48 98                                           	cdqe
  640263:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  64026a:	48 8d 3c 02                                     	lea    rdi,[rdx+rax*1]
  64026e:	4c 8d 45 d4                                     	lea    r8,[rbp-0x2c]
  640272:	48 8d 75 d8                                     	lea    rsi,[rbp-0x28]
  640276:	48 8d 4d dc                                     	lea    rcx,[rbp-0x24]
  64027a:	8b 55 a8                                        	mov    edx,DWORD PTR [rbp-0x58]
  64027d:	8b 45 ac                                        	mov    eax,DWORD PTR [rbp-0x54]
  640280:	48 8d 5d cc                                     	lea    rbx,[rbp-0x34]
  640284:	48 89 5c 24 08                                  	mov    QWORD PTR [rsp+0x8],rbx
  640289:	48 8d 5d d0                                     	lea    rbx,[rbp-0x30]
  64028d:	48 89 1c 24                                     	mov    QWORD PTR [rsp],rbx
  640291:	4d 89 c1                                        	mov    r9,r8
  640294:	49 89 f0                                        	mov    r8,rsi
  640297:	89 c6                                           	mov    esi,eax
  640299:	e8 40 98 09 00                                  	call   6d9ade <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf7d4>
  64029e:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6402a1:	85 c0                                           	test   eax,eax
  6402a3:	0f 89 90 00 00 00                               	jns    640339 <_ZN11KResListSvrD1Ev@@Base+0x16189>
  6402a9:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6402ac:	83 f8 ff                                        	cmp    eax,0xffffffff
  6402af:	75 3c                                           	jne    6402ed <_ZN11KResListSvrD1Ev@@Base+0x1613d>
  6402b1:	48 8b 05 b0 dc 84 01                            	mov    rax,QWORD PTR [rip+0x184dcb0]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6402b8:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6402bb:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6402bf:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6402c2:	48 98                                           	cdqe
  6402c4:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6402cb:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6402cf:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  6402d2:	8b 4d a8                                        	mov    ecx,DWORD PTR [rbp-0x58]
  6402d5:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  6402d8:	89 c6                                           	mov    esi,eax
  6402da:	48 8d 3d 1f 5b d6 00                            	lea    rdi,[rip+0xd65b1f]        # 13a5e00 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42900>
  6402e1:	b8 00 00 00 00                                  	mov    eax,0x0
  6402e6:	e8 79 ec 91 00                                  	call   f5ef64 <_ZN9KPackListD1Ev@@Base+0x80c>
  6402eb:	eb 42                                           	jmp    64032f <_ZN11KResListSvrD1Ev@@Base+0x1617f>
  6402ed:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6402f0:	83 f8 fe                                        	cmp    eax,0xfffffffe
  6402f3:	75 3a                                           	jne    64032f <_ZN11KResListSvrD1Ev@@Base+0x1617f>
  6402f5:	48 8b 05 6c dc 84 01                            	mov    rax,QWORD PTR [rip+0x184dc6c]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6402fc:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6402ff:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640303:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640306:	48 98                                           	cdqe
  640308:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  64030f:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640313:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  640316:	8b 4d a8                                        	mov    ecx,DWORD PTR [rbp-0x58]
  640319:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  64031c:	89 c6                                           	mov    esi,eax
  64031e:	48 8d 3d 0b 5b d6 00                            	lea    rdi,[rip+0xd65b0b]        # 13a5e30 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42930>
  640325:	b8 00 00 00 00                                  	mov    eax,0x0
  64032a:	e8 35 ec 91 00                                  	call   f5ef64 <_ZN9KPackListD1Ev@@Base+0x80c>
  64032f:	b8 00 00 00 00                                  	mov    eax,0x0
  640334:	e9 bf 02 00 00                                  	jmp    6405f8 <_ZN11KResListSvrD1Ev@@Base+0x16448>
  640339:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64033d:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  640340:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  640343:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640347:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  64034a:	85 c0                                           	test   eax,eax
  64034c:	0f 88 c7 00 00 00                               	js     640419 <_ZN11KResListSvrD1Ev@@Base+0x16269>
  640352:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640356:	48 89 c7                                        	mov    rdi,rax
  640359:	e8 cc 45 e9 ff                                  	call   4d492a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x158b0>
  64035e:	85 c0                                           	test   eax,eax
  640360:	0f 94 c0                                        	sete   al
  640363:	84 c0                                           	test   al,al
  640365:	74 70                                           	je     6403d7 <_ZN11KResListSvrD1Ev@@Base+0x16227>
  640367:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64036b:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  640371:	83 f8 04                                        	cmp    eax,0x4
  640374:	75 07                                           	jne    64037d <_ZN11KResListSvrD1Ev@@Base+0x161cd>
  640376:	b8 02 00 00 00                                  	mov    eax,0x2
  64037b:	eb 05                                           	jmp    640382 <_ZN11KResListSvrD1Ev@@Base+0x161d2>
  64037d:	b8 00 00 00 00                                  	mov    eax,0x0
  640382:	48 8b 55 e0                                     	mov    rdx,QWORD PTR [rbp-0x20]
  640386:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  64038c:	48 8b 4d e0                                     	mov    rcx,QWORD PTR [rbp-0x20]
  640390:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  640396:	48 8b 0d cb db 84 01                            	mov    rcx,QWORD PTR [rip+0x184dbcb]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  64039d:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  6403a0:	48 8b 4d e0                                     	mov    rcx,QWORD PTR [rbp-0x20]
  6403a4:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  6403a7:	48 63 c9                                        	movsxd rcx,ecx
  6403aa:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  6403b1:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  6403b5:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  6403b9:	48 8b 4d e0                                     	mov    rcx,QWORD PTR [rbp-0x20]
  6403bd:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  6403c0:	48 63 c9                                        	movsxd rcx,ecx
  6403c3:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  6403ca:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  6403ce:	89 c1                                           	mov    ecx,eax
  6403d0:	89 de                                           	mov    esi,ebx
  6403d2:	e8 b5 00 09 00                                  	call   6d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>
  6403d7:	83 7d a4 00                                     	cmp    DWORD PTR [rbp-0x5c],0x0
  6403db:	74 3c                                           	je     640419 <_ZN11KResListSvrD1Ev@@Base+0x16269>
  6403dd:	c6 45 c0 29                                     	mov    BYTE PTR [rbp-0x40],0x29
  6403e1:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6403e5:	48 89 c7                                        	mov    rdi,rax
  6403e8:	e8 dd 9a e7 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  6403ed:	89 45 c1                                        	mov    DWORD PTR [rbp-0x3f],eax
  6403f0:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6403f4:	48 8d 55 c0                                     	lea    rdx,[rbp-0x40]
  6403f8:	41 b8 64 00 00 00                               	mov    r8d,0x64
  6403fe:	b9 09 00 00 00                                  	mov    ecx,0x9
  640403:	48 89 c6                                        	mov    rsi,rax
  640406:	48 8b 05 db c5 84 01                            	mov    rax,QWORD PTR [rip+0x184c5db]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  64040d:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  640414:	e8 31 80 00 00                                  	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  640419:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  64041c:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640420:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  640423:	48 8b 05 3e db 84 01                            	mov    rax,QWORD PTR [rip+0x184db3e]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  64042a:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  64042d:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640431:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640434:	48 98                                           	cdqe
  640436:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  64043d:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640441:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  640445:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  640448:	48 98                                           	cdqe
  64044a:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  640451:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640455:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  640458:	89 c2                                           	mov    edx,eax
  64045a:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64045e:	89 50 78                                        	mov    DWORD PTR [rax+0x78],edx
  640461:	8b 55 d8                                        	mov    edx,DWORD PTR [rbp-0x28]
  640464:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640468:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  64046e:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  640471:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640475:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  64047b:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64047f:	c7 80 88 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x88],0x0
  640489:	8b 55 d0                                        	mov    edx,DWORD PTR [rbp-0x30]
  64048c:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640490:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  640496:	8b 55 cc                                        	mov    edx,DWORD PTR [rbp-0x34]
  640499:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64049d:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  6404a3:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6404a6:	39 45 ec                                        	cmp    DWORD PTR [rbp-0x14],eax
  6404a9:	0f 84 8b 00 00 00                               	je     64053a <_ZN11KResListSvrD1Ev@@Base+0x1638a>
  6404af:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6404b3:	48 89 c7                                        	mov    rdi,rax
  6404b6:	e8 01 44 e9 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  6404bb:	89 c1                                           	mov    ecx,eax
  6404bd:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6404c0:	48 8b 05 a1 da 84 01                            	mov    rax,QWORD PTR [rip+0x184daa1]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6404c7:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  6404ca:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6404ce:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6404d1:	48 98                                           	cdqe
  6404d3:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6404da:	48 01 c3                                        	add    rbx,rax
  6404dd:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  6404e0:	89 c6                                           	mov    esi,eax
  6404e2:	48 89 df                                        	mov    rdi,rbx
  6404e5:	e8 f4 cb 09 00                                  	call   6dd0de <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12dd4>
  6404ea:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6404ee:	48 89 c7                                        	mov    rdi,rax
  6404f1:	e8 f8 99 e7 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  6404f6:	85 c0                                           	test   eax,eax
  6404f8:	0f 95 c0                                        	setne  al
  6404fb:	84 c0                                           	test   al,al
  6404fd:	74 3b                                           	je     64053a <_ZN11KResListSvrD1Ev@@Base+0x1638a>
  6404ff:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640503:	48 89 c7                                        	mov    rdi,rax
  640506:	e8 fd 99 e7 ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  64050b:	89 c1                                           	mov    ecx,eax
  64050d:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  640510:	48 8b 05 51 da 84 01                            	mov    rax,QWORD PTR [rip+0x184da51]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640517:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  64051a:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64051e:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640521:	48 98                                           	cdqe
  640523:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  64052a:	48 01 c3                                        	add    rbx,rax
  64052d:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  640530:	89 c6                                           	mov    esi,eax
  640532:	48 89 df                                        	mov    rdi,rbx
  640535:	e8 c8 cf 09 00                                  	call   6dd502 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x131f8>
  64053a:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64053e:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  640544:	83 f8 04                                        	cmp    eax,0x4
  640547:	74 10                                           	je     640559 <_ZN11KResListSvrD1Ev@@Base+0x163a9>
  640549:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64054d:	48 89 c7                                        	mov    rdi,rax
  640550:	e8 d5 43 e9 ff                                  	call   4d492a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x158b0>
  640555:	85 c0                                           	test   eax,eax
  640557:	75 07                                           	jne    640560 <_ZN11KResListSvrD1Ev@@Base+0x163b0>
  640559:	b8 01 00 00 00                                  	mov    eax,0x1
  64055e:	eb 05                                           	jmp    640565 <_ZN11KResListSvrD1Ev@@Base+0x163b5>
  640560:	b8 00 00 00 00                                  	mov    eax,0x0
  640565:	84 c0                                           	test   al,al
  640567:	74 11                                           	je     64057a <_ZN11KResListSvrD1Ev@@Base+0x163ca>
  640569:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  64056c:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  640570:	89 d6                                           	mov    esi,edx
  640572:	48 89 c7                                        	mov    rdi,rax
  640575:	e8 22 dd f8 ff                                  	call   5ce29c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c9ce>
  64057a:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64057e:	c7 80 88 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x88],0x0
  640588:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  64058c:	ba 01 00 00 00                                  	mov    edx,0x1
  640591:	be 00 00 00 01                                  	mov    esi,0x1000000
  640596:	48 89 c7                                        	mov    rdi,rax
  640599:	e8 fa 8d f6 ff                                  	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  64059e:	83 7d a0 00                                     	cmp    DWORD PTR [rbp-0x60],0x0
  6405a2:	74 2e                                           	je     6405d2 <_ZN11KResListSvrD1Ev@@Base+0x16422>
  6405a4:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6405a8:	c7 04 24 00 00 00 00                            	mov    DWORD PTR [rsp],0x0
  6405af:	41 b9 00 00 00 00                               	mov    r9d,0x0
  6405b5:	41 b8 00 00 00 00                               	mov    r8d,0x0
  6405bb:	b9 00 00 00 00                                  	mov    ecx,0x0
  6405c0:	ba 00 00 00 00                                  	mov    edx,0x0
  6405c5:	be 0d 00 00 00                                  	mov    esi,0xd
  6405ca:	48 89 c7                                        	mov    rdi,rax
  6405cd:	e8 de ab f6 ff                                  	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  6405d2:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6405d6:	48 8d 90 58 10 00 00                            	lea    rdx,[rax+0x1058]
  6405dd:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6405e1:	48 89 c6                                        	mov    rsi,rax
  6405e4:	48 89 d7                                        	mov    rdi,rdx
  6405e7:	e8 ee 02 fb ff                                  	call   5f08da <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbf00c>
  6405ec:	b8 01 00 00 00                                  	mov    eax,0x1
  6405f1:	eb 05                                           	jmp    6405f8 <_ZN11KResListSvrD1Ev@@Base+0x16448>
  6405f3:	b8 00 00 00 00                                  	mov    eax,0x0
  6405f8:	48 83 c4 68                                     	add    rsp,0x68
  6405fc:	5b                                              	pop    rbx
  6405fd:	c9                                              	leave
  6405fe:	c3                                              	ret
