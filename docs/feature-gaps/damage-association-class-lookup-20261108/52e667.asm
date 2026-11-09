  52e667:	55                   	push   rbp
  52e668:	48 89 e5             	mov    rbp,rsp
  52e66b:	48 83 ec 20          	sub    rsp,0x20
  52e66f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  52e673:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52e677:	48 89 c7             	mov    rdi,rax
  52e67a:	e8 3a 06 00 00       	call   52ecb9
  52e67f:	48 89 c2             	mov    rdx,rax
  52e682:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  52e686:	48 89 d6             	mov    rsi,rdx
  52e689:	48 89 c7             	mov    rdi,rax
  52e68c:	e8 39 00 00 00       	call   52e6ca
  52e691:	c9                   	leave
  52e692:	c3                   	ret
