  5a8f38:	55                   	push   rbp
  5a8f39:	48 89 e5             	mov    rbp,rsp
  5a8f3c:	48 83 ec 10          	sub    rsp,0x10
  5a8f40:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8f44:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5a8f48:	bf 08 00 00 00       	mov    edi,0x8
  5a8f4d:	e8 a7 8c fe ff       	call   591bf9
  5a8f52:	48 89 c2             	mov    rdx,rax
  5a8f55:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8f59:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  5a8f5d:	48 89 ce             	mov    rsi,rcx
  5a8f60:	48 89 c7             	mov    rdi,rax
  5a8f63:	e8 12 00 00 00       	call   5a8f7a
  5a8f68:	c9                   	leave
  5a8f69:	c3                   	ret
