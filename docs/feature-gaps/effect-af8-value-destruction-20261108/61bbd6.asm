  61bbd6:	55                   	push   rbp
  61bbd7:	48 89 e5             	mov    rbp,rsp
  61bbda:	48 83 ec 10          	sub    rsp,0x10
  61bbde:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61bbe2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  61bbe6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61bbea:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  61bbee:	ba 01 00 00 00       	mov    edx,0x1
  61bbf3:	48 89 ce             	mov    rsi,rcx
  61bbf6:	48 89 c7             	mov    rdi,rax
  61bbf9:	e8 98 12 00 00       	call   61ce96
  61bbfe:	c9                   	leave
  61bbff:	c3                   	ret
