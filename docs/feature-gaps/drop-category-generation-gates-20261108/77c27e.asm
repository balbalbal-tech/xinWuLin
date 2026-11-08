  77c27e:	55                   	push   rbp
  77c27f:	48 89 e5             	mov    rbp,rsp
  77c282:	41 54                	push   r12
  77c284:	53                   	push   rbx
  77c285:	48 81 ec 50 01 00 00 	sub    rsp,0x150
  77c28c:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  77c293:	89 b5 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],esi
  77c299:	48 89 95 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rdx
  77c2a0:	48 83 bd a8 fe ff ff 	cmp    QWORD PTR [rbp-0x158],0x0
  77c2a7:	00
  77c2a8:	0f 84 34 04 00 00    	je     77c6e2
  77c2ae:	e8 90 66 7e 00       	call   f62943
  77c2b3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  77c2b6:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c2bd:	48 89 c7             	mov    rdi,rax
  77c2c0:	e8 8b 0c fd ff       	call   74cf50
  77c2c5:	85 c0                	test   eax,eax
  77c2c7:	0f 94 c0             	sete   al
  77c2ca:	84 c0                	test   al,al
  77c2cc:	0f 84 d5 03 00 00    	je     77c6a7
  77c2d2:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c2d9:	48 89 c7             	mov    rdi,rax
  77c2dc:	e8 a5 0c fd ff       	call   74cf86
  77c2e1:	83 f8 6b             	cmp    eax,0x6b
  77c2e4:	74 14                	je     77c2fa
  77c2e6:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c2ed:	48 89 c7             	mov    rdi,rax
  77c2f0:	e8 91 0c fd ff       	call   74cf86
  77c2f5:	83 f8 70             	cmp    eax,0x70
  77c2f8:	75 07                	jne    77c301
  77c2fa:	b8 01 00 00 00       	mov    eax,0x1
  77c2ff:	eb 05                	jmp    77c306
  77c301:	b8 00 00 00 00       	mov    eax,0x0
  77c306:	84 c0                	test   al,al
  77c308:	74 23                	je     77c32d
  77c30a:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  77c311:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  77c317:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c31e:	89 ce                	mov    esi,ecx
  77c320:	48 89 c7             	mov    rdi,rax
  77c323:	e8 b2 06 00 00       	call   77c9da
  77c328:	e9 ab 03 00 00       	jmp    77c6d8
  77c32d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c334:	48 89 c7             	mov    rdi,rax
  77c337:	e8 c2 0e fd ff       	call   74d1fe
  77c33c:	84 c0                	test   al,al
  77c33e:	0f 85 94 03 00 00    	jne    77c6d8
  77c344:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c34b:	48 89 c7             	mov    rdi,rax
  77c34e:	e8 fd 0e fd ff       	call   74d250
  77c353:	84 c0                	test   al,al
  77c355:	0f 85 7d 03 00 00    	jne    77c6d8
  77c35b:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c362:	48 89 c7             	mov    rdi,rax
  77c365:	e8 48 8f fd ff       	call   7552b2
  77c36a:	84 c0                	test   al,al
  77c36c:	0f 85 66 03 00 00    	jne    77c6d8
  77c372:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c379:	48 89 c7             	mov    rdi,rax
  77c37c:	e8 3d 0c fd ff       	call   74cfbe
  77c381:	41 89 c4             	mov    r12d,eax
  77c384:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c38b:	48 89 c7             	mov    rdi,rax
  77c38e:	e8 f3 0b fd ff       	call   74cf86
  77c393:	89 c3                	mov    ebx,eax
  77c395:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c39c:	48 89 c7             	mov    rdi,rax
  77c39f:	e8 ac 0b fd ff       	call   74cf50
  77c3a4:	44 89 e1             	mov    ecx,r12d
  77c3a7:	89 da                	mov    edx,ebx
  77c3a9:	89 c6                	mov    esi,eax
  77c3ab:	48 8b 05 ae 12 71 01 	mov    rax,QWORD PTR [rip+0x17112ae]        # 1e8d660
  77c3b2:	48 89 c7             	mov    rdi,rax
  77c3b5:	e8 08 02 01 00       	call   78c5c2
  77c3ba:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  77c3c1:	b9 22 00 00 00       	mov    ecx,0x22
  77c3c6:	48 89 d7             	mov    rdi,rdx
  77c3c9:	48 89 c6             	mov    rsi,rax
  77c3cc:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  77c3cf:	48 89 f0             	mov    rax,rsi
  77c3d2:	48 89 fa             	mov    rdx,rdi
  77c3d5:	8b 08                	mov    ecx,DWORD PTR [rax]
  77c3d7:	89 0a                	mov    DWORD PTR [rdx],ecx
  77c3d9:	48 83 c2 04          	add    rdx,0x4
  77c3dd:	48 83 c0 04          	add    rax,0x4
  77c3e1:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77c3e7:	89 c7                	mov    edi,eax
  77c3e9:	e8 c6 64 7e 00       	call   f628b4
  77c3ee:	8b 95 70 ff ff ff    	mov    edx,DWORD PTR [rbp-0x90]
  77c3f4:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c3fb:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  77c3fe:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c405:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  77c408:	83 f8 ff             	cmp    eax,0xffffffff
  77c40b:	75 19                	jne    77c426
  77c40d:	bf 05 00 00 00       	mov    edi,0x5
  77c412:	e8 af 64 7e 00       	call   f628c6
  77c417:	83 c0 01             	add    eax,0x1
  77c41a:	89 c2                	mov    edx,eax
  77c41c:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c423:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  77c426:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  77c42c:	ba 67 66 66 66       	mov    edx,0x66666667
  77c431:	89 c8                	mov    eax,ecx
  77c433:	f7 ea                	imul   edx
  77c435:	c1 fa 03             	sar    edx,0x3
  77c438:	89 c8                	mov    eax,ecx
  77c43a:	c1 f8 1f             	sar    eax,0x1f
  77c43d:	89 d1                	mov    ecx,edx
  77c43f:	29 c1                	sub    ecx,eax
  77c441:	89 c8                	mov    eax,ecx
  77c443:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c446:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c449:	01 c0                	add    eax,eax
  77c44b:	83 c0 01             	add    eax,0x1
  77c44e:	89 c7                	mov    edi,eax
  77c450:	e8 71 64 7e 00       	call   f628c6
  77c455:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  77c45b:	89 c2                	mov    edx,eax
  77c45d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c464:	66 89 90 8a 00 00 00 	mov    WORD PTR [rax+0x8a],dx
  77c46b:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c472:	48 89 c7             	mov    rdi,rax
  77c475:	e8 0c 0b fd ff       	call   74cf86
  77c47a:	83 f8 0e             	cmp    eax,0xe
  77c47d:	0f 9e c0             	setle  al
  77c480:	84 c0                	test   al,al
  77c482:	0f 84 10 01 00 00    	je     77c598
  77c488:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77c48e:	c1 f8 10             	sar    eax,0x10
  77c491:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c494:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77c49a:	25 ff ff 00 00       	and    eax,0xffff
  77c49f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c4a2:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  77c4a6:	74 1f                	je     77c4c7
  77c4a8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77c4ab:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  77c4b2:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c4b9:	48 89 ce             	mov    rsi,rcx
  77c4bc:	48 89 c7             	mov    rdi,rax
  77c4bf:	e8 2a 02 00 00       	call   77c6ee
  77c4c4:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c4c7:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  77c4cb:	74 1f                	je     77c4ec
  77c4cd:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77c4d0:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  77c4d7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c4de:	48 89 ce             	mov    rsi,rcx
  77c4e1:	48 89 c7             	mov    rdi,rax
  77c4e4:	e8 05 02 00 00       	call   77c6ee
  77c4e9:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c4ec:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c4ef:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  77c4f2:	7e 06                	jle    77c4fa
  77c4f4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c4f7:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c4fa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c4fd:	c1 e0 10             	shl    eax,0x10
  77c500:	89 c2                	mov    edx,eax
  77c502:	03 55 e8             	add    edx,DWORD PTR [rbp-0x18]
  77c505:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c50c:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77c50f:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  77c512:	c1 f8 10             	sar    eax,0x10
  77c515:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c518:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  77c51b:	25 ff ff 00 00       	and    eax,0xffff
  77c520:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c523:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  77c527:	74 1f                	je     77c548
  77c529:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77c52c:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  77c533:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c53a:	48 89 ce             	mov    rsi,rcx
  77c53d:	48 89 c7             	mov    rdi,rax
  77c540:	e8 a9 01 00 00       	call   77c6ee
  77c545:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77c548:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  77c54c:	74 1f                	je     77c56d
  77c54e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77c551:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  77c558:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c55f:	48 89 ce             	mov    rsi,rcx
  77c562:	48 89 c7             	mov    rdi,rax
  77c565:	e8 84 01 00 00       	call   77c6ee
  77c56a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c56d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  77c570:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  77c573:	7e 06                	jle    77c57b
  77c575:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c578:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77c57b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77c57e:	c1 e0 10             	shl    eax,0x10
  77c581:	89 c2                	mov    edx,eax
  77c583:	03 55 e8             	add    edx,DWORD PTR [rbp-0x18]
  77c586:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c58d:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77c593:	e9 40 01 00 00       	jmp    77c6d8
  77c598:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c59f:	48 89 c7             	mov    rdi,rax
  77c5a2:	e8 df 09 fd ff       	call   74cf86
  77c5a7:	83 f8 63             	cmp    eax,0x63
  77c5aa:	7e 14                	jle    77c5c0
  77c5ac:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c5b3:	48 89 c7             	mov    rdi,rax
  77c5b6:	e8 cb 09 fd ff       	call   74cf86
  77c5bb:	83 f8 7a             	cmp    eax,0x7a
  77c5be:	7e 2c                	jle    77c5ec
  77c5c0:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c5c7:	48 89 c7             	mov    rdi,rax
  77c5ca:	e8 b7 09 fd ff       	call   74cf86
  77c5cf:	3d 97 00 00 00       	cmp    eax,0x97
  77c5d4:	7e 1d                	jle    77c5f3
  77c5d6:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c5dd:	48 89 c7             	mov    rdi,rax
  77c5e0:	e8 a1 09 fd ff       	call   74cf86
  77c5e5:	3d 9a 00 00 00       	cmp    eax,0x9a
  77c5ea:	7f 07                	jg     77c5f3
  77c5ec:	b8 01 00 00 00       	mov    eax,0x1
  77c5f1:	eb 05                	jmp    77c5f8
  77c5f3:	b8 00 00 00 00       	mov    eax,0x0
  77c5f8:	84 c0                	test   al,al
  77c5fa:	0f 84 d8 00 00 00    	je     77c6d8
  77c600:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77c606:	0f b7 c8             	movzx  ecx,ax
  77c609:	ba 67 66 66 66       	mov    edx,0x66666667
  77c60e:	89 c8                	mov    eax,ecx
  77c610:	f7 ea                	imul   edx
  77c612:	c1 fa 03             	sar    edx,0x3
  77c615:	89 c8                	mov    eax,ecx
  77c617:	c1 f8 1f             	sar    eax,0x1f
  77c61a:	89 d1                	mov    ecx,edx
  77c61c:	29 c1                	sub    ecx,eax
  77c61e:	89 c8                	mov    eax,ecx
  77c620:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c623:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77c629:	25 ff ff 00 00       	and    eax,0xffff
  77c62e:	2b 45 ec             	sub    eax,DWORD PTR [rbp-0x14]
  77c631:	89 c3                	mov    ebx,eax
  77c633:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77c636:	01 c0                	add    eax,eax
  77c638:	83 c0 01             	add    eax,0x1
  77c63b:	89 c7                	mov    edi,eax
  77c63d:	e8 84 62 7e 00       	call   f628c6
  77c642:	8d 04 03             	lea    eax,[rbx+rax*1]
  77c645:	89 c2                	mov    edx,eax
  77c647:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c64e:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  77c651:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77c657:	89 c1                	mov    ecx,eax
  77c659:	c1 f9 10             	sar    ecx,0x10
  77c65c:	ba 67 66 66 66       	mov    edx,0x66666667
  77c661:	89 c8                	mov    eax,ecx
  77c663:	f7 ea                	imul   edx
  77c665:	c1 fa 03             	sar    edx,0x3
  77c668:	89 c8                	mov    eax,ecx
  77c66a:	c1 f8 1f             	sar    eax,0x1f
  77c66d:	89 d1                	mov    ecx,edx
  77c66f:	29 c1                	sub    ecx,eax
  77c671:	89 c8                	mov    eax,ecx
  77c673:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77c676:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77c67c:	c1 f8 10             	sar    eax,0x10
  77c67f:	2b 45 ec             	sub    eax,DWORD PTR [rbp-0x14]
  77c682:	89 c3                	mov    ebx,eax
  77c684:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77c687:	01 c0                	add    eax,eax
  77c689:	83 c0 01             	add    eax,0x1
  77c68c:	89 c7                	mov    edi,eax
  77c68e:	e8 33 62 7e 00       	call   f628c6
  77c693:	8d 04 03             	lea    eax,[rbx+rax*1]
  77c696:	89 c2                	mov    edx,eax
  77c698:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c69f:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  77c6a5:	eb 31                	jmp    77c6d8
  77c6a7:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77c6ae:	48 89 c7             	mov    rdi,rax
  77c6b1:	e8 3c 0c fd ff       	call   74d2f2
  77c6b6:	84 c0                	test   al,al
  77c6b8:	74 1e                	je     77c6d8
  77c6ba:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  77c6c1:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  77c6c7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  77c6ce:	89 ce                	mov    esi,ecx
  77c6d0:	48 89 c7             	mov    rdi,rax
  77c6d3:	e8 36 fa ff ff       	call   77c10e
  77c6d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  77c6db:	89 c7                	mov    edi,eax
  77c6dd:	e8 d2 61 7e 00       	call   f628b4
  77c6e2:	48 81 c4 50 01 00 00 	add    rsp,0x150
  77c6e9:	5b                   	pop    rbx
  77c6ea:	41 5c                	pop    r12
  77c6ec:	c9                   	leave
  77c6ed:	c3                   	ret
