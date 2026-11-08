  72dbe6:	55                   	push   rbp
  72dbe7:	48 89 e5             	mov    rbp,rsp
  72dbea:	48 83 ec 10          	sub    rsp,0x10
  72dbee:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  72dbf2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dbf6:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  72dbfa:	48 85 c0             	test   rax,rax
  72dbfd:	74 34                	je     72dc33
  72dbff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc03:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  72dc07:	48 85 c0             	test   rax,rax
  72dc0a:	74 10                	je     72dc1c
  72dc0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc10:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  72dc14:	48 89 c7             	mov    rdi,rax
  72dc17:	e8 a4 67 c2 00       	call   13543c0
  72dc1c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc20:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  72dc27:	00
  72dc28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc2c:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  72dc33:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc37:	48 8b 00             	mov    rax,QWORD PTR [rax]
  72dc3a:	48 85 c0             	test   rax,rax
  72dc3d:	74 26                	je     72dc65
  72dc3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc43:	48 8b 00             	mov    rax,QWORD PTR [rax]
  72dc46:	48 85 c0             	test   rax,rax
  72dc49:	74 0f                	je     72dc5a
  72dc4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc4f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  72dc52:	48 89 c7             	mov    rdi,rax
  72dc55:	e8 66 67 c2 00       	call   13543c0
  72dc5a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  72dc5e:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  72dc65:	c9                   	leave
  72dc66:	c3                   	ret
