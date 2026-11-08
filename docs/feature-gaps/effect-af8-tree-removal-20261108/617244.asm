  617244:	55                   	push   rbp
  617245:	48 89 e5             	mov    rbp,rsp
  617248:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61724c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  617250:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617254:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  617257:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  61725b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  61725e:	48 39 c2             	cmp    rdx,rax
  617261:	0f 95 c0             	setne  al
  617264:	c9                   	leave
  617265:	c3                   	ret
