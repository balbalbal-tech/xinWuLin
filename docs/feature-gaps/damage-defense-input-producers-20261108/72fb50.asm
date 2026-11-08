  72fb50:	55                   	push   rbp
  72fb51:	48 89 e5             	mov    rbp,rsp
  72fb54:	53                   	push   rbx
  72fb55:	48 83 ec 28          	sub    rsp,0x28
  72fb59:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72fb5d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72fb60:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72fb64:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72fb67:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  72fb6a:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  72fb6e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  72fb71:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72fb75:	41 b9 64 00 00 00    	mov    r9d,0x64
  72fb7b:	41 89 d8             	mov    r8d,ebx
  72fb7e:	be d6 01 00 00       	mov    esi,0x1d6
  72fb83:	48 89 c7             	mov    rdi,rax
  72fb86:	e8 47 f4 ff ff       	call   72efd2
  72fb8b:	48 83 c4 28          	add    rsp,0x28
  72fb8f:	5b                   	pop    rbx
  72fb90:	c9                   	leave
  72fb91:	c3                   	ret
