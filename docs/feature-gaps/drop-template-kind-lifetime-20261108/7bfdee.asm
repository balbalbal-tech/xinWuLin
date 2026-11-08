  7bfdee:	55                   	push   rbp
  7bfdef:	48 89 e5             	mov    rbp,rsp
  7bfdf2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7bfdf6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  7bfdfa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7bfdfe:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  7bfe01:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7bfe05:	48 8b 00             	mov    rax,QWORD PTR [rax]
  7bfe08:	48 39 c2             	cmp    rdx,rax
  7bfe0b:	0f 95 c0             	setne  al
  7bfe0e:	c9                   	leave
  7bfe0f:	c3                   	ret
