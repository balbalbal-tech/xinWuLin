# Original scoped evidence; nearby symbol+offset labels are not recovered function names.

# complete string identity lookup

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f2c6 <lua_dostring@@Base+0x5986>:
  f8f2c6:	55                   	push   rbp
  f8f2c7:	48 89 e5             	mov    rbp,rsp
  f8f2ca:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f2ce:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8f2d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f2d6:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f2d9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f2dd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8f2e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f2e4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f2e7:	83 e8 01             	sub    eax,0x1
  f8f2ea:	48 98                	cdqe
  f8f2ec:	48 21 c2             	and    rdx,rax
  f8f2ef:	48 89 d0             	mov    rax,rdx
  f8f2f2:	48 c1 e0 02          	shl    rax,0x2
  f8f2f6:	48 01 d0             	add    rax,rdx
  f8f2f9:	48 c1 e0 03          	shl    rax,0x3
  f8f2fd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f301:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f305:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f309:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f30b:	83 f8 03             	cmp    eax,0x3
  f8f30e:	75 18                	jne    f8f328 <lua_dostring@@Base+0x59e8>
  f8f310:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f314:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f318:	48 3b 45 e0          	cmp    rax,QWORD PTR [rbp-0x20]
  f8f31c:	75 0a                	jne    f8f328 <lua_dostring@@Base+0x59e8>
  f8f31e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f322:	48 83 c0 10          	add    rax,0x10
  f8f326:	eb 1a                	jmp    f8f342 <lua_dostring@@Base+0x5a02>
  f8f328:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f32c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8f330:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f334:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8f339:	75 ca                	jne    f8f305 <lua_dostring@@Base+0x59c5>
  f8f33b:	48 8b 05 d6 d7 ef 00 	mov    rax,QWORD PTR [rip+0xefd7d6]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f8f342:	c9                   	leave
  f8f343:	c3                   	ret


# complete setter; only string-key nil-main or existing identity branches implemented

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f9bc <lua_dostring@@Base+0x607c>:
  f8f9bc:	55                   	push   rbp
  f8f9bd:	48 89 e5             	mov    rbp,rsp
  f8f9c0:	48 83 ec 40          	sub    rsp,0x40
  f8f9c4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f9c8:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f9cc:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8f9d0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8f9d4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f9d8:	48 89 d6             	mov    rsi,rdx
  f8f9db:	48 89 c7             	mov    rdi,rax
  f8f9de:	e8 f9 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8f9e3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f9e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f9eb:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8f9ef:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8f9f4:	75 13                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8f9f6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f9fa:	48 8d 35 17 fe 5e 00 	lea    rsi,[rip+0x5efe17]        # 157f818 <luaO_nilobject@@Base+0x3a8>
  f8fa01:	48 89 c7             	mov    rdi,rax
  f8fa04:	e8 2f a0 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8fa09:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fa0d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8fa11:	48 89 d6             	mov    rsi,rdx
  f8fa14:	48 89 c7             	mov    rdi,rax
  f8fa17:	e8 aa b6 ff ff       	call   f8b0c6 <lua_dostring@@Base+0x1786>
  f8fa1c:	85 c0                	test   eax,eax
  f8fa1e:	74 0d                	je     f8fa2d <lua_dostring@@Base+0x60ed>
  f8fa20:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa24:	48 83 c0 10          	add    rax,0x10
  f8fa28:	e9 69 01 00 00       	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fa2d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa31:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa35:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa39:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8fa3e:	75 c9                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8fa40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa44:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fa46:	83 f8 01             	cmp    eax,0x1
  f8fa49:	0f 84 c3 00 00 00    	je     f8fb12 <lua_dostring@@Base+0x61d2>
  f8fa4f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa53:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fa57:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa5b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa5f:	48 3b 45 f0          	cmp    rax,QWORD PTR [rbp-0x10]
  f8fa63:	0f 86 85 00 00 00    	jbe    f8faee <lua_dostring@@Base+0x61ae>
  f8fa69:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8fa6d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa71:	48 89 d6             	mov    rsi,rdx
  f8fa74:	48 89 c7             	mov    rdi,rax
  f8fa77:	e8 60 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8fa7c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa84:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8fa88:	74 64                	je     f8faee <lua_dostring@@Base+0x61ae>
  f8fa8a:	eb 0c                	jmp    f8fa98 <lua_dostring@@Base+0x6158>
  f8fa8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa90:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa94:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa9c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8faa0:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8faa4:	75 e6                	jne    f8fa8c <lua_dostring@@Base+0x614c>
  f8faa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8faaa:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8faae:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fab2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fab6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8faba:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fabd:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fac0:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  f8fac4:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  f8fac8:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  f8facc:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  f8fad0:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  f8fad4:	48 89 48 18          	mov    QWORD PTR [rax+0x18],rcx
  f8fad8:	48 8b 52 20          	mov    rdx,QWORD PTR [rdx+0x20]
  f8fadc:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fae0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fae4:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f8faeb:	00 
  f8faec:	eb 24                	jmp    f8fb12 <lua_dostring@@Base+0x61d2>
  f8faee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8faf2:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  f8faf6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fafa:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fafe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb02:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fb06:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fb0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fb0e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8fb12:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb16:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb1a:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fb1d:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fb20:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f8fb24:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8fb28:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb2c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb30:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fb32:	83 f8 01             	cmp    eax,0x1
  f8fb35:	75 0a                	jne    f8fb41 <lua_dostring@@Base+0x6201>
  f8fb37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb3b:	48 83 c0 10          	add    rax,0x10
  f8fb3f:	eb 55                	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fb41:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb45:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f8fb49:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb4d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8fb50:	48 39 c2             	cmp    rdx,rax
  f8fb53:	74 16                	je     f8fb6b <lua_dostring@@Base+0x622b>
  f8fb55:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb59:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb5d:	48 8d 50 d8          	lea    rdx,[rax-0x28]
  f8fb61:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb65:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8fb69:	eb bd                	jmp    f8fb28 <lua_dostring@@Base+0x61e8>
  f8fb6b:	90                   	nop
  f8fb6c:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8fb70:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb74:	48 89 d6             	mov    rsi,rdx
  f8fb77:	48 89 c7             	mov    rdi,rax
  f8fb7a:	e8 fc fc ff ff       	call   f8f87b <lua_dostring@@Base+0x5f3b>
  f8fb7f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb83:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8fb87:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb8b:	48 89 ce             	mov    rsi,rcx
  f8fb8e:	48 89 c7             	mov    rdi,rax
  f8fb91:	e8 26 fe ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f8fb96:	c9                   	leave
  f8fb97:	c3                   	ret


