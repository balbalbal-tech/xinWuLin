
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09e1c:
  e09e1c:	55                   	push   rbp
  e09e1d:	48 89 e5             	mov    rbp,rsp
  e09e20:	53                   	push   rbx
  e09e21:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  e09e28:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  e09e2f:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  e09e36:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  e09e3d:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  e09e44:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  e09e4b:	00 
  e09e4c:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  e09e53:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09e5a:	48 8d 88 f8 0e 00 00 	lea    rcx,[rax+0xef8]
  e09e61:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  e09e65:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  e09e69:	48 89 c6             	mov    rsi,rax
  e09e6c:	48 89 cf             	mov    rdi,rcx
  e09e6f:	e8 ce 15 78 ff       	call   58b442
  e09e74:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  e09e77:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09e7e:	be 00 40 00 00       	mov    esi,0x4000
  e09e83:	48 89 c7             	mov    rdi,rax
  e09e86:	e8 57 aa 6c ff       	call   4d48e2
  e09e8b:	85 c0                	test   eax,eax
  e09e8d:	0f 95 c0             	setne  al
  e09e90:	84 c0                	test   al,al
  e09e92:	0f 84 0a 02 00 00    	je     e0a0a2
  e09e98:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  e09e9f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09ea6:	48 05 c0 01 00 00    	add    rax,0x1c0
  e09eac:	be 02 00 00 00       	mov    esi,0x2
  e09eb1:	48 89 c7             	mov    rdi,rax
  e09eb4:	e8 81 a9 6c ff       	call   4d483a
  e09eb9:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e09ebc:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09ec3:	48 05 c0 01 00 00    	add    rax,0x1c0
  e09ec9:	be 01 00 00 00       	mov    esi,0x1
  e09ece:	48 89 c7             	mov    rdi,rax
  e09ed1:	e8 64 a9 6c ff       	call   4d483a
  e09ed6:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e09ed9:	81 7d e0 10 27 00 00 	cmp    DWORD PTR [rbp-0x20],0x2710
  e09ee0:	7e 31                	jle    e09f13
  e09ee2:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  e09ee5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  e09eea:	89 c8                	mov    eax,ecx
  e09eec:	f7 ea                	imul   edx
  e09eee:	c1 fa 05             	sar    edx,0x5
  e09ef1:	89 c8                	mov    eax,ecx
  e09ef3:	c1 f8 1f             	sar    eax,0x1f
  e09ef6:	89 d1                	mov    ecx,edx
  e09ef8:	29 c1                	sub    ecx,eax
  e09efa:	89 8d 4c ff ff ff    	mov    DWORD PTR [rbp-0xb4],ecx
  e09f00:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e09f03:	89 c2                	mov    edx,eax
  e09f05:	c1 fa 1f             	sar    edx,0x1f
  e09f08:	f7 bd 4c ff ff ff    	idiv   DWORD PTR [rbp-0xb4]
  e09f0e:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  e09f11:	eb 21                	jmp    e09f34
  e09f13:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  e09f17:	7e 13                	jle    e09f2c
  e09f19:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e09f1c:	6b c0 64             	imul   eax,eax,0x64
  e09f1f:	89 c2                	mov    edx,eax
  e09f21:	c1 fa 1f             	sar    edx,0x1f
  e09f24:	f7 7d e0             	idiv   DWORD PTR [rbp-0x20]
  e09f27:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  e09f2a:	eb 08                	jmp    e09f34
  e09f2c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e09f2f:	e9 9f 03 00 00       	jmp    e0a2d3
  e09f34:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09f3b:	48 89 c7             	mov    rdi,rax
  e09f3e:	e8 8b a9 6c ff       	call   4d48ce
  e09f43:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e09f46:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  e09f4d:	ba 40 00 00 00       	mov    edx,0x40
  e09f52:	be 00 00 00 00       	mov    esi,0x0
  e09f57:	48 89 c7             	mov    rdi,rax
  e09f5a:	e8 09 13 64 ff       	call   44b268
  e09f5f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09f66:	48 8d b8 6c 0f 00 00 	lea    rdi,[rax+0xf6c]
  e09f6d:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09f74:	8b 88 40 18 00 00    	mov    ecx,DWORD PTR [rax+0x1840]
  e09f7a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e09f7d:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  e09f81:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  e09f84:	48 8d 9d 70 ff ff ff 	lea    rbx,[rbp-0x90]
  e09f8b:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  e09f90:	48 8d 5d bc          	lea    rbx,[rbp-0x44]
  e09f94:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  e09f98:	49 89 f1             	mov    r9,rsi
  e09f9b:	49 89 f8             	mov    r8,rdi
  e09f9e:	89 c6                	mov    esi,eax
  e09fa0:	48 8b 05 29 fe 07 01 	mov    rax,QWORD PTR [rip+0x107fe29]        # 1e89dd0
  e09fa7:	48 89 c7             	mov    rdi,rax
  e09faa:	e8 b7 b0 b2 ff       	call   935066
  e09faf:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  e09fb2:	0f b6 85 70 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x90]
  e09fb9:	84 c0                	test   al,al
  e09fbb:	74 40                	je     e09ffd
  e09fbd:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  e09fc4:	48 89 c7             	mov    rdi,rax
  e09fc7:	e8 0c 14 64 ff       	call   44b3d8
  e09fcc:	48 89 c1             	mov    rcx,rax
  e09fcf:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  e09fd6:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e09fdd:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e09fe4:	41 b9 00 00 00 00    	mov    r9d,0x0
  e09fea:	41 b8 00 00 00 00    	mov    r8d,0x0
  e09ff0:	be 07 00 00 00       	mov    esi,0x7
  e09ff5:	48 89 c7             	mov    rdi,rax
  e09ff8:	e8 b3 11 7a ff       	call   5ab1b0
  e09ffd:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  e0a001:	74 5b                	je     e0a05e
  e0a003:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a006:	85 c0                	test   eax,eax
  e0a008:	7e 54                	jle    e0a05e
  e0a00a:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a00d:	85 c0                	test   eax,eax
  e0a00f:	7e 4d                	jle    e0a05e
  e0a011:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a014:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  e0a01b:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  e0a022:	89 c6                	mov    esi,eax
  e0a024:	48 89 d7             	mov    rdi,rdx
  e0a027:	e8 c2 35 76 ff       	call   56d5ee
  e0a02c:	85 c0                	test   eax,eax
  e0a02e:	74 27                	je     e0a057
  e0a030:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a033:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  e0a03a:	48 8d 8a d8 14 00 00 	lea    rcx,[rdx+0x14d8]
  e0a041:	ba 01 00 00 00       	mov    edx,0x1
  e0a046:	89 c6                	mov    esi,eax
  e0a048:	48 89 cf             	mov    rdi,rcx
  e0a04b:	e8 96 84 6e ff       	call   4f24e6
  e0a050:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a053:	39 d0                	cmp    eax,edx
  e0a055:	74 07                	je     e0a05e
  e0a057:	b8 01 00 00 00       	mov    eax,0x1
  e0a05c:	eb 05                	jmp    e0a063
  e0a05e:	b8 00 00 00 00       	mov    eax,0x0
  e0a063:	84 c0                	test   al,al
  e0a065:	74 29                	je     e0a090
  e0a067:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a06a:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a06d:	48 8b 8d 60 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa0]
  e0a074:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  e0a07b:	41 b8 00 00 00 00    	mov    r8d,0x0
  e0a081:	b9 01 00 00 00       	mov    ecx,0x1
  e0a086:	89 c6                	mov    esi,eax
  e0a088:	48 89 df             	mov    rdi,rbx
  e0a08b:	e8 bc 8d 8a ff       	call   6b2e4c
  e0a090:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0a093:	89 c2                	mov    edx,eax
  e0a095:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a09c:	88 90 82 0f 00 00    	mov    BYTE PTR [rax+0xf82],dl
  e0a0a2:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a0a5:	85 c0                	test   eax,eax
  e0a0a7:	0f 8e 23 02 00 00    	jle    e0a2d0
  e0a0ad:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a0b4:	48 89 c7             	mov    rdi,rax
  e0a0b7:	e8 80 35 76 ff       	call   56d63c
  e0a0bc:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  e0a0bf:	39 d0                	cmp    eax,edx
  e0a0c1:	75 16                	jne    e0a0d9
  e0a0c3:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a0ca:	48 89 c7             	mov    rdi,rax
  e0a0cd:	e8 80 35 76 ff       	call   56d652
  e0a0d2:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a0d5:	39 d0                	cmp    eax,edx
  e0a0d7:	74 07                	je     e0a0e0
  e0a0d9:	b8 01 00 00 00       	mov    eax,0x1
  e0a0de:	eb 05                	jmp    e0a0e5
  e0a0e0:	b8 00 00 00 00       	mov    eax,0x0
  e0a0e5:	84 c0                	test   al,al
  e0a0e7:	74 17                	je     e0a100
  e0a0e9:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a0ec:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  e0a0ef:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a0f6:	89 ce                	mov    esi,ecx
  e0a0f8:	48 89 c7             	mov    rdi,rax
  e0a0fb:	e8 5e 70 7b ff       	call   5c115e
  e0a100:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  e0a107:	48 89 c7             	mov    rdi,rax
  e0a10a:	e8 ad a7 6c ff       	call   4d48bc
  e0a10f:	89 c3                	mov    ebx,eax
  e0a111:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a118:	48 89 c7             	mov    rdi,rax
  e0a11b:	e8 9c a7 6c ff       	call   4d48bc
  e0a120:	89 da                	mov    edx,ebx
  e0a122:	89 c6                	mov    esi,eax
  e0a124:	48 8b 05 9d 43 08 01 	mov    rax,QWORD PTR [rip+0x108439d]        # 1e8e4c8
  e0a12b:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e0a12f:	e8 70 ff 6b ff       	call   4ca0a4
  e0a134:	89 c3                	mov    ebx,eax
  e0a136:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a13d:	48 89 c7             	mov    rdi,rax
  e0a140:	e8 25 35 76 ff       	call   56d66a
  e0a145:	39 c3                	cmp    ebx,eax
  e0a147:	0f 9c c0             	setl   al
  e0a14a:	84 c0                	test   al,al
  e0a14c:	0f 84 7e 01 00 00    	je     e0a2d0
  e0a152:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a155:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a158:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  e0a15e:	b9 00 00 00 00       	mov    ecx,0x0
  e0a163:	89 c6                	mov    esi,eax
  e0a165:	48 8b 05 b4 37 08 01 	mov    rax,QWORD PTR [rip+0x10837b4]        # 1e8d920
  e0a16c:	48 89 c7             	mov    rdi,rax
  e0a16f:	e8 cc 5f 8b ff       	call   6c0140
  e0a174:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e0a178:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e0a17d:	0f 84 46 01 00 00    	je     e0a2c9
  e0a183:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0a187:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a18a:	48 83 c0 10          	add    rax,0x10
  e0a18e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a191:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e0a195:	be 04 00 00 00       	mov    esi,0x4
  e0a19a:	48 89 d7             	mov    rdi,rdx
  e0a19d:	ff d0                	call   rax
  e0a19f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e0a1a2:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  e0a1a6:	74 2b                	je     e0a1d3
  e0a1a8:	83 7d e8 19          	cmp    DWORD PTR [rbp-0x18],0x19
  e0a1ac:	74 25                	je     e0a1d3
  e0a1ae:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  e0a1b2:	75 18                	jne    e0a1cc
  e0a1b4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a1bb:	be 07 00 00 00       	mov    esi,0x7
  e0a1c0:	48 89 c7             	mov    rdi,rax
  e0a1c3:	e8 3e a7 6c ff       	call   4d4906
  e0a1c8:	85 c0                	test   eax,eax
  e0a1ca:	75 07                	jne    e0a1d3
  e0a1cc:	b8 01 00 00 00       	mov    eax,0x1
  e0a1d1:	eb 05                	jmp    e0a1d8
  e0a1d3:	b8 00 00 00 00       	mov    eax,0x0
  e0a1d8:	0f b6 c0             	movzx  eax,al
  e0a1db:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a1de:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  e0a1e2:	0f 84 e1 00 00 00    	je     e0a2c9
  e0a1e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0a1ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1ef:	48 83 c0 18          	add    rax,0x18
  e0a1f3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1f6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a1f9:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  e0a1fd:	be 01 00 00 00       	mov    esi,0x1
  e0a202:	48 89 cf             	mov    rdi,rcx
  e0a205:	ff d0                	call   rax
  e0a207:	83 e0 02             	and    eax,0x2
  e0a20a:	85 c0                	test   eax,eax
  e0a20c:	0f 95 c0             	setne  al
  e0a20f:	84 c0                	test   al,al
  e0a211:	74 5c                	je     e0a26f
  e0a213:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a216:	89 c2                	mov    edx,eax
  e0a218:	c1 e2 10             	shl    edx,0x10
  e0a21b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a21e:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a221:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a228:	48 89 c7             	mov    rdi,rax
  e0a22b:	e8 9a fc 6a ff       	call   4b9eca
  e0a230:	89 c2                	mov    edx,eax
  e0a232:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a239:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a240:	00 
  e0a241:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a248:	00 
  e0a249:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a250:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a256:	41 89 d8             	mov    r8d,ebx
  e0a259:	89 d1                	mov    ecx,edx
  e0a25b:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a260:	be 03 00 00 00       	mov    esi,0x3
  e0a265:	48 89 c7             	mov    rdi,rax
  e0a268:	e8 e5 27 7a ff       	call   5aca52
  e0a26d:	eb 5a                	jmp    e0a2c9
  e0a26f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a272:	89 c2                	mov    edx,eax
  e0a274:	c1 e2 10             	shl    edx,0x10
  e0a277:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a27a:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a27d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  e0a284:	48 89 c7             	mov    rdi,rax
  e0a287:	e8 3e fc 6a ff       	call   4b9eca
  e0a28c:	89 c2                	mov    edx,eax
  e0a28e:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a295:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a29c:	00 
  e0a29d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a2a4:	00 
  e0a2a5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a2ac:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a2b2:	41 89 d8             	mov    r8d,ebx
  e0a2b5:	89 d1                	mov    ecx,edx
  e0a2b7:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a2bc:	be 03 00 00 00       	mov    esi,0x3
  e0a2c1:	48 89 c7             	mov    rdi,rax
  e0a2c4:	e8 89 27 7a ff       	call   5aca52
  e0a2c9:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  e0a2d0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e0a2d3:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  e0a2da:	5b                   	pop    rbx
  e0a2db:	c9                   	leave
  e0a2dc:	c3                   	ret
