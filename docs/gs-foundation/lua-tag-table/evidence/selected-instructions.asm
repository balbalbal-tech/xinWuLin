# Selected original instructions. Nearby symbol offsets are not method names.

# KLua constructor normal and exception paths

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f65000 <_ZN8KMemListD1Ev@@Base+0x43be>:
  f65000:	55                   	push   rbp
  f65001:	48 89 e5             	mov    rbp,rsp
  f65004:	41 54                	push   r12
  f65006:	53                   	push   rbx
  f65007:	48 83 ec 20          	sub    rsp,0x20
  f6500b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f6500f:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f65013:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65017:	48 8b 15 72 8e f2 00 	mov    rdx,QWORD PTR [rip+0xf28e72]        # 1e8de90 <_ZTV4KLua@@Base+0x266fb0>
  f6501e:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f65022:	48 89 10             	mov    QWORD PTR [rax],rdx
  f65025:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65029:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f65030:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65034:	c7 80 0c 01 00 00 00 	mov    DWORD PTR [rax+0x10c],0x0
  f6503b:	00 00 00 
  f6503e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65042:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f65046:	48 89 90 10 01 00 00 	mov    QWORD PTR [rax+0x110],rdx
  f6504d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65051:	c7 80 18 01 00 00 00 	mov    DWORD PTR [rax+0x118],0x0
  f65058:	00 00 00 
  f6505b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6505f:	c7 80 1c 01 00 00 00 	mov    DWORD PTR [rax+0x11c],0x0
  f65066:	00 00 00 
  f65069:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6506d:	48 05 20 01 00 00    	add    rax,0x120
  f65073:	48 89 c7             	mov    rdi,rax
  f65076:	e8 3b 57 55 ff       	call   4ba7b6 <Decrypt@@Base+0xcfe7>
  f6507b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f6507f:	c6 40 0c 00          	mov    BYTE PTR [rax+0xc],0x0
  f65083:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65087:	48 8b 80 10 01 00 00 	mov    rax,QWORD PTR [rax+0x110]
  f6508e:	48 85 c0             	test   rax,rax
  f65091:	74 5e                	je     f650f1 <_ZN8KMemListD1Ev@@Base+0x44af>
  f65093:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65097:	c7 40 08 01 00 00 00 	mov    DWORD PTR [rax+0x8],0x1
  f6509e:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f650a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f650a9:	48 8d 88 18 01 00 00 	lea    rcx,[rax+0x118]
  f650b0:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f650b4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650b8:	48 89 ce             	mov    rsi,rcx
  f650bb:	48 89 c7             	mov    rdi,rax
  f650be:	e8 a4 19 02 00       	call   f86a67 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x5123>
  f650c3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650c7:	48 89 c7             	mov    rdi,rax
  f650ca:	e8 24 ae 02 00       	call   f8fef3 <lua_dostring@@Base+0x65b3>
  f650cf:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f650d3:	89 82 0c 01 00 00    	mov    DWORD PTR [rdx+0x10c],eax
  f650d9:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  f650dc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f650e0:	ba 00 00 00 00       	mov    edx,0x0
  f650e5:	89 ce                	mov    esi,ecx
  f650e7:	48 89 c7             	mov    rdi,rax
  f650ea:	e8 f2 1b 02 00       	call   f86ce1 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x539d>
  f650ef:	eb 3f                	jmp    f65130 <_ZN8KMemListD1Ev@@Base+0x44ee>
  f650f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f650f5:	48 8d 35 94 76 61 00 	lea    rsi,[rip+0x617694]        # 157c790 <__lzo_copyright@@Base+0x51c4d>
  f650fc:	48 89 c7             	mov    rdi,rax
  f650ff:	b8 00 00 00 00       	mov    eax,0x0
  f65104:	e8 27 27 00 00       	call   f67830 <_ZN8KMemListD1Ev@@Base+0x6bee>
  f65109:	eb 25                	jmp    f65130 <_ZN8KMemListD1Ev@@Base+0x44ee>
  f6510b:	89 d3                	mov    ebx,edx
  f6510d:	49 89 c4             	mov    r12,rax
  f65110:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f65114:	48 05 20 01 00 00    	add    rax,0x120
  f6511a:	48 89 c7             	mov    rdi,rax
  f6511d:	e8 98 50 55 ff       	call   4ba1ba <Decrypt@@Base+0xc9eb>
  f65122:	4c 89 e0             	mov    rax,r12
  f65125:	48 63 d3             	movsxd rdx,ebx
  f65128:	48 89 c7             	mov    rdi,rax
  f6512b:	e8 f8 66 4e ff       	call   44b828 <_Unwind_Resume@plt>
  f65130:	48 83 c4 20          	add    rsp,0x20
  f65134:	5b                   	pop    rbx
  f65135:	41 5c                	pop    r12
  f65137:	c9                   	leave
  f65138:	c3                   	ret

