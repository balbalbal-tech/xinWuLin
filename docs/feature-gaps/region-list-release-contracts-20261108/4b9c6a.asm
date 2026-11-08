  4b9c6a:	55                   	push   rbp
  4b9c6b:	48 89 e5             	mov    rbp,rsp
  4b9c6e:	48 83 ec 10          	sub    rsp,0x10
  4b9c72:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9c76:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9c7a:	48 8b 15 67 0c 9d 01 	mov    rdx,QWORD PTR [rip+0x19d0c67]        # 1e8a8e8
  4b9c81:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  4b9c85:	48 89 10             	mov    QWORD PTR [rax],rdx
  4b9c88:	b8 00 00 00 00       	mov    eax,0x0
  4b9c8d:	84 c0                	test   al,al
  4b9c8f:	74 0c                	je     4b9c9d
  4b9c91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9c95:	48 89 c7             	mov    rdi,rax
  4b9c98:	e8 23 a7 e9 00       	call   13543c0
  4b9c9d:	c9                   	leave
  4b9c9e:	c3                   	ret
