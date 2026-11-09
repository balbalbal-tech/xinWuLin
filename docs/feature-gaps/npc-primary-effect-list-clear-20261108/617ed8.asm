  617ed8:	55                   	push   rbp
  617ed9:	48 89 e5             	mov    rbp,rsp
  617edc:	53                   	push   rbx
  617edd:	48 83 ec 18          	sub    rsp,0x18
  617ee1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  617ee5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617ee9:	48 89 c7             	mov    rdi,rax
  617eec:	e8 07 fb ff ff       	call   6179f8
  617ef1:	48 89 c2             	mov    rdx,rax
  617ef4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617ef8:	48 89 d6             	mov    rsi,rdx
  617efb:	48 89 c7             	mov    rdi,rax
  617efe:	e8 8b fa ff ff       	call   61798e
  617f03:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f07:	48 89 c7             	mov    rdi,rax
  617f0a:	e8 d9 1d 00 00       	call   619ce8
  617f0f:	48 89 c3             	mov    rbx,rax
  617f12:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f16:	48 89 c7             	mov    rdi,rax
  617f19:	e8 b8 1d 00 00       	call   619cd6
  617f1e:	48 89 03             	mov    QWORD PTR [rbx],rax
  617f21:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f25:	48 89 c7             	mov    rdi,rax
  617f28:	e8 cd 1d 00 00       	call   619cfa
  617f2d:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  617f34:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f38:	48 89 c7             	mov    rdi,rax
  617f3b:	e8 cc 1d 00 00       	call   619d0c
  617f40:	48 89 c3             	mov    rbx,rax
  617f43:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f47:	48 89 c7             	mov    rdi,rax
  617f4a:	e8 87 1d 00 00       	call   619cd6
  617f4f:	48 89 03             	mov    QWORD PTR [rbx],rax
  617f52:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  617f56:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  617f5d:	00
  617f5e:	48 83 c4 18          	add    rsp,0x18
  617f62:	5b                   	pop    rbx
  617f63:	c9                   	leave
  617f64:	c3                   	ret
