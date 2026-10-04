# Bounded original evidence. Neighboring symbols do not name these functions.

# complete initial context array and slot0 producer block

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e3bf <lua_dostring@@Base+0x4a7f>:
  f8e3bf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3c3:	c7 80 dc 00 00 00 00 	mov    DWORD PTR [rax+0xdc],0x1400
  f8e3ca:	14 00 00 
  f8e3cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3d1:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e3d7:	48 63 d0             	movsxd rdx,eax
  f8e3da:	48 89 d0             	mov    rax,rdx
  f8e3dd:	48 01 c0             	add    rax,rax
  f8e3e0:	48 01 d0             	add    rax,rdx
  f8e3e3:	48 c1 e0 03          	shl    rax,0x3
  f8e3e7:	48 89 c2             	mov    rdx,rax
  f8e3ea:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e3ee:	be 00 00 00 00       	mov    esi,0x0
  f8e3f3:	48 89 c7             	mov    rdi,rax
  f8e3f6:	e8 0d cc ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e3fb:	48 89 c2             	mov    rdx,rax
  f8e3fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e402:	48 89 90 e0 00 00 00 	mov    QWORD PTR [rax+0xe0],rdx
  f8e409:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e410:	e9 a9 00 00 00       	jmp    f8e4be <lua_dostring@@Base+0x4b7e>
  f8e415:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e419:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e420:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e423:	48 63 d0             	movsxd rdx,eax
  f8e426:	48 89 d0             	mov    rax,rdx
  f8e429:	48 01 c0             	add    rax,rax
  f8e42c:	48 01 d0             	add    rax,rdx
  f8e42f:	48 c1 e0 03          	shl    rax,0x3
  f8e433:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e437:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  f8e43e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e442:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e449:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e44c:	48 63 d0             	movsxd rdx,eax
  f8e44f:	48 89 d0             	mov    rax,rdx
  f8e452:	48 01 c0             	add    rax,rax
  f8e455:	48 01 d0             	add    rax,rdx
  f8e458:	48 c1 e0 03          	shl    rax,0x3
  f8e45c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e460:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  f8e467:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e46b:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e472:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e475:	48 63 d0             	movsxd rdx,eax
  f8e478:	48 89 d0             	mov    rax,rdx
  f8e47b:	48 01 c0             	add    rax,rax
  f8e47e:	48 01 d0             	add    rax,rdx
  f8e481:	48 c1 e0 03          	shl    rax,0x3
  f8e485:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e489:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f8e490:	00 
  f8e491:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e495:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f8e49c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f8e49f:	48 63 d0             	movsxd rdx,eax
  f8e4a2:	48 89 d0             	mov    rax,rdx
  f8e4a5:	48 01 c0             	add    rax,rax
  f8e4a8:	48 01 d0             	add    rax,rdx
  f8e4ab:	48 c1 e0 03          	shl    rax,0x3
  f8e4af:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8e4b3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8e4ba:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  f8e4be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4c2:	8b 80 dc 00 00 00    	mov    eax,DWORD PTR [rax+0xdc]
  f8e4c8:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  f8e4cb:	0f 8f 44 ff ff ff    	jg     f8e415 <lua_dostring@@Base+0x4ad5>
  f8e4d1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4d5:	48 8b 98 e0 00 00 00 	mov    rbx,QWORD PTR [rax+0xe0]
  f8e4dc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4e0:	be 10 00 00 00       	mov    esi,0x10
  f8e4e5:	48 89 c7             	mov    rdi,rax
  f8e4e8:	e8 fb 11 00 00       	call   f8f6e8 <lua_dostring@@Base+0x5da8>
  f8e4ed:	48 89 03             	mov    QWORD PTR [rbx],rax
  f8e4f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e4f4:	c7 80 d4 00 00 00 01 	mov    DWORD PTR [rax+0xd4],0x1
  f8e4fb:	00 00 00 
  f8e4fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e502:	c7 80 d8 00 00 00 00 	mov    DWORD PTR [rax+0xd8],0x0
  f8e509:	00 00 00 

# actual root50 null field store

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e650 <lua_dostring@@Base+0x4d10>:
  f8e650:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e654:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  f8e65b:	00 

# actual b0 initial accounting field store

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e6a4 <lua_dostring@@Base+0x4d64>:
  f8e6a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6a8:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf0
  f8e6af:	f0 00 00 00 

# intervening receiver stores contain no omitted call

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e650 <lua_dostring@@Base+0x4d10>:
  f8e650:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e654:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  f8e65b:	00 
  f8e65c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e660:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  f8e667:	00 00 00 00 
  f8e66b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e66f:	c7 80 90 00 00 00 ff 	mov    DWORD PTR [rax+0x90],0xffffffff
  f8e676:	ff ff ff 
  f8e679:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e67d:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  f8e684:	00 00 00 00 
  f8e688:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e68c:	c7 80 a0 00 00 00 00 	mov    DWORD PTR [rax+0xa0],0x0
  f8e693:	00 00 00 
  f8e696:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e69a:	c7 80 a4 00 00 00 ff 	mov    DWORD PTR [rax+0xa4],0xffffffff
  f8e6a1:	ff ff ff 
  f8e6a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6a8:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf0
  f8e6af:	f0 00 00 00 

