  4be8c0:	55                   	push   rbp
  4be8c1:	48 89 e5             	mov    rbp,rsp
  4be8c4:	48 83 ec 10          	sub    rsp,0x10
  4be8c8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4be8cc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4be8d0:	48 83 c0 18          	add    rax,0x18
  4be8d4:	48 89 c7             	mov    rdi,rax
  4be8d7:	e8 8e b3 ff ff       	call   4b9c6a
  4be8dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4be8e0:	48 89 c7             	mov    rdi,rax
  4be8e3:	e8 82 b3 ff ff       	call   4b9c6a
  4be8e8:	c9                   	leave
  4be8e9:	c3                   	ret
