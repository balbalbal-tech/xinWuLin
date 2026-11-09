  4d4db8:	55                   	push   rbp
  4d4db9:	48 89 e5             	mov    rbp,rsp
  4d4dbc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4dc0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4dc4:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4d4dc8:	48 89 c2             	mov    rdx,rax
  4d4dcb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4dcf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d4dd2:	48 89 d1             	mov    rcx,rdx
  4d4dd5:	48 29 c1             	sub    rcx,rax
  4d4dd8:	48 89 c8             	mov    rax,rcx
  4d4ddb:	48 c1 f8 02          	sar    rax,0x2
  4d4ddf:	c9                   	leave
  4d4de0:	c3                   	ret
