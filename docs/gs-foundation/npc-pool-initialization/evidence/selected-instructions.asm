
# NPC pool cold ctor

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bae52 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x33e>:
  4bae52:	55                   	push   rbp
  4bae53:	48 89 e5             	mov    rbp,rsp
  4bae56:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bae5a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae5e:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4bae65:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae69:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4bae70:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae74:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  4bae7b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae7f:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  4bae86:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae8a:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  4bae91:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bae95:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  4bae9c:	00 
  4bae9d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baea1:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  4baea8:	c9                   	leave
  4baea9:	c3                   	ret

# NPC pool initializer

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004baeaa <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x396>:
  4baeaa:	55                   	push   rbp
  4baeab:	48 89 e5             	mov    rbp,rsp
  4baeae:	48 83 ec 10          	sub    rsp,0x10
  4baeb2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4baeb6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4baeb9:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  4baebc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baec0:	48 89 c7             	mov    rdi,rax
  4baec3:	e8 ec 17 00 00       	call   4bc6b4 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1248>
  4baec8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baecc:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4baecf:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  4baed2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baed6:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  4baed9:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  4baedc:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4baedf:	89 c2                	mov    edx,eax
  4baee1:	c1 fa 1f             	sar    edx,0x1f
  4baee4:	f7 7d f0             	idiv   DWORD PTR [rbp-0x10]
  4baee7:	89 c2                	mov    edx,eax
  4baee9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baeed:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  4baef0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baef4:	48 89 c7             	mov    rdi,rax
  4baef7:	e8 3a 1b 00 00       	call   4bca36 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x15ca>
  4baefc:	85 c0                	test   eax,eax
  4baefe:	74 2c                	je     4baf2c <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x418>
  4baf00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baf04:	48 89 c7             	mov    rdi,rax
  4baf07:	e8 48 1a 00 00       	call   4bc954 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14e8>
  4baf0c:	85 c0                	test   eax,eax
  4baf0e:	74 1c                	je     4baf2c <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x418>
  4baf10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baf14:	be 00 00 00 00       	mov    esi,0x0
  4baf19:	48 89 c7             	mov    rdi,rax
  4baf1c:	e8 a7 18 00 00       	call   4bc7c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x135c>
  4baf21:	85 c0                	test   eax,eax
  4baf23:	74 07                	je     4baf2c <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x418>
  4baf25:	b8 01 00 00 00       	mov    eax,0x1
  4baf2a:	eb 05                	jmp    4baf31 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x41d>
  4baf2c:	b8 00 00 00 00       	mov    eax,0x0
  4baf31:	84 c0                	test   al,al
  4baf33:	74 07                	je     4baf3c <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x428>
  4baf35:	b8 01 00 00 00       	mov    eax,0x1
  4baf3a:	eb 11                	jmp    4baf4d <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x439>
  4baf3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4baf40:	48 89 c7             	mov    rdi,rax
  4baf43:	e8 6c 17 00 00       	call   4bc6b4 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1248>
  4baf48:	b8 00 00 00 00       	mov    eax,0x0
  4baf4d:	c9                   	leave
  4baf4e:	c3                   	ret

# pool cleanup incl cold branches

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bc6b4 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1248>:
  4bc6b4:	55                   	push   rbp
  4bc6b5:	48 89 e5             	mov    rbp,rsp
  4bc6b8:	53                   	push   rbx
  4bc6b9:	48 83 ec 28          	sub    rsp,0x28
  4bc6bd:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4bc6c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc6c5:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc6c9:	48 85 c0             	test   rax,rax
  4bc6cc:	74 67                	je     4bc735 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x12c9>
  4bc6ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc6d2:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc6d6:	48 85 c0             	test   rax,rax
  4bc6d9:	74 4e                	je     4bc729 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x12bd>
  4bc6db:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc6df:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4bc6e3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc6e7:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc6eb:	48 83 e8 08          	sub    rax,0x8
  4bc6ef:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc6f2:	48 c1 e0 04          	shl    rax,0x4
  4bc6f6:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4bc6fa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc6fe:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc702:	48 39 c3             	cmp    rbx,rax
  4bc705:	74 0e                	je     4bc715 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x12a9>
  4bc707:	48 83 eb 10          	sub    rbx,0x10
  4bc70b:	48 89 df             	mov    rdi,rbx
  4bc70e:	e8 c5 60 fe ff       	call   4a27d8 <_ZN6KMutexD1Ev@@Base+0x470cc>
  4bc713:	eb e5                	jmp    4bc6fa <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x128e>
  4bc715:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc719:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc71d:	48 83 e8 08          	sub    rax,0x8
  4bc721:	48 89 c7             	mov    rdi,rax
  4bc724:	e8 97 7c e9 00       	call   13543c0 <_ZdaPv@@Base>
  4bc729:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc72d:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  4bc734:	00 
  4bc735:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc739:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc73c:	48 85 c0             	test   rax,rax
  4bc73f:	74 49                	je     4bc78a <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x131e>
  4bc741:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4bc748:	eb 15                	jmp    4bc75f <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x12f3>
  4bc74a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bc74d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc751:	89 d6                	mov    esi,edx
  4bc753:	48 89 c7             	mov    rdi,rax
  4bc756:	e8 01 16 00 00       	call   4bdd5c <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x28f0>
  4bc75b:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  4bc75f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc763:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4bc766:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  4bc769:	0f 9f c0             	setg   al
  4bc76c:	84 c0                	test   al,al
  4bc76e:	75 da                	jne    4bc74a <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x12de>
  4bc770:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc774:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc777:	48 89 c7             	mov    rdi,rax
  4bc77a:	e8 41 7c e9 00       	call   13543c0 <_ZdaPv@@Base>
  4bc77f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc783:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4bc78a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc78e:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4bc795:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc799:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  4bc7a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc7a4:	c7 40 10 00 00 00 00 	mov    DWORD PTR [rax+0x10],0x0
  4bc7ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc7af:	c7 40 14 00 00 00 00 	mov    DWORD PTR [rax+0x14],0x0
  4bc7b6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bc7ba:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  4bc7c1:	48 83 c4 28          	add    rsp,0x28
  4bc7c5:	5b                   	pop    rbx
  4bc7c6:	c9                   	leave
  4bc7c7:	c3                   	ret

