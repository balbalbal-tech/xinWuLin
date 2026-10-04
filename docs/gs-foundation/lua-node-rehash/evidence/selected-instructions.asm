# Fixed original static evidence. Nearby symbol labels are not recovered function names.

# node-array exact allocation and publication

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


# count nonnil values and rehash iteration

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f819 <lua_dostring@@Base+0x5ed9>:
  f8f819:	55                   	push   rbp
  f8f81a:	48 89 e5             	mov    rbp,rsp
  f8f81d:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f821:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f825:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f828:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f82c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f830:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f833:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f8f836:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f8f83d:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f8f844:	eb 28                	jmp    f8f86e <lua_dostring@@Base+0x5f2e>
  f8f846:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f8f849:	48 63 d0             	movsxd rdx,eax
  f8f84c:	48 89 d0             	mov    rax,rdx
  f8f84f:	48 c1 e0 02          	shl    rax,0x2
  f8f853:	48 01 d0             	add    rax,rdx
  f8f856:	48 c1 e0 03          	shl    rax,0x3
  f8f85a:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f8f85e:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f861:	83 f8 01             	cmp    eax,0x1
  f8f864:	74 04                	je     f8f86a <lua_dostring@@Base+0x5f2a>
  f8f866:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  f8f86a:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f8f86e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f8f871:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  f8f874:	7c d0                	jl     f8f846 <lua_dostring@@Base+0x5f06>
  f8f876:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f8f879:	c9                   	leave
  f8f87a:	c3                   	ret
  f8f87b:	55                   	push   rbp
  f8f87c:	48 89 e5             	mov    rbp,rsp
  f8f87f:	48 83 ec 30          	sub    rsp,0x30
  f8f883:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f887:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f88b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f88f:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f892:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  f8f895:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f899:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f89c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f8a0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f8a4:	48 89 c7             	mov    rdi,rax
  f8f8a7:	e8 6d ff ff ff       	call   f8f819 <lua_dostring@@Base+0x5ed9>
  f8f8ac:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  f8f8af:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8b2:	8d 50 03             	lea    edx,[rax+0x3]
  f8f8b5:	85 c0                	test   eax,eax
  f8f8b7:	0f 48 c2             	cmovs  eax,edx
  f8f8ba:	c1 f8 02             	sar    eax,0x2
  f8f8bd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f8f8c0:	89 d1                	mov    ecx,edx
  f8f8c2:	29 c1                	sub    ecx,eax
  f8f8c4:	89 c8                	mov    eax,ecx
  f8f8c6:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  f8f8c9:	7f 1e                	jg     f8f8e9 <lua_dostring@@Base+0x5fa9>
  f8f8cb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8ce:	48 98                	cdqe
  f8f8d0:	48 8d 14 00          	lea    rdx,[rax+rax*1]
  f8f8d4:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f8d8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f8dc:	48 89 ce             	mov    rsi,rcx
  f8f8df:	48 89 c7             	mov    rdi,rax
  f8f8e2:	e8 a0 fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f8e7:	eb 52                	jmp    f8f93b <lua_dostring@@Base+0x5ffb>
  f8f8e9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f8ec:	8d 50 03             	lea    edx,[rax+0x3]
  f8f8ef:	85 c0                	test   eax,eax
  f8f8f1:	0f 48 c2             	cmovs  eax,edx
  f8f8f4:	c1 f8 02             	sar    eax,0x2
  f8f8f7:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  f8f8fa:	7c 26                	jl     f8f922 <lua_dostring@@Base+0x5fe2>
  f8f8fc:	83 7d e4 04          	cmp    DWORD PTR [rbp-0x1c],0x4
  f8f900:	7e 20                	jle    f8f922 <lua_dostring@@Base+0x5fe2>
  f8f902:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f905:	48 98                	cdqe
  f8f907:	48 89 c2             	mov    rdx,rax
  f8f90a:	48 d1 ea             	shr    rdx,1
  f8f90d:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f911:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f915:	48 89 ce             	mov    rsi,rcx
  f8f918:	48 89 c7             	mov    rdi,rax
  f8f91b:	e8 67 fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f920:	eb 19                	jmp    f8f93b <lua_dostring@@Base+0x5ffb>
  f8f922:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f8f925:	48 63 d0             	movsxd rdx,eax
  f8f928:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f92c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f930:	48 89 ce             	mov    rsi,rcx
  f8f933:	48 89 c7             	mov    rdi,rax
  f8f936:	e8 4c fc ff ff       	call   f8f587 <lua_dostring@@Base+0x5c47>
  f8f93b:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f8f942:	eb 56                	jmp    f8f99a <lua_dostring@@Base+0x605a>
  f8f944:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f8f947:	48 63 d0             	movsxd rdx,eax
  f8f94a:	48 89 d0             	mov    rax,rdx
  f8f94d:	48 c1 e0 02          	shl    rax,0x2
  f8f951:	48 01 d0             	add    rax,rdx
  f8f954:	48 c1 e0 03          	shl    rax,0x3
  f8f958:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f8f95c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f960:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f964:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  f8f967:	83 f8 01             	cmp    eax,0x1
  f8f96a:	74 2a                	je     f8f996 <lua_dostring@@Base+0x6056>
  f8f96c:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f970:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8f974:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f978:	48 89 ce             	mov    rsi,rcx
  f8f97b:	48 89 c7             	mov    rdi,rax
  f8f97e:	e8 39 00 00 00       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f8f983:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f8f987:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  f8f98b:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8f98e:	48 8b 52 18          	mov    rdx,QWORD PTR [rdx+0x18]
  f8f992:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8f996:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  f8f99a:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f8f99d:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f8f9a0:	7c a2                	jl     f8f944 <lua_dostring@@Base+0x6004>
  f8f9a2:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f8f9a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f9aa:	ba 00 00 00 00       	mov    edx,0x0
  f8f9af:	48 89 ce             	mov    rsi,rcx
  f8f9b2:	48 89 c7             	mov    rdi,rax
  f8f9b5:	e8 4e b6 ff ff       	call   f8b008 <lua_dostring@@Base+0x16c8>
  f8f9ba:	c9                   	leave
  f8f9bb:	c3                   	ret


