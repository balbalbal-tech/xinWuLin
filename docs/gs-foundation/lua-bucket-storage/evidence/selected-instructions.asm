# Bounded original evidence. Nearby symbol+offset labels are not original function names.

# complete two-bucket initializer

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

# original numeric and null-pointer prerequisites

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e5d0 <lua_dostring@@Base+0x4c90>:
  f8e5d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5d4:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  f8e5db:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5df:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  f8e5e2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5e6:	89 50 58             	mov    DWORD PTR [rax+0x58],edx
  f8e5e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5ed:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  f8e5f4:	00 
  f8e5f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5f9:	48 8b 50 78          	mov    rdx,QWORD PTR [rax+0x78]
  f8e5fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e601:	48 89 50 60          	mov    QWORD PTR [rax+0x60],rdx
  f8e605:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e609:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  f8e610:	00 
  f8e611:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e615:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0x0
  f8e61c:	00 00 00 00 

# same receiver accounting initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e6a4 <lua_dostring@@Base+0x4d64>:
  f8e6a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6a8:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf0
  f8e6af:	f0 00 00 00 

# actual stack bucket keyword tag call order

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

# first unresolved eighteen-keyword producer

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

# keyword string wrapper and unresolved intern call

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

# string lookup consumer of first bucket

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ed76 <lua_dostring@@Base+0x5436>:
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

# pointer and tag lookup consumer of second bucket

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8efb2 <lua_dostring@@Base+0x5672>:
  f8efb2:	55                   	push   rbp
  f8efb3:	48 89 e5             	mov    rbp,rsp
  f8efb6:	48 83 ec 30          	sub    rsp,0x30
  f8efba:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8efbe:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8efc2:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f8efc5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8efc9:	48 c1 e8 03          	shr    rax,0x3
  f8efcd:	89 c2                	mov    edx,eax
  f8efcf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8efd3:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  f8efd6:	83 e8 01             	sub    eax,0x1
  f8efd9:	21 d0                	and    eax,edx
  f8efdb:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f8efde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8efe2:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  f8efe9:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f8efec:	48 63 d2             	movsxd rdx,edx
  f8efef:	48 c1 e2 03          	shl    rdx,0x3
  f8eff3:	48 01 d0             	add    rax,rdx
  f8eff6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8eff9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8effd:	eb 31                	jmp    f8f030 <lua_dostring@@Base+0x56f0>
  f8efff:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]

# already-audited allocator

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

# adjacent original release is not NEW Dispose

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8ea56 <lua_dostring@@Base+0x5116>:
  f8ea56:	55                   	push   rbp
  f8ea57:	48 89 e5             	mov    rbp,rsp
  f8ea5a:	48 83 ec 10          	sub    rsp,0x10
  f8ea5e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8ea62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea66:	48 8b 90 b0 00 00 00 	mov    rdx,QWORD PTR [rax+0xb0]
  f8ea6d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea71:	8b 48 58             	mov    ecx,DWORD PTR [rax+0x58]
  f8ea74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea78:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  f8ea7b:	8d 04 01             	lea    eax,[rcx+rax*1]
  f8ea7e:	48 98                	cdqe
  f8ea80:	48 c1 e0 03          	shl    rax,0x3
  f8ea84:	48 29 c2             	sub    rdx,rax
  f8ea87:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea8b:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8ea92:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea96:	48 8b 48 68          	mov    rcx,QWORD PTR [rax+0x68]
  f8ea9a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8ea9e:	ba 00 00 00 00       	mov    edx,0x0
  f8eaa3:	48 89 ce             	mov    rsi,rcx
  f8eaa6:	48 89 c7             	mov    rdi,rax
  f8eaa9:	e8 5a c5 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8eaae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8eab2:	48 8b 88 80 00 00 00 	mov    rcx,QWORD PTR [rax+0x80]
  f8eab9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8eabd:	ba 00 00 00 00       	mov    edx,0x0
  f8eac2:	48 89 ce             	mov    rsi,rcx
  f8eac5:	48 89 c7             	mov    rdi,rax
  f8eac8:	e8 3b c5 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8eacd:	c9                   	leave
  f8eace:	c3                   	ret
