# Bounded original evidence. Nearby symbol+offset labels are not original function names.

# complete string lookup and allocation

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ed61 <lua_dostring@@Base+0x5421>:
  f8ed61:	55                   	push   rbp
  f8ed62:	48 89 e5             	mov    rbp,rsp
  f8ed65:	53                   	push   rbx
  f8ed66:	48 83 ec 48          	sub    rsp,0x48
  f8ed6a:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f8ed6e:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f8ed72:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f8ed76:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ed7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8ed7e:	48 89 d6             	mov    rsi,rdx
  f8ed81:	48 89 c7             	mov    rdi,rax
  f8ed84:	e8 46 fd ff ff       	call   f8eacf <lua_dostring@@Base+0x518f>
  f8ed89:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f8ed8d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ed91:	89 c2                	mov    edx,eax
  f8ed93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ed97:	8b 40 58             	mov    eax,DWORD PTR [rax+0x58]
  f8ed9a:	83 e8 01             	sub    eax,0x1
  f8ed9d:	21 d0                	and    eax,edx
  f8ed9f:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f8eda2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eda6:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  f8edaa:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8edad:	48 63 d2             	movsxd rdx,edx
  f8edb0:	48 c1 e2 03          	shl    rdx,0x3
  f8edb4:	48 01 d0             	add    rax,rdx
  f8edb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8edba:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8edbe:	eb 42                	jmp    f8ee02 <lua_dostring@@Base+0x54c2>
  f8edc0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edc4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8edc8:	48 3b 45 b8          	cmp    rax,QWORD PTR [rbp-0x48]
  f8edcc:	75 28                	jne    f8edf6 <lua_dostring@@Base+0x54b6>
  f8edce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edd2:	48 8d 48 24          	lea    rcx,[rax+0x24]
  f8edd6:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8edda:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8edde:	48 89 ce             	mov    rsi,rcx
  f8ede1:	48 89 c7             	mov    rdi,rax
  f8ede4:	e8 af d2 4b ff       	call   44c098 <memcmp@plt>
  f8ede9:	85 c0                	test   eax,eax
  f8edeb:	75 09                	jne    f8edf6 <lua_dostring@@Base+0x54b6>
  f8eded:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edf1:	e9 d1 00 00 00       	jmp    f8eec7 <lua_dostring@@Base+0x5587>
  f8edf6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8edfa:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8edfe:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ee02:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8ee07:	75 b7                	jne    f8edc0 <lua_dostring@@Base+0x5480>
  f8ee09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ee0d:	48 8d 50 25          	lea    rdx,[rax+0x25]
  f8ee11:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee15:	be 00 00 00 00       	mov    esi,0x0
  f8ee1a:	48 89 c7             	mov    rdi,rax
  f8ee1d:	e8 e6 c1 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8ee22:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8ee26:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee2a:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  f8ee31:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee35:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  f8ee3c:	00 
  f8ee3d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee41:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ee45:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8ee49:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee4d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f8ee51:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ee54:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee58:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f8ee5f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ee63:	48 8d 48 24          	lea    rcx,[rax+0x24]
  f8ee67:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f8ee6b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f8ee6f:	48 89 c6             	mov    rsi,rax
  f8ee72:	48 89 cf             	mov    rdi,rcx
  f8ee75:	e8 4e d1 4b ff       	call   44bfc8 <memcpy@plt>
  f8ee7a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ee7e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8ee82:	c6 44 02 24 00       	mov    BYTE PTR [rdx+rax*1+0x24],0x0
  f8ee87:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee8b:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8ee92:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  f8ee96:	48 8d 50 25          	lea    rdx,[rax+0x25]
  f8ee9a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8ee9e:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8eea5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eea9:	48 8d 58 58          	lea    rbx,[rax+0x58]
  f8eead:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f8eeb0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8eeb4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8eeb8:	48 89 de             	mov    rsi,rbx
  f8eebb:	48 89 c7             	mov    rdi,rax
  f8eebe:	e8 f6 fd ff ff       	call   f8ecb9 <lua_dostring@@Base+0x5379>
  f8eec3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8eec7:	48 83 c4 48          	add    rsp,0x48
  f8eecb:	5b                   	pop    rbx
  f8eecc:	c9                   	leave
  f8eecd:	c3                   	ret

