  5a8cb0:	55                   	push   rbp
  5a8cb1:	48 89 e5             	mov    rbp,rsp
  5a8cb4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a8cb8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5a8cbc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a8cc0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5a8cc3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8cc7:	48 89 10             	mov    QWORD PTR [rax],rdx
  5a8cca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a8cce:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  5a8cd2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8cd6:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  5a8cda:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a8cde:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  5a8ce2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8ce6:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  5a8cea:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5a8cee:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  5a8cf2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a8cf6:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  5a8cfa:	c9                   	leave
  5a8cfb:	c3                   	ret
