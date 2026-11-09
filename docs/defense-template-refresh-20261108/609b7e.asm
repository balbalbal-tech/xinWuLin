
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

0000000000609b7e <.data+0x209b7e>:
  609b7e:	55                   	push   rbp
  609b7f:	48 89 e5             	mov    rbp,rsp
  609b82:	53                   	push   rbx
  609b83:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  609b8a:	48 89 bd 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdi
  609b91:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609b98:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609b9f:	48 89 c7             	mov    rdi,rax
  609ba2:	e8 ed 5f ff ff       	call   0x5ffb94
  609ba7:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  609bab:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  609bb2:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  609bb9:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  609bc0:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  609bc7:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  609bce:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609bd5:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609bdc:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  609be2:	83 f8 05             	cmp    eax,0x5
  609be5:	0f 84 53 02 00 00    	je     0x609e3e
  609beb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609bf2:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609bf9:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  609c00:	0f bf d0             	movsx  edx,ax
  609c03:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c0a:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  609c0d:	01 c2                	add    edx,eax
  609c0f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c16:	89 50 6c             	mov    DWORD PTR [rax+0x6c],edx
  609c19:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c20:	8b 50 6c             	mov    edx,DWORD PTR [rax+0x6c]
  609c23:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c2a:	8b 80 ec 01 00 00    	mov    eax,DWORD PTR [rax+0x1ec]
  609c30:	83 c0 64             	add    eax,0x64
  609c33:	89 d1                	mov    ecx,edx
  609c35:	0f af c8             	imul   ecx,eax
  609c38:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  609c3d:	89 c8                	mov    eax,ecx
  609c3f:	f7 ea                	imul   edx
  609c41:	c1 fa 05             	sar    edx,0x5
  609c44:	89 c8                	mov    eax,ecx
  609c46:	c1 f8 1f             	sar    eax,0x1f
  609c49:	29 c2                	sub    edx,eax
  609c4b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c52:	89 50 6c             	mov    DWORD PTR [rax+0x6c],edx
  609c55:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c5c:	8b 40 6c             	mov    eax,DWORD PTR [rax+0x6c]
  609c5f:	85 c0                	test   eax,eax
  609c61:	79 0e                	jns    0x609c71
  609c63:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c6a:	c7 40 6c 00 00 00 00 	mov    DWORD PTR [rax+0x6c],0x0
  609c71:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c78:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609c7f:	8b 90 1c 18 00 00    	mov    edx,DWORD PTR [rax+0x181c]
  609c85:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c8c:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  609c8f:	01 c2                	add    edx,eax
  609c91:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609c98:	89 50 68             	mov    DWORD PTR [rax+0x68],edx
  609c9b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609ca2:	8b 50 68             	mov    edx,DWORD PTR [rax+0x68]
  609ca5:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609cac:	8b 80 e8 01 00 00    	mov    eax,DWORD PTR [rax+0x1e8]
  609cb2:	83 c0 64             	add    eax,0x64
  609cb5:	89 d1                	mov    ecx,edx
  609cb7:	0f af c8             	imul   ecx,eax
  609cba:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  609cbf:	89 c8                	mov    eax,ecx
  609cc1:	f7 ea                	imul   edx
  609cc3:	c1 fa 05             	sar    edx,0x5
  609cc6:	89 c8                	mov    eax,ecx
  609cc8:	c1 f8 1f             	sar    eax,0x1f
  609ccb:	29 c2                	sub    edx,eax
  609ccd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609cd4:	89 50 68             	mov    DWORD PTR [rax+0x68],edx
  609cd7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609cde:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  609ce1:	85 c0                	test   eax,eax
  609ce3:	79 0e                	jns    0x609cf3
  609ce5:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609cec:	c7 40 68 00 00 00 00 	mov    DWORD PTR [rax+0x68],0x0
  609cf3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609cfa:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609d01:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  609d08:	98                   	cwde
  609d09:	89 c2                	mov    edx,eax
  609d0b:	c1 fa 08             	sar    edx,0x8
  609d0e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d15:	8b 80 dc 01 00 00    	mov    eax,DWORD PTR [rax+0x1dc]
  609d1b:	01 c2                	add    edx,eax
  609d1d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d24:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  609d2a:	c1 f8 06             	sar    eax,0x6
  609d2d:	83 f8 03             	cmp    eax,0x3
  609d30:	75 0f                	jne    0x609d41
  609d32:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d39:	8b 80 c0 02 00 00    	mov    eax,DWORD PTR [rax+0x2c0]
  609d3f:	eb 05                	jmp    0x609d46
  609d41:	b8 00 00 00 00       	mov    eax,0x0
  609d46:	29 c2                	sub    edx,eax
  609d48:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d4f:	89 90 78 02 00 00    	mov    DWORD PTR [rax+0x278],edx
  609d55:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d5c:	8b 90 78 02 00 00    	mov    edx,DWORD PTR [rax+0x278]
  609d62:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d69:	8b 80 e4 01 00 00    	mov    eax,DWORD PTR [rax+0x1e4]
  609d6f:	83 c0 64             	add    eax,0x64
  609d72:	89 d1                	mov    ecx,edx
  609d74:	0f af c8             	imul   ecx,eax
  609d77:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  609d7c:	89 c8                	mov    eax,ecx
  609d7e:	f7 ea                	imul   edx
  609d80:	c1 fa 05             	sar    edx,0x5
  609d83:	89 c8                	mov    eax,ecx
  609d85:	c1 f8 1f             	sar    eax,0x1f
  609d88:	29 c2                	sub    edx,eax
  609d8a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d91:	89 90 78 02 00 00    	mov    DWORD PTR [rax+0x278],edx
  609d97:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609d9e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  609da5:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  609dac:	98                   	cwde
  609dad:	0f b6 d0             	movzx  edx,al
  609db0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609db7:	8b 80 d8 01 00 00    	mov    eax,DWORD PTR [rax+0x1d8]
  609dbd:	01 c2                	add    edx,eax
  609dbf:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609dc6:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  609dcc:	c1 f8 06             	sar    eax,0x6
  609dcf:	83 f8 03             	cmp    eax,0x3
  609dd2:	75 0f                	jne    0x609de3
  609dd4:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609ddb:	8b 80 c0 02 00 00    	mov    eax,DWORD PTR [rax+0x2c0]
  609de1:	eb 05                	jmp    0x609de8
  609de3:	b8 00 00 00 00       	mov    eax,0x0
  609de8:	29 c2                	sub    edx,eax
  609dea:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609df1:	89 90 74 02 00 00    	mov    DWORD PTR [rax+0x274],edx
  609df7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609dfe:	8b 90 74 02 00 00    	mov    edx,DWORD PTR [rax+0x274]
  609e04:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609e0b:	8b 80 e0 01 00 00    	mov    eax,DWORD PTR [rax+0x1e0]
  609e11:	83 c0 64             	add    eax,0x64
  609e14:	89 d1                	mov    ecx,edx
  609e16:	0f af c8             	imul   ecx,eax
  609e19:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  609e1e:	89 c8                	mov    eax,ecx
  609e20:	f7 ea                	imul   edx
  609e22:	c1 fa 05             	sar    edx,0x5
  609e25:	89 c8                	mov    eax,ecx
  609e27:	c1 f8 1f             	sar    eax,0x1f
  609e2a:	29 c2                	sub    edx,eax
  609e2c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  609e33:	89 90 74 02 00 00    	mov    DWORD PTR [rax+0x274],edx
  609e39:	e9 90 08 00 00       	jmp    0x60a6ce
  609e3e:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  609e43:	0f 84 60 02 00 00    	je     0x60a0a9
  609e49:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  609e50:	c7 45 80 01 00 00 00 	mov    DWORD PTR [rbp-0x80],0x1
  609e57:	c7 45 84 03 00 00 00 	mov    DWORD PTR [rbp-0x7c],0x3
  609e5e:	c7 45 88 00 00 00 00 	mov    DWORD PTR [rbp-0x78],0x0
  609e65:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  609e6c:	e9 8d 00 00 00       	jmp    0x609efe
  609e71:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  609e74:	48 98                	cdqe
  609e76:	8b 44 85 80          	mov    eax,DWORD PTR [rbp+rax*4-0x80]
  609e7a:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  609e7d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609e81:	48 8d 90 a8 03 00 00 	lea    rdx,[rax+0x3a8]
  609e88:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  609e8b:	89 c6                	mov    esi,eax
  609e8d:	48 89 d7             	mov    rdi,rdx
  609e90:	e8 e7 fa 15 00       	call   0x76997c
  609e95:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  609e98:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  609e9c:	7e 5c                	jle    0x609efa
  609e9e:	48 8b 05 23 46 88 01 	mov    rax,QWORD PTR [rip+0x1884623]        # 0x1e8e4c8
  609ea5:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  609eac:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  609eaf:	89 d6                	mov    esi,edx
  609eb1:	48 89 c7             	mov    rdi,rax
  609eb4:	e8 c7 9f ee ff       	call   0x4f3e80
  609eb9:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  609ebd:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  609ec2:	74 36                	je     0x609efa
  609ec4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609ec8:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  609ecf:	66 85 c0             	test   ax,ax
  609ed2:	74 26                	je     0x609efa
  609ed4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609ed8:	0f b6 80 81 05 00 00 	movzx  eax,BYTE PTR [rax+0x581]
  609edf:	84 c0                	test   al,al
  609ee1:	74 17                	je     0x609efa
  609ee3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609ee7:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  609eea:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  609eed:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  609ef1:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  609ef7:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  609efa:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  609efe:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  609f01:	83 f8 02             	cmp    eax,0x2
  609f04:	0f 96 c0             	setbe  al
  609f07:	84 c0                	test   al,al
  609f09:	0f 85 62 ff ff ff    	jne    0x609e71
  609f0f:	c7 45 d4 11 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x11
  609f16:	e9 81 00 00 00       	jmp    0x609f9c
  609f1b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609f1f:	48 8d 90 a8 03 00 00 	lea    rdx,[rax+0x3a8]
  609f26:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  609f29:	89 c6                	mov    esi,eax
  609f2b:	48 89 d7             	mov    rdi,rdx
  609f2e:	e8 49 fa 15 00       	call   0x76997c
  609f33:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  609f36:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  609f3a:	7e 5c                	jle    0x609f98
  609f3c:	48 8b 05 85 45 88 01 	mov    rax,QWORD PTR [rip+0x1884585]        # 0x1e8e4c8
  609f43:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  609f4a:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  609f4d:	89 d6                	mov    esi,edx
  609f4f:	48 89 c7             	mov    rdi,rax
  609f52:	e8 29 9f ee ff       	call   0x4f3e80
  609f57:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  609f5b:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  609f60:	74 36                	je     0x609f98
  609f62:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  609f66:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  609f6d:	66 85 c0             	test   ax,ax
  609f70:	74 26                	je     0x609f98
  609f72:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  609f76:	0f b6 80 81 05 00 00 	movzx  eax,BYTE PTR [rax+0x581]
  609f7d:	84 c0                	test   al,al
  609f7f:	74 17                	je     0x609f98
  609f81:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  609f85:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  609f88:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  609f8b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  609f8f:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  609f95:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  609f98:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  609f9c:	83 7d d4 13          	cmp    DWORD PTR [rbp-0x2c],0x13
  609fa0:	0f 9e c0             	setle  al
  609fa3:	84 c0                	test   al,al
  609fa5:	0f 85 70 ff ff ff    	jne    0x609f1b
  609fab:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  609faf:	48 05 a8 03 00 00    	add    rax,0x3a8
  609fb5:	be 0a 00 00 00       	mov    esi,0xa
  609fba:	48 89 c7             	mov    rdi,rax
  609fbd:	e8 ba f9 15 00       	call   0x76997c
  609fc2:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  609fc5:	83 7d b8 00          	cmp    DWORD PTR [rbp-0x48],0x0
  609fc9:	0f 8e da 00 00 00    	jle    0x60a0a9
  609fcf:	48 8b 05 f2 44 88 01 	mov    rax,QWORD PTR [rip+0x18844f2]        # 0x1e8e4c8
  609fd6:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  609fdd:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  609fe0:	89 d6                	mov    esi,edx
  609fe2:	48 89 c7             	mov    rdi,rax
  609fe5:	e8 96 9e ee ff       	call   0x4f3e80
  609fea:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  609fee:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  609ff3:	0f 84 b0 00 00 00    	je     0x60a0a9
  609ff9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  609ffd:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  60a004:	66 85 c0             	test   ax,ax
  60a007:	0f 84 9c 00 00 00    	je     0x60a0a9
  60a00d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60a011:	0f b6 80 81 05 00 00 	movzx  eax,BYTE PTR [rax+0x581]
  60a018:	84 c0                	test   al,al
  60a01a:	0f 84 89 00 00 00    	je     0x60a0a9
  60a020:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60a024:	48 89 c7             	mov    rdi,rax
  60a027:	e8 f2 85 ee ff       	call   0x4f261e
  60a02c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60a02f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a036:	8b 98 d8 04 00 00    	mov    ebx,DWORD PTR [rax+0x4d8]
  60a03c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a043:	8b 80 dc 04 00 00    	mov    eax,DWORD PTR [rax+0x4dc]
  60a049:	89 c1                	mov    ecx,eax
  60a04b:	0f af 4d ec          	imul   ecx,DWORD PTR [rbp-0x14]
  60a04f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a054:	89 c8                	mov    eax,ecx
  60a056:	f7 ea                	imul   edx
  60a058:	c1 fa 05             	sar    edx,0x5
  60a05b:	89 c8                	mov    eax,ecx
  60a05d:	c1 f8 1f             	sar    eax,0x1f
  60a060:	89 d1                	mov    ecx,edx
  60a062:	29 c1                	sub    ecx,eax
  60a064:	89 c8                	mov    eax,ecx
  60a066:	8d 04 03             	lea    eax,[rbx+rax*1]
  60a069:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  60a06c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a073:	8b 98 d8 04 00 00    	mov    ebx,DWORD PTR [rax+0x4d8]
  60a079:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a080:	8b 80 dc 04 00 00    	mov    eax,DWORD PTR [rax+0x4dc]
  60a086:	89 c1                	mov    ecx,eax
  60a088:	0f af 4d ec          	imul   ecx,DWORD PTR [rbp-0x14]
  60a08c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a091:	89 c8                	mov    eax,ecx
  60a093:	f7 ea                	imul   edx
  60a095:	c1 fa 05             	sar    edx,0x5
  60a098:	89 c8                	mov    eax,ecx
  60a09a:	c1 f8 1f             	sar    eax,0x1f
  60a09d:	89 d1                	mov    ecx,edx
  60a09f:	29 c1                	sub    ecx,eax
  60a0a1:	89 c8                	mov    eax,ecx
  60a0a3:	8d 04 03             	lea    eax,[rbx+rax*1]
  60a0a6:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  60a0a9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a0b0:	8b 80 74 05 00 00    	mov    eax,DWORD PTR [rax+0x574]
  60a0b6:	85 c0                	test   eax,eax
  60a0b8:	7e 20                	jle    0x60a0da
  60a0ba:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a0c1:	8b 80 74 05 00 00    	mov    eax,DWORD PTR [rax+0x574]
  60a0c7:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  60a0ca:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a0d1:	8b 80 74 05 00 00    	mov    eax,DWORD PTR [rax+0x574]
  60a0d7:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  60a0da:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a0e1:	8b 80 78 05 00 00    	mov    eax,DWORD PTR [rax+0x578]
  60a0e7:	85 c0                	test   eax,eax
  60a0e9:	7e 20                	jle    0x60a10b
  60a0eb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a0f2:	8b 80 78 05 00 00    	mov    eax,DWORD PTR [rax+0x578]
  60a0f8:	29 45 b0             	sub    DWORD PTR [rbp-0x50],eax
  60a0fb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a102:	8b 80 78 05 00 00    	mov    eax,DWORD PTR [rax+0x578]
  60a108:	29 45 a8             	sub    DWORD PTR [rbp-0x58],eax
  60a10b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a112:	8b 80 bc 06 00 00    	mov    eax,DWORD PTR [rax+0x6bc]
  60a118:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  60a11b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a122:	8b 80 c0 06 00 00    	mov    eax,DWORD PTR [rax+0x6c0]
  60a128:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  60a12b:	b8 00 00 00 00       	mov    eax,0x0
  60a130:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  60a134:	0f 49 45 a8          	cmovns eax,DWORD PTR [rbp-0x58]
  60a138:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  60a13b:	b8 00 00 00 00       	mov    eax,0x0
  60a140:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  60a144:	0f 49 45 b0          	cmovns eax,DWORD PTR [rbp-0x50]
  60a148:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  60a14b:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  60a14e:	89 c7                	mov    edi,eax
  60a150:	e8 a4 f9 ff ff       	call   0x609af9
  60a155:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  60a158:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  60a15b:	89 c7                	mov    edi,eax
  60a15d:	e8 97 f9 ff ff       	call   0x609af9
  60a162:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  60a165:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a16c:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  60a16f:	83 f8 31             	cmp    eax,0x31
  60a172:	7f 3e                	jg     0x60a1b2
  60a174:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a17b:	8b 50 54             	mov    edx,DWORD PTR [rax+0x54]
  60a17e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a185:	8b 80 4c 01 00 00    	mov    eax,DWORD PTR [rax+0x14c]
  60a18b:	83 c0 64             	add    eax,0x64
  60a18e:	89 d1                	mov    ecx,edx
  60a190:	0f af c8             	imul   ecx,eax
  60a193:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a198:	89 c8                	mov    eax,ecx
  60a19a:	f7 ea                	imul   edx
  60a19c:	c1 fa 06             	sar    edx,0x6
  60a19f:	89 c8                	mov    eax,ecx
  60a1a1:	c1 f8 1f             	sar    eax,0x1f
  60a1a4:	89 d1                	mov    ecx,edx
  60a1a6:	29 c1                	sub    ecx,eax
  60a1a8:	89 c8                	mov    eax,ecx
  60a1aa:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  60a1ad:	e9 b5 00 00 00       	jmp    0x60a267
  60a1b2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a1b9:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  60a1bc:	3d 95 00 00 00       	cmp    eax,0x95
  60a1c1:	7f 4c                	jg     0x60a20f
  60a1c3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a1ca:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  60a1cd:	83 e8 32             	sub    eax,0x32
  60a1d0:	8d 50 03             	lea    edx,[rax+0x3]
  60a1d3:	85 c0                	test   eax,eax
  60a1d5:	0f 48 c2             	cmovs  eax,edx
  60a1d8:	c1 f8 02             	sar    eax,0x2
  60a1db:	8d 50 19             	lea    edx,[rax+0x19]
  60a1de:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a1e5:	8b 80 4c 01 00 00    	mov    eax,DWORD PTR [rax+0x14c]
  60a1eb:	83 c0 64             	add    eax,0x64
  60a1ee:	89 d1                	mov    ecx,edx
  60a1f0:	0f af c8             	imul   ecx,eax
  60a1f3:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a1f8:	89 c8                	mov    eax,ecx
  60a1fa:	f7 ea                	imul   edx
  60a1fc:	c1 fa 05             	sar    edx,0x5
  60a1ff:	89 c8                	mov    eax,ecx
  60a201:	c1 f8 1f             	sar    eax,0x1f
  60a204:	89 d1                	mov    ecx,edx
  60a206:	29 c1                	sub    ecx,eax
  60a208:	89 c8                	mov    eax,ecx
  60a20a:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  60a20d:	eb 58                	jmp    0x60a267
  60a20f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a216:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  60a219:	8d 88 6a ff ff ff    	lea    ecx,[rax-0x96]
  60a21f:	ba 67 66 66 66       	mov    edx,0x66666667
  60a224:	89 c8                	mov    eax,ecx
  60a226:	f7 ea                	imul   edx
  60a228:	d1 fa                	sar    edx,1
  60a22a:	89 c8                	mov    eax,ecx
  60a22c:	c1 f8 1f             	sar    eax,0x1f
  60a22f:	89 d1                	mov    ecx,edx
  60a231:	29 c1                	sub    ecx,eax
  60a233:	89 c8                	mov    eax,ecx
  60a235:	8d 50 32             	lea    edx,[rax+0x32]
  60a238:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a23f:	8b 80 4c 01 00 00    	mov    eax,DWORD PTR [rax+0x14c]
  60a245:	83 c0 64             	add    eax,0x64
  60a248:	89 d1                	mov    ecx,edx
  60a24a:	0f af c8             	imul   ecx,eax
  60a24d:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a252:	89 c8                	mov    eax,ecx
  60a254:	f7 ea                	imul   edx
  60a256:	c1 fa 05             	sar    edx,0x5
  60a259:	89 c8                	mov    eax,ecx
  60a25b:	c1 f8 1f             	sar    eax,0x1f
  60a25e:	89 d1                	mov    ecx,edx
  60a260:	29 c1                	sub    ecx,eax
  60a262:	89 c8                	mov    eax,ecx
  60a264:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  60a267:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a26e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a275:	0f b6 80 d4 00 00 00 	movzx  eax,BYTE PTR [rax+0xd4]
  60a27c:	84 c0                	test   al,al
  60a27e:	75 03                	jne    0x60a283
  60a280:	d1 7d a4             	sar    DWORD PTR [rbp-0x5c],1
  60a283:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a28a:	8b 80 20 06 00 00    	mov    eax,DWORD PTR [rax+0x620]
  60a290:	85 c0                	test   eax,eax
  60a292:	74 59                	je     0x60a2ed
  60a294:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a29b:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  60a29e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a2a5:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  60a2a8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a2af:	8b 80 20 06 00 00    	mov    eax,DWORD PTR [rax+0x620]
  60a2b5:	c1 e8 10             	shr    eax,0x10
  60a2b8:	89 d1                	mov    ecx,edx
  60a2ba:	0f af c8             	imul   ecx,eax
  60a2bd:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a2c2:	89 c8                	mov    eax,ecx
  60a2c4:	f7 ea                	imul   edx
  60a2c6:	c1 fa 05             	sar    edx,0x5
  60a2c9:	89 c8                	mov    eax,ecx
  60a2cb:	c1 f8 1f             	sar    eax,0x1f
  60a2ce:	89 d1                	mov    ecx,edx
  60a2d0:	29 c1                	sub    ecx,eax
  60a2d2:	89 c8                	mov    eax,ecx
  60a2d4:	39 c3                	cmp    ebx,eax
  60a2d6:	7d 15                	jge    0x60a2ed
  60a2d8:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a2df:	8b 80 20 06 00 00    	mov    eax,DWORD PTR [rax+0x620]
  60a2e5:	25 ff ff 00 00       	and    eax,0xffff
  60a2ea:	01 45 a8             	add    DWORD PTR [rbp-0x58],eax
  60a2ed:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a2f4:	8b 80 ec 01 00 00    	mov    eax,DWORD PTR [rax+0x1ec]
  60a2fa:	83 c0 64             	add    eax,0x64
  60a2fd:	89 c1                	mov    ecx,eax
  60a2ff:	0f af 4d a4          	imul   ecx,DWORD PTR [rbp-0x5c]
  60a303:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a308:	89 c8                	mov    eax,ecx
  60a30a:	f7 ea                	imul   edx
  60a30c:	c1 fa 05             	sar    edx,0x5
  60a30f:	89 c8                	mov    eax,ecx
  60a311:	c1 f8 1f             	sar    eax,0x1f
  60a314:	29 c2                	sub    edx,eax
  60a316:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a31d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  60a320:	8d 04 02             	lea    eax,[rdx+rax*1]
  60a323:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  60a326:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a32d:	8b 80 e4 01 00 00    	mov    eax,DWORD PTR [rax+0x1e4]
  60a333:	83 c0 64             	add    eax,0x64
  60a336:	89 c1                	mov    ecx,eax
  60a338:	0f af 4d a8          	imul   ecx,DWORD PTR [rbp-0x58]
  60a33c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a341:	89 c8                	mov    eax,ecx
  60a343:	f7 ea                	imul   edx
  60a345:	c1 fa 05             	sar    edx,0x5
  60a348:	89 c8                	mov    eax,ecx
  60a34a:	c1 f8 1f             	sar    eax,0x1f
  60a34d:	29 c2                	sub    edx,eax
  60a34f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a356:	8b 80 dc 01 00 00    	mov    eax,DWORD PTR [rax+0x1dc]
  60a35c:	01 c2                	add    edx,eax
  60a35e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a365:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  60a36b:	c1 f8 06             	sar    eax,0x6
  60a36e:	83 f8 03             	cmp    eax,0x3
  60a371:	75 0f                	jne    0x60a382
  60a373:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a37a:	8b 80 c0 02 00 00    	mov    eax,DWORD PTR [rax+0x2c0]
  60a380:	eb 05                	jmp    0x60a387
  60a382:	b8 00 00 00 00       	mov    eax,0x0
  60a387:	89 d1                	mov    ecx,edx
  60a389:	29 c1                	sub    ecx,eax
  60a38b:	89 c8                	mov    eax,ecx
  60a38d:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  60a390:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a397:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  60a39a:	83 f8 31             	cmp    eax,0x31
  60a39d:	7f 4a                	jg     0x60a3e9
  60a39f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a3a6:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  60a3a9:	89 c2                	mov    edx,eax
  60a3ab:	c1 ea 1f             	shr    edx,0x1f
  60a3ae:	8d 04 02             	lea    eax,[rdx+rax*1]
  60a3b1:	d1 f8                	sar    eax,1
  60a3b3:	89 c2                	mov    edx,eax
  60a3b5:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a3bc:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a3c2:	83 c0 64             	add    eax,0x64
  60a3c5:	89 d1                	mov    ecx,edx
  60a3c7:	0f af c8             	imul   ecx,eax
  60a3ca:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a3cf:	89 c8                	mov    eax,ecx
  60a3d1:	f7 ea                	imul   edx
  60a3d3:	c1 fa 05             	sar    edx,0x5
  60a3d6:	89 c8                	mov    eax,ecx
  60a3d8:	c1 f8 1f             	sar    eax,0x1f
  60a3db:	89 d1                	mov    ecx,edx
  60a3dd:	29 c1                	sub    ecx,eax
  60a3df:	89 c8                	mov    eax,ecx
  60a3e1:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60a3e4:	e9 b5 00 00 00       	jmp    0x60a49e
  60a3e9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a3f0:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  60a3f3:	3d 95 00 00 00       	cmp    eax,0x95
  60a3f8:	7f 4c                	jg     0x60a446
  60a3fa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a401:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  60a404:	83 e8 32             	sub    eax,0x32
  60a407:	8d 50 03             	lea    edx,[rax+0x3]
  60a40a:	85 c0                	test   eax,eax
  60a40c:	0f 48 c2             	cmovs  eax,edx
  60a40f:	c1 f8 02             	sar    eax,0x2
  60a412:	8d 50 19             	lea    edx,[rax+0x19]
  60a415:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a41c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a422:	83 c0 64             	add    eax,0x64
  60a425:	89 d1                	mov    ecx,edx
  60a427:	0f af c8             	imul   ecx,eax
  60a42a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a42f:	89 c8                	mov    eax,ecx
  60a431:	f7 ea                	imul   edx
  60a433:	c1 fa 05             	sar    edx,0x5
  60a436:	89 c8                	mov    eax,ecx
  60a438:	c1 f8 1f             	sar    eax,0x1f
  60a43b:	89 d1                	mov    ecx,edx
  60a43d:	29 c1                	sub    ecx,eax
  60a43f:	89 c8                	mov    eax,ecx
  60a441:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60a444:	eb 58                	jmp    0x60a49e
  60a446:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a44d:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  60a450:	8d 88 6a ff ff ff    	lea    ecx,[rax-0x96]
  60a456:	ba 67 66 66 66       	mov    edx,0x66666667
  60a45b:	89 c8                	mov    eax,ecx
  60a45d:	f7 ea                	imul   edx
  60a45f:	d1 fa                	sar    edx,1
  60a461:	89 c8                	mov    eax,ecx
  60a463:	c1 f8 1f             	sar    eax,0x1f
  60a466:	89 d1                	mov    ecx,edx
  60a468:	29 c1                	sub    ecx,eax
  60a46a:	89 c8                	mov    eax,ecx
  60a46c:	8d 50 32             	lea    edx,[rax+0x32]
  60a46f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a476:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  60a47c:	83 c0 64             	add    eax,0x64
  60a47f:	89 d1                	mov    ecx,edx
  60a481:	0f af c8             	imul   ecx,eax
  60a484:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a489:	89 c8                	mov    eax,ecx
  60a48b:	f7 ea                	imul   edx
  60a48d:	c1 fa 05             	sar    edx,0x5
  60a490:	89 c8                	mov    eax,ecx
  60a492:	c1 f8 1f             	sar    eax,0x1f
  60a495:	89 d1                	mov    ecx,edx
  60a497:	29 c1                	sub    ecx,eax
  60a499:	89 c8                	mov    eax,ecx
  60a49b:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60a49e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a4a5:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a4ac:	0f b6 80 d4 00 00 00 	movzx  eax,BYTE PTR [rax+0xd4]
  60a4b3:	84 c0                	test   al,al
  60a4b5:	75 03                	jne    0x60a4ba
  60a4b7:	d1 7d ac             	sar    DWORD PTR [rbp-0x54],1
  60a4ba:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a4c1:	8b 80 24 06 00 00    	mov    eax,DWORD PTR [rax+0x624]
  60a4c7:	85 c0                	test   eax,eax
  60a4c9:	74 59                	je     0x60a524
  60a4cb:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a4d2:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  60a4d5:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a4dc:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  60a4df:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a4e6:	8b 80 24 06 00 00    	mov    eax,DWORD PTR [rax+0x624]
  60a4ec:	c1 e8 10             	shr    eax,0x10
  60a4ef:	89 d1                	mov    ecx,edx
  60a4f1:	0f af c8             	imul   ecx,eax
  60a4f4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a4f9:	89 c8                	mov    eax,ecx
  60a4fb:	f7 ea                	imul   edx
  60a4fd:	c1 fa 05             	sar    edx,0x5
  60a500:	89 c8                	mov    eax,ecx
  60a502:	c1 f8 1f             	sar    eax,0x1f
  60a505:	89 d1                	mov    ecx,edx
  60a507:	29 c1                	sub    ecx,eax
  60a509:	89 c8                	mov    eax,ecx
  60a50b:	39 c3                	cmp    ebx,eax
  60a50d:	7d 15                	jge    0x60a524
  60a50f:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a516:	8b 80 24 06 00 00    	mov    eax,DWORD PTR [rax+0x624]
  60a51c:	25 ff ff 00 00       	and    eax,0xffff
  60a521:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  60a524:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a52b:	8b 80 e8 01 00 00    	mov    eax,DWORD PTR [rax+0x1e8]
  60a531:	83 c0 64             	add    eax,0x64
  60a534:	89 c1                	mov    ecx,eax
  60a536:	0f af 4d ac          	imul   ecx,DWORD PTR [rbp-0x54]
  60a53a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a53f:	89 c8                	mov    eax,ecx
  60a541:	f7 ea                	imul   edx
  60a543:	c1 fa 05             	sar    edx,0x5
  60a546:	89 c8                	mov    eax,ecx
  60a548:	c1 f8 1f             	sar    eax,0x1f
  60a54b:	29 c2                	sub    edx,eax
  60a54d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a554:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  60a557:	8d 04 02             	lea    eax,[rdx+rax*1]
  60a55a:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60a55d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a564:	8b 80 e0 01 00 00    	mov    eax,DWORD PTR [rax+0x1e0]
  60a56a:	83 c0 64             	add    eax,0x64
  60a56d:	89 c1                	mov    ecx,eax
  60a56f:	0f af 4d b0          	imul   ecx,DWORD PTR [rbp-0x50]
  60a573:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  60a578:	89 c8                	mov    eax,ecx
  60a57a:	f7 ea                	imul   edx
  60a57c:	c1 fa 05             	sar    edx,0x5
  60a57f:	89 c8                	mov    eax,ecx
  60a581:	c1 f8 1f             	sar    eax,0x1f
  60a584:	29 c2                	sub    edx,eax
  60a586:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a58d:	8b 80 d8 01 00 00    	mov    eax,DWORD PTR [rax+0x1d8]
  60a593:	01 c2                	add    edx,eax
  60a595:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a59c:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  60a5a2:	c1 f8 06             	sar    eax,0x6
  60a5a5:	83 f8 03             	cmp    eax,0x3
  60a5a8:	75 0f                	jne    0x60a5b9
  60a5aa:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a5b1:	8b 80 c0 02 00 00    	mov    eax,DWORD PTR [rax+0x2c0]
  60a5b7:	eb 05                	jmp    0x60a5be
  60a5b9:	b8 00 00 00 00       	mov    eax,0x0
  60a5be:	89 d1                	mov    ecx,edx
  60a5c0:	29 c1                	sub    ecx,eax
  60a5c2:	89 c8                	mov    eax,ecx
  60a5c4:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  60a5c7:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  60a5cb:	79 07                	jns    0x60a5d4
  60a5cd:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  60a5d4:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  60a5d8:	79 09                	jns    0x60a5e3
  60a5da:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  60a5e1:	eb 0d                	jmp    0x60a5f0
  60a5e3:	83 7d a8 5a          	cmp    DWORD PTR [rbp-0x58],0x5a
  60a5e7:	7e 07                	jle    0x60a5f0
  60a5e9:	c7 45 a8 5a 00 00 00 	mov    DWORD PTR [rbp-0x58],0x5a
  60a5f0:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  60a5f4:	79 07                	jns    0x60a5fd
  60a5f6:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  60a5fd:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  60a601:	79 09                	jns    0x60a60c
  60a603:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  60a60a:	eb 0d                	jmp    0x60a619
  60a60c:	83 7d b0 5a          	cmp    DWORD PTR [rbp-0x50],0x5a
  60a610:	7e 07                	jle    0x60a619
  60a612:	c7 45 b0 5a 00 00 00 	mov    DWORD PTR [rbp-0x50],0x5a
  60a619:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a620:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  60a623:	89 50 6c             	mov    DWORD PTR [rax+0x6c],edx
  60a626:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a62d:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a634:	be 07 00 00 00       	mov    esi,0x7
  60a639:	48 89 c7             	mov    rdi,rax
  60a63c:	e8 c5 a2 ec ff       	call   0x4d4906
  60a641:	85 c0                	test   eax,eax
  60a643:	74 0f                	je     0x60a654
  60a645:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a64c:	8b 80 b4 04 00 00    	mov    eax,DWORD PTR [rax+0x4b4]
  60a652:	eb 05                	jmp    0x60a659
  60a654:	b8 00 00 00 00       	mov    eax,0x0
  60a659:	89 c2                	mov    edx,eax
  60a65b:	03 55 a8             	add    edx,DWORD PTR [rbp-0x58]
  60a65e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a665:	89 90 78 02 00 00    	mov    DWORD PTR [rax+0x278],edx
  60a66b:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a672:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  60a675:	89 50 68             	mov    DWORD PTR [rax+0x68],edx
  60a678:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a67f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60a686:	be 07 00 00 00       	mov    esi,0x7
  60a68b:	48 89 c7             	mov    rdi,rax
  60a68e:	e8 73 a2 ec ff       	call   0x4d4906
  60a693:	85 c0                	test   eax,eax
  60a695:	74 0f                	je     0x60a6a6
  60a697:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a69e:	8b 80 b4 04 00 00    	mov    eax,DWORD PTR [rax+0x4b4]
  60a6a4:	eb 05                	jmp    0x60a6ab
  60a6a6:	b8 00 00 00 00       	mov    eax,0x0
  60a6ab:	89 c2                	mov    edx,eax
  60a6ad:	03 55 b0             	add    edx,DWORD PTR [rbp-0x50]
  60a6b0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a6b7:	89 90 74 02 00 00    	mov    DWORD PTR [rax+0x274],edx
  60a6bd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60a6c4:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  60a6c7:	89 90 6c 02 00 00    	mov    DWORD PTR [rax+0x26c],edx
  60a6cd:	90                   	nop
  60a6ce:	48 81 c4 88 00 00 00 	add    rsp,0x88
  60a6d5:	5b                   	pop    rbx
  60a6d6:	c9                   	leave
  60a6d7:	c3                   	ret
