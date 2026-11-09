  6cb410:	55                   	push   rbp
  6cb411:	48 89 e5             	mov    rbp,rsp
  6cb414:	41 55                	push   r13
  6cb416:	41 54                	push   r12
  6cb418:	53                   	push   rbx
  6cb419:	48 83 ec 48          	sub    rsp,0x48
  6cb41d:	48 89 7d c0          	mov    QWORD PTR [rbp-0x40],rdi
  6cb421:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  6cb425:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  6cb429:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  6cb42d:	48 89 d6             	mov    rsi,rdx
  6cb430:	48 89 c7             	mov    rdi,rax
  6cb433:	e8 da 04 e3 ff       	call   4fb912
  6cb438:	48 83 f8 10          	cmp    rax,0x10
  6cb43c:	0f 9f c0             	setg   al
  6cb43f:	84 c0                	test   al,al
  6cb441:	74 61                	je     6cb4a4
  6cb443:	48 c7 45 d0 10 00 00 	mov    QWORD PTR [rbp-0x30],0x10
  6cb44a:	00
  6cb44b:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  6cb44f:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6cb453:	48 89 d6             	mov    rsi,rdx
  6cb456:	48 89 c7             	mov    rdi,rax
  6cb459:	e8 8a 0e ff ff       	call   6bc2e8
  6cb45e:	48 89 c2             	mov    rdx,rax
  6cb461:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6cb465:	44 88 2c 24          	mov    BYTE PTR [rsp],r13b
  6cb469:	48 89 d6             	mov    rsi,rdx
  6cb46c:	48 89 c7             	mov    rdi,rax
  6cb46f:	e8 6e 10 00 00       	call   6cc4e2
  6cb474:	48 c7 45 d8 10 00 00 	mov    QWORD PTR [rbp-0x28],0x10
  6cb47b:	00
  6cb47c:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  6cb480:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6cb484:	48 89 d6             	mov    rsi,rdx
  6cb487:	48 89 c7             	mov    rdi,rax
  6cb48a:	e8 59 0e ff ff       	call   6bc2e8
  6cb48f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6cb493:	44 88 24 24          	mov    BYTE PTR [rsp],r12b
  6cb497:	48 89 d6             	mov    rsi,rdx
  6cb49a:	48 89 c7             	mov    rdi,rax
  6cb49d:	e8 4d 11 00 00       	call   6cc5ef
  6cb4a2:	eb 16                	jmp    6cb4ba
  6cb4a4:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6cb4a8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6cb4ac:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6cb4af:	48 89 d6             	mov    rsi,rdx
  6cb4b2:	48 89 c7             	mov    rdi,rax
  6cb4b5:	e8 28 10 00 00       	call   6cc4e2
  6cb4ba:	48 83 c4 48          	add    rsp,0x48
  6cb4be:	5b                   	pop    rbx
  6cb4bf:	41 5c                	pop    r12
  6cb4c1:	41 5d                	pop    r13
  6cb4c3:	c9                   	leave
  6cb4c4:	c3                   	ret
