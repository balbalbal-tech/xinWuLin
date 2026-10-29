
# gs-escape-area-anchor-static-r2-20261029/area-constructor.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000822904 <_ZN8KPiPCoreD1Ev@@Base+0x14aee>:
  822904:	55                   	push   rbp
  822905:	48 89 e5             	mov    rbp,rsp
  822908:	48 83 ec 10          	sub    rsp,0x10
  82290c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  822910:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822914:	48 89 c7             	mov    rdi,rax
  822917:	e8 5c 62 5e 00       	call   e08b78 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ef82>
  82291c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822920:	48 8b 15 61 7c 66 01 	mov    rdx,QWORD PTR [rip+0x1667c61]        # 1e8a588 <_ZTV19KAreaActiveAttackAI@@Base+0x267608>
  822927:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  82292b:	48 89 10             	mov    QWORD PTR [rax],rdx
  82292e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822932:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  822939:	00 
  82293a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82293e:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  822945:	00 
  822946:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82294a:	48 c7 40 30 61 00 00 	mov    QWORD PTR [rax+0x30],0x61
  822951:	00 
  822952:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822956:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  82295d:	00 
  82295e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822962:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  822969:	00 
  82296a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82296e:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  822975:	00 
  822976:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  82297a:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  822981:	c1 00 00 00 
  822985:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822989:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  822990:	00 00 00 00 
  822994:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  822998:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  82299f:	c9 00 00 00 
  8229a3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229a7:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  8229ae:	00 00 00 00 
  8229b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229b6:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa9
  8229bd:	a9 00 00 00 
  8229c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229c5:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  8229cc:	00 00 00 00 
  8229d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229d4:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  8229db:	e1 00 00 00 
  8229df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  8229e3:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  8229ea:	00 00 00 00 
  8229ee:	c9                   	leave
  8229ef:	c3                   	ret

