
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006d22aa:
  6d22aa:	55                   	push   rbp
  6d22ab:	48 89 e5             	mov    rbp,rsp
  6d22ae:	48 83 ec 70          	sub    rsp,0x70
  6d22b2:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6d22b6:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6d22b9:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  6d22bc:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  6d22bf:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  6d22c3:	44 89 c9             	mov    ecx,r9d
  6d22c6:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  6d22c9:	8b 45 18             	mov    eax,DWORD PTR [rbp+0x18]
  6d22cc:	88 4d a4             	mov    BYTE PTR [rbp-0x5c],cl
  6d22cf:	88 55 a0             	mov    BYTE PTR [rbp-0x60],dl
  6d22d2:	88 45 9c             	mov    BYTE PTR [rbp-0x64],al
  6d22d5:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  6d22d9:	78 12                	js     6d22ed
  6d22db:	83 7d b4 0f          	cmp    DWORD PTR [rbp-0x4c],0xf
  6d22df:	7f 0c                	jg     6d22ed
  6d22e1:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  6d22e5:	78 06                	js     6d22ed
  6d22e7:	83 7d b0 1f          	cmp    DWORD PTR [rbp-0x50],0x1f
  6d22eb:	7e 0a                	jle    6d22f7
  6d22ed:	b8 00 00 00 00       	mov    eax,0x0
  6d22f2:	e9 27 05 00 00       	jmp    6d281e
  6d22f7:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d22fa:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6d22fd:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6d2301:	48 98                	cdqe
  6d2303:	48 63 c9             	movsxd rcx,ecx
  6d2306:	48 c1 e1 04          	shl    rcx,0x4
  6d230a:	48 01 ca             	add    rdx,rcx
  6d230d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d2311:	48 05 70 11 00 00    	add    rax,0x1170
  6d2317:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d231a:	84 c0                	test   al,al
  6d231c:	75 3b                	jne    6d2359
  6d231e:	0f b6 45 9c          	movzx  eax,BYTE PTR [rbp-0x64]
  6d2322:	83 f0 01             	xor    eax,0x1
  6d2325:	84 c0                	test   al,al
  6d2327:	75 26                	jne    6d234f
  6d2329:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d232c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6d232f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d2333:	48 63 d2             	movsxd rdx,edx
  6d2336:	48 63 c9             	movsxd rcx,ecx
  6d2339:	48 c1 e1 04          	shl    rcx,0x4
  6d233d:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d2341:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d2348:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6d234b:	85 c0                	test   eax,eax
  6d234d:	7f 0a                	jg     6d2359
  6d234f:	b8 00 00 00 00       	mov    eax,0x0
  6d2354:	e9 c5 04 00 00       	jmp    6d281e
  6d2359:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6d2360:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
  6d2367:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d236a:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6d236d:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6d2371:	48 98                	cdqe
  6d2373:	48 63 c9             	movsxd rcx,ecx
  6d2376:	48 c1 e1 04          	shl    rcx,0x4
  6d237a:	48 01 ca             	add    rdx,rcx
  6d237d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d2381:	48 05 70 11 00 00    	add    rax,0x1170
  6d2387:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d238a:	84 c0                	test   al,al
  6d238c:	0f 84 09 03 00 00    	je     6d269b
  6d2392:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d2396:	48 83 c0 08          	add    rax,0x8
  6d239a:	48 89 c7             	mov    rdi,rax
  6d239d:	e8 06 00 e2 ff       	call   4f23a8
  6d23a2:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d23a6:	e9 3c 01 00 00       	jmp    6d24e7
  6d23ab:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d23af:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d23b2:	48 8b 05 0f c1 7b 01 	mov    rax,QWORD PTR [rip+0x17bc10f]        # 1e8e4c8
  6d23b9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d23c0:	89 d6                	mov    esi,edx
  6d23c2:	48 89 c7             	mov    rdi,rax
  6d23c5:	e8 64 90 de ff       	call   4bb42e
  6d23ca:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d23ce:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d23d3:	74 25                	je     6d23fa
  6d23d5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d23d9:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  6d23df:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  6d23e2:	75 16                	jne    6d23fa
  6d23e4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d23e8:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6d23ee:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  6d23f1:	75 07                	jne    6d23fa
  6d23f3:	b8 01 00 00 00       	mov    eax,0x1
  6d23f8:	eb 05                	jmp    6d23ff
  6d23fa:	b8 00 00 00 00       	mov    eax,0x0
  6d23ff:	84 c0                	test   al,al
  6d2401:	0f 84 d0 00 00 00    	je     6d24d7
  6d2407:	80 7d a4 00          	cmp    BYTE PTR [rbp-0x5c],0x0
  6d240b:	75 2a                	jne    6d2437
  6d240d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d2411:	be 05 00 00 00       	mov    esi,0x5
  6d2416:	48 89 c7             	mov    rdi,rax
  6d2419:	e8 e8 24 e0 ff       	call   4d4906
  6d241e:	85 c0                	test   eax,eax
  6d2420:	75 1c                	jne    6d243e
  6d2422:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d2426:	be 06 00 00 00       	mov    esi,0x6
  6d242b:	48 89 c7             	mov    rdi,rax
  6d242e:	e8 d3 24 e0 ff       	call   4d4906
  6d2433:	85 c0                	test   eax,eax
  6d2435:	75 07                	jne    6d243e
  6d2437:	b8 01 00 00 00       	mov    eax,0x1
  6d243c:	eb 05                	jmp    6d2443
  6d243e:	b8 00 00 00 00       	mov    eax,0x0
  6d2443:	84 c0                	test   al,al
  6d2445:	0f 84 8c 00 00 00    	je     6d24d7
  6d244b:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  6d244f:	7e 2f                	jle    6d2480
  6d2451:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d2455:	48 89 c7             	mov    rdi,rax
  6d2458:	e8 5f 24 e0 ff       	call   4d48bc
  6d245d:	89 c2                	mov    edx,eax
  6d245f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6d2462:	b9 01 00 00 00       	mov    ecx,0x1
  6d2467:	89 c6                	mov    esi,eax
  6d2469:	48 8b 05 58 c0 7b 01 	mov    rax,QWORD PTR [rip+0x17bc058]        # 1e8e4c8
  6d2470:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6d2474:	e8 91 6a df ff       	call   4c8f0a
  6d2479:	23 45 a8             	and    eax,DWORD PTR [rbp-0x58]
  6d247c:	85 c0                	test   eax,eax
  6d247e:	74 07                	je     6d2487
  6d2480:	b8 01 00 00 00       	mov    eax,0x1
  6d2485:	eb 05                	jmp    6d248c
  6d2487:	b8 00 00 00 00       	mov    eax,0x0
  6d248c:	84 c0                	test   al,al
  6d248e:	74 47                	je     6d24d7
  6d2490:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d2493:	48 98                	cdqe
  6d2495:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6d2499:	48 89 54 c5 c0       	mov    QWORD PTR [rbp+rax*8-0x40],rdx
  6d249e:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6d24a2:	83 7d e0 03          	cmp    DWORD PTR [rbp-0x20],0x3
  6d24a6:	0f 8f 28 03 00 00    	jg     6d27d4
  6d24ac:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d24af:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6d24b2:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6d24b6:	48 98                	cdqe
  6d24b8:	48 63 c9             	movsxd rcx,ecx
  6d24bb:	48 c1 e1 04          	shl    rcx,0x4
  6d24bf:	48 01 ca             	add    rdx,rcx
  6d24c2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d24c6:	48 05 70 11 00 00    	add    rax,0x1170
  6d24cc:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d24cf:	0f b6 c0             	movzx  eax,al
  6d24d2:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6d24d5:	7e 22                	jle    6d24f9
  6d24d7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d24db:	48 89 c7             	mov    rdi,rax
  6d24de:	e8 29 fe e1 ff       	call   4f230c
  6d24e3:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d24e7:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6d24ec:	0f 95 c0             	setne  al
  6d24ef:	84 c0                	test   al,al
  6d24f1:	0f 85 b4 fe ff ff    	jne    6d23ab
  6d24f7:	eb 01                	jmp    6d24fa
  6d24f9:	90                   	nop
  6d24fa:	80 7d a0 00          	cmp    BYTE PTR [rbp-0x60],0x0
  6d24fe:	0f 84 97 01 00 00    	je     6d269b
  6d2504:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d2507:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6d250a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6d250e:	48 98                	cdqe
  6d2510:	48 63 c9             	movsxd rcx,ecx
  6d2513:	48 c1 e1 04          	shl    rcx,0x4
  6d2517:	48 01 ca             	add    rdx,rcx
  6d251a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d251e:	48 05 70 11 00 00    	add    rax,0x1170
  6d2524:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d2527:	0f b6 c0             	movzx  eax,al
  6d252a:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6d252d:	0f 8e 68 01 00 00    	jle    6d269b
  6d2533:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d2537:	48 83 c0 38          	add    rax,0x38
  6d253b:	48 89 c7             	mov    rdi,rax
  6d253e:	e8 65 fe e1 ff       	call   4f23a8
  6d2543:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d2547:	e9 3c 01 00 00       	jmp    6d2688
  6d254c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d2550:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  6d2553:	48 8b 05 6e bf 7b 01 	mov    rax,QWORD PTR [rip+0x17bbf6e]        # 1e8e4c8
  6d255a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d2561:	89 d6                	mov    esi,edx
  6d2563:	48 89 c7             	mov    rdi,rax
  6d2566:	e8 c3 8e de ff       	call   4bb42e
  6d256b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d256f:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d2574:	74 25                	je     6d259b
  6d2576:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d257a:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  6d2580:	3b 45 b4             	cmp    eax,DWORD PTR [rbp-0x4c]
  6d2583:	75 16                	jne    6d259b
  6d2585:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d2589:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  6d258f:	3b 45 b0             	cmp    eax,DWORD PTR [rbp-0x50]
  6d2592:	75 07                	jne    6d259b
  6d2594:	b8 01 00 00 00       	mov    eax,0x1
  6d2599:	eb 05                	jmp    6d25a0
  6d259b:	b8 00 00 00 00       	mov    eax,0x0
  6d25a0:	84 c0                	test   al,al
  6d25a2:	0f 84 d0 00 00 00    	je     6d2678
  6d25a8:	80 7d a4 00          	cmp    BYTE PTR [rbp-0x5c],0x0
  6d25ac:	75 2a                	jne    6d25d8
  6d25ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d25b2:	be 05 00 00 00       	mov    esi,0x5
  6d25b7:	48 89 c7             	mov    rdi,rax
  6d25ba:	e8 47 23 e0 ff       	call   4d4906
  6d25bf:	85 c0                	test   eax,eax
  6d25c1:	75 1c                	jne    6d25df
  6d25c3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d25c7:	be 06 00 00 00       	mov    esi,0x6
  6d25cc:	48 89 c7             	mov    rdi,rax
  6d25cf:	e8 32 23 e0 ff       	call   4d4906
  6d25d4:	85 c0                	test   eax,eax
  6d25d6:	75 07                	jne    6d25df
  6d25d8:	b8 01 00 00 00       	mov    eax,0x1
  6d25dd:	eb 05                	jmp    6d25e4
  6d25df:	b8 00 00 00 00       	mov    eax,0x0
  6d25e4:	84 c0                	test   al,al
  6d25e6:	0f 84 8c 00 00 00    	je     6d2678
  6d25ec:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  6d25f0:	7e 2f                	jle    6d2621
  6d25f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d25f6:	48 89 c7             	mov    rdi,rax
  6d25f9:	e8 be 22 e0 ff       	call   4d48bc
  6d25fe:	89 c2                	mov    edx,eax
  6d2600:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6d2603:	b9 01 00 00 00       	mov    ecx,0x1
  6d2608:	89 c6                	mov    esi,eax
  6d260a:	48 8b 05 b7 be 7b 01 	mov    rax,QWORD PTR [rip+0x17bbeb7]        # 1e8e4c8
  6d2611:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6d2615:	e8 f0 68 df ff       	call   4c8f0a
  6d261a:	23 45 a8             	and    eax,DWORD PTR [rbp-0x58]
  6d261d:	85 c0                	test   eax,eax
  6d261f:	74 07                	je     6d2628
  6d2621:	b8 01 00 00 00       	mov    eax,0x1
  6d2626:	eb 05                	jmp    6d262d
  6d2628:	b8 00 00 00 00       	mov    eax,0x0
  6d262d:	84 c0                	test   al,al
  6d262f:	74 47                	je     6d2678
  6d2631:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d2634:	48 98                	cdqe
  6d2636:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6d263a:	48 89 54 c5 c0       	mov    QWORD PTR [rbp+rax*8-0x40],rdx
  6d263f:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6d2643:	83 7d e0 03          	cmp    DWORD PTR [rbp-0x20],0x3
  6d2647:	0f 8f 8a 01 00 00    	jg     6d27d7
  6d264d:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d2650:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6d2653:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  6d2657:	48 98                	cdqe
  6d2659:	48 63 c9             	movsxd rcx,ecx
  6d265c:	48 c1 e1 04          	shl    rcx,0x4
  6d2660:	48 01 ca             	add    rdx,rcx
  6d2663:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d2667:	48 05 70 11 00 00    	add    rax,0x1170
  6d266d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6d2670:	0f b6 c0             	movzx  eax,al
  6d2673:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6d2676:	7e 22                	jle    6d269a
  6d2678:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d267c:	48 89 c7             	mov    rdi,rax
  6d267f:	e8 88 fc e1 ff       	call   4f230c
  6d2684:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6d2688:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6d268d:	0f 95 c0             	setne  al
  6d2690:	84 c0                	test   al,al
  6d2692:	0f 85 b4 fe ff ff    	jne    6d254c
  6d2698:	eb 01                	jmp    6d269b
  6d269a:	90                   	nop
  6d269b:	80 7d 9c 00          	cmp    BYTE PTR [rbp-0x64],0x0
  6d269f:	0f 84 33 01 00 00    	je     6d27d8
  6d26a5:	48 83 7d 20 00       	cmp    QWORD PTR [rbp+0x20],0x0
  6d26aa:	74 0a                	je     6d26b6
  6d26ac:	48 8b 45 20          	mov    rax,QWORD PTR [rbp+0x20]
  6d26b0:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d26b6:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d26b9:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6d26bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d26c0:	48 63 d2             	movsxd rdx,edx
  6d26c3:	48 63 c9             	movsxd rcx,ecx
  6d26c6:	48 c1 e1 04          	shl    rcx,0x4
  6d26ca:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d26ce:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d26d5:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6d26d8:	85 c0                	test   eax,eax
  6d26da:	7e 4c                	jle    6d2728
  6d26dc:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  6d26df:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6d26e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6d26e6:	48 63 d2             	movsxd rdx,edx
  6d26e9:	48 63 c9             	movsxd rcx,ecx
  6d26ec:	48 c1 e1 04          	shl    rcx,0x4
  6d26f0:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6d26f4:	48 81 c2 dc 05 00 00 	add    rdx,0x5dc
  6d26fb:	8b 14 90             	mov    edx,DWORD PTR [rax+rdx*4]
  6d26fe:	48 8b 05 c3 bd 7b 01 	mov    rax,QWORD PTR [rip+0x17bbdc3]        # 1e8e4c8
  6d2705:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d270c:	89 d6                	mov    esi,edx
  6d270e:	48 89 c7             	mov    rdi,rax
  6d2711:	e8 18 8d de ff       	call   4bb42e
  6d2716:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6d271a:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d271f:	74 07                	je     6d2728
  6d2721:	b8 01 00 00 00       	mov    eax,0x1
  6d2726:	eb 05                	jmp    6d272d
  6d2728:	b8 00 00 00 00       	mov    eax,0x0
  6d272d:	84 c0                	test   al,al
  6d272f:	0f 84 a3 00 00 00    	je     6d27d8
  6d2735:	80 7d a4 00          	cmp    BYTE PTR [rbp-0x5c],0x0
  6d2739:	75 2a                	jne    6d2765
  6d273b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d273f:	be 05 00 00 00       	mov    esi,0x5
  6d2744:	48 89 c7             	mov    rdi,rax
  6d2747:	e8 ba 21 e0 ff       	call   4d4906
  6d274c:	85 c0                	test   eax,eax
  6d274e:	75 1c                	jne    6d276c
  6d2750:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d2754:	be 06 00 00 00       	mov    esi,0x6
  6d2759:	48 89 c7             	mov    rdi,rax
  6d275c:	e8 a5 21 e0 ff       	call   4d4906
  6d2761:	85 c0                	test   eax,eax
  6d2763:	75 07                	jne    6d276c
  6d2765:	b8 01 00 00 00       	mov    eax,0x1
  6d276a:	eb 05                	jmp    6d2771
  6d276c:	b8 00 00 00 00       	mov    eax,0x0
  6d2771:	84 c0                	test   al,al
  6d2773:	74 63                	je     6d27d8
  6d2775:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  6d2779:	7e 2f                	jle    6d27aa
  6d277b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d277f:	48 89 c7             	mov    rdi,rax
  6d2782:	e8 35 21 e0 ff       	call   4d48bc
  6d2787:	89 c2                	mov    edx,eax
  6d2789:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6d278c:	b9 01 00 00 00       	mov    ecx,0x1
  6d2791:	89 c6                	mov    esi,eax
  6d2793:	48 8b 05 2e bd 7b 01 	mov    rax,QWORD PTR [rip+0x17bbd2e]        # 1e8e4c8
  6d279a:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6d279e:	e8 67 67 df ff       	call   4c8f0a
  6d27a3:	23 45 a8             	and    eax,DWORD PTR [rbp-0x58]
  6d27a6:	85 c0                	test   eax,eax
  6d27a8:	74 07                	je     6d27b1
  6d27aa:	b8 01 00 00 00       	mov    eax,0x1
  6d27af:	eb 05                	jmp    6d27b6
  6d27b1:	b8 00 00 00 00       	mov    eax,0x0
  6d27b6:	84 c0                	test   al,al
  6d27b8:	74 1e                	je     6d27d8
  6d27ba:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d27bd:	48 98                	cdqe
  6d27bf:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6d27c3:	48 89 54 c5 c0       	mov    QWORD PTR [rbp+rax*8-0x40],rdx
  6d27c8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d27cb:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6d27ce:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6d27d2:	eb 04                	jmp    6d27d8
  6d27d4:	90                   	nop
  6d27d5:	eb 01                	jmp    6d27d8
  6d27d7:	90                   	nop
  6d27d8:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  6d27dc:	7e 3b                	jle    6d2819
  6d27de:	83 7d e0 04          	cmp    DWORD PTR [rbp-0x20],0x4
  6d27e2:	7f 35                	jg     6d2819
  6d27e4:	e8 ff 96 d7 ff       	call   44bee8
  6d27e9:	89 c2                	mov    edx,eax
  6d27eb:	c1 fa 1f             	sar    edx,0x1f
  6d27ee:	f7 7d e0             	idiv   DWORD PTR [rbp-0x20]
  6d27f1:	89 55 fc             	mov    DWORD PTR [rbp-0x4],edx
  6d27f4:	48 83 7d 20 00       	cmp    QWORD PTR [rbp+0x20],0x0
  6d27f9:	74 12                	je     6d280d
  6d27fb:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6d27fe:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6d2801:	75 0a                	jne    6d280d
  6d2803:	48 8b 45 20          	mov    rax,QWORD PTR [rbp+0x20]
  6d2807:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  6d280d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6d2810:	48 98                	cdqe
  6d2812:	48 8b 44 c5 c0       	mov    rax,QWORD PTR [rbp+rax*8-0x40]
  6d2817:	eb 05                	jmp    6d281e
  6d2819:	b8 00 00 00 00       	mov    eax,0x0
  6d281e:	c9                   	leave
  6d281f:	c3                   	ret