# tag clear, initial producer and append producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8fdda <lua_dostring@@Base+0x649a>:
  f8fdda:	55                   	push   rbp
  f8fddb:	48 89 e5             	mov    rbp,rsp
  f8fdde:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8fde2:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f8fde5:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f8fdec:	eb 2a                	jmp    f8fe18 <lua_dostring@@Base+0x64d8>
  f8fdee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fdf2:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8fdf9:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8fdfc:	48 63 d2             	movsxd rdx,edx
  f8fdff:	48 c1 e2 07          	shl    rdx,0x7
  f8fe03:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f8fe07:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f8fe0a:	48 98                	cdqe
  f8fe0c:	48 c7 04 c2 00 00 00 	mov    QWORD PTR [rdx+rax*8],0x0
  f8fe13:	00 
  f8fe14:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f8fe18:	83 7d fc 0e          	cmp    DWORD PTR [rbp-0x4],0xe
  f8fe1c:	7e d0                	jle    f8fdee <lua_dostring@@Base+0x64ae>
  f8fe1e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fe22:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  f8fe29:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8fe2c:	48 63 d2             	movsxd rdx,edx
  f8fe2f:	48 c1 e2 07          	shl    rdx,0x7
  f8fe33:	48 01 d0             	add    rax,rdx
  f8fe36:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  f8fe3d:	00 
  f8fe3e:	c9                   	leave
  f8fe3f:	c3                   	ret
  f8fe40:	55                   	push   rbp
  f8fe41:	48 89 e5             	mov    rbp,rsp
  f8fe44:	53                   	push   rbx
  f8fe45:	48 83 ec 38          	sub    rsp,0x38
  f8fe49:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8fe4d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fe51:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f8fe58:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fe5c:	48 c7 04 24 fd ff ff 	mov    QWORD PTR [rsp],0x7ffffffd
  f8fe63:	7f 
  f8fe64:	4c 8d 0d 2f fb 5e 00 	lea    r9,[rip+0x5efb2f]        # 157f99a <luaO_nilobject@@Base+0x52a>
  f8fe6b:	41 b8 80 00 00 00    	mov    r8d,0x80
  f8fe71:	b9 06 00 00 00       	mov    ecx,0x6
  f8fe76:	ba 00 00 00 00       	mov    edx,0x0
  f8fe7b:	48 89 de             	mov    rsi,rbx
  f8fe7e:	48 89 c7             	mov    rdi,rax
  f8fe81:	e8 da b0 ff ff       	call   f8af60 <lua_dostring@@Base+0x1620>
  f8fe86:	48 89 c2             	mov    rdx,rax
  f8fe89:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fe8d:	48 89 90 88 00 00 00 	mov    QWORD PTR [rax+0x88],rdx
  f8fe94:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fe98:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8fe9f:	48 8d 90 00 03 00 00 	lea    rdx,[rax+0x300]
  f8fea6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8feaa:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8feb1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8feb5:	c7 80 90 00 00 00 05 	mov    DWORD PTR [rax+0x90],0x5
  f8febc:	00 00 00 
  f8febf:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f8fec6:	eb 15                	jmp    f8fedd <lua_dostring@@Base+0x659d>
  f8fec8:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f8fecb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fecf:	89 d6                	mov    esi,edx
  f8fed1:	48 89 c7             	mov    rdi,rax
  f8fed4:	e8 01 ff ff ff       	call   f8fdda <lua_dostring@@Base+0x649a>
  f8fed9:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f8fedd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fee1:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8fee7:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f8feea:	7d dc                	jge    f8fec8 <lua_dostring@@Base+0x6588>
  f8feec:	48 83 c4 38          	add    rsp,0x38
  f8fef0:	5b                   	pop    rbx
  f8fef1:	c9                   	leave
  f8fef2:	c3                   	ret
  f8fef3:	55                   	push   rbp
  f8fef4:	48 89 e5             	mov    rbp,rsp
  f8fef7:	53                   	push   rbx
  f8fef8:	48 83 ec 28          	sub    rsp,0x28
  f8fefc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8ff00:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff04:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ff0a:	48 63 d0             	movsxd rdx,eax
  f8ff0d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff11:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f8ff18:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff1c:	48 c7 04 24 fd ff ff 	mov    QWORD PTR [rsp],0x7ffffffd
  f8ff23:	7f 
  f8ff24:	4c 8d 0d 70 fa 5e 00 	lea    r9,[rip+0x5efa70]        # 157f99b <luaO_nilobject@@Base+0x52b>
  f8ff2b:	41 b8 80 00 00 00    	mov    r8d,0x80
  f8ff31:	b9 01 00 00 00       	mov    ecx,0x1
  f8ff36:	48 89 de             	mov    rsi,rbx
  f8ff39:	48 89 c7             	mov    rdi,rax
  f8ff3c:	e8 1f b0 ff ff       	call   f8af60 <lua_dostring@@Base+0x1620>
  f8ff41:	48 89 c2             	mov    rdx,rax
  f8ff44:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff48:	48 89 90 88 00 00 00 	mov    QWORD PTR [rax+0x88],rdx
  f8ff4f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff53:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ff5a:	48 8d 90 80 00 00 00 	lea    rdx,[rax+0x80]
  f8ff61:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff65:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ff6c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff70:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ff76:	8d 50 01             	lea    edx,[rax+0x1]
  f8ff79:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff7d:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  f8ff83:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff87:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  f8ff8d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff91:	89 d6                	mov    esi,edx
  f8ff93:	48 89 c7             	mov    rdi,rax
  f8ff96:	e8 3f fe ff ff       	call   f8fdda <lua_dostring@@Base+0x649a>
  f8ff9b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ff9f:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  f8ffa5:	48 83 c4 28          	add    rsp,0x28
  f8ffa9:	5b                   	pop    rbx
  f8ffaa:	c9                   	leave
  f8ffab:	c3                   	ret