# allocation and source free wrapper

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


# same-node main-position dispatch

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f0dc <lua_dostring@@Base+0x579c>:
  f8f0dc:	55                   	push   rbp
  f8f0dd:	48 89 e5             	mov    rbp,rsp
  f8f0e0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f0e4:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8f0e8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f0ec:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f0ee:	83 f8 07             	cmp    eax,0x7
  f8f0f1:	0f 87 8d 00 00 00    	ja     f8f184 <lua_dostring@@Base+0x5844>
  f8f0f7:	89 c0                	mov    eax,eax
  f8f0f9:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8f100:	00 
  f8f101:	48 8d 05 f0 06 5f 00 	lea    rax,[rip+0x5f06f0]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f108:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8f10b:	48 63 d0             	movsxd rdx,eax
  f8f10e:	48 8d 05 e3 06 5f 00 	lea    rax,[rip+0x5f06e3]        # 157f7f8 <luaO_nilobject@@Base+0x388>
  f8f115:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8f119:	ff e0                	jmp    rax
  f8f11b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f11f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f123:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f127:	eb 62                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f129:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f12d:	f2 0f 10 40 08       	movsd  xmm0,QWORD PTR [rax+0x8]
  f8f132:	f2 48 0f 2c c0       	cvttsd2si rax,xmm0
  f8f137:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f13b:	eb 4e                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f13d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f141:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f145:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8f148:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f14c:	eb 3d                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f14e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f152:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f156:	48 c1 e8 03          	shr    rax,0x3
  f8f15a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f15e:	eb 2b                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f160:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f164:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f168:	48 c1 e8 03          	shr    rax,0x3
  f8f16c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f170:	eb 19                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f172:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f176:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f17a:	48 c1 e8 03          	shr    rax,0x3
  f8f17e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f182:	eb 07                	jmp    f8f18b <lua_dostring@@Base+0x584b>
  f8f184:	b8 00 00 00 00       	mov    eax,0x0
  f8f189:	eb 2c                	jmp    f8f1b7 <lua_dostring@@Base+0x5877>
  f8f18b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f18f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f192:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f196:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f199:	83 e8 01             	sub    eax,0x1
  f8f19c:	48 98                	cdqe
  f8f19e:	48 89 c2             	mov    rdx,rax
  f8f1a1:	48 23 55 f8          	and    rdx,QWORD PTR [rbp-0x8]
  f8f1a5:	48 89 d0             	mov    rax,rdx
  f8f1a8:	48 c1 e0 02          	shl    rax,0x2
  f8f1ac:	48 01 d0             	add    rax,rdx
  f8f1af:	48 c1 e0 03          	shl    rax,0x3
  f8f1b3:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f1b7:	c9                   	leave
  f8f1b8:	c3                   	ret


