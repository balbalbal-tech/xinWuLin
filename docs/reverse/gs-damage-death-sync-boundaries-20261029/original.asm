
# gs-command-death-sync-static-r1-20261029/command-notify-builder.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000064935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>:
  64935a:	55                   	push   rbp
  64935b:	48 89 e5             	mov    rbp,rsp
  64935e:	53                   	push   rbx
  64935f:	48 83 ec 58          	sub    rsp,0x58
  649363:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  649367:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64936b:	89 d0                	mov    eax,edx
  64936d:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  649370:	44 89 45 a4          	mov    DWORD PTR [rbp-0x5c],r8d
  649374:	44 89 4d a0          	mov    DWORD PTR [rbp-0x60],r9d
  649378:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  64937b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64937f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649382:	48 83 c0 10          	add    rax,0x10
  649386:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649389:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64938d:	48 89 d7             	mov    rdi,rdx
  649390:	ff d0                	call   rax
  649392:	85 c0                	test   eax,eax
  649394:	0f 95 c0             	setne  al
  649397:	84 c0                	test   al,al
  649399:	74 0a                	je     6493a5 <_ZN11KResListSvrD1Ev@@Base+0x1f1f5>
  64939b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64939f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493a3:	eb 4a                	jmp    6493ef <_ZN11KResListSvrD1Ev@@Base+0x1f23f>
  6493a5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493ac:	48 83 c0 08          	add    rax,0x8
  6493b0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6493b3:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6493b7:	48 89 d7             	mov    rdi,rdx
  6493ba:	ff d0                	call   rax
  6493bc:	85 c0                	test   eax,eax
  6493be:	0f 95 c0             	setne  al
  6493c1:	84 c0                	test   al,al
  6493c3:	0f 84 de 00 00 00    	je     6494a7 <_ZN11KResListSvrD1Ev@@Base+0x1f2f7>
  6493c9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6493cd:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6493d3:	48 8b 05 ee 50 84 01 	mov    rax,QWORD PTR [rip+0x18450ee]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6493da:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6493e1:	89 d6                	mov    esi,edx
  6493e3:	48 89 c7             	mov    rdi,rax
  6493e6:	e8 43 20 e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6493eb:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6493ef:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6493f3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6493f7:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  6493fb:	74 06                	je     649403 <_ZN11KResListSvrD1Ev@@Base+0x1f253>
  6493fd:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649401:	75 0d                	jne    649410 <_ZN11KResListSvrD1Ev@@Base+0x1f260>
  649403:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649407:	c7 40 01 1e 00 00 00 	mov    DWORD PTR [rax+0x1],0x1e
  64940e:	eb 0b                	jmp    64941b <_ZN11KResListSvrD1Ev@@Base+0x1f26b>
  649410:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649414:	c7 40 01 16 00 00 00 	mov    DWORD PTR [rax+0x1],0x16
  64941b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64941f:	c6 00 26             	mov    BYTE PTR [rax],0x26
  649422:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  649426:	48 89 c7             	mov    rdi,rax
  649429:	e8 9c 0a e7 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  64942e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  649432:	89 42 05             	mov    DWORD PTR [rdx+0x5],eax
  649435:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649439:	0f b6 55 ac          	movzx  edx,BYTE PTR [rbp-0x54]
  64943d:	88 50 09             	mov    BYTE PTR [rax+0x9],dl
  649440:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649444:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  649447:	89 50 0a             	mov    DWORD PTR [rax+0xa],edx
  64944a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64944e:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  649451:	89 50 0e             	mov    DWORD PTR [rax+0xe],edx
  649454:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649458:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  64945b:	89 50 12             	mov    DWORD PTR [rax+0x12],edx
  64945e:	80 7d ac 03          	cmp    BYTE PTR [rbp-0x54],0x3
  649462:	74 06                	je     64946a <_ZN11KResListSvrD1Ev@@Base+0x1f2ba>
  649464:	80 7d ac 19          	cmp    BYTE PTR [rbp-0x54],0x19
  649468:	75 14                	jne    64947e <_ZN11KResListSvrD1Ev@@Base+0x1f2ce>
  64946a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64946e:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  649471:	89 50 17             	mov    DWORD PTR [rax+0x17],edx
  649474:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649478:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  64947b:	89 50 1b             	mov    DWORD PTR [rax+0x1b],edx
  64947e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649482:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  649485:	8d 48 01             	lea    ecx,[rax+0x1]
  649488:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  64948c:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  649490:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  649494:	41 b8 64 00 00 00    	mov    r8d,0x64
  64949a:	48 89 de             	mov    rsi,rbx
  64949d:	48 89 c7             	mov    rdi,rax
  6494a0:	e8 a5 ef ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  6494a5:	eb 01                	jmp    6494a8 <_ZN11KResListSvrD1Ev@@Base+0x1f2f8>
  6494a7:	90                   	nop
  6494a8:	48 83 c4 58          	add    rsp,0x58
  6494ac:	5b                   	pop    rbx
  6494ad:	c9                   	leave
  6494ae:	c3                   	ret


