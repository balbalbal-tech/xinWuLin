  618aba:	55                   	push   rbp
  618abb:	48 89 e5             	mov    rbp,rsp
  618abe:	48 83 ec 30          	sub    rsp,0x30
  618ac2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  618ac6:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  618aca:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  618ace:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  618ad2:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  618ad6:	48 89 d6             	mov    rsi,rdx
  618ad9:	48 89 c7             	mov    rdi,rax
  618adc:	e8 a9 1b 00 00       	call   61a68a
  618ae1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  618ae5:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  618ae9:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  618aed:	48 89 ce             	mov    rsi,rcx
  618af0:	48 89 c7             	mov    rdi,rax
  618af3:	e8 ae 1b 00 00       	call   61a6a6
  618af8:	c9                   	leave
  618af9:	c3                   	ret