# actual string chain lookup

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f2c6 <lua_dostring@@Base+0x5986>:
  f8f2c6:	55                   	push   rbp
  f8f2c7:	48 89 e5             	mov    rbp,rsp
  f8f2ca:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f8f2ce:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f8f2d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f2d6:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f8f2d9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f8f2dd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f8f2e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f2e4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f8f2e7:	83 e8 01             	sub    eax,0x1
  f8f2ea:	48 98                	cdqe
  f8f2ec:	48 21 c2             	and    rdx,rax
  f8f2ef:	48 89 d0             	mov    rax,rdx
  f8f2f2:	48 c1 e0 02          	shl    rax,0x2
  f8f2f6:	48 01 d0             	add    rax,rdx
  f8f2f9:	48 c1 e0 03          	shl    rax,0x3
  f8f2fd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f8f301:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f305:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f309:	8b 00                	mov    eax,DWORD PTR [rax]
  f8f30b:	83 f8 03             	cmp    eax,0x3
  f8f30e:	75 18                	jne    f8f328 <lua_dostring@@Base+0x59e8>
  f8f310:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f314:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8f318:	48 3b 45 e0          	cmp    rax,QWORD PTR [rbp-0x20]
  f8f31c:	75 0a                	jne    f8f328 <lua_dostring@@Base+0x59e8>
  f8f31e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f322:	48 83 c0 10          	add    rax,0x10
  f8f326:	eb 1a                	jmp    f8f342 <lua_dostring@@Base+0x5a02>
  f8f328:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8f32c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8f330:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8f334:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f8f339:	75 ca                	jne    f8f305 <lua_dostring@@Base+0x59c5>
  f8f33b:	48 8b 05 d6 d7 ef 00 	mov    rax,QWORD PTR [rip+0xefd7d6]        # 1e8cb18 <luaO_nilobject@@Base+0x90d6a8>
  f8f342:	c9                   	leave
  f8f343:	c3                   	ret


# source typed-key equality

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8b0c6 <lua_dostring@@Base+0x1786>:
  f8b0c6:	55                   	push   rbp
  f8b0c7:	48 89 e5             	mov    rbp,rsp
  f8b0ca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f8b0ce:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f8b0d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0d6:	8b 10                	mov    edx,DWORD PTR [rax]
  f8b0d8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b0dc:	8b 00                	mov    eax,DWORD PTR [rax]
  f8b0de:	39 c2                	cmp    edx,eax
  f8b0e0:	74 0a                	je     f8b0ec <lua_dostring@@Base+0x17ac>
  f8b0e2:	b8 00 00 00 00       	mov    eax,0x0
  f8b0e7:	e9 c7 00 00 00       	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b0ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b0f0:	8b 00                	mov    eax,DWORD PTR [rax]
  f8b0f2:	83 f8 07             	cmp    eax,0x7
  f8b0f5:	0f 87 b3 00 00 00    	ja     f8b1ae <lua_dostring@@Base+0x186e>
  f8b0fb:	89 c0                	mov    eax,eax
  f8b0fd:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f8b104:	00 
  f8b105:	48 8d 05 b0 43 5f 00 	lea    rax,[rip+0x5f43b0]        # 157f4bc <luaO_nilobject@@Base+0x4c>
  f8b10c:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f8b10f:	48 63 d0             	movsxd rdx,eax
  f8b112:	48 8d 05 a3 43 5f 00 	lea    rax,[rip+0x5f43a3]        # 157f4bc <luaO_nilobject@@Base+0x4c>
  f8b119:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f8b11d:	ff e0                	jmp    rax
  f8b11f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b123:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b127:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b12b:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b12f:	48 39 c2             	cmp    rdx,rax
  f8b132:	0f 94 c0             	sete   al
  f8b135:	0f b6 c0             	movzx  eax,al
  f8b138:	eb 79                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b13a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b13e:	f2 0f 10 40 08       	movsd  xmm0,QWORD PTR [rax+0x8]
  f8b143:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b147:	f2 0f 10 48 08       	movsd  xmm1,QWORD PTR [rax+0x8]
  f8b14c:	66 0f 2e c1          	ucomisd xmm0,xmm1
  f8b150:	0f 94 c0             	sete   al
  f8b153:	0f 9b c2             	setnp  dl
  f8b156:	21 d0                	and    eax,edx
  f8b158:	0f b6 c0             	movzx  eax,al
  f8b15b:	eb 56                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b15d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b161:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b165:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b169:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b16d:	48 39 c2             	cmp    rdx,rax
  f8b170:	0f 94 c0             	sete   al
  f8b173:	0f b6 c0             	movzx  eax,al
  f8b176:	eb 3b                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b178:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b17c:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b180:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b184:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b188:	48 39 c2             	cmp    rdx,rax
  f8b18b:	0f 94 c0             	sete   al
  f8b18e:	0f b6 c0             	movzx  eax,al
  f8b191:	eb 20                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b193:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8b197:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  f8b19b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8b19f:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f8b1a3:	48 39 c2             	cmp    rdx,rax
  f8b1a6:	0f 94 c0             	sete   al
  f8b1a9:	0f b6 c0             	movzx  eax,al
  f8b1ac:	eb 05                	jmp    f8b1b3 <lua_dostring@@Base+0x1873>
  f8b1ae:	b8 01 00 00 00       	mov    eax,0x1
  f8b1b3:	c9                   	leave
  f8b1b4:	c3                   	ret


