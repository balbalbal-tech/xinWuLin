
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f61e70 <_ZN8KMemListD1Ev@@Base+0x122e>:
  f61e70:	05 b8 01 00 00       	add    eax,0x1b8
  f61e75:	00 5b c9             	add    BYTE PTR [rbx-0x37],bl
  f61e78:	c3                   	ret
  f61e79:	90                   	nop
  f61e7a:	55                   	push   rbp
  f61e7b:	48 89 e5             	mov    rbp,rsp
  f61e7e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f61e82:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61e86:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f61e89:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f61e8c:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f61e93:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  f61e9a:	eb 2e                	jmp    f61eca <_ZN8KMemListD1Ev@@Base+0x1288>
  f61e9c:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61e9f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61ea3:	48 63 d2             	movsxd rdx,edx
  f61ea6:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  f61eaa:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  f61ead:	7d 17                	jge    f61ec6 <_ZN8KMemListD1Ev@@Base+0x1284>
  f61eaf:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61eb2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61eb6:	48 63 d2             	movsxd rdx,edx
  f61eb9:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  f61ebd:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f61ec0:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f61ec3:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  f61ec6:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f61eca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61ece:	8b 00                	mov    eax,DWORD PTR [rax]
  f61ed0:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f61ed3:	0f 9f c0             	setg   al
  f61ed6:	84 c0                	test   al,al
  f61ed8:	75 c2                	jne    f61e9c <_ZN8KMemListD1Ev@@Base+0x125a>
  f61eda:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f61edd:	c9                   	leave
  f61ede:	c3                   	ret
  f61edf:	90                   	nop
  f61ee0:	55                   	push   rbp
  f61ee1:	48 89 e5             	mov    rbp,rsp
  f61ee4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f61ee8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61eec:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f61eef:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f61ef2:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f61ef9:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  f61f00:	eb 2e                	jmp    f61f30 <_ZN8KMemListD1Ev@@Base+0x12ee>
  f61f02:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61f05:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61f09:	48 63 d2             	movsxd rdx,edx
  f61f0c:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  f61f10:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  f61f13:	7e 17                	jle    f61f2c <_ZN8KMemListD1Ev@@Base+0x12ea>
  f61f15:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61f18:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61f1c:	48 63 d2             	movsxd rdx,edx
  f61f1f:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  f61f23:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f61f26:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f61f29:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  f61f2c:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f61f30:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61f34:	8b 00                	mov    eax,DWORD PTR [rax]
  f61f36:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f61f39:	0f 9f c0             	setg   al
  f61f3c:	84 c0                	test   al,al
  f61f3e:	75 c2                	jne    f61f02 <_ZN8KMemListD1Ev@@Base+0x12c0>
  f61f40:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f61f43:	c9                   	leave
  f61f44:	c3                   	ret
  f61f45:	90                   	nop
  f61f46:	90                   	nop
  f61f47:	90                   	nop
  f61f48:	55                   	push   rbp
  f61f49:	48 89 e5             	mov    rbp,rsp
  f61f4c:	48 83 ec 30          	sub    rsp,0x30
  f61f50:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f61f54:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f61f57:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f61f5e:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f61f65:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  f61f6c:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f61f73:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  f61f7a:	00 
  f61f7b:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  f61f80:	0f 84 d7 00 00 00    	je     f6205d <_ZN8KMemListD1Ev@@Base+0x141b>
  f61f86:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f61f8a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61f8d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f61f91:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f61f96:	75 0a                	jne    f61fa2 <_ZN8KMemListD1Ev@@Base+0x1360>
  f61f98:	e9 c4 00 00 00       	jmp    f62061 <_ZN8KMemListD1Ev@@Base+0x141f>
  f61f9d:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f61fa2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f61fa6:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f61fa9:	0f be c0             	movsx  eax,al
  f61fac:	89 c7                	mov    edi,eax
  f61fae:	e8 95 9a 4e ff       	call   44ba48 <isspace@plt>
  f61fb3:	85 c0                	test   eax,eax
  f61fb5:	0f 95 c0             	setne  al
  f61fb8:	84 c0                	test   al,al
  f61fba:	75 e1                	jne    f61f9d <_ZN8KMemListD1Ev@@Base+0x135b>
  f61fbc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f61fc0:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f61fc3:	84 c0                	test   al,al
  f61fc5:	0f 84 95 00 00 00    	je     f62060 <_ZN8KMemListD1Ev@@Base+0x141e>
  f61fcb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f61fcf:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f61fd2:	3c 2d                	cmp    al,0x2d
  f61fd4:	75 67                	jne    f6203d <_ZN8KMemListD1Ev@@Base+0x13fb>
  f61fd6:	c7 45 f0 01 00 00 00 	mov    DWORD PTR [rbp-0x10],0x1
  f61fdd:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f61fe2:	eb 05                	jmp    f61fe9 <_ZN8KMemListD1Ev@@Base+0x13a7>
  f61fe4:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f61fe9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f61fed:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f61ff0:	0f be c0             	movsx  eax,al
  f61ff3:	89 c7                	mov    edi,eax
  f61ff5:	e8 4e 9a 4e ff       	call   44ba48 <isspace@plt>
  f61ffa:	85 c0                	test   eax,eax
  f61ffc:	0f 95 c0             	setne  al
  f61fff:	84 c0                	test   al,al
  f62001:	75 e1                	jne    f61fe4 <_ZN8KMemListD1Ev@@Base+0x13a2>
  f62003:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f62007:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f6200a:	84 c0                	test   al,al
  f6200c:	75 2f                	jne    f6203d <_ZN8KMemListD1Ev@@Base+0x13fb>
  f6200e:	eb 51                	jmp    f62061 <_ZN8KMemListD1Ev@@Base+0x141f>
  f62010:	c7 45 f4 01 00 00 00 	mov    DWORD PTR [rbp-0xc],0x1
  f62017:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f6201a:	89 d0                	mov    eax,edx
  f6201c:	c1 e0 02             	shl    eax,0x2
  f6201f:	01 d0                	add    eax,edx
  f62021:	01 c0                	add    eax,eax
  f62023:	89 c2                	mov    edx,eax
  f62025:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f62029:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f6202c:	0f be c0             	movsx  eax,al
  f6202f:	83 e8 30             	sub    eax,0x30
  f62032:	8d 04 02             	lea    eax,[rdx+rax*1]
  f62035:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f62038:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f6203d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f62041:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f62044:	0f be c0             	movsx  eax,al
  f62047:	83 e8 30             	sub    eax,0x30
  f6204a:	83 f8 09             	cmp    eax,0x9
  f6204d:	0f 96 c0             	setbe  al
  f62050:	84 c0                	test   al,al
  f62052:	75 bc                	jne    f62010 <_ZN8KMemListD1Ev@@Base+0x13ce>
  f62054:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  f6205b:	eb 04                	jmp    f62061 <_ZN8KMemListD1Ev@@Base+0x141f>
  f6205d:	90                   	nop
  f6205e:	eb 01                	jmp    f62061 <_ZN8KMemListD1Ev@@Base+0x141f>
  f62060:	90                   	nop
  f62061:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f62066:	74 12                	je     f6207a <_ZN8KMemListD1Ev@@Base+0x1438>
  f62068:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  f6206d:	74 0b                	je     f6207a <_ZN8KMemListD1Ev@@Base+0x1438>
  f6206f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f62073:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f62077:	48 89 10             	mov    QWORD PTR [rax],rdx
  f6207a:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  f6207e:	74 03                	je     f62083 <_ZN8KMemListD1Ev@@Base+0x1441>
  f62080:	f7 5d ec             	neg    DWORD PTR [rbp-0x14]
  f62083:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  f62087:	74 06                	je     f6208f <_ZN8KMemListD1Ev@@Base+0x144d>
  f62089:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  f6208d:	75 06                	jne    f62095 <_ZN8KMemListD1Ev@@Base+0x1453>
  f6208f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f62092:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f62095:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f62098:	c9                   	leave
  f62099:	c3                   	ret
