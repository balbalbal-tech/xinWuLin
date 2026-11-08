Static verified ELF disassembly; nearest-symbol annotations removed.

  cc8900:	55                   	push   rbp
  cc8901:	48 89 e5             	mov    rbp,rsp
  cc8904:	48 83 ec 10          	sub    rsp,0x10
  cc8908:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cc890c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cc8910:	ba 10 00 00 00       	mov    edx,0x10
  cc8915:	be 00 00 00 00       	mov    esi,0x0
  cc891a:	48 89 c7             	mov    rdi,rax
  cc891d:	e8 46 29 78 ff       	call   44b268
  cc8922:	c9                   	leave
  cc8923:	c3                   	ret