# gs-escape-area-anchor-static-r2-20261029/area-request.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a2de <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206e8>:
  e0a2de:	55                   	push   rbp
  e0a2df:	48 89 e5             	mov    rbp,rsp
  e0a2e2:	53                   	push   rbx
  e0a2e3:	48 83 ec 68          	sub    rsp,0x68
  e0a2e7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0a2eb:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0a2ef:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0a2f3:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  e0a2fa:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a2fe:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  e0a302:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  e0a306:	48 89 ce             	mov    rsi,rcx
  e0a309:	48 89 c7             	mov    rdi,rax
  e0a30c:	e8 79 59 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0a311:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a315:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  e0a319:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e0a31d:	48 89 ce             	mov    rsi,rcx
  e0a320:	48 89 c7             	mov    rdi,rax
  e0a323:	e8 62 59 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0a328:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  e0a32b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e0a32e:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  e0a331:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0a334:	89 de                	mov    esi,ebx
  e0a336:	89 c7                	mov    edi,eax
  e0a338:	e8 db bd 6f ff       	call   506118 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x12d72>
  e0a33d:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0a341:	8b 92 10 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf10]
  e0a347:	39 d0                	cmp    eax,edx
  e0a349:	0f 9f c0             	setg   al
  e0a34c:	84 c0                	test   al,al
  e0a34e:	74 51                	je     e0a3a1 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x207ab>
  e0a350:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a354:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0a357:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a35b:	8b 88 9c 00 00 00    	mov    ecx,DWORD PTR [rax+0x9c]
  e0a361:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a365:	8b 90 98 00 00 00    	mov    edx,DWORD PTR [rax+0x98]
  e0a36b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a36f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a376:	00 
  e0a377:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a37e:	00 
  e0a37f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a386:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a38c:	41 89 d8             	mov    r8d,ebx
  e0a38f:	be 02 00 00 00       	mov    esi,0x2
  e0a394:	48 89 c7             	mov    rdi,rax
  e0a397:	e8 b6 26 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a39c:	e9 16 01 00 00       	jmp    e0a4b7 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x208c1>
  e0a3a1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3a5:	48 8d 88 f8 0e 00 00 	lea    rcx,[rax+0xef8]
  e0a3ac:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  e0a3b0:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  e0a3b4:	48 89 c6             	mov    rsi,rax
  e0a3b7:	48 89 cf             	mov    rdi,rcx
  e0a3ba:	e8 83 10 78 ff       	call   58b442 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x59b74>
  e0a3bf:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a3c2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a3c5:	85 c0                	test   eax,eax
  e0a3c7:	0f 88 ea 00 00 00    	js     e0a4b7 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x208c1>
  e0a3cd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3d1:	48 89 c7             	mov    rdi,rax
  e0a3d4:	e8 63 32 76 ff       	call   56d63c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd6e>
  e0a3d9:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e0a3dc:	39 d0                	cmp    eax,edx
  e0a3de:	75 13                	jne    e0a3f3 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x207fd>
  e0a3e0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3e4:	48 89 c7             	mov    rdi,rax
  e0a3e7:	e8 66 32 76 ff       	call   56d652 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd84>
  e0a3ec:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0a3ef:	39 d0                	cmp    eax,edx
  e0a3f1:	74 07                	je     e0a3fa <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20804>
  e0a3f3:	b8 01 00 00 00       	mov    eax,0x1
  e0a3f8:	eb 05                	jmp    e0a3ff <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20809>
  e0a3fa:	b8 00 00 00 00       	mov    eax,0x0
  e0a3ff:	84 c0                	test   al,al
  e0a401:	74 14                	je     e0a417 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20821>
  e0a403:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0a406:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  e0a409:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a40d:	89 ce                	mov    esi,ecx
  e0a40f:	48 89 c7             	mov    rdi,rax
  e0a412:	e8 47 6d 7b ff       	call   5c115e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8f890>
  e0a417:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a41b:	48 89 c7             	mov    rdi,rax
  e0a41e:	e8 99 a4 6c ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  e0a423:	89 c3                	mov    ebx,eax
  e0a425:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a429:	48 89 c7             	mov    rdi,rax
  e0a42c:	e8 8b a4 6c ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  e0a431:	89 da                	mov    edx,ebx
  e0a433:	89 c6                	mov    esi,eax
  e0a435:	48 8b 05 8c 40 08 01 	mov    rax,QWORD PTR [rip+0x108408c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0a43c:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e0a440:	e8 5f fc 6b ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  e0a445:	89 c3                	mov    ebx,eax
  e0a447:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a44b:	48 89 c7             	mov    rdi,rax
  e0a44e:	e8 17 32 76 ff       	call   56d66a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd9c>
  e0a453:	39 c3                	cmp    ebx,eax
  e0a455:	0f 9c c0             	setl   al
  e0a458:	84 c0                	test   al,al
  e0a45a:	74 5b                	je     e0a4b7 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x208c1>
  e0a45c:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e0a45f:	89 c2                	mov    edx,eax
  e0a461:	c1 e2 10             	shl    edx,0x10
  e0a464:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a467:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a46a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a46e:	48 89 c7             	mov    rdi,rax
  e0a471:	e8 54 fa 6a ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e0a476:	89 c2                	mov    edx,eax
  e0a478:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a47c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a483:	00 
  e0a484:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a48b:	00 
  e0a48c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a493:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a499:	41 89 d8             	mov    r8d,ebx
  e0a49c:	89 d1                	mov    ecx,edx
  e0a49e:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a4a3:	be 03 00 00 00       	mov    esi,0x3
  e0a4a8:	48 89 c7             	mov    rdi,rax
  e0a4ab:	e8 a2 25 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a4b0:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  e0a4b7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e0a4ba:	48 83 c4 68          	add    rsp,0x68
  e0a4be:	5b                   	pop    rbx
  e0a4bf:	c9                   	leave
  e0a4c0:	c3                   	ret

# gs-escape-area-anchor-static-r2-20261029/escape-constructor.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000566a70 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x351a2>:
  566a70:	55                   	push   rbp
  566a71:	48 89 e5             	mov    rbp,rsp
  566a74:	48 83 ec 10          	sub    rsp,0x10
  566a78:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566a7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a80:	48 89 c7             	mov    rdi,rax
  566a83:	e8 f0 20 8a 00       	call   e08b78 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ef82>
  566a88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a8c:	48 8b 15 fd 58 92 01 	mov    rdx,QWORD PTR [rip+0x19258fd]        # 1e8c390 <_ZTV9KEscapeAI@@Base+0x26abf0>
  566a93:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566a97:	48 89 10             	mov    QWORD PTR [rax],rdx
  566a9a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a9e:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  566aa5:	00 
  566aa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566aaa:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  566ab1:	00 
  566ab2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ab6:	48 c7 40 30 69 00 00 	mov    QWORD PTR [rax+0x30],0x69
  566abd:	00 
  566abe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ac2:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  566ac9:	00 
  566aca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ace:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  566ad5:	00 
  566ad6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ada:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  566ae1:	00 
  566ae2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ae6:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  566aed:	c1 00 00 00 
  566af1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566af5:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  566afc:	00 00 00 00 
  566b00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b04:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xd1
  566b0b:	d1 00 00 00 
  566b0f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b13:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  566b1a:	00 00 00 00 
  566b1e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b22:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  566b29:	a1 00 00 00 
  566b2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b31:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  566b38:	00 00 00 00 
  566b3c:	c9                   	leave
  566b3d:	c3                   	ret

# gs-escape-area-anchor-static-r2-20261029/escape-request.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a4c2 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x208cc>:
  e0a4c2:	55                   	push   rbp
  e0a4c3:	48 89 e5             	mov    rbp,rsp
  e0a4c6:	53                   	push   rbx
  e0a4c7:	48 83 ec 68          	sub    rsp,0x68
  e0a4cb:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0a4cf:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0a4d3:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0a4d7:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e0a4de:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  e0a4e3:	0f 84 d2 00 00 00    	je     e0a5bb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x209c5>
  e0a4e9:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  e0a4ee:	0f 84 c7 00 00 00    	je     e0a5bb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x209c5>
  e0a4f4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a4f8:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  e0a4fc:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  e0a500:	48 89 ce             	mov    rsi,rcx
  e0a503:	48 89 c7             	mov    rdi,rax
  e0a506:	e8 7f 57 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0a50b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a50f:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  e0a513:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  e0a517:	48 89 ce             	mov    rsi,rcx
  e0a51a:	48 89 c7             	mov    rdi,rax
  e0a51d:	e8 68 57 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0a522:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0a525:	8d 14 00             	lea    edx,[rax+rax*1]
  e0a528:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0a52b:	89 d1                	mov    ecx,edx
  e0a52d:	29 c1                	sub    ecx,eax
  e0a52f:	89 c8                	mov    eax,ecx
  e0a531:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e0a534:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a537:	8d 14 00             	lea    edx,[rax+rax*1]
  e0a53a:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0a53d:	89 d1                	mov    ecx,edx
  e0a53f:	29 c1                	sub    ecx,eax
  e0a541:	89 c8                	mov    eax,ecx
  e0a543:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a546:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0a549:	39 45 e8             	cmp    DWORD PTR [rbp-0x18],eax
  e0a54c:	7e 09                	jle    e0a557 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20961>
  e0a54e:	81 45 e8 c8 00 00 00 	add    DWORD PTR [rbp-0x18],0xc8
  e0a555:	eb 07                	jmp    e0a55e <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20968>
  e0a557:	81 6d e8 c8 00 00 00 	sub    DWORD PTR [rbp-0x18],0xc8
  e0a55e:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a561:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  e0a564:	7e 09                	jle    e0a56f <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20979>
  e0a566:	81 45 ec c8 00 00 00 	add    DWORD PTR [rbp-0x14],0xc8
  e0a56d:	eb 07                	jmp    e0a576 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20980>
  e0a56f:	81 6d ec c8 00 00 00 	sub    DWORD PTR [rbp-0x14],0xc8
  e0a576:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a57a:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0a57d:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  e0a580:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0a583:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a587:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a58e:	00 
  e0a58f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a596:	00 
  e0a597:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a59e:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a5a4:	41 89 d8             	mov    r8d,ebx
  e0a5a7:	be 02 00 00 00       	mov    esi,0x2
  e0a5ac:	48 89 c7             	mov    rdi,rax
  e0a5af:	e8 9e 24 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a5b4:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  e0a5bb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0a5be:	48 83 c4 68          	add    rsp,0x68
  e0a5c2:	5b                   	pop    rbx
  e0a5c3:	c9                   	leave
  e0a5c4:	c3                   	ret

# gs-escape-area-anchor-static-r2-20261029/member30-zero-continuation.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09503 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1f90d>:
  e09503:	ff d0                	call   rax
  e09505:	85 c0                	test   eax,eax
  e09507:	0f 95 c0             	setne  al
  e0950a:	84 c0                	test   al,al
  e0950c:	74 4f                	je     e0955d <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1f967>
  e0950e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09512:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  e09519:	00 00 00 
  e0951c:	48 8b 05 a5 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084fa5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e09523:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09526:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0952a:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e09530:	48 8b 05 91 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084f91]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e09537:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0953a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0953e:	89 90 1c 0f 00 00    	mov    DWORD PTR [rax+0xf1c],edx
  e09544:	48 8b 05 7d 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084f7d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e0954b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0954e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09552:	89 90 60 0f 00 00    	mov    DWORD PTR [rax+0xf60],edx
  e09558:	e9 d5 05 00 00       	jmp    e09b32 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff3c>
  e0955d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09561:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e09568:	48 85 c0             	test   rax,rax
  e0956b:	0f 84 c1 05 00 00    	je     e09b32 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff3c>
  e09571:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09575:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0957c:	83 e0 01             	and    eax,0x1
  e0957f:	84 c0                	test   al,al
  e09581:	74 2a                	je     e095ad <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1f9b7>
  e09583:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09587:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  e0958e:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09592:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09595:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09599:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095a0:	48 83 e8 01          	sub    rax,0x1
  e095a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e095a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e095ab:	eb 0b                	jmp    e095b8 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1f9c2>
  e095ad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e095b1:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095b8:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e095bc:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  e095c3:	48 89 d1             	mov    rcx,rdx
  e095c6:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e095ca:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e095ce:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e095d2:	48 89 de             	mov    rsi,rbx
  e095d5:	48 89 cf             	mov    rdi,rcx
  e095d8:	ff d0                	call   rax
  e095da:	e9 53 05 00 00       	jmp    e09b32 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ff3c>

