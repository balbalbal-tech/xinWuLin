Static verified ELF disassembly; nearest-symbol annotations removed.

  69ba00:	55                   	push   rbp
  69ba01:	48 89 e5             	mov    rbp,rsp
  69ba04:	48 83 ec 10          	sub    rsp,0x10
  69ba08:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  69ba0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  69ba10:	be 00 00 00 00       	mov    esi,0x0
  69ba15:	48 89 c7             	mov    rdi,rax
  69ba18:	e8 69 59 8c 00       	call   f61386
  69ba1d:	c9                   	leave
  69ba1e:	c3                   	ret
