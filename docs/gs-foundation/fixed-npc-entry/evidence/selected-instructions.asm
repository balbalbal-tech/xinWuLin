# Static original instructions. Nearest-symbol + offsets are not recovered method names.

# fixed NPC helper complete

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce4aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41a0>:
  6ce4aa:	55                   	push   rbp
  6ce4ab:	48 89 e5             	mov    rbp,rsp
  6ce4ae:	53                   	push   rbx
  6ce4af:	48 81 ec 18 01 00 00 	sub    rsp,0x118
  6ce4b6:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6ce4bd:	89 b5 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],esi
  6ce4c3:	48 89 95 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdx
  6ce4ca:	89 8d e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],ecx
  6ce4d0:	48 83 bd e8 fe ff ff 	cmp    QWORD PTR [rbp-0x118],0x0
  6ce4d7:	00 
  6ce4d8:	74 09                	je     6ce4e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41d9>
  6ce4da:	83 bd e4 fe ff ff 0b 	cmp    DWORD PTR [rbp-0x11c],0xb
  6ce4e1:	77 0a                	ja     6ce4ed <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41e3>
  6ce4e3:	b8 00 00 00 00       	mov    eax,0x0
  6ce4e8:	e9 79 01 00 00       	jmp    6ce666 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x435c>
  6ce4ed:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce4f4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4fa:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  6ce4fe:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce505:	ba 0c 00 00 00       	mov    edx,0xc
  6ce50a:	48 89 de             	mov    rsi,rbx
  6ce50d:	48 89 cf             	mov    rdi,rcx
  6ce510:	ff d0                	call   rax
  6ce512:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6ce519:	e9 32 01 00 00       	jmp    6ce650 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4346>
  6ce51e:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce525:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce528:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce52b:	48 8d 9d 00 ff ff ff 	lea    rbx,[rbp-0x100]
  6ce532:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce539:	ba 50 00 00 00       	mov    edx,0x50
  6ce53e:	48 89 de             	mov    rsi,rbx
  6ce541:	48 89 cf             	mov    rdi,rcx
  6ce544:	ff d0                	call   rax
  6ce546:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce54d:	66 83 f8 7f          	cmp    ax,0x7f
  6ce551:	77 74                	ja     6ce5c7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42bd>
  6ce553:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce55a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce55d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce560:	0f b7 95 4e ff ff ff 	movzx  edx,WORD PTR [rbp-0xb2]
  6ce567:	0f b7 d2             	movzx  edx,dx
  6ce56a:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6ce571:	48 8d 59 50          	lea    rbx,[rcx+0x50]
  6ce575:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce57c:	48 89 de             	mov    rsi,rbx
  6ce57f:	48 89 cf             	mov    rdi,rcx
  6ce582:	ff d0                	call   rax
  6ce584:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce58b:	0f b7 c0             	movzx  eax,ax
  6ce58e:	48 98                	cdqe
  6ce590:	c6 84 05 50 ff ff ff 	mov    BYTE PTR [rbp+rax*1-0xb0],0x0
  6ce597:	00 
  6ce598:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce59f:	48 83 c0 50          	add    rax,0x50
  6ce5a3:	48 89 c6             	mov    rsi,rax
  6ce5a6:	48 8b 05 f3 ec 7b 01 	mov    rax,QWORD PTR [rip+0x17becf3]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6ce5ad:	48 89 c7             	mov    rdi,rax
  6ce5b0:	e8 97 7f 02 00       	call   6f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>
  6ce5b5:	85 c0                	test   eax,eax
  6ce5b7:	0f 94 c0             	sete   al
  6ce5ba:	84 c0                	test   al,al
  6ce5bc:	74 10                	je     6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5be:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5c5:	eb 07                	jmp    6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5c7:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5ce:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce5d5:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce5dc:	48 8d 5a 20          	lea    rbx,[rdx+0x20]
  6ce5e0:	41 b8 20 00 00 00    	mov    r8d,0x20
  6ce5e6:	b9 20 00 00 00       	mov    ecx,0x20
  6ce5eb:	48 89 c2             	mov    rdx,rax
  6ce5ee:	48 89 de             	mov    rsi,rbx
  6ce5f1:	48 8b 05 d0 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfed0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce5f8:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce5fc:	e8 55 fc df ff       	call   4ce256 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1dc>
  6ce601:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce608:	8b 85 f4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x10c]
  6ce60e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6ce614:	b9 01 00 00 00       	mov    ecx,0x1
  6ce619:	89 c6                	mov    esi,eax
  6ce61b:	48 8b 05 a6 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfea6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce622:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce626:	e8 33 c2 df ff       	call   4ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>
  6ce62b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6ce62f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6ce634:	74 16                	je     6ce64c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4342>
  6ce636:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ce63a:	ba 01 00 00 00       	mov    edx,0x1
  6ce63f:	be 00 00 00 80       	mov    esi,0x80000000
  6ce644:	48 89 c7             	mov    rdi,rax
  6ce647:	e8 4c ad ed ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  6ce64c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6ce650:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce653:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6ce656:	0f 9f c0             	setg   al
  6ce659:	84 c0                	test   al,al
  6ce65b:	0f 85 bd fe ff ff    	jne    6ce51e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4214>
  6ce661:	b8 01 00 00 00       	mov    eax,0x1
  6ce666:	48 81 c4 18 01 00 00 	add    rsp,0x118
  6ce66d:	5b                   	pop    rbx
  6ce66e:	c9                   	leave
  6ce66f:	c3                   	ret

