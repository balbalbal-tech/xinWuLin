
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a40fa:
  6a40fa:	55                   	push   rbp
  6a40fb:	48 89 e5             	mov    rbp,rsp
  6a40fe:	53                   	push   rbx
  6a40ff:	48 83 ec 68          	sub    rsp,0x68
  6a4103:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6a4107:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6a410a:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  6a410d:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  6a4110:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  6a4114:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  6a4118:	48 8b 05 a9 a3 7e 01 	mov    rax,QWORD PTR [rip+0x17ea3a9]        # 1e8e4c8
  6a411f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a4126:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  6a4129:	89 d6                	mov    esi,edx
  6a412b:	48 89 c7             	mov    rdi,rax
  6a412e:	e8 fb 72 e1 ff       	call   4bb42e
  6a4133:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a4137:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a413b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a413e:	48 83 c0 20          	add    rax,0x20
  6a4142:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4145:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  6a4149:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  6a414c:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  6a4150:	be 3f 00 00 00       	mov    esi,0x3f
  6a4155:	48 89 df             	mov    rdi,rbx
  6a4158:	ff d0                	call   rax
  6a415a:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6a415d:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6a4160:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  6a4164:	48 63 d0             	movsxd rdx,eax
  6a4167:	48 89 d0             	mov    rax,rdx
  6a416a:	48 c1 e0 02          	shl    rax,0x2
  6a416e:	48 01 d0             	add    rax,rdx
  6a4171:	48 01 c0             	add    rax,rax
  6a4174:	48 01 d0             	add    rax,rdx
  6a4177:	48 c1 e0 05          	shl    rax,0x5
  6a417b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a417f:	48 05 98 01 00 00    	add    rax,0x198
  6a4185:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a4188:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6a418b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6a4192:	e9 9f 00 00 00       	jmp    6a4236
  6a4197:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a419a:	89 c3                	mov    ebx,eax
  6a419c:	0f af 5d ec          	imul   ebx,DWORD PTR [rbp-0x14]
  6a41a0:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6a41a3:	be 40 00 00 00       	mov    esi,0x40
  6a41a8:	89 c7                	mov    edi,eax
  6a41aa:	e8 cf 36 f3 ff       	call   5d787e
  6a41af:	0f af c3             	imul   eax,ebx
  6a41b2:	c1 f8 0a             	sar    eax,0xa
  6a41b5:	03 45 c4             	add    eax,DWORD PTR [rbp-0x3c]
  6a41b8:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6a41bb:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6a41be:	89 c3                	mov    ebx,eax
  6a41c0:	0f af 5d ec          	imul   ebx,DWORD PTR [rbp-0x14]
  6a41c4:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6a41c7:	be 40 00 00 00       	mov    esi,0x40
  6a41cc:	89 c7                	mov    edi,eax
  6a41ce:	e8 81 36 f3 ff       	call   5d7854
  6a41d3:	0f af c3             	imul   eax,ebx
  6a41d6:	c1 f8 0a             	sar    eax,0xa
  6a41d9:	03 45 c0             	add    eax,DWORD PTR [rbp-0x40]
  6a41dc:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6a41df:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6a41e3:	78 49                	js     6a422e
  6a41e5:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  6a41e9:	78 46                	js     6a4231
  6a41eb:	44 8b 45 b4          	mov    r8d,DWORD PTR [rbp-0x4c]
  6a41ef:	8b 7d b8             	mov    edi,DWORD PTR [rbp-0x48]
  6a41f2:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  6a41f5:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  6a41f8:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  6a41fb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6a41ff:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  6a4202:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6a4206:	8b 75 18             	mov    esi,DWORD PTR [rbp+0x18]
  6a4209:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  6a420d:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  6a4210:	89 34 24             	mov    DWORD PTR [rsp],esi
  6a4213:	45 89 c1             	mov    r9d,r8d
  6a4216:	41 89 f8             	mov    r8d,edi
  6a4219:	89 de                	mov    esi,ebx
  6a421b:	48 89 c7             	mov    rdi,rax
  6a421e:	e8 6f 08 00 00       	call   6a4a92
  6a4223:	85 c0                	test   eax,eax
  6a4225:	0f 9e c0             	setle  al
  6a4228:	84 c0                	test   al,al
  6a422a:	75 1d                	jne    6a4249
  6a422c:	eb 04                	jmp    6a4232
  6a422e:	90                   	nop
  6a422f:	eb 01                	jmp    6a4232
  6a4231:	90                   	nop
  6a4232:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6a4236:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6a4239:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  6a423c:	0f 9c c0             	setl   al
  6a423f:	84 c0                	test   al,al
  6a4241:	0f 85 50 ff ff ff    	jne    6a4197
  6a4247:	eb 01                	jmp    6a424a
  6a4249:	90                   	nop
  6a424a:	48 83 c4 68          	add    rsp,0x68
  6a424e:	5b                   	pop    rbx
  6a424f:	c9                   	leave
  6a4250:	c3                   	ret
