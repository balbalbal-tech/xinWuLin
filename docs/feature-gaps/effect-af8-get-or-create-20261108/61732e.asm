  61732e:	55                   	push   rbp
  61732f:	48 89 e5             	mov    rbp,rsp
  617332:	41 54                	push   r12
  617334:	53                   	push   rbx
  617335:	48 81 ec c0 00 00 00 	sub    rsp,0xc0
  61733c:	48 89 bd 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rdi
  617343:	48 89 b5 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rsi
  61734a:	48 8b 95 30 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd0]
  617351:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  617358:	48 89 d6             	mov    rsi,rdx
  61735b:	48 89 c7             	mov    rdi,rax
  61735e:	e8 ef 15 00 00       	call   618952
  617363:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  61736a:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  617371:	48 89 c7             	mov    rdi,rax
  617374:	e8 b1 fe ff ff       	call   61722a
  617379:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  617380:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  617387:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  61738e:	48 89 d6             	mov    rsi,rdx
  617391:	48 89 c7             	mov    rdi,rax
  617394:	e8 0f 16 00 00       	call   6189a8
  617399:	84 c0                	test   al,al
  61739b:	75 47                	jne    6173e4
  61739d:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6173a4:	48 89 c7             	mov    rdi,rax
  6173a7:	e8 e6 15 00 00       	call   618992
  6173ac:	48 89 c3             	mov    rbx,rax
  6173af:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  6173b6:	48 89 c7             	mov    rdi,rax
  6173b9:	e8 ba 15 00 00       	call   618978
  6173be:	88 85 5f ff ff ff    	mov    BYTE PTR [rbp-0xa1],al
  6173c4:	48 8b 8d 30 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd0]
  6173cb:	48 8d 85 5f ff ff ff 	lea    rax,[rbp-0xa1]
  6173d2:	48 89 da             	mov    rdx,rbx
  6173d5:	48 89 ce             	mov    rsi,rcx
  6173d8:	48 89 c7             	mov    rdi,rax
  6173db:	e8 c8 5f e4 ff       	call   45d3a8
  6173e0:	84 c0                	test   al,al
  6173e2:	74 07                	je     6173eb
  6173e4:	b8 01 00 00 00       	mov    eax,0x1
  6173e9:	eb 05                	jmp    6173f0
  6173eb:	b8 00 00 00 00       	mov    eax,0x0
  6173f0:	84 c0                	test   al,al
  6173f2:	0f 84 cc 00 00 00    	je     6174c4
  6173f8:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  6173fc:	b8 00 00 00 00       	mov    eax,0x0
  617401:	b9 07 00 00 00       	mov    ecx,0x7
  617406:	48 89 d7             	mov    rdi,rdx
  617409:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  61740c:	48 89 fa             	mov    rdx,rdi
  61740f:	66 89 02             	mov    WORD PTR [rdx],ax
  617412:	48 83 c2 02          	add    rdx,0x2
  617416:	88 02                	mov    BYTE PTR [rdx],al
  617418:	48 83 c2 01          	add    rdx,0x1
  61741c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  617420:	48 89 c7             	mov    rdi,rax
  617423:	e8 54 fe ff ff       	call   61727c
  617428:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  61742c:	48 8b 8d 30 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd0]
  617433:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  61743a:	48 89 ce             	mov    rsi,rcx
  61743d:	48 89 c7             	mov    rdi,rax
  617440:	e8 3b 16 00 00       	call   618a80
  617445:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  61744c:	48 8b 8d 40 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xc0]
  617453:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  61745a:	48 89 ce             	mov    rsi,rcx
  61745d:	48 89 c7             	mov    rdi,rax
  617460:	e8 55 16 00 00       	call   618aba
  617465:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  61746c:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  617473:	48 89 c7             	mov    rdi,rax
  617476:	e8 95 fe ff ff       	call   617310
  61747b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  61747f:	48 89 c7             	mov    rdi,rax
  617482:	e8 21 fe ff ff       	call   6172a8
  617487:	eb 3b                	jmp    6174c4
  617489:	89 d3                	mov    ebx,edx
  61748b:	49 89 c4             	mov    r12,rax
  61748e:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  617495:	48 89 c7             	mov    rdi,rax
  617498:	e8 73 fe ff ff       	call   617310
  61749d:	4c 89 e0             	mov    rax,r12
  6174a0:	48 63 d3             	movsxd rdx,ebx
  6174a3:	eb 00                	jmp    6174a5
  6174a5:	89 d3                	mov    ebx,edx
  6174a7:	49 89 c4             	mov    r12,rax
  6174aa:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6174ae:	48 89 c7             	mov    rdi,rax
  6174b1:	e8 f2 fd ff ff       	call   6172a8
  6174b6:	4c 89 e0             	mov    rax,r12
  6174b9:	48 63 d3             	movsxd rdx,ebx
  6174bc:	48 89 c7             	mov    rdi,rax
  6174bf:	e8 64 43 e3 ff       	call   44b828
  6174c4:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  6174cb:	48 89 c7             	mov    rdi,rax
  6174ce:	e8 bf 14 00 00       	call   618992
  6174d3:	48 83 c0 08          	add    rax,0x8
  6174d7:	48 81 c4 c0 00 00 00 	add    rsp,0xc0
  6174de:	5b                   	pop    rbx
  6174df:	41 5c                	pop    r12
  6174e1:	c9                   	leave
  6174e2:	c3                   	ret
