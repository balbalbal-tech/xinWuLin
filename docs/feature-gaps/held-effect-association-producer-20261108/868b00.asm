  868b00:	55                   	push   rbp
  868b01:	48 89 e5             	mov    rbp,rsp
  868b04:	41 56                	push   r14
  868b06:	41 55                	push   r13
  868b08:	41 54                	push   r12
  868b0a:	53                   	push   rbx
  868b0b:	48 81 ec 70 04 00 00 	sub    rsp,0x470
  868b12:	48 89 bd d8 fb ff ff 	mov    QWORD PTR [rbp-0x428],rdi
  868b19:	89 b5 d4 fb ff ff    	mov    DWORD PTR [rbp-0x42c],esi
  868b1f:	89 95 d0 fb ff ff    	mov    DWORD PTR [rbp-0x430],edx
  868b25:	48 89 8d c8 fb ff ff 	mov    QWORD PTR [rbp-0x438],rcx
  868b2c:	4c 89 85 c0 fb ff ff 	mov    QWORD PTR [rbp-0x440],r8
  868b33:	44 89 8d bc fb ff ff 	mov    DWORD PTR [rbp-0x444],r9d
  868b3a:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  868b41:	48 89 c7             	mov    rdi,rax
  868b44:	e8 2f 69 00 00       	call   86f478
  868b49:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  868b50:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  868b57:	c7 45 b8 ff ff ff ff 	mov    DWORD PTR [rbp-0x48],0xffffffff
  868b5e:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  868b65:	48 83 c0 08          	add    rax,0x8
  868b69:	48 89 c7             	mov    rdi,rax
  868b6c:	e8 87 7c 00 00       	call   8707f8
  868b71:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  868b78:	e9 cb 09 00 00       	jmp    869548
  868b7d:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  868b84:	48 8d 48 08          	lea    rcx,[rax+0x8]
  868b88:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  868b8b:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  868b8f:	48 89 c6             	mov    rsi,rax
  868b92:	48 89 cf             	mov    rdi,rcx
  868b95:	e8 ae 7c 00 00       	call   870848
  868b9a:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  868b9d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868ba1:	48 85 c0             	test   rax,rax
  868ba4:	0f 84 af 09 00 00    	je     869559
  868baa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868bae:	0f b7 00             	movzx  eax,WORD PTR [rax]
  868bb1:	66 85 c0             	test   ax,ax
  868bb4:	0f 8e a2 09 00 00    	jle    86955c
  868bba:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868bbe:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868bc1:	3b 85 bc fb ff ff    	cmp    eax,DWORD PTR [rbp-0x444]
  868bc7:	74 1c                	je     868be5
  868bc9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868bcd:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868bd0:	3b 45 10             	cmp    eax,DWORD PTR [rbp+0x10]
  868bd3:	74 10                	je     868be5
  868bd5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868bd9:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868bdc:	3b 45 18             	cmp    eax,DWORD PTR [rbp+0x18]
  868bdf:	0f 85 28 09 00 00    	jne    86950d
  868be5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868be9:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868bec:	83 f8 07             	cmp    eax,0x7
  868bef:	0f 85 c5 00 00 00    	jne    868cba
  868bf5:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  868bfb:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  868c01:	b9 00 00 00 00       	mov    ecx,0x0
  868c06:	ba 01 00 00 00       	mov    edx,0x1
  868c0b:	89 c6                	mov    esi,eax
  868c0d:	48 8b 05 0c 4d 62 01 	mov    rax,QWORD PTR [rip+0x1624d0c]        # 1e8d920
  868c14:	48 89 c7             	mov    rdi,rax
  868c17:	e8 24 75 e5 ff       	call   6c0140
  868c1c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  868c20:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  868c25:	0f 84 e5 08 00 00    	je     869510
  868c2b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  868c2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  868c32:	48 83 c0 10          	add    rax,0x10
  868c36:	48 8b 00             	mov    rax,QWORD PTR [rax]
  868c39:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  868c3d:	be 06 00 00 00       	mov    esi,0x6
  868c42:	48 89 d7             	mov    rdi,rdx
  868c45:	ff d0                	call   rax
  868c47:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  868c4a:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  868c4e:	78 06                	js     868c56
  868c50:	83 7d c8 07          	cmp    DWORD PTR [rbp-0x38],0x7
  868c54:	7e 22                	jle    868c78
  868c56:	83 7d c8 09          	cmp    DWORD PTR [rbp-0x38],0x9
  868c5a:	74 1c                	je     868c78
  868c5c:	83 7d c8 0b          	cmp    DWORD PTR [rbp-0x38],0xb
  868c60:	74 16                	je     868c78
  868c62:	83 7d c8 0d          	cmp    DWORD PTR [rbp-0x38],0xd
  868c66:	74 10                	je     868c78
  868c68:	83 7d c8 10          	cmp    DWORD PTR [rbp-0x38],0x10
  868c6c:	74 0a                	je     868c78
  868c6e:	83 7d c8 12          	cmp    DWORD PTR [rbp-0x38],0x12
  868c72:	0f 85 9b 08 00 00    	jne    869513
  868c78:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  868c7f:	00
  868c80:	74 23                	je     868ca5
  868c82:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868c86:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  868c89:	48 8b 95 c8 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x438]
  868c90:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  868c97:	89 c6                	mov    esi,eax
  868c99:	48 89 d7             	mov    rdi,rdx
  868c9c:	e8 e9 5d da ff       	call   60ea8a
  868ca1:	85 c0                	test   eax,eax
  868ca3:	75 07                	jne    868cac
  868ca5:	b8 01 00 00 00       	mov    eax,0x1
  868caa:	eb 05                	jmp    868cb1
  868cac:	b8 00 00 00 00       	mov    eax,0x0
  868cb1:	84 c0                	test   al,al
  868cb3:	74 18                	je     868ccd
  868cb5:	e9 8a 08 00 00       	jmp    869544
  868cba:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868cbe:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  868cc1:	3b 85 d4 fb ff ff    	cmp    eax,DWORD PTR [rbp-0x42c]
  868cc7:	0f 85 49 08 00 00    	jne    869516
  868ccd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868cd1:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  868cd4:	83 f8 ff             	cmp    eax,0xffffffff
  868cd7:	75 06                	jne    868cdf
  868cd9:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  868cdd:	75 12                	jne    868cf1
  868cdf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868ce3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  868ce6:	89 c7                	mov    edi,eax
  868ce8:	e8 13 bd c6 ff       	call   4d4a00
  868ced:	85 c0                	test   eax,eax
  868cef:	74 07                	je     868cf8
  868cf1:	b8 01 00 00 00       	mov    eax,0x1
  868cf6:	eb 05                	jmp    868cfd
  868cf8:	b8 00 00 00 00       	mov    eax,0x0
  868cfd:	84 c0                	test   al,al
  868cff:	0f 84 14 08 00 00    	je     869519
  868d05:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  868d09:	75 07                	jne    868d12
  868d0b:	c7 45 b4 01 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x1
  868d12:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d16:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  868d19:	85 c0                	test   eax,eax
  868d1b:	78 0a                	js     868d27
  868d1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d21:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  868d24:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  868d27:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d2b:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  868d2e:	83 f8 ff             	cmp    eax,0xffffffff
  868d31:	75 09                	jne    868d3c
  868d33:	c7 45 b0 ff ff ff 00 	mov    DWORD PTR [rbp-0x50],0xffffff
  868d3a:	eb 13                	jmp    868d4f
  868d3c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d40:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  868d43:	83 f8 fe             	cmp    eax,0xfffffffe
  868d46:	75 07                	jne    868d4f
  868d48:	c7 45 b0 ff ff ff ff 	mov    DWORD PTR [rbp-0x50],0xffffffff
  868d4f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d53:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  868d56:	85 c0                	test   eax,eax
  868d58:	0f 85 64 02 00 00    	jne    868fc2
  868d5e:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  868d65:	00
  868d66:	0f 84 b0 07 00 00    	je     86951c
  868d6c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d70:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  868d73:	85 c0                	test   eax,eax
  868d75:	79 2f                	jns    868da6
  868d77:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868d7b:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  868d7e:	89 c2                	mov    edx,eax
  868d80:	f7 da                	neg    edx
  868d82:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  868d89:	48 05 c0 01 00 00    	add    rax,0x1c0
  868d8f:	89 d6                	mov    esi,edx
  868d91:	48 89 c7             	mov    rdi,rax
  868d94:	e8 43 59 da ff       	call   60e6dc
  868d99:	85 c0                	test   eax,eax
  868d9b:	0f 9e c0             	setle  al
  868d9e:	84 c0                	test   al,al
  868da0:	0f 85 79 07 00 00    	jne    86951f
  868da6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868daa:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  868dad:	83 f8 ff             	cmp    eax,0xffffffff
  868db0:	75 37                	jne    868de9
  868db2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868db6:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  868db9:	c1 e0 0a             	shl    eax,0xa
  868dbc:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  868dc2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868dc6:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868dc9:	01 c2                	add    edx,eax
  868dcb:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  868dd2:	48 8d 88 c0 01 00 00 	lea    rcx,[rax+0x1c0]
  868dd9:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  868ddf:	89 c6                	mov    esi,eax
  868de1:	48 89 cf             	mov    rdi,rcx
  868de4:	e8 0f 5d da ff       	call   60eaf8
  868de9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868ded:	48 8d 50 14          	lea    rdx,[rax+0x14]
  868df1:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  868df8:	48 89 d6             	mov    rsi,rdx
  868dfb:	48 89 c7             	mov    rdi,rax
  868dfe:	e8 0d 67 00 00       	call   86f510
  868e03:	8b 00                	mov    eax,DWORD PTR [rax]
  868e05:	85 c0                	test   eax,eax
  868e07:	0f 94 c0             	sete   al
  868e0a:	84 c0                	test   al,al
  868e0c:	0f 84 8f 00 00 00    	je     868ea1
  868e12:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868e16:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  868e19:	48 8d 85 e0 fb ff ff 	lea    rax,[rbp-0x420]
  868e20:	48 8b 0d a1 56 62 01 	mov    rcx,QWORD PTR [rip+0x16256a1]        # 1e8e4c8
  868e27:	48 8d b1 18 de 12 00 	lea    rsi,[rcx+0x12de18]
  868e2e:	48 89 c7             	mov    rdi,rax
  868e31:	e8 d4 e4 00 00       	call   87730a
  868e36:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  868e3d:	eb 57                	jmp    868e96
  868e3f:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  868e42:	48 98                	cdqe
  868e44:	8b 84 85 e8 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x418]
  868e4b:	85 c0                	test   eax,eax
  868e4d:	74 42                	je     868e91
  868e4f:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  868e52:	48 98                	cdqe
  868e54:	8b 84 85 e8 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x418]
  868e5b:	c1 e0 0a             	shl    eax,0xa
  868e5e:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  868e64:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  868e67:	48 98                	cdqe
  868e69:	48 83 c0 70          	add    rax,0x70
  868e6d:	8b 84 85 e0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  868e74:	8d 04 02             	lea    eax,[rdx+rax*1]
  868e77:	48 8b 95 c8 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x438]
  868e7e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  868e85:	89 c6                	mov    esi,eax
  868e87:	48 89 d7             	mov    rdi,rdx
  868e8a:	e8 3d 27 da ff       	call   60b5cc
  868e8f:	eb 01                	jmp    868e92
  868e91:	90                   	nop
  868e92:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  868e96:	83 7d cc 09          	cmp    DWORD PTR [rbp-0x34],0x9
  868e9a:	0f 9e c0             	setle  al
  868e9d:	84 c0                	test   al,al
  868e9f:	75 9e                	jne    868e3f
  868ea1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868ea5:	0f b7 00             	movzx  eax,WORD PTR [rax]
  868ea8:	0f bf d0             	movsx  edx,ax
  868eab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868eaf:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  868eb2:	89 c6                	mov    esi,eax
  868eb4:	48 8b 05 0d 56 62 01 	mov    rax,QWORD PTR [rip+0x162560d]        # 1e8e4c8
  868ebb:	48 8d b8 18 de 12 00 	lea    rdi,[rax+0x12de18]
  868ec2:	e8 cf e5 00 00       	call   877496
  868ec7:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  868ecb:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  868ece:	85 c0                	test   eax,eax
  868ed0:	74 2c                	je     868efe
  868ed2:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  868ed9:	00
  868eda:	74 22                	je     868efe
  868edc:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  868edf:	0f b6 d0             	movzx  edx,al
  868ee2:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  868ee5:	0f b7 d8             	movzx  ebx,ax
  868ee8:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  868eef:	b9 00 00 00 00       	mov    ecx,0x0
  868ef4:	89 de                	mov    esi,ebx
  868ef6:	48 89 c7             	mov    rdi,rax
  868ef9:	e8 d4 4d d6 ff       	call   5cdcd2
  868efe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868f02:	44 8b 68 14          	mov    r13d,DWORD PTR [rax+0x14]
  868f06:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  868f0d:	48 89 c7             	mov    rdi,rax
  868f10:	e8 c7 0f c5 ff       	call   4b9edc
  868f15:	89 c3                	mov    ebx,eax
  868f17:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868f1b:	49 89 c6             	mov    r14,rax
  868f1e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868f22:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  868f25:	c1 e0 0a             	shl    eax,0xa
  868f28:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  868f2e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868f32:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  868f35:	8d 04 02             	lea    eax,[rdx+rax*1]
  868f38:	41 89 c4             	mov    r12d,eax
  868f3b:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  868f42:	48 89 c7             	mov    rdi,rax
  868f45:	e8 92 0f c5 ff       	call   4b9edc
  868f4a:	44 89 6c 24 30       	mov    DWORD PTR [rsp+0x30],r13d
  868f4f:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  868f56:	00
  868f57:	89 5c 24 20          	mov    DWORD PTR [rsp+0x20],ebx
  868f5b:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  868f62:	00
  868f63:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  868f6a:	00
  868f6b:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  868f72:	00
  868f73:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  868f76:	89 14 24             	mov    DWORD PTR [rsp],edx
  868f79:	41 b9 01 00 00 00    	mov    r9d,0x1
  868f7f:	4d 89 f0             	mov    r8,r14
  868f82:	b9 01 00 00 00       	mov    ecx,0x1
  868f87:	44 89 e2             	mov    edx,r12d
  868f8a:	89 c6                	mov    esi,eax
  868f8c:	48 8b 05 55 3a 62 01 	mov    rax,QWORD PTR [rip+0x1623a55]        # 1e8c9e8
  868f93:	48 8d 78 38          	lea    rdi,[rax+0x38]
  868f97:	e8 08 64 ea ff       	call   70f3a4
  868f9c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  868fa0:	48 8d 50 14          	lea    rdx,[rax+0x14]
  868fa4:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  868fab:	48 89 d6             	mov    rsi,rdx
  868fae:	48 89 c7             	mov    rdi,rax
  868fb1:	e8 5a 65 00 00       	call   86f510
  868fb6:	8b 10                	mov    edx,DWORD PTR [rax]
  868fb8:	83 c2 01             	add    edx,0x1
  868fbb:	89 10                	mov    DWORD PTR [rax],edx
  868fbd:	e9 82 05 00 00       	jmp    869544
  868fc2:	48 83 bd c0 fb ff ff 	cmp    QWORD PTR [rbp-0x440],0x0
  868fc9:	00
  868fca:	0f 84 52 05 00 00    	je     869522
  868fd0:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  868fd7:	48 3b 85 c8 fb ff ff 	cmp    rax,QWORD PTR [rbp-0x438]
  868fde:	0f 84 23 01 00 00    	je     869107
  868fe4:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  868feb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  868ff1:	83 f8 0e             	cmp    eax,0xe
  868ff4:	0f 84 2b 05 00 00    	je     869525
  868ffa:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  869001:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  869007:	83 f8 07             	cmp    eax,0x7
  86900a:	0f 84 18 05 00 00    	je     869528
  869010:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  869017:	be 00 00 08 00       	mov    esi,0x80000
  86901c:	48 89 c7             	mov    rdi,rax
  86901f:	e8 be b8 c6 ff       	call   4d48e2
  869024:	85 c0                	test   eax,eax
  869026:	75 21                	jne    869049
  869028:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  86902f:	48 05 c0 01 00 00    	add    rax,0x1c0
  869035:	be c1 00 00 00       	mov    esi,0xc1
  86903a:	48 89 c7             	mov    rdi,rax
  86903d:	e8 f8 b7 c6 ff       	call   4d483a
  869042:	83 e0 04             	and    eax,0x4
  869045:	85 c0                	test   eax,eax
  869047:	74 07                	je     869050
  869049:	b8 01 00 00 00       	mov    eax,0x1
  86904e:	eb 05                	jmp    869055
  869050:	b8 00 00 00 00       	mov    eax,0x0
  869055:	84 c0                	test   al,al
  869057:	0f 85 ce 04 00 00    	jne    86952b
  86905d:	8b 95 d0 fb ff ff    	mov    edx,DWORD PTR [rbp-0x430]
  869063:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  869069:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  86906f:	b9 00 00 00 00       	mov    ecx,0x0
  869074:	89 c6                	mov    esi,eax
  869076:	48 8b 05 a3 48 62 01 	mov    rax,QWORD PTR [rip+0x16248a3]        # 1e8d920
  86907d:	48 89 c7             	mov    rdi,rax
  869080:	e8 bb 70 e5 ff       	call   6c0140
  869085:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  869089:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  86908e:	0f 84 9a 04 00 00    	je     86952e
  869094:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  869098:	e8 b0 1f c5 ff       	call   4bb04d
  86909d:	48 8b 95 c0 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x440]
  8690a4:	48 89 de             	mov    rsi,rbx
  8690a7:	48 89 c7             	mov    rdi,rax
  8690aa:	e8 bb a2 46 00       	call   cd336a
  8690af:	83 f0 01             	xor    eax,0x1
  8690b2:	84 c0                	test   al,al
  8690b4:	0f 85 77 04 00 00    	jne    869531
  8690ba:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  8690c1:	48 05 c0 01 00 00    	add    rax,0x1c0
  8690c7:	be 81 01 00 00       	mov    esi,0x181
  8690cc:	48 89 c7             	mov    rdi,rax
  8690cf:	e8 66 b7 c6 ff       	call   4d483a
  8690d4:	89 c3                	mov    ebx,eax
  8690d6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  8690da:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8690dd:	48 83 c0 18          	add    rax,0x18
  8690e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  8690e4:	8b 95 d0 fb ff ff    	mov    edx,DWORD PTR [rbp-0x430]
  8690ea:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  8690ee:	be 01 00 00 00       	mov    esi,0x1
  8690f3:	48 89 cf             	mov    rdi,rcx
  8690f6:	ff d0                	call   rax
  8690f8:	21 d8                	and    eax,ebx
  8690fa:	85 c0                	test   eax,eax
  8690fc:	0f 95 c0             	setne  al
  8690ff:	84 c0                	test   al,al
  869101:	0f 85 2d 04 00 00    	jne    869534
  869107:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86910b:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  86910e:	85 c0                	test   eax,eax
  869110:	79 2f                	jns    869141
  869112:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869116:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  869119:	89 c2                	mov    edx,eax
  86911b:	f7 da                	neg    edx
  86911d:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  869124:	48 05 c0 01 00 00    	add    rax,0x1c0
  86912a:	89 d6                	mov    esi,edx
  86912c:	48 89 c7             	mov    rdi,rax
  86912f:	e8 a8 55 da ff       	call   60e6dc
  869134:	85 c0                	test   eax,eax
  869136:	0f 9e c0             	setle  al
  869139:	84 c0                	test   al,al
  86913b:	0f 85 f6 03 00 00    	jne    869537
  869141:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869145:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  869148:	83 f8 ff             	cmp    eax,0xffffffff
  86914b:	75 37                	jne    869184
  86914d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869151:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  869154:	c1 e0 0a             	shl    eax,0xa
  869157:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  86915d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869161:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  869164:	01 c2                	add    edx,eax
  869166:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  86916d:	48 8d 88 c0 01 00 00 	lea    rcx,[rax+0x1c0]
  869174:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  86917a:	89 c6                	mov    esi,eax
  86917c:	48 89 cf             	mov    rdi,rcx
  86917f:	e8 74 59 da ff       	call   60eaf8
  869184:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869188:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  86918b:	83 f8 01             	cmp    eax,0x1
  86918e:	0f 84 cf 00 00 00    	je     869263
  869194:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  86919b:	00
  86919c:	0f 84 c1 00 00 00    	je     869263
  8691a2:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  8691a9:	48 89 c7             	mov    rdi,rax
  8691ac:	e8 2b 0d c5 ff       	call   4b9edc
  8691b1:	89 c3                	mov    ebx,eax
  8691b3:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  8691ba:	48 89 c7             	mov    rdi,rax
  8691bd:	e8 1a 0d c5 ff       	call   4b9edc
  8691c2:	b9 00 00 00 00       	mov    ecx,0x0
  8691c7:	89 da                	mov    edx,ebx
  8691c9:	89 c6                	mov    esi,eax
  8691cb:	48 8b 05 f6 52 62 01 	mov    rax,QWORD PTR [rip+0x16252f6]        # 1e8e4c8
  8691d2:	48 8d 78 28          	lea    rdi,[rax+0x28]
  8691d6:	e8 2f fd c5 ff       	call   4c8f0a
  8691db:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  8691de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8691e2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  8691e5:	83 f8 02             	cmp    eax,0x2
  8691e8:	75 0a                	jne    8691f4
  8691ea:	83 7d d8 04          	cmp    DWORD PTR [rbp-0x28],0x4
  8691ee:	0f 85 46 03 00 00    	jne    86953a
  8691f4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8691f8:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  8691fb:	83 f8 03             	cmp    eax,0x3
  8691fe:	75 0a                	jne    86920a
  869200:	83 7d d8 08          	cmp    DWORD PTR [rbp-0x28],0x8
  869204:	0f 85 33 03 00 00    	jne    86953d
  86920a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86920e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  869211:	83 f8 04             	cmp    eax,0x4
  869214:	0f 84 26 03 00 00    	je     869540
  86921a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86921e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  869221:	83 f8 05             	cmp    eax,0x5
  869224:	75 30                	jne    869256
  869226:	81 7d d8 00 20 00 00 	cmp    DWORD PTR [rbp-0x28],0x2000
  86922d:	75 20                	jne    86924f
  86922f:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  869236:	48 89 c7             	mov    rdi,rax
  869239:	e8 9e 0c c5 ff       	call   4b9edc
  86923e:	48 8b 95 c0 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x440]
  869245:	8b 92 e8 00 00 00    	mov    edx,DWORD PTR [rdx+0xe8]
  86924b:	39 d0                	cmp    eax,edx
  86924d:	74 07                	je     869256
  86924f:	b8 01 00 00 00       	mov    eax,0x1
  869254:	eb 05                	jmp    86925b
  869256:	b8 00 00 00 00       	mov    eax,0x0
  86925b:	84 c0                	test   al,al
  86925d:	0f 85 e0 02 00 00    	jne    869543
  869263:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869267:	48 8d 50 14          	lea    rdx,[rax+0x14]
  86926b:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  869272:	48 89 d6             	mov    rsi,rdx
  869275:	48 89 c7             	mov    rdi,rax
  869278:	e8 93 62 00 00       	call   86f510
  86927d:	8b 00                	mov    eax,DWORD PTR [rax]
  86927f:	85 c0                	test   eax,eax
  869281:	0f 94 c0             	sete   al
  869284:	84 c0                	test   al,al
  869286:	0f 84 8f 00 00 00    	je     86931b
  86928c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869290:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  869293:	48 8d 85 e0 fb ff ff 	lea    rax,[rbp-0x420]
  86929a:	48 8b 0d 27 52 62 01 	mov    rcx,QWORD PTR [rip+0x1625227]        # 1e8e4c8
  8692a1:	48 8d b1 18 de 12 00 	lea    rsi,[rcx+0x12de18]
  8692a8:	48 89 c7             	mov    rdi,rax
  8692ab:	e8 5a e0 00 00       	call   87730a
  8692b0:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  8692b7:	eb 57                	jmp    869310
  8692b9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  8692bc:	48 98                	cdqe
  8692be:	8b 84 85 e8 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x418]
  8692c5:	85 c0                	test   eax,eax
  8692c7:	74 42                	je     86930b
  8692c9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  8692cc:	48 98                	cdqe
  8692ce:	8b 84 85 e8 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x418]
  8692d5:	c1 e0 0a             	shl    eax,0xa
  8692d8:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  8692de:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  8692e1:	48 98                	cdqe
  8692e3:	48 83 c0 70          	add    rax,0x70
  8692e7:	8b 84 85 e0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  8692ee:	8d 04 02             	lea    eax,[rdx+rax*1]
  8692f1:	48 8b 95 c0 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x440]
  8692f8:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  8692ff:	89 c6                	mov    esi,eax
  869301:	48 89 d7             	mov    rdi,rdx
  869304:	e8 c3 22 da ff       	call   60b5cc
  869309:	eb 01                	jmp    86930c
  86930b:	90                   	nop
  86930c:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  869310:	83 7d dc 09          	cmp    DWORD PTR [rbp-0x24],0x9
  869314:	0f 9e c0             	setle  al
  869317:	84 c0                	test   al,al
  869319:	75 9e                	jne    8692b9
  86931b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86931f:	0f b7 00             	movzx  eax,WORD PTR [rax]
  869322:	0f bf d0             	movsx  edx,ax
  869325:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869329:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  86932c:	89 c6                	mov    esi,eax
  86932e:	48 8b 05 93 51 62 01 	mov    rax,QWORD PTR [rip+0x1625193]        # 1e8e4c8
  869335:	48 8d b8 18 de 12 00 	lea    rdi,[rax+0x12de18]
  86933c:	e8 55 e1 00 00       	call   877496
  869341:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  869345:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  869348:	85 c0                	test   eax,eax
  86934a:	74 2c                	je     869378
  86934c:	48 83 bd c0 fb ff ff 	cmp    QWORD PTR [rbp-0x440],0x0
  869353:	00
  869354:	74 22                	je     869378
  869356:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  869359:	0f b6 d0             	movzx  edx,al
  86935c:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  86935f:	0f b7 d8             	movzx  ebx,ax
  869362:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  869369:	b9 00 00 00 00       	mov    ecx,0x0
  86936e:	89 de                	mov    esi,ebx
  869370:	48 89 c7             	mov    rdi,rax
  869373:	e8 5a 49 d6 ff       	call   5cdcd2
  869378:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  86937f:	48 3b 85 c0 fb ff ff 	cmp    rax,QWORD PTR [rbp-0x440]
  869386:	0f 85 b4 00 00 00    	jne    869440
  86938c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869390:	44 8b 68 14          	mov    r13d,DWORD PTR [rax+0x14]
  869394:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  86939b:	00
  86939c:	74 13                	je     8693b1
  86939e:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  8693a5:	48 89 c7             	mov    rdi,rax
  8693a8:	e8 2f 0b c5 ff       	call   4b9edc
  8693ad:	89 c3                	mov    ebx,eax
  8693af:	eb 05                	jmp    8693b6
  8693b1:	bb 00 00 00 00       	mov    ebx,0x0
  8693b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8693ba:	49 89 c6             	mov    r14,rax
  8693bd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8693c1:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  8693c4:	c1 e0 0a             	shl    eax,0xa
  8693c7:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  8693cd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8693d1:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  8693d4:	8d 04 02             	lea    eax,[rdx+rax*1]
  8693d7:	41 89 c4             	mov    r12d,eax
  8693da:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  8693e1:	48 89 c7             	mov    rdi,rax
  8693e4:	e8 f3 0a c5 ff       	call   4b9edc
  8693e9:	44 89 6c 24 30       	mov    DWORD PTR [rsp+0x30],r13d
  8693ee:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  8693f5:	00
  8693f6:	89 5c 24 20          	mov    DWORD PTR [rsp+0x20],ebx
  8693fa:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  869401:	00
  869402:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  869409:	00
  86940a:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  869411:	00
  869412:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  869415:	89 14 24             	mov    DWORD PTR [rsp],edx
  869418:	41 b9 01 00 00 00    	mov    r9d,0x1
  86941e:	4d 89 f0             	mov    r8,r14
  869421:	b9 01 00 00 00       	mov    ecx,0x1
  869426:	44 89 e2             	mov    edx,r12d
  869429:	89 c6                	mov    esi,eax
  86942b:	48 8b 05 b6 35 62 01 	mov    rax,QWORD PTR [rip+0x16235b6]        # 1e8c9e8
  869432:	48 8d 78 38          	lea    rdi,[rax+0x38]
  869436:	e8 69 5f ea ff       	call   70f3a4
  86943b:	e9 aa 00 00 00       	jmp    8694ea
  869440:	48 83 bd c8 fb ff ff 	cmp    QWORD PTR [rbp-0x438],0x0
  869447:	00
  869448:	74 13                	je     86945d
  86944a:	48 8b 85 c8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x438]
  869451:	48 89 c7             	mov    rdi,rax
  869454:	e8 83 0a c5 ff       	call   4b9edc
  869459:	89 c3                	mov    ebx,eax
  86945b:	eb 05                	jmp    869462
  86945d:	bb 00 00 00 00       	mov    ebx,0x0
  869462:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  869466:	49 89 c5             	mov    r13,rax
  869469:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86946d:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  869470:	c1 e0 0a             	shl    eax,0xa
  869473:	8d 90 ff ff 00 00    	lea    edx,[rax+0xffff]
  869479:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  86947d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  869480:	8d 04 02             	lea    eax,[rdx+rax*1]
  869483:	41 89 c4             	mov    r12d,eax
  869486:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  86948d:	48 89 c7             	mov    rdi,rax
  869490:	e8 47 0a c5 ff       	call   4b9edc
  869495:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  86949c:	00
  86949d:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  8694a4:	00
  8694a5:	89 5c 24 20          	mov    DWORD PTR [rsp+0x20],ebx
  8694a9:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  8694b0:	00
  8694b1:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  8694b8:	00
  8694b9:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  8694c0:	00
  8694c1:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  8694c4:	89 14 24             	mov    DWORD PTR [rsp],edx
  8694c7:	41 b9 01 00 00 00    	mov    r9d,0x1
  8694cd:	4d 89 e8             	mov    r8,r13
  8694d0:	b9 01 00 00 00       	mov    ecx,0x1
  8694d5:	44 89 e2             	mov    edx,r12d
  8694d8:	89 c6                	mov    esi,eax
  8694da:	48 8b 05 07 35 62 01 	mov    rax,QWORD PTR [rip+0x1623507]        # 1e8c9e8
  8694e1:	48 8d 78 38          	lea    rdi,[rax+0x38]
  8694e5:	e8 ba 5e ea ff       	call   70f3a4
  8694ea:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8694ee:	48 8d 50 14          	lea    rdx,[rax+0x14]
  8694f2:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  8694f9:	48 89 d6             	mov    rsi,rdx
  8694fc:	48 89 c7             	mov    rdi,rax
  8694ff:	e8 0c 60 00 00       	call   86f510
  869504:	8b 10                	mov    edx,DWORD PTR [rax]
  869506:	83 c2 01             	add    edx,0x1
  869509:	89 10                	mov    DWORD PTR [rax],edx
  86950b:	eb 37                	jmp    869544
  86950d:	90                   	nop
  86950e:	eb 34                	jmp    869544
  869510:	90                   	nop
  869511:	eb 31                	jmp    869544
  869513:	90                   	nop
  869514:	eb 2e                	jmp    869544
  869516:	90                   	nop
  869517:	eb 2b                	jmp    869544
  869519:	90                   	nop
  86951a:	eb 28                	jmp    869544
  86951c:	90                   	nop
  86951d:	eb 25                	jmp    869544
  86951f:	90                   	nop
  869520:	eb 22                	jmp    869544
  869522:	90                   	nop
  869523:	eb 1f                	jmp    869544
  869525:	90                   	nop
  869526:	eb 1c                	jmp    869544
  869528:	90                   	nop
  869529:	eb 19                	jmp    869544
  86952b:	90                   	nop
  86952c:	eb 16                	jmp    869544
  86952e:	90                   	nop
  86952f:	eb 13                	jmp    869544
  869531:	90                   	nop
  869532:	eb 10                	jmp    869544
  869534:	90                   	nop
  869535:	eb 0d                	jmp    869544
  869537:	90                   	nop
  869538:	eb 0a                	jmp    869544
  86953a:	90                   	nop
  86953b:	eb 07                	jmp    869544
  86953d:	90                   	nop
  86953e:	eb 04                	jmp    869544
  869540:	90                   	nop
  869541:	eb 01                	jmp    869544
  869543:	90                   	nop
  869544:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  869548:	83 7d bc 27          	cmp    DWORD PTR [rbp-0x44],0x27
  86954c:	0f 9e c0             	setle  al
  86954f:	84 c0                	test   al,al
  869551:	0f 85 26 f6 ff ff    	jne    868b7d
  869557:	eb 04                	jmp    86955d
  869559:	90                   	nop
  86955a:	eb 01                	jmp    86955d
  86955c:	90                   	nop
  86955d:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  869564:	48 89 c7             	mov    rdi,rax
  869567:	e8 f2 5e 00 00       	call   86f45e
  86956c:	48 81 c4 70 04 00 00 	add    rsp,0x470
  869573:	5b                   	pop    rbx
  869574:	41 5c                	pop    r12
  869576:	41 5d                	pop    r13
  869578:	41 5e                	pop    r14
  86957a:	c9                   	leave
  86957b:	c3                   	ret
  86957c:	89 d3                	mov    ebx,edx
  86957e:	49 89 c4             	mov    r12,rax
  869581:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  869588:	48 89 c7             	mov    rdi,rax
  86958b:	e8 ce 5e 00 00       	call   86f45e
  869590:	4c 89 e0             	mov    rax,r12
  869593:	48 63 d3             	movsxd rdx,ebx
  869596:	48 89 c7             	mov    rdi,rax
  869599:	e8 8a 22 be ff       	call   44b828
