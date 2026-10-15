
--- call site ---
  4e182e:	e8 d3 30 ff ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  4e1833:	85 c0                	test   eax,eax
  4e1835:	74 07                	je     4e183e <_ZN12KNpcTemplateD1Ev@@Base+0x9094>
  4e1837:	b8 01 00 00 00       	mov    eax,0x1
  4e183c:	eb 05                	jmp    4e1843 <_ZN12KNpcTemplateD1Ev@@Base+0x9099>
  4e183e:	b8 00 00 00 00       	mov    eax,0x0
  4e1843:	84 c0                	test   al,al
  4e1845:	0f 84 91 00 00 00    	je     4e18dc <_ZN12KNpcTemplateD1Ev@@Base+0x9132>
  4e184b:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  4e184f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e1853:	ba 04 00 00 00       	mov    edx,0x4
  4e1858:	48 89 ce             	mov    rsi,rcx
  4e185b:	48 89 c7             	mov    rdi,rax
  4e185e:	e8 7f e2 ff ff       	call   4dfae2 <_ZN12KNpcTemplateD1Ev@@Base+0x7338>
  4e1863:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e1867:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e186e:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e1874:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e187a:	b9 00 00 00 00       	mov    ecx,0x0
  4e187f:	ba 00 00 00 00       	mov    edx,0x0
  4e1884:	be 10 00 00 00       	mov    esi,0x10
  4e1889:	48 89 c7             	mov    rdi,rax
  4e188c:	e8 1f 99 0c 00       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  4e1891:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  4e1894:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e1898:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e189f:	00 
  4e18a0:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e18a7:	00 
  4e18a8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e18af:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e18b5:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e18bb:	b9 00 00 00 00       	mov    ecx,0x0
  4e18c0:	be 09 00 00 00       	mov    esi,0x9
  4e18c5:	48 89 c7             	mov    rdi,rax
  4e18c8:	e8 85 b1 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e18cd:	eb 0d                	jmp    4e18dc <_ZN12KNpcTemplateD1Ev@@Base+0x9132>
  4e18cf:	90                   	nop
  4e18d0:	eb 0a                	jmp    4e18dc <_ZN12KNpcTemplateD1Ev@@Base+0x9132>
  4e18d2:	90                   	nop
  4e18d3:	eb 07                	jmp    4e18dc <_ZN12KNpcTemplateD1Ev@@Base+0x9132>

--- call site ---
  4e58bf:	89 90 94 2a 09 00    	mov    DWORD PTR [rax+0x92a94],edx
  4e58c5:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4e58c8:	83 f8 02             	cmp    eax,0x2
  4e58cb:	74 1a                	je     4e58e7 <_ZN12KNpcTemplateD1Ev@@Base+0xd13d>
  4e58cd:	83 f8 03             	cmp    eax,0x3
  4e58d0:	74 25                	je     4e58f7 <_ZN12KNpcTemplateD1Ev@@Base+0xd14d>
  4e58d2:	83 f8 01             	cmp    eax,0x1
  4e58d5:	75 30                	jne    4e5907 <_ZN12KNpcTemplateD1Ev@@Base+0xd15d>
  4e58d7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e58db:	c7 80 48 18 00 00 c8 	mov    DWORD PTR [rax+0x1848],0xc8
  4e58e2:	00 00 00 
  4e58e5:	eb 2e                	jmp    4e5915 <_ZN12KNpcTemplateD1Ev@@Base+0xd16b>
  4e58e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e58eb:	c7 80 48 18 00 00 90 	mov    DWORD PTR [rax+0x1848],0x190
  4e58f2:	01 00 00 
  4e58f5:	eb 1e                	jmp    4e5915 <_ZN12KNpcTemplateD1Ev@@Base+0xd16b>
  4e58f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e58fb:	c7 80 48 18 00 00 20 	mov    DWORD PTR [rax+0x1848],0x320
  4e5902:	03 00 00 
  4e5905:	eb 0e                	jmp    4e5915 <_ZN12KNpcTemplateD1Ev@@Base+0xd16b>
  4e5907:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e590b:	c7 80 48 18 00 00 64 	mov    DWORD PTR [rax+0x1848],0x64
  4e5912:	00 00 00 
  4e5915:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4e5918:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e591c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e5923:	00 
  4e5924:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e592b:	00 
  4e592c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e5933:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e5939:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e593f:	b9 00 00 00 00       	mov    ecx,0x0
  4e5944:	be 0f 00 00 00       	mov    esi,0xf
  4e5949:	48 89 c7             	mov    rdi,rax
  4e594c:	e8 01 71 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e5951:	eb 1c                	jmp    4e596f <_ZN12KNpcTemplateD1Ev@@Base+0xd1c5>
  4e5953:	90                   	nop
  4e5954:	eb 19                	jmp    4e596f <_ZN12KNpcTemplateD1Ev@@Base+0xd1c5>
  4e5956:	90                   	nop
  4e5957:	eb 16                	jmp    4e596f <_ZN12KNpcTemplateD1Ev@@Base+0xd1c5>

--- call site ---
  4e5b77:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4e5b7a:	83 f8 02             	cmp    eax,0x2
  4e5b7d:	74 1a                	je     4e5b99 <_ZN12KNpcTemplateD1Ev@@Base+0xd3ef>
  4e5b7f:	83 f8 03             	cmp    eax,0x3
  4e5b82:	74 25                	je     4e5ba9 <_ZN12KNpcTemplateD1Ev@@Base+0xd3ff>
  4e5b84:	83 f8 01             	cmp    eax,0x1
  4e5b87:	75 30                	jne    4e5bb9 <_ZN12KNpcTemplateD1Ev@@Base+0xd40f>
  4e5b89:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e5b8d:	c7 80 48 18 00 00 c8 	mov    DWORD PTR [rax+0x1848],0xc8
  4e5b94:	00 00 00 
  4e5b97:	eb 2e                	jmp    4e5bc7 <_ZN12KNpcTemplateD1Ev@@Base+0xd41d>
  4e5b99:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e5b9d:	c7 80 48 18 00 00 90 	mov    DWORD PTR [rax+0x1848],0x190
  4e5ba4:	01 00 00 
  4e5ba7:	eb 1e                	jmp    4e5bc7 <_ZN12KNpcTemplateD1Ev@@Base+0xd41d>
  4e5ba9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e5bad:	c7 80 48 18 00 00 20 	mov    DWORD PTR [rax+0x1848],0x320
  4e5bb4:	03 00 00 
  4e5bb7:	eb 0e                	jmp    4e5bc7 <_ZN12KNpcTemplateD1Ev@@Base+0xd41d>
  4e5bb9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e5bbd:	c7 80 48 18 00 00 64 	mov    DWORD PTR [rax+0x1848],0x64
  4e5bc4:	00 00 00 
  4e5bc7:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  4e5bca:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  4e5bcd:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4e5bd0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e5bd4:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e5bdb:	00 
  4e5bdc:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e5be3:	00 
  4e5be4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e5beb:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e5bf1:	41 89 d8             	mov    r8d,ebx
  4e5bf4:	be 0f 00 00 00       	mov    esi,0xf
  4e5bf9:	48 89 c7             	mov    rdi,rax
  4e5bfc:	e8 51 6e 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e5c01:	b8 00 00 00 00       	mov    eax,0x0
  4e5c06:	48 83 c4 68          	add    rsp,0x68
  4e5c0a:	5b                   	pop    rbx
  4e5c0b:	c9                   	leave
  4e5c0c:	c3                   	ret

--- call site ---
  4e6565:	0f 85 e4 00 00 00    	jne    4e664f <_ZN12KNpcTemplateD1Ev@@Base+0xdea5>
  4e656b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e656f:	0f b7 40 74          	movzx  eax,WORD PTR [rax+0x74]
  4e6573:	66 83 f8 62          	cmp    ax,0x62
  4e6577:	0f 8f d5 00 00 00    	jg     4e6652 <_ZN12KNpcTemplateD1Ev@@Base+0xdea8>
  4e657d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e6581:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  4e6584:	83 f8 64             	cmp    eax,0x64
  4e6587:	0f 8e c8 00 00 00    	jle    4e6655 <_ZN12KNpcTemplateD1Ev@@Base+0xdeab>
  4e658d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e6591:	be 01 00 00 00       	mov    esi,0x1
  4e6596:	48 89 c7             	mov    rdi,rax
  4e6599:	e8 e5 c6 00 00       	call   4f2c83 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9e01>
  4e659e:	85 c0                	test   eax,eax
  4e65a0:	0f 94 c0             	sete   al
  4e65a3:	84 c0                	test   al,al
  4e65a5:	0f 85 ad 00 00 00    	jne    4e6658 <_ZN12KNpcTemplateD1Ev@@Base+0xdeae>
  4e65ab:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4e65ae:	89 c7                	mov    edi,eax
  4e65b0:	e8 f7 90 64 00       	call   b2f6ac <_ZN12KPetObserverD1Ev@@Base+0x115c>
  4e65b5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e65b9:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4e65be:	75 40                	jne    4e6600 <_ZN12KNpcTemplateD1Ev@@Base+0xde56>
  4e65c0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4e65c4:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e65cb:	00 
  4e65cc:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e65d3:	00 
  4e65d4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e65db:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e65e1:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e65e7:	b9 00 00 00 00       	mov    ecx,0x0
  4e65ec:	ba 00 00 00 00       	mov    edx,0x0
  4e65f1:	be 01 00 00 00       	mov    esi,0x1
  4e65f6:	48 89 c7             	mov    rdi,rax
  4e65f9:	e8 54 64 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e65fe:	eb 59                	jmp    4e6659 <_ZN12KNpcTemplateD1Ev@@Base+0xdeaf>
  4e6600:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e6604:	48 89 c7             	mov    rdi,rax
  4e6607:	e8 be 38 fd ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4e660c:	89 c2                	mov    edx,eax

--- call site ---
  4e65ab:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4e65ae:	89 c7                	mov    edi,eax
  4e65b0:	e8 f7 90 64 00       	call   b2f6ac <_ZN12KPetObserverD1Ev@@Base+0x115c>
  4e65b5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e65b9:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4e65be:	75 40                	jne    4e6600 <_ZN12KNpcTemplateD1Ev@@Base+0xde56>
  4e65c0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4e65c4:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e65cb:	00 
  4e65cc:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e65d3:	00 
  4e65d4:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e65db:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e65e1:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e65e7:	b9 00 00 00 00       	mov    ecx,0x0
  4e65ec:	ba 00 00 00 00       	mov    edx,0x0
  4e65f1:	be 01 00 00 00       	mov    esi,0x1
  4e65f6:	48 89 c7             	mov    rdi,rax
  4e65f9:	e8 54 64 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e65fe:	eb 59                	jmp    4e6659 <_ZN12KNpcTemplateD1Ev@@Base+0xdeaf>
  4e6600:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e6604:	48 89 c7             	mov    rdi,rax
  4e6607:	e8 be 38 fd ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  4e660c:	89 c2                	mov    edx,eax
  4e660e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4e6612:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  4e6619:	00 
  4e661a:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4e6621:	00 
  4e6622:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4e6629:	41 b9 00 00 00 00    	mov    r9d,0x0
  4e662f:	41 b8 00 00 00 00    	mov    r8d,0x0
  4e6635:	b9 00 00 00 00       	mov    ecx,0x0
  4e663a:	be 1b 00 00 00       	mov    esi,0x1b
  4e663f:	48 89 c7             	mov    rdi,rax
  4e6642:	e8 0b 64 0c 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  4e6647:	eb 10                	jmp    4e6659 <_ZN12KNpcTemplateD1Ev@@Base+0xdeaf>
  4e6649:	90                   	nop
  4e664a:	eb 0d                	jmp    4e6659 <_ZN12KNpcTemplateD1Ev@@Base+0xdeaf>
  4e664c:	90                   	nop
  4e664d:	eb 0a                	jmp    4e6659 <_ZN12KNpcTemplateD1Ev@@Base+0xdeaf>

--- call site ---
  51021e:	84 c0                	test   al,al
  510220:	0f 84 fe 00 00 00    	je     510324 <_ZN15KPlayerEventManD1Ev@@Base+0x2ce>
  510226:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  51022a:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  510231:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  510235:	0f b6 55 b0          	movzx  edx,BYTE PTR [rbp-0x50]
  510239:	88 50 18             	mov    BYTE PTR [rax+0x18],dl
  51023c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  510240:	48 05 c0 01 00 00    	add    rax,0x1c0
  510246:	be 11 00 00 00       	mov    esi,0x11
  51024b:	48 89 c7             	mov    rdi,rax
  51024e:	e8 e7 45 fc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  510253:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  510256:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  51025a:	78 69                	js     5102c5 <_ZN15KPlayerEventManD1Ev@@Base+0x26f>
  51025c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  510260:	48 05 c0 01 00 00    	add    rax,0x1c0
  510266:	b9 01 00 00 00       	mov    ecx,0x1
  51026b:	ba 00 00 00 00       	mov    edx,0x0
  510270:	be 11 00 00 00       	mov    esi,0x11
  510275:	48 89 c7             	mov    rdi,rax
  510278:	e8 63 a9 0f 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  51027d:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  510280:	0f be 55 b0          	movsx  edx,BYTE PTR [rbp-0x50]
  510284:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  510288:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  51028f:	00 
  510290:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  510297:	00 
  510298:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  51029f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5102a5:	41 89 c8             	mov    r8d,ecx
  5102a8:	b9 01 00 00 00       	mov    ecx,0x1
  5102ad:	be 11 00 00 00       	mov    esi,0x11
  5102b2:	48 89 c7             	mov    rdi,rax
  5102b5:	e8 98 c7 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5102ba:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5102be:	c7 40 1c 01 00 00 00 	mov    DWORD PTR [rax+0x1c],0x1
  5102c5:	48 8d 3d 54 89 e5 00 	lea    rdi,[rip+0xe58954]        # 1368c20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x5720>
  5102cc:	e8 3a 65 a4 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  5102d1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax

--- call site ---
  51098c:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  510992:	8b 9d 78 ff ff ff    	mov    ebx,DWORD PTR [rbp-0x88]
  510998:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  51099e:	89 de                	mov    esi,ebx
  5109a0:	89 c7                	mov    edi,eax
  5109a2:	e8 da 63 00 00       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5109a7:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5109aa:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5109ad:	be 40 00 00 00       	mov    esi,0x40
  5109b2:	89 c7                	mov    edi,eax
  5109b4:	e8 22 65 00 00       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  5109b9:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5109bc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5109c0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5109c3:	89 d6                	mov    esi,edx
  5109c5:	48 89 c7             	mov    rdi,rax
  5109c8:	e8 e1 fb 0e 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5109cd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5109d1:	48 89 c7             	mov    rdi,rax
  5109d4:	e8 f1 94 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5109d9:	89 c1                	mov    ecx,eax
  5109db:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5109e2:	0f b6 40 0c          	movzx  eax,BYTE PTR [rax+0xc]
  5109e6:	0f be d0             	movsx  edx,al
  5109e9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5109ed:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5109f4:	00 
  5109f5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5109fc:	00 
  5109fd:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510a04:	41 b9 00 00 00 00    	mov    r9d,0x0
  510a0a:	41 89 c8             	mov    r8d,ecx
  510a0d:	b9 01 00 00 00       	mov    ecx,0x1
  510a12:	be 11 00 00 00       	mov    esi,0x11
  510a17:	48 89 c7             	mov    rdi,rax
  510a1a:	e8 33 c0 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510a1f:	e9 af 00 00 00       	jmp    510ad3 <_ZN15KPlayerEventManD1Ev@@Base+0xa7d>
  510a24:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510a28:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510a2f:	00 
  510a30:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0

--- call site ---
  5109c3:	89 d6                	mov    esi,edx
  5109c5:	48 89 c7             	mov    rdi,rax
  5109c8:	e8 e1 fb 0e 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  5109cd:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5109d1:	48 89 c7             	mov    rdi,rax
  5109d4:	e8 f1 94 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5109d9:	89 c1                	mov    ecx,eax
  5109db:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5109e2:	0f b6 40 0c          	movzx  eax,BYTE PTR [rax+0xc]
  5109e6:	0f be d0             	movsx  edx,al
  5109e9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5109ed:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5109f4:	00 
  5109f5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5109fc:	00 
  5109fd:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510a04:	41 b9 00 00 00 00    	mov    r9d,0x0
  510a0a:	41 89 c8             	mov    r8d,ecx
  510a0d:	b9 01 00 00 00       	mov    ecx,0x1
  510a12:	be 11 00 00 00       	mov    esi,0x11
  510a17:	48 89 c7             	mov    rdi,rax
  510a1a:	e8 33 c0 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510a1f:	e9 af 00 00 00       	jmp    510ad3 <_ZN15KPlayerEventManD1Ev@@Base+0xa7d>
  510a24:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510a28:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510a2f:	00 
  510a30:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  510a37:	00 
  510a38:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510a3f:	41 b9 00 00 00 00    	mov    r9d,0x0
  510a45:	41 b8 00 00 00 00    	mov    r8d,0x0
  510a4b:	b9 00 00 00 00       	mov    ecx,0x0
  510a50:	ba 00 00 00 00       	mov    edx,0x0
  510a55:	be 01 00 00 00       	mov    esi,0x1
  510a5a:	48 89 c7             	mov    rdi,rax
  510a5d:	e8 f0 bf 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510a62:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  510a66:	c6 80 2d 5b 00 00 01 	mov    BYTE PTR [rax+0x5b2d],0x1
  510a6d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510a71:	48 89 c7             	mov    rdi,rax
  510a74:	e8 51 94 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>

--- call site ---
  510bc2:	8b 95 64 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9c]
  510bc8:	8b 9d 68 ff ff ff    	mov    ebx,DWORD PTR [rbp-0x98]
  510bce:	8b 85 6c ff ff ff    	mov    eax,DWORD PTR [rbp-0x94]
  510bd4:	89 de                	mov    esi,ebx
  510bd6:	89 c7                	mov    edi,eax
  510bd8:	e8 a4 61 00 00       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  510bdd:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  510be0:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  510be3:	be 40 00 00 00       	mov    esi,0x40
  510be8:	89 c7                	mov    edi,eax
  510bea:	e8 ec 62 00 00       	call   516edb <_ZN15KPlayerEventManD1Ev@@Base+0x6e85>
  510bef:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  510bf2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  510bf6:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  510bf9:	89 d6                	mov    esi,edx
  510bfb:	48 89 c7             	mov    rdi,rax
  510bfe:	e8 ab f9 0e 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  510c03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510c07:	48 89 c7             	mov    rdi,rax
  510c0a:	e8 bb 92 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  510c0f:	89 c1                	mov    ecx,eax
  510c11:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  510c18:	0f b6 40 0c          	movzx  eax,BYTE PTR [rax+0xc]
  510c1c:	0f be d0             	movsx  edx,al
  510c1f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  510c23:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510c2a:	00 
  510c2b:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  510c32:	00 
  510c33:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510c3a:	41 b9 00 00 00 00    	mov    r9d,0x0
  510c40:	41 89 c8             	mov    r8d,ecx
  510c43:	b9 00 00 00 00       	mov    ecx,0x0
  510c48:	be 11 00 00 00       	mov    esi,0x11
  510c4d:	48 89 c7             	mov    rdi,rax
  510c50:	e8 fd bd 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510c55:	e9 99 00 00 00       	jmp    510cf3 <_ZN15KPlayerEventManD1Ev@@Base+0xc9d>
  510c5a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  510c5e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510c65:	00 
  510c66:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0

