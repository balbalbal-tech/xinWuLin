  6d1bc0:	55                   	push   rbp
  6d1bc1:	48 89 e5             	mov    rbp,rsp
  6d1bc4:	48 83 ec 20          	sub    rsp,0x20
  6d1bc8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6d1bcc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6d1bcf:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  6d1bd6:	00
  6d1bd7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d1bdb:	48 83 c0 68          	add    rax,0x68
  6d1bdf:	48 89 c7             	mov    rdi,rax
  6d1be2:	e8 c1 07 e2 ff       	call   4f23a8
  6d1be7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6d1beb:	eb 1c                	jmp    6d1c09
  6d1bed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d1bf1:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6d1bf4:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6d1bf7:	74 1e                	je     6d1c17
  6d1bf9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d1bfd:	48 89 c7             	mov    rdi,rax
  6d1c00:	e8 07 07 e2 ff       	call   4f230c
  6d1c05:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6d1c09:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6d1c0e:	0f 95 c0             	setne  al
  6d1c11:	84 c0                	test   al,al
  6d1c13:	75 d8                	jne    6d1bed
  6d1c15:	eb 01                	jmp    6d1c18
  6d1c17:	90                   	nop
  6d1c18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d1c1c:	c9                   	leave
  6d1c1d:	c3                   	ret
