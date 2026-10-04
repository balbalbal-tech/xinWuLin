# Original scoped evidence; nearby symbol+offset labels are not recovered function names.

# original receiver allocation, cold stores and normal/error tail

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
  f8e5c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5c8:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  f8e5cf:	00 
  f8e5d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5d4:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  f8e5db:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5df:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  f8e5e2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5e6:	89 50 58             	mov    DWORD PTR [rax+0x58],edx
  f8e5e9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5ed:	48 c7 40 78 00 00 00 	mov    QWORD PTR [rax+0x78],0x0
  f8e5f4:	00 
  f8e5f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e5f9:	48 8b 50 78          	mov    rdx,QWORD PTR [rax+0x78]
  f8e5fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e601:	48 89 50 60          	mov    QWORD PTR [rax+0x60],rdx
  f8e605:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e609:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  f8e610:	00 
  f8e611:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e615:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0x0
  f8e61c:	00 00 00 00 
  f8e620:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e624:	48 c7 40 30 00 00 00 	mov    QWORD PTR [rax+0x30],0x0
  f8e62b:	00 
  f8e62c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e630:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  f8e637:	00 
  f8e638:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e63c:	48 c7 40 40 00 00 00 	mov    QWORD PTR [rax+0x40],0x0
  f8e643:	00 
  f8e644:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e648:	48 c7 40 48 00 00 00 	mov    QWORD PTR [rax+0x48],0x0
  f8e64f:	00 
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
  f8e6b3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6b7:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x7ffffffd
  f8e6be:	fd ff ff 7f 
  f8e6c2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6c6:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  f8e6cd:	00 00 00 00 
  f8e6d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6d5:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0x0
  f8e6dc:	00 00 00 00 
  f8e6e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6e4:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  f8e6eb:	00 00 00 00 
  f8e6ef:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e6f3:	c7 80 d0 00 00 00 01 	mov    DWORD PTR [rax+0xd0],0x1
  f8e6fa:	00 00 00 
  f8e6fd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e701:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  f8e708:	00 
  f8e709:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e70d:	c7 80 e8 00 00 00 ff 	mov    DWORD PTR [rax+0xe8],0xffffffff
  f8e714:	ff ff ff 
  f8e717:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e71b:	c7 80 d8 00 00 00 00 	mov    DWORD PTR [rax+0xd8],0x0
  f8e722:	00 00 00 
  f8e725:	48 8d 55 ec          	lea    rdx,[rbp-0x14]
  f8e729:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e72d:	48 8d 35 57 fc ff ff 	lea    rsi,[rip+0xfffffffffffffc57]        # f8e38b <lua_dostring@@Base+0x4a4b>
  f8e734:	48 89 c7             	mov    rdi,rax
  f8e737:	e8 61 b4 ff ff       	call   f89b9d <lua_dostring@@Base+0x25d>
  f8e73c:	85 c0                	test   eax,eax
  f8e73e:	74 13                	je     f8e753 <lua_dostring@@Base+0x4e13>
  f8e740:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e744:	48 89 c7             	mov    rdi,rax
  f8e747:	e8 27 00 00 00       	call   f8e773 <lua_dostring@@Base+0x4e33>
  f8e74c:	b8 00 00 00 00       	mov    eax,0x0
  f8e751:	eb 1e                	jmp    f8e771 <lua_dostring@@Base+0x4e31>
  f8e753:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e757:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  f8e75e:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  f8e762:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e766:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  f8e76d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8e771:	c9                   	leave
  f8e772:	c3                   	ret


