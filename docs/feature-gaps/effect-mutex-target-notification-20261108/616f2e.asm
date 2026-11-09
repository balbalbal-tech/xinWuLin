  616f2e:	55                   	push   rbp
  616f2f:	48 89 e5             	mov    rbp,rsp
  616f32:	48 83 ec 10          	sub    rsp,0x10
  616f36:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  616f3a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  616f3e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  616f42:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  616f46:	48 89 d6             	mov    rsi,rdx
  616f49:	48 89 c7             	mov    rdi,rax
  616f4c:	e8 2f 12 00 00       	call   618180
  616f51:	c9                   	leave
  616f52:	c3                   	ret
