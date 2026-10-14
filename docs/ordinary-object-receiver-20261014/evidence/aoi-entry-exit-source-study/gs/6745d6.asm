
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006745d6 <_ZN16iCoreServerShellD1Ev@@Base+0x8b6>:
  6745d6:	55                                              	push   rbp
  6745d7:	48 89 e5                                        	mov    rbp,rsp
  6745da:	41 55                                           	push   r13
  6745dc:	41 54                                           	push   r12
  6745de:	53                                              	push   rbx
  6745df:	48 81 ec 78 08 00 00                            	sub    rsp,0x878
  6745e6:	48 89 bd 78 f7 ff ff                            	mov    QWORD PTR [rbp-0x888],rdi
  6745ed:	89 b5 74 f7 ff ff                               	mov    DWORD PTR [rbp-0x88c],esi
  6745f3:	48 8b 05 ce 9e 81 01                            	mov    rax,QWORD PTR [rip+0x1819ece]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6745fa:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  674601:	8b 95 74 f7 ff ff                               	mov    edx,DWORD PTR [rbp-0x88c]
  674607:	89 d6                                           	mov    esi,edx
  674609:	48 89 c7                                        	mov    rdi,rax
  67460c:	e8 2b 09 e6 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  674611:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  674615:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  67461a:	0f 84 13 06 00 00                               	je     674c33 <_ZN16iCoreServerShellD1Ev@@Base+0xf13>
  674620:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674624:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  67462a:	48 8b 05 97 9e 81 01                            	mov    rax,QWORD PTR [rip+0x1819e97]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  674631:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  674638:	89 d6                                           	mov    esi,edx
  67463a:	48 89 c7                                        	mov    rdi,rax
  67463d:	e8 ec 6d e4 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  674642:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  674646:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  67464a:	8b 80 0c 01 00 00                               	mov    eax,DWORD PTR [rax+0x10c]
  674650:	85 c0                                           	test   eax,eax
  674652:	74 0a                                           	je     67465e <_ZN16iCoreServerShellD1Ev@@Base+0x93e>
  674654:	b8 00 00 00 00                                  	mov    eax,0x0
  674659:	e9 da 05 00 00                                  	jmp    674c38 <_ZN16iCoreServerShellD1Ev@@Base+0xf18>
  67465e:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  674663:	0f 84 ca 05 00 00                               	je     674c33 <_ZN16iCoreServerShellD1Ev@@Base+0xf13>
  674669:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67466d:	ba 01 00 00 00                                  	mov    edx,0x1
  674672:	be 00 20 00 00                                  	mov    esi,0x2000
  674677:	48 89 c7                                        	mov    rdi,rax
  67467a:	e8 29 88 e6 ff                                  	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  67467f:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674683:	48 89 c7                                        	mov    rdi,rax
  674686:	e8 31 02 e6 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  67468b:	48 8b 15 d6 98 81 01                            	mov    rdx,QWORD PTR [rip+0x18198d6]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  674692:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  674695:	48 8b 55 c0                                     	mov    rdx,QWORD PTR [rbp-0x40]
  674699:	8b 52 74                                        	mov    edx,DWORD PTR [rdx+0x74]
  67469c:	48 63 d2                                        	movsxd rdx,edx
  67469f:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  6746a6:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  6746aa:	48 8b 4a 18                                     	mov    rcx,QWORD PTR [rdx+0x18]
  6746ae:	48 8b 55 c0                                     	mov    rdx,QWORD PTR [rbp-0x40]
  6746b2:	8b 52 7c                                        	mov    edx,DWORD PTR [rdx+0x7c]
  6746b5:	48 63 d2                                        	movsxd rdx,edx
  6746b8:	48 69 d2 88 1f 00 00                            	imul   rdx,rdx,0x1f88
  6746bf:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  6746c3:	89 c6                                           	mov    esi,eax
  6746c5:	48 89 d7                                        	mov    rdi,rdx
  6746c8:	e8 2f a9 05 00                                  	call   6ceffc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cf2>
  6746cd:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6746d1:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6746d7:	83 f8 04                                        	cmp    eax,0x4
  6746da:	75 07                                           	jne    6746e3 <_ZN16iCoreServerShellD1Ev@@Base+0x9c3>
  6746dc:	b8 02 00 00 00                                  	mov    eax,0x2
  6746e1:	eb 05                                           	jmp    6746e8 <_ZN16iCoreServerShellD1Ev@@Base+0x9c8>
  6746e3:	b8 00 00 00 00                                  	mov    eax,0x0
  6746e8:	48 8b 55 c0                                     	mov    rdx,QWORD PTR [rbp-0x40]
  6746ec:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  6746f2:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  6746f6:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  6746fc:	48 8b 0d 65 98 81 01                            	mov    rcx,QWORD PTR [rip+0x1819865]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  674703:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  674706:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  67470a:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  67470d:	48 63 c9                                        	movsxd rcx,ecx
  674710:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  674717:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  67471b:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  67471f:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  674723:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  674726:	48 63 c9                                        	movsxd rcx,ecx
  674729:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  674730:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  674734:	41 b8 00 00 00 00                               	mov    r8d,0x0
  67473a:	89 c1                                           	mov    ecx,eax
  67473c:	89 de                                           	mov    esi,ebx
  67473e:	e8 73 b3 05 00                                  	call   6cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>
  674743:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674747:	48 89 c7                                        	mov    rdi,rax
  67474a:	e8 a5 87 e6 ff                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  67474f:	89 c2                                           	mov    edx,eax
  674751:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674755:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  674758:	48 8b 0d 09 98 81 01                            	mov    rcx,QWORD PTR [rip+0x1819809]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  67475f:	48 8b 19                                        	mov    rbx,QWORD PTR [rcx]
  674762:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  674766:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  674769:	48 63 c9                                        	movsxd rcx,ecx
  67476c:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  674773:	48 8d 0c 0b                                     	lea    rcx,[rbx+rcx*1]
  674777:	89 c6                                           	mov    esi,eax
  674779:	48 89 cf                                        	mov    rdi,rcx
  67477c:	e8 43 92 06 00                                  	call   6dd9c4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136ba>
  674781:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674785:	48 8d 55 b0                                     	lea    rdx,[rbp-0x50]
  674789:	48 8d 4d b4                                     	lea    rcx,[rbp-0x4c]
  67478d:	48 89 ce                                        	mov    rsi,rcx
  674790:	48 89 c7                                        	mov    rdi,rax
  674793:	e8 f2 b4 f8 ff                                  	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  674798:	8b 55 b0                                        	mov    edx,DWORD PTR [rbp-0x50]
  67479b:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  67479e:	48 8b 0d c3 97 81 01                            	mov    rcx,QWORD PTR [rip+0x18197c3]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6747a5:	48 8b 19                                        	mov    rbx,QWORD PTR [rcx]
  6747a8:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  6747ac:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  6747af:	48 63 c9                                        	movsxd rcx,ecx
  6747b2:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  6747b9:	48 8d 0c 0b                                     	lea    rcx,[rbx+rcx*1]
  6747bd:	89 c6                                           	mov    esi,eax
  6747bf:	48 89 cf                                        	mov    rdi,rcx
  6747c2:	e8 97 58 06 00                                  	call   6da05e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xfd54>
  6747c7:	85 c0                                           	test   eax,eax
  6747c9:	0f 95 c0                                        	setne  al
  6747cc:	84 c0                                           	test   al,al
  6747ce:	0f 84 ab 00 00 00                               	je     67487f <_ZN16iCoreServerShellD1Ev@@Base+0xb5f>
  6747d4:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6747d8:	8b 90 44 71 08 00                               	mov    edx,DWORD PTR [rax+0x87144]
  6747de:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6747e2:	8b 80 40 71 08 00                               	mov    eax,DWORD PTR [rax+0x87140]
  6747e8:	48 8d 4d 90                                     	lea    rcx,[rbp-0x70]
  6747ec:	89 c6                                           	mov    esi,eax
  6747ee:	48 8b 05 73 97 81 01                            	mov    rax,QWORD PTR [rip+0x1819773]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6747f5:	48 89 c7                                        	mov    rdi,rax
  6747f8:	e8 d9 40 07 00                                  	call   6e88d6 <_ZN12KSubWorldSetD1Ev@@Base+0x1bc0>
  6747fd:	85 c0                                           	test   eax,eax
  6747ff:	0f 95 c0                                        	setne  al
  674802:	84 c0                                           	test   al,al
  674804:	74 6f                                           	je     674875 <_ZN16iCoreServerShellD1Ev@@Base+0xb55>
  674806:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  67480a:	ba 01 00 00 00                                  	mov    edx,0x1
  67480f:	be 08 00 00 00                                  	mov    esi,0x8
  674814:	48 89 c7                                        	mov    rdi,rax
  674817:	e8 7c 4b f3 ff                                  	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  67481c:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674820:	ba 00 00 00 00                                  	mov    edx,0x0
  674825:	be 04 00 00 00                                  	mov    esi,0x4
  67482a:	48 89 c7                                        	mov    rdi,rax
  67482d:	e8 66 4b f3 ff                                  	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  674832:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674836:	8b 98 4c 71 08 00                               	mov    ebx,DWORD PTR [rax+0x8714c]
  67483c:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674840:	8b 88 48 71 08 00                               	mov    ecx,DWORD PTR [rax+0x87148]
  674846:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67484a:	8b 80 40 71 08 00                               	mov    eax,DWORD PTR [rax+0x87140]
  674850:	89 c2                                           	mov    edx,eax
  674852:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674856:	41 b9 00 00 00 00                               	mov    r9d,0x0
  67485c:	41 89 d8                                        	mov    r8d,ebx
  67485f:	48 89 c6                                        	mov    rsi,rax
  674862:	48 8b 05 7f 81 81 01                            	mov    rax,QWORD PTR [rip+0x181817f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  674869:	48 8d b8 20 34 00 00                            	lea    rdi,[rax+0x3420]
  674870:	e8 65 be fc ff                                  	call   6406da <_ZN11KResListSvrD1Ev@@Base+0x1652a>
  674875:	b8 01 00 00 00                                  	mov    eax,0x1
  67487a:	e9 b9 03 00 00                                  	jmp    674c38 <_ZN16iCoreServerShellD1Ev@@Base+0xf18>
  67487f:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674883:	48 89 c7                                        	mov    rdi,rax
  674886:	e8 41 77 e6 ff                                  	call   4dbfcc <_ZN12KNpcTemplateD1Ev@@Base+0x3822>
  67488b:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67488f:	be 08 00 00 00                                  	mov    esi,0x8
  674894:	48 89 c7                                        	mov    rdi,rax
  674897:	e8 1c 01 e6 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  67489c:	85 c0                                           	test   eax,eax
  67489e:	0f 95 c0                                        	setne  al
  6748a1:	84 c0                                           	test   al,al
  6748a3:	74 30                                           	je     6748d5 <_ZN16iCoreServerShellD1Ev@@Base+0xbb5>
  6748a5:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6748a9:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  6748ac:	89 c2                                           	mov    edx,eax
  6748ae:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6748b2:	48 8b 4d b8                                     	mov    rcx,QWORD PTR [rbp-0x48]
  6748b6:	48 8d 99 c8 51 00 00                            	lea    rbx,[rcx+0x51c8]
  6748bd:	41 b8 01 00 00 00                               	mov    r8d,0x1
  6748c3:	89 d1                                           	mov    ecx,edx
  6748c5:	48 89 c2                                        	mov    rdx,rax
  6748c8:	be 02 00 00 00                                  	mov    esi,0x2
  6748cd:	48 89 df                                        	mov    rdi,rbx
  6748d0:	e8 21 cc 18 00                                  	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  6748d5:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6748d9:	48 05 a0 01 00 00                               	add    rax,0x1a0
  6748df:	be 00 00 00 00                                  	mov    esi,0x0
  6748e4:	48 89 c7                                        	mov    rdi,rax
  6748e7:	e8 b6 41 1b 00                                  	call   828aa2 <_ZN8KPiPCoreD1Ev@@Base+0x1ac8c>
  6748ec:	c6 45 a0 4c                                     	mov    BYTE PTR [rbp-0x60],0x4c
  6748f0:	c6 45 a5 00                                     	mov    BYTE PTR [rbp-0x5b],0x0
  6748f4:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6748f8:	48 89 c7                                        	mov    rdi,rax
  6748fb:	e8 ca 55 e4 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  674900:	89 45 a1                                        	mov    DWORD PTR [rbp-0x5f],eax
  674903:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674907:	48 8d 55 a0                                     	lea    rdx,[rbp-0x60]
  67490b:	41 b8 64 00 00 00                               	mov    r8d,0x64
  674911:	b9 06 00 00 00                                  	mov    ecx,0x6
  674916:	48 89 c6                                        	mov    rsi,rax
  674919:	48 8b 05 c8 80 81 01                            	mov    rax,QWORD PTR [rip+0x18180c8]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  674920:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  674927:	e8 1e 3b fd ff                                  	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  67492c:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674930:	be 04 00 00 00                                  	mov    esi,0x4
  674935:	48 89 c7                                        	mov    rdi,rax
  674938:	e8 6d 76 e6 ff                                  	call   4dbfaa <_ZN12KNpcTemplateD1Ev@@Base+0x3800>
  67493d:	84 c0                                           	test   al,al
  67493f:	74 7d                                           	je     6749be <_ZN16iCoreServerShellD1Ev@@Base+0xc9e>
  674941:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674945:	ba 01 00 00 00                                  	mov    edx,0x1
  67494a:	be 04 00 00 00                                  	mov    esi,0x4
  67494f:	48 89 c7                                        	mov    rdi,rax
  674952:	e8 05 76 e6 ff                                  	call   4dbf5c <_ZN12KNpcTemplateD1Ev@@Base+0x37b2>
  674957:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  67495b:	ba 01 00 00 00                                  	mov    edx,0x1
  674960:	be 00 02 00 00                                  	mov    esi,0x200
  674965:	48 89 c7                                        	mov    rdi,rax
  674968:	e8 ef 75 e6 ff                                  	call   4dbf5c <_ZN12KNpcTemplateD1Ev@@Base+0x37b2>
  67496d:	48 8b 05 4c 88 81 01                            	mov    rax,QWORD PTR [rip+0x181884c]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  674974:	48 8d 80 00 79 04 00                            	lea    rax,[rax+0x47900]
  67497b:	48 89 c7                                        	mov    rdi,rax
  67497e:	e8 55 6a dd ff                                  	call   44b3d8 <strlen@plt>
  674983:	41 89 c5                                        	mov    r13d,eax
  674986:	48 8b 05 33 88 81 01                            	mov    rax,QWORD PTR [rip+0x1818833]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  67498d:	4c 8d a0 00 79 04 00                            	lea    r12,[rax+0x47900]
  674994:	48 8b 05 25 88 81 01                            	mov    rax,QWORD PTR [rip+0x1818825]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  67499b:	48 8d 98 00 b5 02 00                            	lea    rbx,[rax+0x2b500]
  6749a2:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6749a6:	48 89 c7                                        	mov    rdi,rax
  6749a9:	e8 2e 55 e4 ff                                  	call   4b9edc <Decrypt@@Base+0xc70d>
  6749ae:	44 89 e9                                        	mov    ecx,r13d
  6749b1:	4c 89 e2                                        	mov    rdx,r12
  6749b4:	48 89 de                                        	mov    rsi,rbx
  6749b7:	89 c7                                           	mov    edi,eax
  6749b9:	e8 ae f3 08 00                                  	call   703d6c <_ZN8KBuySellD1Ev@@Base+0x7a22>
  6749be:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6749c2:	48 05 58 75 08 00                               	add    rax,0x87558
  6749c8:	be 00 00 00 00                                  	mov    esi,0x0
  6749cd:	48 89 c7                                        	mov    rdi,rax
  6749d0:	e8 ff 88 3c 00                                  	call   a3d2d4 <_ZN15KBattleRankViewD1Ev@@Base+0x9678>
  6749d5:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  6749d9:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  6749de:	74 13                                           	je     6749f3 <_ZN16iCoreServerShellD1Ev@@Base+0xcd3>
  6749e0:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  6749e4:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6749e8:	48 89 d6                                        	mov    rsi,rdx
  6749eb:	48 89 c7                                        	mov    rdi,rax
  6749ee:	e8 49 ee 3c 00                                  	call   a4383c <_ZN14KPlayerXclData9CreateInsEv@@Base+0x43a>
  6749f3:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6749f7:	48 05 e8 0b 09 00                               	add    rax,0x90be8
  6749fd:	48 89 c7                                        	mov    rdi,rax
  674a00:	e8 47 0f 41 00                                  	call   a8594c <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x1902>
  674a05:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a09:	48 05 c0 00 00 00                               	add    rax,0xc0
  674a0f:	48 89 c7                                        	mov    rdi,rax
  674a12:	e8 d3 df e7 ff                                  	call   4f29ea <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9b68>
  674a17:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  674a1b:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  674a20:	74 32                                           	je     674a54 <_ZN16iCoreServerShellD1Ev@@Base+0xd34>
  674a22:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  674a26:	0f b7 40 08                                     	movzx  eax,WORD PTR [rax+0x8]
  674a2a:	0f b7 c8                                        	movzx  ecx,ax
  674a2d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  674a31:	0f b6 40 06                                     	movzx  eax,BYTE PTR [rax+0x6]
  674a35:	0f b6 d0                                        	movzx  edx,al
  674a38:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a3c:	48 89 c6                                        	mov    rsi,rax
  674a3f:	48 8b 05 a2 7f 81 01                            	mov    rax,QWORD PTR [rip+0x1817fa2]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  674a46:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  674a4d:	e8 1e af fd ff                                  	call   64f970 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4e50>
  674a52:	eb 21                                           	jmp    674a75 <_ZN16iCoreServerShellD1Ev@@Base+0xd55>
  674a54:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a58:	48 05 c0 00 00 00                               	add    rax,0xc0
  674a5e:	b9 00 00 00 00                                  	mov    ecx,0x0
  674a63:	ba ff ff 00 00                                  	mov    edx,0xffff
  674a68:	be ff 00 00 00                                  	mov    esi,0xff
  674a6d:	48 89 c7                                        	mov    rdi,rax
  674a70:	e8 2d bf fb ff                                  	call   6309a2 <_ZN11KResListSvrD1Ev@@Base+0x67f2>
  674a75:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a79:	48 05 a8 03 00 00                               	add    rax,0x3a8
  674a7f:	48 89 c7                                        	mov    rdi,rax
  674a82:	e8 6b 98 0f 00                                  	call   76e2f2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3e71e>
  674a87:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a8b:	48 8d 90 b8 10 09 00                            	lea    rdx,[rax+0x910b8]
  674a92:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674a96:	48 89 c6                                        	mov    rsi,rax
  674a99:	48 89 d7                                        	mov    rdi,rdx
  674a9c:	e8 67 8e 12 00                                  	call   79d908 <_ZN13KItemTemplateD1Ev@@Base+0x1391e>
  674aa1:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  674aa5:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674aa9:	48 89 c6                                        	mov    rsi,rax
  674aac:	48 8b 05 35 7f 81 01                            	mov    rax,QWORD PTR [rip+0x1817f35]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  674ab3:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  674aba:	e8 b5 ca fd ff                                  	call   651574 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x6a54>
  674abf:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674ac3:	be 08 00 00 00                                  	mov    esi,0x8
  674ac8:	48 89 c7                                        	mov    rdi,rax
  674acb:	e8 e8 fe e5 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  674ad0:	41 89 c4                                        	mov    r12d,eax
  674ad3:	48 8b 5d b8                                     	mov    rbx,QWORD PTR [rbp-0x48]
  674ad7:	e8 7e 8b 6f 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  674adc:	45 89 e0                                        	mov    r8d,r12d
  674adf:	48 8d 0d d4 85 d3 00                            	lea    rcx,[rip+0xd385d4]        # 13ad0ba <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49bba>
  674ae6:	48 8d 15 e0 85 d3 00                            	lea    rdx,[rip+0xd385e0]        # 13ad0cd <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49bcd>
  674aed:	48 89 de                                        	mov    rsi,rbx
  674af0:	48 89 c7                                        	mov    rdi,rax
  674af3:	b8 00 00 00 00                                  	mov    eax,0x0
  674af8:	e8 77 8c 6f 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  674afd:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674b01:	be 08 00 00 00                                  	mov    esi,0x8
  674b06:	48 89 c7                                        	mov    rdi,rax
  674b09:	e8 aa fe e5 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  674b0e:	41 89 c4                                        	mov    r12d,eax
  674b11:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  674b15:	44 8b 68 70                                     	mov    r13d,DWORD PTR [rax+0x70]
  674b19:	48 8b 5d b8                                     	mov    rbx,QWORD PTR [rbp-0x48]
  674b1d:	e8 38 8b 6f 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  674b22:	45 89 e1                                        	mov    r9d,r12d
  674b25:	45 89 e8                                        	mov    r8d,r13d
  674b28:	48 8d 0d a1 85 d3 00                            	lea    rcx,[rip+0xd385a1]        # 13ad0d0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49bd0>
  674b2f:	48 8d 15 b1 85 d3 00                            	lea    rdx,[rip+0xd385b1]        # 13ad0e7 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49be7>
  674b36:	48 89 de                                        	mov    rsi,rbx
  674b39:	48 89 c7                                        	mov    rdi,rax
  674b3c:	b8 00 00 00 00                                  	mov    eax,0x0
  674b41:	e8 2e 8c 6f 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  674b46:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674b4a:	48 89 c6                                        	mov    rsi,rax
  674b4d:	48 8b 05 64 98 81 01                            	mov    rax,QWORD PTR [rip+0x1819864]        # 1e8e3b8 <g_EventManager@@Base-0x1ece528>
  674b54:	48 89 c7                                        	mov    rdi,rax
  674b57:	e8 78 b6 5c 00                                  	call   c401d4 <_ZN9KEventMgrD1Ev@@Base+0x680>
  674b5c:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  674b60:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  674b66:	89 c6                                           	mov    esi,eax
  674b68:	48 8b 05 79 7e 81 01                            	mov    rax,QWORD PTR [rip+0x1817e79]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  674b6f:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  674b76:	e8 53 dd fd ff                                  	call   6528ce <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x7dae>
  674b7b:	48 8b 05 46 99 81 01                            	mov    rax,QWORD PTR [rip+0x1819946]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  674b82:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  674b85:	85 c0                                           	test   eax,eax
  674b87:	0f 85 a6 00 00 00                               	jne    674c33 <_ZN16iCoreServerShellD1Ev@@Base+0xf13>
  674b8d:	c6 85 80 f7 ff ff 28                            	mov    BYTE PTR [rbp-0x880],0x28
  674b94:	c6 85 85 f7 ff ff 08                            	mov    BYTE PTR [rbp-0x87b],0x8
  674b9b:	c7 85 86 f7 ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0x87a],0x0
  674ba5:	c6 85 8a f7 ff ff 00                            	mov    BYTE PTR [rbp-0x876],0x0
  674bac:	c6 85 8b f7 ff ff 00                            	mov    BYTE PTR [rbp-0x875],0x0
  674bb3:	48 8d 85 80 f7 ff ff                            	lea    rax,[rbp-0x880]
  674bba:	48 83 c0 0e                                     	add    rax,0xe
  674bbe:	ba 00 08 00 00                                  	mov    edx,0x800
  674bc3:	48 8d 35 21 85 d3 00                            	lea    rsi,[rip+0xd38521]        # 13ad0eb <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49beb>
  674bca:	48 89 c7                                        	mov    rdi,rax
  674bcd:	e8 36 64 dd ff                                  	call   44b008 <strncpy@plt>
  674bd2:	48 8d 85 80 f7 ff ff                            	lea    rax,[rbp-0x880]
  674bd9:	48 83 c0 0e                                     	add    rax,0xe
  674bdd:	48 89 c7                                        	mov    rdi,rax
  674be0:	e8 f3 67 dd ff                                  	call   44b3d8 <strlen@plt>
  674be5:	83 c0 0f                                        	add    eax,0xf
  674be8:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  674beb:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  674bee:	83 e8 01                                        	sub    eax,0x1
  674bf1:	89 85 81 f7 ff ff                               	mov    DWORD PTR [rbp-0x87f],eax
  674bf7:	48 8b 05 ca 98 81 01                            	mov    rax,QWORD PTR [rip+0x18198ca]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  674bfe:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  674c05:	48 85 c0                                        	test   rax,rax
  674c08:	74 29                                           	je     674c33 <_ZN16iCoreServerShellD1Ev@@Base+0xf13>
  674c0a:	48 8b 05 b7 98 81 01                            	mov    rax,QWORD PTR [rip+0x18198b7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  674c11:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  674c18:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  674c1c:	8b 8a fc 02 00 00                               	mov    ecx,DWORD PTR [rdx+0x2fc]
  674c22:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  674c25:	48 8d 9d 80 f7 ff ff                            	lea    rbx,[rbp-0x880]
  674c2c:	48 89 de                                        	mov    rsi,rbx
  674c2f:	89 cf                                           	mov    edi,ecx
  674c31:	ff d0                                           	call   rax
  674c33:	b8 01 00 00 00                                  	mov    eax,0x1
  674c38:	48 81 c4 78 08 00 00                            	add    rsp,0x878
  674c3f:	5b                                              	pop    rbx
  674c40:	41 5c                                           	pop    r12
  674c42:	41 5d                                           	pop    r13
  674c44:	c9                                              	leave
  674c45:	c3                                              	ret