# protected wrapper with original unexecuted setjmp/error path

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f89b9d <lua_dostring@@Base+0x25d>:
  f89b9d:	55                   	push   rbp
  f89b9e:	48 89 e5             	mov    rbp,rsp
  f89ba1:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  f89ba8:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  f89baf:	48 89 b5 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rsi
  f89bb6:	48 89 95 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdx
  f89bbd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bc4:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f89bc8:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f89bcc:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bd3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f89bd6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f89bda:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f89be1:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89be8:	8b 80 d0 00 00 00    	mov    eax,DWORD PTR [rax+0xd0]
  f89bee:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f89bf1:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f89bf8:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89bff:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f89c03:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f89c07:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c0e:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  f89c15:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  f89c19:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c20:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  f89c26:	85 c0                	test   eax,eax
  f89c28:	79 21                	jns    f89c4b <lua_dostring@@Base+0x30b>
  f89c2a:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c31:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f89c37:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c3e:	89 90 e8 00 00 00    	mov    DWORD PTR [rax+0xe8],edx
  f89c44:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  f89c4b:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  f89c52:	48 89 c7             	mov    rdi,rax
  f89c55:	e8 8e 13 4c ff       	call   44afe8 <_setjmp@plt>
  f89c5a:	85 c0                	test   eax,eax
  f89c5c:	75 1f                	jne    f89c7d <lua_dostring@@Base+0x33d>
  f89c5e:	48 8b 8d f8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x108]
  f89c65:	48 8b 95 08 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xf8]
  f89c6c:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  f89c73:	48 89 ce             	mov    rsi,rcx
  f89c76:	48 89 d7             	mov    rdi,rdx
  f89c79:	ff d0                	call   rax
  f89c7b:	eb 3c                	jmp    f89cb9 <lua_dostring@@Base+0x379>
  f89c7d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c84:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f89c87:	89 90 d0 00 00 00    	mov    DWORD PTR [rax+0xd0],edx
  f89c8d:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89c94:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f89c98:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f89c9c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89ca3:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f89ca7:	48 89 10             	mov    QWORD PTR [rax],rdx
  f89caa:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cb1:	48 89 c7             	mov    rdi,rax
  f89cb4:	e8 bf f0 ff ff       	call   f88d78 <lua_settraphook@@Base+0x1c3a>
  f89cb9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f89cbd:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cc4:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  f89cc8:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  f89ccc:	74 11                	je     f89cdf <lua_dostring@@Base+0x39f>
  f89cce:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  f89cd5:	c7 80 e8 00 00 00 ff 	mov    DWORD PTR [rax+0xe8],0xffffffff
  f89cdc:	ff ff ff 
  f89cdf:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f89ce2:	c9                   	leave
  f89ce3:	c3                   	ret


# complete fixed initializer

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8e38b <lua_dostring@@Base+0x4a4b>:
  f8e38b:	55                   	push   rbp
  f8e38c:	48 89 e5             	mov    rbp,rsp
  f8e38f:	53                   	push   rbx
  f8e390:	48 83 ec 28          	sub    rsp,0x28
  f8e394:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8e398:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8e39c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f8e3a3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8e3a7:	8b 00                	mov    eax,DWORD PTR [rax]
  f8e3a9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f8e3ac:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  f8e3b0:	75 09                	jne    f8e3bb <lua_dostring@@Base+0x4a7b>
  f8e3b2:	c7 45 ec 00 04 00 00 	mov    DWORD PTR [rbp-0x14],0x400
  f8e3b9:	eb 04                	jmp    f8e3bf <lua_dostring@@Base+0x4a7f>
  f8e3bb:	83 45 ec 14          	add    DWORD PTR [rbp-0x14],0x14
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
  f8e50c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f8e50f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e513:	89 d6                	mov    esi,edx
  f8e515:	48 89 c7             	mov    rdi,rax
  f8e518:	e8 03 a7 ff ff       	call   f88c20 <lua_settraphook@@Base+0x1ae2>
  f8e51d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e521:	48 89 c7             	mov    rdi,rax
  f8e524:	e8 6b 04 00 00       	call   f8e994 <lua_dostring@@Base+0x5054>
  f8e529:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e52d:	48 89 c7             	mov    rdi,rax
  f8e530:	e8 8f f0 00 00       	call   f9d5c4 <lua_dostring@@Base+0x13c84>
  f8e535:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e539:	48 89 c7             	mov    rdi,rax
  f8e53c:	e8 ff 18 00 00       	call   f8fe40 <lua_dostring@@Base+0x6500>
  f8e541:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e545:	48 89 c7             	mov    rdi,rax
  f8e548:	e8 62 7c ff ff       	call   f861af <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x486b>
  f8e54d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e551:	be 01 00 00 00       	mov    esi,0x1
  f8e556:	48 89 c7             	mov    rdi,rax
  f8e559:	e8 19 7f ff ff       	call   f86477 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x4b33>
  f8e55e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e562:	ba 00 00 00 00       	mov    edx,0x0
  f8e567:	48 8d 35 ba fd ff ff 	lea    rsi,[rip+0xfffffffffffffdba]        # f8e328 <lua_dostring@@Base+0x49e8>
  f8e56e:	48 89 c7             	mov    rdi,rax
  f8e571:	e8 bf 75 ff ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f8e576:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8e57a:	48 8d 35 67 12 5f 00 	lea    rsi,[rip+0x5f1267]        # 157f7e8 <luaO_nilobject@@Base+0x378>
  f8e581:	48 89 c7             	mov    rdi,rax
  f8e584:	e8 9a 7c ff ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f8e589:	48 83 c4 28          	add    rsp,0x28
  f8e58d:	5b                   	pop    rbx
  f8e58e:	c9                   	leave
  f8e58f:	c3                   	ret