# host post-cold call order

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f67f46 <_ZN8KMemListD1Ev@@Base+0x7304>:
  f67f46:	55                   	push   rbp
  f67f47:	48 89 e5             	mov    rbp,rsp
  f67f4a:	48 83 ec 10          	sub    rsp,0x10
  f67f4e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f67f52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f56:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  f67f59:	89 c7                	mov    edi,eax
  f67f5b:	e8 30 66 02 00       	call   f8e590 <lua_dostring@@Base+0x4c50>
  f67f60:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67f64:	48 89 02             	mov    QWORD PTR [rdx],rax
  f67f67:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f6b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f6e:	48 85 c0             	test   rax,rax
  f67f71:	74 72                	je     f67fe5 <_ZN8KMemListD1Ev@@Base+0x73a3>
  f67f73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f77:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f7a:	48 89 c7             	mov    rdi,rax
  f67f7d:	e8 4e ec 02 00       	call   f96bd0 <lua_dostring@@Base+0xd290>
  f67f82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f89:	48 89 c7             	mov    rdi,rax
  f67f8c:	e8 2a 14 03 00       	call   f993bb <lua_dostring@@Base+0xfa7b>
  f67f91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67f95:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67f98:	48 89 c7             	mov    rdi,rax
  f67f9b:	e8 ef 3d 03 00       	call   f9bd8f <lua_dostring@@Base+0x1244f>
  f67fa0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fa4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fa7:	48 89 c7             	mov    rdi,rax
  f67faa:	e8 87 1c 03 00       	call   f99c36 <lua_dostring@@Base+0x102f6>
  f67faf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fb3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fb6:	48 89 c7             	mov    rdi,rax
  f67fb9:	e8 26 d2 ff ff       	call   f651e4 <_ZN8KMemListD1Ev@@Base+0x45a2>
  f67fbe:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67fc2:	48 89 42 38          	mov    QWORD PTR [rdx+0x38],rax
  f67fc6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f67fca:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f67fce:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fd1:	48 83 c0 10          	add    rax,0x10
  f67fd5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f67fd8:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f67fdc:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  f67fe0:	48 89 d7             	mov    rdi,rdx
  f67fe3:	ff d0                	call   rax
  f67fe5:	c9                   	leave
  f67fe6:	c3                   	ret


