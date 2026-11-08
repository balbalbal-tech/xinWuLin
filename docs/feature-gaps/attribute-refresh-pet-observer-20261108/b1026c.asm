  b1026c:	55                   	push   rbp
  b1026d:	48 89 e5             	mov    rbp,rsp
  b10270:	48 83 ec 20          	sub    rsp,0x20
  b10274:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b10278:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  b1027c:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  b1027f:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  b10282:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  b10286:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b1028a:	48 89 c6             	mov    rsi,rax
  b1028d:	48 8b 05 b4 af 37 01 	mov    rax,QWORD PTR [rip+0x137afb4]        # 1e8b248
  b10294:	48 89 c7             	mov    rdi,rax
  b10297:	e8 b2 fc ff ff       	call   b0ff4e
  b1029c:	c9                   	leave
  b1029d:	c3                   	ret
