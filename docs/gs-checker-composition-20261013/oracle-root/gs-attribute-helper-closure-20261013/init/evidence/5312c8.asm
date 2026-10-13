
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005312c8 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x312>:
  5312c8:	55                                              	push   rbp
  5312c9:	48 89 e5                                        	mov    rbp,rsp
  5312cc:	53                                              	push   rbx
  5312cd:	48 81 ec d8 00 00 00                            	sub    rsp,0xd8
  5312d4:	48 89 bd 38 ff ff ff                            	mov    QWORD PTR [rbp-0xc8],rdi
  5312db:	48 89 b5 30 ff ff ff                            	mov    QWORD PTR [rbp-0xd0],rsi
  5312e2:	48 89 95 28 ff ff ff                            	mov    QWORD PTR [rbp-0xd8],rdx
  5312e9:	48 83 bd 30 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xd0],0x0
  5312f1:	0f 84 9b 01 00 00                               	je     531492 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4dc>
  5312f7:	48 83 bd 28 ff ff ff 00                         	cmp    QWORD PTR [rbp-0xd8],0x0
  5312ff:	0f 84 90 01 00 00                               	je     531495 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4df>
  531305:	48 8b 85 30 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xd0]
  53130c:	48 89 c6                                        	mov    rsi,rax
  53130f:	48 8b 05 b2 d1 95 01                            	mov    rax,QWORD PTR [rip+0x195d1b2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  531316:	48 8d b8 f0 2c 17 00                            	lea    rdi,[rax+0x172cf0]
  53131d:	e8 2a 1f 43 00                                  	call   96324c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f61>
  531322:	48 85 c0                                        	test   rax,rax
  531325:	74 22                                           	je     531349 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x393>
  531327:	48 8b 85 28 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xd8]
  53132e:	48 89 c6                                        	mov    rsi,rax
  531331:	48 8b 05 90 d1 95 01                            	mov    rax,QWORD PTR [rip+0x195d190]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  531338:	48 8d b8 f0 2c 17 00                            	lea    rdi,[rax+0x172cf0]
  53133f:	e8 08 1f 43 00                                  	call   96324c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34f61>
  531344:	48 85 c0                                        	test   rax,rax
  531347:	75 07                                           	jne    531350 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x39a>
  531349:	b8 01 00 00 00                                  	mov    eax,0x1
  53134e:	eb 05                                           	jmp    531355 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x39f>
  531350:	b8 00 00 00 00                                  	mov    eax,0x0
  531355:	84 c0                                           	test   al,al
  531357:	0f 85 3b 01 00 00                               	jne    531498 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4e2>
  53135d:	48 8b 85 38 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc8]
  531364:	48 05 50 01 00 00                               	add    rax,0x150
  53136a:	48 89 c7                                        	mov    rdi,rax
  53136d:	e8 44 7f 00 00                                  	call   5392b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79e8>
  531372:	48 89 85 40 ff ff ff                            	mov    QWORD PTR [rbp-0xc0],rax
  531379:	e9 90 00 00 00                                  	jmp    53140e <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x458>
  53137e:	48 8d 85 40 ff ff ff                            	lea    rax,[rbp-0xc0]
  531385:	48 89 c7                                        	mov    rdi,rax
  531388:	e8 f7 7f 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  53138d:	48 8b 95 30 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xd0]
  531394:	48 89 d6                                        	mov    rsi,rdx
  531397:	48 89 c7                                        	mov    rdi,rax
  53139a:	e8 79 a8 f1 ff                                  	call   44bc18 <strcmp@plt>
  53139f:	85 c0                                           	test   eax,eax
  5313a1:	75 30                                           	jne    5313d3 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x41d>
  5313a3:	48 8d 85 40 ff ff ff                            	lea    rax,[rbp-0xc0]
  5313aa:	48 89 c7                                        	mov    rdi,rax
  5313ad:	e8 d2 7f 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  5313b2:	48 83 c0 40                                     	add    rax,0x40
  5313b6:	48 8b 95 28 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xd8]
  5313bd:	48 89 d6                                        	mov    rsi,rdx
  5313c0:	48 89 c7                                        	mov    rdi,rax
  5313c3:	e8 50 a8 f1 ff                                  	call   44bc18 <strcmp@plt>
  5313c8:	85 c0                                           	test   eax,eax
  5313ca:	75 07                                           	jne    5313d3 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x41d>
  5313cc:	b8 01 00 00 00                                  	mov    eax,0x1
  5313d1:	eb 05                                           	jmp    5313d8 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x422>
  5313d3:	b8 00 00 00 00                                  	mov    eax,0x0
  5313d8:	84 c0                                           	test   al,al
  5313da:	74 1e                                           	je     5313fa <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x444>
  5313dc:	48 8d 85 40 ff ff ff                            	lea    rax,[rbp-0xc0]
  5313e3:	48 89 c7                                        	mov    rdi,rax
  5313e6:	e8 99 7f 00 00                                  	call   539384 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ab6>
  5313eb:	c7 80 80 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x80],0x0
  5313f5:	e9 9f 00 00 00                                  	jmp    531499 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4e3>
  5313fa:	48 8d 85 40 ff ff ff                            	lea    rax,[rbp-0xc0]
  531401:	be 00 00 00 00                                  	mov    esi,0x0
  531406:	48 89 c7                                        	mov    rdi,rax
  531409:	e8 34 7f 00 00                                  	call   539342 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a74>
  53140e:	48 8b 85 38 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc8]
  531415:	48 05 50 01 00 00                               	add    rax,0x150
  53141b:	48 89 c7                                        	mov    rdi,rax
  53141e:	e8 b9 7e 00 00                                  	call   5392dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a0e>
  531423:	48 89 85 50 ff ff ff                            	mov    QWORD PTR [rbp-0xb0],rax
  53142a:	48 8d 95 50 ff ff ff                            	lea    rdx,[rbp-0xb0]
  531431:	48 8d 85 40 ff ff ff                            	lea    rax,[rbp-0xc0]
  531438:	48 89 d6                                        	mov    rsi,rdx
  53143b:	48 89 c7                                        	mov    rdi,rax
  53143e:	e8 c2 7e 00 00                                  	call   539305 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a37>
  531443:	84 c0                                           	test   al,al
  531445:	0f 85 33 ff ff ff                               	jne    53137e <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x3c8>
  53144b:	48 8b 95 28 ff ff ff                            	mov    rdx,QWORD PTR [rbp-0xd8]
  531452:	48 8b 9d 30 ff ff ff                            	mov    rbx,QWORD PTR [rbp-0xd0]
  531459:	48 8d 85 60 ff ff ff                            	lea    rax,[rbp-0xa0]
  531460:	b9 00 00 00 00                                  	mov    ecx,0x0
  531465:	48 89 de                                        	mov    rsi,rbx
  531468:	48 89 c7                                        	mov    rdi,rax
  53146b:	e8 4a 7d 00 00                                  	call   5391ba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec>
  531470:	48 8b 85 38 ff ff ff                            	mov    rax,QWORD PTR [rbp-0xc8]
  531477:	48 8d 90 50 01 00 00                            	lea    rdx,[rax+0x150]
  53147e:	48 8d 85 60 ff ff ff                            	lea    rax,[rbp-0xa0]
  531485:	48 89 c6                                        	mov    rsi,rax
  531488:	48 89 d7                                        	mov    rdi,rdx
  53148b:	e8 06 7f 00 00                                  	call   539396 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ac8>
  531490:	eb 07                                           	jmp    531499 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4e3>
  531492:	90                                              	nop
  531493:	eb 04                                           	jmp    531499 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4e3>
  531495:	90                                              	nop
  531496:	eb 01                                           	jmp    531499 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x4e3>
  531498:	90                                              	nop
  531499:	48 81 c4 d8 00 00 00                            	add    rsp,0xd8
  5314a0:	5b                                              	pop    rbx
  5314a1:	c9                                              	leave
  5314a2:	c3                                              	ret
