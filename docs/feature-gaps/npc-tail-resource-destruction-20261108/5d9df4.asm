  5d9df4:	55                   	push   rbp
  5d9df5:	48 89 e5             	mov    rbp,rsp
  5d9df8:	41 54                	push   r12
  5d9dfa:	53                   	push   rbx
  5d9dfb:	48 83 ec 10          	sub    rsp,0x10
  5d9dff:	48 89 fb             	mov    rbx,rdi
  5d9e02:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  5d9e06:	49 89 dc             	mov    r12,rbx
  5d9e09:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d9e0d:	48 89 c7             	mov    rdi,rax
  5d9e10:	e8 25 f1 ff ff       	call   5d8f3a
  5d9e15:	48 89 c6             	mov    rsi,rax
  5d9e18:	4c 89 e7             	mov    rdi,r12
  5d9e1b:	e8 f2 04 00 00       	call   5da312
  5d9e20:	48 89 d8             	mov    rax,rbx
  5d9e23:	48 89 d8             	mov    rax,rbx
  5d9e26:	48 83 c4 10          	add    rsp,0x10
  5d9e2a:	5b                   	pop    rbx
  5d9e2b:	41 5c                	pop    r12
  5d9e2d:	c9                   	leave
  5d9e2e:	c3                   	ret