--- call site ---
  510bf9:	89 d6                	mov    esi,edx
  510bfb:	48 89 c7             	mov    rdi,rax
  510bfe:	e8 ab f9 0e 00       	call   6005ae <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x101a>
  510c03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510c07:	48 89 c7             	mov    rdi,rax
  510c0a:	e8 bb 92 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  510c0f:	89 c1                	mov    ecx,eax
  510c11:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  510c18:	0f b6 40 0c          	movzx  eax,BYTE PTR [rax+0xc]
  510c1c:	0f be d0             	movsx  edx,al
  510c1f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  510c23:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510c2a:	00 
  510c2b:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  510c32:	00 
  510c33:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510c3a:	41 b9 00 00 00 00    	mov    r9d,0x0
  510c40:	41 89 c8             	mov    r8d,ecx
  510c43:	b9 00 00 00 00       	mov    ecx,0x0
  510c48:	be 11 00 00 00       	mov    esi,0x11
  510c4d:	48 89 c7             	mov    rdi,rax
  510c50:	e8 fd bd 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510c55:	e9 99 00 00 00       	jmp    510cf3 <_ZN15KPlayerEventManD1Ev@@Base+0xc9d>
  510c5a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  510c5e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  510c65:	00 
  510c66:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  510c6d:	00 
  510c6e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  510c75:	41 b9 00 00 00 00    	mov    r9d,0x0
  510c7b:	41 b8 00 00 00 00    	mov    r8d,0x0
  510c81:	b9 00 00 00 00       	mov    ecx,0x0
  510c86:	ba 00 00 00 00       	mov    edx,0x0
  510c8b:	be 01 00 00 00       	mov    esi,0x1
  510c90:	48 89 c7             	mov    rdi,rax
  510c93:	e8 ba bd 09 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  510c98:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  510c9f:	c6 40 0d 01          	mov    BYTE PTR [rax+0xd],0x1
  510ca3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  510ca7:	48 89 c7             	mov    rdi,rax
  510caa:	e8 1b 92 fa ff       	call   4b9eca <Decrypt@@Base+0xc6fb>

--- call site ---
  566d69:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  566d6d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  566d72:	75 0a                	jne    566d7e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x354b0>
  566d74:	b8 00 00 00 00       	mov    eax,0x0
  566d79:	e9 81 00 00 00       	jmp    566dff <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35531>
  566d7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d82:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  566d85:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  566d88:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  566d8c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  566d8f:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  566d92:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  566d95:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  566d98:	48 8d 5d dc          	lea    rbx,[rbp-0x24]
  566d9c:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  566da0:	41 b9 60 00 00 00    	mov    r9d,0x60
  566da6:	49 89 d8             	mov    r8,rbx
  566da9:	89 c6                	mov    esi,eax
  566dab:	48 8b 05 36 5c 92 01 	mov    rax,QWORD PTR [rip+0x1925c36]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  566db2:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  566db9:	e8 f6 a4 0d 00       	call   6412b4 <_ZN11KResListSvrD1Ev@@Base+0x17104>
  566dbe:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dc2:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  566dc5:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  566dc8:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  566dcb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dcf:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  566dd6:	00 
  566dd7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  566dde:	00 
  566ddf:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  566de6:	41 b9 00 00 00 00    	mov    r9d,0x0
  566dec:	41 89 d8             	mov    r8d,ebx
  566def:	be 02 00 00 00       	mov    esi,0x2
  566df4:	48 89 c7             	mov    rdi,rax
  566df7:	e8 56 5c 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  566dfc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  566dff:	48 83 c4 68          	add    rsp,0x68
  566e03:	5b                   	pop    rbx
  566e04:	c9                   	leave
  566e05:	c3                   	ret

--- call site ---
  567047:	48 8b 05 7a 74 92 01 	mov    rax,QWORD PTR [rip+0x192747a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  56704e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  567055:	89 d6                	mov    esi,edx
  567057:	48 89 c7             	mov    rdi,rax
  56705a:	e8 cf 43 f5 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  56705f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  567063:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  567068:	74 0d                	je     567077 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x357a9>
  56706a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  56706e:	8b 80 00 0f 00 00    	mov    eax,DWORD PTR [rax+0xf00]
  567074:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  567077:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  56707a:	c9                   	leave
  56707b:	c3                   	ret
  56707c:	55                   	push   rbp
  56707d:	48 89 e5             	mov    rbp,rsp
  567080:	48 83 ec 50          	sub    rsp,0x50
  567084:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  567088:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  56708c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  567090:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  567097:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  56709c:	74 3e                	je     5670dc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3580e>
  56709e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5670a2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5670a9:	00 
  5670aa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5670b1:	00 
  5670b2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5670b9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5670bf:	41 b8 00 00 00 00    	mov    r8d,0x0
  5670c5:	b9 00 00 00 00       	mov    ecx,0x0
  5670ca:	ba 00 00 00 00       	mov    edx,0x0
  5670cf:	be 01 00 00 00       	mov    esi,0x1
  5670d4:	48 89 c7             	mov    rdi,rax
  5670d7:	e8 76 59 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5670dc:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5670df:	c9                   	leave
  5670e0:	c3                   	ret
  5670e1:	90                   	nop
  5670e2:	55                   	push   rbp

--- call site ---
  567324:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  567327:	7c 0b                	jl     567334 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35a66>
  567329:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  56732c:	83 c0 10             	add    eax,0x10
  56732f:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  567332:	7d 78                	jge    5673ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35ade>
  567334:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  567337:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  56733a:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  56733d:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  567340:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  567344:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  567347:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  56734b:	48 8d 5d c8          	lea    rbx,[rbp-0x38]
  56734f:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  567353:	49 89 f9             	mov    r9,rdi
  567356:	41 89 f0             	mov    r8d,esi
  567359:	89 c6                	mov    esi,eax
  56735b:	48 8b 05 86 56 92 01 	mov    rax,QWORD PTR [rip+0x1925686]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  567362:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  567369:	e8 3c ac 0d 00       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  56736e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  567372:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  567375:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  567378:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  56737b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  56737f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  567386:	00 
  567387:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  56738e:	00 
  56738f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  567396:	41 b9 00 00 00 00    	mov    r9d,0x0
  56739c:	41 89 d8             	mov    r8d,ebx
  56739f:	be 02 00 00 00       	mov    esi,0x2
  5673a4:	48 89 c7             	mov    rdi,rax
  5673a7:	e8 a6 56 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5673ac:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  5673b3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5673b6:	48 83 c4 78          	add    rsp,0x78
  5673ba:	5b                   	pop    rbx
  5673bb:	c9                   	leave

--- call site ---
  56778a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  56778e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  567791:	48 83 c0 18          	add    rax,0x18
  567795:	48 8b 00             	mov    rax,QWORD PTR [rax]
  567798:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  56779b:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  56779f:	be 01 00 00 00       	mov    esi,0x1
  5677a4:	48 89 cf             	mov    rdi,rcx
  5677a7:	ff d0                	call   rax
  5677a9:	83 e0 02             	and    eax,0x2
  5677ac:	85 c0                	test   eax,eax
  5677ae:	0f 95 c0             	setne  al
  5677b1:	84 c0                	test   al,al
  5677b3:	74 5c                	je     567811 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35f43>
  5677b5:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5677b8:	89 c2                	mov    edx,eax
  5677ba:	c1 e2 10             	shl    edx,0x10
  5677bd:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5677c0:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5677c3:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5677ca:	48 89 c7             	mov    rdi,rax
  5677cd:	e8 f8 26 f5 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5677d2:	89 c2                	mov    edx,eax
  5677d4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5677db:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5677e2:	00 
  5677e3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5677ea:	00 
  5677eb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5677f2:	41 b9 00 00 00 00    	mov    r9d,0x0
  5677f8:	41 89 d8             	mov    r8d,ebx
  5677fb:	89 d1                	mov    ecx,edx
  5677fd:	ba ff ff ff ff       	mov    edx,0xffffffff
  567802:	be 03 00 00 00       	mov    esi,0x3
  567807:	48 89 c7             	mov    rdi,rax
  56780a:	e8 43 52 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  56780f:	eb 5a                	jmp    56786b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35f9d>
  567811:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  567814:	89 c2                	mov    edx,eax
  567816:	c1 e2 10             	shl    edx,0x10
  567819:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]

--- call site ---
  5677d4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  5677db:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5677e2:	00 
  5677e3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5677ea:	00 
  5677eb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5677f2:	41 b9 00 00 00 00    	mov    r9d,0x0
  5677f8:	41 89 d8             	mov    r8d,ebx
  5677fb:	89 d1                	mov    ecx,edx
  5677fd:	ba ff ff ff ff       	mov    edx,0xffffffff
  567802:	be 03 00 00 00       	mov    esi,0x3
  567807:	48 89 c7             	mov    rdi,rax
  56780a:	e8 43 52 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  56780f:	eb 5a                	jmp    56786b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x35f9d>
  567811:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  567814:	89 c2                	mov    edx,eax
  567816:	c1 e2 10             	shl    edx,0x10
  567819:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  56781c:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  56781f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  567826:	48 89 c7             	mov    rdi,rax
  567829:	e8 9c 26 f5 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  56782e:	89 c2                	mov    edx,eax
  567830:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  567837:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  56783e:	00 
  56783f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  567846:	00 
  567847:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  56784e:	41 b9 00 00 00 00    	mov    r9d,0x0
  567854:	41 89 d8             	mov    r8d,ebx
  567857:	89 d1                	mov    ecx,edx
  567859:	ba ff ff ff ff       	mov    edx,0xffffffff
  56785e:	be 03 00 00 00       	mov    esi,0x3
  567863:	48 89 c7             	mov    rdi,rax
  567866:	e8 e7 51 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  56786b:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  567872:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  567875:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  56787c:	5b                   	pop    rbx
  56787d:	c9                   	leave

--- call site ---
  59521e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  595222:	e8 7d 4e f3 ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  595227:	89 c3                	mov    ebx,eax
  595229:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  59522d:	48 89 c7             	mov    rdi,rax
  595230:	e8 35 84 fd ff       	call   56d66a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd9c>
  595235:	39 c3                	cmp    ebx,eax
  595237:	0f 9c c0             	setl   al
  59523a:	84 c0                	test   al,al
  59523c:	74 6a                	je     5952a8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x639da>
  59523e:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  595242:	48 89 c7             	mov    rdi,rax
  595245:	e8 f2 83 fd ff       	call   56d63c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd6e>
  59524a:	89 c3                	mov    ebx,eax
  59524c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  595250:	48 89 c7             	mov    rdi,rax
  595253:	e8 fa 83 fd ff       	call   56d652 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd84>
  595258:	c1 e0 10             	shl    eax,0x10
  59525b:	01 c3                	add    ebx,eax
  59525d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  595261:	48 89 c7             	mov    rdi,rax
  595264:	e8 61 4c f2 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  595269:	89 c2                	mov    edx,eax
  59526b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  59526f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  595276:	00 
  595277:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  59527e:	00 
  59527f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  595286:	41 b9 00 00 00 00    	mov    r9d,0x0
  59528c:	41 89 d8             	mov    r8d,ebx
  59528f:	89 d1                	mov    ecx,edx
  595291:	ba ff ff ff ff       	mov    edx,0xffffffff
  595296:	be 19 00 00 00       	mov    esi,0x19
  59529b:	48 89 c7             	mov    rdi,rax
  59529e:	e8 af 77 01 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5952a3:	e9 15 02 00 00       	jmp    5954bd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63bef>
  5952a8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5952ac:	48 89 c7             	mov    rdi,rax
  5952af:	e8 3a 4c f2 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5952b4:	85 c0                	test   eax,eax

--- call site ---
  595435:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  595438:	7c 0b                	jl     595445 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63b77>
  59543a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  59543d:	83 c0 10             	add    eax,0x10
  595440:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  595443:	7d 78                	jge    5954bd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63bef>
  595445:	8b 75 a0             	mov    esi,DWORD PTR [rbp-0x60]
  595448:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  59544b:	8b 55 a8             	mov    edx,DWORD PTR [rbp-0x58]
  59544e:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  595451:	48 8d 7d 94          	lea    rdi,[rbp-0x6c]
  595455:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  595458:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  59545c:	48 8d 5d 90          	lea    rbx,[rbp-0x70]
  595460:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  595464:	49 89 f9             	mov    r9,rdi
  595467:	41 89 f0             	mov    r8d,esi
  59546a:	89 c6                	mov    esi,eax
  59546c:	48 8b 05 75 75 8f 01 	mov    rax,QWORD PTR [rip+0x18f7575]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  595473:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  59547a:	e8 2b cb 0a 00       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  59547f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  595483:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  595486:	8b 4d 90             	mov    ecx,DWORD PTR [rbp-0x70]
  595489:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  59548c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  595490:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  595497:	00 
  595498:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  59549f:	00 
  5954a0:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5954a7:	41 b9 00 00 00 00    	mov    r9d,0x0
  5954ad:	41 89 d8             	mov    r8d,ebx
  5954b0:	be 18 00 00 00       	mov    esi,0x18
  5954b5:	48 89 c7             	mov    rdi,rax
  5954b8:	e8 95 75 01 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5954bd:	b8 01 00 00 00       	mov    eax,0x1
  5954c2:	eb 1c                	jmp    5954e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x63c12>
  5954c4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5954c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  5954ce:	be 25 01 00 00       	mov    esi,0x125

--- call site ---
  59b9e6:	48 89 c7             	mov    rdi,rax
  59b9e9:	e8 e8 62 00 00       	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  59b9ee:	83 f8 07             	cmp    eax,0x7
  59b9f1:	74 18                	je     59ba0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a13d>
  59b9f3:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  59b9f7:	48 89 c7             	mov    rdi,rax
  59b9fa:	e8 d7 62 00 00       	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  59b9ff:	83 f8 08             	cmp    eax,0x8
  59ba02:	74 07                	je     59ba0b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a13d>
  59ba04:	b8 01 00 00 00       	mov    eax,0x1
  59ba09:	eb 05                	jmp    59ba10 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a142>
  59ba0b:	b8 00 00 00 00       	mov    eax,0x0
  59ba10:	84 c0                	test   al,al
  59ba12:	0f 84 a5 00 00 00    	je     59babd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a1ef>
  59ba18:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  59ba1b:	89 c2                	mov    edx,eax
  59ba1d:	c1 e2 10             	shl    edx,0x10
  59ba20:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  59ba23:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  59ba26:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  59ba2a:	48 89 c7             	mov    rdi,rax
  59ba2d:	e8 98 e4 f1 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  59ba32:	89 c2                	mov    edx,eax
  59ba34:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  59ba38:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  59ba3f:	00 
  59ba40:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  59ba47:	00 
  59ba48:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  59ba4f:	41 b9 00 00 00 00    	mov    r9d,0x0
  59ba55:	41 89 d8             	mov    r8d,ebx
  59ba58:	89 d1                	mov    ecx,edx
  59ba5a:	ba ff ff ff ff       	mov    edx,0xffffffff
  59ba5f:	be 03 00 00 00       	mov    esi,0x3
  59ba64:	48 89 c7             	mov    rdi,rax
  59ba67:	e8 e6 0f 01 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  59ba6c:	48 8b 05 55 2a 8f 01 	mov    rax,QWORD PTR [rip+0x18f2a55]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  59ba73:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  59ba76:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  59ba7a:	89 90 1c 0f 00 00    	mov    DWORD PTR [rax+0xf1c],edx
  59ba80:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]

--- call site ---
  59bc5d:	e8 a4 8c f3 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  59bc62:	85 c0                	test   eax,eax
  59bc64:	0f 95 c0             	setne  al
  59bc67:	84 c0                	test   al,al
  59bc69:	0f 84 a8 00 00 00    	je     59bd17 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a449>
  59bc6f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  59bc73:	48 8d 55 e8          	lea    rdx,[rbp-0x18]
  59bc77:	48 8d 4d ec          	lea    rcx,[rbp-0x14]
  59bc7b:	48 89 ce             	mov    rsi,rcx
  59bc7e:	48 89 c7             	mov    rdi,rax
  59bc81:	e8 04 40 06 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  59bc86:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  59bc89:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  59bc8c:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  59bc90:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  59bc94:	41 b9 00 02 00 00    	mov    r9d,0x200
  59bc9a:	49 89 d8             	mov    r8,rbx
  59bc9d:	89 c6                	mov    esi,eax
  59bc9f:	48 8b 05 42 0d 8f 01 	mov    rax,QWORD PTR [rip+0x18f0d42]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  59bca6:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  59bcad:	e8 02 56 0a 00       	call   6412b4 <_ZN11KResListSvrD1Ev@@Base+0x17104>
  59bcb2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  59bcb6:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  59bcb9:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  59bcbc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  59bcbf:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  59bcc3:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  59bcca:	00 
  59bccb:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  59bcd2:	00 
  59bcd3:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  59bcda:	41 b9 00 00 00 00    	mov    r9d,0x0
  59bce0:	41 89 d8             	mov    r8d,ebx
  59bce3:	be 02 00 00 00       	mov    esi,0x2
  59bce8:	48 89 c7             	mov    rdi,rax
  59bceb:	e8 62 0d 01 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  59bcf0:	eb 25                	jmp    59bd17 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x6a449>
  59bcf2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  59bcf6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  59bcf9:	48 05 b8 00 00 00    	add    rax,0xb8
  59bcff:	48 8b 00             	mov    rax,QWORD PTR [rax]

