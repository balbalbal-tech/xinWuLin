Static verified ELF disassembly; nearest-symbol annotations removed.

  4a27ac:	55                   	push   rbp
  4a27ad:	48 89 e5             	mov    rbp,rsp
  4a27b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4a27b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27b8:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4a27bf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27c3:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4a27ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27ce:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  4a27d5:	c9                   	leave
  4a27d6:	c3                   	ret
