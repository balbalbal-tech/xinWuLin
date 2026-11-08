  728ba6:	55                   	push   rbp
  728ba7:	48 89 e5             	mov    rbp,rsp
  728baa:	53                   	push   rbx
  728bab:	48 83 ec 38          	sub    rsp,0x38
  728baf:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  728bb3:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  728bb6:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  728bba:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  728bbd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728bc1:	48 05 c0 01 00 00    	add    rax,0x1c0
  728bc7:	be c1 00 00 00       	mov    esi,0xc1
  728bcc:	48 89 c7             	mov    rdi,rax
  728bcf:	e8 66 bc da ff       	call   4d483a
  728bd4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  728bd7:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  728bdb:	0f 84 94 00 00 00    	je     728c75
  728be1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  728be4:	83 e0 02             	and    eax,0x2
  728be7:	85 c0                	test   eax,eax
  728be9:	74 42                	je     728c2d
  728beb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728bef:	48 05 c0 01 00 00    	add    rax,0x1c0
  728bf5:	b9 00 00 00 00       	mov    ecx,0x0
  728bfa:	ba 00 00 00 00       	mov    edx,0x0
  728bff:	be 69 01 00 00       	mov    esi,0x169
  728c04:	48 89 c7             	mov    rdi,rax
  728c07:	e8 d4 1f ee ff       	call   60abe0
  728c0c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728c10:	48 05 c0 01 00 00    	add    rax,0x1c0
  728c16:	b9 00 00 00 00       	mov    ecx,0x0
  728c1b:	ba 00 00 00 00       	mov    edx,0x0
  728c20:	be 6b 01 00 00       	mov    esi,0x16b
  728c25:	48 89 c7             	mov    rdi,rax
  728c28:	e8 b3 1f ee ff       	call   60abe0
  728c2d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  728c30:	89 c2                	mov    edx,eax
  728c32:	83 e2 f9             	and    edx,0xfffffff9
  728c35:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728c39:	48 05 c0 01 00 00    	add    rax,0x1c0
  728c3f:	b9 00 00 00 00       	mov    ecx,0x0
  728c44:	be c1 00 00 00       	mov    esi,0xc1
  728c49:	48 89 c7             	mov    rdi,rax
  728c4c:	e8 8f 1f ee ff       	call   60abe0
  728c51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728c55:	ba ff ff ff ff       	mov    edx,0xffffffff
  728c5a:	48 89 c6             	mov    rsi,rax
  728c5d:	48 8b 05 84 3d 76 01 	mov    rax,QWORD PTR [rip+0x1763d84]        # 1e8c9e8
  728c64:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  728c6b:	e8 3e 15 f2 ff       	call   64a1ae
  728c70:	e9 d6 00 00 00       	jmp    728d4b
  728c75:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  728c78:	83 e0 02             	and    eax,0x2
  728c7b:	85 c0                	test   eax,eax
  728c7d:	75 6c                	jne    728ceb
  728c7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728c83:	48 05 c0 01 00 00    	add    rax,0x1c0
  728c89:	be 68 01 00 00       	mov    esi,0x168
  728c8e:	48 89 c7             	mov    rdi,rax
  728c91:	e8 a4 bb da ff       	call   4d483a
  728c96:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  728c9a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  728ca1:	b9 00 00 00 00       	mov    ecx,0x0
  728ca6:	89 c2                	mov    edx,eax
  728ca8:	be 69 01 00 00       	mov    esi,0x169
  728cad:	48 89 df             	mov    rdi,rbx
  728cb0:	e8 2b 1f ee ff       	call   60abe0
  728cb5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728cb9:	48 05 c0 01 00 00    	add    rax,0x1c0
  728cbf:	be 6a 01 00 00       	mov    esi,0x16a
  728cc4:	48 89 c7             	mov    rdi,rax
  728cc7:	e8 6e bb da ff       	call   4d483a
  728ccc:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  728cd0:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  728cd7:	b9 00 00 00 00       	mov    ecx,0x0
  728cdc:	89 c2                	mov    edx,eax
  728cde:	be 6b 01 00 00       	mov    esi,0x16b
  728ce3:	48 89 df             	mov    rdi,rbx
  728ce6:	e8 f5 1e ee ff       	call   60abe0
  728ceb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  728cee:	89 c2                	mov    edx,eax
  728cf0:	83 ca 02             	or     edx,0x2
  728cf3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728cf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  728cfd:	b9 00 00 00 00       	mov    ecx,0x0
  728d02:	be c1 00 00 00       	mov    esi,0xc1
  728d07:	48 89 c7             	mov    rdi,rax
  728d0a:	e8 d1 1e ee ff       	call   60abe0
  728d0f:	c6 45 e0 29          	mov    BYTE PTR [rbp-0x20],0x29
  728d13:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728d17:	48 89 c7             	mov    rdi,rax
  728d1a:	e8 ab 11 d9 ff       	call   4b9eca
  728d1f:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  728d22:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728d26:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  728d2a:	41 b8 64 00 00 00    	mov    r8d,0x64
  728d30:	b9 09 00 00 00       	mov    ecx,0x9
  728d35:	48 89 c6             	mov    rsi,rax
  728d38:	48 8b 05 a9 3c 76 01 	mov    rax,QWORD PTR [rip+0x1763ca9]        # 1e8c9e8
  728d3f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  728d46:	e8 ff f6 f1 ff       	call   64844a
  728d4b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  728d4f:	48 05 c0 01 00 00    	add    rax,0x1c0
  728d55:	48 89 c7             	mov    rdi,rax
  728d58:	e8 c7 1a ee ff       	call   60a824
  728d5d:	48 83 c4 38          	add    rsp,0x38
  728d61:	5b                   	pop    rbx
  728d62:	c9                   	leave
  728d63:	c3                   	ret
