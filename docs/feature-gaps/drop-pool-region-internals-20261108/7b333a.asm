  7b333a:	55                   	push   rbp
  7b333b:	48 89 e5             	mov    rbp,rsp
  7b333e:	48 83 ec 10          	sub    rsp,0x10
  7b3342:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7b3346:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7b334a:	48 83 c0 18          	add    rax,0x18
  7b334e:	be 00 00 00 00       	mov    esi,0x0
  7b3353:	48 89 c7             	mov    rdi,rax
  7b3356:	e8 2b e0 7a 00       	call   f61386
  7b335b:	c9                   	leave
  7b335c:	c3                   	ret
