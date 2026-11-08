  6d1f42:	55                   	push   rbp
  6d1f43:	48 89 e5             	mov    rbp,rsp
  6d1f46:	53                   	push   rbx
  6d1f47:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  6d1f4b:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  6d1f4e:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  6d1f51:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  6d1f54:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  6d1f58:	78 1e                	js     6d1f78
  6d1f5a:	83 7d ec 0f          	cmp    DWORD PTR [rbp-0x14],0xf
  6d1f5e:	7f 18                	jg     6d1f78
  6d1f60:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  6d1f64:	78 12                	js     6d1f78
  6d1f66:	83 7d e8 1f          	cmp    DWORD PTR [rbp-0x18],0x1f
  6d1f6a:	7f 0c                	jg     6d1f78
  6d1f6c:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6d1f70:	78 06                	js     6d1f78
  6d1f72:	83 7d e4 05          	cmp    DWORD PTR [rbp-0x1c],0x5
  6d1f76:	7e 07                	jle    6d1f7f
  6d1f78:	b8 00 00 00 00       	mov    eax,0x0
  6d1f7d:	eb 2a                	jmp    6d1fa9
  6d1f7f:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  6d1f82:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6d1f85:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6d1f88:	8d 48 10             	lea    ecx,[rax+0x10]
  6d1f8b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6d1f8f:	48 63 d2             	movsxd rdx,edx
  6d1f92:	48 63 db             	movsxd rbx,ebx
  6d1f95:	48 c1 e3 05          	shl    rbx,0x5
  6d1f99:	48 8d 14 13          	lea    rdx,[rbx+rdx*1]
  6d1f9d:	48 83 c2 5c          	add    rdx,0x5c
  6d1fa1:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  6d1fa4:	b8 01 00 00 00       	mov    eax,0x1
  6d1fa9:	5b                   	pop    rbx
  6d1faa:	c9                   	leave
  6d1fab:	c3                   	ret
