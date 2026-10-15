
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064a1ae <_ZN11KResListSvrD1Ev@@Base+0x1fffe>:
  64a1ae:	55                   	push   rbp
  64a1af:	48 89 e5             	mov    rbp,rsp
  64a1b2:	41 54                	push   r12
  64a1b4:	53                   	push   rbx
  64a1b5:	48 83 ec 60          	sub    rsp,0x60
  64a1b9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  64a1bd:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  64a1c1:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  64a1c4:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  64a1c9:	0f 84 c0 04 00 00    	je     64a68f <_ZN11KResListSvrD1Ev@@Base+0x204df>
  64a1cf:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  64a1d6:	00 
  64a1d7:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64a1de:	00 
  64a1df:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a1e3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1e6:	48 83 c0 08          	add    rax,0x8
  64a1ea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a1ed:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a1f1:	48 89 d7             	mov    rdi,rdx
  64a1f4:	ff d0                	call   rax
  64a1f6:	85 c0                	test   eax,eax
  64a1f8:	0f 95 c0             	setne  al
  64a1fb:	84 c0                	test   al,al
  64a1fd:	74 30                	je     64a22f <_ZN11KResListSvrD1Ev@@Base+0x2007f>
  64a1ff:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a203:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a207:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a20b:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64a211:	48 8b 05 b0 42 84 01 	mov    rax,QWORD PTR [rip+0x18442b0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a218:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64a21f:	89 d6                	mov    esi,edx
  64a221:	48 89 c7             	mov    rdi,rax
  64a224:	e8 05 12 e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  64a229:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a22d:	eb 51                	jmp    64a280 <_ZN11KResListSvrD1Ev@@Base+0x200d0>
  64a22f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a233:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a236:	48 83 c0 10          	add    rax,0x10
  64a23a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a23d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  64a241:	48 89 d7             	mov    rdi,rdx
  64a244:	ff d0                	call   rax
  64a246:	85 c0                	test   eax,eax
  64a248:	0f 95 c0             	setne  al
  64a24b:	84 c0                	test   al,al
  64a24d:	0f 84 3f 04 00 00    	je     64a692 <_ZN11KResListSvrD1Ev@@Base+0x204e2>
  64a253:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a257:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  64a25b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a25f:	48 89 c7             	mov    rdi,rax
  64a262:	e8 87 fc e6 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  64a267:	85 c0                	test   eax,eax
  64a269:	0f 95 c0             	setne  al
  64a26c:	84 c0                	test   al,al
  64a26e:	74 10                	je     64a280 <_ZN11KResListSvrD1Ev@@Base+0x200d0>
  64a270:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a274:	48 89 c7             	mov    rdi,rax
  64a277:	e8 18 59 fb ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  64a27c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a280:	c6 45 c0 25          	mov    BYTE PTR [rbp-0x40],0x25
  64a284:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a288:	48 89 c7             	mov    rdi,rax
  64a28b:	e8 3a fc e6 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  64a290:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  64a293:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  64a297:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  64a29b:	48 8d 58 05          	lea    rbx,[rax+0x5]
  64a29f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a2a3:	48 89 d1             	mov    rcx,rdx
  64a2a6:	48 89 da             	mov    rdx,rbx
  64a2a9:	48 89 c6             	mov    rsi,rax
  64a2ac:	48 8b 05 35 27 84 01 	mov    rax,QWORD PTR [rip+0x1842735]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  64a2b3:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  64a2ba:	e8 41 63 ff ff       	call   640600 <_ZN11KResListSvrD1Ev@@Base+0x16450>
  64a2bf:	8b 45 c5             	mov    eax,DWORD PTR [rbp-0x3b]
  64a2c2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  64a2c5:	c1 e2 18             	shl    edx,0x18
  64a2c8:	01 d0                	add    eax,edx
  64a2ca:	89 45 c5             	mov    DWORD PTR [rbp-0x3b],eax
  64a2cd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  64a2d0:	25 00 ff ff 00       	and    eax,0xffff00
  64a2d5:	c1 f8 08             	sar    eax,0x8
  64a2d8:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a2db:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a2df:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a2e5:	be 01 00 00 00       	mov    esi,0x1
  64a2ea:	48 89 c7             	mov    rdi,rax
  64a2ed:	e8 48 a5 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a2f2:	3d 10 27 00 00       	cmp    eax,0x2710
  64a2f7:	0f 9f c0             	setg   al
  64a2fa:	84 c0                	test   al,al
  64a2fc:	74 69                	je     64a367 <_ZN11KResListSvrD1Ev@@Base+0x201b7>
  64a2fe:	44 8b 65 c9          	mov    r12d,DWORD PTR [rbp-0x37]
  64a302:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a306:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a30c:	be 02 00 00 00       	mov    esi,0x2
  64a311:	48 89 c7             	mov    rdi,rax
  64a314:	e8 21 a5 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a319:	89 c3                	mov    ebx,eax
  64a31b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a31f:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a325:	be 01 00 00 00       	mov    esi,0x1
  64a32a:	48 89 c7             	mov    rdi,rax
  64a32d:	e8 08 a5 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a332:	89 c1                	mov    ecx,eax
  64a334:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  64a339:	89 c8                	mov    eax,ecx
  64a33b:	f7 ea                	imul   edx
  64a33d:	c1 fa 05             	sar    edx,0x5
  64a340:	89 c8                	mov    eax,ecx
  64a342:	c1 f8 1f             	sar    eax,0x1f
  64a345:	89 d1                	mov    ecx,edx
  64a347:	29 c1                	sub    ecx,eax
  64a349:	89 4d 98             	mov    DWORD PTR [rbp-0x68],ecx
  64a34c:	89 da                	mov    edx,ebx
  64a34e:	89 d0                	mov    eax,edx
  64a350:	c1 fa 1f             	sar    edx,0x1f
  64a353:	f7 7d 98             	idiv   DWORD PTR [rbp-0x68]
  64a356:	25 ff 00 00 00       	and    eax,0xff
  64a35b:	c1 e0 10             	shl    eax,0x10
  64a35e:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a362:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a365:	eb 75                	jmp    64a3dc <_ZN11KResListSvrD1Ev@@Base+0x2022c>
  64a367:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a36b:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a371:	be 01 00 00 00       	mov    esi,0x1
  64a376:	48 89 c7             	mov    rdi,rax
  64a379:	e8 bc a4 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a37e:	85 c0                	test   eax,eax
  64a380:	0f 9f c0             	setg   al
  64a383:	84 c0                	test   al,al
  64a385:	74 55                	je     64a3dc <_ZN11KResListSvrD1Ev@@Base+0x2022c>
  64a387:	44 8b 65 c9          	mov    r12d,DWORD PTR [rbp-0x37]
  64a38b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a38f:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a395:	be 02 00 00 00       	mov    esi,0x2
  64a39a:	48 89 c7             	mov    rdi,rax
  64a39d:	e8 98 a4 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a3a2:	6b d8 64             	imul   ebx,eax,0x64
  64a3a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a3a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a3af:	be 01 00 00 00       	mov    esi,0x1
  64a3b4:	48 89 c7             	mov    rdi,rax
  64a3b7:	e8 7e a4 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a3bc:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  64a3bf:	89 da                	mov    edx,ebx
  64a3c1:	89 d0                	mov    eax,edx
  64a3c3:	c1 fa 1f             	sar    edx,0x1f
  64a3c6:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  64a3c9:	89 c1                	mov    ecx,eax
  64a3cb:	89 c8                	mov    eax,ecx
  64a3cd:	25 ff 00 00 00       	and    eax,0xff
  64a3d2:	c1 e0 10             	shl    eax,0x10
  64a3d5:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a3d9:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a3dc:	8b 55 c9             	mov    edx,DWORD PTR [rbp-0x37]
  64a3df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a3e3:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  64a3ea:	0f be c0             	movsx  eax,al
  64a3ed:	83 e0 3f             	and    eax,0x3f
  64a3f0:	c1 e0 18             	shl    eax,0x18
  64a3f3:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a3f6:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a3f9:	8b 5d c9             	mov    ebx,DWORD PTR [rbp-0x37]
  64a3fc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a400:	be 10 00 00 00       	mov    esi,0x10
  64a405:	48 89 c7             	mov    rdi,rax
  64a408:	e8 d5 a4 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64a40d:	85 c0                	test   eax,eax
  64a40f:	74 07                	je     64a418 <_ZN11KResListSvrD1Ev@@Base+0x20268>
  64a411:	b8 00 00 00 40       	mov    eax,0x40000000
  64a416:	eb 05                	jmp    64a41d <_ZN11KResListSvrD1Ev@@Base+0x2026d>
  64a418:	b8 00 00 00 00       	mov    eax,0x0
  64a41d:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a420:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
  64a423:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a427:	be 10 00 00 00       	mov    esi,0x10
  64a42c:	48 89 c7             	mov    rdi,rax
  64a42f:	e8 ae a4 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64a434:	85 c0                	test   eax,eax
  64a436:	0f 95 c0             	setne  al
  64a439:	84 c0                	test   al,al
  64a43b:	74 16                	je     64a453 <_ZN11KResListSvrD1Ev@@Base+0x202a3>
  64a43d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a441:	ba 00 00 00 00       	mov    edx,0x0
  64a446:	be 10 00 00 00       	mov    esi,0x10
  64a44b:	48 89 c7             	mov    rdi,rax
  64a44e:	e8 45 ef f5 ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  64a453:	66 c7 45 cd 00 00    	mov    WORD PTR [rbp-0x33],0x0
  64a459:	0f b7 5d cd          	movzx  ebx,WORD PTR [rbp-0x33]
  64a45d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a461:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a467:	be 9b 00 00 00       	mov    esi,0x9b
  64a46c:	48 89 c7             	mov    rdi,rax
  64a46f:	e8 c6 a3 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a474:	83 e0 07             	and    eax,0x7
  64a477:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a47a:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a47e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a482:	be 05 00 00 00       	mov    esi,0x5
  64a487:	48 89 c7             	mov    rdi,rax
  64a48a:	e8 77 a4 e8 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  64a48f:	85 c0                	test   eax,eax
  64a491:	75 1c                	jne    64a4af <_ZN11KResListSvrD1Ev@@Base+0x202ff>
  64a493:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a497:	be 06 00 00 00       	mov    esi,0x6
  64a49c:	48 89 c7             	mov    rdi,rax
  64a49f:	e8 62 a4 e8 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  64a4a4:	85 c0                	test   eax,eax
  64a4a6:	75 07                	jne    64a4af <_ZN11KResListSvrD1Ev@@Base+0x202ff>
  64a4a8:	b8 01 00 00 00       	mov    eax,0x1
  64a4ad:	eb 05                	jmp    64a4b4 <_ZN11KResListSvrD1Ev@@Base+0x20304>
  64a4af:	b8 00 00 00 00       	mov    eax,0x0
  64a4b4:	84 c0                	test   al,al
  64a4b6:	74 0b                	je     64a4c3 <_ZN11KResListSvrD1Ev@@Base+0x20313>
  64a4b8:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a4bc:	83 c0 10             	add    eax,0x10
  64a4bf:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a4c3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a4c7:	be 00 80 00 00       	mov    esi,0x8000
  64a4cc:	48 89 c7             	mov    rdi,rax
  64a4cf:	e8 0e a4 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64a4d4:	85 c0                	test   eax,eax
  64a4d6:	0f 95 c0             	setne  al
  64a4d9:	84 c0                	test   al,al
  64a4db:	74 29                	je     64a506 <_ZN11KResListSvrD1Ev@@Base+0x20356>
  64a4dd:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a4e1:	66 05 00 20          	add    ax,0x2000
  64a4e5:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a4e9:	0f b7 55 cd          	movzx  edx,WORD PTR [rbp-0x33]
  64a4ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a4f1:	8b 80 3c 13 00 00    	mov    eax,DWORD PTR [rax+0x133c]
  64a4f7:	83 e0 0f             	and    eax,0xf
  64a4fa:	c1 e0 08             	shl    eax,0x8
  64a4fd:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a500:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a504:	eb 29                	jmp    64a52f <_ZN11KResListSvrD1Ev@@Base+0x2037f>
  64a506:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a50a:	66 05 00 10          	add    ax,0x1000
  64a50e:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a512:	0f b7 5d cd          	movzx  ebx,WORD PTR [rbp-0x33]
  64a516:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a51a:	48 89 c7             	mov    rdi,rax
  64a51d:	e8 d6 36 f8 ff       	call   5cdbf8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c32a>
  64a522:	83 e0 0f             	and    eax,0xf
  64a525:	c1 e0 08             	shl    eax,0x8
  64a528:	8d 04 03             	lea    eax,[rbx+rax*1]
  64a52b:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a52f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a533:	be 00 00 20 00       	mov    esi,0x200000
  64a538:	48 89 c7             	mov    rdi,rax
  64a53b:	e8 a2 a3 e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64a540:	85 c0                	test   eax,eax
  64a542:	0f 95 c0             	setne  al
  64a545:	84 c0                	test   al,al
  64a547:	74 0b                	je     64a554 <_ZN11KResListSvrD1Ev@@Base+0x203a4>
  64a549:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a54d:	83 c0 40             	add    eax,0x40
  64a550:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a554:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  64a559:	74 1c                	je     64a577 <_ZN11KResListSvrD1Ev@@Base+0x203c7>
  64a55b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a55f:	be 04 00 00 00       	mov    esi,0x4
  64a564:	48 89 c7             	mov    rdi,rax
  64a567:	e8 4c a4 e8 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  64a56c:	85 c0                	test   eax,eax
  64a56e:	74 07                	je     64a577 <_ZN11KResListSvrD1Ev@@Base+0x203c7>
  64a570:	b8 01 00 00 00       	mov    eax,0x1
  64a575:	eb 05                	jmp    64a57c <_ZN11KResListSvrD1Ev@@Base+0x203cc>
  64a577:	b8 00 00 00 00       	mov    eax,0x0
  64a57c:	84 c0                	test   al,al
  64a57e:	74 0b                	je     64a58b <_ZN11KResListSvrD1Ev@@Base+0x203db>
  64a580:	0f b7 45 cd          	movzx  eax,WORD PTR [rbp-0x33]
  64a584:	83 c0 08             	add    eax,0x8
  64a587:	66 89 45 cd          	mov    WORD PTR [rbp-0x33],ax
  64a58b:	66 c7 45 cf 00 00    	mov    WORD PTR [rbp-0x31],0x0
  64a591:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a595:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a59b:	be c1 00 00 00       	mov    esi,0xc1
  64a5a0:	48 89 c7             	mov    rdi,rax
  64a5a3:	e8 92 a2 e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a5a8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  64a5ab:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64a5ae:	83 e0 02             	and    eax,0x2
  64a5b1:	85 c0                	test   eax,eax
  64a5b3:	74 0b                	je     64a5c0 <_ZN11KResListSvrD1Ev@@Base+0x20410>
  64a5b5:	0f b7 45 cf          	movzx  eax,WORD PTR [rbp-0x31]
  64a5b9:	83 c8 01             	or     eax,0x1
  64a5bc:	66 89 45 cf          	mov    WORD PTR [rbp-0x31],ax
  64a5c0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  64a5c3:	25 00 40 00 00       	and    eax,0x4000
  64a5c8:	85 c0                	test   eax,eax
  64a5ca:	74 1d                	je     64a5e9 <_ZN11KResListSvrD1Ev@@Base+0x20439>
  64a5cc:	0f b7 45 cf          	movzx  eax,WORD PTR [rbp-0x31]
  64a5d0:	89 c3                	mov    ebx,eax
  64a5d2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a5d6:	48 89 c7             	mov    rdi,rax
  64a5d9:	e8 46 67 f8 ff       	call   5d0d24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f456>
  64a5de:	83 e0 0f             	and    eax,0xf
  64a5e1:	01 c0                	add    eax,eax
  64a5e3:	09 d8                	or     eax,ebx
  64a5e5:	66 89 45 cf          	mov    WORD PTR [rbp-0x31],ax
  64a5e9:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  64a5ed:	79 6a                	jns    64a659 <_ZN11KResListSvrD1Ev@@Base+0x204a9>
  64a5ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a5f3:	8b 80 3c 13 00 00    	mov    eax,DWORD PTR [rax+0x133c]
  64a5f9:	83 f8 0a             	cmp    eax,0xa
  64a5fc:	0f 84 93 00 00 00    	je     64a695 <_ZN11KResListSvrD1Ev@@Base+0x204e5>
  64a602:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a606:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  64a60c:	83 f8 06             	cmp    eax,0x6
  64a60f:	75 24                	jne    64a635 <_ZN11KResListSvrD1Ev@@Base+0x20485>
  64a611:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  64a615:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  64a619:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64a61d:	41 b8 00 04 00 00    	mov    r8d,0x400
  64a623:	b9 11 00 00 00       	mov    ecx,0x11
  64a628:	48 89 de             	mov    rsi,rbx
  64a62b:	48 89 c7             	mov    rdi,rax
  64a62e:	e8 17 de ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  64a633:	eb 61                	jmp    64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a635:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  64a639:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  64a63d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  64a641:	41 b8 64 00 00 00    	mov    r8d,0x64
  64a647:	b9 11 00 00 00       	mov    ecx,0x11
  64a64c:	48 89 de             	mov    rsi,rbx
  64a64f:	48 89 c7             	mov    rdi,rax
  64a652:	e8 f3 dd ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  64a657:	eb 3d                	jmp    64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a659:	48 8b 05 68 3e 84 01 	mov    rax,QWORD PTR [rip+0x1843e68]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a660:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64a667:	48 85 c0             	test   rax,rax
  64a66a:	74 2a                	je     64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a66c:	48 8b 05 55 3e 84 01 	mov    rax,QWORD PTR [rip+0x1843e55]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a673:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64a67a:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  64a67e:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  64a681:	ba 11 00 00 00       	mov    edx,0x11
  64a686:	48 89 de             	mov    rsi,rbx
  64a689:	89 cf                	mov    edi,ecx
  64a68b:	ff d0                	call   rax
  64a68d:	eb 07                	jmp    64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a68f:	90                   	nop
  64a690:	eb 04                	jmp    64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a692:	90                   	nop
  64a693:	eb 01                	jmp    64a696 <_ZN11KResListSvrD1Ev@@Base+0x204e6>
  64a695:	90                   	nop
  64a696:	48 83 c4 60          	add    rsp,0x60
  64a69a:	5b                   	pop    rbx
  64a69b:	41 5c                	pop    r12
  64a69d:	c9                   	leave
  64a69e:	c3                   	ret
  64a69f:	90                   	nop

000000000064a6a0 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base>:
  64a6a0:	55                   	push   rbp
  64a6a1:	48 89 e5             	mov    rbp,rsp
  64a6a4:	48 83 ec 30          	sub    rsp,0x30
  64a6a8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  64a6ac:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  64a6b0:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  64a6b4:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  64a6b8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a6bc:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  64a6c0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a6c4:	48 3b 45 d0          	cmp    rax,QWORD PTR [rbp-0x30]
  64a6c8:	0f 84 aa 00 00 00    	je     64a778 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xd8>
  64a6ce:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64a6d2:	48 8b 90 d8 00 00 00 	mov    rdx,QWORD PTR [rax+0xd8]
  64a6d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a6dd:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  64a6e4:	48 89 c6             	mov    rsi,rax
  64a6e7:	48 8b 05 da 3d 84 01 	mov    rax,QWORD PTR [rip+0x1843dda]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a6ee:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  64a6f5:	e8 5e fc 31 00       	call   96a358 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x3c06d>
  64a6fa:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  64a6fd:	83 7d fc 08          	cmp    DWORD PTR [rbp-0x4],0x8
  64a701:	75 2c                	jne    64a72f <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x8f>
  64a703:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a707:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a70b:	89 c2                	mov    edx,eax
  64a70d:	83 ca 20             	or     edx,0x20
  64a710:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a714:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a718:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a71c:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a720:	89 c2                	mov    edx,eax
  64a722:	80 e2 7f             	and    dl,0x7f
  64a725:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a729:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a72d:	eb 5e                	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a72f:	83 7d fc 04          	cmp    DWORD PTR [rbp-0x4],0x4
  64a733:	75 2c                	jne    64a761 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xc1>
  64a735:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a739:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a73d:	89 c2                	mov    edx,eax
  64a73f:	80 ca 80             	or     dl,0x80
  64a742:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a746:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a74a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a74e:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a752:	89 c2                	mov    edx,eax
  64a754:	83 e2 df             	and    edx,0xffffffdf
  64a757:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a75b:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a75f:	eb 2c                	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a761:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a765:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a769:	89 c2                	mov    edx,eax
  64a76b:	80 e2 5f             	and    dl,0x5f
  64a76e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a772:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a776:	eb 15                	jmp    64a78d <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0xed>
  64a778:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a77c:	0f b7 40 0d          	movzx  eax,WORD PTR [rax+0xd]
  64a780:	89 c2                	mov    edx,eax
  64a782:	80 e2 5f             	and    dl,0x5f
  64a785:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  64a789:	66 89 50 0d          	mov    WORD PTR [rax+0xd],dx
  64a78d:	c9                   	leave
  64a78e:	c3                   	ret
  64a78f:	90                   	nop
  64a790:	55                   	push   rbp
  64a791:	48 89 e5             	mov    rbp,rsp
  64a794:	41 54                	push   r12
  64a796:	53                   	push   rbx
  64a797:	48 83 ec 50          	sub    rsp,0x50
  64a79b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  64a79f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  64a7a3:	89 55 bc             	mov    DWORD PTR [rbp-0x44],edx
  64a7a6:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  64a7ab:	0f 84 62 03 00 00    	je     64ab13 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x473>
  64a7b1:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  64a7b8:	00 
  64a7b9:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  64a7c0:	00 
  64a7c1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a7c5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a7c8:	48 83 c0 08          	add    rax,0x8
  64a7cc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a7cf:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64a7d3:	48 89 d7             	mov    rdi,rdx
  64a7d6:	ff d0                	call   rax
  64a7d8:	85 c0                	test   eax,eax
  64a7da:	0f 95 c0             	setne  al
  64a7dd:	84 c0                	test   al,al
  64a7df:	74 30                	je     64a811 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x171>
  64a7e1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a7e5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64a7e9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64a7ed:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  64a7f3:	48 8b 05 ce 3c 84 01 	mov    rax,QWORD PTR [rip+0x1843cce]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a7fa:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  64a801:	89 d6                	mov    esi,edx
  64a803:	48 89 c7             	mov    rdi,rax
  64a806:	e8 23 0c e7 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  64a80b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a80f:	eb 51                	jmp    64a862 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x1c2>
  64a811:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a815:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a818:	48 83 c0 10          	add    rax,0x10
  64a81c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  64a81f:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64a823:	48 89 d7             	mov    rdi,rdx
  64a826:	ff d0                	call   rax
  64a828:	85 c0                	test   eax,eax
  64a82a:	0f 95 c0             	setne  al
  64a82d:	84 c0                	test   al,al
  64a82f:	0f 84 e1 02 00 00    	je     64ab16 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x476>
  64a835:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64a839:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  64a83d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a841:	48 89 c7             	mov    rdi,rax
  64a844:	e8 a5 f6 e6 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  64a849:	85 c0                	test   eax,eax
  64a84b:	0f 95 c0             	setne  al
  64a84e:	84 c0                	test   al,al
  64a850:	74 10                	je     64a862 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x1c2>
  64a852:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a856:	48 89 c7             	mov    rdi,rax
  64a859:	e8 36 53 fb ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  64a85e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64a862:	c6 45 d0 6d          	mov    BYTE PTR [rbp-0x30],0x6d
  64a866:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a86a:	48 89 c7             	mov    rdi,rax
  64a86d:	e8 58 f6 e6 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  64a872:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  64a875:	c7 45 d5 00 00 00 00 	mov    DWORD PTR [rbp-0x2b],0x0
  64a87c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a880:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a886:	be 01 00 00 00       	mov    esi,0x1
  64a88b:	48 89 c7             	mov    rdi,rax
  64a88e:	e8 a7 9f e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a893:	3d 10 27 00 00       	cmp    eax,0x2710
  64a898:	0f 9f c0             	setg   al
  64a89b:	84 c0                	test   al,al
  64a89d:	74 66                	je     64a905 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x265>
  64a89f:	44 8b 65 d5          	mov    r12d,DWORD PTR [rbp-0x2b]
  64a8a3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a8a7:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a8ad:	be 02 00 00 00       	mov    esi,0x2
  64a8b2:	48 89 c7             	mov    rdi,rax
  64a8b5:	e8 80 9f e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a8ba:	89 c3                	mov    ebx,eax
  64a8bc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a8c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a8c6:	be 01 00 00 00       	mov    esi,0x1
  64a8cb:	48 89 c7             	mov    rdi,rax
  64a8ce:	e8 67 9f e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a8d3:	89 c1                	mov    ecx,eax
  64a8d5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  64a8da:	89 c8                	mov    eax,ecx
  64a8dc:	f7 ea                	imul   edx
  64a8de:	c1 fa 05             	sar    edx,0x5
  64a8e1:	89 c8                	mov    eax,ecx
  64a8e3:	c1 f8 1f             	sar    eax,0x1f
  64a8e6:	89 d1                	mov    ecx,edx
  64a8e8:	29 c1                	sub    ecx,eax
  64a8ea:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  64a8ed:	89 da                	mov    edx,ebx
  64a8ef:	89 d0                	mov    eax,edx
  64a8f1:	c1 fa 1f             	sar    edx,0x1f
  64a8f4:	f7 7d a8             	idiv   DWORD PTR [rbp-0x58]
  64a8f7:	25 ff 00 00 00       	and    eax,0xff
  64a8fc:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a900:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a903:	eb 72                	jmp    64a977 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x2d7>
  64a905:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a909:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a90f:	be 01 00 00 00       	mov    esi,0x1
  64a914:	48 89 c7             	mov    rdi,rax
  64a917:	e8 1e 9f e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a91c:	85 c0                	test   eax,eax
  64a91e:	0f 9f c0             	setg   al
  64a921:	84 c0                	test   al,al
  64a923:	74 52                	je     64a977 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x2d7>
  64a925:	44 8b 65 d5          	mov    r12d,DWORD PTR [rbp-0x2b]
  64a929:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a92d:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a933:	be 02 00 00 00       	mov    esi,0x2
  64a938:	48 89 c7             	mov    rdi,rax
  64a93b:	e8 fa 9e e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a940:	6b d8 64             	imul   ebx,eax,0x64
  64a943:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a947:	48 05 c0 01 00 00    	add    rax,0x1c0
  64a94d:	be 01 00 00 00       	mov    esi,0x1
  64a952:	48 89 c7             	mov    rdi,rax
  64a955:	e8 e0 9e e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64a95a:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  64a95d:	89 da                	mov    edx,ebx
  64a95f:	89 d0                	mov    eax,edx
  64a961:	c1 fa 1f             	sar    edx,0x1f
  64a964:	f7 7d ac             	idiv   DWORD PTR [rbp-0x54]
  64a967:	89 c1                	mov    ecx,eax
  64a969:	89 c8                	mov    eax,ecx
  64a96b:	25 ff 00 00 00       	and    eax,0xff
  64a970:	41 8d 04 04          	lea    eax,[r12+rax*1]
  64a974:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a977:	8b 55 d5             	mov    edx,DWORD PTR [rbp-0x2b]
  64a97a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a97e:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  64a985:	0f be c0             	movsx  eax,al
  64a988:	83 e0 3f             	and    eax,0x3f
  64a98b:	c1 e0 08             	shl    eax,0x8
  64a98e:	8d 04 02             	lea    eax,[rdx+rax*1]
  64a991:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a994:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a998:	be 10 00 00 00       	mov    esi,0x10
  64a99d:	48 89 c7             	mov    rdi,rax
  64a9a0:	e8 3d 9f e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64a9a5:	85 c0                	test   eax,eax
  64a9a7:	0f 95 c0             	setne  al
  64a9aa:	84 c0                	test   al,al
  64a9ac:	74 21                	je     64a9cf <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x32f>
  64a9ae:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64a9b1:	05 00 40 00 00       	add    eax,0x4000
  64a9b6:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64a9b9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9bd:	ba 00 00 00 00       	mov    edx,0x0
  64a9c2:	be 10 00 00 00       	mov    esi,0x10
  64a9c7:	48 89 c7             	mov    rdi,rax
  64a9ca:	e8 c9 e9 f5 ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  64a9cf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9d3:	be 05 00 00 00       	mov    esi,0x5
  64a9d8:	48 89 c7             	mov    rdi,rax
  64a9db:	e8 26 9f e8 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  64a9e0:	85 c0                	test   eax,eax
  64a9e2:	75 1c                	jne    64aa00 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x360>
  64a9e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64a9e8:	be 06 00 00 00       	mov    esi,0x6
  64a9ed:	48 89 c7             	mov    rdi,rax
  64a9f0:	e8 11 9f e8 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  64a9f5:	85 c0                	test   eax,eax
  64a9f7:	75 07                	jne    64aa00 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x360>
  64a9f9:	b8 01 00 00 00       	mov    eax,0x1
  64a9fe:	eb 05                	jmp    64aa05 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x365>
  64aa00:	b8 00 00 00 00       	mov    eax,0x0
  64aa05:	84 c0                	test   al,al
  64aa07:	74 0b                	je     64aa14 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x374>
  64aa09:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa0c:	05 00 80 00 00       	add    eax,0x8000
  64aa11:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa14:	8b 5d d5             	mov    ebx,DWORD PTR [rbp-0x2b]
  64aa17:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa1b:	48 05 c0 01 00 00    	add    rax,0x1c0
  64aa21:	be 9b 00 00 00       	mov    esi,0x9b
  64aa26:	48 89 c7             	mov    rdi,rax
  64aa29:	e8 0c 9e e8 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64aa2e:	83 e0 07             	and    eax,0x7
  64aa31:	c1 e0 10             	shl    eax,0x10
  64aa34:	8d 04 03             	lea    eax,[rbx+rax*1]
  64aa37:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa3a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa3e:	be 00 00 20 00       	mov    esi,0x200000
  64aa43:	48 89 c7             	mov    rdi,rax
  64aa46:	e8 97 9e e8 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  64aa4b:	85 c0                	test   eax,eax
  64aa4d:	0f 95 c0             	setne  al
  64aa50:	84 c0                	test   al,al
  64aa52:	74 0b                	je     64aa5f <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x3bf>
  64aa54:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa57:	05 00 00 08 00       	add    eax,0x80000
  64aa5c:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa5f:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  64aa64:	74 1c                	je     64aa82 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x3e2>
  64aa66:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64aa6a:	be 04 00 00 00       	mov    esi,0x4
  64aa6f:	48 89 c7             	mov    rdi,rax
  64aa72:	e8 41 9f e8 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  64aa77:	85 c0                	test   eax,eax
  64aa79:	74 07                	je     64aa82 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x3e2>
  64aa7b:	b8 01 00 00 00       	mov    eax,0x1
  64aa80:	eb 05                	jmp    64aa87 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x3e7>
  64aa82:	b8 00 00 00 00       	mov    eax,0x0
  64aa87:	84 c0                	test   al,al
  64aa89:	74 0b                	je     64aa96 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x3f6>
  64aa8b:	8b 45 d5             	mov    eax,DWORD PTR [rbp-0x2b]
  64aa8e:	05 00 00 00 10       	add    eax,0x10000000
  64aa93:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aa96:	8b 5d d5             	mov    ebx,DWORD PTR [rbp-0x2b]
  64aa99:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  64aa9d:	48 89 c7             	mov    rdi,rax
  64aaa0:	e8 53 31 f8 ff       	call   5cdbf8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c32a>
  64aaa5:	25 ff 00 00 00       	and    eax,0xff
  64aaaa:	c1 e0 14             	shl    eax,0x14
  64aaad:	8d 04 03             	lea    eax,[rbx+rax*1]
  64aab0:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  64aab3:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  64aab7:	79 24                	jns    64aadd <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x43d>
  64aab9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  64aabd:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64aac1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64aac5:	41 b8 64 00 00 00    	mov    r8d,0x64
  64aacb:	b9 09 00 00 00       	mov    ecx,0x9
  64aad0:	48 89 de             	mov    rsi,rbx
  64aad3:	48 89 c7             	mov    rdi,rax
  64aad6:	e8 6f d9 ff ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  64aadb:	eb 3a                	jmp    64ab17 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x477>
  64aadd:	48 8b 05 e4 39 84 01 	mov    rax,QWORD PTR [rip+0x18439e4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64aae4:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64aaeb:	48 85 c0             	test   rax,rax
  64aaee:	74 27                	je     64ab17 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x477>
  64aaf0:	48 8b 05 d1 39 84 01 	mov    rax,QWORD PTR [rip+0x18439d1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64aaf7:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64aafe:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  64ab02:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  64ab05:	ba 09 00 00 00       	mov    edx,0x9
  64ab0a:	48 89 de             	mov    rsi,rbx
  64ab0d:	89 cf                	mov    edi,ecx
  64ab0f:	ff d0                	call   rax
  64ab11:	eb 04                	jmp    64ab17 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x477>
  64ab13:	90                   	nop
  64ab14:	eb 01                	jmp    64ab17 <_ZN11KNetCommand18NpcSyncMinModifierEPcP4KNpcS2_@@Base+0x477>
  64ab16:	90                   	nop
  64ab17:	48 83 c4 50          	add    rsp,0x50
  64ab1b:	5b                   	pop    rbx
  64ab1c:	41 5c                	pop    r12
  64ab1e:	c9                   	leave
  64ab1f:	c3                   	ret
