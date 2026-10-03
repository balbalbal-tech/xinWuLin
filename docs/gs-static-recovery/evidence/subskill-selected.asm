
# RANGE 0x5bfcb6..0x5c0fbc (end exclusive)

[matching static-derived ELF]:     file format elf64-x86-64


Disassembly of section .text:

00000000005bfcb6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e3e8>:
  5bfcb6:	55                   	push   rbp
  5bfcb7:	48 89 e5             	mov    rbp,rsp
  5bfcba:	41 54                	push   r12
  5bfcbc:	53                   	push   rbx
  5bfcbd:	48 81 ec f0 00 00 00 	sub    rsp,0xf0
  5bfcc4:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  5bfccb:	89 b5 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],esi
  5bfcd1:	89 95 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],edx
  5bfcd7:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfcde:	66 c7 80 94 13 00 00 	mov    WORD PTR [rax+0x1394],0x0
  5bfce5:	00 00 
  5bfce7:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfcee:	c6 80 96 13 00 00 00 	mov    BYTE PTR [rax+0x1396],0x0
  5bfcf5:	48 c7 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],0x0
  5bfcfc:	00 00 00 00 
  5bfd00:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bfd06:	89 c6                	mov    esi,eax
  5bfd08:	48 8b 05 11 dc 8c 01 	mov    rax,QWORD PTR [rip+0x18cdc11]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5bfd0f:	48 89 c7             	mov    rdi,rax
  5bfd12:	e8 39 75 01 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5bfd17:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  5bfd1d:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  5bfd24:	79 0a                	jns    5bfd30 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e462>
  5bfd26:	b8 00 00 00 00       	mov    eax,0x0
  5bfd2b:	e9 7f 12 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfd30:	83 bd 5c ff ff ff 31 	cmp    DWORD PTR [rbp-0xa4],0x31
  5bfd37:	7e 3e                	jle    5bfd77 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e4a9>
  5bfd39:	83 bd 5c ff ff ff 32 	cmp    DWORD PTR [rbp-0xa4],0x32
  5bfd40:	7f 35                	jg     5bfd77 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e4a9>
  5bfd42:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bfd48:	89 c2                	mov    edx,eax
  5bfd4a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfd51:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5bfd58:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5bfd5e:	89 c2                	mov    edx,eax
  5bfd60:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfd67:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5bfd6d:	b8 01 00 00 00       	mov    eax,0x1
  5bfd72:	e9 38 12 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfd77:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfd7e:	48 89 c7             	mov    rdi,rax
  5bfd81:	e8 68 a1 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5bfd86:	85 c0                	test   eax,eax
  5bfd88:	0f 95 c0             	setne  al
  5bfd8b:	84 c0                	test   al,al
  5bfd8d:	0f 84 3c 01 00 00    	je     5bfecf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e601>
  5bfd93:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfd9a:	48 89 c7             	mov    rdi,rax
  5bfd9d:	e8 f2 fd 03 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5bfda2:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  5bfda9:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  5bfdb0:	00 
  5bfdb1:	74 1f                	je     5bfdd2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e504>
  5bfdb3:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  5bfdba:	be 10 00 00 00       	mov    esi,0x10
  5bfdbf:	48 89 c7             	mov    rdi,rax
  5bfdc2:	e8 3b 4c f2 ff       	call   4e4a02 <_ZN12KNpcTemplateD1Ev@@Base+0xc258>
  5bfdc7:	85 c0                	test   eax,eax
  5bfdc9:	74 07                	je     5bfdd2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e504>
  5bfdcb:	b8 01 00 00 00       	mov    eax,0x1
  5bfdd0:	eb 05                	jmp    5bfdd7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e509>
  5bfdd2:	b8 00 00 00 00       	mov    eax,0x0
  5bfdd7:	84 c0                	test   al,al
  5bfdd9:	74 0a                	je     5bfde5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e517>
  5bfddb:	b8 00 00 00 00       	mov    eax,0x0
  5bfde0:	e9 ca 11 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfde5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfdec:	be 08 00 00 00       	mov    esi,0x8
  5bfdf1:	48 89 c7             	mov    rdi,rax
  5bfdf4:	e8 e9 4a f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5bfdf9:	85 c0                	test   eax,eax
  5bfdfb:	0f 95 c0             	setne  al
  5bfdfe:	84 c0                	test   al,al
  5bfe00:	74 7f                	je     5bfe81 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e5b3>
  5bfe02:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5bfe08:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bfe0e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5bfe14:	b9 00 00 00 00       	mov    ecx,0x0
  5bfe19:	89 c6                	mov    esi,eax
  5bfe1b:	48 8b 05 fe da 8c 01 	mov    rax,QWORD PTR [rip+0x18cdafe]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5bfe22:	48 89 c7             	mov    rdi,rax
  5bfe25:	e8 16 03 10 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5bfe2a:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5bfe31:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5bfe38:	00 
  5bfe39:	74 2c                	je     5bfe67 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e599>
  5bfe3b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5bfe42:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bfe45:	48 83 c0 18          	add    rax,0x18
  5bfe49:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bfe4c:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5bfe52:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  5bfe59:	be 08 00 00 00       	mov    esi,0x8
  5bfe5e:	48 89 cf             	mov    rdi,rcx
  5bfe61:	ff d0                	call   rax
  5bfe63:	85 c0                	test   eax,eax
  5bfe65:	75 07                	jne    5bfe6e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e5a0>
  5bfe67:	b8 01 00 00 00       	mov    eax,0x1
  5bfe6c:	eb 05                	jmp    5bfe73 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e5a5>
  5bfe6e:	b8 00 00 00 00       	mov    eax,0x0
  5bfe73:	84 c0                	test   al,al
  5bfe75:	74 0a                	je     5bfe81 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e5b3>
  5bfe77:	b8 00 00 00 00       	mov    eax,0x0
  5bfe7c:	e9 2e 11 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfe81:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfe88:	be 01 00 00 00       	mov    esi,0x1
  5bfe8d:	48 89 c7             	mov    rdi,rax
  5bfe90:	e8 4d 4a f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5bfe95:	85 c0                	test   eax,eax
  5bfe97:	0f 95 c0             	setne  al
  5bfe9a:	84 c0                	test   al,al
  5bfe9c:	74 0a                	je     5bfea8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e5da>
  5bfe9e:	b8 00 00 00 00       	mov    eax,0x0
  5bfea3:	e9 07 11 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfea8:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfeaf:	0f b7 80 cc 14 00 00 	movzx  eax,WORD PTR [rax+0x14cc]
  5bfeb6:	66 83 f8 5f          	cmp    ax,0x5f
  5bfeba:	7e 13                	jle    5bfecf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e601>
  5bfebc:	83 bd 5c ff ff ff 06 	cmp    DWORD PTR [rbp-0xa4],0x6
  5bfec3:	74 0a                	je     5bfecf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e601>
  5bfec5:	b8 00 00 00 00       	mov    eax,0x0
  5bfeca:	e9 e0 10 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bfecf:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfed6:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5bfedd:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bfee3:	89 c6                	mov    esi,eax
  5bfee5:	48 89 d7             	mov    rdi,rdx
  5bfee8:	e8 01 d7 fa ff       	call   56d5ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd20>
  5bfeed:	85 c0                	test   eax,eax
  5bfeef:	74 34                	je     5bff25 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e657>
  5bfef1:	83 bd 20 ff ff ff 00 	cmp    DWORD PTR [rbp-0xe0],0x0
  5bfef8:	7e 2b                	jle    5bff25 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e657>
  5bfefa:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bff01:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5bff08:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bff0e:	ba 01 00 00 00       	mov    edx,0x1
  5bff13:	89 c6                	mov    esi,eax
  5bff15:	48 89 cf             	mov    rdi,rcx
  5bff18:	e8 c9 25 f3 ff       	call   4f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>
  5bff1d:	3b 85 20 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe0]
  5bff23:	7d 07                	jge    5bff2c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e65e>
  5bff25:	b8 01 00 00 00       	mov    eax,0x1
  5bff2a:	eb 05                	jmp    5bff31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e663>
  5bff2c:	b8 00 00 00 00       	mov    eax,0x0
  5bff31:	84 c0                	test   al,al
  5bff33:	0f 84 22 01 00 00    	je     5c005b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e78d>
  5bff39:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bff40:	48 05 d8 14 00 00    	add    rax,0x14d8
  5bff46:	be 01 00 00 00       	mov    esi,0x1
  5bff4b:	48 89 c7             	mov    rdi,rax
  5bff4e:	e8 fd 71 01 00       	call   5d7150 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5882>
  5bff53:	3b 85 24 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xdc]
  5bff59:	0f 94 c0             	sete   al
  5bff5c:	84 c0                	test   al,al
  5bff5e:	74 35                	je     5bff95 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e6c7>
  5bff60:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5bff66:	89 c2                	mov    edx,eax
  5bff68:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bff6f:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5bff76:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5bff7c:	89 c2                	mov    edx,eax
  5bff7e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bff85:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5bff8b:	b8 01 00 00 00       	mov    eax,0x1
  5bff90:	e9 1a 10 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5bff95:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bff9c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bffa3:	0f be d0             	movsx  edx,al
  5bffa6:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bffad:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bffb4:	98                   	cwde
  5bffb5:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5bffbb:	b9 00 00 00 00       	mov    ecx,0x0
  5bffc0:	89 c6                	mov    esi,eax
  5bffc2:	48 8b 05 57 d9 8c 01 	mov    rax,QWORD PTR [rip+0x18cd957]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5bffc9:	48 89 c7             	mov    rdi,rax
  5bffcc:	e8 6f 01 10 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5bffd1:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  5bffd8:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  5bffdf:	00 
  5bffe0:	74 31                	je     5c0013 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e745>
  5bffe2:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5bffe9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bffec:	48 83 c0 10          	add    rax,0x10
  5bfff0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bfff3:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  5bfffa:	be 13 00 00 00       	mov    esi,0x13
  5bffff:	48 89 d7             	mov    rdi,rdx
  5c0002:	ff d0                	call   rax
  5c0004:	3b 85 24 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xdc]
  5c000a:	75 07                	jne    5c0013 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e745>
  5c000c:	b8 01 00 00 00       	mov    eax,0x1
  5c0011:	eb 05                	jmp    5c0018 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e74a>
  5c0013:	b8 00 00 00 00       	mov    eax,0x0
  5c0018:	84 c0                	test   al,al
  5c001a:	74 35                	je     5c0051 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e783>
  5c001c:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0022:	89 c2                	mov    edx,eax
  5c0024:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c002b:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c0032:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c0038:	89 c2                	mov    edx,eax
  5c003a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0041:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0047:	b8 01 00 00 00       	mov    eax,0x1
  5c004c:	e9 5e 0f 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0051:	b8 00 00 00 00       	mov    eax,0x0
  5c0056:	e9 54 0f 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c005b:	c7 85 60 ff ff ff 00 	mov    DWORD PTR [rbp-0xa0],0x0
  5c0062:	00 00 00 
  5c0065:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  5c006c:	00 00 00 
  5c006f:	c7 85 7c ff ff ff 00 	mov    DWORD PTR [rbp-0x84],0x0
  5c0076:	00 00 00 
  5c0079:	e9 99 00 00 00       	jmp    5c0117 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e849>
  5c007e:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  5c0084:	05 45 01 00 00       	add    eax,0x145
  5c0089:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5c0090:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c0097:	89 c6                	mov    esi,eax
  5c0099:	48 89 d7             	mov    rdi,rdx
  5c009c:	e8 99 47 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c00a1:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  5c00a4:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  5c00aa:	05 49 01 00 00       	add    eax,0x149
  5c00af:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5c00b6:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5c00bd:	89 c6                	mov    esi,eax
  5c00bf:	48 89 d7             	mov    rdi,rdx
  5c00c2:	e8 73 47 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c00c7:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  5c00ca:	83 7d 80 00          	cmp    DWORD PTR [rbp-0x80],0x0
  5c00ce:	74 40                	je     5c0110 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e842>
  5c00d0:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  5c00d4:	74 3a                	je     5c0110 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e842>
  5c00d6:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5c00d9:	25 ff ff 00 00       	and    eax,0xffff
  5c00de:	3b 85 24 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xdc]
  5c00e4:	74 0e                	je     5c00f4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e826>
  5c00e6:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  5c00e9:	c1 e8 10             	shr    eax,0x10
  5c00ec:	3b 85 24 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xdc]
  5c00f2:	75 1c                	jne    5c0110 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e842>
  5c00f4:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  5c00f7:	c1 e8 10             	shr    eax,0x10
  5c00fa:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  5c0100:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  5c0103:	25 ff ff 00 00       	and    eax,0xffff
  5c0108:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  5c010e:	eb 19                	jmp    5c0129 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e85b>
  5c0110:	83 85 7c ff ff ff 01 	add    DWORD PTR [rbp-0x84],0x1
  5c0117:	83 bd 7c ff ff ff 03 	cmp    DWORD PTR [rbp-0x84],0x3
  5c011e:	0f 9e c0             	setle  al
  5c0121:	84 c0                	test   al,al
  5c0123:	0f 85 55 ff ff ff    	jne    5c007e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e7b0>
  5c0129:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  5c0130:	75 25                	jne    5c0157 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e889>
  5c0132:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0139:	48 05 d8 14 00 00    	add    rax,0x14d8
  5c013f:	be 00 00 00 00       	mov    esi,0x0
  5c0144:	48 89 c7             	mov    rdi,rax
  5c0147:	e8 04 70 01 00       	call   5d7150 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5882>
  5c014c:	85 c0                	test   eax,eax
  5c014e:	74 07                	je     5c0157 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e889>
  5c0150:	b8 01 00 00 00       	mov    eax,0x1
  5c0155:	eb 05                	jmp    5c015c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e88e>
  5c0157:	b8 00 00 00 00       	mov    eax,0x0
  5c015c:	84 c0                	test   al,al
  5c015e:	0f 84 b3 00 00 00    	je     5c0217 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e949>
  5c0164:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c016b:	48 89 c7             	mov    rdi,rax
  5c016e:	e8 21 fa 03 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5c0173:	48 05 a8 03 00 00    	add    rax,0x3a8
  5c0179:	be 02 00 00 00       	mov    esi,0x2
  5c017e:	48 89 c7             	mov    rdi,rax
  5c0181:	e8 f6 97 1a 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5c0186:	85 c0                	test   eax,eax
  5c0188:	0f 9f c0             	setg   al
  5c018b:	84 c0                	test   al,al
  5c018d:	74 58                	je     5c01e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e919>
  5c018f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0196:	48 05 d8 14 00 00    	add    rax,0x14d8
  5c019c:	be 00 00 00 00       	mov    esi,0x0
  5c01a1:	48 89 c7             	mov    rdi,rax
  5c01a4:	e8 a7 6f 01 00       	call   5d7150 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5882>
  5c01a9:	89 c2                	mov    edx,eax
  5c01ab:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c01b2:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c01b9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c01c0:	48 05 d8 14 00 00    	add    rax,0x14d8
  5c01c6:	be 00 00 00 00       	mov    esi,0x0
  5c01cb:	48 89 c7             	mov    rdi,rax
  5c01ce:	e8 5d 6f 01 00       	call   5d7130 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5862>
  5c01d3:	89 c2                	mov    edx,eax
  5c01d5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c01dc:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c01e2:	e9 9b 0d 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c01e7:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c01ed:	89 c2                	mov    edx,eax
  5c01ef:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c01f6:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c01fd:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c0203:	89 c2                	mov    edx,eax
  5c0205:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c020c:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0212:	e9 6b 0d 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c0217:	83 bd 60 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa0],0x0
  5c021e:	7e 39                	jle    5c0259 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e98b>
  5c0220:	83 bd 64 ff ff ff 00 	cmp    DWORD PTR [rbp-0x9c],0x0
  5c0227:	7e 30                	jle    5c0259 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e98b>
  5c0229:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  5c022f:	89 c2                	mov    edx,eax
  5c0231:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0238:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c023f:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  5c0245:	89 c2                	mov    edx,eax
  5c0247:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c024e:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0254:	e9 29 0d 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c0259:	83 bd 5c ff ff ff 04 	cmp    DWORD PTR [rbp-0xa4],0x4
  5c0260:	0f 85 c6 00 00 00    	jne    5c032c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ea5e>
  5c0266:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c026c:	89 c2                	mov    edx,eax
  5c026e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0275:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c027c:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c0282:	89 c2                	mov    edx,eax
  5c0284:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c028b:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0291:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0298:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5c029f:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c02a5:	89 c6                	mov    esi,eax
  5c02a7:	48 89 d7             	mov    rdi,rdx
  5c02aa:	e8 cb 6d 01 00       	call   5d707a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa57ac>
  5c02af:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  5c02b2:	83 7d 88 00          	cmp    DWORD PTR [rbp-0x78],0x0
  5c02b6:	0f 8e c6 0c 00 00    	jle    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c02bc:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c02c2:	89 c2                	mov    edx,eax
  5c02c4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c02cb:	66 89 90 94 13 00 00 	mov    WORD PTR [rax+0x1394],dx
  5c02d2:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c02d8:	89 c2                	mov    edx,eax
  5c02da:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c02e1:	88 90 96 13 00 00    	mov    BYTE PTR [rax+0x1396],dl
  5c02e7:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5c02ea:	89 c2                	mov    edx,eax
  5c02ec:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c02f3:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c02fa:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0301:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5c0308:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c030e:	89 c6                	mov    esi,eax
  5c0310:	48 89 d7             	mov    rdi,rdx
  5c0313:	e8 bc 6d 01 00       	call   5d70d4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5806>
  5c0318:	89 c2                	mov    edx,eax
  5c031a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0321:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0327:	e9 56 0c 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c032c:	83 bd 5c ff ff ff 0c 	cmp    DWORD PTR [rbp-0xa4],0xc
  5c0333:	0f 85 99 05 00 00    	jne    5c08d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f004>
  5c0339:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0340:	48 05 d8 14 00 00    	add    rax,0x14d8
  5c0346:	be 03 00 00 00       	mov    esi,0x3
  5c034b:	48 89 c7             	mov    rdi,rax
  5c034e:	e8 fd 6d 01 00       	call   5d7150 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5882>
  5c0353:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5c0356:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  5c035a:	0f 8e 68 05 00 00    	jle    5c08c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8effa>
  5c0360:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0366:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c036c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c0372:	b9 00 00 00 00       	mov    ecx,0x0
  5c0377:	89 c6                	mov    esi,eax
  5c0379:	48 8b 05 a0 d5 8c 01 	mov    rax,QWORD PTR [rip+0x18cd5a0]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c0380:	48 89 c7             	mov    rdi,rax
  5c0383:	e8 b8 fd 0f 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5c0388:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5c038c:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  5c0391:	74 76                	je     5c0409 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eb3b>
  5c0393:	48 8b 05 2e e1 8c 01 	mov    rax,QWORD PTR [rip+0x18ce12e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c039a:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5c039d:	89 c2                	mov    edx,eax
  5c039f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c03a6:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5c03ad:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c03b3:	89 c6                	mov    esi,eax
  5c03b5:	48 89 cf             	mov    rdi,rcx
  5c03b8:	e8 75 50 0f 00       	call   6b5432 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xb650>
  5c03bd:	85 c0                	test   eax,eax
  5c03bf:	7f 48                	jg     5c0409 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eb3b>
  5c03c1:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c03c8:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5c03cf:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c03d6:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5c03dd:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c03e4:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5c03e7:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c03ed:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c03f1:	49 89 f0             	mov    r8,rsi
  5c03f4:	89 de                	mov    esi,ebx
  5c03f6:	48 89 c7             	mov    rdi,rax
  5c03f9:	e8 78 03 0e 00       	call   6a0776 <_ZN10KMissleSetD1Ev@@Base+0xb484>
  5c03fe:	85 c0                	test   eax,eax
  5c0400:	74 07                	je     5c0409 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eb3b>
  5c0402:	b8 01 00 00 00       	mov    eax,0x1
  5c0407:	eb 05                	jmp    5c040e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eb40>
  5c0409:	b8 00 00 00 00       	mov    eax,0x0
  5c040e:	84 c0                	test   al,al
  5c0410:	0f 84 a8 04 00 00    	je     5c08be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eff0>
  5c0416:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5c041d:	48 89 c7             	mov    rdi,rax
  5c0420:	e8 1f 29 f3 ff       	call   4f2d44 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9ec2>
  5c0425:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5c042c:	ba 10 00 00 00       	mov    edx,0x10
  5c0431:	be 00 00 00 00       	mov    esi,0x0
  5c0436:	48 89 c7             	mov    rdi,rax
  5c0439:	e8 2a ae e8 ff       	call   44b268 <memset@plt>
  5c043e:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  5c0445:	00 
  5c0446:	74 47                	je     5c048f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ebc1>
  5c0448:	8b 95 24 ff ff ff    	mov    edx,DWORD PTR [rbp-0xdc]
  5c044e:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  5c0455:	89 d6                	mov    esi,edx
  5c0457:	48 89 c7             	mov    rdi,rax
  5c045a:	e8 b3 63 f2 ff       	call   4e6812 <_ZN12KNpcTemplateD1Ev@@Base+0xe068>
  5c045f:	48 89 c1             	mov    rcx,rax
  5c0462:	48 89 d0             	mov    rax,rdx
  5c0465:	48 89 8d 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rcx
  5c046c:	48 89 85 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rax
  5c0473:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  5c047a:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  5c0481:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  5c0488:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5c048f:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  5c0496:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c049a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c049d:	48 83 c0 10          	add    rax,0x10
  5c04a1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c04a4:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5c04a8:	be 16 00 00 00       	mov    esi,0x16
  5c04ad:	48 89 d7             	mov    rdi,rdx
  5c04b0:	ff d0                	call   rax
  5c04b2:	85 c0                	test   eax,eax
  5c04b4:	0f 9f c0             	setg   al
  5c04b7:	84 c0                	test   al,al
  5c04b9:	0f 84 dc 00 00 00    	je     5c059b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eccd>
  5c04bf:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c04c3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c04c6:	48 83 c0 18          	add    rax,0x18
  5c04ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c04cd:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c04d3:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  5c04d7:	be 09 00 00 00       	mov    esi,0x9
  5c04dc:	48 89 cf             	mov    rdi,rcx
  5c04df:	ff d0                	call   rax
  5c04e1:	89 c3                	mov    ebx,eax
  5c04e3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c04ea:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c04f0:	be 9f 00 00 00       	mov    esi,0x9f
  5c04f5:	48 89 c7             	mov    rdi,rax
  5c04f8:	e8 3d 43 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c04fd:	41 89 c4             	mov    r12d,eax
  5c0500:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c0504:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0507:	48 83 c0 18          	add    rax,0x18
  5c050b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c050e:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0514:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  5c0518:	be 0a 00 00 00       	mov    esi,0xa
  5c051d:	48 89 cf             	mov    rdi,rcx
  5c0520:	ff d0                	call   rax
  5c0522:	44 89 e1             	mov    ecx,r12d
  5c0525:	0f af c8             	imul   ecx,eax
  5c0528:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c052d:	89 c8                	mov    eax,ecx
  5c052f:	f7 ea                	imul   edx
  5c0531:	c1 fa 05             	sar    edx,0x5
  5c0534:	89 c8                	mov    eax,ecx
  5c0536:	c1 f8 1f             	sar    eax,0x1f
  5c0539:	89 d1                	mov    ecx,edx
  5c053b:	29 c1                	sub    ecx,eax
  5c053d:	89 c8                	mov    eax,ecx
  5c053f:	01 c3                	add    ebx,eax
  5c0541:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0548:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c054e:	be 05 01 00 00       	mov    esi,0x105
  5c0553:	48 89 c7             	mov    rdi,rax
  5c0556:	e8 df 42 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c055b:	01 c3                	add    ebx,eax
  5c055d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0564:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c056a:	be e3 00 00 00       	mov    esi,0xe3
  5c056f:	48 89 c7             	mov    rdi,rax
  5c0572:	e8 c3 42 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c0577:	8d 14 03             	lea    edx,[rbx+rax*1]
  5c057a:	0f b7 85 44 ff ff ff 	movzx  eax,WORD PTR [rbp-0xbc]
  5c0581:	98                   	cwde
  5c0582:	01 c2                	add    edx,eax
  5c0584:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c058b:	0f b6 80 c0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13c0]
  5c0592:	0f b6 c0             	movzx  eax,al
  5c0595:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c0598:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  5c059b:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  5c05a2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c05a6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c05a9:	48 83 c0 10          	add    rax,0x10
  5c05ad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c05b0:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  5c05b4:	be 17 00 00 00       	mov    esi,0x17
  5c05b9:	48 89 d7             	mov    rdi,rdx
  5c05bc:	ff d0                	call   rax
  5c05be:	85 c0                	test   eax,eax
  5c05c0:	0f 9f c0             	setg   al
  5c05c3:	84 c0                	test   al,al
  5c05c5:	0f 84 dc 00 00 00    	je     5c06a7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8edd9>
  5c05cb:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c05cf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c05d2:	48 83 c0 18          	add    rax,0x18
  5c05d6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c05d9:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c05df:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  5c05e3:	be 0b 00 00 00       	mov    esi,0xb
  5c05e8:	48 89 cf             	mov    rdi,rcx
  5c05eb:	ff d0                	call   rax
  5c05ed:	89 c3                	mov    ebx,eax
  5c05ef:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c05f6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c05fc:	be 9f 00 00 00       	mov    esi,0x9f
  5c0601:	48 89 c7             	mov    rdi,rax
  5c0604:	e8 31 42 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c0609:	41 89 c4             	mov    r12d,eax
  5c060c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c0610:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0613:	48 83 c0 18          	add    rax,0x18
  5c0617:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c061a:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0620:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  5c0624:	be 0c 00 00 00       	mov    esi,0xc
  5c0629:	48 89 cf             	mov    rdi,rcx
  5c062c:	ff d0                	call   rax
  5c062e:	44 89 e1             	mov    ecx,r12d
  5c0631:	0f af c8             	imul   ecx,eax
  5c0634:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c0639:	89 c8                	mov    eax,ecx
  5c063b:	f7 ea                	imul   edx
  5c063d:	c1 fa 05             	sar    edx,0x5
  5c0640:	89 c8                	mov    eax,ecx
  5c0642:	c1 f8 1f             	sar    eax,0x1f
  5c0645:	89 d1                	mov    ecx,edx
  5c0647:	29 c1                	sub    ecx,eax
  5c0649:	89 c8                	mov    eax,ecx
  5c064b:	01 c3                	add    ebx,eax
  5c064d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0654:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c065a:	be 06 01 00 00       	mov    esi,0x106
  5c065f:	48 89 c7             	mov    rdi,rax
  5c0662:	e8 d3 41 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c0667:	01 c3                	add    ebx,eax
  5c0669:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0670:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c0676:	be e3 00 00 00       	mov    esi,0xe3
  5c067b:	48 89 c7             	mov    rdi,rax
  5c067e:	e8 b7 41 f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c0683:	8d 14 03             	lea    edx,[rbx+rax*1]
  5c0686:	0f b7 85 46 ff ff ff 	movzx  eax,WORD PTR [rbp-0xba]
  5c068d:	98                   	cwde
  5c068e:	01 c2                	add    edx,eax
  5c0690:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0697:	0f b6 80 c0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13c0]
  5c069e:	0f b6 c0             	movzx  eax,al
  5c06a1:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c06a4:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5c06a7:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  5c06ab:	79 09                	jns    5c06b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ede8>
  5c06ad:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  5c06b4:	eb 0d                	jmp    5c06c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8edf5>
  5c06b6:	83 7d 9c 64          	cmp    DWORD PTR [rbp-0x64],0x64
  5c06ba:	7e 07                	jle    5c06c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8edf5>
  5c06bc:	c7 45 9c 64 00 00 00 	mov    DWORD PTR [rbp-0x64],0x64
  5c06c3:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  5c06c7:	79 09                	jns    5c06d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee04>
  5c06c9:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  5c06d0:	eb 0d                	jmp    5c06df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee11>
  5c06d2:	83 7d a0 64          	cmp    DWORD PTR [rbp-0x60],0x64
  5c06d6:	7e 07                	jle    5c06df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee11>
  5c06d8:	c7 45 a0 64 00 00 00 	mov    DWORD PTR [rbp-0x60],0x64
  5c06df:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  5c06e6:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c06ed:	be 32 00 00 00       	mov    esi,0x32
  5c06f2:	48 89 c7             	mov    rdi,rax
  5c06f5:	e8 50 6f 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5c06fa:	84 c0                	test   al,al
  5c06fc:	74 42                	je     5c0740 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee72>
  5c06fe:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5c0701:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0708:	89 d6                	mov    esi,edx
  5c070a:	48 89 c7             	mov    rdi,rax
  5c070d:	e8 38 6f 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5c0712:	84 c0                	test   al,al
  5c0714:	74 09                	je     5c071f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee51>
  5c0716:	c7 45 a4 01 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x1
  5c071d:	eb 61                	jmp    5c0780 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eeb2>
  5c071f:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  5c0722:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0729:	89 d6                	mov    esi,edx
  5c072b:	48 89 c7             	mov    rdi,rax
  5c072e:	e8 17 6f 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5c0733:	84 c0                	test   al,al
  5c0735:	74 49                	je     5c0780 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eeb2>
  5c0737:	c7 45 a4 02 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x2
  5c073e:	eb 40                	jmp    5c0780 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eeb2>
  5c0740:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  5c0743:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c074a:	89 d6                	mov    esi,edx
  5c074c:	48 89 c7             	mov    rdi,rax
  5c074f:	e8 f6 6e 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5c0754:	84 c0                	test   al,al
  5c0756:	74 09                	je     5c0761 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ee93>
  5c0758:	c7 45 a4 02 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x2
  5c075f:	eb 1f                	jmp    5c0780 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eeb2>
  5c0761:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5c0764:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c076b:	89 d6                	mov    esi,edx
  5c076d:	48 89 c7             	mov    rdi,rax
  5c0770:	e8 d5 6e 01 00       	call   5d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>
  5c0775:	84 c0                	test   al,al
  5c0777:	74 07                	je     5c0780 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eeb2>
  5c0779:	c7 45 a4 01 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x1
  5c0780:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  5c0784:	74 60                	je     5c07e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ef18>
  5c0786:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c078a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c078d:	48 83 c0 10          	add    rax,0x10
  5c0791:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5c0794:	83 7d a4 01          	cmp    DWORD PTR [rbp-0x5c],0x1
  5c0798:	75 07                	jne    5c07a1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eed3>
  5c079a:	b8 16 00 00 00       	mov    eax,0x16
  5c079f:	eb 05                	jmp    5c07a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8eed8>
  5c07a1:	b8 17 00 00 00       	mov    eax,0x17
  5c07a6:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  5c07aa:	89 c6                	mov    esi,eax
  5c07ac:	48 89 cf             	mov    rdi,rcx
  5c07af:	ff d2                	call   rdx
  5c07b1:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c07b7:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c07bd:	b9 00 00 00 00       	mov    ecx,0x0
  5c07c2:	89 c6                	mov    esi,eax
  5c07c4:	48 8b 05 55 d1 8c 01 	mov    rax,QWORD PTR [rip+0x18cd155]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c07cb:	48 89 c7             	mov    rdi,rax
  5c07ce:	e8 6d f9 0f 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5c07d3:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5c07d7:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5c07dc:	74 08                	je     5c07e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8ef18>
  5c07de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5c07e2:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  5c07e6:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c07ed:	48 89 c7             	mov    rdi,rax
  5c07f0:	e8 d5 96 ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5c07f5:	89 c1                	mov    ecx,eax
  5c07f7:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c07fe:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5c0801:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0807:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5c080b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c0811:	41 89 c8             	mov    r8d,ecx
  5c0814:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5c0819:	89 de                	mov    esi,ebx
  5c081b:	48 89 c7             	mov    rdi,rax
  5c081e:	e8 e1 1f 0e 00       	call   6a2804 <_ZN10KMissleSetD1Ev@@Base+0xd512>
  5c0823:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c082a:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  5c0831:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0837:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c083d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c0843:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c0849:	b9 00 00 00 00       	mov    ecx,0x0
  5c084e:	89 c6                	mov    esi,eax
  5c0850:	48 89 df             	mov    rdi,rbx
  5c0853:	e8 c6 39 0f 00       	call   6b421e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa43c>
  5c0858:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  5c085b:	89 c2                	mov    edx,eax
  5c085d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0864:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c086b:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0872:	48 05 d8 14 00 00    	add    rax,0x14d8
  5c0878:	be 03 00 00 00       	mov    esi,0x3
  5c087d:	48 89 c7             	mov    rdi,rax
  5c0880:	e8 ab 68 01 00       	call   5d7130 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5862>
  5c0885:	89 c2                	mov    edx,eax
  5c0887:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c088e:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0894:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c089b:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  5c08a2:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  5c08a5:	b9 00 00 00 00       	mov    ecx,0x0
  5c08aa:	ba 00 00 00 00       	mov    edx,0x0
  5c08af:	89 c6                	mov    esi,eax
  5c08b1:	48 89 df             	mov    rdi,rbx
  5c08b4:	e8 1f 3f 0f 00       	call   6b47d8 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa9f6>
  5c08b9:	e9 c4 06 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c08be:	b8 00 00 00 00       	mov    eax,0x0
  5c08c3:	e9 e7 06 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c08c8:	b8 00 00 00 00       	mov    eax,0x0
  5c08cd:	e9 dd 06 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c08d2:	83 bd 5c ff ff ff 0d 	cmp    DWORD PTR [rbp-0xa4],0xd
  5c08d9:	0f 85 16 05 00 00    	jne    5c0df5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f527>
  5c08df:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c08e6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c08ec:	be c2 00 00 00       	mov    esi,0xc2
  5c08f1:	48 89 c7             	mov    rdi,rax
  5c08f4:	e8 41 3f f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c08f9:	83 e0 01             	and    eax,0x1
  5c08fc:	83 f0 01             	xor    eax,0x1
  5c08ff:	84 c0                	test   al,al
  5c0901:	0f 84 ec 00 00 00    	je     5c09f3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f125>
  5c0907:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c090d:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0913:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c0919:	b9 00 00 00 00       	mov    ecx,0x0
  5c091e:	89 c6                	mov    esi,eax
  5c0920:	48 8b 05 f9 cf 8c 01 	mov    rax,QWORD PTR [rip+0x18ccff9]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c0927:	48 89 c7             	mov    rdi,rax
  5c092a:	e8 11 f8 0f 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5c092f:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5c0933:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5c0938:	74 6f                	je     5c09a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f0db>
  5c093a:	48 8b 05 87 db 8c 01 	mov    rax,QWORD PTR [rip+0x18cdb87]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c0941:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5c0944:	89 c2                	mov    edx,eax
  5c0946:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c094d:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5c0954:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c095a:	89 c6                	mov    esi,eax
  5c095c:	48 89 cf             	mov    rdi,rcx
  5c095f:	e8 ce 4a 0f 00       	call   6b5432 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xb650>
  5c0964:	85 c0                	test   eax,eax
  5c0966:	7f 41                	jg     5c09a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f0db>
  5c0968:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c096f:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5c0976:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c097d:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5c0984:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c098b:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5c098e:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0994:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c0998:	49 89 f0             	mov    r8,rsi
  5c099b:	89 de                	mov    esi,ebx
  5c099d:	48 89 c7             	mov    rdi,rax
  5c09a0:	e8 d1 fd 0d 00       	call   6a0776 <_ZN10KMissleSetD1Ev@@Base+0xb484>
  5c09a5:	85 c0                	test   eax,eax
  5c09a7:	75 07                	jne    5c09b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f0e2>
  5c09a9:	b8 01 00 00 00       	mov    eax,0x1
  5c09ae:	eb 05                	jmp    5c09b5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f0e7>
  5c09b0:	b8 00 00 00 00       	mov    eax,0x0
  5c09b5:	84 c0                	test   al,al
  5c09b7:	74 0a                	je     5c09c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f0f5>
  5c09b9:	b8 00 00 00 00       	mov    eax,0x0
  5c09be:	e9 ec 05 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c09c3:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c09c9:	89 c2                	mov    edx,eax
  5c09cb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c09d2:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c09d9:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c09df:	89 c2                	mov    edx,eax
  5c09e1:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c09e8:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c09ee:	e9 8f 05 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c09f3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c09fa:	48 89 c7             	mov    rdi,rax
  5c09fd:	e8 f6 6a 01 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5c0a02:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5c0a06:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5c0a0b:	74 21                	je     5c0a2e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f160>
  5c0a0d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c0a11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0a14:	48 83 c0 10          	add    rax,0x10
  5c0a18:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0a1b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5c0a1f:	be 04 00 00 00       	mov    esi,0x4
  5c0a24:	48 89 d7             	mov    rdi,rdx
  5c0a27:	ff d0                	call   rax
  5c0a29:	83 f8 0d             	cmp    eax,0xd
  5c0a2c:	74 07                	je     5c0a35 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f167>
  5c0a2e:	b8 01 00 00 00       	mov    eax,0x1
  5c0a33:	eb 05                	jmp    5c0a3a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f16c>
  5c0a35:	b8 00 00 00 00       	mov    eax,0x0
  5c0a3a:	84 c0                	test   al,al
  5c0a3c:	74 0a                	je     5c0a48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f17a>
  5c0a3e:	b8 00 00 00 00       	mov    eax,0x0
  5c0a43:	e9 67 05 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0a48:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0a4f:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5c0a56:	0f be d8             	movsx  ebx,al
  5c0a59:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c0a5d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0a60:	48 83 c0 10          	add    rax,0x10
  5c0a64:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0a67:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5c0a6b:	be 12 00 00 00       	mov    esi,0x12
  5c0a70:	48 89 d7             	mov    rdi,rdx
  5c0a73:	ff d0                	call   rax
  5c0a75:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c0a7b:	b9 00 00 00 00       	mov    ecx,0x0
  5c0a80:	89 da                	mov    edx,ebx
  5c0a82:	89 c6                	mov    esi,eax
  5c0a84:	48 8b 05 95 ce 8c 01 	mov    rax,QWORD PTR [rip+0x18cce95]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c0a8b:	48 89 c7             	mov    rdi,rax
  5c0a8e:	e8 ad f6 0f 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5c0a93:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5c0a97:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5c0a9c:	75 0a                	jne    5c0aa8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f1da>
  5c0a9e:	b8 00 00 00 00       	mov    eax,0x0
  5c0aa3:	e9 07 05 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0aa8:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0aaf:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5c0ab5:	83 f8 ff             	cmp    eax,0xffffffff
  5c0ab8:	74 0a                	je     5c0ac4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f1f6>
  5c0aba:	b8 00 00 00 00       	mov    eax,0x0
  5c0abf:	e9 eb 04 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0ac4:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  5c0acb:	00 
  5c0acc:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0ad3:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5c0ad9:	89 c1                	mov    ecx,eax
  5c0adb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0ae2:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5c0ae5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0aec:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5c0aef:	89 c6                	mov    esi,eax
  5c0af1:	48 8b 05 f0 be 8c 01 	mov    rax,QWORD PTR [rip+0x18cbef0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5c0af8:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5c0aff:	e8 06 09 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5c0b04:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5c0b07:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  5c0b0b:	7f 0a                	jg     5c0b17 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f249>
  5c0b0d:	b8 00 00 00 00       	mov    eax,0x0
  5c0b12:	e9 98 04 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0b17:	48 8b 05 aa d9 8c 01 	mov    rax,QWORD PTR [rip+0x18cd9aa]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c0b1e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5c0b25:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5c0b28:	89 d6                	mov    esi,edx
  5c0b2a:	48 89 c7             	mov    rdi,rax
  5c0b2d:	e8 fc a8 ef ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5c0b32:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5c0b36:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5c0b3b:	75 0a                	jne    5c0b47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f279>
  5c0b3d:	b8 00 00 00 00       	mov    eax,0x0
  5c0b42:	e9 68 04 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0b47:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0b4e:	48 8d 95 38 ff ff ff 	lea    rdx,[rbp-0xc8]
  5c0b55:	48 8d 8d 3c ff ff ff 	lea    rcx,[rbp-0xc4]
  5c0b5c:	48 89 ce             	mov    rsi,rcx
  5c0b5f:	48 89 c7             	mov    rdi,rax
  5c0b62:	e8 23 f1 03 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5c0b67:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c0b6b:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  5c0b72:	48 8d 8d 34 ff ff ff 	lea    rcx,[rbp-0xcc]
  5c0b79:	48 89 ce             	mov    rsi,rcx
  5c0b7c:	48 89 c7             	mov    rdi,rax
  5c0b7f:	e8 06 f1 03 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5c0b84:	8b 8d 30 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd0]
  5c0b8a:	8b 95 34 ff ff ff    	mov    edx,DWORD PTR [rbp-0xcc]
  5c0b90:	8b 9d 38 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc8]
  5c0b96:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5c0b9c:	89 de                	mov    esi,ebx
  5c0b9e:	89 c7                	mov    edi,eax
  5c0ba0:	e8 73 55 f4 ff       	call   506118 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x12d72>
  5c0ba5:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5c0ba8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c0bac:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0baf:	48 83 c0 20          	add    rax,0x20
  5c0bb3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0bb6:	48 8b 8d 28 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd8]
  5c0bbd:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0bc3:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  5c0bc7:	be 03 00 00 00       	mov    esi,0x3
  5c0bcc:	48 89 df             	mov    rdi,rbx
  5c0bcf:	ff d0                	call   rax
  5c0bd1:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  5c0bd4:	0f 9c c0             	setl   al
  5c0bd7:	84 c0                	test   al,al
  5c0bd9:	74 0a                	je     5c0be5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f317>
  5c0bdb:	b8 00 00 00 00       	mov    eax,0x0
  5c0be0:	e9 ca 03 00 00       	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0be5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0bec:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5c0bf3:	0f be d0             	movsx  edx,al
  5c0bf6:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0bfd:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5c0c04:	98                   	cwde
  5c0c05:	48 8b 8d 28 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd8]
  5c0c0c:	48 8d 99 d8 14 00 00 	lea    rbx,[rcx+0x14d8]
  5c0c13:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c0c19:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c0c1f:	b9 00 00 00 00       	mov    ecx,0x0
  5c0c24:	89 c6                	mov    esi,eax
  5c0c26:	48 89 df             	mov    rdi,rbx
  5c0c29:	e8 f0 35 0f 00       	call   6b421e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xa43c>
  5c0c2e:	8b 8d 30 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd0]
  5c0c34:	8b 95 34 ff ff ff    	mov    edx,DWORD PTR [rbp-0xcc]
  5c0c3a:	8b 9d 38 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc8]
  5c0c40:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5c0c46:	89 de                	mov    esi,ebx
  5c0c48:	89 c7                	mov    edi,eax
  5c0c4a:	e8 32 61 f5 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5c0c4f:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5c0c52:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c0c55:	be 40 00 00 00       	mov    esi,0x40
  5c0c5a:	89 c7                	mov    edi,eax
  5c0c5c:	e8 7a 62 f5 ff       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5c0c61:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c0c64:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  5c0c6b:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5c0c6e:	ba 43 08 21 84       	mov    edx,0x84210843
  5c0c73:	89 c8                	mov    eax,ecx
  5c0c75:	f7 ea                	imul   edx
  5c0c77:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5c0c7a:	89 c2                	mov    edx,eax
  5c0c7c:	c1 fa 04             	sar    edx,0x4
  5c0c7f:	89 c8                	mov    eax,ecx
  5c0c81:	c1 f8 1f             	sar    eax,0x1f
  5c0c84:	89 d1                	mov    ecx,edx
  5c0c86:	29 c1                	sub    ecx,eax
  5c0c88:	89 c8                	mov    eax,ecx
  5c0c8a:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5c0c8d:	eb 2e                	jmp    5c0cbd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f3ef>
  5c0c8f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c0c92:	0f be d8             	movsx  ebx,al
  5c0c95:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0c9c:	b9 00 00 00 00       	mov    ecx,0x0
  5c0ca1:	ba 1f 00 00 00       	mov    edx,0x1f
  5c0ca6:	89 de                	mov    esi,ebx
  5c0ca8:	48 89 c7             	mov    rdi,rax
  5c0cab:	e8 7c b3 ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5c0cb0:	85 c0                	test   eax,eax
  5c0cb2:	0f 94 c0             	sete   al
  5c0cb5:	84 c0                	test   al,al
  5c0cb7:	75 13                	jne    5c0ccc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f3fe>
  5c0cb9:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  5c0cbd:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5c0cc0:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5c0cc3:	0f 9c c0             	setl   al
  5c0cc6:	84 c0                	test   al,al
  5c0cc8:	75 c5                	jne    5c0c8f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f3c1>
  5c0cca:	eb 01                	jmp    5c0ccd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f3ff>
  5c0ccc:	90                   	nop
  5c0ccd:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5c0cd0:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5c0cd3:	7c 42                	jl     5c0d17 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f449>
  5c0cd5:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5c0cd8:	ba 43 08 21 84       	mov    edx,0x84210843
  5c0cdd:	89 c8                	mov    eax,ecx
  5c0cdf:	f7 ea                	imul   edx
  5c0ce1:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5c0ce4:	89 c2                	mov    edx,eax
  5c0ce6:	c1 fa 04             	sar    edx,0x4
  5c0ce9:	89 c8                	mov    eax,ecx
  5c0ceb:	c1 f8 1f             	sar    eax,0x1f
  5c0cee:	29 c2                	sub    edx,eax
  5c0cf0:	89 d0                	mov    eax,edx
  5c0cf2:	c1 e0 05             	shl    eax,0x5
  5c0cf5:	29 d0                	sub    eax,edx
  5c0cf7:	89 ca                	mov    edx,ecx
  5c0cf9:	29 c2                	sub    edx,eax
  5c0cfb:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c0cfe:	0f be d8             	movsx  ebx,al
  5c0d01:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d08:	b9 00 00 00 00       	mov    ecx,0x0
  5c0d0d:	89 de                	mov    esi,ebx
  5c0d0f:	48 89 c7             	mov    rdi,rax
  5c0d12:	e8 15 b3 ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5c0d17:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d1e:	ba 01 00 00 00       	mov    edx,0x1
  5c0d23:	be 10 00 00 00       	mov    esi,0x10
  5c0d28:	48 89 c7             	mov    rdi,rax
  5c0d2b:	e8 68 86 fe ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5c0d30:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d37:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5c0d3e:	48 0f bf c0          	movsx  rax,ax
  5c0d42:	48 89 c2             	mov    rdx,rax
  5c0d45:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d4c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5c0d53:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c0d59:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c0d5f:	b9 00 00 00 00       	mov    ecx,0x0
  5c0d64:	be 08 00 00 00       	mov    esi,0x8
  5c0d69:	48 89 c7             	mov    rdi,rax
  5c0d6c:	e8 3f a4 fe ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5c0d71:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d78:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c0d7e:	be c2 00 00 00       	mov    esi,0xc2
  5c0d83:	48 89 c7             	mov    rdi,rax
  5c0d86:	e8 af 3a f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c0d8b:	89 c2                	mov    edx,eax
  5c0d8d:	83 e2 fe             	and    edx,0xfffffffe
  5c0d90:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0d97:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c0d9d:	b9 00 00 00 00       	mov    ecx,0x0
  5c0da2:	be c2 00 00 00       	mov    esi,0xc2
  5c0da7:	48 89 c7             	mov    rdi,rax
  5c0daa:	e8 31 9e 04 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5c0daf:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5c0db3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0db6:	48 83 c0 10          	add    rax,0x10
  5c0dba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c0dbd:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5c0dc1:	be 00 00 00 00       	mov    esi,0x0
  5c0dc6:	48 89 d7             	mov    rdi,rdx
  5c0dc9:	ff d0                	call   rax
  5c0dcb:	89 c2                	mov    edx,eax
  5c0dcd:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0dd4:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c0ddb:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c0de1:	89 c2                	mov    edx,eax
  5c0de3:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0dea:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0df0:	e9 8d 01 00 00       	jmp    5c0f82 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6b4>
  5c0df5:	83 bd 5c ff ff ff 0b 	cmp    DWORD PTR [rbp-0xa4],0xb
  5c0dfc:	0f 85 55 01 00 00    	jne    5c0f57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f689>
  5c0e02:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0e08:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0e0e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5c0e14:	b9 00 00 00 00       	mov    ecx,0x0
  5c0e19:	89 c6                	mov    esi,eax
  5c0e1b:	48 8b 05 fe ca 8c 01 	mov    rax,QWORD PTR [rip+0x18ccafe]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5c0e22:	48 89 c7             	mov    rdi,rax
  5c0e25:	e8 16 f3 0f 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5c0e2a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5c0e2e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5c0e33:	74 76                	je     5c0eab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f5dd>
  5c0e35:	48 8b 05 8c d6 8c 01 	mov    rax,QWORD PTR [rip+0x18cd68c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5c0e3c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5c0e3f:	89 c2                	mov    edx,eax
  5c0e41:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0e48:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5c0e4f:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0e55:	89 c6                	mov    esi,eax
  5c0e57:	48 89 cf             	mov    rdi,rcx
  5c0e5a:	e8 d3 45 0f 00       	call   6b5432 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xb650>
  5c0e5f:	85 c0                	test   eax,eax
  5c0e61:	7f 48                	jg     5c0eab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f5dd>
  5c0e63:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0e6a:	48 8d b0 f8 12 00 00 	lea    rsi,[rax+0x12f8]
  5c0e71:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0e78:	48 8d 88 f4 12 00 00 	lea    rcx,[rax+0x12f4]
  5c0e7f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0e86:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5c0e89:	8b 95 20 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe0]
  5c0e8f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5c0e93:	49 89 f0             	mov    r8,rsi
  5c0e96:	89 de                	mov    esi,ebx
  5c0e98:	48 89 c7             	mov    rdi,rax
  5c0e9b:	e8 d6 f8 0d 00       	call   6a0776 <_ZN10KMissleSetD1Ev@@Base+0xb484>
  5c0ea0:	85 c0                	test   eax,eax
  5c0ea2:	74 07                	je     5c0eab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f5dd>
  5c0ea4:	b8 01 00 00 00       	mov    eax,0x1
  5c0ea9:	eb 05                	jmp    5c0eb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f5e2>
  5c0eab:	b8 00 00 00 00       	mov    eax,0x0
  5c0eb0:	84 c0                	test   al,al
  5c0eb2:	0f 84 98 00 00 00    	je     5c0f50 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f682>
  5c0eb8:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0ebf:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5c0ec5:	83 f8 ff             	cmp    eax,0xffffffff
  5c0ec8:	75 29                	jne    5c0ef3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f625>
  5c0eca:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0ed1:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5c0ed7:	89 c3                	mov    ebx,eax
  5c0ed9:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0ee0:	48 89 c7             	mov    rdi,rax
  5c0ee3:	e8 e2 8f ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5c0ee8:	39 c3                	cmp    ebx,eax
  5c0eea:	75 07                	jne    5c0ef3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f625>
  5c0eec:	b8 01 00 00 00       	mov    eax,0x1
  5c0ef1:	eb 05                	jmp    5c0ef8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f62a>
  5c0ef3:	b8 00 00 00 00       	mov    eax,0x0
  5c0ef8:	84 c0                	test   al,al
  5c0efa:	74 5b                	je     5c0f57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f689>
  5c0efc:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0f03:	c7 80 40 12 00 00 00 	mov    DWORD PTR [rax+0x1240],0x0
  5c0f0a:	00 00 00 
  5c0f0d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0f14:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5c0f1b:	48 0f bf c0          	movsx  rax,ax
  5c0f1f:	48 89 c2             	mov    rdx,rax
  5c0f22:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0f29:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5c0f30:	41 b9 01 00 00 00    	mov    r9d,0x1
  5c0f36:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c0f3c:	b9 00 00 00 00       	mov    ecx,0x0
  5c0f41:	be 08 00 00 00       	mov    esi,0x8
  5c0f46:	48 89 c7             	mov    rdi,rax
  5c0f49:	e8 62 a2 fe ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5c0f4e:	eb 07                	jmp    5c0f57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f689>
  5c0f50:	b8 00 00 00 00       	mov    eax,0x0
  5c0f55:	eb 58                	jmp    5c0faf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6e1>
  5c0f57:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0f5d:	89 c2                	mov    edx,eax
  5c0f5f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0f66:	66 89 90 88 13 00 00 	mov    WORD PTR [rax+0x1388],dx
  5c0f6d:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5c0f73:	89 c2                	mov    edx,eax
  5c0f75:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5c0f7c:	88 90 8a 13 00 00    	mov    BYTE PTR [rax+0x138a],dl
  5c0f82:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  5c0f89:	00 
  5c0f8a:	74 1e                	je     5c0faa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f6dc>
  5c0f8c:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  5c0f93:	48 8d 90 28 73 08 00 	lea    rdx,[rax+0x87328]
  5c0f9a:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5c0fa0:	89 c6                	mov    esi,eax
  5c0fa2:	48 89 d7             	mov    rdi,rdx
  5c0fa5:	e8 c6 41 33 00       	call   8f5170 <_ZN18KAntiBotSignConfigD1Ev@@Base+0x58ca>
  5c0faa:	b8 01 00 00 00       	mov    eax,0x1
  5c0faf:	48 81 c4 f0 00 00 00 	add    rsp,0xf0
  5c0fb6:	5b                   	pop    rbx
  5c0fb7:	41 5c                	pop    r12
  5c0fb9:	c9                   	leave
  5c0fba:	c3                   	ret
  5c0fbb:	90                   	nop

