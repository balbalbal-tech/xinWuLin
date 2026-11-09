  52dd34:	55                   	push   rbp
  52dd35:	48 89 e5             	mov    rbp,rsp
  52dd38:	48 83 ec 20          	sub    rsp,0x20
  52dd3c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  52dd40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52dd44:	48 89 c7             	mov    rdi,rax
  52dd47:	e8 6b 09 00 00       	call   52e6b7
  52dd4c:	48 89 c2             	mov    rdx,rax
  52dd4f:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  52dd53:	48 89 d6             	mov    rsi,rdx
  52dd56:	48 89 c7             	mov    rdi,rax
  52dd59:	e8 6c 09 00 00       	call   52e6ca
  52dd5e:	c9                   	leave
  52dd5f:	c3                   	ret