# actual root block construction

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bc7c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x135c>:
  4bc7c8:	55                   	push   rbp
  4bc7c9:	48 89 e5             	mov    rbp,rsp
  4bc7cc:	41 57                	push   r15
  4bc7ce:	41 56                	push   r14
  4bc7d0:	41 55                	push   r13
  4bc7d2:	41 54                	push   r12
  4bc7d4:	53                   	push   rbx
  4bc7d5:	48 83 ec 48          	sub    rsp,0x48
  4bc7d9:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  4bc7dd:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  4bc7e0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc7e4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc7e7:	0f af 45 a4          	imul   eax,DWORD PTR [rbp-0x5c]
  4bc7eb:	83 c0 01             	add    eax,0x1
  4bc7ee:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  4bc7f1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc7f5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc7f8:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4bc7fb:	48 63 d2             	movsxd rdx,edx
  4bc7fe:	48 c1 e2 03          	shl    rdx,0x3
  4bc802:	48 01 d0             	add    rax,rdx
  4bc805:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc808:	48 85 c0             	test   rax,rax
  4bc80b:	0f 85 2f 01 00 00    	jne    4bc940 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d4>
  4bc811:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc815:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc818:	83 e8 01             	sub    eax,0x1
  4bc81b:	48 63 d8             	movsxd rbx,eax
  4bc81e:	48 69 c3 46 03 00 00 	imul   rax,rbx,0x346
  4bc825:	48 83 c0 01          	add    rax,0x1
  4bc829:	48 c1 e0 03          	shl    rax,0x3
  4bc82d:	48 89 c7             	mov    rdi,rax
  4bc830:	e8 cb 87 e9 00       	call   1355000 <_Znam@@Base>
  4bc835:	49 89 c4             	mov    r12,rax
  4bc838:	4c 89 e0             	mov    rax,r12
  4bc83b:	48 89 18             	mov    QWORD PTR [rax],rbx
  4bc83e:	4c 89 e0             	mov    rax,r12
  4bc841:	4c 8d 68 08          	lea    r13,[rax+0x8]
  4bc845:	4d 89 ef             	mov    r15,r13
  4bc848:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  4bc84c:	49 89 c6             	mov    r14,rax
  4bc84f:	eb 13                	jmp    4bc864 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x13f8>
  4bc851:	4c 89 ff             	mov    rdi,r15
  4bc854:	e8 43 c7 0e 00       	call   5a8f9c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x776ce>
  4bc859:	49 81 c7 30 1a 00 00 	add    r15,0x1a30
  4bc860:	49 83 ee 01          	sub    r14,0x1
  4bc864:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  4bc868:	0f 95 c0             	setne  al
  4bc86b:	84 c0                	test   al,al
  4bc86d:	75 e2                	jne    4bc851 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x13e5>
  4bc86f:	eb 57                	jmp    4bc8c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x145c>
  4bc871:	41 89 d7             	mov    r15d,edx
  4bc874:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  4bc878:	4d 85 ed             	test   r13,r13
  4bc87b:	74 29                	je     4bc8a6 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x143a>
  4bc87d:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  4bc881:	4c 29 f0             	sub    rax,r14
  4bc884:	48 69 c0 30 1a 00 00 	imul   rax,rax,0x1a30
  4bc88b:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  4bc890:	4c 39 eb             	cmp    rbx,r13
  4bc893:	74 11                	je     4bc8a6 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x143a>
  4bc895:	48 81 eb 30 1a 00 00 	sub    rbx,0x1a30
  4bc89c:	48 89 df             	mov    rdi,rbx
  4bc89f:	e8 58 c9 0e 00       	call   5a91fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7792e>
  4bc8a4:	eb ea                	jmp    4bc890 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1424>
  4bc8a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4bc8aa:	49 63 d7             	movsxd rdx,r15d
  4bc8ad:	89 d3                	mov    ebx,edx
  4bc8af:	49 89 c5             	mov    r13,rax
  4bc8b2:	4c 89 e7             	mov    rdi,r12
  4bc8b5:	e8 06 7b e9 00       	call   13543c0 <_ZdaPv@@Base>
  4bc8ba:	4c 89 e8             	mov    rax,r13
  4bc8bd:	48 63 d3             	movsxd rdx,ebx
  4bc8c0:	48 89 c7             	mov    rdi,rax
  4bc8c3:	e8 60 ef f8 ff       	call   44b828 <_Unwind_Resume@plt>
  4bc8c8:	4c 89 e0             	mov    rax,r12
  4bc8cb:	48 83 c0 08          	add    rax,0x8
  4bc8cf:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  4bc8d3:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4bc8d8:	74 66                	je     4bc940 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d4>
  4bc8da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc8de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bc8e1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4bc8e4:	48 63 d2             	movsxd rdx,edx
  4bc8e7:	48 c1 e2 03          	shl    rdx,0x3
  4bc8eb:	48 01 d0             	add    rax,rdx
  4bc8ee:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  4bc8f2:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  4bc8f9:	eb 1c                	jmp    4bc917 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14ab>
  4bc8fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4bc8ff:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  4bc903:	48 89 10             	mov    QWORD PTR [rax],rdx
  4bc906:	48 83 45 c0 08       	add    QWORD PTR [rbp-0x40],0x8
  4bc90b:	48 81 45 b8 30 1a 00 	add    QWORD PTR [rbp-0x48],0x1a30
  4bc912:	00 
  4bc913:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  4bc917:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc91b:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc91e:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  4bc921:	0f 9f c0             	setg   al
  4bc924:	84 c0                	test   al,al
  4bc926:	75 d3                	jne    4bc8fb <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x148f>
  4bc928:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc92c:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4bc92f:	8d 50 01             	lea    edx,[rax+0x1]
  4bc932:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4bc936:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4bc939:	b8 01 00 00 00       	mov    eax,0x1
  4bc93e:	eb 05                	jmp    4bc945 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14d9>
  4bc940:	b8 00 00 00 00       	mov    eax,0x0
  4bc945:	48 83 c4 48          	add    rsp,0x48
  4bc949:	5b                   	pop    rbx
  4bc94a:	41 5c                	pop    r12
  4bc94c:	41 5d                	pop    r13
  4bc94e:	41 5e                	pop    r14
  4bc950:	41 5f                	pop    r15
  4bc952:	c9                   	leave
  4bc953:	c3                   	ret