# null/empty registry wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>:
  6f654c:	55                   	push   rbp
  6f654d:	48 89 e5             	mov    rbp,rsp
  6f6550:	48 83 ec 10          	sub    rsp,0x10
  6f6554:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6f6558:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6f655c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6f6561:	74 0b                	je     6f656e <_ZN11KSortScriptD1Ev@@Base+0xc82>
  6f6563:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6f6567:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6f656a:	84 c0                	test   al,al
  6f656c:	75 07                	jne    6f6575 <_ZN11KSortScriptD1Ev@@Base+0xc89>
  6f656e:	b8 00 00 00 00       	mov    eax,0x0
  6f6573:	eb 16                	jmp    6f658b <_ZN11KSortScriptD1Ev@@Base+0xc9f>
  6f6575:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6f6579:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6f657c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6f6580:	48 89 d6             	mov    rsi,rdx
  6f6583:	48 89 c7             	mov    rdi,rax
  6f6586:	e8 91 1e 87 00       	call   f6841c <_ZN8KMemListD1Ev@@Base+0x77da>
  6f658b:	c9                   	leave
  6f658c:	c3                   	ret

# registry hash existence query

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6841c <_ZN8KMemListD1Ev@@Base+0x77da>:
  f6841c:	55                   	push   rbp
  f6841d:	48 89 e5             	mov    rbp,rsp
  f68420:	48 83 ec 40          	sub    rsp,0x40
  f68424:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f68428:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f6842c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f68430:	48 89 c7             	mov    rdi,rax
  f68433:	e8 d3 e3 fe ff       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  f68438:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f6843b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f6843f:	48 83 c0 08          	add    rax,0x8
  f68443:	48 89 c7             	mov    rdi,rax
  f68446:	e8 f7 04 00 00       	call   f68942 <_ZN8KMemListD1Ev@@Base+0x7d00>
  f6844b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f6844f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f68453:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f68457:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  f6845b:	48 89 c6             	mov    rsi,rax
  f6845e:	48 89 d7             	mov    rdi,rdx
  f68461:	e8 70 05 00 00       	call   f689d6 <_ZN8KMemListD1Ev@@Base+0x7d94>
  f68466:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f6846a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  f6846e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  f68472:	48 89 d6             	mov    rsi,rdx
  f68475:	48 89 c7             	mov    rdi,rax
  f68478:	e8 df 04 00 00       	call   f6895c <_ZN8KMemListD1Ev@@Base+0x7d1a>
  f6847d:	0f b6 c0             	movzx  eax,al
  f68480:	c9                   	leave
  f68481:	c3                   	ret

