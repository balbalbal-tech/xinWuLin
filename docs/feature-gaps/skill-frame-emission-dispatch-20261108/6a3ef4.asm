  6a3ef4:	55                   	push   rbp
  6a3ef5:	48 89 e5             	mov    rbp,rsp
  6a3ef8:	53                   	push   rbx
  6a3ef9:	48 83 ec 78          	sub    rsp,0x78
  6a3efd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6a3f01:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6a3f04:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  6a3f07:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  6a3f0a:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  6a3f0e:	44 89 4d a4          	mov    DWORD PTR [rbp-0x5c],r9d
  6a3f12:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  6a3f15:	88 45 a0             	mov    BYTE PTR [rbp-0x60],al
  6a3f18:	48 8b 05 a9 a5 7e 01 	mov    rax,QWORD PTR [rip+0x17ea5a9]        # 1e8e4c8
  6a3f1f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a3f26:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  6a3f29:	89 d6                	mov    esi,edx
  6a3f2b:	48 89 c7             	mov    rdi,rax
  6a3f2e:	e8 fb 74 e1 ff       	call   4bb42e
  6a3f33:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6a3f37:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a3f3b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a3f3e:	48 83 c0 20          	add    rax,0x20
  6a3f42:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a3f45:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  6a3f49:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  6a3f4c:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  6a3f50:	be 3f 00 00 00       	mov    esi,0x3f
  6a3f55:	48 89 df             	mov    rdi,rbx
  6a3f58:	ff d0                	call   rax
  6a3f5a:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  6a3f5d:	80 7d a0 00          	cmp    BYTE PTR [rbp-0x60],0x0
  6a3f61:	74 07                	je     6a3f6a
  6a3f63:	b8 20 00 00 00       	mov    eax,0x20
  6a3f68:	eb 2b                	jmp    6a3f95
  6a3f6a:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  6a3f6d:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  6a3f71:	48 63 d0             	movsxd rdx,eax
  6a3f74:	48 89 d0             	mov    rax,rdx
  6a3f77:	48 c1 e0 02          	shl    rax,0x2
  6a3f7b:	48 01 d0             	add    rax,rdx
  6a3f7e:	48 01 c0             	add    rax,rax
  6a3f81:	48 01 d0             	add    rax,rdx
  6a3f84:	48 c1 e0 05          	shl    rax,0x5
  6a3f88:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a3f8c:	48 05 98 01 00 00    	add    rax,0x198
  6a3f92:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a3f95:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6a3f98:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  6a3f9b:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  6a3f9f:	48 63 d0             	movsxd rdx,eax
  6a3fa2:	48 89 d0             	mov    rax,rdx
  6a3fa5:	48 c1 e0 02          	shl    rax,0x2
  6a3fa9:	48 01 d0             	add    rax,rdx
  6a3fac:	48 01 c0             	add    rax,rax
  6a3faf:	48 01 d0             	add    rax,rdx
  6a3fb2:	48 c1 e0 05          	shl    rax,0x5
  6a3fb6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a3fba:	48 05 9c 01 00 00    	add    rax,0x19c
  6a3fc0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a3fc3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6a3fc6:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6a3fca:	75 15                	jne    6a3fe1
  6a3fcc:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6a3fcf:	83 c0 10             	add    eax,0x10
  6a3fd2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6a3fd5:	83 7d dc 3f          	cmp    DWORD PTR [rbp-0x24],0x3f
  6a3fd9:	7e 0c                	jle    6a3fe7
  6a3fdb:	83 6d dc 40          	sub    DWORD PTR [rbp-0x24],0x40
  6a3fdf:	eb 06                	jmp    6a3fe7
  6a3fe1:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6a3fe4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6a3fe7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6a3fea:	89 c2                	mov    edx,eax
  6a3fec:	f7 da                	neg    edx
  6a3fee:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6a3ff1:	89 c1                	mov    ecx,eax
  6a3ff3:	c1 e9 1f             	shr    ecx,0x1f
  6a3ff6:	8d 04 01             	lea    eax,[rcx+rax*1]
  6a3ff9:	d1 f8                	sar    eax,1
  6a3ffb:	0f af c2             	imul   eax,edx
  6a3ffe:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6a4001:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6a4008:	e9 d1 00 00 00       	jmp    6a40de
  6a400d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6a4010:	be 40 00 00 00       	mov    esi,0x40
  6a4015:	89 c7                	mov    edi,eax
  6a4017:	e8 62 38 f3 ff       	call   5d787e
  6a401c:	0f af 45 e8          	imul   eax,DWORD PTR [rbp-0x18]
  6a4020:	c1 f8 0a             	sar    eax,0xa
  6a4023:	03 45 b4             	add    eax,DWORD PTR [rbp-0x4c]
  6a4026:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6a4029:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6a402c:	be 40 00 00 00       	mov    esi,0x40
  6a4031:	89 c7                	mov    edi,eax
  6a4033:	e8 1c 38 f3 ff       	call   5d7854
  6a4038:	0f af 45 e8          	imul   eax,DWORD PTR [rbp-0x18]
  6a403c:	c1 f8 0a             	sar    eax,0xa
  6a403f:	03 45 b0             	add    eax,DWORD PTR [rbp-0x50]
  6a4042:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6a4045:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  6a4049:	0f 88 87 00 00 00    	js     6a40d6
  6a404f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6a4053:	0f 88 80 00 00 00    	js     6a40d9
  6a4059:	80 7d a0 00          	cmp    BYTE PTR [rbp-0x60],0x0
  6a405d:	74 2e                	je     6a408d
  6a405f:	8b 7d a4             	mov    edi,DWORD PTR [rbp-0x5c]
  6a4062:	8b 75 a8             	mov    esi,DWORD PTR [rbp-0x58]
  6a4065:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  6a4068:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6a406b:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  6a406e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a4072:	41 89 f9             	mov    r9d,edi
  6a4075:	41 89 f0             	mov    r8d,esi
  6a4078:	89 de                	mov    esi,ebx
  6a407a:	48 89 c7             	mov    rdi,rax
  6a407d:	e8 0e 15 00 00       	call   6a5590
  6a4082:	85 c0                	test   eax,eax
  6a4084:	0f 9e c0             	setle  al
  6a4087:	84 c0                	test   al,al
  6a4089:	74 43                	je     6a40ce
  6a408b:	eb 65                	jmp    6a40f2
  6a408d:	44 8b 45 a4          	mov    r8d,DWORD PTR [rbp-0x5c]
  6a4091:	8b 7d a8             	mov    edi,DWORD PTR [rbp-0x58]
  6a4094:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  6a4097:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6a409a:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  6a409d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6a40a1:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  6a40a4:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6a40a8:	8b 75 18             	mov    esi,DWORD PTR [rbp+0x18]
  6a40ab:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a40af:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  6a40b2:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a40b5:	45 89 c1             	mov    r9d,r8d
  6a40b8:	41 89 f8             	mov    r8d,edi
  6a40bb:	89 de                	mov    esi,ebx
  6a40bd:	48 89 c7             	mov    rdi,rax
  6a40c0:	e8 cd 09 00 00       	call   6a4a92
  6a40c5:	85 c0                	test   eax,eax
  6a40c7:	0f 9e c0             	setle  al
  6a40ca:	84 c0                	test   al,al
  6a40cc:	75 23                	jne    6a40f1
  6a40ce:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6a40d1:	01 45 e8             	add    DWORD PTR [rbp-0x18],eax
  6a40d4:	eb 04                	jmp    6a40da
  6a40d6:	90                   	nop
  6a40d7:	eb 01                	jmp    6a40da
  6a40d9:	90                   	nop
  6a40da:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6a40de:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6a40e1:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6a40e4:	0f 9c c0             	setl   al
  6a40e7:	84 c0                	test   al,al
  6a40e9:	0f 85 1e ff ff ff    	jne    6a400d
  6a40ef:	eb 01                	jmp    6a40f2
  6a40f1:	90                   	nop
  6a40f2:	48 83 c4 78          	add    rsp,0x78
  6a40f6:	5b                   	pop    rbx
  6a40f7:	c9                   	leave
  6a40f8:	c3                   	ret