# RANGE 0x5ce05a..0x5ce0e4 (end exclusive)

[matching static-derived ELF]:     file format elf64-x86-64


Disassembly of section .text:

00000000005ce05a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78c>:
  5ce05a:	55                   	push   rbp
  5ce05b:	48 89 e5             	mov    rbp,rsp
  5ce05e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5ce062:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce066:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5ce06d:	0f be d0             	movsx  edx,al
  5ce070:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce074:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5ce07b:	0f b6 c0             	movzx  eax,al
  5ce07e:	0f af c2             	imul   eax,edx
  5ce081:	83 c0 32             	add    eax,0x32
  5ce084:	89 c1                	mov    ecx,eax
  5ce086:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce08a:	0f b6 90 42 14 00 00 	movzx  edx,BYTE PTR [rax+0x1442]
  5ce091:	89 c8                	mov    eax,ecx
  5ce093:	0f af c2             	imul   eax,edx
  5ce096:	89 c2                	mov    edx,eax
  5ce098:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce09c:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5ce0a3:	8d 04 02             	lea    eax,[rdx+rax*1]
  5ce0a6:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5ce0a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0ad:	0f b6 80 42 14 00 00 	movzx  eax,BYTE PTR [rax+0x1442]
  5ce0b4:	3c ff                	cmp    al,0xff
  5ce0b6:	74 1a                	je     5ce0d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c804>
  5ce0b8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0bc:	0f b6 80 42 14 00 00 	movzx  eax,BYTE PTR [rax+0x1442]
  5ce0c3:	8d 50 01             	lea    edx,[rax+0x1]
  5ce0c6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0ca:	88 90 42 14 00 00    	mov    BYTE PTR [rax+0x1442],dl
  5ce0d0:	eb 0b                	jmp    5ce0dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c80f>
  5ce0d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ce0d6:	c6 80 42 14 00 00 01 	mov    BYTE PTR [rax+0x1442],0x1
  5ce0dd:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5ce0e1:	c9                   	leave
  5ce0e2:	c3                   	ret
  5ce0e3:	90                   	nop

