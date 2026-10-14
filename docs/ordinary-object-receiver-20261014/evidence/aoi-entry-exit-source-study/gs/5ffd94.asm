
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ffd94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x800>:
  5ffd94:	55                                              	push   rbp
  5ffd95:	48 89 e5                                        	mov    rbp,rsp
  5ffd98:	53                                              	push   rbx
  5ffd99:	48 83 ec 78                                     	sub    rsp,0x78
  5ffd9d:	48 89 7d a8                                     	mov    QWORD PTR [rbp-0x58],rdi
  5ffda1:	89 75 a4                                        	mov    DWORD PTR [rbp-0x5c],esi
  5ffda4:	89 55 a0                                        	mov    DWORD PTR [rbp-0x60],edx
  5ffda7:	89 4d 9c                                        	mov    DWORD PTR [rbp-0x64],ecx
  5ffdaa:	83 7d a4 00                                     	cmp    DWORD PTR [rbp-0x5c],0x0
  5ffdae:	7f 0a                                           	jg     5ffdba <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x826>
  5ffdb0:	b8 00 00 00 00                                  	mov    eax,0x0
  5ffdb5:	e9 d4 07 00 00                                  	jmp    60058e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xffa>
  5ffdba:	83 7d a4 1f                                     	cmp    DWORD PTR [rbp-0x5c],0x1f
  5ffdbe:	7e 07                                           	jle    5ffdc7 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x833>
  5ffdc0:	c7 45 a4 1f 00 00 00                            	mov    DWORD PTR [rbp-0x5c],0x1f
  5ffdc7:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffdcb:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  5ffdce:	85 c0                                           	test   eax,eax
  5ffdd0:	79 0a                                           	jns    5ffddc <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x848>
  5ffdd2:	b8 00 00 00 00                                  	mov    eax,0x0
  5ffdd7:	e9 b2 07 00 00                                  	jmp    60058e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xffa>
  5ffddc:	48 8d 4d b8                                     	lea    rcx,[rbp-0x48]
  5ffde0:	48 8d 55 bc                                     	lea    rdx,[rbp-0x44]
  5ffde4:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffde8:	49 89 c8                                        	mov    r8,rcx
  5ffdeb:	48 89 d1                                        	mov    rcx,rdx
  5ffdee:	ba 00 00 00 00                                  	mov    edx,0x0
  5ffdf3:	be 00 00 00 00                                  	mov    esi,0x0
  5ffdf8:	48 89 c7                                        	mov    rdi,rax
  5ffdfb:	e8 12 ff ff ff                                  	call   5ffd12 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x77e>
  5ffe00:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  5ffe03:	89 c2                                           	mov    edx,eax
  5ffe05:	c1 e2 0a                                        	shl    edx,0xa
  5ffe08:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffe0c:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  5ffe12:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  5ffe15:	89 45 bc                                        	mov    DWORD PTR [rbp-0x44],eax
  5ffe18:	8b 45 b8                                        	mov    eax,DWORD PTR [rbp-0x48]
  5ffe1b:	89 c2                                           	mov    edx,eax
  5ffe1d:	c1 e2 0a                                        	shl    edx,0xa
  5ffe20:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffe24:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  5ffe2a:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  5ffe2d:	89 45 b8                                        	mov    DWORD PTR [rbp-0x48],eax
  5ffe30:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffe34:	8b 50 0c                                        	mov    edx,DWORD PTR [rax+0xc]
  5ffe37:	48 8b 05 8a e6 88 01                            	mov    rax,QWORD PTR [rip+0x188e68a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ffe3e:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ffe45:	89 d6                                           	mov    esi,edx
  5ffe47:	48 89 c7                                        	mov    rdi,rax
  5ffe4a:	e8 df b5 eb ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5ffe4f:	48 89 45 c0                                     	mov    QWORD PTR [rbp-0x40],rax
  5ffe53:	c7 45 cc 00 00 00 00                            	mov    DWORD PTR [rbp-0x34],0x0
  5ffe5a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffe5e:	0f b6 80 94 00 00 00                            	movzx  eax,BYTE PTR [rax+0x94]
  5ffe65:	0f be c0                                        	movsx  eax,al
  5ffe68:	89 45 b4                                        	mov    DWORD PTR [rbp-0x4c],eax
  5ffe6b:	8b 4d b4                                        	mov    ecx,DWORD PTR [rbp-0x4c]
  5ffe6e:	8b 55 b8                                        	mov    edx,DWORD PTR [rbp-0x48]
  5ffe71:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  5ffe74:	48 8b 5d a8                                     	mov    rbx,QWORD PTR [rbp-0x58]
  5ffe78:	48 8d bb 18 01 00 00                            	lea    rdi,[rbx+0x118]
  5ffe7f:	44 8b 45 9c                                     	mov    r8d,DWORD PTR [rbp-0x64]
  5ffe83:	8b 75 a0                                        	mov    esi,DWORD PTR [rbp-0x60]
  5ffe86:	48 8d 5d b4                                     	lea    rbx,[rbp-0x4c]
  5ffe8a:	48 89 5c 24 08                                  	mov    QWORD PTR [rsp+0x8],rbx
  5ffe8f:	8b 5d a4                                        	mov    ebx,DWORD PTR [rbp-0x5c]
  5ffe92:	89 1c 24                                        	mov    DWORD PTR [rsp],ebx
  5ffe95:	45 89 c1                                        	mov    r9d,r8d
  5ffe98:	41 89 f0                                        	mov    r8d,esi
  5ffe9b:	89 c6                                           	mov    esi,eax
  5ffe9d:	e8 02 a0 fe ff                                  	call   5e9ea4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb85d6>
  5ffea2:	89 45 d0                                        	mov    DWORD PTR [rbp-0x30],eax
  5ffea5:	8b 55 b4                                        	mov    edx,DWORD PTR [rbp-0x4c]
  5ffea8:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffeac:	89 d6                                           	mov    esi,edx
  5ffeae:	48 89 c7                                        	mov    rdi,rax
  5ffeb1:	e8 f8 06 00 00                                  	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5ffeb6:	83 7d d0 01                                     	cmp    DWORD PTR [rbp-0x30],0x1
  5ffeba:	0f 85 b8 00 00 00                               	jne    5fff78 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x9e4>
  5ffec0:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  5ffec3:	be 40 00 00 00                                  	mov    esi,0x40
  5ffec8:	89 c7                                           	mov    edi,eax
  5ffeca:	e8 af 79 fd ff                                  	call   5d787e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5fb0>
  5ffecf:	0f af 45 a4                                     	imul   eax,DWORD PTR [rbp-0x5c]
  5ffed3:	89 45 bc                                        	mov    DWORD PTR [rbp-0x44],eax
  5ffed6:	8b 45 b4                                        	mov    eax,DWORD PTR [rbp-0x4c]
  5ffed9:	be 40 00 00 00                                  	mov    esi,0x40
  5ffede:	89 c7                                           	mov    edi,eax
  5ffee0:	e8 6f 79 fd ff                                  	call   5d7854 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5f86>
  5ffee5:	0f af 45 a4                                     	imul   eax,DWORD PTR [rbp-0x5c]
  5ffee9:	89 45 b8                                        	mov    DWORD PTR [rbp-0x48],eax
  5ffeec:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffef0:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  5ffef3:	89 45 d4                                        	mov    DWORD PTR [rbp-0x2c],eax
  5ffef6:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffefa:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  5fff00:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  5fff03:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff07:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  5fff0d:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  5fff10:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff14:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  5fff1a:	89 45 e0                                        	mov    DWORD PTR [rbp-0x20],eax
  5fff1d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff21:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  5fff27:	89 45 e4                                        	mov    DWORD PTR [rbp-0x1c],eax
  5fff2a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff2e:	8b 90 8c 00 00 00                               	mov    edx,DWORD PTR [rax+0x8c]
  5fff34:	8b 45 bc                                        	mov    eax,DWORD PTR [rbp-0x44]
  5fff37:	01 c2                                           	add    edx,eax
  5fff39:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff3d:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  5fff43:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff47:	8b 90 90 00 00 00                               	mov    edx,DWORD PTR [rax+0x90]
  5fff4d:	8b 45 b8                                        	mov    eax,DWORD PTR [rbp-0x48]
  5fff50:	01 c2                                           	add    edx,eax
  5fff52:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff56:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  5fff5c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5fff60:	be 00 04 00 00                                  	mov    esi,0x400
  5fff65:	48 89 c7                                        	mov    rdi,rax
  5fff68:	e8 51 6f fd ff                                  	call   5d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>
  5fff6d:	85 c0                                           	test   eax,eax
  5fff6f:	0f 94 c0                                        	sete   al
  5fff72:	84 c0                                           	test   al,al
  5fff74:	75 0c                                           	jne    5fff82 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x9ee>
  5fff76:	eb 7a                                           	jmp    5ffff2 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa5e>
  5fff78:	b8 00 00 00 00                                  	mov    eax,0x0
  5fff7d:	e9 0c 06 00 00                                  	jmp    60058e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xffa>
  5fff82:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  5fff86:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  5fff8c:	83 f8 04                                        	cmp    eax,0x4
  5fff8f:	75 07                                           	jne    5fff98 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa04>
  5fff91:	b8 02 00 00 00                                  	mov    eax,0x2
  5fff96:	eb 05                                           	jmp    5fff9d <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa09>
  5fff98:	b8 00 00 00 00                                  	mov    eax,0x0
  5fff9d:	48 8b 55 a8                                     	mov    rdx,QWORD PTR [rbp-0x58]
  5fffa1:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  5fffa7:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  5fffab:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  5fffb1:	48 8b 0d b0 df 88 01                            	mov    rcx,QWORD PTR [rip+0x188dfb0]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5fffb8:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  5fffbb:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  5fffbf:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  5fffc2:	48 63 c9                                        	movsxd rcx,ecx
  5fffc5:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  5fffcc:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  5fffd0:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  5fffd4:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  5fffd8:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  5fffdb:	48 63 c9                                        	movsxd rcx,ecx
  5fffde:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  5fffe5:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  5fffe9:	89 c1                                           	mov    ecx,eax
  5fffeb:	89 de                                           	mov    esi,ebx
  5fffed:	e8 9a 04 0d 00                                  	call   6d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>
  5ffff2:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  5ffff6:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  5ffffc:	85 c0                                           	test   eax,eax
  5ffffe:	79 33                                           	jns    600033 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xa9f>
  600000:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600004:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  60000a:	8d 50 ff                                        	lea    edx,[rax-0x1]
  60000d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600011:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  600017:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60001b:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  600021:	8d 90 00 80 00 00                               	lea    edx,[rax+0x8000]
  600027:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60002b:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  600031:	eb 42                                           	jmp    600075 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xae1>
  600033:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600037:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  60003d:	3d 00 80 00 00                                  	cmp    eax,0x8000
  600042:	7e 31                                           	jle    600075 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xae1>
  600044:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600048:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  60004e:	8d 50 01                                        	lea    edx,[rax+0x1]
  600051:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600055:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  60005b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60005f:	8b 80 8c 00 00 00                               	mov    eax,DWORD PTR [rax+0x8c]
  600065:	8d 90 00 80 ff ff                               	lea    edx,[rax-0x8000]
  60006b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60006f:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  600075:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600079:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  60007f:	85 c0                                           	test   eax,eax
  600081:	79 33                                           	jns    6000b6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb22>
  600083:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600087:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  60008d:	8d 50 ff                                        	lea    edx,[rax-0x1]
  600090:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600094:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  60009a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60009e:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  6000a4:	8d 90 00 80 00 00                               	lea    edx,[rax+0x8000]
  6000aa:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000ae:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  6000b4:	eb 42                                           	jmp    6000f8 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64>
  6000b6:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000ba:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  6000c0:	3d 00 80 00 00                                  	cmp    eax,0x8000
  6000c5:	7e 31                                           	jle    6000f8 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64>
  6000c7:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000cb:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  6000d1:	8d 50 01                                        	lea    edx,[rax+0x1]
  6000d4:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000d8:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  6000de:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000e2:	8b 80 90 00 00 00                               	mov    eax,DWORD PTR [rax+0x90]
  6000e8:	8d 90 00 80 ff ff                               	lea    edx,[rax-0x8000]
  6000ee:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000f2:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  6000f8:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6000fc:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  600102:	85 c0                                           	test   eax,eax
  600104:	79 5c                                           	jns    600162 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xbce>
  600106:	48 8b 05 5b de 88 01                            	mov    rax,QWORD PTR [rip+0x188de5b]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  60010d:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  600110:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600114:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  600117:	48 98                                           	cdqe
  600119:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  600120:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  600124:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  600128:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60012c:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  60012f:	48 98                                           	cdqe
  600131:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  600138:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  60013c:	8b 90 30 01 00 00                               	mov    edx,DWORD PTR [rax+0x130]
  600142:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600146:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  600149:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60014d:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  600153:	8d 50 10                                        	lea    edx,[rax+0x10]
  600156:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60015a:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  600160:	eb 69                                           	jmp    6001cb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc37>
  600162:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600166:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  60016c:	83 f8 0f                                        	cmp    eax,0xf
  60016f:	7e 5a                                           	jle    6001cb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xc37>
  600171:	48 8b 05 f0 dd 88 01                            	mov    rax,QWORD PTR [rip+0x188ddf0]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  600178:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  60017b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60017f:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  600182:	48 98                                           	cdqe
  600184:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  60018b:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  60018f:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  600193:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600197:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  60019a:	48 98                                           	cdqe
  60019c:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6001a3:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6001a7:	8b 90 40 01 00 00                               	mov    edx,DWORD PTR [rax+0x140]
  6001ad:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001b1:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  6001b4:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001b8:	8b 80 80 00 00 00                               	mov    eax,DWORD PTR [rax+0x80]
  6001be:	8d 50 f0                                        	lea    edx,[rax-0x10]
  6001c1:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001c5:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  6001cb:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001cf:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  6001d2:	85 c0                                           	test   eax,eax
  6001d4:	0f 88 6c 01 00 00                               	js     600346 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xdb2>
  6001da:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001de:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  6001e4:	85 c0                                           	test   eax,eax
  6001e6:	79 5c                                           	jns    600244 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xcb0>
  6001e8:	48 8b 05 79 dd 88 01                            	mov    rax,QWORD PTR [rip+0x188dd79]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6001ef:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6001f2:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6001f6:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  6001f9:	48 98                                           	cdqe
  6001fb:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  600202:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  600206:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  60020a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60020e:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  600211:	48 98                                           	cdqe
  600213:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  60021a:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  60021e:	8b 90 38 01 00 00                               	mov    edx,DWORD PTR [rax+0x138]
  600224:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600228:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  60022b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60022f:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  600235:	8d 50 20                                        	lea    edx,[rax+0x20]
  600238:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60023c:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  600242:	eb 69                                           	jmp    6002ad <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd19>
  600244:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600248:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  60024e:	83 f8 1f                                        	cmp    eax,0x1f
  600251:	7e 5a                                           	jle    6002ad <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd19>
  600253:	48 8b 05 0e dd 88 01                            	mov    rax,QWORD PTR [rip+0x188dd0e]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  60025a:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  60025d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600261:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  600264:	48 98                                           	cdqe
  600266:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  60026d:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  600271:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  600275:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600279:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  60027c:	48 98                                           	cdqe
  60027e:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  600285:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  600289:	8b 90 28 01 00 00                               	mov    edx,DWORD PTR [rax+0x128]
  60028f:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600293:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  600296:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60029a:	8b 80 84 00 00 00                               	mov    eax,DWORD PTR [rax+0x84]
  6002a0:	8d 50 e0                                        	lea    edx,[rax-0x20]
  6002a3:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6002a7:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  6002ad:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6002b1:	be 00 04 00 00                                  	mov    esi,0x400
  6002b6:	48 89 c7                                        	mov    rdi,rax
  6002b9:	e8 00 6c fd ff                                  	call   5d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>
  6002be:	85 c0                                           	test   eax,eax
  6002c0:	0f 94 c0                                        	sete   al
  6002c3:	84 c0                                           	test   al,al
  6002c5:	0f 84 49 01 00 00                               	je     600414 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe80>
  6002cb:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  6002cf:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6002d5:	83 f8 04                                        	cmp    eax,0x4
  6002d8:	75 07                                           	jne    6002e1 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd4d>
  6002da:	b8 02 00 00 00                                  	mov    eax,0x2
  6002df:	eb 05                                           	jmp    6002e6 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd52>
  6002e1:	b8 00 00 00 00                                  	mov    eax,0x0
  6002e6:	48 8b 55 a8                                     	mov    rdx,QWORD PTR [rbp-0x58]
  6002ea:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  6002f0:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  6002f4:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  6002fa:	48 8b 0d 67 dc 88 01                            	mov    rcx,QWORD PTR [rip+0x188dc67]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  600301:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  600304:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  600308:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  60030b:	48 63 c9                                        	movsxd rcx,ecx
  60030e:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  600315:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  600319:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  60031d:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  600321:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  600324:	48 63 c9                                        	movsxd rcx,ecx
  600327:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  60032e:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  600332:	41 b8 00 00 00 00                               	mov    r8d,0x0
  600338:	89 c1                                           	mov    ecx,eax
  60033a:	89 de                                           	mov    esi,ebx
  60033c:	e8 75 f7 0c 00                                  	call   6cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>
  600341:	e9 ce 00 00 00                                  	jmp    600414 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe80>
  600346:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60034a:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  60034d:	83 f8 ff                                        	cmp    eax,0xffffffff
  600350:	0f 85 be 00 00 00                               	jne    600414 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe80>
  600356:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60035a:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  60035d:	89 50 7c                                        	mov    DWORD PTR [rax+0x7c],edx
  600360:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600364:	8b 55 d8                                        	mov    edx,DWORD PTR [rbp-0x28]
  600367:	89 90 80 00 00 00                               	mov    DWORD PTR [rax+0x80],edx
  60036d:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600371:	8b 55 dc                                        	mov    edx,DWORD PTR [rbp-0x24]
  600374:	89 90 84 00 00 00                               	mov    DWORD PTR [rax+0x84],edx
  60037a:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60037e:	8b 55 e0                                        	mov    edx,DWORD PTR [rbp-0x20]
  600381:	89 90 8c 00 00 00                               	mov    DWORD PTR [rax+0x8c],edx
  600387:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60038b:	8b 55 e4                                        	mov    edx,DWORD PTR [rbp-0x1c]
  60038e:	89 90 90 00 00 00                               	mov    DWORD PTR [rax+0x90],edx
  600394:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  600398:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  60039e:	83 f8 04                                        	cmp    eax,0x4
  6003a1:	75 07                                           	jne    6003aa <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe16>
  6003a3:	b8 02 00 00 00                                  	mov    eax,0x2
  6003a8:	eb 05                                           	jmp    6003af <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xe1b>
  6003aa:	b8 00 00 00 00                                  	mov    eax,0x0
  6003af:	48 8b 55 a8                                     	mov    rdx,QWORD PTR [rbp-0x58]
  6003b3:	8b 92 84 00 00 00                               	mov    edx,DWORD PTR [rdx+0x84]
  6003b9:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  6003bd:	8b 99 80 00 00 00                               	mov    ebx,DWORD PTR [rcx+0x80]
  6003c3:	48 8b 0d 9e db 88 01                            	mov    rcx,QWORD PTR [rip+0x188db9e]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  6003ca:	48 8b 31                                        	mov    rsi,QWORD PTR [rcx]
  6003cd:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  6003d1:	8b 49 74                                        	mov    ecx,DWORD PTR [rcx+0x74]
  6003d4:	48 63 c9                                        	movsxd rcx,ecx
  6003d7:	48 69 c9 70 0c 00 00                            	imul   rcx,rcx,0xc70
  6003de:	48 8d 0c 0e                                     	lea    rcx,[rsi+rcx*1]
  6003e2:	48 8b 71 18                                     	mov    rsi,QWORD PTR [rcx+0x18]
  6003e6:	48 8b 4d a8                                     	mov    rcx,QWORD PTR [rbp-0x58]
  6003ea:	8b 49 7c                                        	mov    ecx,DWORD PTR [rcx+0x7c]
  6003ed:	48 63 c9                                        	movsxd rcx,ecx
  6003f0:	48 69 c9 88 1f 00 00                            	imul   rcx,rcx,0x1f88
  6003f7:	48 8d 3c 0e                                     	lea    rdi,[rsi+rcx*1]
  6003fb:	41 b8 00 00 00 00                               	mov    r8d,0x0
  600401:	89 c1                                           	mov    ecx,eax
  600403:	89 de                                           	mov    esi,ebx
  600405:	e8 ac f6 0c 00                                  	call   6cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>
  60040a:	b8 00 00 00 00                                  	mov    eax,0x0
  60040f:	e9 7a 01 00 00                                  	jmp    60058e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xffa>
  600414:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600418:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  60041b:	3b 45 d4                                        	cmp    eax,DWORD PTR [rbp-0x2c]
  60041e:	0f 84 65 01 00 00                               	je     600589 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xff5>
  600424:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600428:	8b 48 0c                                        	mov    ecx,DWORD PTR [rax+0xc]
  60042b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60042f:	8b 50 7c                                        	mov    edx,DWORD PTR [rax+0x7c]
  600432:	48 8b 05 2f db 88 01                            	mov    rax,QWORD PTR [rip+0x188db2f]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  600439:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  60043c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600440:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  600443:	48 98                                           	cdqe
  600445:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  60044c:	48 01 c3                                        	add    rbx,rax
  60044f:	8b 45 d4                                        	mov    eax,DWORD PTR [rbp-0x2c]
  600452:	89 c6                                           	mov    esi,eax
  600454:	48 89 df                                        	mov    rdi,rbx
  600457:	e8 82 cc 0d 00                                  	call   6dd0de <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12dd4>
  60045c:	48 8b 05 05 db 88 01                            	mov    rax,QWORD PTR [rip+0x188db05]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  600463:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  600466:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60046a:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  60046d:	48 98                                           	cdqe
  60046f:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  600476:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  60047a:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  60047e:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600482:	8b 40 7c                                        	mov    eax,DWORD PTR [rax+0x7c]
  600485:	48 98                                           	cdqe
  600487:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  60048e:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  600492:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  600495:	89 c2                                           	mov    edx,eax
  600497:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60049b:	89 50 78                                        	mov    DWORD PTR [rax+0x78],edx
  60049e:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6004a2:	48 89 c7                                        	mov    rdi,rax
  6004a5:	e8 44 9a eb ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  6004aa:	85 c0                                           	test   eax,eax
  6004ac:	74 15                                           	je     6004c3 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf2f>
  6004ae:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6004b2:	8b 80 3c 01 00 00                               	mov    eax,DWORD PTR [rax+0x13c]
  6004b8:	85 c0                                           	test   eax,eax
  6004ba:	7e 07                                           	jle    6004c3 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf2f>
  6004bc:	b8 01 00 00 00                                  	mov    eax,0x1
  6004c1:	eb 05                                           	jmp    6004c8 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf34>
  6004c3:	b8 00 00 00 00                                  	mov    eax,0x0
  6004c8:	84 c0                                           	test   al,al
  6004ca:	0f 84 b9 00 00 00                               	je     600589 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xff5>
  6004d0:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6004d4:	8b 90 3c 01 00 00                               	mov    edx,DWORD PTR [rax+0x13c]
  6004da:	48 8b 05 e7 df 88 01                            	mov    rax,QWORD PTR [rip+0x188dfe7]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6004e1:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6004e8:	89 d6                                           	mov    esi,edx
  6004ea:	48 89 c7                                        	mov    rdi,rax
  6004ed:	e8 4a 4a ed ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6004f2:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  6004f6:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  6004fb:	0f 84 88 00 00 00                               	je     600589 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xff5>
  600501:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600505:	8b 88 3c 01 00 00                               	mov    ecx,DWORD PTR [rax+0x13c]
  60050b:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  60050f:	8b 50 7c                                        	mov    edx,DWORD PTR [rax+0x7c]
  600512:	48 8b 05 4f da 88 01                            	mov    rax,QWORD PTR [rip+0x188da4f]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  600519:	48 8b 18                                        	mov    rbx,QWORD PTR [rax]
  60051c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600520:	8b 40 74                                        	mov    eax,DWORD PTR [rax+0x74]
  600523:	48 98                                           	cdqe
  600525:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  60052c:	48 01 c3                                        	add    rbx,rax
  60052f:	8b 45 d4                                        	mov    eax,DWORD PTR [rbp-0x2c]
  600532:	89 c6                                           	mov    esi,eax
  600534:	48 89 df                                        	mov    rdi,rbx
  600537:	e8 c6 cf 0d 00                                  	call   6dd502 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x131f8>
  60053c:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600540:	8b 40 78                                        	mov    eax,DWORD PTR [rax+0x78]
  600543:	89 c1                                           	mov    ecx,eax
  600545:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600549:	8b 40 70                                        	mov    eax,DWORD PTR [rax+0x70]
  60054c:	89 c2                                           	mov    edx,eax
  60054e:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  600552:	48 8b 5d e8                                     	mov    rbx,QWORD PTR [rbp-0x18]
  600556:	48 81 c3 c8 51 00 00                            	add    rbx,0x51c8
  60055d:	41 89 c8                                        	mov    r8d,ecx
  600560:	89 d1                                           	mov    ecx,edx
  600562:	48 89 c2                                        	mov    rdx,rax
  600565:	be 02 00 00 00                                  	mov    esi,0x2
  60056a:	48 89 df                                        	mov    rdi,rbx
  60056d:	e8 84 0f 20 00                                  	call   8014f6 <_ZN8KTrigger14CommandTriggerEP11KCoreObjectji@@Base+0x6124>
  600572:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  600576:	48 05 a8 03 00 00                               	add    rax,0x3a8
  60057c:	be 02 00 00 00                                  	mov    esi,0x2
  600581:	48 89 c7                                        	mov    rdi,rax
  600584:	e8 dd 80 16 00                                  	call   768666 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x38a92>
  600589:	b8 01 00 00 00                                  	mov    eax,0x1
  60058e:	48 83 c4 78                                     	add    rsp,0x78
  600592:	5b                                              	pop    rbx
  600593:	c9                                              	leave
  600594:	c3                                              	ret