# stack-limit restore leaf, audit only

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f88d78 <lua_settraphook@@Base+0x1c3a>:
  f88d78:	55                   	push   rbp
  f88d79:	48 89 e5             	mov    rbp,rsp
  f88d7c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f88d80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d84:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f88d87:	48 89 c2             	mov    rdx,rax
  f88d8a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88d8e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f88d92:	48 89 d1             	mov    rcx,rdx
  f88d95:	48 29 c1             	sub    rcx,rax
  f88d98:	48 89 c8             	mov    rax,rcx
  f88d9b:	48 c1 f8 04          	sar    rax,0x4
  f88d9f:	48 89 c2             	mov    rdx,rax
  f88da2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88da6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f88da9:	83 e8 01             	sub    eax,0x1
  f88dac:	48 98                	cdqe
  f88dae:	48 39 c2             	cmp    rdx,rax
  f88db1:	7d 24                	jge    f88dd7 <lua_settraphook@@Base+0x1c99>
  f88db3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88db7:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f88dbb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88dbf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f88dc2:	48 98                	cdqe
  f88dc4:	48 83 e8 01          	sub    rax,0x1
  f88dc8:	48 c1 e0 04          	shl    rax,0x4
  f88dcc:	48 01 c2             	add    rdx,rax
  f88dcf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f88dd3:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f88dd7:	c9                   	leave
  f88dd8:	c3                   	ret


# global setter capture and final pop

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>:
  f86223:	55                   	push   rbp
  f86224:	48 89 e5             	mov    rbp,rsp
  f86227:	48 83 ec 20          	sub    rsp,0x20
  f8622b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8622f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f86233:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86237:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8623a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8623e:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f86242:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86246:	48 89 d6             	mov    rsi,rdx
  f86249:	48 89 c7             	mov    rdi,rax
  f8624c:	e8 14 8e 00 00       	call   f8f065 <lua_dostring@@Base+0x5725>
  f86251:	48 89 c2             	mov    rdx,rax
  f86254:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f86258:	48 89 d6             	mov    rsi,rdx
  f8625b:	48 89 c7             	mov    rdi,rax
  f8625e:	e8 da c9 00 00       	call   f92c3d <lua_dostring@@Base+0x92fd>
  f86263:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f86267:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f8626b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8626f:	48 89 10             	mov    QWORD PTR [rax],rdx
  f86272:	c9                   	leave
  f86273:	c3                   	ret


