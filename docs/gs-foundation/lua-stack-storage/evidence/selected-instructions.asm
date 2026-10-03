# Bounded original evidence. Nearby symbol+offset labels are not original function names.

# complete finite stack initializer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f88c20 <lua_settraphook@@Base+0x1ae2>:
  f88c20:	55                   	push   rbp
  f88c21:	48 89 e5             	mov    rbp,rsp
  f88c24:	48 83 ec 10          	sub    rsp,0x10
  f88c28:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f88c2c:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f88c2f:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f88c32:	83 c0 28             	add    eax,0x28
  f88c35:	48 98                	cdqe
  f88c37:	48 89 c2             	mov    rdx,rax
  f88c3a:	48 c1 e2 04          	shl    rdx,0x4
  f88c3e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c42:	be 00 00 00 00       	mov    esi,0x0
  f88c47:	48 89 c7             	mov    rdi,rax
  f88c4a:	e8 b9 23 00 00       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f88c4f:	48 89 c2             	mov    rdx,rax
  f88c52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c56:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f88c5a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c5e:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f88c65:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f88c68:	48 63 d2             	movsxd rdx,edx
  f88c6b:	48 c1 e2 04          	shl    rdx,0x4
  f88c6f:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f88c73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c77:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f88c7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c82:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f88c86:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f88c89:	48 63 d2             	movsxd rdx,edx
  f88c8c:	48 83 ea 01          	sub    rdx,0x1
  f88c90:	48 c1 e2 04          	shl    rdx,0x4
  f88c94:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f88c98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88c9c:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f88ca0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88ca4:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f88ca7:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  f88caa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cae:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f88cb2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cb6:	48 89 10             	mov    QWORD PTR [rax],rdx
  f88cb9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cbd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f88cc0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cc4:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f88cc8:	c9                   	leave
  f88cc9:	c3                   	ret

# caller default and wrapping size adjustment

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e39c <lua_dostring@@Base+0x4a5c>:
  f8e39c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e3a3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8e3a7:	8b 00                	mov    eax,DWORD PTR [rax]
  f8e3a9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8e3ac:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  f8e3b0:	75 09                	jne    f8e3bb <lua_dostring@@Base+0x4a7b>
  f8e3b2:	c7 45 ec 00 04 00 00 	mov    DWORD PTR [rbp-0x14],0x400
  f8e3b9:	eb 04                	jmp    f8e3bf <lua_dostring@@Base+0x4a7f>
  f8e3bb:	83 45 ec 14          	add    DWORD PTR [rbp-0x14],0x14

# actual caller context stores then stack and unresolved helpers

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e4ed <lua_dostring@@Base+0x4bad>:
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

# source observed-null storage initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e5c4 <lua_dostring@@Base+0x4c84>:
  f8e5c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5c8:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f8e5cf:	00 

# same receiver accounting initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e6a4 <lua_dostring@@Base+0x4d64>:
  f8e6a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6a8:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf0
  f8e6af:	f0 00 00 00 

# adjacent reserve consumer and pending errors

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f88cca <lua_settraphook@@Base+0x1b8c>:
  f88cca:	55                   	push   rbp
  f88ccb:	48 89 e5             	mov    rbp,rsp
  f88cce:	48 83 ec 10          	sub    rsp,0x10
  f88cd2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f88cd6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f88cd9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88cdd:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88ce1:	48 89 c2             	mov    rdx,rax
  f88ce4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88ce8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f88ceb:	48 89 d1             	mov    rcx,rdx
  f88cee:	48 29 c1             	sub    rcx,rax
  f88cf1:	48 89 c8             	mov    rax,rcx
  f88cf4:	48 c1 f8 04          	sar    rax,0x4
  f88cf8:	48 89 c2             	mov    rdx,rax
  f88cfb:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f88cfe:	48 98                	cdqe
  f88d00:	48 39 c2             	cmp    rdx,rax
  f88d03:	7f 71                	jg     f88d76 <lua_settraphook@@Base+0x1c38>
  f88d05:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d09:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88d0d:	48 89 c2             	mov    rdx,rax
  f88d10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d14:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f88d18:	48 89 d1             	mov    rcx,rdx
  f88d1b:	48 29 c1             	sub    rcx,rax
  f88d1e:	48 89 c8             	mov    rax,rcx
  f88d21:	48 c1 f8 04          	sar    rax,0x4
  f88d25:	48 89 c2             	mov    rdx,rax
  f88d28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d2c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f88d2f:	83 e8 01             	sub    eax,0x1
  f88d32:	48 98                	cdqe
  f88d34:	48 39 c2             	cmp    rdx,rax
  f88d37:	7e 13                	jle    f88d4c <lua_settraphook@@Base+0x1c0e>
  f88d39:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d3d:	be 05 00 00 00       	mov    esi,0x5
  f88d42:	48 89 c7             	mov    rdi,rax
  f88d45:	e8 2b 0d 00 00       	call   f89a75 <lua_dostring@@Base+0x135>
  f88d4a:	eb 2a                	jmp    f88d76 <lua_settraphook@@Base+0x1c38>
  f88d4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d50:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f88d54:	48 8d 90 80 02 00 00 	lea    rdx,[rax+0x280]
  f88d5b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d5f:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f88d63:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d67:	48 8d 35 4e 66 5f 00 	lea    rsi,[rip+0x5f664e]        # 157f3bc <__ucl_copyright@@Base+0x237c>
  f88d6e:	48 89 c7             	mov    rdi,rax
  f88d71:	e8 c2 0c 00 00       	call   f89a38 <lua_dostring@@Base+0xf8>
  f88d76:	c9                   	leave
  f88d77:	c3                   	ret

# already-audited allocator normal/error branches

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

# protected receiver call and unresolved failure close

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
