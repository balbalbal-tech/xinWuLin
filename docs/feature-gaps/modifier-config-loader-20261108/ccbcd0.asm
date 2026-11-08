  ccbcd0:	55                   	push   rbp
  ccbcd1:	48 89 e5             	mov    rbp,rsp
  ccbcd4:	53                   	push   rbx
  ccbcd5:	48 81 ec 08 02 00 00 	sub    rsp,0x208
  ccbcdc:	48 89 bd 18 fe ff ff 	mov    QWORD PTR [rbp-0x1e8],rdi
  ccbce3:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  ccbcea:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  ccbcf1:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  ccbcf8:	48 89 c7             	mov    rdi,rax
  ccbcfb:	e8 0e 63 00 00       	call   cd200e
  ccbd00:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  ccbd07:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  ccbd0e:	00 
  ccbd0f:	c7 85 50 ff ff ff 5c 	mov    DWORD PTR [rbp-0xb0],0x7465735c
  ccbd16:	73 65 74 
  ccbd19:	c7 85 54 ff ff ff 74 	mov    DWORD PTR [rbp-0xac],0x676e6974
  ccbd20:	69 6e 67 
  ccbd23:	c7 85 58 ff ff ff 73 	mov    DWORD PTR [rbp-0xa8],0x6b735c73
  ccbd2a:	5c 73 6b 
  ccbd2d:	c7 85 5c ff ff ff 69 	mov    DWORD PTR [rbp-0xa4],0x5c6c6c69
  ccbd34:	6c 6c 5c 
  ccbd37:	c7 85 60 ff ff ff 73 	mov    DWORD PTR [rbp-0xa0],0x6c696b73
  ccbd3e:	6b 69 6c 
  ccbd41:	c7 85 64 ff ff ff 6c 	mov    DWORD PTR [rbp-0x9c],0x64615f6c
  ccbd48:	5f 61 64 
  ccbd4b:	c7 85 68 ff ff ff 6a 	mov    DWORD PTR [rbp-0x98],0x7473756a
  ccbd52:	75 73 74 
  ccbd55:	c7 85 6c ff ff ff 2e 	mov    DWORD PTR [rbp-0x94],0x7478742e
  ccbd5c:	74 78 74 
  ccbd5f:	c6 85 70 ff ff ff 00 	mov    BYTE PTR [rbp-0x90],0x0
  ccbd66:	48 8d 45 80          	lea    rax,[rbp-0x80]
  ccbd6a:	48 89 c7             	mov    rdi,rax
  ccbd6d:	e8 8c 63 00 00       	call   cd20fe
  ccbd72:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  ccbd79:	ba 00 00 00 00       	mov    edx,0x0
  ccbd7e:	be 00 00 00 00       	mov    esi,0x0
  ccbd83:	48 89 c7             	mov    rdi,rax
  ccbd86:	e8 49 e3 28 00       	call   f5a0d4
  ccbd8b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  ccbd8f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  ccbd94:	75 36                	jne    ccbdcc
  ccbd96:	4c 8d 0d 23 e4 82 00 	lea    r9,[rip+0x82e423]        # 14fa1c0
  ccbd9d:	41 b8 2e 00 00 00    	mov    r8d,0x2e
  ccbda3:	48 8d 0d f6 ca 82 00 	lea    rcx,[rip+0x82caf6]        # 14f88a0
  ccbdaa:	48 8d 15 4f cb 82 00 	lea    rdx,[rip+0x82cb4f]        # 14f8900
  ccbdb1:	48 8d 35 70 cb 82 00 	lea    rsi,[rip+0x82cb70]        # 14f8928
  ccbdb8:	bf 07 00 00 00       	mov    edi,0x7
  ccbdbd:	b8 00 00 00 00       	mov    eax,0x0
  ccbdc2:	e8 d5 44 29 00       	call   f6029c
  ccbdc7:	e9 83 03 00 00       	jmp    ccc14f
  ccbdcc:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbdd0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbdd3:	48 83 c0 28          	add    rax,0x28
  ccbdd7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbdda:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  ccbdde:	48 89 d7             	mov    rdi,rdx
  ccbde1:	ff d0                	call   rax
  ccbde3:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  ccbde6:	c7 45 ec 02 00 00 00 	mov    DWORD PTR [rbp-0x14],0x2
  ccbded:	e9 45 03 00 00       	jmp    ccc137
  ccbdf2:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  ccbdf9:	ba 24 00 00 00       	mov    edx,0x24
  ccbdfe:	be 00 00 00 00       	mov    esi,0x0
  ccbe03:	48 89 c7             	mov    rdi,rax
  ccbe06:	e8 5d f4 77 ff       	call   44b268
  ccbe0b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbe0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbe12:	48 83 c0 48          	add    rax,0x48
  ccbe16:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbe19:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  ccbe20:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccbe23:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccbe27:	41 b9 01 00 00 00    	mov    r9d,0x1
  ccbe2d:	49 89 d0             	mov    r8,rdx
  ccbe30:	b9 00 00 00 00       	mov    ecx,0x0
  ccbe35:	48 8d 15 19 cb 82 00 	lea    rdx,[rip+0x82cb19]        # 14f8955
  ccbe3c:	48 89 df             	mov    rdi,rbx
  ccbe3f:	ff d0                	call   rax
  ccbe41:	48 8d 85 20 fe ff ff 	lea    rax,[rbp-0x1e0]
  ccbe48:	ba 80 00 00 00       	mov    edx,0x80
  ccbe4d:	be 00 00 00 00       	mov    esi,0x0
  ccbe52:	48 89 c7             	mov    rdi,rax
  ccbe55:	e8 0e f4 77 ff       	call   44b268
  ccbe5a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbe5e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbe61:	48 83 c0 30          	add    rax,0x30
  ccbe65:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbe68:	48 8d 95 20 fe ff ff 	lea    rdx,[rbp-0x1e0]
  ccbe6f:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccbe72:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccbe76:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  ccbe7d:	41 b9 80 00 00 00    	mov    r9d,0x80
  ccbe83:	49 89 d0             	mov    r8,rdx
  ccbe86:	48 8d 0d cb ca 82 00 	lea    rcx,[rip+0x82cacb]        # 14f8958
  ccbe8d:	48 8d 15 c5 ca 82 00 	lea    rdx,[rip+0x82cac5]        # 14f8959
  ccbe94:	48 89 df             	mov    rdi,rbx
  ccbe97:	ff d0                	call   rax
  ccbe99:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  ccbea0:	48 8d 58 0c          	lea    rbx,[rax+0xc]
  ccbea4:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  ccbeab:	48 8d 48 08          	lea    rcx,[rax+0x8]
  ccbeaf:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  ccbeb6:	48 8d 50 04          	lea    rdx,[rax+0x4]
  ccbeba:	48 8d 85 20 fe ff ff 	lea    rax,[rbp-0x1e0]
  ccbec1:	49 89 d8             	mov    r8,rbx
  ccbec4:	48 8d 35 96 ca 82 00 	lea    rsi,[rip+0x82ca96]        # 14f8961
  ccbecb:	48 89 c7             	mov    rdi,rax
  ccbece:	b8 00 00 00 00       	mov    eax,0x0
  ccbed3:	e8 b0 f3 77 ff       	call   44b288
  ccbed8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbedc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbedf:	48 83 c0 48          	add    rax,0x48
  ccbee3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbee6:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  ccbeed:	48 83 c2 10          	add    rdx,0x10
  ccbef1:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccbef4:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccbef8:	41 b9 01 00 00 00    	mov    r9d,0x1
  ccbefe:	49 89 d0             	mov    r8,rdx
  ccbf01:	b9 00 00 00 00       	mov    ecx,0x0
  ccbf06:	48 8d 15 5d ca 82 00 	lea    rdx,[rip+0x82ca5d]        # 14f896a
  ccbf0d:	48 89 df             	mov    rdi,rbx
  ccbf10:	ff d0                	call   rax
  ccbf12:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  ccbf19:	ba 80 00 00 00       	mov    edx,0x80
  ccbf1e:	be 00 00 00 00       	mov    esi,0x0
  ccbf23:	48 89 c7             	mov    rdi,rax
  ccbf26:	e8 3d f3 77 ff       	call   44b268
  ccbf2b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbf2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbf32:	48 83 c0 30          	add    rax,0x30
  ccbf36:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbf39:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  ccbf40:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccbf43:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccbf47:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  ccbf4e:	41 b9 80 00 00 00    	mov    r9d,0x80
  ccbf54:	49 89 d0             	mov    r8,rdx
  ccbf57:	48 8d 0d fa c9 82 00 	lea    rcx,[rip+0x82c9fa]        # 14f8958
  ccbf5e:	48 8d 15 0f ca 82 00 	lea    rdx,[rip+0x82ca0f]        # 14f8974
  ccbf65:	48 89 df             	mov    rdi,rbx
  ccbf68:	ff d0                	call   rax
  ccbf6a:	8b 8d 30 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd0]
  ccbf70:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  ccbf77:	48 8b 85 18 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e8]
  ccbf7e:	89 ce                	mov    esi,ecx
  ccbf80:	48 89 c7             	mov    rdi,rax
  ccbf83:	e8 7a 02 00 00       	call   ccc202
  ccbf88:	89 85 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],eax
  ccbf8e:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  ccbf94:	85 c0                	test   eax,eax
  ccbf96:	79 2d                	jns    ccbfc5
  ccbf98:	8b 95 30 ff ff ff    	mov    edx,DWORD PTR [rbp-0xd0]
  ccbf9e:	48 8d 8d a0 fe ff ff 	lea    rcx,[rbp-0x160]
  ccbfa5:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  ccbfa8:	49 89 c8             	mov    r8,rcx
  ccbfab:	89 d1                	mov    ecx,edx
  ccbfad:	89 c2                	mov    edx,eax
  ccbfaf:	48 8d 35 d2 c9 82 00 	lea    rsi,[rip+0x82c9d2]        # 14f8988
  ccbfb6:	bf 03 00 00 01       	mov    edi,0x1000003
  ccbfbb:	b8 00 00 00 00       	mov    eax,0x0
  ccbfc0:	e8 d7 42 29 00       	call   f6029c
  ccbfc5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccbfc9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbfcc:	48 83 c0 48          	add    rax,0x48
  ccbfd0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccbfd3:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  ccbfda:	48 83 c2 18          	add    rdx,0x18
  ccbfde:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccbfe1:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccbfe5:	41 b9 01 00 00 00    	mov    r9d,0x1
  ccbfeb:	49 89 d0             	mov    r8,rdx
  ccbfee:	b9 00 00 00 00       	mov    ecx,0x0
  ccbff3:	48 8d 15 c3 c9 82 00 	lea    rdx,[rip+0x82c9c3]        # 14f89bd
  ccbffa:	48 89 df             	mov    rdi,rbx
  ccbffd:	ff d0                	call   rax
  ccbfff:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccc003:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc006:	48 83 c0 48          	add    rax,0x48
  ccc00a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc00d:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  ccc014:	48 83 c2 1c          	add    rdx,0x1c
  ccc018:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccc01b:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccc01f:	41 b9 01 00 00 00    	mov    r9d,0x1
  ccc025:	49 89 d0             	mov    r8,rdx
  ccc028:	b9 00 00 00 00       	mov    ecx,0x0
  ccc02d:	48 8d 15 95 c9 82 00 	lea    rdx,[rip+0x82c995]        # 14f89c9
  ccc034:	48 89 df             	mov    rdi,rbx
  ccc037:	ff d0                	call   rax
  ccc039:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccc03d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc040:	48 83 c0 48          	add    rax,0x48
  ccc044:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc047:	48 8d 55 9c          	lea    rdx,[rbp-0x64]
  ccc04b:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  ccc04e:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  ccc052:	41 b9 01 00 00 00    	mov    r9d,0x1
  ccc058:	49 89 d0             	mov    r8,rdx
  ccc05b:	b9 00 00 00 00       	mov    ecx,0x0
  ccc060:	48 8d 15 70 c9 82 00 	lea    rdx,[rip+0x82c970]        # 14f89d7
  ccc067:	48 89 df             	mov    rdi,rbx
  ccc06a:	ff d0                	call   rax
  ccc06c:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  ccc06f:	85 c0                	test   eax,eax
  ccc071:	0f 95 c0             	setne  al
  ccc074:	88 85 40 ff ff ff    	mov    BYTE PTR [rbp-0xc0],al
  ccc07a:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  ccc081:	48 8d 8d 20 ff ff ff 	lea    rcx,[rbp-0xe0]
  ccc088:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  ccc08c:	48 89 ce             	mov    rsi,rcx
  ccc08f:	48 89 c7             	mov    rdi,rax
  ccc092:	e8 89 60 00 00       	call   cd2120
  ccc097:	48 8b 85 18 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e8]
  ccc09e:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  ccc0a2:	48 89 d6             	mov    rsi,rdx
  ccc0a5:	48 89 c7             	mov    rdi,rax
  ccc0a8:	e8 bf 60 00 00       	call   cd216c
  ccc0ad:	48 89 c1             	mov    rcx,rax
  ccc0b0:	89 d0                	mov    eax,edx
  ccc0b2:	48 89 8d 00 fe ff ff 	mov    QWORD PTR [rbp-0x200],rcx
  ccc0b9:	89 85 08 fe ff ff    	mov    DWORD PTR [rbp-0x1f8],eax
  ccc0bf:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  ccc0c6:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  ccc0ca:	0f b6 85 08 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x1f8]
  ccc0d1:	88 45 a8             	mov    BYTE PTR [rbp-0x58],al
  ccc0d4:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  ccc0d8:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  ccc0dc:	48 39 d0             	cmp    rax,rdx
  ccc0df:	74 14                	je     ccc0f5
  ccc0e1:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  ccc0e5:	ba 09 00 00 00       	mov    edx,0x9
  ccc0ea:	48 89 c6             	mov    rsi,rax
  ccc0ed:	48 89 cf             	mov    rdi,rcx
  ccc0f0:	e8 d3 fe 77 ff       	call   44bfc8
  ccc0f5:	0f b6 45 88          	movzx  eax,BYTE PTR [rbp-0x78]
  ccc0f9:	83 f0 01             	xor    eax,0x1
  ccc0fc:	84 c0                	test   al,al
  ccc0fe:	74 33                	je     ccc133
  ccc100:	4c 8d 0d b9 e0 82 00 	lea    r9,[rip+0x82e0b9]        # 14fa1c0
  ccc107:	41 b8 58 00 00 00    	mov    r8d,0x58
  ccc10d:	48 8d 0d 8c c7 82 00 	lea    rcx,[rip+0x82c78c]        # 14f88a0
  ccc114:	48 8d 15 c5 c8 82 00 	lea    rdx,[rip+0x82c8c5]        # 14f89e0
  ccc11b:	48 8d 35 06 c8 82 00 	lea    rsi,[rip+0x82c806]        # 14f8928
  ccc122:	bf 07 00 00 00       	mov    edi,0x7
  ccc127:	b8 00 00 00 00       	mov    eax,0x0
  ccc12c:	e8 6b 41 29 00       	call   f6029c
  ccc131:	eb 1c                	jmp    ccc14f
  ccc133:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  ccc137:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  ccc13a:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  ccc13d:	0f 9e c0             	setle  al
  ccc140:	84 c0                	test   al,al
  ccc142:	0f 85 aa fc ff ff    	jne    ccbdf2
  ccc148:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  ccc14f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  ccc154:	74 1f                	je     ccc175
  ccc156:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  ccc15a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc15d:	48 83 c0 08          	add    rax,0x8
  ccc161:	48 8b 00             	mov    rax,QWORD PTR [rax]
  ccc164:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  ccc168:	48 89 d7             	mov    rdi,rdx
  ccc16b:	ff d0                	call   rax
  ccc16d:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  ccc174:	00 
  ccc175:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  ccc178:	48 81 c4 08 02 00 00 	add    rsp,0x208
  ccc17f:	5b                   	pop    rbx
  ccc180:	c9                   	leave
  ccc181:	c3                   	ret
