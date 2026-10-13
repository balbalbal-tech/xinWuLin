
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052ff94 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base>:
  52ff94:	55                                              	push   rbp
  52ff95:	48 89 e5                                        	mov    rbp,rsp
  52ff98:	53                                              	push   rbx
  52ff99:	48 83 ec 28                                     	sub    rsp,0x28
  52ff9d:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  52ffa1:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  52ffa5:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  52ffaa:	0f 84 40 03 00 00                               	je     5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  52ffb0:	48 c7 45 e8 00 00 00 00                         	mov    QWORD PTR [rbp-0x18],0x0
  52ffb8:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  52ffbc:	48 89 c7                                        	mov    rdi,rax
  52ffbf:	e8 2a 9f f8 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  52ffc4:	85 c0                                           	test   eax,eax
  52ffc6:	0f 95 c0                                        	setne  al
  52ffc9:	84 c0                                           	test   al,al
  52ffcb:	74 10                                           	je     52ffdd <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x49>
  52ffcd:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  52ffd1:	48 89 c7                                        	mov    rdi,rax
  52ffd4:	e8 bb fb 0c 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  52ffd9:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  52ffdd:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  52ffe1:	8b 98 c4 00 00 00                               	mov    ebx,DWORD PTR [rax+0xc4]
  52ffe7:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  52ffeb:	48 05 c0 01 00 00                               	add    rax,0x1c0
  52fff1:	be 01 00 00 00                                  	mov    esi,0x1
  52fff6:	48 89 c7                                        	mov    rdi,rax
  52fff9:	e8 3c 48 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  52fffe:	39 c3                                           	cmp    ebx,eax
  530000:	0f 95 c0                                        	setne  al
  530003:	84 c0                                           	test   al,al
  530005:	74 37                                           	je     53003e <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0xaa>
  530007:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53000b:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530011:	be 01 00 00 00                                  	mov    esi,0x1
  530016:	48 89 c7                                        	mov    rdi,rax
  530019:	e8 1c 48 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53001e:	89 c2                                           	mov    edx,eax
  530020:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530024:	be 11 00 00 00                                  	mov    esi,0x11
  530029:	48 89 c7                                        	mov    rdi,rax
  53002c:	e8 03 23 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  530031:	85 c0                                           	test   eax,eax
  530033:	0f 94 c0                                        	sete   al
  530036:	84 c0                                           	test   al,al
  530038:	0f 85 9f 02 00 00                               	jne    5302dd <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x349>
  53003e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530042:	8b 98 c8 00 00 00                               	mov    ebx,DWORD PTR [rax+0xc8]
  530048:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53004c:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530052:	be 0e 00 00 00                                  	mov    esi,0xe
  530057:	48 89 c7                                        	mov    rdi,rax
  53005a:	e8 db 47 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53005f:	39 c3                                           	cmp    ebx,eax
  530061:	0f 95 c0                                        	setne  al
  530064:	84 c0                                           	test   al,al
  530066:	74 37                                           	je     53009f <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x10b>
  530068:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53006c:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530072:	be 0e 00 00 00                                  	mov    esi,0xe
  530077:	48 89 c7                                        	mov    rdi,rax
  53007a:	e8 bb 47 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53007f:	89 c2                                           	mov    edx,eax
  530081:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530085:	be 15 00 00 00                                  	mov    esi,0x15
  53008a:	48 89 c7                                        	mov    rdi,rax
  53008d:	e8 a2 22 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  530092:	85 c0                                           	test   eax,eax
  530094:	0f 94 c0                                        	sete   al
  530097:	84 c0                                           	test   al,al
  530099:	0f 85 41 02 00 00                               	jne    5302e0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x34c>
  53009f:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5300a3:	8b 98 cc 00 00 00                               	mov    ebx,DWORD PTR [rax+0xcc]
  5300a9:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5300ad:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5300b3:	be 10 00 00 00                                  	mov    esi,0x10
  5300b8:	48 89 c7                                        	mov    rdi,rax
  5300bb:	e8 7a 47 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5300c0:	39 c3                                           	cmp    ebx,eax
  5300c2:	0f 95 c0                                        	setne  al
  5300c5:	84 c0                                           	test   al,al
  5300c7:	74 37                                           	je     530100 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x16c>
  5300c9:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5300cd:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5300d3:	be 10 00 00 00                                  	mov    esi,0x10
  5300d8:	48 89 c7                                        	mov    rdi,rax
  5300db:	e8 5a 47 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5300e0:	89 c2                                           	mov    edx,eax
  5300e2:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5300e6:	be 18 00 00 00                                  	mov    esi,0x18
  5300eb:	48 89 c7                                        	mov    rdi,rax
  5300ee:	e8 41 22 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  5300f3:	85 c0                                           	test   eax,eax
  5300f5:	0f 94 c0                                        	sete   al
  5300f8:	84 c0                                           	test   al,al
  5300fa:	0f 85 e3 01 00 00                               	jne    5302e3 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x34f>
  530100:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530104:	8b 98 d0 00 00 00                               	mov    ebx,DWORD PTR [rax+0xd0]
  53010a:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53010e:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530114:	be 11 00 00 00                                  	mov    esi,0x11
  530119:	48 89 c7                                        	mov    rdi,rax
  53011c:	e8 19 47 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530121:	39 c3                                           	cmp    ebx,eax
  530123:	0f 95 c0                                        	setne  al
  530126:	84 c0                                           	test   al,al
  530128:	74 37                                           	je     530161 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x1cd>
  53012a:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53012e:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530134:	be 11 00 00 00                                  	mov    esi,0x11
  530139:	48 89 c7                                        	mov    rdi,rax
  53013c:	e8 f9 46 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530141:	89 c2                                           	mov    edx,eax
  530143:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530147:	be 19 00 00 00                                  	mov    esi,0x19
  53014c:	48 89 c7                                        	mov    rdi,rax
  53014f:	e8 e0 21 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  530154:	85 c0                                           	test   eax,eax
  530156:	0f 94 c0                                        	sete   al
  530159:	84 c0                                           	test   al,al
  53015b:	0f 85 85 01 00 00                               	jne    5302e6 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x352>
  530161:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530165:	8b 98 d4 00 00 00                               	mov    ebx,DWORD PTR [rax+0xd4]
  53016b:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53016f:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530175:	be 1f 00 00 00                                  	mov    esi,0x1f
  53017a:	48 89 c7                                        	mov    rdi,rax
  53017d:	e8 b8 46 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530182:	39 c3                                           	cmp    ebx,eax
  530184:	0f 95 c0                                        	setne  al
  530187:	84 c0                                           	test   al,al
  530189:	74 37                                           	je     5301c2 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x22e>
  53018b:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53018f:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530195:	be 1f 00 00 00                                  	mov    esi,0x1f
  53019a:	48 89 c7                                        	mov    rdi,rax
  53019d:	e8 98 46 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5301a2:	89 c2                                           	mov    edx,eax
  5301a4:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5301a8:	be 25 00 00 00                                  	mov    esi,0x25
  5301ad:	48 89 c7                                        	mov    rdi,rax
  5301b0:	e8 7f 21 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  5301b5:	85 c0                                           	test   eax,eax
  5301b7:	0f 94 c0                                        	sete   al
  5301ba:	84 c0                                           	test   al,al
  5301bc:	0f 85 27 01 00 00                               	jne    5302e9 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x355>
  5301c2:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5301c6:	8b 98 d8 00 00 00                               	mov    ebx,DWORD PTR [rax+0xd8]
  5301cc:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5301d0:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5301d6:	be 1e 00 00 00                                  	mov    esi,0x1e
  5301db:	48 89 c7                                        	mov    rdi,rax
  5301de:	e8 57 46 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5301e3:	39 c3                                           	cmp    ebx,eax
  5301e5:	0f 95 c0                                        	setne  al
  5301e8:	84 c0                                           	test   al,al
  5301ea:	74 37                                           	je     530223 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x28f>
  5301ec:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5301f0:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5301f6:	be 1e 00 00 00                                  	mov    esi,0x1e
  5301fb:	48 89 c7                                        	mov    rdi,rax
  5301fe:	e8 37 46 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530203:	89 c2                                           	mov    edx,eax
  530205:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530209:	be 27 00 00 00                                  	mov    esi,0x27
  53020e:	48 89 c7                                        	mov    rdi,rax
  530211:	e8 1e 21 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  530216:	85 c0                                           	test   eax,eax
  530218:	0f 94 c0                                        	sete   al
  53021b:	84 c0                                           	test   al,al
  53021d:	0f 85 c9 00 00 00                               	jne    5302ec <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x358>
  530223:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530227:	8b 98 dc 00 00 00                               	mov    ebx,DWORD PTR [rax+0xdc]
  53022d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530231:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530237:	be 21 00 00 00                                  	mov    esi,0x21
  53023c:	48 89 c7                                        	mov    rdi,rax
  53023f:	e8 f6 45 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530244:	39 c3                                           	cmp    ebx,eax
  530246:	0f 95 c0                                        	setne  al
  530249:	84 c0                                           	test   al,al
  53024b:	74 33                                           	je     530280 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x2ec>
  53024d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530251:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530257:	be 21 00 00 00                                  	mov    esi,0x21
  53025c:	48 89 c7                                        	mov    rdi,rax
  53025f:	e8 d6 45 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530264:	89 c2                                           	mov    edx,eax
  530266:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53026a:	be 29 00 00 00                                  	mov    esi,0x29
  53026f:	48 89 c7                                        	mov    rdi,rax
  530272:	e8 bd 20 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  530277:	85 c0                                           	test   eax,eax
  530279:	0f 94 c0                                        	sete   al
  53027c:	84 c0                                           	test   al,al
  53027e:	75 6f                                           	jne    5302ef <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35b>
  530280:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530284:	8b 98 e0 00 00 00                               	mov    ebx,DWORD PTR [rax+0xe0]
  53028a:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53028e:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530294:	be 20 00 00 00                                  	mov    esi,0x20
  530299:	48 89 c7                                        	mov    rdi,rax
  53029c:	e8 99 45 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5302a1:	39 c3                                           	cmp    ebx,eax
  5302a3:	0f 95 c0                                        	setne  al
  5302a6:	84 c0                                           	test   al,al
  5302a8:	74 46                                           	je     5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302aa:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5302ae:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5302b4:	be 20 00 00 00                                  	mov    esi,0x20
  5302b9:	48 89 c7                                        	mov    rdi,rax
  5302bc:	e8 79 45 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5302c1:	89 c2                                           	mov    edx,eax
  5302c3:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5302c7:	be 2b 00 00 00                                  	mov    esi,0x2b
  5302cc:	48 89 c7                                        	mov    rdi,rax
  5302cf:	e8 60 20 00 00                                  	call   532334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa66>
  5302d4:	85 c0                                           	test   eax,eax
  5302d6:	0f 94 c0                                        	sete   al
  5302d9:	84 c0                                           	test   al,al
  5302db:	eb 13                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302dd:	90                                              	nop
  5302de:	eb 10                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302e0:	90                                              	nop
  5302e1:	eb 0d                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302e3:	90                                              	nop
  5302e4:	eb 0a                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302e6:	90                                              	nop
  5302e7:	eb 07                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302e9:	90                                              	nop
  5302ea:	eb 04                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302ec:	90                                              	nop
  5302ed:	eb 01                                           	jmp    5302f0 <_ZN16KPlayerSyncCheck14CheckSyncElem2EP4KNpc@@Base+0x35c>
  5302ef:	90                                              	nop
  5302f0:	48 83 c4 28                                     	add    rsp,0x28
  5302f4:	5b                                              	pop    rbx
  5302f5:	c9                                              	leave
  5302f6:	c3                                              	ret
  5302f7:	90                                              	nop