--- call site ---
  5a2997:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5a299b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a299f:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29a6:	f3 0f 10 40 7c       	movss  xmm0,DWORD PTR [rax+0x7c]
  5a29ab:	f3 0f 2c d8          	cvttss2si ebx,xmm0
  5a29af:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29b3:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29ba:	f3 0f 10 40 78       	movss  xmm0,DWORD PTR [rax+0x78]
  5a29bf:	f3 0f 2c c0          	cvttss2si eax,xmm0
  5a29c3:	89 de                	mov    esi,ebx
  5a29c5:	89 c7                	mov    edi,eax
  5a29c7:	e8 4c 37 f6 ff       	call   506118 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x12d72>
  5a29cc:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5a29cf:	83 7d ec 14          	cmp    DWORD PTR [rbp-0x14],0x14
  5a29d3:	7e 60                	jle    5a2a35 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x71167>
  5a29d5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a29d9:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  5a29dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29e0:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29e7:	f3 0f 10 40 5c       	movss  xmm0,DWORD PTR [rax+0x5c]
  5a29ec:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  5a29f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5a29f4:	48 8b 80 d0 00 00 00 	mov    rax,QWORD PTR [rax+0xd0]
  5a29fb:	f3 0f 10 40 58       	movss  xmm0,DWORD PTR [rax+0x58]
  5a2a00:	f3 0f 2c d0          	cvttss2si edx,xmm0
  5a2a04:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5a2a08:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5a2a0f:	00 
  5a2a10:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5a2a17:	00 
  5a2a18:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5a2a1f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5a2a25:	41 89 d8             	mov    r8d,ebx
  5a2a28:	be 02 00 00 00       	mov    esi,0x2
  5a2a2d:	48 89 c7             	mov    rdi,rax
  5a2a30:	e8 1d a0 00 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5a2a35:	b8 01 00 00 00       	mov    eax,0x1
  5a2a3a:	48 83 c4 58          	add    rsp,0x58
  5a2a3e:	5b                   	pop    rbx
  5a2a3f:	c9                   	leave
  5a2a40:	c3                   	ret

--- call site ---
  5aa9ac:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  5aa9af:	89 c2                	mov    edx,eax
  5aa9b1:	c1 fa 1f             	sar    edx,0x1f
  5aa9b4:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  5aa9b7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5aa9ba:	83 7d cc 64          	cmp    DWORD PTR [rbp-0x34],0x64
  5aa9be:	7e 09                	jle    5aa9c9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x790fb>
  5aa9c0:	c7 45 cc 64 00 00 00 	mov    DWORD PTR [rbp-0x34],0x64
  5aa9c7:	eb 0d                	jmp    5aa9d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79108>
  5aa9c9:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5aa9cd:	79 07                	jns    5aa9d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79108>
  5aa9cf:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5aa9d6:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5aa9d9:	8d 0c c5 00 00 00 00 	lea    ecx,[rax*8+0x0]
  5aa9e0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5aa9e5:	89 c8                	mov    eax,ecx
  5aa9e7:	f7 ea                	imul   edx
  5aa9e9:	c1 fa 05             	sar    edx,0x5
  5aa9ec:	89 c8                	mov    eax,ecx
  5aa9ee:	c1 f8 1f             	sar    eax,0x1f
  5aa9f1:	89 d1                	mov    ecx,edx
  5aa9f3:	29 c1                	sub    ecx,eax
  5aa9f5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa9f9:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5aaa00:	0f be d0             	movsx  edx,al
  5aaa03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa07:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5aaa0e:	00 
  5aaa0f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aaa16:	00 
  5aaa17:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aaa1e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aaa24:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aaa2a:	be 08 00 00 00       	mov    esi,0x8
  5aaa2f:	48 89 c7             	mov    rdi,rax
  5aaa32:	e8 1b 20 00 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5aaa37:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa3b:	be 02 00 00 00       	mov    esi,0x2
  5aaa40:	48 89 c7             	mov    rdi,rax
  5aaa43:	e8 76 c4 02 00       	call   5d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>
  5aaa48:	85 c0                	test   eax,eax

--- call site ---
  5ae956:	48 89 c6             	mov    rsi,rax
  5ae959:	48 8b 05 68 fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb68]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ae960:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5ae964:	e8 b7 e9 f1 ff       	call   4cd320 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe2a6>
  5ae969:	85 c0                	test   eax,eax
  5ae96b:	0f 94 c0             	sete   al
  5ae96e:	84 c0                	test   al,al
  5ae970:	74 07                	je     5ae979 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d0ab>
  5ae972:	b8 00 00 00 00       	mov    eax,0x0
  5ae977:	eb 73                	jmp    5ae9ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d11e>
  5ae979:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ae97d:	0f b7 80 a4 01 00 00 	movzx  eax,WORD PTR [rax+0x1a4]
  5ae984:	66 85 c0             	test   ax,ax
  5ae987:	78 0e                	js     5ae997 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d0c9>
  5ae989:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  5ae98e:	75 07                	jne    5ae997 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d0c9>
  5ae990:	b8 00 00 00 00       	mov    eax,0x0
  5ae995:	eb 55                	jmp    5ae9ec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7d11e>
  5ae997:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5ae99b:	48 05 a8 03 00 00    	add    rax,0x3a8
  5ae9a1:	be 0a 00 00 00       	mov    esi,0xa
  5ae9a6:	48 89 c7             	mov    rdi,rax
  5ae9a9:	e8 ce af 1b 00       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  5ae9ae:	89 c2                	mov    edx,eax
  5ae9b0:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  5ae9b3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ae9b7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5ae9be:	00 
  5ae9bf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5ae9c6:	00 
  5ae9c7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5ae9ce:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ae9d4:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ae9da:	be 1a 00 00 00       	mov    esi,0x1a
  5ae9df:	48 89 c7             	mov    rdi,rax
  5ae9e2:	e8 6b e0 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5ae9e7:	b8 00 00 00 00       	mov    eax,0x0
  5ae9ec:	c9                   	leave
  5ae9ed:	c3                   	ret
  5ae9ee:	55                   	push   rbp
  5ae9ef:	48 89 e5             	mov    rbp,rsp

--- call site ---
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

--- call site ---
  5b5108:	74 07                	je     5b5111 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83843>
  5b510a:	b8 06 00 00 00       	mov    eax,0x6
  5b510f:	eb 05                	jmp    5b5116 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83848>
  5b5111:	b8 07 00 00 00       	mov    eax,0x7
  5b5116:	48 8b 9d 58 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa8]
  5b511d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b5124:	41 b9 01 00 00 00    	mov    r9d,0x1
  5b512a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5130:	b9 00 00 00 00       	mov    ecx,0x0
  5b5135:	48 89 c2             	mov    rdx,rax
  5b5138:	be 0c 00 00 00       	mov    esi,0xc
  5b513d:	48 89 df             	mov    rdi,rbx
  5b5140:	e8 6b 60 ff ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5b5145:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b514c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b5152:	85 c0                	test   eax,eax
  5b5154:	0f 85 97 00 00 00    	jne    5b51f1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83923>
  5b515a:	bf 32 00 00 00       	mov    edi,0x32
  5b515f:	e8 9c f8 f1 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5b5164:	85 c0                	test   eax,eax
  5b5166:	0f 95 c0             	setne  al
  5b5169:	84 c0                	test   al,al
  5b516b:	74 43                	je     5b51b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x838e2>
  5b516d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5174:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b517b:	00 
  5b517c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b5183:	00 
  5b5184:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b518b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b5191:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5197:	b9 00 00 00 00       	mov    ecx,0x0
  5b519c:	ba 00 00 00 00       	mov    edx,0x0
  5b51a1:	be 07 00 00 00       	mov    esi,0x7
  5b51a6:	48 89 c7             	mov    rdi,rax
  5b51a9:	e8 a4 78 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b51ae:	eb 41                	jmp    5b51f1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83923>
  5b51b0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b51b7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b51be:	00 
  5b51bf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0

--- call site ---
  5b514c:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5b5152:	85 c0                	test   eax,eax
  5b5154:	0f 85 97 00 00 00    	jne    5b51f1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83923>
  5b515a:	bf 32 00 00 00       	mov    edi,0x32
  5b515f:	e8 9c f8 f1 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5b5164:	85 c0                	test   eax,eax
  5b5166:	0f 95 c0             	setne  al
  5b5169:	84 c0                	test   al,al
  5b516b:	74 43                	je     5b51b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x838e2>
  5b516d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5174:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b517b:	00 
  5b517c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b5183:	00 
  5b5184:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b518b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b5191:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5197:	b9 00 00 00 00       	mov    ecx,0x0
  5b519c:	ba 00 00 00 00       	mov    edx,0x0
  5b51a1:	be 07 00 00 00       	mov    esi,0x7
  5b51a6:	48 89 c7             	mov    rdi,rax
  5b51a9:	e8 a4 78 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b51ae:	eb 41                	jmp    5b51f1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83923>
  5b51b0:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b51b7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b51be:	00 
  5b51bf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b51c6:	00 
  5b51c7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b51ce:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b51d4:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b51da:	b9 00 00 00 00       	mov    ecx,0x0
  5b51df:	ba 00 00 00 00       	mov    edx,0x0
  5b51e4:	be 06 00 00 00       	mov    esi,0x6
  5b51e9:	48 89 c7             	mov    rdi,rax
  5b51ec:	e8 61 78 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b51f1:	b8 00 00 00 00       	mov    eax,0x0
  5b51f6:	e9 b1 03 00 00       	jmp    5b55ac <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83cde>
  5b51fb:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  5b5202:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5208:	be 81 01 00 00       	mov    esi,0x181

--- call site ---
  5b62f2:	0f 84 ae 00 00 00    	je     5b63a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ad8>
  5b62f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62fc:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b6302:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6306:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b6309:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b630d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b6310:	89 c6                	mov    esi,eax
  5b6312:	48 8b 05 cf 66 8d 01 	mov    rax,QWORD PTR [rip+0x18d66cf]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b6319:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b6320:	e8 e5 b0 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b6325:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6328:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5b632c:	7e 78                	jle    5b63a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ad8>
  5b632e:	48 8b 05 93 81 8d 01 	mov    rax,QWORD PTR [rip+0x18d8193]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6335:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b633c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5b633f:	89 d6                	mov    esi,edx
  5b6341:	48 89 c7             	mov    rdi,rax
  5b6344:	e8 e5 50 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b6349:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b634d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6352:	74 40                	je     5b6394 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ac6>
  5b6354:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b6358:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b635f:	00 
  5b6360:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b6367:	00 
  5b6368:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b636f:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b6375:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b637b:	b9 00 00 00 00       	mov    ecx,0x0
  5b6380:	ba 00 00 00 00       	mov    edx,0x0
  5b6385:	be 01 00 00 00       	mov    esi,0x1
  5b638a:	48 89 c7             	mov    rdi,rax
  5b638d:	e8 c0 66 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b6392:	eb 12                	jmp    5b63a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ad8>
  5b6394:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b6398:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b639e:	48 89 c7             	mov    rdi,rax
  5b63a1:	e8 0e aa f5 ff       	call   510db4 <_ZN15KPlayerEventManD1Ev@@Base+0xd5e>

--- call site ---
  5b6839:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b683d:	be 00 00 00 02       	mov    esi,0x2000000
  5b6842:	48 89 c7             	mov    rdi,rax
  5b6845:	e8 98 e0 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b684a:	85 c0                	test   eax,eax
  5b684c:	74 07                	je     5b6855 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f87>
  5b684e:	b8 9a 00 00 00       	mov    eax,0x9a
  5b6853:	eb 05                	jmp    5b685a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f8c>
  5b6855:	b8 99 00 00 00       	mov    eax,0x99
  5b685a:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b685e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b6865:	89 c6                	mov    esi,eax
  5b6867:	48 89 d7             	mov    rdi,rdx
  5b686a:	e8 cb df f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b686f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6872:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5b6875:	89 c2                	mov    edx,eax
  5b6877:	c1 e2 10             	shl    edx,0x10
  5b687a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b687e:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  5b6881:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5b6884:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6888:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b688e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6892:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6898:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b689c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b68a3:	00 
  5b68a4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b68ab:	00 
  5b68ac:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b68b3:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b68b9:	41 89 d8             	mov    r8d,ebx
  5b68bc:	be 02 00 00 00       	mov    esi,0x2
  5b68c1:	48 89 c7             	mov    rdi,rax
  5b68c4:	e8 89 61 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b68c9:	eb 12                	jmp    5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b68cb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b68cf:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b68d5:	48 89 c7             	mov    rdi,rax
  5b68d8:	e8 d7 a4 f5 ff       	call   510db4 <_ZN15KPlayerEventManD1Ev@@Base+0xd5e>

--- call site ---
  5b7c01:	be 01 00 00 00       	mov    esi,0x1
  5b7c06:	48 89 c7             	mov    rdi,rax
  5b7c09:	e8 dc 61 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7c0e:	eb 1f                	jmp    5b7c2f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86361>
  5b7c10:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7c17:	48 05 a8 71 08 00    	add    rax,0x871a8
  5b7c1d:	ba 01 00 00 00       	mov    edx,0x1
  5b7c22:	be 01 00 00 00       	mov    esi,0x1
  5b7c27:	48 89 c7             	mov    rdi,rax
  5b7c2a:	e8 bb 61 4d 00       	call   a8ddea <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9da0>
  5b7c2f:	0f b6 85 77 ff ff ff 	movzx  eax,BYTE PTR [rbp-0x89]
  5b7c36:	83 f0 01             	xor    eax,0x1
  5b7c39:	84 c0                	test   al,al
  5b7c3b:	74 29                	je     5b7c66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x86398>
  5b7c3d:	8b 95 10 ff ff ff    	mov    edx,DWORD PTR [rbp-0xf0]
  5b7c43:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c4a:	89 d1                	mov    ecx,edx
  5b7c4c:	ba 00 00 00 00       	mov    edx,0x0
  5b7c51:	48 89 c6             	mov    rsi,rax
  5b7c54:	48 8b 05 6d 68 8d 01 	mov    rax,QWORD PTR [rip+0x18d686d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b7c5b:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5b7c5f:	e8 d6 41 f1 ff       	call   4cbe3a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcdc0>
  5b7c64:	eb 41                	jmp    5b7ca7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x863d9>
  5b7c66:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  5b7c6d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b7c74:	00 
  5b7c75:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b7c7c:	00 
  5b7c7d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b7c84:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b7c8a:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b7c90:	b9 00 00 00 00       	mov    ecx,0x0
  5b7c95:	ba 00 00 00 00       	mov    edx,0x0
  5b7c9a:	be 09 00 00 00       	mov    esi,0x9
  5b7c9f:	48 89 c7             	mov    rdi,rax
  5b7ca2:	e8 ab 4d ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b7ca7:	44 0f b6 ad 77 ff ff 	movzx  r13d,BYTE PTR [rbp-0x89]
  5b7cae:	ff 
  5b7caf:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  5b7cb6:	48 89 c7             	mov    rdi,rax
  5b7cb9:	e8 66 b8 f2 ff       	call   4e3524 <_ZN12KNpcTemplateD1Ev@@Base+0xad7a>

--- call site ---
  5bd964:	b9 01 00 00 00       	mov    ecx,0x1
  5bd969:	89 c6                	mov    esi,eax
  5bd96b:	48 89 df             	mov    rdi,rbx
  5bd96e:	e8 9f 88 22 00       	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  5bd973:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bd977:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bd97d:	85 c0                	test   eax,eax
  5bd97f:	7e 35                	jle    5bd9b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c0e8>
  5bd981:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bd985:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5bd98b:	85 c0                	test   eax,eax
  5bd98d:	7e 27                	jle    5bd9b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c0e8>
  5bd98f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5bd993:	48 05 f8 68 00 00    	add    rax,0x68f8
  5bd999:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bd99f:	b9 01 00 00 00       	mov    ecx,0x1
  5bd9a4:	ba ff ff ff ff       	mov    edx,0xffffffff
  5bd9a9:	be 57 11 00 00       	mov    esi,0x1157
  5bd9ae:	48 89 c7             	mov    rdi,rax
  5bd9b1:	e8 48 8b 22 00       	call   7e64fe <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7270>
  5bd9b6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5bd9b9:	83 f8 01             	cmp    eax,0x1
  5bd9bc:	74 5c                	je     5bda1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c14c>
  5bd9be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bd9c2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5bd9c9:	00 
  5bd9ca:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bd9d1:	00 
  5bd9d2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bd9d9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bd9df:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bd9e5:	b9 00 00 00 00       	mov    ecx,0x0
  5bd9ea:	ba 00 00 00 00       	mov    edx,0x0
  5bd9ef:	be 0e 00 00 00       	mov    esi,0xe
  5bd9f4:	48 89 c7             	mov    rdi,rax
  5bd9f7:	e8 56 f0 fe ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5bd9fc:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5bda01:	74 17                	je     5bda1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c14c>
  5bda03:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5bda07:	48 05 08 10 09 00    	add    rax,0x91008
  5bda0d:	be 0f 00 00 00       	mov    esi,0xf

--- call site ---
  5bdada:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bdade:	8b 98 ec 00 00 00    	mov    ebx,DWORD PTR [rax+0xec]
  5bdae4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5bdae8:	48 89 c7             	mov    rdi,rax
  5bdaeb:	e8 da c3 ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5bdaf0:	39 c3                	cmp    ebx,eax
  5bdaf2:	74 07                	je     5bdafb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c22d>
  5bdaf4:	b8 01 00 00 00       	mov    eax,0x1
  5bdaf9:	eb 05                	jmp    5bdb00 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c232>
  5bdafb:	b8 00 00 00 00       	mov    eax,0x0
  5bdb00:	84 c0                	test   al,al
  5bdb02:	0f 85 07 01 00 00    	jne    5bdc0f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c341>
  5bdb08:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bdb0c:	be 1c 00 00 00       	mov    esi,0x1c
  5bdb11:	48 89 c7             	mov    rdi,rax
  5bdb14:	e8 ed 6d f1 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5bdb19:	85 c0                	test   eax,eax
  5bdb1b:	0f 94 c0             	sete   al
  5bdb1e:	84 c0                	test   al,al
  5bdb20:	74 47                	je     5bdb69 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c29b>
  5bdb22:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bdb26:	48 89 c7             	mov    rdi,rax
  5bdb29:	e8 9c c3 ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5bdb2e:	89 c2                	mov    edx,eax
  5bdb30:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bdb34:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5bdb3b:	00 
  5bdb3c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bdb43:	00 
  5bdb44:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bdb4b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bdb51:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bdb57:	b9 00 00 00 00       	mov    ecx,0x0
  5bdb5c:	be 1b 00 00 00       	mov    esi,0x1b
  5bdb61:	48 89 c7             	mov    rdi,rax
  5bdb64:	e8 e9 ee fe ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5bdb69:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bdb6d:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5bdb70:	83 f8 64             	cmp    eax,0x64
  5bdb73:	0f 8e 99 00 00 00    	jle    5bdc12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c344>
  5bdb79:	e8 c6 9c 01 00       	call   5d7844 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5f76>

--- call site ---
  5bdf7a:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bdf81:	e8 9c d4 08 00       	call   64b422 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x902>
  5bdf86:	eb 0a                	jmp    5bdf92 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c6c4>
  5bdf88:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5bdf8f:	eb 01                	jmp    5bdf92 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c6c4>
  5bdf91:	90                   	nop
  5bdf92:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  5bdf96:	83 7d d8 03          	cmp    DWORD PTR [rbp-0x28],0x3
  5bdf9a:	0f 9e c0             	setle  al
  5bdf9d:	84 c0                	test   al,al
  5bdf9f:	0f 85 43 fe ff ff    	jne    5bdde8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c51a>
  5bdfa5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5bdfa9:	c7 80 c8 18 00 00 00 	mov    DWORD PTR [rax+0x18c8],0x0
  5bdfb0:	00 00 00 
  5bdfb3:	eb 1e                	jmp    5bdfd3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c705>
  5bdfb5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5bdfb9:	8b 80 c8 18 00 00    	mov    eax,DWORD PTR [rax+0x18c8]
  5bdfbf:	8d 50 01             	lea    edx,[rax+0x1]
  5bdfc2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5bdfc6:	89 90 c8 18 00 00    	mov    DWORD PTR [rax+0x18c8],edx
  5bdfcc:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  5bdfd3:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5bdfd7:	75 5c                	jne    5be035 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c767>
  5bdfd9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5bdfdd:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5bdfe4:	00 
  5bdfe5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5bdfec:	00 
  5bdfed:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5bdff4:	41 b9 00 00 00 00    	mov    r9d,0x0
  5bdffa:	41 b8 00 00 00 00    	mov    r8d,0x0
  5be000:	b9 00 00 00 00       	mov    ecx,0x0
  5be005:	ba 00 00 00 00       	mov    edx,0x0
  5be00a:	be 0e 00 00 00       	mov    esi,0xe
  5be00f:	48 89 c7             	mov    rdi,rax
  5be012:	e8 3b ea fe ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5be017:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5be01c:	74 17                	je     5be035 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8c767>
  5be01e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5be022:	48 05 08 10 09 00    	add    rax,0x91008
  5be028:	be 1d 00 00 00       	mov    esi,0x1d

--- call site ---
  5be75c:	48 83 c0 30          	add    rax,0x30
  5be760:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  5be763:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5be767:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5be76d:	4c 63 e0             	movsxd r12,eax
  5be770:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5be774:	48 89 c7             	mov    rdi,rax
  5be777:	e8 78 e7 f1 ff       	call   4dcef4 <_ZN12KNpcTemplateD1Ev@@Base+0x474a>
  5be77c:	48 63 d0             	movsxd rdx,eax
  5be77f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5be783:	4c 89 e1             	mov    rcx,r12
  5be786:	be 05 00 00 00       	mov    esi,0x5
  5be78b:	48 89 c7             	mov    rdi,rax
  5be78e:	ff d3                	call   rbx
  5be790:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5be794:	48 89 c7             	mov    rdi,rax
  5be797:	e8 26 ce ff ff       	call   5bb5c2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x89cf4>
  5be79c:	85 c0                	test   eax,eax
  5be79e:	0f 94 c0             	sete   al
  5be7a1:	84 c0                	test   al,al
  5be7a3:	74 48                	je     5be7ed <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8cf1f>
  5be7a5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5be7a9:	8b 88 68 01 00 00    	mov    ecx,DWORD PTR [rax+0x168]
  5be7af:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5be7b3:	8b 90 64 01 00 00    	mov    edx,DWORD PTR [rax+0x164]
  5be7b9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5be7bd:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5be7c4:	00 
  5be7c5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5be7cc:	00 
  5be7cd:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5be7d4:	41 b9 00 00 00 00    	mov    r9d,0x0
  5be7da:	41 b8 00 00 00 00    	mov    r8d,0x0
  5be7e0:	be 15 00 00 00       	mov    esi,0x15
  5be7e5:	48 89 c7             	mov    rdi,rax
  5be7e8:	e8 65 e2 fe ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5be7ed:	48 8b 05 74 f7 8c 01 	mov    rax,QWORD PTR [rip+0x18cf774]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5be7f4:	48 89 c7             	mov    rdi,rax
  5be7f7:	e8 8e 62 f1 ff       	call   4d4a8a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15a10>
  5be7fc:	89 c1                	mov    ecx,eax
  5be7fe:	ba 49 d6 b9 f2       	mov    edx,0xf2b9d649

--- call site ---
  5c79ca:	48 8d 95 d8 fa ff ff 	lea    rdx,[rbp-0x528]
  5c79d1:	48 8d 8d dc fa ff ff 	lea    rcx,[rbp-0x524]
  5c79d8:	48 89 ce             	mov    rsi,rcx
  5c79db:	48 89 c7             	mov    rdi,rax
  5c79de:	e8 a7 82 03 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5c79e3:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c79ea:	48 8d 95 d0 fa ff ff 	lea    rdx,[rbp-0x530]
  5c79f1:	48 8d 8d d4 fa ff ff 	lea    rcx,[rbp-0x52c]
  5c79f8:	48 89 ce             	mov    rsi,rcx
  5c79fb:	48 89 c7             	mov    rdi,rax
  5c79fe:	e8 87 82 03 00       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  5c7a03:	8b 8d d8 fa ff ff    	mov    ecx,DWORD PTR [rbp-0x528]
  5c7a09:	8b 95 dc fa ff ff    	mov    edx,DWORD PTR [rbp-0x524]
  5c7a0f:	8b 9d d0 fa ff ff    	mov    ebx,DWORD PTR [rbp-0x530]
  5c7a15:	8b 85 d4 fa ff ff    	mov    eax,DWORD PTR [rbp-0x52c]
  5c7a1b:	89 de                	mov    esi,ebx
  5c7a1d:	89 c7                	mov    edi,eax
  5c7a1f:	e8 5d f3 f4 ff       	call   516d81 <_ZN15KPlayerEventManD1Ev@@Base+0x6d2b>
  5c7a24:	89 85 68 fd ff ff    	mov    DWORD PTR [rbp-0x298],eax
  5c7a2a:	83 bd 68 fd ff ff 00 	cmp    DWORD PTR [rbp-0x298],0x0
  5c7a31:	78 4c                	js     5c7a7f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x961b1>
  5c7a33:	83 bd 68 fd ff ff 3f 	cmp    DWORD PTR [rbp-0x298],0x3f
  5c7a3a:	7f 43                	jg     5c7a7f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x961b1>
  5c7a3c:	8b 8d 58 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2a8]
  5c7a42:	8b 95 68 fd ff ff    	mov    edx,DWORD PTR [rbp-0x298]
  5c7a48:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c7a4f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5c7a56:	00 
  5c7a57:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5c7a5e:	00 
  5c7a5f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5c7a66:	41 b9 00 00 00 00    	mov    r9d,0x0
  5c7a6c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5c7a72:	be 0a 00 00 00       	mov    esi,0xa
  5c7a77:	48 89 c7             	mov    rdi,rax
  5c7a7a:	e8 d3 4f fe ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5c7a7f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c7a86:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c7a8c:	be 8c 01 00 00       	mov    esi,0x18c
  5c7a91:	48 89 c7             	mov    rdi,rax
  5c7a94:	e8 a1 cd f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>