# RANGE 0x5d764a..0x5d769c (end exclusive)

[matching static-derived ELF]:     file format elf64-x86-64


Disassembly of section .text:

00000000005d764a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5d7c>:
  5d764a:	55                   	push   rbp
  5d764b:	48 89 e5             	mov    rbp,rsp
  5d764e:	48 83 ec 20          	sub    rsp,0x20
  5d7652:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d7656:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d7659:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d765d:	48 89 c7             	mov    rdi,rax
  5d7660:	e8 f5 69 ff ff       	call   5ce05a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78c>
  5d7665:	89 c2                	mov    edx,eax
  5d7667:	b9 29 00 00 00       	mov    ecx,0x29
  5d766c:	89 d0                	mov    eax,edx
  5d766e:	f6 e1                	mul    cl
  5d7670:	66 c1 e8 08          	shr    ax,0x8
  5d7674:	c0 e8 04             	shr    al,0x4
  5d7677:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5d767a:	b9 64 00 00 00       	mov    ecx,0x64
  5d767f:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5d7683:	0f af c1             	imul   eax,ecx
  5d7686:	89 d1                	mov    ecx,edx
  5d7688:	28 c1                	sub    cl,al
  5d768a:	89 c8                	mov    eax,ecx
  5d768c:	88 45 ff             	mov    BYTE PTR [rbp-0x1],al
  5d768f:	0f b6 45 ff          	movzx  eax,BYTE PTR [rbp-0x1]
  5d7693:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5d7696:	0f 9c c0             	setl   al
  5d7699:	c9                   	leave
  5d769a:	c3                   	ret
  5d769b:	90                   	nop

