
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bf23c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1c2>:
  4bf23c:	55                                              	push   rbp
  4bf23d:	48 89 e5                                        	mov    rbp,rsp
  4bf240:	41 54                                           	push   r12
  4bf242:	53                                              	push   rbx
  4bf243:	48 83 ec 10                                     	sub    rsp,0x10
  4bf247:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  4bf24b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf24f:	48 83 c0 28                                     	add    rax,0x28
  4bf253:	48 89 c7                                        	mov    rdi,rax
  4bf256:	e8 99 83 00 00                                  	call   4c75f4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x857a>
  4bf25b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf25f:	48 05 b8 a9 12 00                               	add    rax,0x12a9b8
  4bf265:	48 89 c7                                        	mov    rdi,rax
  4bf268:	e8 e3 36 aa 00                                  	call   f62950 <_ZN8KMemListD1Ev@@Base+0x1d0e>
  4bf26d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf271:	48 05 00 aa 12 00                               	add    rax,0x12aa00
  4bf277:	48 89 c7                                        	mov    rdi,rax
  4bf27a:	e8 bd 7a 2b 00                                  	call   776d3c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x47168>
  4bf27f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf283:	48 05 d0 ee 12 00                               	add    rax,0x12eed0
  4bf289:	48 89 c7                                        	mov    rdi,rax
  4bf28c:	e8 6f fe ff ff                                  	call   4bf100 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x86>
  4bf291:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf295:	48 05 b0 07 13 00                               	add    rax,0x1307b0
  4bf29b:	48 89 c7                                        	mov    rdi,rax
  4bf29e:	e8 77 fe ff ff                                  	call   4bf11a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xa0>
  4bf2a3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf2a7:	48 05 e8 08 13 00                               	add    rax,0x1308e8
  4bf2ad:	48 89 c7                                        	mov    rdi,rax
  4bf2b0:	e8 c3 53 09 00                                  	call   554678 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x22daa>
  4bf2b5:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf2b9:	48 05 c0 09 13 00                               	add    rax,0x1309c0
  4bf2bf:	48 89 c7                                        	mov    rdi,rax
  4bf2c2:	e8 f9 af ff ff                                  	call   4ba2c0 <Decrypt@@Base+0xcaf1>
  4bf2c7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf2cb:	48 05 e8 09 13 00                               	add    rax,0x1309e8
  4bf2d1:	48 89 c7                                        	mov    rdi,rax
  4bf2d4:	e8 ff 7a 4b 00                                  	call   976dd8 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x48aed>
  4bf2d9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf2dd:	48 05 28 0a 13 00                               	add    rax,0x130a28
  4bf2e3:	48 89 c7                                        	mov    rdi,rax
  4bf2e6:	e8 c1 0e 77 00                                  	call   c301ac <_ZN11KRecycleBinIN18KPlayerSelectState14tagFunCallbackELi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5c13a>
  4bf2eb:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf2ef:	48 05 38 0a 13 00                               	add    rax,0x130a38
  4bf2f5:	48 89 c7                                        	mov    rdi,rax
  4bf2f8:	e8 fd a9 ff ff                                  	call   4b9cfa <Decrypt@@Base+0xc52b>
  4bf2fd:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf301:	48 05 68 0a 13 00                               	add    rax,0x130a68
  4bf307:	48 89 c7                                        	mov    rdi,rax
  4bf30a:	e8 eb a9 ff ff                                  	call   4b9cfa <Decrypt@@Base+0xc52b>
  4bf30f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf313:	48 05 98 0a 13 00                               	add    rax,0x130a98
  4bf319:	48 89 c7                                        	mov    rdi,rax
  4bf31c:	e8 19 09 00 00                                  	call   4bfc3a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbc0>
  4bf321:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf325:	48 05 c0 0a 13 00                               	add    rax,0x130ac0
  4bf32b:	48 89 c7                                        	mov    rdi,rax
  4bf32e:	e8 c7 a9 ff ff                                  	call   4b9cfa <Decrypt@@Base+0xc52b>
  4bf333:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf337:	48 05 f0 0a 13 00                               	add    rax,0x130af0
  4bf33d:	48 89 c7                                        	mov    rdi,rax
  4bf340:	e8 b5 a9 ff ff                                  	call   4b9cfa <Decrypt@@Base+0xc52b>
  4bf345:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf349:	48 05 40 0b 13 00                               	add    rax,0x130b40
  4bf34f:	48 89 c7                                        	mov    rdi,rax
  4bf352:	e8 21 16 3a 00                                  	call   860978 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x2773e>
  4bf357:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf35b:	48 05 40 0c 17 00                               	add    rax,0x170c40
  4bf361:	48 89 c7                                        	mov    rdi,rax
  4bf364:	e8 c1 21 3a 00                                  	call   86152a <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x282f0>
  4bf369:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf36d:	48 05 a8 2b 17 00                               	add    rax,0x172ba8
  4bf373:	48 89 c7                                        	mov    rdi,rax
  4bf376:	e8 e5 e1 59 00                                  	call   a5d560 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x5eaa>
  4bf37b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf37f:	48 05 50 2c 17 00                               	add    rax,0x172c50
  4bf385:	48 89 c7                                        	mov    rdi,rax
  4bf388:	e8 05 09 00 00                                  	call   4bfc92 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc18>
  4bf38d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf391:	48 05 80 2c 17 00                               	add    rax,0x172c80
  4bf397:	48 89 c7                                        	mov    rdi,rax
  4bf39a:	e8 f3 08 00 00                                  	call   4bfc92 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc18>
  4bf39f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3a3:	48 05 b0 2c 17 00                               	add    rax,0x172cb0
  4bf3a9:	48 89 c7                                        	mov    rdi,rax
  4bf3ac:	e8 fb 08 00 00                                  	call   4bfcac <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc32>
  4bf3b1:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3b5:	48 05 f0 2c 17 00                               	add    rax,0x172cf0
  4bf3bb:	48 89 c7                                        	mov    rdi,rax
  4bf3be:	e8 7d 3c 4a 00                                  	call   963040 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x34d55>
  4bf3c3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3c7:	48 05 48 2d 17 00                               	add    rax,0x172d48
  4bf3cd:	48 89 c7                                        	mov    rdi,rax
  4bf3d0:	e8 51 b1 55 00                                  	call   a1a526 <_ZN9KChatCtrlD1Ev@@Base+0x33d4a>
  4bf3d5:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3d9:	48 05 b0 2d 17 00                               	add    rax,0x172db0
  4bf3df:	48 89 c7                                        	mov    rdi,rax
  4bf3e2:	e8 e7 df 56 00                                  	call   a2d3ce <_ZN9KChatCtrlD1Ev@@Base+0x46bf2>
  4bf3e7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3eb:	48 05 e8 2d 17 00                               	add    rax,0x172de8
  4bf3f1:	48 89 c7                                        	mov    rdi,rax
  4bf3f4:	e8 39 ad ff ff                                  	call   4ba132 <Decrypt@@Base+0xc963>
  4bf3f9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf3fd:	48 05 18 2e 17 00                               	add    rax,0x172e18
  4bf403:	48 89 c7                                        	mov    rdi,rax
  4bf406:	e8 53 89 02 00                                  	call   4e7d5e <_ZN12KNpcTemplateD1Ev@@Base+0xf5b4>
  4bf40b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf40f:	48 05 a8 2e 1a 00                               	add    rax,0x1a2ea8
  4bf415:	48 89 c7                                        	mov    rdi,rax
  4bf418:	e8 ab fd ff ff                                  	call   4bf1c8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x14e>
  4bf41d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf421:	48 05 28 2f 1a 00                               	add    rax,0x1a2f28
  4bf427:	48 89 c7                                        	mov    rdi,rax
  4bf42a:	e8 97 08 00 00                                  	call   4bfcc6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc4c>
  4bf42f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf433:	48 05 38 2f 1a 00                               	add    rax,0x1a2f38
  4bf439:	48 89 c7                                        	mov    rdi,rax
  4bf43c:	e8 f7 0d 6b 00                                  	call   b70238 <_ZN16KTmzTongRankDataD1Ev@@Base+0x642e>
  4bf441:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  4bf445:	48 05 b0 2f 1a 00                               	add    rax,0x1a2fb0
  4bf44b:	48 89 c7                                        	mov    rdi,rax
  4bf44e:	e8 cb fd ff ff                                  	call   4bf21e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1a4>
  4bf453:	e9 22 03 00 00                                  	jmp    4bf77a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x700>
