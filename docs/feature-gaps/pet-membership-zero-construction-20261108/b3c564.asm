  b3c564:	55                   	push   rbp
  b3c565:	48 89 e5             	mov    rbp,rsp
  b3c568:	48 83 ec 10          	sub    rsp,0x10
  b3c56c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b3c570:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b3c574:	ba 24 00 00 00       	mov    edx,0x24
  b3c579:	be 00 00 00 00       	mov    esi,0x0
  b3c57e:	48 89 c7             	mov    rdi,rax
  b3c581:	e8 e2 ec 90 ff       	call   44b268
  b3c586:	c9                   	leave
  b3c587:	c3                   	ret
