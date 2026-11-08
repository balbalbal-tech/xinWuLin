Static verified ELF disassembly; nearest-symbol annotations removed.

  e272c8:	55                   	push   rbp
  e272c9:	48 89 e5             	mov    rbp,rsp
  e272cc:	53                   	push   rbx
  e272cd:	48 83 ec 38          	sub    rsp,0x38
  e272d1:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e272d5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e272d9:	0f b6 80 b9 00 00 00 	movzx  eax,BYTE PTR [rax+0xb9]
  e272e0:	84 c0                	test   al,al
  e272e2:	74 0b                	je     e272ef
  e272e4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e272e8:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  e272ef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e272f3:	0f b6 80 b8 00 00 00 	movzx  eax,BYTE PTR [rax+0xb8]
  e272fa:	84 c0                	test   al,al
  e272fc:	0f 84 79 02 00 00    	je     e2757b
  e27302:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27306:	8b 90 b4 00 00 00    	mov    edx,DWORD PTR [rax+0xb4]
  e2730c:	48 8b 05 b5 71 06 01 	mov    rax,QWORD PTR [rip+0x10671b5]        # 1e8e4c8
  e27313:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e2731a:	89 d6                	mov    esi,edx
  e2731c:	48 89 c7             	mov    rdi,rax
  e2731f:	e8 0a 41 69 ff       	call   4bb42e
  e27324:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e27328:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  e2732d:	0f 84 2f 02 00 00    	je     e27562
  e27333:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27337:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e2733a:	48 8b 05 87 71 06 01 	mov    rax,QWORD PTR [rip+0x1067187]        # 1e8e4c8
  e27341:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e27348:	89 d6                	mov    esi,edx
  e2734a:	48 89 c7             	mov    rdi,rax
  e2734d:	e8 dc 40 69 ff       	call   4bb42e
  e27352:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e27356:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e2735b:	0f 84 c1 00 00 00    	je     e27422
  e27361:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e27365:	48 89 c7             	mov    rdi,rax
  e27368:	e8 5d 2b 69 ff       	call   4b9eca
  e2736d:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e27371:	89 42 58             	mov    DWORD PTR [rdx+0x58],eax
  e27374:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e27378:	48 89 c7             	mov    rdi,rax
  e2737b:	e8 3c d5 6a ff       	call   4d48bc
  e27380:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e27384:	89 42 54             	mov    DWORD PTR [rdx+0x54],eax
  e27387:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  e2738b:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e2738f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27393:	48 89 ce             	mov    rsi,rcx
  e27396:	48 89 c7             	mov    rdi,rax
  e27399:	e8 16 07 7b ff       	call   5d7ab4
  e2739e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e273a2:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  e273a6:	48 8d 4d d4          	lea    rcx,[rbp-0x2c]
  e273aa:	48 89 ce             	mov    rsi,rcx
  e273ad:	48 89 c7             	mov    rdi,rax
  e273b0:	e8 d5 88 7d ff       	call   5ffc8a
  e273b5:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e273b8:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e273bb:	39 c2                	cmp    edx,eax
  e273bd:	75 37                	jne    e273f6
  e273bf:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  e273c2:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e273c5:	39 c2                	cmp    edx,eax
  e273c7:	75 2d                	jne    e273f6
  e273c9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e273cd:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e273d1:	0f be c0             	movsx  eax,al
  e273d4:	8d 50 20             	lea    edx,[rax+0x20]
  e273d7:	89 d0                	mov    eax,edx
  e273d9:	c1 f8 1f             	sar    eax,0x1f
  e273dc:	c1 e8 1a             	shr    eax,0x1a
  e273df:	01 c2                	add    edx,eax
  e273e1:	83 e2 3f             	and    edx,0x3f
  e273e4:	89 d1                	mov    ecx,edx
  e273e6:	29 c1                	sub    ecx,eax
  e273e8:	89 c8                	mov    eax,ecx
  e273ea:	89 c2                	mov    edx,eax
  e273ec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e273f0:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e273f3:	90                   	nop
  e273f4:	eb 56                	jmp    e2744c
  e273f6:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  e273f9:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e273fc:	8b 5d d8             	mov    ebx,DWORD PTR [rbp-0x28]
  e273ff:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e27402:	89 de                	mov    esi,ebx
  e27404:	89 c7                	mov    edi,eax
  e27406:	e8 76 f9 6e ff       	call   516d81
  e2740b:	be 40 00 00 00       	mov    esi,0x40
  e27410:	89 c7                	mov    edi,eax
  e27412:	e8 c4 fa 6e ff       	call   516edb
  e27417:	89 c2                	mov    edx,eax
  e27419:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2741d:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e27420:	eb 2a                	jmp    e2744c
  e27422:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27426:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e2742a:	0f be c0             	movsx  eax,al
  e2742d:	8d 50 20             	lea    edx,[rax+0x20]
  e27430:	89 d0                	mov    eax,edx
  e27432:	c1 f8 1f             	sar    eax,0x1f
  e27435:	c1 e8 1a             	shr    eax,0x1a
  e27438:	01 c2                	add    edx,eax
  e2743a:	83 e2 3f             	and    edx,0x3f
  e2743d:	89 d1                	mov    ecx,edx
  e2743f:	29 c1                	sub    ecx,eax
  e27441:	89 c8                	mov    eax,ecx
  e27443:	89 c2                	mov    edx,eax
  e27445:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27449:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e2744c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e27450:	48 89 c7             	mov    rdi,rax
  e27453:	e8 64 d4 6a ff       	call   4d48bc
  e27458:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e2745c:	89 42 4c             	mov    DWORD PTR [rdx+0x4c],eax
  e2745f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e27463:	48 89 c7             	mov    rdi,rax
  e27466:	e8 5f 2a 69 ff       	call   4b9eca
  e2746b:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e2746f:	89 42 50             	mov    DWORD PTR [rdx+0x50],eax
  e27472:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27476:	48 8d 50 78          	lea    rdx,[rax+0x78]
  e2747a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2747e:	48 8d 48 74          	lea    rcx,[rax+0x74]
  e27482:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e27486:	48 89 ce             	mov    rsi,rcx
  e27489:	48 89 c7             	mov    rdi,rax
  e2748c:	e8 f9 87 7d ff       	call   5ffc8a
  e27491:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27495:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e27499:	0f be c0             	movsx  eax,al
  e2749c:	be 40 00 00 00       	mov    esi,0x40
  e274a1:	89 c7                	mov    edi,eax
  e274a3:	e8 ac 03 7b ff       	call   5d7854
  e274a8:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e274ac:	89 82 a4 00 00 00    	mov    DWORD PTR [rdx+0xa4],eax
  e274b2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e274b6:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e274ba:	0f be c0             	movsx  eax,al
  e274bd:	be 40 00 00 00       	mov    esi,0x40
  e274c2:	89 c7                	mov    edi,eax
  e274c4:	e8 b5 03 7b ff       	call   5d787e
  e274c9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e274cd:	89 82 a8 00 00 00    	mov    DWORD PTR [rdx+0xa8],eax
  e274d3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e274d7:	c7 80 ac 00 00 00 00 	mov    DWORD PTR [rax+0xac],0x0
  e274de:	00 00 00 
  e274e1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e274e5:	c7 80 b0 00 00 00 00 	mov    DWORD PTR [rax+0xb0],0x0
  e274ec:	00 00 00 
  e274ef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e274f3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  e274f6:	8d 14 00             	lea    edx,[rax+rax*1]
  e274f9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e274fd:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  e27500:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27504:	c7 80 b4 00 00 00 00 	mov    DWORD PTR [rax+0xb4],0x0
  e2750b:	00 00 00 
  e2750e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27512:	c7 80 cc 00 00 00 00 	mov    DWORD PTR [rax+0xcc],0x0
  e27519:	00 00 00 
  e2751c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27520:	48 05 d0 00 00 00    	add    rax,0xd0
  e27526:	ba 14 00 00 00       	mov    edx,0x14
  e2752b:	be 00 00 00 00       	mov    esi,0x0
  e27530:	48 89 c7             	mov    rdi,rax
  e27533:	e8 30 3d 62 ff       	call   44b268
  e27538:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2753c:	c7 80 e4 00 00 00 00 	mov    DWORD PTR [rax+0xe4],0x0
  e27543:	00 00 00 
  e27546:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2754a:	c7 80 e8 00 00 00 00 	mov    DWORD PTR [rax+0xe8],0x0
  e27551:	00 00 00 
  e27554:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27558:	c7 80 ec 00 00 00 00 	mov    DWORD PTR [rax+0xec],0x0
  e2755f:	00 00 00 
  e27562:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27566:	c6 80 b8 00 00 00 00 	mov    BYTE PTR [rax+0xb8],0x0
  e2756d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27571:	48 89 c7             	mov    rdi,rax
  e27574:	e8 0d cf ff ff       	call   e24486
  e27579:	eb 41                	jmp    e275bc
  e2757b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2757f:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  e27583:	83 f0 01             	xor    eax,0x1
  e27586:	84 c0                	test   al,al
  e27588:	75 0e                	jne    e27598
  e2758a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2758e:	8b 80 b4 00 00 00    	mov    eax,DWORD PTR [rax+0xb4]
  e27594:	85 c0                	test   eax,eax
  e27596:	7e 18                	jle    e275b0
  e27598:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2759c:	ba 00 00 00 00       	mov    edx,0x0
  e275a1:	be 00 00 00 00       	mov    esi,0x0
  e275a6:	48 89 c7             	mov    rdi,rax
  e275a9:	e8 16 00 00 00       	call   e275c4
  e275ae:	eb 0c                	jmp    e275bc
  e275b0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e275b4:	48 89 c7             	mov    rdi,rax
  e275b7:	e8 ca ce ff ff       	call   e24486
  e275bc:	48 83 c4 38          	add    rsp,0x38
  e275c0:	5b                   	pop    rbx
  e275c1:	c9                   	leave
  e275c2:	c3                   	ret
