
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000716a68 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base>:
  716a68:	55                   	push   rbp
  716a69:	48 89 e5             	mov    rbp,rsp
  716a6c:	53                   	push   rbx
  716a6d:	48 83 ec 38          	sub    rsp,0x38
  716a71:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  716a75:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  716a78:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  716a7c:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  716a7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716a83:	48 05 c0 01 00 00    	add    rax,0x1c0
  716a89:	be a8 00 00 00       	mov    esi,0xa8
  716a8e:	48 89 c7             	mov    rdi,rax
  716a91:	e8 a4 dd db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  716a96:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  716a99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716a9d:	48 89 c7             	mov    rdi,rax
  716aa0:	e8 ef 90 ee ff       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  716aa5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  716aa9:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  716aad:	0f 84 b5 00 00 00    	je     716b68 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x100>
  716ab3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716ab7:	48 05 c0 01 00 00    	add    rax,0x1c0
  716abd:	be 04 00 00 00       	mov    esi,0x4
  716ac2:	48 89 c7             	mov    rdi,rax
  716ac5:	e8 3c f0 01 00       	call   735b06 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5f32>
  716aca:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716ace:	48 05 c0 01 00 00    	add    rax,0x1c0
  716ad4:	be 04 00 00 00       	mov    esi,0x4
  716ad9:	48 89 c7             	mov    rdi,rax
  716adc:	e8 8d f0 01 00       	call   735b6e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5f9a>
  716ae1:	85 c0                	test   eax,eax
  716ae3:	0f 95 c0             	setne  al
  716ae6:	84 c0                	test   al,al
  716ae8:	0f 85 ce 01 00 00    	jne    716cbc <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x254>
  716aee:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  716af1:	89 c2                	mov    edx,eax
  716af3:	83 e2 fd             	and    edx,0xfffffffd
  716af6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716afa:	48 05 c0 01 00 00    	add    rax,0x1c0
  716b00:	b9 00 00 00 00       	mov    ecx,0x0
  716b05:	be a8 00 00 00       	mov    esi,0xa8
  716b0a:	48 89 c7             	mov    rdi,rax
  716b0d:	e8 ce 40 ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  716b12:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716b16:	48 05 c0 01 00 00    	add    rax,0x1c0
  716b1c:	ba 00 00 00 00       	mov    edx,0x0
  716b21:	be 04 00 00 00       	mov    esi,0x4
  716b26:	48 89 c7             	mov    rdi,rax
  716b29:	e8 54 f1 01 00       	call   735c82 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x60ae>
  716b2e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  716b33:	0f 84 2d 01 00 00    	je     716c66 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x1fe>
  716b39:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  716b3d:	41 b8 00 00 00 00    	mov    r8d,0x0
  716b43:	b9 00 00 00 00       	mov    ecx,0x0
  716b48:	ba 04 00 00 00       	mov    edx,0x4
  716b4d:	48 89 c6             	mov    rsi,rax
  716b50:	48 8b 05 91 5e 77 01 	mov    rax,QWORD PTR [rip+0x1775e91]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  716b57:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  716b5e:	e8 8f 59 f3 ff       	call   64c4f2 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x19d2>
  716b63:	e9 fe 00 00 00       	jmp    716c66 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x1fe>
  716b68:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716b6c:	48 05 c0 01 00 00    	add    rax,0x1c0
  716b72:	be 04 00 00 00       	mov    esi,0x4
  716b77:	48 89 c7             	mov    rdi,rax
  716b7a:	e8 1f ef 01 00       	call   735a9e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5eca>
  716b7f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  716b82:	89 c2                	mov    edx,eax
  716b84:	83 ca 02             	or     edx,0x2
  716b87:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716b8b:	48 05 c0 01 00 00    	add    rax,0x1c0
  716b91:	b9 00 00 00 00       	mov    ecx,0x0
  716b96:	be a8 00 00 00       	mov    esi,0xa8
  716b9b:	48 89 c7             	mov    rdi,rax
  716b9e:	e8 3d 40 ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  716ba3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716ba7:	48 05 c0 01 00 00    	add    rax,0x1c0
  716bad:	be 04 00 00 00       	mov    esi,0x4
  716bb2:	48 89 c7             	mov    rdi,rax
  716bb5:	e8 f0 f0 01 00       	call   735caa <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x60d6>
  716bba:	89 c3                	mov    ebx,eax
  716bbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716bc0:	48 05 c0 01 00 00    	add    rax,0x1c0
  716bc6:	be 29 01 00 00       	mov    esi,0x129
  716bcb:	48 89 c7             	mov    rdi,rax
  716bce:	e8 67 dc db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  716bd3:	39 c3                	cmp    ebx,eax
  716bd5:	0f 9c c0             	setl   al
  716bd8:	84 c0                	test   al,al
  716bda:	0f 84 86 00 00 00    	je     716c66 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x1fe>
  716be0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716be4:	48 05 c0 01 00 00    	add    rax,0x1c0
  716bea:	be 29 01 00 00       	mov    esi,0x129
  716bef:	48 89 c7             	mov    rdi,rax
  716bf2:	e8 43 dc db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  716bf7:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  716bfb:	48 8d 8a c0 01 00 00 	lea    rcx,[rdx+0x1c0]
  716c02:	89 c2                	mov    edx,eax
  716c04:	be 04 00 00 00       	mov    esi,0x4
  716c09:	48 89 cf             	mov    rdi,rcx
  716c0c:	e8 71 f0 01 00       	call   735c82 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x60ae>
  716c11:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  716c16:	74 4e                	je     716c66 <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x1fe>
  716c18:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716c1c:	48 05 c0 01 00 00    	add    rax,0x1c0
  716c22:	be 04 00 00 00       	mov    esi,0x4
  716c27:	48 89 c7             	mov    rdi,rax
  716c2a:	e8 7b f0 01 00       	call   735caa <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x60d6>
  716c2f:	48 8b 15 92 78 77 01 	mov    rdx,QWORD PTR [rip+0x1777892]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  716c36:	8b 52 1c             	mov    edx,DWORD PTR [rdx+0x1c]
  716c39:	89 c1                	mov    ecx,eax
  716c3b:	29 d1                	sub    ecx,edx
  716c3d:	89 ca                	mov    edx,ecx
  716c3f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  716c43:	41 89 d0             	mov    r8d,edx
  716c46:	b9 01 00 00 00       	mov    ecx,0x1
  716c4b:	ba 04 00 00 00       	mov    edx,0x4
  716c50:	48 89 c6             	mov    rsi,rax
  716c53:	48 8b 05 8e 5d 77 01 	mov    rax,QWORD PTR [rip+0x1775d8e]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  716c5a:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  716c61:	e8 8c 58 f3 ff       	call   64c4f2 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x19d2>
  716c66:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  716c6b:	74 50                	je     716cbd <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x255>
  716c6d:	66 c7 45 e0 22 00    	mov    WORD PTR [rbp-0x20],0x22
  716c73:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  716c77:	48 05 c0 01 00 00    	add    rax,0x1c0
  716c7d:	be a8 00 00 00       	mov    esi,0xa8
  716c82:	48 89 c7             	mov    rdi,rax
  716c85:	e8 b0 db db ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  716c8a:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  716c8e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  716c92:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  716c96:	41 b8 01 00 00 00    	mov    r8d,0x1
  716c9c:	48 89 d1             	mov    rcx,rdx
  716c9f:	ba 01 00 00 00       	mov    edx,0x1
  716ca4:	48 89 c6             	mov    rsi,rax
  716ca7:	48 8b 05 3a 5d 77 01 	mov    rax,QWORD PTR [rip+0x1775d3a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  716cae:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  716cb5:	e8 a8 55 f3 ff       	call   64c262 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x1742>
  716cba:	eb 01                	jmp    716cbd <_ZN17KSpecialAttribute6FetterEiP4KNpci@@Base+0x255>
  716cbc:	90                   	nop
  716cbd:	48 83 c4 38          	add    rsp,0x38
  716cc1:	5b                   	pop    rbx
  716cc2:	c9                   	leave
  716cc3:	c3                   	ret
