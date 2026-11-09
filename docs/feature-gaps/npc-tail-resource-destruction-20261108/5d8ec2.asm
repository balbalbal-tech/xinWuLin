  5d8ec2:	55                   	push   rbp
  5d8ec3:	48 89 e5             	mov    rbp,rsp
  5d8ec6:	41 54                	push   r12
  5d8ec8:	53                   	push   rbx
  5d8ec9:	48 83 ec 30          	sub    rsp,0x30
  5d8ecd:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d8ed1:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  5d8ed5:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  5d8ed9:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  5d8edd:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5d8ee1:	48 89 d6             	mov    rsi,rdx
  5d8ee4:	48 89 c7             	mov    rdi,rax
  5d8ee7:	e8 08 0f 00 00       	call   5d9df4
  5d8eec:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  5d8ef0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5d8ef4:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  5d8ef8:	48 89 ce             	mov    rsi,rcx
  5d8efb:	48 89 c7             	mov    rdi,rax
  5d8efe:	e8 47 0f 00 00       	call   5d9e4a
  5d8f03:	eb 1f                	jmp    5d8f24
  5d8f05:	89 d3                	mov    ebx,edx
  5d8f07:	49 89 c4             	mov    r12,rax
  5d8f0a:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  5d8f0e:	48 89 c7             	mov    rdi,rax
  5d8f11:	e8 1a 0f 00 00       	call   5d9e30
  5d8f16:	4c 89 e0             	mov    rax,r12
  5d8f19:	48 63 d3             	movsxd rdx,ebx
  5d8f1c:	48 89 c7             	mov    rdi,rax
  5d8f1f:	e8 04 29 e7 ff       	call   44b828
  5d8f24:	48 8d 45 ef          	lea    rax,[rbp-0x11]
  5d8f28:	48 89 c7             	mov    rdi,rax
  5d8f2b:	e8 00 0f 00 00       	call   5d9e30
  5d8f30:	48 83 c4 30          	add    rsp,0x30
  5d8f34:	5b                   	pop    rbx
  5d8f35:	41 5c                	pop    r12
  5d8f37:	c9                   	leave
  5d8f38:	c3                   	ret
