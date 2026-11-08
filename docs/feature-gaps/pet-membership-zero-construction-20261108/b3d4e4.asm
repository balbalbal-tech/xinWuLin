  b3d4e4:	55                   	push   rbp
  b3d4e5:	48 89 e5             	mov    rbp,rsp
  b3d4e8:	48 83 ec 20          	sub    rsp,0x20
  b3d4ec:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b3d4f0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  b3d4f4:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  b3d4f8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b3d4fc:	48 89 c6             	mov    rsi,rax
  b3d4ff:	bf 28 00 00 00       	mov    edi,0x28
  b3d504:	e8 2d fc 91 ff       	call   45d136
  b3d509:	48 89 c2             	mov    rdx,rax
  b3d50c:	48 85 d2             	test   rdx,rdx
  b3d50f:	74 2a                	je     b3d53b
  b3d511:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  b3d515:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  b3d518:	48 89 08             	mov    QWORD PTR [rax],rcx
  b3d51b:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  b3d51f:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  b3d523:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  b3d527:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  b3d52b:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  b3d52f:	48 89 48 18          	mov    QWORD PTR [rax+0x18],rcx
  b3d533:	48 8b 52 20          	mov    rdx,QWORD PTR [rdx+0x20]
  b3d537:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  b3d53b:	c9                   	leave
  b3d53c:	c3                   	ret
