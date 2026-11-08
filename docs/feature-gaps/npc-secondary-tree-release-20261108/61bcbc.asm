  61bcbc:	55                   	push   rbp
  61bcbd:	48 89 e5             	mov    rbp,rsp
  61bcc0:	48 83 ec 10          	sub    rsp,0x10
  61bcc4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61bcc8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61bccc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61bcd0:	48 89 c7             	mov    rdi,rax
  61bcd3:	e8 da ff ff ff       	call   61bcb2
  61bcd8:	c9                   	leave
  61bcd9:	c3                   	ret
