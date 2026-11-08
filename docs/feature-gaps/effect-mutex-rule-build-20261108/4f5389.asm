  4f5389:	55                   	push   rbp
  4f538a:	48 89 e5             	mov    rbp,rsp
  4f538d:	53                   	push   rbx
  4f538e:	48 83 ec 18          	sub    rsp,0x18
  4f5392:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f5396:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4f539a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f539e:	48 89 c7             	mov    rdi,rax
  4f53a1:	e8 54 31 00 00       	call   4f84fa
  4f53a6:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  4f53a9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4f53ad:	48 89 c7             	mov    rdi,rax
  4f53b0:	e8 45 31 00 00       	call   4f84fa
  4f53b5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4f53b8:	48 39 c3             	cmp    rbx,rax
  4f53bb:	0f 94 c0             	sete   al
  4f53be:	48 83 c4 18          	add    rsp,0x18
  4f53c2:	5b                   	pop    rbx
  4f53c3:	c9                   	leave
  4f53c4:	c3                   	ret
