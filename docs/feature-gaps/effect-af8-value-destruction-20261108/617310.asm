  617310:	55                   	push   rbp
  617311:	48 89 e5             	mov    rbp,rsp
  617314:	48 83 ec 10          	sub    rsp,0x10
  617318:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61731c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  617320:	48 83 c0 08          	add    rax,0x8
  617324:	48 89 c7             	mov    rdi,rax
  617327:	e8 7c ff ff ff       	call   6172a8
  61732c:	c9                   	leave
  61732d:	c3                   	ret
