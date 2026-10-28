
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e44dc0:
  e44dc0:	55                   	push   rbp
  e44dc1:	48 89 e5             	mov    rbp,rsp
  e44dc4:	53                   	push   rbx
  e44dc5:	48 83 ec 58          	sub    rsp,0x58
  e44dc9:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  e44dcd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44dd1:	48 89 c7             	mov    rdi,rax
  e44dd4:	e8 1e ff 13 00       	call   f84cf7
  e44dd9:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  e44ddc:	83 7d b8 02          	cmp    DWORD PTR [rbp-0x48],0x2
  e44de0:	7f 1a                	jg     e44dfc
  e44de2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44de6:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e44dea:	48 89 c7             	mov    rdi,rax
  e44ded:	e8 12 0c 14 00       	call   f85a04
  e44df2:	b8 01 00 00 00       	mov    eax,0x1
  e44df7:	e9 67 05 00 00       	jmp    e45363
  e44dfc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44e00:	be 01 00 00 00       	mov    esi,0x1
  e44e05:	48 89 c7             	mov    rdi,rax
  e44e08:	e8 8d 08 14 00       	call   f8569a
  e44e0d:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e44e11:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  e44e14:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44e18:	be 02 00 00 00       	mov    esi,0x2
  e44e1d:	48 89 c7             	mov    rdi,rax
  e44e20:	e8 75 08 14 00       	call   f8569a
  e44e25:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e44e29:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  e44e2c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44e30:	be 03 00 00 00       	mov    esi,0x3
  e44e35:	48 89 c7             	mov    rdi,rax
  e44e38:	e8 5d 08 14 00       	call   f8569a
  e44e3d:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e44e41:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  e44e44:	48 8b 05 7d 96 04 01 	mov    rax,QWORD PTR [rip+0x104967d]        # 1e8e4c8
  e44e4b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e44e52:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e44e55:	89 d6                	mov    esi,edx
  e44e57:	48 89 c7             	mov    rdi,rax
  e44e5a:	e8 cf 65 67 ff       	call   4bb42e
  e44e5f:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e44e63:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e44e68:	74 1f                	je     e44e89
  e44e6a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44e6e:	48 89 c7             	mov    rdi,rax
  e44e71:	e8 66 50 67 ff       	call   4b9edc
  e44e76:	85 c0                	test   eax,eax
  e44e78:	74 0f                	je     e44e89
  e44e7a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44e7e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e44e84:	83 f8 05             	cmp    eax,0x5
  e44e87:	75 07                	jne    e44e90
  e44e89:	b8 01 00 00 00       	mov    eax,0x1
  e44e8e:	eb 05                	jmp    e44e95
  e44e90:	b8 00 00 00 00       	mov    eax,0x0
  e44e95:	84 c0                	test   al,al
  e44e97:	74 1a                	je     e44eb3
  e44e99:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44e9d:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e44ea1:	48 89 c7             	mov    rdi,rax
  e44ea4:	e8 5b 0b 14 00       	call   f85a04
  e44ea9:	b8 01 00 00 00       	mov    eax,0x1
  e44eae:	e9 b0 04 00 00       	jmp    e45363
  e44eb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44eb7:	ba 01 00 00 00       	mov    edx,0x1
  e44ebc:	be 00 00 01 00       	mov    esi,0x10000
  e44ec1:	48 89 c7             	mov    rdi,rax
  e44ec4:	e8 cf 44 76 ff       	call   5a9398
  e44ec9:	83 7d c0 08          	cmp    DWORD PTR [rbp-0x40],0x8
  e44ecd:	0f 87 7b 04 00 00    	ja     e4534e
  e44ed3:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e44ed6:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  e44edd:	00 
  e44ede:	48 8d 05 ef 5e 70 00 	lea    rax,[rip+0x705eef]        # 154add4
  e44ee5:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  e44ee8:	48 63 d0             	movsxd rdx,eax
  e44eeb:	48 8d 05 e2 5e 70 00 	lea    rax,[rip+0x705ee2]        # 154add4
  e44ef2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e44ef6:	ff e0                	jmp    rax
  e44ef8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44efc:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e44f03:	89 c2                	mov    edx,eax
  e44f05:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e44f08:	8d 04 02             	lea    eax,[rdx+rax*1]
  e44f0b:	89 c2                	mov    edx,eax
  e44f0d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f11:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
  e44f18:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f1c:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e44f23:	66 83 f8 63          	cmp    ax,0x63
  e44f27:	7e 0d                	jle    e44f36
  e44f29:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f2d:	66 c7 80 d6 00 00 00 	mov    WORD PTR [rax+0xd6],0x63
  e44f34:	63 00 
  e44f36:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f3a:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e44f41:	66 85 c0             	test   ax,ax
  e44f44:	7f 0d                	jg     e44f53
  e44f46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f4a:	66 c7 80 d6 00 00 00 	mov    WORD PTR [rax+0xd6],0x1
  e44f51:	01 00 
  e44f53:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44f57:	f2 0f 10 05 e9 c0 70 	movsd  xmm0,QWORD PTR [rip+0x70c0e9]        # 1551048
  e44f5e:	00 
  e44f5f:	48 89 c7             	mov    rdi,rax
  e44f62:	e8 9d 0a 14 00       	call   f85a04
  e44f67:	b8 01 00 00 00       	mov    eax,0x1
  e44f6c:	e9 f2 03 00 00       	jmp    e45363
  e44f71:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f75:	48 05 c0 01 00 00    	add    rax,0x1c0
  e44f7b:	be 01 00 00 00       	mov    esi,0x1
  e44f80:	48 89 c7             	mov    rdi,rax
  e44f83:	e8 b2 f8 68 ff       	call   4d483a
  e44f88:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  e44f8b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e44f8e:	01 45 d0             	add    DWORD PTR [rbp-0x30],eax
  e44f91:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44f95:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e44f9c:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e44f9f:	b9 00 00 00 00       	mov    ecx,0x0
  e44fa4:	89 c2                	mov    edx,eax
  e44fa6:	be 01 00 00 00       	mov    esi,0x1
  e44fab:	48 89 df             	mov    rdi,rbx
  e44fae:	e8 2d 5c 7c ff       	call   60abe0
  e44fb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44fb7:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e44fbe:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e44fc1:	b9 00 00 00 00       	mov    ecx,0x0
  e44fc6:	89 c2                	mov    edx,eax
  e44fc8:	be 02 00 00 00       	mov    esi,0x2
  e44fcd:	48 89 df             	mov    rdi,rbx
  e44fd0:	e8 0b 5c 7c ff       	call   60abe0
  e44fd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e44fd9:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e44fdc:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  e44fe2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e44fe6:	f2 0f 10 05 5a c0 70 	movsd  xmm0,QWORD PTR [rip+0x70c05a]        # 1551048
  e44fed:	00 
  e44fee:	48 89 c7             	mov    rdi,rax
  e44ff1:	e8 0e 0a 14 00       	call   f85a04
  e44ff6:	b8 01 00 00 00       	mov    eax,0x1
  e44ffb:	e9 63 03 00 00       	jmp    e45363
  e45000:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45004:	48 05 c0 01 00 00    	add    rax,0x1c0
  e4500a:	be 1f 00 00 00       	mov    esi,0x1f
  e4500f:	48 89 c7             	mov    rdi,rax
  e45012:	e8 23 f8 68 ff       	call   4d483a
  e45017:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  e4501a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4501e:	48 05 c0 01 00 00    	add    rax,0x1c0
  e45024:	be 1e 00 00 00       	mov    esi,0x1e
  e45029:	48 89 c7             	mov    rdi,rax
  e4502c:	e8 09 f8 68 ff       	call   4d483a
  e45031:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  e45034:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e45037:	01 45 d4             	add    DWORD PTR [rbp-0x2c],eax
  e4503a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e4503d:	01 45 d8             	add    DWORD PTR [rbp-0x28],eax
  e45040:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45044:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e4504b:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e4504e:	b9 00 00 00 00       	mov    ecx,0x0
  e45053:	89 c2                	mov    edx,eax
  e45055:	be 1f 00 00 00       	mov    esi,0x1f
  e4505a:	48 89 df             	mov    rdi,rbx
  e4505d:	e8 7e 5b 7c ff       	call   60abe0
  e45062:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45066:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e4506d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e45070:	b9 00 00 00 00       	mov    ecx,0x0
  e45075:	89 c2                	mov    edx,eax
  e45077:	be 1e 00 00 00       	mov    esi,0x1e
  e4507c:	48 89 df             	mov    rdi,rbx
  e4507f:	e8 5c 5b 7c ff       	call   60abe0
  e45084:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45088:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e4508b:	89 90 14 18 00 00    	mov    DWORD PTR [rax+0x1814],edx
  e45091:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45095:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  e45098:	89 90 10 18 00 00    	mov    DWORD PTR [rax+0x1810],edx
  e4509e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e450a2:	f2 0f 10 05 9e bf 70 	movsd  xmm0,QWORD PTR [rip+0x70bf9e]        # 1551048
  e450a9:	00 
  e450aa:	48 89 c7             	mov    rdi,rax
  e450ad:	e8 52 09 14 00       	call   f85a04
  e450b2:	b8 01 00 00 00       	mov    eax,0x1
  e450b7:	e9 a7 02 00 00       	jmp    e45363
  e450bc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e450c0:	48 05 c0 01 00 00    	add    rax,0x1c0
  e450c6:	be 21 00 00 00       	mov    esi,0x21
  e450cb:	48 89 c7             	mov    rdi,rax
  e450ce:	e8 67 f7 68 ff       	call   4d483a
  e450d3:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e450d6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e450da:	48 05 c0 01 00 00    	add    rax,0x1c0
  e450e0:	be 20 00 00 00       	mov    esi,0x20
  e450e5:	48 89 c7             	mov    rdi,rax
  e450e8:	e8 4d f7 68 ff       	call   4d483a
  e450ed:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e450f0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e450f3:	01 45 dc             	add    DWORD PTR [rbp-0x24],eax
  e450f6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e450f9:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  e450fc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45100:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e45107:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e4510a:	b9 00 00 00 00       	mov    ecx,0x0
  e4510f:	89 c2                	mov    edx,eax
  e45111:	be 21 00 00 00       	mov    esi,0x21
  e45116:	48 89 df             	mov    rdi,rbx
  e45119:	e8 c2 5a 7c ff       	call   60abe0
  e4511e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45122:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e45129:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e4512c:	b9 00 00 00 00       	mov    ecx,0x0
  e45131:	89 c2                	mov    edx,eax
  e45133:	be 20 00 00 00       	mov    esi,0x20
  e45138:	48 89 df             	mov    rdi,rbx
  e4513b:	e8 a0 5a 7c ff       	call   60abe0
  e45140:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45144:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e45147:	89 90 0c 18 00 00    	mov    DWORD PTR [rax+0x180c],edx
  e4514d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45151:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  e45154:	89 90 24 18 00 00    	mov    DWORD PTR [rax+0x1824],edx
  e4515a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e4515e:	f2 0f 10 05 e2 be 70 	movsd  xmm0,QWORD PTR [rip+0x70bee2]        # 1551048
  e45165:	00 
  e45166:	48 89 c7             	mov    rdi,rax
  e45169:	e8 96 08 14 00       	call   f85a04
  e4516e:	b8 01 00 00 00       	mov    eax,0x1
  e45173:	e9 eb 01 00 00       	jmp    e45363
  e45178:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4517c:	48 05 c0 01 00 00    	add    rax,0x1c0
  e45182:	be 1b 00 00 00       	mov    esi,0x1b
  e45187:	48 89 c7             	mov    rdi,rax
  e4518a:	e8 ab f6 68 ff       	call   4d483a
  e4518f:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e45192:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e45195:	01 45 e4             	add    DWORD PTR [rbp-0x1c],eax
  e45198:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4519c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e451a3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e451a6:	b9 00 00 00 00       	mov    ecx,0x0
  e451ab:	89 c2                	mov    edx,eax
  e451ad:	be 1b 00 00 00       	mov    esi,0x1b
  e451b2:	48 89 df             	mov    rdi,rbx
  e451b5:	e8 26 5a 7c ff       	call   60abe0
  e451ba:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e451bd:	89 c2                	mov    edx,eax
  e451bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e451c3:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  e451ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e451ce:	f2 0f 10 05 72 be 70 	movsd  xmm0,QWORD PTR [rip+0x70be72]        # 1551048
  e451d5:	00 
  e451d6:	48 89 c7             	mov    rdi,rax
  e451d9:	e8 26 08 14 00       	call   f85a04
  e451de:	b8 01 00 00 00       	mov    eax,0x1
  e451e3:	e9 7b 01 00 00       	jmp    e45363
  e451e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e451ec:	48 05 c0 01 00 00    	add    rax,0x1c0
  e451f2:	be 1a 00 00 00       	mov    esi,0x1a
  e451f7:	48 89 c7             	mov    rdi,rax
  e451fa:	e8 3b f6 68 ff       	call   4d483a
  e451ff:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e45202:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e45205:	01 45 e8             	add    DWORD PTR [rbp-0x18],eax
  e45208:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4520c:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  e45213:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e45216:	b9 00 00 00 00       	mov    ecx,0x0
  e4521b:	89 c2                	mov    edx,eax
  e4521d:	be 1a 00 00 00       	mov    esi,0x1a
  e45222:	48 89 df             	mov    rdi,rbx
  e45225:	e8 b6 59 7c ff       	call   60abe0
  e4522a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4522e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e45231:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  e45237:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e4523b:	f2 0f 10 05 05 be 70 	movsd  xmm0,QWORD PTR [rip+0x70be05]        # 1551048
  e45242:	00 
  e45243:	48 89 c7             	mov    rdi,rax
  e45246:	e8 b9 07 14 00       	call   f85a04
  e4524b:	b8 01 00 00 00       	mov    eax,0x1
  e45250:	e9 0e 01 00 00       	jmp    e45363
  e45255:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45259:	48 05 40 12 00 00    	add    rax,0x1240
  e4525f:	48 89 c7             	mov    rdi,rax
  e45262:	e8 af c0 9b ff       	call   801316
  e45267:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e4526a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e4526d:	01 45 ec             	add    DWORD PTR [rbp-0x14],eax
  e45270:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e45274:	48 8d 90 40 12 00 00 	lea    rdx,[rax+0x1240]
  e4527b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e4527e:	89 c6                	mov    esi,eax
  e45280:	48 89 d7             	mov    rdi,rdx
  e45283:	e8 b4 c4 79 ff       	call   5e173c
  e45288:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e4528c:	f2 0f 10 05 b4 bd 70 	movsd  xmm0,QWORD PTR [rip+0x70bdb4]        # 1551048
  e45293:	00 
  e45294:	48 89 c7             	mov    rdi,rax
  e45297:	e8 68 07 14 00       	call   f85a04
  e4529c:	b8 01 00 00 00       	mov    eax,0x1
  e452a1:	e9 bd 00 00 00       	jmp    e45363
  e452a6:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  e452aa:	78 06                	js     e452b2
  e452ac:	83 7d c4 17          	cmp    DWORD PTR [rbp-0x3c],0x17
  e452b0:	7e 1a                	jle    e452cc
  e452b2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e452b6:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e452ba:	48 89 c7             	mov    rdi,rax
  e452bd:	e8 42 07 14 00       	call   f85a04
  e452c2:	b8 01 00 00 00       	mov    eax,0x1
  e452c7:	e9 97 00 00 00       	jmp    e45363
  e452cc:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e452cf:	89 c6                	mov    esi,eax
  e452d1:	48 8b 05 f0 91 04 01 	mov    rax,QWORD PTR [rip+0x10491f0]        # 1e8e4c8
  e452d8:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  e452df:	e8 0a dc 6a ff       	call   4f2eee
  e452e4:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e452e8:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  e452ef:	ba 00 00 00 00       	mov    edx,0x0
  e452f4:	48 89 c6             	mov    rsi,rax
  e452f7:	48 89 cf             	mov    rdi,rcx
  e452fa:	e8 bd 5e 74 ff       	call   58b1bc
  e452ff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e45303:	f2 0f 10 05 3d bd 70 	movsd  xmm0,QWORD PTR [rip+0x70bd3d]        # 1551048
  e4530a:	00 
  e4530b:	48 89 c7             	mov    rdi,rax
  e4530e:	e8 f1 06 14 00       	call   f85a04
  e45313:	b8 01 00 00 00       	mov    eax,0x1
  e45318:	eb 49                	jmp    e45363
  e4531a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4531e:	8b 80 10 0f 00 00    	mov    eax,DWORD PTR [rax+0xf10]
  e45324:	89 c2                	mov    edx,eax
  e45326:	03 55 c4             	add    edx,DWORD PTR [rbp-0x3c]
  e45329:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e4532d:	89 90 10 0f 00 00    	mov    DWORD PTR [rax+0xf10],edx
  e45333:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e45337:	f2 0f 10 05 09 bd 70 	movsd  xmm0,QWORD PTR [rip+0x70bd09]        # 1551048
  e4533e:	00 
  e4533f:	48 89 c7             	mov    rdi,rax
  e45342:	e8 bd 06 14 00       	call   f85a04
  e45347:	b8 01 00 00 00       	mov    eax,0x1
  e4534c:	eb 15                	jmp    e45363
  e4534e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e45352:	66 0f 57 c0          	xorpd  xmm0,xmm0
  e45356:	48 89 c7             	mov    rdi,rax
  e45359:	e8 a6 06 14 00       	call   f85a04
  e4535e:	b8 01 00 00 00       	mov    eax,0x1
  e45363:	48 83 c4 58          	add    rsp,0x58
  e45367:	5b                   	pop    rbx
  e45368:	c9                   	leave
  e45369:	c3                   	ret