# context lookup; startup zero and source-null dependency branch only

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9287c <lua_dostring@@Base+0x8f3c>:
  f9287c:	55                   	push   rbp
  f9287d:	48 89 e5             	mov    rbp,rsp
  f92880:	53                   	push   rbx
  f92881:	48 83 ec 58          	sub    rsp,0x58
  f92885:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f92889:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  f9288c:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f92890:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  f92893:	4c 89 45 a8          	mov    QWORD PTR [rbp-0x58],r8
  f92897:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f9289b:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f928a2:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  f928a5:	48 63 d0             	movsxd rdx,eax
  f928a8:	48 89 d0             	mov    rax,rdx
  f928ab:	48 01 c0             	add    rax,rax
  f928ae:	48 01 d0             	add    rax,rdx
  f928b1:	48 c1 e0 03          	shl    rax,0x3
  f928b5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f928b9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f928bd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f928c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f928c4:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f928c8:	48 89 d6             	mov    rsi,rdx
  f928cb:	48 89 c7             	mov    rdi,rax
  f928ce:	e8 f3 c9 ff ff       	call   f8f2c6 <lua_dostring@@Base+0x5986>
  f928d3:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f928d7:	48 8b 05 3a a2 ef 00 	mov    rax,QWORD PTR [rip+0xefa23a]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f928de:	48 39 45 e0          	cmp    QWORD PTR [rbp-0x20],rax
  f928e2:	74 12                	je     f928f6 <lua_dostring@@Base+0x8fb6>
  f928e4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  f928e8:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  f928eb:	89 10                	mov    DWORD PTR [rax],edx
  f928ed:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f928f1:	e9 bd 00 00 00       	jmp    f929b3 <lua_dostring@@Base+0x9073>
  f928f6:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  f928fa:	75 3e                	jne    f9293a <lua_dostring@@Base+0x8ffa>
  f928fc:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  f92900:	74 38                	je     f9293a <lua_dostring@@Base+0x8ffa>
  f92902:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  f92906:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f9290a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f9290e:	49 89 c8             	mov    r8,rcx
  f92911:	b9 01 00 00 00       	mov    ecx,0x1
  f92916:	be 00 00 00 00       	mov    esi,0x0
  f9291b:	48 89 c7             	mov    rdi,rax
  f9291e:	e8 59 ff ff ff       	call   f9287c <lua_dostring@@Base+0x8f3c>
  f92923:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f92927:	48 8b 05 ea a1 ef 00 	mov    rax,QWORD PTR [rip+0xefa1ea]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f9292e:	48 39 45 e0          	cmp    QWORD PTR [rbp-0x20],rax
  f92932:	74 06                	je     f9293a <lua_dostring@@Base+0x8ffa>
  f92934:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f92938:	eb 79                	jmp    f929b3 <lua_dostring@@Base+0x9073>
  f9293a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f9293e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f92942:	48 85 c0             	test   rax,rax
  f92945:	74 65                	je     f929ac <lua_dostring@@Base+0x906c>
  f92947:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f9294e:	eb 50                	jmp    f929a0 <lua_dostring@@Base+0x9060>
  f92950:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92954:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f92958:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f9295b:	48 63 d2             	movsxd rdx,edx
  f9295e:	48 c1 e2 02          	shl    rdx,0x2
  f92962:	48 01 d0             	add    rax,rdx
  f92965:	8b 18                	mov    ebx,DWORD PTR [rax]
  f92967:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  f9296b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f9296f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f92973:	49 89 c8             	mov    r8,rcx
  f92976:	b9 01 00 00 00       	mov    ecx,0x1
  f9297b:	89 de                	mov    esi,ebx
  f9297d:	48 89 c7             	mov    rdi,rax
  f92980:	e8 f7 fe ff ff       	call   f9287c <lua_dostring@@Base+0x8f3c>
  f92985:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f92989:	48 8b 05 88 a1 ef 00 	mov    rax,QWORD PTR [rip+0xefa188]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f92990:	48 39 45 e0          	cmp    QWORD PTR [rbp-0x20],rax
  f92994:	74 06                	je     f9299c <lua_dostring@@Base+0x905c>
  f92996:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f9299a:	eb 17                	jmp    f929b3 <lua_dostring@@Base+0x9073>
  f9299c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f929a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f929a4:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  f929a7:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f929aa:	7f a4                	jg     f92950 <lua_dostring@@Base+0x9010>
  f929ac:	48 8b 05 65 a1 ef 00 	mov    rax,QWORD PTR [rip+0xefa165]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f929b3:	48 83 c4 58          	add    rsp,0x58
  f929b7:	5b                   	pop    rbx
  f929b8:	c9                   	leave
  f929b9:	c3                   	ret
  f929ba:	55                   	push   rbp
  f929bb:	48 89 e5             	mov    rbp,rsp
  f929be:	53                   	push   rbx
  f929bf:	48 83 ec 58          	sub    rsp,0x58
  f929c3:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f929c7:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f929cb:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  f929cf:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f929d3:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f929d9:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  f929dc:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f929e3:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  f929ea:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  f929f1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f929f5:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  f929fb:	85 c0                	test   eax,eax
  f929fd:	0f 8e 89 00 00 00    	jle    f92a8c <lua_dostring@@Base+0x914c>
  f92a03:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92a07:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  f92a0d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92a11:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f92a17:	39 c2                	cmp    edx,eax
  f92a19:	74 71                	je     f92a8c <lua_dostring@@Base+0x914c>
  f92a1b:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  f92a1e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92a22:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  f92a28:	48 63 c1             	movsxd rax,ecx
  f92a2b:	89 54 85 d0          	mov    DWORD PTR [rbp+rax*4-0x30],edx
  f92a2f:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  f92a33:	eb 57                	jmp    f92a8c <lua_dostring@@Base+0x914c>
  f92a35:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  f92a3c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f92a3f:	48 98                	cdqe
  f92a41:	8b 5c 85 d0          	mov    ebx,DWORD PTR [rbp+rax*4-0x30]
  f92a45:	48 8d 75 cc          	lea    rsi,[rbp-0x34]
  f92a49:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  f92a4c:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  f92a50:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92a54:	49 89 f0             	mov    r8,rsi
  f92a57:	89 de                	mov    esi,ebx
  f92a59:	48 89 c7             	mov    rdi,rax
  f92a5c:	e8 1b fe ff ff       	call   f9287c <lua_dostring@@Base+0x8f3c>
  f92a61:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f92a65:	48 8b 05 ac a0 ef 00 	mov    rax,QWORD PTR [rip+0xefa0ac]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f92a6c:	48 39 45 e8          	cmp    QWORD PTR [rbp-0x18],rax
  f92a70:	74 16                	je     f92a88 <lua_dostring@@Base+0x9148>
  f92a72:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  f92a77:	74 09                	je     f92a82 <lua_dostring@@Base+0x9142>
  f92a79:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  f92a7c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  f92a80:	89 10                	mov    DWORD PTR [rax],edx
  f92a82:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f92a86:	eb 13                	jmp    f92a9b <lua_dostring@@Base+0x915b>
  f92a88:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  f92a8c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f92a8f:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f92a92:	7c a1                	jl     f92a35 <lua_dostring@@Base+0x90f5>
  f92a94:	48 8b 05 7d a0 ef 00 	mov    rax,QWORD PTR [rip+0xefa07d]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f92a9b:	48 83 c4 58          	add    rsp,0x58
  f92a9f:	5b                   	pop    rbx
  f92aa0:	c9                   	leave
  f92aa1:	c3                   	ret