# growvector exact conditional helper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8af60 <lua_dostring@@Base+0x1620>:
  f8af60:	55                   	push   rbp
  f8af61:	48 89 e5             	mov    rbp,rsp
  f8af64:	48 83 ec 40          	sub    rsp,0x40
  f8af68:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8af6c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8af70:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  f8af74:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  f8af78:	4c 89 45 c8          	mov    QWORD PTR [rbp-0x38],r8
  f8af7c:	4c 89 4d c0          	mov    QWORD PTR [rbp-0x40],r9
  f8af80:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8af84:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f8af88:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8af8c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8af90:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8af94:	48 8b 55 10          	mov    rdx,QWORD PTR [rbp+0x10]
  f8af98:	48 89 d1             	mov    rcx,rdx
  f8af9b:	48 29 c1             	sub    rcx,rax
  f8af9e:	48 89 c8             	mov    rax,rcx
  f8afa1:	48 3b 45 d8          	cmp    rax,QWORD PTR [rbp-0x28]
  f8afa5:	77 13                	ja     f8afba <lua_dostring@@Base+0x167a>
  f8afa7:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f8afab:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8afaf:	48 89 d6             	mov    rsi,rdx
  f8afb2:	48 89 c7             	mov    rdi,rax
  f8afb5:	e8 7e ea ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8afba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8afbe:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8afc2:	48 31 d0             	xor    rax,rdx
  f8afc5:	48 3b 45 d8          	cmp    rax,QWORD PTR [rbp-0x28]
  f8afc9:	76 0e                	jbe    f8afd9 <lua_dostring@@Base+0x1699>
  f8afcb:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  f8afd0:	74 0d                	je     f8afdf <lua_dostring@@Base+0x169f>
  f8afd2:	48 83 7d f8 03       	cmp    QWORD PTR [rbp-0x8],0x3
  f8afd7:	77 06                	ja     f8afdf <lua_dostring@@Base+0x169f>
  f8afd9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8afdd:	eb 27                	jmp    f8b006 <lua_dostring@@Base+0x16c6>
  f8afdf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8afe3:	48 89 c7             	mov    rdi,rax
  f8afe6:	e8 b5 00 00 00       	call   f8b0a0 <lua_dostring@@Base+0x1760>
  f8afeb:	48 89 c2             	mov    rdx,rax
  f8afee:	48 0f af 55 c8       	imul   rdx,QWORD PTR [rbp-0x38]
  f8aff3:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  f8aff7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8affb:	48 89 ce             	mov    rsi,rcx
  f8affe:	48 89 c7             	mov    rdi,rax
  f8b001:	e8 02 00 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8b006:	c9                   	leave
  f8b007:	c3                   	ret

