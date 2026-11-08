  52dd7a:	55                   	push   rbp
  52dd7b:	48 89 e5             	mov    rbp,rsp
  52dd7e:	41 54                	push   r12
  52dd80:	53                   	push   rbx
  52dd81:	48 83 ec 10          	sub    rsp,0x10
  52dd85:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  52dd89:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  52dd8d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52dd91:	48 89 c7             	mov    rdi,rax
  52dd94:	e8 f7 fe ff ff       	call   52dc90
  52dd99:	49 89 c4             	mov    r12,rax
  52dd9c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52dda0:	48 89 c7             	mov    rdi,rax
  52dda3:	e8 d6 fe ff ff       	call   52dc7e
  52dda8:	48 89 c3             	mov    rbx,rax
  52ddab:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  52ddaf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  52ddb3:	48 89 d1             	mov    rcx,rdx
  52ddb6:	4c 89 e2             	mov    rdx,r12
  52ddb9:	48 89 de             	mov    rsi,rbx
  52ddbc:	48 89 c7             	mov    rdi,rax
  52ddbf:	e8 de fe ff ff       	call   52dca2
  52ddc4:	48 83 c4 10          	add    rsp,0x10
  52ddc8:	5b                   	pop    rbx
  52ddc9:	41 5c                	pop    r12
  52ddcb:	c9                   	leave
  52ddcc:	c3                   	ret
