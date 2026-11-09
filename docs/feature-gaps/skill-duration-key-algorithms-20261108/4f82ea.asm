  4f82ea:	55                   	push   rbp
  4f82eb:	48 89 e5             	mov    rbp,rsp
  4f82ee:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f82f2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f82f6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f82fa:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4f82fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f8301:	48 89 10             	mov    QWORD PTR [rax],rdx
  4f8304:	c9                   	leave
  4f8305:	c3                   	ret
