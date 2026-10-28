
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e2525c:
  e2525c:	55                   	push   rbp
  e2525d:	48 89 e5             	mov    rbp,rsp
  e25260:	53                   	push   rbx
  e25261:	48 81 ec c8 00 00 00 	sub    rsp,0xc8
  e25268:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  e2526f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25276:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  e25279:	3d 13 01 00 00       	cmp    eax,0x113
  e2527e:	7e 0a                	jle    e2528a
  e25280:	b8 00 00 00 00       	mov    eax,0x0
  e25285:	e9 01 0b 00 00       	jmp    e25d8b
  e2528a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25291:	0f b6 40 16          	movzx  eax,BYTE PTR [rax+0x16]
  e25295:	84 c0                	test   al,al
  e25297:	74 0f                	je     e252a8
  e25299:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e252a0:	0f b6 40 17          	movzx  eax,BYTE PTR [rax+0x17]
  e252a4:	84 c0                	test   al,al
  e252a6:	75 0a                	jne    e252b2
  e252a8:	b8 00 00 00 00       	mov    eax,0x0
  e252ad:	e9 d9 0a 00 00       	jmp    e25d8b
  e252b2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e252b9:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e252bc:	48 8b 05 05 92 06 01 	mov    rax,QWORD PTR [rip+0x1069205]        # 1e8e4c8
  e252c3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e252ca:	89 d6                	mov    esi,edx
  e252cc:	48 89 c7             	mov    rdi,rax
  e252cf:	e8 5a 61 69 ff       	call   4bb42e
  e252d4:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  e252d8:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  e252dd:	75 0a                	jne    e252e9
  e252df:	b8 00 00 00 00       	mov    eax,0x0
  e252e4:	e9 a2 0a 00 00       	jmp    e25d8b
  e252e9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e252f0:	0f b6 80 b9 00 00 00 	movzx  eax,BYTE PTR [rax+0xb9]
  e252f7:	83 f0 01             	xor    eax,0x1
  e252fa:	84 c0                	test   al,al
  e252fc:	74 4e                	je     e2534c
  e252fe:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25305:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  e2530b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25312:	89 90 bc 00 00 00    	mov    DWORD PTR [rax+0xbc],edx
  e25318:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2531f:	8b 90 94 00 00 00    	mov    edx,DWORD PTR [rax+0x94]
  e25325:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2532c:	89 90 c0 00 00 00    	mov    DWORD PTR [rax+0xc0],edx
  e25332:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25339:	8b 90 98 00 00 00    	mov    edx,DWORD PTR [rax+0x98]
  e2533f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25346:	89 90 c4 00 00 00    	mov    DWORD PTR [rax+0xc4],edx
  e2534c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25353:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25357:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2535a:	48 83 c0 18          	add    rax,0x18
  e2535e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25361:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  e25368:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e2536c:	0f be d2             	movsx  edx,dl
  e2536f:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  e25376:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e2537a:	be 01 00 00 00       	mov    esi,0x1
  e2537f:	48 89 cf             	mov    rdi,rcx
  e25382:	ff d0                	call   rax
  e25384:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  e25387:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  e2538a:	25 3e 20 0e 00       	and    eax,0xe203e
  e2538f:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  e25392:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  e25395:	83 e0 04             	and    eax,0x4
  e25398:	85 c0                	test   eax,eax
  e2539a:	74 07                	je     e253a3
  e2539c:	81 4d 98 00 06 00 00 	or     DWORD PTR [rbp-0x68],0x600
  e253a3:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  e253aa:	00 
  e253ab:	c7 45 84 00 00 00 00 	mov    DWORD PTR [rbp-0x7c],0x0
  e253b2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e253b9:	0f b6 40 16          	movzx  eax,BYTE PTR [rax+0x16]
  e253bd:	0f b6 c0             	movzx  eax,al
  e253c0:	f7 d8                	neg    eax
  e253c2:	89 c2                	mov    edx,eax
  e253c4:	c1 ea 1f             	shr    edx,0x1f
  e253c7:	8d 04 02             	lea    eax,[rdx+rax*1]
  e253ca:	d1 f8                	sar    eax,1
  e253cc:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  e253cf:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e253d6:	0f b6 40 16          	movzx  eax,BYTE PTR [rax+0x16]
  e253da:	0f b6 d0             	movzx  edx,al
  e253dd:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e253e4:	0f b6 40 16          	movzx  eax,BYTE PTR [rax+0x16]
  e253e8:	0f b6 c0             	movzx  eax,al
  e253eb:	83 e0 01             	and    eax,0x1
  e253ee:	8d 04 02             	lea    eax,[rdx+rax*1]
  e253f1:	89 c2                	mov    edx,eax
  e253f3:	c1 ea 1f             	shr    edx,0x1f
  e253f6:	8d 04 02             	lea    eax,[rdx+rax*1]
  e253f9:	d1 f8                	sar    eax,1
  e253fb:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  e253fe:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25405:	0f b6 40 17          	movzx  eax,BYTE PTR [rax+0x17]
  e25409:	0f b6 c0             	movzx  eax,al
  e2540c:	f7 d8                	neg    eax
  e2540e:	89 c2                	mov    edx,eax
  e25410:	c1 ea 1f             	shr    edx,0x1f
  e25413:	8d 04 02             	lea    eax,[rdx+rax*1]
  e25416:	d1 f8                	sar    eax,1
  e25418:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  e2541b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25422:	0f b6 40 17          	movzx  eax,BYTE PTR [rax+0x17]
  e25426:	0f b6 d0             	movzx  edx,al
  e25429:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25430:	0f b6 40 17          	movzx  eax,BYTE PTR [rax+0x17]
  e25434:	0f b6 c0             	movzx  eax,al
  e25437:	83 e0 01             	and    eax,0x1
  e2543a:	8d 04 02             	lea    eax,[rdx+rax*1]
  e2543d:	89 c2                	mov    edx,eax
  e2543f:	c1 ea 1f             	shr    edx,0x1f
  e25442:	8d 04 02             	lea    eax,[rdx+rax*1]
  e25445:	d1 f8                	sar    eax,1
  e25447:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  e2544a:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  e2544d:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  e25450:	e9 20 09 00 00       	jmp    e25d75
  e25455:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  e25458:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  e2545b:	e9 00 09 00 00       	jmp    e25d60
  e25460:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25467:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e2546d:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  e25470:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25477:	8b 80 94 00 00 00    	mov    eax,DWORD PTR [rax+0x94]
  e2547d:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  e25480:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25487:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e2548d:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  e25490:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25497:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e2549b:	84 c0                	test   al,al
  e2549d:	75 0b                	jne    e254aa
  e2549f:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e254a2:	01 45 a0             	add    DWORD PTR [rbp-0x60],eax
  e254a5:	e9 dd 00 00 00       	jmp    e25587
  e254aa:	f3 0f 2a 45 c0       	cvtsi2ss xmm0,DWORD PTR [rbp-0x40]
  e254af:	f3 0f 11 85 50 ff ff 	movss  DWORD PTR [rbp-0xb0],xmm0
  e254b6:	ff 
  e254b7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e254be:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e254c2:	0f be c0             	movsx  eax,al
  e254c5:	be 40 00 00 00       	mov    esi,0x40
  e254ca:	89 c7                	mov    edi,eax
  e254cc:	e8 ad 23 7b ff       	call   5d787e
  e254d1:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  e254d5:	f3 0f 10 0d c3 50 72 	movss  xmm1,DWORD PTR [rip+0x7250c3]        # 154a5a0
  e254dc:	00 
  e254dd:	f3 0f 5e c1          	divss  xmm0,xmm1
  e254e1:	f3 0f 10 8d 50 ff ff 	movss  xmm1,DWORD PTR [rbp-0xb0]
  e254e8:	ff 
  e254e9:	f3 0f 59 c8          	mulss  xmm1,xmm0
  e254ed:	f3 0f 11 8d 54 ff ff 	movss  DWORD PTR [rbp-0xac],xmm1
  e254f4:	ff 
  e254f5:	f3 0f 2a 45 c4       	cvtsi2ss xmm0,DWORD PTR [rbp-0x3c]
  e254fa:	f3 0f 11 85 58 ff ff 	movss  DWORD PTR [rbp-0xa8],xmm0
  e25501:	ff 
  e25502:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25509:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e2550d:	0f be c0             	movsx  eax,al
  e25510:	be 40 00 00 00       	mov    esi,0x40
  e25515:	89 c7                	mov    edi,eax
  e25517:	e8 38 23 7b ff       	call   5d7854
  e2551c:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  e25520:	f3 0f 10 0d 78 50 72 	movss  xmm1,DWORD PTR [rip+0x725078]        # 154a5a0
  e25527:	00 
  e25528:	f3 0f 5e c1          	divss  xmm0,xmm1
  e2552c:	f3 0f 59 85 58 ff ff 	mulss  xmm0,DWORD PTR [rbp-0xa8]
  e25533:	ff 
  e25534:	f3 0f 58 85 54 ff ff 	addss  xmm0,DWORD PTR [rbp-0xac]
  e2553b:	ff 
  e2553c:	f3 0f 2c c0          	cvttss2si eax,xmm0
  e25540:	01 45 a0             	add    DWORD PTR [rbp-0x60],eax
  e25543:	eb 42                	jmp    e25587
  e25545:	48 8b 05 1c 8a 06 01 	mov    rax,QWORD PTR [rip+0x1068a1c]        # 1e8df68
  e2554c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e2554f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25556:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e25559:	48 98                	cdqe
  e2555b:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e25562:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e25566:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e2556a:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e2556d:	48 98                	cdqe
  e2556f:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e25576:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e2557a:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  e25580:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  e25583:	83 45 a0 10          	add    DWORD PTR [rbp-0x60],0x10
  e25587:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  e2558b:	79 0d                	jns    e2559a
  e2558d:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e25591:	78 07                	js     e2559a
  e25593:	b8 01 00 00 00       	mov    eax,0x1
  e25598:	eb 05                	jmp    e2559f
  e2559a:	b8 00 00 00 00       	mov    eax,0x0
  e2559f:	84 c0                	test   al,al
  e255a1:	75 a2                	jne    e25545
  e255a3:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e255a7:	79 47                	jns    e255f0
  e255a9:	e9 ae 07 00 00       	jmp    e25d5c
  e255ae:	48 8b 05 b3 89 06 01 	mov    rax,QWORD PTR [rip+0x10689b3]        # 1e8df68
  e255b5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e255b8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e255bf:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e255c2:	48 98                	cdqe
  e255c4:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e255cb:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e255cf:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e255d3:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e255d6:	48 98                	cdqe
  e255d8:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e255df:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e255e3:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  e255e9:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  e255ec:	83 6d a0 10          	sub    DWORD PTR [rbp-0x60],0x10
  e255f0:	83 7d a0 0f          	cmp    DWORD PTR [rbp-0x60],0xf
  e255f4:	7e 0d                	jle    e25603
  e255f6:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e255fa:	78 07                	js     e25603
  e255fc:	b8 01 00 00 00       	mov    eax,0x1
  e25601:	eb 05                	jmp    e25608
  e25603:	b8 00 00 00 00       	mov    eax,0x0
  e25608:	84 c0                	test   al,al
  e2560a:	75 a2                	jne    e255ae
  e2560c:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e25610:	0f 88 30 07 00 00    	js     e25d46
  e25616:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2561d:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e25621:	84 c0                	test   al,al
  e25623:	75 0b                	jne    e25630
  e25625:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e25628:	01 45 a4             	add    DWORD PTR [rbp-0x5c],eax
  e2562b:	e9 dd 00 00 00       	jmp    e2570d
  e25630:	f3 0f 2a 4d c4       	cvtsi2ss xmm1,DWORD PTR [rbp-0x3c]
  e25635:	f3 0f 11 8d 5c ff ff 	movss  DWORD PTR [rbp-0xa4],xmm1
  e2563c:	ff 
  e2563d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25644:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e25648:	0f be c0             	movsx  eax,al
  e2564b:	be 40 00 00 00       	mov    esi,0x40
  e25650:	89 c7                	mov    edi,eax
  e25652:	e8 27 22 7b ff       	call   5d787e
  e25657:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  e2565b:	f3 0f 10 0d 3d 4f 72 	movss  xmm1,DWORD PTR [rip+0x724f3d]        # 154a5a0
  e25662:	00 
  e25663:	f3 0f 5e c1          	divss  xmm0,xmm1
  e25667:	f3 0f 10 8d 5c ff ff 	movss  xmm1,DWORD PTR [rbp-0xa4]
  e2566e:	ff 
  e2566f:	f3 0f 59 c8          	mulss  xmm1,xmm0
  e25673:	f3 0f 11 8d 60 ff ff 	movss  DWORD PTR [rbp-0xa0],xmm1
  e2567a:	ff 
  e2567b:	f3 0f 2a 45 c0       	cvtsi2ss xmm0,DWORD PTR [rbp-0x40]
  e25680:	f3 0f 11 85 64 ff ff 	movss  DWORD PTR [rbp-0x9c],xmm0
  e25687:	ff 
  e25688:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e2568f:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e25693:	0f be c0             	movsx  eax,al
  e25696:	be 40 00 00 00       	mov    esi,0x40
  e2569b:	89 c7                	mov    edi,eax
  e2569d:	e8 b2 21 7b ff       	call   5d7854
  e256a2:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  e256a6:	f3 0f 10 0d f6 4e 72 	movss  xmm1,DWORD PTR [rip+0x724ef6]        # 154a5a4
  e256ad:	00 
  e256ae:	f3 0f 5e c1          	divss  xmm0,xmm1
  e256b2:	f3 0f 59 85 64 ff ff 	mulss  xmm0,DWORD PTR [rbp-0x9c]
  e256b9:	ff 
  e256ba:	f3 0f 58 85 60 ff ff 	addss  xmm0,DWORD PTR [rbp-0xa0]
  e256c1:	ff 
  e256c2:	f3 0f 2c c0          	cvttss2si eax,xmm0
  e256c6:	01 45 a4             	add    DWORD PTR [rbp-0x5c],eax
  e256c9:	eb 42                	jmp    e2570d
  e256cb:	48 8b 05 96 88 06 01 	mov    rax,QWORD PTR [rip+0x1068896]        # 1e8df68
  e256d2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e256d5:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e256dc:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e256df:	48 98                	cdqe
  e256e1:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e256e8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e256ec:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e256f0:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e256f3:	48 98                	cdqe
  e256f5:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e256fc:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e25700:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  e25706:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  e25709:	83 45 a4 20          	add    DWORD PTR [rbp-0x5c],0x20
  e2570d:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  e25711:	79 0d                	jns    e25720
  e25713:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e25717:	78 07                	js     e25720
  e25719:	b8 01 00 00 00       	mov    eax,0x1
  e2571e:	eb 05                	jmp    e25725
  e25720:	b8 00 00 00 00       	mov    eax,0x0
  e25725:	84 c0                	test   al,al
  e25727:	75 a2                	jne    e256cb
  e25729:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e2572d:	79 47                	jns    e25776
  e2572f:	e9 28 06 00 00       	jmp    e25d5c
  e25734:	48 8b 05 2d 88 06 01 	mov    rax,QWORD PTR [rip+0x106882d]        # 1e8df68
  e2573b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e2573e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25745:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e25748:	48 98                	cdqe
  e2574a:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e25751:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e25755:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e25759:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e2575c:	48 98                	cdqe
  e2575e:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e25765:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e25769:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  e2576f:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  e25772:	83 6d a4 20          	sub    DWORD PTR [rbp-0x5c],0x20
  e25776:	83 7d a4 1f          	cmp    DWORD PTR [rbp-0x5c],0x1f
  e2577a:	7e 0d                	jle    e25789
  e2577c:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e25780:	78 07                	js     e25789
  e25782:	b8 01 00 00 00       	mov    eax,0x1
  e25787:	eb 05                	jmp    e2578e
  e25789:	b8 00 00 00 00       	mov    eax,0x0
  e2578e:	84 c0                	test   al,al
  e25790:	75 a2                	jne    e25734
  e25792:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  e25796:	0f 88 ad 05 00 00    	js     e25d49
  e2579c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  e257a0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e257a6:	83 f8 04             	cmp    eax,0x4
  e257a9:	0f 95 c0             	setne  al
  e257ac:	0f b6 d8             	movzx  ebx,al
  e257af:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  e257b2:	83 e0 10             	and    eax,0x10
  e257b5:	85 c0                	test   eax,eax
  e257b7:	75 0a                	jne    e257c3
  e257b9:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  e257bc:	83 e0 20             	and    eax,0x20
  e257bf:	85 c0                	test   eax,eax
  e257c1:	74 07                	je     e257ca
  e257c3:	b8 01 00 00 00       	mov    eax,0x1
  e257c8:	eb 05                	jmp    e257cf
  e257ca:	b8 00 00 00 00       	mov    eax,0x0
  e257cf:	44 0f b6 c8          	movzx  r9d,al
  e257d3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e257da:	8b 48 4c             	mov    ecx,DWORD PTR [rax+0x4c]
  e257dd:	48 8b 05 84 87 06 01 	mov    rax,QWORD PTR [rip+0x1068784]        # 1e8df68
  e257e4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e257e7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e257ee:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e257f1:	48 98                	cdqe
  e257f3:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e257fa:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e257fe:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e25802:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  e25805:	48 98                	cdqe
  e25807:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e2580e:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  e25812:	44 8b 45 98          	mov    r8d,DWORD PTR [rbp-0x68]
  e25816:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  e25819:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  e2581c:	48 8d 75 84          	lea    rsi,[rbp-0x7c]
  e25820:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
  e25825:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  e2582c:	00 
  e2582d:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  e25830:	89 c6                	mov    esi,eax
  e25832:	e8 73 ca 8a ff       	call   6d22aa
  e25837:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  e2583b:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  e25840:	0f 84 16 05 00 00    	je     e25d5c
  e25846:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2584a:	be 0f 00 00 00       	mov    esi,0xf
  e2584f:	48 89 c7             	mov    rdi,rax
  e25852:	e8 af f0 6a ff       	call   4d4906
  e25857:	85 c0                	test   eax,eax
  e25859:	0f 95 c0             	setne  al
  e2585c:	84 c0                	test   al,al
  e2585e:	0f 85 e8 04 00 00    	jne    e25d4c
  e25864:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25868:	48 05 c0 01 00 00    	add    rax,0x1c0
  e2586e:	be c1 00 00 00       	mov    esi,0xc1
  e25873:	48 89 c7             	mov    rdi,rax
  e25876:	e8 bf ef 6a ff       	call   4d483a
  e2587b:	83 e0 04             	and    eax,0x4
  e2587e:	85 c0                	test   eax,eax
  e25880:	0f 95 c0             	setne  al
  e25883:	84 c0                	test   al,al
  e25885:	0f 85 c4 04 00 00    	jne    e25d4f
  e2588b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2588f:	48 05 c0 01 00 00    	add    rax,0x1c0
  e25895:	be c2 00 00 00       	mov    esi,0xc2
  e2589a:	48 89 c7             	mov    rdi,rax
  e2589d:	e8 98 ef 6a ff       	call   4d483a
  e258a2:	83 e0 01             	and    eax,0x1
  e258a5:	84 c0                	test   al,al
  e258a7:	0f 84 a4 00 00 00    	je     e25951
  e258ad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e258b1:	48 89 c7             	mov    rdi,rax
  e258b4:	e8 3f 1c 7b ff       	call   5d74f8
  e258b9:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e258bd:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e258c2:	74 28                	je     e258ec
  e258c4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e258c8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e258cb:	48 83 c0 10          	add    rax,0x10
  e258cf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e258d2:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e258d6:	be 04 00 00 00       	mov    esi,0x4
  e258db:	48 89 d7             	mov    rdi,rdx
  e258de:	ff d0                	call   rax
  e258e0:	83 f8 0d             	cmp    eax,0xd
  e258e3:	75 07                	jne    e258ec
  e258e5:	b8 01 00 00 00       	mov    eax,0x1
  e258ea:	eb 05                	jmp    e258f1
  e258ec:	b8 00 00 00 00       	mov    eax,0x0
  e258f1:	84 c0                	test   al,al
  e258f3:	74 5c                	je     e25951
  e258f5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e258f9:	48 89 c7             	mov    rdi,rax
  e258fc:	e8 4b 0e 7f ff       	call   61674c
  e25901:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  e25904:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e25908:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2590b:	48 83 c0 18          	add    rax,0x18
  e2590f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25912:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e25915:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  e25919:	be 42 00 00 00       	mov    esi,0x42
  e2591e:	48 89 cf             	mov    rdi,rcx
  e25921:	ff d0                	call   rax
  e25923:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  e25926:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  e2592a:	7e 11                	jle    e2593d
  e2592c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25930:	48 89 c7             	mov    rdi,rax
  e25933:	e8 7e 0e 7f ff       	call   6167b6
  e25938:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  e2593b:	7d 07                	jge    e25944
  e2593d:	b8 01 00 00 00       	mov    eax,0x1
  e25942:	eb 05                	jmp    e25949
  e25944:	b8 00 00 00 00       	mov    eax,0x0
  e25949:	84 c0                	test   al,al
  e2594b:	0f 85 01 04 00 00    	jne    e25d52
  e25951:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25958:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e2595c:	48 89 c3             	mov    rbx,rax
  e2595f:	e8 e9 56 69 ff       	call   4bb04d
  e25964:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e25968:	48 89 de             	mov    rsi,rbx
  e2596b:	48 89 c7             	mov    rdi,rax
  e2596e:	e8 f7 d9 ea ff       	call   cd336a
  e25973:	83 f0 01             	xor    eax,0x1
  e25976:	84 c0                	test   al,al
  e25978:	0f 85 d7 03 00 00    	jne    e25d55
  e2597e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25985:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e25988:	89 c6                	mov    esi,eax
  e2598a:	48 8b 05 6f 3c 06 01 	mov    rax,QWORD PTR [rip+0x1063c6f]        # 1e89600
  e25991:	48 89 c7             	mov    rdi,rax
  e25994:	e8 87 60 87 ff       	call   69ba20
  e25999:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e2599c:	83 f8 01             	cmp    eax,0x1
  e2599f:	75 44                	jne    e259e5
  e259a1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e259a5:	48 05 c0 01 00 00    	add    rax,0x1c0
  e259ab:	be ca 00 00 00       	mov    esi,0xca
  e259b0:	48 89 c7             	mov    rdi,rax
  e259b3:	e8 82 ee 6a ff       	call   4d483a
  e259b8:	85 c0                	test   eax,eax
  e259ba:	7e 29                	jle    e259e5
  e259bc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e259c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  e259c6:	be ca 00 00 00       	mov    esi,0xca
  e259cb:	48 89 c7             	mov    rdi,rax
  e259ce:	e8 67 ee 6a ff       	call   4d483a
  e259d3:	89 c7                	mov    edi,eax
  e259d5:	e8 26 f0 6a ff       	call   4d4a00
  e259da:	85 c0                	test   eax,eax
  e259dc:	74 07                	je     e259e5
  e259de:	b8 01 00 00 00       	mov    eax,0x1
  e259e3:	eb 05                	jmp    e259ea
  e259e5:	b8 00 00 00 00       	mov    eax,0x0
  e259ea:	84 c0                	test   al,al
  e259ec:	0f 85 66 03 00 00    	jne    e25d58
  e259f2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e259f6:	48 89 c7             	mov    rdi,rax
  e259f9:	e8 be ee 6a ff       	call   4d48bc
  e259fe:	89 c1                	mov    ecx,eax
  e25a00:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25a07:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e25a0b:	0f be d0             	movsx  edx,al
  e25a0e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25a15:	8b 58 4c             	mov    ebx,DWORD PTR [rax+0x4c]
  e25a18:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25a1f:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e25a23:	89 de                	mov    esi,ebx
  e25a25:	48 89 c7             	mov    rdi,rax
  e25a28:	e8 1f 8c 87 ff       	call   69e64c
  e25a2d:	85 c0                	test   eax,eax
  e25a2f:	0f 94 c0             	sete   al
  e25a32:	84 c0                	test   al,al
  e25a34:	0f 85 21 03 00 00    	jne    e25d5b
  e25a3a:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  e25a3d:	85 c0                	test   eax,eax
  e25a3f:	74 39                	je     e25a7a
  e25a41:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25a48:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e25a4b:	89 c6                	mov    esi,eax
  e25a4d:	48 8b 05 ac 3b 06 01 	mov    rax,QWORD PTR [rip+0x1063bac]        # 1e89600
  e25a54:	48 89 c7             	mov    rdi,rax
  e25a57:	e8 c4 5f 87 ff       	call   69ba20
  e25a5c:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e25a5f:	83 f8 01             	cmp    eax,0x1
  e25a62:	74 16                	je     e25a7a
  e25a64:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25a6b:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e25a6f:	84 c0                	test   al,al
  e25a71:	74 07                	je     e25a7a
  e25a73:	b8 01 00 00 00       	mov    eax,0x1
  e25a78:	eb 05                	jmp    e25a7f
  e25a7a:	b8 00 00 00 00       	mov    eax,0x0
  e25a7f:	84 c0                	test   al,al
  e25a81:	0f 84 e2 01 00 00    	je     e25c69
  e25a87:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25a8b:	48 89 c7             	mov    rdi,rax
  e25a8e:	e8 65 1a 7b ff       	call   5d74f8
  e25a93:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e25a97:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  e25a9c:	74 28                	je     e25ac6
  e25a9e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25aa2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25aa5:	48 83 c0 10          	add    rax,0x10
  e25aa9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25aac:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e25ab0:	be 04 00 00 00       	mov    esi,0x4
  e25ab5:	48 89 d7             	mov    rdi,rdx
  e25ab8:	ff d0                	call   rax
  e25aba:	83 f8 17             	cmp    eax,0x17
  e25abd:	75 07                	jne    e25ac6
  e25abf:	b8 01 00 00 00       	mov    eax,0x1
  e25ac4:	eb 05                	jmp    e25acb
  e25ac6:	b8 00 00 00 00       	mov    eax,0x0
  e25acb:	84 c0                	test   al,al
  e25acd:	0f 84 96 01 00 00    	je     e25c69
  e25ad3:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  e25ada:	00 
  e25adb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25adf:	48 89 c7             	mov    rdi,rax
  e25ae2:	e8 65 0c 7f ff       	call   61674c
  e25ae7:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e25aea:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25aee:	48 89 c7             	mov    rdi,rax
  e25af1:	e8 96 ba 88 ff       	call   6b158c
  e25af6:	3c 01                	cmp    al,0x1
  e25af8:	0f 94 c0             	sete   al
  e25afb:	84 c0                	test   al,al
  e25afd:	74 41                	je     e25b40
  e25aff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25b03:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25b06:	48 83 c0 10          	add    rax,0x10
  e25b0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25b0d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e25b11:	be 16 00 00 00       	mov    esi,0x16
  e25b16:	48 89 d7             	mov    rdi,rdx
  e25b19:	ff d0                	call   rax
  e25b1b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e25b1e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  e25b24:	b9 00 00 00 00       	mov    ecx,0x0
  e25b29:	89 c6                	mov    esi,eax
  e25b2b:	48 8b 05 ee 7d 06 01 	mov    rax,QWORD PTR [rip+0x1067dee]        # 1e8d920
  e25b32:	48 89 c7             	mov    rdi,rax
  e25b35:	e8 06 a6 89 ff       	call   6c0140
  e25b3a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e25b3e:	eb 54                	jmp    e25b94
  e25b40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25b44:	48 89 c7             	mov    rdi,rax
  e25b47:	e8 40 ba 88 ff       	call   6b158c
  e25b4c:	3c 02                	cmp    al,0x2
  e25b4e:	0f 94 c0             	sete   al
  e25b51:	84 c0                	test   al,al
  e25b53:	74 3f                	je     e25b94
  e25b55:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25b59:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25b5c:	48 83 c0 10          	add    rax,0x10
  e25b60:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25b63:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e25b67:	be 17 00 00 00       	mov    esi,0x17
  e25b6c:	48 89 d7             	mov    rdi,rdx
  e25b6f:	ff d0                	call   rax
  e25b71:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e25b74:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  e25b7a:	b9 00 00 00 00       	mov    ecx,0x0
  e25b7f:	89 c6                	mov    esi,eax
  e25b81:	48 8b 05 98 7d 06 01 	mov    rax,QWORD PTR [rip+0x1067d98]        # 1e8d920
  e25b88:	48 89 c7             	mov    rdi,rax
  e25b8b:	e8 b0 a5 89 ff       	call   6c0140
  e25b90:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e25b94:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  e25b99:	75 08                	jne    e25ba3
  e25b9b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e25b9f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e25ba3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25baa:	8b 98 e8 00 00 00    	mov    ebx,DWORD PTR [rax+0xe8]
  e25bb0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e25bb4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25bb7:	48 83 c0 18          	add    rax,0x18
  e25bbb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25bbe:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e25bc1:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  e25bc5:	be 55 00 00 00       	mov    esi,0x55
  e25bca:	48 89 cf             	mov    rdi,rcx
  e25bcd:	ff d0                	call   rax
  e25bcf:	8d 14 03             	lea    edx,[rbx+rax*1]
  e25bd2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25bd9:	89 90 e8 00 00 00    	mov    DWORD PTR [rax+0xe8],edx
  e25bdf:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e25be3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25be6:	48 83 c0 18          	add    rax,0x18
  e25bea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25bed:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e25bf0:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  e25bf4:	be 56 00 00 00       	mov    esi,0x56
  e25bf9:	48 89 cf             	mov    rdi,rcx
  e25bfc:	ff d0                	call   rax
  e25bfe:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  e25c05:	89 82 ec 00 00 00    	mov    DWORD PTR [rdx+0xec],eax
  e25c0b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25c0f:	48 89 c7             	mov    rdi,rax
  e25c12:	e8 a5 ec 6a ff       	call   4d48bc
  e25c17:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  e25c1e:	89 82 b4 00 00 00    	mov    DWORD PTR [rdx+0xb4],eax
  e25c24:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e25c28:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25c2b:	48 83 c0 20          	add    rax,0x20
  e25c2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e25c32:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  e25c36:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e25c39:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  e25c3d:	be 4c 00 00 00       	mov    esi,0x4c
  e25c42:	48 89 df             	mov    rdi,rbx
  e25c45:	ff d0                	call   rax
  e25c47:	89 c2                	mov    edx,eax
  e25c49:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25c4d:	89 d6                	mov    esi,edx
  e25c4f:	48 89 c7             	mov    rdi,rax
  e25c52:	e8 f3 19 7b ff       	call   5d764a
  e25c57:	84 c0                	test   al,al
  e25c59:	74 0e                	je     e25c69
  e25c5b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25c62:	c6 80 b8 00 00 00 01 	mov    BYTE PTR [rax+0xb8],0x1
  e25c69:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25c70:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e25c74:	84 c0                	test   al,al
  e25c76:	74 12                	je     e25c8a
  e25c78:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25c7f:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  e25c83:	83 f0 01             	xor    eax,0x1
  e25c86:	84 c0                	test   al,al
  e25c88:	75 15                	jne    e25c9f
  e25c8a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25c91:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  e25c97:	85 c0                	test   eax,eax
  e25c99:	0f 8e a0 00 00 00    	jle    e25d3f
  e25c9f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e25ca3:	48 8d 95 7c ff ff ff 	lea    rdx,[rbp-0x84]
  e25caa:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  e25cae:	48 89 ce             	mov    rsi,rcx
  e25cb1:	48 89 c7             	mov    rdi,rax
  e25cb4:	e8 d1 9f 7d ff       	call   5ffc8a
  e25cb9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25cc0:	4c 8d 80 a0 00 00 00 	lea    r8,[rax+0xa0]
  e25cc7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25cce:	48 8d b8 9c 00 00 00 	lea    rdi,[rax+0x9c]
  e25cd5:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25cdc:	4c 8d 88 98 00 00 00 	lea    r9,[rax+0x98]
  e25ce3:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25cea:	4c 8d 90 94 00 00 00 	lea    r10,[rax+0x94]
  e25cf1:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  e25cf8:	48 8d b0 90 00 00 00 	lea    rsi,[rax+0x90]
  e25cff:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  e25d05:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  e25d08:	48 8b 0d 59 82 06 01 	mov    rcx,QWORD PTR [rip+0x1068259]        # 1e8df68
  e25d0f:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  e25d12:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e25d16:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  e25d19:	48 63 c9             	movsxd rcx,ecx
  e25d1c:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  e25d23:	48 01 cb             	add    rbx,rcx
  e25d26:	4c 89 44 24 08       	mov    QWORD PTR [rsp+0x8],r8
  e25d2b:	48 89 3c 24          	mov    QWORD PTR [rsp],rdi
  e25d2f:	4d 89 d0             	mov    r8,r10
  e25d32:	48 89 f1             	mov    rcx,rsi
  e25d35:	89 c6                	mov    esi,eax
  e25d37:	48 89 df             	mov    rdi,rbx
  e25d3a:	e8 9f 3d 8b ff       	call   6d9ade
  e25d3f:	b8 01 00 00 00       	mov    eax,0x1
  e25d44:	eb 45                	jmp    e25d8b
  e25d46:	90                   	nop
  e25d47:	eb 13                	jmp    e25d5c
  e25d49:	90                   	nop
  e25d4a:	eb 10                	jmp    e25d5c
  e25d4c:	90                   	nop
  e25d4d:	eb 0d                	jmp    e25d5c
  e25d4f:	90                   	nop
  e25d50:	eb 0a                	jmp    e25d5c
  e25d52:	90                   	nop
  e25d53:	eb 07                	jmp    e25d5c
  e25d55:	90                   	nop
  e25d56:	eb 04                	jmp    e25d5c
  e25d58:	90                   	nop
  e25d59:	eb 01                	jmp    e25d5c
  e25d5b:	90                   	nop
  e25d5c:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  e25d60:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e25d63:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  e25d66:	0f 9c c0             	setl   al
  e25d69:	84 c0                	test   al,al
  e25d6b:	0f 85 ef f6 ff ff    	jne    e25460
  e25d71:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  e25d75:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e25d78:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  e25d7b:	0f 9c c0             	setl   al
  e25d7e:	84 c0                	test   al,al
  e25d80:	0f 85 cf f6 ff ff    	jne    e25455
  e25d86:	b8 00 00 00 00       	mov    eax,0x0
  e25d8b:	48 81 c4 c8 00 00 00 	add    rsp,0xc8
  e25d92:	5b                   	pop    rbx
  e25d93:	c9                   	leave
  e25d94:	c3                   	ret