# gs-command-death-sync-static-r1-20261029/consumer-notification-tail.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005af96c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e09e>:
  5af96c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af970:	48 89 c7             	mov    rdi,rax
  5af973:	e8 76 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af978:	85 c0                	test   eax,eax
  5af97a:	75 34                	jne    5af9b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e2>
  5af97c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af980:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af986:	83 f8 02             	cmp    eax,0x2
  5af989:	74 1e                	je     5af9a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0db>
  5af98b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af98f:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af995:	83 f8 12             	cmp    eax,0x12
  5af998:	74 0f                	je     5af9a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0db>
  5af99a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af99e:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5af9a4:	83 f8 18             	cmp    eax,0x18
  5af9a7:	75 07                	jne    5af9b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e2>
  5af9a9:	b8 01 00 00 00       	mov    eax,0x1
  5af9ae:	eb 05                	jmp    5af9b5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e0e7>
  5af9b0:	b8 00 00 00 00       	mov    eax,0x0
  5af9b5:	84 c0                	test   al,al
  5af9b7:	74 26                	je     5af9df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e111>
  5af9b9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5af9c3:	be 99 00 00 00       	mov    esi,0x99
  5af9c8:	48 89 c7             	mov    rdi,rax
  5af9cb:	e8 6a 4e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5af9d0:	89 c2                	mov    edx,eax
  5af9d2:	c1 e2 10             	shl    edx,0x10
  5af9d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9d9:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af9df:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9e3:	48 89 c7             	mov    rdi,rax
  5af9e6:	e8 03 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af9eb:	85 c0                	test   eax,eax
  5af9ed:	0f 95 c0             	setne  al
  5af9f0:	84 c0                	test   al,al
  5af9f2:	0f 84 a7 00 00 00    	je     5afa9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e1d1>
  5af9f8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9fc:	48 89 c7             	mov    rdi,rax
  5af9ff:	e8 90 01 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5afa04:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5afa08:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5afa0d:	0f 84 fb 00 00 00    	je     5afb0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e240>
  5afa13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5afa17:	8b 98 20 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b20]
  5afa1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa21:	48 89 c7             	mov    rdi,rax
  5afa24:	e8 a1 a4 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5afa29:	39 c3                	cmp    ebx,eax
  5afa2b:	0f 95 c0             	setne  al
  5afa2e:	84 c0                	test   al,al
  5afa30:	0f 84 db 00 00 00    	je     5afb11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e243>
  5afa36:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa3a:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afa40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa44:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afa4a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa4e:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afa55:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa59:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afa5f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa63:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afa69:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa6d:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afa73:	0f b6 d0             	movzx  edx,al
  5afa76:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa7a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afa7e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afa81:	45 89 c1             	mov    r9d,r8d
  5afa84:	41 89 f8             	mov    r8d,edi
  5afa87:	48 89 c6             	mov    rsi,rax
  5afa8a:	48 8b 05 57 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcf57]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afa91:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afa98:	e8 bd 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afa9d:	eb 73                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afa9f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaa3:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afaa9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaad:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afab3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afab7:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afabe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afac2:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afac8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afacc:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afad2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afad6:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afadc:	0f b6 d0             	movzx  edx,al
  5afadf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afae3:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afae7:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afaea:	45 89 c1             	mov    r9d,r8d
  5afaed:	41 89 f8             	mov    r8d,edi
  5afaf0:	48 89 c6             	mov    rsi,rax
  5afaf3:	48 8b 05 ee ce 8d 01 	mov    rax,QWORD PTR [rip+0x18dceee]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afafa:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afb01:	e8 54 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afb06:	eb 0a                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb08:	90                   	nop
  5afb09:	eb 07                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0b:	90                   	nop
  5afb0c:	eb 04                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0e:	90                   	nop
  5afb0f:	eb 01                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb11:	90                   	nop
  5afb12:	48 83 c4 68          	add    rsp,0x68
  5afb16:	5b                   	pop    rbx
  5afb17:	c9                   	leave
  5afb18:	c3                   	ret
  5afb19:	90                   	nop


# gs-command-death-sync-static-r1-20261029/death-action5-callback.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005bf086 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d7b8>:
  5bf086:	55                   	push   rbp
  5bf087:	48 89 e5             	mov    rbp,rsp
  5bf08a:	53                   	push   rbx
  5bf08b:	48 83 ec 18          	sub    rsp,0x18
  5bf08f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5bf093:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf097:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bf09d:	83 f8 03             	cmp    eax,0x3
  5bf0a0:	0f 84 c4 00 00 00    	je     5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf0a6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0aa:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf0b0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0b4:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf0ba:	39 c2                	cmp    edx,eax
  5bf0bc:	0f 8d a8 00 00 00    	jge    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf0c2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0c6:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf0cc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0d0:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf0d6:	c1 f8 02             	sar    eax,0x2
  5bf0d9:	39 c2                	cmp    edx,eax
  5bf0db:	7e 27                	jle    5bf104 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d836>
  5bf0dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0e1:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf0e7:	0f be d8             	movsx  ebx,al
  5bf0ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0ee:	b9 00 00 00 00       	mov    ecx,0x0
  5bf0f3:	ba 07 00 00 00       	mov    edx,0x7
  5bf0f8:	89 de                	mov    esi,ebx
  5bf0fa:	48 89 c7             	mov    rdi,rax
  5bf0fd:	e8 2a cf ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf102:	eb 66                	jmp    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf104:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf108:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf10e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf112:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf118:	d1 f8                	sar    eax,1
  5bf11a:	39 c2                	cmp    edx,eax
  5bf11c:	7e 27                	jle    5bf145 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d877>
  5bf11e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf122:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf128:	0f be d8             	movsx  ebx,al
  5bf12b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf12f:	b9 00 00 00 00       	mov    ecx,0x0
  5bf134:	ba 0f 00 00 00       	mov    edx,0xf
  5bf139:	89 de                	mov    esi,ebx
  5bf13b:	48 89 c7             	mov    rdi,rax
  5bf13e:	e8 e9 ce ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf143:	eb 25                	jmp    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf145:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf149:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf14f:	0f be d8             	movsx  ebx,al
  5bf152:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf156:	b9 00 00 00 00       	mov    ecx,0x0
  5bf15b:	ba 1e 00 00 00       	mov    edx,0x1e
  5bf160:	89 de                	mov    esi,ebx
  5bf162:	48 89 c7             	mov    rdi,rax
  5bf165:	e8 c2 ce ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf16a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf16e:	48 89 c7             	mov    rdi,rax
  5bf171:	e8 40 64 ff ff       	call   5b55b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83ce8>
  5bf176:	85 c0                	test   eax,eax
  5bf178:	0f 95 c0             	setne  al
  5bf17b:	84 c0                	test   al,al
  5bf17d:	74 60                	je     5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf17f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf183:	be 05 00 00 00       	mov    esi,0x5
  5bf188:	48 89 c7             	mov    rdi,rax
  5bf18b:	e8 76 57 f1 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5bf190:	85 c0                	test   eax,eax
  5bf192:	0f 95 c0             	setne  al
  5bf195:	84 c0                	test   al,al
  5bf197:	74 1d                	je     5bf1b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d8e8>
  5bf199:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf19d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bf1a3:	83 f8 05             	cmp    eax,0x5
  5bf1a6:	74 37                	je     5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ac:	48 89 c7             	mov    rdi,rax
  5bf1af:	e8 2c af ff ff       	call   5ba0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88812>
  5bf1b4:	eb 29                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ba:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5bf1c0:	83 f8 0b             	cmp    eax,0xb
  5bf1c3:	75 0e                	jne    5bf1d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d905>
  5bf1c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1c9:	48 89 c7             	mov    rdi,rax
  5bf1cc:	e8 8f b2 ff ff       	call   5ba460 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88b92>
  5bf1d1:	eb 0c                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1d7:	48 89 c7             	mov    rdi,rax
  5bf1da:	e8 97 70 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bf1df:	48 83 c4 18          	add    rsp,0x18
  5bf1e3:	5b                   	pop    rbx
  5bf1e4:	c9                   	leave
  5bf1e5:	c3                   	ret