# helper shells and backing initialization

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bc954 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x14e8>:
  4bc954:	55                   	push   rbp
  4bc955:	48 89 e5             	mov    rbp,rsp
  4bc958:	41 55                	push   r13
  4bc95a:	41 54                	push   r12
  4bc95c:	53                   	push   rbx
  4bc95d:	48 83 ec 28          	sub    rsp,0x28
  4bc961:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4bc965:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bc969:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4bc96c:	48 63 d8             	movsxd rbx,eax
  4bc96f:	48 8d 04 1b          	lea    rax,[rbx+rbx*1]
  4bc973:	48 83 c0 01          	add    rax,0x1
  4bc977:	48 c1 e0 03          	shl    rax,0x3
  4bc97b:	48 89 c7             	mov    rdi,rax
  4bc97e:	e8 7d 86 e9 00       	call   1355000 <_Znam@@Base>
  4bc983:	49 89 c4             	mov    r12,rax
  4bc986:	4c 89 e0             	mov    rax,r12
  4bc989:	48 89 18             	mov    QWORD PTR [rax],rbx
  4bc98c:	4c 89 e0             	mov    rax,r12
  4bc98f:	48 83 c0 08          	add    rax,0x8
  4bc993:	49 89 c5             	mov    r13,rax
  4bc996:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  4bc99a:	48 89 c3             	mov    rbx,rax
  4bc99d:	eb 10                	jmp    4bc9af <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1543>
  4bc99f:	4c 89 ef             	mov    rdi,r13
  4bc9a2:	e8 05 5e fe ff       	call   4a27ac <_ZN6KMutexD1Ev@@Base+0x470a0>
  4bc9a7:	49 83 c5 10          	add    r13,0x10
  4bc9ab:	48 83 eb 01          	sub    rbx,0x1
  4bc9af:	48 83 fb ff          	cmp    rbx,0xffffffffffffffff
  4bc9b3:	0f 95 c0             	setne  al
  4bc9b6:	84 c0                	test   al,al
  4bc9b8:	75 e5                	jne    4bc99f <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1533>
  4bc9ba:	4c 89 e0             	mov    rax,r12
  4bc9bd:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4bc9c1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bc9c5:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  4bc9c9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bc9cd:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bc9d1:	48 85 c0             	test   rax,rax
  4bc9d4:	74 44                	je     4bca1a <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x15ae>
  4bc9d6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4bc9dd:	eb 2a                	jmp    4bca09 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x159d>
  4bc9df:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bc9e3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bc9e6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4bc9ea:	48 8b 52 18          	mov    rdx,QWORD PTR [rdx+0x18]
  4bc9ee:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  4bc9f1:	48 63 c9             	movsxd rcx,ecx
  4bc9f4:	48 c1 e1 04          	shl    rcx,0x4
  4bc9f8:	48 01 ca             	add    rdx,rcx
  4bc9fb:	89 c6                	mov    esi,eax
  4bc9fd:	48 89 d7             	mov    rdi,rdx
  4bca00:	e8 bd 45 aa 00       	call   f60fc2 <_ZN8KMemListD1Ev@@Base+0x380>
  4bca05:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  4bca09:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bca0d:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4bca10:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  4bca13:	0f 9f c0             	setg   al
  4bca16:	84 c0                	test   al,al
  4bca18:	75 c5                	jne    4bc9df <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1573>
  4bca1a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4bca1e:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bca22:	48 85 c0             	test   rax,rax
  4bca25:	0f 95 c0             	setne  al
  4bca28:	0f b6 c0             	movzx  eax,al
  4bca2b:	48 83 c4 28          	add    rsp,0x28
  4bca2f:	5b                   	pop    rbx
  4bca30:	41 5c                	pop    r12
  4bca32:	41 5d                	pop    r13
  4bca34:	c9                   	leave
  4bca35:	c3                   	ret

