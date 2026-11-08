  955fdb:	55                   	push   rbp
  955fdc:	48 89 e5             	mov    rbp,rsp
  955fdf:	53                   	push   rbx
  955fe0:	48 83 ec 18          	sub    rsp,0x18
  955fe4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  955fe8:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  955fec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  955ff0:	48 89 c7             	mov    rdi,rax
  955ff3:	e8 04 08 00 00       	call   9567fc
  955ff8:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  955ffb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  955fff:	48 89 c7             	mov    rdi,rax
  956002:	e8 f5 07 00 00       	call   9567fc
  956007:	48 8b 00             	mov    rax,QWORD PTR [rax]
  95600a:	48 39 c3             	cmp    rbx,rax
  95600d:	0f 95 c0             	setne  al
  956010:	48 83 c4 18          	add    rsp,0x18
  956014:	5b                   	pop    rbx
  956015:	c9                   	leave
  956016:	c3                   	ret
