
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e73a0 <_ZN12KSubWorldSetD1Ev@@Base+0x68a>:
  6e73a0:	89 d3                	mov    ebx,edx
  6e73a2:	49 89 c4             	mov    r12,rax
  6e73a5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6e73a9:	48 89 c7             	mov    rdi,rax
  6e73ac:	e8 f7 4d d6 ff       	call   44c1a8 <_ZNSsD1Ev@plt>
  6e73b1:	4c 89 e0             	mov    rax,r12
  6e73b4:	48 63 d3             	movsxd rdx,ebx
  6e73b7:	eb 00                	jmp    6e73b9 <_ZN12KSubWorldSetD1Ev@@Base+0x6a3>
  6e73b9:	89 d3                	mov    ebx,edx
  6e73bb:	49 89 c4             	mov    r12,rax
  6e73be:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  6e73c2:	48 89 c7             	mov    rdi,rax
  6e73c5:	e8 0e 4f d6 ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  6e73ca:	4c 89 e0             	mov    rax,r12
  6e73cd:	48 63 d3             	movsxd rdx,ebx
  6e73d0:	48 89 c7             	mov    rdi,rax
  6e73d3:	e8 50 44 d6 ff       	call   44b828 <_Unwind_Resume@plt>
  6e73d8:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  6e73dc:	48 89 c7             	mov    rdi,rax
  6e73df:	e8 f4 4e d6 ff       	call   44c2d8 <_ZNSaIcED1Ev@plt>
  6e73e4:	48 8d 3d f5 a6 0e 02 	lea    rdi,[rip+0x20ea6f5]        # 27d1ae0 <nActiveRegionCount@@Base+0x20840>
  6e73eb:	e8 66 36 fe ff       	call   6caa56 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x74c>
  6e73f0:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6e73f4:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  6e73f8:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6e73fc:	48 89 d6             	mov    rsi,rdx
  6e73ff:	48 89 c7             	mov    rdi,rax
  6e7402:	e8 7b 75 00 00       	call   6ee982 <_ZN12KSubWorldSetD1Ev@@Base+0x7c6c>
  6e7407:	84 c0                	test   al,al
  6e7409:	74 11                	je     6e741c <_ZN12KSubWorldSetD1Ev@@Base+0x706>
  6e740b:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6e740f:	48 89 c7             	mov    rdi,rax
  6e7412:	e8 8d 75 00 00       	call   6ee9a4 <_ZN12KSubWorldSetD1Ev@@Base+0x7c8e>
  6e7417:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6e741a:	eb 05                	jmp    6e7421 <_ZN12KSubWorldSetD1Ev@@Base+0x70b>
  6e741c:	b8 00 00 00 00       	mov    eax,0x0
  6e7421:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  6e7428:	5b                   	pop    rbx
  6e7429:	41 5c                	pop    r12
  6e742b:	41 5d                	pop    r13
  6e742d:	c9                   	leave
  6e742e:	c3                   	ret
  6e742f:	90                   	nop
  6e7430:	55                   	push   rbp
  6e7431:	48 89 e5             	mov    rbp,rsp
  6e7434:	41 54                	push   r12
  6e7436:	53                   	push   rbx
  6e7437:	48 81 ec c0 02 00 00 	sub    rsp,0x2c0
  6e743e:	48 89 bd 48 fd ff ff 	mov    QWORD PTR [rbp-0x2b8],rdi
  6e7445:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e744c:	48 83 c0 10          	add    rax,0x10
  6e7450:	48 89 c7             	mov    rdi,rax
  6e7453:	e8 da 44 d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e7458:	83 f0 01             	xor    eax,0x1
  6e745b:	84 c0                	test   al,al
  6e745d:	74 50                	je     6e74af <_ZN12KSubWorldSetD1Ev@@Base+0x799>
  6e745f:	ba 00 00 00 00       	mov    edx,0x0
  6e7464:	be 00 00 00 00       	mov    esi,0x0
  6e7469:	48 8d 3d 3f a2 ce 00 	lea    rdi,[rip+0xcea23f]        # 13d16af <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa4f>
  6e7470:	e8 b3 f6 86 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6e7475:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e747c:	48 83 c2 10          	add    rdx,0x10
  6e7480:	48 89 c6             	mov    rsi,rax
  6e7483:	48 89 d7             	mov    rdi,rdx
  6e7486:	e8 77 44 d7 ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  6e748b:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7492:	48 83 c0 10          	add    rax,0x10
  6e7496:	48 89 c7             	mov    rdi,rax
  6e7499:	e8 94 44 d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e749e:	83 f0 01             	xor    eax,0x1
  6e74a1:	84 c0                	test   al,al
  6e74a3:	74 0a                	je     6e74af <_ZN12KSubWorldSetD1Ev@@Base+0x799>
  6e74a5:	bb 00 00 00 00       	mov    ebx,0x0
  6e74aa:	e9 9d 07 00 00       	jmp    6e7c4c <_ZN12KSubWorldSetD1Ev@@Base+0xf36>
  6e74af:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e74b3:	48 89 c7             	mov    rdi,rax
  6e74b6:	e8 17 44 d7 ff       	call   45b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>
  6e74bb:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6e74bf:	48 89 c7             	mov    rdi,rax
  6e74c2:	e8 0b 44 d7 ff       	call   45b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>
  6e74c7:	48 8d 9d 60 fe ff ff 	lea    rbx,[rbp-0x1a0]
  6e74ce:	b8 00 00 00 00       	mov    eax,0x0
  6e74d3:	ba 10 00 00 00       	mov    edx,0x10
  6e74d8:	48 89 df             	mov    rdi,rbx
  6e74db:	48 89 d1             	mov    rcx,rdx
  6e74de:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  6e74e1:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6e74e8:	ba 00 00 00 00       	mov    edx,0x0
  6e74ed:	be 00 00 00 00       	mov    esi,0x0
  6e74f2:	48 8d 3d c9 a1 ce 00 	lea    rdi,[rip+0xcea1c9]        # 13d16c2 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa62>
  6e74f9:	e8 2a f6 86 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6e74fe:	48 89 c2             	mov    rdx,rax
  6e7501:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e7505:	48 89 d6             	mov    rsi,rdx
  6e7508:	48 89 c7             	mov    rdi,rax
  6e750b:	e8 f2 43 d7 ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  6e7510:	ba 00 00 00 00       	mov    edx,0x0
  6e7515:	be 00 00 00 00       	mov    esi,0x0
  6e751a:	48 8d 3d b7 a1 ce 00 	lea    rdi,[rip+0xcea1b7]        # 13d16d8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa78>
  6e7521:	e8 02 f6 86 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6e7526:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e752d:	48 81 c2 c0 2c 00 00 	add    rdx,0x2cc0
  6e7534:	48 89 c6             	mov    rsi,rax
  6e7537:	48 89 d7             	mov    rdi,rdx
  6e753a:	e8 c3 43 d7 ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  6e753f:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e7543:	48 89 c7             	mov    rdi,rax
  6e7546:	e8 e7 43 d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e754b:	83 f0 01             	xor    eax,0x1
  6e754e:	84 c0                	test   al,al
  6e7550:	75 1c                	jne    6e756e <_ZN12KSubWorldSetD1Ev@@Base+0x858>
  6e7552:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7559:	48 05 c0 2c 00 00    	add    rax,0x2cc0
  6e755f:	48 89 c7             	mov    rdi,rax
  6e7562:	e8 cb 43 d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e7567:	83 f0 01             	xor    eax,0x1
  6e756a:	84 c0                	test   al,al
  6e756c:	74 07                	je     6e7575 <_ZN12KSubWorldSetD1Ev@@Base+0x85f>
  6e756e:	b8 01 00 00 00       	mov    eax,0x1
  6e7573:	eb 05                	jmp    6e757a <_ZN12KSubWorldSetD1Ev@@Base+0x864>
  6e7575:	b8 00 00 00 00       	mov    eax,0x0
  6e757a:	84 c0                	test   al,al
  6e757c:	74 20                	je     6e759e <_ZN12KSubWorldSetD1Ev@@Base+0x888>
  6e757e:	48 8d 35 7b a1 ce 00 	lea    rsi,[rip+0xcea17b]        # 13d1700 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfaa0>
  6e7585:	bf 06 00 00 01       	mov    edi,0x1000006
  6e758a:	b8 00 00 00 00       	mov    eax,0x0
  6e758f:	e8 08 8d 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e7594:	bb 00 00 00 00       	mov    ebx,0x0
  6e7599:	e9 75 06 00 00       	jmp    6e7c13 <_ZN12KSubWorldSetD1Ev@@Base+0xefd>
  6e759e:	48 8d 35 8b a1 ce 00 	lea    rsi,[rip+0xcea18b]        # 13d1730 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfad0>
  6e75a5:	bf 06 00 00 01       	mov    edi,0x1000006
  6e75aa:	b8 00 00 00 00       	mov    eax,0x0
  6e75af:	e8 e8 8c 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e75b4:	ba 00 00 00 00       	mov    edx,0x0
  6e75b9:	be 00 00 00 00       	mov    esi,0x0
  6e75be:	48 8d 3d 83 a1 ce 00 	lea    rdi,[rip+0xcea183]        # 13d1748 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfae8>
  6e75c5:	e8 5e f5 86 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6e75ca:	48 89 c2             	mov    rdx,rax
  6e75cd:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6e75d1:	48 89 d6             	mov    rsi,rdx
  6e75d4:	48 89 c7             	mov    rdi,rax
  6e75d7:	e8 26 43 d7 ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  6e75dc:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e75e0:	48 89 c7             	mov    rdi,rax
  6e75e3:	e8 62 43 d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e75e8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e75eb:	48 83 c2 50          	add    rdx,0x50
  6e75ef:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e75f2:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e75f9:	48 81 c2 c8 2c 00 00 	add    rdx,0x2cc8
  6e7600:	49 89 d0             	mov    r8,rdx
  6e7603:	b9 01 00 00 00       	mov    ecx,0x1
  6e7608:	48 8d 15 4d a1 ce 00 	lea    rdx,[rip+0xcea14d]        # 13d175c <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfafc>
  6e760f:	48 8d 35 52 a1 ce 00 	lea    rsi,[rip+0xcea152]        # 13d1768 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb08>
  6e7616:	48 89 c7             	mov    rdi,rax
  6e7619:	ff d3                	call   rbx
  6e761b:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7622:	48 05 cc 2c 00 00    	add    rax,0x2ccc
  6e7628:	ba 40 00 00 00       	mov    edx,0x40
  6e762d:	be 00 00 00 00       	mov    esi,0x0
  6e7632:	48 89 c7             	mov    rdi,rax
  6e7635:	e8 2e 3c d6 ff       	call   44b268 <memset@plt>
  6e763a:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e763e:	48 89 c7             	mov    rdi,rax
  6e7641:	e8 04 43 d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e7646:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7649:	48 83 c2 78          	add    rdx,0x78
  6e764d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e7650:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e7657:	48 81 c2 cc 2c 00 00 	add    rdx,0x2ccc
  6e765e:	41 b8 10 00 00 00    	mov    r8d,0x10
  6e7664:	48 89 d1             	mov    rcx,rdx
  6e7667:	48 8d 15 01 a1 ce 00 	lea    rdx,[rip+0xcea101]        # 13d176f <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb0f>
  6e766e:	48 8d 35 f3 a0 ce 00 	lea    rsi,[rip+0xcea0f3]        # 13d1768 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb08>
  6e7675:	48 89 c7             	mov    rdi,rax
  6e7678:	ff d3                	call   rbx
  6e767a:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7681:	8b 80 cc 2c 00 00    	mov    eax,DWORD PTR [rax+0x2ccc]
  6e7687:	85 c0                	test   eax,eax
  6e7689:	7f 11                	jg     6e769c <_ZN12KSubWorldSetD1Ev@@Base+0x986>
  6e768b:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7692:	c7 80 cc 2c 00 00 01 	mov    DWORD PTR [rax+0x2ccc],0x1
  6e7699:	00 00 00 
  6e769c:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e76a3:	8b 80 c8 2c 00 00    	mov    eax,DWORD PTR [rax+0x2cc8]
  6e76a9:	85 c0                	test   eax,eax
  6e76ab:	7e 12                	jle    6e76bf <_ZN12KSubWorldSetD1Ev@@Base+0x9a9>
  6e76ad:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e76b4:	8b 80 c8 2c 00 00    	mov    eax,DWORD PTR [rax+0x2cc8]
  6e76ba:	83 f8 10             	cmp    eax,0x10
  6e76bd:	7e 0a                	jle    6e76c9 <_ZN12KSubWorldSetD1Ev@@Base+0x9b3>
  6e76bf:	bb 00 00 00 00       	mov    ebx,0x0
  6e76c4:	e9 4a 05 00 00       	jmp    6e7c13 <_ZN12KSubWorldSetD1Ev@@Base+0xefd>
  6e76c9:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e76d0:	8b 90 c8 2c 00 00    	mov    edx,DWORD PTR [rax+0x2cc8]
  6e76d6:	48 8d 85 60 fe ff ff 	lea    rax,[rbp-0x1a0]
  6e76dd:	48 8d 35 97 a0 ce 00 	lea    rsi,[rip+0xcea097]        # 13d177b <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb1b>
  6e76e4:	48 89 c7             	mov    rdi,rax
  6e76e7:	b8 00 00 00 00       	mov    eax,0x0
  6e76ec:	e8 c7 48 d6 ff       	call   44bfb8 <sprintf@plt>
  6e76f1:	48 8d 85 60 fe ff ff 	lea    rax,[rbp-0x1a0]
  6e76f8:	ba 00 00 00 00       	mov    edx,0x0
  6e76fd:	be 00 00 00 00       	mov    esi,0x0
  6e7702:	48 89 c7             	mov    rdi,rax
  6e7705:	e8 1e f4 86 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6e770a:	48 89 c2             	mov    rdx,rax
  6e770d:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e7711:	48 89 d6             	mov    rsi,rdx
  6e7714:	48 89 c7             	mov    rdi,rax
  6e7717:	e8 e6 41 d7 ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  6e771c:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e7720:	48 89 c7             	mov    rdi,rax
  6e7723:	e8 0a 42 d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e7728:	83 f0 01             	xor    eax,0x1
  6e772b:	84 c0                	test   al,al
  6e772d:	74 2a                	je     6e7759 <_ZN12KSubWorldSetD1Ev@@Base+0xa43>
  6e772f:	48 8d 85 60 fe ff ff 	lea    rax,[rbp-0x1a0]
  6e7736:	48 89 c2             	mov    rdx,rax
  6e7739:	48 8d 35 51 a0 ce 00 	lea    rsi,[rip+0xcea051]        # 13d1791 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb31>
  6e7740:	bf 04 00 00 01       	mov    edi,0x1000004
  6e7745:	b8 00 00 00 00       	mov    eax,0x0
  6e774a:	e8 4d 8b 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e774f:	bb 00 00 00 00       	mov    ebx,0x0
  6e7754:	e9 ba 04 00 00       	jmp    6e7c13 <_ZN12KSubWorldSetD1Ev@@Base+0xefd>
  6e7759:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7760:	48 05 50 2d 00 00    	add    rax,0x2d50
  6e7766:	ba 02 00 00 00       	mov    edx,0x2
  6e776b:	be 00 00 00 00       	mov    esi,0x0
  6e7770:	48 89 c7             	mov    rdi,rax
  6e7773:	e8 f0 3a d6 ff       	call   44b268 <memset@plt>
  6e7778:	c7 45 d8 06 00 00 00 	mov    DWORD PTR [rbp-0x28],0x6
  6e777f:	48 8d 85 60 fe ff ff 	lea    rax,[rbp-0x1a0]
  6e7786:	ba 01 00 00 00       	mov    edx,0x1
  6e778b:	48 8d 35 11 9f ce 00 	lea    rsi,[rip+0xce9f11]        # 13d16a3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa43>
  6e7792:	48 89 c7             	mov    rdi,rax
  6e7795:	e8 2e 48 d6 ff       	call   44bfc8 <memcpy@plt>
  6e779a:	e9 d8 03 00 00       	jmp    6e7b77 <_ZN12KSubWorldSetD1Ev@@Base+0xe61>
  6e779f:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6e77a6:	eb 14                	jmp    6e77bc <_ZN12KSubWorldSetD1Ev@@Base+0xaa6>
  6e77a8:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6e77ab:	48 98                	cdqe
  6e77ad:	c7 84 85 e0 fe ff ff 	mov    DWORD PTR [rbp+rax*4-0x120],0xffffffff
  6e77b4:	ff ff ff ff 
  6e77b8:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6e77bc:	83 7d d4 0f          	cmp    DWORD PTR [rbp-0x2c],0xf
  6e77c0:	0f 9e c0             	setle  al
  6e77c3:	84 c0                	test   al,al
  6e77c5:	75 e1                	jne    6e77a8 <_ZN12KSubWorldSetD1Ev@@Base+0xa92>
  6e77c7:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e77cb:	48 89 c7             	mov    rdi,rax
  6e77ce:	e8 77 41 d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e77d3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e77d6:	48 83 c2 78          	add    rdx,0x78
  6e77da:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e77dd:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e77e4:	8b b2 c8 2c 00 00    	mov    esi,DWORD PTR [rdx+0x2cc8]
  6e77ea:	48 8d 8d e0 fe ff ff 	lea    rcx,[rbp-0x120]
  6e77f1:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6e77f8:	41 89 f0             	mov    r8d,esi
  6e77fb:	48 8d 35 a2 9f ce 00 	lea    rsi,[rip+0xce9fa2]        # 13d17a4 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb44>
  6e7802:	48 89 c7             	mov    rdi,rax
  6e7805:	ff d3                	call   rbx
  6e7807:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6e780a:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6e7811:	e9 37 03 00 00       	jmp    6e7b4d <_ZN12KSubWorldSetD1Ev@@Base+0xe37>
  6e7816:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6e781d:	eb 2c                	jmp    6e784b <_ZN12KSubWorldSetD1Ev@@Base+0xb35>
  6e781f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6e7822:	48 98                	cdqe
  6e7824:	8b 94 85 e0 fe ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x120]
  6e782b:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  6e782e:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7835:	48 63 c9             	movsxd rcx,ecx
  6e7838:	48 81 c1 30 0b 00 00 	add    rcx,0xb30
  6e783f:	8b 44 88 0c          	mov    eax,DWORD PTR [rax+rcx*4+0xc]
  6e7843:	39 c2                	cmp    edx,eax
  6e7845:	74 11                	je     6e7858 <_ZN12KSubWorldSetD1Ev@@Base+0xb42>
  6e7847:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6e784b:	83 7d e0 0f          	cmp    DWORD PTR [rbp-0x20],0xf
  6e784f:	0f 9e c0             	setle  al
  6e7852:	84 c0                	test   al,al
  6e7854:	75 c9                	jne    6e781f <_ZN12KSubWorldSetD1Ev@@Base+0xb09>
  6e7856:	eb 01                	jmp    6e7859 <_ZN12KSubWorldSetD1Ev@@Base+0xb43>
  6e7858:	90                   	nop
  6e7859:	83 7d e0 0f          	cmp    DWORD PTR [rbp-0x20],0xf
  6e785d:	0f 8f e5 02 00 00    	jg     6e7b48 <_ZN12KSubWorldSetD1Ev@@Base+0xe32>
  6e7863:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6e786a:	48 8d 35 3d 9f ce 00 	lea    rsi,[rip+0xce9f3d]        # 13d17ae <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb4e>
  6e7871:	48 89 c7             	mov    rdi,rax
  6e7874:	e8 6f 3c d6 ff       	call   44b4e8 <strstr@plt>
  6e7879:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6e787d:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6e7884:	48 39 45 e8          	cmp    QWORD PTR [rbp-0x18],rax
  6e7888:	74 2a                	je     6e78b4 <_ZN12KSubWorldSetD1Ev@@Base+0xb9e>
  6e788a:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7891:	8b 80 c8 2c 00 00    	mov    eax,DWORD PTR [rax+0x2cc8]
  6e7897:	89 c2                	mov    edx,eax
  6e7899:	48 8d 35 18 9f ce 00 	lea    rsi,[rip+0xce9f18]        # 13d17b8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb58>
  6e78a0:	bf 04 00 00 01       	mov    edi,0x1000004
  6e78a5:	b8 00 00 00 00       	mov    eax,0x0
  6e78aa:	e8 ed 89 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e78af:	e9 95 02 00 00       	jmp    6e7b49 <_ZN12KSubWorldSetD1Ev@@Base+0xe33>
  6e78b4:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6e78b7:	48 63 d0             	movsxd rdx,eax
  6e78ba:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6e78c1:	48 01 d0             	add    rax,rdx
  6e78c4:	48 89 c7             	mov    rdi,rax
  6e78c7:	e8 cc 39 d6 ff       	call   44b298 <atoi@plt>
  6e78cc:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  6e78d2:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6e78d8:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6e78df:	48 8d 35 fd 9e ce 00 	lea    rsi,[rip+0xce9efd]        # 13d17e3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb83>
  6e78e6:	48 89 c7             	mov    rdi,rax
  6e78e9:	b8 00 00 00 00       	mov    eax,0x0
  6e78ee:	e8 c5 46 d6 ff       	call   44bfb8 <sprintf@plt>
  6e78f3:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e78fa:	48 83 c0 10          	add    rax,0x10
  6e78fe:	48 89 c7             	mov    rdi,rax
  6e7901:	e8 44 40 d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e7906:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7909:	48 83 c2 48          	add    rdx,0x48
  6e790d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e7910:	48 8d 8d 50 fd ff ff 	lea    rcx,[rbp-0x2b0]
  6e7917:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6e791e:	41 b9 03 01 00 00    	mov    r9d,0x103
  6e7924:	49 89 c8             	mov    r8,rcx
  6e7927:	48 8d 0d 75 9d ce 00 	lea    rcx,[rip+0xce9d75]        # 13d16a3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa43>
  6e792e:	48 8d 35 6f 9d ce 00 	lea    rsi,[rip+0xce9d6f]        # 13d16a4 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa44>
  6e7935:	48 89 c7             	mov    rdi,rax
  6e7938:	ff d3                	call   rbx
  6e793a:	c6 85 53 fe ff ff 00 	mov    BYTE PTR [rbp-0x1ad],0x0
  6e7941:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7948:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e794b:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6e794e:	48 98                	cdqe
  6e7950:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7957:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6e795b:	48 8d 95 50 fd ff ff 	lea    rdx,[rbp-0x2b0]
  6e7962:	48 89 d6             	mov    rsi,rdx
  6e7965:	48 89 c7             	mov    rdi,rax
  6e7968:	e8 db 3e d6 ff       	call   44b848 <_ZNSsaSEPKc@plt>
  6e796d:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7974:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7977:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6e797a:	48 98                	cdqe
  6e797c:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7983:	48 01 c2             	add    rdx,rax
  6e7986:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6e7989:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  6e798c:	8b 9d 6c ff ff ff    	mov    ebx,DWORD PTR [rbp-0x94]
  6e7992:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7999:	48 83 c0 10          	add    rax,0x10
  6e799d:	48 89 c7             	mov    rdi,rax
  6e79a0:	e8 c7 70 00 00       	call   6eea6c <_ZN12KSubWorldSetD1Ev@@Base+0x7d56>
  6e79a5:	48 8b 95 48 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2b8]
  6e79ac:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6e79af:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6e79b2:	48 63 d2             	movsxd rdx,edx
  6e79b5:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  6e79bc:	48 01 d1             	add    rcx,rdx
  6e79bf:	89 da                	mov    edx,ebx
  6e79c1:	48 89 c6             	mov    rsi,rax
  6e79c4:	48 89 cf             	mov    rdi,rcx
  6e79c7:	e8 da 2b ff ff       	call   6da5a6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1029c>
  6e79cc:	85 c0                	test   eax,eax
  6e79ce:	0f 94 c0             	sete   al
  6e79d1:	84 c0                	test   al,al
  6e79d3:	74 23                	je     6e79f8 <_ZN12KSubWorldSetD1Ev@@Base+0xce2>
  6e79d5:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  6e79db:	89 c2                	mov    edx,eax
  6e79dd:	48 8d 35 07 9e ce 00 	lea    rsi,[rip+0xce9e07]        # 13d17eb <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb8b>
  6e79e4:	bf 03 00 00 01       	mov    edi,0x1000003
  6e79e9:	b8 00 00 00 00       	mov    eax,0x0
  6e79ee:	e8 a9 88 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e79f3:	e9 51 01 00 00       	jmp    6e7b49 <_ZN12KSubWorldSetD1Ev@@Base+0xe33>
  6e79f8:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6e79fc:	48 89 c7             	mov    rdi,rax
  6e79ff:	e8 2e 3f d7 ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  6e7a04:	84 c0                	test   al,al
  6e7a06:	0f 84 36 01 00 00    	je     6e7b42 <_ZN12KSubWorldSetD1Ev@@Base+0xe2c>
  6e7a0c:	8b 95 6c ff ff ff    	mov    edx,DWORD PTR [rbp-0x94]
  6e7a12:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6e7a19:	48 8d 35 80 9c ce 00 	lea    rsi,[rip+0xce9c80]        # 13d16a0 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfa40>
  6e7a20:	48 89 c7             	mov    rdi,rax
  6e7a23:	b8 00 00 00 00       	mov    eax,0x0
  6e7a28:	e8 8b 45 d6 ff       	call   44bfb8 <sprintf@plt>
  6e7a2d:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6e7a34:	ba 02 00 00 00       	mov    edx,0x2
  6e7a39:	be 00 00 00 00       	mov    esi,0x0
  6e7a3e:	48 89 c7             	mov    rdi,rax
  6e7a41:	e8 22 38 d6 ff       	call   44b268 <memset@plt>
  6e7a46:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6e7a4a:	48 89 c7             	mov    rdi,rax
  6e7a4d:	e8 f8 3e d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e7a52:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7a55:	48 83 c2 50          	add    rdx,0x50
  6e7a59:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e7a5c:	48 8d 95 7c ff ff ff 	lea    rdx,[rbp-0x84]
  6e7a63:	48 8d b5 20 ff ff ff 	lea    rsi,[rbp-0xe0]
  6e7a6a:	49 89 d0             	mov    r8,rdx
  6e7a6d:	b9 00 00 00 00       	mov    ecx,0x0
  6e7a72:	48 8d 15 87 9d ce 00 	lea    rdx,[rip+0xce9d87]        # 13d1800 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfba0>
  6e7a79:	48 89 c7             	mov    rdi,rax
  6e7a7c:	ff d3                	call   rbx
  6e7a7e:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  6e7a84:	88 85 70 ff ff ff    	mov    BYTE PTR [rbp-0x90],al
  6e7a8a:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6e7a8e:	48 89 c7             	mov    rdi,rax
  6e7a91:	e8 b4 3e d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e7a96:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7a99:	48 83 c2 50          	add    rdx,0x50
  6e7a9d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e7aa0:	48 8d 95 7c ff ff ff 	lea    rdx,[rbp-0x84]
  6e7aa7:	48 8d b5 20 ff ff ff 	lea    rsi,[rbp-0xe0]
  6e7aae:	49 89 d0             	mov    r8,rdx
  6e7ab1:	b9 00 00 00 00       	mov    ecx,0x0
  6e7ab6:	48 8d 15 4e 9d ce 00 	lea    rdx,[rip+0xce9d4e]        # 13d180b <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfbab>
  6e7abd:	48 89 c7             	mov    rdi,rax
  6e7ac0:	ff d3                	call   rbx
  6e7ac2:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  6e7ac8:	88 85 71 ff ff ff    	mov    BYTE PTR [rbp-0x8f],al
  6e7ace:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  6e7ad5:	48 8d 8d 6c ff ff ff 	lea    rcx,[rbp-0x94]
  6e7adc:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6e7ae0:	48 89 ce             	mov    rsi,rcx
  6e7ae3:	48 89 c7             	mov    rdi,rax
  6e7ae6:	e8 93 6f 00 00       	call   6eea7e <_ZN12KSubWorldSetD1Ev@@Base+0x7d68>
  6e7aeb:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6e7aef:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6e7af3:	48 89 d6             	mov    rsi,rdx
  6e7af6:	48 89 c7             	mov    rdi,rax
  6e7af9:	e8 ae 6f 00 00       	call   6eeaac <_ZN12KSubWorldSetD1Ev@@Base+0x7d96>
  6e7afe:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  6e7b05:	48 8d 90 20 2d 00 00 	lea    rdx,[rax+0x2d20]
  6e7b0c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6e7b10:	48 89 c6             	mov    rsi,rax
  6e7b13:	48 89 d7             	mov    rdi,rdx
  6e7b16:	e8 bb 6f 00 00       	call   6eead6 <_ZN12KSubWorldSetD1Ev@@Base+0x7dc0>
  6e7b1b:	48 89 c1             	mov    rcx,rax
  6e7b1e:	89 d0                	mov    eax,edx
  6e7b20:	48 89 8d 30 fd ff ff 	mov    QWORD PTR [rbp-0x2d0],rcx
  6e7b27:	89 85 38 fd ff ff    	mov    DWORD PTR [rbp-0x2c8],eax
  6e7b2d:	48 8b 85 30 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d0]
  6e7b34:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6e7b38:	0f b6 85 38 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2c8]
  6e7b3f:	88 45 a8             	mov    BYTE PTR [rbp-0x58],al
  6e7b42:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  6e7b46:	eb 16                	jmp    6e7b5e <_ZN12KSubWorldSetD1Ev@@Base+0xe48>
  6e7b48:	90                   	nop
  6e7b49:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6e7b4d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6e7b50:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6e7b53:	0f 9c c0             	setl   al
  6e7b56:	84 c0                	test   al,al
  6e7b58:	0f 85 b8 fc ff ff    	jne    6e7816 <_ZN12KSubWorldSetD1Ev@@Base+0xb00>
  6e7b5e:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6e7b65:	48 8d 85 60 fe ff ff 	lea    rax,[rbp-0x1a0]
  6e7b6c:	48 89 d6             	mov    rsi,rdx
  6e7b6f:	48 89 c7             	mov    rdi,rax
  6e7b72:	e8 71 38 d6 ff       	call   44b3e8 <strcpy@plt>
  6e7b77:	48 8d 45 90          	lea    rax,[rbp-0x70]
  6e7b7b:	48 89 c7             	mov    rdi,rax
  6e7b7e:	e8 c7 3d d7 ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  6e7b83:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7b86:	48 83 c2 20          	add    rdx,0x20
  6e7b8a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6e7b8d:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  6e7b94:	48 8d 95 60 fe ff ff 	lea    rdx,[rbp-0x1a0]
  6e7b9b:	48 8d 35 02 9c ce 00 	lea    rsi,[rip+0xce9c02]        # 13d17a4 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfb44>
  6e7ba2:	48 89 c7             	mov    rdi,rax
  6e7ba5:	ff d3                	call   rbx
  6e7ba7:	85 c0                	test   eax,eax
  6e7ba9:	74 15                	je     6e7bc0 <_ZN12KSubWorldSetD1Ev@@Base+0xeaa>
  6e7bab:	48 8b 05 9e 36 7a 01 	mov    rax,QWORD PTR [rip+0x17a369e]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7bb2:	8b 00                	mov    eax,DWORD PTR [rax]
  6e7bb4:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6e7bb7:	7e 07                	jle    6e7bc0 <_ZN12KSubWorldSetD1Ev@@Base+0xeaa>
  6e7bb9:	b8 01 00 00 00       	mov    eax,0x1
  6e7bbe:	eb 05                	jmp    6e7bc5 <_ZN12KSubWorldSetD1Ev@@Base+0xeaf>
  6e7bc0:	b8 00 00 00 00       	mov    eax,0x0
  6e7bc5:	84 c0                	test   al,al
  6e7bc7:	0f 85 d2 fb ff ff    	jne    6e779f <_ZN12KSubWorldSetD1Ev@@Base+0xa89>
  6e7bcd:	48 8b 05 7c 36 7a 01 	mov    rax,QWORD PTR [rip+0x17a367c]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7bd4:	8b 10                	mov    edx,DWORD PTR [rax]
  6e7bd6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6e7bd9:	89 d1                	mov    ecx,edx
  6e7bdb:	89 c2                	mov    edx,eax
  6e7bdd:	48 8d 35 39 9c ce 00 	lea    rsi,[rip+0xce9c39]        # 13d181d <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfbbd>
  6e7be4:	bf 06 00 00 01       	mov    edi,0x1000006
  6e7be9:	b8 00 00 00 00       	mov    eax,0x0
  6e7bee:	e8 a9 86 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e7bf3:	bb 01 00 00 00       	mov    ebx,0x1
  6e7bf8:	eb 19                	jmp    6e7c13 <_ZN12KSubWorldSetD1Ev@@Base+0xefd>
  6e7bfa:	89 d3                	mov    ebx,edx
  6e7bfc:	49 89 c4             	mov    r12,rax
  6e7bff:	48                   	rex.W
