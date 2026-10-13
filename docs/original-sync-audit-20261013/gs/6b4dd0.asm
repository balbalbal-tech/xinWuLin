
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006b4dd0:
  6b4dd0:	55                   	push   rbp
  6b4dd1:	48 89 e5             	mov    rbp,rsp
  6b4dd4:	53                   	push   rbx
  6b4dd5:	48 83 ec 48          	sub    rsp,0x48
  6b4dd9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6b4ddd:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6b4de0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4de4:	8b 10                	mov    edx,DWORD PTR [rax]
  6b4de6:	48 8b 05 db 96 7d 01 	mov    rax,QWORD PTR [rip+0x17d96db]        # 1e8e4c8
  6b4ded:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6b4df4:	89 d6                	mov    esi,edx
  6b4df6:	48 89 c7             	mov    rdi,rax
  6b4df9:	e8 30 66 e0 ff       	call   4bb42e
  6b4dfe:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6b4e02:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6b4e07:	75 0a                	jne    6b4e13
  6b4e09:	b8 00 00 00 00       	mov    eax,0x0
  6b4e0e:	e9 90 02 00 00       	jmp    6b50a3
  6b4e13:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6b4e17:	48 89 c7             	mov    rdi,rax
  6b4e1a:	e8 75 ad f4 ff       	call   5ffb94
  6b4e1f:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6b4e23:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6b4e28:	75 0a                	jne    6b4e34
  6b4e2a:	b8 00 00 00 00       	mov    eax,0x0
  6b4e2f:	e9 6f 02 00 00       	jmp    6b50a3
  6b4e34:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4e38:	48 8d 90 48 02 00 00 	lea    rdx,[rax+0x248]
  6b4e3f:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  6b4e43:	48 89 c6             	mov    rsi,rax
  6b4e46:	48 89 d7             	mov    rdi,rdx
  6b4e49:	e8 22 e9 e3 ff       	call   4f3770
  6b4e4e:	8b 00                	mov    eax,DWORD PTR [rax]
  6b4e50:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6b4e53:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6b4e57:	7f 0a                	jg     6b4e63
  6b4e59:	b8 00 00 00 00       	mov    eax,0x0
  6b4e5e:	e9 40 02 00 00       	jmp    6b50a3
  6b4e63:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  6b4e66:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4e6a:	ba 00 00 00 00       	mov    edx,0x0
  6b4e6f:	89 ce                	mov    esi,ecx
  6b4e71:	48 89 c7             	mov    rdi,rax
  6b4e74:	e8 a5 77 e7 ff       	call   52c61e
  6b4e79:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6b4e7c:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6b4e7f:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6b4e82:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6b4e88:	b9 00 00 00 00       	mov    ecx,0x0
  6b4e8d:	89 c6                	mov    esi,eax
  6b4e8f:	48 8b 05 8a 8a 7d 01 	mov    rax,QWORD PTR [rip+0x17d8a8a]        # 1e8d920
  6b4e96:	48 89 c7             	mov    rdi,rax
  6b4e99:	e8 a2 b2 00 00       	call   6c0140
  6b4e9e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6b4ea2:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  6b4ea7:	74 23                	je     6b4ecc
  6b4ea9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6b4ead:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b4eb0:	48 83 c0 18          	add    rax,0x18
  6b4eb4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b4eb7:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6b4eba:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  6b4ebe:	be 17 00 00 00       	mov    esi,0x17
  6b4ec3:	48 89 cf             	mov    rdi,rcx
  6b4ec6:	ff d0                	call   rax
  6b4ec8:	85 c0                	test   eax,eax
  6b4eca:	75 07                	jne    6b4ed3
  6b4ecc:	b8 01 00 00 00       	mov    eax,0x1
  6b4ed1:	eb 05                	jmp    6b4ed8
  6b4ed3:	b8 00 00 00 00       	mov    eax,0x0
  6b4ed8:	84 c0                	test   al,al
  6b4eda:	74 0a                	je     6b4ee6
  6b4edc:	b8 00 00 00 00       	mov    eax,0x0
  6b4ee1:	e9 bd 01 00 00       	jmp    6b50a3
  6b4ee6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4eea:	48 8d 90 a8 02 00 00 	lea    rdx,[rax+0x2a8]
  6b4ef1:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  6b4ef5:	48 89 c6             	mov    rsi,rax
  6b4ef8:	48 89 d7             	mov    rdi,rdx
  6b4efb:	e8 cc 67 00 00       	call   6bb6cc
  6b4f00:	b8 01 00 00 00       	mov    eax,0x1
  6b4f05:	84 c0                	test   al,al
  6b4f07:	74 23                	je     6b4f2c
  6b4f09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4f0d:	48 8d 90 a8 02 00 00 	lea    rdx,[rax+0x2a8]
  6b4f14:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  6b4f18:	48 89 c6             	mov    rsi,rax
  6b4f1b:	48 89 d7             	mov    rdi,rdx
  6b4f1e:	e8 a9 67 00 00       	call   6bb6cc
  6b4f23:	0f b7 10             	movzx  edx,WORD PTR [rax]
  6b4f26:	83 c2 01             	add    edx,0x1
  6b4f29:	66 89 10             	mov    WORD PTR [rax],dx
  6b4f2c:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6b4f33:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6b4f36:	8d 50 01             	lea    edx,[rax+0x1]
  6b4f39:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6b4f3c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6b4f42:	b9 00 00 00 00       	mov    ecx,0x0
  6b4f47:	89 c6                	mov    esi,eax
  6b4f49:	48 8b 05 d0 89 7d 01 	mov    rax,QWORD PTR [rip+0x17d89d0]        # 1e8d920
  6b4f50:	48 89 c7             	mov    rdi,rax
  6b4f53:	e8 e8 b1 00 00       	call   6c0140
  6b4f58:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6b4f5c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6b4f61:	74 76                	je     6b4fd9
  6b4f63:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6b4f67:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b4f6a:	48 83 c0 18          	add    rax,0x18
  6b4f6e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6b4f71:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6b4f74:	83 c2 01             	add    edx,0x1
  6b4f77:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  6b4f7b:	be 18 00 00 00       	mov    esi,0x18
  6b4f80:	48 89 cf             	mov    rdi,rcx
  6b4f83:	ff d0                	call   rax
  6b4f85:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6b4f88:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6b4f8c:	7e 4b                	jle    6b4fd9
  6b4f8e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4f92:	48 8d 90 a8 02 00 00 	lea    rdx,[rax+0x2a8]
  6b4f99:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  6b4f9d:	48 89 c6             	mov    rsi,rax
  6b4fa0:	48 89 d7             	mov    rdi,rdx
  6b4fa3:	e8 24 67 00 00       	call   6bb6cc
  6b4fa8:	0f b7 00             	movzx  eax,WORD PTR [rax]
  6b4fab:	0f b7 c0             	movzx  eax,ax
  6b4fae:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  6b4fb1:	7c 26                	jl     6b4fd9
  6b4fb3:	8b 5d b4             	mov    ebx,DWORD PTR [rbp-0x4c]
  6b4fb6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4fba:	b9 01 00 00 00       	mov    ecx,0x1
  6b4fbf:	ba 01 00 00 00       	mov    edx,0x1
  6b4fc4:	89 de                	mov    esi,ebx
  6b4fc6:	48 89 c7             	mov    rdi,rax
  6b4fc9:	e8 8c e9 ff ff       	call   6b395a
  6b4fce:	84 c0                	test   al,al
  6b4fd0:	74 07                	je     6b4fd9
  6b4fd2:	b8 01 00 00 00       	mov    eax,0x1
  6b4fd7:	eb 05                	jmp    6b4fde
  6b4fd9:	b8 00 00 00 00       	mov    eax,0x0
  6b4fde:	84 c0                	test   al,al
  6b4fe0:	74 7a                	je     6b505c
  6b4fe2:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  6b4fe5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b4fe9:	ba 01 00 00 00       	mov    edx,0x1
  6b4fee:	89 ce                	mov    esi,ecx
  6b4ff0:	48 89 c7             	mov    rdi,rax
  6b4ff3:	e8 ee d4 e3 ff       	call   4f24e6
  6b4ff8:	89 c1                	mov    ecx,eax
  6b4ffa:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6b4ffd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b5001:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6b5007:	89 c6                	mov    esi,eax
  6b5009:	48 8b 05 d8 79 7d 01 	mov    rax,QWORD PTR [rip+0x17d79d8]        # 1e8c9e8
  6b5010:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6b5017:	e8 ce 76 f9 ff       	call   64c6ea
  6b501c:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6b501f:	89 c6                	mov    esi,eax
  6b5021:	48 8b 05 f8 88 7d 01 	mov    rax,QWORD PTR [rip+0x17d88f8]        # 1e8d920
  6b5028:	48 89 c7             	mov    rdi,rax
  6b502b:	e8 0c 23 f2 ff       	call   5d733c
  6b5030:	48 89 c2             	mov    rdx,rax
  6b5033:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b5037:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6b503d:	48 89 d1             	mov    rcx,rdx
  6b5040:	ba 3a 00 00 00       	mov    edx,0x3a
  6b5045:	89 c6                	mov    esi,eax
  6b5047:	48 8b 05 9a 79 7d 01 	mov    rax,QWORD PTR [rip+0x17d799a]        # 1e8c9e8
  6b504e:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6b5055:	e8 00 92 f9 ff       	call   64e25a
  6b505a:	eb 42                	jmp    6b509e
  6b505c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6b5060:	48 8d 90 a8 02 00 00 	lea    rdx,[rax+0x2a8]
  6b5067:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  6b506b:	48 89 c6             	mov    rsi,rax
  6b506e:	48 89 d7             	mov    rdi,rdx
  6b5071:	e8 56 66 00 00       	call   6bb6cc
  6b5076:	0f b7 00             	movzx  eax,WORD PTR [rax]
  6b5079:	0f b7 c8             	movzx  ecx,ax
  6b507c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6b507f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6b5083:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6b5089:	89 c6                	mov    esi,eax
  6b508b:	48 8b 05 56 79 7d 01 	mov    rax,QWORD PTR [rip+0x17d7956]        # 1e8c9e8
  6b5092:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6b5099:	e8 a0 76 f9 ff       	call   64c73e
  6b509e:	b8 01 00 00 00       	mov    eax,0x1
  6b50a3:	48 83 c4 48          	add    rsp,0x48
  6b50a7:	5b                   	pop    rbx
  6b50a8:	c9                   	leave
  6b50a9:	c3                   	ret
