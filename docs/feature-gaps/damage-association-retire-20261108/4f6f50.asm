  4f6f50:	55                   	push   rbp
  4f6f51:	48 89 e5             	mov    rbp,rsp
  4f6f54:	48 83 ec 10          	sub    rsp,0x10
  4f6f58:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f6f5c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f6f60:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f6f64:	48 89 c7             	mov    rdi,rax
  4f6f67:	e8 2e f8 ff ff       	call   4f679a
  4f6f6c:	48 89 c2             	mov    rdx,rax
  4f6f6f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f6f73:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4f6f77:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f6f7b:	48 89 ce             	mov    rsi,rcx
  4f6f7e:	48 89 c7             	mov    rdi,rax
  4f6f81:	e8 22 f8 ff ff       	call   4f67a8
  4f6f86:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f6f8a:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4f6f8e:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4f6f92:	c9                   	leave
  4f6f93:	c3                   	ret
