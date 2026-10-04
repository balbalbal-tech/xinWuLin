# Bounded original evidence; neighboring symbols are not function names.

# complete new-table-to-stack function

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f861af <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x486b>:
  f861af:	55                   	push   rbp
  f861b0:	48 89 e5             	mov    rbp,rsp
  f861b3:	53                   	push   rbx
  f861b4:	48 83 ec 18          	sub    rsp,0x18
  f861b8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f861bc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861c0:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f861c3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861c7:	be 00 00 00 00       	mov    esi,0x0
  f861cc:	48 89 c7             	mov    rdi,rax
  f861cf:	e8 14 95 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f861d4:	48 89 43 08          	mov    QWORD PTR [rbx+0x8],rax
  f861d8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861dc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f861df:	c7 00 04 00 00 00    	mov    DWORD PTR [rax],0x4
  f861e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861e9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f861ec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861f0:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f861f4:	48 39 c2             	cmp    rdx,rax
  f861f7:	75 11                	jne    f8620a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48c6>
  f861f9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f861fd:	be 01 00 00 00       	mov    esi,0x1
  f86202:	48 89 c7             	mov    rdi,rax
  f86205:	e8 c0 2a 00 00       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f8620a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8620e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f86211:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f86215:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86219:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8621c:	48 83 c4 18          	add    rsp,0x18
  f86220:	5b                   	pop    rbx
  f86221:	c9                   	leave
  f86222:	c3                   	ret

# complete capacity/error-prefix helper, no allocator or successful growth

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

# next unclosed error function and actual calls

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89a38 <lua_dostring@@Base+0xf8>:
  f89a38:	55                   	push   rbp
  f89a39:	48 89 e5             	mov    rbp,rsp
  f89a3c:	48 83 ec 10          	sub    rsp,0x10
  f89a40:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f89a44:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f89a48:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f89a4d:	74 13                	je     f89a62 <lua_dostring@@Base+0x122>
  f89a4f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f89a53:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89a57:	48 89 d6             	mov    rsi,rdx
  f89a5a:	48 89 c7             	mov    rdi,rax
  f89a5d:	e8 1c ff ff ff       	call   f8997e <lua_dostring@@Base+0x3e>
  f89a62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f89a66:	be 01 00 00 00       	mov    esi,0x1
  f89a6b:	48 89 c7             	mov    rdi,rax
  f89a6e:	e8 02 00 00 00       	call   f89a75 <lua_dostring@@Base+0x135>
  f89a73:	c9                   	leave
  f89a74:	c3                   	ret

# actual startup ordering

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
  f8e54d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e551:	be 01 00 00 00       	mov    esi,0x1
  f8e556:	48 89 c7             	mov    rdi,rax
  f8e559:	e8 19 7f ff ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>

# already implemented stack allocation and initial positions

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

# already implemented fresh table zero request producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f6e8 <lua_dostring@@Base+0x5da8>:
  f8f6e8:	55                   	push   rbp
  f8f6e9:	48 89 e5             	mov    rbp,rsp
  f8f6ec:	48 83 ec 20          	sub    rsp,0x20
  f8f6f0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f6f4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f8f6f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f6fb:	ba 28 00 00 00       	mov    edx,0x28
  f8f700:	be 00 00 00 00       	mov    esi,0x0
  f8f705:	48 89 c7             	mov    rdi,rax
  f8f708:	e8 fb b8 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f70d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f711:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f715:	c7 40 08 04 00 00 00 	mov    DWORD PTR [rax+0x8],0x4
  f8f71c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f720:	48 8b 50 50          	mov    rdx,QWORD PTR [rax+0x50]
  f8f724:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f728:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8f72c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f730:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f734:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  f8f738:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f73c:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f740:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8f744:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f748:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f8f74f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f753:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8f75a:	48 8d 50 28          	lea    rdx,[rax+0x28]
  f8f75e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f762:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8f769:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f76d:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8f774:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f777:	48 98                	cdqe
  f8f779:	48 89 c7             	mov    rdi,rax
  f8f77c:	e8 1f b9 ff ff       	call   f8b0a0 <lua_dostring@@Base+0x1760>
  f8f781:	48 89 c2             	mov    rdx,rax
  f8f784:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  f8f788:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f78c:	48 89 ce             	mov    rsi,rcx
  f8f78f:	48 89 c7             	mov    rdi,rax
  f8f792:	e8 f0 fd ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f797:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f79b:	c9                   	leave
  f8f79c:	c3                   	ret