# registry malloc and memset

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bca36 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x15ca>:
  4bca36:	55                   	push   rbp
  4bca37:	48 89 e5             	mov    rbp,rsp
  4bca3a:	48 83 ec 10          	sub    rsp,0x10
  4bca3e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bca42:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bca46:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4bca49:	48 98                	cdqe
  4bca4b:	48 c1 e0 03          	shl    rax,0x3
  4bca4f:	48 89 c7             	mov    rdi,rax
  4bca52:	e8 a9 80 e9 00       	call   1354b00 <__libc_malloc@@Base>
  4bca57:	48 89 c2             	mov    rdx,rax
  4bca5a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bca5e:	48 89 10             	mov    QWORD PTR [rax],rdx
  4bca61:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bca65:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bca68:	48 85 c0             	test   rax,rax
  4bca6b:	74 2c                	je     4bca99 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x162d>
  4bca6d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bca71:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4bca74:	48 98                	cdqe
  4bca76:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  4bca7d:	00 
  4bca7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bca82:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bca85:	be 00 00 00 00       	mov    esi,0x0
  4bca8a:	48 89 c7             	mov    rdi,rax
  4bca8d:	e8 d6 e7 f8 ff       	call   44b268 <memset@plt>
  4bca92:	b8 01 00 00 00       	mov    eax,0x1
  4bca97:	eb 05                	jmp    4bca9e <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x1632>
  4bca99:	b8 00 00 00 00       	mov    eax,0x0
  4bca9e:	c9                   	leave
  4bca9f:	c3                   	ret

# dense helper cold ctor

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004a27ac <_ZN6KMutexD1Ev@@Base+0x470a0>:
  4a27ac:	55                   	push   rbp
  4a27ad:	48 89 e5             	mov    rbp,rsp
  4a27b0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4a27b4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27b8:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4a27bf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27c3:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  4a27ca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27ce:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  4a27d5:	c9                   	leave
  4a27d6:	c3                   	ret

# dense helper destructor bridge

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004a27d8 <_ZN6KMutexD1Ev@@Base+0x470cc>:
  4a27d8:	55                   	push   rbp
  4a27d9:	48 89 e5             	mov    rbp,rsp
  4a27dc:	48 83 ec 10          	sub    rsp,0x10
  4a27e0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4a27e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4a27e8:	48 89 c7             	mov    rdi,rax
  4a27eb:	e8 88 e7 ab 00       	call   f60f78 <_ZN8KMemListD1Ev@@Base+0x336>
  4a27f0:	c9                   	leave
  4a27f1:	c3                   	ret

# helper backing cleanup

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f60f78 <_ZN8KMemListD1Ev@@Base+0x336>:
  f60f78:	55                   	push   rbp
  f60f79:	48 89 e5             	mov    rbp,rsp
  f60f7c:	48 83 ec 10          	sub    rsp,0x10
  f60f80:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f60f84:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60f88:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f60f8b:	48 85 c0             	test   rax,rax
  f60f8e:	74 30                	je     f60fc0 <_ZN8KMemListD1Ev@@Base+0x37e>
  f60f90:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60f94:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f60f97:	48 89 c7             	mov    rdi,rax
  f60f9a:	e8 21 34 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f60f9f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fa3:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  f60faa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fae:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f60fb5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f60fb9:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f60fc0:	c9                   	leave
  f60fc1:	c3                   	ret

