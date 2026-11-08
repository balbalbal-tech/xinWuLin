Static verified ELF disassembly; nearest-symbol annotations removed.

  cc230c:	55                   	push   rbp
  cc230d:	48 89 e5             	mov    rbp,rsp
  cc2310:	53                   	push   rbx
  cc2311:	48 83 ec 68          	sub    rsp,0x68
  cc2315:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  cc2319:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  cc231d:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  cc2324:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  cc232b:	00 
  cc232c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc2330:	48 89 c7             	mov    rdi,rax
  cc2333:	e8 a8 67 00 00       	call   cc8ae0
  cc2338:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc233c:	48 89 c7             	mov    rdi,rax
  cc233f:	e8 b2 67 00 00       	call   cc8af6
  cc2344:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  cc2349:	0f 84 54 02 00 00    	je     cc25a3
  cc234f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2353:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  cc2356:	85 c0                	test   eax,eax
  cc2358:	0f 88 45 02 00 00    	js     cc25a3
  cc235e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2362:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  cc2365:	83 f8 02             	cmp    eax,0x2
  cc2368:	0f 8f 35 02 00 00    	jg     cc25a3
  cc236e:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  cc2375:	e9 c9 01 00 00       	jmp    cc2543
  cc237a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  cc237d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2381:	89 d2                	mov    edx,edx
  cc2383:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  cc2387:	85 c0                	test   eax,eax
  cc2389:	0f 8e c5 01 00 00    	jle    cc2554
  cc238f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  cc2392:	89 c0                	mov    eax,eax
  cc2394:	48 c1 e0 02          	shl    rax,0x2
  cc2398:	48 03 45 90          	add    rax,QWORD PTR [rbp-0x70]
  cc239c:	48 8d 48 04          	lea    rcx,[rax+0x4]
  cc23a0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc23a4:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  cc23a7:	48 63 d0             	movsxd rdx,eax
  cc23aa:	48 89 d0             	mov    rax,rdx
  cc23ad:	48 01 c0             	add    rax,rax
  cc23b0:	48 01 d0             	add    rax,rdx
  cc23b3:	48 83 c0 01          	add    rax,0x1
  cc23b7:	48 c1 e0 04          	shl    rax,0x4
  cc23bb:	48 03 45 98          	add    rax,QWORD PTR [rbp-0x68]
  cc23bf:	48 89 ce             	mov    rsi,rcx
  cc23c2:	48 89 c7             	mov    rdi,rax
  cc23c5:	e8 42 67 00 00       	call   cc8b0c
  cc23ca:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  cc23ce:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc23d2:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  cc23d5:	48 63 d0             	movsxd rdx,eax
  cc23d8:	48 89 d0             	mov    rax,rdx
  cc23db:	48 01 c0             	add    rax,rax
  cc23de:	48 01 d0             	add    rax,rdx
  cc23e1:	48 83 c0 01          	add    rax,0x1
  cc23e5:	48 c1 e0 04          	shl    rax,0x4
  cc23e9:	48 03 45 98          	add    rax,QWORD PTR [rbp-0x68]
  cc23ed:	48 89 c7             	mov    rdi,rax
  cc23f0:	e8 3d 67 00 00       	call   cc8b32
  cc23f5:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  cc23f9:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  cc23fd:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc2401:	48 89 d6             	mov    rsi,rdx
  cc2404:	48 89 c7             	mov    rdi,rax
  cc2407:	e8 40 67 00 00       	call   cc8b4c
  cc240c:	84 c0                	test   al,al
  cc240e:	0f 85 27 01 00 00    	jne    cc253b
  cc2414:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2418:	48 8d 58 14          	lea    rbx,[rax+0x14]
  cc241c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc2420:	48 89 c7             	mov    rdi,rax
  cc2423:	e8 46 67 00 00       	call   cc8b6e
  cc2428:	48 83 c0 08          	add    rax,0x8
  cc242c:	48 89 de             	mov    rsi,rbx
  cc242f:	48 89 c7             	mov    rdi,rax
  cc2432:	e8 4d 67 00 00       	call   cc8b84
  cc2437:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  cc243b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc243f:	48 89 c7             	mov    rdi,rax
  cc2442:	e8 27 67 00 00       	call   cc8b6e
  cc2447:	48 83 c0 08          	add    rax,0x8
  cc244b:	48 89 c7             	mov    rdi,rax
  cc244e:	e8 57 67 00 00       	call   cc8baa
  cc2453:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  cc2457:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  cc245b:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc245f:	48 89 d6             	mov    rsi,rdx
  cc2462:	48 89 c7             	mov    rdi,rax
  cc2465:	e8 5a 67 00 00       	call   cc8bc4
  cc246a:	84 c0                	test   al,al
  cc246c:	0f 85 cc 00 00 00    	jne    cc253e
  cc2472:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc2476:	48 89 c7             	mov    rdi,rax
  cc2479:	e8 68 67 00 00       	call   cc8be6
  cc247e:	48 83 c0 04          	add    rax,0x4
  cc2482:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  cc2486:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc248a:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  cc248d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2491:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  cc2494:	29 c2                	sub    edx,eax
  cc2496:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc249a:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  cc249d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc24a1:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  cc24a4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc24a8:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  cc24ab:	29 c2                	sub    edx,eax
  cc24ad:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc24b1:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  cc24b4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc24b8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  cc24bb:	8d 50 ff             	lea    edx,[rax-0x1]
  cc24be:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc24c2:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  cc24c5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  cc24c9:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  cc24cc:	85 c0                	test   eax,eax
  cc24ce:	7f 1f                	jg     cc24ef
  cc24d0:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc24d4:	48 89 c7             	mov    rdi,rax
  cc24d7:	e8 92 66 00 00       	call   cc8b6e
  cc24dc:	48 8d 50 08          	lea    rdx,[rax+0x8]
  cc24e0:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  cc24e4:	48 89 c6             	mov    rsi,rax
  cc24e7:	48 89 d7             	mov    rdi,rdx
  cc24ea:	e8 0d 67 00 00       	call   cc8bfc
  cc24ef:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  cc24f3:	48 89 c7             	mov    rdi,rax
  cc24f6:	e8 73 66 00 00       	call   cc8b6e
  cc24fb:	48 83 c0 08          	add    rax,0x8
  cc24ff:	48 89 c7             	mov    rdi,rax
  cc2502:	e8 1b 67 00 00       	call   cc8c22
  cc2507:	84 c0                	test   al,al
  cc2509:	74 34                	je     cc253f
  cc250b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc250f:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  cc2512:	48 63 d0             	movsxd rdx,eax
  cc2515:	48 89 d0             	mov    rax,rdx
  cc2518:	48 01 c0             	add    rax,rax
  cc251b:	48 01 d0             	add    rax,rdx
  cc251e:	48 83 c0 01          	add    rax,0x1
  cc2522:	48 c1 e0 04          	shl    rax,0x4
  cc2526:	48 03 45 98          	add    rax,QWORD PTR [rbp-0x68]
  cc252a:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  cc252e:	48 89 d6             	mov    rsi,rdx
  cc2531:	48 89 c7             	mov    rdi,rax
  cc2534:	e8 03 67 00 00       	call   cc8c3c
  cc2539:	eb 04                	jmp    cc253f
  cc253b:	90                   	nop
  cc253c:	eb 01                	jmp    cc253f
  cc253e:	90                   	nop
  cc253f:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  cc2543:	83 7d ec 02          	cmp    DWORD PTR [rbp-0x14],0x2
  cc2547:	0f 96 c0             	setbe  al
  cc254a:	84 c0                	test   al,al
  cc254c:	0f 85 28 fe ff ff    	jne    cc237a
  cc2552:	eb 01                	jmp    cc2555
  cc2554:	90                   	nop
  cc2555:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2559:	0f b6 40 20          	movzx  eax,BYTE PTR [rax+0x20]
  cc255d:	84 c0                	test   al,al
  cc255f:	74 3b                	je     cc259c
  cc2561:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc2565:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  cc2569:	48 85 c0             	test   rax,rax
  cc256c:	74 2e                	je     cc259c
  cc256e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  cc2572:	8b 10                	mov    edx,DWORD PTR [rax]
  cc2574:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc2578:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  cc257c:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  cc2582:	b9 01 00 00 00       	mov    ecx,0x1
  cc2587:	89 c6                	mov    esi,eax
  cc2589:	48 8b 05 58 a4 1c 01 	mov    rax,QWORD PTR [rip+0x11ca458]        # 1e8c9e8
  cc2590:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  cc2597:	e8 4a 02 99 ff       	call   6527e6
  cc259c:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  cc25a3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  cc25a6:	48 83 c4 68          	add    rsp,0x68
  cc25aa:	5b                   	pop    rbx
  cc25ab:	c9                   	leave
  cc25ac:	c3                   	ret