# paired names replacement complete

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ce256 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1dc>:
  4ce256:	55                   	push   rbp
  4ce257:	48 89 e5             	mov    rbp,rsp
  4ce25a:	48 83 ec 30          	sub    rsp,0x30
  4ce25e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ce262:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ce266:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4ce26a:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  4ce26d:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  4ce271:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ce276:	75 0b                	jne    4ce283 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf209>
  4ce278:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ce27d:	0f 84 99 01 00 00    	je     4ce41c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a2>
  4ce283:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4ce287:	7f 0a                	jg     4ce293 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf219>
  4ce289:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4ce28d:	0f 8e 8c 01 00 00    	jle    4ce41f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a5>
  4ce293:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce297:	48 89 c7             	mov    rdi,rax
  4ce29a:	e8 6c 85 a8 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  4ce29f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4ce2a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce2a6:	48 89 c7             	mov    rdi,rax
  4ce2a9:	e8 5d 85 a8 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  4ce2ae:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ce2b1:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4ce2b8:	e9 a7 00 00 00       	jmp    4ce364 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2ea>
  4ce2bd:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2c0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2c4:	48 98                	cdqe
  4ce2c6:	48 c1 e0 03          	shl    rax,0x3
  4ce2ca:	48 89 c1             	mov    rcx,rax
  4ce2cd:	48 c1 e1 04          	shl    rcx,0x4
  4ce2d1:	48 01 c8             	add    rax,rcx
  4ce2d4:	8b 04 10             	mov    eax,DWORD PTR [rax+rdx*1]
  4ce2d7:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4ce2da:	0f 85 80 00 00 00    	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce2e0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2e3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2e7:	48 98                	cdqe
  4ce2e9:	48 c1 e0 03          	shl    rax,0x3
  4ce2ed:	48 89 c1             	mov    rcx,rax
  4ce2f0:	48 c1 e1 04          	shl    rcx,0x4
  4ce2f4:	48 01 c8             	add    rax,rcx
  4ce2f7:	8b 44 10 04          	mov    eax,DWORD PTR [rax+rdx*1+0x4]
  4ce2fb:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  4ce2fe:	75 60                	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce300:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce303:	48 98                	cdqe
  4ce305:	48 c1 e0 03          	shl    rax,0x3
  4ce309:	48 89 c2             	mov    rdx,rax
  4ce30c:	48 c1 e2 04          	shl    rdx,0x4
  4ce310:	48 01 d0             	add    rax,rdx
  4ce313:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce317:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce31b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce31f:	48 89 d6             	mov    rsi,rdx
  4ce322:	48 89 c7             	mov    rdi,rax
  4ce325:	e8 ee d8 f7 ff       	call   44bc18 <strcmp@plt>
  4ce32a:	85 c0                	test   eax,eax
  4ce32c:	75 32                	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce32e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce331:	48 98                	cdqe
  4ce333:	48 c1 e0 03          	shl    rax,0x3
  4ce337:	48 89 c2             	mov    rdx,rax
  4ce33a:	48 c1 e2 04          	shl    rdx,0x4
  4ce33e:	48 01 d0             	add    rax,rdx
  4ce341:	48 83 c0 20          	add    rax,0x20
  4ce345:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce349:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce34d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce351:	48 89 d6             	mov    rsi,rdx
  4ce354:	48 89 c7             	mov    rdi,rax
  4ce357:	e8 bc d8 f7 ff       	call   44bc18 <strcmp@plt>
  4ce35c:	85 c0                	test   eax,eax
  4ce35e:	74 1e                	je     4ce37e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf304>
  4ce360:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  4ce364:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce368:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce36e:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce371:	0f 9f c0             	setg   al
  4ce374:	84 c0                	test   al,al
  4ce376:	0f 85 41 ff ff ff    	jne    4ce2bd <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf243>
  4ce37c:	eb 01                	jmp    4ce37f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf305>
  4ce37e:	90                   	nop
  4ce37f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce383:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce389:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce38c:	0f 8e 8e 00 00 00    	jle    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce392:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce395:	48 63 d0             	movsxd rdx,eax
  4ce398:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce39b:	48 98                	cdqe
  4ce39d:	48 c1 e0 03          	shl    rax,0x3
  4ce3a1:	48 89 c1             	mov    rcx,rax
  4ce3a4:	48 c1 e1 04          	shl    rcx,0x4
  4ce3a8:	48 01 c8             	add    rax,rcx
  4ce3ab:	48 83 c0 40          	add    rax,0x40
  4ce3af:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3b3:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3b7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce3bb:	48 89 ce             	mov    rsi,rcx
  4ce3be:	48 89 c7             	mov    rdi,rax
  4ce3c1:	e8 42 cc f7 ff       	call   44b008 <strncpy@plt>
  4ce3c6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce3c9:	48 98                	cdqe
  4ce3cb:	48 83 e8 01          	sub    rax,0x1
  4ce3cf:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  4ce3d3:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce3d6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce3d9:	48 63 d0             	movsxd rdx,eax
  4ce3dc:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce3df:	48 98                	cdqe
  4ce3e1:	48 c1 e0 03          	shl    rax,0x3
  4ce3e5:	48 89 c1             	mov    rcx,rax
  4ce3e8:	48 c1 e1 04          	shl    rcx,0x4
  4ce3ec:	48 01 c8             	add    rax,rcx
  4ce3ef:	48 83 c0 60          	add    rax,0x60
  4ce3f3:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3f7:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce3ff:	48 89 ce             	mov    rsi,rcx
  4ce402:	48 89 c7             	mov    rdi,rax
  4ce405:	e8 fe cb f7 ff       	call   44b008 <strncpy@plt>
  4ce40a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce40d:	48 98                	cdqe
  4ce40f:	48 83 e8 01          	sub    rax,0x1
  4ce413:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  4ce417:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce41a:	eb 04                	jmp    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce41c:	90                   	nop
  4ce41d:	eb 01                	jmp    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce41f:	90                   	nop
  4ce420:	c9                   	leave
  4ce421:	c3                   	ret

