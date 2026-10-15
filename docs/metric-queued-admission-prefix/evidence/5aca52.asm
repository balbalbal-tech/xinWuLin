
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>:
  5aca52:	55                   	push   rbp
  5aca53:	48 89 e5             	mov    rbp,rsp
  5aca56:	53                   	push   rbx
  5aca57:	48 83 ec 58          	sub    rsp,0x58
  5aca5b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5aca5f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  5aca62:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  5aca65:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  5aca68:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  5aca6c:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  5aca70:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  5aca73:	8b 45 20             	mov    eax,DWORD PTR [rbp+0x20]
  5aca76:	88 55 b0             	mov    BYTE PTR [rbp-0x50],dl
  5aca79:	88 45 ac             	mov    BYTE PTR [rbp-0x54],al
  5aca7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5aca80:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aca86:	25 00 00 10 00       	and    eax,0x100000
  5aca8b:	85 c0                	test   eax,eax
  5aca8d:	0f 85 41 02 00 00    	jne    5accd4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b406>
  5aca93:	8b 7d b4             	mov    edi,DWORD PTR [rbp-0x4c]
  5aca96:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  5aca99:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5aca9c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5aca9f:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  5acaa2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acaa6:	41 89 f9             	mov    r9d,edi
  5acaa9:	41 89 f0             	mov    r8d,esi
  5acaac:	89 de                	mov    esi,ebx
  5acaae:	48 89 c7             	mov    rdi,rax
  5acab1:	e8 2c 02 00 00       	call   5acce2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b414>
  5acab6:	85 c0                	test   eax,eax
  5acab8:	0f 94 c0             	sete   al
  5acabb:	84 c0                	test   al,al
  5acabd:	0f 85 14 02 00 00    	jne    5accd7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b409>
  5acac3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acac7:	48 89 c7             	mov    rdi,rax
  5acaca:	e8 39 d4 f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5acacf:	89 c2                	mov    edx,eax
  5acad1:	48 8b 05 f0 19 8e 01 	mov    rax,QWORD PTR [rip+0x18e19f0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5acad8:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5acadf:	89 d6                	mov    esi,edx
  5acae1:	48 89 c7             	mov    rdi,rax
  5acae4:	e8 53 84 f2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5acae9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5acaed:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5acaf2:	74 28                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acaf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5acaf8:	be 00 00 04 00       	mov    esi,0x40000
  5acafd:	48 89 c7             	mov    rdi,rax
  5acb00:	e8 b3 7e f2 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  5acb05:	85 c0                	test   eax,eax
  5acb07:	74 13                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb09:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acb0d:	74 0d                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb0f:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acb13:	74 07                	je     5acb1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b24e>
  5acb15:	b8 01 00 00 00       	mov    eax,0x1
  5acb1a:	eb 05                	jmp    5acb21 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b253>
  5acb1c:	b8 00 00 00 00       	mov    eax,0x0
  5acb21:	84 c0                	test   al,al
  5acb23:	0f 85 b1 01 00 00    	jne    5accda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40c>
  5acb29:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acb2d:	0f 85 96 00 00 00    	jne    5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acb33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb37:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acb3d:	83 f8 07             	cmp    eax,0x7
  5acb40:	0f 85 83 00 00 00    	jne    5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acb46:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acb4a:	48 89 c7             	mov    rdi,rax
  5acb4d:	e8 a6 a9 02 00       	call   5d74f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5c2a>
  5acb52:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5acb56:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5acb5b:	74 56                	je     5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acb5d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb64:	48 83 c0 10          	add    rax,0x10
  5acb68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb6b:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5acb6f:	be 04 00 00 00       	mov    esi,0x4
  5acb74:	48 89 d7             	mov    rdi,rdx
  5acb77:	ff d0                	call   rax
  5acb79:	83 f8 14             	cmp    eax,0x14
  5acb7c:	75 35                	jne    5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acb7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5acb82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb85:	48 83 c0 18          	add    rax,0x18
  5acb89:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5acb8c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5acb90:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5acb97:	0f be d2             	movsx  edx,dl
  5acb9a:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  5acb9e:	be 42 00 00 00       	mov    esi,0x42
  5acba3:	48 89 cf             	mov    rdi,rcx
  5acba6:	ff d0                	call   rax
  5acba8:	85 c0                	test   eax,eax
  5acbaa:	79 07                	jns    5acbb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2e5>
  5acbac:	b8 01 00 00 00       	mov    eax,0x1
  5acbb1:	eb 05                	jmp    5acbb8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2ea>
  5acbb3:	b8 00 00 00 00       	mov    eax,0x0
  5acbb8:	84 c0                	test   al,al
  5acbba:	74 0d                	je     5acbc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b2fb>
  5acbbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbc0:	8b 80 00 13 00 00    	mov    eax,DWORD PTR [rax+0x1300]
  5acbc6:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5acbc9:	83 7d c4 08          	cmp    DWORD PTR [rbp-0x3c],0x8
  5acbcd:	74 06                	je     5acbd5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b307>
  5acbcf:	83 7d c4 09          	cmp    DWORD PTR [rbp-0x3c],0x9
  5acbd3:	75 12                	jne    5acbe7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b319>
  5acbd5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbd9:	48 05 4c 14 00 00    	add    rax,0x144c
  5acbdf:	48 89 c7             	mov    rdi,rax
  5acbe2:	e8 43 df 02 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5acbe7:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5acbeb:	75 1c                	jne    5acc09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b33b>
  5acbed:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acbf1:	be 17 00 00 00       	mov    esi,0x17
  5acbf6:	48 89 c7             	mov    rdi,rax
  5acbf9:	e8 08 7d f2 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5acbfe:	85 c0                	test   eax,eax
  5acc00:	74 07                	je     5acc09 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b33b>
  5acc02:	b8 01 00 00 00       	mov    eax,0x1
  5acc07:	eb 05                	jmp    5acc0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b340>
  5acc09:	b8 00 00 00 00       	mov    eax,0x0
  5acc0e:	84 c0                	test   al,al
  5acc10:	74 0c                	je     5acc1e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b350>
  5acc12:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc16:	48 89 c7             	mov    rdi,rax
  5acc19:	e8 22 ed 00 00       	call   5bb940 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a072>
  5acc1e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc22:	48 05 4c 14 00 00    	add    rax,0x144c
  5acc28:	48 89 c7             	mov    rdi,rax
  5acc2b:	e8 dc dd 02 00       	call   5daa0c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa913e>
  5acc30:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5acc34:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5acc39:	0f 84 9c 00 00 00    	je     5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5acc3f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc43:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5acc46:	89 10                	mov    DWORD PTR [rax],edx
  5acc48:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc4c:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5acc4f:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  5acc52:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc56:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5acc59:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  5acc5c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc60:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  5acc63:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  5acc66:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc6a:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5acc6d:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5acc70:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5acc74:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  5acc77:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  5acc7a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc7e:	48 89 c7             	mov    rdi,rax
  5acc81:	e8 68 d2 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5acc86:	85 c0                	test   eax,eax
  5acc88:	0f 95 c0             	setne  al
  5acc8b:	84 c0                	test   al,al
  5acc8d:	74 1c                	je     5accab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b3dd>
  5acc8f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acc93:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5acc99:	89 c2                	mov    edx,eax
  5acc9b:	81 e2 ff ff f7 ff    	and    edx,0xfff7ffff
  5acca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acca5:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5accab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5accaf:	48 89 c7             	mov    rdi,rax
  5accb2:	e8 ab 12 02 00       	call   5cdf62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c694>
  5accb7:	48 8b 05 aa 12 8e 01 	mov    rax,QWORD PTR [rip+0x18e12aa]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5accbe:	48 89 c7             	mov    rdi,rax
  5accc1:	e8 c4 7d f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5accc6:	89 c2                	mov    edx,eax
  5accc8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5acccc:	89 90 e4 18 00 00    	mov    DWORD PTR [rax+0x18e4],edx
  5accd2:	eb 07                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accd4:	90                   	nop
  5accd5:	eb 04                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accd7:	90                   	nop
  5accd8:	eb 01                	jmp    5accdb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b40d>
  5accda:	90                   	nop
  5accdb:	48 83 c4 58          	add    rsp,0x58
  5accdf:	5b                   	pop    rbx
  5acce0:	c9                   	leave
  5acce1:	c3                   	ret
