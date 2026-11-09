  955efc:	55                   	push   rbp
  955efd:	48 89 e5             	mov    rbp,rsp
  955f00:	48 83 ec 10          	sub    rsp,0x10
  955f04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  955f08:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  955f0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f10:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  955f14:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f18:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  955f1c:	48 39 c2             	cmp    rdx,rax
  955f1f:	74 31                	je     955f52
  955f21:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f25:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  955f29:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f2d:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955f31:	48 89 ce             	mov    rsi,rcx
  955f34:	48 89 c7             	mov    rdi,rax
  955f37:	e8 ba 03 00 00       	call   9562f6
  955f3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f40:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  955f44:	48 8d 50 54          	lea    rdx,[rax+0x54]
  955f48:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f4c:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  955f50:	eb 22                	jmp    955f74
  955f52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f56:	48 89 c7             	mov    rdi,rax
  955f59:	e8 54 00 00 00       	call   955fb2
  955f5e:	48 89 c1             	mov    rcx,rax
  955f61:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955f65:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955f69:	48 89 ce             	mov    rsi,rcx
  955f6c:	48 89 c7             	mov    rdi,rax
  955f6f:	e8 0a 04 00 00       	call   95637e
  955f74:	c9                   	leave
  955f75:	c3                   	ret
