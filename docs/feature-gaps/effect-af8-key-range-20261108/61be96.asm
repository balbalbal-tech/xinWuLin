  61be96:	55                   	push   rbp
  61be97:	48 89 e5             	mov    rbp,rsp
  61be9a:	48 83 ec 20          	sub    rsp,0x20
  61be9e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61bea2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61bea6:	48 89 c7             	mov    rdi,rax
  61bea9:	e8 e0 10 00 00       	call   61cf8e
  61beae:	48 89 c2             	mov    rdx,rax
  61beb1:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  61beb5:	48 89 d6             	mov    rsi,rdx
  61beb8:	48 89 c7             	mov    rdi,rax
  61bebb:	e8 7a 03 00 00       	call   61c23a
  61bec0:	c9                   	leave
  61bec1:	c3                   	ret
