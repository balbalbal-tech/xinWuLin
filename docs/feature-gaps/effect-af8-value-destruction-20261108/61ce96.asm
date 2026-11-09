  61ce96:	55                   	push   rbp
  61ce97:	48 89 e5             	mov    rbp,rsp
  61ce9a:	48 83 ec 20          	sub    rsp,0x20
  61ce9e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61cea2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61cea6:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  61ceaa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61ceae:	48 89 c7             	mov    rdi,rax
  61ceb1:	e8 0a 75 d3 00       	call   13543c0
  61ceb6:	c9                   	leave
  61ceb7:	c3                   	ret