# allocator and strict rounding

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b008 <lua_dostring@@Base+0x16c8>:
  f8b008:	55                   	push   rbp
  f8b009:	48 89 e5             	mov    rbp,rsp
  f8b00c:	48 83 ec 20          	sub    rsp,0x20
  f8b010:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8b014:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8b018:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f8b01c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8b021:	75 1b                	jne    f8b03e <lua_dostring@@Base+0x16fe>
  f8b023:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b027:	48 89 c7             	mov    rdi,rax
  f8b02a:	e8 91 93 3c 00       	call   13543c0 <_ZdaPv@@Base>
  f8b02f:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f8b036:	00 
  f8b037:	b8 00 00 00 00       	mov    eax,0x0
  f8b03c:	eb 5d                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b03e:	48 83 7d e8 fc       	cmp    QWORD PTR [rbp-0x18],0xfffffffffffffffc
  f8b043:	76 13                	jbe    f8b058 <lua_dostring@@Base+0x1718>
  f8b045:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b049:	48 8d 35 f8 43 5f 00 	lea    rsi,[rip+0x5f43f8]        # 157f448 <__ucl_copyright@@Base+0x2408>
  f8b050:	48 89 c7             	mov    rdi,rax
  f8b053:	e8 e0 e9 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8b058:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8b05c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b060:	48 89 d6             	mov    rsi,rdx
  f8b063:	48 89 c7             	mov    rdi,rax
  f8b066:	e8 65 a4 3c 00       	call   13554d0 <__libc_realloc@@Base>
  f8b06b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8b06f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8b074:	75 21                	jne    f8b097 <lua_dostring@@Base+0x1757>
  f8b076:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8b07b:	74 13                	je     f8b090 <lua_dostring@@Base+0x1750>
  f8b07d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b081:	be 04 00 00 00       	mov    esi,0x4
  f8b086:	48 89 c7             	mov    rdi,rax
  f8b089:	e8 e7 e9 ff ff       	call   f89a75 <lua_dostring@@Base+0x135>
  f8b08e:	eb 07                	jmp    f8b097 <lua_dostring@@Base+0x1757>
  f8b090:	b8 00 00 00 00       	mov    eax,0x0
  f8b095:	eb 04                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b097:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b09b:	c9                   	leave
  f8b09c:	c3                   	ret
  f8b09d:	90                   	nop
  f8b09e:	90                   	nop
  f8b09f:	90                   	nop
  f8b0a0:	55                   	push   rbp
  f8b0a1:	48 89 e5             	mov    rbp,rsp
  f8b0a4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8b0a8:	48 c7 45 f8 04 00 00 	mov    QWORD PTR [rbp-0x8],0x4
  f8b0af:	00 
  f8b0b0:	eb 04                	jmp    f8b0b6 <lua_dostring@@Base+0x1776>
  f8b0b2:	48 d1 65 f8          	shl    QWORD PTR [rbp-0x8],1
  f8b0b6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0ba:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8b0be:	76 f2                	jbe    f8b0b2 <lua_dostring@@Base+0x1772>
  f8b0c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0c4:	c9                   	leave
  f8b0c5:	c3                   	ret