# complete linked insertion and resize predicate

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ecb9 <lua_dostring@@Base+0x5379>:
  f8ecb9:	55                   	push   rbp
  f8ecba:	48 89 e5             	mov    rbp,rsp
  f8ecbd:	48 83 ec 20          	sub    rsp,0x20
  f8ecc1:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8ecc5:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8ecc9:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f8eccd:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  f8ecd0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ecd4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ecd8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8ecdb:	48 63 d2             	movsxd rdx,edx
  f8ecde:	48 c1 e2 03          	shl    rdx,0x3
  f8ece2:	48 01 d0             	add    rax,rdx
  f8ece5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8ece8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ecec:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8ecf0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ecf4:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ecf8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8ecfb:	48 63 d2             	movsxd rdx,edx
  f8ecfe:	48 c1 e2 03          	shl    rdx,0x3
  f8ed02:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f8ed06:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8ed0a:	48 89 02             	mov    QWORD PTR [rdx],rax
  f8ed0d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed11:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ed15:	48 8d 50 01          	lea    rdx,[rax+0x1]
  f8ed19:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed1d:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8ed21:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed25:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8ed29:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed2d:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed2f:	48 98                	cdqe
  f8ed31:	48 39 c2             	cmp    rdx,rax
  f8ed34:	76 29                	jbe    f8ed5f <lua_dostring@@Base+0x541f>
  f8ed36:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed3a:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed3c:	3d fd ff ff 3f       	cmp    eax,0x3ffffffd
  f8ed41:	7f 1c                	jg     f8ed5f <lua_dostring@@Base+0x541f>
  f8ed43:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8ed47:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ed49:	8d 14 00             	lea    edx,[rax+rax*1]
  f8ed4c:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f8ed50:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ed54:	48 89 ce             	mov    rsi,rcx
  f8ed57:	48 89 c7             	mov    rdi,rax
  f8ed5a:	e8 db fd ff ff       	call   f8eb3a <lua_dostring@@Base+0x51fa>
  f8ed5f:	c9                   	leave
  f8ed60:	c3                   	ret