# AddNpc entry complete

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>:
  4ca85e:	55                   	push   rbp
  4ca85f:	48 89 e5             	mov    rbp,rsp
  4ca862:	41 55                	push   r13
  4ca864:	41 54                	push   r12
  4ca866:	53                   	push   rbx
  4ca867:	48 83 ec 38          	sub    rsp,0x38
  4ca86b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ca86f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ca872:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ca876:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  4ca879:	44 89 45 b0          	mov    DWORD PTR [rbp-0x50],r8d
  4ca87d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4ca889:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca88d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca891:	44 8b 68 44          	mov    r13d,DWORD PTR [rax+0x44]
  4ca895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca899:	44 8b 60 40          	mov    r12d,DWORD PTR [rax+0x40]
  4ca89d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8a1:	ba 00 00 00 00       	mov    edx,0x0
  4ca8a6:	48 89 c6             	mov    rsi,rax
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c2138]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca8b0:	48 89 c7             	mov    rdi,rax
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca8b8:	89 c3                	mov    ebx,eax
  4ca8ba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4ca8bd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ca8c1:	41 b9 10 00 00 00    	mov    r9d,0x10
  4ca8c7:	45 89 e8             	mov    r8d,r13d
  4ca8ca:	44 89 e1             	mov    ecx,r12d
  4ca8cd:	89 de                	mov    esi,ebx
  4ca8cf:	48 89 c7             	mov    rdi,rax
  4ca8d2:	e8 6b 09 00 00       	call   4cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>
  4ca8d7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ca8db:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4ca8e0:	75 40                	jne    4ca922 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb8a8>
  4ca8e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8e6:	48 85 c0             	test   rax,rax
  4ca8e9:	74 06                	je     4ca8f1 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb877>
  4ca8eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8ef:	eb 07                	jmp    4ca8f8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb87e>
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    rax,[rip+0xe97107]        # 13619ff <IID_IUnknown@@Base+0x43ff>
  4ca8f8:	48 89 c1             	mov    rcx,rax
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    rdx,[rip+0xe98bde]        # 13634e0 <IID_IUnknown@@Base+0x5ee0>
  4ca902:	48 8d 35 fb 70 e9 00 	lea    rsi,[rip+0xe970fb]        # 1361a04 <IID_IUnknown@@Base+0x4404>
  4ca909:	bf 03 00 00 01       	mov    edi,0x1000003
  4ca90e:	b8 00 00 00 00       	mov    eax,0x0
  4ca913:	e8 84 59 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca918:	b8 00 00 00 00       	mov    eax,0x0
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb970>
  4ca922:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca926:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ca929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca92d:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ca933:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca937:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  4ca93a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca93e:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  4ca944:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca948:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca94b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  4ca951:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca955:	48 8d 50 20          	lea    rdx,[rax+0x20]
  4ca959:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca95d:	48 05 ac 00 00 00    	add    rax,0xac
  4ca963:	48 89 d6             	mov    rsi,rdx
  4ca966:	48 89 c7             	mov    rdi,rax
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8 <strcpy@plt>
  4ca96e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca972:	48 05 ac 00 00 00    	add    rax,0xac
  4ca978:	ba 00 00 00 00       	mov    edx,0x0
  4ca97d:	48 89 c6             	mov    rsi,rax
  4ca980:	48 8b 05 61 20 9c 01 	mov    rax,QWORD PTR [rip+0x19c2061]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca987:	48 89 c7             	mov    rdi,rax
  4ca98a:	e8 db 86 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca98f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca993:	89 82 cc 00 00 00    	mov    DWORD PTR [rdx+0xcc],eax
  4ca999:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca99d:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9a3:	48 89 c7             	mov    rdi,rax
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbef9e>
  4ca9ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9af:	48 8d 48 50          	lea    rcx,[rax+0x50]
  4ca9b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9b7:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9bd:	ba 4f 00 00 00       	mov    edx,0x4f
  4ca9c2:	48 89 ce             	mov    rsi,rcx
  4ca9c5:	48 89 c7             	mov    rdi,rax
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008 <strncpy@plt>
  4ca9cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9d1:	0f b7 40 4e          	movzx  eax,WORD PTR [rax+0x4e]
  4ca9d5:	0f b7 c0             	movzx  eax,ax
  4ca9d8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca9dc:	48 98                	cdqe
  4ca9de:	c6 84 02 58 10 00 00 	mov    BYTE PTR [rdx+rax*1+0x1058],0x0
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9ea:	48 83 c4 38          	add    rsp,0x38
  4ca9ee:	5b                   	pop    rbx
  4ca9ef:	41 5c                	pop    r12
  4ca9f1:	41 5d                	pop    r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret

