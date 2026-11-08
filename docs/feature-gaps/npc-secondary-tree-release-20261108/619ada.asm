  619ada:	55                   	push   rbp
  619adb:	48 89 e5             	mov    rbp,rsp
  619ade:	41 54                	push   r12
  619ae0:	53                   	push   rbx
  619ae1:	48 83 ec 20          	sub    rsp,0x20
  619ae5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  619ae9:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  619aed:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  619af1:	48 8d 58 20          	lea    rbx,[rax+0x20]
  619af5:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  619af9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  619afd:	48 89 d6             	mov    rsi,rdx
  619b00:	48 89 c7             	mov    rdi,rax
  619b03:	e8 54 21 00 00       	call   61bc5c
  619b08:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  619b0c:	48 89 de             	mov    rsi,rbx
  619b0f:	48 89 c7             	mov    rdi,rax
  619b12:	e8 a5 21 00 00       	call   61bcbc
  619b17:	eb 1f                	jmp    619b38
  619b19:	89 d3                	mov    ebx,edx
  619b1b:	49 89 c4             	mov    r12,rax
  619b1e:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  619b22:	48 89 c7             	mov    rdi,rax
  619b25:	e8 6e 21 00 00       	call   61bc98
  619b2a:	4c 89 e0             	mov    rax,r12
  619b2d:	48 63 d3             	movsxd rdx,ebx
  619b30:	48 89 c7             	mov    rdi,rax
  619b33:	e8 f0 1c e3 ff       	call   44b828
  619b38:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  619b3c:	48 89 c7             	mov    rdi,rax
  619b3f:	e8 54 21 00 00       	call   61bc98
  619b44:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  619b48:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  619b4c:	48 89 d6             	mov    rsi,rdx
  619b4f:	48 89 c7             	mov    rdi,rax
  619b52:	e8 83 21 00 00       	call   61bcda
  619b57:	48 83 c4 20          	add    rsp,0x20
  619b5b:	5b                   	pop    rbx
  619b5c:	41 5c                	pop    r12
  619b5e:	c9                   	leave
  619b5f:	c3                   	ret
