
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005afb1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e24c>:
  5afb1a:	55                   	push   rbp
  5afb1b:	48 89 e5             	mov    rbp,rsp
  5afb1e:	41 55                	push   r13
  5afb20:	41 54                	push   r12
  5afb22:	53                   	push   rbx
  5afb23:	48 81 ec b8 04 00 00 	sub    rsp,0x4b8
  5afb2a:	48 89 bd 88 fb ff ff 	mov    QWORD PTR [rbp-0x478],rdi
  5afb31:	48 8b 05 90 e9 8d 01 	mov    rax,QWORD PTR [rip+0x18de990]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5afb38:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5afb3b:	83 e0 07             	and    eax,0x7
  5afb3e:	85 c0                	test   eax,eax
  5afb40:	75 15                	jne    5afb57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e289>
  5afb42:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afb49:	48 05 c0 01 00 00    	add    rax,0x1c0
  5afb4f:	48 89 c7             	mov    rdi,rax
  5afb52:	e8 87 d4 05 00       	call   60cfde <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xda4a>
  5afb57:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afb5e:	0f b7 80 8c 13 00 00 	movzx  eax,WORD PTR [rax+0x138c]
  5afb65:	66 85 c0             	test   ax,ax
  5afb68:	0f 8e 1c 01 00 00    	jle    5afc8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e3bc>
  5afb6e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afb75:	0f b6 80 8e 13 00 00 	movzx  eax,BYTE PTR [rax+0x138e]
  5afb7c:	0f be d0             	movsx  edx,al
  5afb7f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afb86:	0f b7 80 8c 13 00 00 	movzx  eax,WORD PTR [rax+0x138c]
  5afb8d:	98                   	cwde
  5afb8e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5afb94:	b9 00 00 00 00       	mov    ecx,0x0
  5afb99:	89 c6                	mov    esi,eax
  5afb9b:	48 8b 05 7e dd 8d 01 	mov    rax,QWORD PTR [rip+0x18ddd7e]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5afba2:	48 89 c7             	mov    rdi,rax
  5afba5:	e8 96 05 11 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5afbaa:	48 89 85 b8 fd ff ff 	mov    QWORD PTR [rbp-0x248],rax
  5afbb1:	48 83 bd b8 fd ff ff 	cmp    QWORD PTR [rbp-0x248],0x0
  5afbb8:	00 
  5afbb9:	0f 84 ad 00 00 00    	je     5afc6c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e39e>
  5afbbf:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  5afbc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5afbc9:	48 83 c0 18          	add    rax,0x18
  5afbcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5afbd0:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5afbd7:	0f b6 92 8e 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138e]
  5afbde:	0f be d2             	movsx  edx,dl
  5afbe1:	48 8b 8d b8 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x248]
  5afbe8:	be 16 00 00 00       	mov    esi,0x16
  5afbed:	48 89 cf             	mov    rdi,rcx
  5afbf0:	ff d0                	call   rax
  5afbf2:	89 85 c0 fd ff ff    	mov    DWORD PTR [rbp-0x240],eax
  5afbf8:	83 bd c0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x240],0x0
  5afbff:	7f 0a                	jg     5afc0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e33d>
  5afc01:	c7 85 c0 fd ff ff 12 	mov    DWORD PTR [rbp-0x240],0x12
  5afc08:	00 00 00 
  5afc0b:	48 8b 05 b6 e8 8d 01 	mov    rax,QWORD PTR [rip+0x18de8b6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5afc12:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5afc15:	89 c2                	mov    edx,eax
  5afc17:	c1 fa 1f             	sar    edx,0x1f
  5afc1a:	f7 bd c0 fd ff ff    	idiv   DWORD PTR [rbp-0x240]
  5afc20:	89 d0                	mov    eax,edx
  5afc22:	85 c0                	test   eax,eax
  5afc24:	75 64                	jne    5afc8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e3bc>
  5afc26:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc2d:	0f b6 80 8e 13 00 00 	movzx  eax,BYTE PTR [rax+0x138e]
  5afc34:	0f be d0             	movsx  edx,al
  5afc37:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc3e:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  5afc41:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  5afc48:	89 ce                	mov    esi,ecx
  5afc4a:	48 89 c7             	mov    rdi,rax
  5afc4d:	e8 f4 9a 0f 00       	call   6a9746 <_ZN10KMissleSetD1Ev@@Base+0x14454>
  5afc52:	85 c0                	test   eax,eax
  5afc54:	0f 94 c0             	sete   al
  5afc57:	84 c0                	test   al,al
  5afc59:	74 2f                	je     5afc8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e3bc>
  5afc5b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc62:	48 89 c7             	mov    rdi,rax
  5afc65:	e8 2e 14 01 00       	call   5c1098 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f7ca>
  5afc6a:	eb 1e                	jmp    5afc8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e3bc>
  5afc6c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc73:	66 c7 80 8c 13 00 00 	mov    WORD PTR [rax+0x138c],0x0
  5afc7a:	00 00 
  5afc7c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc83:	c6 80 8e 13 00 00 00 	mov    BYTE PTR [rax+0x138e],0x0
  5afc8a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afc91:	48 05 50 0a 00 00    	add    rax,0xa50
  5afc97:	48 89 c7             	mov    rdi,rax
  5afc9a:	e8 9d 82 02 00       	call   5d7f3c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa666e>
  5afc9f:	83 f0 01             	xor    eax,0x1
  5afca2:	84 c0                	test   al,al
  5afca4:	0f 84 be 02 00 00    	je     5aff68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e69a>
  5afcaa:	48 8d 05 6f 1a ed 01 	lea    rax,[rip+0x1ed1a6f]        # 2481720 <g_PlayerEventMan@@Base+0x2cb060>
  5afcb1:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5afcb4:	84 c0                	test   al,al
  5afcb6:	75 75                	jne    5afd2d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e45f>
  5afcb8:	48 8d 3d 61 1a ed 01 	lea    rdi,[rip+0x1ed1a61]        # 2481720 <g_PlayerEventMan@@Base+0x2cb060>
  5afcbf:	e8 34 b6 e9 ff       	call   44b2f8 <__cxa_guard_acquire@plt>
  5afcc4:	85 c0                	test   eax,eax
  5afcc6:	0f 95 c0             	setne  al
  5afcc9:	84 c0                	test   al,al
  5afccb:	74 60                	je     5afd2d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e45f>
  5afccd:	bb 00 00 00 00       	mov    ebx,0x0
  5afcd2:	48 8d 3d f7 1a ed 01 	lea    rdi,[rip+0x1ed1af7]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5afcd9:	e8 3c 53 f4 ff       	call   4f501a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1c74>
  5afcde:	48 8d 3d 3b 1a ed 01 	lea    rdi,[rip+0x1ed1a3b]        # 2481720 <g_PlayerEventMan@@Base+0x2cb060>
  5afce5:	e8 5e b9 e9 ff       	call   44b648 <__cxa_guard_release@plt>
  5afcea:	48 8b 05 67 e1 8d 01 	mov    rax,QWORD PTR [rip+0x18de167]        # 1e8de58 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x19d29ec>
  5afcf1:	48 8b 15 90 d9 8d 01 	mov    rdx,QWORD PTR [rip+0x18dd990]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  5afcf8:	48 8d 35 d1 1a ed 01 	lea    rsi,[rip+0x1ed1ad1]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5afcff:	48 89 c7             	mov    rdi,rax
  5afd02:	e8 f1 bf e9 ff       	call   44bcf8 <__cxa_atexit@plt>
  5afd07:	eb 24                	jmp    5afd2d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e45f>
  5afd09:	41 89 d4             	mov    r12d,edx
  5afd0c:	49 89 c5             	mov    r13,rax
  5afd0f:	84 db                	test   bl,bl
  5afd11:	75 0c                	jne    5afd1f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e451>
  5afd13:	48 8d 3d 06 1a ed 01 	lea    rdi,[rip+0x1ed1a06]        # 2481720 <g_PlayerEventMan@@Base+0x2cb060>
  5afd1a:	e8 f9 b6 e9 ff       	call   44b418 <__cxa_guard_abort@plt>
  5afd1f:	4c 89 e8             	mov    rax,r13
  5afd22:	49 63 d4             	movsxd rdx,r12d
  5afd25:	48 89 c7             	mov    rdi,rax
  5afd28:	e8 fb ba e9 ff       	call   44b828 <_Unwind_Resume@plt>
  5afd2d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afd34:	48 05 50 0a 00 00    	add    rax,0xa50
  5afd3a:	48 89 c7             	mov    rdi,rax
  5afd3d:	e8 b4 b2 f9 ff       	call   54aff6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x19728>
  5afd42:	ba 00 00 00 00       	mov    edx,0x0
  5afd47:	48 89 c6             	mov    rsi,rax
  5afd4a:	48 8d 3d 7f 1a ed 01 	lea    rdi,[rip+0x1ed1a7f]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5afd51:	e8 02 82 02 00       	call   5d7f58 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa668a>
  5afd56:	48 8d 3d 73 1a ed 01 	lea    rdi,[rip+0x1ed1a73]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5afd5d:	e8 5a 55 f4 ff       	call   4f52bc <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f16>
  5afd62:	49 89 c4             	mov    r12,rax
  5afd65:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afd6c:	48 05 50 0a 00 00    	add    rax,0xa50
  5afd72:	48 89 c7             	mov    rdi,rax
  5afd75:	e8 ae 4c f4 ff       	call   4f4a28 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1682>
  5afd7a:	48 89 c3             	mov    rbx,rax
  5afd7d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afd84:	48 05 50 0a 00 00    	add    rax,0xa50
  5afd8a:	48 89 c7             	mov    rdi,rax
  5afd8d:	e8 6e 4c f4 ff       	call   4f4a00 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x165a>
  5afd92:	4c 89 e2             	mov    rdx,r12
  5afd95:	48 89 de             	mov    rsi,rbx
  5afd98:	48 89 c7             	mov    rdi,rax
  5afd9b:	e8 50 82 02 00       	call   5d7ff0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6722>
  5afda0:	48 8d 3d 29 1a ed 01 	lea    rdi,[rip+0x1ed1a29]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5afda7:	e8 10 55 f4 ff       	call   4f52bc <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f16>
  5afdac:	48 89 85 30 fd ff ff 	mov    QWORD PTR [rbp-0x2d0],rax
  5afdb3:	e9 7c 01 00 00       	jmp    5aff34 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e666>
  5afdb8:	48 8d 85 30 fd ff ff 	lea    rax,[rbp-0x2d0]
  5afdbf:	48 89 c7             	mov    rdi,rax
  5afdc2:	e8 6f ba f4 ff       	call   4fb836 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8490>
  5afdc7:	8b 00                	mov    eax,DWORD PTR [rax]
  5afdc9:	89 85 c4 fd ff ff    	mov    DWORD PTR [rbp-0x23c],eax
  5afdcf:	8b 85 c4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x23c]
  5afdd5:	c1 e8 10             	shr    eax,0x10
  5afdd8:	89 85 c8 fd ff ff    	mov    DWORD PTR [rbp-0x238],eax
  5afdde:	8b 85 c4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x23c]
  5afde4:	25 ff ff 00 00       	and    eax,0xffff
  5afde9:	89 85 cc fd ff ff    	mov    DWORD PTR [rbp-0x234],eax
  5afdef:	8b 95 cc fd ff ff    	mov    edx,DWORD PTR [rbp-0x234]
  5afdf5:	8b 85 c8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x238]
  5afdfb:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5afe01:	b9 00 00 00 00       	mov    ecx,0x0
  5afe06:	89 c6                	mov    esi,eax
  5afe08:	48 8b 05 11 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb11]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5afe0f:	48 89 c7             	mov    rdi,rax
  5afe12:	e8 29 03 11 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5afe17:	48 89 85 d0 fd ff ff 	mov    QWORD PTR [rbp-0x230],rax
  5afe1e:	48 83 bd d0 fd ff ff 	cmp    QWORD PTR [rbp-0x230],0x0
  5afe25:	00 
  5afe26:	0f 84 d1 00 00 00    	je     5afefd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e62f>
  5afe2c:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  5afe33:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5afe36:	48 83 c0 18          	add    rax,0x18
  5afe3a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5afe3d:	8b 95 cc fd ff ff    	mov    edx,DWORD PTR [rbp-0x234]
  5afe43:	48 8b 8d d0 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x230]
  5afe4a:	be 16 00 00 00       	mov    esi,0x16
  5afe4f:	48 89 cf             	mov    rdi,rcx
  5afe52:	ff d0                	call   rax
  5afe54:	89 85 d8 fd ff ff    	mov    DWORD PTR [rbp-0x228],eax
  5afe5a:	83 bd d8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x228],0x0
  5afe61:	7f 0a                	jg     5afe6d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e59f>
  5afe63:	c7 85 d8 fd ff ff 12 	mov    DWORD PTR [rbp-0x228],0x12
  5afe6a:	00 00 00 
  5afe6d:	48 8b 05 54 e6 8d 01 	mov    rax,QWORD PTR [rip+0x18de654]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5afe74:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5afe77:	89 c2                	mov    edx,eax
  5afe79:	c1 fa 1f             	sar    edx,0x1f
  5afe7c:	f7 bd d8 fd ff ff    	idiv   DWORD PTR [rbp-0x228]
  5afe82:	89 d0                	mov    eax,edx
  5afe84:	85 c0                	test   eax,eax
  5afe86:	0f 85 99 00 00 00    	jne    5aff25 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e657>
  5afe8c:	48 c7 85 50 fd ff ff 	mov    QWORD PTR [rbp-0x2b0],0x0
  5afe93:	00 00 00 00 
  5afe97:	48 c7 85 58 fd ff ff 	mov    QWORD PTR [rbp-0x2a8],0x0
  5afe9e:	00 00 00 00 
  5afea2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5afea9:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5afeac:	48 8b b5 50 fd ff ff 	mov    rsi,QWORD PTR [rbp-0x2b0]
  5afeb3:	48 8b 8d 58 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x2a8]
  5afeba:	8b 95 cc fd ff ff    	mov    edx,DWORD PTR [rbp-0x234]
  5afec0:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  5afec7:	c7 44 24 18 ff ff ff 	mov    DWORD PTR [rsp+0x18],0xffffffff
  5afece:	ff 
  5afecf:	c7 44 24 10 ff ff ff 	mov    DWORD PTR [rsp+0x10],0xffffffff
  5afed6:	ff 
  5afed7:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5afede:	ff 
  5afedf:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5afee6:	49 89 f0             	mov    r8,rsi
  5afee9:	49 89 c9             	mov    r9,rcx
  5afeec:	b9 00 00 00 00       	mov    ecx,0x0
  5afef1:	89 de                	mov    esi,ebx
  5afef3:	48 89 c7             	mov    rdi,rax
  5afef6:	e8 01 01 0f 00       	call   69fffc <_ZN10KMissleSetD1Ev@@Base+0xad0a>
  5afefb:	eb 28                	jmp    5aff25 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e657>
  5afefd:	8b 95 cc fd ff ff    	mov    edx,DWORD PTR [rbp-0x234]
  5aff03:	8b 85 c8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x238]
  5aff09:	89 d1                	mov    ecx,edx
  5aff0b:	89 c2                	mov    edx,eax
  5aff0d:	48 8d 35 d4 78 dd 00 	lea    rsi,[rip+0xdd78d4]        # 13877e8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x242e8>
  5aff14:	bf 03 00 00 00       	mov    edi,0x3
  5aff19:	b8 00 00 00 00       	mov    eax,0x0
  5aff1e:	e8 79 03 9b 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  5aff23:	eb 43                	jmp    5aff68 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e69a>
  5aff25:	48 8d 85 30 fd ff ff 	lea    rax,[rbp-0x2d0]
  5aff2c:	48 89 c7             	mov    rdi,rax
  5aff2f:	e8 bc c0 f4 ff       	call   4fbff0 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8c4a>
  5aff34:	48 8d 3d 95 18 ed 01 	lea    rdi,[rip+0x1ed1895]        # 24817d0 <g_PlayerEventMan@@Base+0x2cb110>
  5aff3b:	e8 a2 53 f4 ff       	call   4f52e2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f3c>
  5aff40:	48 89 85 40 fd ff ff 	mov    QWORD PTR [rbp-0x2c0],rax
  5aff47:	48 8d 95 40 fd ff ff 	lea    rdx,[rbp-0x2c0]
  5aff4e:	48 8d 85 30 fd ff ff 	lea    rax,[rbp-0x2d0]
  5aff55:	48 89 d6             	mov    rsi,rdx
  5aff58:	48 89 c7             	mov    rdi,rax
  5aff5b:	e8 ed 53 f4 ff       	call   4f534d <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1fa7>
  5aff60:	84 c0                	test   al,al
  5aff62:	0f 85 50 fe ff ff    	jne    5afdb8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e4ea>
  5aff68:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5aff6f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aff75:	be 0f 00 00 00       	mov    esi,0xf
  5aff7a:	48 89 c7             	mov    rdi,rax
  5aff7d:	e8 b8 48 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aff82:	83 f8 01             	cmp    eax,0x1
  5aff85:	7f 23                	jg     5affaa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e6dc>
  5aff87:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5aff8e:	48 05 78 0a 00 00    	add    rax,0xa78
  5aff94:	48 89 c7             	mov    rdi,rax
  5aff97:	e8 30 7d 02 00       	call   5d7ccc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa63fe>
  5aff9c:	83 f0 01             	xor    eax,0x1
  5aff9f:	84 c0                	test   al,al
  5affa1:	74 07                	je     5affaa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e6dc>
  5affa3:	b8 01 00 00 00       	mov    eax,0x1
  5affa8:	eb 05                	jmp    5affaf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e6e1>
  5affaa:	b8 00 00 00 00       	mov    eax,0x0
  5affaf:	84 c0                	test   al,al
  5affb1:	0f 84 08 01 00 00    	je     5b00bf <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e7f1>
  5affb7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5affbe:	48 8d 90 78 0a 00 00 	lea    rdx,[rax+0xa78]
  5affc5:	48 8d 85 10 fd ff ff 	lea    rax,[rbp-0x2f0]
  5affcc:	48 89 d6             	mov    rsi,rdx
  5affcf:	48 89 c7             	mov    rdi,rax
  5affd2:	e8 67 93 f4 ff       	call   4f933e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x5f98>
  5affd7:	48 8d 85 10 fd ff ff 	lea    rax,[rbp-0x2f0]
  5affde:	48 89 c7             	mov    rdi,rax
  5affe1:	e8 d6 52 f4 ff       	call   4f52bc <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f16>
  5affe6:	48 89 85 00 fd ff ff 	mov    QWORD PTR [rbp-0x300],rax
  5affed:	eb 66                	jmp    5b0055 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e787>
  5affef:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5afff6:	48 89 c7             	mov    rdi,rax
  5afff9:	e8 38 b8 f4 ff       	call   4fb836 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8490>
  5afffe:	8b 00                	mov    eax,DWORD PTR [rax]
  5b0000:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0007:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b000e:	89 c6                	mov    esi,eax
  5b0010:	48 89 d7             	mov    rdi,rdx
  5b0013:	e8 8a b7 05 00       	call   60b7a2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc20e>
  5b0018:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5b001f:	48 89 c7             	mov    rdi,rax
  5b0022:	e8 0f b8 f4 ff       	call   4fb836 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8490>
  5b0027:	8b 00                	mov    eax,DWORD PTR [rax]
  5b0029:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0030:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b0037:	89 c6                	mov    esi,eax
  5b0039:	48 89 d7             	mov    rdi,rdx
  5b003c:	e8 8b b5 05 00       	call   60b5cc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc038>
  5b0041:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5b0048:	be 00 00 00 00       	mov    esi,0x0
  5b004d:	48 89 c7             	mov    rdi,rax
  5b0050:	e8 e1 7f 02 00       	call   5d8036 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6768>
  5b0055:	48 8d 85 10 fd ff ff 	lea    rax,[rbp-0x2f0]
  5b005c:	48 89 c7             	mov    rdi,rax
  5b005f:	e8 7e 52 f4 ff       	call   4f52e2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f3c>
  5b0064:	48 89 85 60 fd ff ff 	mov    QWORD PTR [rbp-0x2a0],rax
  5b006b:	48 8d 95 60 fd ff ff 	lea    rdx,[rbp-0x2a0]
  5b0072:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5b0079:	48 89 d6             	mov    rsi,rdx
  5b007c:	48 89 c7             	mov    rdi,rax
  5b007f:	e8 c9 52 f4 ff       	call   4f534d <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1fa7>
  5b0084:	84 c0                	test   al,al
  5b0086:	0f 85 63 ff ff ff    	jne    5affef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e721>
  5b008c:	eb 22                	jmp    5b00b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e7e2>
  5b008e:	89 d3                	mov    ebx,edx
  5b0090:	49 89 c4             	mov    r12,rax
  5b0093:	48 8d 85 10 fd ff ff 	lea    rax,[rbp-0x2f0]
  5b009a:	48 89 c7             	mov    rdi,rax
  5b009d:	e8 ca b3 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b00a2:	4c 89 e0             	mov    rax,r12
  5b00a5:	48 63 d3             	movsxd rdx,ebx
  5b00a8:	48 89 c7             	mov    rdi,rax
  5b00ab:	e8 78 b7 e9 ff       	call   44b828 <_Unwind_Resume@plt>
  5b00b0:	48 8d 85 10 fd ff ff 	lea    rax,[rbp-0x2f0]
  5b00b7:	48 89 c7             	mov    rdi,rax
  5b00ba:	e8 ad b3 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b00bf:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b00c6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b00cc:	be 11 00 00 00       	mov    esi,0x11
  5b00d1:	48 89 c7             	mov    rdi,rax
  5b00d4:	e8 61 47 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b00d9:	83 f8 01             	cmp    eax,0x1
  5b00dc:	7f 23                	jg     5b0101 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e833>
  5b00de:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b00e5:	48 05 90 0a 00 00    	add    rax,0xa90
  5b00eb:	48 89 c7             	mov    rdi,rax
  5b00ee:	e8 d9 7b 02 00       	call   5d7ccc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa63fe>
  5b00f3:	83 f0 01             	xor    eax,0x1
  5b00f6:	84 c0                	test   al,al
  5b00f8:	74 07                	je     5b0101 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e833>
  5b00fa:	b8 01 00 00 00       	mov    eax,0x1
  5b00ff:	eb 05                	jmp    5b0106 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e838>
  5b0101:	b8 00 00 00 00       	mov    eax,0x0
  5b0106:	84 c0                	test   al,al
  5b0108:	0f 84 08 01 00 00    	je     5b0216 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e948>
  5b010e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0115:	48 8d 90 90 0a 00 00 	lea    rdx,[rax+0xa90]
  5b011c:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5b0123:	48 89 d6             	mov    rsi,rdx
  5b0126:	48 89 c7             	mov    rdi,rax
  5b0129:	e8 10 92 f4 ff       	call   4f933e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x5f98>
  5b012e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5b0135:	48 89 c7             	mov    rdi,rax
  5b0138:	e8 7f 51 f4 ff       	call   4f52bc <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f16>
  5b013d:	48 89 85 d0 fc ff ff 	mov    QWORD PTR [rbp-0x330],rax
  5b0144:	eb 66                	jmp    5b01ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e8de>
  5b0146:	48 8d 85 d0 fc ff ff 	lea    rax,[rbp-0x330]
  5b014d:	48 89 c7             	mov    rdi,rax
  5b0150:	e8 e1 b6 f4 ff       	call   4fb836 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8490>
  5b0155:	8b 00                	mov    eax,DWORD PTR [rax]
  5b0157:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b015e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b0165:	89 c6                	mov    esi,eax
  5b0167:	48 89 d7             	mov    rdi,rdx
  5b016a:	e8 33 b6 05 00       	call   60b7a2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc20e>
  5b016f:	48 8d 85 d0 fc ff ff 	lea    rax,[rbp-0x330]
  5b0176:	48 89 c7             	mov    rdi,rax
  5b0179:	e8 b8 b6 f4 ff       	call   4fb836 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x8490>
  5b017e:	8b 00                	mov    eax,DWORD PTR [rax]
  5b0180:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0187:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b018e:	89 c6                	mov    esi,eax
  5b0190:	48 89 d7             	mov    rdi,rdx
  5b0193:	e8 34 b4 05 00       	call   60b5cc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc038>
  5b0198:	48 8d 85 d0 fc ff ff 	lea    rax,[rbp-0x330]
  5b019f:	be 00 00 00 00       	mov    esi,0x0
  5b01a4:	48 89 c7             	mov    rdi,rax
  5b01a7:	e8 8a 7e 02 00       	call   5d8036 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6768>
  5b01ac:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5b01b3:	48 89 c7             	mov    rdi,rax
  5b01b6:	e8 27 51 f4 ff       	call   4f52e2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1f3c>
  5b01bb:	48 89 85 70 fd ff ff 	mov    QWORD PTR [rbp-0x290],rax
  5b01c2:	48 8d 95 70 fd ff ff 	lea    rdx,[rbp-0x290]
  5b01c9:	48 8d 85 d0 fc ff ff 	lea    rax,[rbp-0x330]
  5b01d0:	48 89 d6             	mov    rsi,rdx
  5b01d3:	48 89 c7             	mov    rdi,rax
  5b01d6:	e8 72 51 f4 ff       	call   4f534d <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1fa7>
  5b01db:	84 c0                	test   al,al
  5b01dd:	0f 85 63 ff ff ff    	jne    5b0146 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e878>
  5b01e3:	eb 22                	jmp    5b0207 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e939>
  5b01e5:	89 d3                	mov    ebx,edx
  5b01e7:	49 89 c4             	mov    r12,rax
  5b01ea:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5b01f1:	48 89 c7             	mov    rdi,rax
  5b01f4:	e8 73 b2 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b01f9:	4c 89 e0             	mov    rax,r12
  5b01fc:	48 63 d3             	movsxd rdx,ebx
  5b01ff:	48 89 c7             	mov    rdi,rax
  5b0202:	e8 21 b6 e9 ff       	call   44b828 <_Unwind_Resume@plt>
  5b0207:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5b020e:	48 89 c7             	mov    rdi,rax
  5b0211:	e8 56 b2 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b0216:	c7 85 dc fd ff ff 00 	mov    DWORD PTR [rbp-0x224],0x0
  5b021d:	00 00 00 
  5b0220:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0227:	48 05 a8 0a 00 00    	add    rax,0xaa8
  5b022d:	48 89 c7             	mov    rdi,rax
  5b0230:	e8 3f 7e 02 00       	call   5d8074 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa67a6>
  5b0235:	89 85 e0 fd ff ff    	mov    DWORD PTR [rbp-0x220],eax
  5b023b:	e9 6a 01 00 00       	jmp    5b03aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eadc>
  5b0240:	48 8b 05 81 e2 8d 01 	mov    rax,QWORD PTR [rip+0x18de281]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0247:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  5b024a:	8b 85 dc fd ff ff    	mov    eax,DWORD PTR [rbp-0x224]
  5b0250:	48 98                	cdqe
  5b0252:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0259:	48 81 c2 a8 0a 00 00 	add    rdx,0xaa8
  5b0260:	48 89 c6             	mov    rsi,rax
  5b0263:	48 89 d7             	mov    rdi,rdx
  5b0266:	e8 33 7e 02 00       	call   5d809e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa67d0>
  5b026b:	8b 00                	mov    eax,DWORD PTR [rax]
  5b026d:	89 85 7c fb ff ff    	mov    DWORD PTR [rbp-0x484],eax
  5b0273:	89 da                	mov    edx,ebx
  5b0275:	89 d0                	mov    eax,edx
  5b0277:	c1 fa 1f             	sar    edx,0x1f
  5b027a:	f7 bd 7c fb ff ff    	idiv   DWORD PTR [rbp-0x484]
  5b0280:	89 d0                	mov    eax,edx
  5b0282:	85 c0                	test   eax,eax
  5b0284:	0f 94 c0             	sete   al
  5b0287:	84 c0                	test   al,al
  5b0289:	0f 84 14 01 00 00    	je     5b03a3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ead5>
  5b028f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0296:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b029c:	be 01 00 00 00       	mov    esi,0x1
  5b02a1:	48 89 c7             	mov    rdi,rax
  5b02a4:	e8 91 45 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b02a9:	89 c3                	mov    ebx,eax
  5b02ab:	8b 85 dc fd ff ff    	mov    eax,DWORD PTR [rbp-0x224]
  5b02b1:	48 98                	cdqe
  5b02b3:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b02ba:	48 81 c2 a8 0a 00 00 	add    rdx,0xaa8
  5b02c1:	48 89 c6             	mov    rsi,rax
  5b02c4:	48 89 d7             	mov    rdi,rdx
  5b02c7:	e8 d2 7d 02 00       	call   5d809e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa67d0>
  5b02cc:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5b02cf:	89 d9                	mov    ecx,ebx
  5b02d1:	0f af c8             	imul   ecx,eax
  5b02d4:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5b02d9:	89 c8                	mov    eax,ecx
  5b02db:	f7 ea                	imul   edx
  5b02dd:	c1 fa 06             	sar    edx,0x6
  5b02e0:	89 c8                	mov    eax,ecx
  5b02e2:	c1 f8 1f             	sar    eax,0x1f
  5b02e5:	89 d1                	mov    ecx,edx
  5b02e7:	29 c1                	sub    ecx,eax
  5b02e9:	89 c8                	mov    eax,ecx
  5b02eb:	89 85 e4 fd ff ff    	mov    DWORD PTR [rbp-0x21c],eax
  5b02f1:	83 bd e4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x21c],0x0
  5b02f8:	0f 8e a5 00 00 00    	jle    5b03a3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ead5>
  5b02fe:	8b 85 e4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x21c]
  5b0304:	89 c2                	mov    edx,eax
  5b0306:	f7 da                	neg    edx
  5b0308:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b030f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0315:	b9 01 00 00 00       	mov    ecx,0x1
  5b031a:	be 02 00 00 00       	mov    esi,0x2
  5b031f:	48 89 c7             	mov    rdi,rax
  5b0322:	e8 b9 a8 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b0327:	c6 85 c0 fc ff ff 35 	mov    BYTE PTR [rbp-0x340],0x35
  5b032e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0335:	48 89 c7             	mov    rdi,rax
  5b0338:	e8 8d 9b f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b033d:	89 85 c1 fc ff ff    	mov    DWORD PTR [rbp-0x33f],eax
  5b0343:	8b 85 e4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x21c]
  5b0349:	89 85 c5 fc ff ff    	mov    DWORD PTR [rbp-0x33b],eax
  5b034f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0356:	48 89 c7             	mov    rdi,rax
  5b0359:	e8 90 9b f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b035e:	85 c0                	test   eax,eax
  5b0360:	74 07                	je     5b0369 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ea9b>
  5b0362:	b8 00 00 00 00       	mov    eax,0x0
  5b0367:	eb 05                	jmp    5b036e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eaa0>
  5b0369:	b8 02 00 00 00       	mov    eax,0x2
  5b036e:	88 85 c9 fc ff ff    	mov    BYTE PTR [rbp-0x337],al
  5b0374:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b037b:	48 8d 95 c0 fc ff ff 	lea    rdx,[rbp-0x340]
  5b0382:	41 b8 64 00 00 00    	mov    r8d,0x64
  5b0388:	b9 0a 00 00 00       	mov    ecx,0xa
  5b038d:	48 89 c6             	mov    rsi,rax
  5b0390:	48 8b 05 51 c6 8d 01 	mov    rax,QWORD PTR [rip+0x18dc651]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b0397:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b039e:	e8 a7 80 09 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5b03a3:	83 85 dc fd ff ff 01 	add    DWORD PTR [rbp-0x224],0x1
  5b03aa:	8b 85 dc fd ff ff    	mov    eax,DWORD PTR [rbp-0x224]
  5b03b0:	3b 85 e0 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x220]
  5b03b6:	0f 9c c0             	setl   al
  5b03b9:	84 c0                	test   al,al
  5b03bb:	0f 85 7f fe ff ff    	jne    5b0240 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e972>
  5b03c1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b03c8:	48 89 c7             	mov    rdi,rax
  5b03cb:	e8 c4 f7 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b03d0:	48 89 85 a8 fd ff ff 	mov    QWORD PTR [rbp-0x258],rax
  5b03d7:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b03de:	00 
  5b03df:	74 2f                	je     5b0410 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eb42>
  5b03e1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b03e8:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  5b03ef:	3c 15                	cmp    al,0x15
  5b03f1:	75 1d                	jne    5b0410 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eb42>
  5b03f3:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b03fa:	48 89 c6             	mov    rsi,rax
  5b03fd:	48 8b 05 c4 e0 8d 01 	mov    rax,QWORD PTR [rip+0x18de0c4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0404:	48 8d b8 88 e2 12 00 	lea    rdi,[rax+0x12e288]
  5b040b:	e8 02 3f 39 00       	call   944312 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x16027>
  5b0410:	48 8b 05 51 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb51]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b0417:	48 89 c7             	mov    rdi,rax
  5b041a:	e8 6b 46 f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b041f:	89 c1                	mov    ecx,eax
  5b0421:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  5b0426:	89 c8                	mov    eax,ecx
  5b0428:	f7 ea                	imul   edx
  5b042a:	d1 fa                	sar    edx,1
  5b042c:	89 c8                	mov    eax,ecx
  5b042e:	c1 f8 1f             	sar    eax,0x1f
  5b0431:	29 c2                	sub    edx,eax
  5b0433:	89 d0                	mov    eax,edx
  5b0435:	c1 e0 03             	shl    eax,0x3
  5b0438:	01 d0                	add    eax,edx
  5b043a:	89 ca                	mov    edx,ecx
  5b043c:	29 c2                	sub    edx,eax
  5b043e:	85 d2                	test   edx,edx
  5b0440:	0f 94 c0             	sete   al
  5b0443:	84 c0                	test   al,al
  5b0445:	0f 84 aa 19 00 00    	je     5b1df5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80527>
  5b044b:	c7 85 e8 fd ff ff 00 	mov    DWORD PTR [rbp-0x218],0x0
  5b0452:	00 00 00 
  5b0455:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b045c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0462:	be 01 00 00 00       	mov    esi,0x1
  5b0467:	48 89 c7             	mov    rdi,rax
  5b046a:	e8 cb 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b046f:	3d 40 0d 03 00       	cmp    eax,0x30d40
  5b0474:	0f 9f c0             	setg   al
  5b0477:	84 c0                	test   al,al
  5b0479:	74 73                	je     5b04ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ec20>
  5b047b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0482:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0488:	be 01 00 00 00       	mov    esi,0x1
  5b048d:	48 89 c7             	mov    rdi,rax
  5b0490:	e8 a5 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0495:	89 c1                	mov    ecx,eax
  5b0497:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b049c:	89 c8                	mov    eax,ecx
  5b049e:	f7 ea                	imul   edx
  5b04a0:	c1 fa 0c             	sar    edx,0xc
  5b04a3:	89 c8                	mov    eax,ecx
  5b04a5:	c1 f8 1f             	sar    eax,0x1f
  5b04a8:	89 d3                	mov    ebx,edx
  5b04aa:	29 c3                	sub    ebx,eax
  5b04ac:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b04b3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b04b9:	be 8d 00 00 00       	mov    esi,0x8d
  5b04be:	48 89 c7             	mov    rdi,rax
  5b04c1:	e8 74 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b04c6:	0f af d8             	imul   ebx,eax
  5b04c9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b04d0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b04d6:	be 0b 00 00 00       	mov    esi,0xb
  5b04db:	48 89 c7             	mov    rdi,rax
  5b04de:	e8 57 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b04e3:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b04e6:	89 85 e8 fd ff ff    	mov    DWORD PTR [rbp-0x218],eax
  5b04ec:	eb 73                	jmp    5b0561 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ec93>
  5b04ee:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b04f5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b04fb:	be 01 00 00 00       	mov    esi,0x1
  5b0500:	48 89 c7             	mov    rdi,rax
  5b0503:	e8 32 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0508:	89 c3                	mov    ebx,eax
  5b050a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0511:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0517:	be 8d 00 00 00       	mov    esi,0x8d
  5b051c:	48 89 c7             	mov    rdi,rax
  5b051f:	e8 16 43 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0524:	89 d9                	mov    ecx,ebx
  5b0526:	0f af c8             	imul   ecx,eax
  5b0529:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b052e:	89 c8                	mov    eax,ecx
  5b0530:	f7 ea                	imul   edx
  5b0532:	c1 fa 0c             	sar    edx,0xc
  5b0535:	89 c8                	mov    eax,ecx
  5b0537:	c1 f8 1f             	sar    eax,0x1f
  5b053a:	89 d3                	mov    ebx,edx
  5b053c:	29 c3                	sub    ebx,eax
  5b053e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0545:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b054b:	be 0b 00 00 00       	mov    esi,0xb
  5b0550:	48 89 c7             	mov    rdi,rax
  5b0553:	e8 e2 42 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0558:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b055b:	89 85 e8 fd ff ff    	mov    DWORD PTR [rbp-0x218],eax
  5b0561:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0568:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b056e:	be 8d 00 00 00       	mov    esi,0x8d
  5b0573:	48 89 c7             	mov    rdi,rax
  5b0576:	e8 bf 42 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b057b:	85 c0                	test   eax,eax
  5b057d:	7e 10                	jle    5b058f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ecc1>
  5b057f:	83 bd e8 fd ff ff 00 	cmp    DWORD PTR [rbp-0x218],0x0
  5b0586:	75 07                	jne    5b058f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ecc1>
  5b0588:	b8 01 00 00 00       	mov    eax,0x1
  5b058d:	eb 05                	jmp    5b0594 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ecc6>
  5b058f:	b8 00 00 00 00       	mov    eax,0x0
  5b0594:	84 c0                	test   al,al
  5b0596:	74 0a                	je     5b05a2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ecd4>
  5b0598:	c7 85 e8 fd ff ff 01 	mov    DWORD PTR [rbp-0x218],0x1
  5b059f:	00 00 00 
  5b05a2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b05a9:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b05b0:	8b 85 e8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x218]
  5b05b6:	b9 01 00 00 00       	mov    ecx,0x1
  5b05bb:	89 c2                	mov    edx,eax
  5b05bd:	be 02 00 00 00       	mov    esi,0x2
  5b05c2:	48 89 df             	mov    rdi,rbx
  5b05c5:	e8 16 a6 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b05ca:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b05d1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b05d7:	be 0e 00 00 00       	mov    esi,0xe
  5b05dc:	48 89 c7             	mov    rdi,rax
  5b05df:	e8 56 42 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b05e4:	89 c3                	mov    ebx,eax
  5b05e6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b05ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b05f3:	be 8e 00 00 00       	mov    esi,0x8e
  5b05f8:	48 89 c7             	mov    rdi,rax
  5b05fb:	e8 3a 42 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0600:	89 d9                	mov    ecx,ebx
  5b0602:	0f af c8             	imul   ecx,eax
  5b0605:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b060a:	89 c8                	mov    eax,ecx
  5b060c:	f7 ea                	imul   edx
  5b060e:	c1 fa 0c             	sar    edx,0xc
  5b0611:	89 c8                	mov    eax,ecx
  5b0613:	c1 f8 1f             	sar    eax,0x1f
  5b0616:	89 d3                	mov    ebx,edx
  5b0618:	29 c3                	sub    ebx,eax
  5b061a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0621:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0627:	be 0c 00 00 00       	mov    esi,0xc
  5b062c:	48 89 c7             	mov    rdi,rax
  5b062f:	e8 06 42 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0634:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b0637:	89 85 ec fd ff ff    	mov    DWORD PTR [rbp-0x214],eax
  5b063d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0644:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b064a:	be 8e 00 00 00       	mov    esi,0x8e
  5b064f:	48 89 c7             	mov    rdi,rax
  5b0652:	e8 e3 41 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0657:	85 c0                	test   eax,eax
  5b0659:	7e 10                	jle    5b066b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ed9d>
  5b065b:	83 bd ec fd ff ff 00 	cmp    DWORD PTR [rbp-0x214],0x0
  5b0662:	75 07                	jne    5b066b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ed9d>
  5b0664:	b8 01 00 00 00       	mov    eax,0x1
  5b0669:	eb 05                	jmp    5b0670 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eda2>
  5b066b:	b8 00 00 00 00       	mov    eax,0x0
  5b0670:	84 c0                	test   al,al
  5b0672:	74 0a                	je     5b067e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7edb0>
  5b0674:	c7 85 ec fd ff ff 01 	mov    DWORD PTR [rbp-0x214],0x1
  5b067b:	00 00 00 
  5b067e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0685:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b068c:	8b 85 ec fd ff ff    	mov    eax,DWORD PTR [rbp-0x214]
  5b0692:	b9 01 00 00 00       	mov    ecx,0x1
  5b0697:	89 c2                	mov    edx,eax
  5b0699:	be 0f 00 00 00       	mov    esi,0xf
  5b069e:	48 89 df             	mov    rdi,rbx
  5b06a1:	e8 3a a5 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b06a6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b06ad:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b06b3:	be 10 00 00 00       	mov    esi,0x10
  5b06b8:	48 89 c7             	mov    rdi,rax
  5b06bb:	e8 7a 41 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b06c0:	89 c3                	mov    ebx,eax
  5b06c2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b06c9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b06cf:	be 8f 00 00 00       	mov    esi,0x8f
  5b06d4:	48 89 c7             	mov    rdi,rax
  5b06d7:	e8 5e 41 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b06dc:	89 d9                	mov    ecx,ebx
  5b06de:	0f af c8             	imul   ecx,eax
  5b06e1:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b06e6:	89 c8                	mov    eax,ecx
  5b06e8:	f7 ea                	imul   edx
  5b06ea:	c1 fa 0c             	sar    edx,0xc
  5b06ed:	89 c8                	mov    eax,ecx
  5b06ef:	c1 f8 1f             	sar    eax,0x1f
  5b06f2:	89 d3                	mov    ebx,edx
  5b06f4:	29 c3                	sub    ebx,eax
  5b06f6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b06fd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0703:	be 0d 00 00 00       	mov    esi,0xd
  5b0708:	48 89 c7             	mov    rdi,rax
  5b070b:	e8 2a 41 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0710:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b0713:	89 85 f0 fd ff ff    	mov    DWORD PTR [rbp-0x210],eax
  5b0719:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0720:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0726:	be 8f 00 00 00       	mov    esi,0x8f
  5b072b:	48 89 c7             	mov    rdi,rax
  5b072e:	e8 07 41 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0733:	85 c0                	test   eax,eax
  5b0735:	7e 10                	jle    5b0747 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ee79>
  5b0737:	83 bd f0 fd ff ff 00 	cmp    DWORD PTR [rbp-0x210],0x0
  5b073e:	75 07                	jne    5b0747 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ee79>
  5b0740:	b8 01 00 00 00       	mov    eax,0x1
  5b0745:	eb 05                	jmp    5b074c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ee7e>
  5b0747:	b8 00 00 00 00       	mov    eax,0x0
  5b074c:	84 c0                	test   al,al
  5b074e:	74 0a                	je     5b075a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ee8c>
  5b0750:	c7 85 f0 fd ff ff 01 	mov    DWORD PTR [rbp-0x210],0x1
  5b0757:	00 00 00 
  5b075a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0761:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b0768:	8b 85 f0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x210]
  5b076e:	b9 01 00 00 00       	mov    ecx,0x1
  5b0773:	89 c2                	mov    edx,eax
  5b0775:	be 11 00 00 00       	mov    esi,0x11
  5b077a:	48 89 df             	mov    rdi,rbx
  5b077d:	e8 5e a4 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b0782:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0789:	8b 80 d0 14 00 00    	mov    eax,DWORD PTR [rax+0x14d0]
  5b078f:	85 c0                	test   eax,eax
  5b0791:	0f 84 19 04 00 00    	je     5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b0797:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b079e:	be 00 40 00 00       	mov    esi,0x4000
  5b07a3:	48 89 c7             	mov    rdi,rax
  5b07a6:	e8 37 41 f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b07ab:	85 c0                	test   eax,eax
  5b07ad:	0f 95 c0             	setne  al
  5b07b0:	84 c0                	test   al,al
  5b07b2:	0f 84 79 01 00 00    	je     5b0931 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f063>
  5b07b8:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b07bf:	8b 80 80 13 00 00    	mov    eax,DWORD PTR [rax+0x1380]
  5b07c5:	89 c6                	mov    esi,eax
  5b07c7:	48 8b 05 02 96 8d 01 	mov    rax,QWORD PTR [rip+0x18d9602]        # 1e89dd0 <g_SuperBoss@@Base-0x679a30>
  5b07ce:	48 89 c7             	mov    rdi,rax
  5b07d1:	e8 18 48 38 00       	call   934fee <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x6d03>
  5b07d6:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5b07dc:	c7 85 f8 fd ff ff 00 	mov    DWORD PTR [rbp-0x208],0x0
  5b07e3:	00 00 00 
  5b07e6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b07ed:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b07f3:	be 01 00 00 00       	mov    esi,0x1
  5b07f8:	48 89 c7             	mov    rdi,rax
  5b07fb:	e8 3a 40 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0800:	3d 40 0d 03 00       	cmp    eax,0x30d40
  5b0805:	0f 9f c0             	setg   al
  5b0808:	84 c0                	test   al,al
  5b080a:	74 42                	je     5b084e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ef80>
  5b080c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0813:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0819:	be 01 00 00 00       	mov    esi,0x1
  5b081e:	48 89 c7             	mov    rdi,rax
  5b0821:	e8 14 40 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0826:	89 c1                	mov    ecx,eax
  5b0828:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b082d:	89 c8                	mov    eax,ecx
  5b082f:	f7 ea                	imul   edx
  5b0831:	c1 fa 0c             	sar    edx,0xc
  5b0834:	89 c8                	mov    eax,ecx
  5b0836:	c1 f8 1f             	sar    eax,0x1f
  5b0839:	89 d1                	mov    ecx,edx
  5b083b:	29 c1                	sub    ecx,eax
  5b083d:	89 c8                	mov    eax,ecx
  5b083f:	0f af 85 f4 fd ff ff 	imul   eax,DWORD PTR [rbp-0x20c]
  5b0846:	89 85 f8 fd ff ff    	mov    DWORD PTR [rbp-0x208],eax
  5b084c:	eb 40                	jmp    5b088e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7efc0>
  5b084e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0855:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b085b:	be 01 00 00 00       	mov    esi,0x1
  5b0860:	48 89 c7             	mov    rdi,rax
  5b0863:	e8 d2 3f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0868:	89 c1                	mov    ecx,eax
  5b086a:	0f af 8d f4 fd ff ff 	imul   ecx,DWORD PTR [rbp-0x20c]
  5b0871:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b0876:	89 c8                	mov    eax,ecx
  5b0878:	f7 ea                	imul   edx
  5b087a:	c1 fa 0c             	sar    edx,0xc
  5b087d:	89 c8                	mov    eax,ecx
  5b087f:	c1 f8 1f             	sar    eax,0x1f
  5b0882:	89 d1                	mov    ecx,edx
  5b0884:	29 c1                	sub    ecx,eax
  5b0886:	89 c8                	mov    eax,ecx
  5b0888:	89 85 f8 fd ff ff    	mov    DWORD PTR [rbp-0x208],eax
  5b088e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0895:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b089c:	8b 85 f8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x208]
  5b08a2:	b9 01 00 00 00       	mov    ecx,0x1
  5b08a7:	89 c2                	mov    edx,eax
  5b08a9:	be 02 00 00 00       	mov    esi,0x2
  5b08ae:	48 89 df             	mov    rdi,rbx
  5b08b1:	e8 2a a3 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b08b6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b08c3:	be 02 00 00 00       	mov    esi,0x2
  5b08c8:	48 89 c7             	mov    rdi,rax
  5b08cb:	e8 6a 3f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b08d0:	89 c3                	mov    ebx,eax
  5b08d2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08d9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b08df:	be 01 00 00 00       	mov    esi,0x1
  5b08e4:	48 89 c7             	mov    rdi,rax
  5b08e7:	e8 4e 3f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b08ec:	39 c3                	cmp    ebx,eax
  5b08ee:	0f 9f c0             	setg   al
  5b08f1:	84 c0                	test   al,al
  5b08f3:	74 3c                	je     5b0931 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f063>
  5b08f5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b08fc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0902:	be 01 00 00 00       	mov    esi,0x1
  5b0907:	48 89 c7             	mov    rdi,rax
  5b090a:	e8 2b 3f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b090f:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0916:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b091d:	b9 00 00 00 00       	mov    ecx,0x0
  5b0922:	89 c2                	mov    edx,eax
  5b0924:	be 02 00 00 00       	mov    esi,0x2
  5b0929:	48 89 df             	mov    rdi,rbx
  5b092c:	e8 af a2 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b0931:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0938:	8b 80 24 0f 00 00    	mov    eax,DWORD PTR [rax+0xf24]
  5b093e:	83 f8 01             	cmp    eax,0x1
  5b0941:	0f 85 df 00 00 00    	jne    5b0a26 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f158>
  5b0947:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b094e:	8b 80 5c 0f 00 00    	mov    eax,DWORD PTR [rax+0xf5c]
  5b0954:	8d 50 01             	lea    edx,[rax+0x1]
  5b0957:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b095e:	89 90 5c 0f 00 00    	mov    DWORD PTR [rax+0xf5c],edx
  5b0964:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b096b:	8b 90 5c 0f 00 00    	mov    edx,DWORD PTR [rax+0xf5c]
  5b0971:	48 8b 05 50 db 8d 01 	mov    rax,QWORD PTR [rip+0x18ddb50]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0978:	8b 80 84 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f84]
  5b097e:	01 c0                	add    eax,eax
  5b0980:	39 c2                	cmp    edx,eax
  5b0982:	0f 85 28 02 00 00    	jne    5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b0988:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b098f:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  5b0996:	00 00 00 
  5b0999:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09a0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b09a6:	be 05 00 00 00       	mov    esi,0x5
  5b09ab:	48 89 c7             	mov    rdi,rax
  5b09ae:	e8 87 3e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b09b3:	85 c0                	test   eax,eax
  5b09b5:	75 1e                	jne    5b09d5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f107>
  5b09b7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09be:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b09c4:	be 06 00 00 00       	mov    esi,0x6
  5b09c9:	48 89 c7             	mov    rdi,rax
  5b09cc:	e8 69 3e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b09d1:	85 c0                	test   eax,eax
  5b09d3:	74 07                	je     5b09dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f10e>
  5b09d5:	b8 01 00 00 00       	mov    eax,0x1
  5b09da:	eb 05                	jmp    5b09e1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f113>
  5b09dc:	b8 00 00 00 00       	mov    eax,0x0
  5b09e1:	84 c0                	test   al,al
  5b09e3:	74 16                	je     5b09fb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f12d>
  5b09e5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b09ec:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5b09f3:	00 00 00 
  5b09f6:	e9 b5 01 00 00       	jmp    5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b09fb:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a02:	48 05 40 12 00 00    	add    rax,0x1240
  5b0a08:	48 89 c7             	mov    rdi,rax
  5b0a0b:	e8 12 16 03 00       	call   5e2022 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0754>
  5b0a10:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a17:	c7 80 24 0f 00 00 02 	mov    DWORD PTR [rax+0xf24],0x2
  5b0a1e:	00 00 00 
  5b0a21:	e9 8a 01 00 00       	jmp    5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b0a26:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a2d:	8b 80 24 0f 00 00    	mov    eax,DWORD PTR [rax+0xf24]
  5b0a33:	83 f8 02             	cmp    eax,0x2
  5b0a36:	0f 85 74 01 00 00    	jne    5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b0a3c:	c7 85 fc fd ff ff 00 	mov    DWORD PTR [rbp-0x204],0x0
  5b0a43:	00 00 00 
  5b0a46:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a4d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a53:	be 01 00 00 00       	mov    esi,0x1
  5b0a58:	48 89 c7             	mov    rdi,rax
  5b0a5b:	e8 da 3d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0a60:	3d 40 0d 03 00       	cmp    eax,0x30d40
  5b0a65:	0f 9f c0             	setg   al
  5b0a68:	84 c0                	test   al,al
  5b0a6a:	74 47                	je     5b0ab3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f1e5>
  5b0a6c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a73:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a79:	be 01 00 00 00       	mov    esi,0x1
  5b0a7e:	48 89 c7             	mov    rdi,rax
  5b0a81:	e8 b4 3d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0a86:	89 c1                	mov    ecx,eax
  5b0a88:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b0a8d:	89 c8                	mov    eax,ecx
  5b0a8f:	f7 ea                	imul   edx
  5b0a91:	c1 fa 0c             	sar    edx,0xc
  5b0a94:	89 c8                	mov    eax,ecx
  5b0a96:	c1 f8 1f             	sar    eax,0x1f
  5b0a99:	29 c2                	sub    edx,eax
  5b0a9b:	48 8b 05 26 da 8d 01 	mov    rax,QWORD PTR [rip+0x18dda26]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0aa2:	8b 80 80 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f80]
  5b0aa8:	0f af c2             	imul   eax,edx
  5b0aab:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
  5b0ab1:	eb 49                	jmp    5b0afc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f22e>
  5b0ab3:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0aba:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0ac0:	be 01 00 00 00       	mov    esi,0x1
  5b0ac5:	48 89 c7             	mov    rdi,rax
  5b0ac8:	e8 6d 3d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0acd:	48 8b 15 f4 d9 8d 01 	mov    rdx,QWORD PTR [rip+0x18dd9f4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0ad4:	8b 92 80 6f 12 00    	mov    edx,DWORD PTR [rdx+0x126f80]
  5b0ada:	89 c1                	mov    ecx,eax
  5b0adc:	0f af ca             	imul   ecx,edx
  5b0adf:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b0ae4:	89 c8                	mov    eax,ecx
  5b0ae6:	f7 ea                	imul   edx
  5b0ae8:	c1 fa 0c             	sar    edx,0xc
  5b0aeb:	89 c8                	mov    eax,ecx
  5b0aed:	c1 f8 1f             	sar    eax,0x1f
  5b0af0:	89 d1                	mov    ecx,edx
  5b0af2:	29 c1                	sub    ecx,eax
  5b0af4:	89 c8                	mov    eax,ecx
  5b0af6:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
  5b0afc:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b03:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b0b0a:	8b 85 fc fd ff ff    	mov    eax,DWORD PTR [rbp-0x204]
  5b0b10:	b9 01 00 00 00       	mov    ecx,0x1
  5b0b15:	89 c2                	mov    edx,eax
  5b0b17:	be 02 00 00 00       	mov    esi,0x2
  5b0b1c:	48 89 df             	mov    rdi,rbx
  5b0b1f:	e8 bc a0 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b0b24:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b31:	be 02 00 00 00       	mov    esi,0x2
  5b0b36:	48 89 c7             	mov    rdi,rax
  5b0b39:	e8 fc 3c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0b3e:	89 c3                	mov    ebx,eax
  5b0b40:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b47:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b4d:	be 01 00 00 00       	mov    esi,0x1
  5b0b52:	48 89 c7             	mov    rdi,rax
  5b0b55:	e8 e0 3c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0b5a:	39 c3                	cmp    ebx,eax
  5b0b5c:	0f 9f c0             	setg   al
  5b0b5f:	84 c0                	test   al,al
  5b0b61:	74 4d                	je     5b0bb0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f2e2>
  5b0b63:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b6a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b70:	be 01 00 00 00       	mov    esi,0x1
  5b0b75:	48 89 c7             	mov    rdi,rax
  5b0b78:	e8 bd 3c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0b7d:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0b84:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b0b8b:	b9 00 00 00 00       	mov    ecx,0x0
  5b0b90:	89 c2                	mov    edx,eax
  5b0b92:	be 02 00 00 00       	mov    esi,0x2
  5b0b97:	48 89 df             	mov    rdi,rbx
  5b0b9a:	e8 41 a0 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b0b9f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0ba6:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5b0bad:	00 00 00 
  5b0bb0:	48 8b 05 b1 d3 8d 01 	mov    rax,QWORD PTR [rip+0x18dd3b1]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b0bb7:	48 89 c7             	mov    rdi,rax
  5b0bba:	e8 cb 3e f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b0bbf:	89 c1                	mov    ecx,eax
  5b0bc1:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  5b0bc6:	89 c8                	mov    eax,ecx
  5b0bc8:	f7 ea                	imul   edx
  5b0bca:	c1 fa 02             	sar    edx,0x2
  5b0bcd:	89 c8                	mov    eax,ecx
  5b0bcf:	c1 f8 1f             	sar    eax,0x1f
  5b0bd2:	29 c2                	sub    edx,eax
  5b0bd4:	89 d0                	mov    eax,edx
  5b0bd6:	c1 e0 03             	shl    eax,0x3
  5b0bd9:	01 d0                	add    eax,edx
  5b0bdb:	01 c0                	add    eax,eax
  5b0bdd:	89 ca                	mov    edx,ecx
  5b0bdf:	29 c2                	sub    edx,eax
  5b0be1:	85 d2                	test   edx,edx
  5b0be3:	75 29                	jne    5b0c0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f340>
  5b0be5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0bec:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0bf2:	be a8 00 00 00       	mov    esi,0xa8
  5b0bf7:	48 89 c7             	mov    rdi,rax
  5b0bfa:	e8 3b 3c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0bff:	c1 f8 06             	sar    eax,0x6
  5b0c02:	83 f8 02             	cmp    eax,0x2
  5b0c05:	75 07                	jne    5b0c0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f340>
  5b0c07:	b8 01 00 00 00       	mov    eax,0x1
  5b0c0c:	eb 05                	jmp    5b0c13 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f345>
  5b0c0e:	b8 00 00 00 00       	mov    eax,0x0
  5b0c13:	84 c0                	test   al,al
  5b0c15:	0f 84 9b 00 00 00    	je     5b0cb6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f3e8>
  5b0c1b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0c22:	48 8d 95 b8 fc ff ff 	lea    rdx,[rbp-0x348]
  5b0c29:	48 8d 8d bc fc ff ff 	lea    rcx,[rbp-0x344]
  5b0c30:	48 89 ce             	mov    rsi,rcx
  5b0c33:	48 89 c7             	mov    rdi,rax
  5b0c36:	e8 4f f0 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b0c3b:	8b 95 b8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x348]
  5b0c41:	8b 85 bc fc ff ff    	mov    eax,DWORD PTR [rbp-0x344]
  5b0c47:	48 8d 9d b0 fc ff ff 	lea    rbx,[rbp-0x350]
  5b0c4e:	48 8d 8d b4 fc ff ff 	lea    rcx,[rbp-0x34c]
  5b0c55:	41 b9 00 02 00 00    	mov    r9d,0x200
  5b0c5b:	49 89 d8             	mov    r8,rbx
  5b0c5e:	89 c6                	mov    esi,eax
  5b0c60:	48 8b 05 81 bd 8d 01 	mov    rax,QWORD PTR [rip+0x18dbd81]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b0c67:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b0c6e:	e8 41 06 09 00       	call   6412b4 <_ZN11KResListSvrD1Ev@@Base+0x17104>
  5b0c73:	8b 8d b0 fc ff ff    	mov    ecx,DWORD PTR [rbp-0x350]
  5b0c79:	8b 95 b4 fc ff ff    	mov    edx,DWORD PTR [rbp-0x34c]
  5b0c7f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0c86:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b0c8d:	00 
  5b0c8e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b0c95:	00 
  5b0c96:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b0c9d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b0ca3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b0ca9:	be 12 00 00 00       	mov    esi,0x12
  5b0cae:	48 89 c7             	mov    rdi,rax
  5b0cb1:	e8 9c bd ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b0cb6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0cbd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0cc3:	be a8 00 00 00       	mov    esi,0xa8
  5b0cc8:	48 89 c7             	mov    rdi,rax
  5b0ccb:	e8 6a 3b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b0cd0:	83 e0 20             	and    eax,0x20
  5b0cd3:	85 c0                	test   eax,eax
  5b0cd5:	74 23                	je     5b0cfa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f42c>
  5b0cd7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0cde:	48 05 98 0e 00 00    	add    rax,0xe98
  5b0ce4:	48 89 c7             	mov    rdi,rax
  5b0ce7:	e8 d2 73 02 00       	call   5d80be <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa67f0>
  5b0cec:	83 f0 01             	xor    eax,0x1
  5b0cef:	84 c0                	test   al,al
  5b0cf1:	74 07                	je     5b0cfa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f42c>
  5b0cf3:	b8 01 00 00 00       	mov    eax,0x1
  5b0cf8:	eb 05                	jmp    5b0cff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f431>
  5b0cfa:	b8 00 00 00 00       	mov    eax,0x0
  5b0cff:	84 c0                	test   al,al
  5b0d01:	0f 84 94 02 00 00    	je     5b0f9b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f6cd>
  5b0d07:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0d0e:	48 89 c7             	mov    rdi,rax
  5b0d11:	e8 04 43 f4 ff       	call   4f501a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1c74>
  5b0d16:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0d1d:	48 05 98 0e 00 00    	add    rax,0xe98
  5b0d23:	48 89 c7             	mov    rdi,rax
  5b0d26:	e8 ad 73 02 00       	call   5d80d8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa680a>
  5b0d2b:	48 89 85 80 fc ff ff 	mov    QWORD PTR [rbp-0x380],rax
  5b0d32:	e9 8f 01 00 00       	jmp    5b0ec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f5f8>
  5b0d37:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5b0d3e:	48 89 c7             	mov    rdi,rax
  5b0d41:	e8 10 74 02 00       	call   5d8156 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6888>
  5b0d46:	48 83 c0 04          	add    rax,0x4
  5b0d4a:	48 89 85 00 fe ff ff 	mov    QWORD PTR [rbp-0x200],rax
  5b0d51:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  5b0d58:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  5b0d5b:	48 8b 05 66 d7 8d 01 	mov    rax,QWORD PTR [rip+0x18dd766]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b0d62:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b0d69:	89 d6                	mov    esi,edx
  5b0d6b:	48 89 c7             	mov    rdi,rax
  5b0d6e:	e8 bb a6 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b0d73:	48 89 85 08 fe ff ff 	mov    QWORD PTR [rbp-0x1f8],rax
  5b0d7a:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  5b0d81:	0f b7 40 0a          	movzx  eax,WORD PTR [rax+0xa]
  5b0d85:	0f bf d0             	movsx  edx,ax
  5b0d88:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  5b0d8f:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  5b0d93:	98                   	cwde
  5b0d94:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b0d9a:	b9 00 00 00 00       	mov    ecx,0x0
  5b0d9f:	89 c6                	mov    esi,eax
  5b0da1:	48 8b 05 78 cb 8d 01 	mov    rax,QWORD PTR [rip+0x18dcb78]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b0da8:	48 89 c7             	mov    rdi,rax
  5b0dab:	e8 90 f3 10 00       	call   6c0140 <_ZN13KSkillManagerD1Ev@@Base+0x1e44>
  5b0db0:	48 89 85 10 fe ff ff 	mov    QWORD PTR [rbp-0x1f0],rax
  5b0db7:	48 83 bd 08 fe ff ff 	cmp    QWORD PTR [rbp-0x1f8],0x0
  5b0dbe:	00 
  5b0dbf:	74 2d                	je     5b0dee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f520>
  5b0dc1:	48 83 bd 10 fe ff ff 	cmp    QWORD PTR [rbp-0x1f0],0x0
  5b0dc8:	00 
  5b0dc9:	74 23                	je     5b0dee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f520>
  5b0dcb:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  5b0dd2:	48 89 c7             	mov    rdi,rax
  5b0dd5:	e8 f0 90 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b0dda:	48 8b 95 00 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x200]
  5b0de1:	8b 12                	mov    edx,DWORD PTR [rdx]
  5b0de3:	39 d0                	cmp    eax,edx
  5b0de5:	75 07                	jne    5b0dee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f520>
  5b0de7:	b8 01 00 00 00       	mov    eax,0x1
  5b0dec:	eb 05                	jmp    5b0df3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f525>
  5b0dee:	b8 00 00 00 00       	mov    eax,0x0
  5b0df3:	84 c0                	test   al,al
  5b0df5:	0f 84 98 00 00 00    	je     5b0e93 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f5c5>
  5b0dfb:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0e02:	48 8d 95 78 fc ff ff 	lea    rdx,[rbp-0x388]
  5b0e09:	48 8d 8d 7c fc ff ff 	lea    rcx,[rbp-0x384]
  5b0e10:	48 89 ce             	mov    rsi,rcx
  5b0e13:	48 89 c7             	mov    rdi,rax
  5b0e16:	e8 6f ee 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b0e1b:	8b b5 78 fc ff ff    	mov    esi,DWORD PTR [rbp-0x388]
  5b0e21:	8b 8d 7c fc ff ff    	mov    ecx,DWORD PTR [rbp-0x384]
  5b0e27:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x0
  5b0e2e:	00 00 00 00 
  5b0e32:	48 c7 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],0x0
  5b0e39:	00 00 00 00 
  5b0e3d:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  5b0e44:	0f b7 40 0a          	movzx  eax,WORD PTR [rax+0xa]
  5b0e48:	0f bf d0             	movsx  edx,ax
  5b0e4b:	48 8b 85 00 fe ff ff 	mov    rax,QWORD PTR [rbp-0x200]
  5b0e52:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  5b0e55:	4c 8b 85 90 fd ff ff 	mov    r8,QWORD PTR [rbp-0x270]
  5b0e5c:	48 8b bd 98 fd ff ff 	mov    rdi,QWORD PTR [rbp-0x268]
  5b0e63:	48 8b 85 10 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f0]
  5b0e6a:	89 74 24 18          	mov    DWORD PTR [rsp+0x18],esi
  5b0e6e:	89 4c 24 10          	mov    DWORD PTR [rsp+0x10],ecx
  5b0e72:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5b0e79:	ff 
  5b0e7a:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5b0e81:	49 89 f9             	mov    r9,rdi
  5b0e84:	b9 00 00 00 00       	mov    ecx,0x0
  5b0e89:	89 de                	mov    esi,ebx
  5b0e8b:	48 89 c7             	mov    rdi,rax
  5b0e8e:	e8 69 f1 0e 00       	call   69fffc <_ZN10KMissleSetD1Ev@@Base+0xad0a>
  5b0e93:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5b0e9a:	48 89 c7             	mov    rdi,rax
  5b0e9d:	e8 b4 72 02 00       	call   5d8156 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6888>
  5b0ea2:	48 89 c2             	mov    rdx,rax
  5b0ea5:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0eac:	48 89 d6             	mov    rsi,rdx
  5b0eaf:	48 89 c7             	mov    rdi,rax
  5b0eb2:	e8 a1 41 f4 ff       	call   4f5058 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1cb2>
  5b0eb7:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5b0ebe:	48 89 c7             	mov    rdi,rax
  5b0ec1:	e8 68 72 02 00       	call   5d812e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6860>
  5b0ec6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0ecd:	48 05 98 0e 00 00    	add    rax,0xe98
  5b0ed3:	48 89 c7             	mov    rdi,rax
  5b0ed6:	e8 17 72 02 00       	call   5d80f2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6824>
  5b0edb:	48 89 85 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rax
  5b0ee2:	48 8d 95 80 fd ff ff 	lea    rdx,[rbp-0x280]
  5b0ee9:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5b0ef0:	48 89 d6             	mov    rsi,rdx
  5b0ef3:	48 89 c7             	mov    rdi,rax
  5b0ef6:	e8 11 72 02 00       	call   5d810c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa683e>
  5b0efb:	84 c0                	test   al,al
  5b0efd:	0f 85 34 fe ff ff    	jne    5b0d37 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f469>
  5b0f03:	c7 85 18 fe ff ff 00 	mov    DWORD PTR [rbp-0x1e8],0x0
  5b0f0a:	00 00 00 
  5b0f0d:	eb 3d                	jmp    5b0f4c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f67e>
  5b0f0f:	8b 85 18 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e8]
  5b0f15:	48 63 d0             	movsxd rdx,eax
  5b0f18:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0f1f:	48 89 d6             	mov    rsi,rdx
  5b0f22:	48 89 c7             	mov    rdi,rax
  5b0f25:	e8 b8 3e f2 ff       	call   4d4de2 <_ZN9KBlueBossD1Ev@@Base+0x2fc>
  5b0f2a:	8b 00                	mov    eax,DWORD PTR [rax]
  5b0f2c:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0f33:	89 c6                	mov    esi,eax
  5b0f35:	48 8b 05 ac ba 8d 01 	mov    rax,QWORD PTR [rip+0x18dbaac]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b0f3c:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5b0f40:	e8 3d fc 15 00       	call   710b82 <_ZN8KBuySellD1Ev@@Base+0x14838>
  5b0f45:	83 85 18 fe ff ff 01 	add    DWORD PTR [rbp-0x1e8],0x1
  5b0f4c:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0f53:	48 89 c7             	mov    rdi,rax
  5b0f56:	e8 5d 3e f2 ff       	call   4d4db8 <_ZN9KBlueBossD1Ev@@Base+0x2d2>
  5b0f5b:	3b 85 18 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x1e8]
  5b0f61:	0f 9f c0             	setg   al
  5b0f64:	84 c0                	test   al,al
  5b0f66:	75 a7                	jne    5b0f0f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f641>
  5b0f68:	eb 22                	jmp    5b0f8c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f6be>
  5b0f6a:	89 d3                	mov    ebx,edx
  5b0f6c:	49 89 c4             	mov    r12,rax
  5b0f6f:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0f76:	48 89 c7             	mov    rdi,rax
  5b0f79:	e8 ee a4 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b0f7e:	4c 89 e0             	mov    rax,r12
  5b0f81:	48 63 d3             	movsxd rdx,ebx
  5b0f84:	48 89 c7             	mov    rdi,rax
  5b0f87:	e8 9c a8 e9 ff       	call   44b828 <_Unwind_Resume@plt>
  5b0f8c:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0f93:	48 89 c7             	mov    rdi,rax
  5b0f96:	e8 d1 a4 f0 ff       	call   4bb46c <_ZNSt6vectorIiSaIiEED1Ev@@Base>
  5b0f9b:	48 8b 05 c6 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcfc6]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b0fa2:	48 89 c7             	mov    rdi,rax
  5b0fa5:	e8 e0 3a f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b0faa:	89 c1                	mov    ecx,eax
  5b0fac:	ba b7 60 0b b6       	mov    edx,0xb60b60b7
  5b0fb1:	89 c8                	mov    eax,ecx
  5b0fb3:	f7 ea                	imul   edx
  5b0fb5:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5b0fb8:	89 c2                	mov    edx,eax
  5b0fba:	c1 fa 07             	sar    edx,0x7
  5b0fbd:	89 c8                	mov    eax,ecx
  5b0fbf:	c1 f8 1f             	sar    eax,0x1f
  5b0fc2:	89 d3                	mov    ebx,edx
  5b0fc4:	29 c3                	sub    ebx,eax
  5b0fc6:	89 d8                	mov    eax,ebx
  5b0fc8:	69 c0 b4 00 00 00    	imul   eax,eax,0xb4
  5b0fce:	89 ca                	mov    edx,ecx
  5b0fd0:	29 c2                	sub    edx,eax
  5b0fd2:	89 d0                	mov    eax,edx
  5b0fd4:	85 c0                	test   eax,eax
  5b0fd6:	0f 94 c0             	sete   al
  5b0fd9:	84 c0                	test   al,al
  5b0fdb:	0f 84 d4 0b 00 00    	je     5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b0fe1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0fe8:	48 05 40 12 00 00    	add    rax,0x1240
  5b0fee:	48 89 c7             	mov    rdi,rax
  5b0ff1:	e8 c2 0d 03 00       	call   5e1db8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb04ea>
  5b0ff6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0ffd:	48 89 c7             	mov    rdi,rax
  5b1000:	e8 e9 8e f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b1005:	85 c0                	test   eax,eax
  5b1007:	0f 95 c0             	setne  al
  5b100a:	84 c0                	test   al,al
  5b100c:	0f 84 b5 00 00 00    	je     5b10c7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f7f9>
  5b1012:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1019:	48 89 c7             	mov    rdi,rax
  5b101c:	e8 73 eb 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b1021:	48 89 85 20 fe ff ff 	mov    QWORD PTR [rbp-0x1e0],rax
  5b1028:	48 8b 85 20 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e0]
  5b102f:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b1035:	48 89 c7             	mov    rdi,rax
  5b1038:	e8 7d 78 f6 ff       	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  5b103d:	89 85 28 fe ff ff    	mov    DWORD PTR [rbp-0x1d8],eax
  5b1043:	48 8b 85 20 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e0]
  5b104a:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b1050:	48 89 c7             	mov    rdi,rax
  5b1053:	e8 9e 5d 02 00       	call   5d6df6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5528>
  5b1058:	89 85 2c fe ff ff    	mov    DWORD PTR [rbp-0x1d4],eax
  5b105e:	83 bd 28 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1d8],0x0
  5b1065:	7e 60                	jle    5b10c7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f7f9>
  5b1067:	8b 95 2c fe ff ff    	mov    edx,DWORD PTR [rbp-0x1d4]
  5b106d:	89 d0                	mov    eax,edx
  5b106f:	c1 e0 02             	shl    eax,0x2
  5b1072:	01 d0                	add    eax,edx
  5b1074:	8d 14 85 00 00 00 00 	lea    edx,[rax*4+0x0]
  5b107b:	8d 1c 10             	lea    ebx,[rax+rdx*1]
  5b107e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1085:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b108b:	be b2 00 00 00       	mov    esi,0xb2
  5b1090:	48 89 c7             	mov    rdi,rax
  5b1093:	e8 a2 37 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1098:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b109b:	89 85 30 fe ff ff    	mov    DWORD PTR [rbp-0x1d0],eax
  5b10a1:	8b 85 30 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1d0]
  5b10a7:	89 c1                	mov    ecx,eax
  5b10a9:	f7 d9                	neg    ecx
  5b10ab:	48 8b 85 20 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e0]
  5b10b2:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b10b8:	ba 01 00 00 00       	mov    edx,0x1
  5b10bd:	89 ce                	mov    esi,ecx
  5b10bf:	48 89 c7             	mov    rdi,rax
  5b10c2:	e8 1b 78 f6 ff       	call   5188e2 <_ZN15KPlayerEventManD1Ev@@Base+0x888c>
  5b10c7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b10ce:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b10d4:	be c6 00 00 00       	mov    esi,0xc6
  5b10d9:	48 89 c7             	mov    rdi,rax
  5b10dc:	e8 59 37 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b10e1:	85 c0                	test   eax,eax
  5b10e3:	0f 94 c0             	sete   al
  5b10e6:	84 c0                	test   al,al
  5b10e8:	0f 84 63 01 00 00    	je     5b1251 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f983>
  5b10ee:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b10f5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b10fb:	be 62 00 00 00       	mov    esi,0x62
  5b1100:	48 89 c7             	mov    rdi,rax
  5b1103:	e8 32 37 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1108:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b110f:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b1116:	b9 01 00 00 00       	mov    ecx,0x1
  5b111b:	89 c2                	mov    edx,eax
  5b111d:	be 02 00 00 00       	mov    esi,0x2
  5b1122:	48 89 df             	mov    rdi,rbx
  5b1125:	e8 b6 9a 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b112a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1131:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1137:	be c6 00 00 00       	mov    esi,0xc6
  5b113c:	48 89 c7             	mov    rdi,rax
  5b113f:	e8 f6 36 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1144:	85 c0                	test   eax,eax
  5b1146:	0f 94 c0             	sete   al
  5b1149:	84 c0                	test   al,al
  5b114b:	0f 84 00 01 00 00    	je     5b1251 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f983>
  5b1151:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1158:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b115e:	be 64 00 00 00       	mov    esi,0x64
  5b1163:	48 89 c7             	mov    rdi,rax
  5b1166:	e8 cf 36 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b116b:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5b1171:	83 bd 1c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e4],0x0
  5b1178:	0f 95 c0             	setne  al
  5b117b:	84 c0                	test   al,al
  5b117d:	0f 84 ce 00 00 00    	je     5b1251 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f983>
  5b1183:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b118a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1190:	be 01 00 00 00       	mov    esi,0x1
  5b1195:	48 89 c7             	mov    rdi,rax
  5b1198:	e8 9d 36 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b119d:	3d 10 27 00 00       	cmp    eax,0x2710
  5b11a2:	0f 9f c0             	setg   al
  5b11a5:	84 c0                	test   al,al
  5b11a7:	74 40                	je     5b11e9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f91b>
  5b11a9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b11b0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b11b6:	be 01 00 00 00       	mov    esi,0x1
  5b11bb:	48 89 c7             	mov    rdi,rax
  5b11be:	e8 77 36 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b11c3:	89 c1                	mov    ecx,eax
  5b11c5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b11ca:	89 c8                	mov    eax,ecx
  5b11cc:	f7 ea                	imul   edx
  5b11ce:	c1 fa 05             	sar    edx,0x5
  5b11d1:	89 c8                	mov    eax,ecx
  5b11d3:	c1 f8 1f             	sar    eax,0x1f
  5b11d6:	29 c2                	sub    edx,eax
  5b11d8:	8b 85 1c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e4]
  5b11de:	0f af c2             	imul   eax,edx
  5b11e1:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5b11e7:	eb 40                	jmp    5b1229 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f95b>
  5b11e9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b11f0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b11f6:	be 01 00 00 00       	mov    esi,0x1
  5b11fb:	48 89 c7             	mov    rdi,rax
  5b11fe:	e8 37 36 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1203:	89 c1                	mov    ecx,eax
  5b1205:	0f af 8d 1c fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1e4]
  5b120c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b1211:	89 c8                	mov    eax,ecx
  5b1213:	f7 ea                	imul   edx
  5b1215:	c1 fa 05             	sar    edx,0x5
  5b1218:	89 c8                	mov    eax,ecx
  5b121a:	c1 f8 1f             	sar    eax,0x1f
  5b121d:	89 d1                	mov    ecx,edx
  5b121f:	29 c1                	sub    ecx,eax
  5b1221:	89 c8                	mov    eax,ecx
  5b1223:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5b1229:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1230:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b1237:	8b 85 1c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e4]
  5b123d:	b9 01 00 00 00       	mov    ecx,0x1
  5b1242:	89 c2                	mov    edx,eax
  5b1244:	be 02 00 00 00       	mov    esi,0x2
  5b1249:	48 89 df             	mov    rdi,rbx
  5b124c:	e8 8f 99 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1251:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1258:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b125e:	be 63 00 00 00       	mov    esi,0x63
  5b1263:	48 89 c7             	mov    rdi,rax
  5b1266:	e8 cf 35 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b126b:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b1272:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b1279:	b9 01 00 00 00       	mov    ecx,0x1
  5b127e:	89 c2                	mov    edx,eax
  5b1280:	be 0f 00 00 00       	mov    esi,0xf
  5b1285:	48 89 df             	mov    rdi,rbx
  5b1288:	e8 53 99 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b128d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1294:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b129a:	be c7 00 00 00       	mov    esi,0xc7
  5b129f:	48 89 c7             	mov    rdi,rax
  5b12a2:	e8 93 35 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b12a7:	85 c0                	test   eax,eax
  5b12a9:	0f 94 c0             	sete   al
  5b12ac:	84 c0                	test   al,al
  5b12ae:	0f 84 96 00 00 00    	je     5b134a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fa7c>
  5b12b4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b12bb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b12c1:	be 65 00 00 00       	mov    esi,0x65
  5b12c6:	48 89 c7             	mov    rdi,rax
  5b12c9:	e8 6c 35 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b12ce:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5b12d4:	83 bd 1c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1e4],0x0
  5b12db:	0f 95 c0             	setne  al
  5b12de:	84 c0                	test   al,al
  5b12e0:	74 68                	je     5b134a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fa7c>
  5b12e2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b12e9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b12ef:	be 0e 00 00 00       	mov    esi,0xe
  5b12f4:	48 89 c7             	mov    rdi,rax
  5b12f7:	e8 3e 35 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b12fc:	89 c1                	mov    ecx,eax
  5b12fe:	0f af 8d 1c fe ff ff 	imul   ecx,DWORD PTR [rbp-0x1e4]
  5b1305:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b130a:	89 c8                	mov    eax,ecx
  5b130c:	f7 ea                	imul   edx
  5b130e:	c1 fa 05             	sar    edx,0x5
  5b1311:	89 c8                	mov    eax,ecx
  5b1313:	c1 f8 1f             	sar    eax,0x1f
  5b1316:	89 d1                	mov    ecx,edx
  5b1318:	29 c1                	sub    ecx,eax
  5b131a:	89 c8                	mov    eax,ecx
  5b131c:	89 85 1c fe ff ff    	mov    DWORD PTR [rbp-0x1e4],eax
  5b1322:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1329:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b1330:	8b 85 1c fe ff ff    	mov    eax,DWORD PTR [rbp-0x1e4]
  5b1336:	b9 01 00 00 00       	mov    ecx,0x1
  5b133b:	89 c2                	mov    edx,eax
  5b133d:	be 0f 00 00 00       	mov    esi,0xf
  5b1342:	48 89 df             	mov    rdi,rbx
  5b1345:	e8 96 98 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b134a:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b1351:	00 
  5b1352:	74 43                	je     5b1397 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fac9>
  5b1354:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b135b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1361:	be 0f 00 00 00       	mov    esi,0xf
  5b1366:	48 89 c7             	mov    rdi,rax
  5b1369:	e8 cc 34 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b136e:	85 c0                	test   eax,eax
  5b1370:	7e 25                	jle    5b1397 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fac9>
  5b1372:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1379:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b137f:	be e8 00 00 00       	mov    esi,0xe8
  5b1384:	48 89 c7             	mov    rdi,rax
  5b1387:	e8 ae 34 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b138c:	85 c0                	test   eax,eax
  5b138e:	7e 07                	jle    5b1397 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fac9>
  5b1390:	b8 01 00 00 00       	mov    eax,0x1
  5b1395:	eb 05                	jmp    5b139c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7face>
  5b1397:	b8 00 00 00 00       	mov    eax,0x0
  5b139c:	84 c0                	test   al,al
  5b139e:	0f 84 fc 00 00 00    	je     5b14a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fbd2>
  5b13a4:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  5b13ab:	41 b9 05 00 00 00    	mov    r9d,0x5
  5b13b1:	41 b8 03 00 00 00    	mov    r8d,0x3
  5b13b7:	b9 00 00 00 00       	mov    ecx,0x0
  5b13bc:	ba 00 00 00 00       	mov    edx,0x0
  5b13c1:	be 02 00 00 00       	mov    esi,0x2
  5b13c6:	48 8b 05 fb d0 8d 01 	mov    rax,QWORD PTR [rip+0x18dd0fb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b13cd:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  5b13d4:	e8 61 88 1c 00       	call   779c3a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x4a066>
  5b13d9:	89 85 34 fe ff ff    	mov    DWORD PTR [rbp-0x1cc],eax
  5b13df:	83 bd 34 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1cc],0x0
  5b13e6:	0f 8e b4 00 00 00    	jle    5b14a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fbd2>
  5b13ec:	48 8b 05 d5 d0 8d 01 	mov    rax,QWORD PTR [rip+0x18dd0d5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b13f3:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b13fa:	8b 95 34 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1cc]
  5b1400:	89 d6                	mov    esi,edx
  5b1402:	48 89 c7             	mov    rdi,rax
  5b1405:	e8 76 2a f4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b140a:	48 89 85 38 fe ff ff 	mov    QWORD PTR [rbp-0x1c8],rax
  5b1411:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1418:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b141e:	be e8 00 00 00       	mov    esi,0xe8
  5b1423:	48 89 c7             	mov    rdi,rax
  5b1426:	e8 0f 34 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b142b:	89 c2                	mov    edx,eax
  5b142d:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  5b1434:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b143b:	48 83 bd 38 fe ff ff 	cmp    QWORD PTR [rbp-0x1c8],0x0
  5b1442:	00 
  5b1443:	74 5b                	je     5b14a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fbd2>
  5b1445:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b144c:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  5b1453:	8b 85 34 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1cc]
  5b1459:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b145f:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b1465:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5b146a:	ba 02 00 00 00       	mov    edx,0x2
  5b146f:	89 c6                	mov    esi,eax
  5b1471:	48 89 df             	mov    rdi,rbx
  5b1474:	e8 e5 18 1b 00       	call   762d5e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x3318a>
  5b1479:	c1 e8 1f             	shr    eax,0x1f
  5b147c:	84 c0                	test   al,al
  5b147e:	74 20                	je     5b14a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fbd2>
  5b1480:	8b 85 34 fe ff ff    	mov    eax,DWORD PTR [rbp-0x1cc]
  5b1486:	ba 00 00 00 00       	mov    edx,0x0
  5b148b:	89 c6                	mov    esi,eax
  5b148d:	48 8b 05 34 d0 8d 01 	mov    rax,QWORD PTR [rip+0x18dd034]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b1494:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  5b149b:	e8 78 89 1c 00       	call   779e18 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x4a244>
  5b14a0:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b14a7:	ba 32 00 00 00       	mov    edx,0x32
  5b14ac:	be 01 00 00 00       	mov    esi,0x1
  5b14b1:	48 89 c7             	mov    rdi,rax
  5b14b4:	e8 d1 c8 01 00       	call   5cdd8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c4bc>
  5b14b9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b14c0:	ba 32 00 00 00       	mov    edx,0x32
  5b14c5:	be 02 00 00 00       	mov    esi,0x2
  5b14ca:	48 89 c7             	mov    rdi,rax
  5b14cd:	e8 b8 c8 01 00       	call   5cdd8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c4bc>
  5b14d2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b14d9:	8b 80 d4 18 00 00    	mov    eax,DWORD PTR [rax+0x18d4]
  5b14df:	85 c0                	test   eax,eax
  5b14e1:	75 22                	jne    5b1505 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fc37>
  5b14e3:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b14ea:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5b14f0:	89 c2                	mov    edx,eax
  5b14f2:	81 e2 ff ff f7 ff    	and    edx,0xfff7ffff
  5b14f8:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b14ff:	89 90 48 14 00 00    	mov    DWORD PTR [rax+0x1448],edx
  5b1505:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b150c:	8b 80 d4 18 00 00    	mov    eax,DWORD PTR [rax+0x18d4]
  5b1512:	8d 50 ff             	lea    edx,[rax-0x1]
  5b1515:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b151c:	89 90 d4 18 00 00    	mov    DWORD PTR [rax+0x18d4],edx
  5b1522:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1529:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b152f:	be bd 00 00 00       	mov    esi,0xbd
  5b1534:	48 89 c7             	mov    rdi,rax
  5b1537:	e8 fe 32 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b153c:	85 c0                	test   eax,eax
  5b153e:	0f 9f c0             	setg   al
  5b1541:	84 c0                	test   al,al
  5b1543:	74 6c                	je     5b15b1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fce3>
  5b1545:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b154c:	0f b7 80 b4 18 00 00 	movzx  eax,WORD PTR [rax+0x18b4]
  5b1553:	66 05 b4 00          	add    ax,0xb4
  5b1557:	89 c2                	mov    edx,eax
  5b1559:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1560:	66 89 90 b4 18 00 00 	mov    WORD PTR [rax+0x18b4],dx
  5b1567:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b156e:	0f b7 80 b4 18 00 00 	movzx  eax,WORD PTR [rax+0x18b4]
  5b1575:	66 3d a8 0c          	cmp    ax,0xca8
  5b1579:	7e 46                	jle    5b15c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fcf3>
  5b157b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1582:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1588:	b9 01 00 00 00       	mov    ecx,0x1
  5b158d:	ba ff ff ff ff       	mov    edx,0xffffffff
  5b1592:	be bd 00 00 00       	mov    esi,0xbd
  5b1597:	48 89 c7             	mov    rdi,rax
  5b159a:	e8 41 96 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b159f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b15a6:	66 c7 80 b4 18 00 00 	mov    WORD PTR [rax+0x18b4],0x0
  5b15ad:	00 00 
  5b15af:	eb 10                	jmp    5b15c1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fcf3>
  5b15b1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b15b8:	66 c7 80 b4 18 00 00 	mov    WORD PTR [rax+0x18b4],0x0
  5b15bf:	00 00 
  5b15c1:	48 8b 05 00 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcf00]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b15c8:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5b15cb:	48 8b 15 f6 ce 8d 01 	mov    rdx,QWORD PTR [rip+0x18dcef6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b15d2:	8b 92 08 ef 12 00    	mov    edx,DWORD PTR [rdx+0x12ef08]
  5b15d8:	69 ca 58 02 00 00    	imul   ecx,edx,0x258
  5b15de:	89 c2                	mov    edx,eax
  5b15e0:	c1 fa 1f             	sar    edx,0x1f
  5b15e3:	f7 f9                	idiv   ecx
  5b15e5:	89 d0                	mov    eax,edx
  5b15e7:	85 c0                	test   eax,eax
  5b15e9:	0f 85 c6 05 00 00    	jne    5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b15ef:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b15f6:	00 
  5b15f7:	0f 84 b8 05 00 00    	je     5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b15fd:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1604:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b160a:	be ed 00 00 00       	mov    esi,0xed
  5b160f:	48 89 c7             	mov    rdi,rax
  5b1612:	e8 23 32 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1617:	85 c0                	test   eax,eax
  5b1619:	0f 9f c0             	setg   al
  5b161c:	84 c0                	test   al,al
  5b161e:	0f 84 47 01 00 00    	je     5b176b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fe9d>
  5b1624:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b162b:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b1631:	be 02 00 00 00       	mov    esi,0x2
  5b1636:	48 89 c7             	mov    rdi,rax
  5b1639:	e8 3e 83 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b163e:	89 85 44 fe ff ff    	mov    DWORD PTR [rbp-0x1bc],eax
  5b1644:	83 bd 44 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1bc],0x0
  5b164b:	0f 8e 1a 01 00 00    	jle    5b176b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fe9d>
  5b1651:	48 8b 05 70 ce 8d 01 	mov    rax,QWORD PTR [rip+0x18dce70]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b1658:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b165f:	8b 95 44 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1bc]
  5b1665:	89 d6                	mov    esi,edx
  5b1667:	48 89 c7             	mov    rdi,rax
  5b166a:	e8 11 28 f4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b166f:	48 89 85 48 fe ff ff 	mov    QWORD PTR [rbp-0x1b8],rax
  5b1676:	48 83 bd 48 fe ff ff 	cmp    QWORD PTR [rbp-0x1b8],0x0
  5b167d:	00 
  5b167e:	0f 84 e7 00 00 00    	je     5b176b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fe9d>
  5b1684:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b168b:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1692:	0f bf d8             	movsx  ebx,ax
  5b1695:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b169c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b16a2:	be ed 00 00 00       	mov    esi,0xed
  5b16a7:	48 89 c7             	mov    rdi,rax
  5b16aa:	e8 8b 31 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b16af:	8d 14 03             	lea    edx,[rbx+rax*1]
  5b16b2:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b16b9:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b16c0:	98                   	cwde
  5b16c1:	39 c2                	cmp    edx,eax
  5b16c3:	0f 9c c0             	setl   al
  5b16c6:	84 c0                	test   al,al
  5b16c8:	74 3f                	je     5b1709 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fe3b>
  5b16ca:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b16d1:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b16d8:	89 c3                	mov    ebx,eax
  5b16da:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b16e1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b16e7:	be ed 00 00 00       	mov    esi,0xed
  5b16ec:	48 89 c7             	mov    rdi,rax
  5b16ef:	e8 46 31 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b16f4:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b16f7:	89 c2                	mov    edx,eax
  5b16f9:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b1700:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1707:	eb 1c                	jmp    5b1725 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7fe57>
  5b1709:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b1710:	0f b7 90 8a 00 00 00 	movzx  edx,WORD PTR [rax+0x8a]
  5b1717:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b171e:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1725:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b172c:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1733:	0f bf d8             	movsx  ebx,ax
  5b1736:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5b173d:	48 89 c7             	mov    rdi,rax
  5b1740:	e8 85 87 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b1745:	89 c2                	mov    edx,eax
  5b1747:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b174e:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b1754:	89 d9                	mov    ecx,ebx
  5b1756:	89 c6                	mov    esi,eax
  5b1758:	48 8b 05 89 b2 8d 01 	mov    rax,QWORD PTR [rip+0x18db289]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b175f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b1766:	e8 c7 c9 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b176b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1772:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1778:	be f0 00 00 00       	mov    esi,0xf0
  5b177d:	48 89 c7             	mov    rdi,rax
  5b1780:	e8 b5 30 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1785:	85 c0                	test   eax,eax
  5b1787:	0f 9f c0             	setg   al
  5b178a:	84 c0                	test   al,al
  5b178c:	0f 84 47 01 00 00    	je     5b18d9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8000b>
  5b1792:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1799:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b179f:	be 01 00 00 00       	mov    esi,0x1
  5b17a4:	48 89 c7             	mov    rdi,rax
  5b17a7:	e8 d0 81 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b17ac:	89 85 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],eax
  5b17b2:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  5b17b9:	0f 8e 1a 01 00 00    	jle    5b18d9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8000b>
  5b17bf:	48 8b 05 02 cd 8d 01 	mov    rax,QWORD PTR [rip+0x18dcd02]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b17c6:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b17cd:	8b 95 54 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ac]
  5b17d3:	89 d6                	mov    esi,edx
  5b17d5:	48 89 c7             	mov    rdi,rax
  5b17d8:	e8 a3 26 f4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b17dd:	48 89 85 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],rax
  5b17e4:	48 83 bd 58 fe ff ff 	cmp    QWORD PTR [rbp-0x1a8],0x0
  5b17eb:	00 
  5b17ec:	0f 84 e7 00 00 00    	je     5b18d9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8000b>
  5b17f2:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b17f9:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1800:	0f bf d8             	movsx  ebx,ax
  5b1803:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b180a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1810:	be f0 00 00 00       	mov    esi,0xf0
  5b1815:	48 89 c7             	mov    rdi,rax
  5b1818:	e8 1d 30 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b181d:	8d 14 03             	lea    edx,[rbx+rax*1]
  5b1820:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b1827:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b182e:	98                   	cwde
  5b182f:	39 c2                	cmp    edx,eax
  5b1831:	0f 9c c0             	setl   al
  5b1834:	84 c0                	test   al,al
  5b1836:	74 3f                	je     5b1877 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ffa9>
  5b1838:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b183f:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1846:	89 c3                	mov    ebx,eax
  5b1848:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b184f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1855:	be f0 00 00 00       	mov    esi,0xf0
  5b185a:	48 89 c7             	mov    rdi,rax
  5b185d:	e8 d8 2f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1862:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b1865:	89 c2                	mov    edx,eax
  5b1867:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b186e:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1875:	eb 1c                	jmp    5b1893 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7ffc5>
  5b1877:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b187e:	0f b7 90 8a 00 00 00 	movzx  edx,WORD PTR [rax+0x8a]
  5b1885:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b188c:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1893:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b189a:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b18a1:	0f bf d8             	movsx  ebx,ax
  5b18a4:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5b18ab:	48 89 c7             	mov    rdi,rax
  5b18ae:	e8 17 86 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b18b3:	89 c2                	mov    edx,eax
  5b18b5:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b18bc:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b18c2:	89 d9                	mov    ecx,ebx
  5b18c4:	89 c6                	mov    esi,eax
  5b18c6:	48 8b 05 1b b1 8d 01 	mov    rax,QWORD PTR [rip+0x18db11b]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b18cd:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b18d4:	e8 59 c8 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b18d9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b18e0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b18e6:	be f1 00 00 00       	mov    esi,0xf1
  5b18eb:	48 89 c7             	mov    rdi,rax
  5b18ee:	e8 47 2f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b18f3:	85 c0                	test   eax,eax
  5b18f5:	0f 9f c0             	setg   al
  5b18f8:	84 c0                	test   al,al
  5b18fa:	0f 84 47 01 00 00    	je     5b1a47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80179>
  5b1900:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1907:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b190d:	be 00 00 00 00       	mov    esi,0x0
  5b1912:	48 89 c7             	mov    rdi,rax
  5b1915:	e8 62 80 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b191a:	89 85 64 fe ff ff    	mov    DWORD PTR [rbp-0x19c],eax
  5b1920:	83 bd 64 fe ff ff 00 	cmp    DWORD PTR [rbp-0x19c],0x0
  5b1927:	0f 8e 1a 01 00 00    	jle    5b1a47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80179>
  5b192d:	48 8b 05 94 cb 8d 01 	mov    rax,QWORD PTR [rip+0x18dcb94]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b1934:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b193b:	8b 95 64 fe ff ff    	mov    edx,DWORD PTR [rbp-0x19c]
  5b1941:	89 d6                	mov    esi,edx
  5b1943:	48 89 c7             	mov    rdi,rax
  5b1946:	e8 35 25 f4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b194b:	48 89 85 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rax
  5b1952:	48 83 bd 68 fe ff ff 	cmp    QWORD PTR [rbp-0x198],0x0
  5b1959:	00 
  5b195a:	0f 84 e7 00 00 00    	je     5b1a47 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80179>
  5b1960:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b1967:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b196e:	0f bf d8             	movsx  ebx,ax
  5b1971:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1978:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b197e:	be f1 00 00 00       	mov    esi,0xf1
  5b1983:	48 89 c7             	mov    rdi,rax
  5b1986:	e8 af 2e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b198b:	8d 14 03             	lea    edx,[rbx+rax*1]
  5b198e:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b1995:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b199c:	98                   	cwde
  5b199d:	39 c2                	cmp    edx,eax
  5b199f:	0f 9c c0             	setl   al
  5b19a2:	84 c0                	test   al,al
  5b19a4:	74 3f                	je     5b19e5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80117>
  5b19a6:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b19ad:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b19b4:	89 c3                	mov    ebx,eax
  5b19b6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b19bd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b19c3:	be f1 00 00 00       	mov    esi,0xf1
  5b19c8:	48 89 c7             	mov    rdi,rax
  5b19cb:	e8 6a 2e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b19d0:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b19d3:	89 c2                	mov    edx,eax
  5b19d5:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b19dc:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b19e3:	eb 1c                	jmp    5b1a01 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80133>
  5b19e5:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b19ec:	0f b7 90 8a 00 00 00 	movzx  edx,WORD PTR [rax+0x8a]
  5b19f3:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b19fa:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1a01:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b1a08:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1a0f:	0f bf d8             	movsx  ebx,ax
  5b1a12:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  5b1a19:	48 89 c7             	mov    rdi,rax
  5b1a1c:	e8 a9 84 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b1a21:	89 c2                	mov    edx,eax
  5b1a23:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1a2a:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b1a30:	89 d9                	mov    ecx,ebx
  5b1a32:	89 c6                	mov    esi,eax
  5b1a34:	48 8b 05 ad af 8d 01 	mov    rax,QWORD PTR [rip+0x18dafad]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b1a3b:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b1a42:	e8 eb c6 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b1a47:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1a4e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1a54:	be f2 00 00 00       	mov    esi,0xf2
  5b1a59:	48 89 c7             	mov    rdi,rax
  5b1a5c:	e8 d9 2d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1a61:	85 c0                	test   eax,eax
  5b1a63:	0f 9f c0             	setg   al
  5b1a66:	84 c0                	test   al,al
  5b1a68:	0f 84 47 01 00 00    	je     5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b1a6e:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1a75:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b1a7b:	be 03 00 00 00       	mov    esi,0x3
  5b1a80:	48 89 c7             	mov    rdi,rax
  5b1a83:	e8 f4 7e 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b1a88:	89 85 74 fe ff ff    	mov    DWORD PTR [rbp-0x18c],eax
  5b1a8e:	83 bd 74 fe ff ff 00 	cmp    DWORD PTR [rbp-0x18c],0x0
  5b1a95:	0f 8e 1a 01 00 00    	jle    5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b1a9b:	48 8b 05 26 ca 8d 01 	mov    rax,QWORD PTR [rip+0x18dca26]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b1aa2:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b1aa9:	8b 95 74 fe ff ff    	mov    edx,DWORD PTR [rbp-0x18c]
  5b1aaf:	89 d6                	mov    esi,edx
  5b1ab1:	48 89 c7             	mov    rdi,rax
  5b1ab4:	e8 c7 23 f4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b1ab9:	48 89 85 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],rax
  5b1ac0:	48 83 bd 78 fe ff ff 	cmp    QWORD PTR [rbp-0x188],0x0
  5b1ac7:	00 
  5b1ac8:	0f 84 e7 00 00 00    	je     5b1bb5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802e7>
  5b1ace:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1ad5:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1adc:	0f bf d8             	movsx  ebx,ax
  5b1adf:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1ae6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1aec:	be f2 00 00 00       	mov    esi,0xf2
  5b1af1:	48 89 c7             	mov    rdi,rax
  5b1af4:	e8 41 2d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1af9:	8d 14 03             	lea    edx,[rbx+rax*1]
  5b1afc:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b03:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b1b0a:	98                   	cwde
  5b1b0b:	39 c2                	cmp    edx,eax
  5b1b0d:	0f 9c c0             	setl   al
  5b1b10:	84 c0                	test   al,al
  5b1b12:	74 3f                	je     5b1b53 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80285>
  5b1b14:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b1b:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1b22:	89 c3                	mov    ebx,eax
  5b1b24:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1b2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1b31:	be f2 00 00 00       	mov    esi,0xf2
  5b1b36:	48 89 c7             	mov    rdi,rax
  5b1b39:	e8 fc 2c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1b3e:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b1b41:	89 c2                	mov    edx,eax
  5b1b43:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b4a:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1b51:	eb 1c                	jmp    5b1b6f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x802a1>
  5b1b53:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b5a:	0f b7 90 8a 00 00 00 	movzx  edx,WORD PTR [rax+0x8a]
  5b1b61:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b68:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b1b6f:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b76:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b1b7d:	0f bf d8             	movsx  ebx,ax
  5b1b80:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5b1b87:	48 89 c7             	mov    rdi,rax
  5b1b8a:	e8 3b 83 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b1b8f:	89 c2                	mov    edx,eax
  5b1b91:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1b98:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b1b9e:	89 d9                	mov    ecx,ebx
  5b1ba0:	89 c6                	mov    esi,eax
  5b1ba2:	48 8b 05 3f ae 8d 01 	mov    rax,QWORD PTR [rip+0x18dae3f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b1ba9:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b1bb0:	e8 7d c5 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b1bb5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1bbc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1bc2:	be 02 00 00 00       	mov    esi,0x2
  5b1bc7:	48 89 c7             	mov    rdi,rax
  5b1bca:	e8 6b 2c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1bcf:	89 c3                	mov    ebx,eax
  5b1bd1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1bd8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1bde:	be 01 00 00 00       	mov    esi,0x1
  5b1be3:	48 89 c7             	mov    rdi,rax
  5b1be6:	e8 4f 2c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1beb:	39 c3                	cmp    ebx,eax
  5b1bed:	0f 9f c0             	setg   al
  5b1bf0:	84 c0                	test   al,al
  5b1bf2:	74 3c                	je     5b1c30 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80362>
  5b1bf4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1bfb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1c01:	be 01 00 00 00       	mov    esi,0x1
  5b1c06:	48 89 c7             	mov    rdi,rax
  5b1c09:	e8 2c 2c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1c0e:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b1c15:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b1c1c:	b9 00 00 00 00       	mov    ecx,0x0
  5b1c21:	89 c2                	mov    edx,eax
  5b1c23:	be 02 00 00 00       	mov    esi,0x2
  5b1c28:	48 89 df             	mov    rdi,rbx
  5b1c2b:	e8 b0 8f 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1c30:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1c37:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1c3d:	be 0f 00 00 00       	mov    esi,0xf
  5b1c42:	48 89 c7             	mov    rdi,rax
  5b1c45:	e8 f0 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1c4a:	89 c3                	mov    ebx,eax
  5b1c4c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1c53:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1c59:	be 0e 00 00 00       	mov    esi,0xe
  5b1c5e:	48 89 c7             	mov    rdi,rax
  5b1c61:	e8 d4 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1c66:	39 c3                	cmp    ebx,eax
  5b1c68:	0f 9f c0             	setg   al
  5b1c6b:	84 c0                	test   al,al
  5b1c6d:	74 3c                	je     5b1cab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x803dd>
  5b1c6f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1c76:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1c7c:	be 0e 00 00 00       	mov    esi,0xe
  5b1c81:	48 89 c7             	mov    rdi,rax
  5b1c84:	e8 b1 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1c89:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b1c90:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b1c97:	b9 00 00 00 00       	mov    ecx,0x0
  5b1c9c:	89 c2                	mov    edx,eax
  5b1c9e:	be 0f 00 00 00       	mov    esi,0xf
  5b1ca3:	48 89 df             	mov    rdi,rbx
  5b1ca6:	e8 35 8f 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1cab:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1cb2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1cb8:	be 11 00 00 00       	mov    esi,0x11
  5b1cbd:	48 89 c7             	mov    rdi,rax
  5b1cc0:	e8 75 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1cc5:	89 c3                	mov    ebx,eax
  5b1cc7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1cce:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1cd4:	be 10 00 00 00       	mov    esi,0x10
  5b1cd9:	48 89 c7             	mov    rdi,rax
  5b1cdc:	e8 59 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1ce1:	39 c3                	cmp    ebx,eax
  5b1ce3:	0f 9f c0             	setg   al
  5b1ce6:	84 c0                	test   al,al
  5b1ce8:	74 3c                	je     5b1d26 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80458>
  5b1cea:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1cf1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1cf7:	be 10 00 00 00       	mov    esi,0x10
  5b1cfc:	48 89 c7             	mov    rdi,rax
  5b1cff:	e8 36 2b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1d04:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b1d0b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b1d12:	b9 00 00 00 00       	mov    ecx,0x0
  5b1d17:	89 c2                	mov    edx,eax
  5b1d19:	be 11 00 00 00       	mov    esi,0x11
  5b1d1e:	48 89 df             	mov    rdi,rbx
  5b1d21:	e8 ba 8e 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1d26:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1d2d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1d33:	be 02 00 00 00       	mov    esi,0x2
  5b1d38:	48 89 c7             	mov    rdi,rax
  5b1d3b:	e8 fa 2a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1d40:	c1 e8 1f             	shr    eax,0x1f
  5b1d43:	84 c0                	test   al,al
  5b1d45:	74 24                	je     5b1d6b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8049d>
  5b1d47:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1d4e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1d54:	b9 00 00 00 00       	mov    ecx,0x0
  5b1d59:	ba 01 00 00 00       	mov    edx,0x1
  5b1d5e:	be 02 00 00 00       	mov    esi,0x2
  5b1d63:	48 89 c7             	mov    rdi,rax
  5b1d66:	e8 75 8e 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1d6b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1d72:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1d78:	be 0f 00 00 00       	mov    esi,0xf
  5b1d7d:	48 89 c7             	mov    rdi,rax
  5b1d80:	e8 b5 2a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1d85:	c1 e8 1f             	shr    eax,0x1f
  5b1d88:	84 c0                	test   al,al
  5b1d8a:	74 24                	je     5b1db0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x804e2>
  5b1d8c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1d93:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1d99:	b9 00 00 00 00       	mov    ecx,0x0
  5b1d9e:	ba 01 00 00 00       	mov    edx,0x1
  5b1da3:	be 0f 00 00 00       	mov    esi,0xf
  5b1da8:	48 89 c7             	mov    rdi,rax
  5b1dab:	e8 30 8e 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1db0:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1db7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1dbd:	be 11 00 00 00       	mov    esi,0x11
  5b1dc2:	48 89 c7             	mov    rdi,rax
  5b1dc5:	e8 70 2a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1dca:	c1 e8 1f             	shr    eax,0x1f
  5b1dcd:	84 c0                	test   al,al
  5b1dcf:	74 24                	je     5b1df5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80527>
  5b1dd1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1dd8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1dde:	b9 00 00 00 00       	mov    ecx,0x0
  5b1de3:	ba 01 00 00 00       	mov    edx,0x1
  5b1de8:	be 11 00 00 00       	mov    esi,0x11
  5b1ded:	48 89 c7             	mov    rdi,rax
  5b1df0:	e8 eb 8d 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1df5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1dfc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1e02:	be 3d 00 00 00       	mov    esi,0x3d
  5b1e07:	48 89 c7             	mov    rdi,rax
  5b1e0a:	e8 2b 2a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1e0f:	ba 64 00 00 00       	mov    edx,0x64
  5b1e14:	29 c2                	sub    edx,eax
  5b1e16:	89 d0                	mov    eax,edx
  5b1e18:	c1 e0 03             	shl    eax,0x3
  5b1e1b:	01 d0                	add    eax,edx
  5b1e1d:	01 c0                	add    eax,eax
  5b1e1f:	89 c1                	mov    ecx,eax
  5b1e21:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b1e26:	89 c8                	mov    eax,ecx
  5b1e28:	f7 ea                	imul   edx
  5b1e2a:	c1 fa 05             	sar    edx,0x5
  5b1e2d:	89 c8                	mov    eax,ecx
  5b1e2f:	c1 f8 1f             	sar    eax,0x1f
  5b1e32:	89 d1                	mov    ecx,edx
  5b1e34:	29 c1                	sub    ecx,eax
  5b1e36:	89 c8                	mov    eax,ecx
  5b1e38:	89 85 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],eax
  5b1e3e:	83 bd b4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x24c],0x0
  5b1e45:	74 20                	je     5b1e67 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80599>
  5b1e47:	48 8b 05 1a c1 8d 01 	mov    rax,QWORD PTR [rip+0x18dc11a]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b1e4e:	48 89 c7             	mov    rdi,rax
  5b1e51:	e8 34 2c f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b1e56:	89 c2                	mov    edx,eax
  5b1e58:	c1 fa 1f             	sar    edx,0x1f
  5b1e5b:	f7 bd b4 fd ff ff    	idiv   DWORD PTR [rbp-0x24c]
  5b1e61:	89 d0                	mov    eax,edx
  5b1e63:	85 c0                	test   eax,eax
  5b1e65:	75 07                	jne    5b1e6e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x805a0>
  5b1e67:	b8 01 00 00 00       	mov    eax,0x1
  5b1e6c:	eb 05                	jmp    5b1e73 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x805a5>
  5b1e6e:	b8 00 00 00 00       	mov    eax,0x0
  5b1e73:	84 c0                	test   al,al
  5b1e75:	0f 84 b6 20 00 00    	je     5b3f31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82663>
  5b1e7b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1e82:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1e88:	be da 01 00 00       	mov    esi,0x1da
  5b1e8d:	48 89 c7             	mov    rdi,rax
  5b1e90:	e8 a5 29 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b1e95:	89 85 80 fe ff ff    	mov    DWORD PTR [rbp-0x180],eax
  5b1e9b:	83 bd 80 fe ff ff 00 	cmp    DWORD PTR [rbp-0x180],0x0
  5b1ea2:	0f 8e 01 01 00 00    	jle    5b1fa9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x806db>
  5b1ea8:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1eaf:	48 89 c7             	mov    rdi,rax
  5b1eb2:	e8 af e6 01 00       	call   5d0566 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9ec98>
  5b1eb7:	85 c0                	test   eax,eax
  5b1eb9:	0f 95 c0             	setne  al
  5b1ebc:	84 c0                	test   al,al
  5b1ebe:	0f 84 c1 00 00 00    	je     5b1f85 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x806b7>
  5b1ec4:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1ecb:	48 05 58 11 09 00    	add    rax,0x91158
  5b1ed1:	48 89 c7             	mov    rdi,rax
  5b1ed4:	e8 4d af 5d 00       	call   b8ce26 <_ZN7KPetCfgD1Ev@@Base+0xacd6>
  5b1ed9:	3b 85 80 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x180]
  5b1edf:	0f 9d c0             	setge  al
  5b1ee2:	84 c0                	test   al,al
  5b1ee4:	74 26                	je     5b1f0c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8063e>
  5b1ee6:	8b 85 80 fe ff ff    	mov    eax,DWORD PTR [rbp-0x180]
  5b1eec:	89 c2                	mov    edx,eax
  5b1eee:	f7 da                	neg    edx
  5b1ef0:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1ef7:	48 05 58 11 09 00    	add    rax,0x91158
  5b1efd:	89 d6                	mov    esi,edx
  5b1eff:	48 89 c7             	mov    rdi,rax
  5b1f02:	e8 19 be 5d 00       	call   b8dd20 <_ZN7KPetCfgD1Ev@@Base+0xbbd0>
  5b1f07:	e9 9d 00 00 00       	jmp    5b1fa9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x806db>
  5b1f0c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1f13:	be 00 00 00 00       	mov    esi,0x0
  5b1f18:	48 89 c7             	mov    rdi,rax
  5b1f1b:	e8 fc e4 01 00       	call   5d041c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9eb4e>
  5b1f20:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1f27:	48 05 58 11 09 00    	add    rax,0x91158
  5b1f2d:	be 00 00 00 00       	mov    esi,0x0
  5b1f32:	48 89 c7             	mov    rdi,rax
  5b1f35:	e8 90 d4 5d 00       	call   b8f3ca <_ZN7KPetCfgD1Ev@@Base+0xd27a>
  5b1f3a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1f41:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1f47:	b9 00 00 00 00       	mov    ecx,0x0
  5b1f4c:	ba 00 00 00 00       	mov    edx,0x0
  5b1f51:	be da 01 00 00       	mov    esi,0x1da
  5b1f56:	48 89 c7             	mov    rdi,rax
  5b1f59:	e8 82 8c 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1f5e:	48 8b 05 5b b2 8d 01 	mov    rax,QWORD PTR [rip+0x18db25b]        # 1e8d1c0 <g_strTable@@Base-0x2a77220>
  5b1f65:	48 8d 88 00 db 0a 00 	lea    rcx,[rax+0xadb00]
  5b1f6c:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b1f73:	ba 03 00 00 00       	mov    edx,0x3
  5b1f78:	48 89 ce             	mov    rsi,rcx
  5b1f7b:	48 89 c7             	mov    rdi,rax
  5b1f7e:	e8 9d 5a f3 ff       	call   4e7a20 <_ZN12KNpcTemplateD1Ev@@Base+0xf276>
  5b1f83:	eb 24                	jmp    5b1fa9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x806db>
  5b1f85:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1f8c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b1f92:	b9 00 00 00 00       	mov    ecx,0x0
  5b1f97:	ba 00 00 00 00       	mov    edx,0x0
  5b1f9c:	be da 01 00 00       	mov    esi,0x1da
  5b1fa1:	48 89 c7             	mov    rdi,rax
  5b1fa4:	e8 37 8c 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b1fa9:	c7 85 84 fe ff ff 00 	mov    DWORD PTR [rbp-0x17c],0x0
  5b1fb0:	00 00 00 
  5b1fb3:	c7 85 88 fe ff ff 00 	mov    DWORD PTR [rbp-0x178],0x0
  5b1fba:	00 00 00 
  5b1fbd:	c7 85 8c fe ff ff 00 	mov    DWORD PTR [rbp-0x174],0x0
  5b1fc4:	00 00 00 
  5b1fc7:	c7 85 90 fe ff ff 00 	mov    DWORD PTR [rbp-0x170],0x0
  5b1fce:	00 00 00 
  5b1fd1:	c7 85 94 fe ff ff 00 	mov    DWORD PTR [rbp-0x16c],0x0
  5b1fd8:	00 00 00 
  5b1fdb:	c7 85 98 fe ff ff 00 	mov    DWORD PTR [rbp-0x168],0x0
  5b1fe2:	00 00 00 
  5b1fe5:	c7 85 9c fe ff ff 00 	mov    DWORD PTR [rbp-0x164],0x0
  5b1fec:	00 00 00 
  5b1fef:	c7 85 a0 fe ff ff 00 	mov    DWORD PTR [rbp-0x160],0x0
  5b1ff6:	00 00 00 
  5b1ff9:	c7 85 a4 fe ff ff 00 	mov    DWORD PTR [rbp-0x15c],0x0
  5b2000:	00 00 00 
  5b2003:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b200a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2010:	be 05 00 00 00       	mov    esi,0x5
  5b2015:	48 89 c7             	mov    rdi,rax
  5b2018:	e8 1d 28 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b201d:	89 85 8c fe ff ff    	mov    DWORD PTR [rbp-0x174],eax
  5b2023:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b202a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2030:	be 0a 01 00 00       	mov    esi,0x10a
  5b2035:	48 89 c7             	mov    rdi,rax
  5b2038:	e8 fd 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b203d:	85 c0                	test   eax,eax
  5b203f:	0f 9f c0             	setg   al
  5b2042:	84 c0                	test   al,al
  5b2044:	0f 84 d4 00 00 00    	je     5b211e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80850>
  5b204a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2051:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2057:	be 01 00 00 00       	mov    esi,0x1
  5b205c:	48 89 c7             	mov    rdi,rax
  5b205f:	e8 d6 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2064:	3d 10 27 00 00       	cmp    eax,0x2710
  5b2069:	0f 9f c0             	setg   al
  5b206c:	84 c0                	test   al,al
  5b206e:	74 56                	je     5b20c6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x807f8>
  5b2070:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2077:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b207d:	be 01 00 00 00       	mov    esi,0x1
  5b2082:	48 89 c7             	mov    rdi,rax
  5b2085:	e8 b0 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b208a:	89 c1                	mov    ecx,eax
  5b208c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2091:	89 c8                	mov    eax,ecx
  5b2093:	f7 ea                	imul   edx
  5b2095:	c1 fa 05             	sar    edx,0x5
  5b2098:	89 c8                	mov    eax,ecx
  5b209a:	c1 f8 1f             	sar    eax,0x1f
  5b209d:	89 d3                	mov    ebx,edx
  5b209f:	29 c3                	sub    ebx,eax
  5b20a1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b20a8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b20ae:	be 0a 01 00 00       	mov    esi,0x10a
  5b20b3:	48 89 c7             	mov    rdi,rax
  5b20b6:	e8 7f 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b20bb:	0f af c3             	imul   eax,ebx
  5b20be:	01 85 8c fe ff ff    	add    DWORD PTR [rbp-0x174],eax
  5b20c4:	eb 58                	jmp    5b211e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80850>
  5b20c6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b20cd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b20d3:	be 01 00 00 00       	mov    esi,0x1
  5b20d8:	48 89 c7             	mov    rdi,rax
  5b20db:	e8 5a 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b20e0:	89 c3                	mov    ebx,eax
  5b20e2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b20e9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b20ef:	be 0a 01 00 00       	mov    esi,0x10a
  5b20f4:	48 89 c7             	mov    rdi,rax
  5b20f7:	e8 3e 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b20fc:	89 d9                	mov    ecx,ebx
  5b20fe:	0f af c8             	imul   ecx,eax
  5b2101:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2106:	89 c8                	mov    eax,ecx
  5b2108:	f7 ea                	imul   edx
  5b210a:	c1 fa 05             	sar    edx,0x5
  5b210d:	89 c8                	mov    eax,ecx
  5b210f:	c1 f8 1f             	sar    eax,0x1f
  5b2112:	89 d1                	mov    ecx,edx
  5b2114:	29 c1                	sub    ecx,eax
  5b2116:	89 c8                	mov    eax,ecx
  5b2118:	01 85 8c fe ff ff    	add    DWORD PTR [rbp-0x174],eax
  5b211e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2125:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b212b:	be 06 00 00 00       	mov    esi,0x6
  5b2130:	48 89 c7             	mov    rdi,rax
  5b2133:	e8 02 27 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2138:	89 85 90 fe ff ff    	mov    DWORD PTR [rbp-0x170],eax
  5b213e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2145:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b214b:	be a8 00 00 00       	mov    esi,0xa8
  5b2150:	48 89 c7             	mov    rdi,rax
  5b2153:	e8 e2 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2158:	83 e0 20             	and    eax,0x20
  5b215b:	85 c0                	test   eax,eax
  5b215d:	74 25                	je     5b2184 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x808b6>
  5b215f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2166:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b216c:	be 58 01 00 00       	mov    esi,0x158
  5b2171:	48 89 c7             	mov    rdi,rax
  5b2174:	e8 c1 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2179:	85 c0                	test   eax,eax
  5b217b:	7e 07                	jle    5b2184 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x808b6>
  5b217d:	b8 01 00 00 00       	mov    eax,0x1
  5b2182:	eb 05                	jmp    5b2189 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x808bb>
  5b2184:	b8 00 00 00 00       	mov    eax,0x0
  5b2189:	84 c0                	test   al,al
  5b218b:	74 7d                	je     5b220a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8093c>
  5b218d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2194:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b219a:	be 58 01 00 00       	mov    esi,0x158
  5b219f:	48 89 c7             	mov    rdi,rax
  5b21a2:	e8 93 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b21a7:	89 85 94 fe ff ff    	mov    DWORD PTR [rbp-0x16c],eax
  5b21ad:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b21b4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b21ba:	be 02 00 00 00       	mov    esi,0x2
  5b21bf:	48 89 c7             	mov    rdi,rax
  5b21c2:	e8 73 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b21c7:	3b 85 94 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x16c]
  5b21cd:	0f 9e c0             	setle  al
  5b21d0:	84 c0                	test   al,al
  5b21d2:	74 23                	je     5b21f7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80929>
  5b21d4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b21db:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b21e1:	be 02 00 00 00       	mov    esi,0x2
  5b21e6:	48 89 c7             	mov    rdi,rax
  5b21e9:	e8 4c 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b21ee:	83 e8 01             	sub    eax,0x1
  5b21f1:	89 85 94 fe ff ff    	mov    DWORD PTR [rbp-0x16c],eax
  5b21f7:	83 bd 94 fe ff ff 00 	cmp    DWORD PTR [rbp-0x16c],0x0
  5b21fe:	79 0a                	jns    5b220a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8093c>
  5b2200:	c7 85 94 fe ff ff 00 	mov    DWORD PTR [rbp-0x16c],0x0
  5b2207:	00 00 00 
  5b220a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2211:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2217:	be 62 01 00 00       	mov    esi,0x162
  5b221c:	48 89 c7             	mov    rdi,rax
  5b221f:	e8 16 26 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2224:	85 c0                	test   eax,eax
  5b2226:	7e 36                	jle    5b225e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80990>
  5b2228:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b222f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2235:	be 63 01 00 00       	mov    esi,0x163
  5b223a:	48 89 c7             	mov    rdi,rax
  5b223d:	e8 f8 25 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2242:	85 c0                	test   eax,eax
  5b2244:	78 18                	js     5b225e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80990>
  5b2246:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b224d:	8b 80 68 18 00 00    	mov    eax,DWORD PTR [rax+0x1868]
  5b2253:	85 c0                	test   eax,eax
  5b2255:	78 07                	js     5b225e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80990>
  5b2257:	b8 01 00 00 00       	mov    eax,0x1
  5b225c:	eb 05                	jmp    5b2263 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80995>
  5b225e:	b8 00 00 00 00       	mov    eax,0x0
  5b2263:	84 c0                	test   al,al
  5b2265:	0f 84 57 02 00 00    	je     5b24c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80bf4>
  5b226b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2272:	8b 90 68 18 00 00    	mov    edx,DWORD PTR [rax+0x1868]
  5b2278:	48 8b 05 49 c2 8d 01 	mov    rax,QWORD PTR [rip+0x18dc249]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b227f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b2286:	89 d6                	mov    esi,edx
  5b2288:	48 89 c7             	mov    rdi,rax
  5b228b:	e8 9e 91 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b2290:	48 89 85 b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rax
  5b2297:	48 83 bd b8 fe ff ff 	cmp    QWORD PTR [rbp-0x148],0x0
  5b229e:	00 
  5b229f:	74 27                	je     5b22c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x809fa>
  5b22a1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b22a8:	48 89 c7             	mov    rdi,rax
  5b22ab:	e8 1a 7c f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b22b0:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b22b7:	8b 92 94 18 00 00    	mov    edx,DWORD PTR [rdx+0x1894]
  5b22bd:	39 d0                	cmp    eax,edx
  5b22bf:	75 07                	jne    5b22c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x809fa>
  5b22c1:	b8 01 00 00 00       	mov    eax,0x1
  5b22c6:	eb 05                	jmp    5b22cd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x809ff>
  5b22c8:	b8 00 00 00 00       	mov    eax,0x0
  5b22cd:	84 c0                	test   al,al
  5b22cf:	0f 84 ed 01 00 00    	je     5b24c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80bf4>
  5b22d5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b22dc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b22e2:	be 02 00 00 00       	mov    esi,0x2
  5b22e7:	48 89 c7             	mov    rdi,rax
  5b22ea:	e8 4b 25 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b22ef:	89 85 c4 fe ff ff    	mov    DWORD PTR [rbp-0x13c],eax
  5b22f5:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b22fc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2302:	be 02 00 00 00       	mov    esi,0x2
  5b2307:	48 89 c7             	mov    rdi,rax
  5b230a:	e8 2b 25 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b230f:	89 85 c8 fe ff ff    	mov    DWORD PTR [rbp-0x138],eax
  5b2315:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b231c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2322:	be 01 00 00 00       	mov    esi,0x1
  5b2327:	48 89 c7             	mov    rdi,rax
  5b232a:	e8 0b 25 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b232f:	89 85 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],eax
  5b2335:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b233c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2342:	be 62 01 00 00       	mov    esi,0x162
  5b2347:	48 89 c7             	mov    rdi,rax
  5b234a:	e8 eb 24 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b234f:	89 85 98 fe ff ff    	mov    DWORD PTR [rbp-0x168],eax
  5b2355:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5b235b:	3b 85 c4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x13c]
  5b2361:	7e 0c                	jle    5b236f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80aa1>
  5b2363:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5b2369:	89 85 98 fe ff ff    	mov    DWORD PTR [rbp-0x168],eax
  5b236f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2376:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b237c:	be 63 01 00 00       	mov    esi,0x163
  5b2381:	48 89 c7             	mov    rdi,rax
  5b2384:	e8 b1 24 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2389:	89 85 d0 fe ff ff    	mov    DWORD PTR [rbp-0x130],eax
  5b238f:	83 bd d0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x130],0x0
  5b2396:	75 0a                	jne    5b23a2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80ad4>
  5b2398:	c7 85 d0 fe ff ff 64 	mov    DWORD PTR [rbp-0x130],0x64
  5b239f:	00 00 00 
  5b23a2:	8b 85 98 fe ff ff    	mov    eax,DWORD PTR [rbp-0x168]
  5b23a8:	89 c1                	mov    ecx,eax
  5b23aa:	0f af 8d d0 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x130]
  5b23b1:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b23b6:	89 c8                	mov    eax,ecx
  5b23b8:	f7 ea                	imul   edx
  5b23ba:	c1 fa 05             	sar    edx,0x5
  5b23bd:	89 c8                	mov    eax,ecx
  5b23bf:	c1 f8 1f             	sar    eax,0x1f
  5b23c2:	89 d1                	mov    ecx,edx
  5b23c4:	29 c1                	sub    ecx,eax
  5b23c6:	89 c8                	mov    eax,ecx
  5b23c8:	89 85 d4 fe ff ff    	mov    DWORD PTR [rbp-0x12c],eax
  5b23ce:	8b 85 d4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x12c]
  5b23d4:	8b 95 c8 fe ff ff    	mov    edx,DWORD PTR [rbp-0x138]
  5b23da:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b23dd:	3b 85 cc fe ff ff    	cmp    eax,DWORD PTR [rbp-0x134]
  5b23e3:	7e 18                	jle    5b23fd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80b2f>
  5b23e5:	8b 85 c8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x138]
  5b23eb:	8b 95 cc fe ff ff    	mov    edx,DWORD PTR [rbp-0x134]
  5b23f1:	89 d3                	mov    ebx,edx
  5b23f3:	29 c3                	sub    ebx,eax
  5b23f5:	89 d8                	mov    eax,ebx
  5b23f7:	89 85 d4 fe ff ff    	mov    DWORD PTR [rbp-0x12c],eax
  5b23fd:	83 bd d4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x12c],0x0
  5b2404:	0f 8e b8 00 00 00    	jle    5b24c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80bf4>
  5b240a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b2411:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b2418:	8b 85 d4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x12c]
  5b241e:	b9 01 00 00 00       	mov    ecx,0x1
  5b2423:	89 c2                	mov    edx,eax
  5b2425:	be 02 00 00 00       	mov    esi,0x2
  5b242a:	48 89 df             	mov    rdi,rbx
  5b242d:	e8 ae 87 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b2432:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b2439:	48 89 c7             	mov    rdi,rax
  5b243c:	e8 53 d7 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b2441:	48 89 85 d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rax
  5b2448:	48 83 bd d8 fe ff ff 	cmp    QWORD PTR [rbp-0x128],0x0
  5b244f:	00 
  5b2450:	74 70                	je     5b24c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80bf4>
  5b2452:	48 8b 05 6f c0 8d 01 	mov    rax,QWORD PTR [rip+0x18dc06f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b2459:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b2460:	48 85 c0             	test   rax,rax
  5b2463:	74 5d                	je     5b24c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80bf4>
  5b2465:	c6 85 60 fc ff ff 35 	mov    BYTE PTR [rbp-0x3a0],0x35
  5b246c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b2473:	48 89 c7             	mov    rdi,rax
  5b2476:	e8 4f 7a f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b247b:	89 85 61 fc ff ff    	mov    DWORD PTR [rbp-0x39f],eax
  5b2481:	8b 85 d4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x12c]
  5b2487:	89 85 65 fc ff ff    	mov    DWORD PTR [rbp-0x39b],eax
  5b248d:	c6 85 69 fc ff ff 01 	mov    BYTE PTR [rbp-0x397],0x1
  5b2494:	48 8b 05 2d c0 8d 01 	mov    rax,QWORD PTR [rip+0x18dc02d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b249b:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b24a2:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  5b24a9:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  5b24af:	48 8d 9d 60 fc ff ff 	lea    rbx,[rbp-0x3a0]
  5b24b6:	ba 0a 00 00 00       	mov    edx,0xa
  5b24bb:	48 89 de             	mov    rsi,rbx
  5b24be:	89 cf                	mov    edi,ecx
  5b24c0:	ff d0                	call   rax
  5b24c2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b24c9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b24cf:	be 8d 01 00 00       	mov    esi,0x18d
  5b24d4:	48 89 c7             	mov    rdi,rax
  5b24d7:	e8 5e 23 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b24dc:	85 c0                	test   eax,eax
  5b24de:	0f 95 c0             	setne  al
  5b24e1:	84 c0                	test   al,al
  5b24e3:	0f 84 89 01 00 00    	je     5b2672 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80da4>
  5b24e9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b24f0:	48 8d 95 58 fc ff ff 	lea    rdx,[rbp-0x3a8]
  5b24f7:	48 8d 8d 5c fc ff ff 	lea    rcx,[rbp-0x3a4]
  5b24fe:	48 89 ce             	mov    rsi,rcx
  5b2501:	48 89 c7             	mov    rdi,rax
  5b2504:	e8 81 d7 04 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5b2509:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2510:	8b 90 20 0c 00 00    	mov    edx,DWORD PTR [rax+0xc20]
  5b2516:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b251d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b2520:	39 c2                	cmp    edx,eax
  5b2522:	75 2e                	jne    5b2552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80c84>
  5b2524:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b252b:	8b 90 24 0c 00 00    	mov    edx,DWORD PTR [rax+0xc24]
  5b2531:	8b 85 5c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3a4]
  5b2537:	39 c2                	cmp    edx,eax
  5b2539:	75 17                	jne    5b2552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80c84>
  5b253b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2542:	8b 90 28 0c 00 00    	mov    edx,DWORD PTR [rax+0xc28]
  5b2548:	8b 85 58 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3a8]
  5b254e:	39 c2                	cmp    edx,eax
  5b2550:	74 72                	je     5b25c4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80cf6>
  5b2552:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2559:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b255f:	be 01 00 00 00       	mov    esi,0x1
  5b2564:	48 89 c7             	mov    rdi,rax
  5b2567:	e8 ce 22 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b256c:	89 c3                	mov    ebx,eax
  5b256e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2575:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b257b:	be 8d 01 00 00       	mov    esi,0x18d
  5b2580:	48 89 c7             	mov    rdi,rax
  5b2583:	e8 b2 22 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2588:	25 ff ff 00 00       	and    eax,0xffff
  5b258d:	89 d9                	mov    ecx,ebx
  5b258f:	0f af c8             	imul   ecx,eax
  5b2592:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2597:	89 c8                	mov    eax,ecx
  5b2599:	f7 ea                	imul   edx
  5b259b:	c1 fa 05             	sar    edx,0x5
  5b259e:	89 c8                	mov    eax,ecx
  5b25a0:	c1 f8 1f             	sar    eax,0x1f
  5b25a3:	89 d1                	mov    ecx,edx
  5b25a5:	29 c1                	sub    ecx,eax
  5b25a7:	89 c8                	mov    eax,ecx
  5b25a9:	89 85 a0 fe ff ff    	mov    DWORD PTR [rbp-0x160],eax
  5b25af:	83 bd a0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x160],0x0
  5b25b6:	79 7c                	jns    5b2634 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80d66>
  5b25b8:	c7 85 a0 fe ff ff 00 	mov    DWORD PTR [rbp-0x160],0x0
  5b25bf:	00 00 00 
  5b25c2:	eb 71                	jmp    5b2635 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80d67>
  5b25c4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b25cb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b25d1:	be 01 00 00 00       	mov    esi,0x1
  5b25d6:	48 89 c7             	mov    rdi,rax
  5b25d9:	e8 5c 22 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b25de:	89 c3                	mov    ebx,eax
  5b25e0:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b25e7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b25ed:	be 8d 01 00 00       	mov    esi,0x18d
  5b25f2:	48 89 c7             	mov    rdi,rax
  5b25f5:	e8 40 22 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b25fa:	c1 f8 10             	sar    eax,0x10
  5b25fd:	89 d9                	mov    ecx,ebx
  5b25ff:	0f af c8             	imul   ecx,eax
  5b2602:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2607:	89 c8                	mov    eax,ecx
  5b2609:	f7 ea                	imul   edx
  5b260b:	c1 fa 05             	sar    edx,0x5
  5b260e:	89 c8                	mov    eax,ecx
  5b2610:	c1 f8 1f             	sar    eax,0x1f
  5b2613:	89 d1                	mov    ecx,edx
  5b2615:	29 c1                	sub    ecx,eax
  5b2617:	89 c8                	mov    eax,ecx
  5b2619:	89 85 a4 fe ff ff    	mov    DWORD PTR [rbp-0x15c],eax
  5b261f:	83 bd a4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x15c],0x0
  5b2626:	79 0d                	jns    5b2635 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80d67>
  5b2628:	c7 85 a4 fe ff ff 00 	mov    DWORD PTR [rbp-0x15c],0x0
  5b262f:	00 00 00 
  5b2632:	eb 01                	jmp    5b2635 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80d67>
  5b2634:	90                   	nop
  5b2635:	8b 95 5c fc ff ff    	mov    edx,DWORD PTR [rbp-0x3a4]
  5b263b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2642:	89 90 24 0c 00 00    	mov    DWORD PTR [rax+0xc24],edx
  5b2648:	8b 95 58 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3a8]
  5b264e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2655:	89 90 28 0c 00 00    	mov    DWORD PTR [rax+0xc28],edx
  5b265b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2662:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5b2665:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b266c:	89 90 20 0c 00 00    	mov    DWORD PTR [rax+0xc20],edx
  5b2672:	83 bd b4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x24c],0x0
  5b2679:	74 36                	je     5b26b1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80de3>
  5b267b:	48 8b 05 e6 b8 8d 01 	mov    rax,QWORD PTR [rip+0x18db8e6]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b2682:	48 89 c7             	mov    rdi,rax
  5b2685:	e8 00 24 f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b268a:	89 c1                	mov    ecx,eax
  5b268c:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  5b2692:	89 d0                	mov    eax,edx
  5b2694:	01 c0                	add    eax,eax
  5b2696:	01 d0                	add    eax,edx
  5b2698:	89 85 7c fb ff ff    	mov    DWORD PTR [rbp-0x484],eax
  5b269e:	89 ca                	mov    edx,ecx
  5b26a0:	89 d0                	mov    eax,edx
  5b26a2:	c1 fa 1f             	sar    edx,0x1f
  5b26a5:	f7 bd 7c fb ff ff    	idiv   DWORD PTR [rbp-0x484]
  5b26ab:	89 d0                	mov    eax,edx
  5b26ad:	85 c0                	test   eax,eax
  5b26af:	75 07                	jne    5b26b8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80dea>
  5b26b1:	b8 01 00 00 00       	mov    eax,0x1
  5b26b6:	eb 05                	jmp    5b26bd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80def>
  5b26b8:	b8 00 00 00 00       	mov    eax,0x0
  5b26bd:	84 c0                	test   al,al
  5b26bf:	74 7d                	je     5b273e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80e70>
  5b26c1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b26c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b26ce:	be 59 01 00 00       	mov    esi,0x159
  5b26d3:	48 89 c7             	mov    rdi,rax
  5b26d6:	e8 5f 21 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b26db:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  5b26e1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b26e8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b26ee:	be 02 00 00 00       	mov    esi,0x2
  5b26f3:	48 89 c7             	mov    rdi,rax
  5b26f6:	e8 3f 21 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b26fb:	3b 85 9c fe ff ff    	cmp    eax,DWORD PTR [rbp-0x164]
  5b2701:	0f 9e c0             	setle  al
  5b2704:	84 c0                	test   al,al
  5b2706:	74 23                	je     5b272b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80e5d>
  5b2708:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b270f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2715:	be 02 00 00 00       	mov    esi,0x2
  5b271a:	48 89 c7             	mov    rdi,rax
  5b271d:	e8 18 21 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2722:	83 e8 01             	sub    eax,0x1
  5b2725:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  5b272b:	83 bd 9c fe ff ff 00 	cmp    DWORD PTR [rbp-0x164],0x0
  5b2732:	79 0a                	jns    5b273e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80e70>
  5b2734:	c7 85 9c fe ff ff 00 	mov    DWORD PTR [rbp-0x164],0x0
  5b273b:	00 00 00 
  5b273e:	8b 85 90 fe ff ff    	mov    eax,DWORD PTR [rbp-0x170]
  5b2744:	8b 95 8c fe ff ff    	mov    edx,DWORD PTR [rbp-0x174]
  5b274a:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b274d:	03 85 94 fe ff ff    	add    eax,DWORD PTR [rbp-0x16c]
  5b2753:	03 85 98 fe ff ff    	add    eax,DWORD PTR [rbp-0x168]
  5b2759:	03 85 9c fe ff ff    	add    eax,DWORD PTR [rbp-0x164]
  5b275f:	03 85 a0 fe ff ff    	add    eax,DWORD PTR [rbp-0x160]
  5b2765:	03 85 a4 fe ff ff    	add    eax,DWORD PTR [rbp-0x15c]
  5b276b:	89 85 88 fe ff ff    	mov    DWORD PTR [rbp-0x178],eax
  5b2771:	8b 85 88 fe ff ff    	mov    eax,DWORD PTR [rbp-0x178]
  5b2777:	89 85 84 fe ff ff    	mov    DWORD PTR [rbp-0x17c],eax
  5b277d:	c7 85 a8 fe ff ff 00 	mov    DWORD PTR [rbp-0x158],0x0
  5b2784:	00 00 00 
  5b2787:	c7 85 ac fe ff ff 00 	mov    DWORD PTR [rbp-0x154],0x0
  5b278e:	00 00 00 
  5b2791:	c7 85 b0 fe ff ff 00 	mov    DWORD PTR [rbp-0x150],0x0
  5b2798:	00 00 00 
  5b279b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b27a2:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b27a8:	be 07 00 00 00       	mov    esi,0x7
  5b27ad:	48 89 c7             	mov    rdi,rax
  5b27b0:	e8 85 20 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b27b5:	89 c3                	mov    ebx,eax
  5b27b7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b27be:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b27c4:	be 08 00 00 00       	mov    esi,0x8
  5b27c9:	48 89 c7             	mov    rdi,rax
  5b27cc:	e8 69 20 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b27d1:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b27d4:	89 85 ac fe ff ff    	mov    DWORD PTR [rbp-0x154],eax
  5b27da:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b27e1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b27e7:	be 0e 00 00 00       	mov    esi,0xe
  5b27ec:	48 89 c7             	mov    rdi,rax
  5b27ef:	e8 46 20 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b27f4:	89 c3                	mov    ebx,eax
  5b27f6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b27fd:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2803:	be 0b 01 00 00       	mov    esi,0x10b
  5b2808:	48 89 c7             	mov    rdi,rax
  5b280b:	e8 2a 20 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2810:	89 d9                	mov    ecx,ebx
  5b2812:	0f af c8             	imul   ecx,eax
  5b2815:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b281a:	89 c8                	mov    eax,ecx
  5b281c:	f7 ea                	imul   edx
  5b281e:	c1 fa 05             	sar    edx,0x5
  5b2821:	89 c8                	mov    eax,ecx
  5b2823:	c1 f8 1f             	sar    eax,0x1f
  5b2826:	89 d1                	mov    ecx,edx
  5b2828:	29 c1                	sub    ecx,eax
  5b282a:	89 c8                	mov    eax,ecx
  5b282c:	01 85 ac fe ff ff    	add    DWORD PTR [rbp-0x154],eax
  5b2832:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2839:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b283f:	be 12 01 00 00       	mov    esi,0x112
  5b2844:	48 89 c7             	mov    rdi,rax
  5b2847:	e8 ee 1f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b284c:	85 c0                	test   eax,eax
  5b284e:	7e 36                	jle    5b2886 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80fb8>
  5b2850:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2857:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b285d:	be 0e 00 00 00       	mov    esi,0xe
  5b2862:	48 89 c7             	mov    rdi,rax
  5b2865:	e8 d0 1f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b286a:	85 c0                	test   eax,eax
  5b286c:	7e 18                	jle    5b2886 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80fb8>
  5b286e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2875:	8b 80 64 18 00 00    	mov    eax,DWORD PTR [rax+0x1864]
  5b287b:	85 c0                	test   eax,eax
  5b287d:	78 07                	js     5b2886 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80fb8>
  5b287f:	b8 01 00 00 00       	mov    eax,0x1
  5b2884:	eb 05                	jmp    5b288b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x80fbd>
  5b2886:	b8 00 00 00 00       	mov    eax,0x0
  5b288b:	84 c0                	test   al,al
  5b288d:	0f 84 7e 02 00 00    	je     5b2b11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81243>
  5b2893:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b289a:	8b 90 64 18 00 00    	mov    edx,DWORD PTR [rax+0x1864]
  5b28a0:	48 8b 05 21 bc 8d 01 	mov    rax,QWORD PTR [rip+0x18dbc21]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b28a7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b28ae:	89 d6                	mov    esi,edx
  5b28b0:	48 89 c7             	mov    rdi,rax
  5b28b3:	e8 76 8b f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b28b8:	48 89 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rax
  5b28bf:	48 83 bd e0 fe ff ff 	cmp    QWORD PTR [rbp-0x120],0x0
  5b28c6:	00 
  5b28c7:	74 27                	je     5b28f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81022>
  5b28c9:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b28d0:	48 89 c7             	mov    rdi,rax
  5b28d3:	e8 f2 75 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b28d8:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b28df:	8b 92 90 18 00 00    	mov    edx,DWORD PTR [rdx+0x1890]
  5b28e5:	39 d0                	cmp    eax,edx
  5b28e7:	75 07                	jne    5b28f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81022>
  5b28e9:	b8 01 00 00 00       	mov    eax,0x1
  5b28ee:	eb 05                	jmp    5b28f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81027>
  5b28f0:	b8 00 00 00 00       	mov    eax,0x0
  5b28f5:	84 c0                	test   al,al
  5b28f7:	0f 84 14 02 00 00    	je     5b2b11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81243>
  5b28fd:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2904:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b290a:	be 0e 00 00 00       	mov    esi,0xe
  5b290f:	48 89 c7             	mov    rdi,rax
  5b2912:	e8 23 1f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2917:	89 85 e8 fe ff ff    	mov    DWORD PTR [rbp-0x118],eax
  5b291d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2924:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b292a:	be 0f 00 00 00       	mov    esi,0xf
  5b292f:	48 89 c7             	mov    rdi,rax
  5b2932:	e8 03 1f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2937:	89 85 ec fe ff ff    	mov    DWORD PTR [rbp-0x114],eax
  5b293d:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b2944:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b294a:	be 0e 00 00 00       	mov    esi,0xe
  5b294f:	48 89 c7             	mov    rdi,rax
  5b2952:	e8 e3 1e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2957:	89 85 f0 fe ff ff    	mov    DWORD PTR [rbp-0x110],eax
  5b295d:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b2964:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b296a:	be 0f 00 00 00       	mov    esi,0xf
  5b296f:	48 89 c7             	mov    rdi,rax
  5b2972:	e8 c3 1e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2977:	89 85 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],eax
  5b297d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2984:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b298a:	be 12 01 00 00       	mov    esi,0x112
  5b298f:	48 89 c7             	mov    rdi,rax
  5b2992:	e8 a3 1e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2997:	89 c1                	mov    ecx,eax
  5b2999:	0f af 8d e8 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x118]
  5b29a0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b29a5:	89 c8                	mov    eax,ecx
  5b29a7:	f7 ea                	imul   edx
  5b29a9:	c1 fa 05             	sar    edx,0x5
  5b29ac:	89 c8                	mov    eax,ecx
  5b29ae:	c1 f8 1f             	sar    eax,0x1f
  5b29b1:	89 d1                	mov    ecx,edx
  5b29b3:	29 c1                	sub    ecx,eax
  5b29b5:	89 c8                	mov    eax,ecx
  5b29b7:	89 85 b0 fe ff ff    	mov    DWORD PTR [rbp-0x150],eax
  5b29bd:	8b 85 b0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x150]
  5b29c3:	3b 85 ec fe ff ff    	cmp    eax,DWORD PTR [rbp-0x114]
  5b29c9:	7e 0c                	jle    5b29d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81109>
  5b29cb:	8b 85 ec fe ff ff    	mov    eax,DWORD PTR [rbp-0x114]
  5b29d1:	89 85 b0 fe ff ff    	mov    DWORD PTR [rbp-0x150],eax
  5b29d7:	8b 85 b0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x150]
  5b29dd:	6b c0 64             	imul   eax,eax,0x64
  5b29e0:	89 c2                	mov    edx,eax
  5b29e2:	c1 fa 1f             	sar    edx,0x1f
  5b29e5:	f7 bd e8 fe ff ff    	idiv   DWORD PTR [rbp-0x118]
  5b29eb:	89 85 f8 fe ff ff    	mov    DWORD PTR [rbp-0x108],eax
  5b29f1:	8b 85 f0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x110]
  5b29f7:	89 c1                	mov    ecx,eax
  5b29f9:	0f af 8d f8 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x108]
  5b2a00:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2a05:	89 c8                	mov    eax,ecx
  5b2a07:	f7 ea                	imul   edx
  5b2a09:	c1 fa 05             	sar    edx,0x5
  5b2a0c:	89 c8                	mov    eax,ecx
  5b2a0e:	c1 f8 1f             	sar    eax,0x1f
  5b2a11:	89 d1                	mov    ecx,edx
  5b2a13:	29 c1                	sub    ecx,eax
  5b2a15:	89 c8                	mov    eax,ecx
  5b2a17:	89 85 fc fe ff ff    	mov    DWORD PTR [rbp-0x104],eax
  5b2a1d:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  5b2a23:	8b 95 f4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x10c]
  5b2a29:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b2a2c:	3b 85 f0 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x110]
  5b2a32:	7e 18                	jle    5b2a4c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8117e>
  5b2a34:	8b 85 f4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x10c]
  5b2a3a:	8b 95 f0 fe ff ff    	mov    edx,DWORD PTR [rbp-0x110]
  5b2a40:	89 d3                	mov    ebx,edx
  5b2a42:	29 c3                	sub    ebx,eax
  5b2a44:	89 d8                	mov    eax,ebx
  5b2a46:	89 85 fc fe ff ff    	mov    DWORD PTR [rbp-0x104],eax
  5b2a4c:	83 bd fc fe ff ff 00 	cmp    DWORD PTR [rbp-0x104],0x0
  5b2a53:	0f 8e b8 00 00 00    	jle    5b2b11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81243>
  5b2a59:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b2a60:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b2a67:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  5b2a6d:	b9 01 00 00 00       	mov    ecx,0x1
  5b2a72:	89 c2                	mov    edx,eax
  5b2a74:	be 0f 00 00 00       	mov    esi,0xf
  5b2a79:	48 89 df             	mov    rdi,rbx
  5b2a7c:	e8 5f 81 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b2a81:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b2a88:	48 89 c7             	mov    rdi,rax
  5b2a8b:	e8 04 d1 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b2a90:	48 89 85 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rax
  5b2a97:	48 83 bd 00 ff ff ff 	cmp    QWORD PTR [rbp-0x100],0x0
  5b2a9e:	00 
  5b2a9f:	74 70                	je     5b2b11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81243>
  5b2aa1:	48 8b 05 20 ba 8d 01 	mov    rax,QWORD PTR [rip+0x18dba20]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b2aa8:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b2aaf:	48 85 c0             	test   rax,rax
  5b2ab2:	74 5d                	je     5b2b11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81243>
  5b2ab4:	c6 85 40 fc ff ff 36 	mov    BYTE PTR [rbp-0x3c0],0x36
  5b2abb:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  5b2ac2:	48 89 c7             	mov    rdi,rax
  5b2ac5:	e8 00 74 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b2aca:	89 85 41 fc ff ff    	mov    DWORD PTR [rbp-0x3bf],eax
  5b2ad0:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  5b2ad6:	89 85 45 fc ff ff    	mov    DWORD PTR [rbp-0x3bb],eax
  5b2adc:	c6 85 49 fc ff ff 04 	mov    BYTE PTR [rbp-0x3b7],0x4
  5b2ae3:	48 8b 05 de b9 8d 01 	mov    rax,QWORD PTR [rip+0x18db9de]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b2aea:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  5b2af1:	48 8b 95 00 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x100]
  5b2af8:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  5b2afe:	48 8d 9d 40 fc ff ff 	lea    rbx,[rbp-0x3c0]
  5b2b05:	ba 0a 00 00 00       	mov    edx,0xa
  5b2b0a:	48 89 de             	mov    rsi,rbx
  5b2b0d:	89 cf                	mov    edi,ecx
  5b2b0f:	ff d0                	call   rax
  5b2b11:	8b 85 b0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x150]
  5b2b17:	8b 95 ac fe ff ff    	mov    edx,DWORD PTR [rbp-0x154]
  5b2b1d:	8d 04 02             	lea    eax,[rdx+rax*1]
  5b2b20:	89 85 a8 fe ff ff    	mov    DWORD PTR [rbp-0x158],eax
  5b2b26:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2b2d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2b33:	be 09 00 00 00       	mov    esi,0x9
  5b2b38:	48 89 c7             	mov    rdi,rax
  5b2b3b:	e8 fa 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2b40:	89 c3                	mov    ebx,eax
  5b2b42:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2b49:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2b4f:	be 0a 00 00 00       	mov    esi,0xa
  5b2b54:	48 89 c7             	mov    rdi,rax
  5b2b57:	e8 de 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2b5c:	8d 04 03             	lea    eax,[rbx+rax*1]
  5b2b5f:	89 85 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],eax
  5b2b65:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5b2b6c:	0f 8e 60 0f 00 00    	jle    5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b2b72:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2b79:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2b7f:	be 0f 00 00 00       	mov    esi,0xf
  5b2b84:	48 89 c7             	mov    rdi,rax
  5b2b87:	e8 ae 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2b8c:	89 85 08 ff ff ff    	mov    DWORD PTR [rbp-0xf8],eax
  5b2b92:	8b 85 08 ff ff ff    	mov    eax,DWORD PTR [rbp-0xf8]
  5b2b98:	3b 85 a8 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x158]
  5b2b9e:	0f 8e 77 01 00 00    	jle    5b2d1b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8144d>
  5b2ba4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2bab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2bb1:	be b4 00 00 00       	mov    esi,0xb4
  5b2bb6:	48 89 c7             	mov    rdi,rax
  5b2bb9:	e8 7c 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2bbe:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  5b2bc4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2bcb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2bd1:	be b3 00 00 00       	mov    esi,0xb3
  5b2bd6:	48 89 c7             	mov    rdi,rax
  5b2bd9:	e8 5c 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2bde:	89 85 10 ff ff ff    	mov    DWORD PTR [rbp-0xf0],eax
  5b2be4:	83 bd 10 ff ff ff 00 	cmp    DWORD PTR [rbp-0xf0],0x0
  5b2beb:	0f 8e 2a 01 00 00    	jle    5b2d1b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8144d>
  5b2bf1:	83 bd 0c ff ff ff 00 	cmp    DWORD PTR [rbp-0xf4],0x0
  5b2bf8:	0f 8e 1d 01 00 00    	jle    5b2d1b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8144d>
  5b2bfe:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2c05:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2c0b:	be e5 01 00 00       	mov    esi,0x1e5
  5b2c10:	48 89 c7             	mov    rdi,rax
  5b2c13:	e8 22 1c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2c18:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  5b2c1c:	f2 0f 10 0d 8c 0d de 	movsd  xmm1,QWORD PTR [rip+0xde0d8c]        # 13939b0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304b0>
  5b2c23:	00 
  5b2c24:	f2 0f 5e c1          	divsd  xmm0,xmm1
  5b2c28:	f2 0f 10 0d 88 0d de 	movsd  xmm1,QWORD PTR [rip+0xde0d88]        # 13939b8 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x304b8>
  5b2c2f:	00 
  5b2c30:	f2 0f 58 c1          	addsd  xmm0,xmm1
  5b2c34:	66 0f 14 c0          	unpcklpd xmm0,xmm0
  5b2c38:	66 0f 5a c0          	cvtpd2ps xmm0,xmm0
  5b2c3c:	f3 0f 11 85 14 ff ff 	movss  DWORD PTR [rbp-0xec],xmm0
  5b2c43:	ff 
  5b2c44:	0f 57 c0             	xorps  xmm0,xmm0
  5b2c47:	0f 2e 85 14 ff ff ff 	ucomiss xmm0,DWORD PTR [rbp-0xec]
  5b2c4e:	0f 97 c0             	seta   al
  5b2c51:	84 c0                	test   al,al
  5b2c53:	74 0b                	je     5b2c60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81392>
  5b2c55:	b8 00 00 00 00       	mov    eax,0x0
  5b2c5a:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  5b2c60:	f3 0f 2a 85 0c ff ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0xf4]
  5b2c67:	ff 
  5b2c68:	f3 0f 59 85 14 ff ff 	mulss  xmm0,DWORD PTR [rbp-0xec]
  5b2c6f:	ff 
  5b2c70:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5b2c74:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  5b2c7a:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5b2c80:	89 c1                	mov    ecx,eax
  5b2c82:	0f af 8d 0c ff ff ff 	imul   ecx,DWORD PTR [rbp-0xf4]
  5b2c89:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b2c8f:	89 d0                	mov    eax,edx
  5b2c91:	c1 e0 02             	shl    eax,0x2
  5b2c94:	01 d0                	add    eax,edx
  5b2c96:	01 c0                	add    eax,eax
  5b2c98:	89 85 78 fb ff ff    	mov    DWORD PTR [rbp-0x488],eax
  5b2c9e:	89 ca                	mov    edx,ecx
  5b2ca0:	89 d0                	mov    eax,edx
  5b2ca2:	c1 fa 1f             	sar    edx,0x1f
  5b2ca5:	f7 bd 78 fb ff ff    	idiv   DWORD PTR [rbp-0x488]
  5b2cab:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5b2cb1:	8b 85 a8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x158]
  5b2cb7:	8b 95 08 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf8]
  5b2cbd:	89 d1                	mov    ecx,edx
  5b2cbf:	29 c1                	sub    ecx,eax
  5b2cc1:	89 c8                	mov    eax,ecx
  5b2cc3:	3b 85 18 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe8]
  5b2cc9:	7d 18                	jge    5b2ce3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81415>
  5b2ccb:	8b 85 a8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x158]
  5b2cd1:	8b 95 08 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf8]
  5b2cd7:	89 d3                	mov    ebx,edx
  5b2cd9:	29 c3                	sub    ebx,eax
  5b2cdb:	89 d8                	mov    eax,ebx
  5b2cdd:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  5b2ce3:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5b2ce9:	89 c1                	mov    ecx,eax
  5b2ceb:	0f af 8d 10 ff ff ff 	imul   ecx,DWORD PTR [rbp-0xf0]
  5b2cf2:	ba 67 66 66 66       	mov    edx,0x66666667
  5b2cf7:	89 c8                	mov    eax,ecx
  5b2cf9:	f7 ea                	imul   edx
  5b2cfb:	c1 fa 02             	sar    edx,0x2
  5b2cfe:	89 c8                	mov    eax,ecx
  5b2d00:	c1 f8 1f             	sar    eax,0x1f
  5b2d03:	89 d1                	mov    ecx,edx
  5b2d05:	29 c1                	sub    ecx,eax
  5b2d07:	89 c8                	mov    eax,ecx
  5b2d09:	29 85 84 fe ff ff    	sub    DWORD PTR [rbp-0x17c],eax
  5b2d0f:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  5b2d15:	01 85 a8 fe ff ff    	add    DWORD PTR [rbp-0x158],eax
  5b2d1b:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b2d22:	00 
  5b2d23:	0f 84 fa 06 00 00    	je     5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b2d29:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5b2d30:	7e 21                	jle    5b2d53 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81485>
  5b2d32:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b2d39:	48 05 c8 68 00 00    	add    rax,0x68c8
  5b2d3f:	48 89 c7             	mov    rdi,rax
  5b2d42:	e8 3b a2 f7 ff       	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  5b2d47:	48 85 c0             	test   rax,rax
  5b2d4a:	74 07                	je     5b2d53 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81485>
  5b2d4c:	b8 01 00 00 00       	mov    eax,0x1
  5b2d51:	eb 05                	jmp    5b2d58 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8148a>
  5b2d53:	b8 00 00 00 00       	mov    eax,0x0
  5b2d58:	84 c0                	test   al,al
  5b2d5a:	0f 84 60 03 00 00    	je     5b30c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817f2>
  5b2d60:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b2d67:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2d6d:	be 6c 01 00 00       	mov    esi,0x16c
  5b2d72:	48 89 c7             	mov    rdi,rax
  5b2d75:	e8 c0 1a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b2d7a:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  5b2d80:	83 bd 1c ff ff ff 00 	cmp    DWORD PTR [rbp-0xe4],0x0
  5b2d87:	0f 84 33 03 00 00    	je     5b30c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817f2>
  5b2d8d:	c7 85 30 fc ff ff 00 	mov    DWORD PTR [rbp-0x3d0],0x0
  5b2d94:	00 00 00 
  5b2d97:	c7 85 34 fc ff ff 00 	mov    DWORD PTR [rbp-0x3cc],0x0
  5b2d9e:	00 00 00 
  5b2da1:	c7 85 38 fc ff ff 00 	mov    DWORD PTR [rbp-0x3c8],0x0
  5b2da8:	00 00 00 
  5b2dab:	c7 85 20 ff ff ff 00 	mov    DWORD PTR [rbp-0xe0],0x0
  5b2db2:	00 00 00 
  5b2db5:	eb 7b                	jmp    5b2e32 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81564>
  5b2db7:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5b2dbd:	48 98                	cdqe
  5b2dbf:	48 8b 95 a8 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x258]
  5b2dc6:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5b2dcd:	48 89 c6             	mov    rsi,rax
  5b2dd0:	48 89 d7             	mov    rdi,rdx
  5b2dd3:	e8 e4 a1 f7 ff       	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  5b2dd8:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b2ddb:	89 c6                	mov    esi,eax
  5b2ddd:	48 8b 05 3c ab 8d 01 	mov    rax,QWORD PTR [rip+0x18dab3c]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b2de4:	48 89 c7             	mov    rdi,rax
  5b2de7:	e8 82 43 02 00       	call   5d716e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa58a0>
  5b2dec:	0f be c0             	movsx  eax,al
  5b2def:	85 c0                	test   eax,eax
  5b2df1:	74 07                	je     5b2dfa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8152c>
  5b2df3:	83 f8 01             	cmp    eax,0x1
  5b2df6:	74 13                	je     5b2e0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8153d>
  5b2df8:	eb 22                	jmp    5b2e1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8154e>
  5b2dfa:	8b 85 30 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d0]
  5b2e00:	83 c0 01             	add    eax,0x1
  5b2e03:	89 85 30 fc ff ff    	mov    DWORD PTR [rbp-0x3d0],eax
  5b2e09:	eb 20                	jmp    5b2e2b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8155d>
  5b2e0b:	8b 85 34 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3cc]
  5b2e11:	83 c0 01             	add    eax,0x1
  5b2e14:	89 85 34 fc ff ff    	mov    DWORD PTR [rbp-0x3cc],eax
  5b2e1a:	eb 0f                	jmp    5b2e2b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8155d>
  5b2e1c:	8b 85 38 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3c8]
  5b2e22:	83 c0 01             	add    eax,0x1
  5b2e25:	89 85 38 fc ff ff    	mov    DWORD PTR [rbp-0x3c8],eax
  5b2e2b:	83 85 20 ff ff ff 01 	add    DWORD PTR [rbp-0xe0],0x1
  5b2e32:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b2e39:	48 05 c8 68 00 00    	add    rax,0x68c8
  5b2e3f:	48 89 c7             	mov    rdi,rax
  5b2e42:	e8 3b a1 f7 ff       	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  5b2e47:	3b 85 20 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe0]
  5b2e4d:	0f 9f c0             	setg   al
  5b2e50:	84 c0                	test   al,al
  5b2e52:	0f 85 5f ff ff ff    	jne    5b2db7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x814e9>
  5b2e58:	c7 85 24 ff ff ff 02 	mov    DWORD PTR [rbp-0xdc],0x2
  5b2e5f:	00 00 00 
  5b2e62:	8b 85 30 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d0]
  5b2e68:	85 c0                	test   eax,eax
  5b2e6a:	7e 0c                	jle    5b2e78 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x815aa>
  5b2e6c:	c7 85 24 ff ff ff 00 	mov    DWORD PTR [rbp-0xdc],0x0
  5b2e73:	00 00 00 
  5b2e76:	eb 20                	jmp    5b2e98 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x815ca>
  5b2e78:	8b 85 34 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3cc]
  5b2e7e:	85 c0                	test   eax,eax
  5b2e80:	7e 0c                	jle    5b2e8e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x815c0>
  5b2e82:	c7 85 24 ff ff ff 01 	mov    DWORD PTR [rbp-0xdc],0x1
  5b2e89:	00 00 00 
  5b2e8c:	eb 0a                	jmp    5b2e98 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x815ca>
  5b2e8e:	c7 85 24 ff ff ff 02 	mov    DWORD PTR [rbp-0xdc],0x2
  5b2e95:	00 00 00 
  5b2e98:	8b 85 1c ff ff ff    	mov    eax,DWORD PTR [rbp-0xe4]
  5b2e9e:	89 c1                	mov    ecx,eax
  5b2ea0:	0f af 8d 84 fe ff ff 	imul   ecx,DWORD PTR [rbp-0x17c]
  5b2ea7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b2eac:	89 c8                	mov    eax,ecx
  5b2eae:	f7 ea                	imul   edx
  5b2eb0:	c1 fa 05             	sar    edx,0x5
  5b2eb3:	89 c8                	mov    eax,ecx
  5b2eb5:	c1 f8 1f             	sar    eax,0x1f
  5b2eb8:	89 d1                	mov    ecx,edx
  5b2eba:	29 c1                	sub    ecx,eax
  5b2ebc:	89 c8                	mov    eax,ecx
  5b2ebe:	89 85 28 ff ff ff    	mov    DWORD PTR [rbp-0xd8],eax
  5b2ec4:	c7 85 20 ff ff ff 00 	mov    DWORD PTR [rbp-0xe0],0x0
  5b2ecb:	00 00 00 
  5b2ece:	e9 c7 01 00 00       	jmp    5b309a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817cc>
  5b2ed3:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5b2ed9:	48 98                	cdqe
  5b2edb:	48 8b 95 a8 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x258]
  5b2ee2:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5b2ee9:	48 89 c6             	mov    rsi,rax
  5b2eec:	48 89 d7             	mov    rdi,rdx
  5b2eef:	e8 c8 a0 f7 ff       	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  5b2ef4:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5b2ef7:	89 c6                	mov    esi,eax
  5b2ef9:	48 8b 05 20 aa 8d 01 	mov    rax,QWORD PTR [rip+0x18daa20]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  5b2f00:	48 89 c7             	mov    rdi,rax
  5b2f03:	e8 66 42 02 00       	call   5d716e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa58a0>
  5b2f08:	0f be c0             	movsx  eax,al
  5b2f0b:	89 85 2c ff ff ff    	mov    DWORD PTR [rbp-0xd4],eax
  5b2f11:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  5b2f18:	75 09                	jne    5b2f23 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81655>
  5b2f1a:	83 bd 24 ff ff ff 00 	cmp    DWORD PTR [rbp-0xdc],0x0
  5b2f21:	74 39                	je     5b2f5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8168e>
  5b2f23:	83 bd 2c ff ff ff 01 	cmp    DWORD PTR [rbp-0xd4],0x1
  5b2f2a:	75 09                	jne    5b2f35 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81667>
  5b2f2c:	83 bd 24 ff ff ff 01 	cmp    DWORD PTR [rbp-0xdc],0x1
  5b2f33:	74 27                	je     5b2f5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8168e>
  5b2f35:	83 bd 2c ff ff ff 00 	cmp    DWORD PTR [rbp-0xd4],0x0
  5b2f3c:	0f 84 51 01 00 00    	je     5b3093 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817c5>
  5b2f42:	83 bd 2c ff ff ff 01 	cmp    DWORD PTR [rbp-0xd4],0x1
  5b2f49:	0f 84 44 01 00 00    	je     5b3093 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817c5>
  5b2f4f:	83 bd 24 ff ff ff 02 	cmp    DWORD PTR [rbp-0xdc],0x2
  5b2f56:	0f 85 37 01 00 00    	jne    5b3093 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817c5>
  5b2f5c:	8b 85 20 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe0]
  5b2f62:	48 98                	cdqe
  5b2f64:	48 8b 95 a8 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x258]
  5b2f6b:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5b2f72:	48 89 c6             	mov    rsi,rax
  5b2f75:	48 89 d7             	mov    rdi,rdx
  5b2f78:	e8 3f a0 f7 ff       	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  5b2f7d:	8b 10                	mov    edx,DWORD PTR [rax]
  5b2f7f:	48 8b 05 42 b5 8d 01 	mov    rax,QWORD PTR [rip+0x18db542]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b2f86:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b2f8d:	89 d6                	mov    esi,edx
  5b2f8f:	48 89 c7             	mov    rdi,rax
  5b2f92:	e8 97 84 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b2f97:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  5b2f9e:	48 83 bd 30 ff ff ff 	cmp    QWORD PTR [rbp-0xd0],0x0
  5b2fa5:	00 
  5b2fa6:	0f 84 e7 00 00 00    	je     5b3093 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x817c5>
  5b2fac:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5b2fb2:	48 98                	cdqe
  5b2fb4:	8b 84 85 30 fc ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x3d0]
  5b2fbb:	89 85 78 fb ff ff    	mov    DWORD PTR [rbp-0x488],eax
  5b2fc1:	8b 85 28 ff ff ff    	mov    eax,DWORD PTR [rbp-0xd8]
  5b2fc7:	89 c2                	mov    edx,eax
  5b2fc9:	c1 fa 1f             	sar    edx,0x1f
  5b2fcc:	f7 bd 78 fb ff ff    	idiv   DWORD PTR [rbp-0x488]
  5b2fd2:	89 85 38 ff ff ff    	mov    DWORD PTR [rbp-0xc8],eax
  5b2fd8:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b2fde:	89 c2                	mov    edx,eax
  5b2fe0:	f7 da                	neg    edx
  5b2fe2:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5b2fe9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b2fef:	b9 01 00 00 00       	mov    ecx,0x1
  5b2ff4:	be 02 00 00 00       	mov    esi,0x2
  5b2ff9:	48 89 c7             	mov    rdi,rax
  5b2ffc:	e8 df 7b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b3001:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b3007:	29 85 28 ff ff ff    	sub    DWORD PTR [rbp-0xd8],eax
  5b300d:	8b 85 24 ff ff ff    	mov    eax,DWORD PTR [rbp-0xdc]
  5b3013:	48 63 d0             	movsxd rdx,eax
  5b3016:	8b 94 95 30 fc ff ff 	mov    edx,DWORD PTR [rbp+rdx*4-0x3d0]
  5b301d:	83 ea 01             	sub    edx,0x1
  5b3020:	48 98                	cdqe
  5b3022:	89 94 85 30 fc ff ff 	mov    DWORD PTR [rbp+rax*4-0x3d0],edx
  5b3029:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b302f:	29 85 84 fe ff ff    	sub    DWORD PTR [rbp-0x17c],eax
  5b3035:	c6 85 20 fc ff ff 35 	mov    BYTE PTR [rbp-0x3e0],0x35
  5b303c:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5b3043:	48 89 c7             	mov    rdi,rax
  5b3046:	e8 7f 6e f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b304b:	89 85 21 fc ff ff    	mov    DWORD PTR [rbp-0x3df],eax
  5b3051:	8b 85 38 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc8]
  5b3057:	89 85 25 fc ff ff    	mov    DWORD PTR [rbp-0x3db],eax
  5b305d:	c6 85 29 fc ff ff 02 	mov    BYTE PTR [rbp-0x3d7],0x2
  5b3064:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  5b306b:	48 8d 95 20 fc ff ff 	lea    rdx,[rbp-0x3e0]
  5b3072:	41 b8 64 00 00 00    	mov    r8d,0x64
  5b3078:	b9 0a 00 00 00       	mov    ecx,0xa
  5b307d:	48 89 c6             	mov    rsi,rax
  5b3080:	48 8b 05 61 99 8d 01 	mov    rax,QWORD PTR [rip+0x18d9961]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b3087:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b308e:	e8 b7 53 09 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5b3093:	83 85 20 ff ff ff 01 	add    DWORD PTR [rbp-0xe0],0x1
  5b309a:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b30a1:	48 05 c8 68 00 00    	add    rax,0x68c8
  5b30a7:	48 89 c7             	mov    rdi,rax
  5b30aa:	e8 d3 9e f7 ff       	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  5b30af:	3b 85 20 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xe0]
  5b30b5:	0f 9f c0             	setg   al
  5b30b8:	84 c0                	test   al,al
  5b30ba:	0f 85 13 fe ff ff    	jne    5b2ed3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81605>
  5b30c0:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5b30c7:	0f 8e 56 03 00 00    	jle    5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b30cd:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b30d4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b30da:	be 6d 01 00 00       	mov    esi,0x16d
  5b30df:	48 89 c7             	mov    rdi,rax
  5b30e2:	e8 53 17 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b30e7:	89 85 3c ff ff ff    	mov    DWORD PTR [rbp-0xc4],eax
  5b30ed:	83 bd 3c ff ff ff 00 	cmp    DWORD PTR [rbp-0xc4],0x0
  5b30f4:	0f 84 29 03 00 00    	je     5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b30fa:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5b3100:	25 ff ff 00 00       	and    eax,0xffff
  5b3105:	89 85 40 ff ff ff    	mov    DWORD PTR [rbp-0xc0],eax
  5b310b:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5b3111:	89 c1                	mov    ecx,eax
  5b3113:	0f af 8d 40 ff ff ff 	imul   ecx,DWORD PTR [rbp-0xc0]
  5b311a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5b311f:	89 c8                	mov    eax,ecx
  5b3121:	f7 ea                	imul   edx
  5b3123:	c1 fa 05             	sar    edx,0x5
  5b3126:	89 c8                	mov    eax,ecx
  5b3128:	c1 f8 1f             	sar    eax,0x1f
  5b312b:	89 d1                	mov    ecx,edx
  5b312d:	29 c1                	sub    ecx,eax
  5b312f:	89 c8                	mov    eax,ecx
  5b3131:	89 85 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],eax
  5b3137:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  5b313e:	0f 8e df 02 00 00    	jle    5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b3144:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b314b:	48 05 28 5f 00 00    	add    rax,0x5f28
  5b3151:	48 89 c7             	mov    rdi,rax
  5b3154:	e8 ed 83 f8 ff       	call   53b546 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c78>
  5b3159:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  5b3160:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  5b3167:	00 
  5b3168:	0f 84 b5 02 00 00    	je     5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b316e:	8b 85 3c ff ff ff    	mov    eax,DWORD PTR [rbp-0xc4]
  5b3174:	c1 e8 10             	shr    eax,0x10
  5b3177:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5b317d:	c7 85 58 ff ff ff 00 	mov    DWORD PTR [rbp-0xa8],0x0
  5b3184:	00 00 00 
  5b3187:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  5b318e:	00 00 00 
  5b3191:	e9 69 01 00 00       	jmp    5b32ff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a31>
  5b3196:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5b319c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b31a3:	48 63 d2             	movsxd rdx,edx
  5b31a6:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5b31ad:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5b31b2:	66 85 c0             	test   ax,ax
  5b31b5:	7e 39                	jle    5b31f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81922>
  5b31b7:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5b31bd:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b31c4:	48 63 d2             	movsxd rdx,edx
  5b31c7:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5b31ce:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5b31d3:	0f bf d8             	movsx  ebx,ax
  5b31d6:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b31dd:	48 89 c7             	mov    rdi,rax
  5b31e0:	e8 0f 9d f2 ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  5b31e5:	39 c3                	cmp    ebx,eax
  5b31e7:	74 07                	je     5b31f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81922>
  5b31e9:	b8 01 00 00 00       	mov    eax,0x1
  5b31ee:	eb 05                	jmp    5b31f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81927>
  5b31f0:	b8 00 00 00 00       	mov    eax,0x0
  5b31f5:	84 c0                	test   al,al
  5b31f7:	0f 84 fb 00 00 00    	je     5b32f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a2a>
  5b31fd:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5b3203:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  5b320a:	48 63 d2             	movsxd rdx,edx
  5b320d:	48 81 c2 b0 00 00 00 	add    rdx,0xb0
  5b3214:	0f b7 44 50 06       	movzx  eax,WORD PTR [rax+rdx*2+0x6]
  5b3219:	0f bf d0             	movsx  edx,ax
  5b321c:	48 8b 05 a5 b2 8d 01 	mov    rax,QWORD PTR [rip+0x18db2a5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b3223:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5b322a:	89 d6                	mov    esi,edx
  5b322c:	48 89 c7             	mov    rdi,rax
  5b322f:	e8 08 1d f2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5b3234:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5b323b:	48 83 bd 60 ff ff ff 	cmp    QWORD PTR [rbp-0xa0],0x0
  5b3242:	00 
  5b3243:	0f 84 af 00 00 00    	je     5b32f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a2a>
  5b3249:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5b3250:	48 89 c7             	mov    rdi,rax
  5b3253:	e8 fa 01 f3 ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  5b3258:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  5b325f:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  5b3266:	00 
  5b3267:	74 25                	je     5b328e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x819c0>
  5b3269:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b3270:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3276:	be 6d 01 00 00       	mov    esi,0x16d
  5b327b:	48 89 c7             	mov    rdi,rax
  5b327e:	e8 b7 15 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3283:	85 c0                	test   eax,eax
  5b3285:	74 07                	je     5b328e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x819c0>
  5b3287:	b8 01 00 00 00       	mov    eax,0x1
  5b328c:	eb 05                	jmp    5b3293 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x819c5>
  5b328e:	b8 00 00 00 00       	mov    eax,0x0
  5b3293:	84 c0                	test   al,al
  5b3295:	74 61                	je     5b32f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a2a>
  5b3297:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b329e:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  5b32a1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b32a8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5b32ab:	89 c6                	mov    esi,eax
  5b32ad:	48 8b 05 14 b2 8d 01 	mov    rax,QWORD PTR [rip+0x18db214]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b32b4:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b32b8:	e8 e7 6d f1 ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  5b32bd:	89 85 70 ff ff ff    	mov    DWORD PTR [rbp-0x90],eax
  5b32c3:	83 bd 70 ff ff ff 00 	cmp    DWORD PTR [rbp-0x90],0x0
  5b32ca:	78 2c                	js     5b32f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a2a>
  5b32cc:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  5b32d2:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  5b32d8:	7f 1e                	jg     5b32f8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a2a>
  5b32da:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5b32e0:	48 98                	cdqe
  5b32e2:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  5b32e9:	48 89 94 c5 90 fb ff 	mov    QWORD PTR [rbp+rax*8-0x470],rdx
  5b32f0:	ff 
  5b32f1:	83 85 58 ff ff ff 01 	add    DWORD PTR [rbp-0xa8],0x1
  5b32f8:	83 85 5c ff ff ff 01 	add    DWORD PTR [rbp-0xa4],0x1
  5b32ff:	83 bd 5c ff ff ff 07 	cmp    DWORD PTR [rbp-0xa4],0x7
  5b3306:	0f 9e c0             	setle  al
  5b3309:	84 c0                	test   al,al
  5b330b:	0f 85 85 fe ff ff    	jne    5b3196 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x818c8>
  5b3311:	83 bd 58 ff ff ff 00 	cmp    DWORD PTR [rbp-0xa8],0x0
  5b3318:	0f 8e 05 01 00 00    	jle    5b3423 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b55>
  5b331e:	8b 85 44 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbc]
  5b3324:	89 c2                	mov    edx,eax
  5b3326:	c1 fa 1f             	sar    edx,0x1f
  5b3329:	f7 bd 58 ff ff ff    	idiv   DWORD PTR [rbp-0xa8]
  5b332f:	89 85 74 ff ff ff    	mov    DWORD PTR [rbp-0x8c],eax
  5b3335:	83 bd 74 ff ff ff 00 	cmp    DWORD PTR [rbp-0x8c],0x0
  5b333c:	75 0a                	jne    5b3348 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a7a>
  5b333e:	c7 85 74 ff ff ff 01 	mov    DWORD PTR [rbp-0x8c],0x1
  5b3345:	00 00 00 
  5b3348:	c7 85 78 ff ff ff 00 	mov    DWORD PTR [rbp-0x88],0x0
  5b334f:	00 00 00 
  5b3352:	e9 a9 00 00 00       	jmp    5b3400 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81b32>
  5b3357:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  5b335d:	89 c2                	mov    edx,eax
  5b335f:	f7 da                	neg    edx
  5b3361:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b3367:	48 98                	cdqe
  5b3369:	48 8b 84 c5 90 fb ff 	mov    rax,QWORD PTR [rbp+rax*8-0x470]
  5b3370:	ff 
  5b3371:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3377:	b9 01 00 00 00       	mov    ecx,0x1
  5b337c:	be 02 00 00 00       	mov    esi,0x2
  5b3381:	48 89 c7             	mov    rdi,rax
  5b3384:	e8 57 78 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b3389:	c6 85 10 fc ff ff 35 	mov    BYTE PTR [rbp-0x3f0],0x35
  5b3390:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b3396:	48 98                	cdqe
  5b3398:	48 8b 84 c5 90 fb ff 	mov    rax,QWORD PTR [rbp+rax*8-0x470]
  5b339f:	ff 
  5b33a0:	48 89 c7             	mov    rdi,rax
  5b33a3:	e8 22 6b f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b33a8:	89 85 11 fc ff ff    	mov    DWORD PTR [rbp-0x3ef],eax
  5b33ae:	8b 85 74 ff ff ff    	mov    eax,DWORD PTR [rbp-0x8c]
  5b33b4:	89 85 15 fc ff ff    	mov    DWORD PTR [rbp-0x3eb],eax
  5b33ba:	c6 85 19 fc ff ff 00 	mov    BYTE PTR [rbp-0x3e7],0x0
  5b33c1:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b33c7:	48 98                	cdqe
  5b33c9:	48 8b 84 c5 90 fb ff 	mov    rax,QWORD PTR [rbp+rax*8-0x470]
  5b33d0:	ff 
  5b33d1:	48 8d 95 10 fc ff ff 	lea    rdx,[rbp-0x3f0]
  5b33d8:	41 b8 64 00 00 00    	mov    r8d,0x64
  5b33de:	b9 0a 00 00 00       	mov    ecx,0xa
  5b33e3:	48 89 c6             	mov    rsi,rax
  5b33e6:	48 8b 05 fb 95 8d 01 	mov    rax,QWORD PTR [rip+0x18d95fb]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b33ed:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b33f4:	e8 51 50 09 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5b33f9:	83 85 78 ff ff ff 01 	add    DWORD PTR [rbp-0x88],0x1
  5b3400:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  5b3406:	3b 85 58 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xa8]
  5b340c:	0f 9c c0             	setl   al
  5b340f:	84 c0                	test   al,al
  5b3411:	0f 85 40 ff ff ff    	jne    5b3357 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81a89>
  5b3417:	8b 85 44 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbc]
  5b341d:	29 85 84 fe ff ff    	sub    DWORD PTR [rbp-0x17c],eax
  5b3423:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5b342a:	0f 8e a2 06 00 00    	jle    5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b3430:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3437:	8b 95 84 fe ff ff    	mov    edx,DWORD PTR [rbp-0x17c]
  5b343d:	89 90 48 12 00 00    	mov    DWORD PTR [rax+0x1248],edx
  5b3443:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b344a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3450:	be 02 00 00 00       	mov    esi,0x2
  5b3455:	48 89 c7             	mov    rdi,rax
  5b3458:	e8 dd 13 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b345d:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  5b3463:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5b3469:	3b 85 7c ff ff ff    	cmp    eax,DWORD PTR [rbp-0x84]
  5b346f:	7e 0c                	jle    5b347d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81baf>
  5b3471:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  5b3477:	89 85 84 fe ff ff    	mov    DWORD PTR [rbp-0x17c],eax
  5b347d:	83 bd 84 fe ff ff 00 	cmp    DWORD PTR [rbp-0x17c],0x0
  5b3484:	0f 8e 48 06 00 00    	jle    5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b348a:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5b3490:	89 c2                	mov    edx,eax
  5b3492:	f7 da                	neg    edx
  5b3494:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b349b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b34a1:	b9 01 00 00 00       	mov    ecx,0x1
  5b34a6:	be 02 00 00 00       	mov    esi,0x2
  5b34ab:	48 89 c7             	mov    rdi,rax
  5b34ae:	e8 2d 77 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b34b3:	c6 85 00 fc ff ff 35 	mov    BYTE PTR [rbp-0x400],0x35
  5b34ba:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b34c1:	48 89 c7             	mov    rdi,rax
  5b34c4:	e8 01 6a f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b34c9:	89 85 01 fc ff ff    	mov    DWORD PTR [rbp-0x3ff],eax
  5b34cf:	8b 85 84 fe ff ff    	mov    eax,DWORD PTR [rbp-0x17c]
  5b34d5:	89 85 05 fc ff ff    	mov    DWORD PTR [rbp-0x3fb],eax
  5b34db:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b34e2:	48 89 c7             	mov    rdi,rax
  5b34e5:	e8 04 6a f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b34ea:	85 c0                	test   eax,eax
  5b34ec:	74 07                	je     5b34f5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81c27>
  5b34ee:	b8 00 00 00 00       	mov    eax,0x0
  5b34f3:	eb 05                	jmp    5b34fa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81c2c>
  5b34f5:	b8 02 00 00 00       	mov    eax,0x2
  5b34fa:	88 85 09 fc ff ff    	mov    BYTE PTR [rbp-0x3f7],al
  5b3500:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3507:	48 8d 95 00 fc ff ff 	lea    rdx,[rbp-0x400]
  5b350e:	41 b8 64 00 00 00    	mov    r8d,0x64
  5b3514:	b9 0a 00 00 00       	mov    ecx,0xa
  5b3519:	48 89 c6             	mov    rsi,rax
  5b351c:	48 8b 05 c5 94 8d 01 	mov    rax,QWORD PTR [rip+0x18d94c5]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b3523:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b352a:	e8 1b 4f 09 00       	call   64844a <_ZN11KResListSvrD1Ev@@Base+0x1e29a>
  5b352f:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  5b3536:	00 
  5b3537:	83 bd 8c fe ff ff 00 	cmp    DWORD PTR [rbp-0x174],0x0
  5b353e:	0f 8e c0 00 00 00    	jle    5b3604 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81d36>
  5b3544:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b354b:	8b 80 5c 18 00 00    	mov    eax,DWORD PTR [rax+0x185c]
  5b3551:	85 c0                	test   eax,eax
  5b3553:	0f 88 ab 00 00 00    	js     5b3604 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81d36>
  5b3559:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3560:	8b 90 5c 18 00 00    	mov    edx,DWORD PTR [rax+0x185c]
  5b3566:	48 8b 05 5b af 8d 01 	mov    rax,QWORD PTR [rip+0x18daf5b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b356d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b3574:	89 d6                	mov    esi,edx
  5b3576:	48 89 c7             	mov    rdi,rax
  5b3579:	e8 b0 7e f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b357e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b3582:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b3587:	74 24                	je     5b35ad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81cdf>
  5b3589:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b358d:	48 89 c7             	mov    rdi,rax
  5b3590:	e8 35 69 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b3595:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b359c:	8b 92 88 18 00 00    	mov    edx,DWORD PTR [rdx+0x1888]
  5b35a2:	39 d0                	cmp    eax,edx
  5b35a4:	75 07                	jne    5b35ad <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81cdf>
  5b35a6:	b8 01 00 00 00       	mov    eax,0x1
  5b35ab:	eb 05                	jmp    5b35b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81ce4>
  5b35ad:	b8 00 00 00 00       	mov    eax,0x0
  5b35b2:	84 c0                	test   al,al
  5b35b4:	74 4e                	je     5b3604 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81d36>
  5b35b6:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b35bd:	ff 
  5b35be:	f3 0f 2a 85 8c fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x174]
  5b35c5:	ff 
  5b35c6:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b35cd:	ff 
  5b35ce:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b35d2:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b35d6:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b35da:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b35e1:	8b 80 5c 18 00 00    	mov    eax,DWORD PTR [rax+0x185c]
  5b35e7:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b35ee:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b35f5:	b9 00 00 00 00       	mov    ecx,0x0
  5b35fa:	89 c6                	mov    esi,eax
  5b35fc:	48 89 df             	mov    rdi,rbx
  5b35ff:	e8 42 d4 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b3604:	83 bd 90 fe ff ff 00 	cmp    DWORD PTR [rbp-0x170],0x0
  5b360b:	0f 8e c0 00 00 00    	jle    5b36d1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e03>
  5b3611:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3618:	8b 80 50 18 00 00    	mov    eax,DWORD PTR [rax+0x1850]
  5b361e:	85 c0                	test   eax,eax
  5b3620:	0f 88 ab 00 00 00    	js     5b36d1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e03>
  5b3626:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b362d:	8b 90 50 18 00 00    	mov    edx,DWORD PTR [rax+0x1850]
  5b3633:	48 8b 05 8e ae 8d 01 	mov    rax,QWORD PTR [rip+0x18dae8e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b363a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b3641:	89 d6                	mov    esi,edx
  5b3643:	48 89 c7             	mov    rdi,rax
  5b3646:	e8 e3 7d f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b364b:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b364f:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b3654:	74 24                	je     5b367a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81dac>
  5b3656:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b365a:	48 89 c7             	mov    rdi,rax
  5b365d:	e8 68 68 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b3662:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3669:	8b 92 7c 18 00 00    	mov    edx,DWORD PTR [rdx+0x187c]
  5b366f:	39 d0                	cmp    eax,edx
  5b3671:	75 07                	jne    5b367a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81dac>
  5b3673:	b8 01 00 00 00       	mov    eax,0x1
  5b3678:	eb 05                	jmp    5b367f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81db1>
  5b367a:	b8 00 00 00 00       	mov    eax,0x0
  5b367f:	84 c0                	test   al,al
  5b3681:	74 4e                	je     5b36d1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e03>
  5b3683:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b368a:	ff 
  5b368b:	f3 0f 2a 85 90 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x170]
  5b3692:	ff 
  5b3693:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b369a:	ff 
  5b369b:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b369f:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b36a3:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b36a7:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b36ae:	8b 80 50 18 00 00    	mov    eax,DWORD PTR [rax+0x1850]
  5b36b4:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b36bb:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b36c2:	b9 00 00 00 00       	mov    ecx,0x0
  5b36c7:	89 c6                	mov    esi,eax
  5b36c9:	48 89 df             	mov    rdi,rbx
  5b36cc:	e8 75 d3 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b36d1:	83 bd 94 fe ff ff 00 	cmp    DWORD PTR [rbp-0x16c],0x0
  5b36d8:	0f 8e c0 00 00 00    	jle    5b379e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81ed0>
  5b36de:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b36e5:	8b 80 58 18 00 00    	mov    eax,DWORD PTR [rax+0x1858]
  5b36eb:	85 c0                	test   eax,eax
  5b36ed:	0f 88 ab 00 00 00    	js     5b379e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81ed0>
  5b36f3:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b36fa:	8b 90 58 18 00 00    	mov    edx,DWORD PTR [rax+0x1858]
  5b3700:	48 8b 05 c1 ad 8d 01 	mov    rax,QWORD PTR [rip+0x18dadc1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b3707:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b370e:	89 d6                	mov    esi,edx
  5b3710:	48 89 c7             	mov    rdi,rax
  5b3713:	e8 16 7d f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b3718:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b371c:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b3721:	74 24                	je     5b3747 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e79>
  5b3723:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b3727:	48 89 c7             	mov    rdi,rax
  5b372a:	e8 9b 67 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b372f:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3736:	8b 92 84 18 00 00    	mov    edx,DWORD PTR [rdx+0x1884]
  5b373c:	39 d0                	cmp    eax,edx
  5b373e:	75 07                	jne    5b3747 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e79>
  5b3740:	b8 01 00 00 00       	mov    eax,0x1
  5b3745:	eb 05                	jmp    5b374c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81e7e>
  5b3747:	b8 00 00 00 00       	mov    eax,0x0
  5b374c:	84 c0                	test   al,al
  5b374e:	74 4e                	je     5b379e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81ed0>
  5b3750:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b3757:	ff 
  5b3758:	f3 0f 2a 85 94 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x16c]
  5b375f:	ff 
  5b3760:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b3767:	ff 
  5b3768:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b376c:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b3770:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b3774:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b377b:	8b 80 58 18 00 00    	mov    eax,DWORD PTR [rax+0x1858]
  5b3781:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b3788:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b378f:	b9 00 00 00 00       	mov    ecx,0x0
  5b3794:	89 c6                	mov    esi,eax
  5b3796:	48 89 df             	mov    rdi,rbx
  5b3799:	e8 a8 d2 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b379e:	83 bd 98 fe ff ff 00 	cmp    DWORD PTR [rbp-0x168],0x0
  5b37a5:	0f 8e c0 00 00 00    	jle    5b386b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f9d>
  5b37ab:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b37b2:	8b 80 68 18 00 00    	mov    eax,DWORD PTR [rax+0x1868]
  5b37b8:	85 c0                	test   eax,eax
  5b37ba:	0f 88 ab 00 00 00    	js     5b386b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f9d>
  5b37c0:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b37c7:	8b 90 68 18 00 00    	mov    edx,DWORD PTR [rax+0x1868]
  5b37cd:	48 8b 05 f4 ac 8d 01 	mov    rax,QWORD PTR [rip+0x18dacf4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b37d4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b37db:	89 d6                	mov    esi,edx
  5b37dd:	48 89 c7             	mov    rdi,rax
  5b37e0:	e8 49 7c f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b37e5:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b37e9:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b37ee:	74 24                	je     5b3814 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f46>
  5b37f0:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b37f4:	48 89 c7             	mov    rdi,rax
  5b37f7:	e8 ce 66 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b37fc:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3803:	8b 92 94 18 00 00    	mov    edx,DWORD PTR [rdx+0x1894]
  5b3809:	39 d0                	cmp    eax,edx
  5b380b:	75 07                	jne    5b3814 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f46>
  5b380d:	b8 01 00 00 00       	mov    eax,0x1
  5b3812:	eb 05                	jmp    5b3819 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f4b>
  5b3814:	b8 00 00 00 00       	mov    eax,0x0
  5b3819:	84 c0                	test   al,al
  5b381b:	74 4e                	je     5b386b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x81f9d>
  5b381d:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b3824:	ff 
  5b3825:	f3 0f 2a 85 98 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x168]
  5b382c:	ff 
  5b382d:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b3834:	ff 
  5b3835:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b3839:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b383d:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b3841:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3848:	8b 80 68 18 00 00    	mov    eax,DWORD PTR [rax+0x1868]
  5b384e:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b3855:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b385c:	b9 00 00 00 00       	mov    ecx,0x0
  5b3861:	89 c6                	mov    esi,eax
  5b3863:	48 89 df             	mov    rdi,rbx
  5b3866:	e8 db d1 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b386b:	83 bd 9c fe ff ff 00 	cmp    DWORD PTR [rbp-0x164],0x0
  5b3872:	0f 8e c0 00 00 00    	jle    5b3938 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8206a>
  5b3878:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b387f:	8b 80 54 18 00 00    	mov    eax,DWORD PTR [rax+0x1854]
  5b3885:	85 c0                	test   eax,eax
  5b3887:	0f 88 ab 00 00 00    	js     5b3938 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8206a>
  5b388d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3894:	8b 90 54 18 00 00    	mov    edx,DWORD PTR [rax+0x1854]
  5b389a:	48 8b 05 27 ac 8d 01 	mov    rax,QWORD PTR [rip+0x18dac27]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b38a1:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b38a8:	89 d6                	mov    esi,edx
  5b38aa:	48 89 c7             	mov    rdi,rax
  5b38ad:	e8 7c 7b f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b38b2:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b38b6:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b38bb:	74 24                	je     5b38e1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82013>
  5b38bd:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b38c1:	48 89 c7             	mov    rdi,rax
  5b38c4:	e8 01 66 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b38c9:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b38d0:	8b 92 80 18 00 00    	mov    edx,DWORD PTR [rdx+0x1880]
  5b38d6:	39 d0                	cmp    eax,edx
  5b38d8:	75 07                	jne    5b38e1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82013>
  5b38da:	b8 01 00 00 00       	mov    eax,0x1
  5b38df:	eb 05                	jmp    5b38e6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82018>
  5b38e1:	b8 00 00 00 00       	mov    eax,0x0
  5b38e6:	84 c0                	test   al,al
  5b38e8:	74 4e                	je     5b3938 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8206a>
  5b38ea:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b38f1:	ff 
  5b38f2:	f3 0f 2a 85 9c fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x164]
  5b38f9:	ff 
  5b38fa:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b3901:	ff 
  5b3902:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b3906:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b390a:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b390e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3915:	8b 80 54 18 00 00    	mov    eax,DWORD PTR [rax+0x1854]
  5b391b:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b3922:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b3929:	b9 00 00 00 00       	mov    ecx,0x0
  5b392e:	89 c6                	mov    esi,eax
  5b3930:	48 89 df             	mov    rdi,rbx
  5b3933:	e8 0e d1 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b3938:	83 bd a0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x160],0x0
  5b393f:	0f 8e c0 00 00 00    	jle    5b3a05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82137>
  5b3945:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b394c:	8b 80 6c 18 00 00    	mov    eax,DWORD PTR [rax+0x186c]
  5b3952:	85 c0                	test   eax,eax
  5b3954:	0f 88 ab 00 00 00    	js     5b3a05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82137>
  5b395a:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3961:	8b 90 6c 18 00 00    	mov    edx,DWORD PTR [rax+0x186c]
  5b3967:	48 8b 05 5a ab 8d 01 	mov    rax,QWORD PTR [rip+0x18dab5a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b396e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b3975:	89 d6                	mov    esi,edx
  5b3977:	48 89 c7             	mov    rdi,rax
  5b397a:	e8 af 7a f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b397f:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b3983:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b3988:	74 24                	je     5b39ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x820e0>
  5b398a:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b398e:	48 89 c7             	mov    rdi,rax
  5b3991:	e8 34 65 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b3996:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b399d:	8b 92 98 18 00 00    	mov    edx,DWORD PTR [rdx+0x1898]
  5b39a3:	39 d0                	cmp    eax,edx
  5b39a5:	75 07                	jne    5b39ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x820e0>
  5b39a7:	b8 01 00 00 00       	mov    eax,0x1
  5b39ac:	eb 05                	jmp    5b39b3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x820e5>
  5b39ae:	b8 00 00 00 00       	mov    eax,0x0
  5b39b3:	84 c0                	test   al,al
  5b39b5:	74 4e                	je     5b3a05 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82137>
  5b39b7:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b39be:	ff 
  5b39bf:	f3 0f 2a 85 a0 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x160]
  5b39c6:	ff 
  5b39c7:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b39ce:	ff 
  5b39cf:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b39d3:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b39d7:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b39db:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b39e2:	8b 80 6c 18 00 00    	mov    eax,DWORD PTR [rax+0x186c]
  5b39e8:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b39ef:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b39f6:	b9 00 00 00 00       	mov    ecx,0x0
  5b39fb:	89 c6                	mov    esi,eax
  5b39fd:	48 89 df             	mov    rdi,rbx
  5b3a00:	e8 41 d0 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b3a05:	83 bd a4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x15c],0x0
  5b3a0c:	0f 8e c0 00 00 00    	jle    5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b3a12:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3a19:	8b 80 70 18 00 00    	mov    eax,DWORD PTR [rax+0x1870]
  5b3a1f:	85 c0                	test   eax,eax
  5b3a21:	0f 88 ab 00 00 00    	js     5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b3a27:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3a2e:	8b 90 70 18 00 00    	mov    edx,DWORD PTR [rax+0x1870]
  5b3a34:	48 8b 05 8d aa 8d 01 	mov    rax,QWORD PTR [rip+0x18daa8d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b3a3b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b3a42:	89 d6                	mov    esi,edx
  5b3a44:	48 89 c7             	mov    rdi,rax
  5b3a47:	e8 e2 79 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b3a4c:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  5b3a50:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  5b3a55:	74 24                	je     5b3a7b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x821ad>
  5b3a57:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  5b3a5b:	48 89 c7             	mov    rdi,rax
  5b3a5e:	e8 67 64 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b3a63:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3a6a:	8b 92 9c 18 00 00    	mov    edx,DWORD PTR [rdx+0x189c]
  5b3a70:	39 d0                	cmp    eax,edx
  5b3a72:	75 07                	jne    5b3a7b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x821ad>
  5b3a74:	b8 01 00 00 00       	mov    eax,0x1
  5b3a79:	eb 05                	jmp    5b3a80 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x821b2>
  5b3a7b:	b8 00 00 00 00       	mov    eax,0x0
  5b3a80:	84 c0                	test   al,al
  5b3a82:	74 4e                	je     5b3ad2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82204>
  5b3a84:	f3 0f 2a 8d 84 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x17c]
  5b3a8b:	ff 
  5b3a8c:	f3 0f 2a 85 a4 fe ff 	cvtsi2ss xmm0,DWORD PTR [rbp-0x15c]
  5b3a93:	ff 
  5b3a94:	f3 0f 2a 95 88 fe ff 	cvtsi2ss xmm2,DWORD PTR [rbp-0x178]
  5b3a9b:	ff 
  5b3a9c:	f3 0f 5e c2          	divss  xmm0,xmm2
  5b3aa0:	f3 0f 59 c1          	mulss  xmm0,xmm1
  5b3aa4:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5b3aa8:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3aaf:	8b 80 70 18 00 00    	mov    eax,DWORD PTR [rax+0x1870]
  5b3ab5:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  5b3abc:	48 8d 99 40 12 00 00 	lea    rbx,[rcx+0x1240]
  5b3ac3:	b9 00 00 00 00       	mov    ecx,0x0
  5b3ac8:	89 c6                	mov    esi,eax
  5b3aca:	48 89 df             	mov    rdi,rbx
  5b3acd:	e8 74 cf 02 00       	call   5e0a46 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xaf178>
  5b3ad2:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3ad9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3adf:	be 89 00 00 00       	mov    esi,0x89
  5b3ae4:	48 89 c7             	mov    rdi,rax
  5b3ae7:	e8 4e 0d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3aec:	85 c0                	test   eax,eax
  5b3aee:	0f 95 c0             	setne  al
  5b3af1:	84 c0                	test   al,al
  5b3af3:	74 54                	je     5b3b49 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8227b>
  5b3af5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3afc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3b02:	be 02 00 00 00       	mov    esi,0x2
  5b3b07:	48 89 c7             	mov    rdi,rax
  5b3b0a:	e8 2b 0d f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3b0f:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  5b3b12:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3b19:	8b 80 c8 14 00 00    	mov    eax,DWORD PTR [rax+0x14c8]
  5b3b1f:	3b 45 8c             	cmp    eax,DWORD PTR [rbp-0x74]
  5b3b22:	74 25                	je     5b3b49 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8227b>
  5b3b24:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3b2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3b31:	48 89 c7             	mov    rdi,rax
  5b3b34:	e8 43 4c 05 00       	call   60877c <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x91e8>
  5b3b39:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3b40:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  5b3b43:	89 90 c8 14 00 00    	mov    DWORD PTR [rax+0x14c8],edx
  5b3b49:	83 bd a8 fe ff ff 00 	cmp    DWORD PTR [rbp-0x158],0x0
  5b3b50:	7e 5a                	jle    5b3bac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x822de>
  5b3b52:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3b59:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3b5f:	be 0f 00 00 00       	mov    esi,0xf
  5b3b64:	48 89 c7             	mov    rdi,rax
  5b3b67:	e8 ce 0c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3b6c:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  5b3b6f:	8b 85 a8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x158]
  5b3b75:	3b 45 90             	cmp    eax,DWORD PTR [rbp-0x70]
  5b3b78:	7e 09                	jle    5b3b83 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x822b5>
  5b3b7a:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  5b3b7d:	89 85 a8 fe ff ff    	mov    DWORD PTR [rbp-0x158],eax
  5b3b83:	8b 85 a8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x158]
  5b3b89:	89 c2                	mov    edx,eax
  5b3b8b:	f7 da                	neg    edx
  5b3b8d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3b94:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3b9a:	b9 01 00 00 00       	mov    ecx,0x1
  5b3b9f:	be 0f 00 00 00       	mov    esi,0xf
  5b3ba4:	48 89 c7             	mov    rdi,rax
  5b3ba7:	e8 34 70 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b3bac:	83 bd b4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x14c],0x0
  5b3bb3:	7e 5a                	jle    5b3c0f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82341>
  5b3bb5:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3bbc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3bc2:	be 11 00 00 00       	mov    esi,0x11
  5b3bc7:	48 89 c7             	mov    rdi,rax
  5b3bca:	e8 6b 0c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3bcf:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  5b3bd2:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  5b3bd8:	3b 45 94             	cmp    eax,DWORD PTR [rbp-0x6c]
  5b3bdb:	7e 09                	jle    5b3be6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82318>
  5b3bdd:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  5b3be0:	89 85 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],eax
  5b3be6:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  5b3bec:	89 c2                	mov    edx,eax
  5b3bee:	f7 da                	neg    edx
  5b3bf0:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3bf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3bfd:	b9 01 00 00 00       	mov    ecx,0x1
  5b3c02:	be 11 00 00 00       	mov    esi,0x11
  5b3c07:	48 89 c7             	mov    rdi,rax
  5b3c0a:	e8 d1 6f 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b3c0f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3c16:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3c1c:	be 5b 01 00 00       	mov    esi,0x15b
  5b3c21:	48 89 c7             	mov    rdi,rax
  5b3c24:	e8 11 0c f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3c29:	85 c0                	test   eax,eax
  5b3c2b:	74 25                	je     5b3c52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82384>
  5b3c2d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3c34:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3c3a:	be 5c 01 00 00       	mov    esi,0x15c
  5b3c3f:	48 89 c7             	mov    rdi,rax
  5b3c42:	e8 f3 0b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3c47:	85 c0                	test   eax,eax
  5b3c49:	74 07                	je     5b3c52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82384>
  5b3c4b:	b8 01 00 00 00       	mov    eax,0x1
  5b3c50:	eb 05                	jmp    5b3c57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82389>
  5b3c52:	b8 00 00 00 00       	mov    eax,0x0
  5b3c57:	84 c0                	test   al,al
  5b3c59:	0f 84 d2 02 00 00    	je     5b3f31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82663>
  5b3c5f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3c66:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3c6c:	be 5c 01 00 00       	mov    esi,0x15c
  5b3c71:	48 89 c7             	mov    rdi,rax
  5b3c74:	e8 c1 0b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3c79:	c1 e8 10             	shr    eax,0x10
  5b3c7c:	89 c2                	mov    edx,eax
  5b3c7e:	48 8b 05 43 a8 8d 01 	mov    rax,QWORD PTR [rip+0x18da843]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b3c85:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  5b3c8b:	0f af c2             	imul   eax,edx
  5b3c8e:	89 85 fc fb ff ff    	mov    DWORD PTR [rbp-0x404],eax
  5b3c94:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3c9b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3ca1:	be 5c 01 00 00       	mov    esi,0x15c
  5b3ca6:	48 89 c7             	mov    rdi,rax
  5b3ca9:	e8 8c 0b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3cae:	25 ff ff 00 00       	and    eax,0xffff
  5b3cb3:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  5b3cb6:	e8 2d 82 e9 ff       	call   44bee8 <rand@plt>
  5b3cbb:	89 c2                	mov    edx,eax
  5b3cbd:	c1 fa 1f             	sar    edx,0x1f
  5b3cc0:	89 d1                	mov    ecx,edx
  5b3cc2:	31 c1                	xor    ecx,eax
  5b3cc4:	29 d1                	sub    ecx,edx
  5b3cc6:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5b3ccb:	89 c8                	mov    eax,ecx
  5b3ccd:	f7 ea                	imul   edx
  5b3ccf:	c1 fa 06             	sar    edx,0x6
  5b3cd2:	89 c8                	mov    eax,ecx
  5b3cd4:	c1 f8 1f             	sar    eax,0x1f
  5b3cd7:	89 d3                	mov    ebx,edx
  5b3cd9:	29 c3                	sub    ebx,eax
  5b3cdb:	89 d8                	mov    eax,ebx
  5b3cdd:	69 c0 e8 03 00 00    	imul   eax,eax,0x3e8
  5b3ce3:	89 ca                	mov    edx,ecx
  5b3ce5:	29 c2                	sub    edx,eax
  5b3ce7:	89 d0                	mov    eax,edx
  5b3ce9:	3b 45 98             	cmp    eax,DWORD PTR [rbp-0x68]
  5b3cec:	7d 11                	jge    5b3cff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82431>
  5b3cee:	8b 85 fc fb ff ff    	mov    eax,DWORD PTR [rbp-0x404]
  5b3cf4:	85 c0                	test   eax,eax
  5b3cf6:	7e 07                	jle    5b3cff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82431>
  5b3cf8:	b8 01 00 00 00       	mov    eax,0x1
  5b3cfd:	eb 05                	jmp    5b3d04 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82436>
  5b3cff:	b8 00 00 00 00       	mov    eax,0x0
  5b3d04:	84 c0                	test   al,al
  5b3d06:	0f 84 25 02 00 00    	je     5b3f31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82663>
  5b3d0c:	c7 85 e0 fb ff ff 68 	mov    DWORD PTR [rbp-0x420],0x68
  5b3d13:	00 00 00 
  5b3d16:	c7 85 e4 fb ff ff 66 	mov    DWORD PTR [rbp-0x41c],0x66
  5b3d1d:	00 00 00 
  5b3d20:	c7 85 e8 fb ff ff 64 	mov    DWORD PTR [rbp-0x418],0x64
  5b3d27:	00 00 00 
  5b3d2a:	c7 85 ec fb ff ff 67 	mov    DWORD PTR [rbp-0x414],0x67
  5b3d31:	00 00 00 
  5b3d34:	c7 85 f0 fb ff ff 65 	mov    DWORD PTR [rbp-0x410],0x65
  5b3d3b:	00 00 00 
  5b3d3e:	c7 85 f4 fb ff ff 50 	mov    DWORD PTR [rbp-0x40c],0x150
  5b3d45:	01 00 00 
  5b3d48:	c7 45 9c 06 00 00 00 	mov    DWORD PTR [rbp-0x64],0x6
  5b3d4f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3d56:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3d5c:	be 5b 01 00 00       	mov    esi,0x15b
  5b3d61:	48 89 c7             	mov    rdi,rax
  5b3d64:	e8 d1 0a f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b3d69:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  5b3d6c:	e8 77 81 e9 ff       	call   44bee8 <rand@plt>
  5b3d71:	89 c2                	mov    edx,eax
  5b3d73:	c1 fa 1f             	sar    edx,0x1f
  5b3d76:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  5b3d79:	89 55 a4             	mov    DWORD PTR [rbp-0x5c],edx
  5b3d7c:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b3d7f:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  5b3d82:	89 d3                	mov    ebx,edx
  5b3d84:	89 c1                	mov    ecx,eax
  5b3d86:	d3 fb                	sar    ebx,cl
  5b3d88:	89 d8                	mov    eax,ebx
  5b3d8a:	83 e0 01             	and    eax,0x1
  5b3d8d:	84 c0                	test   al,al
  5b3d8f:	75 13                	jne    5b3da4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x824d6>
  5b3d91:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b3d94:	83 c0 01             	add    eax,0x1
  5b3d97:	89 c2                	mov    edx,eax
  5b3d99:	c1 fa 1f             	sar    edx,0x1f
  5b3d9c:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  5b3d9f:	89 55 a4             	mov    DWORD PTR [rbp-0x5c],edx
  5b3da2:	eb d8                	jmp    5b3d7c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x824ae>
  5b3da4:	90                   	nop
  5b3da5:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  5b3dac:	00 
  5b3dad:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3db4:	8b 80 74 18 00 00    	mov    eax,DWORD PTR [rax+0x1874]
  5b3dba:	85 c0                	test   eax,eax
  5b3dbc:	78 65                	js     5b3e23 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82555>
  5b3dbe:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3dc5:	8b 90 74 18 00 00    	mov    edx,DWORD PTR [rax+0x1874]
  5b3dcb:	48 8b 05 f6 a6 8d 01 	mov    rax,QWORD PTR [rip+0x18da6f6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b3dd2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b3dd9:	89 d6                	mov    esi,edx
  5b3ddb:	48 89 c7             	mov    rdi,rax
  5b3dde:	e8 4b 76 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b3de3:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5b3de7:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5b3dec:	74 24                	je     5b3e12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82544>
  5b3dee:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b3df2:	48 89 c7             	mov    rdi,rax
  5b3df5:	e8 d0 60 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b3dfa:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3e01:	8b 92 a0 18 00 00    	mov    edx,DWORD PTR [rdx+0x18a0]
  5b3e07:	39 d0                	cmp    eax,edx
  5b3e09:	74 07                	je     5b3e12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82544>
  5b3e0b:	b8 01 00 00 00       	mov    eax,0x1
  5b3e10:	eb 05                	jmp    5b3e17 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82549>
  5b3e12:	b8 00 00 00 00       	mov    eax,0x0
  5b3e17:	84 c0                	test   al,al
  5b3e19:	74 08                	je     5b3e23 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82555>
  5b3e1b:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  5b3e22:	00 
  5b3e23:	c7 85 dc fb ff ff 00 	mov    DWORD PTR [rbp-0x424],0x0
  5b3e2a:	00 00 00 
  5b3e2d:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b3e30:	48 98                	cdqe
  5b3e32:	8b 84 85 e0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  5b3e39:	48 8b 75 a8          	mov    rsi,QWORD PTR [rbp-0x58]
  5b3e3d:	48 8d 9d fc fb ff ff 	lea    rbx,[rbp-0x404]
  5b3e44:	48 8d 8d dc fb ff ff 	lea    rcx,[rbp-0x424]
  5b3e4b:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b3e52:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b3e59:	00 
  5b3e5a:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  5b3e61:	00 
  5b3e62:	49 89 f1             	mov    r9,rsi
  5b3e65:	49 89 d8             	mov    r8,rbx
  5b3e68:	89 c6                	mov    esi,eax
  5b3e6a:	48 8b 05 77 8b 8d 01 	mov    rax,QWORD PTR [rip+0x18d8b77]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b3e71:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5b3e75:	e8 a8 d0 15 00       	call   710f22 <_ZN8KBuySellD1Ev@@Base+0x14bd8>
  5b3e7a:	85 c0                	test   eax,eax
  5b3e7c:	0f 95 c0             	setne  al
  5b3e7f:	84 c0                	test   al,al
  5b3e81:	0f 84 aa 00 00 00    	je     5b3f31 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82663>
  5b3e87:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  5b3e8a:	48 98                	cdqe
  5b3e8c:	8b 84 85 e0 fb ff ff 	mov    eax,DWORD PTR [rbp+rax*4-0x420]
  5b3e93:	66 89 85 d0 fb ff ff 	mov    WORD PTR [rbp-0x430],ax
  5b3e9a:	8b 85 dc fb ff ff    	mov    eax,DWORD PTR [rbp-0x424]
  5b3ea0:	89 85 d4 fb ff ff    	mov    DWORD PTR [rbp-0x42c],eax
  5b3ea6:	8b 9d fc fb ff ff    	mov    ebx,DWORD PTR [rbp-0x404]
  5b3eac:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3eb3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3eb9:	be 54 01 00 00       	mov    esi,0x154
  5b3ebe:	48 89 c7             	mov    rdi,rax
  5b3ec1:	e8 16 a8 05 00       	call   60e6dc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf148>
  5b3ec6:	05 00 00 01 00       	add    eax,0x10000
  5b3ecb:	89 c2                	mov    edx,eax
  5b3ecd:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3ed4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5b3ed7:	48 8d 8d d0 fb ff ff 	lea    rcx,[rbp-0x430]
  5b3ede:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5b3ee5:	00 
  5b3ee6:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  5b3eed:	00 
  5b3eee:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  5b3ef5:	00 
  5b3ef6:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5b3efd:	00 
  5b3efe:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b3f05:	00 
  5b3f06:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5b3f0d:	00 
  5b3f0e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5b3f11:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b3f17:	49 89 c8             	mov    r8,rcx
  5b3f1a:	b9 01 00 00 00       	mov    ecx,0x1
  5b3f1f:	89 c6                	mov    esi,eax
  5b3f21:	48 8b 05 c0 8a 8d 01 	mov    rax,QWORD PTR [rip+0x18d8ac0]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b3f28:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5b3f2c:	e8 73 b4 15 00       	call   70f3a4 <_ZN8KBuySellD1Ev@@Base+0x1305a>
  5b3f31:	48 8b 05 30 a0 8d 01 	mov    rax,QWORD PTR [rip+0x18da030]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b3f38:	48 89 c7             	mov    rdi,rax
  5b3f3b:	e8 4a 0b f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b3f40:	89 c1                	mov    ecx,eax
  5b3f42:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  5b3f47:	89 c8                	mov    eax,ecx
  5b3f49:	f7 ea                	imul   edx
  5b3f4b:	c1 fa 03             	sar    edx,0x3
  5b3f4e:	89 c8                	mov    eax,ecx
  5b3f50:	c1 f8 1f             	sar    eax,0x1f
  5b3f53:	29 c2                	sub    edx,eax
  5b3f55:	89 d0                	mov    eax,edx
  5b3f57:	c1 e0 03             	shl    eax,0x3
  5b3f5a:	01 d0                	add    eax,edx
  5b3f5c:	c1 e0 02             	shl    eax,0x2
  5b3f5f:	89 ca                	mov    edx,ecx
  5b3f61:	29 c2                	sub    edx,eax
  5b3f63:	85 d2                	test   edx,edx
  5b3f65:	0f 94 c0             	sete   al
  5b3f68:	84 c0                	test   al,al
  5b3f6a:	0f 84 63 01 00 00    	je     5b40d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82805>
  5b3f70:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3f77:	be 08 00 00 00       	mov    esi,0x8
  5b3f7c:	48 89 c7             	mov    rdi,rax
  5b3f7f:	e8 5e 09 f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b3f84:	85 c0                	test   eax,eax
  5b3f86:	0f 95 c0             	setne  al
  5b3f89:	84 c0                	test   al,al
  5b3f8b:	74 26                	je     5b3fb3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x826e5>
  5b3f8d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3f94:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3f9a:	b9 01 00 00 00       	mov    ecx,0x1
  5b3f9f:	ba 01 00 00 00       	mov    edx,0x1
  5b3fa4:	be 11 00 00 00       	mov    esi,0x11
  5b3fa9:	48 89 c7             	mov    rdi,rax
  5b3fac:	e8 2f 6c 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b3fb1:	eb 5e                	jmp    5b4011 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82743>
  5b3fb3:	48 8b 05 ae 9f 8d 01 	mov    rax,QWORD PTR [rip+0x18d9fae]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b3fba:	48 89 c7             	mov    rdi,rax
  5b3fbd:	e8 c8 0a f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b3fc2:	89 c1                	mov    ecx,eax
  5b3fc4:	ba f7 12 da 4b       	mov    edx,0x4bda12f7
  5b3fc9:	89 c8                	mov    eax,ecx
  5b3fcb:	f7 ea                	imul   edx
  5b3fcd:	c1 fa 05             	sar    edx,0x5
  5b3fd0:	89 c8                	mov    eax,ecx
  5b3fd2:	c1 f8 1f             	sar    eax,0x1f
  5b3fd5:	89 d3                	mov    ebx,edx
  5b3fd7:	29 c3                	sub    ebx,eax
  5b3fd9:	89 d8                	mov    eax,ebx
  5b3fdb:	6b c0 6c             	imul   eax,eax,0x6c
  5b3fde:	89 ca                	mov    edx,ecx
  5b3fe0:	29 c2                	sub    edx,eax
  5b3fe2:	89 d0                	mov    eax,edx
  5b3fe4:	85 c0                	test   eax,eax
  5b3fe6:	0f 94 c0             	sete   al
  5b3fe9:	84 c0                	test   al,al
  5b3feb:	74 24                	je     5b4011 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82743>
  5b3fed:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b3ff4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b3ffa:	b9 01 00 00 00       	mov    ecx,0x1
  5b3fff:	ba 01 00 00 00       	mov    edx,0x1
  5b4004:	be 11 00 00 00       	mov    esi,0x11
  5b4009:	48 89 c7             	mov    rdi,rax
  5b400c:	e8 cf 6b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b4011:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b4018:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b401e:	be 11 00 00 00       	mov    esi,0x11
  5b4023:	48 89 c7             	mov    rdi,rax
  5b4026:	e8 0f 08 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b402b:	89 c3                	mov    ebx,eax
  5b402d:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b4034:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b403a:	be 10 00 00 00       	mov    esi,0x10
  5b403f:	48 89 c7             	mov    rdi,rax
  5b4042:	e8 f3 07 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b4047:	39 c3                	cmp    ebx,eax
  5b4049:	0f 9f c0             	setg   al
  5b404c:	84 c0                	test   al,al
  5b404e:	74 3e                	je     5b408e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x827c0>
  5b4050:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b4057:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b405d:	be 10 00 00 00       	mov    esi,0x10
  5b4062:	48 89 c7             	mov    rdi,rax
  5b4065:	e8 d0 07 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b406a:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b4071:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b4078:	b9 00 00 00 00       	mov    ecx,0x0
  5b407d:	89 c2                	mov    edx,eax
  5b407f:	be 11 00 00 00       	mov    esi,0x11
  5b4084:	48 89 df             	mov    rdi,rbx
  5b4087:	e8 54 6b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b408c:	eb 45                	jmp    5b40d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82805>
  5b408e:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b4095:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b409b:	be 11 00 00 00       	mov    esi,0x11
  5b40a0:	48 89 c7             	mov    rdi,rax
  5b40a3:	e8 92 07 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b40a8:	c1 e8 1f             	shr    eax,0x1f
  5b40ab:	84 c0                	test   al,al
  5b40ad:	74 24                	je     5b40d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82805>
  5b40af:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b40b6:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b40bc:	b9 00 00 00 00       	mov    ecx,0x0
  5b40c1:	ba 01 00 00 00       	mov    edx,0x1
  5b40c6:	be 11 00 00 00       	mov    esi,0x11
  5b40cb:	48 89 c7             	mov    rdi,rax
  5b40ce:	e8 0d 6b 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5b40d3:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b40da:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b40e0:	be 40 00 00 00       	mov    esi,0x40
  5b40e5:	48 89 c7             	mov    rdi,rax
  5b40e8:	e8 4d 07 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b40ed:	85 c0                	test   eax,eax
  5b40ef:	0f 9f c0             	setg   al
  5b40f2:	84 c0                	test   al,al
  5b40f4:	0f 84 aa 01 00 00    	je     5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b40fa:	48 8b 05 67 9e 8d 01 	mov    rax,QWORD PTR [rip+0x18d9e67]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b4101:	48 89 c7             	mov    rdi,rax
  5b4104:	e8 81 09 f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b4109:	89 c3                	mov    ebx,eax
  5b410b:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b4112:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b4118:	be 40 00 00 00       	mov    esi,0x40
  5b411d:	48 89 c7             	mov    rdi,rax
  5b4120:	e8 15 07 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b4125:	89 c2                	mov    edx,eax
  5b4127:	89 d0                	mov    eax,edx
  5b4129:	c1 e0 03             	shl    eax,0x3
  5b412c:	01 d0                	add    eax,edx
  5b412e:	01 c0                	add    eax,eax
  5b4130:	89 85 7c fb ff ff    	mov    DWORD PTR [rbp-0x484],eax
  5b4136:	89 da                	mov    edx,ebx
  5b4138:	89 d0                	mov    eax,edx
  5b413a:	c1 fa 1f             	sar    edx,0x1f
  5b413d:	f7 bd 7c fb ff ff    	idiv   DWORD PTR [rbp-0x484]
  5b4143:	89 d0                	mov    eax,edx
  5b4145:	85 c0                	test   eax,eax
  5b4147:	0f 94 c0             	sete   al
  5b414a:	84 c0                	test   al,al
  5b414c:	0f 84 52 01 00 00    	je     5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b4152:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b4159:	00 
  5b415a:	0f 84 44 01 00 00    	je     5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b4160:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b4167:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b416d:	be 02 00 00 00       	mov    esi,0x2
  5b4172:	48 89 c7             	mov    rdi,rax
  5b4175:	e8 02 58 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b417a:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  5b417d:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  5b4181:	0f 8e 1d 01 00 00    	jle    5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b4187:	48 8b 05 3a a3 8d 01 	mov    rax,QWORD PTR [rip+0x18da33a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b418e:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b4195:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5b4198:	89 d6                	mov    esi,edx
  5b419a:	48 89 c7             	mov    rdi,rax
  5b419d:	e8 de fc f3 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b41a2:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5b41a6:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5b41ab:	0f 84 f3 00 00 00    	je     5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b41b1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b41b5:	0f b7 90 96 00 00 00 	movzx  edx,WORD PTR [rax+0x96]
  5b41bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b41c0:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b41c7:	66 39 c2             	cmp    dx,ax
  5b41ca:	0f 8d d4 00 00 00    	jge    5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b41d0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b41d4:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b41db:	66 85 c0             	test   ax,ax
  5b41de:	0f 8e c0 00 00 00    	jle    5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b41e4:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  5b41eb:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b41f2:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b41f8:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5b41fb:	41 89 d0             	mov    r8d,edx
  5b41fe:	b9 02 00 00 00       	mov    ecx,0x2
  5b4203:	ba 02 00 00 00       	mov    edx,0x2
  5b4208:	be 02 00 00 00       	mov    esi,0x2
  5b420d:	48 89 c7             	mov    rdi,rax
  5b4210:	e8 05 4e 1b 00       	call   76901a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39446>
  5b4215:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5b4218:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b421f:	48 89 c7             	mov    rdi,rax
  5b4222:	e8 6d b9 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b4227:	48 8d 88 a8 03 00 00 	lea    rcx,[rax+0x3a8]
  5b422e:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5b4231:	ba 01 00 00 00       	mov    edx,0x1
  5b4236:	89 c6                	mov    esi,eax
  5b4238:	48 89 cf             	mov    rdi,rcx
  5b423b:	e8 4c 58 1b 00       	call   769a8c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39eb8>
  5b4240:	85 c0                	test   eax,eax
  5b4242:	0f 95 c0             	setne  al
  5b4245:	84 c0                	test   al,al
  5b4247:	74 5b                	je     5b42a4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x829d6>
  5b4249:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b424d:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b4254:	83 c0 01             	add    eax,0x1
  5b4257:	89 c2                	mov    edx,eax
  5b4259:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b425d:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b4264:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b4268:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b426f:	0f bf d8             	movsx  ebx,ax
  5b4272:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5b4276:	48 89 c7             	mov    rdi,rax
  5b4279:	e8 4c 5c f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b427e:	89 c2                	mov    edx,eax
  5b4280:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b4287:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b428d:	89 d9                	mov    ecx,ebx
  5b428f:	89 c6                	mov    esi,eax
  5b4291:	48 8b 05 50 87 8d 01 	mov    rax,QWORD PTR [rip+0x18d8750]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b4298:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b429f:	e8 8e 9e 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b42a4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b42ab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b42b1:	be 41 00 00 00       	mov    esi,0x41
  5b42b6:	48 89 c7             	mov    rdi,rax
  5b42b9:	e8 7c 05 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b42be:	85 c0                	test   eax,eax
  5b42c0:	0f 9f c0             	setg   al
  5b42c3:	84 c0                	test   al,al
  5b42c5:	0f 84 aa 01 00 00    	je     5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b42cb:	48 8b 05 96 9c 8d 01 	mov    rax,QWORD PTR [rip+0x18d9c96]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5b42d2:	48 89 c7             	mov    rdi,rax
  5b42d5:	e8 b0 07 f2 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5b42da:	89 c3                	mov    ebx,eax
  5b42dc:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b42e3:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b42e9:	be 41 00 00 00       	mov    esi,0x41
  5b42ee:	48 89 c7             	mov    rdi,rax
  5b42f1:	e8 44 05 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b42f6:	89 c2                	mov    edx,eax
  5b42f8:	89 d0                	mov    eax,edx
  5b42fa:	c1 e0 03             	shl    eax,0x3
  5b42fd:	01 d0                	add    eax,edx
  5b42ff:	01 c0                	add    eax,eax
  5b4301:	89 85 7c fb ff ff    	mov    DWORD PTR [rbp-0x484],eax
  5b4307:	89 da                	mov    edx,ebx
  5b4309:	89 d0                	mov    eax,edx
  5b430b:	c1 fa 1f             	sar    edx,0x1f
  5b430e:	f7 bd 7c fb ff ff    	idiv   DWORD PTR [rbp-0x484]
  5b4314:	89 d0                	mov    eax,edx
  5b4316:	85 c0                	test   eax,eax
  5b4318:	0f 94 c0             	sete   al
  5b431b:	84 c0                	test   al,al
  5b431d:	0f 84 52 01 00 00    	je     5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b4323:	48 83 bd a8 fd ff ff 	cmp    QWORD PTR [rbp-0x258],0x0
  5b432a:	00 
  5b432b:	0f 84 44 01 00 00    	je     5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b4331:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b4338:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b433e:	be 01 00 00 00       	mov    esi,0x1
  5b4343:	48 89 c7             	mov    rdi,rax
  5b4346:	e8 31 56 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5b434b:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5b434e:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5b4352:	0f 8e 1d 01 00 00    	jle    5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b4358:	48 8b 05 69 a1 8d 01 	mov    rax,QWORD PTR [rip+0x18da169]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b435f:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5b4366:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  5b4369:	89 d6                	mov    esi,edx
  5b436b:	48 89 c7             	mov    rdi,rax
  5b436e:	e8 0d fb f3 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  5b4373:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5b4377:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5b437c:	0f 84 f3 00 00 00    	je     5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b4382:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b4386:	0f b7 90 96 00 00 00 	movzx  edx,WORD PTR [rax+0x96]
  5b438d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b4391:	0f b7 80 8a 00 00 00 	movzx  eax,WORD PTR [rax+0x8a]
  5b4398:	66 39 c2             	cmp    dx,ax
  5b439b:	0f 8d d4 00 00 00    	jge    5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b43a1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b43a5:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b43ac:	66 85 c0             	test   ax,ax
  5b43af:	0f 8e c0 00 00 00    	jle    5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b43b5:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  5b43bc:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b43c3:	48 05 a8 03 00 00    	add    rax,0x3a8
  5b43c9:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5b43cc:	41 89 d0             	mov    r8d,edx
  5b43cf:	b9 02 00 00 00       	mov    ecx,0x2
  5b43d4:	ba 02 00 00 00       	mov    edx,0x2
  5b43d9:	be 02 00 00 00       	mov    esi,0x2
  5b43de:	48 89 c7             	mov    rdi,rax
  5b43e1:	e8 34 4c 1b 00       	call   76901a <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39446>
  5b43e6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5b43e9:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b43f0:	48 89 c7             	mov    rdi,rax
  5b43f3:	e8 9c b7 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b43f8:	48 8d 88 a8 03 00 00 	lea    rcx,[rax+0x3a8]
  5b43ff:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5b4402:	ba 01 00 00 00       	mov    edx,0x1
  5b4407:	89 c6                	mov    esi,eax
  5b4409:	48 89 cf             	mov    rdi,rcx
  5b440c:	e8 7b 56 1b 00       	call   769a8c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39eb8>
  5b4411:	85 c0                	test   eax,eax
  5b4413:	0f 95 c0             	setne  al
  5b4416:	84 c0                	test   al,al
  5b4418:	74 5b                	je     5b4475 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x82ba7>
  5b441a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b441e:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b4425:	83 c0 01             	add    eax,0x1
  5b4428:	89 c2                	mov    edx,eax
  5b442a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b442e:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  5b4435:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b4439:	0f b7 80 96 00 00 00 	movzx  eax,WORD PTR [rax+0x96]
  5b4440:	0f bf d8             	movsx  ebx,ax
  5b4443:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b4447:	48 89 c7             	mov    rdi,rax
  5b444a:	e8 7b 5a f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b444f:	89 c2                	mov    edx,eax
  5b4451:	48 8b 85 a8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x258]
  5b4458:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5b445e:	89 d9                	mov    ecx,ebx
  5b4460:	89 c6                	mov    esi,eax
  5b4462:	48 8b 05 7f 85 8d 01 	mov    rax,QWORD PTR [rip+0x18d857f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b4469:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5b4470:	e8 bd 9c 09 00       	call   64e132 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3612>
  5b4475:	48 81 c4 b8 04 00 00 	add    rsp,0x4b8
  5b447c:	5b                   	pop    rbx
  5b447d:	41 5c                	pop    r12
  5b447f:	41 5d                	pop    r13
  5b4481:	c9                   	leave
  5b4482:	c3                   	ret
