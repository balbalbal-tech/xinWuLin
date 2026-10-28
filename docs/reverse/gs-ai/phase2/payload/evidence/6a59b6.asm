
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a59b6:
  6a59b6:	55                   	push   rbp
  6a59b7:	48 89 e5             	mov    rbp,rsp
  6a59ba:	53                   	push   rbx
  6a59bb:	48 83 ec 28          	sub    rsp,0x28
  6a59bf:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6a59c3:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6a59c7:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  6a59ca:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  6a59cd:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6a59d2:	74 06                	je     6a59da
  6a59d4:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6a59d8:	79 0a                	jns    6a59e4
  6a59da:	b8 00 00 00 00       	mov    eax,0x0
  6a59df:	e9 15 08 00 00       	jmp    6a61f9
  6a59e4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a59e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a59eb:	48 83 c0 48          	add    rax,0x48
  6a59ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a59f2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a59f6:	48 83 c2 08          	add    rdx,0x8
  6a59fa:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a59fd:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a01:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5a07:	49 89 d0             	mov    r8,rdx
  6a5a0a:	b9 00 00 00 00       	mov    ecx,0x0
  6a5a0f:	48 8d 15 42 e7 d0 00 	lea    rdx,[rip+0xd0e742]        # 13b4158
  6a5a16:	48 89 df             	mov    rdi,rbx
  6a5a19:	ff d0                	call   rax
  6a5a1b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5a1f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a22:	48 83 c0 48          	add    rax,0x48
  6a5a26:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a29:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a2d:	48 83 c2 0c          	add    rdx,0xc
  6a5a31:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5a34:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a38:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5a3e:	49 89 d0             	mov    r8,rdx
  6a5a41:	b9 00 00 00 00       	mov    ecx,0x0
  6a5a46:	48 8d 15 0e e7 d0 00 	lea    rdx,[rip+0xd0e70e]        # 13b415b
  6a5a4d:	48 89 df             	mov    rdi,rbx
  6a5a50:	ff d0                	call   rax
  6a5a52:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5a56:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a59:	48 83 c0 48          	add    rax,0x48
  6a5a5d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a60:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a64:	48 83 c2 10          	add    rdx,0x10
  6a5a68:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5a6b:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5a6f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5a75:	49 89 d0             	mov    r8,rdx
  6a5a78:	b9 00 00 00 00       	mov    ecx,0x0
  6a5a7d:	48 8d 15 df e6 d0 00 	lea    rdx,[rip+0xd0e6df]        # 13b4163
  6a5a84:	48 89 df             	mov    rdi,rbx
  6a5a87:	ff d0                	call   rax
  6a5a89:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5a8d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a90:	48 83 c0 48          	add    rax,0x48
  6a5a94:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5a97:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5a9b:	48 83 c2 14          	add    rdx,0x14
  6a5a9f:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5aa2:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5aa6:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5aac:	49 89 d0             	mov    r8,rdx
  6a5aaf:	b9 00 00 00 00       	mov    ecx,0x0
  6a5ab4:	48 8d 15 ae e6 d0 00 	lea    rdx,[rip+0xd0e6ae]        # 13b4169
  6a5abb:	48 89 df             	mov    rdi,rbx
  6a5abe:	ff d0                	call   rax
  6a5ac0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5ac4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ac7:	48 83 c0 48          	add    rax,0x48
  6a5acb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ace:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ad2:	48 83 c2 18          	add    rdx,0x18
  6a5ad6:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5ad9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5add:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5ae3:	49 89 d0             	mov    r8,rdx
  6a5ae6:	b9 00 00 00 00       	mov    ecx,0x0
  6a5aeb:	48 8d 15 7e e6 d0 00 	lea    rdx,[rip+0xd0e67e]        # 13b4170
  6a5af2:	48 89 df             	mov    rdi,rbx
  6a5af5:	ff d0                	call   rax
  6a5af7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5afb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a5afe:	83 f8 ff             	cmp    eax,0xffffffff
  6a5b01:	75 0b                	jne    6a5b0e
  6a5b03:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b07:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  6a5b0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b12:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  6a5b15:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a5b1a:	89 c8                	mov    eax,ecx
  6a5b1c:	f7 ea                	imul   edx
  6a5b1e:	c1 fa 05             	sar    edx,0x5
  6a5b21:	89 c8                	mov    eax,ecx
  6a5b23:	c1 f8 1f             	sar    eax,0x1f
  6a5b26:	29 c2                	sub    edx,eax
  6a5b28:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b2c:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6a5b2f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b33:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  6a5b36:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a5b3b:	89 c8                	mov    eax,ecx
  6a5b3d:	f7 ea                	imul   edx
  6a5b3f:	c1 fa 05             	sar    edx,0x5
  6a5b42:	89 c8                	mov    eax,ecx
  6a5b44:	c1 f8 1f             	sar    eax,0x1f
  6a5b47:	89 d3                	mov    ebx,edx
  6a5b49:	29 c3                	sub    ebx,eax
  6a5b4b:	89 d8                	mov    eax,ebx
  6a5b4d:	6b c0 64             	imul   eax,eax,0x64
  6a5b50:	89 ca                	mov    edx,ecx
  6a5b52:	29 c2                	sub    edx,eax
  6a5b54:	89 d0                	mov    eax,edx
  6a5b56:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5b5a:	89 42 18             	mov    DWORD PTR [rdx+0x18],eax
  6a5b5d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5b61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5b64:	48 83 c0 48          	add    rax,0x48
  6a5b68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5b6b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5b6f:	48 83 c2 20          	add    rdx,0x20
  6a5b73:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5b76:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5b7a:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5b80:	49 89 d0             	mov    r8,rdx
  6a5b83:	b9 00 00 00 00       	mov    ecx,0x0
  6a5b88:	48 8d 15 e6 e5 d0 00 	lea    rdx,[rip+0xd0e5e6]        # 13b4175
  6a5b8f:	48 89 df             	mov    rdi,rbx
  6a5b92:	ff d0                	call   rax
  6a5b94:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5b98:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5b9b:	48 83 c0 48          	add    rax,0x48
  6a5b9f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ba2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ba6:	48 83 c2 24          	add    rdx,0x24
  6a5baa:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5bad:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5bb1:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5bb7:	49 89 d0             	mov    r8,rdx
  6a5bba:	b9 00 00 00 00       	mov    ecx,0x0
  6a5bbf:	48 8d 15 b6 e5 d0 00 	lea    rdx,[rip+0xd0e5b6]        # 13b417c
  6a5bc6:	48 89 df             	mov    rdi,rbx
  6a5bc9:	ff d0                	call   rax
  6a5bcb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5bcf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5bd2:	48 83 c0 48          	add    rax,0x48
  6a5bd6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5bd9:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5bdd:	48 83 c2 28          	add    rdx,0x28
  6a5be1:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5be4:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5be8:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5bee:	49 89 d0             	mov    r8,rdx
  6a5bf1:	b9 00 00 00 00       	mov    ecx,0x0
  6a5bf6:	48 8d 15 86 e5 d0 00 	lea    rdx,[rip+0xd0e586]        # 13b4183
  6a5bfd:	48 89 df             	mov    rdi,rbx
  6a5c00:	ff d0                	call   rax
  6a5c02:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5c06:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c09:	48 83 c0 48          	add    rax,0x48
  6a5c0d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c10:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c14:	48 83 c2 2c          	add    rdx,0x2c
  6a5c18:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5c1b:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c1f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5c25:	49 89 d0             	mov    r8,rdx
  6a5c28:	b9 00 00 00 00       	mov    ecx,0x0
  6a5c2d:	48 8d 15 5a e5 d0 00 	lea    rdx,[rip+0xd0e55a]        # 13b418e
  6a5c34:	48 89 df             	mov    rdi,rbx
  6a5c37:	ff d0                	call   rax
  6a5c39:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5c3d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c40:	48 83 c0 48          	add    rax,0x48
  6a5c44:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c47:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c4b:	48 83 c2 30          	add    rdx,0x30
  6a5c4f:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5c52:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c56:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5c5c:	49 89 d0             	mov    r8,rdx
  6a5c5f:	b9 00 00 00 00       	mov    ecx,0x0
  6a5c64:	48 8d 15 2c e5 d0 00 	lea    rdx,[rip+0xd0e52c]        # 13b4197
  6a5c6b:	48 89 df             	mov    rdi,rbx
  6a5c6e:	ff d0                	call   rax
  6a5c70:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5c74:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c77:	48 83 c0 48          	add    rax,0x48
  6a5c7b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5c7e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5c82:	48 83 c2 34          	add    rdx,0x34
  6a5c86:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5c89:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5c8d:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5c93:	49 89 d0             	mov    r8,rdx
  6a5c96:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6a5c9b:	48 8d 15 00 e5 d0 00 	lea    rdx,[rip+0xd0e500]        # 13b41a2
  6a5ca2:	48 89 df             	mov    rdi,rbx
  6a5ca5:	ff d0                	call   rax
  6a5ca7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5cab:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5cae:	48 83 c0 48          	add    rax,0x48
  6a5cb2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5cb5:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5cb9:	48 83 c2 38          	add    rdx,0x38
  6a5cbd:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5cc0:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5cc4:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5cca:	49 89 d0             	mov    r8,rdx
  6a5ccd:	b9 00 00 00 00       	mov    ecx,0x0
  6a5cd2:	48 8d 15 d5 e4 d0 00 	lea    rdx,[rip+0xd0e4d5]        # 13b41ae
  6a5cd9:	48 89 df             	mov    rdi,rbx
  6a5cdc:	ff d0                	call   rax
  6a5cde:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5ce2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ce5:	48 83 c0 48          	add    rax,0x48
  6a5ce9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5cec:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5cf0:	48 83 c2 40          	add    rdx,0x40
  6a5cf4:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5cf7:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5cfb:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5d01:	49 89 d0             	mov    r8,rdx
  6a5d04:	b9 01 00 00 00       	mov    ecx,0x1
  6a5d09:	48 8d 15 a9 e4 d0 00 	lea    rdx,[rip+0xd0e4a9]        # 13b41b9
  6a5d10:	48 89 df             	mov    rdi,rbx
  6a5d13:	ff d0                	call   rax
  6a5d15:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5d19:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d1c:	48 83 c0 48          	add    rax,0x48
  6a5d20:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d23:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d27:	48 83 c2 44          	add    rdx,0x44
  6a5d2b:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5d2e:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5d32:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5d38:	49 89 d0             	mov    r8,rdx
  6a5d3b:	b9 00 00 00 00       	mov    ecx,0x0
  6a5d40:	48 8d 15 78 e4 d0 00 	lea    rdx,[rip+0xd0e478]        # 13b41bf
  6a5d47:	48 89 df             	mov    rdi,rbx
  6a5d4a:	ff d0                	call   rax
  6a5d4c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5d50:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d53:	48 83 c0 48          	add    rax,0x48
  6a5d57:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d5a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d5e:	48 83 c2 4c          	add    rdx,0x4c
  6a5d62:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5d65:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5d69:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5d6f:	49 89 d0             	mov    r8,rdx
  6a5d72:	b9 00 00 00 00       	mov    ecx,0x0
  6a5d77:	48 8d 15 4b e4 d0 00 	lea    rdx,[rip+0xd0e44b]        # 13b41c9
  6a5d7e:	48 89 df             	mov    rdi,rbx
  6a5d81:	ff d0                	call   rax
  6a5d83:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5d87:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d8a:	48 83 c0 48          	add    rax,0x48
  6a5d8e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5d91:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5d95:	48 83 c2 50          	add    rdx,0x50
  6a5d99:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5d9c:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5da0:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5da6:	49 89 d0             	mov    r8,rdx
  6a5da9:	b9 00 00 00 00       	mov    ecx,0x0
  6a5dae:	48 8d 15 22 e4 d0 00 	lea    rdx,[rip+0xd0e422]        # 13b41d7
  6a5db5:	48 89 df             	mov    rdi,rbx
  6a5db8:	ff d0                	call   rax
  6a5dba:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5dbe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5dc1:	48 83 c0 48          	add    rax,0x48
  6a5dc5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5dc8:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5dcc:	48 83 c2 54          	add    rdx,0x54
  6a5dd0:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5dd3:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5dd7:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5ddd:	49 89 d0             	mov    r8,rdx
  6a5de0:	b9 00 00 00 00       	mov    ecx,0x0
  6a5de5:	48 8d 15 f7 e3 d0 00 	lea    rdx,[rip+0xd0e3f7]        # 13b41e3
  6a5dec:	48 89 df             	mov    rdi,rbx
  6a5def:	ff d0                	call   rax
  6a5df1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5df5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5df8:	48 83 c0 48          	add    rax,0x48
  6a5dfc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5dff:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e03:	48 83 c2 58          	add    rdx,0x58
  6a5e07:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5e0a:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e0e:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5e14:	49 89 d0             	mov    r8,rdx
  6a5e17:	b9 00 00 00 00       	mov    ecx,0x0
  6a5e1c:	48 8d 15 d1 e3 d0 00 	lea    rdx,[rip+0xd0e3d1]        # 13b41f4
  6a5e23:	48 89 df             	mov    rdi,rbx
  6a5e26:	ff d0                	call   rax
  6a5e28:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5e2c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5e2f:	48 83 c0 48          	add    rax,0x48
  6a5e33:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5e36:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e3a:	48 83 c2 5c          	add    rdx,0x5c
  6a5e3e:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5e41:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e45:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5e4b:	49 89 d0             	mov    r8,rdx
  6a5e4e:	b9 00 00 00 00       	mov    ecx,0x0
  6a5e53:	48 8d 15 b2 e3 d0 00 	lea    rdx,[rip+0xd0e3b2]        # 13b420c
  6a5e5a:	48 89 df             	mov    rdi,rbx
  6a5e5d:	ff d0                	call   rax
  6a5e5f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5e63:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5e66:	48 83 c0 48          	add    rax,0x48
  6a5e6a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5e6d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5e71:	48 83 c2 60          	add    rdx,0x60
  6a5e75:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5e78:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5e7c:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5e82:	49 89 d0             	mov    r8,rdx
  6a5e85:	b9 00 00 00 00       	mov    ecx,0x0
  6a5e8a:	48 8d 15 94 e3 d0 00 	lea    rdx,[rip+0xd0e394]        # 13b4225
  6a5e91:	48 89 df             	mov    rdi,rbx
  6a5e94:	ff d0                	call   rax
  6a5e96:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5e9a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5e9d:	48 83 c0 48          	add    rax,0x48
  6a5ea1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ea4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ea8:	48 83 c2 64          	add    rdx,0x64
  6a5eac:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5eaf:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5eb3:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5eb9:	49 89 d0             	mov    r8,rdx
  6a5ebc:	b9 00 00 00 00       	mov    ecx,0x0
  6a5ec1:	48 8d 15 69 e3 d0 00 	lea    rdx,[rip+0xd0e369]        # 13b4231
  6a5ec8:	48 89 df             	mov    rdi,rbx
  6a5ecb:	ff d0                	call   rax
  6a5ecd:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5ed1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ed4:	48 83 c0 48          	add    rax,0x48
  6a5ed8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5edb:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5edf:	48 83 c2 68          	add    rdx,0x68
  6a5ee3:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5ee6:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5eea:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5ef0:	49 89 d0             	mov    r8,rdx
  6a5ef3:	b9 00 00 00 00       	mov    ecx,0x0
  6a5ef8:	48 8d 15 3e e3 d0 00 	lea    rdx,[rip+0xd0e33e]        # 13b423d
  6a5eff:	48 89 df             	mov    rdi,rbx
  6a5f02:	ff d0                	call   rax
  6a5f04:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5f08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f0b:	48 83 c0 48          	add    rax,0x48
  6a5f0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f12:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f16:	48 83 c2 6c          	add    rdx,0x6c
  6a5f1a:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5f1d:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f21:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5f27:	49 89 d0             	mov    r8,rdx
  6a5f2a:	b9 00 00 00 00       	mov    ecx,0x0
  6a5f2f:	48 8d 15 12 e3 d0 00 	lea    rdx,[rip+0xd0e312]        # 13b4248
  6a5f36:	48 89 df             	mov    rdi,rbx
  6a5f39:	ff d0                	call   rax
  6a5f3b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5f3f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f42:	48 83 c0 48          	add    rax,0x48
  6a5f46:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f49:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f4d:	48 83 c2 70          	add    rdx,0x70
  6a5f51:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5f54:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f58:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5f5e:	49 89 d0             	mov    r8,rdx
  6a5f61:	b9 00 00 00 00       	mov    ecx,0x0
  6a5f66:	48 8d 15 e8 e2 d0 00 	lea    rdx,[rip+0xd0e2e8]        # 13b4255
  6a5f6d:	48 89 df             	mov    rdi,rbx
  6a5f70:	ff d0                	call   rax
  6a5f72:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5f76:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f79:	48 83 c0 48          	add    rax,0x48
  6a5f7d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5f80:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5f84:	48 83 c2 74          	add    rdx,0x74
  6a5f88:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5f8b:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5f8f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5f95:	49 89 d0             	mov    r8,rdx
  6a5f98:	b9 00 00 00 00       	mov    ecx,0x0
  6a5f9d:	48 8d 15 bd e2 d0 00 	lea    rdx,[rip+0xd0e2bd]        # 13b4261
  6a5fa4:	48 89 df             	mov    rdi,rbx
  6a5fa7:	ff d0                	call   rax
  6a5fa9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5fad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5fb0:	48 83 c0 48          	add    rax,0x48
  6a5fb4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5fb7:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5fbb:	48 83 c2 78          	add    rdx,0x78
  6a5fbf:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5fc2:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5fc6:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5fcc:	49 89 d0             	mov    r8,rdx
  6a5fcf:	b9 00 00 00 00       	mov    ecx,0x0
  6a5fd4:	48 8d 15 8f e2 d0 00 	lea    rdx,[rip+0xd0e28f]        # 13b426a
  6a5fdb:	48 89 df             	mov    rdi,rbx
  6a5fde:	ff d0                	call   rax
  6a5fe0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5fe4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5fe7:	48 83 c0 48          	add    rax,0x48
  6a5feb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5fee:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ff2:	48 83 c2 7c          	add    rdx,0x7c
  6a5ff6:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5ff9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5ffd:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6003:	49 89 d0             	mov    r8,rdx
  6a6006:	b9 00 00 00 00       	mov    ecx,0x0
  6a600b:	48 8d 15 64 e2 d0 00 	lea    rdx,[rip+0xd0e264]        # 13b4276
  6a6012:	48 89 df             	mov    rdi,rbx
  6a6015:	ff d0                	call   rax
  6a6017:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a601b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a601e:	48 83 c0 48          	add    rax,0x48
  6a6022:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6025:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a6029:	48 83 ea 80          	sub    rdx,0xffffffffffffff80
  6a602d:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a6030:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a6034:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a603a:	49 89 d0             	mov    r8,rdx
  6a603d:	b9 00 00 00 00       	mov    ecx,0x0
  6a6042:	48 8d 15 42 e2 d0 00 	lea    rdx,[rip+0xd0e242]        # 13b428b
  6a6049:	48 89 df             	mov    rdi,rbx
  6a604c:	ff d0                	call   rax
  6a604e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a6052:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6055:	48 83 c0 48          	add    rax,0x48
  6a6059:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a605c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a6060:	48 81 c2 84 00 00 00 	add    rdx,0x84
  6a6067:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a606a:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a606e:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6074:	49 89 d0             	mov    r8,rdx
  6a6077:	b9 00 00 00 00       	mov    ecx,0x0
  6a607c:	48 8d 15 1c e2 d0 00 	lea    rdx,[rip+0xd0e21c]        # 13b429f
  6a6083:	48 89 df             	mov    rdi,rbx
  6a6086:	ff d0                	call   rax
  6a6088:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a608c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a608f:	48 83 c0 48          	add    rax,0x48
  6a6093:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6096:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a609a:	48 81 c2 88 00 00 00 	add    rdx,0x88
  6a60a1:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a60a4:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a60a8:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a60ae:	49 89 d0             	mov    r8,rdx
  6a60b1:	b9 00 00 00 00       	mov    ecx,0x0
  6a60b6:	48 8d 15 f3 e1 d0 00 	lea    rdx,[rip+0xd0e1f3]        # 13b42b0
  6a60bd:	48 89 df             	mov    rdi,rbx
  6a60c0:	ff d0                	call   rax
  6a60c2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a60c6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a60c9:	48 83 c0 48          	add    rax,0x48
  6a60cd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a60d0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a60d4:	48 81 c2 8c 00 00 00 	add    rdx,0x8c
  6a60db:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a60de:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a60e2:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a60e8:	49 89 d0             	mov    r8,rdx
  6a60eb:	b9 00 00 00 00       	mov    ecx,0x0
  6a60f0:	48 8d 15 cc e1 d0 00 	lea    rdx,[rip+0xd0e1cc]        # 13b42c3
  6a60f7:	48 89 df             	mov    rdi,rbx
  6a60fa:	ff d0                	call   rax
  6a60fc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a6100:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6103:	48 83 c0 48          	add    rax,0x48
  6a6107:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a610a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a610e:	48 83 c2 48          	add    rdx,0x48
  6a6112:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a6115:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a6119:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a611f:	49 89 d0             	mov    r8,rdx
  6a6122:	b9 00 00 00 00       	mov    ecx,0x0
  6a6127:	48 8d 15 ab e1 d0 00 	lea    rdx,[rip+0xd0e1ab]        # 13b42d9
  6a612e:	48 89 df             	mov    rdi,rbx
  6a6131:	ff d0                	call   rax
  6a6133:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a6137:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a613a:	48 83 c0 48          	add    rax,0x48
  6a613e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6141:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a6145:	48 81 c2 90 00 00 00 	add    rdx,0x90
  6a614c:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a614f:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a6153:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6159:	49 89 d0             	mov    r8,rdx
  6a615c:	b9 e8 03 00 00       	mov    ecx,0x3e8
  6a6161:	48 8d 15 7f e1 d0 00 	lea    rdx,[rip+0xd0e17f]        # 13b42e7
  6a6168:	48 89 df             	mov    rdi,rbx
  6a616b:	ff d0                	call   rax
  6a616d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a6171:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a6174:	48 83 c0 48          	add    rax,0x48
  6a6178:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a617b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a617f:	48 81 c2 94 00 00 00 	add    rdx,0x94
  6a6186:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a6189:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a618d:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6193:	49 89 d0             	mov    r8,rdx
  6a6196:	b9 00 00 00 00       	mov    ecx,0x0
  6a619b:	48 8d 15 63 e1 d0 00 	lea    rdx,[rip+0xd0e163]        # 13b4305
  6a61a2:	48 89 df             	mov    rdi,rbx
  6a61a5:	ff d0                	call   rax
  6a61a7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a61ab:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a61ae:	48 83 c0 48          	add    rax,0x48
  6a61b2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a61b5:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a61b9:	48 83 c2 3c          	add    rdx,0x3c
  6a61bd:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a61c0:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a61c4:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a61ca:	49 89 d0             	mov    r8,rdx
  6a61cd:	b9 00 00 00 00       	mov    ecx,0x0
  6a61d2:	48 8d 15 45 e1 d0 00 	lea    rdx,[rip+0xd0e145]        # 13b431e
  6a61d9:	48 89 df             	mov    rdi,rbx
  6a61dc:	ff d0                	call   rax
  6a61de:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a61e2:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a61e5:	89 c2                	mov    edx,eax
  6a61e7:	81 e2 70 38 00 00    	and    edx,0x3870
  6a61ed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a61f1:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a61f4:	b8 01 00 00 00       	mov    eax,0x1
  6a61f9:	48 83 c4 28          	add    rsp,0x28
  6a61fd:	5b                   	pop    rbx
  6a61fe:	c9                   	leave
  6a61ff:	c3                   	ret