--- call site ---
  5cd6f6:	41 b9 01 00 00 00    	mov    r9d,0x1
  5cd6fc:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd702:	b9 00 00 00 00       	mov    ecx,0x0
  5cd707:	be 08 00 00 00       	mov    esi,0x8
  5cd70c:	48 89 c7             	mov    rdi,rax
  5cd70f:	e8 9c da fd ff       	call   5ab1b0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x798e2>
  5cd714:	e9 be 01 00 00       	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd719:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cd720:	74 21                	je     5cd743 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9be75>
  5cd722:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd729:	74 18                	je     5cd743 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9be75>
  5cd72b:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cd731:	89 c7                	mov    edi,eax
  5cd733:	e8 c8 72 f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cd738:	85 c0                	test   eax,eax
  5cd73a:	74 07                	je     5cd743 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9be75>
  5cd73c:	b8 01 00 00 00       	mov    eax,0x1
  5cd741:	eb 05                	jmp    5cd748 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9be7a>
  5cd743:	b8 00 00 00 00       	mov    eax,0x0
  5cd748:	84 c0                	test   al,al
  5cd74a:	74 53                	je     5cd79f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bed1>
  5cd74c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd753:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd75a:	0f be d0             	movsx  edx,al
  5cd75d:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd763:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd76a:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd771:	00 
  5cd772:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd779:	00 
  5cd77a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd781:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd787:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd78d:	be 0a 00 00 00       	mov    esi,0xa
  5cd792:	48 89 c7             	mov    rdi,rax
  5cd795:	e8 b8 f2 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd79a:	e9 38 01 00 00       	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd79f:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd7a6:	74 18                	je     5cd7c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bef2>
  5cd7a8:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd7ae:	89 c7                	mov    edi,eax

--- call site ---
  5cd772:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd779:	00 
  5cd77a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd781:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd787:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd78d:	be 0a 00 00 00       	mov    esi,0xa
  5cd792:	48 89 c7             	mov    rdi,rax
  5cd795:	e8 b8 f2 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd79a:	e9 38 01 00 00       	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd79f:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd7a6:	74 18                	je     5cd7c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bef2>
  5cd7a8:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd7ae:	89 c7                	mov    edi,eax
  5cd7b0:	e8 4b 72 f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cd7b5:	85 c0                	test   eax,eax
  5cd7b7:	74 07                	je     5cd7c0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bef2>
  5cd7b9:	b8 01 00 00 00       	mov    eax,0x1
  5cd7be:	eb 05                	jmp    5cd7c5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bef7>
  5cd7c0:	b8 00 00 00 00       	mov    eax,0x0
  5cd7c5:	84 c0                	test   al,al
  5cd7c7:	0f 84 16 04 00 00    	je     5cdbe3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c315>
  5cd7cd:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd7d4:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd7db:	0f be d0             	movsx  edx,al
  5cd7de:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd7e5:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd7ec:	00 
  5cd7ed:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd7f4:	00 
  5cd7f5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd7fc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd802:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd808:	b9 12 00 00 00       	mov    ecx,0x12
  5cd80d:	be 0b 00 00 00       	mov    esi,0xb
  5cd812:	48 89 c7             	mov    rdi,rax
  5cd815:	e8 38 f2 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd81a:	e9 b8 00 00 00       	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd81f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd826:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd82c:	83 f8 15             	cmp    eax,0x15
  5cd82f:	0f 85 81 00 00 00    	jne    5cd8b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bfe8>

--- call site ---
  5cd808:	b9 12 00 00 00       	mov    ecx,0x12
  5cd80d:	be 0b 00 00 00       	mov    esi,0xb
  5cd812:	48 89 c7             	mov    rdi,rax
  5cd815:	e8 38 f2 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd81a:	e9 b8 00 00 00       	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd81f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd826:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd82c:	83 f8 15             	cmp    eax,0x15
  5cd82f:	0f 85 81 00 00 00    	jne    5cd8b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9bfe8>
  5cd835:	bf 21 00 00 00       	mov    edi,0x21
  5cd83a:	e8 c1 71 f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cd83f:	85 c0                	test   eax,eax
  5cd841:	0f 95 c0             	setne  al
  5cd844:	84 c0                	test   al,al
  5cd846:	0f 84 9a 03 00 00    	je     5cdbe6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c318>
  5cd84c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd853:	48 89 c7             	mov    rdi,rax
  5cd856:	e8 39 23 03 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5cd85b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5cd85f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5cd864:	74 71                	je     5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd866:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd86d:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd874:	0f be d0             	movsx  edx,al
  5cd877:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd87d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd884:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd88b:	00 
  5cd88c:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd893:	00 
  5cd894:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd89b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd8a1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd8a7:	be 0a 00 00 00       	mov    esi,0xa
  5cd8ac:	48 89 c7             	mov    rdi,rax
  5cd8af:	e8 9e f1 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd8b4:	eb 21                	jmp    5cd8d7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c009>
  5cd8b6:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd8bd:	be 01 00 00 00       	mov    esi,0x1
  5cd8c2:	48 89 c7             	mov    rdi,rax
  5cd8c5:	e8 18 70 f0 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>

--- call site ---
  5cd8cc:	0f 95 c0             	setne  al
  5cd8cf:	84 c0                	test   al,al
  5cd8d1:	0f 85 12 03 00 00    	jne    5cdbe9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31b>
  5cd8d7:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd8de:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5cd8e4:	83 f8 02             	cmp    eax,0x2
  5cd8e7:	0f 84 fd 02 00 00    	je     5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cd8ed:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cd8f4:	74 21                	je     5cd917 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c049>
  5cd8f6:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cd8fd:	74 18                	je     5cd917 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c049>
  5cd8ff:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cd905:	89 c7                	mov    edi,eax
  5cd907:	e8 f4 70 f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cd90c:	85 c0                	test   eax,eax
  5cd90e:	74 07                	je     5cd917 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c049>
  5cd910:	b8 01 00 00 00       	mov    eax,0x1
  5cd915:	eb 05                	jmp    5cd91c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c04e>
  5cd917:	b8 00 00 00 00       	mov    eax,0x0
  5cd91c:	84 c0                	test   al,al
  5cd91e:	74 53                	je     5cd973 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c0a5>
  5cd920:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd927:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd92e:	0f be d0             	movsx  edx,al
  5cd931:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cd937:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd93e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd945:	00 
  5cd946:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd94d:	00 
  5cd94e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd955:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd95b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd961:	be 0a 00 00 00       	mov    esi,0xa
  5cd966:	48 89 c7             	mov    rdi,rax
  5cd969:	e8 e4 f0 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd96e:	e9 77 02 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cd973:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd97a:	74 18                	je     5cd994 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c0c6>
  5cd97c:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd982:	89 c7                	mov    edi,eax

--- call site ---
  5cd946:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd94d:	00 
  5cd94e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd955:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd95b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd961:	be 0a 00 00 00       	mov    esi,0xa
  5cd966:	48 89 c7             	mov    rdi,rax
  5cd969:	e8 e4 f0 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd96e:	e9 77 02 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cd973:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cd97a:	74 18                	je     5cd994 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c0c6>
  5cd97c:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cd982:	89 c7                	mov    edi,eax
  5cd984:	e8 77 70 f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cd989:	85 c0                	test   eax,eax
  5cd98b:	74 07                	je     5cd994 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c0c6>
  5cd98d:	b8 01 00 00 00       	mov    eax,0x1
  5cd992:	eb 05                	jmp    5cd999 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c0cb>
  5cd994:	b8 00 00 00 00       	mov    eax,0x0
  5cd999:	84 c0                	test   al,al
  5cd99b:	74 52                	je     5cd9ef <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c121>
  5cd99d:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd9a4:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cd9ab:	0f be d0             	movsx  edx,al
  5cd9ae:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cd9b5:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cd9bc:	00 
  5cd9bd:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cd9c4:	00 
  5cd9c5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cd9cc:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cd9d2:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cd9d8:	b9 12 00 00 00       	mov    ecx,0x12
  5cd9dd:	be 0b 00 00 00       	mov    esi,0xb
  5cd9e2:	48 89 c7             	mov    rdi,rax
  5cd9e5:	e8 68 f0 fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cd9ea:	e9 fb 01 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cd9ef:	48 8b 85 e8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x718]
  5cd9f6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5cd9f9:	48 83 c0 10          	add    rax,0x10
  5cd9fd:	48 8b 00             	mov    rax,QWORD PTR [rax]

--- call site ---
  5cda41:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cda47:	be c5 01 00 00       	mov    esi,0x1c5
  5cda4c:	48 89 c7             	mov    rdi,rax
  5cda4f:	e8 e6 6d f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5cda54:	89 da                	mov    edx,ebx
  5cda56:	29 c2                	sub    edx,eax
  5cda58:	89 d0                	mov    eax,edx
  5cda5a:	89 c7                	mov    edi,eax
  5cda5c:	e8 9f 6f f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cda61:	85 c0                	test   eax,eax
  5cda63:	74 07                	je     5cda6c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c19e>
  5cda65:	b8 01 00 00 00       	mov    eax,0x1
  5cda6a:	eb 05                	jmp    5cda71 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c1a3>
  5cda6c:	b8 00 00 00 00       	mov    eax,0x0
  5cda71:	84 c0                	test   al,al
  5cda73:	0f 84 71 01 00 00    	je     5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cda79:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cda80:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cda86:	be ba 00 00 00       	mov    esi,0xba
  5cda8b:	48 89 c7             	mov    rdi,rax
  5cda8e:	e8 a7 6d f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5cda93:	8b 95 10 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2f0]
  5cda99:	29 c2                	sub    edx,eax
  5cda9b:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdaa2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdaa9:	00 
  5cdaaa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdab1:	00 
  5cdab2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdab9:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdabf:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdac5:	89 d1                	mov    ecx,edx
  5cdac7:	ba 00 00 00 00       	mov    edx,0x0
  5cdacc:	be 05 00 00 00       	mov    esi,0x5
  5cdad1:	48 89 c7             	mov    rdi,rax
  5cdad4:	e8 79 ef fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cdad9:	e9 0c 01 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdade:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cdae5:	74 21                	je     5cdb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23a>
  5cdae7:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cdaee:	74 18                	je     5cdb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23a>

--- call site ---
  5cdabf:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdac5:	89 d1                	mov    ecx,edx
  5cdac7:	ba 00 00 00 00       	mov    edx,0x0
  5cdacc:	be 05 00 00 00       	mov    esi,0x5
  5cdad1:	48 89 c7             	mov    rdi,rax
  5cdad4:	e8 79 ef fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cdad9:	e9 0c 01 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdade:	83 bd fc fc ff ff 00 	cmp    DWORD PTR [rbp-0x304],0x0
  5cdae5:	74 21                	je     5cdb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23a>
  5cdae7:	83 bd 04 fd ff ff 00 	cmp    DWORD PTR [rbp-0x2fc],0x0
  5cdaee:	74 18                	je     5cdb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23a>
  5cdaf0:	8b 85 fc fc ff ff    	mov    eax,DWORD PTR [rbp-0x304]
  5cdaf6:	89 c7                	mov    edi,eax
  5cdaf8:	e8 03 6f f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cdafd:	85 c0                	test   eax,eax
  5cdaff:	74 07                	je     5cdb08 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23a>
  5cdb01:	b8 01 00 00 00       	mov    eax,0x1
  5cdb06:	eb 05                	jmp    5cdb0d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c23f>
  5cdb08:	b8 00 00 00 00       	mov    eax,0x0
  5cdb0d:	84 c0                	test   al,al
  5cdb0f:	74 53                	je     5cdb64 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c296>
  5cdb11:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb18:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cdb1f:	0f be d0             	movsx  edx,al
  5cdb22:	8b 8d 04 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x2fc]
  5cdb28:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb2f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdb36:	00 
  5cdb37:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdb3e:	00 
  5cdb3f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdb46:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdb4c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdb52:	be 0a 00 00 00       	mov    esi,0xa
  5cdb57:	48 89 c7             	mov    rdi,rax
  5cdb5a:	e8 f3 ee fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cdb5f:	e9 86 00 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdb64:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cdb6b:	74 18                	je     5cdb85 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c2b7>
  5cdb6d:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cdb73:	89 c7                	mov    edi,eax

