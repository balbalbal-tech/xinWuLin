
/workspace/scratch/82170c2f696a/jianxia2-recovery-20261004/analysis-inputs/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ab78a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5b4e>:
  4ab78a:	55                   	push   rbp
  4ab78b:	48 89 e5             	mov    rbp,rsp
  4ab78e:	53                   	push   rbx
  4ab78f:	48 83 ec 58          	sub    rsp,0x58
  4ab793:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ab797:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ab79a:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ab79e:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4ab7a2:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4ab7a9:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4ab7b0:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4ab7b7:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab7be:	00 
  4ab7bf:	c7 45 ec ff ff ff ff 	mov    DWORD PTR [rbp-0x14],0xffffffff
  4ab7c6:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  4ab7ca:	0f 8e 2c 01 00 00    	jle    4ab8fc <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cc0>
  4ab7d0:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4ab7d5:	0f 84 21 01 00 00    	je     4ab8fc <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cc0>
  4ab7db:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4ab7e0:	0f 84 16 01 00 00    	je     4ab8fc <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cc0>
  4ab7e6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab7ea:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab7ec:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab7ef:	0f 8f 07 01 00 00    	jg     4ab8fc <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cc0>
  4ab7f5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab7f9:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab7fb:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab7fe:	0f 84 f1 00 00 00    	je     4ab8f5 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cb9>
  4ab804:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab808:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4ab80b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4ab80e:	e9 c8 00 00 00       	jmp    4ab8db <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5c9f>
  4ab813:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab817:	8b 78 1c             	mov    edi,DWORD PTR [rax+0x1c]
  4ab81a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab81e:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  4ab821:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab825:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  4ab828:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab82c:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  4ab82f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab833:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4ab836:	44 8b 45 ec          	mov    r8d,DWORD PTR [rbp-0x14]
  4ab83a:	48 8d 75 d8          	lea    rsi,[rbp-0x28]
  4ab83e:	48 89 34 24          	mov    QWORD PTR [rsp],rsi
  4ab842:	45 89 c1             	mov    r9d,r8d
  4ab845:	41 89 f8             	mov    r8d,edi
  4ab848:	89 de                	mov    esi,ebx
  4ab84a:	89 c7                	mov    edi,eax
  4ab84c:	e8 95 fc ff ff       	call   4ab4e6 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x58aa>
  4ab851:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4ab854:	83 7d e4 fe          	cmp    DWORD PTR [rbp-0x1c],0xfffffffe
  4ab858:	0f 84 93 00 00 00    	je     4ab8f1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cb5>
  4ab85e:	83 7d e4 01          	cmp    DWORD PTR [rbp-0x1c],0x1
  4ab862:	0f 85 94 00 00 00    	jne    4ab8fc <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cc0>
  4ab868:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab86c:	48 85 c0             	test   rax,rax
  4ab86f:	74 15                	je     4ab886 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5c4a>
  4ab871:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab875:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ab878:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab87c:	89 d6                	mov    esi,edx
  4ab87e:	48 89 c7             	mov    rdi,rax
  4ab881:	e8 1e 08 00 00       	call   4ac0a4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6468>
  4ab886:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab88a:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab88c:	48 98                	cdqe
  4ab88e:	48 c1 e0 04          	shl    rax,0x4
  4ab892:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab896:	c7 00 00 00 80 00    	mov    DWORD PTR [rax],0x800000
  4ab89c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8a0:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8a2:	48 98                	cdqe
  4ab8a4:	48 c1 e0 04          	shl    rax,0x4
  4ab8a8:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab8ac:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab8b0:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4ab8b4:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab8bb:	00 
  4ab8bc:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4ab8c0:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8c4:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8c6:	8d 50 01             	lea    edx,[rax+0x1]
  4ab8c9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8cd:	89 10                	mov    DWORD PTR [rax],edx
  4ab8cf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ab8d3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4ab8d6:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4ab8d9:	7e 19                	jle    4ab8f4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cb8>
  4ab8db:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab8df:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab8e1:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4ab8e4:	0f 9c c0             	setl   al
  4ab8e7:	84 c0                	test   al,al
  4ab8e9:	0f 85 24 ff ff ff    	jne    4ab813 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5bd7>
  4ab8ef:	eb 04                	jmp    4ab8f5 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cb9>
  4ab8f1:	90                   	nop
  4ab8f2:	eb 01                	jmp    4ab8f5 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cb9>
  4ab8f4:	90                   	nop
  4ab8f5:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  4ab8fc:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4ab900:	0f 85 be 00 00 00    	jne    4ab9c4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d88>
  4ab906:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab90a:	48 85 c0             	test   rax,rax
  4ab90d:	0f 84 9e 00 00 00    	je     4ab9b1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d75>
  4ab913:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab917:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab91a:	48 83 c0 10          	add    rax,0x10
  4ab91e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab921:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab925:	48 89 d7             	mov    rdi,rdx
  4ab928:	ff d0                	call   rax
  4ab92a:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab931:	00 
  4ab932:	eb 7d                	jmp    4ab9b1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d75>
  4ab934:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab938:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab93a:	8d 50 ff             	lea    edx,[rax-0x1]
  4ab93d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab941:	89 10                	mov    DWORD PTR [rax],edx
  4ab943:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab947:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab949:	48 98                	cdqe
  4ab94b:	48 c1 e0 04          	shl    rax,0x4
  4ab94f:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab953:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4ab959:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab95d:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab95f:	48 98                	cdqe
  4ab961:	48 c1 e0 04          	shl    rax,0x4
  4ab965:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab969:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4ab96d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ab971:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ab975:	8b 00                	mov    eax,DWORD PTR [rax]
  4ab977:	48 98                	cdqe
  4ab979:	48 c1 e0 04          	shl    rax,0x4
  4ab97d:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4ab981:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4ab988:	00 
  4ab989:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab98d:	48 85 c0             	test   rax,rax
  4ab990:	74 1f                	je     4ab9b1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d75>
  4ab992:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ab996:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab999:	48 83 c0 10          	add    rax,0x10
  4ab99d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4ab9a0:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4ab9a4:	48 89 d7             	mov    rdi,rdx
  4ab9a7:	ff d0                	call   rax
  4ab9a9:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  4ab9b0:	00 
  4ab9b1:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4ab9b5:	0f 95 c0             	setne  al
  4ab9b8:	83 6d e8 01          	sub    DWORD PTR [rbp-0x18],0x1
  4ab9bc:	84 c0                	test   al,al
  4ab9be:	0f 85 70 ff ff ff    	jne    4ab934 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5cf8>
  4ab9c4:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4ab9c7:	48 83 c4 58          	add    rsp,0x58
  4ab9cb:	5b                   	pop    rbx
  4ab9cc:	c9                   	leave
  4ab9cd:	c3                   	ret
  4ab9ce:	55                   	push   rbp
  4ab9cf:	48 89 e5             	mov    rbp,rsp
  4ab9d2:	53                   	push   rbx
  4ab9d3:	48 83 ec 58          	sub    rsp,0x58
  4ab9d7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ab9db:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ab9de:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ab9e2:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  4ab9e6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4ab9ed:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  4ab9f4:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4ab9fb:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4aba02:	00 
  4aba03:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aba07:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4aba0a:	83 f8 ff             	cmp    eax,0xffffffff
  4aba0d:	0f 84 25 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba13:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  4aba17:	0f 8e 1b 01 00 00    	jle    4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba1d:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  4aba22:	0f 84 10 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba28:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4aba2d:	0f 84 05 01 00 00    	je     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba33:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba37:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba39:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aba3c:	0f 8f f6 00 00 00    	jg     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4aba42:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba46:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba48:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  4aba4b:	0f 84 e0 00 00 00    	je     4abb31 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5ef5>
  4aba51:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4aba55:	8b 00                	mov    eax,DWORD PTR [rax]
  4aba57:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4aba5a:	89 d1                	mov    ecx,edx
  4aba5c:	29 c1                	sub    ecx,eax
  4aba5e:	89 c8                	mov    eax,ecx
  4aba60:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4aba63:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4aba6a:	00 
  4aba6b:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4aba72:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4aba75:	48 98                	cdqe
  4aba77:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4aba7b:	48 8d 4a 28          	lea    rcx,[rdx+0x28]
  4aba7f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4aba83:	48 89 14 24          	mov    QWORD PTR [rsp],rdx
  4aba87:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4aba8a:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  4aba8e:	48 89 c6             	mov    rsi,rax
  4aba91:	48 89 cf             	mov    rdi,rcx
  4aba94:	e8 49 06 00 00       	call   4ac0e2 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x64a6>
  4aba99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aba9d:	48 83 c0 28          	add    rax,0x28
  4abaa1:	be 00 00 00 00       	mov    esi,0x0
  4abaa6:	48 89 c7             	mov    rdi,rax
  4abaa9:	e8 d0 06 00 00       	call   4ac17e <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6542>
  4abaae:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4abab2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4abab6:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  4abab9:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4ababc:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  4abac0:	b9 00 00 00 00       	mov    ecx,0x0
  4abac5:	48 89 de             	mov    rsi,rbx
  4abac8:	89 c7                	mov    edi,eax
  4abaca:	e8 29 fc f9 ff       	call   44b6f8 <epoll_wait@plt>
  4abacf:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4abad2:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4abad6:	78 60                	js     4abb38 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5efc>
  4abad8:	eb 48                	jmp    4abb22 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5ee6>
  4abada:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abade:	8b 00                	mov    eax,DWORD PTR [rax]
  4abae0:	48 98                	cdqe
  4abae2:	48 c1 e0 04          	shl    rax,0x4
  4abae6:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4abaea:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4abaee:	8b 12                	mov    edx,DWORD PTR [rdx]
  4abaf0:	89 10                	mov    DWORD PTR [rax],edx
  4abaf2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abaf6:	8b 00                	mov    eax,DWORD PTR [rax]
  4abaf8:	48 98                	cdqe
  4abafa:	48 c1 e0 04          	shl    rax,0x4
  4abafe:	48 03 45 b8          	add    rax,QWORD PTR [rbp-0x48]
  4abb02:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4abb06:	48 8b 52 04          	mov    rdx,QWORD PTR [rdx+0x4]
  4abb0a:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4abb0e:	48 83 45 e8 0c       	add    QWORD PTR [rbp-0x18],0xc
  4abb13:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abb17:	8b 00                	mov    eax,DWORD PTR [rax]
  4abb19:	8d 50 01             	lea    edx,[rax+0x1]
  4abb1c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4abb20:	89 10                	mov    DWORD PTR [rax],edx
  4abb22:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  4abb26:	0f 95 c0             	setne  al
  4abb29:	83 6d e0 01          	sub    DWORD PTR [rbp-0x20],0x1
  4abb2d:	84 c0                	test   al,al
  4abb2f:	75 a9                	jne    4abada <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5e9e>
  4abb31:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  4abb38:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4abb3b:	48 83 c4 58          	add    rsp,0x58
  4abb3f:	5b                   	pop    rbx
  4abb40:	c9                   	leave
  4abb41:	c3                   	ret
  4abb42:	55                   	push   rbp
  4abb43:	48 89 e5             	mov    rbp,rsp
  4abb46:	53                   	push   rbx
  4abb47:	48 83 ec 38          	sub    rsp,0x38
  4abb4b:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4abb4f:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4abb52:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4abb56:	48 89 4d c0          	mov    QWORD PTR [rbp-0x40],rcx
  4abb5a:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4abb61:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4abb68:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4abb6c:	7e 63                	jle    4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb6e:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4abb73:	74 5c                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb75:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  4abb7a:	74 55                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abb7c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4abb80:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4abb86:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4abb8a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4abb8e:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  4abb91:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4abb95:	89 de                	mov    esi,ebx
  4abb97:	48 89 c7             	mov    rdi,rax
  4abb9a:	e8 eb fb ff ff       	call   4ab78a <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5b4e>
  4abb9f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4abba2:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4abba6:	74 29                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abba8:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  4abbac:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4abbb0:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  4abbb3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4abbb7:	89 de                	mov    esi,ebx
  4abbb9:	48 89 c7             	mov    rdi,rax
  4abbbc:	e8 0d fe ff ff       	call   4ab9ce <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5d92>
  4abbc1:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4abbc4:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  4abbc8:	74 07                	je     4abbd1 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x5f95>
  4abbca:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  4abbd1:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4abbd4:	48 83 c4 38          	add    rsp,0x38
  4abbd8:	5b                   	pop    rbx
  4abbd9:	c9                   	leave
  4abbda:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261004/analysis-inputs/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ac0a4 <_ZN9KG_MemoryILj23EXadL_Z33g_uKGBufferMemoryDefaultSizeArrayEEED1Ev@@Base+0x6468>:
  4ac0a4:	55                   	push   rbp
  4ac0a5:	48 89 e5             	mov    rbp,rsp
  4ac0a8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4ac0ac:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4ac0af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4ac0b3:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4ac0b6:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ac0bc:	c9                   	leave
  4ac0bd:	c3                   	ret
