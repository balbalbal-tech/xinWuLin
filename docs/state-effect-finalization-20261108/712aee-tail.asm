
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000712aee <.data+0x312aee>:
  712aee:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  712af5:	48 05 38 28 00 00    	add    rax,0x2838
  712afb:	48 89 c7             	mov    rdi,rax
  712afe:	e8 dd 36 02 00       	call   0x7361e0
  712b03:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  712b0a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  712b11:	48 8d 90 38 28 00 00 	lea    rdx,[rax+0x2838]
  712b18:	48 8d 85 14 ff ff ff 	lea    rax,[rbp-0xec]
  712b1f:	48 89 c6             	mov    rsi,rax
  712b22:	48 89 d7             	mov    rdi,rdx
  712b25:	e8 90 36 02 00       	call   0x7361ba
  712b2a:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  712b31:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  712b38:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  712b3f:	48 89 d6             	mov    rsi,rdx
  712b42:	48 89 c7             	mov    rdi,rax
  712b45:	e8 b0 36 02 00       	call   0x7361fa
  712b4a:	84 c0                	test   al,al
  712b4c:	0f 84 74 02 00 00    	je     0x712dc6
  712b52:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  712b59:	48 8d 90 38 28 00 00 	lea    rdx,[rax+0x2838]
  712b60:	48 8d 85 14 ff ff ff 	lea    rax,[rbp-0xec]
  712b67:	48 89 c6             	mov    rsi,rax
  712b6a:	48 89 d7             	mov    rdi,rdx
  712b6d:	e8 0c 35 02 00       	call   0x73607e
  712b72:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  712b76:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  712b7d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  712b84:	48 05 c0 0a 00 00    	add    rax,0xac0
  712b8a:	48 89 c7             	mov    rdi,rax
  712b8d:	e8 58 45 f0 ff       	call   0x6170ea
  712b92:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  712b99:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  712ba0:	48 8d 90 c0 0a 00 00 	lea    rdx,[rax+0xac0]
  712ba7:	48 8d 85 14 ff ff ff 	lea    rax,[rbp-0xec]
  712bae:	48 89 c6             	mov    rsi,rax
  712bb1:	48 89 d7             	mov    rdi,rdx
  712bb4:	e8 4f 37 02 00       	call   0x736308
  712bb9:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  712bc0:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  712bc7:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  712bce:	48 89 d6             	mov    rsi,rdx
  712bd1:	48 89 c7             	mov    rdi,rax
  712bd4:	e8 2b 45 f0 ff       	call   0x617104
  712bd9:	84 c0                	test   al,al
  712bdb:	74 60                	je     0x712c3d
  712bdd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  712be4:	48 8d 90 c0 0a 00 00 	lea    rdx,[rax+0xac0]
  712beb:	48 8d 85 14 ff ff ff 	lea    rax,[rbp-0xec]
  712bf2:	48 89 c6             	mov    rsi,rax
  712bf5:	48 89 d7             	mov    rdi,rdx
  712bf8:	e8 1f 36 02 00       	call   0x73621c
  712bfd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  712c01:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  712c05:	8b 10                	mov    edx,DWORD PTR [rax]
  712c07:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c0b:	8b 00                	mov    eax,DWORD PTR [rax]
  712c0d:	39 c2                	cmp    edx,eax
  712c0f:	7c 44                	jl     0x712c55
  712c11:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  712c15:	8b 10                	mov    edx,DWORD PTR [rax]
  712c17:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c1b:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  712c1e:	39 c2                	cmp    edx,eax
  712c20:	7e 09                	jle    0x712c2b
  712c22:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c26:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  712c29:	eb 06                	jmp    0x712c31
  712c2b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  712c2f:	8b 00                	mov    eax,DWORD PTR [rax]
  712c31:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  712c34:	c7 45 c8 01 00 00 00 	mov    DWORD PTR [rbp-0x38],0x1
  712c3b:	eb 18                	jmp    0x712c55
  712c3d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c41:	8b 00                	mov    eax,DWORD PTR [rax]
  712c43:	85 c0                	test   eax,eax
  712c45:	75 0e                	jne    0x712c55
  712c47:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  712c4e:	c7 45 c8 01 00 00 00 	mov    DWORD PTR [rbp-0x38],0x1
  712c55:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  712c59:	0f 84 67 01 00 00    	je     0x712dc6
  712c5f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c63:	8b 10                	mov    edx,DWORD PTR [rax]
  712c65:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c69:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  712c6c:	39 c2                	cmp    edx,eax
  712c6e:	74 49                	je     0x712cb9
  712c70:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c74:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  712c77:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c7b:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  712c7e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c82:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  712c85:	29 c2                	sub    edx,eax
  712c87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c8b:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  712c8e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712c92:	8b 00                	mov    eax,DWORD PTR [rax]
  712c94:	29 c3                	sub    ebx,eax
  712c96:	89 d0                	mov    eax,edx
  712c98:	c1 fa 1f             	sar    edx,0x1f
  712c9b:	f7 fb                	idiv   ebx
  712c9d:	89 c2                	mov    edx,eax
  712c9f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712ca3:	8b 00                	mov    eax,DWORD PTR [rax]
  712ca5:	8b 5d cc             	mov    ebx,DWORD PTR [rbp-0x34]
  712ca8:	89 de                	mov    esi,ebx
  712caa:	29 c6                	sub    esi,eax
  712cac:	89 f0                	mov    eax,esi
  712cae:	0f af c2             	imul   eax,edx
  712cb1:	8d 04 01             	lea    eax,[rcx+rax*1]
  712cb4:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  712cb7:	eb 0a                	jmp    0x712cc3
  712cb9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712cbd:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  712cc0:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  712cc3:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  712cca:	8b 10                	mov    edx,DWORD PTR [rax]
  712ccc:	b8 64 00 00 00       	mov    eax,0x64
  712cd1:	2b 45 d8             	sub    eax,DWORD PTR [rbp-0x28]
  712cd4:	89 d1                	mov    ecx,edx
  712cd6:	0f af c8             	imul   ecx,eax
  712cd9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  712cde:	89 c8                	mov    eax,ecx
  712ce0:	f7 ea                	imul   edx
  712ce2:	c1 fa 05             	sar    edx,0x5
  712ce5:	89 c8                	mov    eax,ecx
  712ce7:	c1 f8 1f             	sar    eax,0x1f
  712cea:	29 c2                	sub    edx,eax
  712cec:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  712cf3:	89 10                	mov    DWORD PTR [rax],edx
  712cf5:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  712cf9:	0f 8e c7 00 00 00    	jle    0x712dc6
  712cff:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d03:	8b 10                	mov    edx,DWORD PTR [rax]
  712d05:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d09:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  712d0c:	39 c2                	cmp    edx,eax
  712d0e:	74 49                	je     0x712d59
  712d10:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d14:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  712d17:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d1b:	8b 50 14             	mov    edx,DWORD PTR [rax+0x14]
  712d1e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d22:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  712d25:	29 c2                	sub    edx,eax
  712d27:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d2b:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  712d2e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d32:	8b 00                	mov    eax,DWORD PTR [rax]
  712d34:	29 c3                	sub    ebx,eax
  712d36:	89 d0                	mov    eax,edx
  712d38:	c1 fa 1f             	sar    edx,0x1f
  712d3b:	f7 fb                	idiv   ebx
  712d3d:	89 c2                	mov    edx,eax
  712d3f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d43:	8b 00                	mov    eax,DWORD PTR [rax]
  712d45:	8b 5d cc             	mov    ebx,DWORD PTR [rbp-0x34]
  712d48:	89 de                	mov    esi,ebx
  712d4a:	29 c6                	sub    esi,eax
  712d4c:	89 f0                	mov    eax,esi
  712d4e:	0f af c2             	imul   eax,edx
  712d51:	8d 04 01             	lea    eax,[rcx+rax*1]
  712d54:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  712d57:	eb 0a                	jmp    0x712d63
  712d59:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712d5d:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  712d60:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  712d63:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712d6a:	8b 10                	mov    edx,DWORD PTR [rax]
  712d6c:	b8 64 00 00 00       	mov    eax,0x64
  712d71:	2b 45 dc             	sub    eax,DWORD PTR [rbp-0x24]
  712d74:	89 d1                	mov    ecx,edx
  712d76:	0f af c8             	imul   ecx,eax
  712d79:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  712d7e:	89 c8                	mov    eax,ecx
  712d80:	f7 ea                	imul   edx
  712d82:	c1 fa 05             	sar    edx,0x5
  712d85:	89 c8                	mov    eax,ecx
  712d87:	c1 f8 1f             	sar    eax,0x1f
  712d8a:	29 c2                	sub    edx,eax
  712d8c:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712d93:	89 10                	mov    DWORD PTR [rax],edx
  712d95:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712d9c:	8b 00                	mov    eax,DWORD PTR [rax]
  712d9e:	85 c0                	test   eax,eax
  712da0:	7e 24                	jle    0x712dc6
  712da2:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712da9:	8b 10                	mov    edx,DWORD PTR [rax]
  712dab:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712daf:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  712db2:	39 c2                	cmp    edx,eax
  712db4:	7d 10                	jge    0x712dc6
  712db6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  712dba:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  712dbd:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712dc4:	89 10                	mov    DWORD PTR [rax],edx
  712dc6:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  712dca:	7e 14                	jle    0x712de0
  712dcc:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712dd3:	8b 00                	mov    eax,DWORD PTR [rax]
  712dd5:	85 c0                	test   eax,eax
  712dd7:	7f 13                	jg     0x712dec
  712dd9:	b8 00 00 00 00       	mov    eax,0x0
  712dde:	eb 11                	jmp    0x712df1
  712de0:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  712de7:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  712dea:	89 10                	mov    DWORD PTR [rax],edx
  712dec:	b8 01 00 00 00       	mov    eax,0x1
  712df1:	48 81 c4 58 01 00 00 	add    rsp,0x158
  712df8:	5b                   	pop    rbx
  712df9:	41 5c                	pop    r12
  712dfb:	41 5d                	pop    r13
  712dfd:	c9                   	leave
  712dfe:	c3                   	ret
