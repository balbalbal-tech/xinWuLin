  61a612:	55                   	push   rbp
  61a613:	48 89 e5             	mov    rbp,rsp
  61a616:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61a61a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61a61e:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  61a622:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61a626:	48 89 10             	mov    QWORD PTR [rax],rdx
  61a629:	c9                   	leave
  61a62a:	c3                   	ret