# main-position selector; only source string3 branch admitted

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f0dc <lua_dostring@@Base+0x579c>:
  f8f0dc:	55                   	push   rbp
  f8f0dd:	48 89 e5             	mov    rbp,rsp
  f8f0e0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f0e4:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8f0e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f0ec:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f0ee:	83 f8 07             	cmp    eax,0x7
  f8f0f1:	0f 87 8d 00 00 00    	ja     f8f184 <lua_dostring@@Base+0x5844>
  f8f0f7:	89 c0                	mov    eax,eax
  f8f0f9:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8f100:	00 
  f8f101:	48 8d 05 f0 06 5f 00 	lea    rax,[rip+0x5f06f0]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f108:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8f10b:	48 63 d0             	movsxd rdx,eax
  f8f10e:	48 8d 05 e3 06 5f 00 	lea    rax,[rip+0x5f06e3]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f115:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8f119:	ff e0                	jmp    rax
  f8f11b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f11f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f123:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f127:	eb 62                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f129:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f12d:	f2 0f 10 40 08       	movsd  xmm0,QWORD PTR [rax+0x8]
  f8f132:	f2 48 0f 2c c0       	cvttsd2si rax,xmm0
  f8f137:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f13b:	eb 4e                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f13d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f141:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f145:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f148:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f14c:	eb 3d                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f14e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f152:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f156:	48 c1 e8 03          	shr    rax,0x3
  f8f15a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f15e:	eb 2b                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f160:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f164:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f168:	48 c1 e8 03          	shr    rax,0x3
  f8f16c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f170:	eb 19                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f172:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f176:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f17a:	48 c1 e8 03          	shr    rax,0x3
  f8f17e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f182:	eb 07                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f184:	b8 00 00 00 00       	mov    eax,0x0
  f8f189:	eb 2c                	jmp    f8f1b7 <lua_dostring@@Base+0x5877>
  f8f18b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f18f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f192:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f196:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f199:	83 e8 01             	sub    eax,0x1
  f8f19c:	48 98                	cdqe
  f8f19e:	48 89 c2             	mov    rdx,rax
  f8f1a1:	48 23 55 f8          	and    rdx,QWORD PTR [rbp-0x8]
  f8f1a5:	48 89 d0             	mov    rax,rdx
  f8f1a8:	48 c1 e0 02          	shl    rax,0x2
  f8f1ac:	48 01 d0             	add    rax,rdx
  f8f1af:	48 c1 e0 03          	shl    rax,0x3
  f8f1b3:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f1b7:	c9                   	leave
  f8f1b8:	c3                   	ret