# protected initialization normal callback body

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e38b <lua_dostring@@Base+0x4a4b>:
  f8e38b:	55                   	push   rbp
  f8e38c:	48 89 e5             	mov    rbp,rsp
  f8e38f:	53                   	push   rbx
  f8e390:	48 83 ec 28          	sub    rsp,0x28
  f8e394:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8e398:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8e39c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e3a3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8e3a7:	8b 00                	mov    eax,DWORD PTR [rax]
  f8e3a9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8e3ac:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  f8e3b0:	75 09                	jne    f8e3bb <lua_dostring@@Base+0x4a7b>
  f8e3b2:	c7 45 ec 00 04 00 00 	mov    DWORD PTR [rbp-0x14],0x400
  f8e3b9:	eb 04                	jmp    f8e3bf <lua_dostring@@Base+0x4a7f>
  f8e3bb:	83 45 ec 14          	add    DWORD PTR [rbp-0x14],0x14
  f8e3bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3c3:	c7 80 dc 00 00 00 00 	mov    DWORD PTR [rax+0xdc],0x1400
  f8e3ca:	14 00 00 
  f8e3cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3d1:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e3d7:	48 63 d0             	movsxd rdx,eax
  f8e3da:	48 89 d0             	mov    rax,rdx
  f8e3dd:	48 01 c0             	add    rax,rax
  f8e3e0:	48 01 d0             	add    rax,rdx
  f8e3e3:	48 c1 e0 03          	shl    rax,0x3
  f8e3e7:	48 89 c2             	mov    rdx,rax
  f8e3ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3ee:	be 00 00 00 00       	mov    esi,0x0
  f8e3f3:	48 89 c7             	mov    rdi,rax
  f8e3f6:	e8 0d cc ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e3fb:	48 89 c2             	mov    rdx,rax
  f8e3fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e402:	48 89 90 e0 00 00 00 	mov    QWORD PTR [rax+0xe0],rdx
  f8e409:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e410:	e9 a9 00 00 00       	jmp    f8e4be <lua_dostring@@Base+0x4b7e>
  f8e415:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e419:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e420:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e423:	48 63 d0             	movsxd rdx,eax
  f8e426:	48 89 d0             	mov    rax,rdx
  f8e429:	48 01 c0             	add    rax,rax
  f8e42c:	48 01 d0             	add    rax,rdx
  f8e42f:	48 c1 e0 03          	shl    rax,0x3
  f8e433:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e437:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f8e43e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e442:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e449:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e44c:	48 63 d0             	movsxd rdx,eax
  f8e44f:	48 89 d0             	mov    rax,rdx
  f8e452:	48 01 c0             	add    rax,rax
  f8e455:	48 01 d0             	add    rax,rdx
  f8e458:	48 c1 e0 03          	shl    rax,0x3
  f8e45c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e460:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  f8e467:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e46b:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e472:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e475:	48 63 d0             	movsxd rdx,eax
  f8e478:	48 89 d0             	mov    rax,rdx
  f8e47b:	48 01 c0             	add    rax,rax
  f8e47e:	48 01 d0             	add    rax,rdx
  f8e481:	48 c1 e0 03          	shl    rax,0x3
  f8e485:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e489:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f8e490:	00 
  f8e491:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e495:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e49c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e49f:	48 63 d0             	movsxd rdx,eax
  f8e4a2:	48 89 d0             	mov    rax,rdx
  f8e4a5:	48 01 c0             	add    rax,rax
  f8e4a8:	48 01 d0             	add    rax,rdx
  f8e4ab:	48 c1 e0 03          	shl    rax,0x3
  f8e4af:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e4b3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8e4ba:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  f8e4be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4c2:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e4c8:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  f8e4cb:	0f 8f 44 ff ff ff    	jg     f8e415 <lua_dostring@@Base+0x4ad5>
  f8e4d1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4d5:	48 8b 98 e0 00 00 00 	mov    rbx,QWORD PTR [rax+0xe0]
  f8e4dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4e0:	be 10 00 00 00       	mov    esi,0x10
  f8e4e5:	48 89 c7             	mov    rdi,rax
  f8e4e8:	e8 fb 11 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f8e4ed:	48 89 03             	mov    QWORD PTR [rbx],rax
  f8e4f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4f4:	c7 80 d4 00 00 00 01 	mov    DWORD PTR [rax+0xd4],0x1
  f8e4fb:	00 00 00 
  f8e4fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e502:	c7 80 d8 00 00 00 00 	mov    DWORD PTR [rax+0xd8],0x0
  f8e509:	00 00 00 
  f8e50c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f8e50f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e513:	89 d6                	mov    esi,edx
  f8e515:	48 89 c7             	mov    rdi,rax
  f8e518:	e8 03 a7 ff ff       	call   f88c20 <lua_settraphook@@Base+0x1ae2>
  f8e51d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e521:	48 89 c7             	mov    rdi,rax
  f8e524:	e8 6b 04 00 00       	call   f8e994 <lua_dostring@@Base+0x5054>
  f8e529:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e52d:	48 89 c7             	mov    rdi,rax
  f8e530:	e8 8f f0 00 00       	call   f9d5c4 <lua_dostring@@Base+0x13c84>
  f8e535:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e539:	48 89 c7             	mov    rdi,rax
  f8e53c:	e8 ff 18 00 00       	call   f8fe40 <lua_dostring@@Base+0x6500>
  f8e541:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e545:	48 89 c7             	mov    rdi,rax
  f8e548:	e8 62 7c ff ff       	call   f861af <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x486b>
  f8e54d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e551:	be 01 00 00 00       	mov    esi,0x1
  f8e556:	48 89 c7             	mov    rdi,rax
  f8e559:	e8 19 7f ff ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>
  f8e55e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e562:	ba 00 00 00 00       	mov    edx,0x0
  f8e567:	48 8d 35 ba fd ff ff 	lea    rsi,[rip+0xfffffffffffffdba]        # f8e328 <lua_dostring@@Base+0x49e8>
  f8e56e:	48 89 c7             	mov    rdi,rax
  f8e571:	e8 bf 75 ff ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f8e576:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e57a:	48 8d 35 67 12 5f 00 	lea    rsi,[rip+0x5f1267]        # 157f7e8 <luaO_nilobject@@Base+0x378>
  f8e581:	48 89 c7             	mov    rdi,rax
  f8e584:	e8 9a 7c ff ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f8e589:	48 83 c4 28          	add    rsp,0x28
  f8e58d:	5b                   	pop    rbx
  f8e58e:	c9                   	leave
  f8e58f:	c3                   	ret