# helper backing initializer

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

0000000000f60fc2 <_ZN8KMemListD1Ev@@Base+0x380>:
  f60fc2:	55                   	push   rbp
  f60fc3:	48 89 e5             	mov    rbp,rsp
  f60fc6:	48 83 ec 20          	sub    rsp,0x20
  f60fca:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f60fce:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f60fd1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60fd5:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f60fd8:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f60fdb:	75 11                	jne    f60fee <_ZN8KMemListD1Ev@@Base+0x3ac>
  f60fdd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60fe1:	48 89 c7             	mov    rdi,rax
  f60fe4:	e8 2f 03 00 00       	call   f61318 <_ZN8KMemListD1Ev@@Base+0x6d6>
  f60fe9:	e9 90 00 00 00       	jmp    f6107e <_ZN8KMemListD1Ev@@Base+0x43c>
  f60fee:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f60ff2:	48 89 c7             	mov    rdi,rax
  f60ff5:	e8 7e ff ff ff       	call   f60f78 <_ZN8KMemListD1Ev@@Base+0x336>
  f60ffa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f60ffd:	48 98                	cdqe
  f60fff:	48 c1 e0 03          	shl    rax,0x3
  f61003:	48 89 c7             	mov    rdi,rax
  f61006:	e8 f5 3a 3f 00       	call   1354b00 <__libc_malloc@@Base>
  f6100b:	48 89 c2             	mov    rdx,rax
  f6100e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61012:	48 89 10             	mov    QWORD PTR [rax],rdx
  f61015:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61019:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6101c:	48 85 c0             	test   rax,rax
  f6101f:	74 5d                	je     f6107e <_ZN8KMemListD1Ev@@Base+0x43c>
  f61021:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61025:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f61028:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  f6102b:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f61032:	eb 39                	jmp    f6106d <_ZN8KMemListD1Ev@@Base+0x42b>
  f61034:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61038:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6103b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f6103e:	48 63 d2             	movsxd rdx,edx
  f61041:	48 c1 e2 03          	shl    rdx,0x3
  f61045:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61049:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f6104c:	89 02                	mov    DWORD PTR [rdx],eax
  f6104e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61052:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61055:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f61058:	48 63 d2             	movsxd rdx,edx
  f6105b:	48 c1 e2 03          	shl    rdx,0x3
  f6105f:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61063:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f61066:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f61069:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f6106d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61071:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f61074:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f61077:	0f 9f c0             	setg   al
  f6107a:	84 c0                	test   al,al
  f6107c:	75 b6                	jne    f61034 <_ZN8KMemListD1Ev@@Base+0x3f2>
  f6107e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61082:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61085:	48 85 c0             	test   rax,rax
  f61088:	0f 95 c0             	setne  al
  f6108b:	c9                   	leave
  f6108c:	c3                   	ret

