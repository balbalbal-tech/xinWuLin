  618952:	55                   	push   rbp
  618953:	48 89 e5             	mov    rbp,rsp
  618956:	48 83 ec 10          	sub    rsp,0x10
  61895a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61895e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  618962:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  618966:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61896a:	48 89 d6             	mov    rsi,rdx
  61896d:	48 89 c7             	mov    rdi,rax
  618970:	e8 b7 1c 00 00       	call   61a62c
  618975:	c9                   	leave
  618976:	c3                   	ret