# gs-command-death-sync-static-r1-20261029/modifier-constructor.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006483e4 <_ZN11KResListSvrD1Ev@@Base+0x1e234>:
  6483e4:	55                   	push   rbp
  6483e5:	48 89 e5             	mov    rbp,rsp
  6483e8:	48 83 ec 10          	sub    rsp,0x10
  6483ec:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6483f0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6483f4:	ba d0 0a 00 00       	mov    edx,0xad0
  6483f9:	be 00 00 00 00       	mov    esi,0x0
  6483fe:	48 89 c7             	mov    rdi,rax
  648401:	e8 62 2e e0 ff       	call   44b268 <memset@plt>
  648406:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64840a:	48 8b 15 97 48 84 01 	mov    rdx,QWORD PTR [rip+0x1844897]        # 1e8cca8 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x1842608>
  648411:	48 89 90 50 02 00 00 	mov    QWORD PTR [rax+0x250],rdx
  648418:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64841c:	48 c7 80 58 02 00 00 	mov    QWORD PTR [rax+0x258],0x0
  648423:	00 00 00 00 
  648427:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64842b:	48 8b 15 06 1f 84 01 	mov    rdx,QWORD PTR [rip+0x1841f06]        # 1e8a338 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x183f818>
  648432:	48 89 90 d0 06 00 00 	mov    QWORD PTR [rax+0x6d0],rdx
  648439:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  64843d:	48 c7 80 d8 06 00 00 	mov    QWORD PTR [rax+0x6d8],0x0
  648444:	00 00 00 00 
  648448:	c9                   	leave
  648449:	c3                   	ret


# gs-command-death-sync-static-r1-20261029/modifier-dispatch.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000650380 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5860>:
  650380:	55                   	push   rbp
  650381:	48 89 e5             	mov    rbp,rsp
  650384:	53                   	push   rbx
  650385:	48 83 ec 38          	sub    rsp,0x38
  650389:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  65038d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  650390:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  650394:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  650398:	4c 89 45 c8          	mov    QWORD PTR [rbp-0x38],r8
  65039c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  65039f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503a3:	48 63 d2             	movsxd rdx,edx
  6503a6:	48 c1 e2 04          	shl    rdx,0x4
  6503aa:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  6503ae:	48 85 c0             	test   rax,rax
  6503b1:	0f 84 99 00 00 00    	je     650450 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5930>
  6503b7:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6503ba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503be:	48 63 d2             	movsxd rdx,edx
  6503c1:	48 c1 e2 04          	shl    rdx,0x4
  6503c5:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  6503c9:	83 e0 01             	and    eax,0x1
  6503cc:	84 c0                	test   al,al
  6503ce:	74 3e                	je     65040e <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x58ee>
  6503d0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6503d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503d7:	48 63 d2             	movsxd rdx,edx
  6503da:	48 c1 e2 04          	shl    rdx,0x4
  6503de:	48 01 d0             	add    rax,rdx
  6503e1:	48 83 c0 08          	add    rax,0x8
  6503e5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6503e8:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  6503ec:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6503ef:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  6503f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6503f6:	48 63 c9             	movsxd rcx,ecx
  6503f9:	48 c1 e1 04          	shl    rcx,0x4
  6503fd:	48 8b 04 01          	mov    rax,QWORD PTR [rcx+rax*1]
  650401:	48 83 e8 01          	sub    rax,0x1
  650405:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  650409:	48 8b 00             	mov    rax,QWORD PTR [rax]
  65040c:	eb 12                	jmp    650420 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5900>
  65040e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  650411:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  650415:	48 63 d2             	movsxd rdx,edx
  650418:	48 c1 e2 04          	shl    rdx,0x4
  65041c:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  650420:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  650423:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  650427:	48 63 c9             	movsxd rcx,ecx
  65042a:	48 c1 e1 04          	shl    rcx,0x4
  65042e:	48 01 ca             	add    rdx,rcx
  650431:	48 83 c2 08          	add    rdx,0x8
  650435:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  650438:	48 89 d3             	mov    rbx,rdx
  65043b:	48 03 5d e8          	add    rbx,QWORD PTR [rbp-0x18]
  65043f:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  650443:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  650447:	48 8b 75 d8          	mov    rsi,QWORD PTR [rbp-0x28]
  65044b:	48 89 df             	mov    rdi,rbx
  65044e:	ff d0                	call   rax
  650450:	48 83 c4 38          	add    rsp,0x38
  650454:	5b                   	pop    rbx
  650455:	c9                   	leave
  650456:	c3                   	ret


