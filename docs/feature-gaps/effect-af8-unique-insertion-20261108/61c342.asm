  61c342:	55                   	push   rbp
  61c343:	48 89 e5             	mov    rbp,rsp
  61c346:	53                   	push   rbx
  61c347:	48 81 ec e8 00 00 00 	sub    rsp,0xe8
  61c34e:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  61c355:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  61c35c:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c363:	48 89 c7             	mov    rdi,rax
  61c366:	e8 29 b9 ff ff       	call   617c94
  61c36b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  61c36f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c376:	48 89 c7             	mov    rdi,rax
  61c379:	e8 c4 e1 ff ff       	call   61a542
  61c37e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61c382:	c6 45 ef 01          	mov    BYTE PTR [rbp-0x11],0x1
  61c386:	eb 6f                	jmp    61c3f7
  61c388:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61c38c:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  61c390:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61c394:	48 89 c7             	mov    rdi,rax
  61c397:	e8 fa fa ff ff       	call   61be96
  61c39c:	48 89 c3             	mov    rbx,rax
  61c39f:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  61c3a6:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  61c3ad:	48 89 d6             	mov    rsi,rdx
  61c3b0:	48 89 c7             	mov    rdi,rax
  61c3b3:	e8 82 fe ff ff       	call   61c23a
  61c3b8:	48 89 c1             	mov    rcx,rax
  61c3bb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c3c2:	48 89 da             	mov    rdx,rbx
  61c3c5:	48 89 ce             	mov    rsi,rcx
  61c3c8:	48 89 c7             	mov    rdi,rax
  61c3cb:	e8 d8 0f e4 ff       	call   45d3a8
  61c3d0:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  61c3d3:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  61c3d7:	74 0e                	je     61c3e7
  61c3d9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61c3dd:	48 89 c7             	mov    rdi,rax
  61c3e0:	e8 a3 d5 ff ff       	call   619988
  61c3e5:	eb 0c                	jmp    61c3f3
  61c3e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  61c3eb:	48 89 c7             	mov    rdi,rax
  61c3ee:	e8 83 d5 ff ff       	call   619976
  61c3f3:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  61c3f7:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  61c3fc:	0f 95 c0             	setne  al
  61c3ff:	84 c0                	test   al,al
  61c401:	75 85                	jne    61c388
  61c403:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  61c407:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  61c40e:	48 89 d6             	mov    rsi,rdx
  61c411:	48 89 c7             	mov    rdi,rax
  61c414:	e8 f9 e1 ff ff       	call   61a612
  61c419:	80 7d ef 00          	cmp    BYTE PTR [rbp-0x11],0x0
  61c41d:	0f 84 ab 00 00 00    	je     61c4ce
  61c423:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c42a:	48 89 c7             	mov    rdi,rax
  61c42d:	e8 50 fb ff ff       	call   61bf82
  61c432:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  61c439:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  61c440:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  61c447:	48 89 d6             	mov    rsi,rdx
  61c44a:	48 89 c7             	mov    rdi,rax
  61c44d:	e8 56 c5 ff ff       	call   6189a8
  61c452:	84 c0                	test   al,al
  61c454:	74 69                	je     61c4bf
  61c456:	c6 85 7f ff ff ff 01 	mov    BYTE PTR [rbp-0x81],0x1
  61c45d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  61c461:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  61c465:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  61c46c:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c473:	48 89 de             	mov    rsi,rbx
  61c476:	48 89 c7             	mov    rdi,rax
  61c479:	e8 e0 fd ff ff       	call   61c25e
  61c47e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  61c482:	48 8d 95 7f ff ff ff 	lea    rdx,[rbp-0x81]
  61c489:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  61c48d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  61c494:	48 89 ce             	mov    rsi,rcx
  61c497:	48 89 c7             	mov    rdi,rax
  61c49a:	e8 6b 0c 00 00       	call   61d10a
  61c49f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  61c4a6:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  61c4ad:	0f b6 85 68 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x98]
  61c4b4:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  61c4ba:	e9 dd 00 00 00       	jmp    61c59c
  61c4bf:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  61c4c6:	48 89 c7             	mov    rdi,rax
  61c4c9:	e8 6a 0c 00 00       	call   61d138
  61c4ce:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  61c4d5:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  61c4d9:	48 89 d6             	mov    rsi,rdx
  61c4dc:	48 89 c7             	mov    rdi,rax
  61c4df:	e8 56 fd ff ff       	call   61c23a
  61c4e4:	48 89 c3             	mov    rbx,rax
  61c4e7:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  61c4ee:	48 89 c7             	mov    rdi,rax
  61c4f1:	e8 f0 e0 ff ff       	call   61a5e6
  61c4f6:	48 89 c1             	mov    rcx,rax
  61c4f9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c500:	48 89 da             	mov    rdx,rbx
  61c503:	48 89 ce             	mov    rsi,rcx
  61c506:	48 89 c7             	mov    rdi,rax
  61c509:	e8 9a 0e e4 ff       	call   45d3a8
  61c50e:	84 c0                	test   al,al
  61c510:	74 57                	je     61c569
  61c512:	c6 45 af 01          	mov    BYTE PTR [rbp-0x51],0x1
  61c516:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  61c51a:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  61c51e:	48 8b 8d 20 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xe0]
  61c525:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  61c52c:	48 89 de             	mov    rsi,rbx
  61c52f:	48 89 c7             	mov    rdi,rax
  61c532:	e8 27 fd ff ff       	call   61c25e
  61c537:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  61c53b:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  61c53f:	48 8d 4d b0          	lea    rcx,[rbp-0x50]
  61c543:	48 8d 45 90          	lea    rax,[rbp-0x70]
  61c547:	48 89 ce             	mov    rsi,rcx
  61c54a:	48 89 c7             	mov    rdi,rax
  61c54d:	e8 b8 0b 00 00       	call   61d10a
  61c552:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  61c556:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  61c55d:	0f b6 45 98          	movzx  eax,BYTE PTR [rbp-0x68]
  61c561:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  61c567:	eb 33                	jmp    61c59c
  61c569:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  61c56d:	48 8d 55 d7          	lea    rdx,[rbp-0x29]
  61c571:	48 8d 8d 30 ff ff ff 	lea    rcx,[rbp-0xd0]
  61c578:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  61c57c:	48 89 ce             	mov    rsi,rcx
  61c57f:	48 89 c7             	mov    rdi,rax
  61c582:	e8 83 0b 00 00       	call   61d10a
  61c587:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  61c58b:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  61c592:	0f b6 45 c8          	movzx  eax,BYTE PTR [rbp-0x38]
  61c596:	88 85 58 ff ff ff    	mov    BYTE PTR [rbp-0xa8],al
  61c59c:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  61c5a3:	8b 95 58 ff ff ff    	mov    edx,DWORD PTR [rbp-0xa8]
  61c5a9:	48 81 c4 e8 00 00 00 	add    rsp,0xe8
  61c5b0:	5b                   	pop    rbx
  61c5b1:	c9                   	leave
  61c5b2:	c3                   	ret
