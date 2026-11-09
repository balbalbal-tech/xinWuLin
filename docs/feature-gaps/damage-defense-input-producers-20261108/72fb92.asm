  72fb92:	55                   	push   rbp
  72fb93:	48 89 e5             	mov    rbp,rsp
  72fb96:	53                   	push   rbx
  72fb97:	48 83 ec 28          	sub    rsp,0x28
  72fb9b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  72fb9f:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  72fba2:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  72fba6:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  72fba9:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  72fbac:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  72fbb0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  72fbb3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72fbb7:	41 b9 64 00 00 00    	mov    r9d,0x64
  72fbbd:	41 89 d8             	mov    r8d,ebx
  72fbc0:	be d7 01 00 00       	mov    esi,0x1d7
  72fbc5:	48 89 c7             	mov    rdi,rax
  72fbc8:	e8 05 f4 ff ff       	call   72efd2
  72fbcd:	48 83 c4 28          	add    rsp,0x28
  72fbd1:	5b                   	pop    rbx
  72fbd2:	c9                   	leave
  72fbd3:	c3                   	ret
