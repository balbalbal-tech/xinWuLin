
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e37af7 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c273>:
  e37af7:	55                   	push   rbp
  e37af8:	48 89 e5             	mov    rbp,rsp
  e37afb:	53                   	push   rbx
  e37afc:	48 81 ec 88 08 00 00 	sub    rsp,0x888
  e37b03:	48 89 bd 78 f7 ff ff 	mov    QWORD PTR [rbp-0x888],rdi
  e37b0a:	89 b5 74 f7 ff ff    	mov    DWORD PTR [rbp-0x88c],esi
  e37b10:	48 8b 05 b1 69 05 01 	mov    rax,QWORD PTR [rip+0x10569b1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e37b17:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e37b1e:	8b 95 74 f7 ff ff    	mov    edx,DWORD PTR [rbp-0x88c]
  e37b24:	89 d6                	mov    esi,edx
  e37b26:	48 89 c7             	mov    rdi,rax
  e37b29:	e8 0e d4 69 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e37b2e:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  e37b32:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  e37b39:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  e37b40:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  e37b47:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  e37b4e:	00 
  e37b4f:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37b56:	48 89 c7             	mov    rdi,rax
  e37b59:	e8 99 d1 14 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e37b5e:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  e37b61:	83 7d bc 02          	cmp    DWORD PTR [rbp-0x44],0x2
  e37b65:	7e 07                	jle    e37b6e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c2ea>
  e37b67:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  e37b6c:	75 0a                	jne    e37b78 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c2f4>
  e37b6e:	b8 00 00 00 00       	mov    eax,0x0
  e37b73:	e9 3a 03 00 00       	jmp    e37eb2 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c62e>
  e37b78:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37b7f:	be 01 00 00 00       	mov    esi,0x1
  e37b84:	48 89 c7             	mov    rdi,rax
  e37b87:	e8 09 d9 14 00       	call   f85495 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3b51>
  e37b8c:	85 c0                	test   eax,eax
  e37b8e:	0f 95 c0             	setne  al
  e37b91:	84 c0                	test   al,al
  e37b93:	74 52                	je     e37be7 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c363>
  e37b95:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37b9c:	be 01 00 00 00       	mov    esi,0x1
  e37ba1:	48 89 c7             	mov    rdi,rax
  e37ba4:	e8 f1 da 14 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e37ba9:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e37bad:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  e37bb0:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37bb7:	be 02 00 00 00       	mov    esi,0x2
  e37bbc:	48 89 c7             	mov    rdi,rax
  e37bbf:	e8 36 db 14 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e37bc4:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  e37bc8:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37bcf:	be 03 00 00 00       	mov    esi,0x3
  e37bd4:	48 89 c7             	mov    rdi,rax
  e37bd7:	e8 b9 d8 14 00       	call   f85495 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3b51>
  e37bdc:	85 c0                	test   eax,eax
  e37bde:	0f 95 c0             	setne  al
  e37be1:	84 c0                	test   al,al
  e37be3:	75 0c                	jne    e37bf1 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c36d>
  e37be5:	eb 13                	jmp    e37bfa <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c376>
  e37be7:	b8 00 00 00 00       	mov    eax,0x0
  e37bec:	e9 c1 02 00 00       	jmp    e37eb2 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c62e>
  e37bf1:	c7 45 a8 01 00 00 00 	mov    DWORD PTR [rbp-0x58],0x1
  e37bf8:	eb 30                	jmp    e37c2a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c3a6>
  e37bfa:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37c01:	be 03 00 00 00       	mov    esi,0x3
  e37c06:	48 89 c7             	mov    rdi,rax
  e37c09:	e8 eb d8 14 00       	call   f854f9 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3bb5>
  e37c0e:	85 c0                	test   eax,eax
  e37c10:	0f 95 c0             	setne  al
  e37c13:	84 c0                	test   al,al
  e37c15:	74 09                	je     e37c20 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c39c>
  e37c17:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  e37c1e:	eb 0a                	jmp    e37c2a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c3a6>
  e37c20:	b8 00 00 00 00       	mov    eax,0x0
  e37c25:	e9 88 02 00 00       	jmp    e37eb2 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c62e>
  e37c2a:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e37c2d:	83 e8 02             	sub    eax,0x2
  e37c30:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  e37c33:	7d 09                	jge    e37c3e <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c3ba>
  e37c35:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e37c38:	83 e8 02             	sub    eax,0x2
  e37c3b:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  e37c3e:	48 8d 85 80 f7 ff ff 	lea    rax,[rbp-0x880]
  e37c45:	48 83 c0 0e          	add    rax,0xe
  e37c49:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  e37c4d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e37c51:	c6 00 00             	mov    BYTE PTR [rax],0x0
  e37c54:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  e37c5b:	00 
  e37c5c:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  e37c63:	e9 dd 00 00 00       	jmp    e37d45 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c4c1>
  e37c68:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  e37c6f:	00 
  e37c70:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  e37c74:	0f 85 83 00 00 00    	jne    e37cfd <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c479>
  e37c7a:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e37c7d:	8d 50 03             	lea    edx,[rax+0x3]
  e37c80:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37c87:	89 d6                	mov    esi,edx
  e37c89:	48 89 c7             	mov    rdi,rax
  e37c8c:	e8 69 da 14 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  e37c91:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e37c95:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e37c99:	48 89 c7             	mov    rdi,rax
  e37c9c:	e8 37 37 61 ff       	call   44b3d8 <strlen@plt>
  e37ca1:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  e37ca5:	48 3d fe 07 00 00    	cmp    rax,0x7fe
  e37cab:	76 28                	jbe    e37cd5 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c451>
  e37cad:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e37cb0:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  e37cb3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e37cb7:	48 89 c2             	mov    rdx,rax
  e37cba:	48 8d 35 05 2b 71 00 	lea    rsi,[rip+0x712b05]        # 154a7c6 <__lzo_copyright@@Base+0x1fc83>
  e37cc1:	bf 00 00 00 00       	mov    edi,0x0
  e37cc6:	b8 00 00 00 00       	mov    eax,0x0
  e37ccb:	e8 68 de a9 ff       	call   8d5b38 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ad10>
  e37cd0:	e9 81 00 00 00       	jmp    e37d56 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c4d2>
  e37cd5:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  e37cd9:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  e37cdd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e37ce1:	48 8d 35 f0 2a 71 00 	lea    rsi,[rip+0x712af0]        # 154a7d8 <__lzo_copyright@@Base+0x1fc95>
  e37ce8:	48 89 c7             	mov    rdi,rax
  e37ceb:	b8 00 00 00 00       	mov    eax,0x0
  e37cf0:	e8 c3 42 61 ff       	call   44bfb8 <sprintf@plt>
  e37cf5:	48 98                	cdqe
  e37cf7:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e37cfb:	eb 44                	jmp    e37d41 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c4bd>
  e37cfd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e37d00:	8d 50 03             	lea    edx,[rax+0x3]
  e37d03:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  e37d0a:	89 d6                	mov    esi,edx
  e37d0c:	48 89 c7             	mov    rdi,rax
  e37d0f:	e8 86 d9 14 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e37d14:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e37d18:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e37d1b:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e37d1e:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  e37d22:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e37d26:	48 8d 35 b1 2a 71 00 	lea    rsi,[rip+0x712ab1]        # 154a7de <__lzo_copyright@@Base+0x1fc9b>
  e37d2d:	48 89 c7             	mov    rdi,rax
  e37d30:	b8 00 00 00 00       	mov    eax,0x0
  e37d35:	e8 7e 42 61 ff       	call   44bfb8 <sprintf@plt>
  e37d3a:	48 98                	cdqe
  e37d3c:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e37d40:	90                   	nop
  e37d41:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  e37d45:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e37d48:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  e37d4b:	0f 9c c0             	setl   al
  e37d4e:	84 c0                	test   al,al
  e37d50:	0f 85 12 ff ff ff    	jne    e37c68 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c3e4>
  e37d56:	c6 85 80 f7 ff ff 28 	mov    BYTE PTR [rbp-0x880],0x28
  e37d5d:	c6 85 85 f7 ff ff 00 	mov    BYTE PTR [rbp-0x87b],0x0
  e37d64:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37d68:	8b 80 a8 75 08 00    	mov    eax,DWORD PTR [rax+0x875a8]
  e37d6e:	89 85 86 f7 ff ff    	mov    DWORD PTR [rbp-0x87a],eax
  e37d74:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  e37d77:	88 85 8a f7 ff ff    	mov    BYTE PTR [rbp-0x876],al
  e37d7d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  e37d80:	88 85 8b f7 ff ff    	mov    BYTE PTR [rbp-0x875],al
  e37d86:	48 8d 85 80 f7 ff ff 	lea    rax,[rbp-0x880]
  e37d8d:	48 83 c0 0e          	add    rax,0xe
  e37d91:	48 89 c7             	mov    rdi,rax
  e37d94:	e8 3f 36 61 ff       	call   44b3d8 <strlen@plt>
  e37d99:	83 c0 0f             	add    eax,0xf
  e37d9c:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  e37d9f:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e37da2:	83 e8 01             	sub    eax,0x1
  e37da5:	89 85 81 f7 ff ff    	mov    DWORD PTR [rbp-0x87f],eax
  e37dab:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  e37db0:	74 0b                	je     e37dbd <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c539>
  e37db2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e37db6:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  e37db9:	84 c0                	test   al,al
  e37dbb:	75 2d                	jne    e37dea <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c566>
  e37dbd:	c6 85 8c f7 ff ff 00 	mov    BYTE PTR [rbp-0x874],0x0
  e37dc4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37dc8:	c7 80 ac 75 08 00 00 	mov    DWORD PTR [rax+0x875ac],0x0
  e37dcf:	00 00 00 
  e37dd2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37dd6:	ba 00 00 00 00       	mov    edx,0x0
  e37ddb:	be 80 00 00 00       	mov    esi,0x80
  e37de0:	48 89 c7             	mov    rdi,rax
  e37de3:	e8 c0 50 6a ff       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  e37de8:	eb 5e                	jmp    e37e48 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c5c4>
  e37dea:	c6 85 8c f7 ff ff 01 	mov    BYTE PTR [rbp-0x874],0x1
  e37df1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37df5:	c7 80 ac 75 08 00 01 	mov    DWORD PTR [rax+0x875ac],0x1
  e37dfc:	00 00 00 
  e37dff:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37e03:	48 05 b0 75 08 00    	add    rax,0x875b0
  e37e09:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  e37e0d:	ba c0 00 00 00       	mov    edx,0xc0
  e37e12:	48 89 ce             	mov    rsi,rcx
  e37e15:	48 89 c7             	mov    rdi,rax
  e37e18:	e8 eb 31 61 ff       	call   44b008 <strncpy@plt>
  e37e1d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37e21:	c6 80 6f 76 08 00 00 	mov    BYTE PTR [rax+0x8766f],0x0
  e37e28:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37e2c:	48 8d 90 a8 75 08 00 	lea    rdx,[rax+0x875a8]
  e37e33:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e37e37:	48 05 a8 75 08 00    	add    rax,0x875a8
  e37e3d:	48 89 d6             	mov    rsi,rdx
  e37e40:	48 89 c7             	mov    rdi,rax
  e37e43:	e8 2c 81 c3 ff       	call   a6ff74 <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x188be>
  e37e48:	48 8b 05 79 66 05 01 	mov    rax,QWORD PTR [rip+0x1056679]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e37e4f:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  e37e56:	48 85 c0             	test   rax,rax
  e37e59:	74 52                	je     e37ead <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c629>
  e37e5b:	48 8b 05 66 66 05 01 	mov    rax,QWORD PTR [rip+0x1056666]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e37e62:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e37e69:	8b 95 74 f7 ff ff    	mov    edx,DWORD PTR [rbp-0x88c]
  e37e6f:	89 d6                	mov    esi,edx
  e37e71:	48 89 c7             	mov    rdi,rax
  e37e74:	e8 c3 d0 69 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  e37e79:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e37e7d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e37e82:	74 29                	je     e37ead <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x2c629>
  e37e84:	48 8b 05 3d 66 05 01 	mov    rax,QWORD PTR [rip+0x105663d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e37e8b:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  e37e92:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e37e96:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  e37e9c:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e37e9f:	48 8d 9d 80 f7 ff ff 	lea    rbx,[rbp-0x880]
  e37ea6:	48 89 de             	mov    rsi,rbx
  e37ea9:	89 cf                	mov    edi,ecx
  e37eab:	ff d0                	call   rax
  e37ead:	b8 00 00 00 00       	mov    eax,0x0
  e37eb2:	48 81 c4 88 08 00 00 	add    rsp,0x888
  e37eb9:	5b                   	pop    rbx
  e37eba:	c9                   	leave
  e37ebb:	c3                   	ret
