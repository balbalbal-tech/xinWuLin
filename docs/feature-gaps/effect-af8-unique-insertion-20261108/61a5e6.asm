  61a5e6:	55                   	push   rbp
  61a5e7:	48 89 e5             	mov    rbp,rsp
  61a5ea:	48 83 ec 20          	sub    rsp,0x20
  61a5ee:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61a5f2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61a5f6:	48 89 c7             	mov    rdi,rax
  61a5f9:	e8 29 1c 00 00       	call   61c227
  61a5fe:	48 89 c2             	mov    rdx,rax
  61a601:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  61a605:	48 89 d6             	mov    rsi,rdx
  61a608:	48 89 c7             	mov    rdi,rax
  61a60b:	e8 2a 1c 00 00       	call   61c23a
  61a610:	c9                   	leave
  61a611:	c3                   	ret
