  4fbff0:	55                   	push   rbp
  4fbff1:	48 89 e5             	mov    rbp,rsp
  4fbff4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4fbff8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4fbffc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4fbfff:	48 8d 50 04          	lea    rdx,[rax+0x4]
  4fc003:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4fc007:	48 89 10             	mov    QWORD PTR [rax],rdx
  4fc00a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4fc00e:	c9                   	leave
  4fc00f:	c3                   	ret