--- call site ---
  5cdb37:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdb3e:	00 
  5cdb3f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdb46:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdb4c:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdb52:	be 0a 00 00 00       	mov    esi,0xa
  5cdb57:	48 89 c7             	mov    rdi,rax
  5cdb5a:	e8 f3 ee fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cdb5f:	e9 86 00 00 00       	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdb64:	83 bd 00 fd ff ff 00 	cmp    DWORD PTR [rbp-0x300],0x0
  5cdb6b:	74 18                	je     5cdb85 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c2b7>
  5cdb6d:	8b 85 00 fd ff ff    	mov    eax,DWORD PTR [rbp-0x300]
  5cdb73:	89 c7                	mov    edi,eax
  5cdb75:	e8 86 6e f0 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  5cdb7a:	85 c0                	test   eax,eax
  5cdb7c:	74 07                	je     5cdb85 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c2b7>
  5cdb7e:	b8 01 00 00 00       	mov    eax,0x1
  5cdb83:	eb 05                	jmp    5cdb8a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c2bc>
  5cdb85:	b8 00 00 00 00       	mov    eax,0x0
  5cdb8a:	84 c0                	test   al,al
  5cdb8c:	74 5c                	je     5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdb8e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdb95:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5cdb9c:	0f be d0             	movsx  edx,al
  5cdb9f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cdba6:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5cdbad:	00 
  5cdbae:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5cdbb5:	00 
  5cdbb6:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5cdbbd:	41 b9 00 00 00 00    	mov    r9d,0x0
  5cdbc3:	41 b8 00 00 00 00    	mov    r8d,0x0
  5cdbc9:	b9 12 00 00 00       	mov    ecx,0x12
  5cdbce:	be 0b 00 00 00       	mov    esi,0xb
  5cdbd3:	48 89 c7             	mov    rdi,rax
  5cdbd6:	e8 77 ee fd ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5cdbdb:	eb 0d                	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdbdd:	90                   	nop
  5cdbde:	eb 0a                	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>
  5cdbe0:	90                   	nop
  5cdbe1:	eb 07                	jmp    5cdbea <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c31c>

--- call site ---
  663c82:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c86:	8b 40 12             	mov    eax,DWORD PTR [rax+0x12]
  663c89:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  663c8c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c90:	8b 40 16             	mov    eax,DWORD PTR [rax+0x16]
  663c93:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  663c96:	eb 1b                	jmp    663cb3 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0xdf>
  663c98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663c9c:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663ca0:	3c 02                	cmp    al,0x2
  663ca2:	75 0f                	jne    663cb3 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0xdf>
  663ca4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663ca8:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  663cab:	25 ff ff 00 00       	and    eax,0xffff
  663cb0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  663cb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cb7:	8b 48 0a             	mov    ecx,DWORD PTR [rax+0xa]
  663cba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cbe:	8b 50 06             	mov    edx,DWORD PTR [rax+0x6]
  663cc1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663cc5:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663cc9:	0f b6 d8             	movzx  ebx,al
  663ccc:	44 8b 45 e8          	mov    r8d,DWORD PTR [rbp-0x18]
  663cd0:	8b 7d e4             	mov    edi,DWORD PTR [rbp-0x1c]
  663cd3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663cd7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  663cde:	00 
  663cdf:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  663ce6:	00 
  663ce7:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  663cea:	89 34 24             	mov    DWORD PTR [rsp],esi
  663ced:	45 89 c1             	mov    r9d,r8d
  663cf0:	41 89 f8             	mov    r8d,edi
  663cf3:	89 de                	mov    esi,ebx
  663cf5:	48 89 c7             	mov    rdi,rax
  663cf8:	e8 55 8d f4 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  663cfd:	eb 01                	jmp    663d00 <_ZN16KProtocolProcess18C2S_NpcCommandSyncEiPhi@@Base+0x12c>
  663cff:	90                   	nop
  663d00:	48 83 c4 78          	add    rsp,0x78
  663d04:	5b                   	pop    rbx
  663d05:	c9                   	leave

--- call site ---
  6aa02d:	48 01 d0             	add    rax,rdx
  6aa030:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aa034:	48 05 10 1e 00 00    	add    rax,0x1e10
  6aa03a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aa03d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6aa040:	eb 27                	jmp    6aa069 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x287>
  6aa042:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6aa046:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6aa049:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aa04d:	48 63 d2             	movsxd rdx,edx
  6aa050:	48 81 c2 60 07 00 00 	add    rdx,0x760
  6aa057:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  6aa05b:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6aa05e:	0f 9f c0             	setg   al
  6aa061:	84 c0                	test   al,al
  6aa063:	0f 85 bf fe ff ff    	jne    6a9f28 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x146>
  6aa069:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6aa06c:	89 c7                	mov    edi,eax
  6aa06e:	e8 8d a9 e2 ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  6aa073:	85 c0                	test   eax,eax
  6aa075:	0f 95 c0             	setne  al
  6aa078:	84 c0                	test   al,al
  6aa07a:	74 3e                	je     6aa0ba <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x2d8>
  6aa07c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6aa080:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  6aa087:	00 
  6aa088:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6aa08f:	00 
  6aa090:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  6aa097:	41 b9 00 00 00 00    	mov    r9d,0x0
  6aa09d:	41 b8 00 00 00 00    	mov    r8d,0x0
  6aa0a3:	b9 00 00 00 00       	mov    ecx,0x0
  6aa0a8:	ba 00 00 00 00       	mov    edx,0x0
  6aa0ad:	be 08 00 00 00       	mov    esi,0x8
  6aa0b2:	48 89 c7             	mov    rdi,rax
  6aa0b5:	e8 98 29 f0 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  6aa0ba:	0f b6 75 bc          	movzx  esi,BYTE PTR [rbp-0x44]
  6aa0be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aa0c2:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  6aa0c5:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6aa0c8:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]

--- call site ---
  6e7ce0:	74 19                	je     6e7cfb <_ZN12KSubWorldSetD1Ev@@Base+0xfe5>
  6e7ce2:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  6e7ce6:	48 8b 05 63 35 7a 01 	mov    rax,QWORD PTR [rip+0x17a3563]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7ced:	8b 00                	mov    eax,DWORD PTR [rax]
  6e7cef:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6e7cf2:	0f 9f c0             	setg   al
  6e7cf5:	84 c0                	test   al,al
  6e7cf7:	75 ca                	jne    6e7cc3 <_ZN12KSubWorldSetD1Ev@@Base+0xfad>
  6e7cf9:	eb 01                	jmp    6e7cfc <_ZN12KSubWorldSetD1Ev@@Base+0xfe6>
  6e7cfb:	90                   	nop
  6e7cfc:	48 8b 05 4d 35 7a 01 	mov    rax,QWORD PTR [rip+0x17a354d]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7d03:	8b 00                	mov    eax,DWORD PTR [rax]
  6e7d05:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6e7d08:	0f 8e 9f 00 00 00    	jle    6e7dad <_ZN12KSubWorldSetD1Ev@@Base+0x1097>
  6e7d0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d12:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7d15:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d18:	48 98                	cdqe
  6e7d1a:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7d21:	48 01 c2             	add    rdx,rax
  6e7d24:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d27:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  6e7d2a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d2e:	48 83 c0 10          	add    rax,0x10
  6e7d32:	48 89 c7             	mov    rdi,rax
  6e7d35:	e8 32 6d 00 00       	call   6eea6c <_ZN12KSubWorldSetD1Ev@@Base+0x7d56>
  6e7d3a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6e7d3e:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6e7d41:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  6e7d44:	48 63 d2             	movsxd rdx,edx
  6e7d47:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  6e7d4e:	48 01 d1             	add    rcx,rdx
  6e7d51:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6e7d54:	48 89 c6             	mov    rsi,rax
  6e7d57:	48 89 cf             	mov    rdi,rcx
  6e7d5a:	e8 3d 30 ff ff       	call   6dad9c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10a92>
  6e7d5f:	85 c0                	test   eax,eax
  6e7d61:	0f 95 c0             	setne  al
  6e7d64:	84 c0                	test   al,al
  6e7d66:	74 2b                	je     6e7d93 <_ZN12KSubWorldSetD1Ev@@Base+0x107d>
  6e7d68:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]

--- call site ---
  72ac82:	c7 45 e4 64 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x64
  72ac89:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  72ac8d:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  72ac91:	48 89 d6             	mov    rsi,rdx
  72ac94:	48 89 c7             	mov    rdi,rax
  72ac97:	e8 cf d4 ea ff       	call   5d816b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa689d>
  72ac9c:	48 89 c2             	mov    rdx,rax
  72ac9f:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  72aca6:	48 8d 45 e8          	lea    rax,[rbp-0x18]
  72acaa:	48 89 d6             	mov    rsi,rdx
  72acad:	48 89 c7             	mov    rdi,rax
  72acb0:	e8 8b 7d d7 ff       	call   4a2a40 <_ZN6KMutexD1Ev@@Base+0x47334>
  72acb5:	8b 00                	mov    eax,DWORD PTR [rax]
  72acb7:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  72acba:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  72acbd:	89 c7                	mov    edi,eax
  72acbf:	e8 3c 9d da ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  72acc4:	85 c0                	test   eax,eax
  72acc6:	0f 95 c0             	setne  al
  72acc9:	84 c0                	test   al,al
  72accb:	75 4a                	jne    72ad17 <_ZN17KSpecialAttribute9KnockBackEiP4KNpci@@Base+0x133>
  72accd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  72acd1:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  72acd8:	0f be d0             	movsx  edx,al
  72acdb:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  72acde:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  72ace2:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  72ace9:	00 
  72acea:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  72acf1:	00 
  72acf2:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  72acf9:	41 b9 00 00 00 00    	mov    r9d,0x0
  72acff:	41 b8 00 00 00 00    	mov    r8d,0x0
  72ad05:	be 0a 00 00 00       	mov    esi,0xa
  72ad0a:	48 89 c7             	mov    rdi,rax
  72ad0d:	e8 40 1d e8 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  72ad12:	eb 04                	jmp    72ad18 <_ZN17KSpecialAttribute9KnockBackEiP4KNpci@@Base+0x134>
  72ad14:	90                   	nop
  72ad15:	eb 01                	jmp    72ad18 <_ZN17KSpecialAttribute9KnockBackEiP4KNpci@@Base+0x134>
  72ad17:	90                   	nop
  72ad18:	c9                   	leave

--- call site ---
  72adae:	c7 45 e4 64 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x64
  72adb5:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  72adb9:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  72adbd:	48 89 d6             	mov    rsi,rdx
  72adc0:	48 89 c7             	mov    rdi,rax
  72adc3:	e8 a3 d3 ea ff       	call   5d816b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa689d>
  72adc8:	48 89 c2             	mov    rdx,rax
  72adcb:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  72add2:	48 8d 45 e8          	lea    rax,[rbp-0x18]
  72add6:	48 89 d6             	mov    rsi,rdx
  72add9:	48 89 c7             	mov    rdi,rax
  72addc:	e8 5f 7c d7 ff       	call   4a2a40 <_ZN6KMutexD1Ev@@Base+0x47334>
  72ade1:	8b 00                	mov    eax,DWORD PTR [rax]
  72ade3:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  72ade6:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  72ade9:	89 c7                	mov    edi,eax
  72adeb:	e8 10 9c da ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  72adf0:	85 c0                	test   eax,eax
  72adf2:	0f 95 c0             	setne  al
  72adf5:	84 c0                	test   al,al
  72adf7:	75 49                	jne    72ae42 <_ZN17KSpecialAttribute9KnockDownEiP4KNpci@@Base+0x128>
  72adf9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  72adfd:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  72ae04:	0f be d0             	movsx  edx,al
  72ae07:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  72ae0b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  72ae12:	00 
  72ae13:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  72ae1a:	00 
  72ae1b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  72ae22:	41 b9 00 00 00 00    	mov    r9d,0x0
  72ae28:	41 b8 00 00 00 00    	mov    r8d,0x0
  72ae2e:	b9 12 00 00 00       	mov    ecx,0x12
  72ae33:	be 0b 00 00 00       	mov    esi,0xb
  72ae38:	48 89 c7             	mov    rdi,rax
  72ae3b:	e8 12 1c e8 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  72ae40:	eb 01                	jmp    72ae43 <_ZN17KSpecialAttribute9KnockDownEiP4KNpci@@Base+0x129>
  72ae42:	90                   	nop
  72ae43:	c9                   	leave
  72ae44:	c3                   	ret
  72ae45:	90                   	nop

--- call site ---
  72af1a:	0f af 4d fc          	imul   ecx,DWORD PTR [rbp-0x4]
  72af1e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  72af23:	89 c8                	mov    eax,ecx
  72af25:	f7 ea                	imul   edx
  72af27:	c1 fa 05             	sar    edx,0x5
  72af2a:	89 c8                	mov    eax,ecx
  72af2c:	c1 f8 1f             	sar    eax,0x1f
  72af2f:	89 d1                	mov    ecx,edx
  72af31:	29 c1                	sub    ecx,eax
  72af33:	89 c8                	mov    eax,ecx
  72af35:	89 c7                	mov    edi,eax
  72af37:	e8 c4 9a da ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  72af3c:	85 c0                	test   eax,eax
  72af3e:	0f 94 c0             	sete   al
  72af41:	84 c0                	test   al,al
  72af43:	75 5c                	jne    72afa1 <_ZN17KSpecialAttribute13RecoveryDelayEiP4KNpci@@Base+0x15b>
  72af45:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  72af49:	48 05 c0 01 00 00    	add    rax,0x1c0
  72af4f:	be ba 00 00 00       	mov    esi,0xba
  72af54:	48 89 c7             	mov    rdi,rax
  72af57:	e8 de 98 da ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  72af5c:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  72af5f:	29 c2                	sub    edx,eax
  72af61:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  72af65:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  72af6c:	00 
  72af6d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  72af74:	00 
  72af75:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  72af7c:	41 b9 00 00 00 00    	mov    r9d,0x0
  72af82:	41 b8 00 00 00 00    	mov    r8d,0x0
  72af88:	89 d1                	mov    ecx,edx
  72af8a:	ba 00 00 00 00       	mov    edx,0x0
  72af8f:	be 05 00 00 00       	mov    esi,0x5
  72af94:	48 89 c7             	mov    rdi,rax
  72af97:	e8 b6 1a e8 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  72af9c:	eb 04                	jmp    72afa2 <_ZN17KSpecialAttribute13RecoveryDelayEiP4KNpci@@Base+0x15c>
  72af9e:	90                   	nop
  72af9f:	eb 01                	jmp    72afa2 <_ZN17KSpecialAttribute13RecoveryDelayEiP4KNpci@@Base+0x15c>
  72afa1:	90                   	nop
  72afa2:	c9                   	leave

--- call site ---
  72b7db:	be 8b 01 00 00       	mov    esi,0x18b
  72b7e0:	48 89 df             	mov    rdi,rbx
  72b7e3:	e8 f8 f3 ed ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  72b7e8:	48 83 c4 28          	add    rsp,0x28
  72b7ec:	5b                   	pop    rbx
  72b7ed:	c9                   	leave
  72b7ee:	c3                   	ret
  72b7ef:	90                   	nop

000000000072b7f0 <_ZN17KSpecialAttribute13MustKnockBackEiP4KNpci@@Base>:
  72b7f0:	55                   	push   rbp
  72b7f1:	48 89 e5             	mov    rbp,rsp
  72b7f4:	48 83 ec 40          	sub    rsp,0x40
  72b7f8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  72b7fc:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  72b7ff:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  72b803:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  72b806:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  72b80a:	75 4d                	jne    72b859 <_ZN17KSpecialAttribute13MustKnockBackEiP4KNpci@@Base+0x69>
  72b80c:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  72b810:	7e 4a                	jle    72b85c <_ZN17KSpecialAttribute13MustKnockBackEiP4KNpci@@Base+0x6c>
  72b812:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72b816:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  72b81d:	0f be d0             	movsx  edx,al
  72b820:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  72b823:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72b827:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  72b82e:	00 
  72b82f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  72b836:	00 
  72b837:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  72b83e:	41 b9 00 00 00 00    	mov    r9d,0x0
  72b844:	41 b8 01 00 00 00    	mov    r8d,0x1
  72b84a:	be 0a 00 00 00       	mov    esi,0xa
  72b84f:	48 89 c7             	mov    rdi,rax
  72b852:	e8 fb 11 e8 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  72b857:	eb 04                	jmp    72b85d <_ZN17KSpecialAttribute13MustKnockBackEiP4KNpci@@Base+0x6d>
  72b859:	90                   	nop
  72b85a:	eb 01                	jmp    72b85d <_ZN17KSpecialAttribute13MustKnockBackEiP4KNpci@@Base+0x6d>
  72b85c:	90                   	nop
  72b85d:	c9                   	leave

--- call site ---
  765c37:	48 63 d0             	movsxd rdx,eax
  765c3a:	48 89 d0             	mov    rax,rdx
  765c3d:	48 c1 e0 02          	shl    rax,0x2
  765c41:	48 01 d0             	add    rax,rdx
  765c44:	48 c1 e0 02          	shl    rax,0x2
  765c48:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  765c4c:	48 05 a0 02 00 00    	add    rax,0x2a0
  765c52:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  765c55:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  765c58:	75 78                	jne    765cd2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x360fe>
  765c5a:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  765c61:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  765c65:	48 05 f8 68 00 00    	add    rax,0x68f8
  765c6b:	be b3 06 00 00       	mov    esi,0x6b3
  765c70:	48 89 c7             	mov    rdi,rax
  765c73:	e8 6a 05 08 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  765c78:	83 f8 02             	cmp    eax,0x2
  765c7b:	0f 95 c0             	setne  al
  765c7e:	84 c0                	test   al,al
  765c80:	0f 84 b2 00 00 00    	je     765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765c86:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  765c8a:	48 89 c7             	mov    rdi,rax
  765c8d:	e8 4a 42 d5 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  765c92:	89 c2                	mov    edx,eax
  765c94:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  765c9b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  765ca2:	00 
  765ca3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  765caa:	00 
  765cab:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  765cb2:	41 b9 00 00 00 00    	mov    r9d,0x0
  765cb8:	41 b8 01 00 00 00    	mov    r8d,0x1
  765cbe:	b9 00 00 00 00       	mov    ecx,0x0
  765cc3:	be 1a 00 00 00       	mov    esi,0x1a
  765cc8:	48 89 c7             	mov    rdi,rax
  765ccb:	e8 82 6d e4 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  765cd0:	eb 66                	jmp    765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765cd2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  765cd6:	48 89 c7             	mov    rdi,rax
  765cd9:	e8 fe 41 d5 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  765cde:	89 c2                	mov    edx,eax

