  4a2a40:	55                   	push   rbp
  4a2a41:	48 89 e5             	mov    rbp,rsp
  4a2a44:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4a2a48:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4a2a4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a2a50:	8b 10                	mov    edx,DWORD PTR [rax]
  4a2a52:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a2a56:	8b 00                	mov    eax,DWORD PTR [rax]
  4a2a58:	39 c2                	cmp    edx,eax
  4a2a5a:	7d 06                	jge    4a2a62
  4a2a5c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4a2a60:	eb 04                	jmp    4a2a66
  4a2a62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a2a66:	c9                   	leave
  4a2a67:	c3                   	ret
