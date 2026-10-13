
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005305e0 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base>:
  5305e0:	55                                              	push   rbp
  5305e1:	48 89 e5                                        	mov    rbp,rsp
  5305e4:	41 54                                           	push   r12
  5305e6:	53                                              	push   rbx
  5305e7:	48 83 ec 20                                     	sub    rsp,0x20
  5305eb:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  5305ef:	48 89 75 d0                                     	mov    QWORD PTR [rbp-0x30],rsi
  5305f3:	48 c7 45 e8 00 00 00 00                         	mov    QWORD PTR [rbp-0x18],0x0
  5305fb:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5305ff:	48 89 c7                                        	mov    rdi,rax
  530602:	e8 e7 98 f8 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  530607:	85 c0                                           	test   eax,eax
  530609:	0f 95 c0                                        	setne  al
  53060c:	84 c0                                           	test   al,al
  53060e:	74 10                                           	je     530620 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x40>
  530610:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530614:	48 89 c7                                        	mov    rdi,rax
  530617:	e8 78 f5 0c 00                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  53061c:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  530620:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530624:	0f b7 80 f4 00 00 00                            	movzx  eax,WORD PTR [rax+0xf4]
  53062b:	0f bf d8                                        	movsx  ebx,ax
  53062e:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530632:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530638:	be 12 00 00 00                                  	mov    esi,0x12
  53063d:	48 89 c7                                        	mov    rdi,rax
  530640:	e8 f5 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530645:	39 c3                                           	cmp    ebx,eax
  530647:	0f 95 c0                                        	setne  al
  53064a:	84 c0                                           	test   al,al
  53064c:	74 37                                           	je     530685 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0xa5>
  53064e:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530652:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530658:	be 12 00 00 00                                  	mov    esi,0x12
  53065d:	48 89 c7                                        	mov    rdi,rax
  530660:	e8 d5 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530665:	89 c2                                           	mov    edx,eax
  530667:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53066b:	be 34 00 00 00                                  	mov    esi,0x34
  530670:	48 89 c7                                        	mov    rdi,rax
  530673:	e8 3a 23 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  530678:	85 c0                                           	test   eax,eax
  53067a:	0f 94 c0                                        	sete   al
  53067d:	84 c0                                           	test   al,al
  53067f:	0f 85 5f 03 00 00                               	jne    5309e4 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x404>
  530685:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530689:	0f b7 80 f6 00 00 00                            	movzx  eax,WORD PTR [rax+0xf6]
  530690:	0f bf d8                                        	movsx  ebx,ax
  530693:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530697:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53069d:	be 13 00 00 00                                  	mov    esi,0x13
  5306a2:	48 89 c7                                        	mov    rdi,rax
  5306a5:	e8 90 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5306aa:	39 c3                                           	cmp    ebx,eax
  5306ac:	0f 95 c0                                        	setne  al
  5306af:	84 c0                                           	test   al,al
  5306b1:	74 37                                           	je     5306ea <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x10a>
  5306b3:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5306b7:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5306bd:	be 13 00 00 00                                  	mov    esi,0x13
  5306c2:	48 89 c7                                        	mov    rdi,rax
  5306c5:	e8 70 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5306ca:	89 c2                                           	mov    edx,eax
  5306cc:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5306d0:	be 35 00 00 00                                  	mov    esi,0x35
  5306d5:	48 89 c7                                        	mov    rdi,rax
  5306d8:	e8 d5 22 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  5306dd:	85 c0                                           	test   eax,eax
  5306df:	0f 94 c0                                        	sete   al
  5306e2:	84 c0                                           	test   al,al
  5306e4:	0f 85 fd 02 00 00                               	jne    5309e7 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x407>
  5306ea:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5306ee:	0f b7 80 f8 00 00 00                            	movzx  eax,WORD PTR [rax+0xf8]
  5306f5:	0f bf d8                                        	movsx  ebx,ax
  5306f8:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5306fc:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530702:	be 14 00 00 00                                  	mov    esi,0x14
  530707:	48 89 c7                                        	mov    rdi,rax
  53070a:	e8 2b 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53070f:	39 c3                                           	cmp    ebx,eax
  530711:	0f 95 c0                                        	setne  al
  530714:	84 c0                                           	test   al,al
  530716:	74 37                                           	je     53074f <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x16f>
  530718:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53071c:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530722:	be 14 00 00 00                                  	mov    esi,0x14
  530727:	48 89 c7                                        	mov    rdi,rax
  53072a:	e8 0b 41 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53072f:	89 c2                                           	mov    edx,eax
  530731:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530735:	be 36 00 00 00                                  	mov    esi,0x36
  53073a:	48 89 c7                                        	mov    rdi,rax
  53073d:	e8 70 22 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  530742:	85 c0                                           	test   eax,eax
  530744:	0f 94 c0                                        	sete   al
  530747:	84 c0                                           	test   al,al
  530749:	0f 85 9b 02 00 00                               	jne    5309ea <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x40a>
  53074f:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530753:	0f b7 80 fa 00 00 00                            	movzx  eax,WORD PTR [rax+0xfa]
  53075a:	0f bf d8                                        	movsx  ebx,ax
  53075d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530761:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530767:	be 15 00 00 00                                  	mov    esi,0x15
  53076c:	48 89 c7                                        	mov    rdi,rax
  53076f:	e8 c6 40 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530774:	39 c3                                           	cmp    ebx,eax
  530776:	0f 95 c0                                        	setne  al
  530779:	84 c0                                           	test   al,al
  53077b:	74 37                                           	je     5307b4 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x1d4>
  53077d:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530781:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530787:	be 15 00 00 00                                  	mov    esi,0x15
  53078c:	48 89 c7                                        	mov    rdi,rax
  53078f:	e8 a6 40 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530794:	89 c2                                           	mov    edx,eax
  530796:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53079a:	be 37 00 00 00                                  	mov    esi,0x37
  53079f:	48 89 c7                                        	mov    rdi,rax
  5307a2:	e8 0b 22 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  5307a7:	85 c0                                           	test   eax,eax
  5307a9:	0f 94 c0                                        	sete   al
  5307ac:	84 c0                                           	test   al,al
  5307ae:	0f 85 39 02 00 00                               	jne    5309ed <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x40d>
  5307b4:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5307b8:	0f b7 80 fc 00 00 00                            	movzx  eax,WORD PTR [rax+0xfc]
  5307bf:	0f bf d8                                        	movsx  ebx,ax
  5307c2:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5307c6:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5307cc:	be 16 00 00 00                                  	mov    esi,0x16
  5307d1:	48 89 c7                                        	mov    rdi,rax
  5307d4:	e8 61 40 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5307d9:	39 c3                                           	cmp    ebx,eax
  5307db:	0f 95 c0                                        	setne  al
  5307de:	84 c0                                           	test   al,al
  5307e0:	74 37                                           	je     530819 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x239>
  5307e2:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5307e6:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5307ec:	be 16 00 00 00                                  	mov    esi,0x16
  5307f1:	48 89 c7                                        	mov    rdi,rax
  5307f4:	e8 41 40 fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5307f9:	89 c2                                           	mov    edx,eax
  5307fb:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5307ff:	be 38 00 00 00                                  	mov    esi,0x38
  530804:	48 89 c7                                        	mov    rdi,rax
  530807:	e8 a6 21 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  53080c:	85 c0                                           	test   eax,eax
  53080e:	0f 94 c0                                        	sete   al
  530811:	84 c0                                           	test   al,al
  530813:	0f 85 d7 01 00 00                               	jne    5309f0 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x410>
  530819:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53081d:	0f b7 80 fe 00 00 00                            	movzx  eax,WORD PTR [rax+0xfe]
  530824:	0f bf d8                                        	movsx  ebx,ax
  530827:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53082b:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530831:	be 9e 00 00 00                                  	mov    esi,0x9e
  530836:	48 89 c7                                        	mov    rdi,rax
  530839:	e8 fc 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53083e:	41 89 c4                                        	mov    r12d,eax
  530841:	41 c1 e4 08                                     	shl    r12d,0x8
  530845:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530849:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53084f:	be 9d 00 00 00                                  	mov    esi,0x9d
  530854:	48 89 c7                                        	mov    rdi,rax
  530857:	e8 de 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53085c:	41 8d 04 04                                     	lea    eax,[r12+rax*1]
  530860:	39 c3                                           	cmp    ebx,eax
  530862:	0f 95 c0                                        	setne  al
  530865:	84 c0                                           	test   al,al
  530867:	74 54                                           	je     5308bd <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x2dd>
  530869:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  53086d:	48 05 c0 01 00 00                               	add    rax,0x1c0
  530873:	be 9e 00 00 00                                  	mov    esi,0x9e
  530878:	48 89 c7                                        	mov    rdi,rax
  53087b:	e8 ba 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530880:	89 c3                                           	mov    ebx,eax
  530882:	c1 e3 08                                        	shl    ebx,0x8
  530885:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530889:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53088f:	be 9d 00 00 00                                  	mov    esi,0x9d
  530894:	48 89 c7                                        	mov    rdi,rax
  530897:	e8 9e 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  53089c:	8d 14 03                                        	lea    edx,[rbx+rax*1]
  53089f:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5308a3:	be 3d 00 00 00                                  	mov    esi,0x3d
  5308a8:	48 89 c7                                        	mov    rdi,rax
  5308ab:	e8 02 21 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  5308b0:	85 c0                                           	test   eax,eax
  5308b2:	0f 94 c0                                        	sete   al
  5308b5:	84 c0                                           	test   al,al
  5308b7:	0f 85 36 01 00 00                               	jne    5309f3 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x413>
  5308bd:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5308c1:	0f b7 80 00 01 00 00                            	movzx  eax,WORD PTR [rax+0x100]
  5308c8:	0f bf d8                                        	movsx  ebx,ax
  5308cb:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5308cf:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5308d5:	be 1b 00 00 00                                  	mov    esi,0x1b
  5308da:	48 89 c7                                        	mov    rdi,rax
  5308dd:	e8 58 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5308e2:	39 c3                                           	cmp    ebx,eax
  5308e4:	0f 95 c0                                        	setne  al
  5308e7:	84 c0                                           	test   al,al
  5308e9:	74 37                                           	je     530922 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x342>
  5308eb:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5308ef:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5308f5:	be 1b 00 00 00                                  	mov    esi,0x1b
  5308fa:	48 89 c7                                        	mov    rdi,rax
  5308fd:	e8 38 3f fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530902:	89 c2                                           	mov    edx,eax
  530904:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530908:	be 3e 00 00 00                                  	mov    esi,0x3e
  53090d:	48 89 c7                                        	mov    rdi,rax
  530910:	e8 9d 20 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  530915:	85 c0                                           	test   eax,eax
  530917:	0f 94 c0                                        	sete   al
  53091a:	84 c0                                           	test   al,al
  53091c:	0f 85 d4 00 00 00                               	jne    5309f6 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x416>
  530922:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530926:	0f b7 80 02 01 00 00                            	movzx  eax,WORD PTR [rax+0x102]
  53092d:	0f bf d8                                        	movsx  ebx,ax
  530930:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530934:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53093a:	be 1a 00 00 00                                  	mov    esi,0x1a
  53093f:	48 89 c7                                        	mov    rdi,rax
  530942:	e8 f3 3e fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530947:	39 c3                                           	cmp    ebx,eax
  530949:	0f 95 c0                                        	setne  al
  53094c:	84 c0                                           	test   al,al
  53094e:	74 33                                           	je     530983 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x3a3>
  530950:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530954:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53095a:	be 1a 00 00 00                                  	mov    esi,0x1a
  53095f:	48 89 c7                                        	mov    rdi,rax
  530962:	e8 d3 3e fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  530967:	89 c2                                           	mov    edx,eax
  530969:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  53096d:	be 3f 00 00 00                                  	mov    esi,0x3f
  530972:	48 89 c7                                        	mov    rdi,rax
  530975:	e8 38 20 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  53097a:	85 c0                                           	test   eax,eax
  53097c:	0f 94 c0                                        	sete   al
  53097f:	84 c0                                           	test   al,al
  530981:	75 76                                           	jne    5309f9 <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x419>
  530983:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  530987:	0f b7 80 04 01 00 00                            	movzx  eax,WORD PTR [rax+0x104]
  53098e:	0f bf d8                                        	movsx  ebx,ax
  530991:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  530995:	48 05 c0 01 00 00                               	add    rax,0x1c0
  53099b:	be e4 00 00 00                                  	mov    esi,0xe4
  5309a0:	48 89 c7                                        	mov    rdi,rax
  5309a3:	e8 92 3e fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5309a8:	39 c3                                           	cmp    ebx,eax
  5309aa:	0f 95 c0                                        	setne  al
  5309ad:	84 c0                                           	test   al,al
  5309af:	74 49                                           	je     5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309b1:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  5309b5:	48 05 c0 01 00 00                               	add    rax,0x1c0
  5309bb:	be e4 00 00 00                                  	mov    esi,0xe4
  5309c0:	48 89 c7                                        	mov    rdi,rax
  5309c3:	e8 72 3e fa ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5309c8:	89 c2                                           	mov    edx,eax
  5309ca:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  5309ce:	be 4f 00 00 00                                  	mov    esi,0x4f
  5309d3:	48 89 c7                                        	mov    rdi,rax
  5309d6:	e8 d7 1f 00 00                                  	call   5329b2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10e4>
  5309db:	85 c0                                           	test   eax,eax
  5309dd:	0f 94 c0                                        	sete   al
  5309e0:	84 c0                                           	test   al,al
  5309e2:	eb 16                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309e4:	90                                              	nop
  5309e5:	eb 13                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309e7:	90                                              	nop
  5309e8:	eb 10                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309ea:	90                                              	nop
  5309eb:	eb 0d                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309ed:	90                                              	nop
  5309ee:	eb 0a                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309f0:	90                                              	nop
  5309f1:	eb 07                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309f3:	90                                              	nop
  5309f4:	eb 04                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309f6:	90                                              	nop
  5309f7:	eb 01                                           	jmp    5309fa <_ZN16KPlayerSyncCheck14CheckSyncElem4EP4KNpc@@Base+0x41a>
  5309f9:	90                                              	nop
  5309fa:	48 83 c4 20                                     	add    rsp,0x20
  5309fe:	5b                                              	pop    rbx
  5309ff:	41 5c                                           	pop    r12
  530a01:	c9                                              	leave
  530a02:	c3                                              	ret
  530a03:	90                                              	nop