# coordinate/create wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>:
  4cb242:	55                   	push   rbp
  4cb243:	48 89 e5             	mov    rbp,rsp
  4cb246:	53                   	push   rbx
  4cb247:	48 83 ec 68          	sub    rsp,0x68
  4cb24b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4cb24f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4cb252:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  4cb255:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  4cb258:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  4cb25c:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  4cb260:	48 8b 05 01 2d 9c 01 	mov    rax,QWORD PTR [rip+0x19c2d01]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  4cb267:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cb26a:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb26d:	48 98                	cdqe
  4cb26f:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb276:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  4cb27a:	4c 8d 45 dc          	lea    r8,[rbp-0x24]
  4cb27e:	48 8d 75 e0          	lea    rsi,[rbp-0x20]
  4cb282:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  4cb286:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4cb289:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb28c:	48 8d 5d d4          	lea    rbx,[rbp-0x2c]
  4cb290:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  4cb295:	48 8d 5d d8          	lea    rbx,[rbp-0x28]
  4cb299:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  4cb29d:	4d 89 c1             	mov    r9,r8
  4cb2a0:	49 89 f0             	mov    r8,rsi
  4cb2a3:	89 c6                	mov    esi,eax
  4cb2a5:	e8 34 e8 20 00       	call   6d9ade <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf7d4>
  4cb2aa:	8b 7d d4             	mov    edi,DWORD PTR [rbp-0x2c]
  4cb2ad:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  4cb2b0:	44 8b 4d dc          	mov    r9d,DWORD PTR [rbp-0x24]
  4cb2b4:	44 8b 55 e0          	mov    r10d,DWORD PTR [rbp-0x20]
  4cb2b8:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  4cb2bb:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cb2be:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  4cb2c1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb2c5:	44 8b 45 b4          	mov    r8d,DWORD PTR [rbp-0x4c]
  4cb2c9:	44 89 44 24 10       	mov    DWORD PTR [rsp+0x10],r8d
  4cb2ce:	89 7c 24 08          	mov    DWORD PTR [rsp+0x8],edi
  4cb2d2:	89 34 24             	mov    DWORD PTR [rsp],esi
  4cb2d5:	45 89 d0             	mov    r8d,r10d
  4cb2d8:	89 de                	mov    esi,ebx
  4cb2da:	48 89 c7             	mov    rdi,rax
  4cb2dd:	e8 14 f7 ff ff       	call   4ca9f6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb97c>
  4cb2e2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4cb2e6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cb2ea:	48 83 c4 68          	add    rsp,0x68
  4cb2ee:	5b                   	pop    rbx
  4cb2ef:	c9                   	leave
  4cb2f0:	c3                   	ret

