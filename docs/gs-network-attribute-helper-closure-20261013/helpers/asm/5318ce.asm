
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005318ce <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base>:
  5318ce:	55                   	push   rbp
  5318cf:	48 89 e5             	mov    rbp,rsp
  5318d2:	41 54                	push   r12
  5318d4:	53                   	push   rbx
  5318d5:	48 83 ec 50          	sub    rsp,0x50
  5318d9:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5318dd:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  5318e1:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5318e6:	0f 84 00 07 00 00    	je     531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  5318ec:	48 c7 45 b8 00 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  5318f4:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5318f8:	48 89 c7             	mov    rdi,rax
  5318fb:	e8 ee 85 f8 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  531900:	85 c0                	test   eax,eax
  531902:	0f 95 c0             	setne  al
  531905:	84 c0                	test   al,al
  531907:	74 10                	je     531919 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x4b>
  531909:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  53190d:	48 89 c7             	mov    rdi,rax
  531910:	e8 7f e2 0c 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  531915:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  531919:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  53191d:	48 89 c6             	mov    rsi,rax
  531920:	48 8b 05 c1 b0 95 01 	mov    rax,QWORD PTR [rip+0x195b0c1]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  531927:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  53192e:	e8 f1 cc 11 00       	call   64e624 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b04>
  531933:	66 89 45 c2          	mov    WORD PTR [rbp-0x3e],ax
  531937:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  53193b:	0f b7 80 7c 01 00 00 	movzx  eax,WORD PTR [rax+0x17c]
  531942:	66 3b 45 c2          	cmp    ax,WORD PTR [rbp-0x3e]
  531946:	74 22                	je     53196a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c>
  531948:	0f bf 55 c2          	movsx  edx,WORD PTR [rbp-0x3e]
  53194c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531950:	be 00 00 00 00       	mov    esi,0x0
  531955:	48 89 c7             	mov    rdi,rax
  531958:	e8 4d 18 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  53195d:	85 c0                	test   eax,eax
  53195f:	0f 94 c0             	sete   al
  531962:	84 c0                	test   al,al
  531964:	0f 85 51 06 00 00    	jne    531fbb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6ed>
  53196a:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  53196e:	48 05 c0 01 00 00    	add    rax,0x1c0
  531974:	be 2d 00 00 00       	mov    esi,0x2d
  531979:	48 89 c7             	mov    rdi,rax
  53197c:	e8 b9 2e fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531981:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  531984:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531988:	0f b7 80 7e 01 00 00 	movzx  eax,WORD PTR [rax+0x17e]
  53198f:	98                   	cwde
  531990:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  531993:	74 21                	je     5319b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xe8>
  531995:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  531998:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  53199c:	be 01 00 00 00       	mov    esi,0x1
  5319a1:	48 89 c7             	mov    rdi,rax
  5319a4:	e8 01 18 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  5319a9:	85 c0                	test   eax,eax
  5319ab:	0f 94 c0             	sete   al
  5319ae:	84 c0                	test   al,al
  5319b0:	0f 85 08 06 00 00    	jne    531fbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6f0>
  5319b6:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5319ba:	48 05 c0 01 00 00    	add    rax,0x1c0
  5319c0:	be 67 00 00 00       	mov    esi,0x67
  5319c5:	48 89 c7             	mov    rdi,rax
  5319c8:	e8 6d 2e fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5319cd:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5319d0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5319d4:	0f b7 80 82 01 00 00 	movzx  eax,WORD PTR [rax+0x182]
  5319db:	98                   	cwde
  5319dc:	3b 45 c8             	cmp    eax,DWORD PTR [rbp-0x38]
  5319df:	74 21                	je     531a02 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x134>
  5319e1:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  5319e4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5319e8:	be 03 00 00 00       	mov    esi,0x3
  5319ed:	48 89 c7             	mov    rdi,rax
  5319f0:	e8 b5 17 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  5319f5:	85 c0                	test   eax,eax
  5319f7:	0f 94 c0             	sete   al
  5319fa:	84 c0                	test   al,al
  5319fc:	0f 85 bf 05 00 00    	jne    531fc1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6f3>
  531a02:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531a06:	48 05 c0 01 00 00    	add    rax,0x1c0
  531a0c:	be 9a 00 00 00       	mov    esi,0x9a
  531a11:	48 89 c7             	mov    rdi,rax
  531a14:	e8 21 2e fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531a19:	89 c3                	mov    ebx,eax
  531a1b:	c1 e3 08             	shl    ebx,0x8
  531a1e:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531a22:	48 05 c0 01 00 00    	add    rax,0x1c0
  531a28:	be 99 00 00 00       	mov    esi,0x99
  531a2d:	48 89 c7             	mov    rdi,rax
  531a30:	e8 05 2e fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531a35:	8d 04 03             	lea    eax,[rbx+rax*1]
  531a38:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  531a3b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531a3f:	0f b7 80 80 01 00 00 	movzx  eax,WORD PTR [rax+0x180]
  531a46:	98                   	cwde
  531a47:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  531a4a:	74 21                	je     531a6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19f>
  531a4c:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  531a4f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531a53:	be 02 00 00 00       	mov    esi,0x2
  531a58:	48 89 c7             	mov    rdi,rax
  531a5b:	e8 4a 17 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531a60:	85 c0                	test   eax,eax
  531a62:	0f 94 c0             	sete   al
  531a65:	84 c0                	test   al,al
  531a67:	0f 85 57 05 00 00    	jne    531fc4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6f6>
  531a6d:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531a71:	0f b6 80 d3 00 00 00 	movzx  eax,BYTE PTR [rax+0xd3]
  531a78:	0f be d0             	movsx  edx,al
  531a7b:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531a7f:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  531a86:	0f be c0             	movsx  eax,al
  531a89:	c1 e0 08             	shl    eax,0x8
  531a8c:	8d 04 02             	lea    eax,[rdx+rax*1]
  531a8f:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  531a92:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531a96:	0f b7 80 84 01 00 00 	movzx  eax,WORD PTR [rax+0x184]
  531a9d:	98                   	cwde
  531a9e:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  531aa1:	74 21                	je     531ac4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1f6>
  531aa3:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  531aa6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531aaa:	be 04 00 00 00       	mov    esi,0x4
  531aaf:	48 89 c7             	mov    rdi,rax
  531ab2:	e8 f3 16 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531ab7:	85 c0                	test   eax,eax
  531ab9:	0f 94 c0             	sete   al
  531abc:	84 c0                	test   al,al
  531abe:	0f 85 03 05 00 00    	jne    531fc7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6f9>
  531ac4:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531ac8:	48 05 c0 01 00 00    	add    rax,0x1c0
  531ace:	be a8 00 00 00       	mov    esi,0xa8
  531ad3:	48 89 c7             	mov    rdi,rax
  531ad6:	e8 5f 2d fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531adb:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  531ade:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531ae2:	0f b7 80 86 01 00 00 	movzx  eax,WORD PTR [rax+0x186]
  531ae9:	98                   	cwde
  531aea:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  531aed:	74 21                	je     531b10 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x242>
  531aef:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  531af2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531af6:	be 05 00 00 00       	mov    esi,0x5
  531afb:	48 89 c7             	mov    rdi,rax
  531afe:	e8 a7 16 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531b03:	85 c0                	test   eax,eax
  531b05:	0f 94 c0             	sete   al
  531b08:	84 c0                	test   al,al
  531b0a:	0f 85 ba 04 00 00    	jne    531fca <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6fc>
  531b10:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531b14:	48 05 c0 01 00 00    	add    rax,0x1c0
  531b1a:	be c1 00 00 00       	mov    esi,0xc1
  531b1f:	48 89 c7             	mov    rdi,rax
  531b22:	e8 13 2d fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531b27:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  531b2a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531b2e:	0f b7 80 88 01 00 00 	movzx  eax,WORD PTR [rax+0x188]
  531b35:	98                   	cwde
  531b36:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  531b39:	74 21                	je     531b5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x28e>
  531b3b:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  531b3e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531b42:	be 06 00 00 00       	mov    esi,0x6
  531b47:	48 89 c7             	mov    rdi,rax
  531b4a:	e8 5b 16 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531b4f:	85 c0                	test   eax,eax
  531b51:	0f 94 c0             	sete   al
  531b54:	84 c0                	test   al,al
  531b56:	0f 85 71 04 00 00    	jne    531fcd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6ff>
  531b5c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531b60:	0f b7 80 8c 01 00 00 	movzx  eax,WORD PTR [rax+0x18c]
  531b67:	0f bf d8             	movsx  ebx,ax
  531b6a:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531b6e:	48 05 c0 01 00 00    	add    rax,0x1c0
  531b74:	be 9f 00 00 00       	mov    esi,0x9f
  531b79:	48 89 c7             	mov    rdi,rax
  531b7c:	e8 b9 2c fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531b81:	41 89 c4             	mov    r12d,eax
  531b84:	41 c1 e4 08          	shl    r12d,0x8
  531b88:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531b8c:	48 05 c0 01 00 00    	add    rax,0x1c0
  531b92:	be a0 00 00 00       	mov    esi,0xa0
  531b97:	48 89 c7             	mov    rdi,rax
  531b9a:	e8 9b 2c fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531b9f:	41 8d 04 04          	lea    eax,[r12+rax*1]
  531ba3:	39 c3                	cmp    ebx,eax
  531ba5:	0f 95 c0             	setne  al
  531ba8:	84 c0                	test   al,al
  531baa:	74 54                	je     531c00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x332>
  531bac:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531bb0:	48 05 c0 01 00 00    	add    rax,0x1c0
  531bb6:	be 9f 00 00 00       	mov    esi,0x9f
  531bbb:	48 89 c7             	mov    rdi,rax
  531bbe:	e8 77 2c fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531bc3:	89 c3                	mov    ebx,eax
  531bc5:	c1 e3 08             	shl    ebx,0x8
  531bc8:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531bcc:	48 05 c0 01 00 00    	add    rax,0x1c0
  531bd2:	be a0 00 00 00       	mov    esi,0xa0
  531bd7:	48 89 c7             	mov    rdi,rax
  531bda:	e8 5b 2c fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531bdf:	8d 14 03             	lea    edx,[rbx+rax*1]
  531be2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531be6:	be 08 00 00 00       	mov    esi,0x8
  531beb:	48 89 c7             	mov    rdi,rax
  531bee:	e8 b7 15 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531bf3:	85 c0                	test   eax,eax
  531bf5:	0f 94 c0             	sete   al
  531bf8:	84 c0                	test   al,al
  531bfa:	0f 85 d0 03 00 00    	jne    531fd0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x702>
  531c00:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  531c04:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  531c0a:	48 89 c7             	mov    rdi,rax
  531c0d:	e8 a8 6c fe ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  531c12:	89 c3                	mov    ebx,eax
  531c14:	c1 e3 08             	shl    ebx,0x8
  531c17:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531c1b:	48 05 c0 01 00 00    	add    rax,0x1c0
  531c21:	be bd 00 00 00       	mov    esi,0xbd
  531c26:	48 89 c7             	mov    rdi,rax
  531c29:	e8 0c 2c fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531c2e:	8d 04 03             	lea    eax,[rbx+rax*1]
  531c31:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  531c34:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531c38:	0f b7 80 8a 01 00 00 	movzx  eax,WORD PTR [rax+0x18a]
  531c3f:	98                   	cwde
  531c40:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  531c43:	74 21                	je     531c66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x398>
  531c45:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  531c48:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531c4c:	be 07 00 00 00       	mov    esi,0x7
  531c51:	48 89 c7             	mov    rdi,rax
  531c54:	e8 51 15 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531c59:	85 c0                	test   eax,eax
  531c5b:	0f 94 c0             	sete   al
  531c5e:	84 c0                	test   al,al
  531c60:	0f 85 6d 03 00 00    	jne    531fd3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x705>
  531c66:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531c6a:	0f b7 80 8e 01 00 00 	movzx  eax,WORD PTR [rax+0x18e]
  531c71:	0f bf d8             	movsx  ebx,ax
  531c74:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531c78:	48 05 c0 01 00 00    	add    rax,0x1c0
  531c7e:	be 05 01 00 00       	mov    esi,0x105
  531c83:	48 89 c7             	mov    rdi,rax
  531c86:	e8 af 2b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531c8b:	39 c3                	cmp    ebx,eax
  531c8d:	0f 95 c0             	setne  al
  531c90:	84 c0                	test   al,al
  531c92:	74 37                	je     531ccb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3fd>
  531c94:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531c98:	48 05 c0 01 00 00    	add    rax,0x1c0
  531c9e:	be 05 01 00 00       	mov    esi,0x105
  531ca3:	48 89 c7             	mov    rdi,rax
  531ca6:	e8 8f 2b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531cab:	89 c2                	mov    edx,eax
  531cad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531cb1:	be 09 00 00 00       	mov    esi,0x9
  531cb6:	48 89 c7             	mov    rdi,rax
  531cb9:	e8 ec 14 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531cbe:	85 c0                	test   eax,eax
  531cc0:	0f 94 c0             	sete   al
  531cc3:	84 c0                	test   al,al
  531cc5:	0f 85 0b 03 00 00    	jne    531fd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x708>
  531ccb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531ccf:	0f b7 80 90 01 00 00 	movzx  eax,WORD PTR [rax+0x190]
  531cd6:	0f bf d8             	movsx  ebx,ax
  531cd9:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531cdd:	48 05 c0 01 00 00    	add    rax,0x1c0
  531ce3:	be 06 01 00 00       	mov    esi,0x106
  531ce8:	48 89 c7             	mov    rdi,rax
  531ceb:	e8 4a 2b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531cf0:	39 c3                	cmp    ebx,eax
  531cf2:	0f 95 c0             	setne  al
  531cf5:	84 c0                	test   al,al
  531cf7:	74 37                	je     531d30 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x462>
  531cf9:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531cfd:	48 05 c0 01 00 00    	add    rax,0x1c0
  531d03:	be 06 01 00 00       	mov    esi,0x106
  531d08:	48 89 c7             	mov    rdi,rax
  531d0b:	e8 2a 2b fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531d10:	89 c2                	mov    edx,eax
  531d12:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531d16:	be 0a 00 00 00       	mov    esi,0xa
  531d1b:	48 89 c7             	mov    rdi,rax
  531d1e:	e8 87 14 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531d23:	85 c0                	test   eax,eax
  531d25:	0f 94 c0             	sete   al
  531d28:	84 c0                	test   al,al
  531d2a:	0f 85 a9 02 00 00    	jne    531fd9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70b>
  531d30:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531d34:	48 05 c0 01 00 00    	add    rax,0x1c0
  531d3a:	be e3 00 00 00       	mov    esi,0xe3
  531d3f:	48 89 c7             	mov    rdi,rax
  531d42:	e8 f3 2a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531d47:	89 c3                	mov    ebx,eax
  531d49:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531d4d:	48 05 c0 01 00 00    	add    rax,0x1c0
  531d53:	be e5 00 00 00       	mov    esi,0xe5
  531d58:	48 89 c7             	mov    rdi,rax
  531d5b:	e8 da 2a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531d60:	c1 e0 08             	shl    eax,0x8
  531d63:	8d 04 03             	lea    eax,[rbx+rax*1]
  531d66:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  531d69:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531d6d:	0f b7 80 92 01 00 00 	movzx  eax,WORD PTR [rax+0x192]
  531d74:	98                   	cwde
  531d75:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  531d78:	74 21                	je     531d9b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x4cd>
  531d7a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  531d7d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531d81:	be 0b 00 00 00       	mov    esi,0xb
  531d86:	48 89 c7             	mov    rdi,rax
  531d89:	e8 1c 14 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531d8e:	85 c0                	test   eax,eax
  531d90:	0f 94 c0             	sete   al
  531d93:	84 c0                	test   al,al
  531d95:	0f 85 41 02 00 00    	jne    531fdc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70e>
  531d9b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  531d9f:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  531da5:	48 89 c7             	mov    rdi,rax
  531da8:	e8 39 58 fe ff       	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  531dad:	89 c3                	mov    ebx,eax
  531daf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  531db3:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  531db9:	48 89 c7             	mov    rdi,rax
  531dbc:	e8 93 2a fa ff       	call   4d4854 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157da>
  531dc1:	c1 e0 04             	shl    eax,0x4
  531dc4:	8d 04 03             	lea    eax,[rbx+rax*1]
  531dc7:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  531dca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531dce:	0f b7 80 94 01 00 00 	movzx  eax,WORD PTR [rax+0x194]
  531dd5:	98                   	cwde
  531dd6:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  531dd9:	74 21                	je     531dfc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x52e>
  531ddb:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  531dde:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531de2:	be 0c 00 00 00       	mov    esi,0xc
  531de7:	48 89 c7             	mov    rdi,rax
  531dea:	e8 bb 13 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531def:	85 c0                	test   eax,eax
  531df1:	0f 94 c0             	sete   al
  531df4:	84 c0                	test   al,al
  531df6:	0f 85 e3 01 00 00    	jne    531fdf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x711>
  531dfc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531e00:	0f b7 80 96 01 00 00 	movzx  eax,WORD PTR [rax+0x196]
  531e07:	0f bf d8             	movsx  ebx,ax
  531e0a:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531e0e:	48 05 c0 01 00 00    	add    rax,0x1c0
  531e14:	be 7c 01 00 00       	mov    esi,0x17c
  531e19:	48 89 c7             	mov    rdi,rax
  531e1c:	e8 19 2a fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531e21:	39 c3                	cmp    ebx,eax
  531e23:	0f 95 c0             	setne  al
  531e26:	84 c0                	test   al,al
  531e28:	74 37                	je     531e61 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x593>
  531e2a:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531e2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  531e34:	be 7c 01 00 00       	mov    esi,0x17c
  531e39:	48 89 c7             	mov    rdi,rax
  531e3c:	e8 f9 29 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531e41:	89 c2                	mov    edx,eax
  531e43:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531e47:	be 0d 00 00 00       	mov    esi,0xd
  531e4c:	48 89 c7             	mov    rdi,rax
  531e4f:	e8 56 13 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531e54:	85 c0                	test   eax,eax
  531e56:	0f 94 c0             	sete   al
  531e59:	84 c0                	test   al,al
  531e5b:	0f 85 81 01 00 00    	jne    531fe2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x714>
  531e61:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531e65:	48 05 c0 01 00 00    	add    rax,0x1c0
  531e6b:	be 7d 01 00 00       	mov    esi,0x17d
  531e70:	48 89 c7             	mov    rdi,rax
  531e73:	e8 c2 29 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531e78:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  531e7b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  531e7e:	89 c2                	mov    edx,eax
  531e80:	81 e2 ff 0f 00 00    	and    edx,0xfff
  531e86:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  531e89:	25 00 00 0f 00       	and    eax,0xf0000
  531e8e:	c1 f8 04             	sar    eax,0x4
  531e91:	8d 04 02             	lea    eax,[rdx+rax*1]
  531e94:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  531e97:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531e9b:	0f b7 80 98 01 00 00 	movzx  eax,WORD PTR [rax+0x198]
  531ea2:	98                   	cwde
  531ea3:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  531ea6:	74 21                	je     531ec9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x5fb>
  531ea8:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  531eab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531eaf:	be 0e 00 00 00       	mov    esi,0xe
  531eb4:	48 89 c7             	mov    rdi,rax
  531eb7:	e8 ee 12 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531ebc:	85 c0                	test   eax,eax
  531ebe:	0f 94 c0             	sete   al
  531ec1:	84 c0                	test   al,al
  531ec3:	0f 85 1c 01 00 00    	jne    531fe5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x717>
  531ec9:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  531ecd:	48 05 c0 01 00 00    	add    rax,0x1c0
  531ed3:	be 7e 01 00 00       	mov    esi,0x17e
  531ed8:	48 89 c7             	mov    rdi,rax
  531edb:	e8 5a 29 fa ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531ee0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  531ee3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  531ee6:	89 c2                	mov    edx,eax
  531ee8:	81 e2 ff 0f 00 00    	and    edx,0xfff
  531eee:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  531ef1:	25 00 00 0f 00       	and    eax,0xf0000
  531ef6:	c1 f8 04             	sar    eax,0x4
  531ef9:	8d 04 02             	lea    eax,[rdx+rax*1]
  531efc:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  531eff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531f03:	0f b7 80 9a 01 00 00 	movzx  eax,WORD PTR [rax+0x19a]
  531f0a:	98                   	cwde
  531f0b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  531f0e:	74 21                	je     531f31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x663>
  531f10:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  531f13:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531f17:	be 0f 00 00 00       	mov    esi,0xf
  531f1c:	48 89 c7             	mov    rdi,rax
  531f1f:	e8 86 12 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531f24:	85 c0                	test   eax,eax
  531f26:	0f 94 c0             	sete   al
  531f29:	84 c0                	test   al,al
  531f2b:	0f 85 b7 00 00 00    	jne    531fe8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71a>
  531f31:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  531f35:	48 05 a0 2a 09 00    	add    rax,0x92aa0
  531f3b:	48 89 c7             	mov    rdi,rax
  531f3e:	e8 5b 1f 7e 00       	call   d13e9e <_ZN14KVipCardConfigD1Ev@@Base+0x828>
  531f43:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  531f46:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531f4a:	0f b7 90 9c 01 00 00 	movzx  edx,WORD PTR [rax+0x19c]
  531f51:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  531f54:	66 39 c2             	cmp    dx,ax
  531f57:	74 1d                	je     531f76 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a8>
  531f59:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  531f5c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531f60:	be 10 00 00 00       	mov    esi,0x10
  531f65:	48 89 c7             	mov    rdi,rax
  531f68:	e8 3d 12 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531f6d:	85 c0                	test   eax,eax
  531f6f:	0f 94 c0             	sete   al
  531f72:	84 c0                	test   al,al
  531f74:	75 75                	jne    531feb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71d>
  531f76:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  531f7a:	48 05 a0 2a 09 00    	add    rax,0x92aa0
  531f80:	48 89 c7             	mov    rdi,rax
  531f83:	e8 5c 1f 7e 00       	call   d13ee4 <_ZN14KVipCardConfigD1Ev@@Base+0x86e>
  531f88:	66 89 45 ee          	mov    WORD PTR [rbp-0x12],ax
  531f8c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531f90:	0f b7 80 9e 01 00 00 	movzx  eax,WORD PTR [rax+0x19e]
  531f97:	66 3b 45 ee          	cmp    ax,WORD PTR [rbp-0x12]
  531f9b:	74 4f                	je     531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531f9d:	0f bf 55 ee          	movsx  edx,WORD PTR [rbp-0x12]
  531fa1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  531fa5:	be 11 00 00 00       	mov    esi,0x11
  531faa:	48 89 c7             	mov    rdi,rax
  531fad:	e8 f8 11 00 00       	call   5331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>
  531fb2:	85 c0                	test   eax,eax
  531fb4:	0f 94 c0             	sete   al
  531fb7:	84 c0                	test   al,al
  531fb9:	eb 31                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fbb:	90                   	nop
  531fbc:	eb 2e                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fbe:	90                   	nop
  531fbf:	eb 2b                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fc1:	90                   	nop
  531fc2:	eb 28                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fc4:	90                   	nop
  531fc5:	eb 25                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fc7:	90                   	nop
  531fc8:	eb 22                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fca:	90                   	nop
  531fcb:	eb 1f                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fcd:	90                   	nop
  531fce:	eb 1c                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fd0:	90                   	nop
  531fd1:	eb 19                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fd3:	90                   	nop
  531fd4:	eb 16                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fd6:	90                   	nop
  531fd7:	eb 13                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fd9:	90                   	nop
  531fda:	eb 10                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fdc:	90                   	nop
  531fdd:	eb 0d                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fdf:	90                   	nop
  531fe0:	eb 0a                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fe2:	90                   	nop
  531fe3:	eb 07                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fe5:	90                   	nop
  531fe6:	eb 04                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531fe8:	90                   	nop
  531fe9:	eb 01                	jmp    531fec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71e>
  531feb:	90                   	nop
  531fec:	48 83 c4 50          	add    rsp,0x50
  531ff0:	5b                   	pop    rbx
  531ff1:	41 5c                	pop    r12
  531ff3:	c9                   	leave
  531ff4:	c3                   	ret
