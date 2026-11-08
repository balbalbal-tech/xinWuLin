  52d1fc:	55                   	push   rbp
  52d1fd:	48 89 e5             	mov    rbp,rsp
  52d200:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  52d204:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  52d208:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  52d20c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  52d20f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d213:	48 8b 00             	mov    rax,QWORD PTR [rax]
  52d216:	48 39 c2             	cmp    rdx,rax
  52d219:	0f 94 c0             	sete   al
  52d21c:	c9                   	leave
  52d21d:	c3                   	ret
