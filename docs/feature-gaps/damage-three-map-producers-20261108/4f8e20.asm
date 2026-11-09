  4f8e20:	55                   	push   rbp
  4f8e21:	48 89 e5             	mov    rbp,rsp
  4f8e24:	41 54                	push   r12
  4f8e26:	53                   	push   rbx
  4f8e27:	48 83 ec 10          	sub    rsp,0x10
  4f8e2b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f8e2f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4f8e33:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f8e37:	48 89 c7             	mov    rdi,rax
  4f8e3a:	e8 b9 05 00 00       	call   4f93f8
  4f8e3f:	49 89 c4             	mov    r12,rax
  4f8e42:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f8e46:	48 89 c7             	mov    rdi,rax
  4f8e49:	e8 5e d4 ff ff       	call   4f62ac
  4f8e4e:	48 89 c3             	mov    rbx,rax
  4f8e51:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4f8e55:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f8e59:	48 89 d1             	mov    rcx,rdx
  4f8e5c:	4c 89 e2             	mov    rdx,r12
  4f8e5f:	48 89 de             	mov    rsi,rbx
  4f8e62:	48 89 c7             	mov    rdi,rax
  4f8e65:	e8 a0 05 00 00       	call   4f940a
  4f8e6a:	48 83 c4 10          	add    rsp,0x10
  4f8e6e:	5b                   	pop    rbx
  4f8e6f:	41 5c                	pop    r12
  4f8e71:	c9                   	leave
  4f8e72:	c3                   	ret