# complete resize; managed implementation admits only original receiver+58 string branch

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eb3a <lua_dostring@@Base+0x51fa>:
  f8eb3a:	55                   	push   rbp
  f8eb3b:	48 89 e5             	mov    rbp,rsp
  f8eb3e:	53                   	push   rbx
  f8eb3f:	48 83 ec 58          	sub    rsp,0x58
  f8eb43:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f8eb47:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f8eb4b:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  f8eb4e:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  f8eb51:	48 98                	cdqe
  f8eb53:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  f8eb5a:	00 
  f8eb5b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8eb5f:	be 00 00 00 00       	mov    esi,0x0
  f8eb64:	48 89 c7             	mov    rdi,rax
  f8eb67:	e8 9c c4 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8eb6c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  f8eb70:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  f8eb77:	eb 18                	jmp    f8eb91 <lua_dostring@@Base+0x5251>
  f8eb79:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  f8eb7c:	48 98                	cdqe
  f8eb7e:	48 c1 e0 03          	shl    rax,0x3
  f8eb82:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8eb86:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8eb8d:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  f8eb91:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  f8eb94:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  f8eb97:	7c e0                	jl     f8eb79 <lua_dostring@@Base+0x5239>
  f8eb99:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  f8eba0:	e9 9f 00 00 00       	jmp    f8ec44 <lua_dostring@@Base+0x5304>
  f8eba5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8eba9:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8ebad:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  f8ebb0:	48 63 d2             	movsxd rdx,edx
  f8ebb3:	48 c1 e2 03          	shl    rdx,0x3
  f8ebb7:	48 01 d0             	add    rax,rdx
  f8ebba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ebbd:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f8ebc1:	eb 76                	jmp    f8ec39 <lua_dostring@@Base+0x52f9>
  f8ebc3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebc7:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f8ebcb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f8ebcf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ebd3:	48 83 c0 58          	add    rax,0x58
  f8ebd7:	48 3b 45 b0          	cmp    rax,QWORD PTR [rbp-0x50]
  f8ebdb:	75 09                	jne    f8ebe6 <lua_dostring@@Base+0x52a6>
  f8ebdd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebe1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ebe4:	eb 0c                	jmp    f8ebf2 <lua_dostring@@Base+0x52b2>
  f8ebe6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ebea:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8ebee:	48 c1 e8 03          	shr    rax,0x3
  f8ebf2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f8ebf6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8ebfa:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f8ebfd:	83 ea 01             	sub    edx,0x1
  f8ec00:	21 d0                	and    eax,edx
  f8ec02:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8ec05:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8ec08:	48 98                	cdqe
  f8ec0a:	48 c1 e0 03          	shl    rax,0x3
  f8ec0e:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8ec12:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8ec15:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8ec19:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8ec1d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8ec20:	48 98                	cdqe
  f8ec22:	48 c1 e0 03          	shl    rax,0x3
  f8ec26:	48 03 45 c0          	add    rax,QWORD PTR [rbp-0x40]
  f8ec2a:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8ec2e:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8ec31:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8ec35:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f8ec39:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f8ec3e:	75 83                	jne    f8ebc3 <lua_dostring@@Base+0x5283>
  f8ec40:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  f8ec44:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec48:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ec4a:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f8ec4d:	0f 8f 52 ff ff ff    	jg     f8eba5 <lua_dostring@@Base+0x5265>
  f8ec53:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec57:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
  f8ec5b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec5f:	ba 00 00 00 00       	mov    edx,0x0
  f8ec64:	48 89 ce             	mov    rsi,rcx
  f8ec67:	48 89 c7             	mov    rdi,rax
  f8ec6a:	e8 99 c3 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8ec6f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec73:	48 8b 90 b0 00 00 00 	mov    rdx,QWORD PTR [rax+0xb0]
  f8ec7a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ec7e:	8b 00                	mov    eax,DWORD PTR [rax]
  f8ec80:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  f8ec83:	89 cb                	mov    ebx,ecx
  f8ec85:	29 c3                	sub    ebx,eax
  f8ec87:	89 d8                	mov    eax,ebx
  f8ec89:	48 98                	cdqe
  f8ec8b:	48 c1 e0 03          	shl    rax,0x3
  f8ec8f:	48 01 c2             	add    rdx,rax
  f8ec92:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f8ec96:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ec9d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8eca1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f8eca4:	89 10                	mov    DWORD PTR [rax],edx
  f8eca6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f8ecaa:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  f8ecae:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8ecb2:	48 83 c4 58          	add    rsp,0x58
  f8ecb6:	5b                   	pop    rbx
  f8ecb7:	c9                   	leave
  f8ecb8:	c3                   	ret

# already published exact hash

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8eacf <lua_dostring@@Base+0x518f>:
  f8eacf:	55                   	push   rbp
  f8ead0:	48 89 e5             	mov    rbp,rsp
  f8ead3:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8ead7:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8eadb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eadf:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8eae3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eae7:	48 c1 e8 05          	shr    rax,0x5
  f8eaeb:	48 83 c8 01          	or     rax,0x1
  f8eaef:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8eaf3:	eb 35                	jmp    f8eb2a <lua_dostring@@Base+0x51ea>
  f8eaf5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eaf9:	48 89 c2             	mov    rdx,rax
  f8eafc:	48 c1 e2 05          	shl    rdx,0x5
  f8eb00:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb04:	48 c1 e8 02          	shr    rax,0x2
  f8eb08:	48 01 c2             	add    rdx,rax
  f8eb0b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8eb0f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f8eb12:	0f b6 c0             	movzx  eax,al
  f8eb15:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8eb19:	48 31 45 f0          	xor    QWORD PTR [rbp-0x10],rax
  f8eb1d:	48 83 45 e8 01       	add    QWORD PTR [rbp-0x18],0x1
  f8eb22:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8eb26:	48 29 45 e0          	sub    QWORD PTR [rbp-0x20],rax
  f8eb2a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8eb2e:	48 3b 45 f8          	cmp    rax,QWORD PTR [rbp-0x8]
  f8eb32:	73 c1                	jae    f8eaf5 <lua_dostring@@Base+0x51b5>
  f8eb34:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8eb38:	c9                   	leave
  f8eb39:	c3                   	ret