# gs-command-death-sync-static-r1-20261029/recipient-send.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000006d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>:
  6d1478:	55                   	push   rbp
  6d1479:	48 89 e5             	mov    rbp,rsp
  6d147c:	53                   	push   rbx
  6d147d:	48 83 ec 68          	sub    rsp,0x68
  6d1481:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6d1485:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  6d1489:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  6d148c:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  6d1490:	4c 89 45 98          	mov    QWORD PTR [rbp-0x68],r8
  6d1494:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d1498:	48 05 c8 00 00 00    	add    rax,0xc8
  6d149e:	48 89 c7             	mov    rdi,rax
  6d14a1:	e8 02 0f e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6d14a6:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d14aa:	e9 ff 00 00 00       	jmp    6d15ae <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72a4>
  6d14af:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d14b3:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d14b6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6d14b9:	48 8b 05 08 d0 7b 01 	mov    rax,QWORD PTR [rip+0x17bd008]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d14c0:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6d14c7:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d14ca:	89 d6                	mov    esi,edx
  6d14cc:	48 89 c7             	mov    rdi,rax
  6d14cf:	e8 68 3a e0 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6d14d4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6d14d8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d14dc:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6d14e2:	48 8b 05 df cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcfdf]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d14e9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d14f0:	89 d6                	mov    esi,edx
  6d14f2:	48 89 c7             	mov    rdi,rax
  6d14f5:	e8 34 9f de ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6d14fa:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6d14fe:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d1502:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6d1508:	85 c0                	test   eax,eax
  6d150a:	78 15                	js     6d1521 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7217>
  6d150c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d1510:	be 04 00 00 00       	mov    esi,0x4
  6d1515:	48 89 c7             	mov    rdi,rax
  6d1518:	e8 9b 34 e0 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  6d151d:	85 c0                	test   eax,eax
  6d151f:	74 0a                	je     6d152b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7221>
  6d1521:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d1525:	48 3b 45 98          	cmp    rax,QWORD PTR [rbp-0x68]
  6d1529:	75 07                	jne    6d1532 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7228>
  6d152b:	b8 01 00 00 00       	mov    eax,0x1
  6d1530:	eb 05                	jmp    6d1537 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x722d>
  6d1532:	b8 00 00 00 00       	mov    eax,0x0
  6d1537:	84 c0                	test   al,al
  6d1539:	74 54                	je     6d158f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7285>
  6d153b:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6d153f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6d1543:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d1546:	0f b6 c0             	movzx  eax,al
  6d1549:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  6d154d:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6d1551:	49 89 d8             	mov    r8,rbx
  6d1554:	89 c6                	mov    esi,eax
  6d1556:	48 8b 05 8b b4 7b 01 	mov    rax,QWORD PTR [rip+0x17bb48b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  6d155d:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6d1564:	e8 17 ee f7 ff       	call   650380 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x5860>
  6d1569:	48 8b 05 58 cf 7b 01 	mov    rax,QWORD PTR [rip+0x17bcf58]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d1570:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6d1577:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6d157a:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6d157e:	8b 89 fc 02 00 00    	mov    ecx,DWORD PTR [rcx+0x2fc]
  6d1584:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6d1588:	48 89 de             	mov    rsi,rbx
  6d158b:	89 cf                	mov    edi,ecx
  6d158d:	ff d0                	call   rax
  6d158f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1593:	8b 00                	mov    eax,DWORD PTR [rax]
  6d1595:	8d 50 ff             	lea    edx,[rax-0x1]
  6d1598:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d159c:	89 10                	mov    DWORD PTR [rax],edx
  6d159e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d15a2:	48 89 c7             	mov    rdi,rax
  6d15a5:	e8 62 0d e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6d15aa:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d15ae:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6d15b3:	74 11                	je     6d15c6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72bc>
  6d15b5:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d15b9:	8b 00                	mov    eax,DWORD PTR [rax]
  6d15bb:	85 c0                	test   eax,eax
  6d15bd:	7e 07                	jle    6d15c6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72bc>
  6d15bf:	b8 01 00 00 00       	mov    eax,0x1
  6d15c4:	eb 05                	jmp    6d15cb <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72c1>
  6d15c6:	b8 00 00 00 00       	mov    eax,0x0
  6d15cb:	84 c0                	test   al,al
  6d15cd:	0f 85 dc fe ff ff    	jne    6d14af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x71a5>
  6d15d3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d15d7:	48 05 f8 00 00 00    	add    rax,0xf8
  6d15dd:	48 89 c7             	mov    rdi,rax
  6d15e0:	e8 c3 0d e2 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6d15e5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d15e9:	e9 8a 00 00 00       	jmp    6d1678 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x736e>
  6d15ee:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d15f2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d15f5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  6d15f8:	48 8b 05 c9 ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bcec9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d15ff:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  6d1606:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6d1609:	89 d6                	mov    esi,edx
  6d160b:	48 89 c7             	mov    rdi,rax
  6d160e:	e8 cd 3d e0 ff       	call   4d53e0 <_ZN9KBlueBossD1Ev@@Base+0x8fa>
  6d1613:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6d1617:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d161b:	8b 80 50 01 00 00    	mov    eax,DWORD PTR [rax+0x150]
  6d1621:	85 c0                	test   eax,eax
  6d1623:	78 34                	js     6d1659 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x734f>
  6d1625:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d1629:	8b 80 98 01 00 00    	mov    eax,DWORD PTR [rax+0x198]
  6d162f:	85 c0                	test   eax,eax
  6d1631:	74 26                	je     6d1659 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x734f>
  6d1633:	48 8b 05 8e ce 7b 01 	mov    rax,QWORD PTR [rip+0x17bce8e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d163a:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6d1641:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6d1644:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6d1648:	8b 89 50 01 00 00    	mov    ecx,DWORD PTR [rcx+0x150]
  6d164e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6d1652:	48 89 de             	mov    rsi,rbx
  6d1655:	89 cf                	mov    edi,ecx
  6d1657:	ff d0                	call   rax
  6d1659:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d165d:	8b 00                	mov    eax,DWORD PTR [rax]
  6d165f:	8d 50 ff             	lea    edx,[rax-0x1]
  6d1662:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1666:	89 10                	mov    DWORD PTR [rax],edx
  6d1668:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6d166c:	48 89 c7             	mov    rdi,rax
  6d166f:	e8 98 0c e2 ff       	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6d1674:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6d1678:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6d167d:	74 11                	je     6d1690 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7386>
  6d167f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6d1683:	8b 00                	mov    eax,DWORD PTR [rax]
  6d1685:	85 c0                	test   eax,eax
  6d1687:	7e 07                	jle    6d1690 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7386>
  6d1689:	b8 01 00 00 00       	mov    eax,0x1
  6d168e:	eb 05                	jmp    6d1695 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x738b>
  6d1690:	b8 00 00 00 00       	mov    eax,0x0
  6d1695:	84 c0                	test   al,al
  6d1697:	0f 85 51 ff ff ff    	jne    6d15ee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x72e4>
  6d169d:	48 83 c4 68          	add    rsp,0x68
  6d16a1:	5b                   	pop    rbx
  6d16a2:	c9                   	leave
  6d16a3:	c3                   	ret


# gs-command-death-sync-static-r1-20261029/region-broadcast.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000064844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>:
  64844a:	55                   	push   rbp
  64844b:	48 89 e5             	mov    rbp,rsp
  64844e:	53                   	push   rbx
  64844f:	48 83 ec 58          	sub    rsp,0x58
  648453:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  648457:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64845b:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  64845f:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  648462:	44 89 45 a0          	mov    DWORD PTR [rbp-0x60],r8d
  648466:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  64846b:	0f 84 b8 01 00 00    	je     648629 <_ZN11KResListSvrD1Ev@@Base+0x1e479>
  648471:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  648476:	0f 84 b0 01 00 00    	je     64862c <_ZN11KResListSvrD1Ev@@Base+0x1e47c>
  64847c:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  648483:	00 
  648484:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  648488:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64848b:	48 83 c0 10          	add    rax,0x10
  64848f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  648492:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  648496:	48 89 d7             	mov    rdi,rdx
  648499:	ff d0                	call   rax
  64849b:	85 c0                	test   eax,eax
  64849d:	0f 95 c0             	setne  al
  6484a0:	84 c0                	test   al,al
  6484a2:	74 1e                	je     6484c2 <_ZN11KResListSvrD1Ev@@Base+0x1e312>
  6484a4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484a8:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6484ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6484b0:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6484b3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6484b6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6484ba:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  6484bd:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6484c0:	eb 5e                	jmp    648520 <_ZN11KResListSvrD1Ev@@Base+0x1e370>
  6484c2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484c6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6484c9:	48 83 c0 08          	add    rax,0x8
  6484cd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6484d0:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6484d4:	48 89 d7             	mov    rdi,rdx
  6484d7:	ff d0                	call   rax
  6484d9:	85 c0                	test   eax,eax
  6484db:	0f 95 c0             	setne  al
  6484de:	84 c0                	test   al,al
  6484e0:	0f 84 49 01 00 00    	je     64862f <_ZN11KResListSvrD1Ev@@Base+0x1e47f>
  6484e6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6484ea:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6484f0:	48 8b 05 d1 5f 84 01 	mov    rax,QWORD PTR [rip+0x1845fd1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6484f7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6484fe:	89 d6                	mov    esi,edx
  648500:	48 89 c7             	mov    rdi,rax
  648503:	e8 26 2f e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  648508:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  64850c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  648510:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  648513:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  648516:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64851a:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  64851d:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  648520:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  648524:	0f 88 08 01 00 00    	js     648632 <_ZN11KResListSvrD1Ev@@Base+0x1e482>
  64852a:	48 8b 05 37 5a 84 01 	mov    rax,QWORD PTR [rip+0x1845a37]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  648531:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  648534:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  648537:	48 98                	cdqe
  648539:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  648540:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  648544:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  648548:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  64854b:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  64854e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  648552:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  648556:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  648559:	48 98                	cdqe
  64855b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  648562:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  648566:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  64856a:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  64856e:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  648571:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  648575:	49 89 f0             	mov    r8,rsi
  648578:	48 89 c6             	mov    rsi,rax
  64857b:	48 89 df             	mov    rdi,rbx
  64857e:	e8 f5 8e 08 00       	call   6d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>
  648583:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  64858a:	e9 89 00 00 00       	jmp    648618 <_ZN11KResListSvrD1Ev@@Base+0x1e468>
  64858f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  648593:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  648597:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  64859a:	48 98                	cdqe
  64859c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485a3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6485a7:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6485aa:	48 63 d2             	movsxd rdx,edx
  6485ad:	48 83 c2 48          	add    rdx,0x48
  6485b1:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6485b5:	85 c0                	test   eax,eax
  6485b7:	78 5a                	js     648613 <_ZN11KResListSvrD1Ev@@Base+0x1e463>
  6485b9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6485bd:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6485c1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6485c5:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  6485c9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6485cc:	48 98                	cdqe
  6485ce:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485d5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6485d9:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  6485dc:	48 63 c9             	movsxd rcx,ecx
  6485df:	48 83 c1 48          	add    rcx,0x48
  6485e3:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  6485e7:	48 98                	cdqe
  6485e9:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6485f0:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  6485f4:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  6485f8:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  6485fc:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  6485ff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  648603:	49 89 f0             	mov    r8,rsi
  648606:	48 89 c6             	mov    rsi,rax
  648609:	48 89 df             	mov    rdi,rbx
  64860c:	e8 67 8e 08 00       	call   6d1478 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x716e>
  648611:	eb 01                	jmp    648614 <_ZN11KResListSvrD1Ev@@Base+0x1e464>
  648613:	90                   	nop
  648614:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  648618:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  64861c:	0f 9e c0             	setle  al
  64861f:	84 c0                	test   al,al
  648621:	0f 85 68 ff ff ff    	jne    64858f <_ZN11KResListSvrD1Ev@@Base+0x1e3df>
  648627:	eb 0a                	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  648629:	90                   	nop
  64862a:	eb 07                	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  64862c:	90                   	nop
  64862d:	eb 04                	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  64862f:	90                   	nop
  648630:	eb 01                	jmp    648633 <_ZN11KResListSvrD1Ev@@Base+0x1e483>
  648632:	90                   	nop
  648633:	48 83 c4 58          	add    rsp,0x58
  648637:	5b                   	pop    rbx
  648638:	c9                   	leave
  648639:	c3                   	ret


# gs-direct-life-damage-sync-static-r1-20261029/damage-life-directly.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000007297b4 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base>:
  7297b4:	55                   	push   rbp
  7297b5:	48 89 e5             	mov    rbp,rsp
  7297b8:	53                   	push   rbx
  7297b9:	48 83 ec 48          	sub    rsp,0x48
  7297bd:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  7297c1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  7297c4:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  7297c8:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  7297cb:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  7297cf:	0f 85 ab 01 00 00    	jne    729980 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cc>
  7297d5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7297d9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  7297dc:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  7297e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7297e6:	48 05 c0 01 00 00    	add    rax,0x1c0
  7297ec:	be 02 00 00 00       	mov    esi,0x2
  7297f1:	48 89 c7             	mov    rdi,rax
  7297f4:	e8 41 b0 da ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7297f9:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  7297fc:	0f 9c c0             	setl   al
  7297ff:	84 c0                	test   al,al
  729801:	74 1a                	je     72981d <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x69>
  729803:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729807:	48 05 c0 01 00 00    	add    rax,0x1c0
  72980d:	be 02 00 00 00       	mov    esi,0x2
  729812:	48 89 c7             	mov    rdi,rax
  729815:	e8 20 b0 da ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  72981a:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  72981d:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  729821:	0f 8e 5a 01 00 00    	jle    729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  729827:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  72982a:	89 c2                	mov    edx,eax
  72982c:	f7 da                	neg    edx
  72982e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729832:	48 05 c0 01 00 00    	add    rax,0x1c0
  729838:	b9 01 00 00 00       	mov    ecx,0x1
  72983d:	be 02 00 00 00       	mov    esi,0x2
  729842:	48 89 c7             	mov    rdi,rax
  729845:	e8 96 13 ee ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  72984a:	c6 45 d0 35          	mov    BYTE PTR [rbp-0x30],0x35
  72984e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729852:	48 89 c7             	mov    rdi,rax
  729855:	e8 70 06 d9 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72985a:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  72985d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  729860:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  729863:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729867:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  72986d:	83 f8 05             	cmp    eax,0x5
  729870:	75 07                	jne    729879 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xc5>
  729872:	b8 00 00 00 00       	mov    eax,0x0
  729877:	eb 05                	jmp    72987e <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0xca>
  729879:	b8 02 00 00 00       	mov    eax,0x2
  72987e:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  729881:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729885:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  729889:	41 b8 64 00 00 00    	mov    r8d,0x64
  72988f:	b9 0a 00 00 00       	mov    ecx,0xa
  729894:	48 89 c6             	mov    rsi,rax
  729897:	48 8b 05 4a 31 76 01 	mov    rax,QWORD PTR [rip+0x176314a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  72989e:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  7298a5:	e8 a0 eb f1 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  7298aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298ae:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  7298b4:	85 c0                	test   eax,eax
  7298b6:	78 21                	js     7298d9 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x125>
  7298b8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298bc:	8b 98 4c 18 00 00    	mov    ebx,DWORD PTR [rax+0x184c]
  7298c2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298c6:	48 89 c7             	mov    rdi,rax
  7298c9:	e8 ee af da ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  7298ce:	39 c3                	cmp    ebx,eax
  7298d0:	74 07                	je     7298d9 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x125>
  7298d2:	b8 01 00 00 00       	mov    eax,0x1
  7298d7:	eb 05                	jmp    7298de <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x12a>
  7298d9:	b8 00 00 00 00       	mov    eax,0x0
  7298de:	84 c0                	test   al,al
  7298e0:	0f 84 9b 00 00 00    	je     729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  7298e6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7298ea:	8b 90 4c 18 00 00    	mov    edx,DWORD PTR [rax+0x184c]
  7298f0:	48 8b 05 d1 4b 76 01 	mov    rax,QWORD PTR [rip+0x1764bd1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  7298f7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  7298fe:	89 d6                	mov    esi,edx
  729900:	48 89 c7             	mov    rdi,rax
  729903:	e8 26 1b d9 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  729908:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  72990c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  729911:	74 21                	je     729934 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x180>
  729913:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  729917:	48 89 c7             	mov    rdi,rax
  72991a:	e8 ab 05 d9 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  72991f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  729923:	8b 92 78 18 00 00    	mov    edx,DWORD PTR [rdx+0x1878]
  729929:	39 d0                	cmp    eax,edx
  72992b:	75 07                	jne    729934 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x180>
  72992d:	b8 01 00 00 00       	mov    eax,0x1
  729932:	eb 05                	jmp    729939 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x185>
  729934:	b8 00 00 00 00       	mov    eax,0x0
  729939:	84 c0                	test   al,al
  72993b:	74 44                	je     729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  72993d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  729941:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  729947:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  72994b:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  729952:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  729955:	b9 00 00 00 00       	mov    ecx,0x0
  72995a:	89 c6                	mov    esi,eax
  72995c:	48 89 df             	mov    rdi,rbx
  72995f:	e8 e2 70 eb ff       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  729964:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  729968:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  72996c:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  729973:	48 89 c6             	mov    rsi,rax
  729976:	48 89 d7             	mov    rdi,rdx
  729979:	e8 00 21 e6 ff       	call   58ba7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a1b0>
  72997e:	eb 01                	jmp    729981 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1cd>
  729980:	90                   	nop
  729981:	48 83 c4 48          	add    rsp,0x48
  729985:	5b                   	pop    rbx
  729986:	c9                   	leave
  729987:	c3                   	ret


# gs-direct-life-damage-sync-static-r1-20261029/native-index-getter.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000004d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>:
  4d48bc:	55                   	push   rbp
  4d48bd:	48 89 e5             	mov    rbp,rsp
  4d48c0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d48c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d48c8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d48cb:	c9                   	leave
  4d48cc:	c3                   	ret


# gs-direct-life-damage-registration-static-r1-20261029/registration-pair.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000070ecea <_ZN8KBuySellD1Ev@@Base+0x129a0>:
  70ecea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70ecee:	48 8b 15 13 ba 77 01 	mov    rdx,QWORD PTR [rip+0x177ba13]        # 1e8a708 <_ZN17KSpecialAttribute18DamageLifeDirectlyEiP4KNpci@@Base+0x1760f54>
  70ecf5:	48 89 90 38 27 00 00 	mov    QWORD PTR [rax+0x2738],rdx
  70ecfc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  70ed00:	48 c7 80 40 27 00 00 	mov    QWORD PTR [rax+0x2740],0x0
  70ed07:	00 00 00 00 


# gs-direct-life-damage-registration-static-r1-20261029/source-reference-write.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000070ff0a <_ZN8KBuySellD1Ev@@Base+0x13bc0>:
  70ff0a:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff0d:	48 98                	cdqe
  70ff0f:	48 c1 e0 03          	shl    rax,0x3
  70ff13:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff1a:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff1d:	66 3d 72 02          	cmp    ax,0x272
  70ff21:	0f 84 80 00 00 00    	je     70ffa7 <_ZN8KBuySellD1Ev@@Base+0x13c5d>
  70ff27:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff2a:	48 98                	cdqe
  70ff2c:	48 c1 e0 03          	shl    rax,0x3
  70ff30:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff37:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff3a:	66 3d 73 02          	cmp    ax,0x273
  70ff3e:	74 67                	je     70ffa7 <_ZN8KBuySellD1Ev@@Base+0x13c5d>
  70ff40:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff43:	48 98                	cdqe
  70ff45:	48 c1 e0 03          	shl    rax,0x3
  70ff49:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff50:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff53:	66 3d 57 02          	cmp    ax,0x257
  70ff57:	74 4e                	je     70ffa7 <_ZN8KBuySellD1Ev@@Base+0x13c5d>
  70ff59:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff5c:	48 98                	cdqe
  70ff5e:	48 c1 e0 03          	shl    rax,0x3
  70ff62:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff69:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff6c:	66 3d 49 02          	cmp    ax,0x249
  70ff70:	74 35                	je     70ffa7 <_ZN8KBuySellD1Ev@@Base+0x13c5d>
  70ff72:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  70ff75:	48 98                	cdqe
  70ff77:	48 c1 e0 03          	shl    rax,0x3
  70ff7b:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  70ff82:	0f b7 00             	movzx  eax,WORD PTR [rax]
  70ff85:	66 3d 43 02          	cmp    ax,0x243
  70ff89:	75 23                	jne    70ffae <_ZN8KBuySellD1Ev@@Base+0x13c64>
  70ff8b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70ff8f:	48 05 c0 01 00 00    	add    rax,0x1c0
  70ff95:	be 9b 00 00 00       	mov    esi,0x9b
  70ff9a:	48 89 c7             	mov    rdi,rax
  70ff9d:	e8 98 48 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  70ffa2:	83 f8 06             	cmp    eax,0x6
  70ffa5:	75 07                	jne    70ffae <_ZN8KBuySellD1Ev@@Base+0x13c64>
  70ffa7:	b8 01 00 00 00       	mov    eax,0x1
  70ffac:	eb 05                	jmp    70ffb3 <_ZN8KBuySellD1Ev@@Base+0x13c69>
  70ffae:	b8 00 00 00 00       	mov    eax,0x0
  70ffb3:	84 c0                	test   al,al
  70ffb5:	74 59                	je     710010 <_ZN8KBuySellD1Ev@@Base+0x13cc6>
  70ffb7:	48 83 7d 18 00       	cmp    QWORD PTR [rbp+0x18],0x0
  70ffbc:	74 31                	je     70ffef <_ZN8KBuySellD1Ev@@Base+0x13ca5>
  70ffbe:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70ffc2:	48 89 c7             	mov    rdi,rax
  70ffc5:	e8 f2 48 dc ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  70ffca:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70ffce:	89 82 4c 18 00 00    	mov    DWORD PTR [rdx+0x184c],eax
  70ffd4:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  70ffd8:	48 89 c7             	mov    rdi,rax
  70ffdb:	e8 ea 9e da ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  70ffe0:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  70ffe4:	89 82 78 18 00 00    	mov    DWORD PTR [rdx+0x1878],eax
  70ffea:	e9 7f 07 00 00       	jmp    71076e <_ZN8KBuySellD1Ev@@Base+0x14424>
  70ffef:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  70fff3:	c7 80 4c 18 00 00 ff 	mov    DWORD PTR [rax+0x184c],0xffffffff
  70fffa:	ff ff ff 
  70fffd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710001:	c7 80 78 18 00 00 00 	mov    DWORD PTR [rax+0x1878],0x0
  710008:	00 00 00 
  71000b:	e9 5e 07 00 00       	jmp    71076e <_ZN8KBuySellD1Ev@@Base+0x14424>


# gs-direct-life-damage-registration-static-r1-20261029/typed-member-dispatch.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

000000000071076e <_ZN8KBuySellD1Ev@@Base+0x14424>:
  71076e:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710771:	48 98                	cdqe
  710773:	48 c1 e0 03          	shl    rax,0x3
  710777:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  71077e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  710781:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  710784:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  710787:	48 98                	cdqe
  710789:	48 c1 e0 03          	shl    rax,0x3
  71078d:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710794:	0f b7 00             	movzx  eax,WORD PTR [rax]
  710797:	0f bf d0             	movsx  edx,ax
  71079a:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107a1:	48 63 d2             	movsxd rdx,edx
  7107a4:	48 83 c2 01          	add    rdx,0x1
  7107a8:	48 c1 e2 04          	shl    rdx,0x4
  7107ac:	48 01 d0             	add    rax,rdx
  7107af:	48 83 c0 08          	add    rax,0x8
  7107b3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107b6:	83 e0 01             	and    eax,0x1
  7107b9:	84 c0                	test   al,al
  7107bb:	74 7b                	je     710838 <_ZN8KBuySellD1Ev@@Base+0x144ee>
  7107bd:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107c0:	48 98                	cdqe
  7107c2:	48 c1 e0 03          	shl    rax,0x3
  7107c6:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7107cd:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7107d0:	0f bf d0             	movsx  edx,ax
  7107d3:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7107da:	48 63 d2             	movsxd rdx,edx
  7107dd:	48 83 c2 01          	add    rdx,0x1
  7107e1:	48 c1 e2 04          	shl    rdx,0x4
  7107e5:	48 01 d0             	add    rax,rdx
  7107e8:	48 83 c0 10          	add    rax,0x10
  7107ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7107ef:	48 03 85 58 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7a8]
  7107f6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7107f9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7107fc:	48 98                	cdqe
  7107fe:	48 c1 e0 03          	shl    rax,0x3
  710802:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710809:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71080c:	0f bf c8             	movsx  ecx,ax
  71080f:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710816:	48 63 c9             	movsxd rcx,ecx
  710819:	48 83 c1 01          	add    rcx,0x1
  71081d:	48 c1 e1 04          	shl    rcx,0x4
  710821:	48 01 c8             	add    rax,rcx
  710824:	48 83 c0 08          	add    rax,0x8
  710828:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71082b:	48 83 e8 01          	sub    rax,0x1
  71082f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  710833:	48 8b 00             	mov    rax,QWORD PTR [rax]
  710836:	eb 32                	jmp    71086a <_ZN8KBuySellD1Ev@@Base+0x14520>
  710838:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  71083b:	48 98                	cdqe
  71083d:	48 c1 e0 03          	shl    rax,0x3
  710841:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  710848:	0f b7 00             	movzx  eax,WORD PTR [rax]
  71084b:	0f bf d0             	movsx  edx,ax
  71084e:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710855:	48 63 d2             	movsxd rdx,edx
  710858:	48 83 c2 01          	add    rdx,0x1
  71085c:	48 c1 e2 04          	shl    rdx,0x4
  710860:	48 01 d0             	add    rax,rdx
  710863:	48 83 c0 08          	add    rax,0x8
  710867:	48 8b 00             	mov    rax,QWORD PTR [rax]
  71086a:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  71086d:	48 63 d2             	movsxd rdx,edx
  710870:	48 c1 e2 03          	shl    rdx,0x3
  710874:	48 03 95 48 f8 ff ff 	add    rdx,QWORD PTR [rbp-0x7b8]
  71087b:	0f b7 12             	movzx  edx,WORD PTR [rdx]
  71087e:	0f bf ca             	movsx  ecx,dx
  710881:	48 8b 95 58 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x7a8]
  710888:	48 63 c9             	movsxd rcx,ecx
  71088b:	48 83 c1 01          	add    rcx,0x1
  71088f:	48 c1 e1 04          	shl    rcx,0x4
  710893:	48 01 ca             	add    rdx,rcx
  710896:	48 83 c2 10          	add    rdx,0x10
  71089a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  71089d:	48 89 d3             	mov    rbx,rdx
  7108a0:	48 03 9d 58 f8 ff ff 	add    rbx,QWORD PTR [rbp-0x7a8]
  7108a7:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  7108ab:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  7108ae:	b9 00 00 00 00       	mov    ecx,0x0
  7108b3:	48 89 df             	mov    rdi,rbx
  7108b6:	ff d0                	call   rax
