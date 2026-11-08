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
