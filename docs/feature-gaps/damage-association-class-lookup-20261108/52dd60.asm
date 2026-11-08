  52dd60:	55                   	push   rbp
  52dd61:	48 89 e5             	mov    rbp,rsp
  52dd64:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52dd68:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52dd6c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  52dd70:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52dd74:	48 89 10             	mov    QWORD PTR [rax],rdx
  52dd77:	c9                   	leave
  52dd78:	c3                   	ret
