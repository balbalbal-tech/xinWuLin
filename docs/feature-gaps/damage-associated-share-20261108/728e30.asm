  728e30:	55                   	push   rbp
  728e31:	48 89 e5             	mov    rbp,rsp
  728e34:	53                   	push   rbx
  728e35:	48 83 ec 28          	sub    rsp,0x28
  728e39:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  728e3d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  728e40:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  728e44:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  728e47:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  728e4b:	0f 8e d4 00 00 00    	jle    728f25
  728e51:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  728e55:	74 68                	je     728ebf
  728e57:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  728e5a:	89 c2                	mov    edx,eax
  728e5c:	f7 da                	neg    edx
  728e5e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728e62:	48 05 c0 01 00 00    	add    rax,0x1c0
  728e68:	b9 01 00 00 00       	mov    ecx,0x1
  728e6d:	be 6c 01 00 00       	mov    esi,0x16c
  728e72:	48 89 c7             	mov    rdi,rax
  728e75:	e8 66 1d ee ff       	call   60abe0
  728e7a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728e7e:	48 05 c0 01 00 00    	add    rax,0x1c0
  728e84:	be 6c 01 00 00       	mov    esi,0x16c
  728e89:	48 89 c7             	mov    rdi,rax
  728e8c:	e8 a9 b9 da ff       	call   4d483a
  728e91:	c1 e8 1f             	shr    eax,0x1f
  728e94:	84 c0                	test   al,al
  728e96:	0f 84 8a 00 00 00    	je     728f26
  728e9c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728ea0:	48 05 c0 01 00 00    	add    rax,0x1c0
  728ea6:	b9 00 00 00 00       	mov    ecx,0x0
  728eab:	ba 00 00 00 00       	mov    edx,0x0
  728eb0:	be 6c 01 00 00       	mov    esi,0x16c
  728eb5:	48 89 c7             	mov    rdi,rax
  728eb8:	e8 23 1d ee ff       	call   60abe0
  728ebd:	eb 67                	jmp    728f26
  728ebf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728ec3:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  728eca:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  728ecd:	b9 01 00 00 00       	mov    ecx,0x1
  728ed2:	89 c2                	mov    edx,eax
  728ed4:	be 6c 01 00 00       	mov    esi,0x16c
  728ed9:	48 89 df             	mov    rdi,rbx
  728edc:	e8 ff 1c ee ff       	call   60abe0
  728ee1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728ee5:	48 05 c0 01 00 00    	add    rax,0x1c0
  728eeb:	be 6c 01 00 00       	mov    esi,0x16c
  728ef0:	48 89 c7             	mov    rdi,rax
  728ef3:	e8 42 b9 da ff       	call   4d483a
  728ef8:	83 f8 64             	cmp    eax,0x64
  728efb:	0f 9f c0             	setg   al
  728efe:	84 c0                	test   al,al
  728f00:	74 24                	je     728f26
  728f02:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  728f06:	48 05 c0 01 00 00    	add    rax,0x1c0
  728f0c:	b9 00 00 00 00       	mov    ecx,0x0
  728f11:	ba 64 00 00 00       	mov    edx,0x64
  728f16:	be 6c 01 00 00       	mov    esi,0x16c
  728f1b:	48 89 c7             	mov    rdi,rax
  728f1e:	e8 bd 1c ee ff       	call   60abe0
  728f23:	eb 01                	jmp    728f26
  728f25:	90                   	nop
  728f26:	48 83 c4 28          	add    rsp,0x28
  728f2a:	5b                   	pop    rbx
  728f2b:	c9                   	leave
  728f2c:	c3                   	ret
