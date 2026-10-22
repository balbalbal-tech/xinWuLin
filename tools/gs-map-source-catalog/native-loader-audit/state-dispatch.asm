
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005aaec6:
  5aaec6:	55                   	push   rbp
  5aaec7:	48 89 e5             	mov    rbp,rsp
  5aaeca:	53                   	push   rbx
  5aaecb:	48 83 ec 48          	sub    rsp,0x48
  5aaecf:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5aaed3:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5aaed6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaeda:	be 1b 00 00 00       	mov    esi,0x1b
  5aaedf:	48 89 c7             	mov    rdi,rax
  5aaee2:	e8 1f 9a f2 ff       	call   4d4906
  5aaee7:	85 c0                	test   eax,eax
  5aaee9:	0f 95 c0             	setne  al
  5aaeec:	84 c0                	test   al,al
  5aaeee:	74 4c                	je     5aaf3c
  5aaef0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaef4:	be 00 00 00 00       	mov    esi,0x0
  5aaef9:	48 89 c7             	mov    rdi,rax
  5aaefc:	e8 03 44 02 00       	call   5cf304
  5aaf01:	85 c0                	test   eax,eax
  5aaf03:	0f 95 c0             	setne  al
  5aaf06:	84 c0                	test   al,al
  5aaf08:	0f 84 99 02 00 00    	je     5ab1a7
  5aaf0e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaf12:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  5aaf19:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aaf1f:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aaf25:	b9 00 00 00 00       	mov    ecx,0x0
  5aaf2a:	ba 00 00 00 00       	mov    edx,0x0
  5aaf2f:	be 00 00 00 00       	mov    esi,0x0
  5aaf34:	48 89 c7             	mov    rdi,rax
  5aaf37:	e8 20 3d 02 00       	call   5cec5c
  5aaf3c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaf40:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aaf46:	83 f8 07             	cmp    eax,0x7
  5aaf49:	75 54                	jne    5aaf9f
  5aaf4b:	83 7d d4 07          	cmp    DWORD PTR [rbp-0x2c],0x7
  5aaf4f:	74 4e                	je     5aaf9f
  5aaf51:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaf55:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5aaf58:	89 90 40 01 00 00    	mov    DWORD PTR [rax+0x140],edx
  5aaf5e:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5aaf61:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaf65:	48 63 d2             	movsxd rdx,edx
  5aaf68:	48 89 d1             	mov    rcx,rdx
  5aaf6b:	48 c1 e1 04          	shl    rcx,0x4
  5aaf6f:	48 8d 15 4a 76 67 01 	lea    rdx,[rip+0x167764a]        # 1c225c0
  5aaf76:	48 8b 1c 11          	mov    rbx,QWORD PTR [rcx+rdx*1]
  5aaf7a:	48 89 98 48 01 00 00 	mov    QWORD PTR [rax+0x148],rbx
  5aaf81:	48 8b 54 11 08       	mov    rdx,QWORD PTR [rcx+rdx*1+0x8]
  5aaf86:	48 89 90 50 01 00 00 	mov    QWORD PTR [rax+0x150],rdx
  5aaf8d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaf91:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aaf97:	48 89 c7             	mov    rdi,rax
  5aaf9a:	e8 df eb 05 00       	call   609b7e
  5aaf9f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafa3:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aafa9:	83 f8 15             	cmp    eax,0x15
  5aafac:	0f 85 15 01 00 00    	jne    5ab0c7
  5aafb2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafb6:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5aafbc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafc0:	8b 80 24 13 00 00    	mov    eax,DWORD PTR [rax+0x1324]
  5aafc6:	39 c2                	cmp    edx,eax
  5aafc8:	74 18                	je     5aafe2
  5aafca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafce:	8b 90 f8 12 00 00    	mov    edx,DWORD PTR [rax+0x12f8]
  5aafd4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafd8:	8b 80 28 13 00 00    	mov    eax,DWORD PTR [rax+0x1328]
  5aafde:	39 c2                	cmp    edx,eax
  5aafe0:	75 38                	jne    5ab01a
  5aafe2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aafe6:	8b 90 fc 12 00 00    	mov    edx,DWORD PTR [rax+0x12fc]
  5aafec:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5aaff0:	8b 80 2c 13 00 00    	mov    eax,DWORD PTR [rax+0x132c]
  5aaff6:	39 c2                	cmp    edx,eax
  5aaff8:	0f 85 c9 00 00 00    	jne    5ab0c7
  5aaffe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab002:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5ab008:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab00c:	8b 80 24 13 00 00    	mov    eax,DWORD PTR [rax+0x1324]
  5ab012:	39 c2                	cmp    edx,eax
  5ab014:	0f 85 ad 00 00 00    	jne    5ab0c7
  5ab01a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab01e:	48 89 c7             	mov    rdi,rax
  5ab021:	e8 6e 4b 05 00       	call   5ffb94
  5ab026:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5ab02a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab02e:	8b 80 24 13 00 00    	mov    eax,DWORD PTR [rax+0x1324]
  5ab034:	25 ff 00 00 00       	and    eax,0xff
  5ab039:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5ab03c:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5ab041:	0f 84 80 00 00 00    	je     5ab0c7
  5ab047:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  5ab04b:	75 7a                	jne    5ab0c7
  5ab04d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab051:	8b 80 2c 13 00 00    	mov    eax,DWORD PTR [rax+0x132c]
  5ab057:	85 c0                	test   eax,eax
  5ab059:	7e 6c                	jle    5ab0c7
  5ab05b:	48 8d 3d 5e c5 dd 00 	lea    rdi,[rip+0xddc55e]        # 13875c0
  5ab062:	e8 a4 b7 9a 00       	call   f5680b
  5ab067:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ab06a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab06e:	8b 80 28 13 00 00    	mov    eax,DWORD PTR [rax+0x1328]
  5ab074:	0f b6 d8             	movzx  ebx,al
  5ab077:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab07b:	8b 80 28 13 00 00    	mov    eax,DWORD PTR [rax+0x1328]
  5ab081:	89 c1                	mov    ecx,eax
  5ab083:	c1 f9 08             	sar    ecx,0x8
  5ab086:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5ab08a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ab08d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5ab094:	00 
  5ab095:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5ab099:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  5ab09c:	4c 8d 0d 44 c5 dd 00 	lea    r9,[rip+0xddc544]        # 13875e7
  5ab0a3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ab0a9:	48 8d 0d 3b c5 dd 00 	lea    rcx,[rip+0xddc53b]        # 13875eb
  5ab0b0:	48 89 c6             	mov    rsi,rax
  5ab0b3:	48 8b 05 2e 19 8e 01 	mov    rax,QWORD PTR [rip+0x18e192e]        # 1e8c9e8
  5ab0ba:	48 89 c7             	mov    rdi,rax
  5ab0bd:	b8 00 00 00 00       	mov    eax,0x0
  5ab0c2:	e8 73 71 f0 ff       	call   4b223a
  5ab0c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab0cb:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ab0ce:	89 90 40 01 00 00    	mov    DWORD PTR [rax+0x140],edx
  5ab0d4:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ab0d7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab0db:	48 63 d2             	movsxd rdx,edx
  5ab0de:	48 89 d1             	mov    rcx,rdx
  5ab0e1:	48 c1 e1 04          	shl    rcx,0x4
  5ab0e5:	48 8d 15 d4 74 67 01 	lea    rdx,[rip+0x16774d4]        # 1c225c0
  5ab0ec:	48 8b 1c 11          	mov    rbx,QWORD PTR [rcx+rdx*1]
  5ab0f0:	48 89 98 48 01 00 00 	mov    QWORD PTR [rax+0x148],rbx
  5ab0f7:	48 8b 54 11 08       	mov    rdx,QWORD PTR [rcx+rdx*1+0x8]
  5ab0fc:	48 89 90 50 01 00 00 	mov    QWORD PTR [rax+0x150],rdx
  5ab103:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab107:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab10d:	be c2 00 00 00       	mov    esi,0xc2
  5ab112:	48 89 c7             	mov    rdi,rax
  5ab115:	e8 20 97 f2 ff       	call   4d483a
  5ab11a:	83 e0 01             	and    eax,0x1
  5ab11d:	84 c0                	test   al,al
  5ab11f:	74 38                	je     5ab159
  5ab121:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab125:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ab12b:	83 f8 07             	cmp    eax,0x7
  5ab12e:	75 22                	jne    5ab152
  5ab130:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab134:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ab13b:	98                   	cwde
  5ab13c:	89 c6                	mov    esi,eax
  5ab13e:	48 8b 05 db 27 8e 01 	mov    rax,QWORD PTR [rip+0x18e27db]        # 1e8d920
  5ab145:	48 89 c7             	mov    rdi,rax
  5ab148:	e8 03 c1 02 00       	call   5d7250
  5ab14d:	83 f8 0d             	cmp    eax,0xd
  5ab150:	74 07                	je     5ab159
  5ab152:	b8 01 00 00 00       	mov    eax,0x1
  5ab157:	eb 05                	jmp    5ab15e
  5ab159:	b8 00 00 00 00       	mov    eax,0x0
  5ab15e:	84 c0                	test   al,al
  5ab160:	74 38                	je     5ab19a
  5ab162:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab166:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab16c:	be c2 00 00 00       	mov    esi,0xc2
  5ab171:	48 89 c7             	mov    rdi,rax
  5ab174:	e8 c1 96 f2 ff       	call   4d483a
  5ab179:	89 c2                	mov    edx,eax
  5ab17b:	83 e2 fe             	and    edx,0xfffffffe
  5ab17e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab182:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ab188:	b9 00 00 00 00       	mov    ecx,0x0
  5ab18d:	be c2 00 00 00       	mov    esi,0xc2
  5ab192:	48 89 c7             	mov    rdi,rax
  5ab195:	e8 46 fa 05 00       	call   60abe0
  5ab19a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ab19e:	c6 80 58 01 00 00 01 	mov    BYTE PTR [rax+0x158],0x1
  5ab1a5:	eb 01                	jmp    5ab1a8
  5ab1a7:	90                   	nop
  5ab1a8:	48 83 c4 48          	add    rsp,0x48
  5ab1ac:	5b                   	pop    rbx
  5ab1ad:	c9                   	leave
  5ab1ae:	c3                   	ret
  5ab1af:	90                   	nop