# unimplemented C-string wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f065 <lua_dostring@@Base+0x5725>:
  f8f065:	55                   	push   rbp
  f8f066:	48 89 e5             	mov    rbp,rsp
  f8f069:	48 83 ec 10          	sub    rsp,0x10
  f8f06d:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8f071:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8f075:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8f079:	48 89 c7             	mov    rdi,rax
  f8f07c:	e8 57 c3 4b ff       	call   44b3d8 <strlen@plt>
  f8f081:	48 89 c2             	mov    rdx,rax
  f8f084:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  f8f088:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f08c:	48 89 ce             	mov    rsi,rcx
  f8f08f:	48 89 c7             	mov    rdi,rax
  f8f092:	e8 ca fc ff ff       	call   f8ed61 <lua_dostring@@Base+0x5421>
  f8f097:	c9                   	leave
  f8f098:	c3                   	ret

# unimplemented eighteen-keyword caller

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9d5c4 <lua_dostring@@Base+0x13c84>:
  f9d5c4:	55                   	push   rbp
  f9d5c5:	48 89 e5             	mov    rbp,rsp
  f9d5c8:	48 83 ec 20          	sub    rsp,0x20
  f9d5cc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f9d5d0:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f9d5d7:	eb 3f                	jmp    f9d618 <lua_dostring@@Base+0x13cd8>
  f9d5d9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f9d5dc:	48 98                	cdqe
  f9d5de:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  f9d5e5:	00 
  f9d5e6:	48 8d 05 93 0e c8 00 	lea    rax,[rip+0xc80e93]        # 1c1e480 <luaT_eventname@@Base+0x7e0>
  f9d5ed:	48 8b 14 02          	mov    rdx,QWORD PTR [rdx+rax*1]
  f9d5f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9d5f5:	48 89 d6             	mov    rsi,rdx
  f9d5f8:	48 89 c7             	mov    rdi,rax
  f9d5fb:	e8 65 1a ff ff       	call   f8f065 <lua_dostring@@Base+0x5725>
  f9d600:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f9d604:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f9d607:	83 c0 03             	add    eax,0x3
  f9d60a:	0f b6 d0             	movzx  edx,al
  f9d60d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f9d611:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  f9d614:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  f9d618:	83 7d f4 11          	cmp    DWORD PTR [rbp-0xc],0x11
  f9d61c:	7e bb                	jle    f9d5d9 <lua_dostring@@Base+0x13c99>
  f9d61e:	c9                   	leave
  f9d61f:	c3                   	ret

# already audited allocator normal and error boundary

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

# actual empty two-bucket producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e994 <lua_dostring@@Base+0x5054>:
  f8e994:	55                   	push   rbp
  f8e995:	48 89 e5             	mov    rbp,rsp
  f8e998:	48 83 ec 10          	sub    rsp,0x10
  f8e99c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8e9a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9a4:	ba 08 00 00 00       	mov    edx,0x8
  f8e9a9:	be 00 00 00 00       	mov    esi,0x0
  f8e9ae:	48 89 c7             	mov    rdi,rax
  f8e9b1:	e8 52 c6 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e9b6:	48 89 c2             	mov    rdx,rax
  f8e9b9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9bd:	48 89 50 68          	mov    QWORD PTR [rax+0x68],rdx
  f8e9c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9c5:	ba 08 00 00 00       	mov    edx,0x8
  f8e9ca:	be 00 00 00 00       	mov    esi,0x0
  f8e9cf:	48 89 c7             	mov    rdi,rax
  f8e9d2:	e8 31 c6 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e9d7:	48 89 c2             	mov    rdx,rax
  f8e9da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9de:	48 89 90 80 00 00 00 	mov    QWORD PTR [rax+0x80],rdx
  f8e9e5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9e9:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8e9f0:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f8e9f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e9f8:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8e9ff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea03:	c7 40 70 01 00 00 00 	mov    DWORD PTR [rax+0x70],0x1
  f8ea0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea0e:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  f8ea11:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea15:	89 50 58             	mov    DWORD PTR [rax+0x58],edx
  f8ea18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea1c:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  f8ea23:	00 
  f8ea24:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea28:	48 8b 50 78          	mov    rdx,QWORD PTR [rax+0x78]
  f8ea2c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea30:	48 89 50 60          	mov    QWORD PTR [rax+0x60],rdx
  f8ea34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea38:	48 8b 50 68          	mov    rdx,QWORD PTR [rax+0x68]
  f8ea3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea40:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  f8ea47:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8ea4e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8ea51:	48 89 02             	mov    QWORD PTR [rdx],rax
  f8ea54:	c9                   	leave
  f8ea55:	c3                   	ret
