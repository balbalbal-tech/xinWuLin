
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09c58 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20062>:
  e09c58:	55                   	push   rbp
  e09c59:	48 89 e5             	mov    rbp,rsp
  e09c5c:	53                   	push   rbx
  e09c5d:	48 83 ec 48          	sub    rsp,0x48
  e09c61:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e09c65:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e09c69:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e09c6d:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  e09c74:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  e09c79:	0f 84 08 01 00 00    	je     e09d87 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20191>
  e09c7f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e09c83:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e09c87:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09c8b:	48 05 40 12 00 00    	add    rax,0x1240
  e09c91:	48 89 c7             	mov    rdi,rax
  e09c94:	e8 c3 82 7d ff       	call   5e1f5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb068e>
  e09c99:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e09c9c:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  e09ca0:	7e 2e                	jle    e09cd0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x200da>
  e09ca2:	48 8b 05 1f 48 08 01 	mov    rax,QWORD PTR [rip+0x108481f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e09ca9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e09cb0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e09cb3:	89 d6                	mov    esi,edx
  e09cb5:	48 89 c7             	mov    rdi,rax
  e09cb8:	e8 71 17 6b ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e09cbd:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e09cc1:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e09cc6:	74 08                	je     e09cd0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x200da>
  e09cc8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e09ccc:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e09cd0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09cd4:	8b 98 fc 0e 00 00    	mov    ebx,DWORD PTR [rax+0xefc]
  e09cda:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09cde:	48 89 c7             	mov    rdi,rax
  e09ce1:	e8 e4 01 6b ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e09ce6:	39 c3                	cmp    ebx,eax
  e09ce8:	0f 95 c0             	setne  al
  e09ceb:	84 c0                	test   al,al
  e09ced:	74 14                	je     e09d03 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x2010d>
  e09cef:	48 8b 05 d2 47 08 01 	mov    rax,QWORD PTR [rip+0x10847d2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e09cf6:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09cf9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09cfd:	89 90 60 0f 00 00    	mov    DWORD PTR [rax+0xf60],edx
  e09d03:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d07:	8b 90 20 0f 00 00    	mov    edx,DWORD PTR [rax+0xf20]
  e09d0d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d11:	8b 80 60 0f 00 00    	mov    eax,DWORD PTR [rax+0xf60]
  e09d17:	39 c2                	cmp    edx,eax
  e09d19:	7e 17                	jle    e09d32 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x2013c>
  e09d1b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d1f:	8b 80 68 0f 00 00    	mov    eax,DWORD PTR [rax+0xf68]
  e09d25:	8d 50 01             	lea    edx,[rax+0x1]
  e09d28:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d2c:	89 90 68 0f 00 00    	mov    DWORD PTR [rax+0xf68],edx
  e09d32:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d36:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  e09d3d:	00 00 00 
  e09d40:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09d44:	48 89 c7             	mov    rdi,rax
  e09d47:	e8 7e 01 6b ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e09d4c:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e09d50:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  e09d56:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09d5a:	48 89 c7             	mov    rdi,rax
  e09d5d:	e8 5a ab 6c ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  e09d62:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e09d66:	89 82 00 0f 00 00    	mov    DWORD PTR [rdx+0xf00],eax
  e09d6c:	48 8b 05 55 47 08 01 	mov    rax,QWORD PTR [rip+0x1084755]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e09d73:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09d76:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09d7a:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e09d80:	c7 45 d4 01 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1
  e09d87:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e09d8a:	48 83 c4 48          	add    rsp,0x48
  e09d8e:	5b                   	pop    rbx
  e09d8f:	c9                   	leave
  e09d90:	c3                   	ret
  e09d91:	90                   	nop
