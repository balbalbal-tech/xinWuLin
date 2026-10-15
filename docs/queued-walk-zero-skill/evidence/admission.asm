
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005acce2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b414>:
  5acce2:	55                   	push   rbp
  5acce3:	48 89 e5             	mov    rbp,rsp
  5acce6:	53                   	push   rbx
  5acce7:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5accee:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5accf2:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  5accf5:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  5accf8:	89 4d 8c             	mov    DWORD PTR [rbp-0x74],ecx
  5accfb:	44 89 45 88          	mov    DWORD PTR [rbp-0x78],r8d
  5accff:	44 89 4d 84          	mov    DWORD PTR [rbp-0x7c],r9d
  5acd03:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd07:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd0d:	83 f8 05             	cmp    eax,0x5
  5acd10:	75 06                	jne    5acd18 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b44a>
  5acd12:	83 7d 94 09          	cmp    DWORD PTR [rbp-0x6c],0x9
  5acd16:	75 0f                	jne    5acd27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b459>
  5acd18:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd1c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acd22:	83 f8 06             	cmp    eax,0x6
  5acd25:	75 0a                	jne    5acd31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b463>
  5acd27:	b8 00 00 00 00       	mov    eax,0x0
  5acd2c:	e9 bb 06 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acd31:	83 7d 94 08          	cmp    DWORD PTR [rbp-0x6c],0x8
  5acd35:	74 06                	je     5acd3d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b46f>
  5acd37:	83 7d 94 09          	cmp    DWORD PTR [rbp-0x6c],0x9
  5acd3b:	75 0a                	jne    5acd47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b479>
  5acd3d:	b8 01 00 00 00       	mov    eax,0x1
  5acd42:	e9 a5 06 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acd47:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd4b:	48 89 c7             	mov    rdi,rax
  5acd4e:	e8 13 38 02 00       	call   5d0566 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ec98>
  5acd53:	85 c0                	test   eax,eax
  5acd55:	0f 95 c0             	setne  al
  5acd58:	84 c0                	test   al,al
  5acd5a:	74 7e                	je     5acdda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b50c>
  5acd5c:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5acd5f:	83 f8 1c             	cmp    eax,0x1c
  5acd62:	77 76                	ja     5acdda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b50c>
  5acd64:	48 98                	cdqe
  5acd66:	ba 01 00 00 00       	mov    edx,0x1
  5acd6b:	48 89 d3             	mov    rbx,rdx
  5acd6e:	89 c1                	mov    ecx,eax
  5acd70:	48 d3 e3             	shl    rbx,cl
  5acd73:	48 89 d8             	mov    rax,rbx
  5acd76:	25 00 c0 02 14       	and    eax,0x1402c000
  5acd7b:	48 85 c0             	test   rax,rax
  5acd7e:	74 5a                	je     5acdda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b50c>
  5acd80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd84:	48 89 c7             	mov    rdi,rax
  5acd87:	e8 62 d1 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5acd8c:	85 c0                	test   eax,eax
  5acd8e:	0f 95 c0             	setne  al
  5acd91:	84 c0                	test   al,al
  5acd93:	74 3b                	je     5acdd0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b502>
  5acd95:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acd99:	48 89 c7             	mov    rdi,rax
  5acd9c:	e8 f3 2d 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5acda1:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5acda5:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5acdaa:	74 24                	je     5acdd0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b502>
  5acdac:	48 8b 05 0d 04 8e 01 	mov    rax,QWORD PTR [rip+0x18e040d]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  5acdb3:	48 8d 88 00 e1 0a 00 	lea    rcx,[rax+0xae100]
  5acdba:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5acdbe:	ba 03 00 00 00       	mov    edx,0x3
  5acdc3:	48 89 ce             	mov    rsi,rcx
  5acdc6:	48 89 c7             	mov    rdi,rax
  5acdc9:	e8 52 ac f3 ff       	call   4e7a20 <_ZN12KNpcTemplateD1Ev@@Base+0xf276>
  5acdce:	85 c0                	test   eax,eax
  5acdd0:	b8 00 00 00 00       	mov    eax,0x0
  5acdd5:	e9 12 06 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acdda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acdde:	48 89 c7             	mov    rdi,rax
  5acde1:	e8 08 d1 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5acde6:	85 c0                	test   eax,eax
  5acde8:	0f 95 c0             	setne  al
  5acdeb:	84 c0                	test   al,al
  5acded:	74 3b                	je     5ace2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b55c>
  5acdef:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acdf3:	48 89 c7             	mov    rdi,rax
  5acdf6:	e8 99 2d 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5acdfb:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5acdff:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5ace04:	74 24                	je     5ace2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b55c>
  5ace06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5ace0a:	be 00 10 00 00       	mov    esi,0x1000
  5ace0f:	48 89 c7             	mov    rdi,rax
  5ace12:	e8 a1 7b f2 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  5ace17:	85 c0                	test   eax,eax
  5ace19:	0f 95 c0             	setne  al
  5ace1c:	84 c0                	test   al,al
  5ace1e:	74 0a                	je     5ace2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b55c>
  5ace20:	b8 00 00 00 00       	mov    eax,0x0
  5ace25:	e9 c2 05 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ace2a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ace2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ace34:	be a8 00 00 00       	mov    esi,0xa8
  5ace39:	48 89 c7             	mov    rdi,rax
  5ace3c:	e8 f9 79 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ace41:	c1 f8 06             	sar    eax,0x6
  5ace44:	83 f8 02             	cmp    eax,0x2
  5ace47:	0f 94 c0             	sete   al
  5ace4a:	84 c0                	test   al,al
  5ace4c:	74 22                	je     5ace70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5a2>
  5ace4e:	83 7d 94 12          	cmp    DWORD PTR [rbp-0x6c],0x12
  5ace52:	74 1c                	je     5ace70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5a2>
  5ace54:	83 7d 94 05          	cmp    DWORD PTR [rbp-0x6c],0x5
  5ace58:	74 16                	je     5ace70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5a2>
  5ace5a:	83 7d 94 0b          	cmp    DWORD PTR [rbp-0x6c],0xb
  5ace5e:	74 10                	je     5ace70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5a2>
  5ace60:	83 7d 94 0a          	cmp    DWORD PTR [rbp-0x6c],0xa
  5ace64:	74 0a                	je     5ace70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5a2>
  5ace66:	b8 00 00 00 00       	mov    eax,0x0
  5ace6b:	e9 7c 05 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ace70:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ace74:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ace7a:	be c1 00 00 00       	mov    esi,0xc1
  5ace7f:	48 89 c7             	mov    rdi,rax
  5ace82:	e8 b3 79 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ace87:	83 e0 08             	and    eax,0x8
  5ace8a:	85 c0                	test   eax,eax
  5ace8c:	0f 95 c0             	setne  al
  5ace8f:	84 c0                	test   al,al
  5ace91:	74 2e                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5ace93:	83 7d 94 12          	cmp    DWORD PTR [rbp-0x6c],0x12
  5ace97:	74 28                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5ace99:	83 7d 94 18          	cmp    DWORD PTR [rbp-0x6c],0x18
  5ace9d:	74 22                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5ace9f:	83 7d 94 19          	cmp    DWORD PTR [rbp-0x6c],0x19
  5acea3:	74 1c                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5acea5:	83 7d 94 05          	cmp    DWORD PTR [rbp-0x6c],0x5
  5acea9:	74 16                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5aceab:	83 7d 94 0b          	cmp    DWORD PTR [rbp-0x6c],0xb
  5aceaf:	74 10                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5aceb1:	83 7d 94 0a          	cmp    DWORD PTR [rbp-0x6c],0xa
  5aceb5:	74 0a                	je     5acec1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b5f3>
  5aceb7:	b8 00 00 00 00       	mov    eax,0x0
  5acebc:	e9 2b 05 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acec1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acec5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5acecb:	be a8 00 00 00       	mov    esi,0xa8
  5aced0:	48 89 c7             	mov    rdi,rax
  5aced3:	e8 62 79 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aced8:	c1 f8 06             	sar    eax,0x6
  5acedb:	83 f8 01             	cmp    eax,0x1
  5acede:	74 1f                	je     5aceff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b631>
  5acee0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acee4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aceea:	be a8 00 00 00       	mov    esi,0xa8
  5aceef:	48 89 c7             	mov    rdi,rax
  5acef2:	e8 43 79 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5acef7:	c1 f8 06             	sar    eax,0x6
  5acefa:	83 f8 03             	cmp    eax,0x3
  5acefd:	75 07                	jne    5acf06 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b638>
  5aceff:	b8 01 00 00 00       	mov    eax,0x1
  5acf04:	eb 05                	jmp    5acf0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b63d>
  5acf06:	b8 00 00 00 00       	mov    eax,0x0
  5acf0b:	84 c0                	test   al,al
  5acf0d:	74 0a                	je     5acf19 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b64b>
  5acf0f:	b8 00 00 00 00       	mov    eax,0x0
  5acf14:	e9 d3 04 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acf19:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acf1d:	be 14 00 00 00       	mov    esi,0x14
  5acf22:	48 89 c7             	mov    rdi,rax
  5acf25:	e8 dc 79 f2 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5acf2a:	85 c0                	test   eax,eax
  5acf2c:	74 0d                	je     5acf3b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b66d>
  5acf2e:	83 7d 94 15          	cmp    DWORD PTR [rbp-0x6c],0x15
  5acf32:	74 07                	je     5acf3b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b66d>
  5acf34:	b8 01 00 00 00       	mov    eax,0x1
  5acf39:	eb 05                	jmp    5acf40 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b672>
  5acf3b:	b8 00 00 00 00       	mov    eax,0x0
  5acf40:	84 c0                	test   al,al
  5acf42:	74 0a                	je     5acf4e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b680>
  5acf44:	b8 00 00 00 00       	mov    eax,0x0
  5acf49:	e9 9e 04 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acf4e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acf52:	be 17 00 00 00       	mov    esi,0x17
  5acf57:	48 89 c7             	mov    rdi,rax
  5acf5a:	e8 a7 79 f2 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5acf5f:	85 c0                	test   eax,eax
  5acf61:	0f 95 c0             	setne  al
  5acf64:	84 c0                	test   al,al
  5acf66:	74 20                	je     5acf88 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b6ba>
  5acf68:	83 7d 94 02          	cmp    DWORD PTR [rbp-0x6c],0x2
  5acf6c:	74 06                	je     5acf74 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b6a6>
  5acf6e:	83 7d 94 17          	cmp    DWORD PTR [rbp-0x6c],0x17
  5acf72:	75 0a                	jne    5acf7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b6b0>
  5acf74:	b8 01 00 00 00       	mov    eax,0x1
  5acf79:	e9 6e 04 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acf7e:	b8 00 00 00 00       	mov    eax,0x0
  5acf83:	e9 64 04 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acf88:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5acf8b:	83 f8 03             	cmp    eax,0x3
  5acf8e:	74 61                	je     5acff1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b723>
  5acf90:	83 f8 03             	cmp    eax,0x3
  5acf93:	7f 0e                	jg     5acfa3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b6d5>
  5acf95:	83 f8 02             	cmp    eax,0x2
  5acf98:	0f 84 2d 03 00 00    	je     5ad2cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b9fd>
  5acf9e:	e9 44 04 00 00       	jmp    5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5acfa3:	83 e8 06             	sub    eax,0x6
  5acfa6:	83 f8 01             	cmp    eax,0x1
  5acfa9:	0f 87 38 04 00 00    	ja     5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5acfaf:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acfb3:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5acfb9:	85 c0                	test   eax,eax
  5acfbb:	75 16                	jne    5acfd3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b705>
  5acfbd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acfc1:	48 05 4c 14 00 00    	add    rax,0x144c
  5acfc7:	48 89 c7             	mov    rdi,rax
  5acfca:	e8 0b 9f 02 00       	call   5d6eda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa560c>
  5acfcf:	85 c0                	test   eax,eax
  5acfd1:	7e 07                	jle    5acfda <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b70c>
  5acfd3:	b8 01 00 00 00       	mov    eax,0x1
  5acfd8:	eb 05                	jmp    5acfdf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b711>
  5acfda:	b8 00 00 00 00       	mov    eax,0x0
  5acfdf:	84 c0                	test   al,al
  5acfe1:	0f 84 fc 03 00 00    	je     5ad3e3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb15>
  5acfe7:	b8 00 00 00 00       	mov    eax,0x0
  5acfec:	e9 fb 03 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5acff1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5acff5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5acffb:	be a8 00 00 00       	mov    esi,0xa8
  5ad000:	48 89 c7             	mov    rdi,rax
  5ad003:	e8 32 78 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ad008:	83 e0 02             	and    eax,0x2
  5ad00b:	85 c0                	test   eax,eax
  5ad00d:	75 37                	jne    5ad046 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b778>
  5ad00f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad013:	be 00 00 40 00       	mov    esi,0x400000
  5ad018:	48 89 c7             	mov    rdi,rax
  5ad01b:	e8 c2 78 f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5ad020:	85 c0                	test   eax,eax
  5ad022:	75 22                	jne    5ad046 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b778>
  5ad024:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad028:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ad02f:	98                   	cwde
  5ad030:	89 c6                	mov    esi,eax
  5ad032:	48 8b 05 e7 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e08e7]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ad039:	48 89 c7             	mov    rdi,rax
  5ad03c:	e8 0f a2 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ad041:	83 f8 0e             	cmp    eax,0xe
  5ad044:	75 07                	jne    5ad04d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b77f>
  5ad046:	b8 01 00 00 00       	mov    eax,0x1
  5ad04b:	eb 05                	jmp    5ad052 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b784>
  5ad04d:	b8 00 00 00 00       	mov    eax,0x0
  5ad052:	84 c0                	test   al,al
  5ad054:	74 32                	je     5ad088 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b7ba>
  5ad056:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad059:	25 ff ff 00 00       	and    eax,0xffff
  5ad05e:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5ad061:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5ad064:	89 c6                	mov    esi,eax
  5ad066:	48 8b 05 b3 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e08b3]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ad06d:	48 89 c7             	mov    rdi,rax
  5ad070:	e8 db a1 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ad075:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5ad078:	83 7d c4 14          	cmp    DWORD PTR [rbp-0x3c],0x14
  5ad07c:	75 0a                	jne    5ad088 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b7ba>
  5ad07e:	b8 00 00 00 00       	mov    eax,0x0
  5ad083:	e9 64 03 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad088:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad08b:	25 ff ff 00 00       	and    eax,0xffff
  5ad090:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5ad093:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ad096:	89 c6                	mov    esi,eax
  5ad098:	48 8b 05 81 08 8e 01 	mov    rax,QWORD PTR [rip+0x18e0881]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ad09f:	48 89 c7             	mov    rdi,rax
  5ad0a2:	e8 a9 a1 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ad0a7:	83 f8 0e             	cmp    eax,0xe
  5ad0aa:	0f 94 c0             	sete   al
  5ad0ad:	84 c0                	test   al,al
  5ad0af:	0f 84 60 01 00 00    	je     5ad215 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b947>
  5ad0b5:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  5ad0bc:	00 
  5ad0bd:	8b 4d 8c             	mov    ecx,DWORD PTR [rbp-0x74]
  5ad0c0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad0c4:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5ad0c7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad0cb:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad0ce:	89 c6                	mov    esi,eax
  5ad0d0:	48 8b 05 11 f9 8d 01 	mov    rax,QWORD PTR [rip+0x18df911]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5ad0d7:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5ad0de:	e8 27 43 09 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5ad0e3:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5ad0e6:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  5ad0ea:	7e 26                	jle    5ad112 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b844>
  5ad0ec:	48 8b 05 d5 13 8e 01 	mov    rax,QWORD PTR [rip+0x18e13d5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ad0f3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ad0fa:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5ad0fd:	89 d6                	mov    esi,edx
  5ad0ff:	48 89 c7             	mov    rdi,rax
  5ad102:	e8 27 e3 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5ad107:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5ad10b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5ad110:	75 07                	jne    5ad119 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b84b>
  5ad112:	b8 01 00 00 00       	mov    eax,0x1
  5ad117:	eb 05                	jmp    5ad11e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b850>
  5ad119:	b8 00 00 00 00       	mov    eax,0x0
  5ad11e:	84 c0                	test   al,al
  5ad120:	74 0a                	je     5ad12c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b85e>
  5ad122:	b8 00 00 00 00       	mov    eax,0x0
  5ad127:	e9 c0 02 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad12c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad130:	48 89 c7             	mov    rdi,rax
  5ad133:	e8 96 77 f2 ff       	call   4d48ce <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15854>
  5ad138:	89 c6                	mov    esi,eax
  5ad13a:	48 8b 05 6f fe 8d 01 	mov    rax,QWORD PTR [rip+0x18dfe6f]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  5ad141:	48 89 c7             	mov    rdi,rax
  5ad144:	e8 21 b0 04 00       	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>
  5ad149:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5ad14d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ad151:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad155:	3c 0e                	cmp    al,0xe
  5ad157:	75 0a                	jne    5ad163 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b895>
  5ad159:	b8 00 00 00 00       	mov    eax,0x0
  5ad15e:	e9 89 02 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad163:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad167:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  5ad16b:	48 8d 4d a4          	lea    rcx,[rbp-0x5c]
  5ad16f:	48 89 ce             	mov    rsi,rcx
  5ad172:	48 89 c7             	mov    rdi,rax
  5ad175:	e8 10 2b 05 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5ad17a:	8b 5d a4             	mov    ebx,DWORD PTR [rbp-0x5c]
  5ad17d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad181:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ad188:	0f be c0             	movsx  eax,al
  5ad18b:	be 40 00 00 00       	mov    esi,0x40
  5ad190:	89 c7                	mov    edi,eax
  5ad192:	e8 e7 a6 02 00       	call   5d787e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5fb0>
  5ad197:	89 c2                	mov    edx,eax
  5ad199:	89 d0                	mov    eax,edx
  5ad19b:	01 c0                	add    eax,eax
  5ad19d:	01 d0                	add    eax,edx
  5ad19f:	c1 e0 05             	shl    eax,0x5
  5ad1a2:	c1 f8 0a             	sar    eax,0xa
  5ad1a5:	89 da                	mov    edx,ebx
  5ad1a7:	29 c2                	sub    edx,eax
  5ad1a9:	89 d0                	mov    eax,edx
  5ad1ab:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5ad1ae:	8b 5d a0             	mov    ebx,DWORD PTR [rbp-0x60]
  5ad1b1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ad1b5:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5ad1bc:	0f be c0             	movsx  eax,al
  5ad1bf:	be 40 00 00 00       	mov    esi,0x40
  5ad1c4:	89 c7                	mov    edi,eax
  5ad1c6:	e8 89 a6 02 00       	call   5d7854 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5f86>
  5ad1cb:	89 c2                	mov    edx,eax
  5ad1cd:	89 d0                	mov    eax,edx
  5ad1cf:	01 c0                	add    eax,eax
  5ad1d1:	01 d0                	add    eax,edx
  5ad1d3:	c1 e0 05             	shl    eax,0x5
  5ad1d6:	c1 f8 0a             	sar    eax,0xa
  5ad1d9:	89 d9                	mov    ecx,ebx
  5ad1db:	29 c1                	sub    ecx,eax
  5ad1dd:	89 c8                	mov    eax,ecx
  5ad1df:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ad1e2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad1e6:	48 8d 98 18 01 00 00 	lea    rbx,[rax+0x118]
  5ad1ed:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5ad1f0:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5ad1f3:	b9 01 00 00 00       	mov    ecx,0x1
  5ad1f8:	89 c6                	mov    esi,eax
  5ad1fa:	48 89 df             	mov    rdi,rbx
  5ad1fd:	e8 66 d7 03 00       	call   5ea968 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb909a>
  5ad202:	85 c0                	test   eax,eax
  5ad204:	0f 94 c0             	sete   al
  5ad207:	84 c0                	test   al,al
  5ad209:	74 0a                	je     5ad215 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b947>
  5ad20b:	b8 00 00 00 00       	mov    eax,0x0
  5ad210:	e9 d7 01 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad215:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5ad218:	89 c6                	mov    esi,eax
  5ad21a:	48 8b 05 ff 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e06ff]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ad221:	48 89 c7             	mov    rdi,rax
  5ad224:	e8 27 a0 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ad229:	83 f8 32             	cmp    eax,0x32
  5ad22c:	0f 94 c0             	sete   al
  5ad22f:	84 c0                	test   al,al
  5ad231:	0f 84 af 01 00 00    	je     5ad3e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb18>
  5ad237:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad23b:	48 89 c7             	mov    rdi,rax
  5ad23e:	e8 51 29 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5ad243:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ad247:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5ad24c:	74 73                	je     5ad2c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b9f3>
  5ad24e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ad252:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5ad258:	85 c0                	test   eax,eax
  5ad25a:	78 65                	js     5ad2c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b9f3>
  5ad25c:	e8 e7 06 6e 00       	call   c8d948 <_ZN16KRuntimeDataStatD1Ev@@Base+0x26c>
  5ad261:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  5ad264:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5ad268:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5ad26f:	00 
  5ad270:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5ad277:	00 
  5ad278:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ad27e:	41 89 c8             	mov    r8d,ecx
  5ad281:	48 89 d1             	mov    rcx,rdx
  5ad284:	48 8d 15 d5 a3 dd 00 	lea    rdx,[rip+0xdda3d5]        # 1387660 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24160>
  5ad28b:	be 0e 00 00 00       	mov    esi,0xe
  5ad290:	48 89 c7             	mov    rdi,rax
  5ad293:	e8 92 07 6e 00       	call   c8da2a <_ZN16KRuntimeDataStatD1Ev@@Base+0x34e>
  5ad298:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ad29c:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5ad2a2:	b9 00 00 00 00       	mov    ecx,0x0
  5ad2a7:	ba 20 00 00 00       	mov    edx,0x20
  5ad2ac:	89 c6                	mov    esi,eax
  5ad2ae:	48 8b 05 33 f7 8d 01 	mov    rax,QWORD PTR [rip+0x18df733]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5ad2b5:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5ad2bc:	e8 b9 24 0a 00       	call   64f77a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x4c5a>
  5ad2c1:	b8 00 00 00 00       	mov    eax,0x0
  5ad2c6:	e9 21 01 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad2cb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad2cf:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad2d5:	83 f8 03             	cmp    eax,0x3
  5ad2d8:	75 0a                	jne    5ad2e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba16>
  5ad2da:	b8 00 00 00 00       	mov    eax,0x0
  5ad2df:	e9 08 01 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad2e4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad2e8:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ad2ef:	98                   	cwde
  5ad2f0:	89 c6                	mov    esi,eax
  5ad2f2:	48 8b 05 27 06 8e 01 	mov    rax,QWORD PTR [rip+0x18e0627]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5ad2f9:	48 89 c7             	mov    rdi,rax
  5ad2fc:	e8 4f 9f 02 00       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  5ad301:	83 f8 0e             	cmp    eax,0xe
  5ad304:	75 34                	jne    5ad33a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba6c>
  5ad306:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad30a:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad310:	83 f8 0f             	cmp    eax,0xf
  5ad313:	74 1e                	je     5ad333 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba65>
  5ad315:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad319:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad31f:	83 f8 0e             	cmp    eax,0xe
  5ad322:	74 0f                	je     5ad333 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba65>
  5ad324:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad328:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ad32e:	83 f8 10             	cmp    eax,0x10
  5ad331:	75 07                	jne    5ad33a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba6c>
  5ad333:	b8 01 00 00 00       	mov    eax,0x1
  5ad338:	eb 05                	jmp    5ad33f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba71>
  5ad33a:	b8 00 00 00 00       	mov    eax,0x0
  5ad33f:	84 c0                	test   al,al
  5ad341:	74 0a                	je     5ad34d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ba7f>
  5ad343:	b8 00 00 00 00       	mov    eax,0x0
  5ad348:	e9 9f 00 00 00       	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad34d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad351:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad357:	be a8 00 00 00       	mov    esi,0xa8
  5ad35c:	48 89 c7             	mov    rdi,rax
  5ad35f:	e8 d6 74 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5ad364:	83 e0 02             	and    eax,0x2
  5ad367:	85 c0                	test   eax,eax
  5ad369:	75 15                	jne    5ad380 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bab2>
  5ad36b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad36f:	be 00 00 40 00       	mov    esi,0x400000
  5ad374:	48 89 c7             	mov    rdi,rax
  5ad377:	e8 66 75 f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5ad37c:	85 c0                	test   eax,eax
  5ad37e:	74 07                	je     5ad387 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bab9>
  5ad380:	b8 01 00 00 00       	mov    eax,0x1
  5ad385:	eb 05                	jmp    5ad38c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7babe>
  5ad387:	b8 00 00 00 00       	mov    eax,0x0
  5ad38c:	84 c0                	test   al,al
  5ad38e:	74 07                	je     5ad397 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bac9>
  5ad390:	b8 00 00 00 00       	mov    eax,0x0
  5ad395:	eb 55                	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad397:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad39b:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad3a1:	83 f8 05             	cmp    eax,0x5
  5ad3a4:	75 41                	jne    5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5ad3a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3aa:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3ad:	85 c0                	test   eax,eax
  5ad3af:	78 2b                	js     5ad3dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb0e>
  5ad3b1:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  5ad3b4:	0f b7 c8             	movzx  ecx,ax
  5ad3b7:	48 8b 05 aa 0b 8e 01 	mov    rax,QWORD PTR [rip+0x18e0baa]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ad3be:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad3c1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5ad3c5:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5ad3c8:	48 98                	cdqe
  5ad3ca:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad3d1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad3d5:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ad3d8:	39 c1                	cmp    ecx,eax
  5ad3da:	74 0b                	je     5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5ad3dc:	b8 00 00 00 00       	mov    eax,0x0
  5ad3e1:	eb 09                	jmp    5ad3ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb1e>
  5ad3e3:	90                   	nop
  5ad3e4:	eb 01                	jmp    5ad3e7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb19>
  5ad3e6:	90                   	nop
  5ad3e7:	b8 01 00 00 00       	mov    eax,0x1
  5ad3ec:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5ad3f3:	5b                   	pop    rbx
  5ad3f4:	c9                   	leave
  5ad3f5:	c3                   	ret
  5ad3f6:	55                   	push   rbp
  5ad3f7:	48 89 e5             	mov    rbp,rsp
  5ad3fa:	41 55                	push   r13
  5ad3fc:	41 54                	push   r12
  5ad3fe:	53                   	push   rbx
  5ad3ff:	48 83 ec 58          	sub    rsp,0x58
  5ad403:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5ad407:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5ad40a:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5ad40d:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5ad410:	44 89 45 a8          	mov    DWORD PTR [rbp-0x58],r8d
  5ad414:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5ad418:	75 49                	jne    5ad463 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb95>
  5ad41a:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad41d:	89 c6                	mov    esi,eax
  5ad41f:	48 8b 05 8a fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb8a]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  5ad426:	48 89 c7             	mov    rdi,rax
  5ad429:	e8 38 a6 02 00       	call   5d7a66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6198>
  5ad42e:	85 c0                	test   eax,eax
  5ad430:	0f 94 c0             	sete   al
  5ad433:	84 c0                	test   al,al
  5ad435:	74 2c                	je     5ad463 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb95>
  5ad437:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad43a:	89 c1                	mov    ecx,eax
  5ad43c:	48 8d 15 59 65 de 00 	lea    rdx,[rip+0xde6559]        # 139399c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x3049c>
  5ad443:	48 8d 35 2e a2 dd 00 	lea    rsi,[rip+0xdda22e]        # 1387678 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24178>
  5ad44a:	bf 04 00 00 00       	mov    edi,0x4
  5ad44f:	b8 00 00 00 00       	mov    eax,0x0
  5ad454:	e8 43 2e 9b 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  5ad459:	b8 00 00 00 00       	mov    eax,0x0
  5ad45e:	e9 7f 0f 00 00       	jmp    5ae3e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb14>
  5ad463:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad467:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ad46a:	89 90 80 13 00 00    	mov    DWORD PTR [rax+0x1380],edx
  5ad470:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad473:	89 c6                	mov    esi,eax
  5ad475:	48 8b 05 34 fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb34]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  5ad47c:	48 89 c7             	mov    rdi,rax
  5ad47f:	e8 e6 ac 04 00       	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>
  5ad484:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5ad488:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5ad48f:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  5ad496:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5ad49a:	7e 40                	jle    5ad4dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bc0e>
  5ad49c:	48 8b 05 c5 0a 8e 01 	mov    rax,QWORD PTR [rip+0x18e0ac5]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ad4a3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad4a6:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ad4a9:	48 98                	cdqe
  5ad4ab:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad4b2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad4b6:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  5ad4b9:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5ad4bc:	48 8b 05 a5 0a 8e 01 	mov    rax,QWORD PTR [rip+0x18e0aa5]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5ad4c3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5ad4c6:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ad4c9:	48 98                	cdqe
  5ad4cb:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5ad4d2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5ad4d6:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5ad4d9:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ad4dc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4e0:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4e2:	3d 05 08 00 00       	cmp    eax,0x805
  5ad4e7:	7e 0d                	jle    5ad4f6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bc28>
  5ad4e9:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4ed:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4ef:	3d 0f 08 00 00       	cmp    eax,0x80f
  5ad4f4:	7e 0d                	jle    5ad503 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bc35>
  5ad4f6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad4fa:	8b 00                	mov    eax,DWORD PTR [rax]
  5ad4fc:	3d                   	.byte 0x3d
  5ad4fd:	3f                   	(bad)
  5ad4fe:	08 00                	or     BYTE PTR [rax],al
