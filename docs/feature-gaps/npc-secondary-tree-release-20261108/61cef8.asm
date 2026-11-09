  61cef8:	55                   	push   rbp
  61cef9:	48 89 e5             	mov    rbp,rsp
  61cefc:	48 83 ec 20          	sub    rsp,0x20
  61cf00:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61cf04:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61cf08:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  61cf0c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61cf10:	48 89 c7             	mov    rdi,rax
  61cf13:	e8 a8 74 d3 00       	call   13543c0
  61cf18:	c9                   	leave
  61cf19:	c3                   	ret