# resource acquisition and initialization boundary

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca9f6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb97c>:
  4ca9f6:	55                   	push   rbp
  4ca9f7:	48 89 e5             	mov    rbp,rsp
  4ca9fa:	53                   	push   rbx
  4ca9fb:	48 83 ec 68          	sub    rsp,0x68
  4ca9ff:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4caa03:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4caa06:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  4caa09:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  4caa0c:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  4caa10:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  4caa14:	48 8b 05 ad 3a 9c 01 	mov    rax,QWORD PTR [rip+0x19c3aad]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4caa1b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4caa22:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  4caa26:	48 89 d6             	mov    rsi,rdx
  4caa29:	48 89 c7             	mov    rdi,rax
  4caa2c:	e8 ef a7 00 00       	call   4d5220 <_ZN9KBlueBossD1Ev@@Base+0x73a>
  4caa31:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4caa34:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4caa38:	75 60                	jne    4caa9a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xba20>
  4caa3a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4caa3d:	89 c6                	mov    esi,eax
  4caa3f:	48 8b 05 6a 25 9c 01 	mov    rax,QWORD PTR [rip+0x19c256a]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  4caa46:	48 89 c7             	mov    rdi,rax
  4caa49:	e8 1c d7 12 00       	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>
  4caa4e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4caa52:	48 8b 05 6f 3a 9c 01 	mov    rax,QWORD PTR [rip+0x19c3a6f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4caa59:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4caa60:	48 89 c7             	mov    rdi,rax
  4caa63:	e8 14 a8 00 00       	call   4d527c <_ZN9KBlueBossD1Ev@@Base+0x796>
  4caa68:	89 c2                	mov    edx,eax
  4caa6a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4caa6e:	48 8d 48 04          	lea    rcx,[rax+0x4]
  4caa72:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4caa75:	41 89 d0             	mov    r8d,edx
  4caa78:	89 c2                	mov    edx,eax
  4caa7a:	48 8d 35 9f 6f e9 00 	lea    rsi,[rip+0xe96f9f]        # 1361a20 <IID_IUnknown@@Base+0x4420>
  4caa81:	bf 04 00 00 00       	mov    edi,0x4
  4caa86:	b8 00 00 00 00       	mov    eax,0x0
  4caa8b:	e8 0c 58 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4caa90:	b8 00 00 00 00       	mov    eax,0x0
  4caa95:	e9 a1 07 00 00       	jmp    4cb23b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c1>
  4caa9a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caa9e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaa1:	89 d6                	mov    esi,edx
  4caaa3:	48 89 c7             	mov    rdi,rax
  4caaa6:	e8 43 39 0e 00       	call   5ae3ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb20>
  4caaab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caaaf:	48 89 c7             	mov    rdi,rax
  4caab2:	e8 7b 10 00 00       	call   4cbb32 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcab8>
  4caab7:	89 c2                	mov    edx,eax
  4caab9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caabd:	89 d6                	mov    esi,edx
  4caabf:	48 89 c7             	mov    rdi,rax
  4caac2:	e8 b1 9d 00 00       	call   4d4878 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157fe>
  4caac7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caacb:	48 89 c7             	mov    rdi,rax
  4caace:	e8 f7 f3 fe ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4caad3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4caad6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caada:	48 8d 90 80 a8 12 00 	lea    rdx,[rax+0x12a880]
  4caae1:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4caae5:	48 89 c6             	mov    rsi,rax
  4caae8:	48 89 d7             	mov    rdi,rdx
  4caaeb:	e8 68 a1 00 00       	call   4d4c58 <_ZN9KBlueBossD1Ev@@Base+0x172>
  4caaf0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaf3:	89 10                	mov    DWORD PTR [rax],edx
  4caaf5:	83 7d c4 ff          	cmp    DWORD PTR [rbp-0x3c],0xffffffff
  4caaf9:	75 07                	jne    4cab02 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xba88>
  4caafb:	b8 01 00 00 00       	mov    eax,0x1
  4cab00:	eb 05                	jmp    4cab07 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xba8d>
  4cab02:	b8 00 00 00 00       	mov    eax,0x0
  4cab07:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4cab0b:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  4cab0e:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cab11:	8b 75 c4             	mov    esi,DWORD PTR [rbp-0x3c]
  4cab14:	41 89 c0             	mov    r8d,eax
  4cab17:	48 89 df             	mov    rdi,rbx
  4cab1a:	e8 d7 28 0e 00       	call   5ad3f6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb28>
  4cab1f:	85 c0                	test   eax,eax
  4cab21:	0f 94 c0             	sete   al
  4cab24:	84 c0                	test   al,al
  4cab26:	74 64                	je     4cab8c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb12>

# post-creation flags dependency prefix

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>:
  5a9398:	55                   	push   rbp
  5a9399:	48 89 e5             	mov    rbp,rsp
  5a939c:	48 83 ec 20          	sub    rsp,0x20
  5a93a0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5a93a4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5a93a7:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  5a93aa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a93ad:	83 f8 08             	cmp    eax,0x8
  5a93b0:	75 42                	jne    5a93f4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b26>
  5a93b2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a93b6:	48 89 c7             	mov    rdi,rax
  5a93b9:	e8 4a 0b f1 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5a93be:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5a93c1:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5a93c5:	75 20                	jne    5a93e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b19>
  5a93c7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5a93ca:	89 c6                	mov    esi,eax
  5a93cc:	48 8b 05 f5 50 8e 01 	mov    rax,QWORD PTR [rip+0x18e50f5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5a93d3:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5a93d7:	e8 de 3b f2 ff       	call   4ccfba <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xdf40>
  5a93dc:	85 c0                	test   eax,eax
  5a93de:	74 07                	je     5a93e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b19>
  5a93e0:	b8 01 00 00 00       	mov    eax,0x1
  5a93e5:	eb 05                	jmp    5a93ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b1e>
  5a93e7:	b8 00 00 00 00       	mov    eax,0x0
  5a93ec:	84 c0                	test   al,al
  5a93ee:	0f 85 c8 00 00 00    	jne    5a94bc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bee>
  5a93f4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a93f8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5a93fe:	83 f8 0d             	cmp    eax,0xd
  5a9401:	75 0e                	jne    5a9411 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b43>
  5a9403:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9406:	3d 00 00 08 00       	cmp    eax,0x80000
  5a940b:	0f 84 ae 00 00 00    	je     5a94bf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bf1>
  5a9411:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5a9418:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a941c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a9422:	be 82 01 00 00       	mov    esi,0x182
  5a9427:	48 89 c7             	mov    rdi,rax
  5a942a:	e8 0b b4 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5a942f:	85 c0                	test   eax,eax
  5a9431:	74 23                	je     5a9456 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b88>
  5a9433:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9437:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  5a943d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9440:	21 d0                	and    eax,edx
  5a9442:	85 c0                	test   eax,eax
  5a9444:	0f 94 c0             	sete   al
  5a9447:	0f b6 c0             	movzx  eax,al
  5a944a:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  5a944d:	75 07                	jne    5a9456 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b88>
  5a944f:	b8 01 00 00 00       	mov    eax,0x1
  5a9454:	eb 05                	jmp    5a945b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b8d>
  5a9456:	b8 00 00 00 00       	mov    eax,0x0
  5a945b:	84 c0                	test   al,al
  5a945d:	74 07                	je     5a9466 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77b98>
  5a945f:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  5a9466:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5a946a:	74 1b                	je     5a9487 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bb9>
  5a946c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a9470:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  5a9476:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5a9479:	09 c2                	or     edx,eax
  5a947b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a947f:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5a9485:	eb 1b                	jmp    5a94a2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bd4>
  5a9487:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a948b:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5a9491:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5a9494:	f7 d2                	not    edx
  5a9496:	21 c2                	and    edx,eax
  5a9498:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a949c:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx

# post-creation conditional additional call

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005a94a2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bd4>:
  5a94a2:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5a94a6:	74 18                	je     5a94c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bf2>
  5a94a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5a94ac:	48 05 c0 01 00 00    	add    rax,0x1c0
  5a94b2:	48 89 c7             	mov    rdi,rax
  5a94b5:	e8 c6 00 06 00       	call   609580 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x9fec>
  5a94ba:	eb 04                	jmp    5a94c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bf2>
  5a94bc:	90                   	nop
  5a94bd:	eb 01                	jmp    5a94c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77bf2>
  5a94bf:	90                   	nop
  5a94c0:	c9                   	leave
  5a94c1:	c3                   	ret
