  5ab1b0:	55                   	push   rbp
  5ab1b1:	48 89 e5             	mov    rbp,rsp
  5ab1b4:	41 55                	push   r13
  5ab1b6:	41 54                	push   r12
  5ab1b8:	53                   	push   rbx
  5ab1b9:	48 81 ec a8 01 00 00 	sub    rsp,0x1a8
  5ab1c0:	48 89 bd 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rdi
  5ab1c7:	89 b5 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],esi
  5ab1cd:	48 89 95 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdx
  5ab1d4:	48 89 8d 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rcx
  5ab1db:	4c 89 85 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],r8
  5ab1e2:	44 89 8d 54 fe ff ff 	mov    DWORD PTR [rbp-0x1ac],r9d
  5ab1e9:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab1f0:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5ab1f6:	25 00 00 00 04       	and    eax,0x4000000
  5ab1fb:	85 c0                	test   eax,eax
  5ab1fd:	74 0a                	je     5ab209 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7993b>
  5ab1ff:	b8 00 00 00 00       	mov    eax,0x0
  5ab204:	e9 3b 18 00 00       	jmp    5aca44 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b176>
  5ab209:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab210:	be 14 00 00 00       	mov    esi,0x14
  5ab215:	48 89 c7             	mov    rdi,rax
  5ab218:	e8 e9 96 f2 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5ab21d:	85 c0                	test   eax,eax
  5ab21f:	0f 95 c0             	setne  al
  5ab222:	84 c0                	test   al,al
  5ab224:	74 0a                	je     5ab230 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79962>
  5ab226:	b8 00 00 00 00       	mov    eax,0x0
  5ab22b:	e9 14 18 00 00       	jmp    5aca44 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b176>
  5ab230:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab237:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab23d:	83 f8 05             	cmp    eax,0x5
  5ab240:	74 12                	je     5ab254 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79986>
  5ab242:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab249:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab24f:	83 f8 06             	cmp    eax,0x6
  5ab252:	75 1c                	jne    5ab270 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x799a2>
  5ab254:	83 bd 74 fe ff ff 0d 	cmp    DWORD PTR [rbp-0x18c],0xd
  5ab25b:	75 09                	jne    5ab266 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79998>
  5ab25d:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ab264:	75 0a                	jne    5ab270 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x799a2>
  5ab266:	b8 00 00 00 00       	mov    eax,0x0
  5ab26b:	e9 d4 17 00 00       	jmp    5aca44 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b176>
  5ab270:	48 8b 05 f1 2c 8e 01 	mov    rax,QWORD PTR [rip+0x18e2cf1]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ab277:	48 89 c7             	mov    rdi,rax
  5ab27a:	e8 0b 98 f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5ab27f:	89 c2                	mov    edx,eax
  5ab281:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab288:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5ab28e:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab295:	48 89 c7             	mov    rdi,rax
  5ab298:	e8 c5 2c 02 00       	call   5cdf62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c694>
  5ab29d:	48 c7 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],0x0
  5ab2a4:	00 00 00 00 
  5ab2a8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2af:	48 89 c7             	mov    rdi,rax
  5ab2b2:	e8 51 ec f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5ab2b7:	85 c0                	test   eax,eax
  5ab2b9:	0f 9f c0             	setg   al
  5ab2bc:	84 c0                	test   al,al
  5ab2be:	74 30                	je     5ab2f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79a22>
  5ab2c0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5ab2c7:	48 89 c7             	mov    rdi,rax
  5ab2ca:	e8 39 ec f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5ab2cf:	89 c2                	mov    edx,eax
  5ab2d1:	48 8b 05 f0 31 8e 01 	mov    rax,QWORD PTR [rip+0x18e31f0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ab2d8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ab2df:	89 d6                	mov    esi,edx
  5ab2e1:	48 89 c7             	mov    rdi,rax
  5ab2e4:	e8 53 9c f2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5ab2e9:	48 89 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rax
  5ab2f0:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abd45:	89 de                	mov    esi,ebx
  5abd47:	89 c7                	mov    edi,eax
  5abd49:	e8 33 b0 f6 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5abd4e:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  5abd54:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5abd5a:	be 40 00 00 00       	mov    esi,0x40
  5abd5f:	89 c7                	mov    edi,eax
  5abd61:	e8 75 b1 f6 ff       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5abd66:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5abd6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd73:	48 89 c7             	mov    rdi,rax
  5abd76:	e8 1b 48 05 00       	call   600596 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1002>
  5abd7b:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  5abd81:	0f 95 c0             	setne  al
  5abd84:	84 c0                	test   al,al
  5abd86:	0f 84 2b 0c 00 00    	je     5ac9b7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b0e9>
  5abd8c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd93:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5abd99:	89 d6                	mov    esi,edx
  5abd9b:	48 89 c7             	mov    rdi,rax
  5abd9e:	e8 0b 48 05 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5abda3:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdaa:	00 00 00 
  5abdad:	e9 3c 0c 00 00       	jmp    5ac9ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b120>
  5ac9ee:	83 bd 18 ff ff ff 00 	cmp    DWORD PTR [rbp-0xe8],0x0
  5ac9f5:	74 47                	je     5aca3e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b170>
  5ac9f7:	8b 85 74 fe ff ff    	mov    eax,DWORD PTR [rbp-0x18c]
  5ac9fd:	0f b6 d0             	movzx  edx,al
  5aca00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5aca07:	8b bd 24 ff ff ff    	mov    edi,DWORD PTR [rbp-0xdc]
  5aca0d:	8b b5 20 ff ff ff    	mov    esi,DWORD PTR [rbp-0xe0]
  5aca13:	8b 8d 1c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe4]
  5aca19:	8b 9d 54 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x1ac]
  5aca1f:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5aca22:	41 89 f9             	mov    r9d,edi
  5aca25:	41 89 f0             	mov    r8d,esi
  5aca28:	48 89 c6             	mov    rsi,rax
  5aca2b:	48 8b 05 b6 ff 8d 01 	mov    rax,QWORD PTR [rip+0x18dffb6]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5aca32:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5aca39:	e8 72 ca 09 00       	call   6494b0 <_ZN11KResListSvrD1Ev@@Base+0x1f300>
  5aca3e:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