# gs-area-anchor-input-provenance-static-r1-20261029/lifecycle-anchor-reset-slice.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005bf93d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e06f>:
  5bf93d:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf944:	8b 80 a0 00 00 00    	mov    eax,DWORD PTR [rax+0xa0]
  5bf94a:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf951:	48 8d 9a ac 00 00 00 	lea    rbx,[rdx+0xac]
  5bf958:	48 8b 15 09 e6 8c 01 	mov    rdx,QWORD PTR [rip+0x18ce609]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5bf95f:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5bf962:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  5bf969:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5bf96c:	48 63 d2             	movsxd rdx,edx
  5bf96f:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5bf976:	48 01 d1             	add    rcx,rdx
  5bf979:	89 c2                	mov    edx,eax
  5bf97b:	48 89 de             	mov    rsi,rbx
  5bf97e:	48 89 cf             	mov    rdi,rcx
  5bf981:	e8 98 ca 11 00       	call   6dc41e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12114>
  5bf986:	85 c0                	test   eax,eax
  5bf988:	0f 95 c0             	setne  al
  5bf98b:	84 c0                	test   al,al
  5bf98d:	0f 84 b5 01 00 00    	je     5bfb48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e27a>
  5bf993:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf99a:	48 8d b0 ac 00 00 00 	lea    rsi,[rax+0xac]
  5bf9a1:	48 8b 05 c0 e5 8c 01 	mov    rax,QWORD PTR [rip+0x18ce5c0]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5bf9a8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5bf9ab:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9b2:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5bf9b5:	48 98                	cdqe
  5bf9b7:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5bf9be:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  5bf9c2:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  5bf9c6:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  5bf9ca:	48 89 d1             	mov    rcx,rdx
  5bf9cd:	48 89 c2             	mov    rdx,rax
  5bf9d0:	48 89 df             	mov    rdi,rbx
  5bf9d3:	e8 6a cc 11 00       	call   6dc642 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x12338>
  5bf9d8:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bf9db:	83 7d e0 ff          	cmp    DWORD PTR [rbp-0x20],0xffffffff
  5bf9df:	74 20                	je     5bfa01 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8e133>
  5bf9e1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  5bf9e4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9eb:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  5bf9f1:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  5bf9f4:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bf9fb:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  5bfa01:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  5bfa08:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5bfa0b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx

