  52d17a:	55                   	push   rbp
  52d17b:	48 89 e5             	mov    rbp,rsp
  52d17e:	48 83 ec 20          	sub    rsp,0x20
  52d182:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  52d186:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52d18a:	48 83 c0 08          	add    rax,0x8
  52d18e:	48 89 c2             	mov    rdx,rax
  52d191:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  52d195:	48 89 d6             	mov    rsi,rdx
  52d198:	48 89 c7             	mov    rdi,rax
  52d19b:	e8 c0 0b 00 00       	call   52dd60
  52d1a0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  52d1a4:	c9                   	leave
  52d1a5:	c3                   	ret
