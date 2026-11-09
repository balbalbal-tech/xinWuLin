  61bc5c:	55                   	push   rbp
  61bc5d:	48 89 e5             	mov    rbp,rsp
  61bc60:	41 54                	push   r12
  61bc62:	53                   	push   rbx
  61bc63:	48 83 ec 10          	sub    rsp,0x10
  61bc67:	48 89 fb             	mov    rbx,rdi
  61bc6a:	48 89 75 e8          	mov    QWORD PTR [rbp-0x18],rsi
  61bc6e:	49 89 dc             	mov    r12,rbx
  61bc71:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bc75:	48 89 c7             	mov    rdi,rax
  61bc78:	e8 45 12 00 00       	call   61cec2
  61bc7d:	48 89 c6             	mov    rsi,rax
  61bc80:	4c 89 e7             	mov    rdi,r12
  61bc83:	e8 48 12 00 00       	call   61ced0
  61bc88:	48 89 d8             	mov    rax,rbx
  61bc8b:	48 89 d8             	mov    rax,rbx
  61bc8e:	48 83 c4 10          	add    rsp,0x10
  61bc92:	5b                   	pop    rbx
  61bc93:	41 5c                	pop    r12
  61bc95:	c9                   	leave
  61bc96:	c3                   	ret
