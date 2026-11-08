  4fb912:	55                   	push   rbp
  4fb913:	48 89 e5             	mov    rbp,rsp
  4fb916:	53                   	push   rbx
  4fb917:	48 83 ec 18          	sub    rsp,0x18
  4fb91b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4fb91f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4fb923:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4fb927:	48 89 c7             	mov    rdi,rax
  4fb92a:	e8 cb cb ff ff       	call   4f84fa
  4fb92f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4fb932:	48 89 c3             	mov    rbx,rax
  4fb935:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4fb939:	48 89 c7             	mov    rdi,rax
  4fb93c:	e8 b9 cb ff ff       	call   4f84fa
  4fb941:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4fb944:	48 89 da             	mov    rdx,rbx
  4fb947:	48 29 c2             	sub    rdx,rax
  4fb94a:	48 89 d0             	mov    rax,rdx
  4fb94d:	48 c1 f8 02          	sar    rax,0x2
  4fb951:	48 83 c4 18          	add    rsp,0x18
  4fb955:	5b                   	pop    rbx
  4fb956:	c9                   	leave
  4fb957:	c3                   	ret
