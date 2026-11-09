  cd21f4:	55                   	push   rbp
  cd21f5:	48 89 e5             	mov    rbp,rsp
  cd21f8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  cd21fc:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  cd2200:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  cd2204:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  cd2207:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  cd220b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  cd220e:	48 39 c2             	cmp    rdx,rax
  cd2211:	0f 94 c0             	sete   al
  cd2214:	c9                   	leave
  cd2215:	c3                   	ret