# base opening wrapper

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f96bd0 <lua_dostring@@Base+0xd290>:
  f96bd0:	55                   	push   rbp
  f96bd1:	48 89 e5             	mov    rbp,rsp
  f96bd4:	48 83 ec 10          	sub    rsp,0x10
  f96bd8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f96bdc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96be0:	ba 23 00 00 00       	mov    edx,0x23
  f96be5:	48 8d 35 94 71 c8 00 	lea    rsi,[rip+0xc87194]        # 1c1dd80 <luaT_eventname@@Base+0xe0>
  f96bec:	48 89 c7             	mov    rdi,rax
  f96bef:	e8 5f 8f 00 00       	call   f9fb53 <lua_dostring@@Base+0x16213>
  f96bf4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96bf8:	48 8d 35 a1 99 5e 00 	lea    rsi,[rip+0x5e99a1]        # 15805a0 <luaO_nilobject@@Base+0x1130>
  f96bff:	48 89 c7             	mov    rdi,rax
  f96c02:	e8 e5 ee fe ff       	call   f85aec <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41a8>
  f96c07:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96c0b:	48 8d 35 96 99 5e 00 	lea    rsi,[rip+0x5e9996]        # 15805a8 <luaO_nilobject@@Base+0x1138>
  f96c12:	48 89 c7             	mov    rdi,rax
  f96c15:	e8 09 f6 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f96c1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f96c1e:	48 89 c7             	mov    rdi,rax
  f96c21:	e8 25 ff ff ff       	call   f96b4b <lua_dostring@@Base+0xd20b>
  f96c26:	c9                   	leave
  f96c27:	c3                   	ret


# actual registration loop

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f9fb53 <lua_dostring@@Base+0x16213>:
  f9fb53:	55                   	push   rbp
  f9fb54:	48 89 e5             	mov    rbp,rsp
  f9fb57:	48 83 ec 30          	sub    rsp,0x30
  f9fb5b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f9fb5f:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f9fb63:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  f9fb66:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f9fb6d:	eb 48                	jmp    f9fbb7 <lua_dostring@@Base+0x16277>
  f9fb6f:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fb72:	48 98                	cdqe
  f9fb74:	48 c1 e0 04          	shl    rax,0x4
  f9fb78:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f9fb7c:	48 8b 48 08          	mov    rcx,QWORD PTR [rax+0x8]
  f9fb80:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9fb84:	ba 00 00 00 00       	mov    edx,0x0
  f9fb89:	48 89 ce             	mov    rsi,rcx
  f9fb8c:	48 89 c7             	mov    rdi,rax
  f9fb8f:	e8 a1 5f fe ff       	call   f85b35 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x41f1>
  f9fb94:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fb97:	48 98                	cdqe
  f9fb99:	48 c1 e0 04          	shl    rax,0x4
  f9fb9d:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  f9fba1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f9fba4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9fba8:	48 89 d6             	mov    rsi,rdx
  f9fbab:	48 89 c7             	mov    rdi,rax
  f9fbae:	e8 70 66 fe ff       	call   f86223 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x48df>
  f9fbb3:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f9fbb7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f9fbba:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  f9fbbd:	7c b0                	jl     f9fb6f <lua_dostring@@Base+0x1622f>
  f9fbbf:	c9                   	leave
  f9fbc0:	c3                   	ret


# context lookup and signed auxiliary branch

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f929ba <lua_dostring@@Base+0x907a>:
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


# nil/function tag selector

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


# global capture and final pop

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


# global lookup and null-method write branches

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


# setter through collision/firstfree boundary

