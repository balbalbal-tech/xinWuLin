Static verified ELF disassembly; nearest-symbol annotations removed.

  5c5d52:	55                   	push   rbp
  5c5d53:	48 89 e5             	mov    rbp,rsp
  5c5d56:	41 55                	push   r13
  5c5d58:	41 54                	push   r12
  5c5d5a:	53                   	push   rbx
  5c5d5b:	48 81 ec 88 07 00 00 	sub    rsp,0x788
  5c5d62:	48 89 bd f8 f8 ff ff 	mov    QWORD PTR [rbp-0x708],rdi
  5c5d69:	89 b5 f4 f8 ff ff    	mov    DWORD PTR [rbp-0x70c],esi
  5c5d6f:	48 89 95 e8 f8 ff ff 	mov    QWORD PTR [rbp-0x718],rdx
  5c5d76:	48 89 8d e0 f8 ff ff 	mov    QWORD PTR [rbp-0x720],rcx
  5c5d7d:	44 89 85 dc f8 ff ff 	mov    DWORD PTR [rbp-0x724],r8d
  5c5d84:	44 89 8d d8 f8 ff ff 	mov    DWORD PTR [rbp-0x728],r9d
  5c5d8b:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5c5d8e:	88 85 d4 f8 ff ff    	mov    BYTE PTR [rbp-0x72c],al
  5c5d94:	c7 85 b4 fc ff ff 00 	mov    DWORD PTR [rbp-0x34c],0x0
  5c5d9b:	00 00 00 
  5c5d9e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c5da5:	48 89 c7             	mov    rdi,rax
  5c5da8:	e8 e7 9d 03 00       	call   5ffb94
  5c5dad:	48 89 85 c0 fc ff ff 	mov    QWORD PTR [rbp-0x340],rax
  5c5db4:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5dbb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5dbe:	48 83 c0 10          	add    rax,0x10
  5c5dc2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5dc5:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5dcc:	be 00 00 00 00       	mov    esi,0x0
  5c5dd1:	48 89 d7             	mov    rdi,rdx
  5c5dd4:	ff d0                	call   rax
  5c5dd6:	89 85 cc fc ff ff    	mov    DWORD PTR [rbp-0x334],eax
  5c5ddc:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5de3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5de6:	48 83 c0 10          	add    rax,0x10
  5c5dea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5ded:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5df4:	be 06 00 00 00       	mov    esi,0x6
  5c5df9:	48 89 d7             	mov    rdi,rdx
  5c5dfc:	ff d0                	call   rax
  5c5dfe:	89 85 d0 fc ff ff    	mov    DWORD PTR [rbp-0x330],eax
  5c5e04:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5e0b:	48 89 c7             	mov    rdi,rax
  5c5e0e:	e8 a9 ea f0 ff       	call   4d48bc
  5c5e13:	89 85 d4 fc ff ff    	mov    DWORD PTR [rbp-0x32c],eax
  5c5e19:	c7 85 d8 fc ff ff 00 	mov    DWORD PTR [rbp-0x328],0x0
  5c5e20:	00 00 00 
  5c5e23:	c7 85 dc fc ff ff 00 	mov    DWORD PTR [rbp-0x324],0x0
  5c5e2a:	00 00 00 
  5c5e2d:	c7 85 e0 fc ff ff 00 	mov    DWORD PTR [rbp-0x320],0x0
  5c5e34:	00 00 00 
  5c5e37:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5e3e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5e41:	48 83 c0 10          	add    rax,0x10
  5c5e45:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5e48:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5e4f:	be 03 00 00 00       	mov    esi,0x3
  5c5e54:	48 89 d7             	mov    rdi,rdx
  5c5e57:	ff d0                	call   rax
  5c5e59:	89 85 e4 fc ff ff    	mov    DWORD PTR [rbp-0x31c],eax
  5c5e5f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5e66:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5e6c:	be 39 01 00 00       	mov    esi,0x139
  5c5e71:	48 89 c7             	mov    rdi,rax
  5c5e74:	e8 c1 e9 f0 ff       	call   4d483a
  5c5e79:	85 c0                	test   eax,eax
  5c5e7b:	0f 9f c0             	setg   al
  5c5e7e:	84 c0                	test   al,al
  5c5e80:	74 3f                	je     5c5ec1
  5c5e82:	e8 61 60 e8 ff       	call   44bee8
  5c5e87:	89 c3                	mov    ebx,eax
  5c5e89:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5e90:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5e96:	be 39 01 00 00       	mov    esi,0x139
  5c5e9b:	48 89 c7             	mov    rdi,rax
  5c5e9e:	e8 97 e9 f0 ff       	call   4d483a
  5c5ea3:	89 85 ac f8 ff ff    	mov    DWORD PTR [rbp-0x754],eax
  5c5ea9:	89 da                	mov    edx,ebx
  5c5eab:	89 d0                	mov    eax,edx
  5c5ead:	c1 fa 1f             	sar    edx,0x1f
  5c5eb0:	f7 bd ac f8 ff ff    	idiv   DWORD PTR [rbp-0x754]
  5c5eb6:	89 d0                	mov    eax,edx
  5c5eb8:	83 c0 01             	add    eax,0x1
  5c5ebb:	89 85 e4 fc ff ff    	mov    DWORD PTR [rbp-0x31c],eax
  5c5ec1:	c7 85 e8 fc ff ff 01 	mov    DWORD PTR [rbp-0x318],0x1
  5c5ec8:	00 00 00 
  5c5ecb:	83 bd e4 fc ff ff 07 	cmp    DWORD PTR [rbp-0x31c],0x7
  5c5ed2:	75 22                	jne    5c5ef6
  5c5ed4:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c5edb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5ee1:	be 9c 00 00 00       	mov    esi,0x9c
  5c5ee6:	48 89 c7             	mov    rdi,rax
  5c5ee9:	e8 4c e9 f0 ff       	call   4d483a
  5c5eee:	89 85 e4 fc ff ff    	mov    DWORD PTR [rbp-0x31c],eax
  5c5ef4:	eb 0a                	jmp    5c5f00
  5c5ef6:	c7 85 e8 fc ff ff 00 	mov    DWORD PTR [rbp-0x318],0x0
  5c5efd:	00 00 00 
  5c5f00:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f07:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f0a:	48 83 c0 10          	add    rax,0x10
  5c5f0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f11:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f18:	be 08 00 00 00       	mov    esi,0x8
  5c5f1d:	48 89 d7             	mov    rdi,rdx
  5c5f20:	ff d0                	call   rax
  5c5f22:	89 85 ec fc ff ff    	mov    DWORD PTR [rbp-0x314],eax
  5c5f28:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f2f:	b9 00 00 00 00       	mov    ecx,0x0
  5c5f34:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c5f37:	be 00 00 00 00       	mov    esi,0x0
  5c5f3c:	48 89 c7             	mov    rdi,rax
  5c5f3f:	e8 68 10 01 00       	call   5d6fac
  5c5f44:	48 89 85 b8 fc ff ff 	mov    QWORD PTR [rbp-0x348],rax
  5c5f4b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c5f52:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c5f58:	83 f8 05             	cmp    eax,0x5
  5c5f5b:	75 07                	jne    5c5f64
  5c5f5d:	bb 14 00 00 00       	mov    ebx,0x14
  5c5f62:	eb 05                	jmp    5c5f69
  5c5f64:	bb 05 00 00 00       	mov    ebx,0x5
  5c5f69:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c5f70:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f73:	48 83 c0 10          	add    rax,0x10
  5c5f77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5f7a:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c5f81:	be 00 00 00 00       	mov    esi,0x0
  5c5f86:	48 89 d7             	mov    rdi,rdx
  5c5f89:	ff d0                	call   rax
  5c5f8b:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c5f92:	0f b7 92 d6 00 00 00 	movzx  edx,WORD PTR [rdx+0xd6]
  5c5f99:	44 0f bf ca          	movsx  r9d,dx
  5c5f9d:	44 8b 85 d8 f8 ff ff 	mov    r8d,DWORD PTR [rbp-0x728]
  5c5fa4:	8b 8d dc f8 ff ff    	mov    ecx,DWORD PTR [rbp-0x724]
  5c5faa:	8b 95 f4 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x70c]
  5c5fb0:	48 8b b5 b8 fc ff ff 	mov    rsi,QWORD PTR [rbp-0x348]
  5c5fb7:	48 8b bd e0 f8 ff ff 	mov    rdi,QWORD PTR [rbp-0x720]
  5c5fbe:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c5fc5:	00 
  5c5fc6:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  5c5fca:	8b 5d 10             	mov    ebx,DWORD PTR [rbp+0x10]
  5c5fcd:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5c5fd1:	89 04 24             	mov    DWORD PTR [rsp],eax
  5c5fd4:	e8 97 f6 fe ff       	call   5b5670
  5c5fd9:	c7 85 f0 fb ff ff 00 	mov    DWORD PTR [rbp-0x410],0x0
  5c5fe0:	00 00 00 
  5c5fe3:	c7 85 f4 fb ff ff 00 	mov    DWORD PTR [rbp-0x40c],0x0
  5c5fea:	00 00 00 
  5c5fed:	c7 85 f8 fb ff ff 00 	mov    DWORD PTR [rbp-0x408],0x0
  5c5ff4:	00 00 00 
  5c5ff7:	c7 85 e0 fb ff ff 00 	mov    DWORD PTR [rbp-0x420],0x0
  5c5ffe:	00 00 00 
  5c6001:	c7 85 e4 fb ff ff 00 	mov    DWORD PTR [rbp-0x41c],0x0
  5c6008:	00 00 00 
  5c600b:	c7 85 e8 fb ff ff 00 	mov    DWORD PTR [rbp-0x418],0x0
  5c6012:	00 00 00 
  5c6015:	c7 85 f0 fc ff ff 00 	mov    DWORD PTR [rbp-0x310],0x0
  5c601c:	00 00 00 
  5c601f:	c7 85 fc fc ff ff 00 	mov    DWORD PTR [rbp-0x304],0x0
  5c6026:	00 00 00 
  5c6029:	c7 85 00 fd ff ff 00 	mov    DWORD PTR [rbp-0x300],0x0
  5c6030:	00 00 00 
  5c6033:	c7 85 04 fd ff ff 00 	mov    DWORD PTR [rbp-0x2fc],0x0
  5c603a:	00 00 00 
  5c603d:	c7 85 08 fd ff ff 00 	mov    DWORD PTR [rbp-0x2f8],0x0
  5c6044:	00 00 00 
  5c6047:	c7 85 0c fd ff ff 00 	mov    DWORD PTR [rbp-0x2f4],0x0
  5c604e:	00 00 00 
  5c6051:	c7 85 10 fd ff ff 00 	mov    DWORD PTR [rbp-0x2f0],0x0
  5c6058:	00 00 00 
  5c605b:	c7 85 14 fd ff ff 00 	mov    DWORD PTR [rbp-0x2ec],0x0
  5c6062:	00 00 00 
  5c6065:	c7 85 18 fd ff ff 00 	mov    DWORD PTR [rbp-0x2e8],0x0
  5c606c:	00 00 00 
  5c606f:	c7 85 1c fd ff ff 00 	mov    DWORD PTR [rbp-0x2e4],0x0
  5c6076:	00 00 00 
  5c6079:	c7 85 20 fd ff ff 00 	mov    DWORD PTR [rbp-0x2e0],0x0
  5c6080:	00 00 00 
  5c6083:	c7 85 d0 fb ff ff 02 	mov    DWORD PTR [rbp-0x430],0x2
  5c608a:	00 00 00 
  5c608d:	c7 85 d4 fb ff ff 0f 	mov    DWORD PTR [rbp-0x42c],0xf
  5c6094:	00 00 00 
  5c6097:	c7 85 d8 fb ff ff 11 	mov    DWORD PTR [rbp-0x428],0x11
  5c609e:	00 00 00 
  5c60a1:	c7 85 c0 fb ff ff 01 	mov    DWORD PTR [rbp-0x440],0x1
  5c60a8:	00 00 00 
  5c60ab:	c7 85 c4 fb ff ff 0e 	mov    DWORD PTR [rbp-0x43c],0xe
  5c60b2:	00 00 00 
  5c60b5:	c7 85 c8 fb ff ff 10 	mov    DWORD PTR [rbp-0x438],0x10
  5c60bc:	00 00 00 
  5c60bf:	c7 85 30 fd ff ff 00 	mov    DWORD PTR [rbp-0x2d0],0x0
  5c60c6:	00 00 00 
  5c60c9:	eb 1c                	jmp    5c60e7
  5c60cb:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60d1:	48 98                	cdqe
  5c60d3:	8b 95 30 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2d0]
  5c60d9:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c60e0:	83 85 30 fd ff ff 01 	add    DWORD PTR [rbp-0x2d0],0x1
  5c60e7:	8b 85 30 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2d0]
  5c60ed:	3b 85 f4 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x70c]
  5c60f3:	0f 9c c0             	setl   al
  5c60f6:	84 c0                	test   al,al
  5c60f8:	75 d1                	jne    5c60cb
  5c60fa:	c7 85 34 fd ff ff 01 	mov    DWORD PTR [rbp-0x2cc],0x1
  5c6101:	00 00 00 
  5c6104:	e9 e7 00 00 00       	jmp    5c61f0
  5c6109:	c7 85 38 fd ff ff 00 	mov    DWORD PTR [rbp-0x2c8],0x0
  5c6110:	00 00 00 
  5c6113:	e9 b1 00 00 00       	jmp    5c61c9
  5c6118:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c611e:	48 98                	cdqe
  5c6120:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6127:	48 63 d0             	movsxd rdx,eax
  5c612a:	48 89 d0             	mov    rax,rdx
  5c612d:	48 c1 e0 03          	shl    rax,0x3
  5c6131:	48 01 d0             	add    rax,rdx
  5c6134:	48 c1 e0 03          	shl    rax,0x3
  5c6138:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c613f:	8b 48 3c             	mov    ecx,DWORD PTR [rax+0x3c]
  5c6142:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6148:	83 c0 01             	add    eax,0x1
  5c614b:	48 98                	cdqe
  5c614d:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6154:	48 63 d0             	movsxd rdx,eax
  5c6157:	48 89 d0             	mov    rax,rdx
  5c615a:	48 c1 e0 03          	shl    rax,0x3
  5c615e:	48 01 d0             	add    rax,rdx
  5c6161:	48 c1 e0 03          	shl    rax,0x3
  5c6165:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c616c:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c616f:	39 c1                	cmp    ecx,eax
  5c6171:	7e 4f                	jle    5c61c2
  5c6173:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6179:	48 98                	cdqe
  5c617b:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6182:	89 85 3c fd ff ff    	mov    DWORD PTR [rbp-0x2c4],eax
  5c6188:	8b 8d 38 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2c8]
  5c618e:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c6194:	83 c0 01             	add    eax,0x1
  5c6197:	48 98                	cdqe
  5c6199:	8b 94 85 00 f9 ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x700]
  5c61a0:	48 63 c1             	movsxd rax,ecx
  5c61a3:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61aa:	8b 85 38 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c8]
  5c61b0:	83 c0 01             	add    eax,0x1
  5c61b3:	48 98                	cdqe
  5c61b5:	8b 95 3c fd ff ff    	mov    edx,DWORD PTR [rbp-0x2c4]
  5c61bb:	89 94 85 00 f9 ff ff 	mov    DWORD PTR [rbp+rax*4-0x700],edx
  5c61c2:	83 85 38 fd ff ff 01 	add    DWORD PTR [rbp-0x2c8],0x1
  5c61c9:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c61cf:	83 e8 01             	sub    eax,0x1
  5c61d2:	2b 85 34 fd ff ff    	sub    eax,DWORD PTR [rbp-0x2cc]
  5c61d8:	3b 85 38 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2c8]
  5c61de:	0f 9d c0             	setge  al
  5c61e1:	84 c0                	test   al,al
  5c61e3:	0f 85 2f ff ff ff    	jne    5c6118
  5c61e9:	83 85 34 fd ff ff 01 	add    DWORD PTR [rbp-0x2cc],0x1
  5c61f0:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c61f6:	83 e8 01             	sub    eax,0x1
  5c61f9:	3b 85 34 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2cc]
  5c61ff:	0f 9d c0             	setge  al
  5c6202:	84 c0                	test   al,al
  5c6204:	0f 85 ff fe ff ff    	jne    5c6109
  5c620a:	c6 85 27 fd ff ff 00 	mov    BYTE PTR [rbp-0x2d9],0x0
  5c6211:	8b 85 f4 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x70c]
  5c6217:	89 85 28 fd ff ff    	mov    DWORD PTR [rbp-0x2d8],eax
  5c621d:	c6 85 2f fd ff ff 00 	mov    BYTE PTR [rbp-0x2d1],0x0
  5c6224:	c7 85 40 fd ff ff 00 	mov    DWORD PTR [rbp-0x2c0],0x0
  5c622b:	00 00 00 
  5c622e:	e9 f9 66 00 00       	jmp    5cc92c
  5c6233:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6239:	48 98                	cdqe
  5c623b:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6242:	48 63 d0             	movsxd rdx,eax
  5c6245:	48 89 d0             	mov    rax,rdx
  5c6248:	48 c1 e0 03          	shl    rax,0x3
  5c624c:	48 01 d0             	add    rax,rdx
  5c624f:	48 c1 e0 03          	shl    rax,0x3
  5c6253:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c625a:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c625d:	85 c0                	test   eax,eax
  5c625f:	75 5c                	jne    5c62bd
  5c6261:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6267:	48 98                	cdqe
  5c6269:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6270:	48 63 d0             	movsxd rdx,eax
  5c6273:	48 89 d0             	mov    rax,rdx
  5c6276:	48 c1 e0 03          	shl    rax,0x3
  5c627a:	48 01 d0             	add    rax,rdx
  5c627d:	48 c1 e0 03          	shl    rax,0x3
  5c6281:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6288:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c628b:	89 c7                	mov    edi,eax
  5c628d:	e8 6e e7 f0 ff       	call   4d4a00
  5c6292:	85 c0                	test   eax,eax
  5c6294:	0f 94 c0             	sete   al
  5c6297:	84 c0                	test   al,al
  5c6299:	74 0f                	je     5c62aa
  5c629b:	c7 85 28 fd ff ff 00 	mov    DWORD PTR [rbp-0x2d8],0x0
  5c62a2:	00 00 00 
  5c62a5:	e9 99 66 00 00       	jmp    5cc943
  5c62aa:	c6 85 27 fd ff ff 01 	mov    BYTE PTR [rbp-0x2d9],0x1
  5c62b1:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c62b8:	e9 68 66 00 00       	jmp    5cc925
  5c62bd:	0f b6 85 27 fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2d9]
  5c62c4:	83 f0 01             	xor    eax,0x1
  5c62c7:	84 c0                	test   al,al
  5c62c9:	74 46                	je     5c6311
  5c62cb:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c62d1:	48 98                	cdqe
  5c62d3:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c62da:	48 63 d0             	movsxd rdx,eax
  5c62dd:	48 89 d0             	mov    rax,rdx
  5c62e0:	48 c1 e0 03          	shl    rax,0x3
  5c62e4:	48 01 d0             	add    rax,rdx
  5c62e7:	48 c1 e0 03          	shl    rax,0x3
  5c62eb:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c62f2:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c62f5:	89 c7                	mov    edi,eax
  5c62f7:	e8 04 e7 f0 ff       	call   4d4a00
  5c62fc:	85 c0                	test   eax,eax
  5c62fe:	0f 94 c0             	sete   al
  5c6301:	84 c0                	test   al,al
  5c6303:	74 0c                	je     5c6311
  5c6305:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c630c:	e9 14 66 00 00       	jmp    5cc925
  5c6311:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6317:	48 98                	cdqe
  5c6319:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6320:	48 63 d0             	movsxd rdx,eax
  5c6323:	48 89 d0             	mov    rax,rdx
  5c6326:	48 c1 e0 03          	shl    rax,0x3
  5c632a:	48 01 d0             	add    rax,rdx
  5c632d:	48 c1 e0 03          	shl    rax,0x3
  5c6331:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6338:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  5c633b:	89 85 f4 fc ff ff    	mov    DWORD PTR [rbp-0x30c],eax
  5c6341:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6347:	48 98                	cdqe
  5c6349:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6350:	48 63 d0             	movsxd rdx,eax
  5c6353:	48 89 d0             	mov    rax,rdx
  5c6356:	48 c1 e0 03          	shl    rax,0x3
  5c635a:	48 01 d0             	add    rax,rdx
  5c635d:	48 c1 e0 03          	shl    rax,0x3
  5c6361:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6368:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  5c636b:	89 85 f8 fc ff ff    	mov    DWORD PTR [rbp-0x308],eax
  5c6371:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6378:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c637e:	be c1 00 00 00       	mov    esi,0xc1
  5c6383:	48 89 c7             	mov    rdi,rax
  5c6386:	e8 af e4 f0 ff       	call   4d483a
  5c638b:	25 00 04 00 00       	and    eax,0x400
  5c6390:	85 c0                	test   eax,eax
  5c6392:	74 1e                	je     5c63b2
  5c6394:	0f b6 85 2f fd ff ff 	movzx  eax,BYTE PTR [rbp-0x2d1]
  5c639b:	83 f0 01             	xor    eax,0x1
  5c639e:	84 c0                	test   al,al
  5c63a0:	74 10                	je     5c63b2
  5c63a2:	83 bd f4 fc ff ff 01 	cmp    DWORD PTR [rbp-0x30c],0x1
  5c63a9:	74 07                	je     5c63b2
  5c63ab:	b8 01 00 00 00       	mov    eax,0x1
  5c63b0:	eb 05                	jmp    5c63b7
  5c63b2:	b8 00 00 00 00       	mov    eax,0x0
  5c63b7:	84 c0                	test   al,al
  5c63b9:	74 0f                	je     5c63ca
  5c63bb:	c7 85 28 fd ff ff 00 	mov    DWORD PTR [rbp-0x2d8],0x0
  5c63c2:	00 00 00 
  5c63c5:	e9 79 65 00 00       	jmp    5cc943
  5c63ca:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c63d1:	48 05 f0 0a 00 00    	add    rax,0xaf0
  5c63d7:	48 89 c7             	mov    rdi,rax
  5c63da:	e8 b5 1d 01 00       	call   5d8194
  5c63df:	83 f0 01             	xor    eax,0x1
  5c63e2:	84 c0                	test   al,al
  5c63e4:	0f 84 db 00 00 00    	je     5c64c5
  5c63ea:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c63f1:	48 89 c7             	mov    rdi,rax
  5c63f4:	e8 d1 3a ef ff       	call   4b9eca
  5c63f9:	89 85 a0 fb ff ff    	mov    DWORD PTR [rbp-0x460],eax
  5c63ff:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5c6405:	89 85 a4 fb ff ff    	mov    DWORD PTR [rbp-0x45c],eax
  5c640b:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6411:	48 98                	cdqe
  5c6413:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c641a:	89 85 a8 fb ff ff    	mov    DWORD PTR [rbp-0x458],eax
  5c6420:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6427:	48 8d 90 f0 0a 00 00 	lea    rdx,[rax+0xaf0]
  5c642e:	48 8d 85 a0 fb ff ff 	lea    rax,[rbp-0x460]
  5c6435:	48 89 c6             	mov    rsi,rax
  5c6438:	48 89 d7             	mov    rdi,rdx
  5c643b:	e8 6e 1d 01 00       	call   5d81ae
  5c6440:	48 89 85 90 fb ff ff 	mov    QWORD PTR [rbp-0x470],rax
  5c6447:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c644e:	48 05 f0 0a 00 00    	add    rax,0xaf0
  5c6454:	48 89 c7             	mov    rdi,rax
  5c6457:	e8 78 1d 01 00       	call   5d81d4
  5c645c:	48 89 85 00 fc ff ff 	mov    QWORD PTR [rbp-0x400],rax
  5c6463:	48 8d 95 00 fc ff ff 	lea    rdx,[rbp-0x400]
  5c646a:	48 8d 85 90 fb ff ff 	lea    rax,[rbp-0x470]
  5c6471:	48 89 d6             	mov    rsi,rdx
  5c6474:	48 89 c7             	mov    rdi,rax
  5c6477:	e8 72 1d 01 00       	call   5d81ee
  5c647c:	84 c0                	test   al,al
  5c647e:	74 45                	je     5c64c5
  5c6480:	48 8d 85 90 fb ff ff 	lea    rax,[rbp-0x470]
  5c6487:	48 89 c7             	mov    rdi,rax
  5c648a:	e8 81 1d 01 00       	call   5d8210
  5c648f:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5c6492:	48 8d 85 90 fb ff ff 	lea    rax,[rbp-0x470]
  5c6499:	48 89 c7             	mov    rdi,rax
  5c649c:	e8 6f 1d 01 00       	call   5d8210
  5c64a1:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5c64a4:	0f af c3             	imul   eax,ebx
  5c64a7:	01 85 f8 fc ff ff    	add    DWORD PTR [rbp-0x308],eax
  5c64ad:	48 8d 85 90 fb ff ff 	lea    rax,[rbp-0x470]
  5c64b4:	48 89 c7             	mov    rdi,rax
  5c64b7:	e8 54 1d 01 00       	call   5d8210
  5c64bc:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  5c64bf:	83 c2 01             	add    edx,0x1
  5c64c2:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5c64c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c64cc:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c64d2:	83 f8 03             	cmp    eax,0x3
  5c64d5:	74 12                	je     5c64e9
  5c64d7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c64de:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c64e4:	83 f8 0e             	cmp    eax,0xe
  5c64e7:	75 42                	jne    5c652b
  5c64e9:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c64f0:	74 39                	je     5c652b
  5c64f2:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c64f9:	74 30                	je     5c652b
  5c64fb:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5c6502:	74 27                	je     5c652b
  5c6504:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c650b:	74 1e                	je     5c652b
  5c650d:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6514:	74 15                	je     5c652b
  5c6516:	83 bd f4 fc ff ff 01 	cmp    DWORD PTR [rbp-0x30c],0x1
  5c651d:	74 0c                	je     5c652b
  5c651f:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c6526:	e9 fa 63 00 00       	jmp    5cc925
  5c652b:	48 8b 45 28          	mov    rax,QWORD PTR [rbp+0x28]
  5c652f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5c6532:	83 f0 01             	xor    eax,0x1
  5c6535:	84 c0                	test   al,al
  5c6537:	0f 84 f7 00 00 00    	je     5c6634
  5c653d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6544:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c654a:	be 5f 01 00 00       	mov    esi,0x15f
  5c654f:	48 89 c7             	mov    rdi,rax
  5c6552:	e8 e3 e2 f0 ff       	call   4d483a
  5c6557:	85 c0                	test   eax,eax
  5c6559:	7e 58                	jle    5c65b3
  5c655b:	83 bd d0 fc ff ff 00 	cmp    DWORD PTR [rbp-0x330],0x0
  5c6562:	78 4f                	js     5c65b3
  5c6564:	83 bd d0 fc ff ff 07 	cmp    DWORD PTR [rbp-0x330],0x7
  5c656b:	7f 46                	jg     5c65b3
  5c656d:	83 bd d0 fc ff ff 03 	cmp    DWORD PTR [rbp-0x330],0x3
  5c6574:	74 3d                	je     5c65b3
  5c6576:	83 bd d0 fc ff ff 07 	cmp    DWORD PTR [rbp-0x330],0x7
  5c657d:	74 34                	je     5c65b3
  5c657f:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c6586:	74 2b                	je     5c65b3
  5c6588:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c658f:	74 22                	je     5c65b3
  5c6591:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5c6598:	74 19                	je     5c65b3
  5c659a:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c65a1:	74 10                	je     5c65b3
  5c65a3:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c65aa:	74 07                	je     5c65b3
  5c65ac:	b8 01 00 00 00       	mov    eax,0x1
  5c65b1:	eb 05                	jmp    5c65b8
  5c65b3:	b8 00 00 00 00       	mov    eax,0x0
  5c65b8:	84 c0                	test   al,al
  5c65ba:	0f 84 ad 00 00 00    	je     5c666d
  5c65c0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c65c7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c65cd:	b9 01 00 00 00       	mov    ecx,0x1
  5c65d2:	ba ff ff ff ff       	mov    edx,0xffffffff
  5c65d7:	be 5f 01 00 00       	mov    esi,0x15f
  5c65dc:	48 89 c7             	mov    rdi,rax
  5c65df:	e8 fc 45 04 00       	call   60abe0
  5c65e4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c65eb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c65f1:	be 5f 01 00 00       	mov    esi,0x15f
  5c65f6:	48 89 c7             	mov    rdi,rax
  5c65f9:	e8 3c e2 f0 ff       	call   4d483a
  5c65fe:	85 c0                	test   eax,eax
  5c6600:	0f 9e c0             	setle  al
  5c6603:	84 c0                	test   al,al
  5c6605:	74 1a                	je     5c6621
  5c6607:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c660e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6614:	be 57 01 00 00       	mov    esi,0x157
  5c6619:	48 89 c7             	mov    rdi,rax
  5c661c:	e8 73 81 04 00       	call   60e794
  5c6621:	48 8b 45 28          	mov    rax,QWORD PTR [rbp+0x28]
  5c6625:	c6 00 01             	mov    BYTE PTR [rax],0x1
  5c6628:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c662f:	e9 f1 62 00 00       	jmp    5cc925
  5c6634:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c663b:	74 30                	je     5c666d
  5c663d:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c6644:	74 27                	je     5c666d
  5c6646:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5c664d:	74 1e                	je     5c666d
  5c664f:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6656:	74 15                	je     5c666d
  5c6658:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c665f:	74 0c                	je     5c666d
  5c6661:	83 ad 28 fd ff ff 01 	sub    DWORD PTR [rbp-0x2d8],0x1
  5c6668:	e9 b8 62 00 00       	jmp    5cc925
  5c666d:	83 bd f4 fc ff ff 25 	cmp    DWORD PTR [rbp-0x30c],0x25
  5c6674:	0f 87 ab 62 00 00    	ja     5cc925
  5c667a:	8b 85 f4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x30c]
  5c6680:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5c6687:	00 
  5c6688:	48 8d 05 15 13 dc 00 	lea    rax,[rip+0xdc1315]        # 13879a4
  5c668f:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5c6692:	48 63 d0             	movsxd rdx,eax
  5c6695:	48 8d 05 08 13 dc 00 	lea    rax,[rip+0xdc1308]        # 13879a4
  5c669c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5c66a0:	ff e0                	jmp    rax
  5c66a2:	c6 85 2f fd ff ff 01 	mov    BYTE PTR [rbp-0x2d1],0x1
  5c66a9:	e9 77 62 00 00       	jmp    5cc925
  5c66ae:	8b 85 e4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x31c]
  5c66b4:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c66ba:	89 d3                	mov    ebx,edx
  5c66bc:	89 c1                	mov    ecx,eax
  5c66be:	d3 fb                	sar    ebx,cl
  5c66c0:	89 d8                	mov    eax,ebx
  5c66c2:	83 e0 01             	and    eax,0x1
  5c66c5:	84 c0                	test   al,al
  5c66c7:	0f 84 0c 62 00 00    	je     5cc8d9
  5c66cd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c66d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c66da:	be 02 00 00 00       	mov    esi,0x2
  5c66df:	48 89 c7             	mov    rdi,rax
  5c66e2:	e8 53 e1 f0 ff       	call   4d483a
  5c66e7:	89 85 f0 fb ff ff    	mov    DWORD PTR [rbp-0x410],eax
  5c66ed:	e9 33 62 00 00       	jmp    5cc925
  5c66f2:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c66f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c66fc:	48 83 c0 10          	add    rax,0x10
  5c6700:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c6703:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c670a:	be 1a 00 00 00       	mov    esi,0x1a
  5c670f:	48 89 d7             	mov    rdi,rdx
  5c6712:	ff d0                	call   rax
  5c6714:	83 e0 01             	and    eax,0x1
  5c6717:	84 c0                	test   al,al
  5c6719:	74 21                	je     5c673c
  5c671b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6722:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6728:	be a5 00 00 00       	mov    esi,0xa5
  5c672d:	48 89 c7             	mov    rdi,rax
  5c6730:	e8 05 e1 f0 ff       	call   4d483a
  5c6735:	83 e0 02             	and    eax,0x2
  5c6738:	85 c0                	test   eax,eax
  5c673a:	75 4a                	jne    5c6786
  5c673c:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c6743:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c6746:	48 83 c0 10          	add    rax,0x10
  5c674a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c674d:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c6754:	be 1a 00 00 00       	mov    esi,0x1a
  5c6759:	48 89 d7             	mov    rdi,rdx
  5c675c:	ff d0                	call   rax
  5c675e:	83 e0 02             	and    eax,0x2
  5c6761:	85 c0                	test   eax,eax
  5c6763:	74 28                	je     5c678d
  5c6765:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c676c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6772:	be a5 00 00 00       	mov    esi,0xa5
  5c6777:	48 89 c7             	mov    rdi,rax
  5c677a:	e8 bb e0 f0 ff       	call   4d483a
  5c677f:	83 e0 01             	and    eax,0x1
  5c6782:	84 c0                	test   al,al
  5c6784:	74 07                	je     5c678d
  5c6786:	b8 01 00 00 00       	mov    eax,0x1
  5c678b:	eb 05                	jmp    5c6792
  5c678d:	b8 00 00 00 00       	mov    eax,0x0
  5c6792:	84 c0                	test   al,al
  5c6794:	0f 84 42 61 00 00    	je     5cc8dc
  5c679a:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c67a0:	01 85 dc fc ff ff    	add    DWORD PTR [rbp-0x324],eax
  5c67a6:	66 c7 85 80 fb ff ff 	mov    WORD PTR [rbp-0x480],0x4d
  5c67ad:	4d 00 
  5c67af:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c67b6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c67b9:	48 83 c0 10          	add    rax,0x10
  5c67bd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c67c0:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c67c7:	be 1a 00 00 00       	mov    esi,0x1a
  5c67cc:	48 89 d7             	mov    rdi,rdx
  5c67cf:	ff d0                	call   rax
  5c67d1:	83 e0 03             	and    eax,0x3
  5c67d4:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  5c67da:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c67e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c67e4:	48 83 c0 20          	add    rax,0x20
  5c67e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c67eb:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c67f2:	48 8b 9d e8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x718]
  5c67f9:	48 89 d1             	mov    rcx,rdx
  5c67fc:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c67ff:	be 14 00 00 00       	mov    esi,0x14
  5c6804:	48 89 df             	mov    rdi,rbx
  5c6807:	ff d0                	call   rax
  5c6809:	89 c2                	mov    edx,eax
  5c680b:	89 d0                	mov    eax,edx
  5c680d:	c1 e0 03             	shl    eax,0x3
  5c6810:	01 d0                	add    eax,edx
  5c6812:	01 c0                	add    eax,eax
  5c6814:	89 85 44 fd ff ff    	mov    DWORD PTR [rbp-0x2bc],eax
  5c681a:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c6821:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c6824:	48 83 c0 10          	add    rax,0x10
  5c6828:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c682b:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c6832:	be 00 00 00 00       	mov    esi,0x0
  5c6837:	48 89 d7             	mov    rdi,rdx
  5c683a:	ff d0                	call   rax
  5c683c:	89 c2                	mov    edx,eax
  5c683e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6845:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c6848:	48 8d 9d 80 fb ff ff 	lea    rbx,[rbp-0x480]
  5c684f:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c6856:	00 
  5c6857:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c685e:	00 
  5c685f:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  5c6866:	00 
  5c6867:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c686e:	00 
  5c686f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c6876:	00 
  5c6877:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c687e:	00 
  5c687f:	8b 8d 44 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2bc]
  5c6885:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  5c6888:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c688e:	49 89 d8             	mov    r8,rbx
  5c6891:	8b 4d 10             	mov    ecx,DWORD PTR [rbp+0x10]
  5c6894:	89 c6                	mov    esi,eax
  5c6896:	48 8b 05 4b 61 8c 01 	mov    rax,QWORD PTR [rip+0x18c614b]        # 1e8c9e8
  5c689d:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c68a1:	e8 fe 8a 14 00       	call   70f3a4
  5c68a6:	e9 7a 60 00 00       	jmp    5cc925
  5c68ab:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c68b1:	89 85 d8 fc ff ff    	mov    DWORD PTR [rbp-0x328],eax
  5c68b7:	e9 69 60 00 00       	jmp    5cc925
  5c68bc:	83 bd f8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x308],0x0
  5c68c3:	7e 2c                	jle    5c68f1
  5c68c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c68cc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c68d2:	be 9e 00 00 00       	mov    esi,0x9e
  5c68d7:	48 89 c7             	mov    rdi,rax
  5c68da:	e8 5b df f0 ff       	call   4d483a
  5c68df:	0f af 85 f8 fc ff ff 	imul   eax,DWORD PTR [rbp-0x308]
  5c68e6:	01 85 dc fc ff ff    	add    DWORD PTR [rbp-0x324],eax
  5c68ec:	e9 34 60 00 00       	jmp    5cc925
  5c68f1:	83 bd f8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x308],0x0
  5c68f8:	0f 89 e1 5f 00 00    	jns    5cc8df
  5c68fe:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6905:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c690b:	be 9d 00 00 00       	mov    esi,0x9d
  5c6910:	48 89 c7             	mov    rdi,rax
  5c6913:	e8 22 df f0 ff       	call   4d483a
  5c6918:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c691e:	f7 da                	neg    edx
  5c6920:	0f af c2             	imul   eax,edx
  5c6923:	01 85 dc fc ff ff    	add    DWORD PTR [rbp-0x324],eax
  5c6929:	e9 f7 5f 00 00       	jmp    5cc925
  5c692e:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c6934:	89 85 18 fd ff ff    	mov    DWORD PTR [rbp-0x2e8],eax
  5c693a:	e9 e6 5f 00 00       	jmp    5cc925
  5c693f:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c6945:	89 85 1c fd ff ff    	mov    DWORD PTR [rbp-0x2e4],eax
  5c694b:	e9 d5 5f 00 00       	jmp    5cc925
  5c6950:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c6956:	48 98                	cdqe
  5c6958:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c695f:	48 63 d0             	movsxd rdx,eax
  5c6962:	48 89 d0             	mov    rax,rdx
  5c6965:	48 c1 e0 03          	shl    rax,0x3
  5c6969:	48 01 d0             	add    rax,rdx
  5c696c:	48 c1 e0 03          	shl    rax,0x3
  5c6970:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c6977:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c697a:	89 85 00 fd ff ff    	mov    DWORD PTR [rbp-0x300],eax
  5c6980:	e9 a0 5f 00 00       	jmp    5cc925
  5c6985:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5c698b:	48 98                	cdqe
  5c698d:	8b 84 85 00 f9 ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x700]
  5c6994:	48 63 d0             	movsxd rdx,eax
  5c6997:	48 89 d0             	mov    rax,rdx
  5c699a:	48 c1 e0 03          	shl    rax,0x3
  5c699e:	48 01 d0             	add    rax,rdx
  5c69a1:	48 c1 e0 03          	shl    rax,0x3
  5c69a5:	48 03 85 b8 fc ff ff 	add    rax,QWORD PTR [rbp-0x348]
  5c69ac:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  5c69af:	89 85 fc fc ff ff    	mov    DWORD PTR [rbp-0x304],eax
  5c69b5:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c69bb:	89 85 04 fd ff ff    	mov    DWORD PTR [rbp-0x2fc],eax
  5c69c1:	e9 5f 5f 00 00       	jmp    5cc925
  5c69c6:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5c69cc:	89 85 10 fd ff ff    	mov    DWORD PTR [rbp-0x2f0],eax
  5c69d2:	e9 4e 5f 00 00       	jmp    5cc925
  5c69d7:	8b 85 dc fc ff ff    	mov    eax,DWORD PTR [rbp-0x324]
  5c69dd:	83 c0 64             	add    eax,0x64
  5c69e0:	2b 45 18             	sub    eax,DWORD PTR [rbp+0x18]
  5c69e3:	89 c1                	mov    ecx,eax
  5c69e5:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c69ec:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c69f1:	89 c8                	mov    eax,ecx
  5c69f3:	f7 ea                	imul   edx
  5c69f5:	c1 fa 05             	sar    edx,0x5
  5c69f8:	89 c8                	mov    eax,ecx
  5c69fa:	c1 f8 1f             	sar    eax,0x1f
  5c69fd:	89 d1                	mov    ecx,edx
  5c69ff:	29 c1                	sub    ecx,eax
  5c6a01:	89 c8                	mov    eax,ecx
  5c6a03:	2b 45 30             	sub    eax,DWORD PTR [rbp+0x30]
  5c6a06:	89 85 48 fd ff ff    	mov    DWORD PTR [rbp-0x2b8],eax
  5c6a0c:	8b 85 48 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b8]
  5c6a12:	89 85 4c fd ff ff    	mov    DWORD PTR [rbp-0x2b4],eax
  5c6a18:	83 bd f4 fc ff ff 0e 	cmp    DWORD PTR [rbp-0x30c],0xe
  5c6a1f:	75 0a                	jne    5c6a2b
  5c6a21:	c7 85 f4 fc ff ff 0b 	mov    DWORD PTR [rbp-0x30c],0xb
  5c6a28:	00 00 00 
  5c6a2b:	83 bd f4 fc ff ff 0f 	cmp    DWORD PTR [rbp-0x30c],0xf
  5c6a32:	75 0a                	jne    5c6a3e
  5c6a34:	c7 85 f4 fc ff ff 0c 	mov    DWORD PTR [rbp-0x30c],0xc
  5c6a3b:	00 00 00 
  5c6a3e:	8b 85 f4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x30c]
  5c6a44:	83 e8 0a             	sub    eax,0xa
  5c6a47:	89 85 50 fd ff ff    	mov    DWORD PTR [rbp-0x2b0],eax
  5c6a4d:	83 bd 50 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2b0],0x0
  5c6a54:	79 0a                	jns    5c6a60
  5c6a56:	c7 85 50 fd ff ff 00 	mov    DWORD PTR [rbp-0x2b0],0x0
  5c6a5d:	00 00 00 
  5c6a60:	8b 85 50 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6a66:	48 98                	cdqe
  5c6a68:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5c6a6f:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c6a76:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c6a7d:	89 c6                	mov    esi,eax
  5c6a7f:	48 89 d7             	mov    rdi,rdx
  5c6a82:	e8 b3 dd f0 ff       	call   4d483a
  5c6a87:	3b 85 4c fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2b4]
  5c6a8d:	0f 9c c0             	setl   al
  5c6a90:	84 c0                	test   al,al
  5c6a92:	74 2d                	je     5c6ac1
  5c6a94:	8b 85 50 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6a9a:	48 98                	cdqe
  5c6a9c:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5c6aa3:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c6aaa:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c6ab1:	89 c6                	mov    esi,eax
  5c6ab3:	48 89 d7             	mov    rdi,rdx
  5c6ab6:	e8 7f dd f0 ff       	call   4d483a
  5c6abb:	89 85 4c fd ff ff    	mov    DWORD PTR [rbp-0x2b4],eax
  5c6ac1:	83 bd 50 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2b0],0x0
  5c6ac8:	75 13                	jne    5c6add
  5c6aca:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6ad1:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c6ad7:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5c6add:	83 bd 50 fd ff ff 02 	cmp    DWORD PTR [rbp-0x2b0],0x2
  5c6ae4:	7e 11                	jle    5c6af7
  5c6ae6:	48 8d 3d 4b 0e dc 00 	lea    rdi,[rip+0xdc0e4b]        # 1387938
  5c6aed:	b8 00 00 00 00       	mov    eax,0x0
  5c6af2:	e8 71 43 e8 ff       	call   44ae68
  5c6af7:	8b 85 50 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b0]
  5c6afd:	48 98                	cdqe
  5c6aff:	8b 95 4c fd ff ff    	mov    edx,DWORD PTR [rbp-0x2b4]
  5c6b05:	89 94 85 f0 fb ff ff 	mov    DWORD PTR [rbp+rax*4-0x410],edx
  5c6b0c:	8b 85 4c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2b4]
  5c6b12:	01 85 e0 fc ff ff    	add    DWORD PTR [rbp-0x320],eax
  5c6b18:	e9 08 5e 00 00       	jmp    5cc925
  5c6b1d:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5c6b24:	75 35                	jne    5c6b5b
  5c6b26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b33:	85 c0                	test   eax,eax
  5c6b35:	0f 88 a7 5d 00 00    	js     5cc8e2
  5c6b3b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b42:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b48:	83 f8 04             	cmp    eax,0x4
  5c6b4b:	0f 8f 94 5d 00 00    	jg     5cc8e5
  5c6b51:	c7 85 f4 fc ff ff 0a 	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b58:	00 00 00 
  5c6b5b:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5c6b62:	75 20                	jne    5c6b84
  5c6b64:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6b6b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6b71:	83 f8 05             	cmp    eax,0x5
  5c6b74:	0f 85 6e 5d 00 00    	jne    5cc8e8
  5c6b7a:	c7 85 f4 fc ff ff 0a 	mov    DWORD PTR [rbp-0x30c],0xa
  5c6b81:	00 00 00 
  5c6b84:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6b8b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6b91:	be 68 00 00 00       	mov    esi,0x68
  5c6b96:	48 89 c7             	mov    rdi,rax
  5c6b99:	e8 9c dc f0 ff       	call   4d483a
  5c6b9e:	89 c3                	mov    ebx,eax
  5c6ba0:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6ba7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6bad:	be 01 01 00 00       	mov    esi,0x101
  5c6bb2:	48 89 c7             	mov    rdi,rax
  5c6bb5:	e8 80 dc f0 ff       	call   4d483a
  5c6bba:	83 c0 64             	add    eax,0x64
  5c6bbd:	89 d9                	mov    ecx,ebx
  5c6bbf:	0f af c8             	imul   ecx,eax
  5c6bc2:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c6bc7:	89 c8                	mov    eax,ecx
  5c6bc9:	f7 ea                	imul   edx
  5c6bcb:	c1 fa 05             	sar    edx,0x5
  5c6bce:	89 c8                	mov    eax,ecx
  5c6bd0:	c1 f8 1f             	sar    eax,0x1f
  5c6bd3:	89 d1                	mov    ecx,edx
  5c6bd5:	29 c1                	sub    ecx,eax
  5c6bd7:	89 c8                	mov    eax,ecx
  5c6bd9:	89 85 7c fb ff ff    	mov    DWORD PTR [rbp-0x484],eax
  5c6bdf:	8b 85 7c fb ff ff    	mov    eax,DWORD PTR [rbp-0x484]
  5c6be5:	85 c0                	test   eax,eax
  5c6be7:	7e 7f                	jle    5c6c68
  5c6be9:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6bf0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6bf6:	83 f8 04             	cmp    eax,0x4
  5c6bf9:	74 6d                	je     5c6c68
  5c6bfb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6c02:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c6c08:	83 f8 0e             	cmp    eax,0xe
  5c6c0b:	74 5b                	je     5c6c68
  5c6c0d:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c6c14:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c6c17:	48 83 c0 10          	add    rax,0x10
  5c6c1b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c6c1e:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c6c25:	be 04 00 00 00       	mov    esi,0x4
  5c6c2a:	48 89 d7             	mov    rdi,rdx
  5c6c2d:	ff d0                	call   rax
  5c6c2f:	85 c0                	test   eax,eax
  5c6c31:	74 2e                	je     5c6c61
  5c6c33:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6c3a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6c40:	be 18 01 00 00       	mov    esi,0x118
  5c6c45:	48 89 c7             	mov    rdi,rax
  5c6c48:	e8 ed db f0 ff       	call   4d483a
  5c6c4d:	89 c7                	mov    edi,eax
  5c6c4f:	e8 ac dd f0 ff       	call   4d4a00
  5c6c54:	85 c0                	test   eax,eax
  5c6c56:	74 10                	je     5c6c68
  5c6c58:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c6c5f:	75 07                	jne    5c6c68
  5c6c61:	b8 01 00 00 00       	mov    eax,0x1
  5c6c66:	eb 05                	jmp    5c6c6d
  5c6c68:	b8 00 00 00 00       	mov    eax,0x0
  5c6c6d:	84 c0                	test   al,al
  5c6c6f:	0f 84 02 01 00 00    	je     5c6d77
  5c6c75:	c7 85 78 fb ff ff b4 	mov    DWORD PTR [rbp-0x488],0xb4
  5c6c7c:	00 00 00 
  5c6c7f:	48 8d 8d 78 fb ff ff 	lea    rcx,[rbp-0x488]
  5c6c86:	48 8d 95 7c fb ff ff 	lea    rdx,[rbp-0x484]
  5c6c8d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6c94:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c6c9b:	00 
  5c6c9c:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c6ca3:	00 
  5c6ca4:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c6caa:	49 89 c8             	mov    r8,rcx
  5c6cad:	48 89 d1             	mov    rcx,rdx
  5c6cb0:	48 89 c2             	mov    rdx,rax
  5c6cb3:	be a0 00 00 00       	mov    esi,0xa0
  5c6cb8:	48 8b 05 29 5d 8c 01 	mov    rax,QWORD PTR [rip+0x18c5d29]        # 1e8c9e8
  5c6cbf:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6cc3:	e8 5a a2 14 00       	call   710f22
  5c6cc8:	85 c0                	test   eax,eax
  5c6cca:	0f 95 c0             	setne  al
  5c6ccd:	84 c0                	test   al,al
  5c6ccf:	0f 84 a2 00 00 00    	je     5c6d77
  5c6cd5:	66 c7 85 70 fb ff ff 	mov    WORD PTR [rbp-0x490],0xa0
  5c6cdc:	a0 00 
  5c6cde:	8b 85 7c fb ff ff    	mov    eax,DWORD PTR [rbp-0x484]
  5c6ce4:	89 85 74 fb ff ff    	mov    DWORD PTR [rbp-0x48c],eax
  5c6cea:	8b 9d 78 fb ff ff    	mov    ebx,DWORD PTR [rbp-0x488]
  5c6cf0:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6cf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6cfd:	be d5 00 00 00       	mov    esi,0xd5
  5c6d02:	48 89 c7             	mov    rdi,rax
  5c6d05:	e8 d2 79 04 00       	call   60e6dc
  5c6d0a:	05 00 00 01 00       	add    eax,0x10000
  5c6d0f:	89 c2                	mov    edx,eax
  5c6d11:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6d18:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c6d1b:	48 8d b5 70 fb ff ff 	lea    rsi,[rbp-0x490]
  5c6d22:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c6d29:	00 
  5c6d2a:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c6d31:	00 
  5c6d32:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6d38:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c6d3c:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c6d43:	00 
  5c6d44:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c6d4b:	00 
  5c6d4c:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c6d53:	00 
  5c6d54:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c6d57:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c6d5d:	49 89 f0             	mov    r8,rsi
  5c6d60:	b9 01 00 00 00       	mov    ecx,0x1
  5c6d65:	89 c6                	mov    esi,eax
  5c6d67:	48 8b 05 7a 5c 8c 01 	mov    rax,QWORD PTR [rip+0x18c5c7a]        # 1e8c9e8
  5c6d6e:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6d72:	e8 2d 86 14 00       	call   70f3a4
  5c6d77:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6d7e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6d84:	be 1e 01 00 00       	mov    esi,0x11e
  5c6d89:	48 89 c7             	mov    rdi,rax
  5c6d8c:	e8 a9 da f0 ff       	call   4d483a
  5c6d91:	89 c7                	mov    edi,eax
  5c6d93:	e8 68 dc f0 ff       	call   4d4a00
  5c6d98:	85 c0                	test   eax,eax
  5c6d9a:	0f 95 c0             	setne  al
  5c6d9d:	84 c0                	test   al,al
  5c6d9f:	0f 84 10 01 00 00    	je     5c6eb5
  5c6da5:	c7 85 6c fb ff ff 12 	mov    DWORD PTR [rbp-0x494],0x12
  5c6dac:	00 00 00 
  5c6daf:	c7 85 68 fb ff ff 00 	mov    DWORD PTR [rbp-0x498],0x0
  5c6db6:	00 00 00 
  5c6db9:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c6dc0:	48 8d 8d 6c fb ff ff 	lea    rcx,[rbp-0x494]
  5c6dc7:	48 8d 95 68 fb ff ff 	lea    rdx,[rbp-0x498]
  5c6dce:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6dd5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c6ddc:	00 
  5c6ddd:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c6de4:	00 
  5c6de5:	49 89 d9             	mov    r9,rbx
  5c6de8:	49 89 c8             	mov    r8,rcx
  5c6deb:	48 89 d1             	mov    rcx,rdx
  5c6dee:	48 89 c2             	mov    rdx,rax
  5c6df1:	be 65 00 00 00       	mov    esi,0x65
  5c6df6:	48 8b 05 eb 5b 8c 01 	mov    rax,QWORD PTR [rip+0x18c5beb]        # 1e8c9e8
  5c6dfd:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6e01:	e8 1c a1 14 00       	call   710f22
  5c6e06:	85 c0                	test   eax,eax
  5c6e08:	0f 95 c0             	setne  al
  5c6e0b:	84 c0                	test   al,al
  5c6e0d:	0f 84 a2 00 00 00    	je     5c6eb5
  5c6e13:	66 c7 85 60 fb ff ff 	mov    WORD PTR [rbp-0x4a0],0x65
  5c6e1a:	65 00 
  5c6e1c:	8b 85 68 fb ff ff    	mov    eax,DWORD PTR [rbp-0x498]
  5c6e22:	89 85 64 fb ff ff    	mov    DWORD PTR [rbp-0x49c],eax
  5c6e28:	8b 9d 6c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x494]
  5c6e2e:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6e35:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6e3b:	be 1c 01 00 00       	mov    esi,0x11c
  5c6e40:	48 89 c7             	mov    rdi,rax
  5c6e43:	e8 94 78 04 00       	call   60e6dc
  5c6e48:	05 00 00 01 00       	add    eax,0x10000
  5c6e4d:	89 c2                	mov    edx,eax
  5c6e4f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6e56:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c6e59:	48 8d b5 60 fb ff ff 	lea    rsi,[rbp-0x4a0]
  5c6e60:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c6e67:	00 
  5c6e68:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c6e6f:	00 
  5c6e70:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6e76:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c6e7a:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c6e81:	00 
  5c6e82:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c6e89:	00 
  5c6e8a:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c6e91:	00 
  5c6e92:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c6e95:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c6e9b:	49 89 f0             	mov    r8,rsi
  5c6e9e:	b9 01 00 00 00       	mov    ecx,0x1
  5c6ea3:	89 c6                	mov    esi,eax
  5c6ea5:	48 8b 05 3c 5b 8c 01 	mov    rax,QWORD PTR [rip+0x18c5b3c]        # 1e8c9e8
  5c6eac:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6eb0:	e8 ef 84 14 00       	call   70f3a4
  5c6eb5:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6ebc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6ec2:	be 1f 01 00 00       	mov    esi,0x11f
  5c6ec7:	48 89 c7             	mov    rdi,rax
  5c6eca:	e8 6b d9 f0 ff       	call   4d483a
  5c6ecf:	89 c7                	mov    edi,eax
  5c6ed1:	e8 2a db f0 ff       	call   4d4a00
  5c6ed6:	85 c0                	test   eax,eax
  5c6ed8:	0f 95 c0             	setne  al
  5c6edb:	84 c0                	test   al,al
  5c6edd:	0f 84 10 01 00 00    	je     5c6ff3
  5c6ee3:	c7 85 5c fb ff ff 12 	mov    DWORD PTR [rbp-0x4a4],0x12
  5c6eea:	00 00 00 
  5c6eed:	c7 85 58 fb ff ff 00 	mov    DWORD PTR [rbp-0x4a8],0x0
  5c6ef4:	00 00 00 
  5c6ef7:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c6efe:	48 8d 8d 5c fb ff ff 	lea    rcx,[rbp-0x4a4]
  5c6f05:	48 8d 95 58 fb ff ff 	lea    rdx,[rbp-0x4a8]
  5c6f0c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6f13:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c6f1a:	00 
  5c6f1b:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c6f22:	00 
  5c6f23:	49 89 d9             	mov    r9,rbx
  5c6f26:	49 89 c8             	mov    r8,rcx
  5c6f29:	48 89 d1             	mov    rcx,rdx
  5c6f2c:	48 89 c2             	mov    rdx,rax
  5c6f2f:	be 68 00 00 00       	mov    esi,0x68
  5c6f34:	48 8b 05 ad 5a 8c 01 	mov    rax,QWORD PTR [rip+0x18c5aad]        # 1e8c9e8
  5c6f3b:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6f3f:	e8 de 9f 14 00       	call   710f22
  5c6f44:	85 c0                	test   eax,eax
  5c6f46:	0f 95 c0             	setne  al
  5c6f49:	84 c0                	test   al,al
  5c6f4b:	0f 84 a2 00 00 00    	je     5c6ff3
  5c6f51:	66 c7 85 50 fb ff ff 	mov    WORD PTR [rbp-0x4b0],0x68
  5c6f58:	68 00 
  5c6f5a:	8b 85 58 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4a8]
  5c6f60:	89 85 54 fb ff ff    	mov    DWORD PTR [rbp-0x4ac],eax
  5c6f66:	8b 9d 5c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4a4]
  5c6f6c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c6f73:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c6f79:	be 1d 01 00 00       	mov    esi,0x11d
  5c6f7e:	48 89 c7             	mov    rdi,rax
  5c6f81:	e8 56 77 04 00       	call   60e6dc
  5c6f86:	05 00 00 01 00       	add    eax,0x10000
  5c6f8b:	89 c2                	mov    edx,eax
  5c6f8d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6f94:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c6f97:	48 8d b5 50 fb ff ff 	lea    rsi,[rbp-0x4b0]
  5c6f9e:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c6fa5:	00 
  5c6fa6:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c6fad:	00 
  5c6fae:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c6fb4:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c6fb8:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c6fbf:	00 
  5c6fc0:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c6fc7:	00 
  5c6fc8:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c6fcf:	00 
  5c6fd0:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c6fd3:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c6fd9:	49 89 f0             	mov    r8,rsi
  5c6fdc:	b9 01 00 00 00       	mov    ecx,0x1
  5c6fe1:	89 c6                	mov    esi,eax
  5c6fe3:	48 8b 05 fe 59 8c 01 	mov    rax,QWORD PTR [rip+0x18c59fe]        # 1e8c9e8
  5c6fea:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c6fee:	e8 b1 83 14 00       	call   70f3a4
  5c6ff3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c6ffa:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7000:	be 7b 01 00 00       	mov    esi,0x17b
  5c7005:	48 89 c7             	mov    rdi,rax
  5c7008:	e8 2d d8 f0 ff       	call   4d483a
  5c700d:	85 c0                	test   eax,eax
  5c700f:	0f 9f c0             	setg   al
  5c7012:	84 c0                	test   al,al
  5c7014:	0f 84 24 01 00 00    	je     5c713e
  5c701a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7021:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7027:	be 7b 01 00 00       	mov    esi,0x17b
  5c702c:	48 89 c7             	mov    rdi,rax
  5c702f:	e8 06 d8 f0 ff       	call   4d483a
  5c7034:	89 85 4c fb ff ff    	mov    DWORD PTR [rbp-0x4b4],eax
  5c703a:	c7 85 48 fb ff ff 00 	mov    DWORD PTR [rbp-0x4b8],0x0
  5c7041:	00 00 00 
  5c7044:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c704b:	48 8d 8d 4c fb ff ff 	lea    rcx,[rbp-0x4b4]
  5c7052:	48 8d 95 48 fb ff ff 	lea    rdx,[rbp-0x4b8]
  5c7059:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7060:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7067:	00 
  5c7068:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c706f:	00 
  5c7070:	49 89 d9             	mov    r9,rbx
  5c7073:	49 89 c8             	mov    r8,rcx
  5c7076:	48 89 d1             	mov    rcx,rdx
  5c7079:	48 89 c2             	mov    rdx,rax
  5c707c:	be 68 00 00 00       	mov    esi,0x68
  5c7081:	48 8b 05 60 59 8c 01 	mov    rax,QWORD PTR [rip+0x18c5960]        # 1e8c9e8
  5c7088:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c708c:	e8 91 9e 14 00       	call   710f22
  5c7091:	85 c0                	test   eax,eax
  5c7093:	0f 95 c0             	setne  al
  5c7096:	84 c0                	test   al,al
  5c7098:	0f 84 a0 00 00 00    	je     5c713e
  5c709e:	66 c7 85 40 fb ff ff 	mov    WORD PTR [rbp-0x4c0],0x68
  5c70a5:	68 00 
  5c70a7:	8b 85 48 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4b8]
  5c70ad:	89 85 44 fb ff ff    	mov    DWORD PTR [rbp-0x4bc],eax
  5c70b3:	8b 9d 4c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4b4]
  5c70b9:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c70c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c70c6:	be 7f 01 00 00       	mov    esi,0x17f
  5c70cb:	48 89 c7             	mov    rdi,rax
  5c70ce:	e8 09 76 04 00       	call   60e6dc
  5c70d3:	05 00 00 01 00       	add    eax,0x10000
  5c70d8:	89 c2                	mov    edx,eax
  5c70da:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c70e1:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c70e4:	48 8d 8d 40 fb ff ff 	lea    rcx,[rbp-0x4c0]
  5c70eb:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c70f2:	00 
  5c70f3:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c70fa:	00 
  5c70fb:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  5c7102:	00 
  5c7103:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c710a:	00 
  5c710b:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c7112:	00 
  5c7113:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c711a:	00 
  5c711b:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c711e:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c7124:	49 89 c8             	mov    r8,rcx
  5c7127:	b9 01 00 00 00       	mov    ecx,0x1
  5c712c:	89 c6                	mov    esi,eax
  5c712e:	48 8b 05 b3 58 8c 01 	mov    rax,QWORD PTR [rip+0x18c58b3]        # 1e8c9e8
  5c7135:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7139:	e8 66 82 14 00       	call   70f3a4
  5c713e:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7145:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c714b:	be 20 01 00 00       	mov    esi,0x120
  5c7150:	48 89 c7             	mov    rdi,rax
  5c7153:	e8 e2 d6 f0 ff       	call   4d483a
  5c7158:	89 c7                	mov    edi,eax
  5c715a:	e8 a1 d8 f0 ff       	call   4d4a00
  5c715f:	85 c0                	test   eax,eax
  5c7161:	0f 95 c0             	setne  al
  5c7164:	84 c0                	test   al,al
  5c7166:	0f 84 10 01 00 00    	je     5c727c
  5c716c:	c7 85 3c fb ff ff 12 	mov    DWORD PTR [rbp-0x4c4],0x12
  5c7173:	00 00 00 
  5c7176:	c7 85 38 fb ff ff 00 	mov    DWORD PTR [rbp-0x4c8],0x0
  5c717d:	00 00 00 
  5c7180:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c7187:	48 8d 8d 3c fb ff ff 	lea    rcx,[rbp-0x4c4]
  5c718e:	48 8d 95 38 fb ff ff 	lea    rdx,[rbp-0x4c8]
  5c7195:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c719c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c71a3:	00 
  5c71a4:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c71ab:	00 
  5c71ac:	49 89 d9             	mov    r9,rbx
  5c71af:	49 89 c8             	mov    r8,rcx
  5c71b2:	48 89 d1             	mov    rcx,rdx
  5c71b5:	48 89 c2             	mov    rdx,rax
  5c71b8:	be 67 00 00 00       	mov    esi,0x67
  5c71bd:	48 8b 05 24 58 8c 01 	mov    rax,QWORD PTR [rip+0x18c5824]        # 1e8c9e8
  5c71c4:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c71c8:	e8 55 9d 14 00       	call   710f22
  5c71cd:	85 c0                	test   eax,eax
  5c71cf:	0f 95 c0             	setne  al
  5c71d2:	84 c0                	test   al,al
  5c71d4:	0f 84 a2 00 00 00    	je     5c727c
  5c71da:	66 c7 85 30 fb ff ff 	mov    WORD PTR [rbp-0x4d0],0x67
  5c71e1:	67 00 
  5c71e3:	8b 85 38 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4c8]
  5c71e9:	89 85 34 fb ff ff    	mov    DWORD PTR [rbp-0x4cc],eax
  5c71ef:	8b 9d 3c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4c4]
  5c71f5:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c71fc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7202:	be 1e 01 00 00       	mov    esi,0x11e
  5c7207:	48 89 c7             	mov    rdi,rax
  5c720a:	e8 cd 74 04 00       	call   60e6dc
  5c720f:	05 00 00 01 00       	add    eax,0x10000
  5c7214:	89 c2                	mov    edx,eax
  5c7216:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c721d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c7220:	48 8d b5 30 fb ff ff 	lea    rsi,[rbp-0x4d0]
  5c7227:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c722e:	00 
  5c722f:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c7236:	00 
  5c7237:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c723d:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c7241:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c7248:	00 
  5c7249:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c7250:	00 
  5c7251:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c7258:	00 
  5c7259:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c725c:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c7262:	49 89 f0             	mov    r8,rsi
  5c7265:	b9 01 00 00 00       	mov    ecx,0x1
  5c726a:	89 c6                	mov    esi,eax
  5c726c:	48 8b 05 75 57 8c 01 	mov    rax,QWORD PTR [rip+0x18c5775]        # 1e8c9e8
  5c7273:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7277:	e8 28 81 14 00       	call   70f3a4
  5c727c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7283:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7289:	be 21 01 00 00       	mov    esi,0x121
  5c728e:	48 89 c7             	mov    rdi,rax
  5c7291:	e8 a4 d5 f0 ff       	call   4d483a
  5c7296:	89 c7                	mov    edi,eax
  5c7298:	e8 63 d7 f0 ff       	call   4d4a00
  5c729d:	85 c0                	test   eax,eax
  5c729f:	0f 95 c0             	setne  al
  5c72a2:	84 c0                	test   al,al
  5c72a4:	0f 84 10 01 00 00    	je     5c73ba
  5c72aa:	c7 85 2c fb ff ff 12 	mov    DWORD PTR [rbp-0x4d4],0x12
  5c72b1:	00 00 00 
  5c72b4:	c7 85 28 fb ff ff 00 	mov    DWORD PTR [rbp-0x4d8],0x0
  5c72bb:	00 00 00 
  5c72be:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c72c5:	48 8d 8d 2c fb ff ff 	lea    rcx,[rbp-0x4d4]
  5c72cc:	48 8d 95 28 fb ff ff 	lea    rdx,[rbp-0x4d8]
  5c72d3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c72da:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c72e1:	00 
  5c72e2:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c72e9:	00 
  5c72ea:	49 89 d9             	mov    r9,rbx
  5c72ed:	49 89 c8             	mov    r8,rcx
  5c72f0:	48 89 d1             	mov    rcx,rdx
  5c72f3:	48 89 c2             	mov    rdx,rax
  5c72f6:	be 66 00 00 00       	mov    esi,0x66
  5c72fb:	48 8b 05 e6 56 8c 01 	mov    rax,QWORD PTR [rip+0x18c56e6]        # 1e8c9e8
  5c7302:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7306:	e8 17 9c 14 00       	call   710f22
  5c730b:	85 c0                	test   eax,eax
  5c730d:	0f 95 c0             	setne  al
  5c7310:	84 c0                	test   al,al
  5c7312:	0f 84 a2 00 00 00    	je     5c73ba
  5c7318:	66 c7 85 20 fb ff ff 	mov    WORD PTR [rbp-0x4e0],0x66
  5c731f:	66 00 
  5c7321:	8b 85 28 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4d8]
  5c7327:	89 85 24 fb ff ff    	mov    DWORD PTR [rbp-0x4dc],eax
  5c732d:	8b 9d 2c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4d4]
  5c7333:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c733a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7340:	be 1f 01 00 00       	mov    esi,0x11f
  5c7345:	48 89 c7             	mov    rdi,rax
  5c7348:	e8 8f 73 04 00       	call   60e6dc
  5c734d:	05 00 00 01 00       	add    eax,0x10000
  5c7352:	89 c2                	mov    edx,eax
  5c7354:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c735b:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c735e:	48 8d b5 20 fb ff ff 	lea    rsi,[rbp-0x4e0]
  5c7365:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c736c:	00 
  5c736d:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c7374:	00 
  5c7375:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c737b:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c737f:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c7386:	00 
  5c7387:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c738e:	00 
  5c738f:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c7396:	00 
  5c7397:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c739a:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c73a0:	49 89 f0             	mov    r8,rsi
  5c73a3:	b9 01 00 00 00       	mov    ecx,0x1
  5c73a8:	89 c6                	mov    esi,eax
  5c73aa:	48 8b 05 37 56 8c 01 	mov    rax,QWORD PTR [rip+0x18c5637]        # 1e8c9e8
  5c73b1:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c73b5:	e8 ea 7f 14 00       	call   70f3a4
  5c73ba:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c73c1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c73c7:	be 22 01 00 00       	mov    esi,0x122
  5c73cc:	48 89 c7             	mov    rdi,rax
  5c73cf:	e8 66 d4 f0 ff       	call   4d483a
  5c73d4:	89 c7                	mov    edi,eax
  5c73d6:	e8 25 d6 f0 ff       	call   4d4a00
  5c73db:	85 c0                	test   eax,eax
  5c73dd:	0f 95 c0             	setne  al
  5c73e0:	84 c0                	test   al,al
  5c73e2:	74 0a                	je     5c73ee
  5c73e4:	c7 85 20 fd ff ff 01 	mov    DWORD PTR [rbp-0x2e0],0x1
  5c73eb:	00 00 00 
  5c73ee:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c73f5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c73fb:	be 23 01 00 00       	mov    esi,0x123
  5c7400:	48 89 c7             	mov    rdi,rax
  5c7403:	e8 32 d4 f0 ff       	call   4d483a
  5c7408:	89 c7                	mov    edi,eax
  5c740a:	e8 f1 d5 f0 ff       	call   4d4a00
  5c740f:	85 c0                	test   eax,eax
  5c7411:	0f 95 c0             	setne  al
  5c7414:	84 c0                	test   al,al
  5c7416:	0f 84 35 02 00 00    	je     5c7651
  5c741c:	c7 85 1c fb ff ff 24 	mov    DWORD PTR [rbp-0x4e4],0x24
  5c7423:	00 00 00 
  5c7426:	c7 85 18 fb ff ff 1e 	mov    DWORD PTR [rbp-0x4e8],0x1e
  5c742d:	00 00 00 
  5c7430:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c7437:	48 8d 8d 1c fb ff ff 	lea    rcx,[rbp-0x4e4]
  5c743e:	48 8d 95 18 fb ff ff 	lea    rdx,[rbp-0x4e8]
  5c7445:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c744c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7453:	00 
  5c7454:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c745b:	00 
  5c745c:	49 89 d9             	mov    r9,rbx
  5c745f:	49 89 c8             	mov    r8,rcx
  5c7462:	48 89 d1             	mov    rcx,rdx
  5c7465:	48 89 c2             	mov    rdx,rax
  5c7468:	be ea 00 00 00       	mov    esi,0xea
  5c746d:	48 8b 05 74 55 8c 01 	mov    rax,QWORD PTR [rip+0x18c5574]        # 1e8c9e8
  5c7474:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7478:	e8 a5 9a 14 00       	call   710f22
  5c747d:	85 c0                	test   eax,eax
  5c747f:	0f 95 c0             	setne  al
  5c7482:	84 c0                	test   al,al
  5c7484:	0f 84 b7 00 00 00    	je     5c7541
  5c748a:	66 c7 85 00 fb ff ff 	mov    WORD PTR [rbp-0x500],0xea
  5c7491:	ea 00 
  5c7493:	8b 85 18 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4e8]
  5c7499:	89 85 04 fb ff ff    	mov    DWORD PTR [rbp-0x4fc],eax
  5c749f:	66 c7 85 08 fb ff ff 	mov    WORD PTR [rbp-0x4f8],0x4b
  5c74a6:	4b 00 
  5c74a8:	8b 85 18 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4e8]
  5c74ae:	89 85 0c fb ff ff    	mov    DWORD PTR [rbp-0x4f4],eax
  5c74b4:	8b 9d 1c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4e4]
  5c74ba:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c74c1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c74c7:	be 21 01 00 00       	mov    esi,0x121
  5c74cc:	48 89 c7             	mov    rdi,rax
  5c74cf:	e8 08 72 04 00       	call   60e6dc
  5c74d4:	05 00 00 01 00       	add    eax,0x10000
  5c74d9:	89 c2                	mov    edx,eax
  5c74db:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c74e2:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c74e5:	48 8d b5 00 fb ff ff 	lea    rsi,[rbp-0x500]
  5c74ec:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c74f3:	00 
  5c74f4:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c74fb:	00 
  5c74fc:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7502:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c7506:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c750d:	00 
  5c750e:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c7515:	00 
  5c7516:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c751d:	00 
  5c751e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c7521:	41 b9 02 00 00 00    	mov    r9d,0x2
  5c7527:	49 89 f0             	mov    r8,rsi
  5c752a:	b9 01 00 00 00       	mov    ecx,0x1
  5c752f:	89 c6                	mov    esi,eax
  5c7531:	48 8b 05 b0 54 8c 01 	mov    rax,QWORD PTR [rip+0x18c54b0]        # 1e8c9e8
  5c7538:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c753c:	e8 63 7e 14 00       	call   70f3a4
  5c7541:	c7 85 1c fb ff ff 24 	mov    DWORD PTR [rbp-0x4e4],0x24
  5c7548:	00 00 00 
  5c754b:	c7 85 18 fb ff ff 1e 	mov    DWORD PTR [rbp-0x4e8],0x1e
  5c7552:	00 00 00 
  5c7555:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c755c:	48 8d 8d 1c fb ff ff 	lea    rcx,[rbp-0x4e4]
  5c7563:	48 8d 95 18 fb ff ff 	lea    rdx,[rbp-0x4e8]
  5c756a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7571:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7578:	00 
  5c7579:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c7580:	00 
  5c7581:	49 89 d9             	mov    r9,rbx
  5c7584:	49 89 c8             	mov    r8,rcx
  5c7587:	48 89 d1             	mov    rcx,rdx
  5c758a:	48 89 c2             	mov    rdx,rax
  5c758d:	be 4b 00 00 00       	mov    esi,0x4b
  5c7592:	48 8b 05 4f 54 8c 01 	mov    rax,QWORD PTR [rip+0x18c544f]        # 1e8c9e8
  5c7599:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c759d:	e8 80 99 14 00       	call   710f22
  5c75a2:	85 c0                	test   eax,eax
  5c75a4:	0f 95 c0             	setne  al
  5c75a7:	84 c0                	test   al,al
  5c75a9:	0f 84 a2 00 00 00    	je     5c7651
  5c75af:	66 c7 85 f0 fa ff ff 	mov    WORD PTR [rbp-0x510],0x4b
  5c75b6:	4b 00 
  5c75b8:	8b 85 18 fb ff ff    	mov    eax,DWORD PTR [rbp-0x4e8]
  5c75be:	89 85 f4 fa ff ff    	mov    DWORD PTR [rbp-0x50c],eax
  5c75c4:	8b 9d 1c fb ff ff    	mov    ebx,DWORD PTR [rbp-0x4e4]
  5c75ca:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c75d1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c75d7:	be 21 01 00 00       	mov    esi,0x121
  5c75dc:	48 89 c7             	mov    rdi,rax
  5c75df:	e8 f8 70 04 00       	call   60e6dc
  5c75e4:	05 00 00 01 00       	add    eax,0x10000
  5c75e9:	89 c2                	mov    edx,eax
  5c75eb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c75f2:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c75f5:	48 8d b5 f0 fa ff ff 	lea    rsi,[rbp-0x510]
  5c75fc:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c7603:	00 
  5c7604:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c760b:	00 
  5c760c:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7612:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c7616:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c761d:	00 
  5c761e:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c7625:	00 
  5c7626:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c762d:	00 
  5c762e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c7631:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c7637:	49 89 f0             	mov    r8,rsi
  5c763a:	b9 01 00 00 00       	mov    ecx,0x1
  5c763f:	89 c6                	mov    esi,eax
  5c7641:	48 8b 05 a0 53 8c 01 	mov    rax,QWORD PTR [rip+0x18c53a0]        # 1e8c9e8
  5c7648:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c764c:	e8 53 7d 14 00       	call   70f3a4
  5c7651:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7658:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c765e:	be 24 01 00 00       	mov    esi,0x124
  5c7663:	48 89 c7             	mov    rdi,rax
  5c7666:	e8 cf d1 f0 ff       	call   4d483a
  5c766b:	89 c7                	mov    edi,eax
  5c766d:	e8 8e d3 f0 ff       	call   4d4a00
  5c7672:	85 c0                	test   eax,eax
  5c7674:	0f 95 c0             	setne  al
  5c7677:	84 c0                	test   al,al
  5c7679:	0f 84 10 01 00 00    	je     5c778f
  5c767f:	c7 85 ec fa ff ff 24 	mov    DWORD PTR [rbp-0x514],0x24
  5c7686:	00 00 00 
  5c7689:	c7 85 e8 fa ff ff 1e 	mov    DWORD PTR [rbp-0x518],0x1e
  5c7690:	00 00 00 
  5c7693:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5c769a:	48 8d 8d ec fa ff ff 	lea    rcx,[rbp-0x514]
  5c76a1:	48 8d 95 e8 fa ff ff 	lea    rdx,[rbp-0x518]
  5c76a8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c76af:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c76b6:	00 
  5c76b7:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c76be:	00 
  5c76bf:	49 89 d9             	mov    r9,rbx
  5c76c2:	49 89 c8             	mov    r8,rcx
  5c76c5:	48 89 d1             	mov    rcx,rdx
  5c76c8:	48 89 c2             	mov    rdx,rax
  5c76cb:	be 44 00 00 00       	mov    esi,0x44
  5c76d0:	48 8b 05 11 53 8c 01 	mov    rax,QWORD PTR [rip+0x18c5311]        # 1e8c9e8
  5c76d7:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c76db:	e8 42 98 14 00       	call   710f22
  5c76e0:	85 c0                	test   eax,eax
  5c76e2:	0f 95 c0             	setne  al
  5c76e5:	84 c0                	test   al,al
  5c76e7:	0f 84 a2 00 00 00    	je     5c778f
  5c76ed:	66 c7 85 e0 fa ff ff 	mov    WORD PTR [rbp-0x520],0x44
  5c76f4:	44 00 
  5c76f6:	8b 85 e8 fa ff ff    	mov    eax,DWORD PTR [rbp-0x518]
  5c76fc:	89 85 e4 fa ff ff    	mov    DWORD PTR [rbp-0x51c],eax
  5c7702:	8b 9d ec fa ff ff    	mov    ebx,DWORD PTR [rbp-0x514]
  5c7708:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c770f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7715:	be 22 01 00 00       	mov    esi,0x122
  5c771a:	48 89 c7             	mov    rdi,rax
  5c771d:	e8 ba 6f 04 00       	call   60e6dc
  5c7722:	05 00 00 01 00       	add    eax,0x10000
  5c7727:	89 c2                	mov    edx,eax
  5c7729:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7730:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c7733:	48 8d b5 e0 fa ff ff 	lea    rsi,[rbp-0x520]
  5c773a:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c7741:	00 
  5c7742:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c7749:	00 
  5c774a:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5c7750:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c7754:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c775b:	00 
  5c775c:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c7763:	00 
  5c7764:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c776b:	00 
  5c776c:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c776f:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c7775:	49 89 f0             	mov    r8,rsi
  5c7778:	b9 01 00 00 00       	mov    ecx,0x1
  5c777d:	89 c6                	mov    esi,eax
  5c777f:	48 8b 05 62 52 8c 01 	mov    rax,QWORD PTR [rip+0x18c5262]        # 1e8c9e8
  5c7786:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c778a:	e8 15 7c 14 00       	call   70f3a4
  5c778f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7796:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c779c:	be 25 01 00 00       	mov    esi,0x125
  5c77a1:	48 89 c7             	mov    rdi,rax
  5c77a4:	e8 91 d0 f0 ff       	call   4d483a
  5c77a9:	89 c7                	mov    edi,eax
  5c77ab:	e8 50 d2 f0 ff       	call   4d4a00
  5c77b0:	85 c0                	test   eax,eax
  5c77b2:	0f 95 c0             	setne  al
  5c77b5:	84 c0                	test   al,al
  5c77b7:	74 0a                	je     5c77c3
  5c77b9:	c7 85 00 fd ff ff 64 	mov    DWORD PTR [rbp-0x300],0x64
  5c77c0:	00 00 00 
  5c77c3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c77ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c77d0:	be 26 01 00 00       	mov    esi,0x126
  5c77d5:	48 89 c7             	mov    rdi,rax
  5c77d8:	e8 5d d0 f0 ff       	call   4d483a
  5c77dd:	89 c7                	mov    edi,eax
  5c77df:	e8 1c d2 f0 ff       	call   4d4a00
  5c77e4:	85 c0                	test   eax,eax
  5c77e6:	0f 95 c0             	setne  al
  5c77e9:	84 c0                	test   al,al
  5c77eb:	74 14                	je     5c7801
  5c77ed:	c7 85 fc fc ff ff 64 	mov    DWORD PTR [rbp-0x304],0x64
  5c77f4:	00 00 00 
  5c77f7:	c7 85 04 fd ff ff 12 	mov    DWORD PTR [rbp-0x2fc],0x12
  5c77fe:	00 00 00 
  5c7801:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7808:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c780e:	be 34 01 00 00       	mov    esi,0x134
  5c7813:	48 89 c7             	mov    rdi,rax
  5c7816:	e8 1f d0 f0 ff       	call   4d483a
  5c781b:	85 c0                	test   eax,eax
  5c781d:	7e 30                	jle    5c784f
  5c781f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7826:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5c7829:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c782f:	89 c6                	mov    esi,eax
  5c7831:	48 8b 05 90 6c 8c 01 	mov    rax,QWORD PTR [rip+0x18c6c90]        # 1e8e4c8
  5c7838:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5c783c:	e8 63 28 f0 ff       	call   4ca0a4
  5c7841:	3d c8 00 00 00       	cmp    eax,0xc8
  5c7846:	7f 07                	jg     5c784f
  5c7848:	b8 01 00 00 00       	mov    eax,0x1
  5c784d:	eb 05                	jmp    5c7854
  5c784f:	b8 00 00 00 00       	mov    eax,0x0
  5c7854:	84 c0                	test   al,al
  5c7856:	0f 84 23 02 00 00    	je     5c7a7f
  5c785c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7863:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7869:	be 34 01 00 00       	mov    esi,0x134
  5c786e:	48 89 c7             	mov    rdi,rax
  5c7871:	e8 c4 cf f0 ff       	call   4d483a
  5c7876:	89 85 54 fd ff ff    	mov    DWORD PTR [rbp-0x2ac],eax
  5c787c:	c7 85 58 fd ff ff 00 	mov    DWORD PTR [rbp-0x2a8],0x0
  5c7883:	00 00 00 
  5c7886:	c7 85 5c fd ff ff 00 	mov    DWORD PTR [rbp-0x2a4],0x0
  5c788d:	00 00 00 
  5c7890:	8b 85 54 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2ac]
  5c7896:	c1 e8 10             	shr    eax,0x10
  5c7899:	89 85 58 fd ff ff    	mov    DWORD PTR [rbp-0x2a8],eax
  5c789f:	8b 85 54 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2ac]
  5c78a5:	25 ff ff 00 00       	and    eax,0xffff
  5c78aa:	89 85 5c fd ff ff    	mov    DWORD PTR [rbp-0x2a4],eax
  5c78b0:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c78b7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c78bd:	be fc 00 00 00       	mov    esi,0xfc
  5c78c2:	48 89 c7             	mov    rdi,rax
  5c78c5:	e8 70 cf f0 ff       	call   4d483a
  5c78ca:	89 85 60 fd ff ff    	mov    DWORD PTR [rbp-0x2a0],eax
  5c78d0:	c7 85 64 fd ff ff 00 	mov    DWORD PTR [rbp-0x29c],0x0
  5c78d7:	00 00 00 
  5c78da:	8b 85 64 fd ff ff    	mov    eax,DWORD PTR [rbp-0x29c]
  5c78e0:	8b 95 60 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2a0]
  5c78e6:	89 d3                	mov    ebx,edx
  5c78e8:	29 c3                	sub    ebx,eax
  5c78ea:	89 d8                	mov    eax,ebx
  5c78ec:	89 85 14 fc ff ff    	mov    DWORD PTR [rbp-0x3ec],eax
  5c78f2:	c7 85 18 fc ff ff 64 	mov    DWORD PTR [rbp-0x3e8],0x64
  5c78f9:	00 00 00 
  5c78fc:	48 8d 95 14 fc ff ff 	lea    rdx,[rbp-0x3ec]
  5c7903:	48 8d 85 18 fc ff ff 	lea    rax,[rbp-0x3e8]
  5c790a:	48 89 d6             	mov    rsi,rdx
  5c790d:	48 89 c7             	mov    rdi,rax
  5c7910:	e8 56 08 01 00       	call   5d816b
  5c7915:	48 89 c2             	mov    rdx,rax
  5c7918:	c7 85 1c fc ff ff 00 	mov    DWORD PTR [rbp-0x3e4],0x0
  5c791f:	00 00 00 
  5c7922:	48 8d 85 1c fc ff ff 	lea    rax,[rbp-0x3e4]
  5c7929:	48 89 d6             	mov    rsi,rdx
  5c792c:	48 89 c7             	mov    rdi,rax
  5c792f:	e8 0c b1 ed ff       	call   4a2a40
  5c7934:	8b 00                	mov    eax,DWORD PTR [rax]
  5c7936:	89 85 60 fd ff ff    	mov    DWORD PTR [rbp-0x2a0],eax
  5c793c:	b8 64 00 00 00       	mov    eax,0x64
  5c7941:	2b 85 60 fd ff ff    	sub    eax,DWORD PTR [rbp-0x2a0]
  5c7947:	89 c1                	mov    ecx,eax
  5c7949:	0f af 8d 5c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x2a4]
  5c7950:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c7955:	89 c8                	mov    eax,ecx
  5c7957:	f7 ea                	imul   edx
  5c7959:	c1 fa 05             	sar    edx,0x5
  5c795c:	89 c8                	mov    eax,ecx
  5c795e:	c1 f8 1f             	sar    eax,0x1f
  5c7961:	89 d1                	mov    ecx,edx
  5c7963:	29 c1                	sub    ecx,eax
  5c7965:	89 c8                	mov    eax,ecx
  5c7967:	89 85 5c fd ff ff    	mov    DWORD PTR [rbp-0x2a4],eax
  5c796d:	8b 85 5c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2a4]
  5c7973:	89 c7                	mov    edi,eax
  5c7975:	e8 86 d0 f0 ff       	call   4d4a00
  5c797a:	85 c0                	test   eax,eax
  5c797c:	74 10                	je     5c798e
  5c797e:	83 bd 58 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2a8],0x0
  5c7985:	7e 07                	jle    5c798e
  5c7987:	b8 01 00 00 00       	mov    eax,0x1
  5c798c:	eb 05                	jmp    5c7993
  5c798e:	b8 00 00 00 00       	mov    eax,0x0
  5c7993:	84 c0                	test   al,al
  5c7995:	0f 84 e4 00 00 00    	je     5c7a7f
  5c799b:	c7 85 dc fa ff ff 00 	mov    DWORD PTR [rbp-0x524],0x0
  5c79a2:	00 00 00 
  5c79a5:	c7 85 d8 fa ff ff 00 	mov    DWORD PTR [rbp-0x528],0x0
  5c79ac:	00 00 00 
  5c79af:	c7 85 d4 fa ff ff 00 	mov    DWORD PTR [rbp-0x52c],0x0
  5c79b6:	00 00 00 
  5c79b9:	c7 85 d0 fa ff ff 00 	mov    DWORD PTR [rbp-0x530],0x0
  5c79c0:	00 00 00 
  5c79c3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c79ca:	48 8d 95 d8 fa ff ff 	lea    rdx,[rbp-0x528]
  5c79d1:	48 8d 8d dc fa ff ff 	lea    rcx,[rbp-0x524]
  5c79d8:	48 89 ce             	mov    rsi,rcx
  5c79db:	48 89 c7             	mov    rdi,rax
  5c79de:	e8 a7 82 03 00       	call   5ffc8a
  5c79e3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c79ea:	48 8d 95 d0 fa ff ff 	lea    rdx,[rbp-0x530]
  5c79f1:	48 8d 8d d4 fa ff ff 	lea    rcx,[rbp-0x52c]
  5c79f8:	48 89 ce             	mov    rsi,rcx
  5c79fb:	48 89 c7             	mov    rdi,rax
  5c79fe:	e8 87 82 03 00       	call   5ffc8a
  5c7a03:	8b 8d d8 fa ff ff    	mov    ecx,DWORD PTR [rbp-0x528]
  5c7a09:	8b 95 dc fa ff ff    	mov    edx,DWORD PTR [rbp-0x524]
  5c7a0f:	8b 9d d0 fa ff ff    	mov    ebx,DWORD PTR [rbp-0x530]
  5c7a15:	8b 85 d4 fa ff ff    	mov    eax,DWORD PTR [rbp-0x52c]
  5c7a1b:	89 de                	mov    esi,ebx
  5c7a1d:	89 c7                	mov    edi,eax
  5c7a1f:	e8 5d f3 f4 ff       	call   516d81
  5c7a24:	89 85 68 fd ff ff    	mov    DWORD PTR [rbp-0x298],eax
  5c7a2a:	83 bd 68 fd ff ff 00 	cmp    DWORD PTR [rbp-0x298],0x0
  5c7a31:	78 4c                	js     5c7a7f
  5c7a33:	83 bd 68 fd ff ff 3f 	cmp    DWORD PTR [rbp-0x298],0x3f
  5c7a3a:	7f 43                	jg     5c7a7f
  5c7a3c:	8b 8d 58 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2a8]
  5c7a42:	8b 95 68 fd ff ff    	mov    edx,DWORD PTR [rbp-0x298]
  5c7a48:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7a4f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c7a56:	00 
  5c7a57:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7a5e:	00 
  5c7a5f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5c7a66:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c7a6c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c7a72:	be 0a 00 00 00       	mov    esi,0xa
  5c7a77:	48 89 c7             	mov    rdi,rax
  5c7a7a:	e8 d3 4f fe ff       	call   5aca52
  5c7a7f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7a86:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7a8c:	be 8c 01 00 00       	mov    esi,0x18c
  5c7a91:	48 89 c7             	mov    rdi,rax
  5c7a94:	e8 a1 cd f0 ff       	call   4d483a
  5c7a99:	85 c0                	test   eax,eax
  5c7a9b:	74 30                	je     5c7acd
  5c7a9d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7aa4:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5c7aa7:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c7aad:	89 c6                	mov    esi,eax
  5c7aaf:	48 8b 05 12 6a 8c 01 	mov    rax,QWORD PTR [rip+0x18c6a12]        # 1e8e4c8
  5c7ab6:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5c7aba:	e8 e5 25 f0 ff       	call   4ca0a4
  5c7abf:	3d c8 00 00 00       	cmp    eax,0xc8
  5c7ac4:	7f 07                	jg     5c7acd
  5c7ac6:	b8 01 00 00 00       	mov    eax,0x1
  5c7acb:	eb 05                	jmp    5c7ad2
  5c7acd:	b8 00 00 00 00       	mov    eax,0x0
  5c7ad2:	84 c0                	test   al,al
  5c7ad4:	0f 84 23 02 00 00    	je     5c7cfd
  5c7ada:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7ae1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7ae7:	be 8c 01 00 00       	mov    esi,0x18c
  5c7aec:	48 89 c7             	mov    rdi,rax
  5c7aef:	e8 46 cd f0 ff       	call   4d483a
  5c7af4:	89 85 6c fd ff ff    	mov    DWORD PTR [rbp-0x294],eax
  5c7afa:	8b 85 6c fd ff ff    	mov    eax,DWORD PTR [rbp-0x294]
  5c7b00:	c1 e8 10             	shr    eax,0x10
  5c7b03:	89 85 cc fa ff ff    	mov    DWORD PTR [rbp-0x534],eax
  5c7b09:	8b 85 6c fd ff ff    	mov    eax,DWORD PTR [rbp-0x294]
  5c7b0f:	25 ff ff 00 00       	and    eax,0xffff
  5c7b14:	89 85 70 fd ff ff    	mov    DWORD PTR [rbp-0x290],eax
  5c7b1a:	83 bd 70 fd ff ff 00 	cmp    DWORD PTR [rbp-0x290],0x0
  5c7b21:	7f 29                	jg     5c7b4c
  5c7b23:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7b2a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7b30:	b9 00 00 00 00       	mov    ecx,0x0
  5c7b35:	ba 00 00 00 00       	mov    edx,0x0
  5c7b3a:	be 8c 01 00 00       	mov    esi,0x18c
  5c7b3f:	48 89 c7             	mov    rdi,rax
  5c7b42:	e8 99 30 04 00       	call   60abe0
  5c7b47:	e9 b1 01 00 00       	jmp    5c7cfd
  5c7b4c:	83 ad 70 fd ff ff 01 	sub    DWORD PTR [rbp-0x290],0x1
  5c7b53:	8b 85 cc fa ff ff    	mov    eax,DWORD PTR [rbp-0x534]
  5c7b59:	c1 e0 10             	shl    eax,0x10
  5c7b5c:	03 85 70 fd ff ff    	add    eax,DWORD PTR [rbp-0x290]
  5c7b62:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c7b69:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5c7b70:	b9 00 00 00 00       	mov    ecx,0x0
  5c7b75:	89 c2                	mov    edx,eax
  5c7b77:	be 8c 01 00 00       	mov    esi,0x18c
  5c7b7c:	48 89 df             	mov    rdi,rbx
  5c7b7f:	e8 5c 30 04 00       	call   60abe0
  5c7b84:	c7 85 c8 fa ff ff 00 	mov    DWORD PTR [rbp-0x538],0x0
  5c7b8b:	00 00 00 
  5c7b8e:	48 8b 9d f8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x708]
  5c7b95:	48 8d 8d cc fa ff ff 	lea    rcx,[rbp-0x534]
  5c7b9c:	48 8d 95 c8 fa ff ff 	lea    rdx,[rbp-0x538]
  5c7ba3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7baa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7bb1:	00 
  5c7bb2:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c7bb9:	00 
  5c7bba:	49 89 d9             	mov    r9,rbx
  5c7bbd:	49 89 c8             	mov    r8,rcx
  5c7bc0:	48 89 d1             	mov    rcx,rdx
  5c7bc3:	48 89 c2             	mov    rdx,rax
  5c7bc6:	be 68 00 00 00       	mov    esi,0x68
  5c7bcb:	48 8b 05 16 4e 8c 01 	mov    rax,QWORD PTR [rip+0x18c4e16]        # 1e8c9e8
  5c7bd2:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7bd6:	e8 47 93 14 00       	call   710f22
  5c7bdb:	85 c0                	test   eax,eax
  5c7bdd:	74 58                	je     5c7c37
  5c7bdf:	48 8b 9d f8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x708]
  5c7be6:	48 8d 8d cc fa ff ff 	lea    rcx,[rbp-0x534]
  5c7bed:	48 8d 95 c8 fa ff ff 	lea    rdx,[rbp-0x538]
  5c7bf4:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7bfb:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7c02:	00 
  5c7c03:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c7c0a:	00 
  5c7c0b:	49 89 d9             	mov    r9,rbx
  5c7c0e:	49 89 c8             	mov    r8,rcx
  5c7c11:	48 89 d1             	mov    rcx,rdx
  5c7c14:	48 89 c2             	mov    rdx,rax
  5c7c17:	be 07 01 00 00       	mov    esi,0x107
  5c7c1c:	48 8b 05 c5 4d 8c 01 	mov    rax,QWORD PTR [rip+0x18c4dc5]        # 1e8c9e8
  5c7c23:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7c27:	e8 f6 92 14 00       	call   710f22
  5c7c2c:	85 c0                	test   eax,eax
  5c7c2e:	74 07                	je     5c7c37
  5c7c30:	b8 01 00 00 00       	mov    eax,0x1
  5c7c35:	eb 05                	jmp    5c7c3c
  5c7c37:	b8 00 00 00 00       	mov    eax,0x0
  5c7c3c:	84 c0                	test   al,al
  5c7c3e:	0f 84 b9 00 00 00    	je     5c7cfd
  5c7c44:	66 c7 85 b0 fa ff ff 	mov    WORD PTR [rbp-0x550],0x68
  5c7c4b:	68 00 
  5c7c4d:	8b 85 c8 fa ff ff    	mov    eax,DWORD PTR [rbp-0x538]
  5c7c53:	89 85 b4 fa ff ff    	mov    DWORD PTR [rbp-0x54c],eax
  5c7c59:	66 c7 85 b8 fa ff ff 	mov    WORD PTR [rbp-0x548],0x107
  5c7c60:	07 01 
  5c7c62:	8b 85 c8 fa ff ff    	mov    eax,DWORD PTR [rbp-0x538]
  5c7c68:	89 85 bc fa ff ff    	mov    DWORD PTR [rbp-0x544],eax
  5c7c6e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7c75:	44 8b 60 0c          	mov    r12d,DWORD PTR [rax+0xc]
  5c7c79:	8b 9d cc fa ff ff    	mov    ebx,DWORD PTR [rbp-0x534]
  5c7c7f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7c86:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7c8c:	be b1 01 00 00       	mov    esi,0x1b1
  5c7c91:	48 89 c7             	mov    rdi,rax
  5c7c94:	e8 43 6a 04 00       	call   60e6dc
  5c7c99:	05 00 00 01 00       	add    eax,0x10000
  5c7c9e:	89 c2                	mov    edx,eax
  5c7ca0:	48 8d 8d b0 fa ff ff 	lea    rcx,[rbp-0x550]
  5c7ca7:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c7cad:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c7cb4:	00 
  5c7cb5:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c7cbc:	00 
  5c7cbd:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
  5c7cc2:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c7cc9:	00 
  5c7cca:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c7cd1:	00 
  5c7cd2:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c7cd9:	00 
  5c7cda:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c7cdd:	41 b9 02 00 00 00    	mov    r9d,0x2
  5c7ce3:	49 89 c8             	mov    r8,rcx
  5c7ce6:	b9 01 00 00 00       	mov    ecx,0x1
  5c7ceb:	89 c6                	mov    esi,eax
  5c7ced:	48 8b 05 f4 4c 8c 01 	mov    rax,QWORD PTR [rip+0x18c4cf4]        # 1e8c9e8
  5c7cf4:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7cf8:	e8 a7 76 14 00       	call   70f3a4
  5c7cfd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7d04:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7d0a:	be 60 01 00 00       	mov    esi,0x160
  5c7d0f:	48 89 c7             	mov    rdi,rax
  5c7d12:	e8 23 cb f0 ff       	call   4d483a
  5c7d17:	85 c0                	test   eax,eax
  5c7d19:	74 30                	je     5c7d4b
  5c7d1b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7d22:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5c7d25:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c7d2b:	89 c6                	mov    esi,eax
  5c7d2d:	48 8b 05 94 67 8c 01 	mov    rax,QWORD PTR [rip+0x18c6794]        # 1e8e4c8
  5c7d34:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5c7d38:	e8 67 23 f0 ff       	call   4ca0a4
  5c7d3d:	3d c8 00 00 00       	cmp    eax,0xc8
  5c7d42:	7f 07                	jg     5c7d4b
  5c7d44:	b8 01 00 00 00       	mov    eax,0x1
  5c7d49:	eb 05                	jmp    5c7d50
  5c7d4b:	b8 00 00 00 00       	mov    eax,0x0
  5c7d50:	84 c0                	test   al,al
  5c7d52:	0f 84 c7 01 00 00    	je     5c7f1f
  5c7d58:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7d5f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7d65:	be 60 01 00 00       	mov    esi,0x160
  5c7d6a:	48 89 c7             	mov    rdi,rax
  5c7d6d:	e8 c8 ca f0 ff       	call   4d483a
  5c7d72:	89 85 74 fd ff ff    	mov    DWORD PTR [rbp-0x28c],eax
  5c7d78:	c7 85 ac fa ff ff 00 	mov    DWORD PTR [rbp-0x554],0x0
  5c7d7f:	00 00 00 
  5c7d82:	c7 85 78 fd ff ff 00 	mov    DWORD PTR [rbp-0x288],0x0
  5c7d89:	00 00 00 
  5c7d8c:	8b 85 74 fd ff ff    	mov    eax,DWORD PTR [rbp-0x28c]
  5c7d92:	c1 e8 10             	shr    eax,0x10
  5c7d95:	89 c2                	mov    edx,eax
  5c7d97:	48 8b 05 2a 67 8c 01 	mov    rax,QWORD PTR [rip+0x18c672a]        # 1e8e4c8
  5c7d9e:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  5c7da4:	0f af c2             	imul   eax,edx
  5c7da7:	89 85 ac fa ff ff    	mov    DWORD PTR [rbp-0x554],eax
  5c7dad:	8b 85 74 fd ff ff    	mov    eax,DWORD PTR [rbp-0x28c]
  5c7db3:	25 ff ff 00 00       	and    eax,0xffff
  5c7db8:	89 85 78 fd ff ff    	mov    DWORD PTR [rbp-0x288],eax
  5c7dbe:	e8 25 41 e8 ff       	call   44bee8
  5c7dc3:	89 c2                	mov    edx,eax
  5c7dc5:	c1 fa 1f             	sar    edx,0x1f
  5c7dc8:	89 d1                	mov    ecx,edx
  5c7dca:	31 c1                	xor    ecx,eax
  5c7dcc:	29 d1                	sub    ecx,edx
  5c7dce:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5c7dd3:	89 c8                	mov    eax,ecx
  5c7dd5:	f7 ea                	imul   edx
  5c7dd7:	c1 fa 06             	sar    edx,0x6
  5c7dda:	89 c8                	mov    eax,ecx
  5c7ddc:	c1 f8 1f             	sar    eax,0x1f
  5c7ddf:	89 d3                	mov    ebx,edx
  5c7de1:	29 c3                	sub    ebx,eax
  5c7de3:	89 d8                	mov    eax,ebx
  5c7de5:	69 c0 e8 03 00 00    	imul   eax,eax,0x3e8
  5c7deb:	89 ca                	mov    edx,ecx
  5c7ded:	29 c2                	sub    edx,eax
  5c7def:	89 d0                	mov    eax,edx
  5c7df1:	3b 85 78 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x288]
  5c7df7:	7d 11                	jge    5c7e0a
  5c7df9:	8b 85 ac fa ff ff    	mov    eax,DWORD PTR [rbp-0x554]
  5c7dff:	85 c0                	test   eax,eax
  5c7e01:	7e 07                	jle    5c7e0a
  5c7e03:	b8 01 00 00 00       	mov    eax,0x1
  5c7e08:	eb 05                	jmp    5c7e0f
  5c7e0a:	b8 00 00 00 00       	mov    eax,0x0
  5c7e0f:	84 c0                	test   al,al
  5c7e11:	0f 84 08 01 00 00    	je     5c7f1f
  5c7e17:	c7 85 a8 fa ff ff 00 	mov    DWORD PTR [rbp-0x558],0x0
  5c7e1e:	00 00 00 
  5c7e21:	48 8b 9d f8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x708]
  5c7e28:	48 8d 8d ac fa ff ff 	lea    rcx,[rbp-0x554]
  5c7e2f:	48 8d 95 a8 fa ff ff 	lea    rdx,[rbp-0x558]
  5c7e36:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7e3d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7e44:	00 
  5c7e45:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c7e4c:	00 
  5c7e4d:	49 89 d9             	mov    r9,rbx
  5c7e50:	49 89 c8             	mov    r8,rcx
  5c7e53:	48 89 d1             	mov    rcx,rdx
  5c7e56:	48 89 c2             	mov    rdx,rax
  5c7e59:	be 65 00 00 00       	mov    esi,0x65
  5c7e5e:	48 8b 05 83 4b 8c 01 	mov    rax,QWORD PTR [rip+0x18c4b83]        # 1e8c9e8
  5c7e65:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7e69:	e8 b4 90 14 00       	call   710f22
  5c7e6e:	85 c0                	test   eax,eax
  5c7e70:	0f 95 c0             	setne  al
  5c7e73:	84 c0                	test   al,al
  5c7e75:	0f 84 a4 00 00 00    	je     5c7f1f
  5c7e7b:	66 c7 85 a0 fa ff ff 	mov    WORD PTR [rbp-0x560],0x65
  5c7e82:	65 00 
  5c7e84:	8b 85 a8 fa ff ff    	mov    eax,DWORD PTR [rbp-0x558]
  5c7e8a:	89 85 a4 fa ff ff    	mov    DWORD PTR [rbp-0x55c],eax
  5c7e90:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7e97:	44 8b 60 0c          	mov    r12d,DWORD PTR [rax+0xc]
  5c7e9b:	8b 9d ac fa ff ff    	mov    ebx,DWORD PTR [rbp-0x554]
  5c7ea1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7ea8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7eae:	be 58 01 00 00       	mov    esi,0x158
  5c7eb3:	48 89 c7             	mov    rdi,rax
  5c7eb6:	e8 21 68 04 00       	call   60e6dc
  5c7ebb:	05 00 00 01 00       	add    eax,0x10000
  5c7ec0:	89 c2                	mov    edx,eax
  5c7ec2:	48 8d 8d a0 fa ff ff 	lea    rcx,[rbp-0x560]
  5c7ec9:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c7ecf:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c7ed6:	00 
  5c7ed7:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c7ede:	00 
  5c7edf:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
  5c7ee4:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c7eeb:	00 
  5c7eec:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c7ef3:	00 
  5c7ef4:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c7efb:	00 
  5c7efc:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c7eff:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c7f05:	49 89 c8             	mov    r8,rcx
  5c7f08:	b9 01 00 00 00       	mov    ecx,0x1
  5c7f0d:	89 c6                	mov    esi,eax
  5c7f0f:	48 8b 05 d2 4a 8c 01 	mov    rax,QWORD PTR [rip+0x18c4ad2]        # 1e8c9e8
  5c7f16:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7f1a:	e8 85 74 14 00       	call   70f3a4
  5c7f1f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7f26:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7f2c:	be 7f 01 00 00       	mov    esi,0x17f
  5c7f31:	48 89 c7             	mov    rdi,rax
  5c7f34:	e8 01 c9 f0 ff       	call   4d483a
  5c7f39:	85 c0                	test   eax,eax
  5c7f3b:	74 30                	je     5c7f6d
  5c7f3d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7f44:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5c7f47:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c7f4d:	89 c6                	mov    esi,eax
  5c7f4f:	48 8b 05 72 65 8c 01 	mov    rax,QWORD PTR [rip+0x18c6572]        # 1e8e4c8
  5c7f56:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5c7f5a:	e8 45 21 f0 ff       	call   4ca0a4
  5c7f5f:	3d c8 00 00 00       	cmp    eax,0xc8
  5c7f64:	7f 07                	jg     5c7f6d
  5c7f66:	b8 01 00 00 00       	mov    eax,0x1
  5c7f6b:	eb 05                	jmp    5c7f72
  5c7f6d:	b8 00 00 00 00       	mov    eax,0x0
  5c7f72:	84 c0                	test   al,al
  5c7f74:	0f 84 28 01 00 00    	je     5c80a2
  5c7f7a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7f81:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7f87:	be 7f 01 00 00       	mov    esi,0x17f
  5c7f8c:	48 89 c7             	mov    rdi,rax
  5c7f8f:	e8 a6 c8 f0 ff       	call   4d483a
  5c7f94:	89 85 9c fa ff ff    	mov    DWORD PTR [rbp-0x564],eax
  5c7f9a:	c7 85 98 fa ff ff 24 	mov    DWORD PTR [rbp-0x568],0x24
  5c7fa1:	00 00 00 
  5c7fa4:	48 8b 9d f8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x708]
  5c7fab:	48 8d 8d 98 fa ff ff 	lea    rcx,[rbp-0x568]
  5c7fb2:	48 8d 95 9c fa ff ff 	lea    rdx,[rbp-0x564]
  5c7fb9:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7fc0:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7fc7:	00 
  5c7fc8:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c7fcf:	00 
  5c7fd0:	49 89 d9             	mov    r9,rbx
  5c7fd3:	49 89 c8             	mov    r8,rcx
  5c7fd6:	48 89 d1             	mov    rcx,rdx
  5c7fd9:	48 89 c2             	mov    rdx,rax
  5c7fdc:	be 44 00 00 00       	mov    esi,0x44
  5c7fe1:	48 8b 05 00 4a 8c 01 	mov    rax,QWORD PTR [rip+0x18c4a00]        # 1e8c9e8
  5c7fe8:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c7fec:	e8 31 8f 14 00       	call   710f22
  5c7ff1:	85 c0                	test   eax,eax
  5c7ff3:	0f 95 c0             	setne  al
  5c7ff6:	84 c0                	test   al,al
  5c7ff8:	0f 84 a4 00 00 00    	je     5c80a2
  5c7ffe:	66 c7 85 90 fa ff ff 	mov    WORD PTR [rbp-0x570],0x44
  5c8005:	44 00 
  5c8007:	8b 85 9c fa ff ff    	mov    eax,DWORD PTR [rbp-0x564]
  5c800d:	89 85 94 fa ff ff    	mov    DWORD PTR [rbp-0x56c],eax
  5c8013:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c801a:	44 8b 60 0c          	mov    r12d,DWORD PTR [rax+0xc]
  5c801e:	8b 9d 98 fa ff ff    	mov    ebx,DWORD PTR [rbp-0x568]
  5c8024:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c802b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8031:	be 95 01 00 00       	mov    esi,0x195
  5c8036:	48 89 c7             	mov    rdi,rax
  5c8039:	e8 9e 66 04 00       	call   60e6dc
  5c803e:	05 00 00 01 00       	add    eax,0x10000
  5c8043:	89 c2                	mov    edx,eax
  5c8045:	48 8d 8d 90 fa ff ff 	lea    rcx,[rbp-0x570]
  5c804c:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c8052:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c8059:	00 
  5c805a:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c8061:	00 
  5c8062:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
  5c8067:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c806e:	00 
  5c806f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c8076:	00 
  5c8077:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c807e:	00 
  5c807f:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c8082:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c8088:	49 89 c8             	mov    r8,rcx
  5c808b:	b9 01 00 00 00       	mov    ecx,0x1
  5c8090:	89 c6                	mov    esi,eax
  5c8092:	48 8b 05 4f 49 8c 01 	mov    rax,QWORD PTR [rip+0x18c494f]        # 1e8c9e8
  5c8099:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c809d:	e8 02 73 14 00       	call   70f3a4
  5c80a2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c80a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c80af:	be 80 01 00 00       	mov    esi,0x180
  5c80b4:	48 89 c7             	mov    rdi,rax
  5c80b7:	e8 7e c7 f0 ff       	call   4d483a
  5c80bc:	85 c0                	test   eax,eax
  5c80be:	74 30                	je     5c80f0
  5c80c0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c80c7:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5c80ca:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c80d0:	89 c6                	mov    esi,eax
  5c80d2:	48 8b 05 ef 63 8c 01 	mov    rax,QWORD PTR [rip+0x18c63ef]        # 1e8e4c8
  5c80d9:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5c80dd:	e8 c2 1f f0 ff       	call   4ca0a4
  5c80e2:	3d c8 00 00 00       	cmp    eax,0xc8
  5c80e7:	7f 07                	jg     5c80f0
  5c80e9:	b8 01 00 00 00       	mov    eax,0x1
  5c80ee:	eb 05                	jmp    5c80f5
  5c80f0:	b8 00 00 00 00       	mov    eax,0x0
  5c80f5:	84 c0                	test   al,al
  5c80f7:	0f 84 3d 01 00 00    	je     5c823a
  5c80fd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8104:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c810a:	be 80 01 00 00       	mov    esi,0x180
  5c810f:	48 89 c7             	mov    rdi,rax
  5c8112:	e8 23 c7 f0 ff       	call   4d483a
  5c8117:	89 85 8c fa ff ff    	mov    DWORD PTR [rbp-0x574],eax
  5c811d:	c7 85 88 fa ff ff 24 	mov    DWORD PTR [rbp-0x578],0x24
  5c8124:	00 00 00 
  5c8127:	48 8b 9d f8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x708]
  5c812e:	48 8d 8d 88 fa ff ff 	lea    rcx,[rbp-0x578]
  5c8135:	48 8d 95 8c fa ff ff 	lea    rdx,[rbp-0x574]
  5c813c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8143:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c814a:	00 
  5c814b:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c8152:	00 
  5c8153:	49 89 d9             	mov    r9,rbx
  5c8156:	49 89 c8             	mov    r8,rcx
  5c8159:	48 89 d1             	mov    rcx,rdx
  5c815c:	48 89 c2             	mov    rdx,rax
  5c815f:	be ea 00 00 00       	mov    esi,0xea
  5c8164:	48 8b 05 7d 48 8c 01 	mov    rax,QWORD PTR [rip+0x18c487d]        # 1e8c9e8
  5c816b:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c816f:	e8 ae 8d 14 00       	call   710f22
  5c8174:	85 c0                	test   eax,eax
  5c8176:	0f 95 c0             	setne  al
  5c8179:	84 c0                	test   al,al
  5c817b:	0f 84 b9 00 00 00    	je     5c823a
  5c8181:	66 c7 85 70 fa ff ff 	mov    WORD PTR [rbp-0x590],0xea
  5c8188:	ea 00 
  5c818a:	8b 85 8c fa ff ff    	mov    eax,DWORD PTR [rbp-0x574]
  5c8190:	89 85 74 fa ff ff    	mov    DWORD PTR [rbp-0x58c],eax
  5c8196:	66 c7 85 78 fa ff ff 	mov    WORD PTR [rbp-0x588],0x4b
  5c819d:	4b 00 
  5c819f:	8b 85 8c fa ff ff    	mov    eax,DWORD PTR [rbp-0x574]
  5c81a5:	89 85 7c fa ff ff    	mov    DWORD PTR [rbp-0x584],eax
  5c81ab:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c81b2:	44 8b 60 0c          	mov    r12d,DWORD PTR [rax+0xc]
  5c81b6:	8b 9d 88 fa ff ff    	mov    ebx,DWORD PTR [rbp-0x578]
  5c81bc:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c81c3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c81c9:	be 96 01 00 00       	mov    esi,0x196
  5c81ce:	48 89 c7             	mov    rdi,rax
  5c81d1:	e8 06 65 04 00       	call   60e6dc
  5c81d6:	05 00 00 01 00       	add    eax,0x10000
  5c81db:	89 c2                	mov    edx,eax
  5c81dd:	48 8d 8d 70 fa ff ff 	lea    rcx,[rbp-0x590]
  5c81e4:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c81ea:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c81f1:	00 
  5c81f2:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c81f9:	00 
  5c81fa:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
  5c81ff:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c8206:	00 
  5c8207:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c820e:	00 
  5c820f:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c8216:	00 
  5c8217:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c821a:	41 b9 02 00 00 00    	mov    r9d,0x2
  5c8220:	49 89 c8             	mov    r8,rcx
  5c8223:	b9 01 00 00 00       	mov    ecx,0x1
  5c8228:	89 c6                	mov    esi,eax
  5c822a:	48 8b 05 b7 47 8c 01 	mov    rax,QWORD PTR [rip+0x18c47b7]        # 1e8c9e8
  5c8231:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c8235:	e8 6a 71 14 00       	call   70f3a4
  5c823a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8241:	48 89 c7             	mov    rdi,rax
  5c8244:	e8 a5 1c ef ff       	call   4b9eee
  5c8249:	85 c0                	test   eax,eax
  5c824b:	0f 95 c0             	setne  al
  5c824e:	84 c0                	test   al,al
  5c8250:	0f 84 32 02 00 00    	je     5c8488
  5c8256:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c825d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8263:	be 2e 01 00 00       	mov    esi,0x12e
  5c8268:	48 89 c7             	mov    rdi,rax
  5c826b:	e8 ca c5 f0 ff       	call   4d483a
  5c8270:	85 c0                	test   eax,eax
  5c8272:	7e 25                	jle    5c8299
  5c8274:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c827b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8281:	be 30 01 00 00       	mov    esi,0x130
  5c8286:	48 89 c7             	mov    rdi,rax
  5c8289:	e8 ac c5 f0 ff       	call   4d483a
  5c828e:	85 c0                	test   eax,eax
  5c8290:	7e 07                	jle    5c8299
  5c8292:	b8 01 00 00 00       	mov    eax,0x1
  5c8297:	eb 05                	jmp    5c829e
  5c8299:	b8 00 00 00 00       	mov    eax,0x0
  5c829e:	84 c0                	test   al,al
  5c82a0:	0f 84 c9 00 00 00    	je     5c836f
  5c82a6:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c82ad:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c82b3:	be 2e 01 00 00       	mov    esi,0x12e
  5c82b8:	48 89 c7             	mov    rdi,rax
  5c82bb:	e8 7a c5 f0 ff       	call   4d483a
  5c82c0:	89 c7                	mov    edi,eax
  5c82c2:	e8 39 c7 f0 ff       	call   4d4a00
  5c82c7:	85 c0                	test   eax,eax
  5c82c9:	0f 95 c0             	setne  al
  5c82cc:	84 c0                	test   al,al
  5c82ce:	0f 84 9b 00 00 00    	je     5c836f
  5c82d4:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c82db:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c82e1:	be 30 01 00 00       	mov    esi,0x130
  5c82e6:	48 89 c7             	mov    rdi,rax
  5c82e9:	e8 4c c5 f0 ff       	call   4d483a
  5c82ee:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c82f5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5c82fc:	b9 01 00 00 00       	mov    ecx,0x1
  5c8301:	89 c2                	mov    edx,eax
  5c8303:	be 03 00 00 00       	mov    esi,0x3
  5c8308:	48 89 df             	mov    rdi,rbx
  5c830b:	e8 d0 28 04 00       	call   60abe0
  5c8310:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8317:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c831d:	be 03 00 00 00       	mov    esi,0x3
  5c8322:	48 89 c7             	mov    rdi,rax
  5c8325:	e8 10 c5 f0 ff       	call   4d483a
  5c832a:	3d 60 ea 00 00       	cmp    eax,0xea60
  5c832f:	0f 9f c0             	setg   al
  5c8332:	84 c0                	test   al,al
  5c8334:	74 24                	je     5c835a
  5c8336:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c833d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8343:	b9 00 00 00 00       	mov    ecx,0x0
  5c8348:	ba 60 ea 00 00       	mov    edx,0xea60
  5c834d:	be 03 00 00 00       	mov    esi,0x3
  5c8352:	48 89 c7             	mov    rdi,rax
  5c8355:	e8 86 28 04 00       	call   60abe0
  5c835a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8361:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8367:	48 89 c7             	mov    rdi,rax
  5c836a:	e8 ad ef 03 00       	call   60731c
  5c836f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8376:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c837c:	be 2f 01 00 00       	mov    esi,0x12f
  5c8381:	48 89 c7             	mov    rdi,rax
  5c8384:	e8 b1 c4 f0 ff       	call   4d483a
  5c8389:	85 c0                	test   eax,eax
  5c838b:	7e 25                	jle    5c83b2
  5c838d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8394:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c839a:	be 31 01 00 00       	mov    esi,0x131
  5c839f:	48 89 c7             	mov    rdi,rax
  5c83a2:	e8 93 c4 f0 ff       	call   4d483a
  5c83a7:	85 c0                	test   eax,eax
  5c83a9:	7e 07                	jle    5c83b2
  5c83ab:	b8 01 00 00 00       	mov    eax,0x1
  5c83b0:	eb 05                	jmp    5c83b7
  5c83b2:	b8 00 00 00 00       	mov    eax,0x0
  5c83b7:	84 c0                	test   al,al
  5c83b9:	0f 84 c9 00 00 00    	je     5c8488
  5c83bf:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c83c6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c83cc:	be 2f 01 00 00       	mov    esi,0x12f
  5c83d1:	48 89 c7             	mov    rdi,rax
  5c83d4:	e8 61 c4 f0 ff       	call   4d483a
  5c83d9:	89 c7                	mov    edi,eax
  5c83db:	e8 20 c6 f0 ff       	call   4d4a00
  5c83e0:	85 c0                	test   eax,eax
  5c83e2:	0f 95 c0             	setne  al
  5c83e5:	84 c0                	test   al,al
  5c83e7:	0f 84 9b 00 00 00    	je     5c8488
  5c83ed:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c83f4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c83fa:	be 31 01 00 00       	mov    esi,0x131
  5c83ff:	48 89 c7             	mov    rdi,rax
  5c8402:	e8 33 c4 f0 ff       	call   4d483a
  5c8407:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c840e:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5c8415:	b9 01 00 00 00       	mov    ecx,0x1
  5c841a:	89 c2                	mov    edx,eax
  5c841c:	be 04 00 00 00       	mov    esi,0x4
  5c8421:	48 89 df             	mov    rdi,rbx
  5c8424:	e8 b7 27 04 00       	call   60abe0
  5c8429:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8430:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8436:	be 04 00 00 00       	mov    esi,0x4
  5c843b:	48 89 c7             	mov    rdi,rax
  5c843e:	e8 f7 c3 f0 ff       	call   4d483a
  5c8443:	3d 60 ea 00 00       	cmp    eax,0xea60
  5c8448:	0f 9f c0             	setg   al
  5c844b:	84 c0                	test   al,al
  5c844d:	74 24                	je     5c8473
  5c844f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8456:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c845c:	b9 00 00 00 00       	mov    ecx,0x0
  5c8461:	ba 60 ea 00 00       	mov    edx,0xea60
  5c8466:	be 04 00 00 00       	mov    esi,0x4
  5c846b:	48 89 c7             	mov    rdi,rax
  5c846e:	e8 6d 27 04 00       	call   60abe0
  5c8473:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c847a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8480:	48 89 c7             	mov    rdi,rax
  5c8483:	e8 94 ee 03 00       	call   60731c
  5c8488:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c848f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8495:	be 67 01 00 00       	mov    esi,0x167
  5c849a:	48 89 c7             	mov    rdi,rax
  5c849d:	e8 98 c3 f0 ff       	call   4d483a
  5c84a2:	85 c0                	test   eax,eax
  5c84a4:	0f 95 c0             	setne  al
  5c84a7:	84 c0                	test   al,al
  5c84a9:	0f 84 8c 01 00 00    	je     5c863b
  5c84af:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c84b6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c84bc:	be 67 01 00 00       	mov    esi,0x167
  5c84c1:	48 89 c7             	mov    rdi,rax
  5c84c4:	e8 71 c3 f0 ff       	call   4d483a
  5c84c9:	89 85 7c fd ff ff    	mov    DWORD PTR [rbp-0x284],eax
  5c84cf:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c84d6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c84dc:	be 65 01 00 00       	mov    esi,0x165
  5c84e1:	48 89 c7             	mov    rdi,rax
  5c84e4:	e8 f3 61 04 00       	call   60e6dc
  5c84e9:	89 85 80 fd ff ff    	mov    DWORD PTR [rbp-0x280],eax
  5c84ef:	8b 85 7c fd ff ff    	mov    eax,DWORD PTR [rbp-0x284]
  5c84f5:	25 ff ff 00 00       	and    eax,0xffff
  5c84fa:	89 85 84 fd ff ff    	mov    DWORD PTR [rbp-0x27c],eax
  5c8500:	8b 85 7c fd ff ff    	mov    eax,DWORD PTR [rbp-0x284]
  5c8506:	c1 e8 10             	shr    eax,0x10
  5c8509:	89 85 88 fd ff ff    	mov    DWORD PTR [rbp-0x278],eax
  5c850f:	66 c7 85 60 fa ff ff 	mov    WORD PTR [rbp-0x5a0],0x168
  5c8516:	68 01 
  5c8518:	8b 85 80 fd ff ff    	mov    eax,DWORD PTR [rbp-0x280]
  5c851e:	05 00 00 01 00       	add    eax,0x10000
  5c8523:	89 c3                	mov    ebx,eax
  5c8525:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c852c:	48 89 c7             	mov    rdi,rax
  5c852f:	e8 88 c3 f0 ff       	call   4d48bc
  5c8534:	48 8d 8d 60 fa ff ff 	lea    rcx,[rbp-0x5a0]
  5c853b:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c8542:	00 
  5c8543:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c854a:	00 
  5c854b:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  5c8552:	00 
  5c8553:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c855a:	00 
  5c855b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c8562:	00 
  5c8563:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c856a:	00 
  5c856b:	8b 95 84 fd ff ff    	mov    edx,DWORD PTR [rbp-0x27c]
  5c8571:	89 14 24             	mov    DWORD PTR [rsp],edx
  5c8574:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c857a:	49 89 c8             	mov    r8,rcx
  5c857d:	b9 01 00 00 00       	mov    ecx,0x1
  5c8582:	89 da                	mov    edx,ebx
  5c8584:	89 c6                	mov    esi,eax
  5c8586:	48 8b 05 5b 44 8c 01 	mov    rax,QWORD PTR [rip+0x18c445b]        # 1e8c9e8
  5c858d:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c8591:	e8 0e 6e 14 00       	call   70f3a4
  5c8596:	66 c7 85 50 fa ff ff 	mov    WORD PTR [rbp-0x5b0],0x107
  5c859d:	07 01 
  5c859f:	8b 85 80 fd ff ff    	mov    eax,DWORD PTR [rbp-0x280]
  5c85a5:	05 00 00 01 00       	add    eax,0x10000
  5c85aa:	89 c3                	mov    ebx,eax
  5c85ac:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c85b3:	48 89 c7             	mov    rdi,rax
  5c85b6:	e8 01 c3 f0 ff       	call   4d48bc
  5c85bb:	48 8d 8d 50 fa ff ff 	lea    rcx,[rbp-0x5b0]
  5c85c2:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c85c9:	00 
  5c85ca:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c85d1:	00 
  5c85d2:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  5c85d9:	00 
  5c85da:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c85e1:	00 
  5c85e2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c85e9:	00 
  5c85ea:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c85f1:	00 
  5c85f2:	8b 95 88 fd ff ff    	mov    edx,DWORD PTR [rbp-0x278]
  5c85f8:	89 14 24             	mov    DWORD PTR [rsp],edx
  5c85fb:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c8601:	49 89 c8             	mov    r8,rcx
  5c8604:	b9 01 00 00 00       	mov    ecx,0x1
  5c8609:	89 da                	mov    edx,ebx
  5c860b:	89 c6                	mov    esi,eax
  5c860d:	48 8b 05 d4 43 8c 01 	mov    rax,QWORD PTR [rip+0x18c43d4]        # 1e8c9e8
  5c8614:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c8618:	e8 87 6d 14 00       	call   70f3a4
  5c861d:	8b 85 80 fd ff ff    	mov    eax,DWORD PTR [rbp-0x280]
  5c8623:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c862a:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c8631:	89 c6                	mov    esi,eax
  5c8633:	48 89 d7             	mov    rdi,rdx
  5c8636:	e8 91 2f 04 00       	call   60b5cc
  5c863b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8642:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8648:	be 74 01 00 00       	mov    esi,0x174
  5c864d:	48 89 c7             	mov    rdi,rax
  5c8650:	e8 e5 c1 f0 ff       	call   4d483a
  5c8655:	85 c0                	test   eax,eax
  5c8657:	0f 9f c0             	setg   al
  5c865a:	84 c0                	test   al,al
  5c865c:	0f 84 24 01 00 00    	je     5c8786
  5c8662:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8669:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c866f:	be 74 01 00 00       	mov    esi,0x174
  5c8674:	48 89 c7             	mov    rdi,rax
  5c8677:	e8 be c1 f0 ff       	call   4d483a
  5c867c:	89 85 4c fa ff ff    	mov    DWORD PTR [rbp-0x5b4],eax
  5c8682:	c7 85 48 fa ff ff 36 	mov    DWORD PTR [rbp-0x5b8],0x36
  5c8689:	00 00 00 
  5c868c:	48 8d 8d 48 fa ff ff 	lea    rcx,[rbp-0x5b8]
  5c8693:	48 8d 95 4c fa ff ff 	lea    rdx,[rbp-0x5b4]
  5c869a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c86a1:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c86a8:	00 
  5c86a9:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5c86b0:	00 
  5c86b1:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c86b7:	49 89 c8             	mov    r8,rcx
  5c86ba:	48 89 d1             	mov    rcx,rdx
  5c86bd:	48 89 c2             	mov    rdx,rax
  5c86c0:	be a0 00 00 00       	mov    esi,0xa0
  5c86c5:	48 8b 05 1c 43 8c 01 	mov    rax,QWORD PTR [rip+0x18c431c]        # 1e8c9e8
  5c86cc:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c86d0:	e8 4d 88 14 00       	call   710f22
  5c86d5:	85 c0                	test   eax,eax
  5c86d7:	0f 95 c0             	setne  al
  5c86da:	84 c0                	test   al,al
  5c86dc:	0f 84 a4 00 00 00    	je     5c8786
  5c86e2:	66 c7 85 40 fa ff ff 	mov    WORD PTR [rbp-0x5c0],0xa0
  5c86e9:	a0 00 
  5c86eb:	8b 85 4c fa ff ff    	mov    eax,DWORD PTR [rbp-0x5b4]
  5c86f1:	89 85 44 fa ff ff    	mov    DWORD PTR [rbp-0x5bc],eax
  5c86f7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c86fe:	44 8b 60 0c          	mov    r12d,DWORD PTR [rax+0xc]
  5c8702:	8b 9d 48 fa ff ff    	mov    ebx,DWORD PTR [rbp-0x5b8]
  5c8708:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c870f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8715:	be 7a 01 00 00       	mov    esi,0x17a
  5c871a:	48 89 c7             	mov    rdi,rax
  5c871d:	e8 ba 5f 04 00       	call   60e6dc
  5c8722:	05 00 00 01 00       	add    eax,0x10000
  5c8727:	89 c2                	mov    edx,eax
  5c8729:	48 8d 8d 40 fa ff ff 	lea    rcx,[rbp-0x5c0]
  5c8730:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5c8736:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c873d:	00 
  5c873e:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5c8745:	00 
  5c8746:	44 89 64 24 20       	mov    DWORD PTR [rsp+0x20],r12d
  5c874b:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c8752:	00 
  5c8753:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c875a:	00 
  5c875b:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c8762:	00 
  5c8763:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5c8766:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c876c:	49 89 c8             	mov    r8,rcx
  5c876f:	b9 01 00 00 00       	mov    ecx,0x1
  5c8774:	89 c6                	mov    esi,eax
  5c8776:	48 8b 05 6b 42 8c 01 	mov    rax,QWORD PTR [rip+0x18c426b]        # 1e8c9e8
  5c877d:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c8781:	e8 1e 6c 14 00       	call   70f3a4
  5c8786:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c878d:	48 05 60 0a 00 00    	add    rax,0xa60
  5c8793:	48 89 c7             	mov    rdi,rax
  5c8796:	e8 21 cb f2 ff       	call   4f52bc
  5c879b:	48 89 85 30 fa ff ff 	mov    QWORD PTR [rbp-0x5d0],rax
  5c87a2:	eb 66                	jmp    5c880a
  5c87a4:	48 8d 85 30 fa ff ff 	lea    rax,[rbp-0x5d0]
  5c87ab:	48 89 c7             	mov    rdi,rax
  5c87ae:	e8 83 30 f3 ff       	call   4fb836
  5c87b3:	8b 00                	mov    eax,DWORD PTR [rax]
  5c87b5:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c87bc:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c87c3:	89 c6                	mov    esi,eax
  5c87c5:	48 89 d7             	mov    rdi,rdx
  5c87c8:	e8 d5 2f 04 00       	call   60b7a2
  5c87cd:	48 8d 85 30 fa ff ff 	lea    rax,[rbp-0x5d0]
  5c87d4:	48 89 c7             	mov    rdi,rax
  5c87d7:	e8 5a 30 f3 ff       	call   4fb836
  5c87dc:	8b 00                	mov    eax,DWORD PTR [rax]
  5c87de:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c87e5:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c87ec:	89 c6                	mov    esi,eax
  5c87ee:	48 89 d7             	mov    rdi,rdx
  5c87f1:	e8 d6 2d 04 00       	call   60b5cc
  5c87f6:	48 8d 85 30 fa ff ff 	lea    rax,[rbp-0x5d0]
  5c87fd:	be 00 00 00 00       	mov    esi,0x0
  5c8802:	48 89 c7             	mov    rdi,rax
  5c8805:	e8 2c f8 00 00       	call   5d8036
  5c880a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8811:	48 05 60 0a 00 00    	add    rax,0xa60
  5c8817:	48 89 c7             	mov    rdi,rax
  5c881a:	e8 c3 ca f2 ff       	call   4f52e2
  5c881f:	48 89 85 20 fc ff ff 	mov    QWORD PTR [rbp-0x3e0],rax
  5c8826:	48 8d 95 20 fc ff ff 	lea    rdx,[rbp-0x3e0]
  5c882d:	48 8d 85 30 fa ff ff 	lea    rax,[rbp-0x5d0]
  5c8834:	48 89 d6             	mov    rsi,rdx
  5c8837:	48 89 c7             	mov    rdi,rax
  5c883a:	e8 0e cb f2 ff       	call   4f534d
  5c883f:	84 c0                	test   al,al
  5c8841:	0f 85 5d ff ff ff    	jne    5c87a4
  5c8847:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c884e:	48 05 60 0a 00 00    	add    rax,0xa60
  5c8854:	48 89 c7             	mov    rdi,rax
  5c8857:	e8 d8 c7 f2 ff       	call   4f5034
  5c885c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8863:	48 8d 98 30 0c 00 00 	lea    rbx,[rax+0xc30]
  5c886a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8871:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c8877:	b9 00 00 00 00       	mov    ecx,0x0
  5c887c:	48 89 c2             	mov    rdx,rax
  5c887f:	be 02 00 00 00       	mov    esi,0x2
  5c8884:	48 89 df             	mov    rdi,rbx
  5c8887:	e8 d8 f5 54 00       	call   b17e64
  5c888c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8893:	48 8d 98 30 0c 00 00 	lea    rbx,[rax+0xc30]
  5c889a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c88a1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c88a7:	b9 00 00 00 00       	mov    ecx,0x0
  5c88ac:	48 89 c2             	mov    rdx,rax
  5c88af:	be 01 00 00 00       	mov    esi,0x1
  5c88b4:	48 89 df             	mov    rdi,rbx
  5c88b7:	e8 a8 f5 54 00       	call   b17e64
  5c88bc:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5c88c3:	74 12                	je     5c88d7
  5c88c5:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5c88cc:	74 09                	je     5c88d7
  5c88ce:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c88d5:	75 2b                	jne    5c8902
  5c88d7:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c88de:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c88e5:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c88eb:	b9 00 00 00 00       	mov    ecx,0x0
  5c88f0:	48 89 c6             	mov    rsi,rax
  5c88f3:	48 8b 05 26 50 8c 01 	mov    rax,QWORD PTR [rip+0x18c5026]        # 1e8d920
  5c88fa:	48 89 c7             	mov    rdi,rax
  5c88fd:	e8 e4 a1 0f 00       	call   6c2ae6
  5c8902:	80 bd d4 f8 ff ff 00 	cmp    BYTE PTR [rbp-0x72c],0x0
  5c8909:	74 22                	je     5c892d
  5c890b:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5c8911:	89 c6                	mov    esi,eax
  5c8913:	48 8b 05 06 50 8c 01 	mov    rax,QWORD PTR [rip+0x18c5006]        # 1e8d920
  5c891a:	48 89 c7             	mov    rdi,rax
  5c891d:	e8 8c e9 00 00       	call   5d72ae
  5c8922:	85 c0                	test   eax,eax
  5c8924:	74 07                	je     5c892d
  5c8926:	b8 01 00 00 00       	mov    eax,0x1
  5c892b:	eb 05                	jmp    5c8932
  5c892d:	b8 00 00 00 00       	mov    eax,0x0
  5c8932:	84 c0                	test   al,al
  5c8934:	74 1c                	je     5c8952
  5c8936:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5c893c:	89 d0                	mov    eax,edx
  5c893e:	01 c0                	add    eax,eax
  5c8940:	01 d0                	add    eax,edx
  5c8942:	89 c2                	mov    edx,eax
  5c8944:	c1 ea 1f             	shr    edx,0x1f
  5c8947:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c894a:	d1 f8                	sar    eax,1
  5c894c:	89 85 f8 fc ff ff    	mov    DWORD PTR [rbp-0x308],eax
  5c8952:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8959:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c895f:	be 38 01 00 00       	mov    esi,0x138
  5c8964:	48 89 c7             	mov    rdi,rax
  5c8967:	e8 ce be f0 ff       	call   4d483a
  5c896c:	85 c0                	test   eax,eax
  5c896e:	74 34                	je     5c89a4
  5c8970:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5c8976:	89 c6                	mov    esi,eax
  5c8978:	48 8b 05 a1 4f 8c 01 	mov    rax,QWORD PTR [rip+0x18c4fa1]        # 1e8d920
  5c897f:	48 89 c7             	mov    rdi,rax
  5c8982:	e8 15 ea 00 00       	call   5d739c
  5c8987:	89 c6                	mov    esi,eax
  5c8989:	48 8b 05 90 4f 8c 01 	mov    rax,QWORD PTR [rip+0x18c4f90]        # 1e8d920
  5c8990:	48 89 c7             	mov    rdi,rax
  5c8993:	e8 b8 e8 00 00       	call   5d7250
  5c8998:	83 f8 14             	cmp    eax,0x14
  5c899b:	75 07                	jne    5c89a4
  5c899d:	b8 01 00 00 00       	mov    eax,0x1
  5c89a2:	eb 05                	jmp    5c89a9
  5c89a4:	b8 00 00 00 00       	mov    eax,0x0
  5c89a9:	84 c0                	test   al,al
  5c89ab:	74 43                	je     5c89f0
  5c89ad:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c89b4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c89ba:	be 38 01 00 00       	mov    esi,0x138
  5c89bf:	48 89 c7             	mov    rdi,rax
  5c89c2:	e8 73 be f0 ff       	call   4d483a
  5c89c7:	83 c0 64             	add    eax,0x64
  5c89ca:	89 c1                	mov    ecx,eax
  5c89cc:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c89d3:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c89d8:	89 c8                	mov    eax,ecx
  5c89da:	f7 ea                	imul   edx
  5c89dc:	c1 fa 05             	sar    edx,0x5
  5c89df:	89 c8                	mov    eax,ecx
  5c89e1:	c1 f8 1f             	sar    eax,0x1f
  5c89e4:	89 d1                	mov    ecx,edx
  5c89e6:	29 c1                	sub    ecx,eax
  5c89e8:	89 c8                	mov    eax,ecx
  5c89ea:	89 85 f8 fc ff ff    	mov    DWORD PTR [rbp-0x308],eax
  5c89f0:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c89f7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c89fd:	be c1 00 00 00       	mov    esi,0xc1
  5c8a02:	48 89 c7             	mov    rdi,rax
  5c8a05:	e8 30 be f0 ff       	call   4d483a
  5c8a0a:	83 e0 02             	and    eax,0x2
  5c8a0d:	85 c0                	test   eax,eax
  5c8a0f:	74 25                	je     5c8a36
  5c8a11:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8a18:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8a1e:	be 69 01 00 00       	mov    esi,0x169
  5c8a23:	48 89 c7             	mov    rdi,rax
  5c8a26:	e8 0f be f0 ff       	call   4d483a
  5c8a2b:	85 c0                	test   eax,eax
  5c8a2d:	74 07                	je     5c8a36
  5c8a2f:	b8 01 00 00 00       	mov    eax,0x1
  5c8a34:	eb 05                	jmp    5c8a3b
  5c8a36:	b8 00 00 00 00       	mov    eax,0x0
  5c8a3b:	84 c0                	test   al,al
  5c8a3d:	74 67                	je     5c8aa6
  5c8a3f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8a46:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8a4c:	be 69 01 00 00       	mov    esi,0x169
  5c8a51:	48 89 c7             	mov    rdi,rax
  5c8a54:	e8 e1 bd f0 ff       	call   4d483a
  5c8a59:	83 c0 64             	add    eax,0x64
  5c8a5c:	89 c1                	mov    ecx,eax
  5c8a5e:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c8a65:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8a6a:	89 c8                	mov    eax,ecx
  5c8a6c:	f7 ea                	imul   edx
  5c8a6e:	c1 fa 05             	sar    edx,0x5
  5c8a71:	89 c8                	mov    eax,ecx
  5c8a73:	c1 f8 1f             	sar    eax,0x1f
  5c8a76:	89 d1                	mov    ecx,edx
  5c8a78:	29 c1                	sub    ecx,eax
  5c8a7a:	89 c8                	mov    eax,ecx
  5c8a7c:	89 85 f8 fc ff ff    	mov    DWORD PTR [rbp-0x308],eax
  5c8a82:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8a89:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8a8f:	b9 00 00 00 00       	mov    ecx,0x0
  5c8a94:	ba 00 00 00 00       	mov    edx,0x0
  5c8a99:	be 69 01 00 00       	mov    esi,0x169
  5c8a9e:	48 89 c7             	mov    rdi,rax
  5c8aa1:	e8 3a 21 04 00       	call   60abe0
  5c8aa6:	48 c7 85 20 fa ff ff 	mov    QWORD PTR [rbp-0x5e0],0x0
  5c8aad:	00 00 00 00 
  5c8ab1:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5c8ab7:	89 c6                	mov    esi,eax
  5c8ab9:	48 8b 05 60 4e 8c 01 	mov    rax,QWORD PTR [rip+0x18c4e60]        # 1e8d920
  5c8ac0:	48 89 c7             	mov    rdi,rax
  5c8ac3:	e8 d4 e8 00 00       	call   5d739c
  5c8ac8:	89 85 24 fa ff ff    	mov    DWORD PTR [rbp-0x5dc],eax
  5c8ace:	c7 85 b0 fd ff ff 00 	mov    DWORD PTR [rbp-0x250],0x0
  5c8ad5:	00 00 00 
  5c8ad8:	e9 b8 02 00 00       	jmp    5c8d95
  5c8add:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8ae4:	48 05 c0 09 00 00    	add    rax,0x9c0
  5c8aea:	48 89 c7             	mov    rdi,rax
  5c8aed:	e8 8c ad f2 ff       	call   4f387e
  5c8af2:	48 89 85 30 fc ff ff 	mov    QWORD PTR [rbp-0x3d0],rax
  5c8af9:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8aff:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8b06:	48 63 d2             	movsxd rdx,edx
  5c8b09:	48 c1 e2 02          	shl    rdx,0x2
  5c8b0d:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8b11:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8b18:	48 05 c0 09 00 00    	add    rax,0x9c0
  5c8b1e:	48 89 d6             	mov    rsi,rdx
  5c8b21:	48 89 c7             	mov    rdi,rax
  5c8b24:	e8 2f ad f2 ff       	call   4f3858
  5c8b29:	48 89 85 40 fc ff ff 	mov    QWORD PTR [rbp-0x3c0],rax
  5c8b30:	48 8d 95 30 fc ff ff 	lea    rdx,[rbp-0x3d0]
  5c8b37:	48 8d 85 40 fc ff ff 	lea    rax,[rbp-0x3c0]
  5c8b3e:	48 89 d6             	mov    rsi,rdx
  5c8b41:	48 89 c7             	mov    rdi,rax
  5c8b44:	e8 75 24 f8 ff       	call   54afbe
  5c8b49:	84 c0                	test   al,al
  5c8b4b:	74 58                	je     5c8ba5
  5c8b4d:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8b53:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8b5a:	48 63 d2             	movsxd rdx,edx
  5c8b5d:	48 c1 e2 02          	shl    rdx,0x2
  5c8b61:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8b65:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8b6c:	48 05 c0 09 00 00    	add    rax,0x9c0
  5c8b72:	48 89 d6             	mov    rsi,rdx
  5c8b75:	48 89 c7             	mov    rdi,rax
  5c8b78:	e8 f3 ab f2 ff       	call   4f3770
  5c8b7d:	8b 00                	mov    eax,DWORD PTR [rax]
  5c8b7f:	89 c1                	mov    ecx,eax
  5c8b81:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c8b88:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8b8d:	89 c8                	mov    eax,ecx
  5c8b8f:	f7 ea                	imul   edx
  5c8b91:	c1 fa 05             	sar    edx,0x5
  5c8b94:	89 c8                	mov    eax,ecx
  5c8b96:	c1 f8 1f             	sar    eax,0x1f
  5c8b99:	89 d1                	mov    ecx,edx
  5c8b9b:	29 c1                	sub    ecx,eax
  5c8b9d:	89 c8                	mov    eax,ecx
  5c8b9f:	01 85 f8 fc ff ff    	add    DWORD PTR [rbp-0x308],eax
  5c8ba5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8bac:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c8bb2:	85 c0                	test   eax,eax
  5c8bb4:	0f 88 89 00 00 00    	js     5c8c43
  5c8bba:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8bc1:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c8bc7:	83 f8 04             	cmp    eax,0x4
  5c8bca:	7f 77                	jg     5c8c43
  5c8bcc:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8bd3:	48 05 f0 09 00 00    	add    rax,0x9f0
  5c8bd9:	48 89 c7             	mov    rdi,rax
  5c8bdc:	e8 9d ac f2 ff       	call   4f387e
  5c8be1:	48 89 85 50 fc ff ff 	mov    QWORD PTR [rbp-0x3b0],rax
  5c8be8:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8bee:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8bf5:	48 63 d2             	movsxd rdx,edx
  5c8bf8:	48 c1 e2 02          	shl    rdx,0x2
  5c8bfc:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8c00:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8c07:	48 05 f0 09 00 00    	add    rax,0x9f0
  5c8c0d:	48 89 d6             	mov    rsi,rdx
  5c8c10:	48 89 c7             	mov    rdi,rax
  5c8c13:	e8 40 ac f2 ff       	call   4f3858
  5c8c18:	48 89 85 60 fc ff ff 	mov    QWORD PTR [rbp-0x3a0],rax
  5c8c1f:	48 8d 95 50 fc ff ff 	lea    rdx,[rbp-0x3b0]
  5c8c26:	48 8d 85 60 fc ff ff 	lea    rax,[rbp-0x3a0]
  5c8c2d:	48 89 d6             	mov    rsi,rdx
  5c8c30:	48 89 c7             	mov    rdi,rax
  5c8c33:	e8 86 23 f8 ff       	call   54afbe
  5c8c38:	84 c0                	test   al,al
  5c8c3a:	74 07                	je     5c8c43
  5c8c3c:	b8 01 00 00 00       	mov    eax,0x1
  5c8c41:	eb 05                	jmp    5c8c48
  5c8c43:	b8 00 00 00 00       	mov    eax,0x0
  5c8c48:	84 c0                	test   al,al
  5c8c4a:	74 58                	je     5c8ca4
  5c8c4c:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8c52:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8c59:	48 63 d2             	movsxd rdx,edx
  5c8c5c:	48 c1 e2 02          	shl    rdx,0x2
  5c8c60:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8c64:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8c6b:	48 05 f0 09 00 00    	add    rax,0x9f0
  5c8c71:	48 89 d6             	mov    rsi,rdx
  5c8c74:	48 89 c7             	mov    rdi,rax
  5c8c77:	e8 f4 aa f2 ff       	call   4f3770
  5c8c7c:	8b 00                	mov    eax,DWORD PTR [rax]
  5c8c7e:	89 c1                	mov    ecx,eax
  5c8c80:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c8c87:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8c8c:	89 c8                	mov    eax,ecx
  5c8c8e:	f7 ea                	imul   edx
  5c8c90:	c1 fa 05             	sar    edx,0x5
  5c8c93:	89 c8                	mov    eax,ecx
  5c8c95:	c1 f8 1f             	sar    eax,0x1f
  5c8c98:	89 d1                	mov    ecx,edx
  5c8c9a:	29 c1                	sub    ecx,eax
  5c8c9c:	89 c8                	mov    eax,ecx
  5c8c9e:	01 85 f8 fc ff ff    	add    DWORD PTR [rbp-0x308],eax
  5c8ca4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8cab:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c8cb1:	83 f8 05             	cmp    eax,0x5
  5c8cb4:	75 77                	jne    5c8d2d
  5c8cb6:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8cbd:	48 05 20 0a 00 00    	add    rax,0xa20
  5c8cc3:	48 89 c7             	mov    rdi,rax
  5c8cc6:	e8 b3 ab f2 ff       	call   4f387e
  5c8ccb:	48 89 85 70 fc ff ff 	mov    QWORD PTR [rbp-0x390],rax
  5c8cd2:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8cd8:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8cdf:	48 63 d2             	movsxd rdx,edx
  5c8ce2:	48 c1 e2 02          	shl    rdx,0x2
  5c8ce6:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8cea:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8cf1:	48 05 20 0a 00 00    	add    rax,0xa20
  5c8cf7:	48 89 d6             	mov    rsi,rdx
  5c8cfa:	48 89 c7             	mov    rdi,rax
  5c8cfd:	e8 56 ab f2 ff       	call   4f3858
  5c8d02:	48 89 85 80 fc ff ff 	mov    QWORD PTR [rbp-0x380],rax
  5c8d09:	48 8d 95 70 fc ff ff 	lea    rdx,[rbp-0x390]
  5c8d10:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5c8d17:	48 89 d6             	mov    rsi,rdx
  5c8d1a:	48 89 c7             	mov    rdi,rax
  5c8d1d:	e8 9c 22 f8 ff       	call   54afbe
  5c8d22:	84 c0                	test   al,al
  5c8d24:	74 07                	je     5c8d2d
  5c8d26:	b8 01 00 00 00       	mov    eax,0x1
  5c8d2b:	eb 05                	jmp    5c8d32
  5c8d2d:	b8 00 00 00 00       	mov    eax,0x0
  5c8d32:	84 c0                	test   al,al
  5c8d34:	74 58                	je     5c8d8e
  5c8d36:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  5c8d3c:	48 8d 85 20 fa ff ff 	lea    rax,[rbp-0x5e0]
  5c8d43:	48 63 d2             	movsxd rdx,edx
  5c8d46:	48 c1 e2 02          	shl    rdx,0x2
  5c8d4a:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  5c8d4e:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8d55:	48 05 20 0a 00 00    	add    rax,0xa20
  5c8d5b:	48 89 d6             	mov    rsi,rdx
  5c8d5e:	48 89 c7             	mov    rdi,rax
  5c8d61:	e8 0a aa f2 ff       	call   4f3770
  5c8d66:	8b 00                	mov    eax,DWORD PTR [rax]
  5c8d68:	89 c1                	mov    ecx,eax
  5c8d6a:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c8d71:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8d76:	89 c8                	mov    eax,ecx
  5c8d78:	f7 ea                	imul   edx
  5c8d7a:	c1 fa 05             	sar    edx,0x5
  5c8d7d:	89 c8                	mov    eax,ecx
  5c8d7f:	c1 f8 1f             	sar    eax,0x1f
  5c8d82:	89 d1                	mov    ecx,edx
  5c8d84:	29 c1                	sub    ecx,eax
  5c8d86:	89 c8                	mov    eax,ecx
  5c8d88:	01 85 f8 fc ff ff    	add    DWORD PTR [rbp-0x308],eax
  5c8d8e:	83 85 b0 fd ff ff 01 	add    DWORD PTR [rbp-0x250],0x1
  5c8d95:	8b 85 b0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x250]
  5c8d9b:	83 f8 01             	cmp    eax,0x1
  5c8d9e:	0f 96 c0             	setbe  al
  5c8da1:	84 c0                	test   al,al
  5c8da3:	0f 85 34 fd ff ff    	jne    5c8add
  5c8da9:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5c8db0:	75 0a                	jne    5c8dbc
  5c8db2:	c7 85 dc fc ff ff 00 	mov    DWORD PTR [rbp-0x324],0x0
  5c8db9:	00 00 00 
  5c8dbc:	c7 85 8c fd ff ff 00 	mov    DWORD PTR [rbp-0x274],0x0
  5c8dc3:	00 00 00 
  5c8dc6:	8b 85 dc fc ff ff    	mov    eax,DWORD PTR [rbp-0x324]
  5c8dcc:	83 c0 64             	add    eax,0x64
  5c8dcf:	2b 45 18             	sub    eax,DWORD PTR [rbp+0x18]
  5c8dd2:	89 c1                	mov    ecx,eax
  5c8dd4:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5c8ddb:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8de0:	89 c8                	mov    eax,ecx
  5c8de2:	f7 ea                	imul   edx
  5c8de4:	c1 fa 05             	sar    edx,0x5
  5c8de7:	89 c8                	mov    eax,ecx
  5c8de9:	c1 f8 1f             	sar    eax,0x1f
  5c8dec:	89 d1                	mov    ecx,edx
  5c8dee:	29 c1                	sub    ecx,eax
  5c8df0:	89 c8                	mov    eax,ecx
  5c8df2:	2b 45 30             	sub    eax,DWORD PTR [rbp+0x30]
  5c8df5:	89 85 8c fd ff ff    	mov    DWORD PTR [rbp-0x274],eax
  5c8dfb:	83 bd 8c fd ff ff 00 	cmp    DWORD PTR [rbp-0x274],0x0
  5c8e02:	7f 0a                	jg     5c8e0e
  5c8e04:	c7 85 8c fd ff ff 01 	mov    DWORD PTR [rbp-0x274],0x1
  5c8e0b:	00 00 00 
  5c8e0e:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x0
  5c8e15:	00 00 00 00 
  5c8e19:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x0
  5c8e20:	00 00 00 00 
  5c8e24:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8e2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8e31:	be 3a 01 00 00       	mov    esi,0x13a
  5c8e36:	48 89 c7             	mov    rdi,rax
  5c8e39:	e8 fc b9 f0 ff       	call   4d483a
  5c8e3e:	85 c0                	test   eax,eax
  5c8e40:	7e 19                	jle    5c8e5b
  5c8e42:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e49:	74 09                	je     5c8e54
  5c8e4b:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c8e52:	75 07                	jne    5c8e5b
  5c8e54:	b8 01 00 00 00       	mov    eax,0x1
  5c8e59:	eb 05                	jmp    5c8e60
  5c8e5b:	b8 00 00 00 00       	mov    eax,0x0
  5c8e60:	84 c0                	test   al,al
  5c8e62:	0f 84 94 09 00 00    	je     5c97fc
  5c8e68:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c8e6f:	75 5a                	jne    5c8ecb
  5c8e71:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8e78:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8e7e:	be 3a 01 00 00       	mov    esi,0x13a
  5c8e83:	48 89 c7             	mov    rdi,rax
  5c8e86:	e8 af b9 f0 ff       	call   4d483a
  5c8e8b:	89 c1                	mov    ecx,eax
  5c8e8d:	0f af 8d 8c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x274]
  5c8e94:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8e99:	89 c8                	mov    eax,ecx
  5c8e9b:	f7 ea                	imul   edx
  5c8e9d:	c1 fa 05             	sar    edx,0x5
  5c8ea0:	89 c8                	mov    eax,ecx
  5c8ea2:	c1 f8 1f             	sar    eax,0x1f
  5c8ea5:	89 d1                	mov    ecx,edx
  5c8ea7:	29 c1                	sub    ecx,eax
  5c8ea9:	89 c8                	mov    eax,ecx
  5c8eab:	89 85 b8 fd ff ff    	mov    DWORD PTR [rbp-0x248],eax
  5c8eb1:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c8eb7:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c8ebd:	89 d3                	mov    ebx,edx
  5c8ebf:	29 c3                	sub    ebx,eax
  5c8ec1:	89 d8                	mov    eax,ebx
  5c8ec3:	89 85 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],eax
  5c8ec9:	eb 58                	jmp    5c8f23
  5c8ecb:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8ed2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c8ed8:	be 3a 01 00 00       	mov    esi,0x13a
  5c8edd:	48 89 c7             	mov    rdi,rax
  5c8ee0:	e8 55 b9 f0 ff       	call   4d483a
  5c8ee5:	89 c1                	mov    ecx,eax
  5c8ee7:	0f af 8d 8c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x274]
  5c8eee:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c8ef3:	89 c8                	mov    eax,ecx
  5c8ef5:	f7 ea                	imul   edx
  5c8ef7:	c1 fa 05             	sar    edx,0x5
  5c8efa:	89 c8                	mov    eax,ecx
  5c8efc:	c1 f8 1f             	sar    eax,0x1f
  5c8eff:	89 d1                	mov    ecx,edx
  5c8f01:	29 c1                	sub    ecx,eax
  5c8f03:	89 c8                	mov    eax,ecx
  5c8f05:	89 85 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],eax
  5c8f0b:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c8f11:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c8f17:	89 d3                	mov    ebx,edx
  5c8f19:	29 c3                	sub    ebx,eax
  5c8f1b:	89 d8                	mov    eax,ebx
  5c8f1d:	89 85 b8 fd ff ff    	mov    DWORD PTR [rbp-0x248],eax
  5c8f23:	c7 85 bc fd ff ff 00 	mov    DWORD PTR [rbp-0x244],0x0
  5c8f2a:	00 00 00 
  5c8f2d:	c7 85 c0 fd ff ff 00 	mov    DWORD PTR [rbp-0x240],0x0
  5c8f34:	00 00 00 
  5c8f37:	c7 85 c4 fd ff ff 00 	mov    DWORD PTR [rbp-0x23c],0x0
  5c8f3e:	00 00 00 
  5c8f41:	c7 85 c8 fd ff ff 00 	mov    DWORD PTR [rbp-0x238],0x0
  5c8f48:	00 00 00 
  5c8f4b:	c7 85 cc fd ff ff 00 	mov    DWORD PTR [rbp-0x234],0x0
  5c8f52:	00 00 00 
  5c8f55:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8f5c:	48 89 c7             	mov    rdi,rax
  5c8f5f:	e8 8a 0f ef ff       	call   4b9eee
  5c8f64:	85 c0                	test   eax,eax
  5c8f66:	74 63                	je     5c8fcb
  5c8f68:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8f6f:	48 89 c7             	mov    rdi,rax
  5c8f72:	e8 77 0f ef ff       	call   4b9eee
  5c8f77:	85 c0                	test   eax,eax
  5c8f79:	74 50                	je     5c8fcb
  5c8f7b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8f82:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5c8f89:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8f90:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8f97:	66 39 c2             	cmp    dx,ax
  5c8f9a:	7e 2f                	jle    5c8fcb
  5c8f9c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8fa3:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8faa:	66 83 f8 4f          	cmp    ax,0x4f
  5c8fae:	7e 1b                	jle    5c8fcb
  5c8fb0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8fb7:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8fbe:	66 83 f8 4a          	cmp    ax,0x4a
  5c8fc2:	7e 07                	jle    5c8fcb
  5c8fc4:	b8 01 00 00 00       	mov    eax,0x1
  5c8fc9:	eb 05                	jmp    5c8fd0
  5c8fcb:	b8 00 00 00 00       	mov    eax,0x0
  5c8fd0:	84 c0                	test   al,al
  5c8fd2:	74 58                	je     5c902c
  5c8fd4:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c8fdb:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8fe2:	0f bf d0             	movsx  edx,ax
  5c8fe5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c8fec:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c8ff3:	98                   	cwde
  5c8ff4:	89 d1                	mov    ecx,edx
  5c8ff6:	29 c1                	sub    ecx,eax
  5c8ff8:	89 c8                	mov    eax,ecx
  5c8ffa:	89 85 d4 fd ff ff    	mov    DWORD PTR [rbp-0x22c],eax
  5c9000:	8b 95 d4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x22c]
  5c9006:	89 d0                	mov    eax,edx
  5c9008:	01 c0                	add    eax,eax
  5c900a:	01 d0                	add    eax,edx
  5c900c:	89 85 c4 fd ff ff    	mov    DWORD PTR [rbp-0x23c],eax
  5c9012:	83 85 c4 fd ff ff 07 	add    DWORD PTR [rbp-0x23c],0x7
  5c9019:	83 bd c4 fd ff ff 19 	cmp    DWORD PTR [rbp-0x23c],0x19
  5c9020:	7e 0a                	jle    5c902c
  5c9022:	c7 85 c4 fd ff ff 19 	mov    DWORD PTR [rbp-0x23c],0x19
  5c9029:	00 00 00 
  5c902c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9033:	48 89 c7             	mov    rdi,rax
  5c9036:	e8 b3 0e ef ff       	call   4b9eee
  5c903b:	85 c0                	test   eax,eax
  5c903d:	74 1a                	je     5c9059
  5c903f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9046:	48 89 c7             	mov    rdi,rax
  5c9049:	e8 a0 0e ef ff       	call   4b9eee
  5c904e:	85 c0                	test   eax,eax
  5c9050:	74 07                	je     5c9059
  5c9052:	b8 01 00 00 00       	mov    eax,0x1
  5c9057:	eb 05                	jmp    5c905e
  5c9059:	b8 00 00 00 00       	mov    eax,0x0
  5c905e:	84 c0                	test   al,al
  5c9060:	74 40                	je     5c90a2
  5c9062:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9069:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c906f:	be d6 01 00 00       	mov    esi,0x1d6
  5c9074:	48 89 c7             	mov    rdi,rax
  5c9077:	e8 be b7 f0 ff       	call   4d483a
  5c907c:	89 85 cc fd ff ff    	mov    DWORD PTR [rbp-0x234],eax
  5c9082:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9089:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c908f:	be d7 01 00 00       	mov    esi,0x1d7
  5c9094:	48 89 c7             	mov    rdi,rax
  5c9097:	e8 9e b7 f0 ff       	call   4d483a
  5c909c:	89 85 c8 fd ff ff    	mov    DWORD PTR [rbp-0x238],eax
  5c90a2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c90a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c90af:	be 1b 00 00 00       	mov    esi,0x1b
  5c90b4:	48 89 c7             	mov    rdi,rax
  5c90b7:	e8 7e b7 f0 ff       	call   4d483a
  5c90bc:	89 c3                	mov    ebx,eax
  5c90be:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c90c5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c90cb:	be d1 00 00 00       	mov    esi,0xd1
  5c90d0:	48 89 c7             	mov    rdi,rax
  5c90d3:	e8 62 b7 f0 ff       	call   4d483a
  5c90d8:	ba 64 00 00 00       	mov    edx,0x64
  5c90dd:	89 d1                	mov    ecx,edx
  5c90df:	29 c1                	sub    ecx,eax
  5c90e1:	89 c8                	mov    eax,ecx
  5c90e3:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c90e9:	2b 85 cc fd ff ff    	sub    eax,DWORD PTR [rbp-0x234]
  5c90ef:	89 d9                	mov    ecx,ebx
  5c90f1:	0f af c8             	imul   ecx,eax
  5c90f4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c90f9:	89 c8                	mov    eax,ecx
  5c90fb:	f7 ea                	imul   edx
  5c90fd:	c1 fa 05             	sar    edx,0x5
  5c9100:	89 c8                	mov    eax,ecx
  5c9102:	c1 f8 1f             	sar    eax,0x1f
  5c9105:	89 d1                	mov    ecx,edx
  5c9107:	29 c1                	sub    ecx,eax
  5c9109:	89 c8                	mov    eax,ecx
  5c910b:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c9111:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9118:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c911e:	be 1a 00 00 00       	mov    esi,0x1a
  5c9123:	48 89 c7             	mov    rdi,rax
  5c9126:	e8 0f b7 f0 ff       	call   4d483a
  5c912b:	89 c3                	mov    ebx,eax
  5c912d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9134:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c913a:	be d1 00 00 00       	mov    esi,0xd1
  5c913f:	48 89 c7             	mov    rdi,rax
  5c9142:	e8 f3 b6 f0 ff       	call   4d483a
  5c9147:	ba 64 00 00 00       	mov    edx,0x64
  5c914c:	89 d1                	mov    ecx,edx
  5c914e:	29 c1                	sub    ecx,eax
  5c9150:	89 c8                	mov    eax,ecx
  5c9152:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c9158:	2b 85 c8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x238]
  5c915e:	89 d9                	mov    ecx,ebx
  5c9160:	0f af c8             	imul   ecx,eax
  5c9163:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9168:	89 c8                	mov    eax,ecx
  5c916a:	f7 ea                	imul   edx
  5c916c:	c1 fa 05             	sar    edx,0x5
  5c916f:	89 c8                	mov    eax,ecx
  5c9171:	c1 f8 1f             	sar    eax,0x1f
  5c9174:	89 d1                	mov    ecx,edx
  5c9176:	29 c1                	sub    ecx,eax
  5c9178:	89 c8                	mov    eax,ecx
  5c917a:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9180:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9187:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c918d:	be 9e 00 00 00       	mov    esi,0x9e
  5c9192:	48 89 c7             	mov    rdi,rax
  5c9195:	e8 a0 b6 f0 ff       	call   4d483a
  5c919a:	89 c2                	mov    edx,eax
  5c919c:	0f af 95 b4 fd ff ff 	imul   edx,DWORD PTR [rbp-0x24c]
  5c91a3:	b8 64 00 00 00       	mov    eax,0x64
  5c91a8:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c91ae:	2b 85 cc fd ff ff    	sub    eax,DWORD PTR [rbp-0x234]
  5c91b4:	89 d1                	mov    ecx,edx
  5c91b6:	0f af c8             	imul   ecx,eax
  5c91b9:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c91be:	89 c8                	mov    eax,ecx
  5c91c0:	f7 ea                	imul   edx
  5c91c2:	c1 fa 0c             	sar    edx,0xc
  5c91c5:	89 c8                	mov    eax,ecx
  5c91c7:	c1 f8 1f             	sar    eax,0x1f
  5c91ca:	89 d1                	mov    ecx,edx
  5c91cc:	29 c1                	sub    ecx,eax
  5c91ce:	89 c8                	mov    eax,ecx
  5c91d0:	01 85 bc fd ff ff    	add    DWORD PTR [rbp-0x244],eax
  5c91d6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c91dd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c91e3:	be 9d 00 00 00       	mov    esi,0x9d
  5c91e8:	48 89 c7             	mov    rdi,rax
  5c91eb:	e8 4a b6 f0 ff       	call   4d483a
  5c91f0:	89 c2                	mov    edx,eax
  5c91f2:	0f af 95 b8 fd ff ff 	imul   edx,DWORD PTR [rbp-0x248]
  5c91f9:	b8 64 00 00 00       	mov    eax,0x64
  5c91fe:	2b 85 c4 fd ff ff    	sub    eax,DWORD PTR [rbp-0x23c]
  5c9204:	2b 85 c8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x238]
  5c920a:	89 d1                	mov    ecx,edx
  5c920c:	0f af c8             	imul   ecx,eax
  5c920f:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c9214:	89 c8                	mov    eax,ecx
  5c9216:	f7 ea                	imul   edx
  5c9218:	c1 fa 0c             	sar    edx,0xc
  5c921b:	89 c8                	mov    eax,ecx
  5c921d:	c1 f8 1f             	sar    eax,0x1f
  5c9220:	89 d1                	mov    ecx,edx
  5c9222:	29 c1                	sub    ecx,eax
  5c9224:	89 c8                	mov    eax,ecx
  5c9226:	01 85 c0 fd ff ff    	add    DWORD PTR [rbp-0x240],eax
  5c922c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9233:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9239:	83 f8 05             	cmp    eax,0x5
  5c923c:	0f 85 e6 00 00 00    	jne    5c9328
  5c9242:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9249:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c924f:	83 f8 05             	cmp    eax,0x5
  5c9252:	0f 85 d0 00 00 00    	jne    5c9328
  5c9258:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c925e:	6b c8 55             	imul   ecx,eax,0x55
  5c9261:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9266:	89 c8                	mov    eax,ecx
  5c9268:	f7 ea                	imul   edx
  5c926a:	c1 fa 05             	sar    edx,0x5
  5c926d:	89 c8                	mov    eax,ecx
  5c926f:	c1 f8 1f             	sar    eax,0x1f
  5c9272:	89 d1                	mov    ecx,edx
  5c9274:	29 c1                	sub    ecx,eax
  5c9276:	89 c8                	mov    eax,ecx
  5c9278:	3b 85 bc fd ff ff    	cmp    eax,DWORD PTR [rbp-0x244]
  5c927e:	7d 26                	jge    5c92a6
  5c9280:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9286:	6b c8 55             	imul   ecx,eax,0x55
  5c9289:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c928e:	89 c8                	mov    eax,ecx
  5c9290:	f7 ea                	imul   edx
  5c9292:	c1 fa 05             	sar    edx,0x5
  5c9295:	89 c8                	mov    eax,ecx
  5c9297:	c1 f8 1f             	sar    eax,0x1f
  5c929a:	89 d1                	mov    ecx,edx
  5c929c:	29 c1                	sub    ecx,eax
  5c929e:	89 c8                	mov    eax,ecx
  5c92a0:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c92a6:	b8 00 00 00 00       	mov    eax,0x0
  5c92ab:	83 bd bc fd ff ff 00 	cmp    DWORD PTR [rbp-0x244],0x0
  5c92b2:	0f 49 85 bc fd ff ff 	cmovns eax,DWORD PTR [rbp-0x244]
  5c92b9:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c92bf:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c92c5:	6b c8 55             	imul   ecx,eax,0x55
  5c92c8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c92cd:	89 c8                	mov    eax,ecx
  5c92cf:	f7 ea                	imul   edx
  5c92d1:	c1 fa 05             	sar    edx,0x5
  5c92d4:	89 c8                	mov    eax,ecx
  5c92d6:	c1 f8 1f             	sar    eax,0x1f
  5c92d9:	89 d1                	mov    ecx,edx
  5c92db:	29 c1                	sub    ecx,eax
  5c92dd:	89 c8                	mov    eax,ecx
  5c92df:	3b 85 c0 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x240]
  5c92e5:	7d 26                	jge    5c930d
  5c92e7:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c92ed:	6b c8 55             	imul   ecx,eax,0x55
  5c92f0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c92f5:	89 c8                	mov    eax,ecx
  5c92f7:	f7 ea                	imul   edx
  5c92f9:	c1 fa 05             	sar    edx,0x5
  5c92fc:	89 c8                	mov    eax,ecx
  5c92fe:	c1 f8 1f             	sar    eax,0x1f
  5c9301:	89 d1                	mov    ecx,edx
  5c9303:	29 c1                	sub    ecx,eax
  5c9305:	89 c8                	mov    eax,ecx
  5c9307:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c930d:	b8 00 00 00 00       	mov    eax,0x0
  5c9312:	83 bd c0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x240],0x0
  5c9319:	0f 49 85 c0 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x240]
  5c9320:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9326:	eb 76                	jmp    5c939e
  5c9328:	b8 00 00 00 00       	mov    eax,0x0
  5c932d:	83 bd c0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x240],0x0
  5c9334:	0f 49 85 c0 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x240]
  5c933b:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c9341:	b8 00 00 00 00       	mov    eax,0x0
  5c9346:	83 bd bc fd ff ff 00 	cmp    DWORD PTR [rbp-0x244],0x0
  5c934d:	0f 49 85 bc fd ff ff 	cmovns eax,DWORD PTR [rbp-0x244]
  5c9354:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c935a:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c9360:	3b 85 b8 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x248]
  5c9366:	7d 08                	jge    5c9370
  5c9368:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c936e:	eb 06                	jmp    5c9376
  5c9370:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c9376:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5c937c:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c9382:	3b 85 b4 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x24c]
  5c9388:	7d 08                	jge    5c9392
  5c938a:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c9390:	eb 06                	jmp    5c9398
  5c9392:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9398:	89 85 bc fd ff ff    	mov    DWORD PTR [rbp-0x244],eax
  5c939e:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c93a4:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  5c93aa:	89 d3                	mov    ebx,edx
  5c93ac:	29 c3                	sub    ebx,eax
  5c93ae:	89 d8                	mov    eax,ebx
  5c93b0:	03 85 b8 fd ff ff    	add    eax,DWORD PTR [rbp-0x248]
  5c93b6:	2b 85 c0 fd ff ff    	sub    eax,DWORD PTR [rbp-0x240]
  5c93bc:	48 98                	cdqe
  5c93be:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5c93c5:	8b 85 bc fd ff ff    	mov    eax,DWORD PTR [rbp-0x244]
  5c93cb:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  5c93d1:	89 d1                	mov    ecx,edx
  5c93d3:	29 c1                	sub    ecx,eax
  5c93d5:	8b 85 c0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x240]
  5c93db:	8b 95 b8 fd ff ff    	mov    edx,DWORD PTR [rbp-0x248]
  5c93e1:	89 d3                	mov    ebx,edx
  5c93e3:	29 c3                	sub    ebx,eax
  5c93e5:	89 d8                	mov    eax,ebx
  5c93e7:	39 c1                	cmp    ecx,eax
  5c93e9:	0f 9c c2             	setl   dl
  5c93ec:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c93f3:	88 90 50 12 00 00    	mov    BYTE PTR [rax+0x1250],dl
  5c93f9:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9400:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9406:	be ef 00 00 00       	mov    esi,0xef
  5c940b:	48 89 c7             	mov    rdi,rax
  5c940e:	e8 27 b4 f0 ff       	call   4d483a
  5c9413:	89 85 d0 fd ff ff    	mov    DWORD PTR [rbp-0x230],eax
  5c9419:	83 bd d0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x230],0x0
  5c9420:	74 1a                	je     5c943c
  5c9422:	83 bd d0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x230],0x0
  5c9429:	7e 75                	jle    5c94a0
  5c942b:	8b 85 d0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x230]
  5c9431:	89 c7                	mov    edi,eax
  5c9433:	e8 c8 b5 f0 ff       	call   4d4a00
  5c9438:	85 c0                	test   eax,eax
  5c943a:	74 64                	je     5c94a0
  5c943c:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c9443:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9446:	48 83 c0 10          	add    rax,0x10
  5c944a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c944d:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c9454:	be 06 00 00 00       	mov    esi,0x6
  5c9459:	48 89 d7             	mov    rdi,rdx
  5c945c:	ff d0                	call   rax
  5c945e:	83 f8 03             	cmp    eax,0x3
  5c9461:	7f 3d                	jg     5c94a0
  5c9463:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c946a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c946d:	48 83 c0 20          	add    rax,0x20
  5c9471:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9474:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c947b:	48 8b 9d e8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x718]
  5c9482:	48 89 d1             	mov    rcx,rdx
  5c9485:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c9488:	be 03 00 00 00       	mov    esi,0x3
  5c948d:	48 89 df             	mov    rdi,rbx
  5c9490:	ff d0                	call   rax
  5c9492:	3d c7 00 00 00       	cmp    eax,0xc7
  5c9497:	7f 07                	jg     5c94a0
  5c9499:	b8 01 00 00 00       	mov    eax,0x1
  5c949e:	eb 05                	jmp    5c94a5
  5c94a0:	b8 00 00 00 00       	mov    eax,0x0
  5c94a5:	84 c0                	test   al,al
  5c94a7:	0f 84 00 0b 00 00    	je     5c9fad
  5c94ad:	c7 85 d8 fd ff ff 00 	mov    DWORD PTR [rbp-0x228],0x0
  5c94b4:	00 00 00 
  5c94b7:	83 bd b4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x24c],0x0
  5c94be:	0f 8e b4 00 00 00    	jle    5c9578
  5c94c4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c94cb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c94d1:	be 48 00 00 00       	mov    esi,0x48
  5c94d6:	48 89 c7             	mov    rdi,rax
  5c94d9:	e8 5c b3 f0 ff       	call   4d483a
  5c94de:	89 85 e4 fd ff ff    	mov    DWORD PTR [rbp-0x21c],eax
  5c94e4:	83 bd e4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x21c],0x0
  5c94eb:	79 0a                	jns    5c94f7
  5c94ed:	c7 85 e4 fd ff ff 00 	mov    DWORD PTR [rbp-0x21c],0x0
  5c94f4:	00 00 00 
  5c94f7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c94fe:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9504:	be 46 00 00 00       	mov    esi,0x46
  5c9509:	48 89 c7             	mov    rdi,rax
  5c950c:	e8 29 b3 f0 ff       	call   4d483a
  5c9511:	89 85 e8 fd ff ff    	mov    DWORD PTR [rbp-0x218],eax
  5c9517:	83 bd e8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x218],0x0
  5c951e:	79 0a                	jns    5c952a
  5c9520:	c7 85 e8 fd ff ff 00 	mov    DWORD PTR [rbp-0x218],0x0
  5c9527:	00 00 00 
  5c952a:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  5c9530:	89 c1                	mov    ecx,eax
  5c9532:	0f af 8d e8 fd ff ff 	imul   ecx,DWORD PTR [rbp-0x218]
  5c9539:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c953e:	89 c8                	mov    eax,ecx
  5c9540:	f7 ea                	imul   edx
  5c9542:	c1 fa 05             	sar    edx,0x5
  5c9545:	89 c8                	mov    eax,ecx
  5c9547:	c1 f8 1f             	sar    eax,0x1f
  5c954a:	89 d1                	mov    ecx,edx
  5c954c:	29 c1                	sub    ecx,eax
  5c954e:	89 c8                	mov    eax,ecx
  5c9550:	03 85 e4 fd ff ff    	add    eax,DWORD PTR [rbp-0x21c]
  5c9556:	89 85 d8 fd ff ff    	mov    DWORD PTR [rbp-0x228],eax
  5c955c:	83 bd d8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x228],0x0
  5c9563:	75 13                	jne    5c9578
  5c9565:	83 bd e8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x218],0x0
  5c956c:	7e 0a                	jle    5c9578
  5c956e:	c7 85 d8 fd ff ff 01 	mov    DWORD PTR [rbp-0x228],0x1
  5c9575:	00 00 00 
  5c9578:	c7 85 dc fd ff ff 00 	mov    DWORD PTR [rbp-0x224],0x0
  5c957f:	00 00 00 
  5c9582:	83 bd b8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x248],0x0
  5c9589:	0f 8e b4 00 00 00    	jle    5c9643
  5c958f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9596:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c959c:	be 47 00 00 00       	mov    esi,0x47
  5c95a1:	48 89 c7             	mov    rdi,rax
  5c95a4:	e8 91 b2 f0 ff       	call   4d483a
  5c95a9:	89 85 ec fd ff ff    	mov    DWORD PTR [rbp-0x214],eax
  5c95af:	83 bd ec fd ff ff 00 	cmp    DWORD PTR [rbp-0x214],0x0
  5c95b6:	79 0a                	jns    5c95c2
  5c95b8:	c7 85 ec fd ff ff 00 	mov    DWORD PTR [rbp-0x214],0x0
  5c95bf:	00 00 00 
  5c95c2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c95c9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c95cf:	be 45 00 00 00       	mov    esi,0x45
  5c95d4:	48 89 c7             	mov    rdi,rax
  5c95d7:	e8 5e b2 f0 ff       	call   4d483a
  5c95dc:	89 85 f0 fd ff ff    	mov    DWORD PTR [rbp-0x210],eax
  5c95e2:	83 bd f0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x210],0x0
  5c95e9:	79 0a                	jns    5c95f5
  5c95eb:	c7 85 f0 fd ff ff 00 	mov    DWORD PTR [rbp-0x210],0x0
  5c95f2:	00 00 00 
  5c95f5:	8b 85 b8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x248]
  5c95fb:	89 c1                	mov    ecx,eax
  5c95fd:	0f af 8d f0 fd ff ff 	imul   ecx,DWORD PTR [rbp-0x210]
  5c9604:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9609:	89 c8                	mov    eax,ecx
  5c960b:	f7 ea                	imul   edx
  5c960d:	c1 fa 05             	sar    edx,0x5
  5c9610:	89 c8                	mov    eax,ecx
  5c9612:	c1 f8 1f             	sar    eax,0x1f
  5c9615:	89 d1                	mov    ecx,edx
  5c9617:	29 c1                	sub    ecx,eax
  5c9619:	89 c8                	mov    eax,ecx
  5c961b:	03 85 ec fd ff ff    	add    eax,DWORD PTR [rbp-0x214]
  5c9621:	89 85 dc fd ff ff    	mov    DWORD PTR [rbp-0x224],eax
  5c9627:	83 bd dc fd ff ff 00 	cmp    DWORD PTR [rbp-0x224],0x0
  5c962e:	75 13                	jne    5c9643
  5c9630:	83 bd f0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x210],0x0
  5c9637:	7e 0a                	jle    5c9643
  5c9639:	c7 85 dc fd ff ff 01 	mov    DWORD PTR [rbp-0x224],0x1
  5c9640:	00 00 00 
  5c9643:	8b 85 dc fd ff ff    	mov    eax,DWORD PTR [rbp-0x224]
  5c9649:	8b 95 d8 fd ff ff    	mov    edx,DWORD PTR [rbp-0x228]
  5c964f:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c9652:	89 85 e0 fd ff ff    	mov    DWORD PTR [rbp-0x220],eax
  5c9658:	83 bd e0 fd ff ff 01 	cmp    DWORD PTR [rbp-0x220],0x1
  5c965f:	0f 8e 48 09 00 00    	jle    5c9fad
  5c9665:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c966c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9672:	be 9e 00 00 00       	mov    esi,0x9e
  5c9677:	48 89 c7             	mov    rdi,rax
  5c967a:	e8 bb b1 f0 ff       	call   4d483a
  5c967f:	ba 64 00 00 00       	mov    edx,0x64
  5c9684:	89 d3                	mov    ebx,edx
  5c9686:	29 c3                	sub    ebx,eax
  5c9688:	89 d8                	mov    eax,ebx
  5c968a:	89 c1                	mov    ecx,eax
  5c968c:	0f af 8d d8 fd ff ff 	imul   ecx,DWORD PTR [rbp-0x228]
  5c9693:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9698:	89 c8                	mov    eax,ecx
  5c969a:	f7 ea                	imul   edx
  5c969c:	c1 fa 05             	sar    edx,0x5
  5c969f:	89 c8                	mov    eax,ecx
  5c96a1:	c1 f8 1f             	sar    eax,0x1f
  5c96a4:	89 d3                	mov    ebx,edx
  5c96a6:	29 c3                	sub    ebx,eax
  5c96a8:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c96af:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c96b5:	be 1b 00 00 00       	mov    esi,0x1b
  5c96ba:	48 89 c7             	mov    rdi,rax
  5c96bd:	e8 78 b1 f0 ff       	call   4d483a
  5c96c2:	89 da                	mov    edx,ebx
  5c96c4:	29 c2                	sub    edx,eax
  5c96c6:	89 d0                	mov    eax,edx
  5c96c8:	48 98                	cdqe
  5c96ca:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5c96d1:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x0
  5c96d8:	00 
  5c96d9:	7f 0b                	jg     5c96e6
  5c96db:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x0
  5c96e2:	00 00 00 00 
  5c96e6:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c96ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c96f3:	be 9d 00 00 00       	mov    esi,0x9d
  5c96f8:	48 89 c7             	mov    rdi,rax
  5c96fb:	e8 3a b1 f0 ff       	call   4d483a
  5c9700:	ba 64 00 00 00       	mov    edx,0x64
  5c9705:	89 d1                	mov    ecx,edx
  5c9707:	29 c1                	sub    ecx,eax
  5c9709:	89 c8                	mov    eax,ecx
  5c970b:	89 c1                	mov    ecx,eax
  5c970d:	0f af 8d dc fd ff ff 	imul   ecx,DWORD PTR [rbp-0x224]
  5c9714:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9719:	89 c8                	mov    eax,ecx
  5c971b:	f7 ea                	imul   edx
  5c971d:	c1 fa 05             	sar    edx,0x5
  5c9720:	89 c8                	mov    eax,ecx
  5c9722:	c1 f8 1f             	sar    eax,0x1f
  5c9725:	89 d3                	mov    ebx,edx
  5c9727:	29 c3                	sub    ebx,eax
  5c9729:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9730:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9736:	be 1a 00 00 00       	mov    esi,0x1a
  5c973b:	48 89 c7             	mov    rdi,rax
  5c973e:	e8 f7 b0 f0 ff       	call   4d483a
  5c9743:	89 da                	mov    edx,ebx
  5c9745:	29 c2                	sub    edx,eax
  5c9747:	89 d0                	mov    eax,edx
  5c9749:	48 98                	cdqe
  5c974b:	48 01 85 98 fd ff ff 	add    QWORD PTR [rbp-0x268],rax
  5c9752:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x0
  5c9759:	00 
  5c975a:	7f 0b                	jg     5c9767
  5c975c:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x1
  5c9763:	01 00 00 00 
  5c9767:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c976e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9774:	83 f8 05             	cmp    eax,0x5
  5c9777:	0f 85 30 08 00 00    	jne    5c9fad
  5c977d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9784:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c978a:	83 f8 05             	cmp    eax,0x5
  5c978d:	0f 85 1a 08 00 00    	jne    5c9fad
  5c9793:	8b 95 e0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x220]
  5c9799:	89 d0                	mov    eax,edx
  5c979b:	c1 e0 04             	shl    eax,0x4
  5c979e:	89 c1                	mov    ecx,eax
  5c97a0:	29 d1                	sub    ecx,edx
  5c97a2:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c97a7:	89 c8                	mov    eax,ecx
  5c97a9:	f7 ea                	imul   edx
  5c97ab:	c1 fa 05             	sar    edx,0x5
  5c97ae:	89 c8                	mov    eax,ecx
  5c97b0:	c1 f8 1f             	sar    eax,0x1f
  5c97b3:	89 d1                	mov    ecx,edx
  5c97b5:	29 c1                	sub    ecx,eax
  5c97b7:	89 c8                	mov    eax,ecx
  5c97b9:	48 98                	cdqe
  5c97bb:	48 3b 85 98 fd ff ff 	cmp    rax,QWORD PTR [rbp-0x268]
  5c97c2:	0f 8e e5 07 00 00    	jle    5c9fad
  5c97c8:	8b 95 e0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x220]
  5c97ce:	89 d0                	mov    eax,edx
  5c97d0:	c1 e0 04             	shl    eax,0x4
  5c97d3:	89 c1                	mov    ecx,eax
  5c97d5:	29 d1                	sub    ecx,edx
  5c97d7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c97dc:	89 c8                	mov    eax,ecx
  5c97de:	f7 ea                	imul   edx
  5c97e0:	c1 fa 05             	sar    edx,0x5
  5c97e3:	89 c8                	mov    eax,ecx
  5c97e5:	c1 f8 1f             	sar    eax,0x1f
  5c97e8:	89 d1                	mov    ecx,edx
  5c97ea:	29 c1                	sub    ecx,eax
  5c97ec:	89 c8                	mov    eax,ecx
  5c97ee:	48 98                	cdqe
  5c97f0:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5c97f7:	e9 b1 07 00 00       	jmp    5c9fad
  5c97fc:	c7 85 f4 fd ff ff 00 	mov    DWORD PTR [rbp-0x20c],0x0
  5c9803:	00 00 00 
  5c9806:	c7 85 f8 fd ff ff 00 	mov    DWORD PTR [rbp-0x208],0x0
  5c980d:	00 00 00 
  5c9810:	c7 85 fc fd ff ff 00 	mov    DWORD PTR [rbp-0x204],0x0
  5c9817:	00 00 00 
  5c981a:	c7 85 00 fe ff ff 00 	mov    DWORD PTR [rbp-0x200],0x0
  5c9821:	00 00 00 
  5c9824:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c982b:	48 89 c7             	mov    rdi,rax
  5c982e:	e8 bb 06 ef ff       	call   4b9eee
  5c9833:	85 c0                	test   eax,eax
  5c9835:	74 63                	je     5c989a
  5c9837:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c983e:	48 89 c7             	mov    rdi,rax
  5c9841:	e8 a8 06 ef ff       	call   4b9eee
  5c9846:	85 c0                	test   eax,eax
  5c9848:	74 50                	je     5c989a
  5c984a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9851:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5c9858:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c985f:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c9866:	66 39 c2             	cmp    dx,ax
  5c9869:	7e 2f                	jle    5c989a
  5c986b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9872:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c9879:	66 83 f8 4f          	cmp    ax,0x4f
  5c987d:	7e 1b                	jle    5c989a
  5c987f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9886:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c988d:	66 83 f8 4a          	cmp    ax,0x4a
  5c9891:	7e 07                	jle    5c989a
  5c9893:	b8 01 00 00 00       	mov    eax,0x1
  5c9898:	eb 05                	jmp    5c989f
  5c989a:	b8 00 00 00 00       	mov    eax,0x0
  5c989f:	84 c0                	test   al,al
  5c98a1:	74 58                	je     5c98fb
  5c98a3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c98aa:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c98b1:	0f bf d0             	movsx  edx,ax
  5c98b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c98bb:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c98c2:	98                   	cwde
  5c98c3:	89 d3                	mov    ebx,edx
  5c98c5:	29 c3                	sub    ebx,eax
  5c98c7:	89 d8                	mov    eax,ebx
  5c98c9:	89 85 04 fe ff ff    	mov    DWORD PTR [rbp-0x1fc],eax
  5c98cf:	8b 95 04 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1fc]
  5c98d5:	89 d0                	mov    eax,edx
  5c98d7:	01 c0                	add    eax,eax
  5c98d9:	01 d0                	add    eax,edx
  5c98db:	89 85 f8 fd ff ff    	mov    DWORD PTR [rbp-0x208],eax
  5c98e1:	83 85 f8 fd ff ff 07 	add    DWORD PTR [rbp-0x208],0x7
  5c98e8:	83 bd f8 fd ff ff 19 	cmp    DWORD PTR [rbp-0x208],0x19
  5c98ef:	7e 0a                	jle    5c98fb
  5c98f1:	c7 85 f8 fd ff ff 19 	mov    DWORD PTR [rbp-0x208],0x19
  5c98f8:	00 00 00 
  5c98fb:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9902:	48 89 c7             	mov    rdi,rax
  5c9905:	e8 e4 05 ef ff       	call   4b9eee
  5c990a:	85 c0                	test   eax,eax
  5c990c:	74 1a                	je     5c9928
  5c990e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9915:	48 89 c7             	mov    rdi,rax
  5c9918:	e8 d1 05 ef ff       	call   4b9eee
  5c991d:	85 c0                	test   eax,eax
  5c991f:	74 07                	je     5c9928
  5c9921:	b8 01 00 00 00       	mov    eax,0x1
  5c9926:	eb 05                	jmp    5c992d
  5c9928:	b8 00 00 00 00       	mov    eax,0x0
  5c992d:	84 c0                	test   al,al
  5c992f:	74 40                	je     5c9971
  5c9931:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9938:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c993e:	be d6 01 00 00       	mov    esi,0x1d6
  5c9943:	48 89 c7             	mov    rdi,rax
  5c9946:	e8 ef ae f0 ff       	call   4d483a
  5c994b:	89 85 00 fe ff ff    	mov    DWORD PTR [rbp-0x200],eax
  5c9951:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9958:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c995e:	be d7 01 00 00       	mov    esi,0x1d7
  5c9963:	48 89 c7             	mov    rdi,rax
  5c9966:	e8 cf ae f0 ff       	call   4d483a
  5c996b:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
  5c9971:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9978:	0f 85 ca 00 00 00    	jne    5c9a48
  5c997e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9985:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c998b:	be 1b 00 00 00       	mov    esi,0x1b
  5c9990:	48 89 c7             	mov    rdi,rax
  5c9993:	e8 a2 ae f0 ff       	call   4d483a
  5c9998:	89 c3                	mov    ebx,eax
  5c999a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c99a1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c99a7:	be d1 00 00 00       	mov    esi,0xd1
  5c99ac:	48 89 c7             	mov    rdi,rax
  5c99af:	e8 86 ae f0 ff       	call   4d483a
  5c99b4:	ba 64 00 00 00       	mov    edx,0x64
  5c99b9:	89 d1                	mov    ecx,edx
  5c99bb:	29 c1                	sub    ecx,eax
  5c99bd:	89 c8                	mov    eax,ecx
  5c99bf:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c99c5:	2b 85 00 fe ff ff    	sub    eax,DWORD PTR [rbp-0x200]
  5c99cb:	89 d9                	mov    ecx,ebx
  5c99cd:	0f af c8             	imul   ecx,eax
  5c99d0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c99d5:	89 c8                	mov    eax,ecx
  5c99d7:	f7 ea                	imul   edx
  5c99d9:	c1 fa 05             	sar    edx,0x5
  5c99dc:	89 c8                	mov    eax,ecx
  5c99de:	c1 f8 1f             	sar    eax,0x1f
  5c99e1:	89 d1                	mov    ecx,edx
  5c99e3:	29 c1                	sub    ecx,eax
  5c99e5:	89 c8                	mov    eax,ecx
  5c99e7:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c99ed:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c99f4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c99fa:	be 9e 00 00 00       	mov    esi,0x9e
  5c99ff:	48 89 c7             	mov    rdi,rax
  5c9a02:	e8 33 ae f0 ff       	call   4d483a
  5c9a07:	89 c2                	mov    edx,eax
  5c9a09:	0f af 95 8c fd ff ff 	imul   edx,DWORD PTR [rbp-0x274]
  5c9a10:	b8 64 00 00 00       	mov    eax,0x64
  5c9a15:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c9a1b:	2b 85 00 fe ff ff    	sub    eax,DWORD PTR [rbp-0x200]
  5c9a21:	89 d1                	mov    ecx,edx
  5c9a23:	0f af c8             	imul   ecx,eax
  5c9a26:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c9a2b:	89 c8                	mov    eax,ecx
  5c9a2d:	f7 ea                	imul   edx
  5c9a2f:	c1 fa 0c             	sar    edx,0xc
  5c9a32:	89 c8                	mov    eax,ecx
  5c9a34:	c1 f8 1f             	sar    eax,0x1f
  5c9a37:	89 d1                	mov    ecx,edx
  5c9a39:	29 c1                	sub    ecx,eax
  5c9a3b:	89 c8                	mov    eax,ecx
  5c9a3d:	01 85 f4 fd ff ff    	add    DWORD PTR [rbp-0x20c],eax
  5c9a43:	e9 de 00 00 00       	jmp    5c9b26
  5c9a48:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c9a4f:	0f 85 c7 00 00 00    	jne    5c9b1c
  5c9a55:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9a5c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9a62:	be 1a 00 00 00       	mov    esi,0x1a
  5c9a67:	48 89 c7             	mov    rdi,rax
  5c9a6a:	e8 cb ad f0 ff       	call   4d483a
  5c9a6f:	89 c3                	mov    ebx,eax
  5c9a71:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9a78:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9a7e:	be d1 00 00 00       	mov    esi,0xd1
  5c9a83:	48 89 c7             	mov    rdi,rax
  5c9a86:	e8 af ad f0 ff       	call   4d483a
  5c9a8b:	ba 64 00 00 00       	mov    edx,0x64
  5c9a90:	89 d1                	mov    ecx,edx
  5c9a92:	29 c1                	sub    ecx,eax
  5c9a94:	89 c8                	mov    eax,ecx
  5c9a96:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c9a9c:	2b 85 fc fd ff ff    	sub    eax,DWORD PTR [rbp-0x204]
  5c9aa2:	89 d9                	mov    ecx,ebx
  5c9aa4:	0f af c8             	imul   ecx,eax
  5c9aa7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9aac:	89 c8                	mov    eax,ecx
  5c9aae:	f7 ea                	imul   edx
  5c9ab0:	c1 fa 05             	sar    edx,0x5
  5c9ab3:	89 c8                	mov    eax,ecx
  5c9ab5:	c1 f8 1f             	sar    eax,0x1f
  5c9ab8:	89 d1                	mov    ecx,edx
  5c9aba:	29 c1                	sub    ecx,eax
  5c9abc:	89 c8                	mov    eax,ecx
  5c9abe:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9ac4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9acb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9ad1:	be 9d 00 00 00       	mov    esi,0x9d
  5c9ad6:	48 89 c7             	mov    rdi,rax
  5c9ad9:	e8 5c ad f0 ff       	call   4d483a
  5c9ade:	89 c2                	mov    edx,eax
  5c9ae0:	0f af 95 8c fd ff ff 	imul   edx,DWORD PTR [rbp-0x274]
  5c9ae7:	b8 64 00 00 00       	mov    eax,0x64
  5c9aec:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c9af2:	2b 85 fc fd ff ff    	sub    eax,DWORD PTR [rbp-0x204]
  5c9af8:	89 d1                	mov    ecx,edx
  5c9afa:	0f af c8             	imul   ecx,eax
  5c9afd:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c9b02:	89 c8                	mov    eax,ecx
  5c9b04:	f7 ea                	imul   edx
  5c9b06:	c1 fa 0c             	sar    edx,0xc
  5c9b09:	89 c8                	mov    eax,ecx
  5c9b0b:	c1 f8 1f             	sar    eax,0x1f
  5c9b0e:	89 d1                	mov    ecx,edx
  5c9b10:	29 c1                	sub    ecx,eax
  5c9b12:	89 c8                	mov    eax,ecx
  5c9b14:	01 85 f4 fd ff ff    	add    DWORD PTR [rbp-0x20c],eax
  5c9b1a:	eb 0a                	jmp    5c9b26
  5c9b1c:	c7 85 f4 fd ff ff 00 	mov    DWORD PTR [rbp-0x20c],0x0
  5c9b23:	00 00 00 
  5c9b26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9b2d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b33:	83 f8 05             	cmp    eax,0x5
  5c9b36:	75 7b                	jne    5c9bb3
  5c9b38:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9b3f:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9b45:	83 f8 05             	cmp    eax,0x5
  5c9b48:	75 69                	jne    5c9bb3
  5c9b4a:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b50:	6b c8 55             	imul   ecx,eax,0x55
  5c9b53:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b58:	89 c8                	mov    eax,ecx
  5c9b5a:	f7 ea                	imul   edx
  5c9b5c:	c1 fa 05             	sar    edx,0x5
  5c9b5f:	89 c8                	mov    eax,ecx
  5c9b61:	c1 f8 1f             	sar    eax,0x1f
  5c9b64:	89 d1                	mov    ecx,edx
  5c9b66:	29 c1                	sub    ecx,eax
  5c9b68:	89 c8                	mov    eax,ecx
  5c9b6a:	3b 85 f4 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x20c]
  5c9b70:	7d 26                	jge    5c9b98
  5c9b72:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9b78:	6b c8 55             	imul   ecx,eax,0x55
  5c9b7b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9b80:	89 c8                	mov    eax,ecx
  5c9b82:	f7 ea                	imul   edx
  5c9b84:	c1 fa 05             	sar    edx,0x5
  5c9b87:	89 c8                	mov    eax,ecx
  5c9b89:	c1 f8 1f             	sar    eax,0x1f
  5c9b8c:	89 d1                	mov    ecx,edx
  5c9b8e:	29 c1                	sub    ecx,eax
  5c9b90:	89 c8                	mov    eax,ecx
  5c9b92:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9b98:	b8 00 00 00 00       	mov    eax,0x0
  5c9b9d:	83 bd f4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9ba4:	0f 49 85 f4 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bab:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bb1:	eb 3b                	jmp    5c9bee
  5c9bb3:	b8 00 00 00 00       	mov    eax,0x0
  5c9bb8:	83 bd f4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x20c],0x0
  5c9bbf:	0f 49 85 f4 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x20c]
  5c9bc6:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bcc:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bd2:	3b 85 8c fd ff ff    	cmp    eax,DWORD PTR [rbp-0x274]
  5c9bd8:	7d 08                	jge    5c9be2
  5c9bda:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9be0:	eb 06                	jmp    5c9be8
  5c9be2:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9be8:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9bee:	8b 85 f4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x20c]
  5c9bf4:	8b 95 8c fd ff ff    	mov    edx,DWORD PTR [rbp-0x274]
  5c9bfa:	89 d3                	mov    ebx,edx
  5c9bfc:	29 c3                	sub    ebx,eax
  5c9bfe:	89 d8                	mov    eax,ebx
  5c9c00:	48 98                	cdqe
  5c9c02:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5c9c09:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9c10:	75 10                	jne    5c9c22
  5c9c12:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c19:	c6 80 50 12 00 00 00 	mov    BYTE PTR [rax+0x1250],0x0
  5c9c20:	eb 3a                	jmp    5c9c5c
  5c9c22:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c9c29:	75 10                	jne    5c9c3b
  5c9c2b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c32:	c6 80 50 12 00 00 01 	mov    BYTE PTR [rax+0x1250],0x1
  5c9c39:	eb 21                	jmp    5c9c5c
  5c9c3b:	bf 32 00 00 00       	mov    edi,0x32
  5c9c40:	e8 bb ad f0 ff       	call   4d4a00
  5c9c45:	85 c0                	test   eax,eax
  5c9c47:	0f 95 c0             	setne  al
  5c9c4a:	84 c0                	test   al,al
  5c9c4c:	74 0e                	je     5c9c5c
  5c9c4e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c55:	c6 80 50 12 00 00 01 	mov    BYTE PTR [rax+0x1250],0x1
  5c9c5c:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9c63:	74 0d                	je     5c9c72
  5c9c65:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c9c6c:	0f 85 3b 03 00 00    	jne    5c9fad
  5c9c72:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9c79:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9c7f:	be ef 00 00 00       	mov    esi,0xef
  5c9c84:	48 89 c7             	mov    rdi,rax
  5c9c87:	e8 ae ab f0 ff       	call   4d483a
  5c9c8c:	89 85 08 fe ff ff    	mov    DWORD PTR [rbp-0x1f8],eax
  5c9c92:	83 bd 08 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1f8],0x0
  5c9c99:	74 1a                	je     5c9cb5
  5c9c9b:	83 bd 08 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1f8],0x0
  5c9ca2:	7e 75                	jle    5c9d19
  5c9ca4:	8b 85 08 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1f8]
  5c9caa:	89 c7                	mov    edi,eax
  5c9cac:	e8 4f ad f0 ff       	call   4d4a00
  5c9cb1:	85 c0                	test   eax,eax
  5c9cb3:	74 64                	je     5c9d19
  5c9cb5:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c9cbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9cbf:	48 83 c0 10          	add    rax,0x10
  5c9cc3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9cc6:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5c9ccd:	be 06 00 00 00       	mov    esi,0x6
  5c9cd2:	48 89 d7             	mov    rdi,rdx
  5c9cd5:	ff d0                	call   rax
  5c9cd7:	83 f8 07             	cmp    eax,0x7
  5c9cda:	7f 3d                	jg     5c9d19
  5c9cdc:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5c9ce3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9ce6:	48 83 c0 20          	add    rax,0x20
  5c9cea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c9ced:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5c9cf4:	48 8b 9d e8 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x718]
  5c9cfb:	48 89 d1             	mov    rcx,rdx
  5c9cfe:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5c9d01:	be 03 00 00 00       	mov    esi,0x3
  5c9d06:	48 89 df             	mov    rdi,rbx
  5c9d09:	ff d0                	call   rax
  5c9d0b:	3d cf 07 00 00       	cmp    eax,0x7cf
  5c9d10:	7f 07                	jg     5c9d19
  5c9d12:	b8 01 00 00 00       	mov    eax,0x1
  5c9d17:	eb 05                	jmp    5c9d1e
  5c9d19:	b8 00 00 00 00       	mov    eax,0x0
  5c9d1e:	84 c0                	test   al,al
  5c9d20:	0f 84 87 02 00 00    	je     5c9fad
  5c9d26:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9d2d:	75 1c                	jne    5c9d4b
  5c9d2f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9d36:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9d3c:	be 48 00 00 00       	mov    esi,0x48
  5c9d41:	48 89 c7             	mov    rdi,rax
  5c9d44:	e8 f1 aa f0 ff       	call   4d483a
  5c9d49:	eb 1a                	jmp    5c9d65
  5c9d4b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9d52:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9d58:	be 47 00 00 00       	mov    esi,0x47
  5c9d5d:	48 89 c7             	mov    rdi,rax
  5c9d60:	e8 d5 aa f0 ff       	call   4d483a
  5c9d65:	89 85 0c fe ff ff    	mov    DWORD PTR [rbp-0x1f4],eax
  5c9d6b:	83 bd 0c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1f4],0x0
  5c9d72:	79 0a                	jns    5c9d7e
  5c9d74:	c7 85 0c fe ff ff 00 	mov    DWORD PTR [rbp-0x1f4],0x0
  5c9d7b:	00 00 00 
  5c9d7e:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9d85:	75 1c                	jne    5c9da3
  5c9d87:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9d8e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9d94:	be 46 00 00 00       	mov    esi,0x46
  5c9d99:	48 89 c7             	mov    rdi,rax
  5c9d9c:	e8 99 aa f0 ff       	call   4d483a
  5c9da1:	eb 1a                	jmp    5c9dbd
  5c9da3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9daa:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9db0:	be 45 00 00 00       	mov    esi,0x45
  5c9db5:	48 89 c7             	mov    rdi,rax
  5c9db8:	e8 7d aa f0 ff       	call   4d483a
  5c9dbd:	89 85 10 fe ff ff    	mov    DWORD PTR [rbp-0x1f0],eax
  5c9dc3:	83 bd 10 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1f0],0x0
  5c9dca:	79 0a                	jns    5c9dd6
  5c9dcc:	c7 85 10 fe ff ff 00 	mov    DWORD PTR [rbp-0x1f0],0x0
  5c9dd3:	00 00 00 
  5c9dd6:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5c9ddc:	89 c1                	mov    ecx,eax
  5c9dde:	0f af 8d 10 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1f0]
  5c9de5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9dea:	89 c8                	mov    eax,ecx
  5c9dec:	f7 ea                	imul   edx
  5c9dee:	c1 fa 05             	sar    edx,0x5
  5c9df1:	89 c8                	mov    eax,ecx
  5c9df3:	c1 f8 1f             	sar    eax,0x1f
  5c9df6:	89 d1                	mov    ecx,edx
  5c9df8:	29 c1                	sub    ecx,eax
  5c9dfa:	89 c8                	mov    eax,ecx
  5c9dfc:	03 85 0c fe ff ff    	add    eax,DWORD PTR [rbp-0x1f4]
  5c9e02:	89 85 14 fe ff ff    	mov    DWORD PTR [rbp-0x1ec],eax
  5c9e08:	83 bd 14 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ec],0x0
  5c9e0f:	75 13                	jne    5c9e24
  5c9e11:	83 bd 10 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1f0],0x0
  5c9e18:	7e 0a                	jle    5c9e24
  5c9e1a:	c7 85 14 fe ff ff 01 	mov    DWORD PTR [rbp-0x1ec],0x1
  5c9e21:	00 00 00 
  5c9e24:	83 bd 14 fe ff ff 01 	cmp    DWORD PTR [rbp-0x1ec],0x1
  5c9e2b:	0f 8e 7c 01 00 00    	jle    5c9fad
  5c9e31:	83 bd ec fc ff ff 00 	cmp    DWORD PTR [rbp-0x314],0x0
  5c9e38:	75 6e                	jne    5c9ea8
  5c9e3a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9e41:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9e47:	be 9e 00 00 00       	mov    esi,0x9e
  5c9e4c:	48 89 c7             	mov    rdi,rax
  5c9e4f:	e8 e6 a9 f0 ff       	call   4d483a
  5c9e54:	ba 64 00 00 00       	mov    edx,0x64
  5c9e59:	89 d3                	mov    ebx,edx
  5c9e5b:	29 c3                	sub    ebx,eax
  5c9e5d:	89 d8                	mov    eax,ebx
  5c9e5f:	89 c1                	mov    ecx,eax
  5c9e61:	0f af 8d 14 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1ec]
  5c9e68:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9e6d:	89 c8                	mov    eax,ecx
  5c9e6f:	f7 ea                	imul   edx
  5c9e71:	c1 fa 05             	sar    edx,0x5
  5c9e74:	89 c8                	mov    eax,ecx
  5c9e76:	c1 f8 1f             	sar    eax,0x1f
  5c9e79:	89 d3                	mov    ebx,edx
  5c9e7b:	29 c3                	sub    ebx,eax
  5c9e7d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9e84:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9e8a:	be 1b 00 00 00       	mov    esi,0x1b
  5c9e8f:	48 89 c7             	mov    rdi,rax
  5c9e92:	e8 a3 a9 f0 ff       	call   4d483a
  5c9e97:	89 da                	mov    edx,ebx
  5c9e99:	29 c2                	sub    edx,eax
  5c9e9b:	89 d0                	mov    eax,edx
  5c9e9d:	48 98                	cdqe
  5c9e9f:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5c9ea6:	eb 6c                	jmp    5c9f14
  5c9ea8:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9eaf:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9eb5:	be 9d 00 00 00       	mov    esi,0x9d
  5c9eba:	48 89 c7             	mov    rdi,rax
  5c9ebd:	e8 78 a9 f0 ff       	call   4d483a
  5c9ec2:	ba 64 00 00 00       	mov    edx,0x64
  5c9ec7:	89 d1                	mov    ecx,edx
  5c9ec9:	29 c1                	sub    ecx,eax
  5c9ecb:	89 c8                	mov    eax,ecx
  5c9ecd:	89 c1                	mov    ecx,eax
  5c9ecf:	0f af 8d 14 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1ec]
  5c9ed6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9edb:	89 c8                	mov    eax,ecx
  5c9edd:	f7 ea                	imul   edx
  5c9edf:	c1 fa 05             	sar    edx,0x5
  5c9ee2:	89 c8                	mov    eax,ecx
  5c9ee4:	c1 f8 1f             	sar    eax,0x1f
  5c9ee7:	89 d3                	mov    ebx,edx
  5c9ee9:	29 c3                	sub    ebx,eax
  5c9eeb:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9ef2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9ef8:	be 1a 00 00 00       	mov    esi,0x1a
  5c9efd:	48 89 c7             	mov    rdi,rax
  5c9f00:	e8 35 a9 f0 ff       	call   4d483a
  5c9f05:	89 da                	mov    edx,ebx
  5c9f07:	29 c2                	sub    edx,eax
  5c9f09:	89 d0                	mov    eax,edx
  5c9f0b:	48 98                	cdqe
  5c9f0d:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5c9f14:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x0
  5c9f1b:	00 
  5c9f1c:	7f 0b                	jg     5c9f29
  5c9f1e:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x1
  5c9f25:	01 00 00 00 
  5c9f29:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9f30:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f36:	83 f8 05             	cmp    eax,0x5
  5c9f39:	75 72                	jne    5c9fad
  5c9f3b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9f42:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5c9f48:	83 f8 05             	cmp    eax,0x5
  5c9f4b:	75 60                	jne    5c9fad
  5c9f4d:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f53:	89 d0                	mov    eax,edx
  5c9f55:	c1 e0 04             	shl    eax,0x4
  5c9f58:	89 c1                	mov    ecx,eax
  5c9f5a:	29 d1                	sub    ecx,edx
  5c9f5c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9f61:	89 c8                	mov    eax,ecx
  5c9f63:	f7 ea                	imul   edx
  5c9f65:	c1 fa 05             	sar    edx,0x5
  5c9f68:	89 c8                	mov    eax,ecx
  5c9f6a:	c1 f8 1f             	sar    eax,0x1f
  5c9f6d:	89 d1                	mov    ecx,edx
  5c9f6f:	29 c1                	sub    ecx,eax
  5c9f71:	89 c8                	mov    eax,ecx
  5c9f73:	48 98                	cdqe
  5c9f75:	48 3b 85 98 fd ff ff 	cmp    rax,QWORD PTR [rbp-0x268]
  5c9f7c:	7e 2f                	jle    5c9fad
  5c9f7e:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  5c9f84:	89 d0                	mov    eax,edx
  5c9f86:	c1 e0 04             	shl    eax,0x4
  5c9f89:	89 c1                	mov    ecx,eax
  5c9f8b:	29 d1                	sub    ecx,edx
  5c9f8d:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9f92:	89 c8                	mov    eax,ecx
  5c9f94:	f7 ea                	imul   edx
  5c9f96:	c1 fa 05             	sar    edx,0x5
  5c9f99:	89 c8                	mov    eax,ecx
  5c9f9b:	c1 f8 1f             	sar    eax,0x1f
  5c9f9e:	89 d1                	mov    ecx,edx
  5c9fa0:	29 c1                	sub    ecx,eax
  5c9fa2:	89 c8                	mov    eax,ecx
  5c9fa4:	48 98                	cdqe
  5c9fa6:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5c9fad:	83 bd ec fc ff ff 02 	cmp    DWORD PTR [rbp-0x314],0x2
  5c9fb4:	74 51                	je     5ca007
  5c9fb6:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9fbd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9fc3:	be da 00 00 00       	mov    esi,0xda
  5c9fc8:	48 89 c7             	mov    rdi,rax
  5c9fcb:	e8 6a a8 f0 ff       	call   4d483a
  5c9fd0:	89 c7                	mov    edi,eax
  5c9fd2:	e8 29 aa f0 ff       	call   4d4a00
  5c9fd7:	85 c0                	test   eax,eax
  5c9fd9:	74 2c                	je     5ca007
  5c9fdb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9fe2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9fe8:	be 8c 00 00 00       	mov    esi,0x8c
  5c9fed:	48 89 c7             	mov    rdi,rax
  5c9ff0:	e8 45 a8 f0 ff       	call   4d483a
  5c9ff5:	89 c7                	mov    edi,eax
  5c9ff7:	e8 04 aa f0 ff       	call   4d4a00
  5c9ffc:	85 c0                	test   eax,eax
  5c9ffe:	75 07                	jne    5ca007
  5ca000:	b8 01 00 00 00       	mov    eax,0x1
  5ca005:	eb 05                	jmp    5ca00c
  5ca007:	b8 00 00 00 00       	mov    eax,0x0
  5ca00c:	84 c0                	test   al,al
  5ca00e:	74 0f                	je     5ca01f
  5ca010:	8b 85 8c fd ff ff    	mov    eax,DWORD PTR [rbp-0x274]
  5ca016:	48 98                	cdqe
  5ca018:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca01f:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5ca026:	00 
  5ca027:	79 0b                	jns    5ca034
  5ca029:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5ca030:	01 00 00 00 
  5ca034:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x1
  5ca03b:	01 
  5ca03c:	7e 68                	jle    5ca0a6
  5ca03e:	83 bd d8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x328],0x0
  5ca045:	74 5f                	je     5ca0a6
  5ca047:	b8 64 00 00 00       	mov    eax,0x64
  5ca04c:	2b 85 d8 fc ff ff    	sub    eax,DWORD PTR [rbp-0x328]
  5ca052:	48 98                	cdqe
  5ca054:	48 89 c1             	mov    rcx,rax
  5ca057:	48 0f af 8d 98 fd ff 	imul   rcx,QWORD PTR [rbp-0x268]
  5ca05e:	ff 
  5ca05f:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca066:	0a d7 a3 
  5ca069:	48 89 c8             	mov    rax,rcx
  5ca06c:	48 f7 ea             	imul   rdx
  5ca06f:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca073:	48 89 c2             	mov    rdx,rax
  5ca076:	48 c1 fa 06          	sar    rdx,0x6
  5ca07a:	48 89 c8             	mov    rax,rcx
  5ca07d:	48 c1 f8 3f          	sar    rax,0x3f
  5ca081:	48 89 d1             	mov    rcx,rdx
  5ca084:	48 29 c1             	sub    rcx,rax
  5ca087:	48 89 c8             	mov    rax,rcx
  5ca08a:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  5ca091:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x0
  5ca098:	00 
  5ca099:	7f 0b                	jg     5ca0a6
  5ca09b:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x1
  5ca0a2:	01 00 00 00 
  5ca0a6:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  5ca0ad:	89 85 f0 fc ff ff    	mov    DWORD PTR [rbp-0x310],eax
  5ca0b3:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca0ba:	74 50                	je     5ca10c
  5ca0bc:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca0c3:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5ca0ca:	0f bf d8             	movsx  ebx,ax
  5ca0cd:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca0d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca0da:	be b1 00 00 00       	mov    esi,0xb1
  5ca0df:	48 89 c7             	mov    rdi,rax
  5ca0e2:	e8 53 a7 f0 ff       	call   4d483a
  5ca0e7:	89 d9                	mov    ecx,ebx
  5ca0e9:	0f af c8             	imul   ecx,eax
  5ca0ec:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5ca0f1:	89 c8                	mov    eax,ecx
  5ca0f3:	f7 ea                	imul   edx
  5ca0f5:	c1 fa 05             	sar    edx,0x5
  5ca0f8:	89 c8                	mov    eax,ecx
  5ca0fa:	c1 f8 1f             	sar    eax,0x1f
  5ca0fd:	89 d1                	mov    ecx,edx
  5ca0ff:	29 c1                	sub    ecx,eax
  5ca101:	89 c8                	mov    eax,ecx
  5ca103:	48 98                	cdqe
  5ca105:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5ca10c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca113:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca119:	be aa 00 00 00       	mov    esi,0xaa
  5ca11e:	48 89 c7             	mov    rdi,rax
  5ca121:	e8 14 a7 f0 ff       	call   4d483a
  5ca126:	85 c0                	test   eax,eax
  5ca128:	0f 9f c0             	setg   al
  5ca12b:	84 c0                	test   al,al
  5ca12d:	0f 84 80 00 00 00    	je     5ca1b3
  5ca133:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca13a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca140:	be 43 00 00 00       	mov    esi,0x43
  5ca145:	48 89 c7             	mov    rdi,rax
  5ca148:	e8 ed a6 f0 ff       	call   4d483a
  5ca14d:	83 c0 64             	add    eax,0x64
  5ca150:	48 98                	cdqe
  5ca152:	48 89 c1             	mov    rcx,rax
  5ca155:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca15c:	ff 
  5ca15d:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca164:	0a d7 a3 
  5ca167:	48 89 c8             	mov    rax,rcx
  5ca16a:	48 f7 ea             	imul   rdx
  5ca16d:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca171:	48 89 c2             	mov    rdx,rax
  5ca174:	48 c1 fa 06          	sar    rdx,0x6
  5ca178:	48 89 c8             	mov    rax,rcx
  5ca17b:	48 c1 f8 3f          	sar    rax,0x3f
  5ca17f:	48 89 d1             	mov    rcx,rdx
  5ca182:	48 29 c1             	sub    rcx,rax
  5ca185:	48 89 c8             	mov    rax,rcx
  5ca188:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca18f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca196:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca19c:	b9 01 00 00 00       	mov    ecx,0x1
  5ca1a1:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ca1a6:	be aa 00 00 00       	mov    esi,0xaa
  5ca1ab:	48 89 c7             	mov    rdi,rax
  5ca1ae:	e8 2d 0a 04 00       	call   60abe0
  5ca1b3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca1ba:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca1c0:	be dd 01 00 00       	mov    esi,0x1dd
  5ca1c5:	48 89 c7             	mov    rdi,rax
  5ca1c8:	e8 6d a6 f0 ff       	call   4d483a
  5ca1cd:	85 c0                	test   eax,eax
  5ca1cf:	0f 9f c0             	setg   al
  5ca1d2:	84 c0                	test   al,al
  5ca1d4:	74 64                	je     5ca23a
  5ca1d6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca1dd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca1e3:	be dd 01 00 00       	mov    esi,0x1dd
  5ca1e8:	48 89 c7             	mov    rdi,rax
  5ca1eb:	e8 4a a6 f0 ff       	call   4d483a
  5ca1f0:	ba 64 00 00 00       	mov    edx,0x64
  5ca1f5:	89 d3                	mov    ebx,edx
  5ca1f7:	29 c3                	sub    ebx,eax
  5ca1f9:	89 d8                	mov    eax,ebx
  5ca1fb:	48 98                	cdqe
  5ca1fd:	48 89 c1             	mov    rcx,rax
  5ca200:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca207:	ff 
  5ca208:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca20f:	0a d7 a3 
  5ca212:	48 89 c8             	mov    rax,rcx
  5ca215:	48 f7 ea             	imul   rdx
  5ca218:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca21c:	48 89 c2             	mov    rdx,rax
  5ca21f:	48 c1 fa 06          	sar    rdx,0x6
  5ca223:	48 89 c8             	mov    rax,rcx
  5ca226:	48 c1 f8 3f          	sar    rax,0x3f
  5ca22a:	48 89 d1             	mov    rcx,rdx
  5ca22d:	48 29 c1             	sub    rcx,rax
  5ca230:	48 89 c8             	mov    rax,rcx
  5ca233:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca23a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca241:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca247:	be a9 00 00 00       	mov    esi,0xa9
  5ca24c:	48 89 c7             	mov    rdi,rax
  5ca24f:	e8 e6 a5 f0 ff       	call   4d483a
  5ca254:	85 c0                	test   eax,eax
  5ca256:	0f 9f c0             	setg   al
  5ca259:	84 c0                	test   al,al
  5ca25b:	0f 84 88 00 00 00    	je     5ca2e9
  5ca261:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca268:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca26e:	be 42 00 00 00       	mov    esi,0x42
  5ca273:	48 89 c7             	mov    rdi,rax
  5ca276:	e8 bf a5 f0 ff       	call   4d483a
  5ca27b:	ba 64 00 00 00       	mov    edx,0x64
  5ca280:	89 d3                	mov    ebx,edx
  5ca282:	29 c3                	sub    ebx,eax
  5ca284:	89 d8                	mov    eax,ebx
  5ca286:	48 98                	cdqe
  5ca288:	48 89 c1             	mov    rcx,rax
  5ca28b:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca292:	ff 
  5ca293:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5ca29a:	0a d7 a3 
  5ca29d:	48 89 c8             	mov    rax,rcx
  5ca2a0:	48 f7 ea             	imul   rdx
  5ca2a3:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5ca2a7:	48 89 c2             	mov    rdx,rax
  5ca2aa:	48 c1 fa 06          	sar    rdx,0x6
  5ca2ae:	48 89 c8             	mov    rax,rcx
  5ca2b1:	48 c1 f8 3f          	sar    rax,0x3f
  5ca2b5:	48 89 d1             	mov    rcx,rdx
  5ca2b8:	48 29 c1             	sub    rcx,rax
  5ca2bb:	48 89 c8             	mov    rax,rcx
  5ca2be:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca2c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca2cc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca2d2:	b9 01 00 00 00       	mov    ecx,0x1
  5ca2d7:	ba ff ff ff ff       	mov    edx,0xffffffff
  5ca2dc:	be a9 00 00 00       	mov    esi,0xa9
  5ca2e1:	48 89 c7             	mov    rdi,rax
  5ca2e4:	e8 f7 08 04 00       	call   60abe0
  5ca2e9:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca2f0:	74 16                	je     5ca308
  5ca2f2:	83 bd f4 fc ff ff 0c 	cmp    DWORD PTR [rbp-0x30c],0xc
  5ca2f9:	74 0d                	je     5ca308
  5ca2fb:	83 bd f4 fc ff ff 0d 	cmp    DWORD PTR [rbp-0x30c],0xd
  5ca302:	0f 85 f6 02 00 00    	jne    5ca5fe
  5ca308:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca30f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca315:	be 91 01 00 00       	mov    esi,0x191
  5ca31a:	48 89 c7             	mov    rdi,rax
  5ca31d:	e8 18 a5 f0 ff       	call   4d483a
  5ca322:	89 c3                	mov    ebx,eax
  5ca324:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca32b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca331:	be 92 01 00 00       	mov    esi,0x192
  5ca336:	48 89 c7             	mov    rdi,rax
  5ca339:	e8 fc a4 f0 ff       	call   4d483a
  5ca33e:	89 da                	mov    edx,ebx
  5ca340:	29 c2                	sub    edx,eax
  5ca342:	89 d0                	mov    eax,edx
  5ca344:	89 85 18 fe ff ff    	mov    DWORD PTR [rbp-0x1e8],eax
  5ca34a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca351:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca357:	be 93 01 00 00       	mov    esi,0x193
  5ca35c:	48 89 c7             	mov    rdi,rax
  5ca35f:	e8 d6 a4 f0 ff       	call   4d483a
  5ca364:	89 c3                	mov    ebx,eax
  5ca366:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca36d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca373:	be 94 01 00 00       	mov    esi,0x194
  5ca378:	48 89 c7             	mov    rdi,rax
  5ca37b:	e8 ba a4 f0 ff       	call   4d483a
  5ca380:	89 d9                	mov    ecx,ebx
  5ca382:	29 c1                	sub    ecx,eax
  5ca384:	89 c8                	mov    eax,ecx
  5ca386:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5ca38c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca393:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca399:	be 95 01 00 00       	mov    esi,0x195
  5ca39e:	48 89 c7             	mov    rdi,rax
  5ca3a1:	e8 94 a4 f0 ff       	call   4d483a
  5ca3a6:	89 c3                	mov    ebx,eax
  5ca3a8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca3af:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3b5:	be 96 01 00 00       	mov    esi,0x196
  5ca3ba:	48 89 c7             	mov    rdi,rax
  5ca3bd:	e8 78 a4 f0 ff       	call   4d483a
  5ca3c2:	89 da                	mov    edx,ebx
  5ca3c4:	29 c2                	sub    edx,eax
  5ca3c6:	89 d0                	mov    eax,edx
  5ca3c8:	89 85 20 fe ff ff    	mov    DWORD PTR [rbp-0x1e0],eax
  5ca3ce:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca3d5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3db:	be 97 01 00 00       	mov    esi,0x197
  5ca3e0:	48 89 c7             	mov    rdi,rax
  5ca3e3:	e8 52 a4 f0 ff       	call   4d483a
  5ca3e8:	89 c3                	mov    ebx,eax
  5ca3ea:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca3f1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca3f7:	be 98 01 00 00       	mov    esi,0x198
  5ca3fc:	48 89 c7             	mov    rdi,rax
  5ca3ff:	e8 36 a4 f0 ff       	call   4d483a
  5ca404:	89 d9                	mov    ecx,ebx
  5ca406:	29 c1                	sub    ecx,eax
  5ca408:	89 c8                	mov    eax,ecx
  5ca40a:	89 85 24 fe ff ff    	mov    DWORD PTR [rbp-0x1dc],eax
  5ca410:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca417:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca41d:	be 99 01 00 00       	mov    esi,0x199
  5ca422:	48 89 c7             	mov    rdi,rax
  5ca425:	e8 10 a4 f0 ff       	call   4d483a
  5ca42a:	89 c3                	mov    ebx,eax
  5ca42c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca433:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca439:	be 9a 01 00 00       	mov    esi,0x19a
  5ca43e:	48 89 c7             	mov    rdi,rax
  5ca441:	e8 f4 a3 f0 ff       	call   4d483a
  5ca446:	89 da                	mov    edx,ebx
  5ca448:	29 c2                	sub    edx,eax
  5ca44a:	89 d0                	mov    eax,edx
  5ca44c:	89 85 28 fe ff ff    	mov    DWORD PTR [rbp-0x1d8],eax
  5ca452:	b8 00 00 00 00       	mov    eax,0x0
  5ca457:	83 bd 18 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e8],0x0
  5ca45e:	0f 49 85 18 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e8]
  5ca465:	89 85 18 fe ff ff    	mov    DWORD PTR [rbp-0x1e8],eax
  5ca46b:	b8 00 00 00 00       	mov    eax,0x0
  5ca470:	83 bd 1c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e4],0x0
  5ca477:	0f 49 85 1c fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e4]
  5ca47e:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5ca484:	b8 00 00 00 00       	mov    eax,0x0
  5ca489:	83 bd 20 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e0],0x0
  5ca490:	0f 49 85 20 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1e0]
  5ca497:	89 85 20 fe ff ff    	mov    DWORD PTR [rbp-0x1e0],eax
  5ca49d:	b8 00 00 00 00       	mov    eax,0x0
  5ca4a2:	83 bd 24 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1dc],0x0
  5ca4a9:	0f 49 85 24 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1dc]
  5ca4b0:	89 85 24 fe ff ff    	mov    DWORD PTR [rbp-0x1dc],eax
  5ca4b6:	b8 00 00 00 00       	mov    eax,0x0
  5ca4bb:	83 bd 28 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1d8],0x0
  5ca4c2:	0f 49 85 28 fe ff ff 	cmovns eax,DWORD PTR [rbp-0x1d8]
  5ca4c9:	89 85 28 fe ff ff    	mov    DWORD PTR [rbp-0x1d8],eax
  5ca4cf:	8b 85 1c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e4]
  5ca4d5:	8b 95 18 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1e8]
  5ca4db:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ca4de:	03 85 20 fe ff ff    	add    eax,DWORD PTR [rbp-0x1e0]
  5ca4e4:	03 85 24 fe ff ff    	add    eax,DWORD PTR [rbp-0x1dc]
  5ca4ea:	03 85 28 fe ff ff    	add    eax,DWORD PTR [rbp-0x1d8]
  5ca4f0:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca4f6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca4fd:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca503:	83 f8 05             	cmp    eax,0x5
  5ca506:	0f 85 83 00 00 00    	jne    5ca58f
  5ca50c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca513:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ca519:	83 f8 05             	cmp    eax,0x5
  5ca51c:	75 71                	jne    5ca58f
  5ca51e:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca524:	69 c0 2c 01 00 00    	imul   eax,eax,0x12c
  5ca52a:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca530:	83 c2 64             	add    edx,0x64
  5ca533:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca539:	89 c2                	mov    edx,eax
  5ca53b:	c1 fa 1f             	sar    edx,0x1f
  5ca53e:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca544:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca54a:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca550:	05 e8 03 00 00       	add    eax,0x3e8
  5ca555:	48 98                	cdqe
  5ca557:	48 89 c1             	mov    rcx,rax
  5ca55a:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca561:	ff 
  5ca562:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5ca569:	9b c4 20 
  5ca56c:	48 89 c8             	mov    rax,rcx
  5ca56f:	48 f7 ea             	imul   rdx
  5ca572:	48 c1 fa 07          	sar    rdx,0x7
  5ca576:	48 89 c8             	mov    rax,rcx
  5ca579:	48 c1 f8 3f          	sar    rax,0x3f
  5ca57d:	48 89 d1             	mov    rcx,rdx
  5ca580:	48 29 c1             	sub    rcx,rax
  5ca583:	48 89 c8             	mov    rax,rcx
  5ca586:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca58d:	eb 6f                	jmp    5ca5fe
  5ca58f:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca595:	69 c0 d0 07 00 00    	imul   eax,eax,0x7d0
  5ca59b:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5ca5a1:	83 c2 64             	add    edx,0x64
  5ca5a4:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  5ca5aa:	89 c2                	mov    edx,eax
  5ca5ac:	c1 fa 1f             	sar    edx,0x1f
  5ca5af:	f7 bd b0 f8 ff ff    	idiv   DWORD PTR [rbp-0x750]
  5ca5b5:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5ca5bb:	8b 85 2c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d4]
  5ca5c1:	05 e8 03 00 00       	add    eax,0x3e8
  5ca5c6:	48 98                	cdqe
  5ca5c8:	48 89 c1             	mov    rcx,rax
  5ca5cb:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca5d2:	ff 
  5ca5d3:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5ca5da:	9b c4 20 
  5ca5dd:	48 89 c8             	mov    rax,rcx
  5ca5e0:	48 f7 ea             	imul   rdx
  5ca5e3:	48 c1 fa 07          	sar    rdx,0x7
  5ca5e7:	48 89 c8             	mov    rax,rcx
  5ca5ea:	48 c1 f8 3f          	sar    rax,0x3f
  5ca5ee:	48 89 d1             	mov    rcx,rdx
  5ca5f1:	48 29 c1             	sub    rcx,rax
  5ca5f4:	48 89 c8             	mov    rax,rcx
  5ca5f7:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca5fe:	c7 85 a0 fd ff ff 00 	mov    DWORD PTR [rbp-0x260],0x0
  5ca605:	00 00 00 
  5ca608:	c7 85 a4 fd ff ff 00 	mov    DWORD PTR [rbp-0x25c],0x0
  5ca60f:	00 00 00 
  5ca612:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca619:	74 40                	je     5ca65b
  5ca61b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca622:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca628:	be e2 00 00 00       	mov    esi,0xe2
  5ca62d:	48 89 c7             	mov    rdi,rax
  5ca630:	e8 05 a2 f0 ff       	call   4d483a
  5ca635:	89 85 a0 fd ff ff    	mov    DWORD PTR [rbp-0x260],eax
  5ca63b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca642:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca648:	be 90 00 00 00       	mov    esi,0x90
  5ca64d:	48 89 c7             	mov    rdi,rax
  5ca650:	e8 e5 a1 f0 ff       	call   4d483a
  5ca655:	89 85 a4 fd ff ff    	mov    DWORD PTR [rbp-0x25c],eax
  5ca65b:	83 bd a0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x260],0x0
  5ca662:	75 0d                	jne    5ca671
  5ca664:	83 bd a4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x25c],0x0
  5ca66b:	0f 84 75 01 00 00    	je     5ca7e6
  5ca671:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca678:	48 89 c7             	mov    rdi,rax
  5ca67b:	e8 14 55 03 00       	call   5ffb94
  5ca680:	48 89 85 30 fe ff ff 	mov    QWORD PTR [rbp-0x1d0],rax
  5ca687:	48 83 bd 30 fe ff ff 	cmp    QWORD PTR [rbp-0x1d0],0x0
  5ca68e:	00 
  5ca68f:	0f 84 51 01 00 00    	je     5ca7e6
  5ca695:	48 8b 85 30 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1d0]
  5ca69c:	48 05 a8 03 00 00    	add    rax,0x3a8
  5ca6a2:	be 02 00 00 00       	mov    esi,0x2
  5ca6a7:	48 89 c7             	mov    rdi,rax
  5ca6aa:	e8 cd f2 19 00       	call   76997c
  5ca6af:	89 85 3c fe ff ff    	mov    DWORD PTR [rbp-0x1c4],eax
  5ca6b5:	83 bd 3c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1c4],0x0
  5ca6bc:	0f 8e 24 01 00 00    	jle    5ca7e6
  5ca6c2:	48 8b 05 ff 3d 8c 01 	mov    rax,QWORD PTR [rip+0x18c3dff]        # 1e8e4c8
  5ca6c9:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5ca6d0:	8b 95 3c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1c4]
  5ca6d6:	89 d6                	mov    esi,edx
  5ca6d8:	48 89 c7             	mov    rdi,rax
  5ca6db:	e8 a0 97 f2 ff       	call   4f3e80
  5ca6e0:	48 89 85 40 fe ff ff 	mov    QWORD PTR [rbp-0x1c0],rax
  5ca6e7:	48 83 bd 40 fe ff ff 	cmp    QWORD PTR [rbp-0x1c0],0x0
  5ca6ee:	00 
  5ca6ef:	0f 84 f1 00 00 00    	je     5ca7e6
  5ca6f5:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca6fc:	48 89 c7             	mov    rdi,rax
  5ca6ff:	e8 82 28 18 00       	call   74cf86
  5ca704:	83 f8 01             	cmp    eax,0x1
  5ca707:	0f 94 c0             	sete   al
  5ca70a:	84 c0                	test   al,al
  5ca70c:	74 32                	je     5ca740
  5ca70e:	8b 85 a0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x260]
  5ca714:	48 98                	cdqe
  5ca716:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5ca71d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca724:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca72a:	be e1 00 00 00       	mov    esi,0xe1
  5ca72f:	48 89 c7             	mov    rdi,rax
  5ca732:	e8 03 a1 f0 ff       	call   4d483a
  5ca737:	48 98                	cdqe
  5ca739:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5ca740:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca747:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca74d:	be 33 00 00 00       	mov    esi,0x33
  5ca752:	48 89 c7             	mov    rdi,rax
  5ca755:	e8 e0 a0 f0 ff       	call   4d483a
  5ca75a:	89 85 48 fe ff ff    	mov    DWORD PTR [rbp-0x1b8],eax
  5ca760:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5ca767:	48 89 c7             	mov    rdi,rax
  5ca76a:	e8 17 28 18 00       	call   74cf86
  5ca76f:	8b 95 48 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1b8]
  5ca775:	89 d3                	mov    ebx,edx
  5ca777:	89 c1                	mov    ecx,eax
  5ca779:	d3 fb                	sar    ebx,cl
  5ca77b:	89 d8                	mov    eax,ebx
  5ca77d:	83 e0 01             	and    eax,0x1
  5ca780:	84 c0                	test   al,al
  5ca782:	74 62                	je     5ca7e6
  5ca784:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca78b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca791:	be 91 00 00 00       	mov    esi,0x91
  5ca796:	48 89 c7             	mov    rdi,rax
  5ca799:	e8 9c a0 f0 ff       	call   4d483a
  5ca79e:	89 85 4c fe ff ff    	mov    DWORD PTR [rbp-0x1b4],eax
  5ca7a4:	83 bd 4c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1b4],0x0
  5ca7ab:	75 0a                	jne    5ca7b7
  5ca7ad:	c7 85 4c fe ff ff 64 	mov    DWORD PTR [rbp-0x1b4],0x64
  5ca7b4:	00 00 00 
  5ca7b7:	8b 85 a4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x25c]
  5ca7bd:	89 c1                	mov    ecx,eax
  5ca7bf:	0f af 8d 4c fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1b4]
  5ca7c6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5ca7cb:	89 c8                	mov    eax,ecx
  5ca7cd:	f7 ea                	imul   edx
  5ca7cf:	c1 fa 05             	sar    edx,0x5
  5ca7d2:	89 c8                	mov    eax,ecx
  5ca7d4:	c1 f8 1f             	sar    eax,0x1f
  5ca7d7:	89 d1                	mov    ecx,edx
  5ca7d9:	29 c1                	sub    ecx,eax
  5ca7db:	89 c8                	mov    eax,ecx
  5ca7dd:	48 98                	cdqe
  5ca7df:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5ca7e6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca7ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca7f3:	be df 00 00 00       	mov    esi,0xdf
  5ca7f8:	48 89 c7             	mov    rdi,rax
  5ca7fb:	e8 3a a0 f0 ff       	call   4d483a
  5ca800:	89 c3                	mov    ebx,eax
  5ca802:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ca809:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca80f:	be e0 00 00 00       	mov    esi,0xe0
  5ca814:	48 89 c7             	mov    rdi,rax
  5ca817:	e8 1e a0 f0 ff       	call   4d483a
  5ca81c:	89 da                	mov    edx,ebx
  5ca81e:	29 c2                	sub    edx,eax
  5ca820:	89 d0                	mov    eax,edx
  5ca822:	89 85 a8 fd ff ff    	mov    DWORD PTR [rbp-0x258],eax
  5ca828:	b8 00 00 00 00       	mov    eax,0x0
  5ca82d:	83 bd a8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x258],0x0
  5ca834:	0f 49 85 a8 fd ff ff 	cmovns eax,DWORD PTR [rbp-0x258]
  5ca83b:	89 85 a8 fd ff ff    	mov    DWORD PTR [rbp-0x258],eax
  5ca841:	8b 85 a8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x258]
  5ca847:	89 c7                	mov    edi,eax
  5ca849:	e8 b2 a1 f0 ff       	call   4d4a00
  5ca84e:	85 c0                	test   eax,eax
  5ca850:	0f 95 c0             	setne  al
  5ca853:	84 c0                	test   al,al
  5ca855:	74 1c                	je     5ca873
  5ca857:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5ca85e:	48 89 c2             	mov    rdx,rax
  5ca861:	48 c1 ea 3f          	shr    rdx,0x3f
  5ca865:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ca869:	48 d1 f8             	sar    rax,1
  5ca86c:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5ca873:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca87a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca880:	be 8b 01 00 00       	mov    esi,0x18b
  5ca885:	48 89 c7             	mov    rdi,rax
  5ca888:	e8 ad 9f f0 ff       	call   4d483a
  5ca88d:	89 c7                	mov    edi,eax
  5ca88f:	e8 6c a1 f0 ff       	call   4d4a00
  5ca894:	85 c0                	test   eax,eax
  5ca896:	0f 95 c0             	setne  al
  5ca899:	84 c0                	test   al,al
  5ca89b:	74 07                	je     5ca8a4
  5ca89d:	48 d1 a5 90 fd ff ff 	shl    QWORD PTR [rbp-0x270],1
  5ca8a4:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5ca8ab:	00 
  5ca8ac:	0f 8e 3e 0a 00 00    	jle    5cb2f0
  5ca8b2:	83 bd f4 fc ff ff 0a 	cmp    DWORD PTR [rbp-0x30c],0xa
  5ca8b9:	74 16                	je     5ca8d1
  5ca8bb:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5ca8c2:	74 0d                	je     5ca8d1
  5ca8c4:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5ca8cb:	0f 85 1f 0a 00 00    	jne    5cb2f0
  5ca8d1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca8d8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca8de:	be b4 00 00 00       	mov    esi,0xb4
  5ca8e3:	48 89 c7             	mov    rdi,rax
  5ca8e6:	e8 4f 9f f0 ff       	call   4d483a
  5ca8eb:	89 85 50 fe ff ff    	mov    DWORD PTR [rbp-0x1b0],eax
  5ca8f1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca8f8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca8fe:	be b3 00 00 00       	mov    esi,0xb3
  5ca903:	48 89 c7             	mov    rdi,rax
  5ca906:	e8 2f 9f f0 ff       	call   4d483a
  5ca90b:	89 85 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],eax
  5ca911:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5ca918:	0f 8e 5d 01 00 00    	jle    5caa7b
  5ca91e:	83 bd 50 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1b0],0x0
  5ca925:	0f 8e 50 01 00 00    	jle    5caa7b
  5ca92b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca932:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca938:	be e5 01 00 00       	mov    esi,0x1e5
  5ca93d:	48 89 c7             	mov    rdi,rax
  5ca940:	e8 f5 9e f0 ff       	call   4d483a
  5ca945:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5ca949:	f2 0f 10 0d 5f 90 dc 	movsd  xmm1,QWORD PTR [rip+0xdc905f]        # 13939b0
  5ca950:	00 
  5ca951:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5ca955:	f2 0f 10 0d 5b 90 dc 	movsd  xmm1,QWORD PTR [rip+0xdc905b]        # 13939b8
  5ca95c:	00 
  5ca95d:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5ca961:	66 0f 14 c0          	unpcklpd xmm0,xmm0
  5ca965:	66 0f 5a c0          	cvtpd2ps xmm0,xmm0
  5ca969:	f3 0f 11 85 58 fe ff 	movss  DWORD PTR [rbp-0x1a8],xmm0
  5ca970:	ff 
  5ca971:	0f 57 c0             	xorps  xmm0,xmm0
  5ca974:	0f 2e 85 58 fe ff ff 	ucomiss xmm0,DWORD PTR [rbp-0x1a8]
  5ca97b:	0f 97 c0             	seta   al
  5ca97e:	84 c0                	test   al,al
  5ca980:	74 0b                	je     5ca98d
  5ca982:	b8 00 00 00 00       	mov    eax,0x0
  5ca987:	89 85 58 fe ff ff    	mov    DWORD PTR [rbp-0x1a8],eax
  5ca98d:	f3 0f 2a 85 50 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x1b0]
  5ca994:	ff 
  5ca995:	f3 0f 59 85 58 fe ff 	mulss  xmm0,DWORD PTR [rbp-0x1a8]
  5ca99c:	ff 
  5ca99d:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5ca9a1:	89 85 50 fe ff ff    	mov    DWORD PTR [rbp-0x1b0],eax
  5ca9a7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ca9ae:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ca9b4:	be 0f 00 00 00       	mov    esi,0xf
  5ca9b9:	48 89 c7             	mov    rdi,rax
  5ca9bc:	e8 79 9e f0 ff       	call   4d483a
  5ca9c1:	89 85 5c fe ff ff    	mov    DWORD PTR [rbp-0x1a4],eax
  5ca9c7:	8b 85 50 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1b0]
  5ca9cd:	48 98                	cdqe
  5ca9cf:	48 89 c1             	mov    rcx,rax
  5ca9d2:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5ca9d9:	ff 
  5ca9da:	8b 95 54 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ac]
  5ca9e0:	89 d0                	mov    eax,edx
  5ca9e2:	c1 e0 02             	shl    eax,0x2
  5ca9e5:	01 d0                	add    eax,edx
  5ca9e7:	01 c0                	add    eax,eax
  5ca9e9:	48 98                	cdqe
  5ca9eb:	48 89 85 b0 f8 ff ff 	mov    QWORD PTR [rbp-0x750],rax
  5ca9f2:	48 89 ca             	mov    rdx,rcx
  5ca9f5:	48 89 d0             	mov    rax,rdx
  5ca9f8:	48 c1 fa 3f          	sar    rdx,0x3f
  5ca9fc:	48 f7 bd b0 f8 ff ff 	idiv   QWORD PTR [rbp-0x750]
  5caa03:	89 85 60 fe ff ff    	mov    DWORD PTR [rbp-0x1a0],eax
  5caa09:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa0f:	3b 85 5c fe ff ff    	cmp    eax,DWORD PTR [rbp-0x1a4]
  5caa15:	7e 0c                	jle    5caa23
  5caa17:	8b 85 5c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a4]
  5caa1d:	89 85 60 fe ff ff    	mov    DWORD PTR [rbp-0x1a0],eax
  5caa23:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa29:	89 c1                	mov    ecx,eax
  5caa2b:	0f af 8d 54 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1ac]
  5caa32:	ba 67 66 66 66       	mov    edx,0x66666667
  5caa37:	89 c8                	mov    eax,ecx
  5caa39:	f7 ea                	imul   edx
  5caa3b:	c1 fa 02             	sar    edx,0x2
  5caa3e:	89 c8                	mov    eax,ecx
  5caa40:	c1 f8 1f             	sar    eax,0x1f
  5caa43:	89 d1                	mov    ecx,edx
  5caa45:	29 c1                	sub    ecx,eax
  5caa47:	89 c8                	mov    eax,ecx
  5caa49:	48 98                	cdqe
  5caa4b:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5caa52:	8b 85 60 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1a0]
  5caa58:	89 c2                	mov    edx,eax
  5caa5a:	f7 da                	neg    edx
  5caa5c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5caa63:	48 05 c0 01 00 00    	add    rax,0x1c0
  5caa69:	b9 01 00 00 00       	mov    ecx,0x1
  5caa6e:	be 0f 00 00 00       	mov    esi,0xf
  5caa73:	48 89 c7             	mov    rdi,rax
  5caa76:	e8 65 01 04 00       	call   60abe0
  5caa7b:	48 83 bd c0 fc ff ff 	cmp    QWORD PTR [rbp-0x340],0x0
  5caa82:	00 
  5caa83:	0f 84 32 07 00 00    	je     5cb1bb
  5caa89:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5caa90:	00 
  5caa91:	7e 21                	jle    5caab4
  5caa93:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5caa9a:	48 05 c8 68 00 00    	add    rax,0x68c8
  5caaa0:	48 89 c7             	mov    rdi,rax
  5caaa3:	e8 da 24 f6 ff       	call   52cf82
  5caaa8:	48 85 c0             	test   rax,rax
  5caaab:	74 07                	je     5caab4
  5caaad:	b8 01 00 00 00       	mov    eax,0x1
  5caab2:	eb 05                	jmp    5caab9
  5caab4:	b8 00 00 00 00       	mov    eax,0x0
  5caab9:	84 c0                	test   al,al
  5caabb:	0f 84 7b 03 00 00    	je     5cae3c
  5caac1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5caac8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5caace:	be 6c 01 00 00       	mov    esi,0x16c
  5caad3:	48 89 c7             	mov    rdi,rax
  5caad6:	e8 5f 9d f0 ff       	call   4d483a
  5caadb:	89 85 64 fe ff ff    	mov    DWORD PTR [rbp-0x19c],eax
  5caae1:	83 bd 64 fe ff ff 00 	cmp    DWORD PTR [rbp-0x19c],0x0
  5caae8:	0f 84 4e 03 00 00    	je     5cae3c
  5caaee:	c7 85 10 fa ff ff 00 	mov    DWORD PTR [rbp-0x5f0],0x0
  5caaf5:	00 00 00 
  5caaf8:	c7 85 14 fa ff ff 00 	mov    DWORD PTR [rbp-0x5ec],0x0
  5caaff:	00 00 00 
  5cab02:	c7 85 18 fa ff ff 00 	mov    DWORD PTR [rbp-0x5e8],0x0
  5cab09:	00 00 00 
  5cab0c:	c7 85 68 fe ff ff 00 	mov    DWORD PTR [rbp-0x198],0x0
  5cab13:	00 00 00 
  5cab16:	eb 7b                	jmp    5cab93
  5cab18:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cab1e:	48 98                	cdqe
  5cab20:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cab27:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5cab2e:	48 89 c6             	mov    rsi,rax
  5cab31:	48 89 d7             	mov    rdi,rdx
  5cab34:	e8 83 24 f6 ff       	call   52cfbc
  5cab39:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5cab3c:	89 c6                	mov    esi,eax
  5cab3e:	48 8b 05 db 2d 8c 01 	mov    rax,QWORD PTR [rip+0x18c2ddb]        # 1e8d920
  5cab45:	48 89 c7             	mov    rdi,rax
  5cab48:	e8 21 c6 00 00       	call   5d716e
  5cab4d:	0f be c0             	movsx  eax,al
  5cab50:	85 c0                	test   eax,eax
  5cab52:	74 07                	je     5cab5b
  5cab54:	83 f8 01             	cmp    eax,0x1
  5cab57:	74 13                	je     5cab6c
  5cab59:	eb 22                	jmp    5cab7d
  5cab5b:	8b 85 10 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5f0]
  5cab61:	83 c0 01             	add    eax,0x1
  5cab64:	89 85 10 fa ff ff    	mov    DWORD PTR [rbp-0x5f0],eax
  5cab6a:	eb 20                	jmp    5cab8c
  5cab6c:	8b 85 14 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5ec]
  5cab72:	83 c0 01             	add    eax,0x1
  5cab75:	89 85 14 fa ff ff    	mov    DWORD PTR [rbp-0x5ec],eax
  5cab7b:	eb 0f                	jmp    5cab8c
  5cab7d:	8b 85 18 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5e8]
  5cab83:	83 c0 01             	add    eax,0x1
  5cab86:	89 85 18 fa ff ff    	mov    DWORD PTR [rbp-0x5e8],eax
  5cab8c:	83 85 68 fe ff ff 01 	add    DWORD PTR [rbp-0x198],0x1
  5cab93:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5cab9a:	48 05 c8 68 00 00    	add    rax,0x68c8
  5caba0:	48 89 c7             	mov    rdi,rax
  5caba3:	e8 da 23 f6 ff       	call   52cf82
  5caba8:	3b 85 68 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x198]
  5cabae:	0f 9f c0             	setg   al
  5cabb1:	84 c0                	test   al,al
  5cabb3:	0f 85 5f ff ff ff    	jne    5cab18
  5cabb9:	c7 85 6c fe ff ff 02 	mov    DWORD PTR [rbp-0x194],0x2
  5cabc0:	00 00 00 
  5cabc3:	8b 85 10 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5f0]
  5cabc9:	85 c0                	test   eax,eax
  5cabcb:	7e 0c                	jle    5cabd9
  5cabcd:	c7 85 6c fe ff ff 00 	mov    DWORD PTR [rbp-0x194],0x0
  5cabd4:	00 00 00 
  5cabd7:	eb 20                	jmp    5cabf9
  5cabd9:	8b 85 14 fa ff ff    	mov    eax,DWORD PTR [rbp-0x5ec]
  5cabdf:	85 c0                	test   eax,eax
  5cabe1:	7e 0c                	jle    5cabef
  5cabe3:	c7 85 6c fe ff ff 01 	mov    DWORD PTR [rbp-0x194],0x1
  5cabea:	00 00 00 
  5cabed:	eb 0a                	jmp    5cabf9
  5cabef:	c7 85 6c fe ff ff 02 	mov    DWORD PTR [rbp-0x194],0x2
  5cabf6:	00 00 00 
  5cabf9:	8b 85 64 fe ff ff    	mov    eax,DWORD PTR [rbp-0x19c]
  5cabff:	48 98                	cdqe
  5cac01:	48 89 c1             	mov    rcx,rax
  5cac04:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cac0b:	ff 
  5cac0c:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cac13:	0a d7 a3 
  5cac16:	48 89 c8             	mov    rax,rcx
  5cac19:	48 f7 ea             	imul   rdx
  5cac1c:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cac20:	48 89 c2             	mov    rdx,rax
  5cac23:	48 c1 fa 06          	sar    rdx,0x6
  5cac27:	48 89 c8             	mov    rax,rcx
  5cac2a:	48 c1 f8 3f          	sar    rax,0x3f
  5cac2e:	48 89 d1             	mov    rcx,rdx
  5cac31:	48 29 c1             	sub    rcx,rax
  5cac34:	48 89 c8             	mov    rax,rcx
  5cac37:	89 85 70 fe ff ff    	mov    DWORD PTR [rbp-0x190],eax
  5cac3d:	c7 85 68 fe ff ff 00 	mov    DWORD PTR [rbp-0x198],0x0
  5cac44:	00 00 00 
  5cac47:	e9 ca 01 00 00       	jmp    5cae16
  5cac4c:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cac52:	48 98                	cdqe
  5cac54:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cac5b:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5cac62:	48 89 c6             	mov    rsi,rax
  5cac65:	48 89 d7             	mov    rdi,rdx
  5cac68:	e8 4f 23 f6 ff       	call   52cfbc
  5cac6d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5cac70:	89 c6                	mov    esi,eax
  5cac72:	48 8b 05 a7 2c 8c 01 	mov    rax,QWORD PTR [rip+0x18c2ca7]        # 1e8d920
  5cac79:	48 89 c7             	mov    rdi,rax
  5cac7c:	e8 ed c4 00 00       	call   5d716e
  5cac81:	0f be c0             	movsx  eax,al
  5cac84:	89 85 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],eax
  5cac8a:	83 bd 74 fe ff ff 00 	cmp    DWORD PTR [rbp-0x18c],0x0
  5cac91:	75 09                	jne    5cac9c
  5cac93:	83 bd 6c fe ff ff 00 	cmp    DWORD PTR [rbp-0x194],0x0
  5cac9a:	74 39                	je     5cacd5
  5cac9c:	83 bd 74 fe ff ff 01 	cmp    DWORD PTR [rbp-0x18c],0x1
  5caca3:	75 09                	jne    5cacae
  5caca5:	83 bd 6c fe ff ff 01 	cmp    DWORD PTR [rbp-0x194],0x1
  5cacac:	74 27                	je     5cacd5
  5cacae:	83 bd 74 fe ff ff 00 	cmp    DWORD PTR [rbp-0x18c],0x0
  5cacb5:	0f 84 54 01 00 00    	je     5cae0f
  5cacbb:	83 bd 74 fe ff ff 01 	cmp    DWORD PTR [rbp-0x18c],0x1
  5cacc2:	0f 84 47 01 00 00    	je     5cae0f
  5cacc8:	83 bd 6c fe ff ff 02 	cmp    DWORD PTR [rbp-0x194],0x2
  5caccf:	0f 85 3a 01 00 00    	jne    5cae0f
  5cacd5:	8b 85 68 fe ff ff    	mov    eax,DWORD PTR [rbp-0x198]
  5cacdb:	48 98                	cdqe
  5cacdd:	48 8b 95 c0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x340]
  5cace4:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5caceb:	48 89 c6             	mov    rsi,rax
  5cacee:	48 89 d7             	mov    rdi,rdx
  5cacf1:	e8 c6 22 f6 ff       	call   52cfbc
  5cacf6:	8b 10                	mov    edx,DWORD PTR [rax]
  5cacf8:	48 8b 05 c9 37 8c 01 	mov    rax,QWORD PTR [rip+0x18c37c9]        # 1e8e4c8
  5cacff:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5cad06:	89 d6                	mov    esi,edx
  5cad08:	48 89 c7             	mov    rdi,rax
  5cad0b:	e8 1e 07 ef ff       	call   4bb42e
  5cad10:	48 89 85 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rax
  5cad17:	48 83 bd 78 fe ff ff 	cmp    QWORD PTR [rbp-0x188],0x0
  5cad1e:	00 
  5cad1f:	0f 84 ea 00 00 00    	je     5cae0f
  5cad25:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  5cad2b:	48 98                	cdqe
  5cad2d:	8b 84 85 10 fa ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x5f0]
  5cad34:	89 85 bc f8 ff ff    	mov    DWORD PTR [rbp-0x744],eax
  5cad3a:	8b 85 70 fe ff ff    	mov    eax,DWORD PTR [rbp-0x190]
  5cad40:	89 c2                	mov    edx,eax
  5cad42:	c1 fa 1f             	sar    edx,0x1f
  5cad45:	f7 bd bc f8 ff ff    	idiv   DWORD PTR [rbp-0x744]
  5cad4b:	89 85 80 fe ff ff    	mov    DWORD PTR [rbp-0x180],eax
  5cad51:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cad57:	89 c2                	mov    edx,eax
  5cad59:	f7 da                	neg    edx
  5cad5b:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cad62:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cad68:	b9 01 00 00 00       	mov    ecx,0x1
  5cad6d:	be 02 00 00 00       	mov    esi,0x2
  5cad72:	48 89 c7             	mov    rdi,rax
  5cad75:	e8 66 fe 03 00       	call   60abe0
  5cad7a:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cad80:	29 85 70 fe ff ff    	sub    DWORD PTR [rbp-0x190],eax
  5cad86:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  5cad8c:	48 63 d0             	movsxd rdx,eax
  5cad8f:	8b 94 95 10 fa ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x5f0]
  5cad96:	83 ea 01             	sub    edx,0x1
  5cad99:	48 98                	cdqe
  5cad9b:	89 94 85 10 fa ff ff 	mov    DWORD PTR [rbp+rax*4-0x5f0],edx
  5cada2:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cada8:	48 98                	cdqe
  5cadaa:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cadb1:	c6 85 00 fa ff ff 35 	mov    BYTE PTR [rbp-0x600],0x35
  5cadb8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cadbf:	48 89 c7             	mov    rdi,rax
  5cadc2:	e8 03 f1 ee ff       	call   4b9eca
  5cadc7:	89 85 01 fa ff ff    	mov    DWORD PTR [rbp-0x5ff],eax
  5cadcd:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5cadd3:	89 85 05 fa ff ff    	mov    DWORD PTR [rbp-0x5fb],eax
  5cadd9:	c6 85 09 fa ff ff 02 	mov    BYTE PTR [rbp-0x5f7],0x2
  5cade0:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5cade7:	48 8d 95 00 fa ff ff 	lea    rdx,[rbp-0x600]
  5cadee:	41 b8 64 00 00 00    	mov    r8d,0x64
  5cadf4:	b9 0a 00 00 00       	mov    ecx,0xa
  5cadf9:	48 89 c6             	mov    rsi,rax
  5cadfc:	48 8b 05 e5 1b 8c 01 	mov    rax,QWORD PTR [rip+0x18c1be5]        # 1e8c9e8
  5cae03:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cae0a:	e8 3b d6 07 00       	call   64844a
  5cae0f:	83 85 68 fe ff ff 01 	add    DWORD PTR [rbp-0x198],0x1
  5cae16:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5cae1d:	48 05 c8 68 00 00    	add    rax,0x68c8
  5cae23:	48 89 c7             	mov    rdi,rax
  5cae26:	e8 57 21 f6 ff       	call   52cf82
  5cae2b:	3b 85 68 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x198]
  5cae31:	0f 9f c0             	setg   al
  5cae34:	84 c0                	test   al,al
  5cae36:	0f 85 10 fe ff ff    	jne    5cac4c
  5cae3c:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5cae43:	00 
  5cae44:	0f 8e 71 03 00 00    	jle    5cb1bb
  5cae4a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cae51:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cae57:	be 6d 01 00 00       	mov    esi,0x16d
  5cae5c:	48 89 c7             	mov    rdi,rax
  5cae5f:	e8 d6 99 f0 ff       	call   4d483a
  5cae64:	89 85 84 fe ff ff    	mov    DWORD PTR [rbp-0x17c],eax
  5cae6a:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5cae71:	0f 84 44 03 00 00    	je     5cb1bb
  5cae77:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5cae7d:	25 ff ff 00 00       	and    eax,0xffff
  5cae82:	89 85 88 fe ff ff    	mov    DWORD PTR [rbp-0x178],eax
  5cae88:	8b 85 88 fe ff ff    	mov    eax,DWORD PTR [rbp-0x178]
  5cae8e:	48 98                	cdqe
  5cae90:	48 89 c1             	mov    rcx,rax
  5cae93:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cae9a:	ff 
  5cae9b:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5caea2:	0a d7 a3 
  5caea5:	48 89 c8             	mov    rax,rcx
  5caea8:	48 f7 ea             	imul   rdx
  5caeab:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5caeaf:	48 89 c2             	mov    rdx,rax
  5caeb2:	48 c1 fa 06          	sar    rdx,0x6
  5caeb6:	48 89 c8             	mov    rax,rcx
  5caeb9:	48 c1 f8 3f          	sar    rax,0x3f
  5caebd:	48 89 d1             	mov    rcx,rdx
  5caec0:	48 29 c1             	sub    rcx,rax
  5caec3:	48 89 c8             	mov    rax,rcx
  5caec6:	89 85 8c fe ff ff    	mov    DWORD PTR [rbp-0x174],eax
  5caecc:	83 bd 8c fe ff ff 00 	cmp    DWORD PTR [rbp-0x174],0x0
  5caed3:	0f 8e e2 02 00 00    	jle    5cb1bb
  5caed9:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5caee0:	48 05 28 5f 00 00    	add    rax,0x5f28
  5caee6:	48 89 c7             	mov    rdi,rax
  5caee9:	e8 58 06 f7 ff       	call   53b546
  5caeee:	48 89 85 90 fe ff ff 	mov    QWORD PTR [rbp-0x170],rax
  5caef5:	48 83 bd 90 fe ff ff 	cmp    QWORD PTR [rbp-0x170],0x0
  5caefc:	00 
  5caefd:	0f 84 b8 02 00 00    	je     5cb1bb
  5caf03:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5caf09:	c1 e8 10             	shr    eax,0x10
  5caf0c:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  5caf12:	c7 85 a0 fe ff ff 00 	mov    DWORD PTR [rbp-0x160],0x0
  5caf19:	00 00 00 
  5caf1c:	c7 85 a4 fe ff ff 00 	mov    DWORD PTR [rbp-0x15c],0x0
  5caf23:	00 00 00 
  5caf26:	e9 69 01 00 00       	jmp    5cb094
  5caf2b:	8b 95 a4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x15c]
  5caf31:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  5caf38:	48 63 d2             	movsxd rdx,edx
  5caf3b:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5caf42:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5caf47:	66 85 c0             	test   ax,ax
  5caf4a:	7e 39                	jle    5caf85
  5caf4c:	8b 95 a4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x15c]
  5caf52:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  5caf59:	48 63 d2             	movsxd rdx,edx
  5caf5c:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5caf63:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5caf68:	0f bf d8             	movsx  ebx,ax
  5caf6b:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5caf72:	48 89 c7             	mov    rdi,rax
  5caf75:	e8 7a 1f f1 ff       	call   4dcef4
  5caf7a:	39 c3                	cmp    ebx,eax
  5caf7c:	74 07                	je     5caf85
  5caf7e:	b8 01 00 00 00       	mov    eax,0x1
  5caf83:	eb 05                	jmp    5caf8a
  5caf85:	b8 00 00 00 00       	mov    eax,0x0
  5caf8a:	84 c0                	test   al,al
  5caf8c:	0f 84 fb 00 00 00    	je     5cb08d
  5caf92:	8b 95 a4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x15c]
  5caf98:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  5caf9f:	48 63 d2             	movsxd rdx,edx
  5cafa2:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5cafa9:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5cafae:	0f bf d0             	movsx  edx,ax
  5cafb1:	48 8b 05 10 35 8c 01 	mov    rax,QWORD PTR [rip+0x18c3510]        # 1e8e4c8
  5cafb8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5cafbf:	89 d6                	mov    esi,edx
  5cafc1:	48 89 c7             	mov    rdi,rax
  5cafc4:	e8 73 9f f0 ff       	call   4d4f3c
  5cafc9:	48 89 85 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rax
  5cafd0:	48 83 bd a8 fe ff ff 	cmp    QWORD PTR [rbp-0x158],0x0
  5cafd7:	00 
  5cafd8:	0f 84 af 00 00 00    	je     5cb08d
  5cafde:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  5cafe5:	48 89 c7             	mov    rdi,rax
  5cafe8:	e8 65 84 f1 ff       	call   4e3452
  5cafed:	48 89 85 b0 fe ff ff 	mov    QWORD PTR [rbp-0x150],rax
  5caff4:	48 83 bd b0 fe ff ff 	cmp    QWORD PTR [rbp-0x150],0x0
  5caffb:	00 
  5caffc:	74 25                	je     5cb023
  5caffe:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  5cb005:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb00b:	be 6d 01 00 00       	mov    esi,0x16d
  5cb010:	48 89 c7             	mov    rdi,rax
  5cb013:	e8 22 98 f0 ff       	call   4d483a
  5cb018:	85 c0                	test   eax,eax
  5cb01a:	74 07                	je     5cb023
  5cb01c:	b8 01 00 00 00       	mov    eax,0x1
  5cb021:	eb 05                	jmp    5cb028
  5cb023:	b8 00 00 00 00       	mov    eax,0x0
  5cb028:	84 c0                	test   al,al
  5cb02a:	74 61                	je     5cb08d
  5cb02c:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  5cb033:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5cb036:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb03d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5cb040:	89 c6                	mov    esi,eax
  5cb042:	48 8b 05 7f 34 8c 01 	mov    rax,QWORD PTR [rip+0x18c347f]        # 1e8e4c8
  5cb049:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5cb04d:	e8 52 f0 ef ff       	call   4ca0a4
  5cb052:	89 85 b8 fe ff ff    	mov    DWORD PTR [rbp-0x148],eax
  5cb058:	83 bd b8 fe ff ff 00 	cmp    DWORD PTR [rbp-0x148],0x0
  5cb05f:	78 2c                	js     5cb08d
  5cb061:	8b 85 b8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x148]
  5cb067:	3b 85 9c fe ff ff    	cmp    eax,DWORD PTR [rbp-0x164]
  5cb06d:	7f 1e                	jg     5cb08d
  5cb06f:	8b 85 a0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x160]
  5cb075:	48 98                	cdqe
  5cb077:	48 8b 95 b0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x150]
  5cb07e:	48 89 94 c5 50 f9 ff 	mov    QWORD PTR [rbp+rax*8-0x6b0],rdx
  5cb085:	ff 
  5cb086:	83 85 a0 fe ff ff 01 	add    DWORD PTR [rbp-0x160],0x1
  5cb08d:	83 85 a4 fe ff ff 01 	add    DWORD PTR [rbp-0x15c],0x1
  5cb094:	83 bd a4 fe ff ff 07 	cmp    DWORD PTR [rbp-0x15c],0x7
  5cb09b:	0f 9e c0             	setle  al
  5cb09e:	84 c0                	test   al,al
  5cb0a0:	0f 85 85 fe ff ff    	jne    5caf2b
  5cb0a6:	83 bd a0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x160],0x0
  5cb0ad:	0f 8e 08 01 00 00    	jle    5cb1bb
  5cb0b3:	8b 85 8c fe ff ff    	mov    eax,DWORD PTR [rbp-0x174]
  5cb0b9:	89 c2                	mov    edx,eax
  5cb0bb:	c1 fa 1f             	sar    edx,0x1f
  5cb0be:	f7 bd a0 fe ff ff    	idiv   DWORD PTR [rbp-0x160]
  5cb0c4:	89 85 bc fe ff ff    	mov    DWORD PTR [rbp-0x144],eax
  5cb0ca:	83 bd bc fe ff ff 00 	cmp    DWORD PTR [rbp-0x144],0x0
  5cb0d1:	75 0a                	jne    5cb0dd
  5cb0d3:	c7 85 bc fe ff ff 01 	mov    DWORD PTR [rbp-0x144],0x1
  5cb0da:	00 00 00 
  5cb0dd:	c7 85 c0 fe ff ff 00 	mov    DWORD PTR [rbp-0x140],0x0
  5cb0e4:	00 00 00 
  5cb0e7:	e9 a9 00 00 00       	jmp    5cb195
  5cb0ec:	8b 85 bc fe ff ff    	mov    eax,DWORD PTR [rbp-0x144]
  5cb0f2:	89 c2                	mov    edx,eax
  5cb0f4:	f7 da                	neg    edx
  5cb0f6:	8b 85 c0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x140]
  5cb0fc:	48 98                	cdqe
  5cb0fe:	48 8b 84 c5 50 f9 ff 	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb105:	ff 
  5cb106:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb10c:	b9 01 00 00 00       	mov    ecx,0x1
  5cb111:	be 02 00 00 00       	mov    esi,0x2
  5cb116:	48 89 c7             	mov    rdi,rax
  5cb119:	e8 c2 fa 03 00       	call   60abe0
  5cb11e:	c6 85 f0 f9 ff ff 35 	mov    BYTE PTR [rbp-0x610],0x35
  5cb125:	8b 85 c0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x140]
  5cb12b:	48 98                	cdqe
  5cb12d:	48 8b 84 c5 50 f9 ff 	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb134:	ff 
  5cb135:	48 89 c7             	mov    rdi,rax
  5cb138:	e8 8d ed ee ff       	call   4b9eca
  5cb13d:	89 85 f1 f9 ff ff    	mov    DWORD PTR [rbp-0x60f],eax
  5cb143:	8b 85 bc fe ff ff    	mov    eax,DWORD PTR [rbp-0x144]
  5cb149:	89 85 f5 f9 ff ff    	mov    DWORD PTR [rbp-0x60b],eax
  5cb14f:	c6 85 f9 f9 ff ff 00 	mov    BYTE PTR [rbp-0x607],0x0
  5cb156:	8b 85 c0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x140]
  5cb15c:	48 98                	cdqe
  5cb15e:	48 8b 84 c5 50 f9 ff 	mov    rax,QWORD PTR [rbp+rax*8-0x6b0]
  5cb165:	ff 
  5cb166:	48 8d 95 f0 f9 ff ff 	lea    rdx,[rbp-0x610]
  5cb16d:	41 b8 64 00 00 00    	mov    r8d,0x64
  5cb173:	b9 0a 00 00 00       	mov    ecx,0xa
  5cb178:	48 89 c6             	mov    rsi,rax
  5cb17b:	48 8b 05 66 18 8c 01 	mov    rax,QWORD PTR [rip+0x18c1866]        # 1e8c9e8
  5cb182:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cb189:	e8 bc d2 07 00       	call   64844a
  5cb18e:	83 85 c0 fe ff ff 01 	add    DWORD PTR [rbp-0x140],0x1
  5cb195:	8b 85 c0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x140]
  5cb19b:	3b 85 a0 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x160]
  5cb1a1:	0f 9c c0             	setl   al
  5cb1a4:	84 c0                	test   al,al
  5cb1a6:	0f 85 40 ff ff ff    	jne    5cb0ec
  5cb1ac:	8b 85 8c fe ff ff    	mov    eax,DWORD PTR [rbp-0x174]
  5cb1b2:	48 98                	cdqe
  5cb1b4:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cb1bb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb1c2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb1c8:	be b5 00 00 00       	mov    esi,0xb5
  5cb1cd:	48 89 c7             	mov    rdi,rax
  5cb1d0:	e8 65 96 f0 ff       	call   4d483a
  5cb1d5:	85 c0                	test   eax,eax
  5cb1d7:	0f 95 c0             	setne  al
  5cb1da:	84 c0                	test   al,al
  5cb1dc:	0f 84 0e 01 00 00    	je     5cb2f0
  5cb1e2:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb1e9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb1ef:	be b5 00 00 00       	mov    esi,0xb5
  5cb1f4:	48 89 c7             	mov    rdi,rax
  5cb1f7:	e8 3e 96 f0 ff       	call   4d483a
  5cb1fc:	48 98                	cdqe
  5cb1fe:	48 89 c1             	mov    rcx,rax
  5cb201:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb208:	ff 
  5cb209:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb210:	0a d7 a3 
  5cb213:	48 89 c8             	mov    rax,rcx
  5cb216:	48 f7 ea             	imul   rdx
  5cb219:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb21d:	48 89 c2             	mov    rdx,rax
  5cb220:	48 c1 fa 06          	sar    rdx,0x6
  5cb224:	48 89 c8             	mov    rax,rcx
  5cb227:	48 c1 f8 3f          	sar    rax,0x3f
  5cb22b:	48 89 d1             	mov    rcx,rdx
  5cb22e:	48 29 c1             	sub    rcx,rax
  5cb231:	48 89 c8             	mov    rax,rcx
  5cb234:	89 85 c4 fe ff ff    	mov    DWORD PTR [rbp-0x13c],eax
  5cb23a:	83 bd c4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x13c],0x0
  5cb241:	75 0a                	jne    5cb24d
  5cb243:	c7 85 c4 fe ff ff 01 	mov    DWORD PTR [rbp-0x13c],0x1
  5cb24a:	00 00 00 
  5cb24d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb254:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5cb25b:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5cb261:	b9 01 00 00 00       	mov    ecx,0x1
  5cb266:	89 c2                	mov    edx,eax
  5cb268:	be 0f 00 00 00       	mov    esi,0xf
  5cb26d:	48 89 df             	mov    rdi,rbx
  5cb270:	e8 6b f9 03 00       	call   60abe0
  5cb275:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb27c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb282:	be 0f 00 00 00       	mov    esi,0xf
  5cb287:	48 89 c7             	mov    rdi,rax
  5cb28a:	e8 ab 95 f0 ff       	call   4d483a
  5cb28f:	89 c3                	mov    ebx,eax
  5cb291:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb298:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb29e:	be 0e 00 00 00       	mov    esi,0xe
  5cb2a3:	48 89 c7             	mov    rdi,rax
  5cb2a6:	e8 8f 95 f0 ff       	call   4d483a
  5cb2ab:	39 c3                	cmp    ebx,eax
  5cb2ad:	0f 9f c0             	setg   al
  5cb2b0:	84 c0                	test   al,al
  5cb2b2:	74 3c                	je     5cb2f0
  5cb2b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb2bb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb2c1:	be 0e 00 00 00       	mov    esi,0xe
  5cb2c6:	48 89 c7             	mov    rdi,rax
  5cb2c9:	e8 6c 95 f0 ff       	call   4d483a
  5cb2ce:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb2d5:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cb2dc:	b9 00 00 00 00       	mov    ecx,0x0
  5cb2e1:	89 c2                	mov    edx,eax
  5cb2e3:	be 0f 00 00 00       	mov    esi,0xf
  5cb2e8:	48 89 df             	mov    rdi,rbx
  5cb2eb:	e8 f0 f8 03 00       	call   60abe0
  5cb2f0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb2f7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb2fd:	be 9b 00 00 00       	mov    esi,0x9b
  5cb302:	48 89 c7             	mov    rdi,rax
  5cb305:	e8 30 95 f0 ff       	call   4d483a
  5cb30a:	83 f8 06             	cmp    eax,0x6
  5cb30d:	75 25                	jne    5cb334
  5cb30f:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb316:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb31c:	be 43 01 00 00       	mov    esi,0x143
  5cb321:	48 89 c7             	mov    rdi,rax
  5cb324:	e8 11 95 f0 ff       	call   4d483a
  5cb329:	85 c0                	test   eax,eax
  5cb32b:	7e 07                	jle    5cb334
  5cb32d:	b8 01 00 00 00       	mov    eax,0x1
  5cb332:	eb 05                	jmp    5cb339
  5cb334:	b8 00 00 00 00       	mov    eax,0x0
  5cb339:	84 c0                	test   al,al
  5cb33b:	74 5e                	je     5cb39b
  5cb33d:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb344:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb34a:	be 43 01 00 00       	mov    esi,0x143
  5cb34f:	48 89 c7             	mov    rdi,rax
  5cb352:	e8 e3 94 f0 ff       	call   4d483a
  5cb357:	48 98                	cdqe
  5cb359:	48 89 c1             	mov    rcx,rax
  5cb35c:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb363:	ff 
  5cb364:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb36b:	0a d7 a3 
  5cb36e:	48 89 c8             	mov    rax,rcx
  5cb371:	48 f7 ea             	imul   rdx
  5cb374:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb378:	48 89 c2             	mov    rdx,rax
  5cb37b:	48 c1 fa 06          	sar    rdx,0x6
  5cb37f:	48 89 c8             	mov    rax,rcx
  5cb382:	48 c1 f8 3f          	sar    rax,0x3f
  5cb386:	48 89 d1             	mov    rcx,rdx
  5cb389:	48 29 c1             	sub    rcx,rax
  5cb38c:	48 89 c8             	mov    rax,rcx
  5cb38f:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb396:	e9 0b 04 00 00       	jmp    5cb7a6
  5cb39b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb3a2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb3a8:	be 9b 00 00 00       	mov    esi,0x9b
  5cb3ad:	48 89 c7             	mov    rdi,rax
  5cb3b0:	e8 85 94 f0 ff       	call   4d483a
  5cb3b5:	83 f8 06             	cmp    eax,0x6
  5cb3b8:	75 27                	jne    5cb3e1
  5cb3ba:	83 bd f4 fc ff ff 09 	cmp    DWORD PTR [rbp-0x30c],0x9
  5cb3c1:	74 25                	je     5cb3e8
  5cb3c3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb3ca:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb3d0:	be 02 01 00 00       	mov    esi,0x102
  5cb3d5:	48 89 c7             	mov    rdi,rax
  5cb3d8:	e8 5d 94 f0 ff       	call   4d483a
  5cb3dd:	85 c0                	test   eax,eax
  5cb3df:	75 07                	jne    5cb3e8
  5cb3e1:	b8 01 00 00 00       	mov    eax,0x1
  5cb3e6:	eb 05                	jmp    5cb3ed
  5cb3e8:	b8 00 00 00 00       	mov    eax,0x0
  5cb3ed:	84 c0                	test   al,al
  5cb3ef:	0f 84 b1 03 00 00    	je     5cb7a6
  5cb3f5:	83 bd e8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x318],0x0
  5cb3fc:	0f 84 84 00 00 00    	je     5cb486
  5cb402:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb409:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb410:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb416:	be 9b 00 00 00       	mov    esi,0x9b
  5cb41b:	48 89 c7             	mov    rdi,rax
  5cb41e:	e8 17 94 f0 ff       	call   4d483a
  5cb423:	48 8b 0d de 22 8c 01 	mov    rcx,QWORD PTR [rip+0x18c22de]        # 1e8d708
  5cb42a:	48 63 d8             	movsxd rbx,eax
  5cb42d:	49 63 d4             	movsxd rdx,r12d
  5cb430:	48 89 d0             	mov    rax,rdx
  5cb433:	48 c1 e0 03          	shl    rax,0x3
  5cb437:	48 29 d0             	sub    rax,rdx
  5cb43a:	48 01 d8             	add    rax,rbx
  5cb43d:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb441:	0f b6 c0             	movzx  eax,al
  5cb444:	48 89 c1             	mov    rcx,rax
  5cb447:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb44e:	ff 
  5cb44f:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb456:	0a d7 a3 
  5cb459:	48 89 c8             	mov    rax,rcx
  5cb45c:	48 f7 ea             	imul   rdx
  5cb45f:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb463:	48 89 c2             	mov    rdx,rax
  5cb466:	48 c1 fa 06          	sar    rdx,0x6
  5cb46a:	48 89 c8             	mov    rax,rcx
  5cb46d:	48 c1 f8 3f          	sar    rax,0x3f
  5cb471:	48 89 d1             	mov    rcx,rdx
  5cb474:	48 29 c1             	sub    rcx,rax
  5cb477:	48 89 c8             	mov    rax,rcx
  5cb47a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb481:	e9 20 03 00 00       	jmp    5cb7a6
  5cb486:	83 bd e4 fc ff ff 00 	cmp    DWORD PTR [rbp-0x31c],0x0
  5cb48d:	0f 84 19 02 00 00    	je     5cb6ac
  5cb493:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb49a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb4a0:	be 9b 00 00 00       	mov    esi,0x9b
  5cb4a5:	48 89 c7             	mov    rdi,rax
  5cb4a8:	e8 8d 93 f0 ff       	call   4d483a
  5cb4ad:	3b 85 e4 fc ff ff    	cmp    eax,DWORD PTR [rbp-0x31c]
  5cb4b3:	0f 94 c0             	sete   al
  5cb4b6:	84 c0                	test   al,al
  5cb4b8:	0f 84 84 00 00 00    	je     5cb542
  5cb4be:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb4c5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb4cc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb4d2:	be 9b 00 00 00       	mov    esi,0x9b
  5cb4d7:	48 89 c7             	mov    rdi,rax
  5cb4da:	e8 5b 93 f0 ff       	call   4d483a
  5cb4df:	48 8b 0d 22 22 8c 01 	mov    rcx,QWORD PTR [rip+0x18c2222]        # 1e8d708
  5cb4e6:	48 63 d8             	movsxd rbx,eax
  5cb4e9:	49 63 d4             	movsxd rdx,r12d
  5cb4ec:	48 89 d0             	mov    rax,rdx
  5cb4ef:	48 c1 e0 03          	shl    rax,0x3
  5cb4f3:	48 29 d0             	sub    rax,rdx
  5cb4f6:	48 01 d8             	add    rax,rbx
  5cb4f9:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb4fd:	0f b6 c0             	movzx  eax,al
  5cb500:	48 89 c1             	mov    rcx,rax
  5cb503:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb50a:	ff 
  5cb50b:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb512:	0a d7 a3 
  5cb515:	48 89 c8             	mov    rax,rcx
  5cb518:	48 f7 ea             	imul   rdx
  5cb51b:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb51f:	48 89 c2             	mov    rdx,rax
  5cb522:	48 c1 fa 06          	sar    rdx,0x6
  5cb526:	48 89 c8             	mov    rax,rcx
  5cb529:	48 c1 f8 3f          	sar    rax,0x3f
  5cb52d:	48 89 d1             	mov    rcx,rdx
  5cb530:	48 29 c1             	sub    rcx,rax
  5cb533:	48 89 c8             	mov    rax,rcx
  5cb536:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb53d:	e9 64 02 00 00       	jmp    5cb7a6
  5cb542:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb549:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb550:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb556:	be 9b 00 00 00       	mov    esi,0x9b
  5cb55b:	48 89 c7             	mov    rdi,rax
  5cb55e:	e8 d7 92 f0 ff       	call   4d483a
  5cb563:	48 8b 0d 9e 21 8c 01 	mov    rcx,QWORD PTR [rip+0x18c219e]        # 1e8d708
  5cb56a:	48 63 d8             	movsxd rbx,eax
  5cb56d:	49 63 d4             	movsxd rdx,r12d
  5cb570:	48 89 d0             	mov    rax,rdx
  5cb573:	48 c1 e0 03          	shl    rax,0x3
  5cb577:	48 29 d0             	sub    rax,rdx
  5cb57a:	48 01 d8             	add    rax,rbx
  5cb57d:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb581:	3c 64                	cmp    al,0x64
  5cb583:	0f 97 c0             	seta   al
  5cb586:	84 c0                	test   al,al
  5cb588:	0f 84 98 00 00 00    	je     5cb626
  5cb58e:	f2 48 0f 2a 85 90 fd 	cvtsi2sd xmm0,QWORD PTR [rbp-0x270]
  5cb595:	ff ff 
  5cb597:	f2 0f 11 85 c8 f8 ff 	movsd  QWORD PTR [rbp-0x738],xmm0
  5cb59e:	ff 
  5cb59f:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb5a6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb5ad:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb5b3:	be 9b 00 00 00       	mov    esi,0x9b
  5cb5b8:	48 89 c7             	mov    rdi,rax
  5cb5bb:	e8 7a 92 f0 ff       	call   4d483a
  5cb5c0:	48 8b 0d 41 21 8c 01 	mov    rcx,QWORD PTR [rip+0x18c2141]        # 1e8d708
  5cb5c7:	48 63 d8             	movsxd rbx,eax
  5cb5ca:	49 63 d4             	movsxd rdx,r12d
  5cb5cd:	48 89 d0             	mov    rax,rdx
  5cb5d0:	48 c1 e0 03          	shl    rax,0x3
  5cb5d4:	48 29 d0             	sub    rax,rdx
  5cb5d7:	48 01 d8             	add    rax,rbx
  5cb5da:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb5de:	0f b6 c0             	movzx  eax,al
  5cb5e1:	83 e8 64             	sub    eax,0x64
  5cb5e4:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5cb5e8:	f2 0f 10 0d e0 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83e0]        # 13939d0
  5cb5ef:	00 
  5cb5f0:	f2 0f 59 c1          	mulsd  xmm0,xmm1
  5cb5f4:	f2 0f 10 0d c4 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83c4]        # 13939c0
  5cb5fb:	00 
  5cb5fc:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5cb600:	f2 0f 59 85 c8 f8 ff 	mulsd  xmm0,QWORD PTR [rbp-0x738]
  5cb607:	ff 
  5cb608:	f2 0f 10 0d b0 83 dc 	movsd  xmm1,QWORD PTR [rip+0xdc83b0]        # 13939c0
  5cb60f:	00 
  5cb610:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5cb614:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  5cb618:	48 98                	cdqe
  5cb61a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb621:	e9 80 01 00 00       	jmp    5cb7a6
  5cb626:	44 8b a5 e4 fc ff ff 	mov    r12d,DWORD PTR [rbp-0x31c]
  5cb62d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb634:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb63a:	be 9b 00 00 00       	mov    esi,0x9b
  5cb63f:	48 89 c7             	mov    rdi,rax
  5cb642:	e8 f3 91 f0 ff       	call   4d483a
  5cb647:	48 8b 0d ba 20 8c 01 	mov    rcx,QWORD PTR [rip+0x18c20ba]        # 1e8d708
  5cb64e:	48 63 d8             	movsxd rbx,eax
  5cb651:	49 63 d4             	movsxd rdx,r12d
  5cb654:	48 89 d0             	mov    rax,rdx
  5cb657:	48 c1 e0 03          	shl    rax,0x3
  5cb65b:	48 29 d0             	sub    rax,rdx
  5cb65e:	48 01 d8             	add    rax,rbx
  5cb661:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb665:	0f b6 c0             	movzx  eax,al
  5cb668:	48 89 c1             	mov    rcx,rax
  5cb66b:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb672:	ff 
  5cb673:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb67a:	0a d7 a3 
  5cb67d:	48 89 c8             	mov    rax,rcx
  5cb680:	48 f7 ea             	imul   rdx
  5cb683:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb687:	48 89 c2             	mov    rdx,rax
  5cb68a:	48 c1 fa 06          	sar    rdx,0x6
  5cb68e:	48 89 c8             	mov    rax,rcx
  5cb691:	48 c1 f8 3f          	sar    rax,0x3f
  5cb695:	48 89 d1             	mov    rcx,rdx
  5cb698:	48 29 c1             	sub    rcx,rax
  5cb69b:	48 89 c8             	mov    rax,rcx
  5cb69e:	48 98                	cdqe
  5cb6a0:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb6a7:	e9 fa 00 00 00       	jmp    5cb7a6
  5cb6ac:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb6b3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb6b9:	be 9c 00 00 00       	mov    esi,0x9c
  5cb6be:	48 89 c7             	mov    rdi,rax
  5cb6c1:	e8 74 91 f0 ff       	call   4d483a
  5cb6c6:	89 c3                	mov    ebx,eax
  5cb6c8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb6cf:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb6d5:	be 9b 00 00 00       	mov    esi,0x9b
  5cb6da:	48 89 c7             	mov    rdi,rax
  5cb6dd:	e8 58 91 f0 ff       	call   4d483a
  5cb6e2:	48 8b 0d 1f 20 8c 01 	mov    rcx,QWORD PTR [rip+0x18c201f]        # 1e8d708
  5cb6e9:	48 63 f0             	movsxd rsi,eax
  5cb6ec:	48 63 d3             	movsxd rdx,ebx
  5cb6ef:	48 89 d0             	mov    rax,rdx
  5cb6f2:	48 c1 e0 03          	shl    rax,0x3
  5cb6f6:	48 29 d0             	sub    rax,rdx
  5cb6f9:	48 01 f0             	add    rax,rsi
  5cb6fc:	0f b6 04 08          	movzx  eax,BYTE PTR [rax+rcx*1]
  5cb700:	0f b6 c0             	movzx  eax,al
  5cb703:	89 85 c8 fe ff ff    	mov    DWORD PTR [rbp-0x138],eax
  5cb709:	83 bd c8 fe ff ff 64 	cmp    DWORD PTR [rbp-0x138],0x64
  5cb710:	7e 4d                	jle    5cb75f
  5cb712:	f2 48 0f 2a 8d 90 fd 	cvtsi2sd xmm1,QWORD PTR [rbp-0x270]
  5cb719:	ff ff 
  5cb71b:	8b 85 c8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x138]
  5cb721:	83 e8 64             	sub    eax,0x64
  5cb724:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5cb728:	f2 0f 10 15 a8 82 dc 	movsd  xmm2,QWORD PTR [rip+0xdc82a8]        # 13939d8
  5cb72f:	00 
  5cb730:	f2 0f 59 c2          	mulsd  xmm0,xmm2
  5cb734:	f2 0f 10 15 84 82 dc 	movsd  xmm2,QWORD PTR [rip+0xdc8284]        # 13939c0
  5cb73b:	00 
  5cb73c:	f2 0f 58 c2          	addsd  xmm0,xmm2
  5cb740:	f2 0f 59 c1          	mulsd  xmm0,xmm1
  5cb744:	f2 0f 10 0d 74 82 dc 	movsd  xmm1,QWORD PTR [rip+0xdc8274]        # 13939c0
  5cb74b:	00 
  5cb74c:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5cb750:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  5cb754:	48 98                	cdqe
  5cb756:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb75d:	eb 47                	jmp    5cb7a6
  5cb75f:	8b 85 c8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x138]
  5cb765:	48 98                	cdqe
  5cb767:	48 89 c1             	mov    rcx,rax
  5cb76a:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb771:	ff 
  5cb772:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb779:	0a d7 a3 
  5cb77c:	48 89 c8             	mov    rax,rcx
  5cb77f:	48 f7 ea             	imul   rdx
  5cb782:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb786:	48 89 c2             	mov    rdx,rax
  5cb789:	48 c1 fa 06          	sar    rdx,0x6
  5cb78d:	48 89 c8             	mov    rax,rcx
  5cb790:	48 c1 f8 3f          	sar    rax,0x3f
  5cb794:	48 89 d1             	mov    rcx,rdx
  5cb797:	48 29 c1             	sub    rcx,rax
  5cb79a:	48 89 c8             	mov    rax,rcx
  5cb79d:	48 98                	cdqe
  5cb79f:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb7a6:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ad:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb7bb:	48 89 ce             	mov    rsi,rcx
  5cb7be:	48 89 c7             	mov    rdi,rax
  5cb7c1:	e8 d6 3f 00 00       	call   5cf79c
  5cb7c6:	89 85 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],eax
  5cb7cc:	8b 85 cc fe ff ff    	mov    eax,DWORD PTR [rbp-0x134]
  5cb7d2:	89 c7                	mov    edi,eax
  5cb7d4:	e8 27 92 f0 ff       	call   4d4a00
  5cb7d9:	85 c0                	test   eax,eax
  5cb7db:	0f 95 c0             	setne  al
  5cb7de:	84 c0                	test   al,al
  5cb7e0:	0f 84 85 00 00 00    	je     5cb86b
  5cb7e6:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb7ed:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb7f4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb7fb:	48 89 ce             	mov    rsi,rcx
  5cb7fe:	48 89 c7             	mov    rdi,rax
  5cb801:	e8 b8 41 00 00       	call   5cf9be
  5cb806:	89 85 d0 fe ff ff    	mov    DWORD PTR [rbp-0x130],eax
  5cb80c:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb813:	89 85 d4 fe ff ff    	mov    DWORD PTR [rbp-0x12c],eax
  5cb819:	8b 85 d0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x130]
  5cb81f:	83 c0 64             	add    eax,0x64
  5cb822:	48 98                	cdqe
  5cb824:	48 89 c1             	mov    rcx,rax
  5cb827:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb82e:	ff 
  5cb82f:	48 ba 0b d7 a3 70 3d 	movabs rdx,0xa3d70a3d70a3d70b
  5cb836:	0a d7 a3 
  5cb839:	48 89 c8             	mov    rax,rcx
  5cb83c:	48 f7 ea             	imul   rdx
  5cb83f:	48 8d 04 0a          	lea    rax,[rdx+rcx*1]
  5cb843:	48 89 c2             	mov    rdx,rax
  5cb846:	48 c1 fa 06          	sar    rdx,0x6
  5cb84a:	48 89 c8             	mov    rax,rcx
  5cb84d:	48 c1 f8 3f          	sar    rax,0x3f
  5cb851:	48 89 d1             	mov    rcx,rdx
  5cb854:	48 29 c1             	sub    rcx,rax
  5cb857:	48 89 c8             	mov    rax,rcx
  5cb85a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb861:	c7 85 b4 fc ff ff 01 	mov    DWORD PTR [rbp-0x34c],0x1
  5cb868:	00 00 00 
  5cb86b:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb872:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cb879:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb880:	48 89 ce             	mov    rsi,rcx
  5cb883:	48 89 c7             	mov    rdi,rax
  5cb886:	e8 e9 43 00 00       	call   5cfc74
  5cb88b:	89 85 d8 fe ff ff    	mov    DWORD PTR [rbp-0x128],eax
  5cb891:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb898:	89 85 dc fe ff ff    	mov    DWORD PTR [rbp-0x124],eax
  5cb89e:	8b 85 d8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x128]
  5cb8a4:	48 98                	cdqe
  5cb8a6:	48 89 c1             	mov    rcx,rax
  5cb8a9:	48 0f af 8d 90 fd ff 	imul   rcx,QWORD PTR [rbp-0x270]
  5cb8b0:	ff 
  5cb8b1:	48 ba cf f7 53 e3 a5 	movabs rdx,0x20c49ba5e353f7cf
  5cb8b8:	9b c4 20 
  5cb8bb:	48 89 c8             	mov    rax,rcx
  5cb8be:	48 f7 ea             	imul   rdx
  5cb8c1:	48 c1 fa 07          	sar    rdx,0x7
  5cb8c5:	48 89 c8             	mov    rax,rcx
  5cb8c8:	48 c1 f8 3f          	sar    rax,0x3f
  5cb8cc:	48 89 d1             	mov    rcx,rdx
  5cb8cf:	48 29 c1             	sub    rcx,rax
  5cb8d2:	48 89 c8             	mov    rax,rcx
  5cb8d5:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cb8dc:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  5cb8e3:	00 
  5cb8e4:	7f 0b                	jg     5cb8f1
  5cb8e6:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cb8ed:	01 00 00 00 
  5cb8f1:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5cb8f8:	74 47                	je     5cb941
  5cb8fa:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb901:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb907:	be 9b 00 00 00       	mov    esi,0x9b
  5cb90c:	48 89 c7             	mov    rdi,rax
  5cb90f:	e8 26 8f f0 ff       	call   4d483a
  5cb914:	83 f8 06             	cmp    eax,0x6
  5cb917:	0f 94 c0             	sete   al
  5cb91a:	84 c0                	test   al,al
  5cb91c:	74 23                	je     5cb941
  5cb91e:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb925:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb92b:	be 94 00 00 00       	mov    esi,0x94
  5cb930:	48 89 c7             	mov    rdi,rax
  5cb933:	e8 02 8f f0 ff       	call   4d483a
  5cb938:	48 98                	cdqe
  5cb93a:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5cb941:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x1
  5cb948:	01 
  5cb949:	0f 8e a6 01 00 00    	jle    5cbaf5
  5cb94f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb956:	0f b6 80 50 12 00 00 	movzx  eax,BYTE PTR [rax+0x1250]
  5cb95d:	84 c0                	test   al,al
  5cb95f:	0f 85 c1 00 00 00    	jne    5cba26
  5cb965:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb96c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb972:	be 72 01 00 00       	mov    esi,0x172
  5cb977:	48 89 c7             	mov    rdi,rax
  5cb97a:	e8 bb 8e f0 ff       	call   4d483a
  5cb97f:	89 85 e0 fe ff ff    	mov    DWORD PTR [rbp-0x120],eax
  5cb985:	83 bd e0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x120],0x0
  5cb98c:	0f 8e 63 01 00 00    	jle    5cbaf5
  5cb992:	8b 85 e0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x120]
  5cb998:	48 98                	cdqe
  5cb99a:	48 8b 95 90 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x270]
  5cb9a1:	48 83 ea 01          	sub    rdx,0x1
  5cb9a5:	48 39 d0             	cmp    rax,rdx
  5cb9a8:	7f 38                	jg     5cb9e2
  5cb9aa:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb9b1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb9b7:	b9 00 00 00 00       	mov    ecx,0x0
  5cb9bc:	ba 00 00 00 00       	mov    edx,0x0
  5cb9c1:	be 72 01 00 00       	mov    esi,0x172
  5cb9c6:	48 89 c7             	mov    rdi,rax
  5cb9c9:	e8 12 f2 03 00       	call   60abe0
  5cb9ce:	8b 85 e0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x120]
  5cb9d4:	48 98                	cdqe
  5cb9d6:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cb9dd:	e9 13 01 00 00       	jmp    5cbaf5
  5cb9e2:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb9e9:	ba 01 00 00 00       	mov    edx,0x1
  5cb9ee:	89 d3                	mov    ebx,edx
  5cb9f0:	29 c3                	sub    ebx,eax
  5cb9f2:	89 d8                	mov    eax,ebx
  5cb9f4:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb9fb:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cba02:	b9 01 00 00 00       	mov    ecx,0x1
  5cba07:	89 c2                	mov    edx,eax
  5cba09:	be 72 01 00 00       	mov    esi,0x172
  5cba0e:	48 89 df             	mov    rdi,rbx
  5cba11:	e8 ca f1 03 00       	call   60abe0
  5cba16:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cba1d:	01 00 00 00 
  5cba21:	e9 cf 00 00 00       	jmp    5cbaf5
  5cba26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba2d:	0f b6 80 50 12 00 00 	movzx  eax,BYTE PTR [rax+0x1250]
  5cba34:	3c 01                	cmp    al,0x1
  5cba36:	0f 85 b9 00 00 00    	jne    5cbaf5
  5cba3c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba43:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cba49:	be 73 01 00 00       	mov    esi,0x173
  5cba4e:	48 89 c7             	mov    rdi,rax
  5cba51:	e8 e4 8d f0 ff       	call   4d483a
  5cba56:	89 85 e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],eax
  5cba5c:	83 bd e4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x11c],0x0
  5cba63:	0f 8e 8c 00 00 00    	jle    5cbaf5
  5cba69:	8b 85 e4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x11c]
  5cba6f:	48 98                	cdqe
  5cba71:	48 8b 95 90 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x270]
  5cba78:	48 83 ea 01          	sub    rdx,0x1
  5cba7c:	48 39 d0             	cmp    rax,rdx
  5cba7f:	7f 35                	jg     5cbab6
  5cba81:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba88:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cba8e:	b9 00 00 00 00       	mov    ecx,0x0
  5cba93:	ba 00 00 00 00       	mov    edx,0x0
  5cba98:	be 73 01 00 00       	mov    esi,0x173
  5cba9d:	48 89 c7             	mov    rdi,rax
  5cbaa0:	e8 3b f1 03 00       	call   60abe0
  5cbaa5:	8b 85 e4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x11c]
  5cbaab:	48 98                	cdqe
  5cbaad:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cbab4:	eb 3f                	jmp    5cbaf5
  5cbab6:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cbabd:	ba 01 00 00 00       	mov    edx,0x1
  5cbac2:	89 d1                	mov    ecx,edx
  5cbac4:	29 c1                	sub    ecx,eax
  5cbac6:	89 c8                	mov    eax,ecx
  5cbac8:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cbacf:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cbad6:	b9 01 00 00 00       	mov    ecx,0x1
  5cbadb:	89 c2                	mov    edx,eax
  5cbadd:	be 73 01 00 00       	mov    esi,0x173
  5cbae2:	48 89 df             	mov    rdi,rbx
  5cbae5:	e8 f6 f0 03 00       	call   60abe0
  5cbaea:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cbaf1:	01 00 00 00 
  5cbaf5:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5cbafc:	75 0a                	jne    5cbb08
  5cbafe:	c7 85 f4 fc ff ff 0a 	mov    DWORD PTR [rbp-0x30c],0xa
  5cbb05:	00 00 00 
  5cbb08:	8b 85 f4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x30c]
  5cbb0e:	83 e8 0a             	sub    eax,0xa
  5cbb11:	89 85 ac fd ff ff    	mov    DWORD PTR [rbp-0x254],eax
  5cbb17:	83 bd ac fd ff ff 00 	cmp    DWORD PTR [rbp-0x254],0x0
  5cbb1e:	79 0a                	jns    5cbb2a
  5cbb20:	c7 85 ac fd ff ff 00 	mov    DWORD PTR [rbp-0x254],0x0
  5cbb27:	00 00 00 
  5cbb2a:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  5cbb30:	48 98                	cdqe
  5cbb32:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cbb39:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cbb40:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cbb47:	89 c6                	mov    esi,eax
  5cbb49:	48 89 d7             	mov    rdi,rdx
  5cbb4c:	e8 e9 8c f0 ff       	call   4d483a
  5cbb51:	48 98                	cdqe
  5cbb53:	48 3b 85 90 fd ff ff 	cmp    rax,QWORD PTR [rbp-0x270]
  5cbb5a:	0f 9c c0             	setl   al
  5cbb5d:	84 c0                	test   al,al
  5cbb5f:	74 30                	je     5cbb91
  5cbb61:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  5cbb67:	48 98                	cdqe
  5cbb69:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cbb70:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cbb77:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cbb7e:	89 c6                	mov    esi,eax
  5cbb80:	48 89 d7             	mov    rdi,rdx
  5cbb83:	e8 b2 8c f0 ff       	call   4d483a
  5cbb88:	48 98                	cdqe
  5cbb8a:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  5cbb91:	83 bd ac fd ff ff 00 	cmp    DWORD PTR [rbp-0x254],0x0
  5cbb98:	75 13                	jne    5cbbad
  5cbb9a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbba1:	8b 95 f8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x308]
  5cbba7:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5cbbad:	83 bd ac fd ff ff 02 	cmp    DWORD PTR [rbp-0x254],0x2
  5cbbb4:	7e 1e                	jle    5cbbd4
  5cbbb6:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cbbbc:	89 c2                	mov    edx,eax
  5cbbbe:	48 8d 35 bb bd db 00 	lea    rsi,[rip+0xdbbdbb]        # 1387980
  5cbbc5:	bf 03 00 00 01       	mov    edi,0x1000003
  5cbbca:	b8 00 00 00 00       	mov    eax,0x0
  5cbbcf:	e8 c8 46 99 00       	call   f6029c
  5cbbd4:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  5cbbda:	48 8b 95 90 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x270]
  5cbbe1:	48 98                	cdqe
  5cbbe3:	89 94 85 f0 fb ff ff 	mov    DWORD PTR [rbp+rax*4-0x410],edx
  5cbbea:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cbbf1:	01 85 e0 fc ff ff    	add    DWORD PTR [rbp-0x320],eax
  5cbbf7:	e9 29 0d 00 00       	jmp    5cc925
  5cbbfc:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbc03:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cbc09:	be c9 00 00 00       	mov    esi,0xc9
  5cbc0e:	48 89 c7             	mov    rdi,rax
  5cbc11:	e8 24 8c f0 ff       	call   4d483a
  5cbc16:	89 c7                	mov    edi,eax
  5cbc18:	e8 e3 8d f0 ff       	call   4d4a00
  5cbc1d:	85 c0                	test   eax,eax
  5cbc1f:	0f 94 c0             	sete   al
  5cbc22:	84 c0                	test   al,al
  5cbc24:	0f 84 c1 0c 00 00    	je     5cc8eb
  5cbc2a:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cbc30:	89 c1                	mov    ecx,eax
  5cbc32:	0f af 8d e0 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x320]
  5cbc39:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cbc3e:	89 c8                	mov    eax,ecx
  5cbc40:	f7 ea                	imul   edx
  5cbc42:	c1 fa 05             	sar    edx,0x5
  5cbc45:	89 c8                	mov    eax,ecx
  5cbc47:	c1 f8 1f             	sar    eax,0x1f
  5cbc4a:	89 d1                	mov    ecx,edx
  5cbc4c:	29 c1                	sub    ecx,eax
  5cbc4e:	89 c8                	mov    eax,ecx
  5cbc50:	89 85 e0 fb ff ff    	mov    DWORD PTR [rbp-0x420],eax
  5cbc56:	e9 ca 0c 00 00       	jmp    5cc925
  5cbc5b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbc62:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cbc68:	be c8 00 00 00       	mov    esi,0xc8
  5cbc6d:	48 89 c7             	mov    rdi,rax
  5cbc70:	e8 c5 8b f0 ff       	call   4d483a
  5cbc75:	89 c7                	mov    edi,eax
  5cbc77:	e8 84 8d f0 ff       	call   4d4a00
  5cbc7c:	85 c0                	test   eax,eax
  5cbc7e:	0f 94 c0             	sete   al
  5cbc81:	84 c0                	test   al,al
  5cbc83:	0f 84 65 0c 00 00    	je     5cc8ee
  5cbc89:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cbc8f:	89 c1                	mov    ecx,eax
  5cbc91:	0f af 8d e0 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x320]
  5cbc98:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cbc9d:	89 c8                	mov    eax,ecx
  5cbc9f:	f7 ea                	imul   edx
  5cbca1:	c1 fa 05             	sar    edx,0x5
  5cbca4:	89 c8                	mov    eax,ecx
  5cbca6:	c1 f8 1f             	sar    eax,0x1f
  5cbca9:	89 d1                	mov    ecx,edx
  5cbcab:	29 c1                	sub    ecx,eax
  5cbcad:	89 c8                	mov    eax,ecx
  5cbcaf:	89 85 e4 fb ff ff    	mov    DWORD PTR [rbp-0x41c],eax
  5cbcb5:	e9 6b 0c 00 00       	jmp    5cc925
  5cbcba:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cbcc0:	89 c1                	mov    ecx,eax
  5cbcc2:	0f af 8d e0 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x320]
  5cbcc9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cbcce:	89 c8                	mov    eax,ecx
  5cbcd0:	f7 ea                	imul   edx
  5cbcd2:	c1 fa 05             	sar    edx,0x5
  5cbcd5:	89 c8                	mov    eax,ecx
  5cbcd7:	c1 f8 1f             	sar    eax,0x1f
  5cbcda:	89 d1                	mov    ecx,edx
  5cbcdc:	29 c1                	sub    ecx,eax
  5cbcde:	89 c8                	mov    eax,ecx
  5cbce0:	89 85 e8 fb ff ff    	mov    DWORD PTR [rbp-0x418],eax
  5cbce6:	e9 3a 0c 00 00       	jmp    5cc925
  5cbceb:	83 bd f8 fc ff ff 00 	cmp    DWORD PTR [rbp-0x308],0x0
  5cbcf2:	0f 8e f9 0b 00 00    	jle    5cc8f1
  5cbcf8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbcff:	48 89 c7             	mov    rdi,rax
  5cbd02:	e8 8d 3e 03 00       	call   5ffb94
  5cbd07:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  5cbd0e:	48 83 bd e8 fe ff ff 	cmp    QWORD PTR [rbp-0x118],0x0
  5cbd15:	00 
  5cbd16:	0f 84 d8 0b 00 00    	je     5cc8f4
  5cbd1c:	83 bd f4 fc ff ff 13 	cmp    DWORD PTR [rbp-0x30c],0x13
  5cbd23:	75 07                	jne    5cbd2c
  5cbd25:	b8 02 00 00 00       	mov    eax,0x2
  5cbd2a:	eb 05                	jmp    5cbd31
  5cbd2c:	b8 01 00 00 00       	mov    eax,0x1
  5cbd31:	89 85 f0 fe ff ff    	mov    DWORD PTR [rbp-0x110],eax
  5cbd37:	8b 85 f0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x110]
  5cbd3d:	48 8b 95 e8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x118]
  5cbd44:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  5cbd4b:	89 c6                	mov    esi,eax
  5cbd4d:	48 89 d7             	mov    rdi,rdx
  5cbd50:	e8 27 dc 19 00       	call   76997c
  5cbd55:	89 85 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],eax
  5cbd5b:	83 bd f4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x10c],0x0
  5cbd62:	0f 8e 8f 0b 00 00    	jle    5cc8f7
  5cbd68:	48 8b 05 59 27 8c 01 	mov    rax,QWORD PTR [rip+0x18c2759]        # 1e8e4c8
  5cbd6f:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cbd76:	8b 95 f4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x10c]
  5cbd7c:	89 d6                	mov    esi,edx
  5cbd7e:	48 89 c7             	mov    rdi,rax
  5cbd81:	e8 fa 80 f2 ff       	call   4f3e80
  5cbd86:	48 89 85 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rax
  5cbd8d:	48 83 bd f8 fe ff ff 	cmp    QWORD PTR [rbp-0x108],0x0
  5cbd94:	00 
  5cbd95:	74 25                	je     5cbdbc
  5cbd97:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  5cbd9e:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5cbda5:	98                   	cwde
  5cbda6:	89 85 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],eax
  5cbdac:	83 bd 04 ff ff ff 00 	cmp    DWORD PTR [rbp-0xfc],0x0
  5cbdb3:	7e 07                	jle    5cbdbc
  5cbdb5:	b8 01 00 00 00       	mov    eax,0x1
  5cbdba:	eb 05                	jmp    5cbdc1
  5cbdbc:	b8 00 00 00 00       	mov    eax,0x0
  5cbdc1:	84 c0                	test   al,al
  5cbdc3:	0f 84 31 0b 00 00    	je     5cc8fa
  5cbdc9:	8b 95 f0 fe ff ff    	mov    edx,DWORD PTR [rbp-0x110]
  5cbdcf:	48 8b b5 f8 f8 ff ff 	mov    rsi,QWORD PTR [rbp-0x708]
  5cbdd6:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  5cbddd:	8b 9d f8 fc ff ff    	mov    ebx,DWORD PTR [rbp-0x308]
  5cbde3:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  5cbdea:	49 89 f0             	mov    r8,rsi
  5cbded:	89 de                	mov    esi,ebx
  5cbdef:	48 89 c7             	mov    rdi,rax
  5cbdf2:	e8 ad 15 18 00       	call   74d3a4
  5cbdf7:	3b 85 04 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xfc]
  5cbdfd:	0f 95 c0             	setne  al
  5cbe00:	84 c0                	test   al,al
  5cbe02:	0f 84 f5 0a 00 00    	je     5cc8fd
  5cbe08:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  5cbe0f:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5cbe16:	0f bf d8             	movsx  ebx,ax
  5cbe19:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  5cbe20:	48 89 c7             	mov    rdi,rax
  5cbe23:	e8 a2 e0 ee ff       	call   4b9eca
  5cbe28:	89 c2                	mov    edx,eax
  5cbe2a:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  5cbe31:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5cbe37:	89 d9                	mov    ecx,ebx
  5cbe39:	89 c6                	mov    esi,eax
  5cbe3b:	48 8b 05 a6 0b 8c 01 	mov    rax,QWORD PTR [rip+0x18c0ba6]        # 1e8c9e8
  5cbe42:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cbe49:	e8 e4 22 08 00       	call   64e132
  5cbe4e:	e9 d2 0a 00 00       	jmp    5cc925
  5cbe53:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbe5a:	48 89 c7             	mov    rdi,rax
  5cbe5d:	e8 8c e0 ee ff       	call   4b9eee
  5cbe62:	85 c0                	test   eax,eax
  5cbe64:	0f 95 c0             	setne  al
  5cbe67:	84 c0                	test   al,al
  5cbe69:	0f 84 91 0a 00 00    	je     5cc900
  5cbe6f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbe76:	48 89 c7             	mov    rdi,rax
  5cbe79:	e8 16 3d 03 00       	call   5ffb94
  5cbe7e:	48 89 85 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rax
  5cbe85:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cbe8b:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  5cbe91:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5cbe98:	48 05 a8 03 00 00    	add    rax,0x3a8
  5cbe9e:	be 02 00 00 00       	mov    esi,0x2
  5cbea3:	48 89 c7             	mov    rdi,rax
  5cbea6:	e8 d9 8a f0 ff       	call   4d4984
  5cbeab:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5cbeb1:	8b 85 14 ff ff ff    	mov    eax,DWORD PTR [rbp-0xec]
  5cbeb7:	3b 85 18 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe8]
  5cbebd:	7e 0c                	jle    5cbecb
  5cbebf:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5cbec5:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  5cbecb:	8b 85 14 ff ff ff    	mov    eax,DWORD PTR [rbp-0xec]
  5cbed1:	89 c2                	mov    edx,eax
  5cbed3:	f7 da                	neg    edx
  5cbed5:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5cbedc:	48 05 a8 03 00 00    	add    rax,0x3a8
  5cbee2:	be 02 00 00 00       	mov    esi,0x2
  5cbee7:	48 89 c7             	mov    rdi,rax
  5cbeea:	e8 19 c2 19 00       	call   768108
  5cbeef:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cbef6:	48 89 c7             	mov    rdi,rax
  5cbef9:	e8 96 3c 03 00       	call   5ffb94
  5cbefe:	48 89 85 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rax
  5cbf05:	48 83 bd 08 ff ff ff 	cmp    QWORD PTR [rbp-0xf8],0x0
  5cbf0c:	00 
  5cbf0d:	0f 84 f0 09 00 00    	je     5cc903
  5cbf13:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  5cbf1a:	48 8d 88 a8 03 00 00 	lea    rcx,[rax+0x3a8]
  5cbf21:	8b 85 14 ff ff ff    	mov    eax,DWORD PTR [rbp-0xec]
  5cbf27:	89 c2                	mov    edx,eax
  5cbf29:	be 02 00 00 00       	mov    esi,0x2
  5cbf2e:	48 89 cf             	mov    rdi,rcx
  5cbf31:	e8 d2 c1 19 00       	call   768108
  5cbf36:	e9 ea 09 00 00       	jmp    5cc925
  5cbf3b:	c7 85 ec f9 ff ff 00 	mov    DWORD PTR [rbp-0x614],0x0
  5cbf42:	00 00 00 
  5cbf45:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cbf4c:	48 8d 90 c0 01 00 00 	lea    rdx,[rax+0x1c0]
  5cbf53:	48 8d 85 ec f9 ff ff 	lea    rax,[rbp-0x614]
  5cbf5a:	48 89 c6             	mov    rsi,rax
  5cbf5d:	48 89 d7             	mov    rdi,rdx
  5cbf60:	e8 3f 21 04 00       	call   60e0a4
  5cbf65:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5cbf6b:	83 bd 1c ff ff ff 00 	cmp    DWORD PTR [rbp-0xe4],0x0
  5cbf72:	0f 8e 8e 09 00 00    	jle    5cc906
  5cbf78:	8b 85 ec f9 ff ff    	mov    eax,DWORD PTR [rbp-0x614]
  5cbf7e:	2b 85 f8 fc ff ff    	sub    eax,DWORD PTR [rbp-0x308]
  5cbf84:	89 85 ec f9 ff ff    	mov    DWORD PTR [rbp-0x614],eax
  5cbf8a:	8b 85 ec f9 ff ff    	mov    eax,DWORD PTR [rbp-0x614]
  5cbf90:	85 c0                	test   eax,eax
  5cbf92:	7f 0a                	jg     5cbf9e
  5cbf94:	c7 85 ec f9 ff ff 01 	mov    DWORD PTR [rbp-0x614],0x1
  5cbf9b:	00 00 00 
  5cbf9e:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5cbfa4:	89 c6                	mov    esi,eax
  5cbfa6:	48 8b 05 73 19 8c 01 	mov    rax,QWORD PTR [rip+0x18c1973]        # 1e8d920
  5cbfad:	48 89 c7             	mov    rdi,rax
  5cbfb0:	e8 e7 b3 00 00       	call   5d739c
  5cbfb5:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5cbfbb:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5cbfc1:	89 c6                	mov    esi,eax
  5cbfc3:	48 8b 05 56 19 8c 01 	mov    rax,QWORD PTR [rip+0x18c1956]        # 1e8d920
  5cbfca:	48 89 c7             	mov    rdi,rax
  5cbfcd:	e8 ca b3 00 00       	call   5d739c
  5cbfd2:	89 85 cc fc ff ff    	mov    DWORD PTR [rbp-0x334],eax
  5cbfd8:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5cbfde:	ba 00 00 00 00       	mov    edx,0x0
  5cbfe3:	89 c6                	mov    esi,eax
  5cbfe5:	48 8b 05 34 19 8c 01 	mov    rax,QWORD PTR [rip+0x18c1934]        # 1e8d920
  5cbfec:	48 89 c7             	mov    rdi,rax
  5cbfef:	e8 c4 b1 00 00       	call   5d71b8
  5cbff4:	8b 95 ec f9 ff ff    	mov    edx,DWORD PTR [rbp-0x614]
  5cbffa:	39 d0                	cmp    eax,edx
  5cbffc:	0f 9c c0             	setl   al
  5cbfff:	84 c0                	test   al,al
  5cc001:	74 22                	je     5cc025
  5cc003:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5cc009:	ba 00 00 00 00       	mov    edx,0x0
  5cc00e:	89 c6                	mov    esi,eax
  5cc010:	48 8b 05 09 19 8c 01 	mov    rax,QWORD PTR [rip+0x18c1909]        # 1e8d920
  5cc017:	48 89 c7             	mov    rdi,rax
  5cc01a:	e8 99 b1 00 00       	call   5d71b8
  5cc01f:	89 85 ec f9 ff ff    	mov    DWORD PTR [rbp-0x614],eax
  5cc025:	8b 85 ec f9 ff ff    	mov    eax,DWORD PTR [rbp-0x614]
  5cc02b:	0f b6 c8             	movzx  ecx,al
  5cc02e:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5cc034:	0f bf d0             	movsx  edx,ax
  5cc037:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5cc03d:	98                   	cwde
  5cc03e:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5cc045:	48 81 c3 d8 14 00 00 	add    rbx,0x14d8
  5cc04c:	89 c6                	mov    esi,eax
  5cc04e:	48 89 df             	mov    rdi,rbx
  5cc051:	e8 1a 7e 0e 00       	call   6b3e70
  5cc056:	8b 85 ec f9 ff ff    	mov    eax,DWORD PTR [rbp-0x614]
  5cc05c:	44 0f be e8          	movsx  r13d,al
  5cc060:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5cc066:	44 0f bf e0          	movsx  r12d,ax
  5cc06a:	8b 85 cc fc ff ff    	mov    eax,DWORD PTR [rbp-0x334]
  5cc070:	0f bf d8             	movsx  ebx,ax
  5cc073:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc07a:	48 89 c7             	mov    rdi,rax
  5cc07d:	e8 12 3b 03 00       	call   5ffb94
  5cc082:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5cc088:	45 89 e8             	mov    r8d,r13d
  5cc08b:	44 89 e1             	mov    ecx,r12d
  5cc08e:	89 da                	mov    edx,ebx
  5cc090:	89 c6                	mov    esi,eax
  5cc092:	48 8b 05 4f 09 8c 01 	mov    rax,QWORD PTR [rip+0x18c094f]        # 1e8c9e8
  5cc099:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cc0a0:	e8 97 09 08 00       	call   64ca3c
  5cc0a5:	e9 7b 08 00 00       	jmp    5cc925
  5cc0aa:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc0b1:	48 89 c7             	mov    rdi,rax
  5cc0b4:	e8 db 3a 03 00       	call   5ffb94
  5cc0b9:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  5cc0c0:	48 83 bd 20 ff ff ff 	cmp    QWORD PTR [rbp-0xe0],0x0
  5cc0c7:	00 
  5cc0c8:	0f 84 3b 08 00 00    	je     5cc909
  5cc0ce:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  5cc0d5:	48 05 a8 03 00 00    	add    rax,0x3a8
  5cc0db:	be 02 00 00 00       	mov    esi,0x2
  5cc0e0:	48 89 c7             	mov    rdi,rax
  5cc0e3:	e8 94 d8 19 00       	call   76997c
  5cc0e8:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  5cc0ee:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  5cc0f5:	0f 8e 11 08 00 00    	jle    5cc90c
  5cc0fb:	48 8b 05 c6 23 8c 01 	mov    rax,QWORD PTR [rip+0x18c23c6]        # 1e8e4c8
  5cc102:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cc109:	8b 95 2c ff ff ff    	mov    edx,DWORD PTR [rbp-0xd4]
  5cc10f:	89 d6                	mov    esi,edx
  5cc111:	48 89 c7             	mov    rdi,rax
  5cc114:	e8 67 7d f2 ff       	call   4f3e80
  5cc119:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  5cc120:	48 83 bd 30 ff ff ff 	cmp    QWORD PTR [rbp-0xd0],0x0
  5cc127:	00 
  5cc128:	74 25                	je     5cc14f
  5cc12a:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5cc131:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5cc138:	98                   	cwde
  5cc139:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5cc13f:	83 bd 3c ff ff ff 00 	cmp    DWORD PTR [rbp-0xc4],0x0
  5cc146:	7e 07                	jle    5cc14f
  5cc148:	b8 01 00 00 00       	mov    eax,0x1
  5cc14d:	eb 05                	jmp    5cc154
  5cc14f:	b8 00 00 00 00       	mov    eax,0x0
  5cc154:	84 c0                	test   al,al
  5cc156:	0f 84 b3 07 00 00    	je     5cc90f
  5cc15c:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5cc163:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5cc16a:	98                   	cwde
  5cc16b:	89 c1                	mov    ecx,eax
  5cc16d:	0f af 8d f8 fc ff ff 	imul   ecx,DWORD PTR [rbp-0x308]
  5cc174:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cc179:	89 c8                	mov    eax,ecx
  5cc17b:	f7 ea                	imul   edx
  5cc17d:	c1 fa 05             	sar    edx,0x5
  5cc180:	89 c8                	mov    eax,ecx
  5cc182:	c1 f8 1f             	sar    eax,0x1f
  5cc185:	89 d1                	mov    ecx,edx
  5cc187:	29 c1                	sub    ecx,eax
  5cc189:	89 c8                	mov    eax,ecx
  5cc18b:	89 85 40 ff ff ff    	mov    DWORD PTR [rbp-0xc0],eax
  5cc191:	83 bd 40 ff ff ff 00 	cmp    DWORD PTR [rbp-0xc0],0x0
  5cc198:	7f 0a                	jg     5cc1a4
  5cc19a:	c7 85 40 ff ff ff 01 	mov    DWORD PTR [rbp-0xc0],0x1
  5cc1a1:	00 00 00 
  5cc1a4:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cc1ab:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  5cc1b2:	8b 9d 40 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc0]
  5cc1b8:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1bf:	49 89 c8             	mov    r8,rcx
  5cc1c2:	48 89 d1             	mov    rcx,rdx
  5cc1c5:	ba 02 00 00 00       	mov    edx,0x2
  5cc1ca:	89 de                	mov    esi,ebx
  5cc1cc:	48 89 c7             	mov    rdi,rax
  5cc1cf:	e8 d0 11 18 00       	call   74d3a4
  5cc1d4:	3b 85 3c ff ff ff    	cmp    eax,DWORD PTR [rbp-0xc4]
  5cc1da:	0f 95 c0             	setne  al
  5cc1dd:	84 c0                	test   al,al
  5cc1df:	0f 84 2d 07 00 00    	je     5cc912
  5cc1e5:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1ec:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5cc1f3:	0f bf d8             	movsx  ebx,ax
  5cc1f6:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5cc1fd:	48 89 c7             	mov    rdi,rax
  5cc200:	e8 c5 dc ee ff       	call   4b9eca
  5cc205:	89 c2                	mov    edx,eax
  5cc207:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  5cc20e:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5cc214:	89 d9                	mov    ecx,ebx
  5cc216:	89 c6                	mov    esi,eax
  5cc218:	48 8b 05 c9 07 8c 01 	mov    rax,QWORD PTR [rip+0x18c07c9]        # 1e8c9e8
  5cc21f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cc226:	e8 07 1f 08 00       	call   64e132
  5cc22b:	e9 f5 06 00 00       	jmp    5cc925
  5cc230:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cc236:	89 85 08 fd ff ff    	mov    DWORD PTR [rbp-0x2f8],eax
  5cc23c:	e9 e4 06 00 00       	jmp    5cc925
  5cc241:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc248:	48 8d 88 c0 01 00 00 	lea    rcx,[rax+0x1c0]
  5cc24f:	8b 95 08 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2f8]
  5cc255:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cc25b:	89 c6                	mov    esi,eax
  5cc25d:	48 89 cf             	mov    rdi,rcx
  5cc260:	e8 65 20 04 00       	call   60e2ca
  5cc265:	e9 bb 06 00 00       	jmp    5cc925
  5cc26a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc271:	48 89 c7             	mov    rdi,rax
  5cc274:	e8 75 dc ee ff       	call   4b9eee
  5cc279:	85 c0                	test   eax,eax
  5cc27b:	75 30                	jne    5cc2ad
  5cc27d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc284:	0f b6 80 84 13 00 00 	movzx  eax,BYTE PTR [rax+0x1384]
  5cc28b:	84 c0                	test   al,al
  5cc28d:	75 1e                	jne    5cc2ad
  5cc28f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc296:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5cc29d:	98                   	cwde
  5cc29e:	3b 85 f8 fc ff ff    	cmp    eax,DWORD PTR [rbp-0x308]
  5cc2a4:	7f 07                	jg     5cc2ad
  5cc2a6:	b8 01 00 00 00       	mov    eax,0x1
  5cc2ab:	eb 05                	jmp    5cc2b2
  5cc2ad:	b8 00 00 00 00       	mov    eax,0x0
  5cc2b2:	84 c0                	test   al,al
  5cc2b4:	0f 84 5b 06 00 00    	je     5cc915
  5cc2ba:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc2c1:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc2c8:	48 85 c0             	test   rax,rax
  5cc2cb:	0f 84 47 06 00 00    	je     5cc918
  5cc2d1:	c7 85 44 ff ff ff 00 	mov    DWORD PTR [rbp-0xbc],0x0
  5cc2d8:	00 00 00 
  5cc2db:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc2e2:	48 89 c7             	mov    rdi,rax
  5cc2e5:	e8 aa 38 03 00       	call   5ffb94
  5cc2ea:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5cc2f1:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  5cc2f8:	00 
  5cc2f9:	0f 84 93 02 00 00    	je     5cc592
  5cc2ff:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc306:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc30d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5cc310:	89 85 50 ff ff ff    	mov    DWORD PTR [rbp-0xb0],eax
  5cc316:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc31d:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc324:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  5cc327:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc32e:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc335:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5cc338:	89 d3                	mov    ebx,edx
  5cc33a:	29 c3                	sub    ebx,eax
  5cc33c:	89 d8                	mov    eax,ebx
  5cc33e:	85 c0                	test   eax,eax
  5cc340:	7e 38                	jle    5cc37a
  5cc342:	e8 a1 fb e7 ff       	call   44bee8
  5cc347:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cc34e:	48 8b 92 18 12 00 00 	mov    rdx,QWORD PTR [rdx+0x1218]
  5cc355:	8b 4a 20             	mov    ecx,DWORD PTR [rdx+0x20]
  5cc358:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cc35f:	48 8b 92 18 12 00 00 	mov    rdx,QWORD PTR [rdx+0x1218]
  5cc366:	8b 52 1c             	mov    edx,DWORD PTR [rdx+0x1c]
  5cc369:	29 d1                	sub    ecx,edx
  5cc36b:	89 c2                	mov    edx,eax
  5cc36d:	c1 fa 1f             	sar    edx,0x1f
  5cc370:	f7 f9                	idiv   ecx
  5cc372:	89 d0                	mov    eax,edx
  5cc374:	01 85 50 ff ff ff    	add    DWORD PTR [rbp-0xb0],eax
  5cc37a:	83 bd 50 ff ff ff 00 	cmp    DWORD PTR [rbp-0xb0],0x0
  5cc381:	0f 8e 0b 02 00 00    	jle    5cc592
  5cc387:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc38e:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc395:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc399:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc39f:	48 63 d2             	movsxd rdx,edx
  5cc3a2:	48 c1 e2 04          	shl    rdx,0x4
  5cc3a6:	48 01 d0             	add    rax,rdx
  5cc3a9:	8b 00                	mov    eax,DWORD PTR [rax]
  5cc3ab:	85 c0                	test   eax,eax
  5cc3ad:	0f 84 df 01 00 00    	je     5cc592
  5cc3b3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc3ba:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc3c1:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc3c5:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc3cb:	48 63 d2             	movsxd rdx,edx
  5cc3ce:	48 c1 e2 04          	shl    rdx,0x4
  5cc3d2:	48 01 d0             	add    rax,rdx
  5cc3d5:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5cc3d8:	85 c0                	test   eax,eax
  5cc3da:	0f 84 b2 01 00 00    	je     5cc592
  5cc3e0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc3e7:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc3ee:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc3f2:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc3f8:	48 63 d2             	movsxd rdx,edx
  5cc3fb:	48 c1 e2 04          	shl    rdx,0x4
  5cc3ff:	48 01 d0             	add    rax,rdx
  5cc402:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5cc405:	85 c0                	test   eax,eax
  5cc407:	0f 84 85 01 00 00    	je     5cc592
  5cc40d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc414:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc41b:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc41f:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc425:	48 63 d2             	movsxd rdx,edx
  5cc428:	48 c1 e2 04          	shl    rdx,0x4
  5cc42c:	48 01 d0             	add    rax,rdx
  5cc42f:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  5cc432:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc439:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc440:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc444:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc44a:	48 63 d2             	movsxd rdx,edx
  5cc44d:	48 c1 e2 04          	shl    rdx,0x4
  5cc451:	48 01 d0             	add    rax,rdx
  5cc454:	8b 48 04             	mov    ecx,DWORD PTR [rax+0x4]
  5cc457:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc45e:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  5cc465:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5cc469:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  5cc46f:	48 63 d2             	movsxd rdx,edx
  5cc472:	48 c1 e2 04          	shl    rdx,0x4
  5cc476:	48 01 d0             	add    rax,rdx
  5cc479:	8b 00                	mov    eax,DWORD PTR [rax]
  5cc47b:	8b 95 50 ff ff ff    	mov    edx,DWORD PTR [rbp-0xb0]
  5cc481:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  5cc488:	41 89 d9             	mov    r9d,ebx
  5cc48b:	41 89 c8             	mov    r8d,ecx
  5cc48e:	89 d1                	mov    ecx,edx
  5cc490:	ba 00 00 00 00       	mov    edx,0x0
  5cc495:	89 c6                	mov    esi,eax
  5cc497:	48 8b 05 2a 20 8c 01 	mov    rax,QWORD PTR [rip+0x18c202a]        # 1e8e4c8
  5cc49e:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  5cc4a5:	e8 90 d7 1a 00       	call   779c3a
  5cc4aa:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5cc4b0:	83 bd 54 ff ff ff 00 	cmp    DWORD PTR [rbp-0xac],0x0
  5cc4b7:	0f 8e d5 00 00 00    	jle    5cc592
  5cc4bd:	48 8b 05 04 20 8c 01 	mov    rax,QWORD PTR [rip+0x18c2004]        # 1e8e4c8
  5cc4c4:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5cc4cb:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5cc4d1:	89 d6                	mov    esi,edx
  5cc4d3:	48 89 c7             	mov    rdi,rax
  5cc4d6:	e8 a5 79 f2 ff       	call   4f3e80
  5cc4db:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  5cc4e2:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  5cc4e9:	00 
  5cc4ea:	74 38                	je     5cc524
  5cc4ec:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5cc4f3:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  5cc4fa:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5cc500:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc506:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5cc50c:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5cc511:	ba 02 00 00 00       	mov    edx,0x2
  5cc516:	89 c6                	mov    esi,eax
  5cc518:	48 89 df             	mov    rdi,rbx
  5cc51b:	e8 3e 68 19 00       	call   762d5e
  5cc520:	85 c0                	test   eax,eax
  5cc522:	7f 07                	jg     5cc52b
  5cc524:	b8 01 00 00 00       	mov    eax,0x1
  5cc529:	eb 05                	jmp    5cc530
  5cc52b:	b8 00 00 00 00       	mov    eax,0x0
  5cc530:	84 c0                	test   al,al
  5cc532:	74 22                	je     5cc556
  5cc534:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  5cc53a:	ba 00 00 00 00       	mov    edx,0x0
  5cc53f:	89 c6                	mov    esi,eax
  5cc541:	48 8b 05 80 1f 8c 01 	mov    rax,QWORD PTR [rip+0x18c1f80]        # 1e8e4c8
  5cc548:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  5cc54f:	e8 c4 d8 1a 00       	call   779e18
  5cc554:	eb 3c                	jmp    5cc592
  5cc556:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5cc55d:	48 89 c7             	mov    rdi,rax
  5cc560:	e8 51 0b 18 00       	call   74d0b6
  5cc565:	48 89 c2             	mov    rdx,rax
  5cc568:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5cc56f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5cc575:	48 89 d1             	mov    rcx,rdx
  5cc578:	ba 04 00 00 00       	mov    edx,0x4
  5cc57d:	89 c6                	mov    esi,eax
  5cc57f:	48 8b 05 62 04 8c 01 	mov    rax,QWORD PTR [rip+0x18c0462]        # 1e8c9e8
  5cc586:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cc58d:	e8 c8 1c 08 00       	call   64e25a
  5cc592:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc599:	c6 80 84 13 00 00 01 	mov    BYTE PTR [rax+0x1384],0x1
  5cc5a0:	e9 80 03 00 00       	jmp    5cc925
  5cc5a5:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cc5ab:	89 85 14 fd ff ff    	mov    DWORD PTR [rbp-0x2ec],eax
  5cc5b1:	e9 6f 03 00 00       	jmp    5cc925
  5cc5b6:	c7 85 e8 f9 ff ff 00 	mov    DWORD PTR [rbp-0x618],0x0
  5cc5bd:	00 00 00 
  5cc5c0:	c7 85 e4 f9 ff ff 00 	mov    DWORD PTR [rbp-0x61c],0x0
  5cc5c7:	00 00 00 
  5cc5ca:	48 8d 8d e4 f9 ff ff 	lea    rcx,[rbp-0x61c]
  5cc5d1:	48 8d 95 e8 f9 ff ff 	lea    rdx,[rbp-0x618]
  5cc5d8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc5df:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cc5e6:	00 
  5cc5e7:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5cc5ee:	00 
  5cc5ef:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc5f5:	49 89 c8             	mov    r8,rcx
  5cc5f8:	48 89 d1             	mov    rcx,rdx
  5cc5fb:	48 89 c2             	mov    rdx,rax
  5cc5fe:	be 3f 02 00 00       	mov    esi,0x23f
  5cc603:	48 8b 05 de 03 8c 01 	mov    rax,QWORD PTR [rip+0x18c03de]        # 1e8c9e8
  5cc60a:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5cc60e:	e8 0f 49 14 00       	call   710f22
  5cc613:	85 c0                	test   eax,eax
  5cc615:	0f 94 c0             	sete   al
  5cc618:	84 c0                	test   al,al
  5cc61a:	0f 85 fb 02 00 00    	jne    5cc91b
  5cc620:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc627:	48 8d 95 dc f9 ff ff 	lea    rdx,[rbp-0x624]
  5cc62e:	48 8d 8d e0 f9 ff ff 	lea    rcx,[rbp-0x620]
  5cc635:	48 89 ce             	mov    rsi,rcx
  5cc638:	48 89 c7             	mov    rdi,rax
  5cc63b:	e8 4a 36 03 00       	call   5ffc8a
  5cc640:	8b 8d dc f9 ff ff    	mov    ecx,DWORD PTR [rbp-0x624]
  5cc646:	8b 95 e0 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x620]
  5cc64c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc653:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc659:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc65f:	48 89 c6             	mov    rsi,rax
  5cc662:	48 8b 05 7f 03 8c 01 	mov    rax,QWORD PTR [rip+0x18c037f]        # 1e8c9e8
  5cc669:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5cc670:	e8 7b 3b 07 00       	call   6401f0
  5cc675:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc67c:	ba 01 00 00 00       	mov    edx,0x1
  5cc681:	be 00 00 00 01       	mov    esi,0x1000000
  5cc686:	48 89 c7             	mov    rdi,rax
  5cc689:	e8 0a cd fd ff       	call   5a9398
  5cc68e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc695:	ba 01 00 00 00       	mov    edx,0x1
  5cc69a:	be 10 00 00 00       	mov    esi,0x10
  5cc69f:	48 89 c7             	mov    rdi,rax
  5cc6a2:	e8 f1 cc fd ff       	call   5a9398
  5cc6a7:	e9 79 02 00 00       	jmp    5cc925
  5cc6ac:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc6b3:	48 89 c7             	mov    rdi,rax
  5cc6b6:	e8 33 d8 ee ff       	call   4b9eee
  5cc6bb:	85 c0                	test   eax,eax
  5cc6bd:	0f 94 c0             	sete   al
  5cc6c0:	84 c0                	test   al,al
  5cc6c2:	0f 85 56 02 00 00    	jne    5cc91e
  5cc6c8:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc6cf:	48 8d 95 d4 f9 ff ff 	lea    rdx,[rbp-0x62c]
  5cc6d6:	48 8d 8d d8 f9 ff ff 	lea    rcx,[rbp-0x628]
  5cc6dd:	48 89 ce             	mov    rsi,rcx
  5cc6e0:	48 89 c7             	mov    rdi,rax
  5cc6e3:	e8 a2 35 03 00       	call   5ffc8a
  5cc6e8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc6ef:	48 8d 95 cc f9 ff ff 	lea    rdx,[rbp-0x634]
  5cc6f6:	48 8d 8d d0 f9 ff ff 	lea    rcx,[rbp-0x630]
  5cc6fd:	48 89 ce             	mov    rsi,rcx
  5cc700:	48 89 c7             	mov    rdi,rax
  5cc703:	e8 82 35 03 00       	call   5ffc8a
  5cc708:	8b 95 d8 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x628]
  5cc70e:	8b 85 d0 f9 ff ff    	mov    eax,DWORD PTR [rbp-0x630]
  5cc714:	39 c2                	cmp    edx,eax
  5cc716:	75 14                	jne    5cc72c
  5cc718:	8b 95 d4 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x62c]
  5cc71e:	8b 85 cc f9 ff ff    	mov    eax,DWORD PTR [rbp-0x634]
  5cc724:	39 c2                	cmp    edx,eax
  5cc726:	0f 84 f5 01 00 00    	je     5cc921
  5cc72c:	8b 8d cc f9 ff ff    	mov    ecx,DWORD PTR [rbp-0x634]
  5cc732:	8b 95 d0 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x630]
  5cc738:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc73f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc745:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc74b:	48 89 c6             	mov    rsi,rax
  5cc74e:	48 8b 05 93 02 8c 01 	mov    rax,QWORD PTR [rip+0x18c0293]        # 1e8c9e8
  5cc755:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5cc75c:	e8 8f 3a 07 00       	call   6401f0
  5cc761:	8b 8d d4 f9 ff ff    	mov    ecx,DWORD PTR [rbp-0x62c]
  5cc767:	8b 95 d8 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x628]
  5cc76d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc774:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cc77a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc780:	48 89 c6             	mov    rsi,rax
  5cc783:	48 8b 05 5e 02 8c 01 	mov    rax,QWORD PTR [rip+0x18c025e]        # 1e8c9e8
  5cc78a:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5cc791:	e8 5a 3a 07 00       	call   6401f0
  5cc796:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc79d:	ba 01 00 00 00       	mov    edx,0x1
  5cc7a2:	be 00 00 00 01       	mov    esi,0x1000000
  5cc7a7:	48 89 c7             	mov    rdi,rax
  5cc7aa:	e8 e9 cb fd ff       	call   5a9398
  5cc7af:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc7b6:	ba 01 00 00 00       	mov    edx,0x1
  5cc7bb:	be 00 00 00 01       	mov    esi,0x1000000
  5cc7c0:	48 89 c7             	mov    rdi,rax
  5cc7c3:	e8 d0 cb fd ff       	call   5a9398
  5cc7c8:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc7cf:	ba 01 00 00 00       	mov    edx,0x1
  5cc7d4:	be 10 00 00 00       	mov    esi,0x10
  5cc7d9:	48 89 c7             	mov    rdi,rax
  5cc7dc:	e8 b7 cb fd ff       	call   5a9398
  5cc7e1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc7e8:	ba 01 00 00 00       	mov    edx,0x1
  5cc7ed:	be 10 00 00 00       	mov    esi,0x10
  5cc7f2:	48 89 c7             	mov    rdi,rax
  5cc7f5:	e8 9e cb fd ff       	call   5a9398
  5cc7fa:	e9 26 01 00 00       	jmp    5cc925
  5cc7ff:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc806:	48 8d 95 c4 f9 ff ff 	lea    rdx,[rbp-0x63c]
  5cc80d:	48 8d 8d c8 f9 ff ff 	lea    rcx,[rbp-0x638]
  5cc814:	48 89 ce             	mov    rsi,rcx
  5cc817:	48 89 c7             	mov    rdi,rax
  5cc81a:	e8 6b 34 03 00       	call   5ffc8a
  5cc81f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc826:	48 8d 95 bc f9 ff ff 	lea    rdx,[rbp-0x644]
  5cc82d:	48 8d 8d c0 f9 ff ff 	lea    rcx,[rbp-0x640]
  5cc834:	48 89 ce             	mov    rsi,rcx
  5cc837:	48 89 c7             	mov    rdi,rax
  5cc83a:	e8 4b 34 03 00       	call   5ffc8a
  5cc83f:	8b 95 c8 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x638]
  5cc845:	8b 85 c0 f9 ff ff    	mov    eax,DWORD PTR [rbp-0x640]
  5cc84b:	39 c2                	cmp    edx,eax
  5cc84d:	75 14                	jne    5cc863
  5cc84f:	8b 95 c4 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x63c]
  5cc855:	8b 85 bc f9 ff ff    	mov    eax,DWORD PTR [rbp-0x644]
  5cc85b:	39 c2                	cmp    edx,eax
  5cc85d:	0f 84 c1 00 00 00    	je     5cc924
  5cc863:	8b 85 bc f9 ff ff    	mov    eax,DWORD PTR [rbp-0x644]
  5cc869:	48 98                	cdqe
  5cc86b:	48 89 c1             	mov    rcx,rax
  5cc86e:	8b 85 c0 f9 ff ff    	mov    eax,DWORD PTR [rbp-0x640]
  5cc874:	48 98                	cdqe
  5cc876:	48 89 c2             	mov    rdx,rax
  5cc879:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cc880:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cc887:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cc88d:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc893:	be 0e 00 00 00       	mov    esi,0xe
  5cc898:	48 89 c7             	mov    rdi,rax
  5cc89b:	e8 10 e9 fd ff       	call   5ab1b0
  5cc8a0:	e9 80 00 00 00       	jmp    5cc925
  5cc8a5:	8b 9d cc fc ff ff    	mov    ebx,DWORD PTR [rbp-0x334]
  5cc8ab:	48 8b 8d f8 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x708]
  5cc8b2:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cc8b9:	8b 85 f8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x308]
  5cc8bf:	41 89 d8             	mov    r8d,ebx
  5cc8c2:	89 c6                	mov    esi,eax
  5cc8c4:	48 8b 05 1d 01 8c 01 	mov    rax,QWORD PTR [rip+0x18c011d]        # 1e8c9e8
  5cc8cb:	48 8d b8 d0 28 00 00 	lea    rdi,[rax+0x28d0]
  5cc8d2:	e8 a3 3d 55 00       	call   b2067a
  5cc8d7:	eb 4c                	jmp    5cc925
  5cc8d9:	90                   	nop
  5cc8da:	eb 49                	jmp    5cc925
  5cc8dc:	90                   	nop
  5cc8dd:	eb 46                	jmp    5cc925
  5cc8df:	90                   	nop
  5cc8e0:	eb 43                	jmp    5cc925
  5cc8e2:	90                   	nop
  5cc8e3:	eb 40                	jmp    5cc925
  5cc8e5:	90                   	nop
  5cc8e6:	eb 3d                	jmp    5cc925
  5cc8e8:	90                   	nop
  5cc8e9:	eb 3a                	jmp    5cc925
  5cc8eb:	90                   	nop
  5cc8ec:	eb 37                	jmp    5cc925
  5cc8ee:	90                   	nop
  5cc8ef:	eb 34                	jmp    5cc925
  5cc8f1:	90                   	nop
  5cc8f2:	eb 31                	jmp    5cc925
  5cc8f4:	90                   	nop
  5cc8f5:	eb 2e                	jmp    5cc925
  5cc8f7:	90                   	nop
  5cc8f8:	eb 2b                	jmp    5cc925
  5cc8fa:	90                   	nop
  5cc8fb:	eb 28                	jmp    5cc925
  5cc8fd:	90                   	nop
  5cc8fe:	eb 25                	jmp    5cc925
  5cc900:	90                   	nop
  5cc901:	eb 22                	jmp    5cc925
  5cc903:	90                   	nop
  5cc904:	eb 1f                	jmp    5cc925
  5cc906:	90                   	nop
  5cc907:	eb 1c                	jmp    5cc925
  5cc909:	90                   	nop
  5cc90a:	eb 19                	jmp    5cc925
  5cc90c:	90                   	nop
  5cc90d:	eb 16                	jmp    5cc925
  5cc90f:	90                   	nop
  5cc910:	eb 13                	jmp    5cc925
  5cc912:	90                   	nop
  5cc913:	eb 10                	jmp    5cc925
  5cc915:	90                   	nop
  5cc916:	eb 0d                	jmp    5cc925
  5cc918:	90                   	nop
  5cc919:	eb 0a                	jmp    5cc925
  5cc91b:	90                   	nop
  5cc91c:	eb 07                	jmp    5cc925
  5cc91e:	90                   	nop
  5cc91f:	eb 04                	jmp    5cc925
  5cc921:	90                   	nop
  5cc922:	eb 01                	jmp    5cc925
  5cc924:	90                   	nop
  5cc925:	83 85 40 fd ff ff 01 	add    DWORD PTR [rbp-0x2c0],0x1
  5cc92c:	8b 85 40 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c0]
  5cc932:	3b 85 f4 f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x70c]
  5cc938:	0f 9c c0             	setl   al
  5cc93b:	84 c0                	test   al,al
  5cc93d:	0f 85 f0 98 ff ff    	jne    5c6233
  5cc943:	83 bd 28 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2d8],0x0
  5cc94a:	7f 5a                	jg     5cc9a6
  5cc94c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc953:	48 89 c7             	mov    rdi,rax
  5cc956:	e8 93 d5 ee ff       	call   4b9eee
  5cc95b:	85 c0                	test   eax,eax
  5cc95d:	74 07                	je     5cc966
  5cc95f:	b8 08 00 00 00       	mov    eax,0x8
  5cc964:	eb 05                	jmp    5cc96b
  5cc966:	b8 09 00 00 00       	mov    eax,0x9
  5cc96b:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  5cc971:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  5cc977:	48 89 c2             	mov    rdx,rax
  5cc97a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cc981:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cc988:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cc98e:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cc994:	b9 00 00 00 00       	mov    ecx,0x0
  5cc999:	be 0c 00 00 00       	mov    esi,0xc
  5cc99e:	48 89 c7             	mov    rdi,rax
  5cc9a1:	e8 0a e8 fd ff       	call   5ab1b0
  5cc9a6:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  5cc9ad:	00 00 00 
  5cc9b0:	e9 d0 02 00 00       	jmp    5ccc85
  5cc9b5:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9bb:	48 98                	cdqe
  5cc9bd:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9c4:	85 c0                	test   eax,eax
  5cc9c6:	0f 8e b2 02 00 00    	jle    5ccc7e
  5cc9cc:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9d2:	48 98                	cdqe
  5cc9d4:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cc9db:	89 c2                	mov    edx,eax
  5cc9dd:	f7 da                	neg    edx
  5cc9df:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cc9e5:	48 98                	cdqe
  5cc9e7:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cc9ee:	48 8b 8d f8 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x708]
  5cc9f5:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  5cc9fc:	b9 01 00 00 00       	mov    ecx,0x1
  5cca01:	89 c6                	mov    esi,eax
  5cca03:	48 89 df             	mov    rdi,rbx
  5cca06:	e8 d5 e1 03 00       	call   60abe0
  5cca0b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cca12:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cca18:	be f3 00 00 00       	mov    esi,0xf3
  5cca1d:	48 89 c7             	mov    rdi,rax
  5cca20:	e8 15 7e f0 ff       	call   4d483a
  5cca25:	89 85 68 ff ff ff    	mov    DWORD PTR [rbp-0x98],eax
  5cca2b:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  5cca31:	25 ff ff 00 00       	and    eax,0xffff
  5cca36:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  5cca3c:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  5cca42:	c1 f8 10             	sar    eax,0x10
  5cca45:	25 ff 00 00 00       	and    eax,0xff
  5cca4a:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  5cca50:	83 bd 70 ff ff ff 00 	cmp    DWORD PTR [rbp-0x90],0x0
  5cca57:	79 0a                	jns    5cca63
  5cca59:	c7 85 70 ff ff ff 00 	mov    DWORD PTR [rbp-0x90],0x0
  5cca60:	00 00 00 
  5cca63:	8b 85 68 ff ff ff    	mov    eax,DWORD PTR [rbp-0x98]
  5cca69:	c1 f8 18             	sar    eax,0x18
  5cca6c:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  5cca72:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cca78:	48 98                	cdqe
  5cca7a:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cca81:	83 f8 02             	cmp    eax,0x2
  5cca84:	0f 85 bc 00 00 00    	jne    5ccb46
  5cca8a:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5cca90:	48 98                	cdqe
  5cca92:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5cca99:	f7 d8                	neg    eax
  5cca9b:	85 c0                	test   eax,eax
  5cca9d:	0f 89 a3 00 00 00    	jns    5ccb46
  5ccaa3:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  5ccaa9:	89 c7                	mov    edi,eax
  5ccaab:	e8 50 7f f0 ff       	call   4d4a00
  5ccab0:	85 c0                	test   eax,eax
  5ccab2:	0f 84 8e 00 00 00    	je     5ccb46
  5ccab8:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  5ccabf:	7e 22                	jle    5ccae3
  5ccac1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccac8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccace:	be bd 00 00 00       	mov    esi,0xbd
  5ccad3:	48 89 c7             	mov    rdi,rax
  5ccad6:	e8 5f 7d f0 ff       	call   4d483a
  5ccadb:	3b 85 74 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x8c]
  5ccae1:	7c 63                	jl     5ccb46
  5ccae3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccaea:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccaf0:	be bd 00 00 00       	mov    esi,0xbd
  5ccaf5:	48 89 c7             	mov    rdi,rax
  5ccaf8:	e8 3d 7d f0 ff       	call   4d483a
  5ccafd:	89 c3                	mov    ebx,eax
  5ccaff:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb06:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb0c:	be bc 00 00 00       	mov    esi,0xbc
  5ccb11:	48 89 c7             	mov    rdi,rax
  5ccb14:	e8 21 7d f0 ff       	call   4d483a
  5ccb19:	39 c3                	cmp    ebx,eax
  5ccb1b:	7d 29                	jge    5ccb46
  5ccb1d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb24:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb2a:	be 0f 00 00 00       	mov    esi,0xf
  5ccb2f:	48 89 c7             	mov    rdi,rax
  5ccb32:	e8 03 7d f0 ff       	call   4d483a
  5ccb37:	3b 85 70 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x90]
  5ccb3d:	7c 07                	jl     5ccb46
  5ccb3f:	b8 01 00 00 00       	mov    eax,0x1
  5ccb44:	eb 05                	jmp    5ccb4b
  5ccb46:	b8 00 00 00 00       	mov    eax,0x0
  5ccb4b:	84 c0                	test   al,al
  5ccb4d:	74 4d                	je     5ccb9c
  5ccb4f:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  5ccb55:	89 c2                	mov    edx,eax
  5ccb57:	f7 da                	neg    edx
  5ccb59:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb60:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb66:	b9 01 00 00 00       	mov    ecx,0x1
  5ccb6b:	be 0f 00 00 00       	mov    esi,0xf
  5ccb70:	48 89 c7             	mov    rdi,rax
  5ccb73:	e8 68 e0 03 00       	call   60abe0
  5ccb78:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccb7f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ccb85:	b9 01 00 00 00       	mov    ecx,0x1
  5ccb8a:	ba 01 00 00 00       	mov    edx,0x1
  5ccb8f:	be bd 00 00 00       	mov    esi,0xbd
  5ccb94:	48 89 c7             	mov    rdi,rax
  5ccb97:	e8 44 e0 03 00       	call   60abe0
  5ccb9c:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccba3:	75 33                	jne    5ccbd8
  5ccba5:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbab:	48 98                	cdqe
  5ccbad:	8b 94 85 f0 fb ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x410]
  5ccbb4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccbbb:	48 8d 98 40 12 00 00 	lea    rbx,[rax+0x1240]
  5ccbc2:	8b 8d 14 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2ec]
  5ccbc8:	8b 85 d4 fc ff ff    	mov    eax,DWORD PTR [rbp-0x32c]
  5ccbce:	89 c6                	mov    esi,eax
  5ccbd0:	48 89 df             	mov    rdi,rbx
  5ccbd3:	e8 6e 3e 01 00       	call   5e0a46
  5ccbd8:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccbde:	83 c0 35             	add    eax,0x35
  5ccbe1:	88 85 b0 fb ff ff    	mov    BYTE PTR [rbp-0x450],al
  5ccbe7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccbee:	48 89 c7             	mov    rdi,rax
  5ccbf1:	e8 d4 d2 ee ff       	call   4b9eca
  5ccbf6:	89 85 b1 fb ff ff    	mov    DWORD PTR [rbp-0x44f],eax
  5ccbfc:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5ccc02:	48 98                	cdqe
  5ccc04:	8b 84 85 f0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x410]
  5ccc0b:	89 85 b5 fb ff ff    	mov    DWORD PTR [rbp-0x44b],eax
  5ccc11:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5ccc18:	75 35                	jne    5ccc4f
  5ccc1a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccc21:	48 89 c7             	mov    rdi,rax
  5ccc24:	e8 c5 d2 ee ff       	call   4b9eee
  5ccc29:	85 c0                	test   eax,eax
  5ccc2b:	74 07                	je     5ccc34
  5ccc2d:	b8 00 00 00 00       	mov    eax,0x0
  5ccc32:	eb 05                	jmp    5ccc39
  5ccc34:	b8 02 00 00 00       	mov    eax,0x2
  5ccc39:	88 85 b9 fb ff ff    	mov    BYTE PTR [rbp-0x447],al
  5ccc3f:	83 bd b4 fc ff ff 00 	cmp    DWORD PTR [rbp-0x34c],0x0
  5ccc46:	74 07                	je     5ccc4f
  5ccc48:	c6 85 b9 fb ff ff 03 	mov    BYTE PTR [rbp-0x447],0x3
  5ccc4f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccc56:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5ccc5d:	41 b8 64 00 00 00    	mov    r8d,0x64
  5ccc63:	b9 0a 00 00 00       	mov    ecx,0xa
  5ccc68:	48 89 c6             	mov    rsi,rax
  5ccc6b:	48 8b 05 76 fd 8b 01 	mov    rax,QWORD PTR [rip+0x18bfd76]        # 1e8c9e8
  5ccc72:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ccc79:	e8 cc b7 07 00       	call   64844a
  5ccc7e:	83 85 64 ff ff ff 01 	add    DWORD PTR [rbp-0x9c],0x1
  5ccc85:	83 bd 64 ff ff ff 02 	cmp    DWORD PTR [rbp-0x9c],0x2
  5ccc8c:	0f 9e c0             	setle  al
  5ccc8f:	84 c0                	test   al,al
  5ccc91:	0f 85 1e fd ff ff    	jne    5cc9b5
  5ccc97:	8b 85 f0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x410]
  5ccc9d:	85 c0                	test   eax,eax
  5ccc9f:	75 18                	jne    5cccb9
  5ccca1:	8b 85 f4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x40c]
  5ccca7:	85 c0                	test   eax,eax
  5ccca9:	75 0e                	jne    5cccb9
  5cccab:	8b 85 f8 fb ff ff    	mov    eax,DWORD PTR [rbp-0x408]
  5cccb1:	85 c0                	test   eax,eax
  5cccb3:	0f 84 b0 00 00 00    	je     5ccd69
  5cccb9:	48 83 bd c0 fc ff ff 	cmp    QWORD PTR [rbp-0x340],0x0
  5cccc0:	00 
  5cccc1:	74 1a                	je     5cccdd
  5cccc3:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5cccca:	48 05 a8 03 00 00    	add    rax,0x3a8
  5cccd0:	be 01 00 00 00       	mov    esi,0x1
  5cccd5:	48 89 c7             	mov    rdi,rax
  5cccd8:	e8 89 b9 19 00       	call   768666
  5cccdd:	48 83 bd e0 f8 ff ff 	cmp    QWORD PTR [rbp-0x720],0x0
  5ccce4:	00 
  5ccce5:	74 1a                	je     5ccd01
  5ccce7:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cccee:	48 89 c7             	mov    rdi,rax
  5cccf1:	e8 f8 d1 ee ff       	call   4b9eee
  5cccf6:	85 c0                	test   eax,eax
  5cccf8:	74 07                	je     5ccd01
  5cccfa:	b8 01 00 00 00       	mov    eax,0x1
  5cccff:	eb 05                	jmp    5ccd06
  5ccd01:	b8 00 00 00 00       	mov    eax,0x0
  5ccd06:	84 c0                	test   al,al
  5ccd08:	74 40                	je     5ccd4a
  5ccd0a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccd11:	48 89 c7             	mov    rdi,rax
  5ccd14:	e8 7b 2e 03 00       	call   5ffb94
  5ccd19:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5ccd20:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  5ccd27:	00 
  5ccd28:	74 20                	je     5ccd4a
  5ccd2a:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5ccd31:	48 8d 90 00 5f 00 00 	lea    rdx,[rax+0x5f00]
  5ccd38:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccd3f:	48 89 c6             	mov    rsi,rax
  5ccd42:	48 89 d7             	mov    rdi,rdx
  5ccd45:	e8 fc 34 f3 ff       	call   500246
  5ccd4a:	48 83 bd c0 fc ff ff 	cmp    QWORD PTR [rbp-0x340],0x0
  5ccd51:	00 
  5ccd52:	74 15                	je     5ccd69
  5ccd54:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  5ccd5b:	48 05 00 5f 00 00    	add    rax,0x5f00
  5ccd61:	48 89 c7             	mov    rdi,rax
  5ccd64:	e8 5b 35 f3 ff       	call   5002c4
  5ccd69:	83 bd 20 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2e0],0x0
  5ccd70:	0f 84 10 01 00 00    	je     5cce86
  5ccd76:	c7 85 b8 f9 ff ff 12 	mov    DWORD PTR [rbp-0x648],0x12
  5ccd7d:	00 00 00 
  5ccd80:	c7 85 b4 f9 ff ff 00 	mov    DWORD PTR [rbp-0x64c],0x0
  5ccd87:	00 00 00 
  5ccd8a:	48 8b 9d e0 f8 ff ff 	mov    rbx,QWORD PTR [rbp-0x720]
  5ccd91:	48 8d 8d b8 f9 ff ff 	lea    rcx,[rbp-0x648]
  5ccd98:	48 8d 95 b4 f9 ff ff 	lea    rdx,[rbp-0x64c]
  5ccd9f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccda6:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5ccdad:	00 
  5ccdae:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5ccdb5:	00 
  5ccdb6:	49 89 d9             	mov    r9,rbx
  5ccdb9:	49 89 c8             	mov    r8,rcx
  5ccdbc:	48 89 d1             	mov    rcx,rdx
  5ccdbf:	48 89 c2             	mov    rdx,rax
  5ccdc2:	be 64 00 00 00       	mov    esi,0x64
  5ccdc7:	48 8b 05 1a fc 8b 01 	mov    rax,QWORD PTR [rip+0x18bfc1a]        # 1e8c9e8
  5ccdce:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5ccdd2:	e8 4b 41 14 00       	call   710f22
  5ccdd7:	85 c0                	test   eax,eax
  5ccdd9:	0f 95 c0             	setne  al
  5ccddc:	84 c0                	test   al,al
  5ccdde:	0f 84 a2 00 00 00    	je     5cce86
  5ccde4:	66 c7 85 a0 f9 ff ff 	mov    WORD PTR [rbp-0x660],0x64
  5ccdeb:	64 00 
  5ccded:	8b 85 b4 f9 ff ff    	mov    eax,DWORD PTR [rbp-0x64c]
  5ccdf3:	89 85 a4 f9 ff ff    	mov    DWORD PTR [rbp-0x65c],eax
  5ccdf9:	8b 9d b8 f9 ff ff    	mov    ebx,DWORD PTR [rbp-0x648]
  5ccdff:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cce06:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cce0c:	be 20 01 00 00       	mov    esi,0x120
  5cce11:	48 89 c7             	mov    rdi,rax
  5cce14:	e8 c3 18 04 00       	call   60e6dc
  5cce19:	05 00 00 01 00       	add    eax,0x10000
  5cce1e:	89 c2                	mov    edx,eax
  5cce20:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cce27:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5cce2a:	48 8d b5 a0 f9 ff ff 	lea    rsi,[rbp-0x660]
  5cce31:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5cce38:	00 
  5cce39:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5cce40:	00 
  5cce41:	8b 8d d4 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x32c]
  5cce47:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5cce4b:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5cce52:	00 
  5cce53:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5cce5a:	00 
  5cce5b:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5cce62:	00 
  5cce63:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5cce66:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cce6c:	49 89 f0             	mov    r8,rsi
  5cce6f:	b9 01 00 00 00       	mov    ecx,0x1
  5cce74:	89 c6                	mov    esi,eax
  5cce76:	48 8b 05 6b fb 8b 01 	mov    rax,QWORD PTR [rip+0x18bfb6b]        # 1e8c9e8
  5cce7d:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5cce81:	e8 1e 25 14 00       	call   70f3a4
  5cce86:	83 bd f0 fc ff ff 00 	cmp    DWORD PTR [rbp-0x310],0x0
  5cce8d:	0f 8e 38 01 00 00    	jle    5ccfcb
  5cce93:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cce9a:	8b 95 f0 fc ff ff    	mov    edx,DWORD PTR [rbp-0x310]
  5ccea0:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5ccea6:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5cceac:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cceb3:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cceba:	89 c6                	mov    esi,eax
  5ccebc:	48 89 d7             	mov    rdi,rdx
  5ccebf:	e8 76 79 f0 ff       	call   4d483a
  5ccec4:	3b 85 f0 fc ff ff    	cmp    eax,DWORD PTR [rbp-0x310]
  5cceca:	0f 9c c0             	setl   al
  5ccecd:	84 c0                	test   al,al
  5ccecf:	74 24                	je     5ccef5
  5cced1:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5cced7:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5ccede:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5ccee5:	89 c6                	mov    esi,eax
  5ccee7:	48 89 d7             	mov    rdi,rdx
  5cceea:	e8 4b 79 f0 ff       	call   4d483a
  5cceef:	89 85 f0 fc ff ff    	mov    DWORD PTR [rbp-0x310],eax
  5ccef5:	8b 85 f0 fc ff ff    	mov    eax,DWORD PTR [rbp-0x310]
  5ccefb:	89 c2                	mov    edx,eax
  5ccefd:	f7 da                	neg    edx
  5cceff:	8b 85 d0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x430]
  5ccf05:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5ccf0c:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  5ccf13:	b9 01 00 00 00       	mov    ecx,0x1
  5ccf18:	89 c6                	mov    esi,eax
  5ccf1a:	48 89 df             	mov    rdi,rbx
  5ccf1d:	e8 be dc 03 00       	call   60abe0
  5ccf22:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5ccf29:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ccf2c:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5ccf33:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  5ccf3a:	8b 95 f0 fc ff ff    	mov    edx,DWORD PTR [rbp-0x310]
  5ccf40:	b9 00 00 00 00       	mov    ecx,0x0
  5ccf45:	89 c6                	mov    esi,eax
  5ccf47:	48 89 df             	mov    rdi,rbx
  5ccf4a:	e8 f7 3a 01 00       	call   5e0a46
  5ccf4f:	c6 85 b0 fb ff ff 35 	mov    BYTE PTR [rbp-0x450],0x35
  5ccf56:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccf5d:	48 89 c7             	mov    rdi,rax
  5ccf60:	e8 65 cf ee ff       	call   4b9eca
  5ccf65:	89 85 b1 fb ff ff    	mov    DWORD PTR [rbp-0x44f],eax
  5ccf6b:	8b 85 f0 fc ff ff    	mov    eax,DWORD PTR [rbp-0x310]
  5ccf71:	89 85 b5 fb ff ff    	mov    DWORD PTR [rbp-0x44b],eax
  5ccf77:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccf7e:	48 89 c7             	mov    rdi,rax
  5ccf81:	e8 68 cf ee ff       	call   4b9eee
  5ccf86:	85 c0                	test   eax,eax
  5ccf88:	74 07                	je     5ccf91
  5ccf8a:	b8 00 00 00 00       	mov    eax,0x0
  5ccf8f:	eb 05                	jmp    5ccf96
  5ccf91:	b8 02 00 00 00       	mov    eax,0x2
  5ccf96:	88 85 b9 fb ff ff    	mov    BYTE PTR [rbp-0x447],al
  5ccf9c:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5ccfa3:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5ccfaa:	41 b8 64 00 00 00    	mov    r8d,0x64
  5ccfb0:	b9 0a 00 00 00       	mov    ecx,0xa
  5ccfb5:	48 89 c6             	mov    rsi,rax
  5ccfb8:	48 8b 05 29 fa 8b 01 	mov    rax,QWORD PTR [rip+0x18bfa29]        # 1e8c9e8
  5ccfbf:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ccfc6:	e8 7f b4 07 00       	call   64844a
  5ccfcb:	c7 45 80 00 00 00 00 	mov    DWORD PTR [rbp-0x80],0x0
  5ccfd2:	e9 ce 00 00 00       	jmp    5cd0a5
  5ccfd7:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5ccfda:	48 98                	cdqe
  5ccfdc:	8b 84 85 e0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  5ccfe3:	85 c0                	test   eax,eax
  5ccfe5:	0f 8e b6 00 00 00    	jle    5cd0a1
  5ccfeb:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5ccfee:	48 98                	cdqe
  5ccff0:	8b 94 85 e0 fb ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0x420]
  5ccff7:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5ccffa:	48 98                	cdqe
  5ccffc:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd003:	48 8b 8d e0 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x720]
  5cd00a:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  5cd011:	b9 01 00 00 00       	mov    ecx,0x1
  5cd016:	89 c6                	mov    esi,eax
  5cd018:	48 89 df             	mov    rdi,rbx
  5cd01b:	e8 c0 db 03 00       	call   60abe0
  5cd020:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5cd023:	48 98                	cdqe
  5cd025:	8b 84 85 c0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x440]
  5cd02c:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cd033:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cd03a:	89 c6                	mov    esi,eax
  5cd03c:	48 89 d7             	mov    rdi,rdx
  5cd03f:	e8 f6 77 f0 ff       	call   4d483a
  5cd044:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  5cd047:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5cd04a:	48 98                	cdqe
  5cd04c:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd053:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cd05a:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5cd061:	89 c6                	mov    esi,eax
  5cd063:	48 89 d7             	mov    rdi,rdx
  5cd066:	e8 cf 77 f0 ff       	call   4d483a
  5cd06b:	3b 45 84             	cmp    eax,DWORD PTR [rbp-0x7c]
  5cd06e:	0f 9f c0             	setg   al
  5cd071:	84 c0                	test   al,al
  5cd073:	74 2c                	je     5cd0a1
  5cd075:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5cd078:	48 98                	cdqe
  5cd07a:	8b 84 85 d0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x430]
  5cd081:	48 8b 95 e0 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x720]
  5cd088:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cd08f:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  5cd092:	b9 00 00 00 00       	mov    ecx,0x0
  5cd097:	89 c6                	mov    esi,eax
  5cd099:	48 89 df             	mov    rdi,rbx
  5cd09c:	e8 3f db 03 00       	call   60abe0
  5cd0a1:	83 45 80 01          	add    DWORD PTR [rbp-0x80],0x1
  5cd0a5:	83 7d 80 02          	cmp    DWORD PTR [rbp-0x80],0x2
  5cd0a9:	0f 9e c0             	setle  al
  5cd0ac:	84 c0                	test   al,al
  5cd0ae:	0f 85 23 ff ff ff    	jne    5ccfd7
  5cd0b4:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd0bb:	0f 84 ab 00 00 00    	je     5cd16c
  5cd0c1:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd0c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd0ce:	be fb 00 00 00       	mov    esi,0xfb
  5cd0d3:	48 89 c7             	mov    rdi,rax
  5cd0d6:	e8 5f 77 f0 ff       	call   4d483a
  5cd0db:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5cd0de:	c7 45 8c 00 00 00 00 	mov    DWORD PTR [rbp-0x74],0x0
  5cd0e5:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  5cd0e8:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  5cd0eb:	89 d1                	mov    ecx,edx
  5cd0ed:	29 c1                	sub    ecx,eax
  5cd0ef:	89 c8                	mov    eax,ecx
  5cd0f1:	89 85 90 fc ff ff    	mov    DWORD PTR [rbp-0x370],eax
  5cd0f7:	c7 85 94 fc ff ff 64 	mov    DWORD PTR [rbp-0x36c],0x64
  5cd0fe:	00 00 00 
  5cd101:	48 8d 95 90 fc ff ff 	lea    rdx,[rbp-0x370]
  5cd108:	48 8d 85 94 fc ff ff 	lea    rax,[rbp-0x36c]
  5cd10f:	48 89 d6             	mov    rsi,rdx
  5cd112:	48 89 c7             	mov    rdi,rax
  5cd115:	e8 51 b0 00 00       	call   5d816b
  5cd11a:	48 89 c2             	mov    rdx,rax
  5cd11d:	c7 85 98 fc ff ff 00 	mov    DWORD PTR [rbp-0x368],0x0
  5cd124:	00 00 00 
  5cd127:	48 8d 85 98 fc ff ff 	lea    rax,[rbp-0x368]
  5cd12e:	48 89 d6             	mov    rsi,rdx
  5cd131:	48 89 c7             	mov    rdi,rax
  5cd134:	e8 07 59 ed ff       	call   4a2a40
  5cd139:	8b 00                	mov    eax,DWORD PTR [rax]
  5cd13b:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5cd13e:	b8 64 00 00 00       	mov    eax,0x64
  5cd143:	2b 45 88             	sub    eax,DWORD PTR [rbp-0x78]
  5cd146:	89 c1                	mov    ecx,eax
  5cd148:	0f af 8d 00 fd ff ff 	imul   ecx,DWORD PTR [rbp-0x300]
  5cd14f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cd154:	89 c8                	mov    eax,ecx
  5cd156:	f7 ea                	imul   edx
  5cd158:	c1 fa 05             	sar    edx,0x5
  5cd15b:	89 c8                	mov    eax,ecx
  5cd15d:	c1 f8 1f             	sar    eax,0x1f
  5cd160:	89 d1                	mov    ecx,edx
  5cd162:	29 c1                	sub    ecx,eax
  5cd164:	89 c8                	mov    eax,ecx
  5cd166:	89 85 00 fd ff ff    	mov    DWORD PTR [rbp-0x300],eax
  5cd16c:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cd173:	0f 84 ab 00 00 00    	je     5cd224
  5cd179:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd180:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd186:	be fc 00 00 00       	mov    esi,0xfc
  5cd18b:	48 89 c7             	mov    rdi,rax
  5cd18e:	e8 a7 76 f0 ff       	call   4d483a
  5cd193:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  5cd196:	c7 45 94 00 00 00 00 	mov    DWORD PTR [rbp-0x6c],0x0
  5cd19d:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5cd1a0:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  5cd1a3:	89 d3                	mov    ebx,edx
  5cd1a5:	29 c3                	sub    ebx,eax
  5cd1a7:	89 d8                	mov    eax,ebx
  5cd1a9:	89 85 9c fc ff ff    	mov    DWORD PTR [rbp-0x364],eax
  5cd1af:	c7 85 a0 fc ff ff 64 	mov    DWORD PTR [rbp-0x360],0x64
  5cd1b6:	00 00 00 
  5cd1b9:	48 8d 95 9c fc ff ff 	lea    rdx,[rbp-0x364]
  5cd1c0:	48 8d 85 a0 fc ff ff 	lea    rax,[rbp-0x360]
  5cd1c7:	48 89 d6             	mov    rsi,rdx
  5cd1ca:	48 89 c7             	mov    rdi,rax
  5cd1cd:	e8 99 af 00 00       	call   5d816b
  5cd1d2:	48 89 c2             	mov    rdx,rax
  5cd1d5:	c7 85 a4 fc ff ff 00 	mov    DWORD PTR [rbp-0x35c],0x0
  5cd1dc:	00 00 00 
  5cd1df:	48 8d 85 a4 fc ff ff 	lea    rax,[rbp-0x35c]
  5cd1e6:	48 89 d6             	mov    rsi,rdx
  5cd1e9:	48 89 c7             	mov    rdi,rax
  5cd1ec:	e8 4f 58 ed ff       	call   4a2a40
  5cd1f1:	8b 00                	mov    eax,DWORD PTR [rax]
  5cd1f3:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  5cd1f6:	b8 64 00 00 00       	mov    eax,0x64
  5cd1fb:	2b 45 90             	sub    eax,DWORD PTR [rbp-0x70]
  5cd1fe:	89 c1                	mov    ecx,eax
  5cd200:	0f af 8d fc fc ff ff 	imul   ecx,DWORD PTR [rbp-0x304]
  5cd207:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cd20c:	89 c8                	mov    eax,ecx
  5cd20e:	f7 ea                	imul   edx
  5cd210:	c1 fa 05             	sar    edx,0x5
  5cd213:	89 c8                	mov    eax,ecx
  5cd215:	c1 f8 1f             	sar    eax,0x1f
  5cd218:	89 d1                	mov    ecx,edx
  5cd21a:	29 c1                	sub    ecx,eax
  5cd21c:	89 c8                	mov    eax,ecx
  5cd21e:	89 85 fc fc ff ff    	mov    DWORD PTR [rbp-0x304],eax
  5cd224:	83 85 0c fd ff ff 19 	add    DWORD PTR [rbp-0x2f4],0x19
  5cd22b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cd232:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd238:	be 04 01 00 00       	mov    esi,0x104
  5cd23d:	48 89 c7             	mov    rdi,rax
  5cd240:	e8 f5 75 f0 ff       	call   4d483a
  5cd245:	01 85 0c fd ff ff    	add    DWORD PTR [rbp-0x2f4],eax
  5cd24b:	83 bd 0c fd ff ff 00 	cmp    DWORD PTR [rbp-0x2f4],0x0
  5cd252:	0f 84 95 00 00 00    	je     5cd2ed
  5cd258:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
  5cd25f:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  5cd266:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  5cd269:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  5cd26c:	89 d3                	mov    ebx,edx
  5cd26e:	29 c3                	sub    ebx,eax
  5cd270:	89 d8                	mov    eax,ebx
  5cd272:	89 85 a8 fc ff ff    	mov    DWORD PTR [rbp-0x358],eax
  5cd278:	c7 85 ac fc ff ff 64 	mov    DWORD PTR [rbp-0x354],0x64
  5cd27f:	00 00 00 
  5cd282:	48 8d 95 a8 fc ff ff 	lea    rdx,[rbp-0x358]
  5cd289:	48 8d 85 ac fc ff ff 	lea    rax,[rbp-0x354]
  5cd290:	48 89 d6             	mov    rsi,rdx
  5cd293:	48 89 c7             	mov    rdi,rax
  5cd296:	e8 d0 ae 00 00       	call   5d816b
  5cd29b:	48 89 c2             	mov    rdx,rax
  5cd29e:	c7 85 b0 fc ff ff 00 	mov    DWORD PTR [rbp-0x350],0x0
  5cd2a5:	00 00 00 
  5cd2a8:	48 8d 85 b0 fc ff ff 	lea    rax,[rbp-0x350]
  5cd2af:	48 89 d6             	mov    rsi,rdx
  5cd2b2:	48 89 c7             	mov    rdi,rax
  5cd2b5:	e8 86 57 ed ff       	call   4a2a40
  5cd2ba:	8b 00                	mov    eax,DWORD PTR [rax]
  5cd2bc:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  5cd2bf:	b8 64 00 00 00       	mov    eax,0x64
  5cd2c4:	2b 45 98             	sub    eax,DWORD PTR [rbp-0x68]
  5cd2c7:	89 c1                	mov    ecx,eax
  5cd2c9:	0f af 8d 0c fd ff ff 	imul   ecx,DWORD PTR [rbp-0x2f4]
  5cd2d0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5cd2d5:	89 c8                	mov    eax,ecx
  5cd2d7:	f7 ea                	imul   edx
  5cd2d9:	c1 fa 05             	sar    edx,0x5
  5cd2dc:	89 c8                	mov    eax,ecx
  5cd2de:	c1 f8 1f             	sar    eax,0x1f
  5cd2e1:	89 d1                	mov    ecx,edx
  5cd2e3:	29 c1                	sub    ecx,eax
  5cd2e5:	89 c8                	mov    eax,ecx
  5cd2e7:	89 85 0c fd ff ff    	mov    DWORD PTR [rbp-0x2f4],eax
  5cd2ed:	8b 85 f0 fb ff ff    	mov    eax,DWORD PTR [rbp-0x410]
  5cd2f3:	85 c0                	test   eax,eax
  5cd2f5:	0f 84 e3 07 00 00    	je     5cdade
  5cd2fb:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd302:	48 05 d8 14 00 00    	add    rax,0x14d8
  5cd308:	be 01 00 00 00       	mov    esi,0x1
  5cd30d:	48 89 c7             	mov    rdi,rax
  5cd310:	e8 3b 9e 00 00       	call   5d7150
  5cd315:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5cd318:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  5cd31c:	0f 8e df 02 00 00    	jle    5cd601
  5cd322:	c6 45 a7 01          	mov    BYTE PTR [rbp-0x59],0x1
  5cd326:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd32d:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd333:	83 f8 07             	cmp    eax,0x7
  5cd336:	75 47                	jne    5cd37f
  5cd338:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd33f:	48 89 c7             	mov    rdi,rax
  5cd342:	e8 b1 a1 00 00       	call   5d74f8
  5cd347:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5cd34b:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5cd350:	75 04                	jne    5cd356
  5cd352:	c6 45 a7 00          	mov    BYTE PTR [rbp-0x59],0x0
  5cd356:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5cd35a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd35d:	48 83 c0 10          	add    rax,0x10
  5cd361:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd364:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5cd368:	be 04 00 00 00       	mov    esi,0x4
  5cd36d:	48 89 d7             	mov    rdi,rdx
  5cd370:	ff d0                	call   rax
  5cd372:	85 c0                	test   eax,eax
  5cd374:	0f 95 c0             	setne  al
  5cd377:	84 c0                	test   al,al
  5cd379:	74 04                	je     5cd37f
  5cd37b:	c6 45 a7 00          	mov    BYTE PTR [rbp-0x59],0x0
  5cd37f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd386:	48 05 d8 14 00 00    	add    rax,0x14d8
  5cd38c:	be 01 00 00 00       	mov    esi,0x1
  5cd391:	48 89 c7             	mov    rdi,rax
  5cd394:	e8 97 9d 00 00       	call   5d7130
  5cd399:	89 c2                	mov    edx,eax
  5cd39b:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  5cd39e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5cd3a4:	b9 00 00 00 00       	mov    ecx,0x0
  5cd3a9:	89 c6                	mov    esi,eax
  5cd3ab:	48 8b 05 6e 05 8c 01 	mov    rax,QWORD PTR [rip+0x18c056e]        # 1e8d920
  5cd3b2:	48 89 c7             	mov    rdi,rax
  5cd3b5:	e8 86 2d 0f 00       	call   6c0140
  5cd3ba:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5cd3be:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5cd3c3:	75 09                	jne    5cd3ce
  5cd3c5:	c6 45 a7 00          	mov    BYTE PTR [rbp-0x59],0x0
  5cd3c9:	e9 ad 00 00 00       	jmp    5cd47b
  5cd3ce:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd3d5:	48 8d 95 94 f9 ff ff 	lea    rdx,[rbp-0x66c]
  5cd3dc:	48 8d 8d 9c f9 ff ff 	lea    rcx,[rbp-0x664]
  5cd3e3:	48 89 ce             	mov    rsi,rcx
  5cd3e6:	48 89 c7             	mov    rdi,rax
  5cd3e9:	e8 9c 28 03 00       	call   5ffc8a
  5cd3ee:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cd3f5:	48 8d 95 90 f9 ff ff 	lea    rdx,[rbp-0x670]
  5cd3fc:	48 8d 8d 98 f9 ff ff 	lea    rcx,[rbp-0x668]
  5cd403:	48 89 ce             	mov    rsi,rcx
  5cd406:	48 89 c7             	mov    rdi,rax
  5cd409:	e8 7c 28 03 00       	call   5ffc8a
  5cd40e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5cd412:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd415:	48 83 c0 20          	add    rax,0x20
  5cd419:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  5cd41c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd423:	48 05 d8 14 00 00    	add    rax,0x14d8
  5cd429:	be 01 00 00 00       	mov    esi,0x1
  5cd42e:	48 89 c7             	mov    rdi,rax
  5cd431:	e8 fa 9c 00 00       	call   5d7130
  5cd436:	89 c2                	mov    edx,eax
  5cd438:	48 8b 8d f8 f8 ff ff 	mov    rcx,QWORD PTR [rbp-0x708]
  5cd43f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5cd443:	be 03 00 00 00       	mov    esi,0x3
  5cd448:	48 89 c7             	mov    rdi,rax
  5cd44b:	ff d3                	call   rbx
  5cd44d:	89 c3                	mov    ebx,eax
  5cd44f:	8b 8d 90 f9 ff ff    	mov    ecx,DWORD PTR [rbp-0x670]
  5cd455:	8b 95 98 f9 ff ff    	mov    edx,DWORD PTR [rbp-0x668]
  5cd45b:	8b b5 94 f9 ff ff    	mov    esi,DWORD PTR [rbp-0x66c]
  5cd461:	8b 85 9c f9 ff ff    	mov    eax,DWORD PTR [rbp-0x664]
  5cd467:	89 c7                	mov    edi,eax
  5cd469:	e8 aa 8c f3 ff       	call   506118
  5cd46e:	39 c3                	cmp    ebx,eax
  5cd470:	0f 9c c0             	setl   al
  5cd473:	84 c0                	test   al,al
  5cd475:	74 04                	je     5cd47b
  5cd477:	c6 45 a7 00          	mov    BYTE PTR [rbp-0x59],0x0
  5cd47b:	80 7d a7 00          	cmp    BYTE PTR [rbp-0x59],0x0
  5cd47f:	0f 84 7c 01 00 00    	je     5cd601
  5cd485:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd48c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd492:	be bf 00 00 00       	mov    esi,0xbf
  5cd497:	48 89 c7             	mov    rdi,rax
  5cd49a:	e8 9b 73 f0 ff       	call   4d483a
  5cd49f:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5cd4a2:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5cd4a5:	89 c7                	mov    edi,eax
  5cd4a7:	e8 54 75 f0 ff       	call   4d4a00
  5cd4ac:	85 c0                	test   eax,eax
  5cd4ae:	0f 95 c0             	setne  al
  5cd4b1:	84 c0                	test   al,al
  5cd4b3:	0f 84 48 01 00 00    	je     5cd601
  5cd4b9:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd4c0:	48 89 c7             	mov    rdi,rax
  5cd4c3:	e8 26 ca ee ff       	call   4b9eee
  5cd4c8:	85 c0                	test   eax,eax
  5cd4ca:	0f 95 c0             	setne  al
  5cd4cd:	84 c0                	test   al,al
  5cd4cf:	0f 84 b8 00 00 00    	je     5cd58d
  5cd4d5:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd4dc:	48 89 c7             	mov    rdi,rax
  5cd4df:	e8 b0 26 03 00       	call   5ffb94
  5cd4e4:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5cd4e8:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5cd4ed:	0f 84 ea 06 00 00    	je     5cdbdd
  5cd4f3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5cd4f7:	8b 98 20 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b20]
  5cd4fd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd504:	48 89 c7             	mov    rdi,rax
  5cd507:	e8 be c9 ee ff       	call   4b9eca
  5cd50c:	39 c3                	cmp    ebx,eax
  5cd50e:	0f 95 c0             	setne  al
  5cd511:	84 c0                	test   al,al
  5cd513:	0f 84 c7 06 00 00    	je     5cdbe0
  5cd519:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd520:	48 05 d8 14 00 00    	add    rax,0x14d8
  5cd526:	be 01 00 00 00       	mov    esi,0x1
  5cd52b:	48 89 c7             	mov    rdi,rax
  5cd52e:	e8 fd 9b 00 00       	call   5d7130
  5cd533:	c1 e0 18             	shl    eax,0x18
  5cd536:	89 c3                	mov    ebx,eax
  5cd538:	03 5d a0             	add    ebx,DWORD PTR [rbp-0x60]
  5cd53b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cd542:	48 89 c7             	mov    rdi,rax
  5cd545:	e8 80 c9 ee ff       	call   4b9eca
  5cd54a:	89 c2                	mov    edx,eax
  5cd54c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd553:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd55a:	00 
  5cd55b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd562:	41 89 d9             	mov    r9d,ebx
  5cd565:	41 89 d0             	mov    r8d,edx
  5cd568:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5cd56d:	ba 05 00 00 00       	mov    edx,0x5
  5cd572:	48 89 c6             	mov    rsi,rax
  5cd575:	48 8b 05 6c f4 8b 01 	mov    rax,QWORD PTR [rip+0x18bf46c]        # 1e8c9e8
  5cd57c:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cd583:	e8 d2 bd 07 00       	call   64935a
  5cd588:	e9 5d 06 00 00       	jmp    5cdbea
  5cd58d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd594:	48 05 d8 14 00 00    	add    rax,0x14d8
  5cd59a:	be 01 00 00 00       	mov    esi,0x1
  5cd59f:	48 89 c7             	mov    rdi,rax
  5cd5a2:	e8 89 9b 00 00       	call   5d7130
  5cd5a7:	c1 e0 18             	shl    eax,0x18
  5cd5aa:	89 c3                	mov    ebx,eax
  5cd5ac:	03 5d a0             	add    ebx,DWORD PTR [rbp-0x60]
  5cd5af:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cd5b6:	48 89 c7             	mov    rdi,rax
  5cd5b9:	e8 0c c9 ee ff       	call   4b9eca
  5cd5be:	89 c2                	mov    edx,eax
  5cd5c0:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd5c7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd5ce:	00 
  5cd5cf:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd5d6:	41 89 d9             	mov    r9d,ebx
  5cd5d9:	41 89 d0             	mov    r8d,edx
  5cd5dc:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5cd5e1:	ba 05 00 00 00       	mov    edx,0x5
  5cd5e6:	48 89 c6             	mov    rsi,rax
  5cd5e9:	48 8b 05 f8 f3 8b 01 	mov    rax,QWORD PTR [rip+0x18bf3f8]        # 1e8c9e8
  5cd5f0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5cd5f7:	e8 5e bd 07 00       	call   64935a
  5cd5fc:	e9 e9 05 00 00       	jmp    5cdbea
  5cd601:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd608:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd60e:	83 f8 07             	cmp    eax,0x7
  5cd611:	0f 85 08 02 00 00    	jne    5cd81f
  5cd617:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd61e:	48 89 c7             	mov    rdi,rax
  5cd621:	e8 d2 9e 00 00       	call   5d74f8
  5cd626:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5cd62a:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5cd62f:	0f 84 a2 02 00 00    	je     5cd8d7
  5cd635:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5cd639:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd63c:	48 83 c0 18          	add    rax,0x18
  5cd640:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd643:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cd64a:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5cd651:	0f be d2             	movsx  edx,dl
  5cd654:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5cd658:	be 02 00 00 00       	mov    esi,0x2
  5cd65d:	48 89 cf             	mov    rdi,rcx
  5cd660:	ff d0                	call   rax
  5cd662:	89 c3                	mov    ebx,eax
  5cd664:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd66b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd671:	be b7 00 00 00       	mov    esi,0xb7
  5cd676:	48 89 c7             	mov    rdi,rax
  5cd679:	e8 bc 71 f0 ff       	call   4d483a
  5cd67e:	29 c3                	sub    ebx,eax
  5cd680:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cd687:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cd68d:	be 03 01 00 00       	mov    esi,0x103
  5cd692:	48 89 c7             	mov    rdi,rax
  5cd695:	e8 a0 71 f0 ff       	call   4d483a
  5cd69a:	8d 04 03             	lea    eax,[rbx+rax*1]
  5cd69d:	03 85 18 fd ff ff    	add    eax,DWORD PTR [rbp-0x2e8]
  5cd6a3:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5cd6a6:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5cd6aa:	79 07                	jns    5cd6b3
  5cd6ac:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5cd6b3:	83 7d d4 64          	cmp    DWORD PTR [rbp-0x2c],0x64
  5cd6b7:	7e 07                	jle    5cd6c0
  5cd6b9:	c7 45 d4 64 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x64
  5cd6c0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5cd6c3:	89 c7                	mov    edi,eax
  5cd6c5:	e8 36 73 f0 ff       	call   4d4a00
  5cd6ca:	85 c0                	test   eax,eax
  5cd6cc:	0f 95 c0             	setne  al
  5cd6cf:	84 c0                	test   al,al
  5cd6d1:	74 46                	je     5cd719
  5cd6d3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd6da:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5cd6e1:	48 0f bf c0          	movsx  rax,ax
  5cd6e5:	48 89 c2             	mov    rdx,rax
  5cd6e8:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd6ef:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd6f6:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cd6fc:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd702:	b9 00 00 00 00       	mov    ecx,0x0
  5cd707:	be 08 00 00 00       	mov    esi,0x8
  5cd70c:	48 89 c7             	mov    rdi,rax
  5cd70f:	e8 9c da fd ff       	call   5ab1b0
  5cd714:	e9 be 01 00 00       	jmp    5cd8d7
  5cd719:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cd720:	74 21                	je     5cd743
  5cd722:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd729:	74 18                	je     5cd743
  5cd72b:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cd731:	89 c7                	mov    edi,eax
  5cd733:	e8 c8 72 f0 ff       	call   4d4a00
  5cd738:	85 c0                	test   eax,eax
  5cd73a:	74 07                	je     5cd743
  5cd73c:	b8 01 00 00 00       	mov    eax,0x1
  5cd741:	eb 05                	jmp    5cd748
  5cd743:	b8 00 00 00 00       	mov    eax,0x0
  5cd748:	84 c0                	test   al,al
  5cd74a:	74 53                	je     5cd79f
  5cd74c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd753:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd75a:	0f be d0             	movsx  edx,al
  5cd75d:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd763:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd76a:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd771:	00 
  5cd772:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd779:	00 
  5cd77a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd781:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd787:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd78d:	be 0a 00 00 00       	mov    esi,0xa
  5cd792:	48 89 c7             	mov    rdi,rax
  5cd795:	e8 b8 f2 fd ff       	call   5aca52
  5cd79a:	e9 38 01 00 00       	jmp    5cd8d7
  5cd79f:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd7a6:	74 18                	je     5cd7c0
  5cd7a8:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd7ae:	89 c7                	mov    edi,eax
  5cd7b0:	e8 4b 72 f0 ff       	call   4d4a00
  5cd7b5:	85 c0                	test   eax,eax
  5cd7b7:	74 07                	je     5cd7c0
  5cd7b9:	b8 01 00 00 00       	mov    eax,0x1
  5cd7be:	eb 05                	jmp    5cd7c5
  5cd7c0:	b8 00 00 00 00       	mov    eax,0x0
  5cd7c5:	84 c0                	test   al,al
  5cd7c7:	0f 84 16 04 00 00    	je     5cdbe3
  5cd7cd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd7d4:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd7db:	0f be d0             	movsx  edx,al
  5cd7de:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd7e5:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd7ec:	00 
  5cd7ed:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd7f4:	00 
  5cd7f5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd7fc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd802:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd808:	b9 12 00 00 00       	mov    ecx,0x12
  5cd80d:	be 0b 00 00 00       	mov    esi,0xb
  5cd812:	48 89 c7             	mov    rdi,rax
  5cd815:	e8 38 f2 fd ff       	call   5aca52
  5cd81a:	e9 b8 00 00 00       	jmp    5cd8d7
  5cd81f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd826:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd82c:	83 f8 15             	cmp    eax,0x15
  5cd82f:	0f 85 81 00 00 00    	jne    5cd8b6
  5cd835:	bf 21 00 00 00       	mov    edi,0x21
  5cd83a:	e8 c1 71 f0 ff       	call   4d4a00
  5cd83f:	85 c0                	test   eax,eax
  5cd841:	0f 95 c0             	setne  al
  5cd844:	84 c0                	test   al,al
  5cd846:	0f 84 9a 03 00 00    	je     5cdbe6
  5cd84c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd853:	48 89 c7             	mov    rdi,rax
  5cd856:	e8 39 23 03 00       	call   5ffb94
  5cd85b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5cd85f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5cd864:	74 71                	je     5cd8d7
  5cd866:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd86d:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd874:	0f be d0             	movsx  edx,al
  5cd877:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd87d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd884:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd88b:	00 
  5cd88c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd893:	00 
  5cd894:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd89b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd8a1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd8a7:	be 0a 00 00 00       	mov    esi,0xa
  5cd8ac:	48 89 c7             	mov    rdi,rax
  5cd8af:	e8 9e f1 fd ff       	call   5aca52
  5cd8b4:	eb 21                	jmp    5cd8d7
  5cd8b6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd8bd:	be 01 00 00 00       	mov    esi,0x1
  5cd8c2:	48 89 c7             	mov    rdi,rax
  5cd8c5:	e8 18 70 f0 ff       	call   4d48e2
  5cd8ca:	85 c0                	test   eax,eax
  5cd8cc:	0f 95 c0             	setne  al
  5cd8cf:	84 c0                	test   al,al
  5cd8d1:	0f 85 12 03 00 00    	jne    5cdbe9
  5cd8d7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd8de:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd8e4:	83 f8 02             	cmp    eax,0x2
  5cd8e7:	0f 84 fd 02 00 00    	je     5cdbea
  5cd8ed:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cd8f4:	74 21                	je     5cd917
  5cd8f6:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd8fd:	74 18                	je     5cd917
  5cd8ff:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cd905:	89 c7                	mov    edi,eax
  5cd907:	e8 f4 70 f0 ff       	call   4d4a00
  5cd90c:	85 c0                	test   eax,eax
  5cd90e:	74 07                	je     5cd917
  5cd910:	b8 01 00 00 00       	mov    eax,0x1
  5cd915:	eb 05                	jmp    5cd91c
  5cd917:	b8 00 00 00 00       	mov    eax,0x0
  5cd91c:	84 c0                	test   al,al
  5cd91e:	74 53                	je     5cd973
  5cd920:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd927:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd92e:	0f be d0             	movsx  edx,al
  5cd931:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd937:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd93e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd945:	00 
  5cd946:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd94d:	00 
  5cd94e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd955:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd95b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd961:	be 0a 00 00 00       	mov    esi,0xa
  5cd966:	48 89 c7             	mov    rdi,rax
  5cd969:	e8 e4 f0 fd ff       	call   5aca52
  5cd96e:	e9 77 02 00 00       	jmp    5cdbea
  5cd973:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd97a:	74 18                	je     5cd994
  5cd97c:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd982:	89 c7                	mov    edi,eax
  5cd984:	e8 77 70 f0 ff       	call   4d4a00
  5cd989:	85 c0                	test   eax,eax
  5cd98b:	74 07                	je     5cd994
  5cd98d:	b8 01 00 00 00       	mov    eax,0x1
  5cd992:	eb 05                	jmp    5cd999
  5cd994:	b8 00 00 00 00       	mov    eax,0x0
  5cd999:	84 c0                	test   al,al
  5cd99b:	74 52                	je     5cd9ef
  5cd99d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd9a4:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd9ab:	0f be d0             	movsx  edx,al
  5cd9ae:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd9b5:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd9bc:	00 
  5cd9bd:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd9c4:	00 
  5cd9c5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd9cc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd9d2:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd9d8:	b9 12 00 00 00       	mov    ecx,0x12
  5cd9dd:	be 0b 00 00 00       	mov    esi,0xb
  5cd9e2:	48 89 c7             	mov    rdi,rax
  5cd9e5:	e8 68 f0 fd ff       	call   5aca52
  5cd9ea:	e9 fb 01 00 00       	jmp    5cdbea
  5cd9ef:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5cd9f6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd9f9:	48 83 c0 10          	add    rax,0x10
  5cd9fd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cda00:	48 8b 95 e8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x718]
  5cda07:	be 0f 00 00 00       	mov    esi,0xf
  5cda0c:	48 89 d7             	mov    rdi,rdx
  5cda0f:	ff d0                	call   rax
  5cda11:	85 c0                	test   eax,eax
  5cda13:	74 57                	je     5cda6c
  5cda15:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cda1c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cda22:	be 04 01 00 00       	mov    esi,0x104
  5cda27:	48 89 c7             	mov    rdi,rax
  5cda2a:	e8 0b 6e f0 ff       	call   4d483a
  5cda2f:	83 c0 19             	add    eax,0x19
  5cda32:	89 c3                	mov    ebx,eax
  5cda34:	03 9d 1c fd ff ff    	add    ebx,DWORD PTR [rbp-0x2e4]
  5cda3a:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cda41:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cda47:	be c5 01 00 00       	mov    esi,0x1c5
  5cda4c:	48 89 c7             	mov    rdi,rax
  5cda4f:	e8 e6 6d f0 ff       	call   4d483a
  5cda54:	89 da                	mov    edx,ebx
  5cda56:	29 c2                	sub    edx,eax
  5cda58:	89 d0                	mov    eax,edx
  5cda5a:	89 c7                	mov    edi,eax
  5cda5c:	e8 9f 6f f0 ff       	call   4d4a00
  5cda61:	85 c0                	test   eax,eax
  5cda63:	74 07                	je     5cda6c
  5cda65:	b8 01 00 00 00       	mov    eax,0x1
  5cda6a:	eb 05                	jmp    5cda71
  5cda6c:	b8 00 00 00 00       	mov    eax,0x0
  5cda71:	84 c0                	test   al,al
  5cda73:	0f 84 71 01 00 00    	je     5cdbea
  5cda79:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cda80:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cda86:	be ba 00 00 00       	mov    esi,0xba
  5cda8b:	48 89 c7             	mov    rdi,rax
  5cda8e:	e8 a7 6d f0 ff       	call   4d483a
  5cda93:	8b 95 10 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2f0]
  5cda99:	29 c2                	sub    edx,eax
  5cda9b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdaa2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdaa9:	00 
  5cdaaa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdab1:	00 
  5cdab2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdab9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdabf:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdac5:	89 d1                	mov    ecx,edx
  5cdac7:	ba 00 00 00 00       	mov    edx,0x0
  5cdacc:	be 05 00 00 00       	mov    esi,0x5
  5cdad1:	48 89 c7             	mov    rdi,rax
  5cdad4:	e8 79 ef fd ff       	call   5aca52
  5cdad9:	e9 0c 01 00 00       	jmp    5cdbea
  5cdade:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cdae5:	74 21                	je     5cdb08
  5cdae7:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cdaee:	74 18                	je     5cdb08
  5cdaf0:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cdaf6:	89 c7                	mov    edi,eax
  5cdaf8:	e8 03 6f f0 ff       	call   4d4a00
  5cdafd:	85 c0                	test   eax,eax
  5cdaff:	74 07                	je     5cdb08
  5cdb01:	b8 01 00 00 00       	mov    eax,0x1
  5cdb06:	eb 05                	jmp    5cdb0d
  5cdb08:	b8 00 00 00 00       	mov    eax,0x0
  5cdb0d:	84 c0                	test   al,al
  5cdb0f:	74 53                	je     5cdb64
  5cdb11:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb18:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cdb1f:	0f be d0             	movsx  edx,al
  5cdb22:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cdb28:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb2f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdb36:	00 
  5cdb37:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdb3e:	00 
  5cdb3f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdb46:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdb4c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdb52:	be 0a 00 00 00       	mov    esi,0xa
  5cdb57:	48 89 c7             	mov    rdi,rax
  5cdb5a:	e8 f3 ee fd ff       	call   5aca52
  5cdb5f:	e9 86 00 00 00       	jmp    5cdbea
  5cdb64:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cdb6b:	74 18                	je     5cdb85
  5cdb6d:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cdb73:	89 c7                	mov    edi,eax
  5cdb75:	e8 86 6e f0 ff       	call   4d4a00
  5cdb7a:	85 c0                	test   eax,eax
  5cdb7c:	74 07                	je     5cdb85
  5cdb7e:	b8 01 00 00 00       	mov    eax,0x1
  5cdb83:	eb 05                	jmp    5cdb8a
  5cdb85:	b8 00 00 00 00       	mov    eax,0x0
  5cdb8a:	84 c0                	test   al,al
  5cdb8c:	74 5c                	je     5cdbea
  5cdb8e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb95:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cdb9c:	0f be d0             	movsx  edx,al
  5cdb9f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdba6:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdbad:	00 
  5cdbae:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdbb5:	00 
  5cdbb6:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdbbd:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdbc3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdbc9:	b9 12 00 00 00       	mov    ecx,0x12
  5cdbce:	be 0b 00 00 00       	mov    esi,0xb
  5cdbd3:	48 89 c7             	mov    rdi,rax
  5cdbd6:	e8 77 ee fd ff       	call   5aca52
  5cdbdb:	eb 0d                	jmp    5cdbea
  5cdbdd:	90                   	nop
  5cdbde:	eb 0a                	jmp    5cdbea
  5cdbe0:	90                   	nop
  5cdbe1:	eb 07                	jmp    5cdbea
  5cdbe3:	90                   	nop
  5cdbe4:	eb 04                	jmp    5cdbea
  5cdbe6:	90                   	nop
  5cdbe7:	eb 01                	jmp    5cdbea
  5cdbe9:	90                   	nop
  5cdbea:	48 81 c4 88 07 00 00 	add    rsp,0x788
  5cdbf1:	5b                   	pop    rbx
  5cdbf2:	41 5c                	pop    r12
  5cdbf4:	41 5d                	pop    r13
  5cdbf6:	c9                   	leave
  5cdbf7:	c3                   	ret
