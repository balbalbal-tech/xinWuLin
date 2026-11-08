  955f8c:	55                   	push   rbp
  955f8d:	48 89 e5             	mov    rbp,rsp
  955f90:	48 83 ec 20          	sub    rsp,0x20
  955f94:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  955f98:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  955f9c:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  955fa0:	48 89 d6             	mov    rsi,rdx
  955fa3:	48 89 c7             	mov    rdi,rax
  955fa6:	e8 35 08 00 00       	call   9567e0
  955fab:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955faf:	c9                   	leave
  955fb0:	c3                   	ret