# receiver table root, tag pointer/index and accounting initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e650 <lua_dostring@@Base+0x4d10>:
  f8e650:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e654:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  f8e65b:	00 
  f8e65c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e660:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  f8e667:	00 00 00 00 
  f8e66b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e66f:	c7 80 90 00 00 00 ff 	mov    DWORD PTR [rax+0x90],0xffffffff
  f8e676:	ff ff ff 
  f8e679:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e67d:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  f8e684:	00 00 00 00 
  f8e688:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e68c:	c7 80 a0 00 00 00 00 	mov    DWORD PTR [rax+0xa0],0x0
  f8e693:	00 00 00 
  f8e696:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e69a:	c7 80 a4 00 00 00 ff 	mov    DWORD PTR [rax+0xa4],0xffffffff
  f8e6a1:	ff ff ff 
  f8e6a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6a8:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf0
  f8e6af:	f0 00 00 00 

# protected callback call, failure close and threshold store

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e725 <lua_dostring@@Base+0x4de5>:
  f8e725:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f8e729:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e72d:	48 8d 35 57 fc ff ff 	lea    rsi,[rip+0xfffffffffffffc57]        # f8e38b <lua_dostring@@Base+0x4a4b>
  f8e734:	48 89 c7             	mov    rdi,rax
  f8e737:	e8 61 b4 ff ff       	call   f89b9d <lua_dostring@@Base+0x25d>
  f8e73c:	85 c0                	test   eax,eax
  f8e73e:	74 13                	je     f8e753 <lua_dostring@@Base+0x4e13>
  f8e740:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e744:	48 89 c7             	mov    rdi,rax
  f8e747:	e8 27 00 00 00       	call   f8e773 <lua_dostring@@Base+0x4e33>
  f8e74c:	b8 00 00 00 00       	mov    eax,0x0
  f8e751:	eb 1e                	jmp    f8e771 <lua_dostring@@Base+0x4e31>
  f8e753:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e757:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8e75e:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  f8e762:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e766:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  f8e76d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e771:	c9                   	leave
  f8e772:	c3                   	ret
