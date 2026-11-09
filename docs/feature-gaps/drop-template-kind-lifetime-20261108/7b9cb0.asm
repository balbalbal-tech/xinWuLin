  7b9cb0:	55                   	push   rbp
  7b9cb1:	48 89 e5             	mov    rbp,rsp
  7b9cb4:	53                   	push   rbx
  7b9cb5:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  7b9cbc:	48 89 fb             	mov    rbx,rdi
  7b9cbf:	48 89 b5 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rsi
  7b9cc6:	89 95 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],edx
  7b9ccc:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  7b9cd0:	48 89 c7             	mov    rdi,rax
  7b9cd3:	e8 c0 60 00 00       	call   7bfd98
  7b9cd8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  7b9cdf:	48 8d 95 44 ff ff ff 	lea    rdx,[rbp-0xbc]
  7b9ce6:	48 89 d6             	mov    rsi,rdx
  7b9ce9:	48 89 c7             	mov    rdi,rax
  7b9cec:	e8 bd 60 00 00       	call   7bfdae
  7b9cf1:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  7b9cf5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  7b9cfc:	48 89 c7             	mov    rdi,rax
  7b9cff:	e8 d0 60 00 00       	call   7bfdd4
  7b9d04:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  7b9d08:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  7b9d0c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  7b9d10:	48 89 d6             	mov    rsi,rdx
  7b9d13:	48 89 c7             	mov    rdi,rax
  7b9d16:	e8 d3 60 00 00       	call   7bfdee
  7b9d1b:	84 c0                	test   al,al
  7b9d1d:	0f 84 88 00 00 00    	je     7b9dab
  7b9d23:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  7b9d27:	48 89 c7             	mov    rdi,rax
  7b9d2a:	e8 e1 60 00 00       	call   7bfe10
  7b9d2f:	48 8b 50 04          	mov    rdx,QWORD PTR [rax+0x4]
  7b9d33:	48 89 13             	mov    QWORD PTR [rbx],rdx
  7b9d36:	48 8b 50 0c          	mov    rdx,QWORD PTR [rax+0xc]
  7b9d3a:	48 89 53 08          	mov    QWORD PTR [rbx+0x8],rdx
  7b9d3e:	48 8b 50 14          	mov    rdx,QWORD PTR [rax+0x14]
  7b9d42:	48 89 53 10          	mov    QWORD PTR [rbx+0x10],rdx
  7b9d46:	48 8b 50 1c          	mov    rdx,QWORD PTR [rax+0x1c]
  7b9d4a:	48 89 53 18          	mov    QWORD PTR [rbx+0x18],rdx
  7b9d4e:	48 8b 50 24          	mov    rdx,QWORD PTR [rax+0x24]
  7b9d52:	48 89 53 20          	mov    QWORD PTR [rbx+0x20],rdx
  7b9d56:	48 8b 50 2c          	mov    rdx,QWORD PTR [rax+0x2c]
  7b9d5a:	48 89 53 28          	mov    QWORD PTR [rbx+0x28],rdx
  7b9d5e:	48 8b 50 34          	mov    rdx,QWORD PTR [rax+0x34]
  7b9d62:	48 89 53 30          	mov    QWORD PTR [rbx+0x30],rdx
  7b9d66:	48 8b 50 3c          	mov    rdx,QWORD PTR [rax+0x3c]
  7b9d6a:	48 89 53 38          	mov    QWORD PTR [rbx+0x38],rdx
  7b9d6e:	48 8b 50 44          	mov    rdx,QWORD PTR [rax+0x44]
  7b9d72:	48 89 53 40          	mov    QWORD PTR [rbx+0x40],rdx
  7b9d76:	48 8b 50 4c          	mov    rdx,QWORD PTR [rax+0x4c]
  7b9d7a:	48 89 53 48          	mov    QWORD PTR [rbx+0x48],rdx
  7b9d7e:	48 8b 50 54          	mov    rdx,QWORD PTR [rax+0x54]
  7b9d82:	48 89 53 50          	mov    QWORD PTR [rbx+0x50],rdx
  7b9d86:	48 8b 50 5c          	mov    rdx,QWORD PTR [rax+0x5c]
  7b9d8a:	48 89 53 58          	mov    QWORD PTR [rbx+0x58],rdx
  7b9d8e:	48 8b 50 64          	mov    rdx,QWORD PTR [rax+0x64]
  7b9d92:	48 89 53 60          	mov    QWORD PTR [rbx+0x60],rdx
  7b9d96:	48 8b 50 6c          	mov    rdx,QWORD PTR [rax+0x6c]
  7b9d9a:	48 89 53 68          	mov    QWORD PTR [rbx+0x68],rdx
  7b9d9e:	48 8b 40 74          	mov    rax,QWORD PTR [rax+0x74]
  7b9da2:	48 89 43 70          	mov    QWORD PTR [rbx+0x70],rax
  7b9da6:	e9 a2 00 00 00       	jmp    7b9e4d
  7b9dab:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  7b9db2:	ba 78 00 00 00       	mov    edx,0x78
  7b9db7:	be 00 00 00 00       	mov    esi,0x0
  7b9dbc:	48 89 c7             	mov    rdi,rax
  7b9dbf:	e8 a4 14 c9 ff       	call   44b268
  7b9dc4:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  7b9dcb:	48 89 03             	mov    QWORD PTR [rbx],rax
  7b9dce:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  7b9dd5:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  7b9dd9:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  7b9de0:	48 89 43 10          	mov    QWORD PTR [rbx+0x10],rax
  7b9de4:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  7b9deb:	48 89 43 18          	mov    QWORD PTR [rbx+0x18],rax
  7b9def:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  7b9df6:	48 89 43 20          	mov    QWORD PTR [rbx+0x20],rax
  7b9dfa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  7b9e01:	48 89 43 28          	mov    QWORD PTR [rbx+0x28],rax
  7b9e05:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  7b9e09:	48 89 43 30          	mov    QWORD PTR [rbx+0x30],rax
  7b9e0d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  7b9e11:	48 89 43 38          	mov    QWORD PTR [rbx+0x38],rax
  7b9e15:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  7b9e19:	48 89 43 40          	mov    QWORD PTR [rbx+0x40],rax
  7b9e1d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  7b9e21:	48 89 43 48          	mov    QWORD PTR [rbx+0x48],rax
  7b9e25:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  7b9e29:	48 89 43 50          	mov    QWORD PTR [rbx+0x50],rax
  7b9e2d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  7b9e31:	48 89 43 58          	mov    QWORD PTR [rbx+0x58],rax
  7b9e35:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  7b9e39:	48 89 43 60          	mov    QWORD PTR [rbx+0x60],rax
  7b9e3d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  7b9e41:	48 89 43 68          	mov    QWORD PTR [rbx+0x68],rax
  7b9e45:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  7b9e49:	48 89 43 70          	mov    QWORD PTR [rbx+0x70],rax
  7b9e4d:	48 89 d8             	mov    rax,rbx
  7b9e50:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  7b9e57:	5b                   	pop    rbx
  7b9e58:	c9                   	leave
  7b9e59:	c3                   	ret