# gs-area-anchor-input-provenance-static-r1-20261029/record-create-anchor.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>:
  4ca85e:	55                   	push   rbp
  4ca85f:	48 89 e5             	mov    rbp,rsp
  4ca862:	41 55                	push   r13
  4ca864:	41 54                	push   r12
  4ca866:	53                   	push   rbx
  4ca867:	48 83 ec 38          	sub    rsp,0x38
  4ca86b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ca86f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ca872:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ca876:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  4ca879:	44 89 45 b0          	mov    DWORD PTR [rbp-0x50],r8d
  4ca87d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4ca889:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca88d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca891:	44 8b 68 44          	mov    r13d,DWORD PTR [rax+0x44]
  4ca895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca899:	44 8b 60 40          	mov    r12d,DWORD PTR [rax+0x40]
  4ca89d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8a1:	ba 00 00 00 00       	mov    edx,0x0
  4ca8a6:	48 89 c6             	mov    rsi,rax
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c2138]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca8b0:	48 89 c7             	mov    rdi,rax
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca8b8:	89 c3                	mov    ebx,eax
  4ca8ba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4ca8bd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ca8c1:	41 b9 10 00 00 00    	mov    r9d,0x10
  4ca8c7:	45 89 e8             	mov    r8d,r13d
  4ca8ca:	44 89 e1             	mov    ecx,r12d
  4ca8cd:	89 de                	mov    esi,ebx
  4ca8cf:	48 89 c7             	mov    rdi,rax
  4ca8d2:	e8 6b 09 00 00       	call   4cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>
  4ca8d7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ca8db:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4ca8e0:	75 40                	jne    4ca922 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb8a8>
  4ca8e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8e6:	48 85 c0             	test   rax,rax
  4ca8e9:	74 06                	je     4ca8f1 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb877>
  4ca8eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8ef:	eb 07                	jmp    4ca8f8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb87e>
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    rax,[rip+0xe97107]        # 13619ff <IID_IUnknown@@Base+0x43ff>
  4ca8f8:	48 89 c1             	mov    rcx,rax
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    rdx,[rip+0xe98bde]        # 13634e0 <IID_IUnknown@@Base+0x5ee0>
  4ca902:	48 8d 35 fb 70 e9 00 	lea    rsi,[rip+0xe970fb]        # 1361a04 <IID_IUnknown@@Base+0x4404>
  4ca909:	bf 03 00 00 01       	mov    edi,0x1000003
  4ca90e:	b8 00 00 00 00       	mov    eax,0x0
  4ca913:	e8 84 59 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca918:	b8 00 00 00 00       	mov    eax,0x0
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb970>
  4ca922:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca926:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ca929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca92d:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ca933:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca937:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  4ca93a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca93e:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  4ca944:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca948:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca94b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  4ca951:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca955:	48 8d 50 20          	lea    rdx,[rax+0x20]
  4ca959:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca95d:	48 05 ac 00 00 00    	add    rax,0xac
  4ca963:	48 89 d6             	mov    rsi,rdx
  4ca966:	48 89 c7             	mov    rdi,rax
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8 <strcpy@plt>
  4ca96e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca972:	48 05 ac 00 00 00    	add    rax,0xac
  4ca978:	ba 00 00 00 00       	mov    edx,0x0
  4ca97d:	48 89 c6             	mov    rsi,rax
  4ca980:	48 8b 05 61 20 9c 01 	mov    rax,QWORD PTR [rip+0x19c2061]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca987:	48 89 c7             	mov    rdi,rax
  4ca98a:	e8 db 86 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca98f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca993:	89 82 cc 00 00 00    	mov    DWORD PTR [rdx+0xcc],eax
  4ca999:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca99d:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9a3:	48 89 c7             	mov    rdi,rax
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbef9e>
  4ca9ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9af:	48 8d 48 50          	lea    rcx,[rax+0x50]
  4ca9b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9b7:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9bd:	ba 4f 00 00 00       	mov    edx,0x4f
  4ca9c2:	48 89 ce             	mov    rsi,rcx
  4ca9c5:	48 89 c7             	mov    rdi,rax
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008 <strncpy@plt>
  4ca9cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9d1:	0f b7 40 4e          	movzx  eax,WORD PTR [rax+0x4e]
  4ca9d5:	0f b7 c0             	movzx  eax,ax
  4ca9d8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca9dc:	48 98                	cdqe
  4ca9de:	c6 84 02 58 10 00 00 	mov    BYTE PTR [rdx+rax*1+0x1058],0x0
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9ea:	48 83 c4 38          	add    rsp,0x38
  4ca9ee:	5b                   	pop    rbx
  4ca9ef:	41 5c                	pop    r12
  4ca9f1:	41 5d                	pop    r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret

# gs-disengage-reset-gate-static-r1-20261029/disengage-state-and-recovery.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b0931 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7f063>:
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

# gs-disengage-reset-gate-static-r1-20261029/maintenance-outer-gate.asm

recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005b0782 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7eeb4>:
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