--- call site ---
  765c7b:	0f 95 c0             	setne  al
  765c7e:	84 c0                	test   al,al
  765c80:	0f 84 b2 00 00 00    	je     765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765c86:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  765c8a:	48 89 c7             	mov    rdi,rax
  765c8d:	e8 4a 42 d5 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  765c92:	89 c2                	mov    edx,eax
  765c94:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  765c9b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  765ca2:	00 
  765ca3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  765caa:	00 
  765cab:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  765cb2:	41 b9 00 00 00 00    	mov    r9d,0x0
  765cb8:	41 b8 01 00 00 00    	mov    r8d,0x1
  765cbe:	b9 00 00 00 00       	mov    ecx,0x0
  765cc3:	be 1a 00 00 00       	mov    esi,0x1a
  765cc8:	48 89 c7             	mov    rdi,rax
  765ccb:	e8 82 6d e4 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  765cd0:	eb 66                	jmp    765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765cd2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  765cd6:	48 89 c7             	mov    rdi,rax
  765cd9:	e8 fe 41 d5 ff       	call   4b9edc <Decrypt@@Base+0xc70d>
  765cde:	89 c2                	mov    edx,eax
  765ce0:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  765ce7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  765cee:	00 
  765cef:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  765cf6:	00 
  765cf7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  765cfe:	41 b9 00 00 00 00    	mov    r9d,0x0
  765d04:	41 b8 01 00 00 00    	mov    r8d,0x1
  765d0a:	b9 01 00 00 00       	mov    ecx,0x1
  765d0f:	be 1a 00 00 00       	mov    esi,0x1a
  765d14:	48 89 c7             	mov    rdi,rax
  765d17:	e8 36 6d e4 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  765d1c:	eb 1a                	jmp    765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765d1e:	83 7d 88 01          	cmp    DWORD PTR [rbp-0x78],0x1
  765d22:	74 14                	je     765d38 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x36164>
  765d24:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  765d27:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]

--- call site ---
  76fcdc:	74 06                	je     76fce4 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x40110>
  76fcde:	83 7d ac 09          	cmp    DWORD PTR [rbp-0x54],0x9
  76fce2:	75 25                	jne    76fd09 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x40135>
  76fce4:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  76fceb:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  76fcef:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  76fcf3:	48 89 c6             	mov    rsi,rax
  76fcf6:	48 8b 05 cb e7 71 01 	mov    rax,QWORD PTR [rip+0x171e7cb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  76fcfd:	48 8d b8 70 ce 12 00 	lea    rdi,[rax+0x12ce70]
  76fd04:	e8 db 6b 02 00       	call   7968e4 <_ZN13KItemTemplateD1Ev@@Base+0xc8fa>
  76fd09:	83 7d ac 0b          	cmp    DWORD PTR [rbp-0x54],0xb
  76fd0d:	75 1c                	jne    76fd2b <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x40157>
  76fd0f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  76fd13:	be 11 00 00 00       	mov    esi,0x11
  76fd18:	48 89 c7             	mov    rdi,rax
  76fd1b:	e8 e6 4b d6 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  76fd20:	85 c0                	test   eax,eax
  76fd22:	74 07                	je     76fd2b <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x40157>
  76fd24:	b8 01 00 00 00       	mov    eax,0x1
  76fd29:	eb 05                	jmp    76fd30 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x4015c>
  76fd2b:	b8 00 00 00 00       	mov    eax,0x0
  76fd30:	84 c0                	test   al,al
  76fd32:	74 3e                	je     76fd72 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x4019e>
  76fd34:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  76fd38:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  76fd3f:	00 
  76fd40:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  76fd47:	00 
  76fd48:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  76fd4f:	41 b9 00 00 00 00    	mov    r9d,0x0
  76fd55:	41 b8 00 00 00 00    	mov    r8d,0x0
  76fd5b:	b9 00 00 00 00       	mov    ecx,0x0
  76fd60:	ba 00 00 00 00       	mov    edx,0x0
  76fd65:	be 01 00 00 00       	mov    esi,0x1
  76fd6a:	48 89 c7             	mov    rdi,rax
  76fd6d:	e8 e0 cc e3 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  76fd72:	83 7d ac 0a          	cmp    DWORD PTR [rbp-0x54],0xa
  76fd76:	75 28                	jne    76fda0 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x401cc>
  76fd78:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  76fd7c:	ba 00 00 00 00       	mov    edx,0x0
  76fd81:	be 02 00 00 00       	mov    esi,0x2

--- call site ---
  85a5f3:	48 05 c0 01 00 00    	add    rax,0x1c0
  85a5f9:	be 0e 00 00 00       	mov    esi,0xe
  85a5fe:	48 89 c7             	mov    rdi,rax
  85a601:	e8 34 a2 c7 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  85a606:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  85a609:	89 da                	mov    edx,ebx
  85a60b:	89 d0                	mov    eax,edx
  85a60d:	c1 fa 1f             	sar    edx,0x1f
  85a610:	f7 7d bc             	idiv   DWORD PTR [rbp-0x44]
  85a613:	89 c1                	mov    ecx,eax
  85a615:	89 c8                	mov    eax,ecx
  85a617:	83 f8 09             	cmp    eax,0x9
  85a61a:	0f 9e c0             	setle  al
  85a61d:	84 c0                	test   al,al
  85a61f:	74 61                	je     85a682 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x21448>
  85a621:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a625:	be 0d 00 00 00       	mov    esi,0xd
  85a62a:	48 89 c7             	mov    rdi,rax
  85a62d:	e8 d4 a2 c7 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  85a632:	85 c0                	test   eax,eax
  85a634:	0f 94 c0             	sete   al
  85a637:	84 c0                	test   al,al
  85a639:	0f 84 e3 01 00 00    	je     85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a63f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a643:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a64a:	00 
  85a64b:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a652:	00 
  85a653:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a65a:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a660:	41 b8 00 00 00 00    	mov    r8d,0x0
  85a666:	b9 00 00 00 00       	mov    ecx,0x0
  85a66b:	ba 00 00 00 00       	mov    edx,0x0
  85a670:	be 0e 00 00 00       	mov    esi,0xe
  85a675:	48 89 c7             	mov    rdi,rax
  85a678:	e8 d5 23 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85a67d:	e9 a0 01 00 00       	jmp    85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a682:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a686:	48 05 c0 01 00 00    	add    rax,0x1c0
  85a68c:	be 02 00 00 00       	mov    esi,0x2
  85a691:	48 89 c7             	mov    rdi,rax

--- call site ---
  85a6d3:	85 c0                	test   eax,eax
  85a6d5:	7e 07                	jle    85a6de <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x214a4>
  85a6d7:	b8 01 00 00 00       	mov    eax,0x1
  85a6dc:	eb 05                	jmp    85a6e3 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x214a9>
  85a6de:	b8 00 00 00 00       	mov    eax,0x0
  85a6e3:	84 c0                	test   al,al
  85a6e5:	74 7e                	je     85a765 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x2152b>
  85a6e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  85a6eb:	8b 98 d8 00 00 00    	mov    ebx,DWORD PTR [rax+0xd8]
  85a6f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  85a6f5:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  85a6fb:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  85a6ff:	48 8d 8a d8 14 00 00 	lea    rcx,[rdx+0x14d8]
  85a706:	ba 01 00 00 00       	mov    edx,0x1
  85a70b:	89 c6                	mov    esi,eax
  85a70d:	48 89 cf             	mov    rdi,rcx
  85a710:	e8 d1 7d c9 ff       	call   4f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>
  85a715:	c1 e0 10             	shl    eax,0x10
  85a718:	01 c3                	add    ebx,eax
  85a71a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a71e:	48 89 c7             	mov    rdi,rax
  85a721:	e8 a4 f7 c5 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  85a726:	89 c2                	mov    edx,eax
  85a728:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a72c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a733:	00 
  85a734:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a73b:	00 
  85a73c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a743:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a749:	41 89 d8             	mov    r8d,ebx
  85a74c:	89 d1                	mov    ecx,edx
  85a74e:	ba ff ff ff ff       	mov    edx,0xffffffff
  85a753:	be 03 00 00 00       	mov    esi,0x3
  85a758:	48 89 c7             	mov    rdi,rax
  85a75b:	e8 f2 22 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85a760:	e9 bd 00 00 00       	jmp    85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a765:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a769:	48 05 c0 01 00 00    	add    rax,0x1c0
  85a76f:	be 0f 00 00 00       	mov    esi,0xf
  85a774:	48 89 c7             	mov    rdi,rax

--- call site ---
  85a79d:	c1 fa 1f             	sar    edx,0x1f
  85a7a0:	f7 7d bc             	idiv   DWORD PTR [rbp-0x44]
  85a7a3:	89 c1                	mov    ecx,eax
  85a7a5:	89 c8                	mov    eax,ecx
  85a7a7:	83 f8 5a             	cmp    eax,0x5a
  85a7aa:	0f 9f c0             	setg   al
  85a7ad:	84 c0                	test   al,al
  85a7af:	74 19                	je     85a7ca <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x21590>
  85a7b1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  85a7b5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  85a7b9:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  85a7bd:	48 89 ce             	mov    rsi,rcx
  85a7c0:	48 89 c7             	mov    rdi,rax
  85a7c3:	e8 8e 02 5b 00       	call   e0aa56 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20e60>
  85a7c8:	eb 58                	jmp    85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a7ca:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a7ce:	be 0d 00 00 00       	mov    esi,0xd
  85a7d3:	48 89 c7             	mov    rdi,rax
  85a7d6:	e8 2b a1 c7 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  85a7db:	85 c0                	test   eax,eax
  85a7dd:	0f 94 c0             	sete   al
  85a7e0:	84 c0                	test   al,al
  85a7e2:	74 3e                	je     85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a7e4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a7e8:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a7ef:	00 
  85a7f0:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a7f7:	00 
  85a7f8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a7ff:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a805:	41 b8 00 00 00 00    	mov    r8d,0x0
  85a80b:	b9 00 00 00 00       	mov    ecx,0x0
  85a810:	ba 00 00 00 00       	mov    edx,0x0
  85a815:	be 0e 00 00 00       	mov    esi,0xe
  85a81a:	48 89 c7             	mov    rdi,rax
  85a81d:	e8 30 22 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85a822:	b8 01 00 00 00       	mov    eax,0x1
  85a827:	eb 51                	jmp    85a87a <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x21640>
  85a829:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a82d:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  85a830:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]

--- call site ---
  85a7db:	85 c0                	test   eax,eax
  85a7dd:	0f 94 c0             	sete   al
  85a7e0:	84 c0                	test   al,al
  85a7e2:	74 3e                	je     85a822 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x215e8>
  85a7e4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a7e8:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a7ef:	00 
  85a7f0:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a7f7:	00 
  85a7f8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a7ff:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a805:	41 b8 00 00 00 00    	mov    r8d,0x0
  85a80b:	b9 00 00 00 00       	mov    ecx,0x0
  85a810:	ba 00 00 00 00       	mov    edx,0x0
  85a815:	be 0e 00 00 00       	mov    esi,0xe
  85a81a:	48 89 c7             	mov    rdi,rax
  85a81d:	e8 30 22 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85a822:	b8 01 00 00 00       	mov    eax,0x1
  85a827:	eb 51                	jmp    85a87a <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x21640>
  85a829:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a82d:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  85a830:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  85a834:	8b 88 d4 00 00 00    	mov    ecx,DWORD PTR [rax+0xd4]
  85a83a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  85a83e:	8b 90 d0 00 00 00    	mov    edx,DWORD PTR [rax+0xd0]
  85a844:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a848:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a84f:	00 
  85a850:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a857:	00 
  85a858:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a85f:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a865:	41 89 d8             	mov    r8d,ebx
  85a868:	be 02 00 00 00       	mov    esi,0x2
  85a86d:	48 89 c7             	mov    rdi,rax
  85a870:	e8 dd 21 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85a875:	b8 01 00 00 00       	mov    eax,0x1
  85a87a:	48 83 c4 68          	add    rsp,0x68
  85a87e:	5b                   	pop    rbx
  85a87f:	c9                   	leave
  85a880:	c3                   	ret

--- call site ---
  85a989:	48 89 c7             	mov    rdi,rax
  85a98c:	e8 2b 9f c7 ff       	call   4d48bc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15842>
  85a991:	89 da                	mov    edx,ebx
  85a993:	89 c6                	mov    esi,eax
  85a995:	48 8b 05 2c 3b 63 01 	mov    rax,QWORD PTR [rip+0x1633b2c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  85a99c:	48 8d 78 28          	lea    rdi,[rax+0x28]
  85a9a0:	e8 ff f6 c6 ff       	call   4ca0a4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb02a>
  85a9a5:	89 c3                	mov    ebx,eax
  85a9a7:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a9ab:	48 89 c7             	mov    rdi,rax
  85a9ae:	e8 b7 2c d1 ff       	call   56d66a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x3bd9c>
  85a9b3:	39 c3                	cmp    ebx,eax
  85a9b5:	0f 9c c0             	setl   al
  85a9b8:	84 c0                	test   al,al
  85a9ba:	74 58                	je     85aa14 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x217da>
  85a9bc:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  85a9bf:	c1 e0 10             	shl    eax,0x10
  85a9c2:	89 c3                	mov    ebx,eax
  85a9c4:	03 5d e8             	add    ebx,DWORD PTR [rbp-0x18]
  85a9c7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  85a9cb:	48 89 c7             	mov    rdi,rax
  85a9ce:	e8 f7 f4 c5 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  85a9d3:	89 c2                	mov    edx,eax
  85a9d5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  85a9d9:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85a9e0:	00 
  85a9e1:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85a9e8:	00 
  85a9e9:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85a9f0:	41 b9 00 00 00 00    	mov    r9d,0x0
  85a9f6:	41 89 d8             	mov    r8d,ebx
  85a9f9:	89 d1                	mov    ecx,edx
  85a9fb:	ba ff ff ff ff       	mov    edx,0xffffffff
  85aa00:	be 03 00 00 00       	mov    esi,0x3
  85aa05:	48 89 c7             	mov    rdi,rax
  85aa08:	e8 45 20 d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85aa0d:	b8 01 00 00 00       	mov    eax,0x1
  85aa12:	eb 05                	jmp    85aa19 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x217df>
  85aa14:	b8 00 00 00 00       	mov    eax,0x0
  85aa19:	48 83 c4 58          	add    rsp,0x58
  85aa1d:	5b                   	pop    rbx

--- call site ---
  85ab07:	89 ca                	mov    edx,ecx
  85ab09:	0f af d0             	imul   edx,eax
  85ab0c:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  85ab0f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  85ab12:	89 cb                	mov    ebx,ecx
  85ab14:	29 c3                	sub    ebx,eax
  85ab16:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  85ab19:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  85ab1c:	89 ce                	mov    esi,ecx
  85ab1e:	29 c6                	sub    esi,eax
  85ab20:	89 f0                	mov    eax,esi
  85ab22:	0f af c3             	imul   eax,ebx
  85ab25:	8d 04 02             	lea    eax,[rdx+rax*1]
  85ab28:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  85ab2c:	0f 14 c0             	unpcklps xmm0,xmm0
  85ab2f:	0f 5a c0             	cvtps2pd xmm0,xmm0
  85ab32:	e8 01 0a bf ff       	call   44b538 <sqrt@plt>
  85ab37:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  85ab3b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  85ab3e:	81 7d ec c8 00 00 00 	cmp    DWORD PTR [rbp-0x14],0xc8
  85ab45:	7e 40                	jle    85ab87 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x2194d>
  85ab47:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  85ab4b:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  85ab4e:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  85ab51:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  85ab54:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  85ab58:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  85ab5f:	00 
  85ab60:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  85ab67:	00 
  85ab68:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  85ab6f:	41 b9 00 00 00 00    	mov    r9d,0x0
  85ab75:	41 89 d8             	mov    r8d,ebx
  85ab78:	be 02 00 00 00       	mov    esi,0x2
  85ab7d:	48 89 c7             	mov    rdi,rax
  85ab80:	e8 cd 1e d5 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  85ab85:	eb 1c                	jmp    85aba3 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x21969>
  85ab87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  85ab8b:	c7 80 04 0f 00 00 00 	mov    DWORD PTR [rax+0xf04],0x0
  85ab92:	00 00 00 
  85ab95:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]

--- call site ---
  8bb4b5:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  8bb4b8:	e9 f6 01 00 00       	jmp    8bb6b3 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1088b>
  8bb4bd:	48 8b 05 04 30 5d 01 	mov    rax,QWORD PTR [rip+0x15d3004]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  8bb4c4:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  8bb4cb:	be 01 00 00 00       	mov    esi,0x1
  8bb4d0:	48 89 c7             	mov    rdi,rax
  8bb4d3:	e8 64 9a c1 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  8bb4d8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  8bb4dc:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  8bb4e1:	0f 84 c5 01 00 00    	je     8bb6ac <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x10884>
  8bb4e7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  8bb4eb:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  8bb4f1:	48 8b 05 d0 2f 5d 01 	mov    rax,QWORD PTR [rip+0x15d2fd0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  8bb4f8:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  8bb4ff:	89 d6                	mov    esi,edx
  8bb501:	48 89 c7             	mov    rdi,rax
  8bb504:	e8 25 ff bf ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  8bb509:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  8bb50d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  8bb512:	0f 84 97 01 00 00    	je     8bb6af <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x10887>
  8bb518:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8bb51c:	89 c1                	mov    ecx,eax
  8bb51e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  8bb522:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  8bb525:	89 c2                	mov    edx,eax
  8bb527:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  8bb52b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  8bb532:	00 
  8bb533:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  8bb53a:	00 
  8bb53b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  8bb542:	41 b9 00 00 00 00    	mov    r9d,0x0
  8bb548:	41 b8 00 00 00 00    	mov    r8d,0x0
  8bb54e:	be 13 00 00 00       	mov    esi,0x13
  8bb553:	48 89 c7             	mov    rdi,rax
  8bb556:	e8 f7 14 cf ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  8bb55b:	e9 53 01 00 00       	jmp    8bb6b3 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1088b>
  8bb560:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  8bb564:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  8bb568:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  8bb56c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]

