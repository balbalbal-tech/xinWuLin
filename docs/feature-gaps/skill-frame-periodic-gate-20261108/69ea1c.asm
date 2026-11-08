  69ea1c:	55                   	push   rbp
  69ea1d:	48 89 e5             	mov    rbp,rsp
  69ea20:	53                   	push   rbx
  69ea21:	48 81 ec 38 01 00 00 	sub    rsp,0x138
  69ea28:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  69ea2f:	89 b5 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],esi
  69ea35:	89 95 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],edx
  69ea3b:	89 c8                	mov    eax,ecx
  69ea3d:	44 89 c2             	mov    edx,r8d
  69ea40:	88 85 fc fe ff ff    	mov    BYTE PTR [rbp-0x104],al
  69ea46:	88 95 f8 fe ff ff    	mov    BYTE PTR [rbp-0x108],dl
  69ea4c:	48 8b 05 75 fa 7e 01 	mov    rax,QWORD PTR [rip+0x17efa75]        # 1e8e4c8
  69ea53:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  69ea5a:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  69ea60:	89 d6                	mov    esi,edx
  69ea62:	48 89 c7             	mov    rdi,rax
  69ea65:	e8 c4 c9 e1 ff       	call   4bb42e
  69ea6a:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  69ea71:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  69ea78:	00
  69ea79:	75 0a                	jne    69ea85
  69ea7b:	b8 00 00 00 00       	mov    eax,0x0
  69ea80:	e9 6c 15 00 00       	jmp    69fff1
  69ea85:	83 bd 00 ff ff ff 00 	cmp    DWORD PTR [rbp-0x100],0x0
  69ea8c:	7e 28                	jle    69eab6
  69ea8e:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ea95:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69ea98:	ba 01 00 00 00       	mov    edx,0x1
  69ea9d:	89 c6                	mov    esi,eax
  69ea9f:	48 8b 05 7a ee 7e 01 	mov    rax,QWORD PTR [rip+0x17eee7a]        # 1e8d920
  69eaa6:	48 89 c7             	mov    rdi,rax
  69eaa9:	e8 0a 87 f3 ff       	call   5d71b8
  69eaae:	3b 85 00 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x100]
  69eab4:	7d 07                	jge    69eabd
  69eab6:	b8 01 00 00 00       	mov    eax,0x1
  69eabb:	eb 05                	jmp    69eac2
  69eabd:	b8 00 00 00 00       	mov    eax,0x0
  69eac2:	84 c0                	test   al,al
  69eac4:	74 0a                	je     69ead0
  69eac6:	b8 00 00 00 00       	mov    eax,0x0
  69eacb:	e9 21 15 00 00       	jmp    69fff1
  69ead0:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ead7:	48 89 c7             	mov    rdi,rax
  69eada:	e8 b5 10 f6 ff       	call   5ffb94
  69eadf:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  69eae6:	c7 85 5c ff ff ff 01 	mov    DWORD PTR [rbp-0xa4],0x1
  69eaed:	00 00 00
  69eaf0:	c7 85 60 ff ff ff 00 	mov    DWORD PTR [rbp-0xa0],0x0
  69eaf7:	00 00 00
  69eafa:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69eb01:	00
  69eb02:	0f 84 73 03 00 00    	je     69ee7b
  69eb08:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  69eb0f:	00 00 00
  69eb12:	c7 85 68 ff ff ff 00 	mov    DWORD PTR [rbp-0x98],0x0
  69eb19:	00 00 00
  69eb1c:	c7 85 6c ff ff ff 00 	mov    DWORD PTR [rbp-0x94],0x0
  69eb23:	00 00 00
  69eb26:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69eb2d:	83 f0 01             	xor    eax,0x1
  69eb30:	84 c0                	test   al,al
  69eb32:	74 6c                	je     69eba0
  69eb34:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69eb3a:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69eb41:	48 63 d0             	movsxd rdx,eax
  69eb44:	48 89 d0             	mov    rax,rdx
  69eb47:	48 c1 e0 02          	shl    rax,0x2
  69eb4b:	48 01 d0             	add    rax,rdx
  69eb4e:	48 01 c0             	add    rax,rax
  69eb51:	48 01 d0             	add    rax,rdx
  69eb54:	48 c1 e0 05          	shl    rax,0x5
  69eb58:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69eb5c:	48 05 04 01 00 00    	add    rax,0x104
  69eb62:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69eb65:	89 85 68 ff ff ff    	mov    DWORD PTR [rbp-0x98],eax
  69eb6b:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69eb72:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69eb75:	48 83 c0 20          	add    rax,0x20
  69eb79:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69eb7c:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69eb83:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69eb89:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69eb90:	be 1a 00 00 00       	mov    esi,0x1a
  69eb95:	48 89 df             	mov    rdi,rbx
  69eb98:	ff d0                	call   rax
  69eb9a:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  69eba0:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69eba7:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  69ebad:	48 89 c7             	mov    rdi,rax
  69ebb0:	e8 31 8a e7 ff       	call   5175e6
  69ebb5:	85 c0                	test   eax,eax
  69ebb7:	74 10                	je     69ebc9
  69ebb9:	83 bd 68 ff ff ff 00 	cmp    DWORD PTR [rbp-0x98],0x0
  69ebc0:	78 07                	js     69ebc9
  69ebc2:	b8 01 00 00 00       	mov    eax,0x1
  69ebc7:	eb 05                	jmp    69ebce
  69ebc9:	b8 00 00 00 00       	mov    eax,0x0
  69ebce:	84 c0                	test   al,al
  69ebd0:	74 0e                	je     69ebe0
  69ebd2:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  69ebd8:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  69ebde:	eb 0c                	jmp    69ebec
  69ebe0:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  69ebe6:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  69ebec:	c7 85 70 ff ff ff 00 	mov    DWORD PTR [rbp-0x90],0x0
  69ebf3:	00 00 00
  69ebf6:	c7 85 74 ff ff ff 00 	mov    DWORD PTR [rbp-0x8c],0x0
  69ebfd:	00 00 00
  69ec00:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69ec07:	83 f0 01             	xor    eax,0x1
  69ec0a:	84 c0                	test   al,al
  69ec0c:	74 6e                	je     69ec7c
  69ec0e:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69ec14:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69ec1b:	48 63 d0             	movsxd rdx,eax
  69ec1e:	48 89 d0             	mov    rax,rdx
  69ec21:	48 c1 e0 02          	shl    rax,0x2
  69ec25:	48 01 d0             	add    rax,rdx
  69ec28:	48 01 c0             	add    rax,rax
  69ec2b:	48 01 d0             	add    rax,rdx
  69ec2e:	48 c1 e0 05          	shl    rax,0x5
  69ec32:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69ec36:	48 05 00 01 00 00    	add    rax,0x100
  69ec3c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69ec3f:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  69ec45:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ec4c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ec4f:	48 83 c0 20          	add    rax,0x20
  69ec53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ec56:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69ec5d:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69ec63:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69ec6a:	be 19 00 00 00       	mov    esi,0x19
  69ec6f:	48 89 df             	mov    rdi,rbx
  69ec72:	ff d0                	call   rax
  69ec74:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  69ec7a:	eb 6c                	jmp    69ece8
  69ec7c:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69ec82:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69ec89:	48 63 d0             	movsxd rdx,eax
  69ec8c:	48 89 d0             	mov    rax,rdx
  69ec8f:	48 c1 e0 02          	shl    rax,0x2
  69ec93:	48 01 d0             	add    rax,rdx
  69ec96:	48 01 c0             	add    rax,rax
  69ec99:	48 01 d0             	add    rax,rdx
  69ec9c:	48 c1 e0 05          	shl    rax,0x5
  69eca0:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69eca4:	48 05 08 01 00 00    	add    rax,0x108
  69ecaa:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69ecad:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  69ecb3:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ecba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ecbd:	48 83 c0 20          	add    rax,0x20
  69ecc1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ecc4:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69eccb:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69ecd1:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69ecd8:	be 1b 00 00 00       	mov    esi,0x1b
  69ecdd:	48 89 df             	mov    rdi,rbx
  69ece0:	ff d0                	call   rax
  69ece2:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  69ece8:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ecef:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  69ecf5:	48 89 c7             	mov    rdi,rax
  69ecf8:	e8 e9 88 e7 ff       	call   5175e6
  69ecfd:	85 c0                	test   eax,eax
  69ecff:	74 10                	je     69ed11
  69ed01:	83 bd 70 ff ff ff 00 	cmp    DWORD PTR [rbp-0x90],0x0
  69ed08:	78 07                	js     69ed11
  69ed0a:	b8 01 00 00 00       	mov    eax,0x1
  69ed0f:	eb 05                	jmp    69ed16
  69ed11:	b8 00 00 00 00       	mov    eax,0x0
  69ed16:	84 c0                	test   al,al
  69ed18:	74 48                	je     69ed62
  69ed1a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ed21:	48 05 c0 01 00 00    	add    rax,0x1c0
  69ed27:	be 0e 00 00 00       	mov    esi,0xe
  69ed2c:	48 89 c7             	mov    rdi,rax
  69ed2f:	e8 06 5b e3 ff       	call   4d483a
  69ed34:	89 c1                	mov    ecx,eax
  69ed36:	0f af 8d 64 ff ff ff 	imul   ecx,DWORD PTR [rbp-0x9c]
  69ed3d:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69ed42:	89 c8                	mov    eax,ecx
  69ed44:	f7 ea                	imul   edx
  69ed46:	c1 fa 05             	sar    edx,0x5
  69ed49:	89 c8                	mov    eax,ecx
  69ed4b:	c1 f8 1f             	sar    eax,0x1f
  69ed4e:	89 d1                	mov    ecx,edx
  69ed50:	29 c1                	sub    ecx,eax
  69ed52:	89 c8                	mov    eax,ecx
  69ed54:	03 85 70 ff ff ff    	add    eax,DWORD PTR [rbp-0x90]
  69ed5a:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  69ed60:	eb 46                	jmp    69eda8
  69ed62:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ed69:	48 05 c0 01 00 00    	add    rax,0x1c0
  69ed6f:	be 0e 00 00 00       	mov    esi,0xe
  69ed74:	48 89 c7             	mov    rdi,rax
  69ed77:	e8 be 5a e3 ff       	call   4d483a
  69ed7c:	89 c1                	mov    ecx,eax
  69ed7e:	0f af 8d 64 ff ff ff 	imul   ecx,DWORD PTR [rbp-0x9c]
  69ed85:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69ed8a:	89 c8                	mov    eax,ecx
  69ed8c:	f7 ea                	imul   edx
  69ed8e:	c1 fa 05             	sar    edx,0x5
  69ed91:	89 c8                	mov    eax,ecx
  69ed93:	c1 f8 1f             	sar    eax,0x1f
  69ed96:	89 d1                	mov    ecx,edx
  69ed98:	29 c1                	sub    ecx,eax
  69ed9a:	89 c8                	mov    eax,ecx
  69ed9c:	03 85 74 ff ff ff    	add    eax,DWORD PTR [rbp-0x8c]
  69eda2:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  69eda8:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  69edaf:	7e 13                	jle    69edc4
  69edb1:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  69edb8:	75 0a                	jne    69edc4
  69edba:	c7 85 60 ff ff ff 01 	mov    DWORD PTR [rbp-0xa0],0x1
  69edc1:	00 00 00
  69edc4:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  69edcb:	0f 8e 97 00 00 00    	jle    69ee68
  69edd1:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69edd8:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69eddb:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ede2:	89 d6                	mov    esi,edx
  69ede4:	48 89 c7             	mov    rdi,rax
  69ede7:	e8 26 7a e4 ff       	call   4e6812
  69edec:	48 89 c1             	mov    rcx,rax
  69edef:	48 89 d0             	mov    rax,rdx
  69edf2:	48 89 8d e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rcx
  69edf9:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  69ee00:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  69ee07:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  69ee0e:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  69ee15:	48 89 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rax
  69ee1c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ee23:	48 05 c0 01 00 00    	add    rax,0x1c0
  69ee29:	be 34 00 00 00       	mov    esi,0x34
  69ee2e:	48 89 c7             	mov    rdi,rax
  69ee31:	e8 04 5a e3 ff       	call   4d483a
  69ee36:	0f b7 95 3c ff ff ff 	movzx  edx,WORD PTR [rbp-0xc4]
  69ee3d:	0f bf d2             	movsx  edx,dx
  69ee40:	01 d0                	add    eax,edx
  69ee42:	89 c1                	mov    ecx,eax
  69ee44:	0f af 8d 60 ff ff ff 	imul   ecx,DWORD PTR [rbp-0xa0]
  69ee4b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69ee50:	89 c8                	mov    eax,ecx
  69ee52:	f7 ea                	imul   edx
  69ee54:	c1 fa 05             	sar    edx,0x5
  69ee57:	89 c8                	mov    eax,ecx
  69ee59:	c1 f8 1f             	sar    eax,0x1f
  69ee5c:	89 d1                	mov    ecx,edx
  69ee5e:	29 c1                	sub    ecx,eax
  69ee60:	89 c8                	mov    eax,ecx
  69ee62:	01 85 60 ff ff ff    	add    DWORD PTR [rbp-0xa0],eax
  69ee68:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  69ee6f:	79 0a                	jns    69ee7b
  69ee71:	c7 85 60 ff ff ff 00 	mov    DWORD PTR [rbp-0xa0],0x0
  69ee78:	00 00 00
  69ee7b:	c7 85 78 ff ff ff 00 	mov    DWORD PTR [rbp-0x88],0x0
  69ee82:	00 00 00
  69ee85:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69ee8c:	83 f0 01             	xor    eax,0x1
  69ee8f:	84 c0                	test   al,al
  69ee91:	74 35                	je     69eec8
  69ee93:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ee9a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ee9d:	48 83 c0 20          	add    rax,0x20
  69eea1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69eea4:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69eeab:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69eeb1:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69eeb8:	be 22 00 00 00       	mov    esi,0x22
  69eebd:	48 89 df             	mov    rdi,rbx
  69eec0:	ff d0                	call   rax
  69eec2:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  69eec8:	c7 85 7c ff ff ff 00 	mov    DWORD PTR [rbp-0x84],0x0
  69eecf:	00 00 00
  69eed2:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69eed9:	83 f0 01             	xor    eax,0x1
  69eedc:	84 c0                	test   al,al
  69eede:	74 37                	je     69ef17
  69eee0:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69eee7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69eeea:	48 83 c0 20          	add    rax,0x20
  69eeee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69eef1:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69eef8:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69eefe:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69ef05:	be 21 00 00 00       	mov    esi,0x21
  69ef0a:	48 89 df             	mov    rdi,rbx
  69ef0d:	ff d0                	call   rax
  69ef0f:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  69ef15:	eb 35                	jmp    69ef4c
  69ef17:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ef1e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ef21:	48 83 c0 20          	add    rax,0x20
  69ef25:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69ef28:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69ef2f:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69ef35:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69ef3c:	be 23 00 00 00       	mov    esi,0x23
  69ef41:	48 89 df             	mov    rdi,rbx
  69ef44:	ff d0                	call   rax
  69ef46:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  69ef4c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ef53:	48 05 c0 01 00 00    	add    rax,0x1c0
  69ef59:	be 01 00 00 00       	mov    esi,0x1
  69ef5e:	48 89 c7             	mov    rdi,rax
  69ef61:	e8 d4 58 e3 ff       	call   4d483a
  69ef66:	3d 10 27 00 00       	cmp    eax,0x2710
  69ef6b:	0f 9f c0             	setg   al
  69ef6e:	84 c0                	test   al,al
  69ef70:	74 42                	je     69efb4
  69ef72:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69ef79:	48 05 c0 01 00 00    	add    rax,0x1c0
  69ef7f:	be 01 00 00 00       	mov    esi,0x1
  69ef84:	48 89 c7             	mov    rdi,rax
  69ef87:	e8 ae 58 e3 ff       	call   4d483a
  69ef8c:	89 c1                	mov    ecx,eax
  69ef8e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69ef93:	89 c8                	mov    eax,ecx
  69ef95:	f7 ea                	imul   edx
  69ef97:	c1 fa 05             	sar    edx,0x5
  69ef9a:	89 c8                	mov    eax,ecx
  69ef9c:	c1 f8 1f             	sar    eax,0x1f
  69ef9f:	89 d1                	mov    ecx,edx
  69efa1:	29 c1                	sub    ecx,eax
  69efa3:	89 c8                	mov    eax,ecx
  69efa5:	0f af 85 78 ff ff ff 	imul   eax,DWORD PTR [rbp-0x88]
  69efac:	01 85 7c ff ff ff    	add    DWORD PTR [rbp-0x84],eax
  69efb2:	eb 40                	jmp    69eff4
  69efb4:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69efbb:	48 05 c0 01 00 00    	add    rax,0x1c0
  69efc1:	be 01 00 00 00       	mov    esi,0x1
  69efc6:	48 89 c7             	mov    rdi,rax
  69efc9:	e8 6c 58 e3 ff       	call   4d483a
  69efce:	89 c1                	mov    ecx,eax
  69efd0:	0f af 8d 78 ff ff ff 	imul   ecx,DWORD PTR [rbp-0x88]
  69efd7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69efdc:	89 c8                	mov    eax,ecx
  69efde:	f7 ea                	imul   edx
  69efe0:	c1 fa 05             	sar    edx,0x5
  69efe3:	89 c8                	mov    eax,ecx
  69efe5:	c1 f8 1f             	sar    eax,0x1f
  69efe8:	89 d1                	mov    ecx,edx
  69efea:	29 c1                	sub    ecx,eax
  69efec:	89 c8                	mov    eax,ecx
  69efee:	01 85 7c ff ff ff    	add    DWORD PTR [rbp-0x84],eax
  69eff4:	83 bd 78 ff ff ff 00 	cmp    DWORD PTR [rbp-0x88],0x0
  69effb:	7e 13                	jle    69f010
  69effd:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  69f004:	75 0a                	jne    69f010
  69f006:	c7 85 7c ff ff ff 01 	mov    DWORD PTR [rbp-0x84],0x1
  69f00d:	00 00 00
  69f010:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  69f017:	7e 40                	jle    69f059
  69f019:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f020:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f026:	be 35 00 00 00       	mov    esi,0x35
  69f02b:	48 89 c7             	mov    rdi,rax
  69f02e:	e8 07 58 e3 ff       	call   4d483a
  69f033:	89 c1                	mov    ecx,eax
  69f035:	0f af 8d 7c ff ff ff 	imul   ecx,DWORD PTR [rbp-0x84]
  69f03c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69f041:	89 c8                	mov    eax,ecx
  69f043:	f7 ea                	imul   edx
  69f045:	c1 fa 05             	sar    edx,0x5
  69f048:	89 c8                	mov    eax,ecx
  69f04a:	c1 f8 1f             	sar    eax,0x1f
  69f04d:	89 d1                	mov    ecx,edx
  69f04f:	29 c1                	sub    ecx,eax
  69f051:	89 c8                	mov    eax,ecx
  69f053:	01 85 7c ff ff ff    	add    DWORD PTR [rbp-0x84],eax
  69f059:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  69f060:	0f 8e 16 02 00 00    	jle    69f27c
  69f066:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f06d:	00
  69f06e:	0f 84 67 01 00 00    	je     69f1db
  69f074:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f07b:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f081:	be 0f 00 00 00       	mov    esi,0xf
  69f086:	48 89 c7             	mov    rdi,rax
  69f089:	e8 ac 57 e3 ff       	call   4d483a
  69f08e:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  69f091:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  69f094:	3b 85 60 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xa0]
  69f09a:	0f 8e 3b 01 00 00    	jle    69f1db
  69f0a0:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f0a7:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f0ad:	be b4 00 00 00       	mov    esi,0xb4
  69f0b2:	48 89 c7             	mov    rdi,rax
  69f0b5:	e8 80 57 e3 ff       	call   4d483a
  69f0ba:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  69f0bd:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f0c4:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f0ca:	be b3 00 00 00       	mov    esi,0xb3
  69f0cf:	48 89 c7             	mov    rdi,rax
  69f0d2:	e8 63 57 e3 ff       	call   4d483a
  69f0d7:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  69f0da:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  69f0de:	0f 8e f7 00 00 00    	jle    69f1db
  69f0e4:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  69f0e8:	0f 8e ed 00 00 00    	jle    69f1db
  69f0ee:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f0f5:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f0fb:	be e5 01 00 00       	mov    esi,0x1e5
  69f100:	48 89 c7             	mov    rdi,rax
  69f103:	e8 32 57 e3 ff       	call   4d483a
  69f108:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  69f10c:	f2 0f 10 0d d4 10 d2 	movsd  xmm1,QWORD PTR [rip+0xd210d4]        # 13c01e8
  69f113:	00
  69f114:	f2 0f 5e c1          	divsd  xmm0,xmm1
  69f118:	f2 0f 10 0d d0 10 d2 	movsd  xmm1,QWORD PTR [rip+0xd210d0]        # 13c01f0
  69f11f:	00
  69f120:	f2 0f 58 c1          	addsd  xmm0,xmm1
  69f124:	66 0f 14 c0          	unpcklpd xmm0,xmm0
  69f128:	66 0f 5a c0          	cvtpd2ps xmm0,xmm0
  69f12c:	f3 0f 11 45 8c       	movss  DWORD PTR [rbp-0x74],xmm0
  69f131:	0f 57 c0             	xorps  xmm0,xmm0
  69f134:	0f 2e 45 8c          	ucomiss xmm0,DWORD PTR [rbp-0x74]
  69f138:	0f 97 c0             	seta   al
  69f13b:	84 c0                	test   al,al
  69f13d:	74 08                	je     69f147
  69f13f:	b8 00 00 00 00       	mov    eax,0x0
  69f144:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  69f147:	f3 0f 2a 45 84       	cvtsi2ss xmm0,DWORD PTR [rbp-0x7c]
  69f14c:	f3 0f 59 45 8c       	mulss  xmm0,DWORD PTR [rbp-0x74]
  69f151:	f3 0f 2c c0          	cvttss2si eax,xmm0
  69f155:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  69f158:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  69f15e:	89 c1                	mov    ecx,eax
  69f160:	0f af 4d 84          	imul   ecx,DWORD PTR [rbp-0x7c]
  69f164:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  69f167:	89 d0                	mov    eax,edx
  69f169:	c1 e0 02             	shl    eax,0x2
  69f16c:	01 d0                	add    eax,edx
  69f16e:	01 c0                	add    eax,eax
  69f170:	89 85 dc fe ff ff    	mov    DWORD PTR [rbp-0x124],eax
  69f176:	89 ca                	mov    edx,ecx
  69f178:	89 d0                	mov    eax,edx
  69f17a:	c1 fa 1f             	sar    edx,0x1f
  69f17d:	f7 bd dc fe ff ff    	idiv   DWORD PTR [rbp-0x124]
  69f183:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  69f186:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  69f18c:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  69f18f:	89 d1                	mov    ecx,edx
  69f191:	29 c1                	sub    ecx,eax
  69f193:	89 c8                	mov    eax,ecx
  69f195:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  69f198:	7d 12                	jge    69f1ac
  69f19a:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  69f1a0:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  69f1a3:	89 d1                	mov    ecx,edx
  69f1a5:	29 c1                	sub    ecx,eax
  69f1a7:	89 c8                	mov    eax,ecx
  69f1a9:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  69f1ac:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  69f1af:	01 85 60 ff ff ff    	add    DWORD PTR [rbp-0xa0],eax
  69f1b5:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  69f1b8:	89 c1                	mov    ecx,eax
  69f1ba:	0f af 4d 88          	imul   ecx,DWORD PTR [rbp-0x78]
  69f1be:	ba 67 66 66 66       	mov    edx,0x66666667
  69f1c3:	89 c8                	mov    eax,ecx
  69f1c5:	f7 ea                	imul   edx
  69f1c7:	c1 fa 02             	sar    edx,0x2
  69f1ca:	89 c8                	mov    eax,ecx
  69f1cc:	c1 f8 1f             	sar    eax,0x1f
  69f1cf:	89 d1                	mov    ecx,edx
  69f1d1:	29 c1                	sub    ecx,eax
  69f1d3:	89 c8                	mov    eax,ecx
  69f1d5:	29 85 7c ff ff ff    	sub    DWORD PTR [rbp-0x84],eax
  69f1db:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f1e2:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f1e8:	be 02 00 00 00       	mov    esi,0x2
  69f1ed:	48 89 c7             	mov    rdi,rax
  69f1f0:	e8 45 56 e3 ff       	call   4d483a
  69f1f5:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  69f1fb:	0f 9c c0             	setl   al
  69f1fe:	84 c0                	test   al,al
  69f200:	74 43                	je     69f245
  69f202:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f209:	74 0a                	je     69f215
  69f20b:	b8 00 00 00 00       	mov    eax,0x0
  69f210:	e9 dc 0d 00 00       	jmp    69fff1
  69f215:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f21c:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f222:	b9 00 00 00 00       	mov    ecx,0x0
  69f227:	ba 01 00 00 00       	mov    edx,0x1
  69f22c:	be 02 00 00 00       	mov    esi,0x2
  69f231:	48 89 c7             	mov    rdi,rax
  69f234:	e8 a7 b9 f6 ff       	call   60abe0
  69f239:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f240:	00 00 00
  69f243:	eb 37                	jmp    69f27c
  69f245:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f24c:	83 f0 01             	xor    eax,0x1
  69f24f:	84 c0                	test   al,al
  69f251:	74 29                	je     69f27c
  69f253:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  69f259:	89 c2                	mov    edx,eax
  69f25b:	f7 da                	neg    edx
  69f25d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f264:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f26a:	b9 01 00 00 00       	mov    ecx,0x1
  69f26f:	be 02 00 00 00       	mov    esi,0x2
  69f274:	48 89 c7             	mov    rdi,rax
  69f277:	e8 64 b9 f6 ff       	call   60abe0
  69f27c:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f283:	00
  69f284:	0f 84 ae 00 00 00    	je     69f338
  69f28a:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  69f291:	0f 8e a1 00 00 00    	jle    69f338
  69f297:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f29e:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f2a4:	be 0f 00 00 00       	mov    esi,0xf
  69f2a9:	48 89 c7             	mov    rdi,rax
  69f2ac:	e8 89 55 e3 ff       	call   4d483a
  69f2b1:	3b 85 60 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xa0]
  69f2b7:	0f 9c c0             	setl   al
  69f2ba:	84 c0                	test   al,al
  69f2bc:	74 43                	je     69f301
  69f2be:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f2c5:	74 0a                	je     69f2d1
  69f2c7:	b8 00 00 00 00       	mov    eax,0x0
  69f2cc:	e9 20 0d 00 00       	jmp    69fff1
  69f2d1:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f2d8:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f2de:	b9 00 00 00 00       	mov    ecx,0x0
  69f2e3:	ba 00 00 00 00       	mov    edx,0x0
  69f2e8:	be 0f 00 00 00       	mov    esi,0xf
  69f2ed:	48 89 c7             	mov    rdi,rax
  69f2f0:	e8 eb b8 f6 ff       	call   60abe0
  69f2f5:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f2fc:	00 00 00
  69f2ff:	eb 37                	jmp    69f338
  69f301:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f308:	83 f0 01             	xor    eax,0x1
  69f30b:	84 c0                	test   al,al
  69f30d:	74 29                	je     69f338
  69f30f:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  69f315:	89 c2                	mov    edx,eax
  69f317:	f7 da                	neg    edx
  69f319:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f320:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f326:	b9 01 00 00 00       	mov    ecx,0x1
  69f32b:	be 0f 00 00 00       	mov    esi,0xf
  69f330:	48 89 c7             	mov    rdi,rax
  69f333:	e8 a8 b8 f6 ff       	call   60abe0
  69f338:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f33f:	00
  69f340:	0f 84 1f 02 00 00    	je     69f565
  69f346:	c7 45 94 00 00 00 00 	mov    DWORD PTR [rbp-0x6c],0x0
  69f34d:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f354:	83 f0 01             	xor    eax,0x1
  69f357:	84 c0                	test   al,al
  69f359:	0f 84 c6 00 00 00    	je     69f425
  69f35f:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f366:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  69f36c:	48 89 c7             	mov    rdi,rax
  69f36f:	e8 72 82 e7 ff       	call   5175e6
  69f374:	85 c0                	test   eax,eax
  69f376:	74 3c                	je     69f3b4
  69f378:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f37e:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f385:	48 63 d0             	movsxd rdx,eax
  69f388:	48 89 d0             	mov    rax,rdx
  69f38b:	48 c1 e0 02          	shl    rax,0x2
  69f38f:	48 01 d0             	add    rax,rdx
  69f392:	48 01 c0             	add    rax,rax
  69f395:	48 01 d0             	add    rax,rdx
  69f398:	48 c1 e0 05          	shl    rax,0x5
  69f39c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f3a0:	48 05 10 01 00 00    	add    rax,0x110
  69f3a6:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f3a9:	85 c0                	test   eax,eax
  69f3ab:	78 07                	js     69f3b4
  69f3ad:	b8 01 00 00 00       	mov    eax,0x1
  69f3b2:	eb 05                	jmp    69f3b9
  69f3b4:	b8 00 00 00 00       	mov    eax,0x0
  69f3b9:	84 c0                	test   al,al
  69f3bb:	74 36                	je     69f3f3
  69f3bd:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f3c3:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f3ca:	48 63 d0             	movsxd rdx,eax
  69f3cd:	48 89 d0             	mov    rax,rdx
  69f3d0:	48 c1 e0 02          	shl    rax,0x2
  69f3d4:	48 01 d0             	add    rax,rdx
  69f3d7:	48 01 c0             	add    rax,rax
  69f3da:	48 01 d0             	add    rax,rdx
  69f3dd:	48 c1 e0 05          	shl    rax,0x5
  69f3e1:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f3e5:	48 05 10 01 00 00    	add    rax,0x110
  69f3eb:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f3ee:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  69f3f1:	eb 32                	jmp    69f425
  69f3f3:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69f3fa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f3fd:	48 83 c0 20          	add    rax,0x20
  69f401:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f404:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69f40b:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69f411:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69f418:	be 1f 00 00 00       	mov    esi,0x1f
  69f41d:	48 89 df             	mov    rdi,rbx
  69f420:	ff d0                	call   rax
  69f422:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  69f425:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  69f429:	0f 8e 91 00 00 00    	jle    69f4c0
  69f42f:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69f436:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69f439:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f440:	89 d6                	mov    esi,edx
  69f442:	48 89 c7             	mov    rdi,rax
  69f445:	e8 c8 73 e4 ff       	call   4e6812
  69f44a:	48 89 c1             	mov    rcx,rax
  69f44d:	48 89 d0             	mov    rax,rdx
  69f450:	48 89 8d e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rcx
  69f457:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  69f45e:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  69f465:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  69f46c:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  69f473:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  69f47a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f481:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f487:	be 36 00 00 00       	mov    esi,0x36
  69f48c:	48 89 c7             	mov    rdi,rax
  69f48f:	e8 a6 53 e3 ff       	call   4d483a
  69f494:	0f b7 95 2e ff ff ff 	movzx  edx,WORD PTR [rbp-0xd2]
  69f49b:	0f bf d2             	movsx  edx,dx
  69f49e:	01 d0                	add    eax,edx
  69f4a0:	89 c1                	mov    ecx,eax
  69f4a2:	0f af 4d 94          	imul   ecx,DWORD PTR [rbp-0x6c]
  69f4a6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69f4ab:	89 c8                	mov    eax,ecx
  69f4ad:	f7 ea                	imul   edx
  69f4af:	c1 fa 05             	sar    edx,0x5
  69f4b2:	89 c8                	mov    eax,ecx
  69f4b4:	c1 f8 1f             	sar    eax,0x1f
  69f4b7:	89 d1                	mov    ecx,edx
  69f4b9:	29 c1                	sub    ecx,eax
  69f4bb:	89 c8                	mov    eax,ecx
  69f4bd:	01 45 94             	add    DWORD PTR [rbp-0x6c],eax
  69f4c0:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  69f4c4:	0f 8e 9b 00 00 00    	jle    69f565
  69f4ca:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f4d1:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f4d7:	be 11 00 00 00       	mov    esi,0x11
  69f4dc:	48 89 c7             	mov    rdi,rax
  69f4df:	e8 56 53 e3 ff       	call   4d483a
  69f4e4:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  69f4e7:	0f 9c c0             	setl   al
  69f4ea:	84 c0                	test   al,al
  69f4ec:	74 43                	je     69f531
  69f4ee:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f4f5:	74 0a                	je     69f501
  69f4f7:	b8 00 00 00 00       	mov    eax,0x0
  69f4fc:	e9 f0 0a 00 00       	jmp    69fff1
  69f501:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f508:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f50e:	b9 00 00 00 00       	mov    ecx,0x0
  69f513:	ba 00 00 00 00       	mov    edx,0x0
  69f518:	be 11 00 00 00       	mov    esi,0x11
  69f51d:	48 89 c7             	mov    rdi,rax
  69f520:	e8 bb b6 f6 ff       	call   60abe0
  69f525:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f52c:	00 00 00
  69f52f:	eb 34                	jmp    69f565
  69f531:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f538:	83 f0 01             	xor    eax,0x1
  69f53b:	84 c0                	test   al,al
  69f53d:	74 26                	je     69f565
  69f53f:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  69f542:	89 c2                	mov    edx,eax
  69f544:	f7 da                	neg    edx
  69f546:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f54d:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f553:	b9 01 00 00 00       	mov    ecx,0x1
  69f558:	be 11 00 00 00       	mov    esi,0x11
  69f55d:	48 89 c7             	mov    rdi,rax
  69f560:	e8 7b b6 f6 ff       	call   60abe0
  69f565:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f56c:	00
  69f56d:	0f 84 47 02 00 00    	je     69f7ba
  69f573:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
  69f57a:	c7 85 1c ff ff ff 00 	mov    DWORD PTR [rbp-0xe4],0x0
  69f581:	00 00 00
  69f584:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  69f58b:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f592:	83 f0 01             	xor    eax,0x1
  69f595:	84 c0                	test   al,al
  69f597:	0f 84 fe 00 00 00    	je     69f69b
  69f59d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f5a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f5aa:	be bd 00 00 00       	mov    esi,0xbd
  69f5af:	48 89 c7             	mov    rdi,rax
  69f5b2:	e8 83 52 e3 ff       	call   4d483a
  69f5b7:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  69f5ba:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69f5c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f5c4:	48 83 c0 20          	add    rax,0x20
  69f5c8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  69f5cb:	48 8b 8d 48 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xb8]
  69f5d2:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69f5d8:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69f5df:	be 24 00 00 00       	mov    esi,0x24
  69f5e4:	48 89 df             	mov    rdi,rbx
  69f5e7:	ff d0                	call   rax
  69f5e9:	89 c3                	mov    ebx,eax
  69f5eb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f5f2:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f5f8:	be 0e 01 00 00       	mov    esi,0x10e
  69f5fd:	48 89 c7             	mov    rdi,rax
  69f600:	e8 35 52 e3 ff       	call   4d483a
  69f605:	89 da                	mov    edx,ebx
  69f607:	29 c2                	sub    edx,eax
  69f609:	89 d0                	mov    eax,edx
  69f60b:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f611:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f617:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f61e:	48 63 d0             	movsxd rdx,eax
  69f621:	48 89 d0             	mov    rax,rdx
  69f624:	48 c1 e0 02          	shl    rax,0x2
  69f628:	48 01 d0             	add    rax,rdx
  69f62b:	48 01 c0             	add    rax,rax
  69f62e:	48 01 d0             	add    rax,rdx
  69f631:	48 c1 e0 05          	shl    rax,0x5
  69f635:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f639:	48 05 24 01 00 00    	add    rax,0x124
  69f63f:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f642:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  69f645:	c7 85 44 ff ff ff 00 	mov    DWORD PTR [rbp-0xbc],0x0
  69f64c:	00 00 00
  69f64f:	48 8d 95 1c ff ff ff 	lea    rdx,[rbp-0xe4]
  69f656:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  69f65d:	48 89 d6             	mov    rsi,rdx
  69f660:	48 89 c7             	mov    rdi,rax
  69f663:	e8 d8 33 e0 ff       	call   4a2a40
  69f668:	8b 00                	mov    eax,DWORD PTR [rax]
  69f66a:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f670:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  69f673:	89 c1                	mov    ecx,eax
  69f675:	0f af 4d 98          	imul   ecx,DWORD PTR [rbp-0x68]
  69f679:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69f67e:	89 c8                	mov    eax,ecx
  69f680:	f7 ea                	imul   edx
  69f682:	c1 fa 05             	sar    edx,0x5
  69f685:	89 c8                	mov    eax,ecx
  69f687:	c1 f8 1f             	sar    eax,0x1f
  69f68a:	29 c2                	sub    edx,eax
  69f68c:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f692:	8d 04 02             	lea    eax,[rdx+rax*1]
  69f695:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69f69b:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f6a1:	85 c0                	test   eax,eax
  69f6a3:	0f 8e 11 01 00 00    	jle    69f7ba
  69f6a9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f6b0:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f6b6:	be bd 00 00 00       	mov    esi,0xbd
  69f6bb:	48 89 c7             	mov    rdi,rax
  69f6be:	e8 77 51 e3 ff       	call   4d483a
  69f6c3:	8b 95 1c ff ff ff    	mov    edx,DWORD PTR [rbp-0xe4]
  69f6c9:	39 d0                	cmp    eax,edx
  69f6cb:	0f 9c c0             	setl   al
  69f6ce:	84 c0                	test   al,al
  69f6d0:	74 46                	je     69f718
  69f6d2:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f6d9:	74 0a                	je     69f6e5
  69f6db:	b8 00 00 00 00       	mov    eax,0x0
  69f6e0:	e9 0c 09 00 00       	jmp    69fff1
  69f6e5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f6ec:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f6f2:	b9 00 00 00 00       	mov    ecx,0x0
  69f6f7:	ba 00 00 00 00       	mov    edx,0x0
  69f6fc:	be bd 00 00 00       	mov    esi,0xbd
  69f701:	48 89 c7             	mov    rdi,rax
  69f704:	e8 d7 b4 f6 ff       	call   60abe0
  69f709:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f710:	00 00 00
  69f713:	e9 a2 00 00 00       	jmp    69f7ba
  69f718:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f71f:	83 f0 01             	xor    eax,0x1
  69f722:	84 c0                	test   al,al
  69f724:	0f 84 90 00 00 00    	je     69f7ba
  69f72a:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f730:	89 c2                	mov    edx,eax
  69f732:	f7 da                	neg    edx
  69f734:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f73b:	48 05 c0 01 00 00    	add    rax,0x1c0
  69f741:	b9 01 00 00 00       	mov    ecx,0x1
  69f746:	be bd 00 00 00       	mov    esi,0xbd
  69f74b:	48 89 c7             	mov    rdi,rax
  69f74e:	e8 8d b4 f6 ff       	call   60abe0
  69f753:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f759:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f760:	48 63 d0             	movsxd rdx,eax
  69f763:	48 89 d0             	mov    rax,rdx
  69f766:	48 c1 e0 02          	shl    rax,0x2
  69f76a:	48 01 d0             	add    rax,rdx
  69f76d:	48 01 c0             	add    rax,rax
  69f770:	48 01 d0             	add    rax,rdx
  69f773:	48 c1 e0 05          	shl    rax,0x5
  69f777:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f77b:	48 05 c4 00 00 00    	add    rax,0xc4
  69f781:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f784:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  69f787:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  69f78d:	0f af 45 a0          	imul   eax,DWORD PTR [rbp-0x60]
  69f791:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  69f794:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  69f797:	0f b6 d0             	movzx  edx,al
  69f79a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f7a1:	89 d6                	mov    esi,edx
  69f7a3:	48 89 c7             	mov    rdi,rax
  69f7a6:	e8 f1 7e f3 ff       	call   5d769c
  69f7ab:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69f7b2:	48 89 c7             	mov    rdi,rax
  69f7b5:	e8 1e ea f2 ff       	call   5ce1d8
  69f7ba:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f7c1:	00
  69f7c2:	0f 84 eb 00 00 00    	je     69f8b3
  69f7c8:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  69f7cf:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f7d6:	83 f0 01             	xor    eax,0x1
  69f7d9:	84 c0                	test   al,al
  69f7db:	74 34                	je     69f811
  69f7dd:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f7e3:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f7ea:	48 63 d0             	movsxd rdx,eax
  69f7ed:	48 89 d0             	mov    rax,rdx
  69f7f0:	48 c1 e0 02          	shl    rax,0x2
  69f7f4:	48 01 d0             	add    rax,rdx
  69f7f7:	48 01 c0             	add    rax,rax
  69f7fa:	48 01 d0             	add    rax,rdx
  69f7fd:	48 c1 e0 05          	shl    rax,0x5
  69f801:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f805:	48 05 2c 01 00 00    	add    rax,0x12c
  69f80b:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f80e:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  69f811:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  69f815:	0f 8e 98 00 00 00    	jle    69f8b3
  69f81b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f822:	48 05 a8 71 08 00    	add    rax,0x871a8
  69f828:	48 89 c7             	mov    rdi,rax
  69f82b:	e8 90 d1 e8 ff       	call   52c9c0
  69f830:	3b 45 a8             	cmp    eax,DWORD PTR [rbp-0x58]
  69f833:	0f 9c c0             	setl   al
  69f836:	84 c0                	test   al,al
  69f838:	74 43                	je     69f87d
  69f83a:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f841:	74 0a                	je     69f84d
  69f843:	b8 00 00 00 00       	mov    eax,0x0
  69f848:	e9 a4 07 00 00       	jmp    69fff1
  69f84d:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f854:	48 05 a8 71 08 00    	add    rax,0x871a8
  69f85a:	b9 00 00 00 00       	mov    ecx,0x0
  69f85f:	ba 00 00 00 00       	mov    edx,0x0
  69f864:	be 00 00 00 00       	mov    esi,0x0
  69f869:	48 89 c7             	mov    rdi,rax
  69f86c:	e8 79 e4 3e 00       	call   a8dcea
  69f871:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69f878:	00 00 00
  69f87b:	eb 36                	jmp    69f8b3
  69f87d:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f884:	83 f0 01             	xor    eax,0x1
  69f887:	84 c0                	test   al,al
  69f889:	74 28                	je     69f8b3
  69f88b:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  69f88e:	89 c3                	mov    ebx,eax
  69f890:	f7 db                	neg    ebx
  69f892:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f899:	48 05 a8 71 08 00    	add    rax,0x871a8
  69f89f:	b9 00 00 00 00       	mov    ecx,0x0
  69f8a4:	ba 01 00 00 00       	mov    edx,0x1
  69f8a9:	89 de                	mov    esi,ebx
  69f8ab:	48 89 c7             	mov    rdi,rax
  69f8ae:	e8 37 e4 3e 00       	call   a8dcea
  69f8b3:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f8ba:	00
  69f8bb:	0f 84 a4 00 00 00    	je     69f965
  69f8c1:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  69f8c8:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f8cf:	83 f0 01             	xor    eax,0x1
  69f8d2:	84 c0                	test   al,al
  69f8d4:	74 34                	je     69f90a
  69f8d6:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f8dc:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f8e3:	48 63 d0             	movsxd rdx,eax
  69f8e6:	48 89 d0             	mov    rax,rdx
  69f8e9:	48 c1 e0 02          	shl    rax,0x2
  69f8ed:	48 01 d0             	add    rax,rdx
  69f8f0:	48 01 c0             	add    rax,rax
  69f8f3:	48 01 d0             	add    rax,rdx
  69f8f6:	48 c1 e0 05          	shl    rax,0x5
  69f8fa:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f8fe:	48 05 38 01 00 00    	add    rax,0x138
  69f904:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f907:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  69f90a:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  69f90e:	7e 55                	jle    69f965
  69f910:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f917:	48 05 58 11 09 00    	add    rax,0x91158
  69f91d:	48 89 c7             	mov    rdi,rax
  69f920:	e8 01 d5 4e 00       	call   b8ce26
  69f925:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  69f928:	0f 9c c0             	setl   al
  69f92b:	84 c0                	test   al,al
  69f92d:	74 0a                	je     69f939
  69f92f:	b8 00 00 00 00       	mov    eax,0x0
  69f934:	e9 b8 06 00 00       	jmp    69fff1
  69f939:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69f940:	83 f0 01             	xor    eax,0x1
  69f943:	84 c0                	test   al,al
  69f945:	74 1e                	je     69f965
  69f947:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  69f94a:	89 c2                	mov    edx,eax
  69f94c:	f7 da                	neg    edx
  69f94e:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f955:	48 05 58 11 09 00    	add    rax,0x91158
  69f95b:	89 d6                	mov    esi,edx
  69f95d:	48 89 c7             	mov    rdi,rax
  69f960:	e8 bb e3 4e 00       	call   b8dd20
  69f965:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69f96c:	00
  69f96d:	0f 84 b4 00 00 00    	je     69fa27
  69f973:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69f97a:	83 f0 01             	xor    eax,0x1
  69f97d:	84 c0                	test   al,al
  69f97f:	0f 84 a2 00 00 00    	je     69fa27
  69f985:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69f98c:	0f 84 95 00 00 00    	je     69fa27
  69f992:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f998:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69f99f:	48 63 d0             	movsxd rdx,eax
  69f9a2:	48 89 d0             	mov    rax,rdx
  69f9a5:	48 c1 e0 02          	shl    rax,0x2
  69f9a9:	48 01 d0             	add    rax,rdx
  69f9ac:	48 01 c0             	add    rax,rax
  69f9af:	48 01 d0             	add    rax,rdx
  69f9b2:	48 c1 e0 05          	shl    rax,0x5
  69f9b6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69f9ba:	48 05 30 01 00 00    	add    rax,0x130
  69f9c0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69f9c3:	85 c0                	test   eax,eax
  69f9c5:	7e 60                	jle    69fa27
  69f9c7:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69f9ce:	48 05 f8 68 00 00    	add    rax,0x68f8
  69f9d4:	be df 07 00 00       	mov    esi,0x7df
  69f9d9:	48 89 c7             	mov    rdi,rax
  69f9dc:	e8 01 68 14 00       	call   7e61e2
  69f9e1:	89 c1                	mov    ecx,eax
  69f9e3:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69f9e9:	48 8b 9d 08 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xf8]
  69f9f0:	48 63 d0             	movsxd rdx,eax
  69f9f3:	48 89 d0             	mov    rax,rdx
  69f9f6:	48 c1 e0 02          	shl    rax,0x2
  69f9fa:	48 01 d0             	add    rax,rdx
  69f9fd:	48 01 c0             	add    rax,rax
  69fa00:	48 01 d0             	add    rax,rdx
  69fa03:	48 c1 e0 05          	shl    rax,0x5
  69fa07:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69fa0b:	48 05 30 01 00 00    	add    rax,0x130
  69fa11:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69fa14:	39 c1                	cmp    ecx,eax
  69fa16:	0f 9c c0             	setl   al
  69fa19:	84 c0                	test   al,al
  69fa1b:	74 0a                	je     69fa27
  69fa1d:	b8 00 00 00 00       	mov    eax,0x0
  69fa22:	e9 ca 05 00 00       	jmp    69fff1
  69fa27:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69fa2e:	00
  69fa2f:	0f 84 b6 05 00 00    	je     69ffeb
  69fa35:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69fa3c:	83 f0 01             	xor    eax,0x1
  69fa3f:	84 c0                	test   al,al
  69fa41:	0f 84 b2 01 00 00    	je     69fbf9
  69fa47:	c7 45 b0 2b 00 00 00 	mov    DWORD PTR [rbp-0x50],0x2b
  69fa4e:	c7 45 b4 30 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x30
  69fa55:	e9 7f 01 00 00       	jmp    69fbd9
  69fa5a:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69fa60:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  69fa63:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69fa6a:	48 63 da             	movsxd rbx,edx
  69fa6d:	48 63 d0             	movsxd rdx,eax
  69fa70:	48 89 d0             	mov    rax,rdx
  69fa73:	48 c1 e0 02          	shl    rax,0x2
  69fa77:	48 01 d0             	add    rax,rdx
  69fa7a:	48 01 c0             	add    rax,rax
  69fa7d:	48 01 d0             	add    rax,rdx
  69fa80:	48 c1 e0 03          	shl    rax,0x3
  69fa84:	48 01 d8             	add    rax,rbx
  69fa87:	48 83 c0 24          	add    rax,0x24
  69fa8b:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  69fa8f:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  69fa92:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69fa98:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  69fa9b:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69faa2:	48 63 da             	movsxd rbx,edx
  69faa5:	48 63 d0             	movsxd rdx,eax
  69faa8:	48 89 d0             	mov    rax,rdx
  69faab:	48 c1 e0 02          	shl    rax,0x2
  69faaf:	48 01 d0             	add    rax,rdx
  69fab2:	48 01 c0             	add    rax,rax
  69fab5:	48 01 d0             	add    rax,rdx
  69fab8:	48 c1 e0 03          	shl    rax,0x3
  69fabc:	48 01 d8             	add    rax,rbx
  69fabf:	48 83 c0 24          	add    rax,0x24
  69fac3:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  69fac7:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  69faca:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  69face:	0f 84 fd 00 00 00    	je     69fbd1
  69fad4:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  69fad8:	0f 8e f3 00 00 00    	jle    69fbd1
  69fade:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  69fae1:	c1 e8 10             	shr    eax,0x10
  69fae4:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  69fae7:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  69faea:	25 ff ff 00 00       	and    eax,0xffff
  69faef:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  69faf2:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69faf9:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fb00:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  69fb03:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  69fb06:	41 b9 00 00 00 00    	mov    r9d,0x0
  69fb0c:	41 89 d0             	mov    r8d,edx
  69fb0f:	89 c1                	mov    ecx,eax
  69fb11:	ba 01 00 00 00       	mov    edx,0x1
  69fb16:	be 02 00 00 00       	mov    esi,0x2
  69fb1b:	48 89 df             	mov    rdi,rbx
  69fb1e:	e8 1f 65 0c 00       	call   766042
  69fb23:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  69fb26:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  69fb29:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  69fb2c:	7d 5d                	jge    69fb8b
  69fb2e:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69fb35:	74 0a                	je     69fb41
  69fb37:	b8 00 00 00 00       	mov    eax,0x0
  69fb3c:	e9 b0 04 00 00       	jmp    69fff1
  69fb41:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  69fb45:	7e 38                	jle    69fb7f
  69fb47:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fb4e:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fb55:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  69fb58:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  69fb5b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  69fb5e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69fb65:	41 89 c9             	mov    r9d,ecx
  69fb68:	41 89 d0             	mov    r8d,edx
  69fb6b:	89 c1                	mov    ecx,eax
  69fb6d:	ba 01 00 00 00       	mov    edx,0x1
  69fb72:	be 02 00 00 00       	mov    esi,0x2
  69fb77:	48 89 df             	mov    rdi,rbx
  69fb7a:	e8 9f a7 0c 00       	call   76a31e
  69fb7f:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69fb86:	00 00 00
  69fb89:	eb 46                	jmp    69fbd1
  69fb8b:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69fb92:	83 f0 01             	xor    eax,0x1
  69fb95:	84 c0                	test   al,al
  69fb97:	74 38                	je     69fbd1
  69fb99:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fba0:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fba7:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  69fbaa:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  69fbad:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  69fbb0:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69fbb7:	41 89 c9             	mov    r9d,ecx
  69fbba:	41 89 d0             	mov    r8d,edx
  69fbbd:	89 c1                	mov    ecx,eax
  69fbbf:	ba 01 00 00 00       	mov    edx,0x1
  69fbc4:	be 02 00 00 00       	mov    esi,0x2
  69fbc9:	48 89 df             	mov    rdi,rbx
  69fbcc:	e8 4d a7 0c 00       	call   76a31e
  69fbd1:	83 45 b0 01          	add    DWORD PTR [rbp-0x50],0x1
  69fbd5:	83 45 b4 01          	add    DWORD PTR [rbp-0x4c],0x1
  69fbd9:	83 7d b0 2f          	cmp    DWORD PTR [rbp-0x50],0x2f
  69fbdd:	7f 0d                	jg     69fbec
  69fbdf:	83 7d b4 34          	cmp    DWORD PTR [rbp-0x4c],0x34
  69fbe3:	7f 07                	jg     69fbec
  69fbe5:	b8 01 00 00 00       	mov    eax,0x1
  69fbea:	eb 05                	jmp    69fbf1
  69fbec:	b8 00 00 00 00       	mov    eax,0x0
  69fbf1:	84 c0                	test   al,al
  69fbf3:	0f 85 61 fe ff ff    	jne    69fa5a
  69fbf9:	0f b6 85 f8 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x108]
  69fc00:	83 f0 01             	xor    eax,0x1
  69fc03:	84 c0                	test   al,al
  69fc05:	0f 84 e0 03 00 00    	je     69ffeb
  69fc0b:	c7 45 b0 35 00 00 00 	mov    DWORD PTR [rbp-0x50],0x35
  69fc12:	c7 45 b4 3a 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x3a
  69fc19:	e9 ad 03 00 00       	jmp    69ffcb
  69fc1e:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69fc24:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  69fc27:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69fc2e:	48 63 da             	movsxd rbx,edx
  69fc31:	48 63 d0             	movsxd rdx,eax
  69fc34:	48 89 d0             	mov    rax,rdx
  69fc37:	48 c1 e0 02          	shl    rax,0x2
  69fc3b:	48 01 d0             	add    rax,rdx
  69fc3e:	48 01 c0             	add    rax,rax
  69fc41:	48 01 d0             	add    rax,rdx
  69fc44:	48 c1 e0 03          	shl    rax,0x3
  69fc48:	48 01 d8             	add    rax,rbx
  69fc4b:	48 83 c0 24          	add    rax,0x24
  69fc4f:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  69fc53:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  69fc56:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69fc5c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  69fc5f:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69fc66:	48 63 da             	movsxd rbx,edx
  69fc69:	48 63 d0             	movsxd rdx,eax
  69fc6c:	48 89 d0             	mov    rax,rdx
  69fc6f:	48 c1 e0 02          	shl    rax,0x2
  69fc73:	48 01 d0             	add    rax,rdx
  69fc76:	48 01 c0             	add    rax,rax
  69fc79:	48 01 d0             	add    rax,rdx
  69fc7c:	48 c1 e0 03          	shl    rax,0x3
  69fc80:	48 01 d8             	add    rax,rbx
  69fc83:	48 83 c0 24          	add    rax,0x24
  69fc87:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  69fc8b:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  69fc8e:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  69fc92:	0f 84 2b 03 00 00    	je     69ffc3
  69fc98:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  69fc9c:	0f 8e 21 03 00 00    	jle    69ffc3
  69fca2:	81 7d cc ff ff 00 00 	cmp    DWORD PTR [rbp-0x34],0xffff
  69fca9:	7e 08                	jle    69fcb3
  69fcab:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  69fcae:	c1 e8 10             	shr    eax,0x10
  69fcb1:	eb 05                	jmp    69fcb8
  69fcb3:	b8 03 00 00 00       	mov    eax,0x3
  69fcb8:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  69fcbb:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  69fcbe:	25 ff ff 00 00       	and    eax,0xffff
  69fcc3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  69fcc6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  69fccd:	83 7d d4 0b          	cmp    DWORD PTR [rbp-0x2c],0xb
  69fcd1:	74 0a                	je     69fcdd
  69fcd3:	83 7d d4 0f          	cmp    DWORD PTR [rbp-0x2c],0xf
  69fcd7:	0f 85 d4 00 00 00    	jne    69fdb1
  69fcdd:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fce4:	48 05 a8 03 00 00    	add    rax,0x3a8
  69fcea:	b9 0c 00 00 00       	mov    ecx,0xc
  69fcef:	ba 00 00 00 00       	mov    edx,0x0
  69fcf4:	be 01 00 00 00       	mov    esi,0x1
  69fcf9:	48 89 c7             	mov    rdi,rax
  69fcfc:	e8 af 88 0c 00       	call   7685b0
  69fd01:	89 c2                	mov    edx,eax
  69fd03:	48 8b 05 be e7 7e 01 	mov    rax,QWORD PTR [rip+0x17ee7be]        # 1e8e4c8
  69fd0a:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  69fd11:	89 d6                	mov    esi,edx
  69fd13:	48 89 c7             	mov    rdi,rax
  69fd16:	e8 65 41 e5 ff       	call   4f3e80
  69fd1b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  69fd1f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  69fd24:	74 18                	je     69fd3e
  69fd26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69fd2a:	48 89 c7             	mov    rdi,rax
  69fd2d:	e8 54 d2 0a 00       	call   74cf86
  69fd32:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  69fd35:	75 07                	jne    69fd3e
  69fd37:	b8 01 00 00 00       	mov    eax,0x1
  69fd3c:	eb 05                	jmp    69fd43
  69fd3e:	b8 00 00 00 00       	mov    eax,0x0
  69fd43:	84 c0                	test   al,al
  69fd45:	74 48                	je     69fd8f
  69fd47:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69fd4b:	48 89 c7             	mov    rdi,rax
  69fd4e:	e8 6b d2 0a 00       	call   74cfbe
  69fd53:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  69fd56:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fd5d:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fd64:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69fd67:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  69fd6a:	41 b9 00 00 00 00    	mov    r9d,0x0
  69fd70:	41 89 d0             	mov    r8d,edx
  69fd73:	89 c1                	mov    ecx,eax
  69fd75:	ba 02 00 00 00       	mov    edx,0x2
  69fd7a:	be 01 00 00 00       	mov    esi,0x1
  69fd7f:	48 89 df             	mov    rdi,rbx
  69fd82:	e8 bb 62 0c 00       	call   766042
  69fd87:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  69fd8a:	e9 aa 00 00 00       	jmp    69fe39
  69fd8f:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69fd96:	74 0a                	je     69fda2
  69fd98:	b8 00 00 00 00       	mov    eax,0x0
  69fd9d:	e9 4f 02 00 00       	jmp    69fff1
  69fda2:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69fda9:	00 00 00
  69fdac:	e9 88 00 00 00       	jmp    69fe39
  69fdb1:	83 7d d4 11          	cmp    DWORD PTR [rbp-0x2c],0x11
  69fdb5:	75 4e                	jne    69fe05
  69fdb7:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fdbe:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69fdc1:	41 b9 01 00 00 00    	mov    r9d,0x1
  69fdc7:	41 89 d0             	mov    r8d,edx
  69fdca:	48 8d 0d ef 41 d1 00 	lea    rcx,[rip+0xd141ef]        # 13b3fc0
  69fdd1:	48 8d 15 00 42 d1 00 	lea    rdx,[rip+0xd14200]        # 13b3fd8
  69fdd8:	48 89 c6             	mov    rsi,rax
  69fddb:	48 8b 05 06 cc 7e 01 	mov    rax,QWORD PTR [rip+0x17ecc06]        # 1e8c9e8
  69fde2:	48 89 c7             	mov    rdi,rax
  69fde5:	e8 9c 1e e1 ff       	call   4b1c86
  69fdea:	85 c0                	test   eax,eax
  69fdec:	0f 95 c0             	setne  al
  69fdef:	84 c0                	test   al,al
  69fdf1:	74 46                	je     69fe39
  69fdf3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  69fdfa:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  69fe00:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  69fe03:	eb 34                	jmp    69fe39
  69fe05:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fe0c:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fe13:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69fe16:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  69fe19:	41 b9 00 00 00 00    	mov    r9d,0x0
  69fe1f:	41 89 d0             	mov    r8d,edx
  69fe22:	89 c1                	mov    ecx,eax
  69fe24:	ba 02 00 00 00       	mov    edx,0x2
  69fe29:	be 02 00 00 00       	mov    esi,0x2
  69fe2e:	48 89 df             	mov    rdi,rbx
  69fe31:	e8 0c 62 0c 00       	call   766042
  69fe36:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  69fe39:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  69fe3c:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  69fe3f:	0f 8d cf 00 00 00    	jge    69ff14
  69fe45:	80 bd fc fe ff ff 00 	cmp    BYTE PTR [rbp-0x104],0x0
  69fe4c:	74 0a                	je     69fe58
  69fe4e:	b8 00 00 00 00       	mov    eax,0x0
  69fe53:	e9 99 01 00 00       	jmp    69fff1
  69fe58:	83 7d d4 11          	cmp    DWORD PTR [rbp-0x2c],0x11
  69fe5c:	75 5d                	jne    69febb
  69fe5e:	48 8d 3d 73 41 d1 00 	lea    rdi,[rip+0xd14173]        # 13b3fd8
  69fe65:	e8 a1 69 8b 00       	call   f5680b
  69fe6a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  69fe6d:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  69fe71:	0f 8e 8e 00 00 00    	jle    69ff05
  69fe77:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fe7e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  69fe81:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  69fe84:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  69fe88:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  69fe8b:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  69fe8e:	4c 8d 0d 5b 41 d1 00 	lea    r9,[rip+0xd1415b]        # 13b3ff0
  69fe95:	41 b8 01 00 00 00    	mov    r8d,0x1
  69fe9b:	48 8d 0d 51 41 d1 00 	lea    rcx,[rip+0xd14151]        # 13b3ff3
  69fea2:	48 89 c6             	mov    rsi,rax
  69fea5:	48 8b 05 3c cb 7e 01 	mov    rax,QWORD PTR [rip+0x17ecb3c]        # 1e8c9e8
  69feac:	48 89 c7             	mov    rdi,rax
  69feaf:	b8 00 00 00 00       	mov    eax,0x0
  69feb4:	e8 81 23 e1 ff       	call   4b223a
  69feb9:	eb 4a                	jmp    69ff05
  69febb:	83 7d d4 0b          	cmp    DWORD PTR [rbp-0x2c],0xb
  69febf:	74 44                	je     69ff05
  69fec1:	83 7d d4 0f          	cmp    DWORD PTR [rbp-0x2c],0xf
  69fec5:	74 3e                	je     69ff05
  69fec7:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  69fecb:	7e 38                	jle    69ff05
  69fecd:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69fed4:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69fedb:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  69fede:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69fee1:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  69fee4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69feeb:	41 89 c9             	mov    r9d,ecx
  69feee:	41 89 d0             	mov    r8d,edx
  69fef1:	89 c1                	mov    ecx,eax
  69fef3:	ba 02 00 00 00       	mov    edx,0x2
  69fef8:	be 02 00 00 00       	mov    esi,0x2
  69fefd:	48 89 df             	mov    rdi,rbx
  69ff00:	e8 19 a4 0c 00       	call   76a31e
  69ff05:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  69ff0c:	00 00 00
  69ff0f:	e9 af 00 00 00       	jmp    69ffc3
  69ff14:	0f b6 85 fc fe ff ff 	movzx  eax,BYTE PTR [rbp-0x104]
  69ff1b:	83 f0 01             	xor    eax,0x1
  69ff1e:	84 c0                	test   al,al
  69ff20:	0f 84 9d 00 00 00    	je     69ffc3
  69ff26:	83 7d d4 11          	cmp    DWORD PTR [rbp-0x2c],0x11
  69ff2a:	75 53                	jne    69ff7f
  69ff2c:	48 8d 3d a5 40 d1 00 	lea    rdi,[rip+0xd140a5]        # 13b3fd8
  69ff33:	e8 d3 68 8b 00       	call   f5680b
  69ff38:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  69ff3b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ff42:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  69ff45:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  69ff48:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  69ff4c:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  69ff4f:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  69ff52:	4c 8d 0d 97 40 d1 00 	lea    r9,[rip+0xd14097]        # 13b3ff0
  69ff59:	41 b8 01 00 00 00    	mov    r8d,0x1
  69ff5f:	48 8d 0d 8d 40 d1 00 	lea    rcx,[rip+0xd1408d]        # 13b3ff3
  69ff66:	48 89 c6             	mov    rsi,rax
  69ff69:	48 8b 05 78 ca 7e 01 	mov    rax,QWORD PTR [rip+0x17eca78]        # 1e8c9e8
  69ff70:	48 89 c7             	mov    rdi,rax
  69ff73:	b8 00 00 00 00       	mov    eax,0x0
  69ff78:	e8 bd 22 e1 ff       	call   4b223a
  69ff7d:	eb 44                	jmp    69ffc3
  69ff7f:	83 7d d4 0b          	cmp    DWORD PTR [rbp-0x2c],0xb
  69ff83:	74 3e                	je     69ffc3
  69ff85:	83 7d d4 0f          	cmp    DWORD PTR [rbp-0x2c],0xf
  69ff89:	74 38                	je     69ffc3
  69ff8b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ff92:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  69ff99:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  69ff9c:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69ff9f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  69ffa2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69ffa9:	41 89 c9             	mov    r9d,ecx
  69ffac:	41 89 d0             	mov    r8d,edx
  69ffaf:	89 c1                	mov    ecx,eax
  69ffb1:	ba 02 00 00 00       	mov    edx,0x2
  69ffb6:	be 02 00 00 00       	mov    esi,0x2
  69ffbb:	48 89 df             	mov    rdi,rbx
  69ffbe:	e8 5b a3 0c 00       	call   76a31e
  69ffc3:	83 45 b0 01          	add    DWORD PTR [rbp-0x50],0x1
  69ffc7:	83 45 b4 01          	add    DWORD PTR [rbp-0x4c],0x1
  69ffcb:	83 7d b0 39          	cmp    DWORD PTR [rbp-0x50],0x39
  69ffcf:	7f 0d                	jg     69ffde
  69ffd1:	83 7d b4 3e          	cmp    DWORD PTR [rbp-0x4c],0x3e
  69ffd5:	7f 07                	jg     69ffde
  69ffd7:	b8 01 00 00 00       	mov    eax,0x1
  69ffdc:	eb 05                	jmp    69ffe3
  69ffde:	b8 00 00 00 00       	mov    eax,0x0
  69ffe3:	84 c0                	test   al,al
  69ffe5:	0f 85 33 fc ff ff    	jne    69fc1e
  69ffeb:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  69fff1:	48 81 c4 38 01 00 00 	add    rsp,0x138
  69fff8:	5b                   	pop    rbx
  69fff9:	c9                   	leave
  69fffa:	c3                   	ret
