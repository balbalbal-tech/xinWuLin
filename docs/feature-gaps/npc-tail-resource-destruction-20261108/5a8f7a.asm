  5a8f7a:	55                   	push   rbp
  5a8f7b:	48 89 e5             	mov    rbp,rsp
  5a8f7e:	48 83 ec 20          	sub    rsp,0x20
  5a8f82:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8f86:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5a8f8a:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5a8f8e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a8f92:	48 89 c7             	mov    rdi,rax
  5a8f95:	e8 26 b4 da 00       	call   13543c0
  5a8f9a:	c9                   	leave
  5a8f9b:	c3                   	ret
