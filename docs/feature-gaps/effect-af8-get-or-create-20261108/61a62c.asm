  61a62c:	55                   	push   rbp
  61a62d:	48 89 e5             	mov    rbp,rsp
  61a630:	41 54                	push   r12
  61a632:	53                   	push   rbx
  61a633:	48 83 ec 10          	sub    rsp,0x10
  61a637:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61a63b:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  61a63f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61a643:	48 89 c7             	mov    rdi,rax
  61a646:	e8 f7 fe ff ff       	call   61a542
  61a64b:	49 89 c4             	mov    r12,rax
  61a64e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61a652:	48 89 c7             	mov    rdi,rax
  61a655:	e8 3a d6 ff ff       	call   617c94
  61a65a:	48 89 c3             	mov    rbx,rax
  61a65d:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  61a661:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61a665:	48 89 d1             	mov    rcx,rdx
  61a668:	4c 89 e2             	mov    rdx,r12
  61a66b:	48 89 de             	mov    rsi,rbx
  61a66e:	48 89 c7             	mov    rdi,rax
  61a671:	e8 de fe ff ff       	call   61a554
  61a676:	48 83 c4 10          	add    rsp,0x10
  61a67a:	5b                   	pop    rbx
  61a67b:	41 5c                	pop    r12
  61a67d:	c9                   	leave
  61a67e:	c3                   	ret
