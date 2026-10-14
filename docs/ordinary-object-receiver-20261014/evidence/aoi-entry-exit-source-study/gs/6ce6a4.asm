
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce6a4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x439a>:
  6ce6a4:	55                                              	push   rbp
  6ce6a5:	48 89 e5                                        	mov    rbp,rsp
  6ce6a8:	53                                              	push   rbx
  6ce6a9:	48 83 ec 78                                     	sub    rsp,0x78
  6ce6ad:	48 89 7d 88                                     	mov    QWORD PTR [rbp-0x78],rdi
  6ce6b1:	89 75 84                                        	mov    DWORD PTR [rbp-0x7c],esi
  6ce6b4:	48 c7 45 90 00 00 00 00                         	mov    QWORD PTR [rbp-0x70],0x0
  6ce6bc:	48 c7 45 98 00 00 00 00                         	mov    QWORD PTR [rbp-0x68],0x0
  6ce6c4:	c7 45 a4 00 00 00 00                            	mov    DWORD PTR [rbp-0x5c],0x0
  6ce6cb:	48 c7 45 a8 00 00 00 00                         	mov    QWORD PTR [rbp-0x58],0x0
  6ce6d3:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce6d7:	48 83 c0 08                                     	add    rax,0x8
  6ce6db:	48 89 c7                                        	mov    rdi,rax
  6ce6de:	e8 c5 3c e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6ce6e3:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6ce6e7:	e9 b7 02 00 00                                  	jmp    6ce9a3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4699>
  6ce6ec:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6ce6f0:	48 89 c7                                        	mov    rdi,rax
  6ce6f3:	e8 14 3c e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6ce6f8:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6ce6fc:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6ce700:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6ce703:	89 45 c4                                        	mov    DWORD PTR [rbp-0x3c],eax
  6ce706:	48 8b 05 bb fd 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfdbb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce70d:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce714:	8b 55 c4                                        	mov    edx,DWORD PTR [rbp-0x3c]
  6ce717:	89 d6                                           	mov    esi,edx
  6ce719:	48 89 c7                                        	mov    rdi,rax
  6ce71c:	e8 0d cd de ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6ce721:	48 89 45 a8                                     	mov    QWORD PTR [rbp-0x58],rax
  6ce725:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce729:	48 89 c7                                        	mov    rdi,rax
  6ce72c:	e8 bd b7 de ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  6ce731:	85 c0                                           	test   eax,eax
  6ce733:	75 2e                                           	jne    6ce763 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4459>
  6ce735:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce739:	8b 80 40 18 00 00                               	mov    eax,DWORD PTR [rax+0x1840]
  6ce73f:	83 f8 ff                                        	cmp    eax,0xffffffff
  6ce742:	74 1f                                           	je     6ce763 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4459>
  6ce744:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce748:	8b 90 40 18 00 00                               	mov    edx,DWORD PTR [rax+0x1840]
  6ce74e:	48 8b 05 73 fd 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfd73]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce755:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6ce758:	39 c2                                           	cmp    edx,eax
  6ce75a:	7d 07                                           	jge    6ce763 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4459>
  6ce75c:	b8 01 00 00 00                                  	mov    eax,0x1
  6ce761:	eb 05                                           	jmp    6ce768 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x445e>
  6ce763:	b8 00 00 00 00                                  	mov    eax,0x0
  6ce768:	84 c0                                           	test   al,al
  6ce76a:	0f 84 1b 01 00 00                               	je     6ce88b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4581>
  6ce770:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce774:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6ce77a:	83 f8 0d                                        	cmp    eax,0xd
  6ce77d:	75 14                                           	jne    6ce793 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4489>
  6ce77f:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  6ce782:	89 c6                                           	mov    esi,eax
  6ce784:	48 8b 05 95 f1 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf195]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6ce78b:	48 89 c7                                        	mov    rdi,rax
  6ce78e:	e8 03 10 28 00                                  	call   94f796 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x214ab>
  6ce793:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce797:	48 89 c7                                        	mov    rdi,rax
  6ce79a:	e8 d7 0b f0 ff                                  	call   5cf376 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9daa8>
  6ce79f:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce7a3:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6ce7a9:	83 f8 07                                        	cmp    eax,0x7
  6ce7ac:	0f 85 ba 00 00 00                               	jne    6ce86c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4562>
  6ce7b2:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce7b6:	8b 80 e8 00 00 00                               	mov    eax,DWORD PTR [rax+0xe8]
  6ce7bc:	85 c0                                           	test   eax,eax
  6ce7be:	0f 8e a8 00 00 00                               	jle    6ce86c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4562>
  6ce7c4:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce7c8:	8b 80 48 13 00 00                               	mov    eax,DWORD PTR [rax+0x1348]
  6ce7ce:	85 c0                                           	test   eax,eax
  6ce7d0:	0f 84 96 00 00 00                               	je     6ce86c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4562>
  6ce7d6:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce7da:	8b 90 e8 00 00 00                               	mov    edx,DWORD PTR [rax+0xe8]
  6ce7e0:	48 8b 05 e1 fc 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfce1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce7e7:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6ce7ee:	89 d6                                           	mov    esi,edx
  6ce7f0:	48 89 c7                                        	mov    rdi,rax
  6ce7f3:	e8 36 cc de ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6ce7f8:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  6ce7fc:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  6ce801:	74 31                                           	je     6ce834 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x452a>
  6ce803:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6ce807:	8b 98 ec 00 00 00                               	mov    ebx,DWORD PTR [rax+0xec]
  6ce80d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6ce811:	48 89 c7                                        	mov    rdi,rax
  6ce814:	e8 b1 b6 de ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  6ce819:	39 c3                                           	cmp    ebx,eax
  6ce81b:	75 17                                           	jne    6ce834 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x452a>
  6ce81d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6ce821:	48 89 c7                                        	mov    rdi,rax
  6ce824:	e8 c5 b6 de ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  6ce829:	85 c0                                           	test   eax,eax
  6ce82b:	74 07                                           	je     6ce834 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x452a>
  6ce82d:	b8 01 00 00 00                                  	mov    eax,0x1
  6ce832:	eb 05                                           	jmp    6ce839 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x452f>
  6ce834:	b8 00 00 00 00                                  	mov    eax,0x0
  6ce839:	84 c0                                           	test   al,al
  6ce83b:	74 2f                                           	je     6ce86c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4562>
  6ce83d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6ce841:	48 89 c7                                        	mov    rdi,rax
  6ce844:	e8 4b 13 f3 ff                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  6ce849:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  6ce84d:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  6ce852:	74 18                                           	je     6ce86c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4562>
  6ce854:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce858:	8b 90 48 13 00 00                               	mov    edx,DWORD PTR [rax+0x1348]
  6ce85e:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6ce862:	89 d6                                           	mov    esi,edx
  6ce864:	48 89 c7                                        	mov    rdi,rax
  6ce867:	e8 72 10 46 00                                  	call   b2f8de <_ZN12KPetObserverD1Ev@@Base+0x138e>
  6ce86c:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  6ce86f:	ba 01 00 00 00                                  	mov    edx,0x1
  6ce874:	89 c6                                           	mov    esi,eax
  6ce876:	48 8b 05 4b fc 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfc4b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce87d:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  6ce881:	e8 9e ba df ff                                  	call   4ca324 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb2aa>
  6ce886:	e9 10 01 00 00                                  	jmp    6ce99b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4691>
  6ce88b:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce88f:	8b 80 70 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f70]
  6ce895:	89 c2                                           	mov    edx,eax
  6ce897:	c1 ea 1f                                        	shr    edx,0x1f
  6ce89a:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  6ce89d:	d1 f8                                           	sar    eax,1
  6ce89f:	3b 45 a4                                        	cmp    eax,DWORD PTR [rbp-0x5c]
  6ce8a2:	0f 85 e3 00 00 00                               	jne    6ce98b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4681>
  6ce8a8:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce8ac:	8b 80 70 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f70]
  6ce8b2:	83 e0 01                                        	and    eax,0x1
  6ce8b5:	84 c0                                           	test   al,al
  6ce8b7:	0f 84 ce 00 00 00                               	je     6ce98b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4681>
  6ce8bd:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce8c1:	48 05 c0 01 00 00                               	add    rax,0x1c0
  6ce8c7:	be c1 00 00 00                                  	mov    esi,0xc1
  6ce8cc:	48 89 c7                                        	mov    rdi,rax
  6ce8cf:	e8 66 5f e0 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6ce8d4:	83 e0 02                                        	and    eax,0x2
  6ce8d7:	85 c0                                           	test   eax,eax
  6ce8d9:	75 5d                                           	jne    6ce938 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x462e>
  6ce8db:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce8df:	48 89 c7                                        	mov    rdi,rax
  6ce8e2:	e8 07 b6 de ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  6ce8e7:	85 c0                                           	test   eax,eax
  6ce8e9:	75 46                                           	jne    6ce931 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4627>
  6ce8eb:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce8ef:	be 05 00 00 00                                  	mov    esi,0x5
  6ce8f4:	48 89 c7                                        	mov    rdi,rax
  6ce8f7:	e8 0a 60 e0 ff                                  	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  6ce8fc:	85 c0                                           	test   eax,eax
  6ce8fe:	75 15                                           	jne    6ce915 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x460b>
  6ce900:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce904:	be 06 00 00 00                                  	mov    esi,0x6
  6ce909:	48 89 c7                                        	mov    rdi,rax
  6ce90c:	e8 f5 5f e0 ff                                  	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  6ce911:	85 c0                                           	test   eax,eax
  6ce913:	74 1c                                           	je     6ce931 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4627>
  6ce915:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce919:	8b 80 58 13 00 00                               	mov    eax,DWORD PTR [rax+0x1358]
  6ce91f:	85 c0                                           	test   eax,eax
  6ce921:	7f 15                                           	jg     6ce938 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x462e>
  6ce923:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce927:	8b 80 5c 13 00 00                               	mov    eax,DWORD PTR [rax+0x135c]
  6ce92d:	85 c0                                           	test   eax,eax
  6ce92f:	7f 07                                           	jg     6ce938 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x462e>
  6ce931:	b8 01 00 00 00                                  	mov    eax,0x1
  6ce936:	eb 05                                           	jmp    6ce93d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4633>
  6ce938:	b8 00 00 00 00                                  	mov    eax,0x0
  6ce93d:	84 c0                                           	test   al,al
  6ce93f:	74 4a                                           	je     6ce98b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4681>
  6ce941:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce945:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6ce94b:	83 f8 0e                                        	cmp    eax,0xe
  6ce94e:	75 1c                                           	jne    6ce96c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4662>
  6ce950:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce954:	48 89 c6                                        	mov    rsi,rax
  6ce957:	48 8b 05 8a e0 7b 01                            	mov    rax,QWORD PTR [rip+0x17be08a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6ce95e:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6ce965:	e8 80 c3 f7 ff                                  	call   64acea <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1ca>
  6ce96a:	eb 1f                                           	jmp    6ce98b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4681>
  6ce96c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce970:	ba ff ff ff ff                                  	mov    edx,0xffffffff
  6ce975:	48 89 c6                                        	mov    rsi,rax
  6ce978:	48 8b 05 69 e0 7b 01                            	mov    rax,QWORD PTR [rip+0x17be069]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6ce97f:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6ce986:	e8 23 b8 f7 ff                                  	call   64a1ae <_ZN11KResListSvrD1Ev@@Base+0x1fffe>
  6ce98b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ce98f:	48 89 c7                                        	mov    rdi,rax
  6ce992:	e8 fd b6 ed ff                                  	call   5aa094 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787c6>
  6ce997:	83 45 a4 01                                     	add    DWORD PTR [rbp-0x5c],0x1
  6ce99b:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6ce99f:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6ce9a3:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6ce9a8:	0f 95 c0                                        	setne  al
  6ce9ab:	84 c0                                           	test   al,al
  6ce9ad:	0f 85 39 fd ff ff                               	jne    6ce6ec <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x43e2>
  6ce9b3:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce9b7:	8b 80 70 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f70]
  6ce9bd:	8d 50 01                                        	lea    edx,[rax+0x1]
  6ce9c0:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce9c4:	89 90 70 1f 00 00                               	mov    DWORD PTR [rax+0x1f70],edx
  6ce9ca:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce9ce:	8b 98 70 1f 00 00                               	mov    ebx,DWORD PTR [rax+0x1f70]
  6ce9d4:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce9d8:	48 83 c0 08                                     	add    rax,0x8
  6ce9dc:	48 89 c7                                        	mov    rdi,rax
  6ce9df:	e8 48 db e5 ff                                  	call   52c52c <_ZN15KPlayerEventManD1Ev@@Base+0x1c4d6>
  6ce9e4:	01 c0                                           	add    eax,eax
  6ce9e6:	39 c3                                           	cmp    ebx,eax
  6ce9e8:	0f 9d c0                                        	setge  al
  6ce9eb:	84 c0                                           	test   al,al
  6ce9ed:	74 0e                                           	je     6ce9fd <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x46f3>
  6ce9ef:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ce9f3:	c7 80 70 1f 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x1f70],0x0
  6ce9fd:	c7 45 a4 00 00 00 00                            	mov    DWORD PTR [rbp-0x5c],0x0
  6cea04:	c7 45 b0 00 00 00 00                            	mov    DWORD PTR [rbp-0x50],0x0
  6cea0b:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cea0f:	48 83 c0 38                                     	add    rax,0x38
  6cea13:	48 89 c7                                        	mov    rdi,rax
  6cea16:	e8 8d 39 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cea1b:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cea1f:	e9 06 01 00 00                                  	jmp    6ceb2a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4820>
  6cea24:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cea28:	48 89 c7                                        	mov    rdi,rax
  6cea2b:	e8 dc 38 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cea30:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cea34:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cea38:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6cea3b:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  6cea3e:	48 8b 05 83 fa 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfa83]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6cea45:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6cea4c:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  6cea4f:	89 d6                                           	mov    esi,edx
  6cea51:	48 89 c7                                        	mov    rdi,rax
  6cea54:	e8 d5 c9 de ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6cea59:	48 89 45 a8                                     	mov    QWORD PTR [rbp-0x58],rax
  6cea5d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6cea61:	8b 80 40 18 00 00                               	mov    eax,DWORD PTR [rax+0x1840]
  6cea67:	83 f8 ff                                        	cmp    eax,0xffffffff
  6cea6a:	74 40                                           	je     6ceaac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x47a2>
  6cea6c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6cea70:	8b 90 40 18 00 00                               	mov    edx,DWORD PTR [rax+0x1840]
  6cea76:	48 8b 05 4b fa 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfa4b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6cea7d:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6cea80:	39 c2                                           	cmp    edx,eax
  6cea82:	7d 28                                           	jge    6ceaac <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x47a2>
  6cea84:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6cea88:	48 89 c7                                        	mov    rdi,rax
  6cea8b:	e8 e6 08 f0 ff                                  	call   5cf376 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9daa8>
  6cea90:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6cea93:	ba 01 00 00 00                                  	mov    edx,0x1
  6cea98:	89 c6                                           	mov    esi,eax
  6cea9a:	48 8b 05 27 fa 7b 01                            	mov    rax,QWORD PTR [rip+0x17bfa27]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceaa1:	48 8d 78 28                                     	lea    rdi,[rax+0x28]
  6ceaa5:	e8 7a b8 df ff                                  	call   4ca324 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb2aa>
  6ceaaa:	eb 76                                           	jmp    6ceb22 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4818>
  6ceaac:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceab0:	8b 80 74 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f74]
  6ceab6:	3b 45 a4                                        	cmp    eax,DWORD PTR [rbp-0x5c]
  6ceab9:	75 1a                                           	jne    6cead5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x47cb>
  6ceabb:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceabf:	48 89 c6                                        	mov    rsi,rax
  6ceac2:	48 8b 05 1f df 7b 01                            	mov    rax,QWORD PTR [rip+0x17bdf1f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6ceac9:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6cead0:	e8 d7 c0 f7 ff                                  	call   64abac <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x8c>
  6cead5:	83 7d b0 63                                     	cmp    DWORD PTR [rbp-0x50],0x63
  6cead9:	7f 2c                                           	jg     6ceb07 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x47fd>
  6ceadb:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceadf:	8b 80 40 13 00 00                               	mov    eax,DWORD PTR [rax+0x1340]
  6ceae5:	85 c0                                           	test   eax,eax
  6ceae7:	7f 1e                                           	jg     6ceb07 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x47fd>
  6ceae9:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceaed:	48 89 c7                                        	mov    rdi,rax
  6ceaf0:	e8 9f b5 ed ff                                  	call   5aa094 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787c6>
  6ceaf5:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceaf9:	c7 80 40 13 00 00 12 00 00 00                   	mov    DWORD PTR [rax+0x1340],0x12
  6ceb03:	83 45 b0 01                                     	add    DWORD PTR [rbp-0x50],0x1
  6ceb07:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceb0b:	8b 80 40 13 00 00                               	mov    eax,DWORD PTR [rax+0x1340]
  6ceb11:	8d 50 ff                                        	lea    edx,[rax-0x1]
  6ceb14:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6ceb18:	89 90 40 13 00 00                               	mov    DWORD PTR [rax+0x1340],edx
  6ceb1e:	83 45 a4 01                                     	add    DWORD PTR [rbp-0x5c],0x1
  6ceb22:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6ceb26:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6ceb2a:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6ceb2f:	0f 95 c0                                        	setne  al
  6ceb32:	84 c0                                           	test   al,al
  6ceb34:	0f 85 ea fe ff ff                               	jne    6cea24 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x471a>
  6ceb3a:	c7 45 b0 00 00 00 00                            	mov    DWORD PTR [rbp-0x50],0x0
  6ceb41:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceb45:	8b 80 74 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f74]
  6ceb4b:	8d 50 01                                        	lea    edx,[rax+0x1]
  6ceb4e:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceb52:	89 90 74 1f 00 00                               	mov    DWORD PTR [rax+0x1f74],edx
  6ceb58:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceb5c:	8b 98 74 1f 00 00                               	mov    ebx,DWORD PTR [rax+0x1f74]
  6ceb62:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceb66:	48 83 c0 38                                     	add    rax,0x38
  6ceb6a:	48 89 c7                                        	mov    rdi,rax
  6ceb6d:	e8 ba d9 e5 ff                                  	call   52c52c <_ZN15KPlayerEventManD1Ev@@Base+0x1c4d6>
  6ceb72:	39 c3                                           	cmp    ebx,eax
  6ceb74:	0f 9d c0                                        	setge  al
  6ceb77:	84 c0                                           	test   al,al
  6ceb79:	74 0e                                           	je     6ceb89 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x487f>
  6ceb7b:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceb7f:	c7 80 74 1f 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x1f74],0x0
  6ceb89:	c7 45 a4 00 00 00 00                            	mov    DWORD PTR [rbp-0x5c],0x0
  6ceb90:	48 8b 05 31 f9 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf931]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceb97:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  6ceb9e:	e8 fb 3d 89 00                                  	call   f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>
  6ceba3:	89 45 b4                                        	mov    DWORD PTR [rbp-0x4c],eax
  6ceba6:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cebaa:	48 83 c0 68                                     	add    rax,0x68
  6cebae:	48 89 c7                                        	mov    rdi,rax
  6cebb1:	e8 f2 37 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cebb6:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cebba:	e9 9c 00 00 00                                  	jmp    6cec5b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4951>
  6cebbf:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cebc3:	48 89 c7                                        	mov    rdi,rax
  6cebc6:	e8 41 37 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cebcb:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cebcf:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cebd3:	8b 80 78 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f78]
  6cebd9:	89 c2                                           	mov    edx,eax
  6cebdb:	c1 ea 1f                                        	shr    edx,0x1f
  6cebde:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  6cebe1:	d1 f8                                           	sar    eax,1
  6cebe3:	3b 45 a4                                        	cmp    eax,DWORD PTR [rbp-0x5c]
  6cebe6:	75 3c                                           	jne    6cec24 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x491a>
  6cebe8:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cebec:	8b 80 78 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f78]
  6cebf2:	83 e0 01                                        	and    eax,0x1
  6cebf5:	84 c0                                           	test   al,al
  6cebf7:	74 2b                                           	je     6cec24 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x491a>
  6cebf9:	48 8b 05 20 d7 7b 01                            	mov    rax,QWORD PTR [rip+0x17bd720]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  6cec00:	48 89 c7                                        	mov    rdi,rax
  6cec03:	e8 0a 38 e2 ff                                  	call   4f2412 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9590>
  6cec08:	48 8b 55 90                                     	mov    rdx,QWORD PTR [rbp-0x70]
  6cec0c:	8b 52 18                                        	mov    edx,DWORD PTR [rdx+0x18]
  6cec0f:	48 63 d2                                        	movsxd rdx,edx
  6cec12:	48 69 d2 f4 00 00 00                            	imul   rdx,rdx,0xf4
  6cec19:	48 01 d0                                        	add    rax,rdx
  6cec1c:	48 89 c7                                        	mov    rdi,rax
  6cec1f:	e8 60 c9 0d 00                                  	call   7ab584 <_ZN13KItemTemplateD1Ev@@Base+0x2159a>
  6cec24:	83 45 a4 01                                     	add    DWORD PTR [rbp-0x5c],0x1
  6cec28:	48 8b 05 f1 d6 7b 01                            	mov    rax,QWORD PTR [rip+0x17bd6f1]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  6cec2f:	48 89 c7                                        	mov    rdi,rax
  6cec32:	e8 db 37 e2 ff                                  	call   4f2412 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9590>
  6cec37:	48 8b 55 90                                     	mov    rdx,QWORD PTR [rbp-0x70]
  6cec3b:	8b 52 18                                        	mov    edx,DWORD PTR [rdx+0x18]
  6cec3e:	48 63 d2                                        	movsxd rdx,edx
  6cec41:	48 69 d2 f4 00 00 00                            	imul   rdx,rdx,0xf4
  6cec48:	48 01 d0                                        	add    rax,rdx
  6cec4b:	48 89 c7                                        	mov    rdi,rax
  6cec4e:	e8 b5 c1 0d 00                                  	call   7aae08 <_ZN13KItemTemplateD1Ev@@Base+0x20e1e>
  6cec53:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6cec57:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cec5b:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6cec60:	0f 95 c0                                        	setne  al
  6cec63:	84 c0                                           	test   al,al
  6cec65:	0f 85 54 ff ff ff                               	jne    6cebbf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x48b5>
  6cec6b:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cec6f:	8b 80 78 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f78]
  6cec75:	8d 50 01                                        	lea    edx,[rax+0x1]
  6cec78:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cec7c:	89 90 78 1f 00 00                               	mov    DWORD PTR [rax+0x1f78],edx
  6cec82:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cec86:	8b 98 78 1f 00 00                               	mov    ebx,DWORD PTR [rax+0x1f78]
  6cec8c:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cec90:	48 83 c0 68                                     	add    rax,0x68
  6cec94:	48 89 c7                                        	mov    rdi,rax
  6cec97:	e8 90 d8 e5 ff                                  	call   52c52c <_ZN15KPlayerEventManD1Ev@@Base+0x1c4d6>
  6cec9c:	01 c0                                           	add    eax,eax
  6cec9e:	39 c3                                           	cmp    ebx,eax
  6ceca0:	0f 9f c0                                        	setg   al
  6ceca3:	84 c0                                           	test   al,al
  6ceca5:	74 0e                                           	je     6cecb5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x49ab>
  6ceca7:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cecab:	c7 80 78 1f 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x1f78],0x0
  6cecb5:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cecb9:	48 05 98 00 00 00                               	add    rax,0x98
  6cecbf:	48 89 c7                                        	mov    rdi,rax
  6cecc2:	e8 e1 36 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cecc7:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6ceccb:	e9 b9 00 00 00                                  	jmp    6ced89 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a7f>
  6cecd0:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cecd4:	48 89 c7                                        	mov    rdi,rax
  6cecd7:	e8 30 36 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cecdc:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cece0:	48 8b 05 19 f3 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf319]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6cece7:	48 89 c7                                        	mov    rdi,rax
  6cecea:	e8 e3 8b f0 ff                                  	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6cecef:	48 89 c1                                        	mov    rcx,rax
  6cecf2:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cecf6:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6cecf9:	48 63 d0                                        	movsxd rdx,eax
  6cecfc:	48 89 d0                                        	mov    rax,rdx
  6cecff:	48 c1 e0 03                                     	shl    rax,0x3
  6ced03:	48 01 d0                                        	add    rax,rdx
  6ced06:	48 c1 e0 05                                     	shl    rax,0x5
  6ced0a:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6ced0e:	8b 40 28                                        	mov    eax,DWORD PTR [rax+0x28]
  6ced11:	89 c6                                           	mov    esi,eax
  6ced13:	48 8b 05 e6 a8 7b 01                            	mov    rax,QWORD PTR [rip+0x17ba8e6]        # 1e89600 <g_MissleManager@@Base-0x841d00>
  6ced1a:	48 89 c7                                        	mov    rdi,rax
  6ced1d:	e8 fe cc fc ff                                  	call   69ba20 <_ZN10KMissleSetD1Ev@@Base+0x672e>
  6ced22:	8b 40 20                                        	mov    eax,DWORD PTR [rax+0x20]
  6ced25:	83 f8 01                                        	cmp    eax,0x1
  6ced28:	0f 94 c0                                        	sete   al
  6ced2b:	84 c0                                           	test   al,al
  6ced2d:	74 1c                                           	je     6ced4b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a41>
  6ced2f:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6ced33:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6ced36:	89 c6                                           	mov    esi,eax
  6ced38:	48 8b 05 a9 dc 7b 01                            	mov    rax,QWORD PTR [rip+0x17bdca9]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6ced3f:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  6ced46:	e8 f3 c0 f7 ff                                  	call   64ae3e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x31e>
  6ced4b:	48 8b 05 ae f2 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf2ae]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6ced52:	48 89 c7                                        	mov    rdi,rax
  6ced55:	e8 78 8b f0 ff                                  	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6ced5a:	48 89 c1                                        	mov    rcx,rax
  6ced5d:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6ced61:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6ced64:	48 63 d0                                        	movsxd rdx,eax
  6ced67:	48 89 d0                                        	mov    rax,rdx
  6ced6a:	48 c1 e0 03                                     	shl    rax,0x3
  6ced6e:	48 01 d0                                        	add    rax,rdx
  6ced71:	48 c1 e0 05                                     	shl    rax,0x5
  6ced75:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6ced79:	48 89 c7                                        	mov    rdi,rax
  6ced7c:	e8 2d 49 75 00                                  	call   e236ae <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x17e2a>
  6ced81:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6ced85:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6ced89:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6ced8e:	0f 95 c0                                        	setne  al
  6ced91:	84 c0                                           	test   al,al
  6ced93:	0f 85 37 ff ff ff                               	jne    6cecd0 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x49c6>
  6ced99:	bf 00 00 00 00                                  	mov    edi,0x0
  6ced9e:	e8 35 cc d7 ff                                  	call   44b9d8 <time@plt>
  6ceda3:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  6ceda7:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cedab:	48 05 c8 00 00 00                               	add    rax,0xc8
  6cedb1:	48 89 c7                                        	mov    rdi,rax
  6cedb4:	e8 ef 35 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cedb9:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cedbd:	eb 46                                           	jmp    6cee05 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4afb>
  6cedbf:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cedc3:	48 89 c7                                        	mov    rdi,rax
  6cedc6:	e8 41 35 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cedcb:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cedcf:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cedd3:	8b 50 18                                        	mov    edx,DWORD PTR [rax+0x18]
  6cedd6:	48 8b 05 eb f6 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf6eb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceddd:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6cede4:	89 d6                                           	mov    esi,edx
  6cede6:	48 89 c7                                        	mov    rdi,rax
  6cede9:	e8 4e 61 e0 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6cedee:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  6cedf2:	48 89 d6                                        	mov    rsi,rdx
  6cedf5:	48 89 c7                                        	mov    rdi,rax
  6cedf8:	e8 c5 d2 e0 ff                                  	call   4dc0c2 <_ZN12KNpcTemplateD1Ev@@Base+0x3918>
  6cedfd:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6cee01:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cee05:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6cee0a:	0f 95 c0                                        	setne  al
  6cee0d:	84 c0                                           	test   al,al
  6cee0f:	75 ae                                           	jne    6cedbf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4ab5>
  6cee11:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cee15:	48 05 f8 00 00 00                               	add    rax,0xf8
  6cee1b:	48 89 c7                                        	mov    rdi,rax
  6cee1e:	e8 85 35 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cee23:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cee27:	eb 3f                                           	jmp    6cee68 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4b5e>
  6cee29:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cee2d:	48 89 c7                                        	mov    rdi,rax
  6cee30:	e8 d7 34 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cee35:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cee39:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cee3d:	8b 50 18                                        	mov    edx,DWORD PTR [rax+0x18]
  6cee40:	48 8b 05 81 f6 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf681]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6cee47:	48 8b 80 a8 07 13 00                            	mov    rax,QWORD PTR [rax+0x1307a8]
  6cee4e:	89 d6                                           	mov    esi,edx
  6cee50:	48 89 c7                                        	mov    rdi,rax
  6cee53:	e8 88 65 e0 ff                                  	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  6cee58:	48 89 c7                                        	mov    rdi,rax
  6cee5b:	e8 9c 0b 72 00                                  	call   def9fc <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x5e06>
  6cee60:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6cee64:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cee68:	48 83 7d 90 00                                  	cmp    QWORD PTR [rbp-0x70],0x0
  6cee6d:	0f 95 c0                                        	setne  al
  6cee70:	84 c0                                           	test   al,al
  6cee72:	75 b5                                           	jne    6cee29 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4b1f>
  6cee74:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cee78:	8b 80 80 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f80]
  6cee7e:	85 c0                                           	test   eax,eax
  6cee80:	0f 8e 6e 01 00 00                               	jle    6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6cee86:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cee8a:	8b 80 80 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f80]
  6cee90:	83 f8 12                                        	cmp    eax,0x12
  6cee93:	0f 8f 5b 01 00 00                               	jg     6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6cee99:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cee9d:	8b 80 80 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f80]
  6ceea3:	8d 50 ff                                        	lea    edx,[rax-0x1]
  6ceea6:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceeaa:	89 90 80 1f 00 00                               	mov    DWORD PTR [rax+0x1f80],edx
  6ceeb0:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceeb4:	8b 80 80 1f 00 00                               	mov    eax,DWORD PTR [rax+0x1f80]
  6ceeba:	85 c0                                           	test   eax,eax
  6ceebc:	0f 85 32 01 00 00                               	jne    6ceff4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cea>
  6ceec2:	48 c7 45 e0 00 00 00 00                         	mov    QWORD PTR [rbp-0x20],0x0
  6ceeca:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6ceece:	48 05 98 00 00 00                               	add    rax,0x98
  6ceed4:	48 89 c7                                        	mov    rdi,rax
  6ceed7:	e8 cc 34 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6ceedc:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6ceee0:	e9 ff 00 00 00                                  	jmp    6cefe4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cda>
  6ceee5:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6ceee9:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  6ceeec:	89 45 e8                                        	mov    DWORD PTR [rbp-0x18],eax
  6ceeef:	83 7d e8 00                                     	cmp    DWORD PTR [rbp-0x18],0x0
  6ceef3:	7e 71                                           	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6ceef5:	48 8b 05 54 c3 7b 01                            	mov    rax,QWORD PTR [rip+0x17bc354]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6ceefc:	8b 40 14                                        	mov    eax,DWORD PTR [rax+0x14]
  6ceeff:	3b 45 e8                                        	cmp    eax,DWORD PTR [rbp-0x18]
  6cef02:	7e 62                                           	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef04:	48 8b 05 f5 f0 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf0f5]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6cef0b:	48 89 c7                                        	mov    rdi,rax
  6cef0e:	e8 bf 89 f0 ff                                  	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6cef13:	48 89 c1                                        	mov    rcx,rax
  6cef16:	8b 45 e8                                        	mov    eax,DWORD PTR [rbp-0x18]
  6cef19:	48 63 d0                                        	movsxd rdx,eax
  6cef1c:	48 89 d0                                        	mov    rax,rdx
  6cef1f:	48 c1 e0 03                                     	shl    rax,0x3
  6cef23:	48 01 d0                                        	add    rax,rdx
  6cef26:	48 c1 e0 05                                     	shl    rax,0x5
  6cef2a:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6cef2e:	8b 40 28                                        	mov    eax,DWORD PTR [rax+0x28]
  6cef31:	89 45 ec                                        	mov    DWORD PTR [rbp-0x14],eax
  6cef34:	83 7d ec 00                                     	cmp    DWORD PTR [rbp-0x14],0x0
  6cef38:	7e 2c                                           	jle    6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef3a:	81 7d ec ff ff 00 00                            	cmp    DWORD PTR [rbp-0x14],0xffff
  6cef41:	7f 23                                           	jg     6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef43:	8b 45 ec                                        	mov    eax,DWORD PTR [rbp-0x14]
  6cef46:	89 c6                                           	mov    esi,eax
  6cef48:	48 8b 05 b1 a6 7b 01                            	mov    rax,QWORD PTR [rip+0x17ba6b1]        # 1e89600 <g_MissleManager@@Base-0x841d00>
  6cef4f:	48 89 c7                                        	mov    rdi,rax
  6cef52:	e8 c9 ca fc ff                                  	call   69ba20 <_ZN10KMissleSetD1Ev@@Base+0x672e>
  6cef57:	8b 40 20                                        	mov    eax,DWORD PTR [rax+0x20]
  6cef5a:	83 f8 01                                        	cmp    eax,0x1
  6cef5d:	74 07                                           	je     6cef66 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c5c>
  6cef5f:	b8 01 00 00 00                                  	mov    eax,0x1
  6cef64:	eb 05                                           	jmp    6cef6b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4c61>
  6cef66:	b8 00 00 00 00                                  	mov    eax,0x0
  6cef6b:	84 c0                                           	test   al,al
  6cef6d:	74 65                                           	je     6cefd4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cca>
  6cef6f:	48 8b 05 f2 ef 7b 01                            	mov    rax,QWORD PTR [rip+0x17beff2]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6cef76:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  6cef79:	48 8b 05 80 f0 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf080]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  6cef80:	48 89 c7                                        	mov    rdi,rax
  6cef83:	e8 4a 89 f0 ff                                  	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  6cef88:	48 89 c1                                        	mov    rcx,rax
  6cef8b:	8b 45 e8                                        	mov    eax,DWORD PTR [rbp-0x18]
  6cef8e:	48 63 d0                                        	movsxd rdx,eax
  6cef91:	48 89 d0                                        	mov    rax,rdx
  6cef94:	48 c1 e0 03                                     	shl    rax,0x3
  6cef98:	48 01 d0                                        	add    rax,rdx
  6cef9b:	48 c1 e0 05                                     	shl    rax,0x5
  6cef9f:	48 8d 04 01                                     	lea    rax,[rcx+rax*1]
  6cefa3:	8b 40 3c                                        	mov    eax,DWORD PTR [rax+0x3c]
  6cefa6:	48 98                                           	cdqe
  6cefa8:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6cefaf:	48 8d 04 03                                     	lea    rax,[rbx+rax*1]
  6cefb3:	48 8d 58 38                                     	lea    rbx,[rax+0x38]
  6cefb7:	8b 45 e8                                        	mov    eax,DWORD PTR [rbp-0x18]
  6cefba:	41 b8 00 00 00 00                               	mov    r8d,0x0
  6cefc0:	b9 00 00 00 00                                  	mov    ecx,0x0
  6cefc5:	89 c2                                           	mov    edx,eax
  6cefc7:	be a1 0f 00 00                                  	mov    esi,0xfa1
  6cefcc:	48 89 df                                        	mov    rdi,rbx
  6cefcf:	e8 20 96 00 00                                  	call   6d85f4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xe2ea>
  6cefd4:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  6cefd8:	48 89 c7                                        	mov    rdi,rax
  6cefdb:	e8 2c 33 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cefe0:	48 89 45 e0                                     	mov    QWORD PTR [rbp-0x20],rax
  6cefe4:	48 83 7d e0 00                                  	cmp    QWORD PTR [rbp-0x20],0x0
  6cefe9:	0f 95 c0                                        	setne  al
  6cefec:	84 c0                                           	test   al,al
  6cefee:	0f 85 f1 fe ff ff                               	jne    6ceee5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4bdb>
  6ceff4:	48 83 c4 78                                     	add    rsp,0x78
  6ceff8:	5b                                              	pop    rbx
  6ceff9:	c9                                              	leave
  6ceffa:	c3                                              	ret
