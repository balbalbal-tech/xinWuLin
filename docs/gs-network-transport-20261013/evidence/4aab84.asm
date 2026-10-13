Disassembly of section .text:

00000000004aab84:
  4aab84:	55                   	push   rbp
  4aab85:	48 89 e5             	mov    rbp,rsp
  4aab88:	41 55                	push   r13
  4aab8a:	41 54                	push   r12
  4aab8c:	53                   	push   rbx
  4aab8d:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  4aab94:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  4aab9b:	48 89 b5 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rsi
  4aaba2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaba9:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aabb0:	48 83 f8 04          	cmp    rax,0x4
  4aabb4:	0f 94 c0             	sete   al
  4aabb7:	0f b6 c0             	movzx  eax,al
  4aabba:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  4aabbd:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aabc4:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aabcb:	48 83 f8 02          	cmp    rax,0x2
  4aabcf:	0f 94 c0             	sete   al
  4aabd2:	0f b6 c0             	movzx  eax,al
  4aabd5:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  4aabd8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aabdf:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4aabe3:	48 85 c0             	test   rax,rax
  4aabe6:	74 14                	je     4aabfc
  4aabe8:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  4aabec:	74 07                	je     4aabf5
  4aabee:	b8 05 00 00 00       	mov    eax,0x5
  4aabf3:	eb 05                	jmp    4aabfa
  4aabf5:	b8 03 00 00 00       	mov    eax,0x3
  4aabfa:	eb 0e                	jmp    4aac0a
  4aabfc:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac03:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aac0a:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  4aac0d:	c7 45 b8 ff ff ff ff 	mov    DWORD PTR [rbp-0x48],0xffffffff
  4aac14:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  4aac1b:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4aac22:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4aac29:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac30:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  4aac33:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  4aac36:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac3d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  4aac40:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  4aac43:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4aac4a:	00 
  4aac4b:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4aac52:	00 
  4aac53:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac5a:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aac5d:	83 f8 ff             	cmp    eax,0xffffffff
  4aac60:	0f 84 4e 05 00 00    	je     4ab1b4
  4aac66:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac6d:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aac71:	48 85 c0             	test   rax,rax
  4aac74:	0f 84 3a 05 00 00    	je     4ab1b4
  4aac7a:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  4aac81:	00 
  4aac82:	0f 84 2c 05 00 00    	je     4ab1b4
  4aac88:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4aac8f:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4aac96:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aac9d:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  4aaca0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaca7:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aacaa:	89 d1                	mov    ecx,edx
  4aacac:	29 c1                	sub    ecx,eax
  4aacae:	89 c8                	mov    eax,ecx
  4aacb0:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4aacb3:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4aacb6:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  4aacb9:	0f 87 2f 01 00 00    	ja     4aadee
  4aacbf:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  4aacc3:	74 2d                	je     4aacf2
  4aacc5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaccc:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aacd0:	48 89 c2             	mov    rdx,rax
  4aacd3:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aacda:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aacdd:	89 c0                	mov    eax,eax
  4aacdf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4aace3:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4aace7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4aaceb:	8b 00                	mov    eax,DWORD PTR [rax]
  4aaced:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  4aacf0:	eb 6d                	jmp    4aad5f
  4aacf2:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  4aacf6:	74 31                	je     4aad29
  4aacf8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aacff:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aad03:	48 89 c2             	mov    rdx,rax
  4aad06:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aad0d:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aad10:	89 c0                	mov    eax,eax
  4aad12:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4aad16:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4aad1a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aad1e:	0f b7 00             	movzx  eax,WORD PTR [rax]
  4aad21:	0f b7 c0             	movzx  eax,ax
  4aad24:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  4aad27:	eb 36                	jmp    4aad5f
  4aad29:	4c 8d 0d a4 27 eb 00 	lea    r9,[rip+0xeb27a4]        # 135d4d4
  4aad30:	41 b8 cf 09 00 00    	mov    r8d,0x9cf
  4aad36:	48 8d 0d a3 22 eb 00 	lea    rcx,[rip+0xeb22a3]        # 135cfe0
  4aad3d:	48 8d 15 b6 26 eb 00 	lea    rdx,[rip+0xeb26b6]        # 135d3fa
  4aad44:	48 8d 35 e5 22 eb 00 	lea    rsi,[rip+0xeb22e5]        # 135d030
  4aad4b:	bf 07 00 00 00       	mov    edi,0x7
  4aad50:	b8 00 00 00 00       	mov    eax,0x0
  4aad55:	e8 42 55 ab 00       	call   f6029c
  4aad5a:	e9 55 04 00 00       	jmp    4ab1b4
  4aad5f:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4aad62:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aad65:	72 36                	jb     4aad9d
  4aad67:	4c 8d 0d 66 27 eb 00 	lea    r9,[rip+0xeb2766]        # 135d4d4
  4aad6e:	41 b8 d2 09 00 00    	mov    r8d,0x9d2
  4aad74:	48 8d 0d 65 22 eb 00 	lea    rcx,[rip+0xeb2265]        # 135cfe0
  4aad7b:	48 8d 15 7e 26 eb 00 	lea    rdx,[rip+0xeb267e]        # 135d400
  4aad82:	48 8d 35 a7 22 eb 00 	lea    rsi,[rip+0xeb22a7]        # 135d030
  4aad89:	bf 07 00 00 00       	mov    edi,0x7
  4aad8e:	b8 00 00 00 00       	mov    eax,0x0
  4aad93:	e8 04 55 ab 00       	call   f6029c
  4aad98:	e9 17 04 00 00       	jmp    4ab1b4
  4aad9d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aada4:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  4aada7:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aadaa:	73 36                	jae    4aade2
  4aadac:	4c 8d 0d 21 27 eb 00 	lea    r9,[rip+0xeb2721]        # 135d4d4
  4aadb3:	41 b8 d5 09 00 00    	mov    r8d,0x9d5
  4aadb9:	48 8d 0d 20 22 eb 00 	lea    rcx,[rip+0xeb2220]        # 135cfe0
  4aadc0:	48 8d 15 69 26 eb 00 	lea    rdx,[rip+0xeb2669]        # 135d430
  4aadc7:	48 8d 35 62 22 eb 00 	lea    rsi,[rip+0xeb2262]        # 135d030
  4aadce:	bf 07 00 00 00       	mov    edi,0x7
  4aadd3:	b8 00 00 00 00       	mov    eax,0x0
  4aadd8:	e8 bf 54 ab 00       	call   f6029c
  4aaddd:	e9 d2 03 00 00       	jmp    4ab1b4
  4aade2:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4aade5:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  4aade8:	0f 86 43 01 00 00    	jbe    4aaf31
  4aadee:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aadf5:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  4aadf8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aadff:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  4aae02:	39 c2                	cmp    edx,eax
  4aae04:	75 7a                	jne    4aae80
  4aae06:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae0d:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  4aae10:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae17:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aae1a:	89 d1                	mov    ecx,edx
  4aae1c:	29 c1                	sub    ecx,eax
  4aae1e:	89 c8                	mov    eax,ecx
  4aae20:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4aae23:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4aae26:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae2d:	48 8b 48 68          	mov    rcx,QWORD PTR [rax+0x68]
  4aae31:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae38:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aae3b:	89 c0                	mov    eax,eax
  4aae3d:	48 01 c1             	add    rcx,rax
  4aae40:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae47:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aae4b:	48 89 ce             	mov    rsi,rcx
  4aae4e:	48 89 c7             	mov    rdi,rax
  4aae51:	e8 d2 01 fa ff       	call   44b028
  4aae56:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae5d:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  4aae64:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae6b:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aae6e:	89 c2                	mov    edx,eax
  4aae70:	03 55 c0             	add    edx,DWORD PTR [rbp-0x40]
  4aae73:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae7a:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  4aae7d:	eb 01                	jmp    4aae80
  4aae7f:	90                   	nop
  4aae80:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae87:	8b 50 60             	mov    edx,DWORD PTR [rax+0x60]
  4aae8a:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aae91:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4aae94:	89 d1                	mov    ecx,edx
  4aae96:	29 c1                	sub    ecx,eax
  4aae98:	89 c8                	mov    eax,ecx
  4aae9a:	89 c2                	mov    edx,eax
  4aae9c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaea3:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aaea7:	48 89 c1             	mov    rcx,rax
  4aaeaa:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaeb1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4aaeb4:	89 c0                	mov    eax,eax
  4aaeb6:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  4aaeba:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaec1:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aaec4:	b9 00 00 00 00       	mov    ecx,0x0
  4aaec9:	48 89 de             	mov    rsi,rbx
  4aaecc:	89 c7                	mov    edi,eax
  4aaece:	e8 65 0f fa ff       	call   44be38
  4aaed3:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4aaed6:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4aaeda:	0f 84 cd 02 00 00    	je     4ab1ad
  4aaee0:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4aaee4:	79 2c                	jns    4aaf12
  4aaee6:	e8 58 c1 ff ff       	call   4a7043
  4aaeeb:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4aaeee:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4aaef2:	75 8b                	jne    4aae7f
  4aaef4:	e8 60 c1 ff ff       	call   4a7059
  4aaef9:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4aaefc:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4aaf00:	0f 84 aa 02 00 00    	je     4ab1b0
  4aaf06:	c7 45 b8 fe ff ff ff 	mov    DWORD PTR [rbp-0x48],0xfffffffe
  4aaf0d:	e9 a2 02 00 00       	jmp    4ab1b4
  4aaf12:	90                   	nop
  4aaf13:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf1a:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  4aaf1d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4aaf20:	01 c2                	add    edx,eax
  4aaf22:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf29:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  4aaf2c:	e9 65 fd ff ff       	jmp    4aac96
  4aaf31:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  4aaf35:	74 24                	je     4aaf5b
  4aaf37:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf3e:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aaf42:	48 89 c2             	mov    rdx,rax
  4aaf45:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf4c:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aaf4f:	89 c0                	mov    eax,eax
  4aaf51:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4aaf55:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4aaf59:	eb 2c                	jmp    4aaf87
  4aaf5b:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  4aaf5f:	0f 84 4e 02 00 00    	je     4ab1b3
  4aaf65:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf6c:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  4aaf70:	48 89 c2             	mov    rdx,rax
  4aaf73:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf7a:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aaf7d:	89 c0                	mov    eax,eax
  4aaf7f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4aaf83:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4aaf87:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4aaf8a:	29 45 c4             	sub    DWORD PTR [rbp-0x3c],eax
  4aaf8d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aaf94:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  4aaf97:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4aaf9a:	01 c2                	add    edx,eax
  4aaf9c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aafa3:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  4aafa6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4aafa9:	89 c7                	mov    edi,eax
  4aafab:	e8 98 7e ff ff       	call   4a2e48
  4aafb0:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  4aafb7:	48 89 02             	mov    QWORD PTR [rdx],rax
  4aafba:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4aafc1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aafc4:	48 85 c0             	test   rax,rax
  4aafc7:	0f 84 e7 01 00 00    	je     4ab1b4
  4aafcd:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  4aafd0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aafd7:	48 8b 50 68          	mov    rdx,QWORD PTR [rax+0x68]
  4aafdb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4aafe2:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4aafe5:	89 c0                	mov    eax,eax
  4aafe7:	4c 8d 24 02          	lea    r12,[rdx+rax*1]
  4aafeb:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4aaff2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aaff5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aaff8:	48 83 c0 18          	add    rax,0x18
  4aaffc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aafff:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  4ab006:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4ab009:	48 89 d7             	mov    rdi,rdx
  4ab00c:	ff d0                	call   rax
  4ab00e:	48 89 da             	mov    rdx,rbx
  4ab011:	4c 89 e6             	mov    rsi,r12
  4ab014:	48 89 c7             	mov    rdi,rax
  4ab017:	e8 ac 0f fa ff       	call   44bfc8
  4ab01c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab023:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  4ab026:	89 c2                	mov    edx,eax
  4ab028:	03 55 c4             	add    edx,DWORD PTR [rbp-0x3c]
  4ab02b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab032:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  4ab035:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab03c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4ab040:	48 85 c0             	test   rax,rax
  4ab043:	0f 84 9b 00 00 00    	je     4ab0e4
  4ab049:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab050:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  4ab054:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab05b:	48 8d 48 1c          	lea    rcx,[rax+0x1c]
  4ab05f:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  4ab063:	74 0a                	je     4ab06f
  4ab065:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ab069:	48 83 c0 04          	add    rax,0x4
  4ab06d:	eb 08                	jmp    4ab077
  4ab06f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab073:	48 83 c0 02          	add    rax,0x2
  4ab077:	48 89 ce             	mov    rsi,rcx
  4ab07a:	48 89 c7             	mov    rdi,rax
  4ab07d:	ff d2                	call   rdx
  4ab07f:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4ab082:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4ab086:	74 5c                	je     4ab0e4
  4ab088:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab08f:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  4ab092:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  4ab096:	74 0d                	je     4ab0a5
  4ab098:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ab09c:	0f b6 40 04          	movzx  eax,BYTE PTR [rax+0x4]
  4ab0a0:	0f b6 c0             	movzx  eax,al
  4ab0a3:	eb 0b                	jmp    4ab0b0
  4ab0a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab0a9:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  4ab0ad:	0f b6 c0             	movzx  eax,al
  4ab0b0:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  4ab0b7:	41 89 c8             	mov    r8d,ecx
  4ab0ba:	89 c1                	mov    ecx,eax
  4ab0bc:	48 8d 35 8d 23 eb 00 	lea    rsi,[rip+0xeb238d]        # 135d450
  4ab0c3:	bf 03 00 00 00       	mov    edi,0x3
  4ab0c8:	b8 00 00 00 00       	mov    eax,0x0
  4ab0cd:	e8 ca 51 ab 00       	call   f6029c
  4ab0d2:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4ab0d6:	74 0c                	je     4ab0e4
  4ab0d8:	c7 45 b8 fd ff ff ff 	mov    DWORD PTR [rbp-0x48],0xfffffffd
  4ab0df:	e9 d0 00 00 00       	jmp    4ab1b4
  4ab0e4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab0eb:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  4ab0f2:	48 85 c0             	test   rax,rax
  4ab0f5:	0f 84 a9 00 00 00    	je     4ab1a4
  4ab0fb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab102:	be 00 00 00 00       	mov    esi,0x0
  4ab107:	48 89 c7             	mov    rdi,rax
  4ab10a:	e8 a3 0b 00 00       	call   4abcb2
  4ab10f:	85 c0                	test   eax,eax
  4ab111:	75 0c                	jne    4ab11f
  4ab113:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab11a:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  4ab11d:	eb 03                	jmp    4ab122
  4ab11f:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4ab122:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  4ab129:	89 42 7c             	mov    DWORD PTR [rdx+0x7c],eax
  4ab12c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab133:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  4ab13a:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab141:	4c 8d 68 7c          	lea    r13,[rax+0x7c]
  4ab145:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4ab14c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab14f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab152:	48 83 c0 18          	add    rax,0x18
  4ab156:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab159:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  4ab160:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4ab163:	48 89 d7             	mov    rdi,rdx
  4ab166:	ff d0                	call   rax
  4ab168:	49 89 c4             	mov    r12,rax
  4ab16b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4ab172:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab175:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab178:	48 83 c0 20          	add    rax,0x20
  4ab17c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab17f:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  4ab186:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4ab189:	48 89 d7             	mov    rdi,rdx
  4ab18c:	ff d0                	call   rax
  4ab18e:	89 c0                	mov    eax,eax
  4ab190:	4c 89 ea             	mov    rdx,r13
  4ab193:	4c 89 e6             	mov    rsi,r12
  4ab196:	48 89 c7             	mov    rdi,rax
  4ab199:	ff d3                	call   rbx
  4ab19b:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4ab19e:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4ab1a2:	74 10                	je     4ab1b4
  4ab1a4:	c7 45 b8 01 00 00 00 	mov    DWORD PTR [rbp-0x48],0x1
  4ab1ab:	eb 07                	jmp    4ab1b4
  4ab1ad:	90                   	nop
  4ab1ae:	eb 04                	jmp    4ab1b4
  4ab1b0:	90                   	nop
  4ab1b1:	eb 01                	jmp    4ab1b4
  4ab1b3:	90                   	nop
  4ab1b4:	83 7d b8 01          	cmp    DWORD PTR [rbp-0x48],0x1
  4ab1b8:	74 64                	je     4ab21e
  4ab1ba:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  4ab1c1:	00 
  4ab1c2:	74 40                	je     4ab204
  4ab1c4:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4ab1cb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab1ce:	48 85 c0             	test   rax,rax
  4ab1d1:	74 31                	je     4ab204
  4ab1d3:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4ab1da:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab1dd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab1e0:	48 83 c0 10          	add    rax,0x10
  4ab1e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab1e7:	48 8b 95 50 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb0]
  4ab1ee:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4ab1f1:	48 89 d7             	mov    rdi,rdx
  4ab1f4:	ff d0                	call   rax
  4ab1f6:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  4ab1fd:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4ab204:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab20b:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  4ab20e:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  4ab211:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  4ab218:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  4ab21b:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  4ab21e:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4ab221:	48 81 c4 98 00 00 00 	add    rsp,0x98
  4ab228:	5b                   	pop    rbx
  4ab229:	41 5c                	pop    r12
  4ab22b:	41 5d                	pop    r13
  4ab22d:	c9                   	leave
  4ab22e:	c3                   	ret
