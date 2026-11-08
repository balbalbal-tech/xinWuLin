  61bbb8:	55                   	push   rbp
  61bbb9:	48 89 e5             	mov    rbp,rsp
  61bbbc:	48 83 ec 10          	sub    rsp,0x10
  61bbc0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61bbc4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61bbc8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61bbcc:	48 89 c7             	mov    rdi,rax
  61bbcf:	e8 3c b7 ff ff       	call   617310
  61bbd4:	c9                   	leave
  61bbd5:	c3                   	ret