# reused actual fresh table header producer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f6e8 <lua_dostring@@Base+0x5da8>:
  f8f6e8:	55                   	push   rbp
  f8f6e9:	48 89 e5             	mov    rbp,rsp
  f8f6ec:	48 83 ec 20          	sub    rsp,0x20
  f8f6f0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f6f4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f8f6f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f6fb:	ba 28 00 00 00       	mov    edx,0x28
  f8f700:	be 00 00 00 00       	mov    esi,0x0
  f8f705:	48 89 c7             	mov    rdi,rax
  f8f708:	e8 fb b8 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f70d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f711:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f715:	c7 40 08 04 00 00 00 	mov    DWORD PTR [rax+0x8],0x4
  f8f71c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f720:	48 8b 50 50          	mov    rdx,QWORD PTR [rax+0x50]
  f8f724:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f728:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  f8f72c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f730:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f734:	48 89 50 50          	mov    QWORD PTR [rax+0x50],rdx
  f8f738:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f73c:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f740:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8f744:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f748:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f8f74f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f753:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8f75a:	48 8d 50 28          	lea    rdx,[rax+0x28]
  f8f75e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f762:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8f769:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f76d:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f8f774:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f777:	48 98                	cdqe
  f8f779:	48 89 c7             	mov    rdi,rax
  f8f77c:	e8 1f b9 ff ff       	call   f8b0a0 <lua_dostring@@Base+0x1760>
  f8f781:	48 89 c2             	mov    rdx,rax
  f8f784:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  f8f788:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f78c:	48 89 ce             	mov    rsi,rcx
  f8f78f:	48 89 c7             	mov    rdi,rax
  f8f792:	e8 f0 fd ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f797:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f79b:	c9                   	leave
  f8f79c:	c3                   	ret

# reused actual node allocation and initialization

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f587 <lua_dostring@@Base+0x5c47>:
  f8f587:	55                   	push   rbp
  f8f588:	48 89 e5             	mov    rbp,rsp
  f8f58b:	53                   	push   rbx
  f8f58c:	48 83 ec 38          	sub    rsp,0x38
  f8f590:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f594:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f598:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8f59c:	48 81 7d c8 fd ff ff 	cmp    QWORD PTR [rbp-0x38],0x7ffffffd
  f8f5a3:	7f 
  f8f5a4:	76 13                	jbe    f8f5b9 <lua_dostring@@Base+0x5c79>
  f8f5a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f5aa:	48 8d 35 91 02 5f 00 	lea    rsi,[rip+0x5f0291]        # 157f842 <luaO_nilobject@@Base+0x3d2>
  f8f5b1:	48 89 c7             	mov    rdi,rax
  f8f5b4:	e8 7f a4 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8f5b9:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8f5bd:	48 89 d0             	mov    rax,rdx
  f8f5c0:	48 c1 e0 02          	shl    rax,0x2
  f8f5c4:	48 01 d0             	add    rax,rdx
  f8f5c7:	48 c1 e0 03          	shl    rax,0x3
  f8f5cb:	48 89 c2             	mov    rdx,rax
  f8f5ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f5d2:	be 00 00 00 00       	mov    esi,0x0
  f8f5d7:	48 89 c7             	mov    rdi,rax
  f8f5da:	e8 29 ba ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f5df:	48 89 c2             	mov    rdx,rax
  f8f5e2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f5e6:	48 89 10             	mov    QWORD PTR [rax],rdx
  f8f5e9:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f8f5f0:	eb 74                	jmp    f8f666 <lua_dostring@@Base+0x5d26>
  f8f5f2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f5f6:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f5f9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f5fc:	48 63 d0             	movsxd rdx,eax
  f8f5ff:	48 89 d0             	mov    rax,rdx
  f8f602:	48 c1 e0 02          	shl    rax,0x2
  f8f606:	48 01 d0             	add    rax,rdx
  f8f609:	48 c1 e0 03          	shl    rax,0x3
  f8f60d:	48 01 c1             	add    rcx,rax
  f8f610:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f614:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  f8f617:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f61a:	48 63 d0             	movsxd rdx,eax
  f8f61d:	48 89 d0             	mov    rax,rdx
  f8f620:	48 c1 e0 02          	shl    rax,0x2
  f8f624:	48 01 d0             	add    rax,rdx
  f8f627:	48 c1 e0 03          	shl    rax,0x3
  f8f62b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f8f62f:	c7 40 10 01 00 00 00 	mov    DWORD PTR [rax+0x10],0x1
  f8f636:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f639:	89 01                	mov    DWORD PTR [rcx],eax
  f8f63b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f63f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f642:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f8f645:	48 63 d0             	movsxd rdx,eax
  f8f648:	48 89 d0             	mov    rax,rdx
  f8f64b:	48 c1 e0 02          	shl    rax,0x2
  f8f64f:	48 01 d0             	add    rax,rdx
  f8f652:	48 c1 e0 03          	shl    rax,0x3
  f8f656:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f65a:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f8f661:	00 
  f8f662:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f8f666:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f66a:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f8f66d:	7f 83                	jg     f8f5f2 <lua_dostring@@Base+0x5cb2>
  f8f66f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f673:	48 8b 88 b0 00 00 00 	mov    rcx,QWORD PTR [rax+0xb0]
  f8f67a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f67e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f681:	48 98                	cdqe
  f8f683:	48 f7 d0             	not    rax
  f8f686:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  f8f68a:	48 8d 50 01          	lea    rdx,[rax+0x1]
  f8f68e:	48 89 d0             	mov    rax,rdx
  f8f691:	48 c1 e0 02          	shl    rax,0x2
  f8f695:	48 01 d0             	add    rax,rdx
  f8f698:	48 c1 e0 03          	shl    rax,0x3
  f8f69c:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f8f6a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f6a4:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  f8f6ab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f6af:	89 c2                	mov    edx,eax
  f8f6b1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6b5:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f8f6b8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6bc:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f6bf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8f6c3:	48 8d 50 ff          	lea    rdx,[rax-0x1]
  f8f6c7:	48 89 d0             	mov    rax,rdx
  f8f6ca:	48 c1 e0 02          	shl    rax,0x2
  f8f6ce:	48 01 d0             	add    rax,rdx
  f8f6d1:	48 c1 e0 03          	shl    rax,0x3
  f8f6d5:	48 8d 14 01          	lea    rdx,[rcx+rax*1]
  f8f6d9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f6dd:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8f6e1:	48 83 c4 38          	add    rsp,0x38
  f8f6e5:	5b                   	pop    rbx
  f8f6e6:	c9                   	leave
  f8f6e7:	c3                   	ret

