Static verified ELF disassembly; nearest-symbol annotations removed.

  ccbaf6:	55                   	push   rbp
  ccbaf7:	48 89 e5             	mov    rbp,rsp
  ccbafa:	48 83 ec 20          	sub    rsp,0x20
  ccbafe:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  ccbb02:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  ccbb06:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  ccbb0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  ccbb0e:	48 89 c6             	mov    rsi,rax
  ccbb11:	bf 14 00 00 00       	mov    edi,0x14
  ccbb16:	e8 1b 16 79 ff       	call   45d136
  ccbb1b:	48 89 c2             	mov    rdx,rax
  ccbb1e:	48 85 d2             	test   rdx,rdx
  ccbb21:	74 18                	je     ccbb3b
  ccbb23:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  ccbb27:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  ccbb2a:	48 89 08             	mov    QWORD PTR [rax],rcx
  ccbb2d:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  ccbb31:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  ccbb35:	8b 52 10             	mov    edx,DWORD PTR [rdx+0x10]
  ccbb38:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  ccbb3b:	c9                   	leave
  ccbb3c:	c3                   	ret
