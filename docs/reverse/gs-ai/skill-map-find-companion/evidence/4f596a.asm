
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f596a:
  4f596a:	55                   	push   rbp
  4f596b:	48 89 e5             	mov    rbp,rsp
  4f596e:	41 54                	push   r12
  4f5970:	53                   	push   rbx
  4f5971:	48 83 ec 30          	sub    rsp,0x30
  4f5975:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4f5979:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  4f597d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f5981:	48 89 c7             	mov    rdi,rax
  4f5984:	e8 6f 3a 00 00       	call   4f93f8
  4f5989:	49 89 c4             	mov    r12,rax
  4f598c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f5990:	48 89 c7             	mov    rdi,rax
  4f5993:	e8 14 09 00 00       	call   4f62ac
  4f5998:	48 89 c3             	mov    rbx,rax
  4f599b:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4f599f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f59a3:	48 89 d1             	mov    rcx,rdx
  4f59a6:	4c 89 e2             	mov    rdx,r12
  4f59a9:	48 89 de             	mov    rsi,rbx
  4f59ac:	48 89 c7             	mov    rdi,rax
  4f59af:	e8 56 3a 00 00       	call   4f940a
  4f59b4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4f59b8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f59bc:	48 89 c7             	mov    rdi,rax
  4f59bf:	e8 5c 00 00 00       	call   4f5a20
  4f59c4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4f59c8:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  4f59cc:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4f59d0:	48 89 d6             	mov    rsi,rdx
  4f59d3:	48 89 c7             	mov    rdi,rax
  4f59d6:	e8 29 e0 ff ff       	call   4f3a04
  4f59db:	84 c0                	test   al,al
  4f59dd:	75 26                	jne    4f5a05
  4f59df:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4f59e3:	48 89 c7             	mov    rdi,rax
  4f59e6:	e8 b1 3a 00 00       	call   4f949c
  4f59eb:	48 89 c2             	mov    rdx,rax
  4f59ee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f59f2:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4f59f6:	48 89 ce             	mov    rsi,rcx
  4f59f9:	48 89 c7             	mov    rdi,rax
  4f59fc:	e8 9f f0 f6 ff       	call   464aa0
  4f5a01:	84 c0                	test   al,al
  4f5a03:	74 0e                	je     4f5a13
  4f5a05:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4f5a09:	48 89 c7             	mov    rdi,rax
  4f5a0c:	e8 0f 00 00 00       	call   4f5a20
  4f5a11:	eb 04                	jmp    4f5a17
  4f5a13:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4f5a17:	48 83 c4 30          	add    rsp,0x30
  4f5a1b:	5b                   	pop    rbx
  4f5a1c:	41 5c                	pop    r12
  4f5a1e:	c9                   	leave
  4f5a1f:	c3                   	ret
