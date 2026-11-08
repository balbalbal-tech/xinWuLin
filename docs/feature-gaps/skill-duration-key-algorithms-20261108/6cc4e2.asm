  6cc4e2:	55                   	push   rbp
  6cc4e3:	48 89 e5             	mov    rbp,rsp
  6cc4e6:	53                   	push   rbx
  6cc4e7:	48 83 ec 68          	sub    rsp,0x68
  6cc4eb:	48 89 7d b0          	mov    QWORD PTR [rbp-0x50],rdi
  6cc4ef:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  6cc4f3:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6cc4f7:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cc4fb:	48 89 d6             	mov    rsi,rdx
  6cc4fe:	48 89 c7             	mov    rdi,rax
  6cc501:	e8 83 8e e2 ff       	call   4f5389
  6cc506:	84 c0                	test   al,al
  6cc508:	0f 85 d9 00 00 00    	jne    6cc5e7
  6cc50e:	48 c7 45 e0 01 00 00 	mov    QWORD PTR [rbp-0x20],0x1
  6cc515:	00
  6cc516:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6cc51a:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cc51e:	48 89 d6             	mov    rsi,rdx
  6cc521:	48 89 c7             	mov    rdi,rax
  6cc524:	e8 bf fd fe ff       	call   6bc2e8
  6cc529:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6cc52d:	e9 98 00 00 00       	jmp    6cc5ca
  6cc532:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6cc536:	48 89 c7             	mov    rdi,rax
  6cc539:	e8 f8 f2 e2 ff       	call   4fb836
  6cc53e:	8b 00                	mov    eax,DWORD PTR [rax]
  6cc540:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6cc543:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cc547:	48 89 c7             	mov    rdi,rax
  6cc54a:	e8 e7 f2 e2 ff       	call   4fb836
  6cc54f:	48 89 c2             	mov    rdx,rax
  6cc552:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  6cc556:	48 89 c6             	mov    rsi,rax
  6cc559:	48 8d 7d 10          	lea    rdi,[rbp+0x10]
  6cc55d:	e8 98 0a 00 00       	call   6ccffa
  6cc562:	84 c0                	test   al,al
  6cc564:	74 44                	je     6cc5aa
  6cc566:	48 c7 45 e8 01 00 00 	mov    QWORD PTR [rbp-0x18],0x1
  6cc56d:	00
  6cc56e:	48 8d 55 e8          	lea    rdx,[rbp-0x18]
  6cc572:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6cc576:	48 89 d6             	mov    rsi,rdx
  6cc579:	48 89 c7             	mov    rdi,rax
  6cc57c:	e8 67 fd fe ff       	call   6bc2e8
  6cc581:	48 89 c2             	mov    rdx,rax
  6cc584:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6cc588:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6cc58c:	48 89 ce             	mov    rsi,rcx
  6cc58f:	48 89 c7             	mov    rdi,rax
  6cc592:	e8 08 0b 00 00       	call   6cd09f
  6cc597:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cc59b:	48 89 c7             	mov    rdi,rax
  6cc59e:	e8 93 f2 e2 ff       	call   4fb836
  6cc5a3:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6cc5a6:	89 10                	mov    DWORD PTR [rax],edx
  6cc5a8:	eb 14                	jmp    6cc5be
  6cc5aa:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6cc5ad:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6cc5b1:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6cc5b4:	89 d6                	mov    esi,edx
  6cc5b6:	48 89 c7             	mov    rdi,rax
  6cc5b9:	e8 27 0b 00 00       	call   6cd0e5
  6cc5be:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6cc5c2:	48 89 c7             	mov    rdi,rax
  6cc5c5:	e8 26 fa e2 ff       	call   4fbff0
  6cc5ca:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6cc5ce:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6cc5d2:	48 89 d6             	mov    rsi,rdx
  6cc5d5:	48 89 c7             	mov    rdi,rax
  6cc5d8:	e8 70 8d e2 ff       	call   4f534d
  6cc5dd:	84 c0                	test   al,al
  6cc5df:	0f 85 4d ff ff ff    	jne    6cc532
  6cc5e5:	eb 01                	jmp    6cc5e8
  6cc5e7:	90                   	nop
  6cc5e8:	48 83 c4 68          	add    rsp,0x68
  6cc5ec:	5b                   	pop    rbx
  6cc5ed:	c9                   	leave
  6cc5ee:	c3                   	ret