# value tag selector; original nil1 branch only

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f900d8 <lua_dostring@@Base+0x6798>:
  f900d8:	55                   	push   rbp
  f900d9:	48 89 e5             	mov    rbp,rsp
  f900dc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f900e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f900e4:	8b 00                	mov    eax,DWORD PTR [rax]
  f900e6:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f900e9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f900ec:	85 c0                	test   eax,eax
  f900ee:	74 07                	je     f900f7 <lua_dostring@@Base+0x67b7>
  f900f0:	83 f8 04             	cmp    eax,0x4
  f900f3:	74 0e                	je     f90103 <lua_dostring@@Base+0x67c3>
  f900f5:	eb 19                	jmp    f90110 <lua_dostring@@Base+0x67d0>
  f900f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f900fb:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f900ff:	8b 00                	mov    eax,DWORD PTR [rax]
  f90101:	eb 10                	jmp    f90113 <lua_dostring@@Base+0x67d3>
  f90103:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f90107:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f9010b:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f9010e:	eb 03                	jmp    f90113 <lua_dostring@@Base+0x67d3>
  f90110:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f90113:	c9                   	leave
  f90114:	c3                   	ret


# global write; initial null-tag branch only

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f92c3d <lua_dostring@@Base+0x92fd>:
  f92c3d:	55                   	push   rbp
  f92c3e:	48 89 e5             	mov    rbp,rsp
  f92c41:	53                   	push   rbx
  f92c42:	48 83 ec 48          	sub    rsp,0x48
  f92c46:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f92c4a:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  f92c4e:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f92c55:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  f92c59:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  f92c5d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92c61:	48 89 ce             	mov    rsi,rcx
  f92c64:	48 89 c7             	mov    rdi,rax
  f92c67:	e8 4e fd ff ff       	call   f929ba <lua_dostring@@Base+0x907a>
  f92c6c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f92c70:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92c74:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  f92c7b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92c7f:	48 89 c7             	mov    rdi,rax
  f92c82:	e8 51 d4 ff ff       	call   f900d8 <lua_dostring@@Base+0x6798>
  f92c87:	48 98                	cdqe
  f92c89:	48 c1 e0 07          	shl    rax,0x7
  f92c8d:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  f92c91:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f92c95:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f92c99:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f92c9e:	0f 85 b5 00 00 00    	jne    f92d59 <lua_dostring@@Base+0x9419>
  f92ca4:	48 8b 05 6d 9e ef 00 	mov    rax,QWORD PTR [rip+0xef9e6d]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f92cab:	48 39 45 d8          	cmp    QWORD PTR [rbp-0x28],rax
  f92caf:	74 34                	je     f92ce5 <lua_dostring@@Base+0x93a5>
  f92cb1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cb5:	8b 90 d8 00 00 00    	mov    edx,DWORD PTR [rax+0xd8]
  f92cbb:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f92cbe:	39 c2                	cmp    edx,eax
  f92cc0:	75 23                	jne    f92ce5 <lua_dostring@@Base+0x93a5>
  f92cc2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92cc9:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f92ccd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92cd1:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92cd4:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92cd7:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92cdb:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92cdf:	90                   	nop
  f92ce0:	e9 37 01 00 00       	jmp    f92e1c <lua_dostring@@Base+0x94dc>
  f92ce5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92ce9:	48 8b 88 e0 00 00 00 	mov    rcx,QWORD PTR [rax+0xe0]
  f92cf0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92cf4:	8b 80 d8 00 00 00    	mov    eax,DWORD PTR [rax+0xd8]
  f92cfa:	48 63 d0             	movsxd rdx,eax
  f92cfd:	48 89 d0             	mov    rax,rdx
  f92d00:	48 01 c0             	add    rax,rax
  f92d03:	48 01 d0             	add    rax,rdx
  f92d06:	48 c1 e0 03          	shl    rax,0x3
  f92d0a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f92d0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92d11:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f92d15:	c7 45 c0 03 00 00 00 	mov    DWORD PTR [rbp-0x40],0x3
  f92d1c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  f92d20:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  f92d24:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f92d28:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f92d2c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d30:	48 89 ce             	mov    rsi,rcx
  f92d33:	48 89 c7             	mov    rdi,rax
  f92d36:	e8 81 cc ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f92d3b:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f92d3f:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f92d42:	48 83 ea 10          	sub    rdx,0x10
  f92d46:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92d49:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92d4c:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92d50:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92d54:	e9 c3 00 00 00       	jmp    f92e1c <lua_dostring@@Base+0x94dc>
  f92d59:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d5d:	be 03 00 00 00       	mov    esi,0x3
  f92d62:	48 89 c7             	mov    rdi,rax
  f92d65:	e8 60 5f ff ff       	call   f88cca <lua_settraphook@@Base+0x1b8c>
  f92d6a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d6e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92d71:	48 83 c0 20          	add    rax,0x20
  f92d75:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f92d79:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  f92d7c:	48 83 ea 10          	sub    rdx,0x10
  f92d80:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f92d83:	48 89 08             	mov    QWORD PTR [rax],rcx
  f92d86:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f92d8a:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92d8e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92d92:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92d95:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f92d99:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f92d9d:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f92da0:	48 89 0a             	mov    QWORD PTR [rdx],rcx
  f92da3:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f92da7:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f92dab:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92daf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92db2:	c7 00 03 00 00 00    	mov    DWORD PTR [rax],0x3
  f92db8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92dbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92dbf:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  f92dc3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f92dc7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92dcb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92dce:	48 8d 50 f0          	lea    rdx,[rax-0x10]
  f92dd2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f92dd6:	48 89 42 08          	mov    QWORD PTR [rdx+0x8],rax
  f92dda:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92dde:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92de1:	48 83 e8 10          	sub    rax,0x10
  f92de5:	c7 00 05 00 00 00    	mov    DWORD PTR [rax],0x5
  f92deb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92def:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92df2:	48 8d 50 30          	lea    rdx,[rax+0x30]
  f92df6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92dfa:	48 89 10             	mov    QWORD PTR [rax],rdx
  f92dfd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92e01:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f92e04:	48 8d 48 c0          	lea    rcx,[rax-0x40]
  f92e08:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f92e0c:	ba 00 00 00 00       	mov    edx,0x0
  f92e11:	48 89 ce             	mov    rsi,rcx
  f92e14:	48 89 c7             	mov    rdi,rax
  f92e17:	e8 c6 63 ff ff       	call   f891e2 <lua_settraphook@@Base+0x20a4>
  f92e1c:	48 83 c4 48          	add    rsp,0x48
  f92e20:	5b                   	pop    rbx
  f92e21:	c9                   	leave
  f92e22:	c3                   	ret

