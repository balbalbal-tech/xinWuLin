
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e1774:
  5e1774:	55                   	push   rbp
  5e1775:	48 89 e5             	mov    rbp,rsp
  5e1778:	53                   	push   rbx
  5e1779:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5e1780:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  5e1784:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  5e178b:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  5e1792:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  5e1799:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  5e17a0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e17a4:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e17ab:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  5e17b1:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5e17b4:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e17b8:	48 89 c7             	mov    rdi,rax
  5e17bb:	e8 f8 05 00 00       	call   5e1db8
  5e17c0:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  5e17c7:	e9 6e 01 00 00       	jmp    5e193a
  5e17cc:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e17cf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e17d3:	48 63 d2             	movsxd rdx,edx
  5e17d6:	48 83 c2 1c          	add    rdx,0x1c
  5e17da:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  5e17de:	48 8b 05 e3 cc 8a 01 	mov    rax,QWORD PTR [rip+0x18acce3]        # 1e8e4c8
  5e17e5:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e17ec:	89 d6                	mov    esi,edx
  5e17ee:	48 89 c7             	mov    rdi,rax
  5e17f1:	e8 38 9c ed ff       	call   4bb42e
  5e17f6:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5e17fa:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5e17ff:	0f 84 31 01 00 00    	je     5e1936
  5e1805:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1809:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5e180f:	83 f8 0d             	cmp    eax,0xd
  5e1812:	0f 85 1e 01 00 00    	jne    5e1936
  5e1818:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e181c:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e1822:	48 8b 05 9f cc 8a 01 	mov    rax,QWORD PTR [rip+0x18acc9f]        # 1e8e4c8
  5e1829:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1830:	89 d6                	mov    esi,edx
  5e1832:	48 89 c7             	mov    rdi,rax
  5e1835:	e8 f4 9b ed ff       	call   4bb42e
  5e183a:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5e183e:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5e1843:	74 21                	je     5e1866
  5e1845:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1849:	48 89 c7             	mov    rdi,rax
  5e184c:	e8 79 86 ed ff       	call   4b9eca
  5e1851:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5e1855:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5e185b:	39 d0                	cmp    eax,edx
  5e185d:	75 07                	jne    5e1866
  5e185f:	b8 01 00 00 00       	mov    eax,0x1
  5e1864:	eb 05                	jmp    5e186b
  5e1866:	b8 00 00 00 00       	mov    eax,0x0
  5e186b:	84 c0                	test   al,al
  5e186d:	0f 84 c3 00 00 00    	je     5e1936
  5e1873:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  5e187a:	eb 24                	jmp    5e18a0
  5e187c:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5e187f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1883:	48 63 d2             	movsxd rdx,edx
  5e1886:	48 83 c2 1c          	add    rdx,0x1c
  5e188a:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  5e188e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1892:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5e1898:	39 c2                	cmp    edx,eax
  5e189a:	74 11                	je     5e18ad
  5e189c:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  5e18a0:	83 7d e0 02          	cmp    DWORD PTR [rbp-0x20],0x2
  5e18a4:	0f 9e c0             	setle  al
  5e18a7:	84 c0                	test   al,al
  5e18a9:	75 d1                	jne    5e187c
  5e18ab:	eb 01                	jmp    5e18ae
  5e18ad:	90                   	nop
  5e18ae:	83 7d e0 02          	cmp    DWORD PTR [rbp-0x20],0x2
  5e18b2:	7f 66                	jg     5e191a
  5e18b4:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5e18b7:	8b 4d e0             	mov    ecx,DWORD PTR [rbp-0x20]
  5e18ba:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e18be:	48 63 c9             	movsxd rcx,ecx
  5e18c1:	48 83 c1 20          	add    rcx,0x20
  5e18c5:	8b 4c 88 04          	mov    ecx,DWORD PTR [rax+rcx*4+0x4]
  5e18c9:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  5e18cc:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e18d0:	48 63 db             	movsxd rbx,ebx
  5e18d3:	48 83 c3 20          	add    rbx,0x20
  5e18d7:	8b 44 98 04          	mov    eax,DWORD PTR [rax+rbx*4+0x4]
  5e18db:	01 c1                	add    ecx,eax
  5e18dd:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e18e1:	48 63 d2             	movsxd rdx,edx
  5e18e4:	48 83 c2 20          	add    rdx,0x20
  5e18e8:	89 4c 90 04          	mov    DWORD PTR [rax+rdx*4+0x4],ecx
  5e18ec:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e18ef:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e18f3:	48 63 d2             	movsxd rdx,edx
  5e18f6:	48 83 c2 1c          	add    rdx,0x1c
  5e18fa:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  5e1901:	00 
  5e1902:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1905:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1909:	48 63 d2             	movsxd rdx,edx
  5e190c:	48 83 c2 20          	add    rdx,0x20
  5e1910:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  5e1917:	00 
  5e1918:	eb 1c                	jmp    5e1936
  5e191a:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  5e191d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5e1921:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5e1927:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e192b:	48 63 c9             	movsxd rcx,ecx
  5e192e:	48 83 c1 1c          	add    rcx,0x1c
  5e1932:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  5e1936:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  5e193a:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5e193e:	0f 9e c0             	setle  al
  5e1941:	84 c0                	test   al,al
  5e1943:	0f 85 83 fe ff ff    	jne    5e17cc
  5e1949:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  5e1950:	eb 70                	jmp    5e19c2
  5e1952:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1955:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1959:	48 63 d2             	movsxd rdx,edx
  5e195c:	48 83 c2 1c          	add    rdx,0x1c
  5e1960:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1964:	85 c0                	test   eax,eax
  5e1966:	74 56                	je     5e19be
  5e1968:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e196b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e196f:	48 63 d2             	movsxd rdx,edx
  5e1972:	48 83 c2 20          	add    rdx,0x20
  5e1976:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e197a:	01 45 b4             	add    DWORD PTR [rbp-0x4c],eax
  5e197d:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1980:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1984:	48 63 d2             	movsxd rdx,edx
  5e1987:	48 83 c2 20          	add    rdx,0x20
  5e198b:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e198f:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  5e1992:	7e 2a                	jle    5e19be
  5e1994:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1997:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e199b:	48 63 d2             	movsxd rdx,edx
  5e199e:	48 83 c2 20          	add    rdx,0x20
  5e19a2:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e19a6:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  5e19a9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e19ac:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e19b0:	48 63 d2             	movsxd rdx,edx
  5e19b3:	48 83 c2 1c          	add    rdx,0x1c
  5e19b7:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e19bb:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5e19be:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  5e19c2:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5e19c6:	0f 9e c0             	setle  al
  5e19c9:	84 c0                	test   al,al
  5e19cb:	75 85                	jne    5e1952
  5e19cd:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  5e19d4:	e9 be 01 00 00       	jmp    5e1b97
  5e19d9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e19dc:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e19e0:	48 63 d2             	movsxd rdx,edx
  5e19e3:	48 83 c2 1c          	add    rdx,0x1c
  5e19e7:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e19eb:	85 c0                	test   eax,eax
  5e19ed:	0f 84 a0 01 00 00    	je     5e1b93
  5e19f3:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e19f6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e19fa:	48 63 d2             	movsxd rdx,edx
  5e19fd:	48 83 c2 1c          	add    rdx,0x1c
  5e1a01:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  5e1a05:	48 8b 05 bc ca 8a 01 	mov    rax,QWORD PTR [rip+0x18acabc]        # 1e8e4c8
  5e1a0c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1a13:	89 d6                	mov    esi,edx
  5e1a15:	48 89 c7             	mov    rdi,rax
  5e1a18:	e8 11 9a ed ff       	call   4bb42e
  5e1a1d:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  5e1a21:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  5e1a26:	0f 84 67 01 00 00    	je     5e1b93
  5e1a2c:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1a2f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1a33:	48 63 d2             	movsxd rdx,edx
  5e1a36:	48 83 c2 20          	add    rdx,0x20
  5e1a3a:	8b 44 90 04          	mov    eax,DWORD PTR [rax+rdx*4+0x4]
  5e1a3e:	48 63 d0             	movsxd rdx,eax
  5e1a41:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1a45:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  5e1a4b:	48 98                	cdqe
  5e1a4d:	48 0f af c2          	imul   rax,rdx
  5e1a51:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5e1a54:	48 63 d2             	movsxd rdx,edx
  5e1a57:	48 89 95 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rdx
  5e1a5e:	48 89 c2             	mov    rdx,rax
  5e1a61:	48 c1 fa 3f          	sar    rdx,0x3f
  5e1a65:	48 f7 bd 78 ff ff ff 	idiv   QWORD PTR [rbp-0x88]
  5e1a6c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5e1a6f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5e1a72:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  5e1a76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1a7a:	48 89 ce             	mov    rsi,rcx
  5e1a7d:	48 89 c7             	mov    rdi,rax
  5e1a80:	e8 81 01 00 00       	call   5e1c06
  5e1a85:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5e1a89:	48 89 c7             	mov    rdi,rax
  5e1a8c:	e8 03 e1 01 00       	call   5ffb94
  5e1a91:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5e1a95:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5e1a9a:	74 17                	je     5e1ab3
  5e1a9c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1aa0:	48 89 c7             	mov    rdi,rax
  5e1aa3:	e8 12 6d 00 00       	call   5e87ba
  5e1aa8:	85 c0                	test   eax,eax
  5e1aaa:	74 07                	je     5e1ab3
  5e1aac:	b8 01 00 00 00       	mov    eax,0x1
  5e1ab1:	eb 05                	jmp    5e1ab8
  5e1ab3:	b8 00 00 00 00       	mov    eax,0x0
  5e1ab8:	84 c0                	test   al,al
  5e1aba:	74 30                	je     5e1aec
  5e1abc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1ac0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5e1ac3:	41 b9 00 00 00 00    	mov    r9d,0x0
  5e1ac9:	41 89 d0             	mov    r8d,edx
  5e1acc:	48 8d 0d ed 36 db 00 	lea    rcx,[rip+0xdb36ed]        # 13951c0
  5e1ad3:	48 8d 15 ed 36 db 00 	lea    rdx,[rip+0xdb36ed]        # 13951c7
  5e1ada:	48 89 c6             	mov    rsi,rax
  5e1add:	48 8b 05 04 af 8a 01 	mov    rax,QWORD PTR [rip+0x18aaf04]        # 1e8c9e8
  5e1ae4:	48 89 c7             	mov    rdi,rax
  5e1ae7:	e8 9a 01 ed ff       	call   4b1c86
  5e1aec:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  5e1aef:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1af3:	48 63 d2             	movsxd rdx,edx
  5e1af6:	48 83 c2 1c          	add    rdx,0x1c
  5e1afa:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1afe:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  5e1b01:	0f 85 8c 00 00 00    	jne    5e1b93
  5e1b07:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5e1b0b:	48 89 c7             	mov    rdi,rax
  5e1b0e:	e8 f5 83 ed ff       	call   4b9f08
  5e1b13:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  5e1b16:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1b1a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5e1b1e:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  5e1b22:	7e 2a                	jle    5e1b4e
  5e1b24:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5e1b29:	74 23                	je     5e1b4e
  5e1b2b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1b2f:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1b36:	be 00 40 00 00       	mov    esi,0x4000
  5e1b3b:	48 89 c7             	mov    rdi,rax
  5e1b3e:	e8 9f 2d ef ff       	call   4d48e2
  5e1b43:	85 c0                	test   eax,eax
  5e1b45:	74 07                	je     5e1b4e
  5e1b47:	b8 01 00 00 00       	mov    eax,0x1
  5e1b4c:	eb 05                	jmp    5e1b53
  5e1b4e:	b8 00 00 00 00       	mov    eax,0x0
  5e1b53:	84 c0                	test   al,al
  5e1b55:	74 3c                	je     5e1b93
  5e1b57:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e1b5b:	8b 80 24 5f 00 00    	mov    eax,DWORD PTR [rax+0x5f24]
  5e1b61:	85 c0                	test   eax,eax
  5e1b63:	74 2e                	je     5e1b93
  5e1b65:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e1b69:	48 05 28 5f 00 00    	add    rax,0x5f28
  5e1b6f:	be 01 00 00 00       	mov    esi,0x1
  5e1b74:	48 89 c7             	mov    rdi,rax
  5e1b77:	e8 50 99 f5 ff       	call   53b4cc
  5e1b7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5e1b80:	48 05 28 5f 00 00    	add    rax,0x5f28
  5e1b86:	be 01 00 00 00       	mov    esi,0x1
  5e1b8b:	48 89 c7             	mov    rdi,rax
  5e1b8e:	e8 53 97 f5 ff       	call   53b2e6
  5e1b93:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  5e1b97:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  5e1b9b:	0f 9e c0             	setle  al
  5e1b9e:	84 c0                	test   al,al
  5e1ba0:	0f 85 33 fe ff ff    	jne    5e19d9
  5e1ba6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5e1baa:	8b 10                	mov    edx,DWORD PTR [rax]
  5e1bac:	48 8b 05 15 c9 8a 01 	mov    rax,QWORD PTR [rip+0x18ac915]        # 1e8e4c8
  5e1bb3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1bba:	89 d6                	mov    esi,edx
  5e1bbc:	48 89 c7             	mov    rdi,rax
  5e1bbf:	e8 6a 98 ed ff       	call   4bb42e
  5e1bc4:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5e1bc8:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  5e1bcd:	74 29                	je     5e1bf8
  5e1bcf:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  5e1bd3:	48 89 c7             	mov    rdi,rax
  5e1bd6:	e8 b9 df 01 00       	call   5ffb94
  5e1bdb:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5e1bdf:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5e1be4:	74 12                	je     5e1bf8
  5e1be6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5e1bea:	48 05 28 73 08 00    	add    rax,0x87328
  5e1bf0:	48 89 c7             	mov    rdi,rax
  5e1bf3:	e8 10 29 31 00       	call   8f4508
  5e1bf8:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5e1bfb:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5e1c02:	5b                   	pop    rbx
  5e1c03:	c9                   	leave
  5e1c04:	c3                   	ret
