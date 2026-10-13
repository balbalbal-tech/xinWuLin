
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000713d2c <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base>:
  713d2c:	55                   	push   rbp
  713d2d:	48 89 e5             	mov    rbp,rsp
  713d30:	53                   	push   rbx
  713d31:	48 83 ec 48          	sub    rsp,0x48
  713d35:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  713d39:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  713d3c:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  713d40:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  713d43:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713d47:	48 05 c0 01 00 00    	add    rax,0x1c0
  713d4d:	be 9b 00 00 00       	mov    esi,0x9b
  713d52:	48 89 c7             	mov    rdi,rax
  713d55:	e8 e0 0a dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  713d5a:	83 f8 06             	cmp    eax,0x6
  713d5d:	0f 95 c0             	setne  al
  713d60:	84 c0                	test   al,al
  713d62:	74 6e                	je     713dd2 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0xa6>
  713d64:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713d68:	48 05 c0 01 00 00    	add    rax,0x1c0
  713d6e:	be 01 00 00 00       	mov    esi,0x1
  713d73:	48 89 c7             	mov    rdi,rax
  713d76:	e8 bf 0a dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  713d7b:	89 c3                	mov    ebx,eax
  713d7d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713d81:	48 05 c0 01 00 00    	add    rax,0x1c0
  713d87:	be 02 00 00 00       	mov    esi,0x2
  713d8c:	48 89 c7             	mov    rdi,rax
  713d8f:	e8 a6 0a dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  713d94:	89 da                	mov    edx,ebx
  713d96:	29 c2                	sub    edx,eax
  713d98:	89 d0                	mov    eax,edx
  713d9a:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  713d9d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  713da0:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  713da3:	7e 06                	jle    713dab <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x7f>
  713da5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  713da8:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  713dab:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713daf:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  713db6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  713db9:	b9 01 00 00 00       	mov    ecx,0x1
  713dbe:	89 c2                	mov    edx,eax
  713dc0:	be 02 00 00 00       	mov    esi,0x2
  713dc5:	48 89 df             	mov    rdi,rbx
  713dc8:	e8 13 6e ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  713dcd:	e9 7f 01 00 00       	jmp    713f51 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x225>
  713dd2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713dd6:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  713dd9:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  713ddf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713de3:	48 05 c0 01 00 00    	add    rax,0x1c0
  713de9:	be 02 00 00 00       	mov    esi,0x2
  713dee:	48 89 c7             	mov    rdi,rax
  713df1:	e8 44 0a dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  713df6:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  713df9:	0f 9c c0             	setl   al
  713dfc:	84 c0                	test   al,al
  713dfe:	74 1a                	je     713e1a <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0xee>
  713e00:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e04:	48 05 c0 01 00 00    	add    rax,0x1c0
  713e0a:	be 02 00 00 00       	mov    esi,0x2
  713e0f:	48 89 c7             	mov    rdi,rax
  713e12:	e8 23 0a dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  713e17:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  713e1a:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  713e1e:	0f 8e 2d 01 00 00    	jle    713f51 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x225>
  713e24:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  713e27:	89 c2                	mov    edx,eax
  713e29:	f7 da                	neg    edx
  713e2b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e2f:	48 05 c0 01 00 00    	add    rax,0x1c0
  713e35:	b9 01 00 00 00       	mov    ecx,0x1
  713e3a:	be 02 00 00 00       	mov    esi,0x2
  713e3f:	48 89 c7             	mov    rdi,rax
  713e42:	e8 99 6d ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  713e47:	c6 45 d0 35          	mov    BYTE PTR [rbp-0x30],0x35
  713e4b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e4f:	48 89 c7             	mov    rdi,rax
  713e52:	e8 73 60 da ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  713e57:	89 45 d1             	mov    DWORD PTR [rbp-0x2f],eax
  713e5a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  713e5d:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  713e60:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e64:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  713e6a:	83 f8 05             	cmp    eax,0x5
  713e6d:	75 07                	jne    713e76 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x14a>
  713e6f:	b8 00 00 00 00       	mov    eax,0x0
  713e74:	eb 05                	jmp    713e7b <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x14f>
  713e76:	b8 02 00 00 00       	mov    eax,0x2
  713e7b:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  713e7e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713e82:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  713e86:	41 b8 64 00 00 00    	mov    r8d,0x64
  713e8c:	b9 0a 00 00 00       	mov    ecx,0xa
  713e91:	48 89 c6             	mov    rsi,rax
  713e94:	48 8b 05 4d 8b 77 01 	mov    rax,QWORD PTR [rip+0x1778b4d]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  713e9b:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  713ea2:	e8 a3 45 f3 ff       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  713ea7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713eab:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  713eb1:	85 c0                	test   eax,eax
  713eb3:	0f 88 98 00 00 00    	js     713f51 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x225>
  713eb9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713ebd:	8b 90 4c 18 00 00    	mov    edx,DWORD PTR [rax+0x184c]
  713ec3:	48 8b 05 fe a5 77 01 	mov    rax,QWORD PTR [rip+0x177a5fe]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  713eca:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  713ed1:	89 d6                	mov    esi,edx
  713ed3:	48 89 c7             	mov    rdi,rax
  713ed6:	e8 53 75 da ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  713edb:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  713edf:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  713ee4:	74 21                	je     713f07 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x1db>
  713ee6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  713eea:	48 89 c7             	mov    rdi,rax
  713eed:	e8 d8 5f da ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  713ef2:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  713ef6:	8b 92 78 18 00 00    	mov    edx,DWORD PTR [rdx+0x1878]
  713efc:	39 d0                	cmp    eax,edx
  713efe:	75 07                	jne    713f07 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x1db>
  713f00:	b8 01 00 00 00       	mov    eax,0x1
  713f05:	eb 05                	jmp    713f0c <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x1e0>
  713f07:	b8 00 00 00 00       	mov    eax,0x0
  713f0c:	84 c0                	test   al,al
  713f0e:	74 41                	je     713f51 <_ZN17KSpecialAttribute12AddLifePointEiP4KNpci@@Base+0x225>
  713f10:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  713f14:	8b 80 4c 18 00 00    	mov    eax,DWORD PTR [rax+0x184c]
  713f1a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  713f1e:	48 8d 9a 40 12 00 00 	lea    rbx,[rdx+0x1240]
  713f25:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  713f28:	b9 00 00 00 00       	mov    ecx,0x0
  713f2d:	89 c6                	mov    esi,eax
  713f2f:	48 89 df             	mov    rdi,rbx
  713f32:	e8 0f cb ec ff       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  713f37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  713f3b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  713f3f:	48 81 c2 f8 0e 00 00 	add    rdx,0xef8
  713f46:	48 89 c6             	mov    rsi,rax
  713f49:	48 89 d7             	mov    rdi,rdx
  713f4c:	e8 2d 7b e7 ff       	call   58ba7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5a1b0>
  713f51:	48 83 c4 48          	add    rsp,0x48
  713f55:	5b                   	pop    rbx
  713f56:	c9                   	leave
  713f57:	c3                   	ret
