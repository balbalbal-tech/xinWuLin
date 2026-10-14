
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006406da <_ZN11KResListSvrD1Ev@@Base+0x1652a>:
  6406da:	55                                              	push   rbp
  6406db:	48 89 e5                                        	mov    rbp,rsp
  6406de:	41 54                                           	push   r12
  6406e0:	53                                              	push   rbx
  6406e1:	48 83 c4 80                                     	add    rsp,0xffffffffffffff80
  6406e5:	48 89 7d 98                                     	mov    QWORD PTR [rbp-0x68],rdi
  6406e9:	48 89 75 90                                     	mov    QWORD PTR [rbp-0x70],rsi
  6406ed:	89 55 8c                                        	mov    DWORD PTR [rbp-0x74],edx
  6406f0:	89 4d 88                                        	mov    DWORD PTR [rbp-0x78],ecx
  6406f3:	44 89 45 84                                     	mov    DWORD PTR [rbp-0x7c],r8d
  6406f7:	44 89 4d 80                                     	mov    DWORD PTR [rbp-0x80],r9d
  6406fb:	48 c7 45 c0 00 00 00 00                         	mov    QWORD PTR [rbp-0x40],0x0
  640703:	48 c7 45 c8 00 00 00 00                         	mov    QWORD PTR [rbp-0x38],0x0
  64070b:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  64070f:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  640712:	48 83 c0 10                                     	add    rax,0x10
  640716:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  640719:	48 8b 55 90                                     	mov    rdx,QWORD PTR [rbp-0x70]
  64071d:	48 89 d7                                        	mov    rdi,rdx
  640720:	ff d0                                           	call   rax
  640722:	85 c0                                           	test   eax,eax
  640724:	0f 95 c0                                        	setne  al
  640727:	84 c0                                           	test   al,al
  640729:	74 49                                           	je     640774 <_ZN11KResListSvrD1Ev@@Base+0x165c4>
  64072b:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  64072f:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  640733:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640737:	48 89 c7                                        	mov    rdi,rax
  64073a:	e8 af 97 e7 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  64073f:	85 c0                                           	test   eax,eax
  640741:	0f 95 c0                                        	setne  al
  640744:	84 c0                                           	test   al,al
  640746:	74 7a                                           	je     6407c2 <_ZN11KResListSvrD1Ev@@Base+0x16612>
  640748:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  64074c:	48 89 c7                                        	mov    rdi,rax
  64074f:	e8 b4 97 e7 ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  640754:	89 c2                                           	mov    edx,eax
  640756:	48 8b 05 6b dd 84 01                            	mov    rax,QWORD PTR [rip+0x184dd6b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64075d:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  640764:	89 d6                                           	mov    esi,edx
  640766:	48 89 c7                                        	mov    rdi,rax
  640769:	e8 ce 47 e9 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  64076e:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  640772:	eb 4e                                           	jmp    6407c2 <_ZN11KResListSvrD1Ev@@Base+0x16612>
  640774:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  640778:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  64077b:	48 83 c0 08                                     	add    rax,0x8
  64077f:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  640782:	48 8b 55 90                                     	mov    rdx,QWORD PTR [rbp-0x70]
  640786:	48 89 d7                                        	mov    rdi,rdx
  640789:	ff d0                                           	call   rax
  64078b:	85 c0                                           	test   eax,eax
  64078d:	0f 95 c0                                        	setne  al
  640790:	84 c0                                           	test   al,al
  640792:	74 2e                                           	je     6407c2 <_ZN11KResListSvrD1Ev@@Base+0x16612>
  640794:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  640798:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  64079c:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6407a0:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  6407a6:	48 8b 05 1b dd 84 01                            	mov    rax,QWORD PTR [rip+0x184dd1b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6407ad:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6407b4:	89 d6                                           	mov    esi,edx
  6407b6:	48 89 c7                                        	mov    rdi,rax
  6407b9:	e8 70 ac e7 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6407be:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  6407c2:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  6407c7:	74 1c                                           	je     6407e5 <_ZN11KResListSvrD1Ev@@Base+0x16635>
  6407c9:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6407cd:	be 00 20 00 00                                  	mov    esi,0x2000
  6407d2:	48 89 c7                                        	mov    rdi,rax
  6407d5:	e8 de 41 e9 ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  6407da:	85 c0                                           	test   eax,eax
  6407dc:	75 07                                           	jne    6407e5 <_ZN11KResListSvrD1Ev@@Base+0x16635>
  6407de:	b8 01 00 00 00                                  	mov    eax,0x1
  6407e3:	eb 05                                           	jmp    6407ea <_ZN11KResListSvrD1Ev@@Base+0x1663a>
  6407e5:	b8 00 00 00 00                                  	mov    eax,0x0
  6407ea:	84 c0                                           	test   al,al
  6407ec:	0f 85 06 08 00 00                               	jne    640ff8 <_ZN11KResListSvrD1Ev@@Base+0x16e48>
  6407f2:	48 83 7d c8 00                                  	cmp    QWORD PTR [rbp-0x38],0x0
  6407f7:	0f 84 fb 07 00 00                               	je     640ff8 <_ZN11KResListSvrD1Ev@@Base+0x16e48>
  6407fd:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640801:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  640804:	89 c6                                           	mov    esi,eax
  640806:	48 8b 05 5b d7 84 01                            	mov    rax,QWORD PTR [rip+0x184d75b]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  64080d:	48 89 c7                                        	mov    rdi,rax
  640810:	e8 c9 82 0a 00                                  	call   6e8ade <_ZN12KSubWorldSetD1Ev@@Base+0x1dc8>
  640815:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  640819:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  64081d:	0f b6 00                                        	movzx  eax,BYTE PTR [rax]
  640820:	0f be c0                                        	movsx  eax,al
  640823:	3b 45 80                                        	cmp    eax,DWORD PTR [rbp-0x80]
  640826:	7e 0a                                           	jle    640832 <_ZN11KResListSvrD1Ev@@Base+0x16682>
  640828:	b8 00 00 00 00                                  	mov    eax,0x0
  64082d:	e9 cb 07 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  640832:	8b 45 8c                                        	mov    eax,DWORD PTR [rbp-0x74]
  640835:	89 c6                                           	mov    esi,eax
  640837:	48 8b 05 2a d7 84 01                            	mov    rax,QWORD PTR [rip+0x184d72a]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  64083e:	48 89 c7                                        	mov    rdi,rax
  640841:	e8 72 67 0a 00                                  	call   6e6fb8 <_ZN12KSubWorldSetD1Ev@@Base+0x2a2>
  640846:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  640849:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  64084e:	74 18                                           	je     640868 <_ZN11KResListSvrD1Ev@@Base+0x166b8>
  640850:	83 7d dc 01                                     	cmp    DWORD PTR [rbp-0x24],0x1
  640854:	0f 94 c0                                        	sete   al
  640857:	0f b6 d0                                        	movzx  edx,al
  64085a:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  64085e:	89 d6                                           	mov    esi,edx
  640860:	48 89 c7                                        	mov    rdi,rax
  640863:	e8 ca 15 ea ff                                  	call   4e1e32 <_ZN12KNpcTemplateD1Ev@@Base+0x9688>
  640868:	83 7d dc ff                                     	cmp    DWORD PTR [rbp-0x24],0xffffffff
  64086c:	0f 85 45 01 00 00                               	jne    6409b7 <_ZN11KResListSvrD1Ev@@Base+0x16807>
  640872:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640876:	48 89 c7                                        	mov    rdi,rax
  640879:	e8 70 96 e7 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  64087e:	85 c0                                           	test   eax,eax
  640880:	0f 95 c0                                        	setne  al
  640883:	84 c0                                           	test   al,al
  640885:	0f 84 22 01 00 00                               	je     6409ad <_ZN11KResListSvrD1Ev@@Base+0x167fd>
  64088b:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  64088f:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640892:	85 c0                                           	test   eax,eax
  640894:	0f 88 e3 00 00 00                               	js     64097d <_ZN11KResListSvrD1Ev@@Base+0x167cd>
  64089a:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  64089e:	48 89 c7                                        	mov    rdi,rax
  6408a1:	e8 62 96 e7 ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  6408a6:	48 8b 15 bb d6 84 01                            	mov    rdx,QWORD PTR [rip+0x184d6bb]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6408ad:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  6408b0:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  6408b4:	8b 52 74                                        	mov    edx,DWORD PTR [rdx+0x74]
  6408b7:	48 63 d2                                        	movsxd rdx,edx
  6408ba:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  6408c1:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  6408c5:	48 81 c2 c0 00 00 00                            	add    rdx,0xc0
  6408cc:	89 c6                                           	mov    esi,eax
  6408ce:	48 89 d7                                        	mov    rdi,rdx
  6408d1:	e8 a8 3e eb ff                                  	call   4f477e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x13d8>
  6408d6:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  6408db:	0f 84 9c 00 00 00                               	je     64097d <_ZN11KResListSvrD1Ev@@Base+0x167cd>
  6408e1:	48 8b 05 80 d6 84 01                            	mov    rax,QWORD PTR [rip+0x184d680]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6408e8:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6408eb:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6408ef:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6408f2:	48 98                                           	cdqe
  6408f4:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6408fb:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6408ff:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  640902:	89 c2                                           	mov    edx,eax
  640904:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640908:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  64090c:	48 8d 99 c8 51 00 00                            	lea    rbx,[rcx+0x51c8]
  640913:	41 b8 00 00 00 00                               	mov    r8d,0x0
  640919:	89 d1                                           	mov    ecx,edx
  64091b:	48 89 c2                                        	mov    rdx,rax
  64091e:	be 02 00 00 00                                  	mov    esi,0x2
  640923:	48 89 df                                        	mov    rdi,rbx
  640926:	e8 cb 0b 1c 00                                  	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  64092b:	48 8b 05 36 d6 84 01                            	mov    rax,QWORD PTR [rip+0x184d636]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640932:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640935:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640939:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  64093c:	48 98                                           	cdqe
  64093e:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640945:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640949:	44 8b 60 10                                     	mov    r12d,DWORD PTR [rax+0x10]
  64094d:	48 8b 5d c0                                     	mov    rbx,QWORD PTR [rbp-0x40]
  640951:	e8 04 cd 72 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  640956:	41 b9 00 00 00 00                               	mov    r9d,0x0
  64095c:	45 89 e0                                        	mov    r8d,r12d
  64095f:	48 8d 0d 07 55 d6 00                            	lea    rcx,[rip+0xd65507]        # 13a5e6d <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4296d>
  640966:	48 8d 15 17 55 d6 00                            	lea    rdx,[rip+0xd65517]        # 13a5e84 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42984>
  64096d:	48 89 de                                        	mov    rsi,rbx
  640970:	48 89 c7                                        	mov    rdi,rax
  640973:	b8 00 00 00 00                                  	mov    eax,0x0
  640978:	e8 f7 cd 72 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  64097d:	8b 5d 84                                        	mov    ebx,DWORD PTR [rbp-0x7c]
  640980:	8b 4d 88                                        	mov    ecx,DWORD PTR [rbp-0x78]
  640983:	8b 55 8c                                        	mov    edx,DWORD PTR [rbp-0x74]
  640986:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  64098a:	41 89 d8                                        	mov    r8d,ebx
  64098d:	48 89 c6                                        	mov    rsi,rax
  640990:	48 8b 05 51 c0 84 01                            	mov    rax,QWORD PTR [rip+0x184c051]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  640997:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  64099e:	e8 f9 c8 00 00                                  	call   64d29c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x277c>
  6409a3:	b8 02 00 00 00                                  	mov    eax,0x2
  6409a8:	e9 50 06 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  6409ad:	b8 00 00 00 00                                  	mov    eax,0x0
  6409b2:	e9 46 06 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  6409b7:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  6409bb:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  6409be:	3b 45 8c                                        	cmp    eax,DWORD PTR [rbp-0x74]
  6409c1:	0f 85 85 00 00 00                               	jne    640a4c <_ZN11KResListSvrD1Ev@@Base+0x1689c>
  6409c7:	48 8b 5d c8                                     	mov    rbx,QWORD PTR [rbp-0x38]
  6409cb:	8b 4d 84                                        	mov    ecx,DWORD PTR [rbp-0x7c]
  6409ce:	8b 55 88                                        	mov    edx,DWORD PTR [rbp-0x78]
  6409d1:	48 8b 45 98                                     	mov    rax,QWORD PTR [rbp-0x68]
  6409d5:	41 b9 01 00 00 00                               	mov    r9d,0x1
  6409db:	41 b8 01 00 00 00                               	mov    r8d,0x1
  6409e1:	48 89 de                                        	mov    rsi,rbx
  6409e4:	48 89 c7                                        	mov    rdi,rax
  6409e7:	e8 04 f8 ff ff                                  	call   6401f0 <_ZN11KResListSvrD1Ev@@Base+0x16040>
  6409ec:	85 c0                                           	test   eax,eax
  6409ee:	0f 95 c0                                        	setne  al
  6409f1:	84 c0                                           	test   al,al
  6409f3:	74 4d                                           	je     640a42 <_ZN11KResListSvrD1Ev@@Base+0x16892>
  6409f5:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  6409fa:	74 3c                                           	je     640a38 <_ZN11KResListSvrD1Ev@@Base+0x16888>
  6409fc:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640a00:	8b 98 fc 02 00 00                               	mov    ebx,DWORD PTR [rax+0x2fc]
  640a06:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640a0a:	48 89 c7                                        	mov    rdi,rax
  640a0d:	e8 aa 3e e9 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  640a12:	48 8b 15 4f d5 84 01                            	mov    rdx,QWORD PTR [rip+0x184d54f]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640a19:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  640a1c:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  640a1f:	48 63 d2                                        	movsxd rdx,edx
  640a22:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  640a29:	48 01 d1                                        	add    rcx,rdx
  640a2c:	89 da                                           	mov    edx,ebx
  640a2e:	89 c6                                           	mov    esi,eax
  640a30:	48 89 cf                                        	mov    rdi,rcx
  640a33:	e8 0e cc 09 00                                  	call   6dd646 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1333c>
  640a38:	b8 01 00 00 00                                  	mov    eax,0x1
  640a3d:	e9 bb 05 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  640a42:	b8 00 00 00 00                                  	mov    eax,0x0
  640a47:	e9 b1 05 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  640a4c:	48 8b 05 15 d5 84 01                            	mov    rax,QWORD PTR [rip+0x184d515]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640a53:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640a56:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  640a59:	48 98                                           	cdqe
  640a5b:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640a62:	48 8d 3c 02                                     	lea    rdi,[rdx+rax*1]
  640a66:	4c 8d 45 b4                                     	lea    r8,[rbp-0x4c]
  640a6a:	48 8d 75 b8                                     	lea    rsi,[rbp-0x48]
  640a6e:	48 8d 4d bc                                     	lea    rcx,[rbp-0x44]
  640a72:	8b 55 84                                        	mov    edx,DWORD PTR [rbp-0x7c]
  640a75:	8b 45 88                                        	mov    eax,DWORD PTR [rbp-0x78]
  640a78:	48 8d 5d ac                                     	lea    rbx,[rbp-0x54]
  640a7c:	48 89 5c 24 08                                  	mov    QWORD PTR [rsp+0x8],rbx
  640a81:	48 8d 5d b0                                     	lea    rbx,[rbp-0x50]
  640a85:	48 89 1c 24                                     	mov    QWORD PTR [rsp],rbx
  640a89:	4d 89 c1                                        	mov    r9,r8
  640a8c:	49 89 f0                                        	mov    r8,rsi
  640a8f:	89 c6                                           	mov    esi,eax
  640a91:	e8 48 90 09 00                                  	call   6d9ade <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf7d4>
  640a96:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  640a99:	85 c0                                           	test   eax,eax
  640a9b:	79 23                                           	jns    640ac0 <_ZN11KResListSvrD1Ev@@Base+0x16910>
  640a9d:	8b 55 84                                        	mov    edx,DWORD PTR [rbp-0x7c]
  640aa0:	8b 45 88                                        	mov    eax,DWORD PTR [rbp-0x78]
  640aa3:	89 c6                                           	mov    esi,eax
  640aa5:	48 8d 3d dc 53 d6 00                            	lea    rdi,[rip+0xd653dc]        # 13a5e88 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42988>
  640aac:	b8 00 00 00 00                                  	mov    eax,0x0
  640ab1:	e8 ae e4 91 00                                  	call   f5ef64 <_ZN9KPackListD1Ev@@Base+0x80c>
  640ab6:	b8 00 00 00 00                                  	mov    eax,0x0
  640abb:	e9 3d 05 00 00                                  	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  640ac0:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  640ac5:	74 47                                           	je     640b0e <_ZN11KResListSvrD1Ev@@Base+0x1695e>
  640ac7:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640acb:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640ace:	85 c0                                           	test   eax,eax
  640ad0:	78 3c                                           	js     640b0e <_ZN11KResListSvrD1Ev@@Base+0x1695e>
  640ad2:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640ad6:	48 89 c7                                        	mov    rdi,rax
  640ad9:	e8 16 c4 e9 ff                                  	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  640ade:	48 8b 15 83 d4 84 01                            	mov    rdx,QWORD PTR [rip+0x184d483]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640ae5:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  640ae8:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  640aec:	8b 52 74                                        	mov    edx,DWORD PTR [rdx+0x74]
  640aef:	48 63 d2                                        	movsxd rdx,edx
  640af2:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  640af9:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  640afd:	48 81 c2 c0 00 00 00                            	add    rdx,0xc0
  640b04:	89 c6                                           	mov    esi,eax
  640b06:	48 89 d7                                        	mov    rdi,rdx
  640b09:	e8 70 3c eb ff                                  	call   4f477e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x13d8>
  640b0e:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640b12:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640b15:	85 c0                                           	test   eax,eax
  640b17:	0f 88 09 01 00 00                               	js     640c26 <_ZN11KResListSvrD1Ev@@Base+0x16a76>
  640b1d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640b21:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  640b24:	85 c0                                           	test   eax,eax
  640b26:	0f 88 fa 00 00 00                               	js     640c26 <_ZN11KResListSvrD1Ev@@Base+0x16a76>
  640b2c:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640b30:	48 89 c7                                        	mov    rdi,rax
  640b33:	e8 84 3d e9 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  640b38:	48 8b 15 29 d4 84 01                            	mov    rdx,QWORD PTR [rip+0x184d429]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640b3f:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  640b42:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  640b46:	8b 52 74                                        	mov    edx,DWORD PTR [rdx+0x74]
  640b49:	48 63 d2                                        	movsxd rdx,edx
  640b4c:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  640b53:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  640b57:	48 8b 4a 18                                     	mov    rcx,QWORD PTR [rdx+0x18]
  640b5b:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  640b5f:	8b 52 7c                                        	mov    edx,DWORD PTR [rdx+0x7c]
  640b62:	48 63 d2                                        	movsxd rdx,edx
  640b65:	48 69 d2 88 1f 00 00                            	imul   rdx,rdx,0x1f88
  640b6c:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  640b70:	89 c6                                           	mov    esi,eax
  640b72:	48 89 d7                                        	mov    rdi,rdx
  640b75:	e8 58 e5 08 00                                  	call   6cf0d2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4dc8>
  640b7a:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640b7e:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  640b84:	83 f8 04                                        	cmp    eax,0x4
  640b87:	75 07                                           	jne    640b90 <_ZN11KResListSvrD1Ev@@Base+0x169e0>
  640b89:	b8 02 00 00 00                                  	mov    eax,0x2
  640b8e:	eb 05                                           	jmp    640b95 <_ZN11KResListSvrD1Ev@@Base+0x169e5>
  640b90:	b8 00 00 00 00                                  	mov    eax,0x0
  640b95:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  640b99:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  640b9f:	48 8b 4d c8                                     	mov    rcx,QWORD PTR [rbp-0x38]
  640ba3:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  640ba9:	48 8b 0d b8 d3 84 01                            	mov    rcx,QWORD PTR [rip+0x184d3b8]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640bb0:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  640bb3:	48 8b 4d c8                                     	mov    rcx,QWORD PTR [rbp-0x38]
  640bb7:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  640bba:	48 63 c9                                        	movsxd rcx,ecx
  640bbd:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  640bc4:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  640bc8:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  640bcc:	48 8b 4d c8                                     	mov    rcx,QWORD PTR [rbp-0x38]
  640bd0:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  640bd3:	48 63 c9                                        	movsxd rcx,ecx
  640bd6:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  640bdd:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  640be1:	89 c1                                           	mov    ecx,eax
  640be3:	89 de                                           	mov    esi,ebx
  640be5:	e8 a2 f8 08 00                                  	call   6d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>
  640bea:	c6 45 a0 29                                     	mov    BYTE PTR [rbp-0x60],0x29
  640bee:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640bf2:	48 89 c7                                        	mov    rdi,rax
  640bf5:	e8 d0 92 e7 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  640bfa:	89 45 a1                                        	mov    DWORD PTR [rbp-0x5f],eax
  640bfd:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c01:	48 8d 55 a0                                     	lea    rdx,[rbp-0x60]
  640c05:	41 b8 64 00 00 00                               	mov    r8d,0x64
  640c0b:	b9 09 00 00 00                                  	mov    ecx,0x9
  640c10:	48 89 c6                                        	mov    rsi,rax
  640c13:	48 8b 05 ce bd 84 01                            	mov    rax,QWORD PTR [rip+0x184bdce]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  640c1a:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  640c21:	e8 24 78 00 00                                  	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  640c26:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c2a:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  640c2d:	89 45 e0                                        	mov    DWORD PTR [rbp-0x20],eax
  640c30:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c34:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  640c37:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  640c3a:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c3e:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  640c41:	89 50 74                                        	mov    DWORD PTR [rax+0x74],edx
  640c44:	8b 55 8c                                        	mov    edx,DWORD PTR [rbp-0x74]
  640c47:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c4b:	89 50 70                                        	mov    DWORD PTR [rax+0x70],edx
  640c4e:	8b 55 bc                                        	mov    edx,DWORD PTR [rbp-0x44]
  640c51:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c55:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  640c58:	48 8b 05 09 d3 84 01                            	mov    rax,QWORD PTR [rip+0x184d309]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640c5f:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640c62:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  640c65:	48 98                                           	cdqe
  640c67:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640c6e:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640c72:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  640c76:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  640c79:	48 98                                           	cdqe
  640c7b:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  640c82:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640c86:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  640c89:	89 c2                                           	mov    edx,eax
  640c8b:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c8f:	89 50 78                                        	mov    DWORD PTR [rax+0x78],edx
  640c92:	8b 55 b8                                        	mov    edx,DWORD PTR [rbp-0x48]
  640c95:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640c99:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  640c9f:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  640ca2:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640ca6:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  640cac:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640cb0:	c7 80 88 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x88],0x0
  640cba:	8b 55 b0                                        	mov    edx,DWORD PTR [rbp-0x50]
  640cbd:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640cc1:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  640cc7:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  640cca:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640cce:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  640cd4:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640cd8:	48 89 c7                                        	mov    rdi,rax
  640cdb:	e8 dc 3b e9 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  640ce0:	48 8b 15 81 d2 84 01                            	mov    rdx,QWORD PTR [rip+0x184d281]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640ce7:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  640cea:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  640ced:	48 63 d2                                        	movsxd rdx,edx
  640cf0:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  640cf7:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  640cfb:	48 8b 4a 18                                     	mov    rcx,QWORD PTR [rdx+0x18]
  640cff:	8b 55 bc                                        	mov    edx,DWORD PTR [rbp-0x44]
  640d02:	48 63 d2                                        	movsxd rdx,edx
  640d05:	48 69 d2 88 1f 00 00                            	imul   rdx,rdx,0x1f88
  640d0c:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  640d10:	89 c6                                           	mov    esi,eax
  640d12:	48 89 d7                                        	mov    rdi,rdx
  640d15:	e8 e2 e2 08 00                                  	call   6ceffc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4cf2>
  640d1a:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640d1e:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  640d24:	83 f8 04                                        	cmp    eax,0x4
  640d27:	75 07                                           	jne    640d30 <_ZN11KResListSvrD1Ev@@Base+0x16b80>
  640d29:	b8 02 00 00 00                                  	mov    eax,0x2
  640d2e:	eb 05                                           	jmp    640d35 <_ZN11KResListSvrD1Ev@@Base+0x16b85>
  640d30:	b8 00 00 00 00                                  	mov    eax,0x0
  640d35:	48 8b 55 c8                                     	mov    rdx,QWORD PTR [rbp-0x38]
  640d39:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  640d3f:	48 8b 4d c8                                     	mov    rcx,QWORD PTR [rbp-0x38]
  640d43:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  640d49:	48 8b 0d 18 d2 84 01                            	mov    rcx,QWORD PTR [rip+0x184d218]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640d50:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  640d53:	8b 4d dc                                        	mov    ecx,DWORD PTR [rbp-0x24]
  640d56:	48 63 c9                                        	movsxd rcx,ecx
  640d59:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  640d60:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  640d64:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  640d68:	8b 4d bc                                        	mov    ecx,DWORD PTR [rbp-0x44]
  640d6b:	48 63 c9                                        	movsxd rcx,ecx
  640d6e:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  640d75:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  640d79:	41 b8 00 00 00 00                               	mov    r8d,0x0
  640d7f:	89 c1                                           	mov    ecx,eax
  640d81:	89 de                                           	mov    esi,ebx
  640d83:	e8 2e ed 08 00                                  	call   6cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>
  640d88:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640d8c:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  640d8f:	89 c7                                           	mov    edi,eax
  640d91:	e8 7f e2 e6 ff                                  	call   4af015 <Decrypt@@Base+0x1846>
  640d96:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  640d9a:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  640d9f:	0f 95 c0                                        	setne  al
  640da2:	0f b6 d0                                        	movzx  edx,al
  640da5:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640da9:	be 00 00 80 00                                  	mov    esi,0x800000
  640dae:	48 89 c7                                        	mov    rdi,rax
  640db1:	e8 e2 85 f6 ff                                  	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  640db6:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640dba:	c7 80 88 00 00 00 00 00 00 00                   	mov    DWORD PTR [rax+0x88],0x0
  640dc4:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640dc8:	c7 04 24 00 00 00 00                            	mov    DWORD PTR [rsp],0x0
  640dcf:	41 b9 00 00 00 00                               	mov    r9d,0x0
  640dd5:	41 b8 00 00 00 00                               	mov    r8d,0x0
  640ddb:	b9 00 00 00 00                                  	mov    ecx,0x0
  640de0:	ba 00 00 00 00                                  	mov    edx,0x0
  640de5:	be 0d 00 00 00                                  	mov    esi,0xd
  640dea:	48 89 c7                                        	mov    rdi,rax
  640ded:	e8 be a3 f6 ff                                  	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  640df2:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640df6:	ba 01 00 00 00                                  	mov    edx,0x1
  640dfb:	be 00 00 00 01                                  	mov    esi,0x1000000
  640e00:	48 89 c7                                        	mov    rdi,rax
  640e03:	e8 90 85 f6 ff                                  	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  640e08:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  640e0d:	0f 84 de 01 00 00                               	je     640ff1 <_ZN11KResListSvrD1Ev@@Base+0x16e41>
  640e13:	83 7d e0 00                                     	cmp    DWORD PTR [rbp-0x20],0x0
  640e17:	78 34                                           	js     640e4d <_ZN11KResListSvrD1Ev@@Base+0x16c9d>
  640e19:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640e1d:	48 89 c7                                        	mov    rdi,rax
  640e20:	e8 e3 90 e7 ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  640e25:	89 c2                                           	mov    edx,eax
  640e27:	48 8b 05 3a d1 84 01                            	mov    rax,QWORD PTR [rip+0x184d13a]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640e2e:	48 8b 08                                        	mov    rcx,QWORD PTR [rax]
  640e31:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  640e34:	48 98                                           	cdqe
  640e36:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640e3d:	48 01 c1                                        	add    rcx,rax
  640e40:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  640e43:	89 c6                                           	mov    esi,eax
  640e45:	48 89 cf                                        	mov    rdi,rcx
  640e48:	e8 b3 cc 09 00                                  	call   6ddb00 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f6>
  640e4d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640e51:	48 89 c7                                        	mov    rdi,rax
  640e54:	e8 af 90 e7 ff                                  	call   4b9f08 <Decrypt@@Base+0xc739>
  640e59:	89 c2                                           	mov    edx,eax
  640e5b:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  640e5e:	48 8b 0d 03 d1 84 01                            	mov    rcx,QWORD PTR [rip+0x184d103]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640e65:	48 8b 19                                        	mov    rbx,QWORD PTR [rcx]
  640e68:	8b 4d dc                                        	mov    ecx,DWORD PTR [rbp-0x24]
  640e6b:	48 63 c9                                        	movsxd rcx,ecx
  640e6e:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  640e75:	48 8d 0c 0b                                     	lea    rcx,[rbx+rcx*1]
  640e79:	89 c6                                           	mov    esi,eax
  640e7b:	48 89 cf                                        	mov    rdi,rcx
  640e7e:	e8 41 cb 09 00                                  	call   6dd9c4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x136ba>
  640e83:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640e87:	8b 98 fc 02 00 00                               	mov    ebx,DWORD PTR [rax+0x2fc]
  640e8d:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  640e91:	48 89 c7                                        	mov    rdi,rax
  640e94:	e8 23 3a e9 ff                                  	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  640e99:	48 8b 15 c8 d0 84 01                            	mov    rdx,QWORD PTR [rip+0x184d0c8]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640ea0:	48 8b 0a                                        	mov    rcx,QWORD PTR [rdx]
  640ea3:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  640ea6:	48 63 d2                                        	movsxd rdx,edx
  640ea9:	48 69 d2 70 0c 00 00                            	imul   rdx,rdx,0xc70
  640eb0:	48 01 d1                                        	add    rcx,rdx
  640eb3:	89 da                                           	mov    edx,ebx
  640eb5:	89 c6                                           	mov    esi,eax
  640eb7:	48 89 cf                                        	mov    rdi,rcx
  640eba:	e8 87 c7 09 00                                  	call   6dd646 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1333c>
  640ebf:	83 7d e0 00                                     	cmp    DWORD PTR [rbp-0x20],0x0
  640ec3:	0f 88 94 00 00 00                               	js     640f5d <_ZN11KResListSvrD1Ev@@Base+0x16dad>
  640ec9:	48 8b 05 98 d0 84 01                            	mov    rax,QWORD PTR [rip+0x184d098]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640ed0:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640ed3:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  640ed6:	48 98                                           	cdqe
  640ed8:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640edf:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640ee3:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  640ee6:	89 c2                                           	mov    edx,eax
  640ee8:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640eec:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  640ef0:	48 8d 99 c8 51 00 00                            	lea    rbx,[rcx+0x51c8]
  640ef7:	41 b8 00 00 00 00                               	mov    r8d,0x0
  640efd:	89 d1                                           	mov    ecx,edx
  640eff:	48 89 c2                                        	mov    rdx,rax
  640f02:	be 02 00 00 00                                  	mov    esi,0x2
  640f07:	48 89 df                                        	mov    rdi,rbx
  640f0a:	e8 e7 05 1c 00                                  	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  640f0f:	48 8b 05 52 d0 84 01                            	mov    rax,QWORD PTR [rip+0x184d052]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640f16:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640f19:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  640f1c:	48 98                                           	cdqe
  640f1e:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640f25:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640f29:	44 8b 60 10                                     	mov    r12d,DWORD PTR [rax+0x10]
  640f2d:	48 8b 5d c0                                     	mov    rbx,QWORD PTR [rbp-0x40]
  640f31:	e8 24 c7 72 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  640f36:	41 b9 00 00 00 00                               	mov    r9d,0x0
  640f3c:	45 89 e0                                        	mov    r8d,r12d
  640f3f:	48 8d 0d 27 4f d6 00                            	lea    rcx,[rip+0xd64f27]        # 13a5e6d <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x4296d>
  640f46:	48 8d 15 37 4f d6 00                            	lea    rdx,[rip+0xd64f37]        # 13a5e84 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42984>
  640f4d:	48 89 de                                        	mov    rsi,rbx
  640f50:	48 89 c7                                        	mov    rdi,rax
  640f53:	b8 00 00 00 00                                  	mov    eax,0x0
  640f58:	e8 17 c8 72 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  640f5d:	48 8b 05 04 d0 84 01                            	mov    rax,QWORD PTR [rip+0x184d004]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640f64:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640f67:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  640f6a:	48 98                                           	cdqe
  640f6c:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640f73:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640f77:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  640f7a:	89 c2                                           	mov    edx,eax
  640f7c:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  640f80:	48 8b 4d c0                                     	mov    rcx,QWORD PTR [rbp-0x40]
  640f84:	48 8d 99 c8 51 00 00                            	lea    rbx,[rcx+0x51c8]
  640f8b:	41 b8 01 00 00 00                               	mov    r8d,0x1
  640f91:	89 d1                                           	mov    ecx,edx
  640f93:	48 89 c2                                        	mov    rdx,rax
  640f96:	be 02 00 00 00                                  	mov    esi,0x2
  640f9b:	48 89 df                                        	mov    rdi,rbx
  640f9e:	e8 53 05 1c 00                                  	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  640fa3:	48 8b 05 be cf 84 01                            	mov    rax,QWORD PTR [rip+0x184cfbe]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  640faa:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  640fad:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  640fb0:	48 98                                           	cdqe
  640fb2:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  640fb9:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  640fbd:	44 8b 60 10                                     	mov    r12d,DWORD PTR [rax+0x10]
  640fc1:	48 8b 5d c0                                     	mov    rbx,QWORD PTR [rbp-0x40]
  640fc5:	e8 90 c6 72 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  640fca:	41 b9 01 00 00 00                               	mov    r9d,0x1
  640fd0:	45 89 e0                                        	mov    r8d,r12d
  640fd3:	48 8d 0d ce 4e d6 00                            	lea    rcx,[rip+0xd64ece]        # 13a5ea8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x429a8>
  640fda:	48 8d 15 a3 4e d6 00                            	lea    rdx,[rip+0xd64ea3]        # 13a5e84 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x42984>
  640fe1:	48 89 de                                        	mov    rsi,rbx
  640fe4:	48 89 c7                                        	mov    rdi,rax
  640fe7:	b8 00 00 00 00                                  	mov    eax,0x0
  640fec:	e8 83 c7 72 00                                  	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  640ff1:	b8 01 00 00 00                                  	mov    eax,0x1
  640ff6:	eb 05                                           	jmp    640ffd <_ZN11KResListSvrD1Ev@@Base+0x16e4d>
  640ff8:	b8 00 00 00 00                                  	mov    eax,0x0
  640ffd:	48 83 ec 80                                     	sub    rsp,0xffffffffffffff80
  641001:	5b                                              	pop    rbx
  641002:	41 5c                                           	pop    r12
  641004:	c9                                              	leave
  641005:	c3                                              	ret