# RANGE 0x4e6812..0x4e68c0 (end exclusive)

[matching static-derived ELF]:     file format elf64-x86-64


Disassembly of section .text:

00000000004e6812 <_ZN12KNpcTemplateD1Ev@@Base+0xe068>:
  4e6812:	55                   	push   rbp
  4e6813:	48 89 e5             	mov    rbp,rsp
  4e6816:	48 83 ec 60          	sub    rsp,0x60
  4e681a:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  4e681e:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  4e6821:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4e6825:	48 89 c7             	mov    rdi,rax
  4e6828:	e8 17 c5 00 00       	call   4f2d44 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9ec2>
  4e682d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4e6831:	48 8d 90 60 72 08 00 	lea    rdx,[rax+0x87260]
  4e6838:	48 8d 45 b4          	lea    rax,[rbp-0x4c]
  4e683c:	48 89 c6             	mov    rsi,rax
  4e683f:	48 89 d7             	mov    rdi,rdx
  4e6842:	e8 ed e6 00 00       	call   4f4f34 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1b8e>
  4e6847:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4e684b:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4e684f:	ba 10 00 00 00       	mov    edx,0x10
  4e6854:	be 00 00 00 00       	mov    esi,0x0
  4e6859:	48 89 c7             	mov    rdi,rax
  4e685c:	e8 07 4a f6 ff       	call   44b268 <memset@plt>
  4e6861:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4e6865:	48 05 60 72 08 00    	add    rax,0x87260
  4e686b:	48 89 c7             	mov    rdi,rax
  4e686e:	e8 e7 e6 00 00       	call   4f4f5a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bb4>
  4e6873:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4e6877:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  4e687b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4e687f:	48 89 d6             	mov    rsi,rdx
  4e6882:	48 89 c7             	mov    rdi,rax
  4e6885:	e8 ea e6 00 00       	call   4f4f74 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bce>
  4e688a:	84 c0                	test   al,al
  4e688c:	74 1e                	je     4e68ac <_ZN12KNpcTemplateD1Ev@@Base+0xe102>
  4e688e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  4e6892:	48 89 c7             	mov    rdi,rax
  4e6895:	e8 fc e6 00 00       	call   4f4f96 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bf0>
  4e689a:	48 8b 50 04          	mov    rdx,QWORD PTR [rax+0x4]
  4e689e:	48 89 55 f0          	mov    QWORD PTR [rbp-0x10],rdx
  4e68a2:	48 8b 40 0c          	mov    rax,QWORD PTR [rax+0xc]
  4e68a6:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e68aa:	eb 10                	jmp    4e68bc <_ZN12KNpcTemplateD1Ev@@Base+0xe112>
  4e68ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4e68b0:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4e68b4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e68b8:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e68bc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]