# NPC local reserve

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004d5f80 <_ZN9KBlueBossD1Ev@@Base+0x149a>:
  4d5f80:	55                   	push   rbp
  4d5f81:	48 89 e5             	mov    rbp,rsp
  4d5f84:	53                   	push   rbx
  4d5f85:	48 83 ec 28          	sub    rsp,0x28
  4d5f89:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4d5f8d:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4d5f94:	c7 45 e4 ff ff ff ff 	mov    DWORD PTR [rbp-0x1c],0xffffffff
  4d5f9b:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4d5fa2:	e9 ad 00 00 00       	jmp    4d6054 <_ZN9KBlueBossD1Ev@@Base+0x156e>
  4d5fa7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fab:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d5faf:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4d5fb2:	48 63 d2             	movsxd rdx,edx
  4d5fb5:	48 c1 e2 04          	shl    rdx,0x4
  4d5fb9:	48 01 d0             	add    rax,rdx
  4d5fbc:	48 89 c7             	mov    rdi,rax
  4d5fbf:	e8 70 c7 fc ff       	call   4a2734 <_ZN6KMutexD1Ev@@Base+0x47028>
  4d5fc4:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4d5fc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fcb:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d5fce:	83 e8 01             	sub    eax,0x1
  4d5fd1:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  4d5fd4:	74 6f                	je     4d6045 <_ZN9KBlueBossD1Ev@@Base+0x155f>
  4d5fd6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d5fda:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5fdd:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  4d5fe0:	48 63 d2             	movsxd rdx,edx
  4d5fe3:	48 83 c2 01          	add    rdx,0x1
  4d5fe7:	48 c1 e2 03          	shl    rdx,0x3
  4d5feb:	48 01 d0             	add    rax,rdx
  4d5fee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4d5ff1:	48 85 c0             	test   rax,rax
  4d5ff4:	74 41                	je     4d6037 <_ZN9KBlueBossD1Ev@@Base+0x1551>
  4d5ff6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4d5ffa:	75 11                	jne    4d600d <_ZN9KBlueBossD1Ev@@Base+0x1527>
  4d5ffc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6000:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4d6003:	8d 50 ff             	lea    edx,[rax-0x1]
  4d6006:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d600a:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4d600d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6011:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d6015:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4d6018:	48 63 d2             	movsxd rdx,edx
  4d601b:	48 c1 e2 04          	shl    rdx,0x4
  4d601f:	48 01 d0             	add    rax,rdx
  4d6022:	be 01 00 00 00       	mov    esi,0x1
  4d6027:	48 89 c7             	mov    rdi,rax
  4d602a:	e8 57 b3 a8 00       	call   f61386 <_ZN8KMemListD1Ev@@Base+0x744>
  4d602f:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  4d6032:	e9 8b 00 00 00       	jmp    4d60c2 <_ZN9KBlueBossD1Ev@@Base+0x15dc>
  4d6037:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  4d603b:	75 09                	jne    4d6046 <_ZN9KBlueBossD1Ev@@Base+0x1560>
  4d603d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4d6040:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4d6043:	eb 01                	jmp    4d6046 <_ZN9KBlueBossD1Ev@@Base+0x1560>
  4d6045:	90                   	nop
  4d6046:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4d604a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d604e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d6051:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  4d6054:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6058:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  4d605b:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4d605e:	0f 9f c0             	setg   al
  4d6061:	84 c0                	test   al,al
  4d6063:	0f 85 3e ff ff ff    	jne    4d5fa7 <_ZN9KBlueBossD1Ev@@Base+0x14c1>
  4d6069:	83 7d e4 ff          	cmp    DWORD PTR [rbp-0x1c],0xffffffff
  4d606d:	74 4e                	je     4d60bd <_ZN9KBlueBossD1Ev@@Base+0x15d7>
  4d606f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4d6072:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d6076:	89 d6                	mov    esi,edx
  4d6078:	48 89 c7             	mov    rdi,rax
  4d607b:	e8 48 67 fe ff       	call   4bc7c8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x135c>
  4d6080:	85 c0                	test   eax,eax
  4d6082:	0f 95 c0             	setne  al
  4d6085:	84 c0                	test   al,al
  4d6087:	74 34                	je     4d60bd <_ZN9KBlueBossD1Ev@@Base+0x15d7>
  4d6089:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d608d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d6090:	89 c3                	mov    ebx,eax
  4d6092:	0f af 5d e4          	imul   ebx,DWORD PTR [rbp-0x1c]
  4d6096:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4d609a:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d609e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4d60a1:	48 63 d2             	movsxd rdx,edx
  4d60a4:	48 c1 e2 04          	shl    rdx,0x4
  4d60a8:	48 01 d0             	add    rax,rdx
  4d60ab:	be 01 00 00 00       	mov    esi,0x1
  4d60b0:	48 89 c7             	mov    rdi,rax
  4d60b3:	e8 ce b2 a8 00       	call   f61386 <_ZN8KMemListD1Ev@@Base+0x744>
  4d60b8:	8d 04 03             	lea    eax,[rbx+rax*1]
  4d60bb:	eb 05                	jmp    4d60c2 <_ZN9KBlueBossD1Ev@@Base+0x15dc>
  4d60bd:	b8 00 00 00 00       	mov    eax,0x0
  4d60c2:	48 83 c4 28          	add    rsp,0x28
  4d60c6:	5b                   	pop    rbx
  4d60c7:	c9                   	leave
  4d60c8:	c3                   	ret

