  6cac93:	55                   	push   rbp
  6cac94:	48 89 e5             	mov    rbp,rsp
  6cac97:	41 54                	push   r12
  6cac99:	53                   	push   rbx
  6cac9a:	48 83 ec 30          	sub    rsp,0x30
  6cac9e:	48 89 7d e0          	mov    QWORD PTR [rbp-0x20],rdi
  6caca2:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  6caca6:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  6cacaa:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  6cacae:	48 89 d6             	mov    rsi,rdx
  6cacb1:	48 89 c7             	mov    rdi,rax
  6cacb4:	e8 94 a6 e2 ff       	call   4f534d
  6cacb9:	84 c0                	test   al,al
  6cacbb:	74 4c                	je     6cad09
  6cacbd:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  6cacc1:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  6cacc5:	48 89 d6             	mov    rsi,rdx
  6cacc8:	48 89 c7             	mov    rdi,rax
  6caccb:	e8 42 0c e3 ff       	call   4fb912
  6cacd0:	48 89 c7             	mov    rdi,rax
  6cacd3:	e8 be 8a dd ff       	call   4a3796
  6cacd8:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  6cacdc:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6cace0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cace4:	44 88 24 24          	mov    BYTE PTR [rsp],r12b
  6cace8:	48 89 ce             	mov    rsi,rcx
  6caceb:	48 89 c7             	mov    rdi,rax
  6cacee:	e8 b5 05 00 00       	call   6cb2a8
  6cacf3:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  6cacf7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6cacfb:	88 1c 24             	mov    BYTE PTR [rsp],bl
  6cacfe:	48 89 d6             	mov    rsi,rdx
  6cad01:	48 89 c7             	mov    rdi,rax
  6cad04:	e8 07 07 00 00       	call   6cb410
  6cad09:	48 83 c4 30          	add    rsp,0x30
  6cad0d:	5b                   	pop    rbx
  6cad0e:	41 5c                	pop    r12
  6cad10:	c9                   	leave
  6cad11:	c3                   	ret
