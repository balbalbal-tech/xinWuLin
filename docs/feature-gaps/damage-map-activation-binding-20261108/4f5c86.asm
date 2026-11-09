  4f5c86:	55                   	push   rbp
  4f5c87:	48 89 e5             	mov    rbp,rsp
  4f5c8a:	53                   	push   rbx
  4f5c8b:	48 83 ec 18          	sub    rsp,0x18
  4f5c8f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5c93:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5c97:	48 89 c7             	mov    rdi,rax
  4f5c9a:	e8 0d 06 00 00       	call   4f62ac
  4f5c9f:	48 89 c2             	mov    rdx,rax
  4f5ca2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5ca6:	48 89 d6             	mov    rsi,rdx
  4f5ca9:	48 89 c7             	mov    rdi,rax
  4f5cac:	e8 91 05 00 00       	call   4f6242
  4f5cb1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5cb5:	48 89 c7             	mov    rdi,rax
  4f5cb8:	e8 5d 39 00 00       	call   4f961a
  4f5cbd:	48 89 c3             	mov    rbx,rax
  4f5cc0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5cc4:	48 89 c7             	mov    rdi,rax
  4f5cc7:	e8 2c 37 00 00       	call   4f93f8
  4f5ccc:	48 89 03             	mov    QWORD PTR [rbx],rax
  4f5ccf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5cd3:	48 89 c7             	mov    rdi,rax
  4f5cd6:	e8 51 39 00 00       	call   4f962c
  4f5cdb:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4f5ce2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5ce6:	48 89 c7             	mov    rdi,rax
  4f5ce9:	e8 50 39 00 00       	call   4f963e
  4f5cee:	48 89 c3             	mov    rbx,rax
  4f5cf1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5cf5:	48 89 c7             	mov    rdi,rax
  4f5cf8:	e8 fb 36 00 00       	call   4f93f8
  4f5cfd:	48 89 03             	mov    QWORD PTR [rbx],rax
  4f5d00:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f5d04:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  4f5d0b:	00
  4f5d0c:	48 83 c4 18          	add    rsp,0x18
  4f5d10:	5b                   	pop    rbx
  4f5d11:	c9                   	leave
  4f5d12:	c3                   	ret
