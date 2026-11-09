Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  6d85ac:	55                   	push   rbp
  6d85ad:	48 89 e5             	mov    rbp,rsp
  6d85b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d85b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d85b8:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6d85bb:	8d 50 ff             	lea    edx,[rax-0x1]
  6d85be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d85c2:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6d85c5:	c9                   	leave
  6d85c6:	c3                   	ret