# reused allocator normal and error boundary

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b008 <lua_dostring@@Base+0x16c8>:
  f8b008:	55                   	push   rbp
  f8b009:	48 89 e5             	mov    rbp,rsp
  f8b00c:	48 83 ec 20          	sub    rsp,0x20
  f8b010:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8b014:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8b018:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f8b01c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8b021:	75 1b                	jne    f8b03e <lua_dostring@@Base+0x16fe>
  f8b023:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b027:	48 89 c7             	mov    rdi,rax
  f8b02a:	e8 91 93 3c 00       	call   13543c0 <_ZdaPv@@Base>
  f8b02f:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  f8b036:	00 
  f8b037:	b8 00 00 00 00       	mov    eax,0x0
  f8b03c:	eb 5d                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b03e:	48 83 7d e8 fc       	cmp    QWORD PTR [rbp-0x18],0xfffffffffffffffc
  f8b043:	76 13                	jbe    f8b058 <lua_dostring@@Base+0x1718>
  f8b045:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b049:	48 8d 35 f8 43 5f 00 	lea    rsi,[rip+0x5f43f8]        # 157f448 <__ucl_copyright@@Base+0x2408>
  f8b050:	48 89 c7             	mov    rdi,rax
  f8b053:	e8 e0 e9 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8b058:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8b05c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b060:	48 89 d6             	mov    rsi,rdx
  f8b063:	48 89 c7             	mov    rdi,rax
  f8b066:	e8 65 a4 3c 00       	call   13554d0 <__libc_realloc@@Base>
  f8b06b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8b06f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8b074:	75 21                	jne    f8b097 <lua_dostring@@Base+0x1757>
  f8b076:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8b07b:	74 13                	je     f8b090 <lua_dostring@@Base+0x1750>
  f8b07d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b081:	be 04 00 00 00       	mov    esi,0x4
  f8b086:	48 89 c7             	mov    rdi,rax
  f8b089:	e8 e7 e9 ff ff       	call   f89a75 <lua_dostring@@Base+0x135>
  f8b08e:	eb 07                	jmp    f8b097 <lua_dostring@@Base+0x1757>
  f8b090:	b8 00 00 00 00       	mov    eax,0x0
  f8b095:	eb 04                	jmp    f8b09b <lua_dostring@@Base+0x175b>
  f8b097:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b09b:	c9                   	leave
  f8b09c:	c3                   	ret

# original normal receiver allocation and null check

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e590 <lua_dostring@@Base+0x4c50>:
  f8e590:	55                   	push   rbp
  f8e591:	48 89 e5             	mov    rbp,rsp
  f8e594:	48 83 ec 20          	sub    rsp,0x20
  f8e598:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  f8e59b:	ba f0 00 00 00       	mov    edx,0xf0
  f8e5a0:	be 00 00 00 00       	mov    esi,0x0
  f8e5a5:	bf 00 00 00 00       	mov    edi,0x0
  f8e5aa:	e8 59 ca ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8e5af:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8e5b3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8e5b8:	75 0a                	jne    f8e5c4 <lua_dostring@@Base+0x4c84>
  f8e5ba:	b8 00 00 00 00       	mov    eax,0x0
  f8e5bf:	e9 ad 01 00 00       	jmp    f8e771 <lua_dostring@@Base+0x4e31>
