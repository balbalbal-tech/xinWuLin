  61ced0:	55                   	push   rbp
  61ced1:	48 89 e5             	mov    rbp,rsp
  61ced4:	48 83 ec 10          	sub    rsp,0x10
  61ced8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61cedc:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61cee0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61cee4:	48 89 c7             	mov    rdi,rax
  61cee7:	e8 82 04 00 00       	call   61d36e
  61ceec:	c9                   	leave
  61ceed:	c3                   	ret