<input>/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8f9bc <lua_dostring@@Base+0x607c>:
  f8f9bc:	55                   	push   rbp
  f8f9bd:	48 89 e5             	mov    rbp,rsp
  f8f9c0:	48 83 ec 40          	sub    rsp,0x40
  f8f9c4:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f8f9c8:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f8f9cc:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  f8f9d0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8f9d4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8f9d8:	48 89 d6             	mov    rsi,rdx
  f8f9db:	48 89 c7             	mov    rdi,rax
  f8f9de:	e8 f9 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8f9e3:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8f9e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8f9eb:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8f9ef:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f8f9f4:	75 13                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8f9f6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8f9fa:	48 8d 35 17 fe 5e 00 	lea    rsi,[rip+0x5efe17]        # 157f818 <luaO_nilobject@@Base+0x3a8>
  f8fa01:	48 89 c7             	mov    rdi,rax
  f8fa04:	e8 2f a0 ff ff       	call   f89a38 <lua_dostring@@Base+0xf8>
  f8fa09:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fa0d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f8fa11:	48 89 d6             	mov    rsi,rdx
  f8fa14:	48 89 c7             	mov    rdi,rax
  f8fa17:	e8 aa b6 ff ff       	call   f8b0c6 <lua_dostring@@Base+0x1786>
  f8fa1c:	85 c0                	test   eax,eax
  f8fa1e:	74 0d                	je     f8fa2d <lua_dostring@@Base+0x60ed>
  f8fa20:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa24:	48 83 c0 10          	add    rax,0x10
  f8fa28:	e9 69 01 00 00       	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fa2d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fa31:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa35:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa39:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f8fa3e:	75 c9                	jne    f8fa09 <lua_dostring@@Base+0x60c9>
  f8fa40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa44:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fa46:	83 f8 01             	cmp    eax,0x1
  f8fa49:	0f 84 c3 00 00 00    	je     f8fb12 <lua_dostring@@Base+0x61d2>
  f8fa4f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa53:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fa57:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8fa5b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fa5f:	48 3b 45 f0          	cmp    rax,QWORD PTR [rbp-0x10]
  f8fa63:	0f 86 85 00 00 00    	jbe    f8faee <lua_dostring@@Base+0x61ae>
  f8fa69:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8fa6d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fa71:	48 89 d6             	mov    rsi,rdx
  f8fa74:	48 89 c7             	mov    rdi,rax
  f8fa77:	e8 60 f6 ff ff       	call   f8f0dc <lua_dostring@@Base+0x579c>
  f8fa7c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa84:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8fa88:	74 64                	je     f8faee <lua_dostring@@Base+0x61ae>
  f8fa8a:	eb 0c                	jmp    f8fa98 <lua_dostring@@Base+0x6158>
  f8fa8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa90:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8fa94:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f8fa98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8fa9c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f8faa0:	48 3b 45 e8          	cmp    rax,QWORD PTR [rbp-0x18]
  f8faa4:	75 e6                	jne    f8fa8c <lua_dostring@@Base+0x614c>
  f8faa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f8faaa:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8faae:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fab2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fab6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f8faba:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fabd:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fac0:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  f8fac4:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  f8fac8:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  f8facc:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  f8fad0:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  f8fad4:	48 89 48 18          	mov    QWORD PTR [rax+0x18],rcx
  f8fad8:	48 8b 52 20          	mov    rdx,QWORD PTR [rdx+0x20]
  f8fadc:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fae0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fae4:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f8faeb:	00 
  f8faec:	eb 24                	jmp    f8fb12 <lua_dostring@@Base+0x61d2>
  f8faee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8faf2:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  f8faf6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fafa:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fafe:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb02:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f8fb06:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f8fb0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8fb0e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f8fb12:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb16:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb1a:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  f8fb1d:	48 89 08             	mov    QWORD PTR [rax],rcx
  f8fb20:	48 8b 52 08          	mov    rdx,QWORD PTR [rdx+0x8]
  f8fb24:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f8fb28:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb2c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb30:	8b 00                	mov    eax,DWORD PTR [rax]
  f8fb32:	83 f8 01             	cmp    eax,0x1
  f8fb35:	75 0a                	jne    f8fb41 <lua_dostring@@Base+0x6201>
  f8fb37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f8fb3b:	48 83 c0 10          	add    rax,0x10
  f8fb3f:	eb 55                	jmp    f8fb96 <lua_dostring@@Base+0x6256>
  f8fb41:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb45:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  f8fb49:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb4d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f8fb50:	48 39 c2             	cmp    rdx,rax
  f8fb53:	74 16                	je     f8fb6b <lua_dostring@@Base+0x622b>
  f8fb55:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb59:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f8fb5d:	48 8d 50 d8          	lea    rdx,[rax-0x28]
  f8fb61:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f8fb65:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f8fb69:	eb bd                	jmp    f8fb28 <lua_dostring@@Base+0x61e8>
  f8fb6b:	90                   	nop
  f8fb6c:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  f8fb70:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb74:	48 89 d6             	mov    rsi,rdx
  f8fb77:	48 89 c7             	mov    rdi,rax
  f8fb7a:	e8 fc fc ff ff       	call   f8f87b <lua_dostring@@Base+0x5f3b>
  f8fb7f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  f8fb83:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f8fb87:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f8fb8b:	48 89 ce             	mov    rsi,rcx
  f8fb8e:	48 89 c7             	mov    rdi,rax
  f8fb91:	e8 26 fe ff ff       	call   f8f9bc <lua_dostring@@Base+0x607c>
  f8fb96:	c9                   	leave
  f8fb97:	c3                   	ret

