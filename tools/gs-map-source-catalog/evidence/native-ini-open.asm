
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>:
  f56b28:	55                   	push   rbp
  f56b29:	48 89 e5             	mov    rbp,rsp
  f56b2c:	48 83 ec 20          	sub    rsp,0x20
  f56b30:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f56b34:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f56b37:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  f56b3a:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f56b41:	00 
  f56b42:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  f56b45:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f56b48:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56b4c:	89 ce                	mov    esi,ecx
  f56b4e:	48 89 c7             	mov    rdi,rax
  f56b51:	e8 31 ef ff ff       	call   f55a87 <_ZN17KStateChessConfigD1Ev@@Base+0x1bc1>
  f56b56:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f56b5a:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f56b5f:	74 6a                	je     f56bcb <_ZN17KStateChessConfigD1Ev@@Base+0x2d05>
  f56b61:	e8 3c 02 00 00       	call   f56da2 <_ZN17KStateChessConfigD1Ev@@Base+0x2edc>
  f56b66:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f56b6a:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f56b6f:	74 3b                	je     f56bac <_ZN17KStateChessConfigD1Ev@@Base+0x2ce6>
  f56b71:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f56b75:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56b79:	48 89 d6             	mov    rsi,rdx
  f56b7c:	48 89 c7             	mov    rdi,rax
  f56b7f:	e8 34 02 00 00       	call   f56db8 <_ZN17KStateChessConfigD1Ev@@Base+0x2ef2>
  f56b84:	85 c0                	test   eax,eax
  f56b86:	0f 94 c0             	sete   al
  f56b89:	84 c0                	test   al,al
  f56b8b:	74 1f                	je     f56bac <_ZN17KStateChessConfigD1Ev@@Base+0x2ce6>
  f56b8d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56b91:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56b94:	48 83 c0 10          	add    rax,0x10
  f56b98:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56b9b:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f56b9f:	48 89 d7             	mov    rdi,rdx
  f56ba2:	ff d0                	call   rax
  f56ba4:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f56bab:	00 
  f56bac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56bb0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56bb3:	48 83 c0 60          	add    rax,0x60
  f56bb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56bba:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f56bbe:	48 89 d7             	mov    rdi,rdx
  f56bc1:	ff d0                	call   rax
  f56bc3:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f56bca:	00 
  f56bcb:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f56bd0:	75 0f                	jne    f56be1 <_ZN17KStateChessConfigD1Ev@@Base+0x2d1b>
  f56bd2:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  f56bd6:	74 09                	je     f56be1 <_ZN17KStateChessConfigD1Ev@@Base+0x2d1b>
  f56bd8:	e8 c5 01 00 00       	call   f56da2 <_ZN17KStateChessConfigD1Ev@@Base+0x2edc>
  f56bdd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f56be1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56be5:	c9                   	leave
  f56be6:	c3                   	ret
  f56be7:	55                   	push   rbp
  f56be8:	48 89 e5             	mov    rbp,rsp
  f56beb:	48 83 ec 20          	sub    rsp,0x20
  f56bef:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f56bf3:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f56bf7:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  f56bfa:	89 4d e8             	mov    DWORD PTR [rbp-0x18],ecx
  f56bfd:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  f56c00:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  f56c03:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56c07:	89 ce                	mov    esi,ecx
  f56c09:	48 89 c7             	mov    rdi,rax
  f56c0c:	e8 17 ff ff ff       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  f56c11:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f56c15:	48 89 02             	mov    QWORD PTR [rdx],rax
  f56c18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56c1c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56c1f:	48 85 c0             	test   rax,rax
  f56c22:	0f 95 c0             	setne  al
  f56c25:	c9                   	leave
  f56c26:	c3                   	ret
  f56c27:	55                   	push   rbp
  f56c28:	48 89 e5             	mov    rbp,rsp
  f56c2b:	e8 72 01 00 00       	call   f56da2 <_ZN17KStateChessConfigD1Ev@@Base+0x2edc>
  f56c30:	c9                   	leave
  f56c31:	c3                   	ret
  f56c32:	55                   	push   rbp
  f56c33:	48 89 e5             	mov    rbp,rsp
  f56c36:	41 54                	push   r12
  f56c38:	53                   	push   rbx
  f56c39:	48 83 ec 10          	sub    rsp,0x10
  f56c3d:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f56c41:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56c45:	48 89 c7             	mov    rdi,rax
  f56c48:	e8 cf 26 00 00       	call   f5931c <_ZN17KStateChessConfigD1Ev@@Base+0x5456>
  f56c4d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56c51:	48 8b 15 e0 2a f3 00 	mov    rdx,QWORD PTR [rip+0xf32ae0]        # 1e89738 <_ZTV8KIniFile@@Base+0x263178>
  f56c58:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f56c5c:	48 89 10             	mov    QWORD PTR [rax],rdx
  f56c5f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56c63:	48 83 c0 48          	add    rax,0x48
  f56c67:	48 89 c7             	mov    rdi,rax
  f56c6a:	e8 7d a0 00 00       	call   f60cec <_ZN8KMemListD1Ev@@Base+0xaa>
  f56c6f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56c73:	48 83 c0 08          	add    rax,0x8
  f56c77:	be 38 00 00 00       	mov    esi,0x38
  f56c7c:	48 89 c7             	mov    rdi,rax
  f56c7f:	e8 db 9e 00 00       	call   f60b5f <_ZN8KLogFileD1Ev@@Base+0x19bf>
  f56c84:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56c88:	c7 40 40 00 00 00 00 	mov    DWORD PTR [rax+0x40],0x0
  f56c8f:	48 83 c4 10          	add    rsp,0x10
  f56c93:	5b                   	pop    rbx
  f56c94:	41 5c                	pop    r12
  f56c96:	c9                   	leave
  f56c97:	c3                   	ret
  f56c98:	89 d3                	mov    ebx,edx
  f56c9a:	49 89 c4             	mov    r12,rax
  f56c9d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56ca1:	48 83 c0 48          	add    rax,0x48
  f56ca5:	48 89 c7             	mov    rdi,rax
  f56ca8:	e8 8b a0 00 00       	call   f60d38 <_ZN8KMemListD1Ev@@Base+0xf6>
  f56cad:	4c 89 e0             	mov    rax,r12
  f56cb0:	48 63 d3             	movsxd rdx,ebx
  f56cb3:	eb 00                	jmp    f56cb5 <_ZN17KStateChessConfigD1Ev@@Base+0x2def>
  f56cb5:	89 d3                	mov    ebx,edx
  f56cb7:	49 89 c4             	mov    r12,rax
  f56cba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56cbe:	48 89 c7             	mov    rdi,rax
  f56cc1:	e8 fa 25 00 00       	call   f592c0 <_ZN17KStateChessConfigD1Ev@@Base+0x53fa>
  f56cc6:	4c 89 e0             	mov    rax,r12
  f56cc9:	48 63 d3             	movsxd rdx,ebx
  f56ccc:	48 89 c7             	mov    rdi,rax
  f56ccf:	e8 54 4b 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f56cd4:	55                   	push   rbp
  f56cd5:	48 89 e5             	mov    rbp,rsp
  f56cd8:	41 54                	push   r12
  f56cda:	53                   	push   rbx
  f56cdb:	48 83 ec 10          	sub    rsp,0x10
  f56cdf:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f56ce3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56ce7:	48 8b 15 4a 2a f3 00 	mov    rdx,QWORD PTR [rip+0xf32a4a]        # 1e89738 <_ZTV8KIniFile@@Base+0x263178>
  f56cee:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f56cf2:	48 89 10             	mov    QWORD PTR [rax],rdx
  f56cf5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56cf9:	48 89 c7             	mov    rdi,rax
  f56cfc:	e8 3b 03 00 00       	call   f5703c <_ZN17KStateChessConfigD1Ev@@Base+0x3176>
  f56d01:	eb 1d                	jmp    f56d20 <_ZN17KStateChessConfigD1Ev@@Base+0x2e5a>
  f56d03:	89 d3                	mov    ebx,edx
  f56d05:	49 89 c4             	mov    r12,rax
  f56d08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56d0c:	48 83 c0 48          	add    rax,0x48
  f56d10:	48 89 c7             	mov    rdi,rax
  f56d13:	e8 20 a0 00 00       	call   f60d38 <_ZN8KMemListD1Ev@@Base+0xf6>
  f56d18:	4c 89 e0             	mov    rax,r12
  f56d1b:	48 63 d3             	movsxd rdx,ebx
  f56d1e:	eb 12                	jmp    f56d32 <_ZN17KStateChessConfigD1Ev@@Base+0x2e6c>
  f56d20:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56d24:	48 83 c0 48          	add    rax,0x48
  f56d28:	48 89 c7             	mov    rdi,rax
  f56d2b:	e8 08 a0 00 00       	call   f60d38 <_ZN8KMemListD1Ev@@Base+0xf6>
  f56d30:	eb 1f                	jmp    f56d51 <_ZN17KStateChessConfigD1Ev@@Base+0x2e8b>
  f56d32:	89 d3                	mov    ebx,edx
  f56d34:	49 89 c4             	mov    r12,rax
  f56d37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56d3b:	48 89 c7             	mov    rdi,rax
  f56d3e:	e8 7d 25 00 00       	call   f592c0 <_ZN17KStateChessConfigD1Ev@@Base+0x53fa>
  f56d43:	4c 89 e0             	mov    rax,r12
  f56d46:	48 63 d3             	movsxd rdx,ebx
  f56d49:	48 89 c7             	mov    rdi,rax
  f56d4c:	e8 d7 4a 4f ff       	call   44b828 <_Unwind_Resume@plt>
  f56d51:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56d55:	48 89 c7             	mov    rdi,rax
  f56d58:	e8 63 25 00 00       	call   f592c0 <_ZN17KStateChessConfigD1Ev@@Base+0x53fa>
  f56d5d:	b8 00 00 00 00       	mov    eax,0x0
  f56d62:	84 c0                	test   al,al
  f56d64:	74 0c                	je     f56d72 <_ZN17KStateChessConfigD1Ev@@Base+0x2eac>
  f56d66:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56d6a:	48 89 c7             	mov    rdi,rax
  f56d6d:	e8 4e d6 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f56d72:	48 83 c4 10          	add    rsp,0x10
  f56d76:	5b                   	pop    rbx
  f56d77:	41 5c                	pop    r12
  f56d79:	c9                   	leave
  f56d7a:	c3                   	ret
  f56d7b:	90                   	nop
  f56d7c:	55                   	push   rbp
  f56d7d:	48 89 e5             	mov    rbp,rsp
  f56d80:	48 83 ec 10          	sub    rsp,0x10
  f56d84:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f56d88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56d8c:	48 89 c7             	mov    rdi,rax
  f56d8f:	e8 40 ff ff ff       	call   f56cd4 <_ZN17KStateChessConfigD1Ev@@Base+0x2e0e>
  f56d94:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56d98:	48 89 c7             	mov    rdi,rax
  f56d9b:	e8 20 d6 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f56da0:	c9                   	leave
  f56da1:	c3                   	ret
  f56da2:	55                   	push   rbp
  f56da3:	48 89 e5             	mov    rbp,rsp
  f56da6:	48 8b 05 4b 77 f3 00 	mov    rax,QWORD PTR [rip+0xf3774b]        # 1e8e4f8 <_ZN8KIniFile10ms_RecycleE@@Base-0x2a6fc68>
  f56dad:	48 89 c7             	mov    rdi,rax
  f56db0:	e8 c3 25 00 00       	call   f59378 <_ZN17KStateChessConfigD1Ev@@Base+0x54b2>
  f56db5:	c9                   	leave
  f56db6:	c3                   	ret
  f56db7:	90                   	nop
  f56db8:	55                   	push   rbp
  f56db9:	48 89 e5             	mov    rbp,rsp
  f56dbc:	53                   	push   rbx
  f56dbd:	48 83 ec 28          	sub    rsp,0x28
  f56dc1:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f56dc5:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f56dc9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f56dcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dd0:	48 83 c0 08          	add    rax,0x8
  f56dd4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dd7:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f56ddb:	48 89 d7             	mov    rdi,rdx
  f56dde:	ff d0                	call   rax
  f56de0:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f56de7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56deb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56dee:	48 83 c0 28          	add    rax,0x28
  f56df2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56df5:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f56df9:	48 89 d7             	mov    rdi,rdx
  f56dfc:	ff d0                	call   rax
  f56dfe:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f56e01:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f56e04:	83 c0 04             	add    eax,0x4
  f56e07:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f56e0b:	48 83 c2 48          	add    rdx,0x48
  f56e0f:	89 c6                	mov    esi,eax
  f56e11:	48 89 d7             	mov    rdi,rdx
  f56e14:	e8 61 9f 00 00       	call   f60d7a <_ZN8KMemListD1Ev@@Base+0x138>
  f56e19:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f56e1d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f56e22:	74 44                	je     f56e68 <_ZN17KStateChessConfigD1Ev@@Base+0x2fa2>
  f56e24:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56e28:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56e2b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56e2e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f56e31:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  f56e35:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f56e39:	48 89 de             	mov    rsi,rbx
  f56e3c:	48 89 cf             	mov    rdi,rcx
  f56e3f:	ff d0                	call   rax
  f56e41:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f56e44:	0f 94 c0             	sete   al
  f56e47:	84 c0                	test   al,al
  f56e49:	74 1d                	je     f56e68 <_ZN17KStateChessConfigD1Ev@@Base+0x2fa2>
  f56e4b:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f56e4e:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f56e52:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f56e56:	48 89 ce             	mov    rsi,rcx
  f56e59:	48 89 c7             	mov    rdi,rax
  f56e5c:	e8 31 03 00 00       	call   f57192 <_ZN17KStateChessConfigD1Ev@@Base+0x32cc>
  f56e61:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  f56e68:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f56e6b:	48 83 c4 28          	add    rsp,0x28
  f56e6f:	5b                   	pop    rbx
  f56e70:	c9                   	leave
  f56e71:	c3                   	ret
  f56e72:	55                   	push   rbp
  f56e73:	48 89 e5             	mov    rbp,rsp
  f56e76:	53                   	push   rbx
  f56e77:	48 83 ec 48          	sub    rsp,0x48
  f56e7b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f56e7f:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f56e83:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f56e87:	48 89 c7             	mov    rdi,rax
  f56e8a:	e8 ba ed ff ff       	call   f55c49 <_ZN17KStateChessConfigD1Ev@@Base+0x1d83>
  f56e8f:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  f56e93:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  f56e98:	75 0a                	jne    f56ea4 <_ZN17KStateChessConfigD1Ev@@Base+0x2fde>
  f56e9a:	b8 00 00 00 00       	mov    eax,0x0
  f56e9f:	e9 90 01 00 00       	jmp    f57034 <_ZN17KStateChessConfigD1Ev@@Base+0x316e>
  f56ea4:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f56eab:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f56eaf:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f56eb3:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f56eb7:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  f56ebe:	00 
  f56ebf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f56ec3:	48 83 c0 48          	add    rax,0x48
  f56ec7:	48 89 c7             	mov    rdi,rax
  f56eca:	e8 81 a0 00 00       	call   f60f50 <_ZN8KMemListD1Ev@@Base+0x30e>
  f56ecf:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f56ed2:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f56ed5:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f56ed9:	48 83 c2 48          	add    rdx,0x48
  f56edd:	89 c6                	mov    esi,eax
  f56edf:	48 89 d7             	mov    rdi,rdx
  f56ee2:	e8 93 9e 00 00       	call   f60d7a <_ZN8KMemListD1Ev@@Base+0x138>
  f56ee7:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  f56eeb:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  f56ef0:	0f 84 1b 01 00 00    	je     f57011 <_ZN17KStateChessConfigD1Ev@@Base+0x314b>
  f56ef6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f56efa:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f56efe:	e9 bc 00 00 00       	jmp    f56fbf <_ZN17KStateChessConfigD1Ev@@Base+0x30f9>
  f56f03:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f56f07:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f56f0b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56f0f:	48 8d 35 b7 4f 62 00 	lea    rsi,[rip+0x624fb7]        # 157becd <__lzo_copyright@@Base+0x5138a>
  f56f16:	48 89 c7             	mov    rdi,rax
  f56f19:	b8 00 00 00 00       	mov    eax,0x0
  f56f1e:	e8 95 50 4f ff       	call   44bfb8 <sprintf@plt>
  f56f23:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f56f26:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f56f29:	48 01 45 d0          	add    QWORD PTR [rbp-0x30],rax
  f56f2d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f56f31:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f56f35:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f56f39:	eb 46                	jmp    f56f81 <_ZN17KStateChessConfigD1Ev@@Base+0x30bb>
  f56f3b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56f3f:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
  f56f43:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56f47:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f56f4b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56f4f:	49 89 c8             	mov    r8,rcx
  f56f52:	b9 3d 00 00 00       	mov    ecx,0x3d
  f56f57:	48 8d 35 74 4f 62 00 	lea    rsi,[rip+0x624f74]        # 157bed2 <__lzo_copyright@@Base+0x5138f>
  f56f5e:	48 89 c7             	mov    rdi,rax
  f56f61:	b8 00 00 00 00       	mov    eax,0x0
  f56f66:	e8 4d 50 4f ff       	call   44bfb8 <sprintf@plt>
  f56f6b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f56f6e:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f56f71:	48 01 45 d0          	add    QWORD PTR [rbp-0x30],rax
  f56f75:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56f79:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f56f7d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f56f81:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f56f86:	0f 95 c0             	setne  al
  f56f89:	84 c0                	test   al,al
  f56f8b:	75 ae                	jne    f56f3b <_ZN17KStateChessConfigD1Ev@@Base+0x3075>
  f56f8d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f56f91:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f56f95:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f56f99:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56f9d:	ba 03 00 00 00       	mov    edx,0x3
  f56fa2:	48 8d 35 32 4f 62 00 	lea    rsi,[rip+0x624f32]        # 157bedb <__lzo_copyright@@Base+0x51398>
  f56fa9:	48 89 c7             	mov    rdi,rax
  f56fac:	e8 17 50 4f ff       	call   44bfc8 <memcpy@plt>
  f56fb1:	c7 45 d8 02 00 00 00 	mov    DWORD PTR [rbp-0x28],0x2
  f56fb8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f56fbb:	48 01 45 d0          	add    QWORD PTR [rbp-0x30],rax
  f56fbf:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f56fc4:	0f 95 c0             	setne  al
  f56fc7:	84 c0                	test   al,al
  f56fc9:	0f 85 34 ff ff ff    	jne    f56f03 <_ZN17KStateChessConfigD1Ev@@Base+0x303d>
  f56fcf:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f56fd3:	89 c2                	mov    edx,eax
  f56fd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f56fd9:	89 d1                	mov    ecx,edx
  f56fdb:	29 c1                	sub    ecx,eax
  f56fdd:	89 c8                	mov    eax,ecx
  f56fdf:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f56fe2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f56fe6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56fe9:	48 83 c0 08          	add    rax,0x8
  f56fed:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f56ff0:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  f56ff3:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  f56ff7:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  f56ffb:	48 89 de             	mov    rsi,rbx
  f56ffe:	48 89 cf             	mov    rdi,rcx
  f57001:	ff d0                	call   rax
  f57003:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  f57006:	0f 94 c0             	sete   al
  f57009:	0f b6 c0             	movzx  eax,al
  f5700c:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f5700f:	eb 01                	jmp    f57012 <_ZN17KStateChessConfigD1Ev@@Base+0x314c>
  f57011:	90                   	nop
  f57012:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f57016:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f57019:	48 83 c0 60          	add    rax,0x60
  f5701d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f57020:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f57024:	48 89 d7             	mov    rdi,rdx
  f57027:	ff d0                	call   rax
  f57029:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  f57030:	00 
  f57031:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f57034:	48 83 c4 48          	add    rsp,0x48
  f57038:	5b                   	pop    rbx
  f57039:	c9                   	leave
  f5703a:	c3                   	ret
  f5703b:	90                   	nop
  f5703c:	55                   	push   rbp
  f5703d:	48 89 e5             	mov    rbp,rsp
  f57040:	48 83 ec 10          	sub    rsp,0x10
  f57044:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f57048:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5704c:	48 89 c7             	mov    rdi,rax
  f5704f:	e8 7c 02 00 00       	call   f572d0 <_ZN17KStateChessConfigD1Ev@@Base+0x340a>
  f57054:	c9                   	leave
  f57055:	c3                   	ret
  f57056:	55                   	push   rbp
  f57057:	48 89 e5             	mov    rbp,rsp
  f5705a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5705e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f57062:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  f57065:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57069:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f5706c:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f5706f:	7c 27                	jl     f57098 <_ZN17KStateChessConfigD1Ev@@Base+0x31d2>
  f57071:	b8 00 00 00 00       	mov    eax,0x0
  f57076:	e9 bd 00 00 00       	jmp    f57138 <_ZN17KStateChessConfigD1Ev@@Base+0x3272>
  f5707b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5707f:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f57082:	8d 50 01             	lea    edx,[rax+0x1]
  f57085:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57089:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  f5708c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57090:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f57093:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f57096:	7d 3a                	jge    f570d2 <_ZN17KStateChessConfigD1Ev@@Base+0x320c>
  f57098:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5709c:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f5709f:	48 98                	cdqe
  f570a1:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  f570a5:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f570a8:	3c 0d                	cmp    al,0xd
  f570aa:	74 1b                	je     f570c7 <_ZN17KStateChessConfigD1Ev@@Base+0x3201>
  f570ac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f570b0:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f570b3:	48 98                	cdqe
  f570b5:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  f570b9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f570bc:	3c 0a                	cmp    al,0xa
  f570be:	74 07                	je     f570c7 <_ZN17KStateChessConfigD1Ev@@Base+0x3201>
  f570c0:	b8 01 00 00 00       	mov    eax,0x1
  f570c5:	eb 05                	jmp    f570cc <_ZN17KStateChessConfigD1Ev@@Base+0x3206>
  f570c7:	b8 00 00 00 00       	mov    eax,0x0
  f570cc:	84 c0                	test   al,al
  f570ce:	75 ab                	jne    f5707b <_ZN17KStateChessConfigD1Ev@@Base+0x31b5>
  f570d0:	eb 01                	jmp    f570d3 <_ZN17KStateChessConfigD1Ev@@Base+0x320d>
  f570d2:	90                   	nop
  f570d3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f570d7:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f570da:	48 98                	cdqe
  f570dc:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  f570e0:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f570e3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f570e7:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f570ea:	48 98                	cdqe
  f570ec:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  f570f0:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f570f3:	3c 0d                	cmp    al,0xd
  f570f5:	75 2b                	jne    f57122 <_ZN17KStateChessConfigD1Ev@@Base+0x325c>
  f570f7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f570fb:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f570fe:	48 98                	cdqe
  f57100:	48 83 c0 01          	add    rax,0x1
  f57104:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  f57108:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5710b:	3c 0a                	cmp    al,0xa
  f5710d:	75 13                	jne    f57122 <_ZN17KStateChessConfigD1Ev@@Base+0x325c>
  f5710f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57113:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f57116:	8d 50 02             	lea    edx,[rax+0x2]
  f57119:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5711d:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  f57120:	eb 11                	jmp    f57133 <_ZN17KStateChessConfigD1Ev@@Base+0x326d>
  f57122:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57126:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f57129:	8d 50 01             	lea    edx,[rax+0x1]
  f5712c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57130:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  f57133:	b8 01 00 00 00       	mov    eax,0x1
  f57138:	c9                   	leave
  f57139:	c3                   	ret
  f5713a:	55                   	push   rbp
  f5713b:	48 89 e5             	mov    rbp,rsp
  f5713e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f57142:	89 f0                	mov    eax,esi
  f57144:	88 45 f4             	mov    BYTE PTR [rbp-0xc],al
  f57147:	80 7d f4 40          	cmp    BYTE PTR [rbp-0xc],0x40
  f5714b:	7e 06                	jle    f57153 <_ZN17KStateChessConfigD1Ev@@Base+0x328d>
  f5714d:	80 7d f4 5a          	cmp    BYTE PTR [rbp-0xc],0x5a
  f57151:	7e 30                	jle    f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f57153:	80 7d f4 60          	cmp    BYTE PTR [rbp-0xc],0x60
  f57157:	7e 06                	jle    f5715f <_ZN17KStateChessConfigD1Ev@@Base+0x3299>
  f57159:	80 7d f4 7a          	cmp    BYTE PTR [rbp-0xc],0x7a
  f5715d:	7e 24                	jle    f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f5715f:	80 7d f4 2f          	cmp    BYTE PTR [rbp-0xc],0x2f
  f57163:	7e 06                	jle    f5716b <_ZN17KStateChessConfigD1Ev@@Base+0x32a5>
  f57165:	80 7d f4 39          	cmp    BYTE PTR [rbp-0xc],0x39
  f57169:	7e 18                	jle    f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f5716b:	80 7d f4 24          	cmp    BYTE PTR [rbp-0xc],0x24
  f5716f:	74 12                	je     f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f57171:	80 7d f4 2e          	cmp    BYTE PTR [rbp-0xc],0x2e
  f57175:	74 0c                	je     f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f57177:	80 7d f4 5f          	cmp    BYTE PTR [rbp-0xc],0x5f
  f5717b:	74 06                	je     f57183 <_ZN17KStateChessConfigD1Ev@@Base+0x32bd>
  f5717d:	80 7d f4 2d          	cmp    BYTE PTR [rbp-0xc],0x2d
  f57181:	75 07                	jne    f5718a <_ZN17KStateChessConfigD1Ev@@Base+0x32c4>
  f57183:	b8 01 00 00 00       	mov    eax,0x1
  f57188:	eb 05                	jmp    f5718f <_ZN17KStateChessConfigD1Ev@@Base+0x32c9>
  f5718a:	b8 00 00 00 00       	mov    eax,0x0
  f5718f:	c9                   	leave
  f57190:	c3                   	ret
  f57191:	90                   	nop
  f57192:	55                   	push   rbp
  f57193:	48 89 e5             	mov    rbp,rsp
  f57196:	53                   	push   rbx
  f57197:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  f5719e:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  f571a2:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  f571a6:	89 95 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],edx
  f571ac:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  f571b0:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f571b4:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  f571bb:	00 
  f571bc:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  f571c3:	00 
  f571c4:	c7 45 90 5b 4d 41 49 	mov    DWORD PTR [rbp-0x70],0x49414d5b
  f571cb:	c7 45 94 4e 5d 00 00 	mov    DWORD PTR [rbp-0x6c],0x5d4e
  f571d2:	48 8d 5d 98          	lea    rbx,[rbp-0x68]
  f571d6:	b8 00 00 00 00       	mov    eax,0x0
  f571db:	ba 07 00 00 00       	mov    edx,0x7
  f571e0:	48 89 df             	mov    rdi,rbx
  f571e3:	48 89 d1             	mov    rcx,rdx
  f571e6:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  f571e9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f571ed:	c7 40 40 00 00 00 00 	mov    DWORD PTR [rax+0x40],0x0
  f571f4:	e9 b1 00 00 00       	jmp    f572aa <_ZN17KStateChessConfigD1Ev@@Base+0x33e4>
  f571f9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f571fd:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f57200:	48 98                	cdqe
  f57202:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  f57206:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f5720a:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  f57210:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  f57214:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57218:	48 89 ce             	mov    rsi,rcx
  f5721b:	48 89 c7             	mov    rdi,rax
  f5721e:	e8 33 fe ff ff       	call   f57056 <_ZN17KStateChessConfigD1Ev@@Base+0x3190>
  f57223:	85 c0                	test   eax,eax
  f57225:	0f 94 c0             	sete   al
  f57228:	84 c0                	test   al,al
  f5722a:	0f 85 94 00 00 00    	jne    f572c4 <_ZN17KStateChessConfigD1Ev@@Base+0x33fe>
  f57230:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57234:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57237:	0f be d0             	movsx  edx,al
  f5723a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f5723e:	89 d6                	mov    esi,edx
  f57240:	48 89 c7             	mov    rdi,rax
  f57243:	e8 f2 fe ff ff       	call   f5713a <_ZN17KStateChessConfigD1Ev@@Base+0x3274>
  f57248:	85 c0                	test   eax,eax
  f5724a:	0f 95 c0             	setne  al
  f5724d:	84 c0                	test   al,al
  f5724f:	74 32                	je     f57283 <_ZN17KStateChessConfigD1Ev@@Base+0x33bd>
  f57251:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f57255:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57259:	48 89 d6             	mov    rsi,rdx
  f5725c:	48 89 c7             	mov    rdi,rax
  f5725f:	e8 a0 01 00 00       	call   f57404 <_ZN17KStateChessConfigD1Ev@@Base+0x353e>
  f57264:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f57268:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f5726c:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f57270:	48 8d 5d 90          	lea    rbx,[rbp-0x70]
  f57274:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f57278:	48 89 de             	mov    rsi,rbx
  f5727b:	48 89 c7             	mov    rdi,rax
  f5727e:	e8 53 06 00 00       	call   f578d6 <_ZN17KStateChessConfigD1Ev@@Base+0x3a10>
  f57283:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57287:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5728a:	3c 5b                	cmp    al,0x5b
  f5728c:	75 1c                	jne    f572aa <_ZN17KStateChessConfigD1Ev@@Base+0x33e4>
  f5728e:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f57292:	48 8d 45 90          	lea    rax,[rbp-0x70]
  f57296:	ba 40 00 00 00       	mov    edx,0x40
  f5729b:	48 89 ce             	mov    rsi,rcx
  f5729e:	48 89 c7             	mov    rdi,rax
  f572a1:	e8 62 3d 4f ff       	call   44b008 <strncpy@plt>
  f572a6:	c6 45 cf 00          	mov    BYTE PTR [rbp-0x31],0x0
  f572aa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  f572ae:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  f572b1:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  f572b7:	0f 9c c0             	setl   al
  f572ba:	84 c0                	test   al,al
  f572bc:	0f 85 37 ff ff ff    	jne    f571f9 <_ZN17KStateChessConfigD1Ev@@Base+0x3333>
  f572c2:	eb 01                	jmp    f572c5 <_ZN17KStateChessConfigD1Ev@@Base+0x33ff>
  f572c4:	90                   	nop
  f572c5:	48 81 c4 88 00 00 00 	add    rsp,0x88
  f572cc:	5b                   	pop    rbx
  f572cd:	c9                   	leave
  f572ce:	c3                   	ret
  f572cf:	90                   	nop
  f572d0:	55                   	push   rbp
  f572d1:	48 89 e5             	mov    rbp,rsp
  f572d4:	48 83 ec 30          	sub    rsp,0x30
  f572d8:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f572dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f572e0:	48 83 c0 08          	add    rax,0x8
  f572e4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f572e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f572ec:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f572f0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f572f4:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f572fb:	00 
  f572fc:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f57303:	00 
  f57304:	e9 cd 00 00 00       	jmp    f573d6 <_ZN17KStateChessConfigD1Ev@@Base+0x3510>
  f57309:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5730d:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f57311:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f57315:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f57319:	48 83 c0 10          	add    rax,0x10
  f5731d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f57321:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57325:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f57329:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5732d:	eb 61                	jmp    f57390 <_ZN17KStateChessConfigD1Ev@@Base+0x34ca>
  f5732f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57333:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f57337:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f5733b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5733f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f57343:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f57347:	48 83 c2 48          	add    rdx,0x48
  f5734b:	48 89 c6             	mov    rsi,rax
  f5734e:	48 89 d7             	mov    rdi,rdx
  f57351:	e8 bc 9a 00 00       	call   f60e12 <_ZN8KMemListD1Ev@@Base+0x1d0>
  f57356:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5735a:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5735e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f57362:	48 83 c2 48          	add    rdx,0x48
  f57366:	48 89 c6             	mov    rsi,rax
  f57369:	48 89 d7             	mov    rdi,rdx
  f5736c:	e8 a1 9a 00 00       	call   f60e12 <_ZN8KMemListD1Ev@@Base+0x1d0>
  f57371:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f57375:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f57379:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5737d:	48 89 c6             	mov    rsi,rax
  f57380:	48 89 d7             	mov    rdi,rdx
  f57383:	e8 8a 9a 00 00       	call   f60e12 <_ZN8KMemListD1Ev@@Base+0x1d0>
  f57388:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f5738c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57390:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f57395:	0f 95 c0             	setne  al
  f57398:	84 c0                	test   al,al
  f5739a:	75 93                	jne    f5732f <_ZN17KStateChessConfigD1Ev@@Base+0x3469>
  f5739c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f573a0:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f573a4:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f573a8:	48 83 c2 48          	add    rdx,0x48
  f573ac:	48 89 c6             	mov    rsi,rax
  f573af:	48 89 d7             	mov    rdi,rdx
  f573b2:	e8 5b 9a 00 00       	call   f60e12 <_ZN8KMemListD1Ev@@Base+0x1d0>
  f573b7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f573bb:	48 8d 50 48          	lea    rdx,[rax+0x48]
  f573bf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f573c3:	48 89 c6             	mov    rsi,rax
  f573c6:	48 89 d7             	mov    rdi,rdx
  f573c9:	e8 44 9a 00 00       	call   f60e12 <_ZN8KMemListD1Ev@@Base+0x1d0>
  f573ce:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f573d2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f573d6:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f573db:	0f 95 c0             	setne  al
  f573de:	84 c0                	test   al,al
  f573e0:	0f 85 23 ff ff ff    	jne    f57309 <_ZN17KStateChessConfigD1Ev@@Base+0x3443>
  f573e6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f573ea:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  f573f1:	00 
  f573f2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f573f6:	48 83 c0 48          	add    rax,0x48
  f573fa:	48 89 c7             	mov    rdi,rax
  f573fd:	e8 c6 9a 00 00       	call   f60ec8 <_ZN8KMemListD1Ev@@Base+0x286>
  f57402:	c9                   	leave
  f57403:	c3                   	ret
  f57404:	55                   	push   rbp
  f57405:	48 89 e5             	mov    rbp,rsp
  f57408:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5740c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f57410:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57414:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57418:	eb 10                	jmp    f5742a <_ZN17KStateChessConfigD1Ev@@Base+0x3564>
  f5741a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5741e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57421:	3c 3d                	cmp    al,0x3d
  f57423:	74 17                	je     f5743c <_ZN17KStateChessConfigD1Ev@@Base+0x3576>
  f57425:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f5742a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5742e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57431:	84 c0                	test   al,al
  f57433:	0f 95 c0             	setne  al
  f57436:	84 c0                	test   al,al
  f57438:	75 e0                	jne    f5741a <_ZN17KStateChessConfigD1Ev@@Base+0x3554>
  f5743a:	eb 01                	jmp    f5743d <_ZN17KStateChessConfigD1Ev@@Base+0x3577>
  f5743c:	90                   	nop
  f5743d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57441:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f57444:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57448:	48 83 c0 01          	add    rax,0x1
  f5744c:	c9                   	leave
  f5744d:	c3                   	ret
