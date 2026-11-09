  b2e57c:	55                   	push   rbp
  b2e57d:	48 89 e5             	mov    rbp,rsp
  b2e580:	48 83 ec 20          	sub    rsp,0x20
  b2e584:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  b2e588:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2e58c:	48 8d 15 8d 98 36 01 	lea    rdx,[rip+0x136988d]        # 1e97e20
  b2e593:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  b2e597:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2e59b:	c7 40 10 03 00 00 00 	mov    DWORD PTR [rax+0x10],0x3
  b2e5a2:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  b2e5a9:	eb 3a                	jmp    b2e5e5
  b2e5ab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2e5af:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  b2e5b3:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  b2e5b6:	48 63 d0             	movsxd rdx,eax
  b2e5b9:	48 89 d0             	mov    rax,rdx
  b2e5bc:	48 01 c0             	add    rax,rax
  b2e5bf:	48 01 d0             	add    rax,rdx
  b2e5c2:	48 c1 e0 03          	shl    rax,0x3
  b2e5c6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  b2e5ca:	48 89 c1             	mov    rcx,rax
  b2e5cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2e5d1:	ba 01 00 00 00       	mov    edx,0x1
  b2e5d6:	48 89 ce             	mov    rsi,rcx
  b2e5d9:	48 89 c7             	mov    rdi,rax
  b2e5dc:	e8 8b 1c fe ff       	call   b1026c
  b2e5e1:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  b2e5e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2e5e9:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  b2e5ec:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  b2e5ef:	0f 9f c0             	setg   al
  b2e5f2:	84 c0                	test   al,al
  b2e5f4:	75 b5                	jne    b2e5ab
  b2e5f6:	b8 01 00 00 00       	mov    eax,0x1
  b2e5fb:	c9                   	leave
  b2e5fc:	c3                   	ret
