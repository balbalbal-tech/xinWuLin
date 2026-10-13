
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052fc68 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base>:
  52fc68:	55                   	push   rbp
  52fc69:	48 89 e5             	mov    rbp,rsp
  52fc6c:	53                   	push   rbx
  52fc6d:	48 83 ec 28          	sub    rsp,0x28
  52fc71:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  52fc75:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  52fc79:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  52fc7e:	0f 84 09 03 00 00    	je     52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52fc84:	48 c7 45 e0 00 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  52fc8c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fc90:	48 89 c7             	mov    rdi,rax
  52fc93:	e8 56 a2 f8 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  52fc98:	85 c0                	test   eax,eax
  52fc9a:	0f 95 c0             	setne  al
  52fc9d:	84 c0                	test   al,al
  52fc9f:	74 10                	je     52fcb1 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x49>
  52fca1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fca5:	48 89 c7             	mov    rdi,rax
  52fca8:	e8 e7 fe 0c 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  52fcad:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  52fcb1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fcb5:	48 8b 90 a8 00 00 00 	mov    rdx,QWORD PTR [rax+0xa8]
  52fcbc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fcc0:	48 8b 80 00 18 00 00 	mov    rax,QWORD PTR [rax+0x1800]
  52fcc7:	48 39 c2             	cmp    rdx,rax
  52fcca:	74 29                	je     52fcf5 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x8d>
  52fccc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fcd0:	48 8b 90 00 18 00 00 	mov    rdx,QWORD PTR [rax+0x1800]
  52fcd7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fcdb:	be 0f 00 00 00       	mov    esi,0xf
  52fce0:	48 89 c7             	mov    rdi,rax
  52fce3:	e8 84 35 00 00       	call   53326c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x199e>
  52fce8:	85 c0                	test   eax,eax
  52fcea:	0f 94 c0             	sete   al
  52fced:	84 c0                	test   al,al
  52fcef:	0f 85 88 02 00 00    	jne    52ff7d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x315>
  52fcf5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fcf9:	8b 98 b0 00 00 00    	mov    ebx,DWORD PTR [rax+0xb0]
  52fcff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fd03:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fd09:	be 02 00 00 00       	mov    esi,0x2
  52fd0e:	48 89 c7             	mov    rdi,rax
  52fd11:	e8 24 4b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fd16:	39 c3                	cmp    ebx,eax
  52fd18:	0f 95 c0             	setne  al
  52fd1b:	84 c0                	test   al,al
  52fd1d:	74 37                	je     52fd56 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0xee>
  52fd1f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fd23:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fd29:	be 02 00 00 00       	mov    esi,0x2
  52fd2e:	48 89 c7             	mov    rdi,rax
  52fd31:	e8 04 4b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fd36:	89 c2                	mov    edx,eax
  52fd38:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fd3c:	be 13 00 00 00       	mov    esi,0x13
  52fd41:	48 89 c7             	mov    rdi,rax
  52fd44:	e8 ad 22 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52fd49:	85 c0                	test   eax,eax
  52fd4b:	0f 94 c0             	sete   al
  52fd4e:	84 c0                	test   al,al
  52fd50:	0f 85 2a 02 00 00    	jne    52ff80 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x318>
  52fd56:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fd5a:	8b 98 b4 00 00 00    	mov    ebx,DWORD PTR [rax+0xb4]
  52fd60:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fd64:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fd6a:	be 0f 00 00 00       	mov    esi,0xf
  52fd6f:	48 89 c7             	mov    rdi,rax
  52fd72:	e8 c3 4a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fd77:	39 c3                	cmp    ebx,eax
  52fd79:	0f 95 c0             	setne  al
  52fd7c:	84 c0                	test   al,al
  52fd7e:	74 37                	je     52fdb7 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x14f>
  52fd80:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fd84:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fd8a:	be 0f 00 00 00       	mov    esi,0xf
  52fd8f:	48 89 c7             	mov    rdi,rax
  52fd92:	e8 a3 4a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fd97:	89 c2                	mov    edx,eax
  52fd99:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fd9d:	be 17 00 00 00       	mov    esi,0x17
  52fda2:	48 89 c7             	mov    rdi,rax
  52fda5:	e8 4c 22 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52fdaa:	85 c0                	test   eax,eax
  52fdac:	0f 94 c0             	sete   al
  52fdaf:	84 c0                	test   al,al
  52fdb1:	0f 85 cc 01 00 00    	jne    52ff83 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x31b>
  52fdb7:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  52fdbc:	74 40                	je     52fdfe <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x196>
  52fdbe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fdc2:	8b 90 b8 00 00 00    	mov    edx,DWORD PTR [rax+0xb8]
  52fdc8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52fdcc:	8b 80 80 71 08 00    	mov    eax,DWORD PTR [rax+0x87180]
  52fdd2:	39 c2                	cmp    edx,eax
  52fdd4:	74 28                	je     52fdfe <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x196>
  52fdd6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  52fdda:	8b 90 80 71 08 00    	mov    edx,DWORD PTR [rax+0x87180]
  52fde0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fde4:	be 1a 00 00 00       	mov    esi,0x1a
  52fde9:	48 89 c7             	mov    rdi,rax
  52fdec:	e8 05 22 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52fdf1:	85 c0                	test   eax,eax
  52fdf3:	0f 94 c0             	sete   al
  52fdf6:	84 c0                	test   al,al
  52fdf8:	0f 85 88 01 00 00    	jne    52ff86 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x31e>
  52fdfe:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fe02:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fe08:	be 04 00 00 00       	mov    esi,0x4
  52fe0d:	48 89 c7             	mov    rdi,rax
  52fe10:	e8 25 4a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fe15:	8d 88 df 2e 00 00    	lea    ecx,[rax+0x2edf]
  52fe1b:	ba f1 19 76 05       	mov    edx,0x57619f1
  52fe20:	89 c8                	mov    eax,ecx
  52fe22:	f7 ea                	imul   edx
  52fe24:	c1 fa 08             	sar    edx,0x8
  52fe27:	89 c8                	mov    eax,ecx
  52fe29:	c1 f8 1f             	sar    eax,0x1f
  52fe2c:	89 d1                	mov    ecx,edx
  52fe2e:	29 c1                	sub    ecx,eax
  52fe30:	89 c8                	mov    eax,ecx
  52fe32:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  52fe35:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fe39:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fe3f:	be 03 00 00 00       	mov    esi,0x3
  52fe44:	48 89 c7             	mov    rdi,rax
  52fe47:	e8 ee 49 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fe4c:	8d 88 df 2e 00 00    	lea    ecx,[rax+0x2edf]
  52fe52:	ba f1 19 76 05       	mov    edx,0x57619f1
  52fe57:	89 c8                	mov    eax,ecx
  52fe59:	f7 ea                	imul   edx
  52fe5b:	c1 fa 08             	sar    edx,0x8
  52fe5e:	89 c8                	mov    eax,ecx
  52fe60:	c1 f8 1f             	sar    eax,0x1f
  52fe63:	89 d1                	mov    ecx,edx
  52fe65:	29 c1                	sub    ecx,eax
  52fe67:	89 c8                	mov    eax,ecx
  52fe69:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  52fe6c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fe70:	0f b6 80 bc 00 00 00 	movzx  eax,BYTE PTR [rax+0xbc]
  52fe77:	0f be c0             	movsx  eax,al
  52fe7a:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  52fe7d:	75 13                	jne    52fe92 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x22a>
  52fe7f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fe83:	0f b6 80 bd 00 00 00 	movzx  eax,BYTE PTR [rax+0xbd]
  52fe8a:	0f be c0             	movsx  eax,al
  52fe8d:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  52fe90:	74 29                	je     52febb <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x253>
  52fe92:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  52fe95:	c1 e0 08             	shl    eax,0x8
  52fe98:	89 c2                	mov    edx,eax
  52fe9a:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  52fe9d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52fea1:	be 1b 00 00 00       	mov    esi,0x1b
  52fea6:	48 89 c7             	mov    rdi,rax
  52fea9:	e8 48 21 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52feae:	85 c0                	test   eax,eax
  52feb0:	0f 94 c0             	sete   al
  52feb3:	84 c0                	test   al,al
  52feb5:	0f 85 ce 00 00 00    	jne    52ff89 <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x321>
  52febb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52febf:	0f b7 80 be 00 00 00 	movzx  eax,WORD PTR [rax+0xbe]
  52fec6:	0f bf d8             	movsx  ebx,ax
  52fec9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52fecd:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fed3:	be 17 00 00 00       	mov    esi,0x17
  52fed8:	48 89 c7             	mov    rdi,rax
  52fedb:	e8 5a 49 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fee0:	39 c3                	cmp    ebx,eax
  52fee2:	0f 95 c0             	setne  al
  52fee5:	84 c0                	test   al,al
  52fee7:	74 33                	je     52ff1c <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x2b4>
  52fee9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52feed:	48 05 c0 01 00 00    	add    rax,0x1c0
  52fef3:	be 17 00 00 00       	mov    esi,0x17
  52fef8:	48 89 c7             	mov    rdi,rax
  52fefb:	e8 3a 49 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52ff00:	89 c2                	mov    edx,eax
  52ff02:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52ff06:	be 40 00 00 00       	mov    esi,0x40
  52ff0b:	48 89 c7             	mov    rdi,rax
  52ff0e:	e8 e3 20 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52ff13:	85 c0                	test   eax,eax
  52ff15:	0f 94 c0             	sete   al
  52ff18:	84 c0                	test   al,al
  52ff1a:	75 70                	jne    52ff8c <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x324>
  52ff1c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52ff20:	0f b7 80 c0 00 00 00 	movzx  eax,WORD PTR [rax+0xc0]
  52ff27:	0f bf d8             	movsx  ebx,ax
  52ff2a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52ff2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  52ff34:	be 44 00 00 00       	mov    esi,0x44
  52ff39:	48 89 c7             	mov    rdi,rax
  52ff3c:	e8 f9 48 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52ff41:	39 c3                	cmp    ebx,eax
  52ff43:	0f 95 c0             	setne  al
  52ff46:	84 c0                	test   al,al
  52ff48:	74 43                	je     52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff4a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  52ff4e:	48 05 c0 01 00 00    	add    rax,0x1c0
  52ff54:	be 44 00 00 00       	mov    esi,0x44
  52ff59:	48 89 c7             	mov    rdi,rax
  52ff5c:	e8 d9 48 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52ff61:	89 c2                	mov    edx,eax
  52ff63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  52ff67:	be 41 00 00 00       	mov    esi,0x41
  52ff6c:	48 89 c7             	mov    rdi,rax
  52ff6f:	e8 82 20 00 00       	call   531ff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x728>
  52ff74:	85 c0                	test   eax,eax
  52ff76:	0f 94 c0             	sete   al
  52ff79:	84 c0                	test   al,al
  52ff7b:	eb 10                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff7d:	90                   	nop
  52ff7e:	eb 0d                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff80:	90                   	nop
  52ff81:	eb 0a                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff83:	90                   	nop
  52ff84:	eb 07                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff86:	90                   	nop
  52ff87:	eb 04                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff89:	90                   	nop
  52ff8a:	eb 01                	jmp    52ff8d <_ZN16KPlayerSyncCheck13CheckSyncElemEP4KNpc@@Base+0x325>
  52ff8c:	90                   	nop
  52ff8d:	48 83 c4 28          	add    rsp,0x28
  52ff91:	5b                   	pop    rbx
  52ff92:	c9                   	leave
  52ff93:	c3                   	ret