# typed equality; only type mismatch and string3 identity admitted

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b0c6 <lua_dostring@@Base+0x1786>:
  f8b0c6:	55                   	push   rbp
  f8b0c7:	48 89 e5             	mov    rbp,rsp
  f8b0ca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8b0ce:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8b0d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0d6:	8b 10                	mov    edx,DWORD PTR [rax]
  f8b0d8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b0dc:	8b 00                	mov    eax,DWORD PTR [rax]
  f8b0de:	39 c2                	cmp    edx,eax
  f8b0e0:	74 0a                	je     f8b0ec <lua_dostring@@Base+0x17ac>
  f8b0e2:	b8 00 00 00 00       	mov    eax,0x0
  f8b0e7:	e9 c7 00 00 00       	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b0ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0f0:	8b 00                	mov    eax,DWORD PTR [rax]
  f8b0f2:	83 f8 07             	cmp    eax,0x7
  f8b0f5:	0f 87 b3 00 00 00    	ja     f8b1ae <lua_dostring@@Base+0x186e>
  f8b0fb:	89 c0                	mov    eax,eax
  f8b0fd:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8b104:	00 
  f8b105:	48 8d 05 b0 43 5f 00 	lea    rax,[rip+0x5f43b0]        # 157f4bc <luaO_nilobject@@Base+0x4c>
  f8b10c:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8b10f:	48 63 d0             	movsxd rdx,eax
  f8b112:	48 8d 05 a3 43 5f 00 	lea    rax,[rip+0x5f43a3]        # 157f4bc <luaO_nilobject@@Base+0x4c>
  f8b119:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8b11d:	ff e0                	jmp    rax
  f8b11f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b123:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b127:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b12b:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b12f:	48 39 c2             	cmp    rdx,rax
  f8b132:	0f 94 c0             	sete   al
  f8b135:	0f b6 c0             	movzx  eax,al
  f8b138:	eb 79                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b13a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b13e:	f2 0f 10 40 08       	movsd  xmm0,QWORD PTR [rax+0x8]
  f8b143:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b147:	f2 0f 10 48 08       	movsd  xmm1,QWORD PTR [rax+0x8]
  f8b14c:	66 0f 2e c1          	ucomisd xmm0,xmm1
  f8b150:	0f 94 c0             	sete   al
  f8b153:	0f 9b c2             	setnp  dl
  f8b156:	21 d0                	and    eax,edx
  f8b158:	0f b6 c0             	movzx  eax,al
  f8b15b:	eb 56                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b15d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b161:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b165:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b169:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b16d:	48 39 c2             	cmp    rdx,rax
  f8b170:	0f 94 c0             	sete   al
  f8b173:	0f b6 c0             	movzx  eax,al
  f8b176:	eb 3b                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b178:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b17c:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b180:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b184:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b188:	48 39 c2             	cmp    rdx,rax
  f8b18b:	0f 94 c0             	sete   al
  f8b18e:	0f b6 c0             	movzx  eax,al
  f8b191:	eb 20                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b193:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b197:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b19b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b19f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b1a3:	48 39 c2             	cmp    rdx,rax
  f8b1a6:	0f 94 c0             	sete   al
  f8b1a9:	0f b6 c0             	movzx  eax,al
  f8b1ac:	eb 05                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b1ae:	b8 01 00 00 00       	mov    eax,0x1
  f8b1b3:	c9                   	leave
  f8b1b4:	c3                   	ret


# caller local key and actual returned value copy

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f92d15 <lua_dostring@@Base+0x93d5>:
  f92d15:	c7 45 c0 03 00 00 00 	mov    DWORD PTR [rbp-0x40],0x3
  f92d1c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f92d20:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  f92d24:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f92d28:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f92d2c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d30:	48 89 ce             	mov    rsi,rcx
  f92d33:	48 89 c7             	mov    rdi,rax
  f92d36:	e8 81 cc ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f92d3b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f92d3f:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f92d42:	48 83 ea 10          	sub    rdx,0x10
  f92d46:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92d49:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92d4c:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92d50:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx

