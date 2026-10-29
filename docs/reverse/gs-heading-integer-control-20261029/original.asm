
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>:
  516d81:	55                   	push   rbp
  516d82:	48 89 e5             	mov    rbp,rsp
  516d85:	53                   	push   rbx
  516d86:	48 83 ec 38          	sub    rsp,0x38
  516d8a:	89 7d cc             	mov    DWORD PTR [rbp-0x34],edi
  516d8d:	89 75 c8             	mov    DWORD PTR [rbp-0x38],esi
  516d90:	89 55 c4             	mov    DWORD PTR [rbp-0x3c],edx
  516d93:	89 4d c0             	mov    DWORD PTR [rbp-0x40],ecx
  516d96:	c7 45 d4 ff ff ff ff 	mov    DWORD PTR [rbp-0x2c],0xffffffff
  516d9d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516da0:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  516da3:	75 12                	jne    516db7 <_ZN15KPlayerEventManD1Ev@@Base+0x6d61>
  516da5:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  516da8:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  516dab:	75 0a                	jne    516db7 <_ZN15KPlayerEventManD1Ev@@Base+0x6d61>
  516dad:	b8 ff ff ff ff       	mov    eax,0xffffffff
  516db2:	e9 1d 01 00 00       	jmp    516ed4 <_ZN15KPlayerEventManD1Ev@@Base+0x6e7e>
  516db7:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  516dba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  516dbd:	8b 5d c8             	mov    ebx,DWORD PTR [rbp-0x38]
  516dc0:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516dc3:	89 de                	mov    esi,ebx
  516dc5:	89 c7                	mov    edi,eax
  516dc7:	e8 4c f3 fe ff       	call   506118 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x12d72>
  516dcc:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  516dcf:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  516dd3:	75 0a                	jne    516ddf <_ZN15KPlayerEventManD1Ev@@Base+0x6d89>
  516dd5:	b8 ff ff ff ff       	mov    eax,0xffffffff
  516dda:	e9 f5 00 00 00       	jmp    516ed4 <_ZN15KPlayerEventManD1Ev@@Base+0x6e7e>
  516ddf:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  516de2:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  516de5:	89 d1                	mov    ecx,edx
  516de7:	29 c1                	sub    ecx,eax
  516de9:	89 c8                	mov    eax,ecx
  516deb:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  516dee:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  516df1:	c1 e0 0a             	shl    eax,0xa
  516df4:	89 c2                	mov    edx,eax
  516df6:	c1 fa 1f             	sar    edx,0x1f
  516df9:	f7 7d d8             	idiv   DWORD PTR [rbp-0x28]
  516dfc:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  516dff:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  516e06:	eb 28                	jmp    516e30 <_ZN15KPlayerEventManD1Ev@@Base+0x6dda>
  516e08:	48 8b 05 a1 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973aa1]        # 1e8a8b0 <g_nSin@@Base-0xa510>
  516e0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e12:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  516e15:	48 63 d2             	movsxd rdx,edx
  516e18:	48 c1 e2 02          	shl    rdx,0x2
  516e1c:	48 01 d0             	add    rax,rdx
  516e1f:	8b 00                	mov    eax,DWORD PTR [rax]
  516e21:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  516e24:	7c 17                	jl     516e3d <_ZN15KPlayerEventManD1Ev@@Base+0x6de7>
  516e26:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  516e29:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  516e2c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  516e30:	83 7d ec 1f          	cmp    DWORD PTR [rbp-0x14],0x1f
  516e34:	0f 9e c0             	setle  al
  516e37:	84 c0                	test   al,al
  516e39:	75 cd                	jne    516e08 <_ZN15KPlayerEventManD1Ev@@Base+0x6db2>
  516e3b:	eb 01                	jmp    516e3e <_ZN15KPlayerEventManD1Ev@@Base+0x6de8>
  516e3d:	90                   	nop
  516e3e:	48 8b 05 6b 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a6b]        # 1e8a8b0 <g_nSin@@Base-0xa510>
  516e45:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e48:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e4b:	48 63 d2             	movsxd rdx,edx
  516e4e:	48 c1 e2 02          	shl    rdx,0x2
  516e52:	48 01 d0             	add    rax,rdx
  516e55:	8b 00                	mov    eax,DWORD PTR [rax]
  516e57:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  516e5a:	74 54                	je     516eb0 <_ZN15KPlayerEventManD1Ev@@Base+0x6e5a>
  516e5c:	48 8b 05 4d 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a4d]        # 1e8a8b0 <g_nSin@@Base-0xa510>
  516e63:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e66:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e69:	48 63 d2             	movsxd rdx,edx
  516e6c:	48 c1 e2 02          	shl    rdx,0x2
  516e70:	48 01 d0             	add    rax,rdx
  516e73:	8b 00                	mov    eax,DWORD PTR [rax]
  516e75:	2b 45 e0             	sub    eax,DWORD PTR [rbp-0x20]
  516e78:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  516e7b:	48 8b 05 2e 3a 97 01 	mov    rax,QWORD PTR [rip+0x1973a2e]        # 1e8a8b0 <g_nSin@@Base-0xa510>
  516e82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  516e85:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  516e88:	48 63 d2             	movsxd rdx,edx
  516e8b:	48 83 c2 01          	add    rdx,0x1
  516e8f:	48 c1 e2 02          	shl    rdx,0x2
  516e93:	48 01 d0             	add    rax,rdx
  516e96:	8b 00                	mov    eax,DWORD PTR [rax]
  516e98:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  516e9b:	89 d1                	mov    ecx,edx
  516e9d:	29 c1                	sub    ecx,eax
  516e9f:	89 c8                	mov    eax,ecx
  516ea1:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  516ea4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  516ea7:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  516eaa:	7e 04                	jle    516eb0 <_ZN15KPlayerEventManD1Ev@@Base+0x6e5a>
  516eac:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  516eb0:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  516eb3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  516eb6:	89 d1                	mov    ecx,edx
  516eb8:	29 c1                	sub    ecx,eax
  516eba:	89 c8                	mov    eax,ecx
  516ebc:	85 c0                	test   eax,eax
  516ebe:	78 11                	js     516ed1 <_ZN15KPlayerEventManD1Ev@@Base+0x6e7b>
  516ec0:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  516ec4:	74 0b                	je     516ed1 <_ZN15KPlayerEventManD1Ev@@Base+0x6e7b>
  516ec6:	b8 40 00 00 00       	mov    eax,0x40
  516ecb:	2b 45 d4             	sub    eax,DWORD PTR [rbp-0x2c]
  516ece:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  516ed1:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  516ed4:	48 83 c4 38          	add    rsp,0x38
  516ed8:	5b                   	pop    rbx
  516ed9:	c9                   	leave
  516eda:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>:
  516edb:	55                   	push   rbp
  516edc:	48 89 e5             	mov    rbp,rsp
  516edf:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  516ee2:	89 75 e8             	mov    DWORD PTR [rbp-0x18],esi
  516ee5:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
  516eec:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  516ef0:	7f 05                	jg     516ef7 <_ZN15KPlayerEventManD1Ev@@Base+0x6ea1>
  516ef2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  516ef5:	eb 10                	jmp    516f07 <_ZN15KPlayerEventManD1Ev@@Base+0x6eb1>
  516ef7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  516efa:	0f af 45 ec          	imul   eax,DWORD PTR [rbp-0x14]
  516efe:	c1 f8 06             	sar    eax,0x6
  516f01:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  516f04:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  516f07:	c9                   	leave
  516f08:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000506118 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x12d72>:
  506118:	55                   	push   rbp
  506119:	48 89 e5             	mov    rbp,rsp
  50611c:	53                   	push   rbx
  50611d:	48 83 ec 18          	sub    rsp,0x18
  506121:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  506124:	89 75 e8             	mov    DWORD PTR [rbp-0x18],esi
  506127:	89 55 e4             	mov    DWORD PTR [rbp-0x1c],edx
  50612a:	89 4d e0             	mov    DWORD PTR [rbp-0x20],ecx
  50612d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  506130:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  506133:	89 d1                	mov    ecx,edx
  506135:	29 c1                	sub    ecx,eax
  506137:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  50613a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  50613d:	89 d3                	mov    ebx,edx
  50613f:	29 c3                	sub    ebx,eax
  506141:	89 d8                	mov    eax,ebx
  506143:	89 ca                	mov    edx,ecx
  506145:	0f af d0             	imul   edx,eax
  506148:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  50614b:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  50614e:	89 cb                	mov    ebx,ecx
  506150:	29 c3                	sub    ebx,eax
  506152:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  506155:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  506158:	89 ce                	mov    esi,ecx
  50615a:	29 c6                	sub    esi,eax
  50615c:	89 f0                	mov    eax,esi
  50615e:	0f af c3             	imul   eax,ebx
  506161:	8d 04 02             	lea    eax,[rdx+rax*1]
  506164:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  506168:	0f 14 c0             	unpcklps xmm0,xmm0
  50616b:	0f 5a c0             	cvtps2pd xmm0,xmm0
  50616e:	e8 c5 53 f4 ff       	call   44b538 <sqrt@plt>
  506173:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  506177:	48 83 c4 18          	add    rsp,0x18
  50617b:	5b                   	pop    rbx
  50617c:	c9                   	leave
  50617d:	c3                   	ret

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005abc88 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7a3ba>:
  5abc88:	e8 7d 57 09 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5abc8d:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  5abc93:	83 bd 5c ff ff ff 00 	cmp    DWORD PTR [rbp-0xa4],0x0
  5abc9a:	0f 84 11 0d 00 00    	je     5ac9b1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b0e3>
  5abca0:	48 8b 05 21 28 8e 01 	mov    rax,QWORD PTR [rip+0x18e2821]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5abca7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5abcae:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  5abcb4:	89 d6                	mov    esi,edx
  5abcb6:	48 89 c7             	mov    rdi,rax
  5abcb9:	e8 70 f7 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5abcbe:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  5abcc5:	48 83 bd 60 ff ff ff 	cmp    QWORD PTR [rbp-0xa0],0x0
  5abccc:	00 
  5abccd:	0f 84 e1 0c 00 00    	je     5ac9b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b0e6>
  5abcd3:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5abcda:	48 8d 8d c8 fe ff ff 	lea    rcx,[rbp-0x138]
  5abce1:	48 8d 95 cc fe ff ff 	lea    rdx,[rbp-0x134]
  5abce8:	49 89 c8             	mov    r8,rcx
  5abceb:	48 89 d1             	mov    rcx,rdx
  5abcee:	ba 00 40 00 00       	mov    edx,0x4000
  5abcf3:	be 00 40 00 00       	mov    esi,0x4000
  5abcf8:	48 89 c7             	mov    rdi,rax
  5abcfb:	e8 12 40 05 00       	call   5ffd12 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x77e>
  5abd00:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd07:	48 8d 8d c0 fe ff ff 	lea    rcx,[rbp-0x140]
  5abd0e:	48 8d 95 c4 fe ff ff 	lea    rdx,[rbp-0x13c]
  5abd15:	49 89 c8             	mov    r8,rcx
  5abd18:	48 89 d1             	mov    rcx,rdx
  5abd1b:	ba 00 40 00 00       	mov    edx,0x4000
  5abd20:	be 00 40 00 00       	mov    esi,0x4000
  5abd25:	48 89 c7             	mov    rdi,rax
  5abd28:	e8 e5 3f 05 00       	call   5ffd12 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x77e>
  5abd2d:	8b 8d c8 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x138]
  5abd33:	8b 95 cc fe ff ff    	mov    edx,DWORD PTR [rbp-0x134]
  5abd39:	8b 9d c0 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x140]
  5abd3f:	8b 85 c4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x13c]
  5abd45:	89 de                	mov    esi,ebx
  5abd47:	89 c7                	mov    edi,eax
  5abd49:	e8 33 b0 f6 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5abd4e:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  5abd54:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  5abd5a:	be 40 00 00 00       	mov    esi,0x40
  5abd5f:	89 c7                	mov    edi,eax
  5abd61:	e8 75 b1 f6 ff       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5abd66:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  5abd6c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd73:	48 89 c7             	mov    rdi,rax
  5abd76:	e8 1b 48 05 00       	call   600596 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1002>
  5abd7b:	3b 85 54 ff ff ff    	cmp    eax,DWORD PTR [rbp-0xac]
  5abd81:	0f 95 c0             	setne  al
  5abd84:	84 c0                	test   al,al
  5abd86:	0f 84 2b 0c 00 00    	je     5ac9b7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b0e9>
  5abd8c:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  5abd93:	8b 95 54 ff ff ff    	mov    edx,DWORD PTR [rbp-0xac]
  5abd99:	89 d6                	mov    esi,edx
  5abd9b:	48 89 c7             	mov    rdi,rax
  5abd9e:	e8 0b 48 05 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5abda3:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdaa:	00 00 00 
  5abdad:	e9 3c 0c 00 00       	jmp    5ac9ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b120>
  5abdb2:	c7 85 18 ff ff ff 00 	mov    DWORD PTR [rbp-0xe8],0x0
  5abdb9:	00 00 00 
  5abdbc:	e9 2d 0c 00 00       	jmp    5ac9ee <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b120>
  5abdc1:	c7 85 18 ff ff ff 01 	mov    DWORD PTR [rbp-0xe8],0x1
  5abdc8:	00 00 00 

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000600596 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x1002>:
  600596:	55                   	push   rbp
  600597:	48 89 e5             	mov    rbp,rsp
  60059a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  60059e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6005a2:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  6005a9:	0f be c0             	movsx  eax,al
  6005ac:	c9                   	leave
  6005ad:	c3                   	ret
  6005ae:	55                   	push   rbp
  6005af:	48 89 e5             	mov    rbp,rsp
  6005b2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6005b6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6005b9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6005bc:	89 c2                	mov    edx,eax
  6005be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6005c2:	88 90 94 00 00 00    	mov    BYTE PTR [rax+0x94],dl
  6005c8:	c9                   	leave
  6005c9:	c3                   	ret
