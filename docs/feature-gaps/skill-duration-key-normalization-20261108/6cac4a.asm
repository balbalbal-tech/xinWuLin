  6cac4a:	55                   	push   rbp
  6cac4b:	48 89 e5             	mov    rbp,rsp
  6cac4e:	48 83 ec 30          	sub    rsp,0x30
  6cac52:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6cac56:	48 c7 45 e8 01 00 00 	mov    QWORD PTR [rbp-0x18],0x1
  6cac5d:	00
  6cac5e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6cac62:	48 89 c7             	mov    rdi,rax
  6cac65:	e8 78 a6 e2 ff       	call   4f52e2
  6cac6a:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6cac6e:	48 8d 55 e8          	lea    rdx,[rbp-0x18]
  6cac72:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  6cac76:	48 89 d6             	mov    rsi,rdx
  6cac79:	48 89 c7             	mov    rdi,rax
  6cac7c:	e8 e1 05 00 00       	call   6cb262
  6cac81:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6cac85:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cac89:	48 89 c7             	mov    rdi,rax
  6cac8c:	e8 a5 0b e3 ff       	call   4fb836
  6cac91:	c9                   	leave
  6cac92:	c3                   	ret
