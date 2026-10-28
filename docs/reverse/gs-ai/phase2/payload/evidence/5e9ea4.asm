
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e9ea4:
  5e9ea4:	55                   	push   rbp
  5e9ea5:	48 89 e5             	mov    rbp,rsp
  5e9ea8:	53                   	push   rbx
  5e9ea9:	48 83 ec 58          	sub    rsp,0x58
  5e9ead:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5e9eb1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5e9eb4:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5e9eb7:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5e9eba:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  5e9ebe:	44 89 4d a4          	mov    DWORD PTR [rbp-0x5c],r9d
  5e9ec2:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9ec5:	89 c6                	mov    esi,eax
  5e9ec7:	c1 fe 0a             	sar    esi,0xa
  5e9eca:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9ecd:	89 c3                	mov    ebx,eax
  5e9ecf:	c1 fb 0a             	sar    ebx,0xa
  5e9ed2:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  5e9ed5:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5e9ed8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9edc:	41 b9 10 00 00 00    	mov    r9d,0x10
  5e9ee2:	41 89 c8             	mov    r8d,ecx
  5e9ee5:	89 d1                	mov    ecx,edx
  5e9ee7:	89 f2                	mov    edx,esi
  5e9ee9:	89 de                	mov    esi,ebx
  5e9eeb:	48 89 c7             	mov    rdi,rax
  5e9eee:	e8 fd 06 00 00       	call   5ea5f0
  5e9ef3:	85 c0                	test   eax,eax
  5e9ef5:	0f 94 c0             	sete   al
  5e9ef8:	84 c0                	test   al,al
  5e9efa:	74 2b                	je     5e9f27
  5e9efc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f00:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5e9f07:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f0b:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f12:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f16:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5e9f1d:	b8 00 00 00 00       	mov    eax,0x0
  5e9f22:	e9 94 06 00 00       	jmp    5ea5bb
  5e9f27:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e9f2a:	89 c6                	mov    esi,eax
  5e9f2c:	c1 fe 0a             	sar    esi,0xa
  5e9f2f:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5e9f32:	89 c3                	mov    ebx,eax
  5e9f34:	c1 fb 0a             	sar    ebx,0xa
  5e9f37:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5e9f3a:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5e9f3d:	89 d1                	mov    ecx,edx
  5e9f3f:	89 c2                	mov    edx,eax
  5e9f41:	89 df                	mov    edi,ebx
  5e9f43:	e8 39 ce f2 ff       	call   516d81
  5e9f48:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5e9f4b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f4e:	be 40 00 00 00       	mov    esi,0x40
  5e9f53:	89 c7                	mov    edi,eax
  5e9f55:	e8 24 d9 fe ff       	call   5d787e
  5e9f5a:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f5e:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5e9f61:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5e9f64:	be 40 00 00 00       	mov    esi,0x40
  5e9f69:	89 c7                	mov    edi,eax
  5e9f6b:	e8 e4 d8 fe ff       	call   5d7854
  5e9f70:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5e9f74:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5e9f77:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5e9f7a:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5e9f7d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f81:	89 ce                	mov    esi,ecx
  5e9f83:	48 89 c7             	mov    rdi,rax
  5e9f86:	e8 c7 06 00 00       	call   5ea652
  5e9f8b:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5e9f8e:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5e9f92:	75 1e                	jne    5e9fb2
  5e9f94:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9f98:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5e9f9f:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5e9fa3:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5e9fa6:	89 10                	mov    DWORD PTR [rax],edx
  5e9fa8:	b8 01 00 00 00       	mov    eax,0x1
  5e9fad:	e9 09 06 00 00       	jmp    5ea5bb
  5e9fb2:	81 7d d8 ff 00 00 00 	cmp    DWORD PTR [rbp-0x28],0xff
  5e9fb9:	75 0a                	jne    5e9fc5
  5e9fbb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5e9fc0:	e9 f6 05 00 00       	jmp    5ea5bb
  5e9fc5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9fc9:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  5e9fcc:	85 c0                	test   eax,eax
  5e9fce:	0f 85 19 03 00 00    	jne    5ea2ed
  5e9fd4:	48 8b 05 8d 3f 8a 01 	mov    rax,QWORD PTR [rip+0x18a3f8d]        # 1e8df68
  5e9fdb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5e9fde:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5e9fe2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5e9fe5:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5e9fe8:	48 98                	cdqe
  5e9fea:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5e9ff1:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  5e9ff5:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5e9ff8:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  5e9ffb:	89 c6                	mov    esi,eax
  5e9ffd:	48 89 cf             	mov    rdi,rcx
  5ea000:	e8 99 fc 0e 00       	call   6d9c9e
  5ea005:	0f b6 c0             	movzx  eax,al
  5ea008:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ea00b:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5ea00f:	74 3c                	je     5ea04d
  5ea011:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ea014:	89 c6                	mov    esi,eax
  5ea016:	c1 fe 0a             	sar    esi,0xa
  5ea019:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ea01c:	89 c3                	mov    ebx,eax
  5ea01e:	c1 fb 0a             	sar    ebx,0xa
  5ea021:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  5ea024:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5ea027:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea02b:	41 b9 40 00 00 00    	mov    r9d,0x40
  5ea031:	41 89 c8             	mov    r8d,ecx
  5ea034:	89 d1                	mov    ecx,edx
  5ea036:	89 f2                	mov    edx,esi
  5ea038:	89 de                	mov    esi,ebx
  5ea03a:	48 89 c7             	mov    rdi,rax
  5ea03d:	e8 ae 05 00 00       	call   5ea5f0
  5ea042:	85 c0                	test   eax,eax
  5ea044:	75 07                	jne    5ea04d
  5ea046:	b8 01 00 00 00       	mov    eax,0x1
  5ea04b:	eb 05                	jmp    5ea052
  5ea04d:	b8 00 00 00 00       	mov    eax,0x0
  5ea052:	84 c0                	test   al,al
  5ea054:	74 15                	je     5ea06b
  5ea056:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea05a:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5ea061:	b8 00 00 00 00       	mov    eax,0x0
  5ea066:	e9 50 05 00 00       	jmp    5ea5bb
  5ea06b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea06f:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ea072:	8d 50 01             	lea    edx,[rax+0x1]
  5ea075:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea079:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  5ea07c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea080:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ea083:	83 f8 01             	cmp    eax,0x1
  5ea086:	7e 15                	jle    5ea09d
  5ea088:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea08c:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  5ea093:	b8 00 00 00 00       	mov    eax,0x0
  5ea098:	e9 1e 05 00 00       	jmp    5ea5bb
  5ea09d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea0a0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea0a4:	89 d6                	mov    esi,edx
  5ea0a6:	48 89 c7             	mov    rdi,rax
  5ea0a9:	e8 14 05 00 00       	call   5ea5c2
  5ea0ae:	83 c0 08             	add    eax,0x8
  5ea0b1:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ea0b4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ea0b7:	89 c2                	mov    edx,eax
  5ea0b9:	83 e2 07             	and    edx,0x7
  5ea0bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea0c0:	89 d6                	mov    esi,edx
  5ea0c2:	48 89 c7             	mov    rdi,rax
  5ea0c5:	e8 12 05 00 00       	call   5ea5dc
  5ea0ca:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea0cd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea0d0:	be 40 00 00 00       	mov    esi,0x40
  5ea0d5:	89 c7                	mov    edi,eax
  5ea0d7:	e8 a2 d7 fe ff       	call   5d787e
  5ea0dc:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea0e0:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea0e3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea0e6:	be 40 00 00 00       	mov    esi,0x40
  5ea0eb:	89 c7                	mov    edi,eax
  5ea0ed:	e8 62 d7 fe ff       	call   5d7854
  5ea0f2:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea0f6:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea0f9:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea0fc:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea0ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea103:	89 ce                	mov    esi,ecx
  5ea105:	48 89 c7             	mov    rdi,rax
  5ea108:	e8 45 05 00 00       	call   5ea652
  5ea10d:	85 c0                	test   eax,eax
  5ea10f:	0f 94 c0             	sete   al
  5ea112:	84 c0                	test   al,al
  5ea114:	74 73                	je     5ea189
  5ea116:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea11a:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea121:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea125:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea12c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea12f:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea132:	7d 11                	jge    5ea145
  5ea134:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea137:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea13a:	89 d1                	mov    ecx,edx
  5ea13c:	29 c1                	sub    ecx,eax
  5ea13e:	89 c8                	mov    eax,ecx
  5ea140:	83 f8 04             	cmp    eax,0x4
  5ea143:	7e 19                	jle    5ea15e
  5ea145:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea148:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea14b:	7e 1e                	jle    5ea16b
  5ea14d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea150:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea153:	89 d1                	mov    ecx,edx
  5ea155:	29 c1                	sub    ecx,eax
  5ea157:	89 c8                	mov    eax,ecx
  5ea159:	83 f8 3b             	cmp    eax,0x3b
  5ea15c:	7e 0d                	jle    5ea16b
  5ea15e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea162:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  5ea169:	eb 0b                	jmp    5ea176
  5ea16b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea16f:	c7 40 18 01 00 00 00 	mov    DWORD PTR [rax+0x18],0x1
  5ea176:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea17a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea17d:	89 10                	mov    DWORD PTR [rax],edx
  5ea17f:	b8 01 00 00 00       	mov    eax,0x1
  5ea184:	e9 32 04 00 00       	jmp    5ea5bb
  5ea189:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea190:	e9 3f 01 00 00       	jmp    5ea2d4
  5ea195:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea198:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ea19b:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ea19e:	89 c2                	mov    edx,eax
  5ea1a0:	83 e2 07             	and    edx,0x7
  5ea1a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea1a7:	89 d6                	mov    esi,edx
  5ea1a9:	48 89 c7             	mov    rdi,rax
  5ea1ac:	e8 2b 04 00 00       	call   5ea5dc
  5ea1b1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea1b4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea1b7:	be 40 00 00 00       	mov    esi,0x40
  5ea1bc:	89 c7                	mov    edi,eax
  5ea1be:	e8 bb d6 fe ff       	call   5d787e
  5ea1c3:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea1c7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea1ca:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea1cd:	be 40 00 00 00       	mov    esi,0x40
  5ea1d2:	89 c7                	mov    edi,eax
  5ea1d4:	e8 7b d6 fe ff       	call   5d7854
  5ea1d9:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea1dd:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea1e0:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea1e3:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea1e6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea1ea:	89 ce                	mov    esi,ecx
  5ea1ec:	48 89 c7             	mov    rdi,rax
  5ea1ef:	e8 5e 04 00 00       	call   5ea652
  5ea1f4:	85 c0                	test   eax,eax
  5ea1f6:	0f 94 c0             	sete   al
  5ea1f9:	84 c0                	test   al,al
  5ea1fb:	74 34                	je     5ea231
  5ea1fd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea201:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea208:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea20c:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea213:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea217:	c7 40 18 01 00 00 00 	mov    DWORD PTR [rax+0x18],0x1
  5ea21e:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea222:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea225:	89 10                	mov    DWORD PTR [rax],edx
  5ea227:	b8 01 00 00 00       	mov    eax,0x1
  5ea22c:	e9 8a 03 00 00       	jmp    5ea5bb
  5ea231:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea234:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5ea237:	89 d1                	mov    ecx,edx
  5ea239:	29 c1                	sub    ecx,eax
  5ea23b:	89 c8                	mov    eax,ecx
  5ea23d:	89 c2                	mov    edx,eax
  5ea23f:	83 e2 07             	and    edx,0x7
  5ea242:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea246:	89 d6                	mov    esi,edx
  5ea248:	48 89 c7             	mov    rdi,rax
  5ea24b:	e8 8c 03 00 00       	call   5ea5dc
  5ea250:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea253:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea256:	be 40 00 00 00       	mov    esi,0x40
  5ea25b:	89 c7                	mov    edi,eax
  5ea25d:	e8 1c d6 fe ff       	call   5d787e
  5ea262:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea266:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea269:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  5ea26c:	be 40 00 00 00       	mov    esi,0x40
  5ea271:	89 c7                	mov    edi,eax
  5ea273:	e8 dc d5 fe ff       	call   5d7854
  5ea278:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea27c:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea27f:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea282:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea285:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea289:	89 ce                	mov    esi,ecx
  5ea28b:	48 89 c7             	mov    rdi,rax
  5ea28e:	e8 bf 03 00 00       	call   5ea652
  5ea293:	85 c0                	test   eax,eax
  5ea295:	0f 94 c0             	sete   al
  5ea298:	84 c0                	test   al,al
  5ea29a:	74 34                	je     5ea2d0
  5ea29c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2a0:	c7 40 14 01 00 00 00 	mov    DWORD PTR [rax+0x14],0x1
  5ea2a7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2ab:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea2b2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2b6:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  5ea2bd:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea2c1:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ea2c4:	89 10                	mov    DWORD PTR [rax],edx
  5ea2c6:	b8 01 00 00 00       	mov    eax,0x1
  5ea2cb:	e9 eb 02 00 00       	jmp    5ea5bb
  5ea2d0:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea2d4:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea2d8:	0f 9e c0             	setle  al
  5ea2db:	84 c0                	test   al,al
  5ea2dd:	0f 85 b2 fe ff ff    	jne    5ea195
  5ea2e3:	b8 00 00 00 00       	mov    eax,0x0
  5ea2e8:	e9 ce 02 00 00       	jmp    5ea5bb
  5ea2ed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2f1:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ea2f4:	83 f8 59             	cmp    eax,0x59
  5ea2f7:	7e 15                	jle    5ea30e
  5ea2f9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea2fd:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea304:	b8 00 00 00 00       	mov    eax,0x0
  5ea309:	e9 ad 02 00 00       	jmp    5ea5bb
  5ea30e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea312:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ea315:	8d 50 01             	lea    edx,[rax+0x1]
  5ea318:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea31c:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5ea31f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5ea322:	be 40 00 00 00       	mov    esi,0x40
  5ea327:	89 c7                	mov    edi,eax
  5ea329:	e8 50 d5 fe ff       	call   5d787e
  5ea32e:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea332:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea335:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5ea338:	be 40 00 00 00       	mov    esi,0x40
  5ea33d:	89 c7                	mov    edi,eax
  5ea33f:	e8 10 d5 fe ff       	call   5d7854
  5ea344:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea348:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea34b:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea34e:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea351:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea355:	89 ce                	mov    esi,ecx
  5ea357:	48 89 c7             	mov    rdi,rax
  5ea35a:	e8 f3 02 00 00       	call   5ea652
  5ea35f:	85 c0                	test   eax,eax
  5ea361:	0f 94 c0             	sete   al
  5ea364:	84 c0                	test   al,al
  5ea366:	74 13                	je     5ea37b
  5ea368:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea36c:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5ea36f:	89 10                	mov    DWORD PTR [rax],edx
  5ea371:	b8 01 00 00 00       	mov    eax,0x1
  5ea376:	e9 40 02 00 00       	jmp    5ea5bb
  5ea37b:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea37e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea382:	89 d6                	mov    esi,edx
  5ea384:	48 89 c7             	mov    rdi,rax
  5ea387:	e8 36 02 00 00       	call   5ea5c2
  5ea38c:	83 c0 08             	add    eax,0x8
  5ea38f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5ea392:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea396:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  5ea399:	83 f8 01             	cmp    eax,0x1
  5ea39c:	0f 85 0f 01 00 00    	jne    5ea4b1
  5ea3a2:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5ea3a5:	89 c2                	mov    edx,eax
  5ea3a7:	83 e2 07             	and    edx,0x7
  5ea3aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea3ae:	89 d6                	mov    esi,edx
  5ea3b0:	48 89 c7             	mov    rdi,rax
  5ea3b3:	e8 24 02 00 00       	call   5ea5dc
  5ea3b8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea3bb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3be:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea3c1:	7d 11                	jge    5ea3d4
  5ea3c3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3c6:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea3c9:	89 d1                	mov    ecx,edx
  5ea3cb:	29 c1                	sub    ecx,eax
  5ea3cd:	89 c8                	mov    eax,ecx
  5ea3cf:	83 f8 04             	cmp    eax,0x4
  5ea3d2:	7e 19                	jle    5ea3ed
  5ea3d4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea3d7:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea3da:	7e 1e                	jle    5ea3fa
  5ea3dc:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea3df:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea3e2:	89 d1                	mov    ecx,edx
  5ea3e4:	29 c1                	sub    ecx,eax
  5ea3e6:	89 c8                	mov    eax,ecx
  5ea3e8:	83 f8 3b             	cmp    eax,0x3b
  5ea3eb:	7e 0d                	jle    5ea3fa
  5ea3ed:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea3f4:	90                   	nop
  5ea3f5:	e9 88 00 00 00       	jmp    5ea482
  5ea3fa:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5ea401:	eb 7f                	jmp    5ea482
  5ea403:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea406:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ea409:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ea40c:	89 c2                	mov    edx,eax
  5ea40e:	83 e2 07             	and    edx,0x7
  5ea411:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea415:	89 d6                	mov    esi,edx
  5ea417:	48 89 c7             	mov    rdi,rax
  5ea41a:	e8 bd 01 00 00       	call   5ea5dc
  5ea41f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea422:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea425:	be 40 00 00 00       	mov    esi,0x40
  5ea42a:	89 c7                	mov    edi,eax
  5ea42c:	e8 4d d4 fe ff       	call   5d787e
  5ea431:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea435:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea438:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea43b:	be 40 00 00 00       	mov    esi,0x40
  5ea440:	89 c7                	mov    edi,eax
  5ea442:	e8 0d d4 fe ff       	call   5d7854
  5ea447:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea44b:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea44e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea451:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea454:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea458:	89 ce                	mov    esi,ecx
  5ea45a:	48 89 c7             	mov    rdi,rax
  5ea45d:	e8 f0 01 00 00       	call   5ea652
  5ea462:	85 c0                	test   eax,eax
  5ea464:	0f 94 c0             	sete   al
  5ea467:	84 c0                	test   al,al
  5ea469:	74 13                	je     5ea47e
  5ea46b:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea46f:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea472:	89 10                	mov    DWORD PTR [rax],edx
  5ea474:	b8 01 00 00 00       	mov    eax,0x1
  5ea479:	e9 3d 01 00 00       	jmp    5ea5bb
  5ea47e:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea482:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea486:	0f 9e c0             	setle  al
  5ea489:	84 c0                	test   al,al
  5ea48b:	0f 85 72 ff ff ff    	jne    5ea403
  5ea491:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea495:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea49c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea4a0:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea4a7:	b8 00 00 00 00       	mov    eax,0x0
  5ea4ac:	e9 0a 01 00 00       	jmp    5ea5bb
  5ea4b1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5ea4b4:	89 c2                	mov    edx,eax
  5ea4b6:	83 e2 07             	and    edx,0x7
  5ea4b9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea4bd:	89 d6                	mov    esi,edx
  5ea4bf:	48 89 c7             	mov    rdi,rax
  5ea4c2:	e8 15 01 00 00       	call   5ea5dc
  5ea4c7:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea4ca:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4cd:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea4d0:	7d 11                	jge    5ea4e3
  5ea4d2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4d5:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ea4d8:	89 d1                	mov    ecx,edx
  5ea4da:	29 c1                	sub    ecx,eax
  5ea4dc:	89 c8                	mov    eax,ecx
  5ea4de:	83 f8 04             	cmp    eax,0x4
  5ea4e1:	7e 19                	jle    5ea4fc
  5ea4e3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea4e6:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5ea4e9:	7e 1e                	jle    5ea509
  5ea4eb:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ea4ee:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea4f1:	89 d1                	mov    ecx,edx
  5ea4f3:	29 c1                	sub    ecx,eax
  5ea4f5:	89 c8                	mov    eax,ecx
  5ea4f7:	83 f8 3b             	cmp    eax,0x3b
  5ea4fa:	7e 0d                	jle    5ea509
  5ea4fc:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5ea503:	90                   	nop
  5ea504:	e9 88 00 00 00       	jmp    5ea591
  5ea509:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  5ea510:	eb 7f                	jmp    5ea591
  5ea512:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5ea515:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5ea518:	89 d1                	mov    ecx,edx
  5ea51a:	29 c1                	sub    ecx,eax
  5ea51c:	89 c8                	mov    eax,ecx
  5ea51e:	89 c2                	mov    edx,eax
  5ea520:	83 e2 07             	and    edx,0x7
  5ea523:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea527:	89 d6                	mov    esi,edx
  5ea529:	48 89 c7             	mov    rdi,rax
  5ea52c:	e8 ab 00 00 00       	call   5ea5dc
  5ea531:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ea534:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea537:	be 40 00 00 00       	mov    esi,0x40
  5ea53c:	89 c7                	mov    edi,eax
  5ea53e:	e8 3b d3 fe ff       	call   5d787e
  5ea543:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea547:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ea54a:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ea54d:	be 40 00 00 00       	mov    esi,0x40
  5ea552:	89 c7                	mov    edi,eax
  5ea554:	e8 fb d2 fe ff       	call   5d7854
  5ea559:	0f af 45 10          	imul   eax,DWORD PTR [rbp+0x10]
  5ea55d:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea560:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea563:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  5ea566:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea56a:	89 ce                	mov    esi,ecx
  5ea56c:	48 89 c7             	mov    rdi,rax
  5ea56f:	e8 de 00 00 00       	call   5ea652
  5ea574:	85 c0                	test   eax,eax
  5ea576:	0f 94 c0             	sete   al
  5ea579:	84 c0                	test   al,al
  5ea57b:	74 10                	je     5ea58d
  5ea57d:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  5ea581:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ea584:	89 10                	mov    DWORD PTR [rax],edx
  5ea586:	b8 01 00 00 00       	mov    eax,0x1
  5ea58b:	eb 2e                	jmp    5ea5bb
  5ea58d:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5ea591:	83 7d dc 03          	cmp    DWORD PTR [rbp-0x24],0x3
  5ea595:	0f 9e c0             	setle  al
  5ea598:	84 c0                	test   al,al
  5ea59a:	0f 85 72 ff ff ff    	jne    5ea512
  5ea5a0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea5a4:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  5ea5ab:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea5af:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  5ea5b6:	b8 00 00 00 00       	mov    eax,0x0
  5ea5bb:	48 83 c4 58          	add    rsp,0x58
  5ea5bf:	5b                   	pop    rbx
  5ea5c0:	c9                   	leave
  5ea5c1:	c3                   	ret
