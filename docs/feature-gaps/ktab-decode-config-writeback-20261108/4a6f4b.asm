  4a6f4b:	55                   	push   rbp
  4a6f4c:	48 89 e5             	mov    rbp,rsp
  4a6f4f:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4a6f53:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4a6f57:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a6f5b:	8b 10                	mov    edx,DWORD PTR [rax]
  4a6f5d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a6f61:	8b 00                	mov    eax,DWORD PTR [rax]
  4a6f63:	39 c2                	cmp    edx,eax
  4a6f65:	73 06                	jae    4a6f6d
  4a6f67:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a6f6b:	eb 04                	jmp    4a6f71
  4a6f6d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a6f71:	c9                   	leave
  4a6f72:	c3                   	ret
