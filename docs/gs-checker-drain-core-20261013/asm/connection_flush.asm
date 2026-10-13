
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004a6c74 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x1038>:
  4a6c74:	55                   	push   rbp
  4a6c75:	48 89 e5             	mov    rbp,rsp
  4a6c78:	48 83 ec 20          	sub    rsp,0x20
  4a6c7c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4a6c80:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4a6c84:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  4a6c8b:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4a6c92:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4a6c97:	0f 84 ab 00 00 00    	je     4a6d48 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x110c>
  4a6c9d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6ca1:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4a6ca5:	48 85 c0             	test   rax,rax
  4a6ca8:	0f 84 93 00 00 00    	je     4a6d41 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x1105>
  4a6cae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6cb2:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  4a6cb6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6cba:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4a6cbe:	48 39 c2             	cmp    rdx,rax
  4a6cc1:	74 7e                	je     4a6d41 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x1105>
  4a6cc3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6cc7:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4a6ccb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6cce:	48 83 c0 20          	add    rax,0x20
  4a6cd2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6cd5:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a6cd9:	48 8b 52 20          	mov    rdx,QWORD PTR [rdx+0x20]
  4a6cdd:	89 d1                	mov    ecx,edx
  4a6cdf:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a6ce3:	48 8b 52 18          	mov    rdx,QWORD PTR [rdx+0x18]
  4a6ce7:	29 d1                	sub    ecx,edx
  4a6ce9:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a6ced:	48 8b 52 10          	mov    rdx,QWORD PTR [rdx+0x10]
  4a6cf1:	89 ce                	mov    esi,ecx
  4a6cf3:	48 89 d7             	mov    rdi,rdx
  4a6cf6:	ff d0                	call   rax
  4a6cf8:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4a6cfb:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4a6cff:	74 47                	je     4a6d48 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x110c>
  4a6d01:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4a6d05:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6d08:	48 83 c0 28          	add    rax,0x28
  4a6d0c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a6d0f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a6d13:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  4a6d17:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4a6d1b:	48 89 ce             	mov    rsi,rcx
  4a6d1e:	48 89 d7             	mov    rdi,rdx
  4a6d21:	ff d0                	call   rax
  4a6d23:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4a6d26:	83 7d fc 01          	cmp    DWORD PTR [rbp-0x4],0x1
  4a6d2a:	75 1c                	jne    4a6d48 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x110c>
  4a6d2c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4a6d30:	48 89 c7             	mov    rdi,rax
  4a6d33:	e8 16 00 00 00       	call   4a6d4e <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x1112>
  4a6d38:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4a6d3b:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4a6d3f:	74 07                	je     4a6d48 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x110c>
  4a6d41:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  4a6d48:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  4a6d4b:	c9                   	leave
  4a6d4c:	c3                   	ret