--- call site ---
  9ab5a7:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9ab5ab:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  9ab5ae:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  9ab5b2:	0f 8e 8d 00 00 00    	jle    9ab645 <_ZN22KRelayShareDataProcessD1Ev@@Base+0x1a01b>
  9ab5b8:	48 8b 05 09 2f 4e 01 	mov    rax,QWORD PTR [rip+0x14e2f09]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  9ab5bf:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  9ab5c6:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  9ab5c9:	89 d6                	mov    esi,edx
  9ab5cb:	48 89 c7             	mov    rdi,rax
  9ab5ce:	e8 69 99 b2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  9ab5d3:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  9ab5d7:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  9ab5dc:	74 67                	je     9ab645 <_ZN22KRelayShareDataProcessD1Ev@@Base+0x1a01b>
  9ab5de:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9ab5e2:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  9ab5e8:	48 8b 05 d9 2e 4e 01 	mov    rax,QWORD PTR [rip+0x14e2ed9]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  9ab5ef:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9ab5f6:	89 d6                	mov    esi,edx
  9ab5f8:	48 89 c7             	mov    rdi,rax
  9ab5fb:	e8 2e fe b0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  9ab600:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  9ab604:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  9ab609:	74 3a                	je     9ab645 <_ZN22KRelayShareDataProcessD1Ev@@Base+0x1a01b>
  9ab60b:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  9ab60e:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  9ab611:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9ab615:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  9ab61c:	00 
  9ab61d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  9ab624:	00 
  9ab625:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  9ab62c:	41 b9 00 00 00 00    	mov    r9d,0x0
  9ab632:	41 b8 00 00 00 00    	mov    r8d,0x0
  9ab638:	be 09 00 00 00       	mov    esi,0x9
  9ab63d:	48 89 c7             	mov    rdi,rax
  9ab640:	e8 0d 14 c0 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  9ab645:	b8 00 00 00 00       	mov    eax,0x0
  9ab64a:	c9                   	leave
  9ab64b:	c3                   	ret
  9ab64c:	55                   	push   rbp
  9ab64d:	48 89 e5             	mov    rbp,rsp

--- call site ---
  9dd714:	89 c6                	mov    esi,eax
  9dd716:	48 89 cf             	mov    rdi,rcx
  9dd719:	e8 c8 4d b1 ff       	call   4f24e6 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9664>
  9dd71e:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  9dd721:	74 07                	je     9dd72a <_ZN11KAffairDataD1Ev@@Base+0x22fec>
  9dd723:	b8 01 00 00 00       	mov    eax,0x1
  9dd728:	eb 05                	jmp    9dd72f <_ZN11KAffairDataD1Ev@@Base+0x22ff1>
  9dd72a:	b8 00 00 00 00       	mov    eax,0x0
  9dd72f:	84 c0                	test   al,al
  9dd731:	74 26                	je     9dd759 <_ZN11KAffairDataD1Ev@@Base+0x2301b>
  9dd733:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9dd737:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  9dd73e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  9dd741:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  9dd744:	41 b8 00 00 00 00    	mov    r8d,0x0
  9dd74a:	b9 01 00 00 00       	mov    ecx,0x1
  9dd74f:	89 c6                	mov    esi,eax
  9dd751:	48 89 df             	mov    rdi,rbx
  9dd754:	e8 f3 56 cd ff       	call   6b2e4c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x906a>
  9dd759:	44 8b 45 e0          	mov    r8d,DWORD PTR [rbp-0x20]
  9dd75d:	8b 7d dc             	mov    edi,DWORD PTR [rbp-0x24]
  9dd760:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  9dd763:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  9dd766:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  9dd769:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9dd76d:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  9dd774:	00 
  9dd775:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  9dd77c:	00 
  9dd77d:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  9dd780:	89 34 24             	mov    DWORD PTR [rsp],esi
  9dd783:	45 89 c1             	mov    r9d,r8d
  9dd786:	41 89 f8             	mov    r8d,edi
  9dd789:	89 de                	mov    esi,ebx
  9dd78b:	48 89 c7             	mov    rdi,rax
  9dd78e:	e8 bf f2 bc ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  9dd793:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9dd797:	f2 0f 10 05 d9 b6 a8 	movsd  xmm0,QWORD PTR [rip+0xa8b6d9]        # 1468e78 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x7d9f8>
  9dd79e:	00 
  9dd79f:	48 89 c7             	mov    rdi,rax
  9dd7a2:	e8 5d 82 5a 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>

--- call site ---
  9ddb53:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  9ddb56:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddb5a:	be 05 00 00 00       	mov    esi,0x5
  9ddb5f:	48 89 c7             	mov    rdi,rax
  9ddb62:	e8 33 7b 5a 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  9ddb67:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9ddb6b:	c1 e0 05             	shl    eax,0x5
  9ddb6e:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  9ddb71:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9ddb75:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  9ddb7c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  9ddb7f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  9ddb82:	41 b8 00 00 00 00    	mov    r8d,0x0
  9ddb88:	b9 01 00 00 00       	mov    ecx,0x1
  9ddb8d:	89 c6                	mov    esi,eax
  9ddb8f:	48 89 df             	mov    rdi,rbx
  9ddb92:	e8 b5 52 cd ff       	call   6b2e4c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x906a>
  9ddb97:	84 c0                	test   al,al
  9ddb99:	74 5d                	je     9ddbf8 <_ZN11KAffairDataD1Ev@@Base+0x234ba>
  9ddb9b:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  9ddb9e:	c1 e0 10             	shl    eax,0x10
  9ddba1:	89 c3                	mov    ebx,eax
  9ddba3:	0b 5d d8             	or     ebx,DWORD PTR [rbp-0x28]
  9ddba6:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  9ddba9:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  9ddbac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  9ddbb0:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  9ddbb7:	00 
  9ddbb8:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  9ddbbf:	00 
  9ddbc0:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  9ddbc7:	41 b9 00 00 00 00    	mov    r9d,0x0
  9ddbcd:	41 89 d8             	mov    r8d,ebx
  9ddbd0:	be 03 00 00 00       	mov    esi,0x3
  9ddbd5:	48 89 c7             	mov    rdi,rax
  9ddbd8:	e8 75 ee bc ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  9ddbdd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9ddbe1:	f2 0f 10 05 8f b2 a8 	movsd  xmm0,QWORD PTR [rip+0xa8b28f]        # 1468e78 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x7d9f8>
  9ddbe8:	00 
  9ddbe9:	48 89 c7             	mov    rdi,rax
  9ddbec:	e8 13 7e 5a 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>

--- call site ---
  9ddd9b:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  9ddda0:	75 0a                	jne    9dddac <_ZN11KAffairDataD1Ev@@Base+0x2366e>
  9ddda2:	b8 00 00 00 00       	mov    eax,0x0
  9ddda7:	e9 ab 00 00 00       	jmp    9dde57 <_ZN11KAffairDataD1Ev@@Base+0x23719>
  9dddac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9dddb0:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  9dddb7:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  9dddba:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  9dddbd:	41 b8 00 00 00 00    	mov    r8d,0x0
  9dddc3:	b9 01 00 00 00       	mov    ecx,0x1
  9dddc8:	89 c6                	mov    esi,eax
  9dddca:	48 89 df             	mov    rdi,rbx
  9dddcd:	e8 7a 50 cd ff       	call   6b2e4c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x906a>
  9dddd2:	84 c0                	test   al,al
  9dddd4:	74 6c                	je     9dde42 <_ZN11KAffairDataD1Ev@@Base+0x23704>
  9dddd6:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  9dddd9:	c1 e0 10             	shl    eax,0x10
  9ddddc:	89 c3                	mov    ebx,eax
  9dddde:	0b 5d d4             	or     ebx,DWORD PTR [rbp-0x2c]
  9ddde1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  9ddde5:	48 89 c7             	mov    rdi,rax
  9ddde8:	e8 dd c0 ad ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  9ddded:	89 c2                	mov    edx,eax
  9dddef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  9dddf3:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  9dddfa:	00 
  9dddfb:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  9dde02:	00 
  9dde03:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  9dde0a:	41 b9 00 00 00 00    	mov    r9d,0x0
  9dde10:	41 89 d8             	mov    r8d,ebx
  9dde13:	89 d1                	mov    ecx,edx
  9dde15:	ba ff ff ff ff       	mov    edx,0xffffffff
  9dde1a:	be 03 00 00 00       	mov    esi,0x3
  9dde1f:	48 89 c7             	mov    rdi,rax
  9dde22:	e8 2b ec bc ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  9dde27:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  9dde2b:	f2 0f 10 05 45 b0 a8 	movsd  xmm0,QWORD PTR [rip+0xa8b045]        # 1468e78 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x7d9f8>
  9dde32:	00 
  9dde33:	48 89 c7             	mov    rdi,rax
  9dde36:	e8 c9 7b 5a 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>

--- call site ---
  9df215:	48 89 c7             	mov    rdi,rax
  9df218:	e8 7d 64 5a 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  9df21d:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9df221:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  9df224:	48 8b 05 9d f2 4a 01 	mov    rax,QWORD PTR [rip+0x14af29d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  9df22b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  9df232:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  9df235:	89 d6                	mov    esi,edx
  9df237:	48 89 c7             	mov    rdi,rax
  9df23a:	e8 ef c1 ad ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  9df23f:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  9df243:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  9df248:	74 77                	je     9df2c1 <_ZN11KAffairDataD1Ev@@Base+0x24b83>
  9df24a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9df24e:	be 02 00 00 00       	mov    esi,0x2
  9df253:	48 89 c7             	mov    rdi,rax
  9df256:	e8 3f 64 5a 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  9df25b:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  9df25f:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  9df262:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9df266:	48 89 c7             	mov    rdi,rax
  9df269:	e8 5c ac ad ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  9df26e:	89 c1                	mov    ecx,eax
  9df270:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  9df273:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9df277:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  9df27e:	00 
  9df27f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  9df286:	00 
  9df287:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  9df28e:	41 b9 00 00 00 00    	mov    r9d,0x0
  9df294:	41 89 c8             	mov    r8d,ecx
  9df297:	b9 01 00 00 00       	mov    ecx,0x1
  9df29c:	be 11 00 00 00       	mov    esi,0x11
  9df2a1:	48 89 c7             	mov    rdi,rax
  9df2a4:	e8 a9 d7 bc ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  9df2a9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  9df2ad:	f2 0f 10 05 c3 9b a8 	movsd  xmm0,QWORD PTR [rip+0xa89bc3]        # 1468e78 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x7d9f8>
  9df2b4:	00 
  9df2b5:	48 89 c7             	mov    rdi,rax
  9df2b8:	e8 47 67 5a 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>

--- call site ---
  b09a4d:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  b09a50:	83 c2 14             	add    edx,0x14
  b09a53:	39 d0                	cmp    eax,edx
  b09a55:	0f 9f c0             	setg   al
  b09a58:	84 c0                	test   al,al
  b09a5a:	0f 84 83 00 00 00    	je     b09ae3 <_ZN19KGestConventionRankD1Ev@@Base+0xf2af>
  b09a60:	8b 75 90             	mov    esi,DWORD PTR [rbp-0x70]
  b09a63:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  b09a66:	8b 55 88             	mov    edx,DWORD PTR [rbp-0x78]
  b09a69:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  b09a6c:	48 8d 7d 84          	lea    rdi,[rbp-0x7c]
  b09a70:	8b 5d b0             	mov    ebx,DWORD PTR [rbp-0x50]
  b09a73:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  b09a77:	48 8d 5d 80          	lea    rbx,[rbp-0x80]
  b09a7b:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  b09a7f:	49 89 f9             	mov    r9,rdi
  b09a82:	41 89 f0             	mov    r8d,esi
  b09a85:	89 c6                	mov    esi,eax
  b09a87:	48 8b 05 5a 2f 38 01 	mov    rax,QWORD PTR [rip+0x1382f5a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  b09a8e:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  b09a95:	e8 10 85 b3 ff       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  b09a9a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  b09a9e:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  b09aa1:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  b09aa4:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  b09aa7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  b09aab:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  b09ab2:	00 
  b09ab3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  b09aba:	00 
  b09abb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  b09ac2:	41 b9 00 00 00 00    	mov    r9d,0x0
  b09ac8:	41 89 d8             	mov    r8d,ebx
  b09acb:	be 02 00 00 00       	mov    esi,0x2
  b09ad0:	48 89 c7             	mov    rdi,rax
  b09ad3:	e8 7a 2f aa ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  b09ad8:	b8 01 00 00 00       	mov    eax,0x1
  b09add:	e9 24 01 00 00       	jmp    b09c06 <_ZN19KGestConventionRankD1Ev@@Base+0xf3d2>
  b09ae2:	90                   	nop
  b09ae3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09ae7:	0f b7 00             	movzx  eax,WORD PTR [rax]

--- call site ---
  b09b3d:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  b09b40:	0f 8f a9 00 00 00    	jg     b09bef <_ZN19KGestConventionRankD1Ev@@Base+0xf3bb>
  b09b46:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09b4a:	0f b7 00             	movzx  eax,WORD PTR [rax]
  b09b4d:	98                   	cwde
  b09b4e:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  b09b52:	48 8d 9a d8 14 00 00 	lea    rbx,[rdx+0x14d8]
  b09b59:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  b09b5c:	41 b8 00 00 00 00    	mov    r8d,0x0
  b09b62:	b9 01 00 00 00       	mov    ecx,0x1
  b09b67:	89 c6                	mov    esi,eax
  b09b69:	48 89 df             	mov    rdi,rbx
  b09b6c:	e8 db 92 ba ff       	call   6b2e4c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x906a>
  b09b71:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09b75:	0f b7 00             	movzx  eax,WORD PTR [rax]
  b09b78:	0f bf d0             	movsx  edx,ax
  b09b7b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09b7f:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  b09b83:	98                   	cwde
  b09b84:	c1 e0 10             	shl    eax,0x10
  b09b87:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  b09b8a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09b8e:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  b09b91:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  b09b95:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  b09b98:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  b09b9c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  b09ba3:	00 
  b09ba4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  b09bab:	00 
  b09bac:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  b09bb3:	41 b9 00 00 00 00    	mov    r9d,0x0
  b09bb9:	41 89 d8             	mov    r8d,ebx
  b09bbc:	be 03 00 00 00       	mov    esi,0x3
  b09bc1:	48 89 c7             	mov    rdi,rax
  b09bc4:	e8 89 2e aa ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  b09bc9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  b09bcd:	48 05 f8 0e 00 00    	add    rax,0xef8
  b09bd3:	48 89 c7             	mov    rdi,rax
  b09bd6:	e8 c5 60 00 00       	call   b0fca0 <_ZN19KGestConventionRankD1Ev@@Base+0x1546c>
  b09bdb:	b8 01 00 00 00       	mov    eax,0x1

--- call site ---
  b09e9e:	7f 07                	jg     b09ea7 <_ZN19KGestConventionRankD1Ev@@Base+0xf673>
  b09ea0:	c7 45 e4 28 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x28
  b09ea7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  b09eab:	be 01 00 00 00       	mov    esi,0x1
  b09eb0:	48 89 c7             	mov    rdi,rax
  b09eb3:	e8 4e aa 9c ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  b09eb8:	85 c0                	test   eax,eax
  b09eba:	75 16                	jne    b09ed2 <_ZN19KGestConventionRankD1Ev@@Base+0xf69e>
  b09ebc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b09ebf:	83 c0 10             	add    eax,0x10
  b09ec2:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  b09ec5:	7c 0b                	jl     b09ed2 <_ZN19KGestConventionRankD1Ev@@Base+0xf69e>
  b09ec7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b09eca:	83 c0 10             	add    eax,0x10
  b09ecd:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  b09ed0:	7d 07                	jge    b09ed9 <_ZN19KGestConventionRankD1Ev@@Base+0xf6a5>
  b09ed2:	b8 01 00 00 00       	mov    eax,0x1
  b09ed7:	eb 05                	jmp    b09ede <_ZN19KGestConventionRankD1Ev@@Base+0xf6aa>
  b09ed9:	b8 00 00 00 00       	mov    eax,0x0
  b09ede:	84 c0                	test   al,al
  b09ee0:	74 3e                	je     b09f20 <_ZN19KGestConventionRankD1Ev@@Base+0xf6ec>
  b09ee2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  b09ee6:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  b09ee9:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  b09eec:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  b09eef:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  b09ef3:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  b09efa:	00 
  b09efb:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  b09f02:	00 
  b09f03:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  b09f0a:	41 b9 00 00 00 00    	mov    r9d,0x0
  b09f10:	41 89 d8             	mov    r8d,ebx
  b09f13:	be 02 00 00 00       	mov    esi,0x2
  b09f18:	48 89 c7             	mov    rdi,rax
  b09f1b:	e8 32 2b aa ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  b09f20:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  b09f27:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  b09f2a:	48 83 c4 68          	add    rsp,0x68
  b09f2e:	5b                   	pop    rbx
  b09f2f:	c9                   	leave

--- call site ---
  e0a1e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0a1ec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1ef:	48 83 c0 18          	add    rax,0x18
  e0a1f3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0a1f6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  e0a1f9:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  e0a1fd:	be 01 00 00 00       	mov    esi,0x1
  e0a202:	48 89 cf             	mov    rdi,rcx
  e0a205:	ff d0                	call   rax
  e0a207:	83 e0 02             	and    eax,0x2
  e0a20a:	85 c0                	test   eax,eax
  e0a20c:	0f 95 c0             	setne  al
  e0a20f:	84 c0                	test   al,al
  e0a211:	74 5c                	je     e0a26f <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20679>
  e0a213:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a216:	89 c2                	mov    edx,eax
  e0a218:	c1 e2 10             	shl    edx,0x10
  e0a21b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a21e:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a221:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a228:	48 89 c7             	mov    rdi,rax
  e0a22b:	e8 9a fc 6a ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e0a230:	89 c2                	mov    edx,eax
  e0a232:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a239:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a240:	00 
  e0a241:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a248:	00 
  e0a249:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a250:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a256:	41 89 d8             	mov    r8d,ebx
  e0a259:	89 d1                	mov    ecx,edx
  e0a25b:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a260:	be 03 00 00 00       	mov    esi,0x3
  e0a265:	48 89 c7             	mov    rdi,rax
  e0a268:	e8 e5 27 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a26d:	eb 5a                	jmp    e0a2c9 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206d3>
  e0a26f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a272:	89 c2                	mov    edx,eax
  e0a274:	c1 e2 10             	shl    edx,0x10
  e0a277:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]

--- call site ---
  e0a232:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a239:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a240:	00 
  e0a241:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a248:	00 
  e0a249:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a250:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a256:	41 89 d8             	mov    r8d,ebx
  e0a259:	89 d1                	mov    ecx,edx
  e0a25b:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a260:	be 03 00 00 00       	mov    esi,0x3
  e0a265:	48 89 c7             	mov    rdi,rax
  e0a268:	e8 e5 27 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a26d:	eb 5a                	jmp    e0a2c9 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x206d3>
  e0a26f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  e0a272:	89 c2                	mov    edx,eax
  e0a274:	c1 e2 10             	shl    edx,0x10
  e0a277:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e0a27a:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a27d:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  e0a284:	48 89 c7             	mov    rdi,rax
  e0a287:	e8 3e fc 6a ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  e0a28c:	89 c2                	mov    edx,eax
  e0a28e:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  e0a295:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a29c:	00 
  e0a29d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a2a4:	00 
  e0a2a5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a2ac:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a2b2:	41 89 d8             	mov    r8d,ebx
  e0a2b5:	89 d1                	mov    ecx,edx
  e0a2b7:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a2bc:	be 03 00 00 00       	mov    esi,0x3
  e0a2c1:	48 89 c7             	mov    rdi,rax
  e0a2c4:	e8 89 27 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0a2c9:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  e0a2d0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e0a2d3:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  e0a2da:	5b                   	pop    rbx
  e0a2db:	c9                   	leave

--- call site ---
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

--- call site ---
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

--- call site ---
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

--- call site ---
  e0aa77:	83 e0 0f             	and    eax,0xf
  e0aa7a:	85 c0                	test   eax,eax
  e0aa7c:	0f 94 c0             	sete   al
  e0aa7f:	84 c0                	test   al,al
  e0aa81:	0f 84 88 00 00 00    	je     e0ab0f <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20f19>
  e0aa87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aa8b:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  e0aa8f:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  e0aa93:	48 89 ce             	mov    rsi,rcx
  e0aa96:	48 89 c7             	mov    rdi,rax
  e0aa99:	e8 ec 51 7f ff       	call   5ffc8a <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x6f6>
  e0aa9e:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e0aaa1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0aaa4:	48 8d 5d e4          	lea    rbx,[rbp-0x1c]
  e0aaa8:	48 8d 4d e8          	lea    rcx,[rbp-0x18]
  e0aaac:	41 b9 00 02 00 00    	mov    r9d,0x200
  e0aab2:	49 89 d8             	mov    r8,rbx
  e0aab5:	89 c6                	mov    esi,eax
  e0aab7:	48 8b 05 2a 1f 08 01 	mov    rax,QWORD PTR [rip+0x1081f2a]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e0aabe:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0aac5:	e8 ea 67 83 ff       	call   6412b4 <_ZN11KResListSvrD1Ev@@Base+0x17104>
  e0aaca:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aace:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0aad1:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e0aad4:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0aad7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aadb:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0aae2:	00 
  e0aae3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0aaea:	00 
  e0aaeb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0aaf2:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0aaf8:	41 89 d8             	mov    r8d,ebx
  e0aafb:	be 02 00 00 00       	mov    esi,0x2
  e0ab00:	48 89 c7             	mov    rdi,rax
  e0ab03:	e8 4a 1f 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0ab08:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e0ab0f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0ab12:	48 83 c4 68          	add    rsp,0x68
  e0ab16:	5b                   	pop    rbx
  e0ab17:	c9                   	leave

--- call site ---
  e0ab4c:	85 c0                	test   eax,eax
  e0ab4e:	7e 07                	jle    e0ab57 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20f61>
  e0ab50:	b8 01 00 00 00       	mov    eax,0x1
  e0ab55:	eb 05                	jmp    e0ab5c <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20f66>
  e0ab57:	b8 00 00 00 00       	mov    eax,0x0
  e0ab5c:	84 c0                	test   al,al
  e0ab5e:	0f 84 86 00 00 00    	je     e0abea <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x20ff4>
  e0ab64:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab68:	8b b0 10 0f 00 00    	mov    esi,DWORD PTR [rax+0xf10]
  e0ab6e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab72:	8b 90 9c 00 00 00    	mov    edx,DWORD PTR [rax+0x9c]
  e0ab78:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab7c:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e0ab82:	48 8d 5d e4          	lea    rbx,[rbp-0x1c]
  e0ab86:	48 8d 4d e8          	lea    rcx,[rbp-0x18]
  e0ab8a:	41 89 f1             	mov    r9d,esi
  e0ab8d:	49 89 d8             	mov    r8,rbx
  e0ab90:	89 c6                	mov    esi,eax
  e0ab92:	48 8b 05 4f 1e 08 01 	mov    rax,QWORD PTR [rip+0x1081e4f]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e0ab99:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0aba0:	e8 0f 67 83 ff       	call   6412b4 <_ZN11KResListSvrD1Ev@@Base+0x17104>
  e0aba5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0aba9:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0abac:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e0abaf:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0abb2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0abb6:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0abbd:	00 
  e0abbe:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0abc5:	00 
  e0abc6:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0abcd:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0abd3:	41 89 d8             	mov    r8d,ebx
  e0abd6:	be 02 00 00 00       	mov    esi,0x2
  e0abdb:	48 89 c7             	mov    rdi,rax
  e0abde:	e8 6f 1e 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0abe3:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e0abea:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0abed:	48 83 c4 58          	add    rsp,0x58
  e0abf1:	5b                   	pop    rbx
  e0abf2:	c9                   	leave

--- call site ---
  e0b426:	48 89 c7             	mov    rdi,rax
  e0b429:	e8 e4 6f 6e ff       	call   4f2412 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9590>
  e0b42e:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0b432:	8b 92 08 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf08]
  e0b438:	48 63 d2             	movsxd rdx,edx
  e0b43b:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  e0b442:	48 01 d0             	add    rax,rdx
  e0b445:	48 8d 50 68          	lea    rdx,[rax+0x68]
  e0b449:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0b44d:	48 05 28 12 00 00    	add    rax,0x1228
  e0b453:	48 89 d6             	mov    rsi,rdx
  e0b456:	48 89 c7             	mov    rdi,rax
  e0b459:	e8 fa 9b 6e ff       	call   4f5058 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1cb2>
  e0b45e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0b462:	8b 80 08 0f 00 00    	mov    eax,DWORD PTR [rax+0xf08]
  e0b468:	ba 00 00 00 00       	mov    edx,0x0
  e0b46d:	89 c6                	mov    esi,eax
  e0b46f:	48 8b 05 aa 0e 08 01 	mov    rax,QWORD PTR [rip+0x1080eaa]        # 1e8c320 <g_ObjSet@@Base-0xb4da40>
  e0b476:	48 89 c7             	mov    rdi,rax
  e0b479:	e8 a2 80 9a ff       	call   7b3520 <_ZN10KObjectSetD1Ev@@Base+0x18e8>
  e0b47e:	eb 3e                	jmp    e0b4be <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x218c8>
  e0b480:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0b484:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0b487:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e0b48a:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0b48d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0b491:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0b498:	00 
  e0b499:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0b4a0:	00 
  e0b4a1:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0b4a8:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0b4ae:	41 89 d8             	mov    r8d,ebx
  e0b4b1:	be 02 00 00 00       	mov    esi,0x2
  e0b4b6:	48 89 c7             	mov    rdi,rax
  e0b4b9:	e8 94 15 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0b4be:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e0b4c5:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0b4c8:	48 83 c4 68          	add    rsp,0x68
  e0b4cc:	5b                   	pop    rbx
  e0b4cd:	c9                   	leave

