  4d4de2:	55                   	push   rbp
  4d4de3:	48 89 e5             	mov    rbp,rsp
  4d4de6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4dea:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4d4dee:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4df2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d4df5:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4d4df9:	48 c1 e2 02          	shl    rdx,0x2
  4d4dfd:	48 01 d0             	add    rax,rdx
  4d4e00:	c9                   	leave
  4d4e01:	c3                   	ret