# NPC local release

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004d5000 <_ZN9KBlueBossD1Ev@@Base+0x51a>:
  4d5000:	55                   	push   rbp
  4d5001:	48 89 e5             	mov    rbp,rsp
  4d5004:	48 83 ec 30          	sub    rsp,0x30
  4d5008:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4d500c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4d500f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4d5013:	0f 8e c9 00 00 00    	jle    4d50e2 <_ZN9KBlueBossD1Ev@@Base+0x5fc>
  4d5019:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d501d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4d5020:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  4d5023:	0f 8e b9 00 00 00    	jle    4d50e2 <_ZN9KBlueBossD1Ev@@Base+0x5fc>
  4d5029:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d502d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d5030:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4d5033:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4d5036:	89 c2                	mov    edx,eax
  4d5038:	c1 fa 1f             	sar    edx,0x1f
  4d503b:	f7 7d dc             	idiv   DWORD PTR [rbp-0x24]
  4d503e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4d5041:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5045:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4d5048:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4d504b:	89 c2                	mov    edx,eax
  4d504d:	c1 fa 1f             	sar    edx,0x1f
  4d5050:	f7 f9                	idiv   ecx
  4d5052:	89 55 fc             	mov    DWORD PTR [rbp-0x4],edx
  4d5055:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5059:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d505d:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d5060:	48 63 d2             	movsxd rdx,edx
  4d5063:	48 c1 e2 04          	shl    rdx,0x4
  4d5067:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  4d506b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4d506e:	89 c6                	mov    esi,eax
  4d5070:	48 89 d7             	mov    rdi,rdx
  4d5073:	e8 b6 c2 a8 00       	call   f6132e <_ZN8KMemListD1Ev@@Base+0x6ec>
  4d5078:	85 c0                	test   eax,eax
  4d507a:	0f 95 c0             	setne  al
  4d507d:	84 c0                	test   al,al
  4d507f:	74 61                	je     4d50e2 <_ZN9KBlueBossD1Ev@@Base+0x5fc>
  4d5081:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5085:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d5089:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d508c:	48 63 d2             	movsxd rdx,edx
  4d508f:	48 c1 e2 04          	shl    rdx,0x4
  4d5093:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  4d5097:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4d509a:	89 c6                	mov    esi,eax
  4d509c:	48 89 d7             	mov    rdi,rdx
  4d509f:	e8 ea bf a8 00       	call   f6108e <_ZN8KMemListD1Ev@@Base+0x44c>
  4d50a4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50a8:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d50ac:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d50af:	48 63 d2             	movsxd rdx,edx
  4d50b2:	48 c1 e2 04          	shl    rdx,0x4
  4d50b6:	48 01 d0             	add    rax,rdx
  4d50b9:	48 89 c7             	mov    rdi,rax
  4d50bc:	e8 73 d6 fc ff       	call   4a2734 <_ZN6KMutexD1Ev@@Base+0x47028>
  4d50c1:	85 c0                	test   eax,eax
  4d50c3:	0f 94 c0             	sete   al
  4d50c6:	84 c0                	test   al,al
  4d50c8:	74 11                	je     4d50db <_ZN9KBlueBossD1Ev@@Base+0x5f5>
  4d50ca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50ce:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4d50d1:	8d 50 01             	lea    edx,[rax+0x1]
  4d50d4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50d8:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4d50db:	b8 01 00 00 00       	mov    eax,0x1
  4d50e0:	eb 05                	jmp    4d50e7 <_ZN9KBlueBossD1Ev@@Base+0x601>
  4d50e2:	b8 00 00 00 00       	mov    eax,0x0
  4d50e7:	c9                   	leave
  4d50e8:	c3                   	ret

# block cleanup unsupported nonnull actor branch

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004bdd5c <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x28f0>:
  4bdd5c:	55                   	push   rbp
  4bdd5d:	48 89 e5             	mov    rbp,rsp
  4bdd60:	53                   	push   rbx
  4bdd61:	48 83 ec 28          	sub    rsp,0x28
  4bdd65:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4bdd69:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4bdd6c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bdd70:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bdd73:	0f af 45 d4          	imul   eax,DWORD PTR [rbp-0x2c]
  4bdd77:	83 c0 01             	add    eax,0x1
  4bdd7a:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4bdd7d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bdd81:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bdd84:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bdd87:	48 63 d2             	movsxd rdx,edx
  4bdd8a:	48 c1 e2 03          	shl    rdx,0x3
  4bdd8e:	48 01 d0             	add    rax,rdx
  4bdd91:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bdd94:	48 85 c0             	test   rax,rax
  4bdd97:	0f 84 16 01 00 00    	je     4bdeb3 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x2a47>
  4bdd9d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bdda1:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bdda5:	48 85 c0             	test   rax,rax
  4bdda8:	74 1d                	je     4bddc7 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x295b>
  4bddaa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bddae:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4bddb2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  4bddb5:	48 63 d2             	movsxd rdx,edx
  4bddb8:	48 c1 e2 04          	shl    rdx,0x4
  4bddbc:	48 01 d0             	add    rax,rdx
  4bddbf:	48 89 c7             	mov    rdi,rax
  4bddc2:	e8 51 35 aa 00       	call   f61318 <_ZN8KMemListD1Ev@@Base+0x6d6>
  4bddc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bddcb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bddce:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bddd1:	48 63 d2             	movsxd rdx,edx
  4bddd4:	48 c1 e2 03          	shl    rdx,0x3
  4bddd8:	48 01 d0             	add    rax,rdx
  4bdddb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bddde:	48 85 c0             	test   rax,rax
  4bdde1:	0f 84 90 00 00 00    	je     4bde77 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x2a0b>
  4bdde7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bddeb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bddee:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bddf1:	48 63 d2             	movsxd rdx,edx
  4bddf4:	48 c1 e2 03          	shl    rdx,0x3
  4bddf8:	48 01 d0             	add    rax,rdx
  4bddfb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4bddfe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bde02:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde05:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  4bde08:	48 63 c9             	movsxd rcx,ecx
  4bde0b:	48 c1 e1 03          	shl    rcx,0x3
  4bde0f:	48 01 c8             	add    rax,rcx
  4bde12:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde15:	48 83 e8 08          	sub    rax,0x8
  4bde19:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde1c:	48 69 c0 30 1a 00 00 	imul   rax,rax,0x1a30
  4bde23:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4bde27:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bde2b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde2e:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bde31:	48 63 d2             	movsxd rdx,edx
  4bde34:	48 c1 e2 03          	shl    rdx,0x3
  4bde38:	48 01 d0             	add    rax,rdx
  4bde3b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde3e:	48 39 c3             	cmp    rbx,rax
  4bde41:	74 11                	je     4bde54 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x29e8>
  4bde43:	48 81 eb 30 1a 00 00 	sub    rbx,0x1a30
  4bde4a:	48 89 df             	mov    rdi,rbx
  4bde4d:	e8 aa b3 0e 00       	call   5a91fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7792e>
  4bde52:	eb d3                	jmp    4bde27 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x29bb>
  4bde54:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bde58:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde5b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  4bde5e:	48 63 d2             	movsxd rdx,edx
  4bde61:	48 c1 e2 03          	shl    rdx,0x3
  4bde65:	48 01 d0             	add    rax,rdx
  4bde68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde6b:	48 83 e8 08          	sub    rax,0x8
  4bde6f:	48 89 c7             	mov    rdi,rax
  4bde72:	e8 49 65 e9 00       	call   13543c0 <_ZdaPv@@Base>
  4bde77:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bde7b:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4bde7e:	83 e8 01             	sub    eax,0x1
  4bde81:	48 98                	cdqe
  4bde83:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  4bde8a:	00 
  4bde8b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4bde8f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bde92:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  4bde95:	48 63 c9             	movsxd rcx,ecx
  4bde98:	48 c1 e1 03          	shl    rcx,0x3
  4bde9c:	48 01 c8             	add    rax,rcx
  4bde9f:	be 00 00 00 00       	mov    esi,0x0
  4bdea4:	48 89 c7             	mov    rdi,rax
  4bdea7:	e8 bc d3 f8 ff       	call   44b268 <memset@plt>
  4bdeac:	b8 01 00 00 00       	mov    eax,0x1
  4bdeb1:	eb 05                	jmp    4bdeb8 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x2a4c>
  4bdeb3:	b8 00 00 00 00       	mov    eax,0x0
  4bdeb8:	48 83 c4 28          	add    rsp,0x28
  4bdebc:	5b                   	pop    rbx
  4bdebd:	c9                   	leave
  4bdebe:	c3                   	ret

