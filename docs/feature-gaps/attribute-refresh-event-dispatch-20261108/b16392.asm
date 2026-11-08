  b16392:	55                   	push   rbp
  b16393:	48 89 e5             	mov    rbp,rsp
  b16396:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b1639a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  b1639e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b163a2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b163a5:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  b163a9:	48 c1 e2 03          	shl    rdx,0x3
  b163ad:	48 01 d0             	add    rax,rdx
  b163b0:	c9                   	leave
  b163b1:	c3                   	ret
