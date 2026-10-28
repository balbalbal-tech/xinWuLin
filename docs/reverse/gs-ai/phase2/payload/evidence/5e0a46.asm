
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e0a46:
  5e0a46:	55                   	push   rbp
  5e0a47:	48 89 e5             	mov    rbp,rsp
  5e0a4a:	41 54                	push   r12
  5e0a4c:	53                   	push   rbx
  5e0a4d:	48 81 ec 00 01 00 00 	sub    rsp,0x100
  5e0a54:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  5e0a5b:	89 b5 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],esi
  5e0a61:	89 95 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],edx
  5e0a67:	89 8d fc fe ff ff    	mov    DWORD PTR [rbp-0x104],ecx
  5e0a6d:	48 8b 05 54 da 8a 01 	mov    rax,QWORD PTR [rip+0x18ada54]        # 1e8e4c8
  5e0a74:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e0a7b:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e0a81:	89 d6                	mov    esi,edx
  5e0a83:	48 89 c7             	mov    rdi,rax
  5e0a86:	e8 a3 a9 ed ff       	call   4bb42e
  5e0a8b:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5e0a8f:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5e0a94:	74 09                	je     5e0a9f
  5e0a96:	83 bd 00 ff ff ff 00 	cmp    DWORD PTR [rbp-0x100],0x0
  5e0a9d:	7f 0a                	jg     5e0aa9
  5e0a9f:	b8 00 00 00 00       	mov    eax,0x0
  5e0aa4:	e9 86 0c 00 00       	jmp    5e172f
  5e0aa9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0ab0:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0ab7:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0abd:	83 f8 05             	cmp    eax,0x5
  5e0ac0:	0f 85 d3 04 00 00    	jne    5e0f99
  5e0ac6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0aca:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0ad0:	83 f8 0d             	cmp    eax,0xd
  5e0ad3:	74 13                	je     5e0ae8
  5e0ad5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0ad9:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0adf:	83 f8 07             	cmp    eax,0x7
  5e0ae2:	0f 85 e5 01 00 00    	jne    5e0ccd
  5e0ae8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0aec:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e0af2:	48 8b 05 cf d9 8a 01 	mov    rax,QWORD PTR [rip+0x18ad9cf]        # 1e8e4c8
  5e0af9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e0b00:	89 d6                	mov    esi,edx
  5e0b02:	48 89 c7             	mov    rdi,rax
  5e0b05:	e8 24 a9 ed ff       	call   4bb42e
  5e0b0a:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5e0b0e:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5e0b13:	74 21                	je     5e0b36
  5e0b15:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5e0b19:	48 89 c7             	mov    rdi,rax
  5e0b1c:	e8 a9 93 ed ff       	call   4b9eca
  5e0b21:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e0b25:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5e0b2b:	39 d0                	cmp    eax,edx
  5e0b2d:	75 07                	jne    5e0b36
  5e0b2f:	b8 01 00 00 00       	mov    eax,0x1
  5e0b34:	eb 05                	jmp    5e0b3b
  5e0b36:	b8 00 00 00 00       	mov    eax,0x0
  5e0b3b:	84 c0                	test   al,al
  5e0b3d:	0f 84 c5 00 00 00    	je     5e0c08
  5e0b43:	48 8d 85 1f ff ff ff 	lea    rax,[rbp-0xe1]
  5e0b4a:	48 89 c7             	mov    rdi,rax
  5e0b4d:	e8 16 b3 e6 ff       	call   44be68
  5e0b52:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0b59:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0b60:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e0b67:	48 8d 95 1f ff ff ff 	lea    rdx,[rbp-0xe1]
  5e0b6e:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  5e0b75:	48 89 ce             	mov    rsi,rcx
  5e0b78:	48 89 c7             	mov    rdi,rax
  5e0b7b:	e8 48 b6 e6 ff       	call   44c1c8
  5e0b80:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5e0b84:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e0b8b:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e0b91:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  5e0b98:	48 89 c6             	mov    rsi,rax
  5e0b9b:	48 89 cf             	mov    rdi,rcx
  5e0b9e:	e8 97 1a 00 00       	call   5e263a
  5e0ba3:	eb 1c                	jmp    5e0bc1
  5e0ba5:	89 d3                	mov    ebx,edx
  5e0ba7:	49 89 c4             	mov    r12,rax
  5e0baa:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  5e0bb1:	48 89 c7             	mov    rdi,rax
  5e0bb4:	e8 ef b5 e6 ff       	call   44c1a8
  5e0bb9:	4c 89 e0             	mov    rax,r12
  5e0bbc:	48 63 d3             	movsxd rdx,ebx
  5e0bbf:	eb 11                	jmp    5e0bd2
  5e0bc1:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  5e0bc8:	48 89 c7             	mov    rdi,rax
  5e0bcb:	e8 d8 b5 e6 ff       	call   44c1a8
  5e0bd0:	eb 22                	jmp    5e0bf4
  5e0bd2:	89 d3                	mov    ebx,edx
  5e0bd4:	49 89 c4             	mov    r12,rax
  5e0bd7:	48 8d 85 1f ff ff ff 	lea    rax,[rbp-0xe1]
  5e0bde:	48 89 c7             	mov    rdi,rax
  5e0be1:	e8 f2 b6 e6 ff       	call   44c2d8
  5e0be6:	4c 89 e0             	mov    rax,r12
  5e0be9:	48 63 d3             	movsxd rdx,ebx
  5e0bec:	48 89 c7             	mov    rdi,rax
  5e0bef:	e8 34 ac e6 ff       	call   44b828
  5e0bf4:	48 8d 85 1f ff ff ff 	lea    rax,[rbp-0xe1]
  5e0bfb:	48 89 c7             	mov    rdi,rax
  5e0bfe:	e8 d5 b6 e6 ff       	call   44c2d8
  5e0c03:	e9 17 08 00 00       	jmp    5e141f
  5e0c08:	48 8d 85 2f ff ff ff 	lea    rax,[rbp-0xd1]
  5e0c0f:	48 89 c7             	mov    rdi,rax
  5e0c12:	e8 51 b2 e6 ff       	call   44be68
  5e0c17:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0c1e:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0c25:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e0c2c:	48 8d 95 2f ff ff ff 	lea    rdx,[rbp-0xd1]
  5e0c33:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5e0c3a:	48 89 ce             	mov    rsi,rcx
  5e0c3d:	48 89 c7             	mov    rdi,rax
  5e0c40:	e8 83 b5 e6 ff       	call   44c1c8
  5e0c45:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0c49:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e0c50:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e0c56:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5e0c5d:	48 89 c6             	mov    rsi,rax
  5e0c60:	48 89 cf             	mov    rdi,rcx
  5e0c63:	e8 d2 19 00 00       	call   5e263a
  5e0c68:	eb 1c                	jmp    5e0c86
  5e0c6a:	89 d3                	mov    ebx,edx
  5e0c6c:	49 89 c4             	mov    r12,rax
  5e0c6f:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5e0c76:	48 89 c7             	mov    rdi,rax
  5e0c79:	e8 2a b5 e6 ff       	call   44c1a8
  5e0c7e:	4c 89 e0             	mov    rax,r12
  5e0c81:	48 63 d3             	movsxd rdx,ebx
  5e0c84:	eb 11                	jmp    5e0c97
  5e0c86:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5e0c8d:	48 89 c7             	mov    rdi,rax
  5e0c90:	e8 13 b5 e6 ff       	call   44c1a8
  5e0c95:	eb 22                	jmp    5e0cb9
  5e0c97:	89 d3                	mov    ebx,edx
  5e0c99:	49 89 c4             	mov    r12,rax
  5e0c9c:	48 8d 85 2f ff ff ff 	lea    rax,[rbp-0xd1]
  5e0ca3:	48 89 c7             	mov    rdi,rax
  5e0ca6:	e8 2d b6 e6 ff       	call   44c2d8
  5e0cab:	4c 89 e0             	mov    rax,r12
  5e0cae:	48 63 d3             	movsxd rdx,ebx
  5e0cb1:	48 89 c7             	mov    rdi,rax
  5e0cb4:	e8 6f ab e6 ff       	call   44b828
  5e0cb9:	48 8d 85 2f ff ff ff 	lea    rax,[rbp-0xd1]
  5e0cc0:	48 89 c7             	mov    rdi,rax
  5e0cc3:	e8 10 b6 e6 ff       	call   44c2d8
  5e0cc8:	e9 52 07 00 00       	jmp    5e141f
  5e0ccd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0cd1:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0cd7:	83 f8 0e             	cmp    eax,0xe
  5e0cda:	74 13                	je     5e0cef
  5e0cdc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0ce0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0ce6:	83 f8 04             	cmp    eax,0x4
  5e0ce9:	0f 85 e5 01 00 00    	jne    5e0ed4
  5e0cef:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0cf3:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5e0cf9:	48 8b 05 c8 d7 8a 01 	mov    rax,QWORD PTR [rip+0x18ad7c8]        # 1e8e4c8
  5e0d00:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e0d07:	89 d6                	mov    esi,edx
  5e0d09:	48 89 c7             	mov    rdi,rax
  5e0d0c:	e8 1d a7 ed ff       	call   4bb42e
  5e0d11:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5e0d15:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5e0d1a:	74 21                	je     5e0d3d
  5e0d1c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e0d20:	48 89 c7             	mov    rdi,rax
  5e0d23:	e8 a2 91 ed ff       	call   4b9eca
  5e0d28:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e0d2c:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5e0d32:	39 d0                	cmp    eax,edx
  5e0d34:	75 07                	jne    5e0d3d
  5e0d36:	b8 01 00 00 00       	mov    eax,0x1
  5e0d3b:	eb 05                	jmp    5e0d42
  5e0d3d:	b8 00 00 00 00       	mov    eax,0x0
  5e0d42:	84 c0                	test   al,al
  5e0d44:	0f 84 c5 00 00 00    	je     5e0e0f
  5e0d4a:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  5e0d51:	48 89 c7             	mov    rdi,rax
  5e0d54:	e8 0f b1 e6 ff       	call   44be68
  5e0d59:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0d60:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0d67:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e0d6e:	48 8d 95 3f ff ff ff 	lea    rdx,[rbp-0xc1]
  5e0d75:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5e0d7c:	48 89 ce             	mov    rsi,rcx
  5e0d7f:	48 89 c7             	mov    rdi,rax
  5e0d82:	e8 41 b4 e6 ff       	call   44c1c8
  5e0d87:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e0d8b:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e0d92:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e0d98:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5e0d9f:	48 89 c6             	mov    rsi,rax
  5e0da2:	48 89 cf             	mov    rdi,rcx
  5e0da5:	e8 90 18 00 00       	call   5e263a
  5e0daa:	eb 1c                	jmp    5e0dc8
  5e0dac:	89 d3                	mov    ebx,edx
  5e0dae:	49 89 c4             	mov    r12,rax
  5e0db1:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5e0db8:	48 89 c7             	mov    rdi,rax
  5e0dbb:	e8 e8 b3 e6 ff       	call   44c1a8
  5e0dc0:	4c 89 e0             	mov    rax,r12
  5e0dc3:	48 63 d3             	movsxd rdx,ebx
  5e0dc6:	eb 11                	jmp    5e0dd9
  5e0dc8:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  5e0dcf:	48 89 c7             	mov    rdi,rax
  5e0dd2:	e8 d1 b3 e6 ff       	call   44c1a8
  5e0dd7:	eb 22                	jmp    5e0dfb
  5e0dd9:	89 d3                	mov    ebx,edx
  5e0ddb:	49 89 c4             	mov    r12,rax
  5e0dde:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  5e0de5:	48 89 c7             	mov    rdi,rax
  5e0de8:	e8 eb b4 e6 ff       	call   44c2d8
  5e0ded:	4c 89 e0             	mov    rax,r12
  5e0df0:	48 63 d3             	movsxd rdx,ebx
  5e0df3:	48 89 c7             	mov    rdi,rax
  5e0df6:	e8 2d aa e6 ff       	call   44b828
  5e0dfb:	48 8d 85 3f ff ff ff 	lea    rax,[rbp-0xc1]
  5e0e02:	48 89 c7             	mov    rdi,rax
  5e0e05:	e8 ce b4 e6 ff       	call   44c2d8
  5e0e0a:	e9 10 06 00 00       	jmp    5e141f
  5e0e0f:	48 8d 85 4f ff ff ff 	lea    rax,[rbp-0xb1]
  5e0e16:	48 89 c7             	mov    rdi,rax
  5e0e19:	e8 4a b0 e6 ff       	call   44be68
  5e0e1e:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0e25:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0e2c:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e0e33:	48 8d 95 4f ff ff ff 	lea    rdx,[rbp-0xb1]
  5e0e3a:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5e0e41:	48 89 ce             	mov    rsi,rcx
  5e0e44:	48 89 c7             	mov    rdi,rax
  5e0e47:	e8 7c b3 e6 ff       	call   44c1c8
  5e0e4c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e0e50:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e0e57:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e0e5d:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5e0e64:	48 89 c6             	mov    rsi,rax
  5e0e67:	48 89 cf             	mov    rdi,rcx
  5e0e6a:	e8 cb 17 00 00       	call   5e263a
  5e0e6f:	eb 1c                	jmp    5e0e8d
  5e0e71:	89 d3                	mov    ebx,edx
  5e0e73:	49 89 c4             	mov    r12,rax
  5e0e76:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5e0e7d:	48 89 c7             	mov    rdi,rax
  5e0e80:	e8 23 b3 e6 ff       	call   44c1a8
  5e0e85:	4c 89 e0             	mov    rax,r12
  5e0e88:	48 63 d3             	movsxd rdx,ebx
  5e0e8b:	eb 11                	jmp    5e0e9e
  5e0e8d:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5e0e94:	48 89 c7             	mov    rdi,rax
  5e0e97:	e8 0c b3 e6 ff       	call   44c1a8
  5e0e9c:	eb 22                	jmp    5e0ec0
  5e0e9e:	89 d3                	mov    ebx,edx
  5e0ea0:	49 89 c4             	mov    r12,rax
  5e0ea3:	48 8d 85 4f ff ff ff 	lea    rax,[rbp-0xb1]
  5e0eaa:	48 89 c7             	mov    rdi,rax
  5e0ead:	e8 26 b4 e6 ff       	call   44c2d8
  5e0eb2:	4c 89 e0             	mov    rax,r12
  5e0eb5:	48 63 d3             	movsxd rdx,ebx
  5e0eb8:	48 89 c7             	mov    rdi,rax
  5e0ebb:	e8 68 a9 e6 ff       	call   44b828
  5e0ec0:	48 8d 85 4f ff ff ff 	lea    rax,[rbp-0xb1]
  5e0ec7:	48 89 c7             	mov    rdi,rax
  5e0eca:	e8 09 b4 e6 ff       	call   44c2d8
  5e0ecf:	e9 4b 05 00 00       	jmp    5e141f
  5e0ed4:	48 8d 85 5f ff ff ff 	lea    rax,[rbp-0xa1]
  5e0edb:	48 89 c7             	mov    rdi,rax
  5e0ede:	e8 85 af e6 ff       	call   44be68
  5e0ee3:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e0eea:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e0ef1:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e0ef8:	48 8d 95 5f ff ff ff 	lea    rdx,[rbp-0xa1]
  5e0eff:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  5e0f06:	48 89 ce             	mov    rsi,rcx
  5e0f09:	48 89 c7             	mov    rdi,rax
  5e0f0c:	e8 b7 b2 e6 ff       	call   44c1c8
  5e0f11:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0f15:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e0f1c:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e0f22:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  5e0f29:	48 89 c6             	mov    rsi,rax
  5e0f2c:	48 89 cf             	mov    rdi,rcx
  5e0f2f:	e8 06 17 00 00       	call   5e263a
  5e0f34:	eb 1c                	jmp    5e0f52
  5e0f36:	89 d3                	mov    ebx,edx
  5e0f38:	49 89 c4             	mov    r12,rax
  5e0f3b:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  5e0f42:	48 89 c7             	mov    rdi,rax
  5e0f45:	e8 5e b2 e6 ff       	call   44c1a8
  5e0f4a:	4c 89 e0             	mov    rax,r12
  5e0f4d:	48 63 d3             	movsxd rdx,ebx
  5e0f50:	eb 11                	jmp    5e0f63
  5e0f52:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  5e0f59:	48 89 c7             	mov    rdi,rax
  5e0f5c:	e8 47 b2 e6 ff       	call   44c1a8
  5e0f61:	eb 22                	jmp    5e0f85
  5e0f63:	89 d3                	mov    ebx,edx
  5e0f65:	49 89 c4             	mov    r12,rax
  5e0f68:	48 8d 85 5f ff ff ff 	lea    rax,[rbp-0xa1]
  5e0f6f:	48 89 c7             	mov    rdi,rax
  5e0f72:	e8 61 b3 e6 ff       	call   44c2d8
  5e0f77:	4c 89 e0             	mov    rax,r12
  5e0f7a:	48 63 d3             	movsxd rdx,ebx
  5e0f7d:	48 89 c7             	mov    rdi,rax
  5e0f80:	e8 a3 a8 e6 ff       	call   44b828
  5e0f85:	48 8d 85 5f ff ff ff 	lea    rax,[rbp-0xa1]
  5e0f8c:	48 89 c7             	mov    rdi,rax
  5e0f8f:	e8 44 b3 e6 ff       	call   44c2d8
  5e0f94:	e9 86 04 00 00       	jmp    5e141f
  5e0f99:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0f9d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0fa3:	83 f8 0d             	cmp    eax,0xd
  5e0fa6:	74 13                	je     5e0fbb
  5e0fa8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0fac:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e0fb2:	83 f8 07             	cmp    eax,0x7
  5e0fb5:	0f 85 e5 01 00 00    	jne    5e11a0
  5e0fbb:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e0fbf:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e0fc5:	48 8b 05 fc d4 8a 01 	mov    rax,QWORD PTR [rip+0x18ad4fc]        # 1e8e4c8
  5e0fcc:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e0fd3:	89 d6                	mov    esi,edx
  5e0fd5:	48 89 c7             	mov    rdi,rax
  5e0fd8:	e8 51 a4 ed ff       	call   4bb42e
  5e0fdd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5e0fe1:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5e0fe6:	74 21                	je     5e1009
  5e0fe8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e0fec:	48 89 c7             	mov    rdi,rax
  5e0fef:	e8 d6 8e ed ff       	call   4b9eca
  5e0ff4:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e0ff8:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5e0ffe:	39 d0                	cmp    eax,edx
  5e1000:	75 07                	jne    5e1009
  5e1002:	b8 01 00 00 00       	mov    eax,0x1
  5e1007:	eb 05                	jmp    5e100e
  5e1009:	b8 00 00 00 00       	mov    eax,0x0
  5e100e:	84 c0                	test   al,al
  5e1010:	0f 84 c5 00 00 00    	je     5e10db
  5e1016:	48 8d 85 6f ff ff ff 	lea    rax,[rbp-0x91]
  5e101d:	48 89 c7             	mov    rdi,rax
  5e1020:	e8 43 ae e6 ff       	call   44be68
  5e1025:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e102c:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1033:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e103a:	48 8d 95 6f ff ff ff 	lea    rdx,[rbp-0x91]
  5e1041:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  5e1048:	48 89 ce             	mov    rsi,rcx
  5e104b:	48 89 c7             	mov    rdi,rax
  5e104e:	e8 75 b1 e6 ff       	call   44c1c8
  5e1053:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1057:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e105e:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e1064:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  5e106b:	48 89 c6             	mov    rsi,rax
  5e106e:	48 89 cf             	mov    rdi,rcx
  5e1071:	e8 b4 11 00 00       	call   5e222a
  5e1076:	eb 1c                	jmp    5e1094
  5e1078:	89 d3                	mov    ebx,edx
  5e107a:	49 89 c4             	mov    r12,rax
  5e107d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  5e1084:	48 89 c7             	mov    rdi,rax
  5e1087:	e8 1c b1 e6 ff       	call   44c1a8
  5e108c:	4c 89 e0             	mov    rax,r12
  5e108f:	48 63 d3             	movsxd rdx,ebx
  5e1092:	eb 11                	jmp    5e10a5
  5e1094:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  5e109b:	48 89 c7             	mov    rdi,rax
  5e109e:	e8 05 b1 e6 ff       	call   44c1a8
  5e10a3:	eb 22                	jmp    5e10c7
  5e10a5:	89 d3                	mov    ebx,edx
  5e10a7:	49 89 c4             	mov    r12,rax
  5e10aa:	48 8d 85 6f ff ff ff 	lea    rax,[rbp-0x91]
  5e10b1:	48 89 c7             	mov    rdi,rax
  5e10b4:	e8 1f b2 e6 ff       	call   44c2d8
  5e10b9:	4c 89 e0             	mov    rax,r12
  5e10bc:	48 63 d3             	movsxd rdx,ebx
  5e10bf:	48 89 c7             	mov    rdi,rax
  5e10c2:	e8 61 a7 e6 ff       	call   44b828
  5e10c7:	48 8d 85 6f ff ff ff 	lea    rax,[rbp-0x91]
  5e10ce:	48 89 c7             	mov    rdi,rax
  5e10d1:	e8 02 b2 e6 ff       	call   44c2d8
  5e10d6:	e9 44 03 00 00       	jmp    5e141f
  5e10db:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  5e10e2:	48 89 c7             	mov    rdi,rax
  5e10e5:	e8 7e ad e6 ff       	call   44be68
  5e10ea:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e10f1:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e10f8:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e10ff:	48 8d 95 7f ff ff ff 	lea    rdx,[rbp-0x81]
  5e1106:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  5e110d:	48 89 ce             	mov    rsi,rcx
  5e1110:	48 89 c7             	mov    rdi,rax
  5e1113:	e8 b0 b0 e6 ff       	call   44c1c8
  5e1118:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e111c:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e1123:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e1129:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  5e1130:	48 89 c6             	mov    rsi,rax
  5e1133:	48 89 cf             	mov    rdi,rcx
  5e1136:	e8 ef 10 00 00       	call   5e222a
  5e113b:	eb 1c                	jmp    5e1159
  5e113d:	89 d3                	mov    ebx,edx
  5e113f:	49 89 c4             	mov    r12,rax
  5e1142:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  5e1149:	48 89 c7             	mov    rdi,rax
  5e114c:	e8 57 b0 e6 ff       	call   44c1a8
  5e1151:	4c 89 e0             	mov    rax,r12
  5e1154:	48 63 d3             	movsxd rdx,ebx
  5e1157:	eb 11                	jmp    5e116a
  5e1159:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  5e1160:	48 89 c7             	mov    rdi,rax
  5e1163:	e8 40 b0 e6 ff       	call   44c1a8
  5e1168:	eb 22                	jmp    5e118c
  5e116a:	89 d3                	mov    ebx,edx
  5e116c:	49 89 c4             	mov    r12,rax
  5e116f:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  5e1176:	48 89 c7             	mov    rdi,rax
  5e1179:	e8 5a b1 e6 ff       	call   44c2d8
  5e117e:	4c 89 e0             	mov    rax,r12
  5e1181:	48 63 d3             	movsxd rdx,ebx
  5e1184:	48 89 c7             	mov    rdi,rax
  5e1187:	e8 9c a6 e6 ff       	call   44b828
  5e118c:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  5e1193:	48 89 c7             	mov    rdi,rax
  5e1196:	e8 3d b1 e6 ff       	call   44c2d8
  5e119b:	e9 7f 02 00 00       	jmp    5e141f
  5e11a0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e11a4:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e11aa:	83 f8 0e             	cmp    eax,0xe
  5e11ad:	74 13                	je     5e11c2
  5e11af:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e11b3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e11b9:	83 f8 04             	cmp    eax,0x4
  5e11bc:	0f 85 b5 01 00 00    	jne    5e1377
  5e11c2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e11c6:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5e11cc:	48 8b 05 f5 d2 8a 01 	mov    rax,QWORD PTR [rip+0x18ad2f5]        # 1e8e4c8
  5e11d3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e11da:	89 d6                	mov    esi,edx
  5e11dc:	48 89 c7             	mov    rdi,rax
  5e11df:	e8 4a a2 ed ff       	call   4bb42e
  5e11e4:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5e11e8:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5e11ed:	74 21                	je     5e1210
  5e11ef:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e11f3:	48 89 c7             	mov    rdi,rax
  5e11f6:	e8 cf 8c ed ff       	call   4b9eca
  5e11fb:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e11ff:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5e1205:	39 d0                	cmp    eax,edx
  5e1207:	75 07                	jne    5e1210
  5e1209:	b8 01 00 00 00       	mov    eax,0x1
  5e120e:	eb 05                	jmp    5e1215
  5e1210:	b8 00 00 00 00       	mov    eax,0x0
  5e1215:	84 c0                	test   al,al
  5e1217:	0f 84 ad 00 00 00    	je     5e12ca
  5e121d:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  5e1221:	48 89 c7             	mov    rdi,rax
  5e1224:	e8 3f ac e6 ff       	call   44be68
  5e1229:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1230:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1237:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e123e:	48 8d 55 8f          	lea    rdx,[rbp-0x71]
  5e1242:	48 8d 45 80          	lea    rax,[rbp-0x80]
  5e1246:	48 89 ce             	mov    rsi,rcx
  5e1249:	48 89 c7             	mov    rdi,rax
  5e124c:	e8 77 af e6 ff       	call   44c1c8
  5e1251:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1255:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e125c:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e1262:	48 8d 45 80          	lea    rax,[rbp-0x80]
  5e1266:	48 89 c6             	mov    rsi,rax
  5e1269:	48 89 cf             	mov    rdi,rcx
  5e126c:	e8 b9 0f 00 00       	call   5e222a
  5e1271:	eb 19                	jmp    5e128c
  5e1273:	89 d3                	mov    ebx,edx
  5e1275:	49 89 c4             	mov    r12,rax
  5e1278:	48 8d 45 80          	lea    rax,[rbp-0x80]
  5e127c:	48 89 c7             	mov    rdi,rax
  5e127f:	e8 24 af e6 ff       	call   44c1a8
  5e1284:	4c 89 e0             	mov    rax,r12
  5e1287:	48 63 d3             	movsxd rdx,ebx
  5e128a:	eb 0e                	jmp    5e129a
  5e128c:	48 8d 45 80          	lea    rax,[rbp-0x80]
  5e1290:	48 89 c7             	mov    rdi,rax
  5e1293:	e8 10 af e6 ff       	call   44c1a8
  5e1298:	eb 1f                	jmp    5e12b9
  5e129a:	89 d3                	mov    ebx,edx
  5e129c:	49 89 c4             	mov    r12,rax
  5e129f:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  5e12a3:	48 89 c7             	mov    rdi,rax
  5e12a6:	e8 2d b0 e6 ff       	call   44c2d8
  5e12ab:	4c 89 e0             	mov    rax,r12
  5e12ae:	48 63 d3             	movsxd rdx,ebx
  5e12b1:	48 89 c7             	mov    rdi,rax
  5e12b4:	e8 6f a5 e6 ff       	call   44b828
  5e12b9:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  5e12bd:	48 89 c7             	mov    rdi,rax
  5e12c0:	e8 13 b0 e6 ff       	call   44c2d8
  5e12c5:	e9 55 01 00 00       	jmp    5e141f
  5e12ca:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  5e12ce:	48 89 c7             	mov    rdi,rax
  5e12d1:	e8 92 ab e6 ff       	call   44be68
  5e12d6:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e12dd:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e12e4:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e12eb:	48 8d 55 9f          	lea    rdx,[rbp-0x61]
  5e12ef:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5e12f3:	48 89 ce             	mov    rsi,rcx
  5e12f6:	48 89 c7             	mov    rdi,rax
  5e12f9:	e8 ca ae e6 ff       	call   44c1c8
  5e12fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1302:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e1309:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e130f:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5e1313:	48 89 c6             	mov    rsi,rax
  5e1316:	48 89 cf             	mov    rdi,rcx
  5e1319:	e8 0c 0f 00 00       	call   5e222a
  5e131e:	eb 19                	jmp    5e1339
  5e1320:	89 d3                	mov    ebx,edx
  5e1322:	49 89 c4             	mov    r12,rax
  5e1325:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5e1329:	48 89 c7             	mov    rdi,rax
  5e132c:	e8 77 ae e6 ff       	call   44c1a8
  5e1331:	4c 89 e0             	mov    rax,r12
  5e1334:	48 63 d3             	movsxd rdx,ebx
  5e1337:	eb 0e                	jmp    5e1347
  5e1339:	48 8d 45 90          	lea    rax,[rbp-0x70]
  5e133d:	48 89 c7             	mov    rdi,rax
  5e1340:	e8 63 ae e6 ff       	call   44c1a8
  5e1345:	eb 1f                	jmp    5e1366
  5e1347:	89 d3                	mov    ebx,edx
  5e1349:	49 89 c4             	mov    r12,rax
  5e134c:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  5e1350:	48 89 c7             	mov    rdi,rax
  5e1353:	e8 80 af e6 ff       	call   44c2d8
  5e1358:	4c 89 e0             	mov    rax,r12
  5e135b:	48 63 d3             	movsxd rdx,ebx
  5e135e:	48 89 c7             	mov    rdi,rax
  5e1361:	e8 c2 a4 e6 ff       	call   44b828
  5e1366:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  5e136a:	48 89 c7             	mov    rdi,rax
  5e136d:	e8 66 af e6 ff       	call   44c2d8
  5e1372:	e9 a8 00 00 00       	jmp    5e141f
  5e1377:	48 8d 45 af          	lea    rax,[rbp-0x51]
  5e137b:	48 89 c7             	mov    rdi,rax
  5e137e:	e8 e5 aa e6 ff       	call   44be68
  5e1383:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e138a:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1391:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  5e1398:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  5e139c:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  5e13a0:	48 89 ce             	mov    rsi,rcx
  5e13a3:	48 89 c7             	mov    rdi,rax
  5e13a6:	e8 1d ae e6 ff       	call   44c1c8
  5e13ab:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e13af:	48 8d 88 40 12 00 00 	lea    rcx,[rax+0x1240]
  5e13b6:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e13bc:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  5e13c0:	48 89 c6             	mov    rsi,rax
  5e13c3:	48 89 cf             	mov    rdi,rcx
  5e13c6:	e8 5f 0e 00 00       	call   5e222a
  5e13cb:	eb 19                	jmp    5e13e6
  5e13cd:	89 d3                	mov    ebx,edx
  5e13cf:	49 89 c4             	mov    r12,rax
  5e13d2:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  5e13d6:	48 89 c7             	mov    rdi,rax
  5e13d9:	e8 ca ad e6 ff       	call   44c1a8
  5e13de:	4c 89 e0             	mov    rax,r12
  5e13e1:	48 63 d3             	movsxd rdx,ebx
  5e13e4:	eb 0e                	jmp    5e13f4
  5e13e6:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  5e13ea:	48 89 c7             	mov    rdi,rax
  5e13ed:	e8 b6 ad e6 ff       	call   44c1a8
  5e13f2:	eb 1f                	jmp    5e1413
  5e13f4:	89 d3                	mov    ebx,edx
  5e13f6:	49 89 c4             	mov    r12,rax
  5e13f9:	48 8d 45 af          	lea    rax,[rbp-0x51]
  5e13fd:	48 89 c7             	mov    rdi,rax
  5e1400:	e8 d3 ae e6 ff       	call   44c2d8
  5e1405:	4c 89 e0             	mov    rax,r12
  5e1408:	48 63 d3             	movsxd rdx,ebx
  5e140b:	48 89 c7             	mov    rdi,rax
  5e140e:	e8 15 a4 e6 ff       	call   44b828
  5e1413:	48 8d 45 af          	lea    rax,[rbp-0x51]
  5e1417:	48 89 c7             	mov    rdi,rax
  5e141a:	e8 b9 ae e6 ff       	call   44c2d8
  5e141f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e1423:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e1429:	83 f8 0d             	cmp    eax,0xd
  5e142c:	74 13                	je     5e1441
  5e142e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e1432:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e1438:	83 f8 07             	cmp    eax,0x7
  5e143b:	0f 85 a7 00 00 00    	jne    5e14e8
  5e1441:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1448:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e144e:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5e1451:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e1455:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e145b:	48 8b 05 66 d0 8a 01 	mov    rax,QWORD PTR [rip+0x18ad066]        # 1e8e4c8
  5e1462:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1469:	89 d6                	mov    esi,edx
  5e146b:	48 89 c7             	mov    rdi,rax
  5e146e:	e8 bb 9f ed ff       	call   4bb42e
  5e1473:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5e1477:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5e147c:	74 35                	je     5e14b3
  5e147e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5e1482:	48 89 c7             	mov    rdi,rax
  5e1485:	e8 40 8a ed ff       	call   4b9eca
  5e148a:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e148e:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5e1494:	39 d0                	cmp    eax,edx
  5e1496:	75 1b                	jne    5e14b3
  5e1498:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e149f:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e14a6:	48 3b 45 e0          	cmp    rax,QWORD PTR [rbp-0x20]
  5e14aa:	74 07                	je     5e14b3
  5e14ac:	b8 01 00 00 00       	mov    eax,0x1
  5e14b1:	eb 05                	jmp    5e14b8
  5e14b3:	b8 00 00 00 00       	mov    eax,0x0
  5e14b8:	84 c0                	test   al,al
  5e14ba:	74 18                	je     5e14d4
  5e14bc:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e14c0:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e14c6:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e14cd:	89 10                	mov    DWORD PTR [rax],edx
  5e14cf:	e9 e6 00 00 00       	jmp    5e15ba
  5e14d4:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e14db:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e14e1:	89 10                	mov    DWORD PTR [rax],edx
  5e14e3:	e9 d2 00 00 00       	jmp    5e15ba
  5e14e8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e14ec:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e14f2:	83 f8 04             	cmp    eax,0x4
  5e14f5:	74 13                	je     5e150a
  5e14f7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e14fb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e1501:	83 f8 0e             	cmp    eax,0xe
  5e1504:	0f 85 a1 00 00 00    	jne    5e15ab
  5e150a:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1511:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e1517:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5e151a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e151e:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5e1524:	48 8b 05 9d cf 8a 01 	mov    rax,QWORD PTR [rip+0x18acf9d]        # 1e8e4c8
  5e152b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1532:	89 d6                	mov    esi,edx
  5e1534:	48 89 c7             	mov    rdi,rax
  5e1537:	e8 f2 9e ed ff       	call   4bb42e
  5e153c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5e1540:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5e1545:	74 35                	je     5e157c
  5e1547:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e154b:	48 89 c7             	mov    rdi,rax
  5e154e:	e8 77 89 ed ff       	call   4b9eca
  5e1553:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5e1557:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5e155d:	39 d0                	cmp    eax,edx
  5e155f:	75 1b                	jne    5e157c
  5e1561:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1568:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e156f:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  5e1573:	74 07                	je     5e157c
  5e1575:	b8 01 00 00 00       	mov    eax,0x1
  5e157a:	eb 05                	jmp    5e1581
  5e157c:	b8 00 00 00 00       	mov    eax,0x0
  5e1581:	84 c0                	test   al,al
  5e1583:	74 15                	je     5e159a
  5e1585:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5e1589:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5e158f:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1596:	89 10                	mov    DWORD PTR [rax],edx
  5e1598:	eb 20                	jmp    5e15ba
  5e159a:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e15a1:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e15a7:	89 10                	mov    DWORD PTR [rax],edx
  5e15a9:	eb 0f                	jmp    5e15ba
  5e15ab:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e15b2:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e15b8:	89 10                	mov    DWORD PTR [rax],edx
  5e15ba:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e15c1:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e15c7:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5e15ca:	c7 45 bc ff ff ff ff 	mov    DWORD PTR [rbp-0x44],0xffffffff
  5e15d1:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  5e15d8:	e9 dd 00 00 00       	jmp    5e16ba
  5e15dd:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5e15e0:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e15e7:	48 63 d2             	movsxd rdx,edx
  5e15ea:	48 83 c2 1c          	add    rdx,0x1c
  5e15ee:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e15f2:	85 c0                	test   eax,eax
  5e15f4:	75 0b                	jne    5e1601
  5e15f6:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  5e15f9:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5e15fc:	e9 b5 00 00 00       	jmp    5e16b6
  5e1601:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5e1604:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e160b:	48 63 d2             	movsxd rdx,edx
  5e160e:	48 83 c2 1c          	add    rdx,0x1c
  5e1612:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1616:	3b 85 04 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xfc]
  5e161c:	0f 85 94 00 00 00    	jne    5e16b6
  5e1622:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  5e1625:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5e1628:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e162f:	48 63 d2             	movsxd rdx,edx
  5e1632:	48 83 c2 20          	add    rdx,0x20
  5e1636:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e163a:	89 c2                	mov    edx,eax
  5e163c:	03 95 00 ff ff ff    	add    edx,DWORD PTR [rbp-0x100]
  5e1642:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1649:	48 63 c9             	movsxd rcx,ecx
  5e164c:	48 83 c1 20          	add    rcx,0x20
  5e1650:	89 54 88 04          	mov    DWORD PTR [rax+rcx*4+0x4],edx
  5e1654:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5e1657:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e165e:	48 63 d2             	movsxd rdx,edx
  5e1661:	48 83 c2 48          	add    rdx,0x48
  5e1665:	0f b7 44 50 0c       	movzx  eax,WORD PTR [rax+rdx*2+0xc]
  5e166a:	98                   	cwde
  5e166b:	3b 85 fc fe ff ff    	cmp    eax,DWORD PTR [rbp-0x104]
  5e1671:	7d 1e                	jge    5e1691
  5e1673:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  5e1676:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  5e167c:	89 c2                	mov    edx,eax
  5e167e:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1685:	48 63 c9             	movsxd rcx,ecx
  5e1688:	48 83 c1 48          	add    rcx,0x48
  5e168c:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  5e1691:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  5e1694:	48 8b 05 2d ce 8a 01 	mov    rax,QWORD PTR [rip+0x18ace2d]        # 1e8e4c8
  5e169b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e169e:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e16a5:	48 63 c9             	movsxd rcx,ecx
  5e16a8:	48 83 c1 24          	add    rcx,0x24
  5e16ac:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  5e16af:	b8 01 00 00 00       	mov    eax,0x1
  5e16b4:	eb 79                	jmp    5e172f
  5e16b6:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  5e16ba:	83 7d b8 02          	cmp    DWORD PTR [rbp-0x48],0x2
  5e16be:	0f 9e c0             	setle  al
  5e16c1:	84 c0                	test   al,al
  5e16c3:	0f 85 14 ff ff ff    	jne    5e15dd
  5e16c9:	83 7d bc ff          	cmp    DWORD PTR [rbp-0x44],0xffffffff
  5e16cd:	74 5b                	je     5e172a
  5e16cf:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5e16d2:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e16d9:	48 63 d2             	movsxd rdx,edx
  5e16dc:	48 8d 4a 1c          	lea    rcx,[rdx+0x1c]
  5e16e0:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  5e16e6:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  5e16ea:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5e16ed:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e16f4:	48 63 d2             	movsxd rdx,edx
  5e16f7:	48 8d 4a 20          	lea    rcx,[rdx+0x20]
  5e16fb:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  5e1701:	89 54 88 04          	mov    DWORD PTR [rax+rcx*4+0x4],edx
  5e1705:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5e1708:	48 8b 05 b9 cd 8a 01 	mov    rax,QWORD PTR [rip+0x18acdb9]        # 1e8e4c8
  5e170f:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e1712:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5e1719:	48 63 c9             	movsxd rcx,ecx
  5e171c:	48 83 c1 24          	add    rcx,0x24
  5e1720:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  5e1723:	b8 01 00 00 00       	mov    eax,0x1
  5e1728:	eb 05                	jmp    5e172f
  5e172a:	b8 00 00 00 00       	mov    eax,0x0
  5e172f:	48 81 c4 00 01 00 00 	add    rsp,0x100
  5e1736:	5b                   	pop    rbx
  5e1737:	41 5c                	pop    r12
  5e1739:	c9                   	leave
  5e173a:	c3                   	ret
