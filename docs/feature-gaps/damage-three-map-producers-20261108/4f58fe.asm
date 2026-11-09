  4f58fe:	55                   	push   rbp
  4f58ff:	48 89 e5             	mov    rbp,rsp
  4f5902:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f5906:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4f590a:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  4f590e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f5912:	8b 10                	mov    edx,DWORD PTR [rax]
  4f5914:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f5918:	89 10                	mov    DWORD PTR [rax],edx
  4f591a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f591e:	8b 10                	mov    edx,DWORD PTR [rax]
  4f5920:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f5924:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  4f5927:	c9                   	leave
  4f5928:	c3                   	ret