# bounded original caller allocation cold ctor global publish init

<pinned GS ELF>:     file format elf64-x86-64


Disassembly of section .text:

00000000004b0849 <Decrypt@@Base+0x307a>:
  4b0849:	bf 28 00 00 00       	mov    edi,0x28
  4b084e:	e8 ad 47 ea 00       	call   1355000 <_Znam@@Base>
  4b0853:	48 89 c3             	mov    rbx,rax
  4b0856:	48 89 d8             	mov    rax,rbx
  4b0859:	48 89 c7             	mov    rdi,rax
  4b085c:	e8 f1 a5 00 00       	call   4bae52 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x33e>
  4b0861:	eb 19                	jmp    4b087c <Decrypt@@Base+0x30ad>
  4b0863:	41 89 d4             	mov    r12d,edx
  4b0866:	49 89 c5             	mov    r13,rax
  4b0869:	48 89 df             	mov    rdi,rbx
  4b086c:	e8 4f 3b ea 00       	call   13543c0 <_ZdaPv@@Base>
  4b0871:	4c 89 e8             	mov    rax,r13
  4b0874:	49 63 d4             	movsxd rdx,r12d
  4b0877:	e9 44 06 00 00       	jmp    4b0ec0 <Decrypt@@Base+0x36f1>
  4b087c:	48 89 da             	mov    rdx,rbx
  4b087f:	48 8b 05 42 dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc42]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0886:	48 89 90 e8 a9 12 00 	mov    QWORD PTR [rax+0x12a9e8],rdx
  4b088d:	48 8b 05 bc a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da9bc]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b0894:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b0897:	ba 67 66 66 66       	mov    edx,0x66666667
  4b089c:	89 c8                	mov    eax,ecx
  4b089e:	f7 ea                	imul   edx
  4b08a0:	c1 fa 02             	sar    edx,0x2
  4b08a3:	89 c8                	mov    eax,ecx
  4b08a5:	c1 f8 1f             	sar    eax,0x1f
  4b08a8:	29 c2                	sub    edx,eax
  4b08aa:	48 8b 05 9f a9 9d 01 	mov    rax,QWORD PTR [rip+0x19da99f]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  4b08b1:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  4b08b4:	48 8b 05 0d dc 9d 01 	mov    rax,QWORD PTR [rip+0x19ddc0d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b08bb:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4b08c2:	89 ce                	mov    esi,ecx
  4b08c4:	48 89 c7             	mov    rdi,rax
  4b08c7:	e8 de a5 00 00       	call   4baeaa <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x396>
