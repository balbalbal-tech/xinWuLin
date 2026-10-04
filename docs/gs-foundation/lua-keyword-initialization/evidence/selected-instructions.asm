# Bounded original evidence. Nearby symbol+offset labels do not name these functions.

# complete original keyword initializer; no exact function symbol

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

# bounded caller of strlen then actual intern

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

# startup stack then two buckets then keywords then tag then unclosed f861af

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e518 <lua_dostring@@Base+0x4bd8>:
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
