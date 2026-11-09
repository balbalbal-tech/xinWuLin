Static verified ELF disassembly; nearest-symbol annotations removed.

  cc963a:	55                   	push   rbp
  cc963b:	48 89 e5             	mov    rbp,rsp
  cc963e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cc9642:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cc9646:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cc9649:	48 83 c0 20          	add    rax,0x20
  cc964d:	c9                   	leave
  cc964e:	c3                   	ret
