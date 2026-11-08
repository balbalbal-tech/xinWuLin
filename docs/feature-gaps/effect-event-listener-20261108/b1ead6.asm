Static verified ELF disassembly; nearest-symbol annotations removed.

  b1ead6:	55                   	push   rbp
  b1ead7:	48 89 e5             	mov    rbp,rsp
  b1eada:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b1eade:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b1eae2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  b1eae5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b1eae9:	48 39 c2             	cmp    rdx,rax
  b1eaec:	0f 94 c0             	sete   al
  b1eaef:	c9                   	leave
  b1eaf0:	c3                   	ret