--- call site ---
  e0b68e:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  e0b691:	7c 0b                	jl     e0b69e <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21aa8>
  e0b693:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b696:	83 c0 10             	add    eax,0x10
  e0b699:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  e0b69c:	7d 78                	jge    e0b716 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21b20>
  e0b69e:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  e0b6a1:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  e0b6a4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b6a7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0b6aa:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  e0b6ae:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  e0b6b1:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  e0b6b5:	48 8d 5d c8          	lea    rbx,[rbp-0x38]
  e0b6b9:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  e0b6bd:	49 89 f9             	mov    r9,rdi
  e0b6c0:	41 89 f0             	mov    r8d,esi
  e0b6c3:	89 c6                	mov    esi,eax
  e0b6c5:	48 8b 05 1c 13 08 01 	mov    rax,QWORD PTR [rip+0x108131c]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e0b6cc:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0b6d3:	e8 d2 68 83 ff       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  e0b6d8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6dc:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0b6df:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e0b6e2:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e0b6e5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b6e9:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0b6f0:	00 
  e0b6f1:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0b6f8:	00 
  e0b6f9:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0b700:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0b706:	41 89 d8             	mov    r8d,ebx
  e0b709:	be 02 00 00 00       	mov    esi,0x2
  e0b70e:	48 89 c7             	mov    rdi,rax
  e0b711:	e8 3c 13 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0b716:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b71d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0b720:	48 83 c4 78          	add    rsp,0x78
  e0b724:	5b                   	pop    rbx
  e0b725:	c9                   	leave

--- call site ---
  e0b7eb:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  e0b7ee:	7c 0b                	jl     e0b7fb <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21c05>
  e0b7f0:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0b7f3:	83 c0 10             	add    eax,0x10
  e0b7f6:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  e0b7f9:	7d 78                	jge    e0b873 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x21c7d>
  e0b7fb:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  e0b7fe:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  e0b801:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0b804:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0b807:	48 8d 7d cc          	lea    rdi,[rbp-0x34]
  e0b80b:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  e0b80e:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  e0b812:	48 8d 5d c8          	lea    rbx,[rbp-0x38]
  e0b816:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  e0b81a:	49 89 f9             	mov    r9,rdi
  e0b81d:	41 89 f0             	mov    r8d,esi
  e0b820:	89 c6                	mov    esi,eax
  e0b822:	48 8b 05 bf 11 08 01 	mov    rax,QWORD PTR [rip+0x10811bf]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  e0b829:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0b830:	e8 75 67 83 ff       	call   641faa <_ZN11KResListSvrD1Ev@@Base+0x17dfa>
  e0b835:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b839:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0b83c:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e0b83f:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e0b842:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e0b846:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0b84d:	00 
  e0b84e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0b855:	00 
  e0b856:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0b85d:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0b863:	41 89 d8             	mov    r8d,ebx
  e0b866:	be 02 00 00 00       	mov    esi,0x2
  e0b86b:	48 89 c7             	mov    rdi,rax
  e0b86e:	e8 df 11 7a ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e0b873:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  e0b87a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0b87d:	48 83 c4 78          	add    rsp,0x78
  e0b881:	5b                   	pop    rbx
  e0b882:	c9                   	leave

--- call site ---
  e4aa30:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e4aa34:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e4aa37:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e4aa3b:	be 03 00 00 00       	mov    esi,0x3
  e4aa40:	48 89 c7             	mov    rdi,rax
  e4aa43:	e8 52 ac 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e4aa48:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e4aa4c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e4aa4f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e4aa53:	be 04 00 00 00       	mov    esi,0x4
  e4aa58:	48 89 c7             	mov    rdi,rax
  e4aa5b:	e8 3a ac 13 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e4aa60:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e4aa64:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e4aa67:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e4aa6a:	89 c2                	mov    edx,eax
  e4aa6c:	c1 e2 10             	shl    edx,0x10
  e4aa6f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e4aa72:	c1 e0 08             	shl    eax,0x8
  e4aa75:	8d 04 02             	lea    eax,[rdx+rax*1]
  e4aa78:	83 c0 02             	add    eax,0x2
  e4aa7b:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e4aa7e:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  e4aa81:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e4aa84:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  e4aa87:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e4aa8b:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e4aa92:	00 
  e4aa93:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e4aa9a:	00 
  e4aa9b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e4aaa2:	41 b9 00 00 00 00    	mov    r9d,0x0
  e4aaa8:	41 89 d8             	mov    r8d,ebx
  e4aaab:	be 14 00 00 00       	mov    esi,0x14
  e4aab0:	48 89 c7             	mov    rdi,rax
  e4aab3:	e8 9a 1f 76 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e4aab8:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
  e4aabf:	f2 0f 2a 45 c4       	cvtsi2sd xmm0,DWORD PTR [rbp-0x3c]
  e4aac4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e4aac8:	48 89 c7             	mov    rdi,rax
  e4aacb:	e8 34 af 13 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>

--- call site ---
  e5c88d:	48 83 ec 50          	sub    rsp,0x50
  e5c891:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e5c895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e5c899:	48 89 c7             	mov    rdi,rax
  e5c89c:	e8 56 84 12 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  e5c8a1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e5c8a4:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  e5c8a8:	74 07                	je     e5c8b1 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5102d>
  e5c8aa:	b8 00 00 00 00       	mov    eax,0x0
  e5c8af:	eb 7e                	jmp    e5c92f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x510ab>
  e5c8b1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e5c8b5:	48 89 c7             	mov    rdi,rax
  e5c8b8:	e8 8d 8a fd ff       	call   e3534a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29ac6>
  e5c8bd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  e5c8c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e5c8c5:	be 01 00 00 00       	mov    esi,0x1
  e5c8ca:	48 89 c7             	mov    rdi,rax
  e5c8cd:	e8 c8 8d 12 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e5c8d2:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e5c8d6:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  e5c8d9:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  e5c8de:	74 4a                	je     e5c92a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x510a6>
  e5c8e0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e5c8e4:	48 8b 80 80 01 00 00 	mov    rax,QWORD PTR [rax+0x180]
  e5c8eb:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  e5c8ee:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e5c8f5:	00 
  e5c8f6:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e5c8fd:	00 
  e5c8fe:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e5c905:	41 b9 00 00 00 00    	mov    r9d,0x0
  e5c90b:	41 b8 00 00 00 00    	mov    r8d,0x0
  e5c911:	b9 00 00 00 00       	mov    ecx,0x0
  e5c916:	be 16 00 00 00       	mov    esi,0x16
  e5c91b:	48 89 c7             	mov    rdi,rax
  e5c91e:	e8 2f 01 75 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e5c923:	b8 00 00 00 00       	mov    eax,0x0
  e5c928:	eb 05                	jmp    e5c92f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x510ab>
  e5c92a:	b8 00 00 00 00       	mov    eax,0x0
  e5c92f:	c9                   	leave
  e5c930:	c3                   	ret

--- call site ---
  e5c8fe:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e5c905:	41 b9 00 00 00 00    	mov    r9d,0x0
  e5c90b:	41 b8 00 00 00 00    	mov    r8d,0x0
  e5c911:	b9 00 00 00 00       	mov    ecx,0x0
  e5c916:	be 16 00 00 00       	mov    esi,0x16
  e5c91b:	48 89 c7             	mov    rdi,rax
  e5c91e:	e8 2f 01 75 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e5c923:	b8 00 00 00 00       	mov    eax,0x0
  e5c928:	eb 05                	jmp    e5c92f <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x510ab>
  e5c92a:	b8 00 00 00 00       	mov    eax,0x0
  e5c92f:	c9                   	leave
  e5c930:	c3                   	ret
  e5c931:	55                   	push   rbp
  e5c932:	48 89 e5             	mov    rbp,rsp
  e5c935:	48 83 ec 40          	sub    rsp,0x40
  e5c939:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e5c93d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e5c941:	48 89 c7             	mov    rdi,rax
  e5c944:	e8 01 8a fd ff       	call   e3534a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x29ac6>
  e5c949:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e5c94d:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e5c952:	74 45                	je     e5c999 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x51115>
  e5c954:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e5c958:	48 8b 80 80 01 00 00 	mov    rax,QWORD PTR [rax+0x180]
  e5c95f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e5c966:	00 
  e5c967:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e5c96e:	00 
  e5c96f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e5c976:	41 b9 00 00 00 00    	mov    r9d,0x0
  e5c97c:	41 b8 00 00 00 00    	mov    r8d,0x0
  e5c982:	b9 00 00 00 00       	mov    ecx,0x0
  e5c987:	ba 00 00 00 00       	mov    edx,0x0
  e5c98c:	be 17 00 00 00       	mov    esi,0x17
  e5c991:	48 89 c7             	mov    rdi,rax
  e5c994:	e8 b9 00 75 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e5c999:	b8 00 00 00 00       	mov    eax,0x0
  e5c99e:	c9                   	leave
  e5c99f:	c3                   	ret
  e5c9a0:	55                   	push   rbp
  e5c9a1:	48 89 e5             	mov    rbp,rsp

--- call site ---
  e68bf4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e68bfb:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e68bfe:	89 d6                	mov    esi,edx
  e68c00:	48 89 c7             	mov    rdi,rax
  e68c03:	e8 26 28 65 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e68c08:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  e68c0c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  e68c11:	0f 84 89 00 00 00    	je     e68ca0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5d41c>
  e68c17:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e68c1b:	48 89 c7             	mov    rdi,rax
  e68c1e:	e8 07 bd 66 ff       	call   4d492a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x158b0>
  e68c23:	85 c0                	test   eax,eax
  e68c25:	0f 94 c0             	sete   al
  e68c28:	84 c0                	test   al,al
  e68c2a:	75 74                	jne    e68ca0 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5d41c>
  e68c2c:	83 7d fc 01          	cmp    DWORD PTR [rbp-0x4],0x1
  e68c30:	7e 18                	jle    e68c4a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5d3c6>
  e68c32:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e68c36:	be 02 00 00 00       	mov    esi,0x2
  e68c3b:	48 89 c7             	mov    rdi,rax
  e68c3e:	e8 57 ca 11 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  e68c43:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e68c47:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e68c4a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e68c4e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e68c55:	00 
  e68c56:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e68c5d:	00 
  e68c5e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e68c65:	41 b9 00 00 00 00    	mov    r9d,0x0
  e68c6b:	41 b8 00 00 00 00    	mov    r8d,0x0
  e68c71:	b9 00 00 00 00       	mov    ecx,0x0
  e68c76:	ba 00 00 00 00       	mov    edx,0x0
  e68c7b:	be 09 00 00 00       	mov    esi,0x9
  e68c80:	48 89 c7             	mov    rdi,rax
  e68c83:	e8 ca 3d 74 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e68c88:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e68c8b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e68c8f:	89 d6                	mov    esi,edx
  e68c91:	48 89 c7             	mov    rdi,rax
  e68c94:	e8 a7 c9 74 ff       	call   5b5640 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83d72>

--- call site ---
  e6937d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e69380:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  e69383:	48 98                	cdqe
  e69385:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e6938c:	48 01 c2             	add    rdx,rax
  e6938f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  e69393:	48 89 c6             	mov    rsi,rax
  e69396:	48 89 d7             	mov    rdi,rdx
  e69399:	e8 8a 4c 87 ff       	call   6de028 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13d1e>
  e6939e:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  e693a1:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  e693a5:	7f 07                	jg     e693ae <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5db2a>
  e693a7:	b8 00 00 00 00       	mov    eax,0x0
  e693ac:	eb 69                	jmp    e69417 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5db93>
  e693ae:	48 8b 05 13 51 02 01 	mov    rax,QWORD PTR [rip+0x1025113]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  e693b5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e693bc:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e693bf:	89 d6                	mov    esi,edx
  e693c1:	48 89 c7             	mov    rdi,rax
  e693c4:	e8 65 20 65 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  e693c9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e693cd:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e693d2:	74 3e                	je     e69412 <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x5db8e>
  e693d4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e693d8:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e693df:	00 
  e693e0:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e693e7:	00 
  e693e8:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e693ef:	41 b9 00 00 00 00    	mov    r9d,0x0
  e693f5:	41 b8 00 00 00 00    	mov    r8d,0x0
  e693fb:	b9 00 00 00 00       	mov    ecx,0x0
  e69400:	ba 00 00 00 00       	mov    edx,0x0
  e69405:	be 08 00 00 00       	mov    esi,0x8
  e6940a:	48 89 c7             	mov    rdi,rax
  e6940d:	e8 40 36 74 ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  e69412:	b8 00 00 00 00       	mov    eax,0x0
  e69417:	c9                   	leave
  e69418:	c3                   	ret
  e69419:	55                   	push   rbp
  e6941a:	48 89 e5             	mov    rbp,rsp
