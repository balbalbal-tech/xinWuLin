
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000530fb6 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base>:
  530fb6:	55                                              	push   rbp
  530fb7:	48 89 e5                                        	mov    rbp,rsp
  530fba:	48 83 ec 20                                     	sub    rsp,0x20
  530fbe:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  530fc2:	48 89 75 e0                                     	mov    QWORD PTR [rbp-0x20],rsi
  530fc6:	48 c7 45 f0 00 00 00 00                         	mov    QWORD PTR [rbp-0x10],0x0
  530fce:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  530fd2:	48 89 c7                                        	mov    rdi,rax
  530fd5:	e8 14 8f f8 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  530fda:	85 c0                                           	test   eax,eax
  530fdc:	0f 95 c0                                        	setne  al
  530fdf:	84 c0                                           	test   al,al
  530fe1:	74 10                                           	je     530ff3 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x3d>
  530fe3:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  530fe7:	48 89 c7                                        	mov    rdi,rax
  530fea:	e8 a5 eb 0c 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  530fef:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  530ff3:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  530ff8:	0f 84 c7 02 00 00                               	je     5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  530ffe:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531002:	8b 90 34 01 00 00                               	mov    edx,DWORD PTR [rax+0x134]
  531008:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53100c:	8b 80 20 68 00 00                               	mov    eax,DWORD PTR [rax+0x6820]
  531012:	39 c2                                           	cmp    edx,eax
  531014:	74 28                                           	je     53103e <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x88>
  531016:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53101a:	8b 90 20 68 00 00                               	mov    edx,DWORD PTR [rax+0x6820]
  531020:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531024:	be 1c 00 00 00                                  	mov    esi,0x1c
  531029:	48 89 c7                                        	mov    rdi,rax
  53102c:	e8 cf 1d 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  531031:	85 c0                                           	test   eax,eax
  531033:	0f 94 c0                                        	sete   al
  531036:	84 c0                                           	test   al,al
  531038:	0f 85 71 02 00 00                               	jne    5312af <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x2f9>
  53103e:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531042:	8b 90 40 01 00 00                               	mov    edx,DWORD PTR [rax+0x140]
  531048:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53104c:	8b 80 8c 71 08 00                               	mov    eax,DWORD PTR [rax+0x8718c]
  531052:	39 c2                                           	cmp    edx,eax
  531054:	74 28                                           	je     53107e <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0xc8>
  531056:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53105a:	8b 90 8c 71 08 00                               	mov    edx,DWORD PTR [rax+0x8718c]
  531060:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531064:	be 60 00 00 00                                  	mov    esi,0x60
  531069:	48 89 c7                                        	mov    rdi,rax
  53106c:	e8 8f 1d 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  531071:	85 c0                                           	test   eax,eax
  531073:	0f 94 c0                                        	sete   al
  531076:	84 c0                                           	test   al,al
  531078:	0f 85 34 02 00 00                               	jne    5312b2 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x2fc>
  53107e:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  531082:	8b 80 28 68 00 00                               	mov    eax,DWORD PTR [rax+0x6828]
  531088:	0f b7 d0                                        	movzx  edx,ax
  53108b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53108f:	0f b7 80 38 01 00 00                            	movzx  eax,WORD PTR [rax+0x138]
  531096:	0f b7 c0                                        	movzx  eax,ax
  531099:	39 c2                                           	cmp    edx,eax
  53109b:	74 2b                                           	je     5310c8 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x112>
  53109d:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5310a1:	8b 80 28 68 00 00                               	mov    eax,DWORD PTR [rax+0x6828]
  5310a7:	0f b7 d0                                        	movzx  edx,ax
  5310aa:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5310ae:	be 59 00 00 00                                  	mov    esi,0x59
  5310b3:	48 89 c7                                        	mov    rdi,rax
  5310b6:	e8 45 1d 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  5310bb:	85 c0                                           	test   eax,eax
  5310bd:	0f 94 c0                                        	sete   al
  5310c0:	84 c0                                           	test   al,al
  5310c2:	0f 85 ed 01 00 00                               	jne    5312b5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x2ff>
  5310c8:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5310cc:	8b 80 28 68 00 00                               	mov    eax,DWORD PTR [rax+0x6828]
  5310d2:	89 c2                                           	mov    edx,eax
  5310d4:	c1 ea 10                                        	shr    edx,0x10
  5310d7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5310db:	0f b7 80 3a 01 00 00                            	movzx  eax,WORD PTR [rax+0x13a]
  5310e2:	0f b7 c0                                        	movzx  eax,ax
  5310e5:	39 c2                                           	cmp    edx,eax
  5310e7:	74 2d                                           	je     531116 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x160>
  5310e9:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5310ed:	8b 80 28 68 00 00                               	mov    eax,DWORD PTR [rax+0x6828]
  5310f3:	c1 e8 10                                        	shr    eax,0x10
  5310f6:	89 c2                                           	mov    edx,eax
  5310f8:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5310fc:	be 5a 00 00 00                                  	mov    esi,0x5a
  531101:	48 89 c7                                        	mov    rdi,rax
  531104:	e8 f7 1c 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  531109:	85 c0                                           	test   eax,eax
  53110b:	0f 94 c0                                        	sete   al
  53110e:	84 c0                                           	test   al,al
  531110:	0f 85 a2 01 00 00                               	jne    5312b8 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x302>
  531116:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53111a:	48 89 c7                                        	mov    rdi,rax
  53111d:	e8 f8 17 fb ff                                  	call   4e291a <_ZN12KNpcTemplateD1Ev@@Base+0xa170>
  531122:	0f b7 d0                                        	movzx  edx,ax
  531125:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531129:	0f b7 80 3c 01 00 00                            	movzx  eax,WORD PTR [rax+0x13c]
  531130:	0f b7 c0                                        	movzx  eax,ax
  531133:	39 c2                                           	cmp    edx,eax
  531135:	0f 95 c0                                        	setne  al
  531138:	84 c0                                           	test   al,al
  53113a:	74 2d                                           	je     531169 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x1b3>
  53113c:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  531140:	48 89 c7                                        	mov    rdi,rax
  531143:	e8 d2 17 fb ff                                  	call   4e291a <_ZN12KNpcTemplateD1Ev@@Base+0xa170>
  531148:	0f b7 d0                                        	movzx  edx,ax
  53114b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53114f:	be 5b 00 00 00                                  	mov    esi,0x5b
  531154:	48 89 c7                                        	mov    rdi,rax
  531157:	e8 a4 1c 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  53115c:	85 c0                                           	test   eax,eax
  53115e:	0f 94 c0                                        	sete   al
  531161:	84 c0                                           	test   al,al
  531163:	0f 85 52 01 00 00                               	jne    5312bb <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x305>
  531169:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53116d:	48 89 c7                                        	mov    rdi,rax
  531170:	e8 a5 17 fb ff                                  	call   4e291a <_ZN12KNpcTemplateD1Ev@@Base+0xa170>
  531175:	89 c2                                           	mov    edx,eax
  531177:	c1 ea 10                                        	shr    edx,0x10
  53117a:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  53117e:	0f b7 80 3e 01 00 00                            	movzx  eax,WORD PTR [rax+0x13e]
  531185:	0f b7 c0                                        	movzx  eax,ax
  531188:	39 c2                                           	cmp    edx,eax
  53118a:	0f 95 c0                                        	setne  al
  53118d:	84 c0                                           	test   al,al
  53118f:	74 2f                                           	je     5311c0 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x20a>
  531191:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  531195:	48 89 c7                                        	mov    rdi,rax
  531198:	e8 7d 17 fb ff                                  	call   4e291a <_ZN12KNpcTemplateD1Ev@@Base+0xa170>
  53119d:	c1 e8 10                                        	shr    eax,0x10
  5311a0:	89 c2                                           	mov    edx,eax
  5311a2:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5311a6:	be 5c 00 00 00                                  	mov    esi,0x5c
  5311ab:	48 89 c7                                        	mov    rdi,rax
  5311ae:	e8 4d 1c 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  5311b3:	85 c0                                           	test   eax,eax
  5311b5:	0f 94 c0                                        	sete   al
  5311b8:	84 c0                                           	test   al,al
  5311ba:	0f 85 fe 00 00 00                               	jne    5312be <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x308>
  5311c0:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  5311c4:	8b 88 98 71 08 00                               	mov    ecx,DWORD PTR [rax+0x87198]
  5311ca:	ba 89 88 88 88                                  	mov    edx,0x88888889
  5311cf:	89 c8                                           	mov    eax,ecx
  5311d1:	f7 ea                                           	imul   edx
  5311d3:	8d 04 0a                                        	lea    eax,[rdx+rcx*1]
  5311d6:	89 c2                                           	mov    edx,eax
  5311d8:	c1 fa 05                                        	sar    edx,0x5
  5311db:	89 c8                                           	mov    eax,ecx
  5311dd:	c1 f8 1f                                        	sar    eax,0x1f
  5311e0:	89 d1                                           	mov    ecx,edx
  5311e2:	29 c1                                           	sub    ecx,eax
  5311e4:	89 c8                                           	mov    eax,ecx
  5311e6:	89 45 f8                                        	mov    DWORD PTR [rbp-0x8],eax
  5311e9:	81 7d f8 00 7d 00 00                            	cmp    DWORD PTR [rbp-0x8],0x7d00
  5311f0:	7e 07                                           	jle    5311f9 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x243>
  5311f2:	c7 45 f8 00 7d 00 00                            	mov    DWORD PTR [rbp-0x8],0x7d00
  5311f9:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  5311fd:	0f b7 80 44 01 00 00                            	movzx  eax,WORD PTR [rax+0x144]
  531204:	98                                              	cwde
  531205:	3b 45 f8                                        	cmp    eax,DWORD PTR [rbp-0x8]
  531208:	74 21                                           	je     53122b <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x275>
  53120a:	8b 55 f8                                        	mov    edx,DWORD PTR [rbp-0x8]
  53120d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531211:	be 61 00 00 00                                  	mov    esi,0x61
  531216:	48 89 c7                                        	mov    rdi,rax
  531219:	e8 e2 1b 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  53121e:	85 c0                                           	test   eax,eax
  531220:	0f 94 c0                                        	sete   al
  531223:	84 c0                                           	test   al,al
  531225:	0f 85 96 00 00 00                               	jne    5312c1 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30b>
  53122b:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  53122f:	8b 90 a8 03 00 00                               	mov    edx,DWORD PTR [rax+0x3a8]
  531235:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531239:	0f b7 80 46 01 00 00                            	movzx  eax,WORD PTR [rax+0x146]
  531240:	98                                              	cwde
  531241:	39 c2                                           	cmp    edx,eax
  531243:	74 24                                           	je     531269 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x2b3>
  531245:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  531249:	8b 90 a8 03 00 00                               	mov    edx,DWORD PTR [rax+0x3a8]
  53124f:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531253:	be 69 00 00 00                                  	mov    esi,0x69
  531258:	48 89 c7                                        	mov    rdi,rax
  53125b:	e8 a0 1b 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  531260:	85 c0                                           	test   eax,eax
  531262:	0f 94 c0                                        	sete   al
  531265:	84 c0                                           	test   al,al
  531267:	75 5b                                           	jne    5312c4 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30e>
  531269:	48 8b 45 e0                                     	mov    rax,QWORD PTR [rbp-0x20]
  53126d:	48 05 c0 01 00 00                               	add    rax,0x1c0
  531273:	be 8a 01 00 00                                  	mov    esi,0x18a
  531278:	48 89 c7                                        	mov    rdi,rax
  53127b:	e8 ba 35 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  531280:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  531283:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531287:	8b 80 48 01 00 00                               	mov    eax,DWORD PTR [rax+0x148]
  53128d:	3b 45 fc                                        	cmp    eax,DWORD PTR [rbp-0x4]
  531290:	74 33                                           	je     5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  531292:	8b 55 fc                                        	mov    edx,DWORD PTR [rbp-0x4]
  531295:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  531299:	be 70 00 00 00                                  	mov    esi,0x70
  53129e:	48 89 c7                                        	mov    rdi,rax
  5312a1:	e8 5a 1b 00 00                                  	call   532e00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1532>
  5312a6:	85 c0                                           	test   eax,eax
  5312a8:	0f 94 c0                                        	sete   al
  5312ab:	84 c0                                           	test   al,al
  5312ad:	eb 16                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312af:	90                                              	nop
  5312b0:	eb 13                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312b2:	90                                              	nop
  5312b3:	eb 10                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312b5:	90                                              	nop
  5312b6:	eb 0d                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312b8:	90                                              	nop
  5312b9:	eb 0a                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312bb:	90                                              	nop
  5312bc:	eb 07                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312be:	90                                              	nop
  5312bf:	eb 04                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312c1:	90                                              	nop
  5312c2:	eb 01                                           	jmp    5312c5 <_ZN16KPlayerSyncCheck14CheckSyncElem6EP4KNpc@@Base+0x30f>
  5312c4:	90                                              	nop
  5312c5:	c9                                              	leave
  5312c6:	c3                                              	ret
  5312c7:	90                                              	nop
