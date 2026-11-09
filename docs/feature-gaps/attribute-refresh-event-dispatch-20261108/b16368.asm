  b16368:	55                   	push   rbp
  b16369:	48 89 e5             	mov    rbp,rsp
  b1636c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b16370:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b16374:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  b16378:	48 89 c2             	mov    rdx,rax
  b1637b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b1637f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b16382:	48 89 d1             	mov    rcx,rdx
  b16385:	48 29 c1             	sub    rcx,rax
  b16388:	48 89 c8             	mov    rax,rcx
  b1638b:	48 c1 f8 03          	sar    rax,0x3
  b1638f:	c9                   	leave
  b16390:	c3                   	ret
