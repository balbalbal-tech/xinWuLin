  61ce6e:	55                   	push   rbp
  61ce6f:	48 89 e5             	mov    rbp,rsp
  61ce72:	48 83 ec 10          	sub    rsp,0x10
  61ce76:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61ce7a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61ce7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61ce82:	48 89 c7             	mov    rdi,rax
  61ce85:	e8 da 04 00 00       	call   61d364
  61ce8a:	c9                   	leave
  61ce8b:	c3                   	ret
