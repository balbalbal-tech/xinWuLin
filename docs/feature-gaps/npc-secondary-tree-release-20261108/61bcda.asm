  61bcda:	55                   	push   rbp
  61bcdb:	48 89 e5             	mov    rbp,rsp
  61bcde:	48 83 ec 10          	sub    rsp,0x10
  61bce2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61bce6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61bcea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61bcee:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  61bcf2:	ba 01 00 00 00       	mov    edx,0x1
  61bcf7:	48 89 ce             	mov    rsi,rcx
  61bcfa:	48 89 c7             	mov    rdi,rax
  61bcfd:	e8 f6 11 00 00       	call   61cef8
  61bd02:	c9                   	leave
  61bd03:	c3                   	ret
