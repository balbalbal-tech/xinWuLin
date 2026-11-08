Static verified ELF disassembly; nearest-symbol annotations removed.

  f60f78:	55                   	push   rbp
  f60f79:	48 89 e5             	mov    rbp,rsp
  f60f7c:	48 83 ec 10          	sub    rsp,0x10
  f60f80:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f60f84:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60f88:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f60f8b:	48 85 c0             	test   rax,rax
  f60f8e:	74 30                	je     f60fc0
  f60f90:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60f94:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f60f97:	48 89 c7             	mov    rdi,rax
  f60f9a:	e8 21 34 3f 00       	call   13543c0
  f60f9f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fa3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f60faa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fae:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f60fb5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fb9:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f60fc0:	c9                   	leave
  f60fc1:	c3                   	ret
