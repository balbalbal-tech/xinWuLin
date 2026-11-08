  5ffada:	55                   	push   rbp
  5ffadb:	48 89 e5             	mov    rbp,rsp
  5ffade:	48 83 ec 10          	sub    rsp,0x10
  5ffae2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5ffae6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffaea:	c6 80 ac 00 00 00 00 	mov    BYTE PTR [rax+0xac],0x0
  5ffaf1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffaf5:	c7 80 cc 00 00 00 00 	mov    DWORD PTR [rax+0xcc],0x0
  5ffafc:	00 00 00
  5ffaff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb03:	66 c7 80 d6 00 00 00 	mov    WORD PTR [rax+0xd6],0x0
  5ffb0a:	00 00
  5ffb0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb10:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  5ffb17:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb1b:	c7 80 38 01 00 00 00 	mov    DWORD PTR [rax+0x138],0x0
  5ffb22:	00 00 00
  5ffb25:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb29:	48 83 c0 70          	add    rax,0x70
  5ffb2d:	ba 3c 00 00 00       	mov    edx,0x3c
  5ffb32:	be 00 00 00 00       	mov    esi,0x0
  5ffb37:	48 89 c7             	mov    rdi,rax
  5ffb3a:	e8 29 b7 e4 ff       	call   44b268
  5ffb3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb43:	c6 80 94 00 00 00 20 	mov    BYTE PTR [rax+0x94],0x20
  5ffb4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb4e:	c7 80 3c 01 00 00 00 	mov    DWORD PTR [rax+0x13c],0x0
  5ffb55:	00 00 00
  5ffb58:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb5c:	c7 80 e8 00 00 00 00 	mov    DWORD PTR [rax+0xe8],0x0
  5ffb63:	00 00 00
  5ffb66:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb6a:	c7 80 ec 00 00 00 00 	mov    DWORD PTR [rax+0xec],0x0
  5ffb71:	00 00 00
  5ffb74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb78:	48 c7 80 d8 00 00 00 	mov    QWORD PTR [rax+0xd8],0x0
  5ffb7f:	00 00 00 00
  5ffb83:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ffb87:	48 c7 80 e0 00 00 00 	mov    QWORD PTR [rax+0xe0],0x0
  5ffb8e:	00 00 00 00
  5ffb92:	c9                   	leave
  5ffb93:	c3                   	ret
