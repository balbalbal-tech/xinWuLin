  6cb262:	55                   	push   rbp
  6cb263:	48 89 e5             	mov    rbp,rsp
  6cb266:	48 83 ec 20          	sub    rsp,0x20
  6cb26a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6cb26e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6cb272:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6cb276:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6cb279:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cb27d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6cb280:	48 c1 e0 02          	shl    rax,0x2
  6cb284:	48 f7 d8             	neg    rax
  6cb287:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6cb28b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6cb28f:	48 8d 55 f8          	lea    rdx,[rbp-0x8]
  6cb293:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6cb297:	48 89 d6             	mov    rsi,rdx
  6cb29a:	48 89 c7             	mov    rdi,rax
  6cb29d:	e8 48 d0 e2 ff       	call   4f82ea
  6cb2a2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6cb2a6:	c9                   	leave
  6cb2a7:	c3                   	ret