# RANGE 0x6b13e4..0x6b1442 (end exclusive)

[matching static-derived ELF]:     file format elf64-x86-64


Disassembly of section .text:

00000000006b13e4 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x7602>:
  6b13e4:	55                   	push   rbp
  6b13e5:	48 89 e5             	mov    rbp,rsp
  6b13e8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b13ec:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6b13ef:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  6b13f2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b13f6:	48 63 d2             	movsxd rdx,edx
  6b13f9:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6b13fd:	c9                   	leave
  6b13fe:	c3                   	ret
  6b13ff:	90                   	nop
  6b1400:	55                   	push   rbp
  6b1401:	48 89 e5             	mov    rbp,rsp
  6b1404:	53                   	push   rbx
  6b1405:	48 89 7d f0          	mov    QWORD PTR [rbp-0x10],rdi
  6b1409:	89 75 ec             	mov    DWORD PTR [rbp-0x14],esi
  6b140c:	89 55 e8             	mov    DWORD PTR [rbp-0x18],edx
  6b140f:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6b1412:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6b1415:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  6b1419:	48 63 da             	movsxd rbx,edx
  6b141c:	48 63 d0             	movsxd rdx,eax
  6b141f:	48 89 d0             	mov    rax,rdx
  6b1422:	48 c1 e0 02          	shl    rax,0x2
  6b1426:	48 01 d0             	add    rax,rdx
  6b1429:	48 01 c0             	add    rax,rax
  6b142c:	48 01 d0             	add    rax,rdx
  6b142f:	48 c1 e0 03          	shl    rax,0x3
  6b1433:	48 01 d8             	add    rax,rbx
  6b1436:	48 83 c0 24          	add    rax,0x24
  6b143a:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6b143e:	5b                   	pop    rbx
  6b143f:	c9                   	leave
  6b1440:	c3                   	ret
  6b1441:	90                   	nop
