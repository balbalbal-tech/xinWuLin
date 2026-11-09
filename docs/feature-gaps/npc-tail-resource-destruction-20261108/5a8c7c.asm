  5a8c7c:	55                   	push   rbp
  5a8c7d:	48 89 e5             	mov    rbp,rsp
  5a8c80:	53                   	push   rbx
  5a8c81:	48 83 ec 18          	sub    rsp,0x18
  5a8c85:	48 89 fb             	mov    rbx,rdi
  5a8c88:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  5a8c8c:	48 89 d8             	mov    rax,rbx
  5a8c8f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5a8c93:	48 83 c2 10          	add    rdx,0x10
  5a8c97:	48 89 d6             	mov    rsi,rdx
  5a8c9a:	48 89 c7             	mov    rdi,rax
  5a8c9d:	e8 0e 00 00 00       	call   5a8cb0
  5a8ca2:	48 89 d8             	mov    rax,rbx
  5a8ca5:	48 89 d8             	mov    rax,rbx
  5a8ca8:	48 83 c4 18          	add    rsp,0x18
  5a8cac:	5b                   	pop    rbx
  5a8cad:	c9                   	leave
  5a8cae:	c3                   	ret
