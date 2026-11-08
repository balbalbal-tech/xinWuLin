Static verified ELF disassembly; nearest-symbol annotations removed.

  6cde00:	55                   	push   rbp
  6cde01:	48 89 e5             	mov    rbp,rsp
  6cde04:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cde08:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6cde0b:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  6cde0e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde11:	0f b7 d0             	movzx  edx,ax
  6cde14:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde17:	c1 e0 10             	shl    eax,0x10
  6cde1a:	09 d0                	or     eax,edx
  6cde1c:	89 c2                	mov    edx,eax
  6cde1e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde22:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  6cde25:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde28:	89 c2                	mov    edx,eax
  6cde2a:	c1 e2 09             	shl    edx,0x9
  6cde2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde31:	89 90 68 01 00 00    	mov    DWORD PTR [rax+0x168],edx
  6cde37:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde3a:	89 c2                	mov    edx,eax
  6cde3c:	c1 e2 0a             	shl    edx,0xa
  6cde3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde43:	89 90 6c 01 00 00    	mov    DWORD PTR [rax+0x16c],edx
  6cde49:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde4c:	0f b7 d0             	movzx  edx,ax
  6cde4f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde52:	83 c0 01             	add    eax,0x1
  6cde55:	c1 e0 10             	shl    eax,0x10
  6cde58:	09 d0                	or     eax,edx
  6cde5a:	89 c2                	mov    edx,eax
  6cde5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde60:	89 90 48 01 00 00    	mov    DWORD PTR [rax+0x148],edx
  6cde66:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde69:	83 e8 01             	sub    eax,0x1
  6cde6c:	0f b7 d0             	movzx  edx,ax
  6cde6f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde72:	83 c0 01             	add    eax,0x1
  6cde75:	c1 e0 10             	shl    eax,0x10
  6cde78:	09 d0                	or     eax,edx
  6cde7a:	89 c2                	mov    edx,eax
  6cde7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde80:	89 90 4c 01 00 00    	mov    DWORD PTR [rax+0x14c],edx
  6cde86:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cde89:	83 e8 01             	sub    eax,0x1
  6cde8c:	0f b7 d0             	movzx  edx,ax
  6cde8f:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cde92:	c1 e0 10             	shl    eax,0x10
  6cde95:	09 d0                	or     eax,edx
  6cde97:	89 c2                	mov    edx,eax
  6cde99:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cde9d:	89 90 50 01 00 00    	mov    DWORD PTR [rax+0x150],edx
  6cdea3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdea6:	83 e8 01             	sub    eax,0x1
  6cdea9:	0f b7 d0             	movzx  edx,ax
  6cdeac:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdeaf:	83 e8 01             	sub    eax,0x1
  6cdeb2:	c1 e0 10             	shl    eax,0x10
  6cdeb5:	09 d0                	or     eax,edx
  6cdeb7:	89 c2                	mov    edx,eax
  6cdeb9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdebd:	89 90 54 01 00 00    	mov    DWORD PTR [rax+0x154],edx
  6cdec3:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdec6:	0f b7 d0             	movzx  edx,ax
  6cdec9:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdecc:	83 e8 01             	sub    eax,0x1
  6cdecf:	c1 e0 10             	shl    eax,0x10
  6cded2:	09 d0                	or     eax,edx
  6cded4:	89 c2                	mov    edx,eax
  6cded6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdeda:	89 90 58 01 00 00    	mov    DWORD PTR [rax+0x158],edx
  6cdee0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdee3:	83 c0 01             	add    eax,0x1
  6cdee6:	0f b7 d0             	movzx  edx,ax
  6cdee9:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdeec:	83 e8 01             	sub    eax,0x1
  6cdeef:	c1 e0 10             	shl    eax,0x10
  6cdef2:	09 d0                	or     eax,edx
  6cdef4:	89 c2                	mov    edx,eax
  6cdef6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdefa:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  6cdf00:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf03:	83 c0 01             	add    eax,0x1
  6cdf06:	0f b7 d0             	movzx  edx,ax
  6cdf09:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdf0c:	c1 e0 10             	shl    eax,0x10
  6cdf0f:	09 d0                	or     eax,edx
  6cdf11:	89 c2                	mov    edx,eax
  6cdf13:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdf17:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  6cdf1d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cdf20:	83 c0 01             	add    eax,0x1
  6cdf23:	0f b7 d0             	movzx  edx,ax
  6cdf26:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  6cdf29:	83 c0 01             	add    eax,0x1
  6cdf2c:	c1 e0 10             	shl    eax,0x10
  6cdf2f:	09 d0                	or     eax,edx
  6cdf31:	89 c2                	mov    edx,eax
  6cdf33:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6cdf37:	89 90 64 01 00 00    	mov    DWORD PTR [rax+0x164],edx
  6cdf3d:	b8 01 00 00 00       	mov    eax,0x1
  6cdf42:	c9                   	leave
  6cdf43:	c3                   	ret
