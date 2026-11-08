  5d9e4a:	55                   	push   rbp
  5d9e4b:	48 89 e5             	mov    rbp,rsp
  5d9e4e:	48 83 ec 20          	sub    rsp,0x20
  5d9e52:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d9e56:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5d9e5a:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5d9e5e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d9e62:	48 89 c7             	mov    rdi,rax
  5d9e65:	e8 56 a5 d7 00       	call   13543c0
  5d9e6a:	c9                   	leave
  5d9e6b:	c3                   	ret
