Disassembly of section .text:

00000000004a6d4e:
  4a6d4e:	55                   	push   rbp
  4a6d4f:	48 89 e5             	mov    rbp,rsp
  4a6d52:	48 83 ec 20          	sub    rsp,0x20
  4a6d56:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4a6d5a:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4a6d61:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4a6d68:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6d6c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a6d70:	48 85 c0             	test   rax,rax
  4a6d73:	74 38                	je     4a6dad
  4a6d75:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6d79:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a6d7d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6d80:	48 83 c0 18          	add    rax,0x18
  4a6d84:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6d87:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a6d8b:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  4a6d8f:	48 89 d7             	mov    rdi,rdx
  4a6d92:	ff d0                	call   rax
  4a6d94:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4a6d97:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4a6d9b:	74 17                	je     4a6db4
  4a6d9d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6da1:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4a6da5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6da9:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  4a6dad:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  4a6db4:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4a6db7:	c9                   	leave
  4a6db8:	c3                   	ret
