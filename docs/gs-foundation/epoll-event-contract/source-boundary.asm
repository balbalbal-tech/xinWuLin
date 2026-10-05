Static-only selected disassembly. Nearest-export labels are objdump annotations, not recovered function names. No original instruction was executed.


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ab9ce <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d92>:
  4ab9ce:	55                   	push   rbp
  4ab9cf:	48 89 e5             	mov    rbp,rsp
  4ab9d2:	53                   	push   rbx
  4ab9d3:	48 83 ec 58          	sub    rsp,0x58
  4ab9d7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ab9db:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ab9de:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ab9e2:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4ab9e6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4ab9ed:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4ab9f4:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4ab9fb:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4aba02:	00 
  4aba03:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aba07:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4aba0a:	83 f8 ff             	cmp    eax,0xffffffff
  4aba0d:	0f 84 25 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba13:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  4aba17:	0f 8e 1b 01 00 00    	jle    4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba1d:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4aba22:	0f 84 10 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba28:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4aba2d:	0f 84 05 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba33:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba37:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba39:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aba3c:	0f 8f f6 00 00 00    	jg     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba42:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba46:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba48:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aba4b:	0f 84 e0 00 00 00    	je     4abb31 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5ef5>
  4aba51:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba55:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba57:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4aba5a:	89 d1                	mov    ecx,edx
  4aba5c:	29 c1                	sub    ecx,eax
  4aba5e:	89 c8                	mov    eax,ecx
  4aba60:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4aba63:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4aba6a:	00 
  4aba6b:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4aba72:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4aba75:	48 98                	cdqe
  4aba77:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4aba7b:	48 8d 4a 28          	lea    rcx,[rdx+0x28]
  4aba7f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4aba83:	48 89 14 24          	mov    QWORD PTR [rsp],rdx
  4aba87:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4aba8a:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  4aba8e:	48 89 c6             	mov    rsi,rax
  4aba91:	48 89 cf             	mov    rdi,rcx
  4aba94:	e8 49 06 00 00       	call   4ac0e2 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x64a6>
  4aba99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aba9d:	48 83 c0 28          	add    rax,0x28
  4abaa1:	be 00 00 00 00       	mov    esi,0x0
  4abaa6:	48 89 c7             	mov    rdi,rax
  4abaa9:	e8 d0 06 00 00       	call   4ac17e <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6542>
  4abaae:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4abab2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4abab6:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4abab9:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4ababc:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  4abac0:	b9 00 00 00 00       	mov    ecx,0x0
  4abac5:	48 89 de             	mov    rsi,rbx
  4abac8:	89 c7                	mov    edi,eax
  4abaca:	e8 29 fc f9 ff       	call   44b6f8 <epoll_wait@plt>
  4abacf:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4abad2:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4abad6:	78 60                	js     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4abad8:	eb 48                	jmp    4abb22 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5ee6>
  4abada:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abade:	8b 00                	mov    eax,DWORD PTR [rax]
  4abae0:	48 98                	cdqe
  4abae2:	48 c1 e0 04          	shl    rax,0x4
  4abae6:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4abaea:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4abaee:	8b 12                	mov    edx,DWORD PTR [rdx]
  4abaf0:	89 10                	mov    DWORD PTR [rax],edx
  4abaf2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abaf6:	8b 00                	mov    eax,DWORD PTR [rax]
  4abaf8:	48 98                	cdqe
  4abafa:	48 c1 e0 04          	shl    rax,0x4
  4abafe:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4abb02:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4abb06:	48 8b 52 04          	mov    rdx,QWORD PTR [rdx+0x4]
  4abb0a:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4abb0e:	48 83 45 e8 0c       	add    QWORD PTR [rbp-0x18],0xc
  4abb13:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abb17:	8b 00                	mov    eax,DWORD PTR [rax]
  4abb19:	8d 50 01             	lea    edx,[rax+0x1]
  4abb1c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abb20:	89 10                	mov    DWORD PTR [rax],edx
  4abb22:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4abb26:	0f 95 c0             	setne  al
  4abb29:	83 6d e0 01          	sub    DWORD PTR [rbp-0x20],0x1
  4abb2d:	84 c0                	test   al,al
  4abb2f:	75 a9                	jne    4abada <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5e9e>
  4abb31:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  4abb38:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4abb3b:	48 83 c4 58          	add    rsp,0x58
  4abb3f:	5b                   	pop    rbx
  4abb40:	c9                   	leave
  4abb41:	c3                   	ret
  4abb42:	55                   	push   rbp
  4abb43:	48 89 e5             	mov    rbp,rsp
  4abb46:	53                   	push   rbx
  4abb47:	48 83 ec 38          	sub    rsp,0x38
  4abb4b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4abb4f:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4abb52:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4abb56:	48 89 4d c0          	mov    QWORD PTR [rbp-0x40],rcx
  4abb5a:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4abb61:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4abb68:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4abb6c:	7e 63                	jle    4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb6e:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4abb73:	74 5c                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb75:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  4abb7a:	74 55                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb7c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4abb80:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4abb86:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4abb8a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4abb8e:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  4abb91:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4abb95:	89 de                	mov    esi,ebx
  4abb97:	48 89 c7             	mov    rdi,rax
  4abb9a:	e8 eb fb ff ff       	call   4ab78a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5b4e>
  4abb9f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4abba2:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4abba6:	74 29                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abba8:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4abbac:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4abbb0:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  4abbb3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4abbb7:	89 de                	mov    esi,ebx
  4abbb9:	48 89 c7             	mov    rdi,rax
  4abbbc:	e8 0d fe ff ff       	call   4ab9ce <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d92>
  4abbc1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4abbc4:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4abbc8:	74 07                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abbca:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  4abbd1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4abbd4:	48 83 c4 38          	add    rsp,0x38
  4abbd8:	5b                   	pop    rbx
  4abbd9:	c9                   	leave
  4abbda:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac0be <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6482>:
  4ac0be:	55                   	push   rbp
  4ac0bf:	48 89 e5             	mov    rbp,rsp
  4ac0c2:	48 83 ec 10          	sub    rsp,0x10
  4ac0c6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac0ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac0ce:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4ac0d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac0d5:	48 89 d6             	mov    rsi,rdx
  4ac0d8:	48 89 c7             	mov    rdi,rax
  4ac0db:	e8 c8 00 00 00       	call   4ac1a8 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x656c>
  4ac0e0:	c9                   	leave
  4ac0e1:	c3                   	ret
  4ac0e2:	55                   	push   rbp
  4ac0e3:	48 89 e5             	mov    rbp,rsp
  4ac0e6:	41 54                	push   r12
  4ac0e8:	53                   	push   rbx
  4ac0e9:	48 83 ec 10          	sub    rsp,0x10
  4ac0ed:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ac0f1:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ac0f5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac0f9:	48 89 c7             	mov    rdi,rax
  4ac0fc:	e8 eb 00 00 00       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4ac101:	48 3b 45 e0          	cmp    rax,QWORD PTR [rbp-0x20]
  4ac105:	0f 97 c0             	seta   al
  4ac108:	84 c0                	test   al,al
  4ac10a:	74 2d                	je     4ac139 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x64fd>
  4ac10c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac110:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4ac113:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4ac117:	48 89 d0             	mov    rax,rdx
  4ac11a:	48 01 c0             	add    rax,rax
  4ac11d:	48 01 d0             	add    rax,rdx
  4ac120:	48 c1 e0 02          	shl    rax,0x2
  4ac124:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  4ac128:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac12c:	48 89 d6             	mov    rsi,rdx
  4ac12f:	48 89 c7             	mov    rdi,rax
  4ac132:	e8 71 00 00 00       	call   4ac1a8 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x656c>
  4ac137:	eb 3b                	jmp    4ac174 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6538>
  4ac139:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac13d:	48 89 c7             	mov    rdi,rax
  4ac140:	e8 a7 00 00 00       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4ac145:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4ac149:	49 89 d4             	mov    r12,rdx
  4ac14c:	49 29 c4             	sub    r12,rax
  4ac14f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac153:	48 89 c7             	mov    rdi,rax
  4ac156:	e8 cb 00 00 00       	call   4ac226 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65ea>
  4ac15b:	48 89 c3             	mov    rbx,rax
  4ac15e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ac162:	48 8d 4d 10          	lea    rcx,[rbp+0x10]
  4ac166:	4c 89 e2             	mov    rdx,r12
  4ac169:	48 89 de             	mov    rsi,rbx
  4ac16c:	48 89 c7             	mov    rdi,rax
  4ac16f:	e8 dc 00 00 00       	call   4ac250 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6614>
  4ac174:	48 83 c4 10          	add    rsp,0x10
  4ac178:	5b                   	pop    rbx
  4ac179:	41 5c                	pop    r12
  4ac17b:	c9                   	leave
  4ac17c:	c3                   	ret
  4ac17d:	90                   	nop
  4ac17e:	55                   	push   rbp
  4ac17f:	48 89 e5             	mov    rbp,rsp
  4ac182:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac186:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4ac18a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac18e:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4ac191:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4ac195:	48 89 d0             	mov    rax,rdx
  4ac198:	48 01 c0             	add    rax,rax
  4ac19b:	48 01 d0             	add    rax,rdx
  4ac19e:	48 c1 e0 02          	shl    rax,0x2
  4ac1a2:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4ac1a6:	c9                   	leave
  4ac1a7:	c3                   	ret
  4ac1a8:	55                   	push   rbp
  4ac1a9:	48 89 e5             	mov    rbp,rsp
  4ac1ac:	48 83 ec 10          	sub    rsp,0x10
  4ac1b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac1b4:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4ac1b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac1bc:	48 89 c7             	mov    rdi,rax
  4ac1bf:	e8 5c 29 fe ff       	call   48eb20 <_ZN6KMutexD1Ev@@Base+0x33414>
  4ac1c4:	48 89 c2             	mov    rdx,rax
  4ac1c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac1cb:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4ac1cf:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4ac1d3:	48 89 ce             	mov    rsi,rcx
  4ac1d6:	48 89 c7             	mov    rdi,rax
  4ac1d9:	e8 50 29 fe ff       	call   48eb2e <_ZN6KMutexD1Ev@@Base+0x33422>
  4ac1de:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac1e2:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4ac1e6:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4ac1ea:	c9                   	leave
  4ac1eb:	c3                   	ret
  4ac1ec:	55                   	push   rbp
  4ac1ed:	48 89 e5             	mov    rbp,rsp
  4ac1f0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac1f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac1f8:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4ac1fc:	48 89 c2             	mov    rdx,rax
  4ac1ff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac203:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ac206:	48 89 d1             	mov    rcx,rdx
  4ac209:	48 29 c1             	sub    rcx,rax
  4ac20c:	48 89 c8             	mov    rax,rcx
  4ac20f:	48 89 c2             	mov    rdx,rax
  4ac212:	48 c1 fa 02          	sar    rdx,0x2
  4ac216:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  4ac21d:	aa aa aa 
  4ac220:	48 0f af c2          	imul   rax,rdx
  4ac224:	c9                   	leave
  4ac225:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac2d4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6698>:
  4ac2d4:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  4ac2db:	00 
  4ac2dc:	0f 84 b5 05 00 00    	je     4ac897 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6c5b>
  4ac2e2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac2e9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4ac2ed:	48 89 c2             	mov    rdx,rax
  4ac2f0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac2f7:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4ac2fb:	48 89 d1             	mov    rcx,rdx
  4ac2fe:	48 29 c1             	sub    rcx,rax
  4ac301:	48 89 c8             	mov    rax,rcx
  4ac304:	48 89 c2             	mov    rdx,rax
  4ac307:	48 c1 fa 02          	sar    rdx,0x2
  4ac30b:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  4ac312:	aa aa aa 
  4ac315:	48 0f af c2          	imul   rax,rdx
  4ac319:	48 3b 85 68 ff ff ff 	cmp    rax,QWORD PTR [rbp-0x98]
  4ac320:	0f 82 85 02 00 00    	jb     4ac5ab <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x696f>


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac4a0 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6864>:
  4ac4a0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac4a7:	48 89 c7             	mov    rdi,rax
  4ac4aa:	e8 71 26 fe ff       	call   48eb20 <_ZN6KMutexD1Ev@@Base+0x33414>
  4ac4af:	48 89 c1             	mov    rcx,rax
  4ac4b2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ac4b6:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  4ac4bd:	48 89 d3             	mov    rbx,rdx
  4ac4c0:	48 29 c3             	sub    rbx,rax
  4ac4c3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac4ca:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4ac4ce:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  4ac4d2:	48 89 de             	mov    rsi,rbx
  4ac4d5:	48 89 c7             	mov    rdi,rax
  4ac4d8:	e8 f5 04 00 00       	call   4ac9d2 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6d96>
  4ac4dd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac4e4:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4ac4e8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ac4ec:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  4ac4f3:	48 29 c2             	sub    rdx,rax
  4ac4f6:	48 89 d0             	mov    rax,rdx
  4ac4f9:	48 01 c0             	add    rax,rax
  4ac4fc:	48 01 d0             	add    rax,rdx
  4ac4ff:	48 c1 e0 02          	shl    rax,0x2
  4ac503:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  4ac507:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac50e:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac5ab <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x696f>:
  4ac5ab:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  4ac5b2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac5b9:	48 8d 15 f9 0e eb 00 	lea    rdx,[rip+0xeb0ef9]        # 135d4b9 <IID_IKG_Buffer_ReSize@@Base+0x6d9>
  4ac5c0:	48 89 ce             	mov    rsi,rcx
  4ac5c3:	48 89 c7             	mov    rdi,rax
  4ac5c6:	e8 39 04 00 00       	call   4aca04 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6dc8>
  4ac5cb:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4ac5cf:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac5d6:	48 89 c7             	mov    rdi,rax
  4ac5d9:	e8 f0 04 00 00       	call   4acace <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6e92>
  4ac5de:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  4ac5e2:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  4ac5e6:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  4ac5ed:	48 89 d6             	mov    rsi,rdx
  4ac5f0:	48 89 c7             	mov    rdi,rax
  4ac5f3:	e8 ad 02 00 00       	call   4ac8a5 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6c69>
  4ac5f8:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4ac5fc:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac603:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4ac607:	48 89 d6             	mov    rsi,rdx
  4ac60a:	48 89 c7             	mov    rdi,rax
  4ac60d:	e8 e2 04 00 00       	call   4acaf4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6eb8>
  4ac612:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ac616:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ac61a:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ac61e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac625:	48 89 c7             	mov    rdi,rax
  4ac628:	e8 f3 24 fe ff       	call   48eb20 <_ZN6KMutexD1Ev@@Base+0x33414>
  4ac62d:	48 89 c1             	mov    rcx,rax
  4ac630:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4ac634:	48 89 d0             	mov    rax,rdx
  4ac637:	48 01 c0             	add    rax,rax
  4ac63a:	48 01 d0             	add    rax,rdx
  4ac63d:	48 c1 e0 02          	shl    rax,0x2
  4ac641:	48 03 45 d0          	add    rax,QWORD PTR [rbp-0x30]
  4ac645:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  4ac64c:	48 8b 9d 68 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x98]
  4ac653:	48 89 de             	mov    rsi,rbx
  4ac656:	48 89 c7             	mov    rdi,rax
  4ac659:	e8 74 03 00 00       	call   4ac9d2 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6d96>
  4ac65e:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ac665:	00 


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac707 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6acb>:
  4ac707:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac70e:	48 89 c7             	mov    rdi,rax
  4ac711:	e8 0a 24 fe ff       	call   48eb20 <_ZN6KMutexD1Ev@@Base+0x33414>
  4ac716:	48 89 c2             	mov    rdx,rax
  4ac719:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac720:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  4ac724:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac72b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ac72e:	48 89 ce             	mov    rsi,rcx
  4ac731:	48 89 c7             	mov    rdi,rax
  4ac734:	e8 f5 23 fe ff       	call   48eb2e <_ZN6KMutexD1Ev@@Base+0x33422>
  4ac739:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac740:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4ac744:	48 89 c2             	mov    rdx,rax
  4ac747:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac74e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ac751:	48 89 d1             	mov    rcx,rdx
  4ac754:	48 29 c1             	sub    rcx,rax
  4ac757:	48 89 c8             	mov    rax,rcx
  4ac75a:	48 89 c2             	mov    rdx,rax
  4ac75d:	48 c1 fa 02          	sar    rdx,0x2
  4ac761:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  4ac768:	aa aa aa 
  4ac76b:	48 0f af c2          	imul   rax,rdx
  4ac76f:	48 89 c2             	mov    rdx,rax
  4ac772:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac779:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4ac77c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac783:	48 89 ce             	mov    rsi,rcx
  4ac786:	48 89 c7             	mov    rdi,rax
  4ac789:	e8 22 24 fe ff       	call   48ebb0 <_ZN6KMutexD1Ev@@Base+0x334a4>
  4ac78e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac795:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ac799:	48 89 10             	mov    QWORD PTR [rax],rdx
  4ac79c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac7a3:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ac7a7:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4ac7ab:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  4ac7af:	48 89 d0             	mov    rax,rdx
  4ac7b2:	48 01 c0             	add    rax,rax
  4ac7b5:	48 01 d0             	add    rax,rdx
  4ac7b8:	48 c1 e0 02          	shl    rax,0x2
  4ac7bc:	48 89 c2             	mov    rdx,rax
  4ac7bf:	48 03 55 d0          	add    rdx,QWORD PTR [rbp-0x30]
  4ac7c3:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  4ac7ca:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4ac7ce:	e9 c4 00 00 00       	jmp    4ac897 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6c5b>


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004aca04 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6dc8>:
  4aca04:	55                   	push   rbp
  4aca05:	48 89 e5             	mov    rbp,rsp
  4aca08:	53                   	push   rbx
  4aca09:	48 83 ec 38          	sub    rsp,0x38
  4aca0d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4aca11:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  4aca15:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4aca19:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aca1d:	48 89 c7             	mov    rdi,rax
  4aca20:	e8 15 02 00 00       	call   4acc3a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6ffe>
  4aca25:	48 89 c3             	mov    rbx,rax
  4aca28:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aca2c:	48 89 c7             	mov    rdi,rax
  4aca2f:	e8 b8 f7 ff ff       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4aca34:	48 89 da             	mov    rdx,rbx
  4aca37:	48 29 c2             	sub    rdx,rax
  4aca3a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4aca3e:	48 39 c2             	cmp    rdx,rax
  4aca41:	0f 92 c0             	setb   al
  4aca44:	84 c0                	test   al,al
  4aca46:	74 0c                	je     4aca54 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6e18>
  4aca48:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aca4c:	48 89 c7             	mov    rdi,rax
  4aca4f:	e8 d4 ec f9 ff       	call   44b728 <_ZSt20__throw_length_errorPKc@plt>
  4aca54:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aca58:	48 89 c7             	mov    rdi,rax
  4aca5b:	e8 8c f7 ff ff       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4aca60:	48 89 c3             	mov    rbx,rax
  4aca63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aca67:	48 89 c7             	mov    rdi,rax
  4aca6a:	e8 7d f7 ff ff       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4aca6f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4aca73:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  4aca77:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4aca7b:	48 89 d6             	mov    rsi,rdx
  4aca7e:	48 89 c7             	mov    rdi,rax
  4aca81:	e8 d6 01 00 00       	call   4acc5c <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x7020>
  4aca86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aca89:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  4aca8d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4aca91:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4aca95:	48 89 c7             	mov    rdi,rax
  4aca98:	e8 4f f7 ff ff       	call   4ac1ec <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x65b0>
  4aca9d:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  4acaa1:	77 12                	ja     4acab5 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6e79>
  4acaa3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4acaa7:	48 89 c7             	mov    rdi,rax
  4acaaa:	e8 8b 01 00 00       	call   4acc3a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6ffe>
  4acaaf:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  4acab3:	73 0e                	jae    4acac3 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6e87>
  4acab5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4acab9:	48 89 c7             	mov    rdi,rax
  4acabc:	e8 79 01 00 00       	call   4acc3a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6ffe>
  4acac1:	eb 04                	jmp    4acac7 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6e8b>
  4acac3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4acac7:	48 83 c4 38          	add    rsp,0x38
  4acacb:	5b                   	pop    rbx
  4acacc:	c9                   	leave
  4acacd:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004acc88 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x704c>:
  4acc88:	55                   	push   rbp
  4acc89:	48 89 e5             	mov    rbp,rsp
  4acc8c:	48 83 ec 20          	sub    rsp,0x20
  4acc90:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4acc94:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4acc98:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  4acc9c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4acca0:	48 89 c7             	mov    rdi,rax
  4acca3:	e8 ce 00 00 00       	call   4acd76 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x713a>
  4acca8:	48 3b 45 f0          	cmp    rax,QWORD PTR [rbp-0x10]
  4accac:	0f 92 c0             	setb   al
  4accaf:	0f b6 c0             	movzx  eax,al
  4accb2:	48 85 c0             	test   rax,rax
  4accb5:	0f 95 c0             	setne  al
  4accb8:	84 c0                	test   al,al
  4accba:	74 05                	je     4accc1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x7085>
  4accbc:	e8 37 e2 f9 ff       	call   44aef8 <_ZSt17__throw_bad_allocv@plt>
  4accc1:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4accc5:	48 89 d0             	mov    rax,rdx
  4accc8:	48 01 c0             	add    rax,rax
  4acccb:	48 01 d0             	add    rax,rdx
  4accce:	48 c1 e0 02          	shl    rax,0x2
  4accd2:	48 89 c7             	mov    rdi,rax
  4accd5:	e8 26 83 ea 00       	call   1355000 <_Znam@@Base>
  4accda:	c9                   	leave
  4accdb:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004acd76 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x713a>:
  4acd76:	55                   	push   rbp
  4acd77:	48 89 e5             	mov    rbp,rsp
  4acd7a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4acd7e:	48 b8 55 55 55 55 55 	movabs rax,0x1555555555555555
  4acd85:	55 55 15 
  4acd88:	c9                   	leave
  4acd89:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004acece <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x7292>:
  4acece:	55                   	push   rbp
  4acecf:	48 89 e5             	mov    rbp,rsp
  4aced2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4aced6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4aceda:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  4acede:	eb 1e                	jmp    4acefe <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x72c2>
  4acee0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4acee4:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4acee8:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  4aceeb:	48 89 08             	mov    QWORD PTR [rax],rcx
  4aceee:	8b 52 08             	mov    edx,DWORD PTR [rdx+0x8]
  4acef1:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  4acef4:	48 83 6d f0 01       	sub    QWORD PTR [rbp-0x10],0x1
  4acef9:	48 83 45 f8 0c       	add    QWORD PTR [rbp-0x8],0xc
  4acefe:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4acf03:	0f 95 c0             	setne  al
  4acf06:	84 c0                	test   al,al
  4acf08:	75 d6                	jne    4acee0 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x72a4>
  4acf0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4acf0e:	c9                   	leave
  4acf0f:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004acf99 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x735d>:
  4acf99:	55                   	push   rbp
  4acf9a:	48 89 e5             	mov    rbp,rsp
  4acf9d:	48 83 ec 20          	sub    rsp,0x20
  4acfa1:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4acfa5:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4acfa9:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  4acfad:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4acfb1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4acfb5:	48 89 d1             	mov    rcx,rdx
  4acfb8:	48 29 c1             	sub    rcx,rax
  4acfbb:	48 89 c8             	mov    rax,rcx
  4acfbe:	48 89 c2             	mov    rdx,rax
  4acfc1:	48 c1 fa 02          	sar    rdx,0x2
  4acfc5:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  4acfcc:	aa aa aa 
  4acfcf:	48 0f af c2          	imul   rax,rdx
  4acfd3:	48 89 c2             	mov    rdx,rax
  4acfd6:	48 89 d0             	mov    rax,rdx
  4acfd9:	48 01 c0             	add    rax,rax
  4acfdc:	48 01 d0             	add    rax,rdx
  4acfdf:	48 c1 e0 02          	shl    rax,0x2
  4acfe3:	48 89 c2             	mov    rdx,rax
  4acfe6:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  4acfea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4acfee:	48 89 ce             	mov    rsi,rcx
  4acff1:	48 89 c7             	mov    rdi,rax
  4acff4:	e8 2f e0 f9 ff       	call   44b028 <memmove@plt>
  4acff9:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4acffd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ad001:	48 89 d1             	mov    rcx,rdx
  4ad004:	48 29 c1             	sub    rcx,rax
  4ad007:	48 89 c8             	mov    rax,rcx
  4ad00a:	48 89 c2             	mov    rdx,rax
  4ad00d:	48 c1 fa 02          	sar    rdx,0x2
  4ad011:	48 b8 ab aa aa aa aa 	movabs rax,0xaaaaaaaaaaaaaaab
  4ad018:	aa aa aa 
  4ad01b:	48 0f af c2          	imul   rax,rdx
  4ad01f:	48 89 c2             	mov    rdx,rax
  4ad022:	48 89 d0             	mov    rax,rdx
  4ad025:	48 01 c0             	add    rax,rax
  4ad028:	48 01 d0             	add    rax,rdx
  4ad02b:	48 c1 e0 02          	shl    rax,0x2
  4ad02f:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ad033:	c9                   	leave
  4ad034:	c3                   	ret


SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000048ec2e <_ZN6KMutexD1Ev@@Base+0x33522>:
  48ec2e:	55                   	push   rbp
  48ec2f:	48 89 e5             	mov    rbp,rsp
  48ec32:	48 83 ec 20          	sub    rsp,0x20
  48ec36:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  48ec3a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  48ec3e:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  48ec42:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  48ec46:	48 89 c7             	mov    rdi,rax
  48ec49:	e8 72 57 ec 00       	call   13543c0 <_ZdaPv@@Base>
  48ec4e:	c9                   	leave
  48ec4f:	c3                   	ret
  48ec50:	55                   	push   rbp
  48ec51:	48 89 e5             	mov    rbp,rsp
  48ec54:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  48ec58:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  48ec5c:	c9                   	leave
  48ec5d:	c3                   	ret
