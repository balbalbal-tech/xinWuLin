  b3c83e:	55                   	push   rbp
  b3c83f:	48 89 e5             	mov    rbp,rsp
  b3c842:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  b3c846:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  b3c84a:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  b3c84e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b3c852:	8b 10                	mov    edx,DWORD PTR [rax]
  b3c854:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b3c858:	89 10                	mov    DWORD PTR [rax],edx
  b3c85a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  b3c85e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  b3c862:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  b3c865:	48 89 48 04          	mov    QWORD PTR [rax+0x4],rcx
  b3c869:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  b3c86d:	48 89 48 0c          	mov    QWORD PTR [rax+0xc],rcx
  b3c871:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  b3c875:	48 89 48 14          	mov    QWORD PTR [rax+0x14],rcx
  b3c879:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  b3c87d:	48 89 48 1c          	mov    QWORD PTR [rax+0x1c],rcx
  b3c881:	8b 52 20             	mov    edx,DWORD PTR [rdx+0x20]
  b3c884:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  b3c887:	c9                   	leave
  b3c888:	c3                   	ret
