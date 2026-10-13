
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bf1e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d918>:
  5bf1e6:	55                   	push   rbp
  5bf1e7:	48 89 e5             	mov    rbp,rsp
  5bf1ea:	53                   	push   rbx
  5bf1eb:	48 81 ec f8 00 00 00 	sub    rsp,0xf8
  5bf1f2:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  5bf1f9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf200:	48 89 c7             	mov    rdi,rax
  5bf203:	e8 dc 63 ff ff       	call   5b55e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d16>
  5bf208:	85 c0                	test   eax,eax
  5bf20a:	0f 95 c0             	setne  al
  5bf20d:	84 c0                	test   al,al
  5bf20f:	0f 84 97 0a 00 00    	je     5bfcac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e3de>
  5bf215:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf21c:	48 05 4c 14 00 00    	add    rax,0x144c
  5bf222:	48 89 c7             	mov    rdi,rax
  5bf225:	e8 00 b9 01 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5bf22a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf231:	ba 00 00 00 00       	mov    edx,0x0
  5bf236:	be 80 00 00 00       	mov    esi,0x80
  5bf23b:	48 89 c7             	mov    rdi,rax
  5bf23e:	e8 55 a1 fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5bf243:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf24a:	48 89 c7             	mov    rdi,rax
  5bf24d:	e8 9c ac ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5bf252:	85 c0                	test   eax,eax
  5bf254:	0f 95 c0             	setne  al
  5bf257:	84 c0                	test   al,al
  5bf259:	0f 84 54 06 00 00    	je     5bf8b3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8dfe5>
  5bf25f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf266:	48 89 c7             	mov    rdi,rax
  5bf269:	e8 26 09 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5bf26e:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5bf272:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf279:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf27f:	25 ff ff 00 00       	and    eax,0xffff
  5bf284:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5bf287:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5bf28b:	0f 8e a9 02 00 00    	jle    5bf53a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8dc6c>
  5bf291:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5bf298:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf29f:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  5bf2a6:	84 c0                	test   al,al
  5bf2a8:	0f 85 87 00 00 00    	jne    5bf335 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8da67>
  5bf2ae:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf2b5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf2bb:	be 01 00 00 00       	mov    esi,0x1
  5bf2c0:	48 89 c7             	mov    rdi,rax
  5bf2c3:	e8 72 55 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf2c8:	89 c2                	mov    edx,eax
  5bf2ca:	c1 ea 1f             	shr    edx,0x1f
  5bf2cd:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf2d0:	d1 f8                	sar    eax,1
  5bf2d2:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf2d9:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf2e0:	b9 00 00 00 00       	mov    ecx,0x0
  5bf2e5:	89 c2                	mov    edx,eax
  5bf2e7:	be 02 00 00 00       	mov    esi,0x2
  5bf2ec:	48 89 df             	mov    rdi,rbx
  5bf2ef:	e8 ec b8 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf2f4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf2fb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf301:	be 0e 00 00 00       	mov    esi,0xe
  5bf306:	48 89 c7             	mov    rdi,rax
  5bf309:	e8 2c 55 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf30e:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf315:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf31c:	b9 00 00 00 00       	mov    ecx,0x0
  5bf321:	89 c2                	mov    edx,eax
  5bf323:	be 0f 00 00 00       	mov    esi,0xf
  5bf328:	48 89 df             	mov    rdi,rbx
  5bf32b:	e8 b0 b8 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf330:	e9 8f 00 00 00       	jmp    5bf3c4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8daf6>
  5bf335:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf33c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf342:	be 0f 00 00 00       	mov    esi,0xf
  5bf347:	48 89 c7             	mov    rdi,rax
  5bf34a:	e8 eb 54 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf34f:	89 c3                	mov    ebx,eax
  5bf351:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf358:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf35e:	be 0e 00 00 00       	mov    esi,0xe
  5bf363:	48 89 c7             	mov    rdi,rax
  5bf366:	e8 cf 54 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf36b:	89 c2                	mov    edx,eax
  5bf36d:	c1 ea 1f             	shr    edx,0x1f
  5bf370:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf373:	d1 f8                	sar    eax,1
  5bf375:	39 c3                	cmp    ebx,eax
  5bf377:	0f 9c c0             	setl   al
  5bf37a:	84 c0                	test   al,al
  5bf37c:	74 46                	je     5bf3c4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8daf6>
  5bf37e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf385:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf38b:	be 0e 00 00 00       	mov    esi,0xe
  5bf390:	48 89 c7             	mov    rdi,rax
  5bf393:	e8 a2 54 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf398:	89 c2                	mov    edx,eax
  5bf39a:	c1 ea 1f             	shr    edx,0x1f
  5bf39d:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf3a0:	d1 f8                	sar    eax,1
  5bf3a2:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf3a9:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf3b0:	b9 00 00 00 00       	mov    ecx,0x0
  5bf3b5:	89 c2                	mov    edx,eax
  5bf3b7:	be 0f 00 00 00       	mov    esi,0xf
  5bf3bc:	48 89 df             	mov    rdi,rbx
  5bf3bf:	e8 1c b8 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf3c4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf3c8:	8b 80 50 71 08 00    	mov    eax,DWORD PTR [rax+0x87150]
  5bf3ce:	85 c0                	test   eax,eax
  5bf3d0:	7f 1c                	jg     5bf3ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8db20>
  5bf3d2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf3d6:	8b 80 58 71 08 00    	mov    eax,DWORD PTR [rax+0x87158]
  5bf3dc:	85 c0                	test   eax,eax
  5bf3de:	7f 0e                	jg     5bf3ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8db20>
  5bf3e0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf3e4:	8b 80 5c 71 08 00    	mov    eax,DWORD PTR [rax+0x8715c]
  5bf3ea:	85 c0                	test   eax,eax
  5bf3ec:	7e 7f                	jle    5bf46d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8db9f>
  5bf3ee:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf3f2:	8b 98 5c 71 08 00    	mov    ebx,DWORD PTR [rax+0x8715c]
  5bf3f8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf3fc:	8b 88 58 71 08 00    	mov    ecx,DWORD PTR [rax+0x87158]
  5bf402:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf406:	8b 80 50 71 08 00    	mov    eax,DWORD PTR [rax+0x87150]
  5bf40c:	89 c2                	mov    edx,eax
  5bf40e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf415:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bf41b:	41 89 d8             	mov    r8d,ebx
  5bf41e:	48 89 c6             	mov    rsi,rax
  5bf421:	48 8b 05 c0 d5 8c 01 	mov    rax,QWORD PTR [rip+0x18cd5c0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf428:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5bf42f:	e8 a6 12 08 00       	call   6406da <_ZN11KResListSvrD1Ev@@Base+0x1652a>
  5bf434:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf438:	48 05 50 71 08 00    	add    rax,0x87150
  5bf43e:	ba 10 00 00 00       	mov    edx,0x10
  5bf443:	be 00 00 00 00       	mov    esi,0x0
  5bf448:	48 89 c7             	mov    rdi,rax
  5bf44b:	e8 18 be e8 ff       	call   44b268 <memset@plt>
  5bf450:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf454:	8b 80 60 71 08 00    	mov    eax,DWORD PTR [rax+0x87160]
  5bf45a:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5bf45d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf461:	c7 80 60 71 08 00 00 	mov    DWORD PTR [rax+0x87160],0x0
  5bf468:	00 00 00 
  5bf46b:	eb 46                	jmp    5bf4b3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8dbe5>
  5bf46d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf471:	8b 98 4c 71 08 00    	mov    ebx,DWORD PTR [rax+0x8714c]
  5bf477:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf47b:	8b 88 48 71 08 00    	mov    ecx,DWORD PTR [rax+0x87148]
  5bf481:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf485:	8b 80 40 71 08 00    	mov    eax,DWORD PTR [rax+0x87140]
  5bf48b:	89 c2                	mov    edx,eax
  5bf48d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf494:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bf49a:	41 89 d8             	mov    r8d,ebx
  5bf49d:	48 89 c6             	mov    rsi,rax
  5bf4a0:	48 8b 05 41 d5 8c 01 	mov    rax,QWORD PTR [rip+0x18cd541]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf4a7:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5bf4ae:	e8 27 12 08 00       	call   6406da <_ZN11KResListSvrD1Ev@@Base+0x1652a>
  5bf4b3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf4ba:	ba 01 00 00 00       	mov    edx,0x1
  5bf4bf:	be 08 00 00 00       	mov    esi,0x8
  5bf4c4:	48 89 c7             	mov    rdi,rax
  5bf4c7:	e8 cc 9e fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5bf4cc:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf4d3:	ba 00 00 00 00       	mov    edx,0x0
  5bf4d8:	be 04 00 00 00       	mov    esi,0x4
  5bf4dd:	48 89 c7             	mov    rdi,rax
  5bf4e0:	e8 b3 9e fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5bf4e5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf4ec:	ba 00 00 00 00       	mov    edx,0x0
  5bf4f1:	be 00 04 00 00       	mov    esi,0x400
  5bf4f6:	48 89 c7             	mov    rdi,rax
  5bf4f9:	e8 9a 9e fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5bf4fe:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5bf502:	0f 84 c3 02 00 00    	je     5bf7cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8defd>
  5bf508:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5bf50b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf50f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bf515:	4c 8d 05 c8 81 dc 00 	lea    r8,[rip+0xdc81c8]        # 13876e4 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x241e4>
  5bf51c:	48 8d 0d fc 83 dc 00 	lea    rcx,[rip+0xdc83fc]        # 138791f <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x2441f>
  5bf523:	48 89 c6             	mov    rsi,rax
  5bf526:	48 8b 05 bb d4 8c 01 	mov    rax,QWORD PTR [rip+0x18cd4bb]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf52d:	48 89 c7             	mov    rdi,rax
  5bf530:	e8 d7 21 ef ff       	call   4b170c <Decrypt@@Base+0x3f3d>
  5bf535:	e9 91 02 00 00       	jmp    5bf7cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8defd>
  5bf53a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf541:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf547:	25 00 00 10 00       	and    eax,0x100000
  5bf54c:	85 c0                	test   eax,eax
  5bf54e:	0f 84 91 00 00 00    	je     5bf5e5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8dd17>
  5bf554:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf55b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf561:	be 01 00 00 00       	mov    esi,0x1
  5bf566:	48 89 c7             	mov    rdi,rax
  5bf569:	e8 cc 52 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf56e:	89 c2                	mov    edx,eax
  5bf570:	c1 ea 1f             	shr    edx,0x1f
  5bf573:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf576:	d1 f8                	sar    eax,1
  5bf578:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf57f:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf586:	b9 00 00 00 00       	mov    ecx,0x0
  5bf58b:	89 c2                	mov    edx,eax
  5bf58d:	be 02 00 00 00       	mov    esi,0x2
  5bf592:	48 89 df             	mov    rdi,rbx
  5bf595:	e8 46 b6 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf59a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf5a1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf5a7:	be 0e 00 00 00       	mov    esi,0xe
  5bf5ac:	48 89 c7             	mov    rdi,rax
  5bf5af:	e8 86 52 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf5b4:	89 c2                	mov    edx,eax
  5bf5b6:	c1 ea 1f             	shr    edx,0x1f
  5bf5b9:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf5bc:	d1 f8                	sar    eax,1
  5bf5be:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf5c5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf5cc:	b9 00 00 00 00       	mov    ecx,0x0
  5bf5d1:	89 c2                	mov    edx,eax
  5bf5d3:	be 0f 00 00 00       	mov    esi,0xf
  5bf5d8:	48 89 df             	mov    rdi,rbx
  5bf5db:	e8 00 b6 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf5e0:	e9 7e 01 00 00       	jmp    5bf763 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8de95>
  5bf5e5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf5ec:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf5f2:	25 00 00 01 00       	and    eax,0x10000
  5bf5f7:	85 c0                	test   eax,eax
  5bf5f9:	0f 84 91 00 00 00    	je     5bf690 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ddc2>
  5bf5ff:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf606:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf60c:	be 01 00 00 00       	mov    esi,0x1
  5bf611:	48 89 c7             	mov    rdi,rax
  5bf614:	e8 21 52 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf619:	89 c2                	mov    edx,eax
  5bf61b:	c1 ea 1f             	shr    edx,0x1f
  5bf61e:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf621:	d1 f8                	sar    eax,1
  5bf623:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf62a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf631:	b9 00 00 00 00       	mov    ecx,0x0
  5bf636:	89 c2                	mov    edx,eax
  5bf638:	be 02 00 00 00       	mov    esi,0x2
  5bf63d:	48 89 df             	mov    rdi,rbx
  5bf640:	e8 9b b5 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf645:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf64c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf652:	be 0e 00 00 00       	mov    esi,0xe
  5bf657:	48 89 c7             	mov    rdi,rax
  5bf65a:	e8 db 51 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf65f:	89 c2                	mov    edx,eax
  5bf661:	c1 ea 1f             	shr    edx,0x1f
  5bf664:	8d 04 02             	lea    eax,[rdx+rax*1]
  5bf667:	d1 f8                	sar    eax,1
  5bf669:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf670:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf677:	b9 00 00 00 00       	mov    ecx,0x0
  5bf67c:	89 c2                	mov    edx,eax
  5bf67e:	be 0f 00 00 00       	mov    esi,0xf
  5bf683:	48 89 df             	mov    rdi,rbx
  5bf686:	e8 55 b5 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf68b:	e9 d3 00 00 00       	jmp    5bf763 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8de95>
  5bf690:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf697:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf69d:	85 c0                	test   eax,eax
  5bf69f:	7e 7a                	jle    5bf71b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8de4d>
  5bf6a1:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf6a8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf6ae:	be 01 00 00 00       	mov    esi,0x1
  5bf6b3:	48 89 c7             	mov    rdi,rax
  5bf6b6:	e8 7f 51 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf6bb:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf6c2:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf6c9:	b9 00 00 00 00       	mov    ecx,0x0
  5bf6ce:	89 c2                	mov    edx,eax
  5bf6d0:	be 02 00 00 00       	mov    esi,0x2
  5bf6d5:	48 89 df             	mov    rdi,rbx
  5bf6d8:	e8 03 b5 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf6dd:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf6e4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf6ea:	be 0e 00 00 00       	mov    esi,0xe
  5bf6ef:	48 89 c7             	mov    rdi,rax
  5bf6f2:	e8 43 51 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5bf6f7:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf6fe:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf705:	b9 00 00 00 00       	mov    ecx,0x0
  5bf70a:	89 c2                	mov    edx,eax
  5bf70c:	be 0f 00 00 00       	mov    esi,0xf
  5bf711:	48 89 df             	mov    rdi,rbx
  5bf714:	e8 c7 b4 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf719:	eb 48                	jmp    5bf763 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8de95>
  5bf71b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf722:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf728:	b9 00 00 00 00       	mov    ecx,0x0
  5bf72d:	ba 01 00 00 00       	mov    edx,0x1
  5bf732:	be 02 00 00 00       	mov    esi,0x2
  5bf737:	48 89 c7             	mov    rdi,rax
  5bf73a:	e8 a1 b4 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf73f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf746:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bf74c:	b9 00 00 00 00       	mov    ecx,0x0
  5bf751:	ba 01 00 00 00       	mov    edx,0x1
  5bf756:	be 0f 00 00 00       	mov    esi,0xf
  5bf75b:	48 89 c7             	mov    rdi,rax
  5bf75e:	e8 7d b4 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf763:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf767:	c7 80 64 71 08 00 fe 	mov    DWORD PTR [rax+0x87164],0xfffffffe
  5bf76e:	ff ff ff 
  5bf771:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf775:	8b 88 74 71 08 00    	mov    ecx,DWORD PTR [rax+0x87174]
  5bf77b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf77f:	8b 90 70 71 08 00    	mov    edx,DWORD PTR [rax+0x87170]
  5bf785:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf789:	8b 98 6c 71 08 00    	mov    ebx,DWORD PTR [rax+0x8716c]
  5bf78f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf796:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5bf79d:	00 
  5bf79e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5bf7a5:	00 
  5bf7a6:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bf7ad:	00 
  5bf7ae:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bf7b5:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bf7bb:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bf7c1:	89 de                	mov    esi,ebx
  5bf7c3:	48 89 c7             	mov    rdi,rax
  5bf7c6:	e8 b9 4c ff ff       	call   5b4484 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82bb6>
  5bf7cb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf7cf:	c7 80 64 71 08 00 ff 	mov    DWORD PTR [rax+0x87164],0xffffffff
  5bf7d6:	ff ff ff 
  5bf7d9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf7dd:	c7 80 6c 71 08 00 00 	mov    DWORD PTR [rax+0x8716c],0x0
  5bf7e4:	00 00 00 
  5bf7e7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf7eb:	c7 80 70 71 08 00 00 	mov    DWORD PTR [rax+0x87170],0x0
  5bf7f2:	00 00 00 
  5bf7f5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf7f9:	c7 80 74 71 08 00 00 	mov    DWORD PTR [rax+0x87174],0x0
  5bf800:	00 00 00 
  5bf803:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf80a:	48 89 c7             	mov    rdi,rax
  5bf80d:	e8 64 6a ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bf812:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf819:	8b 80 08 11 00 00    	mov    eax,DWORD PTR [rax+0x1108]
  5bf81f:	85 c0                	test   eax,eax
  5bf821:	74 3f                	je     5bf862 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8df94>
  5bf823:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf82a:	8b 90 08 11 00 00    	mov    edx,DWORD PTR [rax+0x1108]
  5bf830:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf837:	4c 8d 0d b2 7d dc 00 	lea    r9,[rip+0xdc7db2]        # 13875f0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x240f0>
  5bf83e:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bf844:	48 8d 0d d4 80 dc 00 	lea    rcx,[rip+0xdc80d4]        # 138791f <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x2441f>
  5bf84b:	48 89 c6             	mov    rsi,rax
  5bf84e:	48 8b 05 93 d1 8c 01 	mov    rax,QWORD PTR [rip+0x18cd193]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf855:	48 89 c7             	mov    rdi,rax
  5bf858:	b8 00 00 00 00       	mov    eax,0x0
  5bf85d:	e8 d8 29 ef ff       	call   4b223a <Decrypt@@Base+0x4a6b>
  5bf862:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf866:	48 89 c6             	mov    rsi,rax
  5bf869:	48 8b 05 78 d1 8c 01 	mov    rax,QWORD PTR [rip+0x18cd178]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf870:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bf877:	e8 32 93 08 00       	call   648bae <_ZN11KResListSvrD1Ev@@Base+0x1e9fe>
  5bf87c:	bf ff ff ff ff       	mov    edi,0xffffffff
  5bf881:	e8 40 30 9a 00       	call   f628c6 <_ZN8KMemListD1Ev@@Base+0x1c84>
  5bf886:	89 c2                	mov    edx,eax
  5bf888:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bf88c:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5bf892:	89 d1                	mov    ecx,edx
  5bf894:	ba 1a 00 00 00       	mov    edx,0x1a
  5bf899:	89 c6                	mov    esi,eax
  5bf89b:	48 8b 05 46 d1 8c 01 	mov    rax,QWORD PTR [rip+0x18cd146]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf8a2:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bf8a9:	e8 cc fe 08 00       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  5bf8ae:	e9 d8 03 00 00       	jmp    5bfc8b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e3bd>
  5bf8b3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf8ba:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  5bf8c0:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf8c7:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bf8ce:	b9 00 00 00 00       	mov    ecx,0x0
  5bf8d3:	89 c2                	mov    edx,eax
  5bf8d5:	be 02 00 00 00       	mov    esi,0x2
  5bf8da:	48 89 df             	mov    rdi,rbx
  5bf8dd:	e8 fe b2 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5bf8e2:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf8e9:	ba 00 00 00 00       	mov    edx,0x0
  5bf8ee:	be 02 00 00 00       	mov    esi,0x2
  5bf8f3:	48 89 c7             	mov    rdi,rax
  5bf8f6:	e8 43 03 04 00       	call   5ffc3e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6aa>
  5bf8fb:	c6 45 c0 29          	mov    BYTE PTR [rbp-0x40],0x29
  5bf8ff:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf906:	48 89 c7             	mov    rdi,rax
  5bf909:	e8 bc a5 ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5bf90e:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  5bf911:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf918:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  5bf91c:	41 b8 64 00 00 00    	mov    r8d,0x64
  5bf922:	b9 09 00 00 00       	mov    ecx,0x9
  5bf927:	48 89 c6             	mov    rsi,rax
  5bf92a:	48 8b 05 b7 d0 8c 01 	mov    rax,QWORD PTR [rip+0x18cd0b7]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bf931:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bf938:	e8 0d 8b 08 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5bf93d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf944:	8b 80 a0 00 00 00    	mov    eax,DWORD PTR [rax+0xa0]
  5bf94a:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf951:	48 8d 9a ac 00 00 00 	lea    rbx,[rdx+0xac]
  5bf958:	48 8b 15 09 e6 8c 01 	mov    rdx,QWORD PTR [rip+0x18ce609]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5bf95f:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5bf962:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf969:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5bf96c:	48 63 d2             	movsxd rdx,edx
  5bf96f:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5bf976:	48 01 d1             	add    rcx,rdx
  5bf979:	89 c2                	mov    edx,eax
  5bf97b:	48 89 de             	mov    rsi,rbx
  5bf97e:	48 89 cf             	mov    rdi,rcx
  5bf981:	e8 98 ca 11 00       	call   6dc41e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12114>
  5bf986:	85 c0                	test   eax,eax
  5bf988:	0f 95 c0             	setne  al
  5bf98b:	84 c0                	test   al,al
  5bf98d:	0f 84 b5 01 00 00    	je     5bfb48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e27a>
  5bf993:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf99a:	48 8d b0 ac 00 00 00 	lea    rsi,[rax+0xac]
  5bf9a1:	48 8b 05 c0 e5 8c 01 	mov    rax,QWORD PTR [rip+0x18ce5c0]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5bf9a8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5bf9ab:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9b2:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5bf9b5:	48 98                	cdqe
  5bf9b7:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5bf9be:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  5bf9c2:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  5bf9c6:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  5bf9ca:	48 89 d1             	mov    rcx,rdx
  5bf9cd:	48 89 c2             	mov    rdx,rax
  5bf9d0:	48 89 df             	mov    rdi,rbx
  5bf9d3:	e8 6a cc 11 00       	call   6dc642 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12338>
  5bf9d8:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bf9db:	83 7d e0 ff          	cmp    DWORD PTR [rbp-0x20],0xffffffff
  5bf9df:	74 20                	je     5bfa01 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e133>
  5bf9e1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5bf9e4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9eb:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  5bf9f1:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5bf9f4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9fb:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  5bfa01:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfa08:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5bfa0b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  5bfa11:	48 8b 05 50 e5 8c 01 	mov    rax,QWORD PTR [rip+0x18ce550]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5bfa18:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5bfa1b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfa22:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5bfa25:	48 98                	cdqe
  5bfa27:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5bfa2e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5bfa32:	8b 80 00 0b 00 00    	mov    eax,DWORD PTR [rax+0xb00]
  5bfa38:	85 c0                	test   eax,eax
  5bfa3a:	0f 84 08 01 00 00    	je     5bfb48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e27a>
  5bfa40:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfa47:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  5bfa4a:	89 c6                	mov    esi,eax
  5bfa4c:	48 8b 05 75 ea 8c 01 	mov    rax,QWORD PTR [rip+0x18cea75]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bfa53:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  5bfa5a:	e8 f7 26 2a 00       	call   862156 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x28f1c>
  5bfa5f:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bfa62:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bfa66:	0f 84 dc 00 00 00    	je     5bfb48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e27a>
  5bfa6c:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  5bfa73:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5bfa76:	89 c6                	mov    esi,eax
  5bfa78:	48 8b 05 49 ea 8c 01 	mov    rax,QWORD PTR [rip+0x18cea49]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bfa7f:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  5bfa86:	e8 2d 25 2a 00       	call   861fb8 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x28d7e>
  5bfa8b:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5bfa8e:	8d 58 01             	lea    ebx,[rax+0x1]
  5bfa91:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5bfa94:	8d 48 01             	lea    ecx,[rax+0x1]
  5bfa97:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfa9e:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5bfaa1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5bfaa4:	41 b9 10 00 00 00    	mov    r9d,0x10
  5bfaaa:	41 89 d8             	mov    r8d,ebx
  5bfaad:	89 c6                	mov    esi,eax
  5bfaaf:	48 8b 05 12 ea 8c 01 	mov    rax,QWORD PTR [rip+0x18cea12]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bfab6:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5bfaba:	e8 83 b7 f0 ff       	call   4cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>
  5bfabf:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5bfac3:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  5bfac7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5bfaca:	89 c6                	mov    esi,eax
  5bfacc:	48 8b 05 f5 e9 8c 01 	mov    rax,QWORD PTR [rip+0x18ce9f5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5bfad3:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  5bfada:	e8 71 25 2a 00       	call   862050 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x28e16>
  5bfadf:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5bfae4:	74 62                	je     5bfb48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e27a>
  5bfae6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bfaea:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5bfaf1:	48 8d 45 80          	lea    rax,[rbp-0x80]
  5bfaf5:	ba 20 00 00 00       	mov    edx,0x20
  5bfafa:	48 89 c6             	mov    rsi,rax
  5bfafd:	48 89 cf             	mov    rdi,rcx
  5bfb00:	e8 03 b5 e8 ff       	call   44b008 <strncpy@plt>
  5bfb05:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bfb09:	c6 80 cb 00 00 00 00 	mov    BYTE PTR [rax+0xcb],0x0
  5bfb10:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bfb14:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5bfb1b:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5bfb22:	48 89 c6             	mov    rsi,rax
  5bfb25:	48 89 d7             	mov    rdi,rdx
  5bfb28:	e8 bb b8 e8 ff       	call   44b3e8 <strcpy@plt>
  5bfb2d:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5bfb34:	48 89 c7             	mov    rdi,rax
  5bfb37:	e8 cf 6c 99 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  5bfb3c:	89 c2                	mov    edx,eax
  5bfb3e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bfb42:	89 90 f8 10 00 00    	mov    DWORD PTR [rax+0x10f8],edx
  5bfb48:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfb4f:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5bfb55:	25 00 00 01 00       	and    eax,0x10000
  5bfb5a:	85 c0                	test   eax,eax
  5bfb5c:	75 3d                	jne    5bfb9b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e2cd>
  5bfb5e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfb65:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bfb6b:	89 c1                	mov    ecx,eax
  5bfb6d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfb74:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5bfb77:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfb7e:	8b 98 80 13 00 00    	mov    ebx,DWORD PTR [rax+0x1380]
  5bfb84:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfb8b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bfb91:	89 de                	mov    esi,ebx
  5bfb93:	48 89 c7             	mov    rdi,rax
  5bfb96:	e8 5b d8 fe ff       	call   5ad3f6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb28>
  5bfb9b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfba2:	8b 88 9c 00 00 00    	mov    ecx,DWORD PTR [rax+0x9c]
  5bfba8:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfbaf:	8b 90 98 00 00 00    	mov    edx,DWORD PTR [rax+0x98]
  5bfbb5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfbbc:	41 b9 01 00 00 00    	mov    r9d,0x1
  5bfbc2:	41 b8 01 00 00 00    	mov    r8d,0x1
  5bfbc8:	48 89 c6             	mov    rsi,rax
  5bfbcb:	48 8b 05 16 ce 8c 01 	mov    rax,QWORD PTR [rip+0x18cce16]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bfbd2:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5bfbd9:	e8 12 06 08 00       	call   6401f0 <_ZN11KResListSvrD1Ev@@Base+0x16040>
  5bfbde:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfbe5:	48 89 c7             	mov    rdi,rax
  5bfbe8:	e8 89 66 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bfbed:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfbf4:	8b 80 08 11 00 00    	mov    eax,DWORD PTR [rax+0x1108]
  5bfbfa:	85 c0                	test   eax,eax
  5bfbfc:	74 47                	je     5bfc45 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e377>
  5bfbfe:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc05:	8b 58 74             	mov    ebx,DWORD PTR [rax+0x74]
  5bfc08:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc0f:	48 89 c7             	mov    rdi,rax
  5bfc12:	e8 c5 a2 ef ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  5bfc17:	89 c2                	mov    edx,eax
  5bfc19:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc20:	8b 80 08 11 00 00    	mov    eax,DWORD PTR [rax+0x1108]
  5bfc26:	41 89 d8             	mov    r8d,ebx
  5bfc29:	89 d1                	mov    ecx,edx
  5bfc2b:	48 8d 15 f6 7c dc 00 	lea    rdx,[rip+0xdc7cf6]        # 1387928 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24428>
  5bfc32:	48 8d 35 f2 7c dc 00 	lea    rsi,[rip+0xdc7cf2]        # 138792b <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x2442b>
  5bfc39:	89 c7                	mov    edi,eax
  5bfc3b:	b8 00 00 00 00       	mov    eax,0x0
  5bfc40:	e8 d0 df 22 00       	call   7edc15 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x6e7b>
  5bfc45:	c6 45 b0 4c          	mov    BYTE PTR [rbp-0x50],0x4c
  5bfc49:	c6 45 b5 01          	mov    BYTE PTR [rbp-0x4b],0x1
  5bfc4d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc54:	48 89 c7             	mov    rdi,rax
  5bfc57:	e8 6e a2 ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5bfc5c:	89 45 b1             	mov    DWORD PTR [rbp-0x4f],eax
  5bfc5f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc66:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  5bfc6a:	41 b8 64 00 00 00    	mov    r8d,0x64
  5bfc70:	b9 06 00 00 00       	mov    ecx,0x6
  5bfc75:	48 89 c6             	mov    rsi,rax
  5bfc78:	48 8b 05 69 cd 8c 01 	mov    rax,QWORD PTR [rip+0x18ccd69]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5bfc7f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bfc86:	e8 bf 87 08 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5bfc8b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfc92:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bfc98:	83 f8 04             	cmp    eax,0x4
  5bfc9b:	74 0f                	je     5bfcac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e3de>
  5bfc9d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfca4:	48 89 c7             	mov    rdi,rax
  5bfca7:	e8 c0 e5 00 00       	call   5ce26c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c99e>
  5bfcac:	48 81 c4 f8 00 00 00 	add    rsp,0xf8
  5bfcb3:	5b                   	pop    rbx
  5bfcb4:	c9                   	leave
  5bfcb5:	c3                   	ret
