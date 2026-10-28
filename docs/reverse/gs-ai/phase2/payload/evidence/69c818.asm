
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000069c818:
  69c818:	55                   	push   rbp
  69c819:	48 89 e5             	mov    rbp,rsp
  69c81c:	53                   	push   rbx
  69c81d:	48 81 ec 28 01 00 00 	sub    rsp,0x128
  69c824:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  69c82b:	89 b5 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],esi
  69c831:	89 95 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],edx
  69c837:	89 8d fc fe ff ff    	mov    DWORD PTR [rbp-0x104],ecx
  69c83d:	44 89 85 f8 fe ff ff 	mov    DWORD PTR [rbp-0x108],r8d
  69c844:	44 89 8d f4 fe ff ff 	mov    DWORD PTR [rbp-0x10c],r9d
  69c84b:	48 8b 05 76 1c 7f 01 	mov    rax,QWORD PTR [rip+0x17f1c76]        # 1e8e4c8
  69c852:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  69c859:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  69c85f:	89 d6                	mov    esi,edx
  69c861:	48 89 c7             	mov    rdi,rax
  69c864:	e8 c5 eb e1 ff       	call   4bb42e
  69c869:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  69c870:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69c877:	00 
  69c878:	0f 84 5f 13 00 00    	je     69dbdd
  69c87e:	83 bd 00 ff ff ff 00 	cmp    DWORD PTR [rbp-0x100],0x0
  69c885:	7e 28                	jle    69c8af
  69c887:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69c88e:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c891:	ba 01 00 00 00       	mov    edx,0x1
  69c896:	89 c6                	mov    esi,eax
  69c898:	48 8b 05 81 10 7f 01 	mov    rax,QWORD PTR [rip+0x17f1081]        # 1e8d920
  69c89f:	48 89 c7             	mov    rdi,rax
  69c8a2:	e8 11 a9 f3 ff       	call   5d71b8
  69c8a7:	3b 85 00 ff ff ff    	cmp    eax,DWORD PTR [rbp-0x100]
  69c8ad:	7d 07                	jge    69c8b6
  69c8af:	b8 01 00 00 00       	mov    eax,0x1
  69c8b4:	eb 05                	jmp    69c8bb
  69c8b6:	b8 00 00 00 00       	mov    eax,0x0
  69c8bb:	84 c0                	test   al,al
  69c8bd:	0f 85 1d 13 00 00    	jne    69dbe0
  69c8c3:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69c8ca:	48 89 c7             	mov    rdi,rax
  69c8cd:	e8 c2 32 f6 ff       	call   5ffb94
  69c8d2:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  69c8d9:	8b 8d f4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x10c]
  69c8df:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  69c8e4:	89 c8                	mov    eax,ecx
  69c8e6:	f7 ea                	imul   edx
  69c8e8:	c1 fa 02             	sar    edx,0x2
  69c8eb:	89 c8                	mov    eax,ecx
  69c8ed:	c1 f8 1f             	sar    eax,0x1f
  69c8f0:	29 c2                	sub    edx,eax
  69c8f2:	89 d0                	mov    eax,edx
  69c8f4:	c1 e0 03             	shl    eax,0x3
  69c8f7:	01 d0                	add    eax,edx
  69c8f9:	01 c0                	add    eax,eax
  69c8fb:	89 ca                	mov    edx,ecx
  69c8fd:	29 c2                	sub    edx,eax
  69c8ff:	85 d2                	test   edx,edx
  69c901:	0f 85 05 01 00 00    	jne    69ca0c
  69c907:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  69c90e:	00 00 00 00 
  69c912:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69c919:	48 89 c7             	mov    rdi,rax
  69c91c:	e8 a7 4c 01 00       	call   6b15c8
  69c921:	89 85 78 ff ff ff    	mov    DWORD PTR [rbp-0x88],eax
  69c927:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69c92e:	48 89 c7             	mov    rdi,rax
  69c931:	e8 a8 4c 01 00       	call   6b15de
  69c936:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  69c93c:	83 bd 78 ff ff ff 00 	cmp    DWORD PTR [rbp-0x88],0x0
  69c943:	7e 2f                	jle    69c974
  69c945:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  69c94b:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  69c951:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  69c957:	b9 00 00 00 00       	mov    ecx,0x0
  69c95c:	89 c6                	mov    esi,eax
  69c95e:	48 8b 05 bb 0f 7f 01 	mov    rax,QWORD PTR [rip+0x17f0fbb]        # 1e8d920
  69c965:	48 89 c7             	mov    rdi,rax
  69c968:	e8 d3 37 02 00       	call   6c0140
  69c96d:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  69c974:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69c97b:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  69c97f:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69c985:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  69c988:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  69c98f:	00 
  69c990:	74 14                	je     69c9a6
  69c992:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  69c999:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  69c99d:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  69c9a3:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  69c9a6:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  69c9a9:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69c9af:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  69c9b3:	41 b8 01 00 00 00    	mov    r8d,0x1
  69c9b9:	b9 00 00 00 00       	mov    ecx,0x0
  69c9be:	89 de                	mov    esi,ebx
  69c9c0:	48 89 c7             	mov    rdi,rax
  69c9c3:	e8 54 20 00 00       	call   69ea1c
  69c9c8:	85 c0                	test   eax,eax
  69c9ca:	0f 94 c0             	sete   al
  69c9cd:	84 c0                	test   al,al
  69c9cf:	74 3b                	je     69ca0c
  69c9d1:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69c9d8:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69c9db:	48 98                	cdqe
  69c9dd:	48 89 c2             	mov    rdx,rax
  69c9e0:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69c9e7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69c9ee:	41 b9 01 00 00 00    	mov    r9d,0x1
  69c9f4:	41 b8 00 00 00 00    	mov    r8d,0x0
  69c9fa:	b9 01 00 00 00       	mov    ecx,0x1
  69c9ff:	be 08 00 00 00       	mov    esi,0x8
  69ca04:	48 89 c7             	mov    rdi,rax
  69ca07:	e8 a4 e7 f0 ff       	call   5ab1b0
  69ca0c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ca13:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  69ca16:	89 85 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],eax
  69ca1c:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  69ca22:	83 e0 01             	and    eax,0x1
  69ca25:	84 c0                	test   al,al
  69ca27:	0f 84 37 01 00 00    	je     69cb64
  69ca2d:	83 bd f4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x10c],0x0
  69ca34:	0f 85 2a 01 00 00    	jne    69cb64
  69ca3a:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ca41:	48 89 c7             	mov    rdi,rax
  69ca44:	e8 4d 3b f6 ff       	call   600596
  69ca49:	8d 50 20             	lea    edx,[rax+0x20]
  69ca4c:	89 d0                	mov    eax,edx
  69ca4e:	c1 f8 1f             	sar    eax,0x1f
  69ca51:	c1 e8 1a             	shr    eax,0x1a
  69ca54:	01 c2                	add    edx,eax
  69ca56:	83 e2 3f             	and    edx,0x3f
  69ca59:	89 d1                	mov    ecx,edx
  69ca5b:	29 c1                	sub    ecx,eax
  69ca5d:	89 c8                	mov    eax,ecx
  69ca5f:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  69ca62:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69ca68:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69ca6f:	48 63 d0             	movsxd rdx,eax
  69ca72:	48 89 d0             	mov    rax,rdx
  69ca75:	48 c1 e0 02          	shl    rax,0x2
  69ca79:	48 01 d0             	add    rax,rdx
  69ca7c:	48 01 c0             	add    rax,rax
  69ca7f:	48 01 d0             	add    rax,rdx
  69ca82:	48 c1 e0 05          	shl    rax,0x5
  69ca86:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69ca8a:	48 05 a8 00 00 00    	add    rax,0xa8
  69ca90:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69ca93:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  69ca96:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  69ca9a:	7f 1d                	jg     69cab9
  69ca9c:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69caa3:	48 05 c0 01 00 00    	add    rax,0x1c0
  69caa9:	be 9a 00 00 00       	mov    esi,0x9a
  69caae:	48 89 c7             	mov    rdi,rax
  69cab1:	e8 84 7d e3 ff       	call   4d483a
  69cab6:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  69cab9:	c7 45 98 00 00 00 00 	mov    DWORD PTR [rbp-0x68],0x0
  69cac0:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  69cac3:	ba 43 08 21 84       	mov    edx,0x84210843
  69cac8:	89 c8                	mov    eax,ecx
  69caca:	f7 ea                	imul   edx
  69cacc:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  69cacf:	89 c2                	mov    edx,eax
  69cad1:	c1 fa 04             	sar    edx,0x4
  69cad4:	89 c8                	mov    eax,ecx
  69cad6:	c1 f8 1f             	sar    eax,0x1f
  69cad9:	89 d1                	mov    ecx,edx
  69cadb:	29 c1                	sub    ecx,eax
  69cadd:	89 c8                	mov    eax,ecx
  69cadf:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  69cae2:	eb 2e                	jmp    69cb12
  69cae4:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  69cae7:	0f be d8             	movsx  ebx,al
  69caea:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69caf1:	b9 01 00 00 00       	mov    ecx,0x1
  69caf6:	ba 1f 00 00 00       	mov    edx,0x1f
  69cafb:	89 de                	mov    esi,ebx
  69cafd:	48 89 c7             	mov    rdi,rax
  69cb00:	e8 27 f5 f1 ff       	call   5bc02c
  69cb05:	85 c0                	test   eax,eax
  69cb07:	0f 94 c0             	sete   al
  69cb0a:	84 c0                	test   al,al
  69cb0c:	75 13                	jne    69cb21
  69cb0e:	83 45 98 01          	add    DWORD PTR [rbp-0x68],0x1
  69cb12:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  69cb15:	3b 45 9c             	cmp    eax,DWORD PTR [rbp-0x64]
  69cb18:	0f 9c c0             	setl   al
  69cb1b:	84 c0                	test   al,al
  69cb1d:	75 c5                	jne    69cae4
  69cb1f:	eb 01                	jmp    69cb22
  69cb21:	90                   	nop
  69cb22:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  69cb25:	ba 43 08 21 84       	mov    edx,0x84210843
  69cb2a:	89 c8                	mov    eax,ecx
  69cb2c:	f7 ea                	imul   edx
  69cb2e:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  69cb31:	89 c2                	mov    edx,eax
  69cb33:	c1 fa 04             	sar    edx,0x4
  69cb36:	89 c8                	mov    eax,ecx
  69cb38:	c1 f8 1f             	sar    eax,0x1f
  69cb3b:	29 c2                	sub    edx,eax
  69cb3d:	89 d0                	mov    eax,edx
  69cb3f:	c1 e0 05             	shl    eax,0x5
  69cb42:	29 d0                	sub    eax,edx
  69cb44:	89 ca                	mov    edx,ecx
  69cb46:	29 c2                	sub    edx,eax
  69cb48:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  69cb4b:	0f be d8             	movsx  ebx,al
  69cb4e:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cb55:	b9 01 00 00 00       	mov    ecx,0x1
  69cb5a:	89 de                	mov    esi,ebx
  69cb5c:	48 89 c7             	mov    rdi,rax
  69cb5f:	e8 c8 f4 f1 ff       	call   5bc02c
  69cb64:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  69cb6a:	83 e0 02             	and    eax,0x2
  69cb6d:	85 c0                	test   eax,eax
  69cb6f:	74 35                	je     69cba6
  69cb71:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  69cb77:	83 e0 10             	and    eax,0x10
  69cb7a:	85 c0                	test   eax,eax
  69cb7c:	74 21                	je     69cb9f
  69cb7e:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cb85:	48 05 c0 01 00 00    	add    rax,0x1c0
  69cb8b:	be a8 00 00 00       	mov    esi,0xa8
  69cb90:	48 89 c7             	mov    rdi,rax
  69cb93:	e8 a2 7c e3 ff       	call   4d483a
  69cb98:	83 e0 02             	and    eax,0x2
  69cb9b:	85 c0                	test   eax,eax
  69cb9d:	75 07                	jne    69cba6
  69cb9f:	b8 01 00 00 00       	mov    eax,0x1
  69cba4:	eb 05                	jmp    69cbab
  69cba6:	b8 00 00 00 00       	mov    eax,0x0
  69cbab:	84 c0                	test   al,al
  69cbad:	0f 84 71 02 00 00    	je     69ce24
  69cbb3:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  69cbb9:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  69cbbc:	8b 85 f8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x108]
  69cbc2:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  69cbc5:	c6 45 ab 01          	mov    BYTE PTR [rbp-0x55],0x1
  69cbc9:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  69cbcf:	83 e0 08             	and    eax,0x8
  69cbd2:	85 c0                	test   eax,eax
  69cbd4:	74 49                	je     69cc1f
  69cbd6:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cbdd:	48 8d 95 48 ff ff ff 	lea    rdx,[rbp-0xb8]
  69cbe4:	48 8d 8d 4c ff ff ff 	lea    rcx,[rbp-0xb4]
  69cbeb:	48 89 ce             	mov    rsi,rcx
  69cbee:	48 89 c7             	mov    rdi,rax
  69cbf1:	e8 94 30 f6 ff       	call   5ffc8a
  69cbf6:	8b 9d 48 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xb8]
  69cbfc:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  69cc02:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  69cc05:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  69cc08:	89 de                	mov    esi,ebx
  69cc0a:	89 c7                	mov    edi,eax
  69cc0c:	e8 07 95 e6 ff       	call   506118
  69cc11:	83 f8 10             	cmp    eax,0x10
  69cc14:	0f 9e c0             	setle  al
  69cc17:	84 c0                	test   al,al
  69cc19:	74 04                	je     69cc1f
  69cc1b:	c6 45 ab 00          	mov    BYTE PTR [rbp-0x55],0x0
  69cc1f:	80 7d ab 00          	cmp    BYTE PTR [rbp-0x55],0x0
  69cc23:	0f 84 fb 01 00 00    	je     69ce24
  69cc29:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cc30:	48 89 c7             	mov    rdi,rax
  69cc33:	e8 5e 39 f6 ff       	call   600596
  69cc38:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  69cc3b:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69cc41:	48 8b 8d 08 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xf8]
  69cc48:	48 63 d0             	movsxd rdx,eax
  69cc4b:	48 89 d0             	mov    rax,rdx
  69cc4e:	48 c1 e0 02          	shl    rax,0x2
  69cc52:	48 01 d0             	add    rax,rdx
  69cc55:	48 01 c0             	add    rax,rax
  69cc58:	48 01 d0             	add    rax,rdx
  69cc5b:	48 c1 e0 05          	shl    rax,0x5
  69cc5f:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69cc63:	48 05 a8 00 00 00    	add    rax,0xa8
  69cc69:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69cc6c:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  69cc6f:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  69cc73:	7f 1d                	jg     69cc92
  69cc75:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cc7c:	48 05 c0 01 00 00    	add    rax,0x1c0
  69cc82:	be 9a 00 00 00       	mov    esi,0x9a
  69cc87:	48 89 c7             	mov    rdi,rax
  69cc8a:	e8 ab 7b e3 ff       	call   4d483a
  69cc8f:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  69cc92:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  69cc99:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  69cc9c:	ba 43 08 21 84       	mov    edx,0x84210843
  69cca1:	89 c8                	mov    eax,ecx
  69cca3:	f7 ea                	imul   edx
  69cca5:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  69cca8:	89 c2                	mov    edx,eax
  69ccaa:	c1 fa 04             	sar    edx,0x4
  69ccad:	89 c8                	mov    eax,ecx
  69ccaf:	c1 f8 1f             	sar    eax,0x1f
  69ccb2:	89 d1                	mov    ecx,edx
  69ccb4:	29 c1                	sub    ecx,eax
  69ccb6:	89 c8                	mov    eax,ecx
  69ccb8:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  69ccbb:	e9 8c 00 00 00       	jmp    69cd4c
  69ccc0:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  69ccc3:	0f be d8             	movsx  ebx,al
  69ccc6:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cccd:	b9 01 00 00 00       	mov    ecx,0x1
  69ccd2:	ba 1f 00 00 00       	mov    edx,0x1f
  69ccd7:	89 de                	mov    esi,ebx
  69ccd9:	48 89 c7             	mov    rdi,rax
  69ccdc:	e8 4b f3 f1 ff       	call   5bc02c
  69cce1:	85 c0                	test   eax,eax
  69cce3:	0f 94 c0             	sete   al
  69cce6:	84 c0                	test   al,al
  69cce8:	74 06                	je     69ccf0
  69ccea:	c6 45 ab 00          	mov    BYTE PTR [rbp-0x55],0x0
  69ccee:	eb 6d                	jmp    69cd5d
  69ccf0:	8b 85 64 ff ff ff    	mov    eax,DWORD PTR [rbp-0x9c]
  69ccf6:	83 e0 08             	and    eax,0x8
  69ccf9:	85 c0                	test   eax,eax
  69ccfb:	74 4b                	je     69cd48
  69ccfd:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cd04:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  69cd0b:	48 8d 8d 44 ff ff ff 	lea    rcx,[rbp-0xbc]
  69cd12:	48 89 ce             	mov    rsi,rcx
  69cd15:	48 89 c7             	mov    rdi,rax
  69cd18:	e8 6d 2f f6 ff       	call   5ffc8a
  69cd1d:	8b 9d 40 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xc0]
  69cd23:	8b 85 44 ff ff ff    	mov    eax,DWORD PTR [rbp-0xbc]
  69cd29:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  69cd2c:	8b 55 a0             	mov    edx,DWORD PTR [rbp-0x60]
  69cd2f:	89 de                	mov    esi,ebx
  69cd31:	89 c7                	mov    edi,eax
  69cd33:	e8 e0 93 e6 ff       	call   506118
  69cd38:	83 f8 10             	cmp    eax,0x10
  69cd3b:	0f 9e c0             	setle  al
  69cd3e:	84 c0                	test   al,al
  69cd40:	74 06                	je     69cd48
  69cd42:	c6 45 ab 00          	mov    BYTE PTR [rbp-0x55],0x0
  69cd46:	eb 15                	jmp    69cd5d
  69cd48:	83 45 b4 01          	add    DWORD PTR [rbp-0x4c],0x1
  69cd4c:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  69cd4f:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  69cd52:	0f 9c c0             	setl   al
  69cd55:	84 c0                	test   al,al
  69cd57:	0f 85 63 ff ff ff    	jne    69ccc0
  69cd5d:	80 7d ab 00          	cmp    BYTE PTR [rbp-0x55],0x0
  69cd61:	74 42                	je     69cda5
  69cd63:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  69cd66:	ba 43 08 21 84       	mov    edx,0x84210843
  69cd6b:	89 c8                	mov    eax,ecx
  69cd6d:	f7 ea                	imul   edx
  69cd6f:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  69cd72:	89 c2                	mov    edx,eax
  69cd74:	c1 fa 04             	sar    edx,0x4
  69cd77:	89 c8                	mov    eax,ecx
  69cd79:	c1 f8 1f             	sar    eax,0x1f
  69cd7c:	29 c2                	sub    edx,eax
  69cd7e:	89 d0                	mov    eax,edx
  69cd80:	c1 e0 05             	shl    eax,0x5
  69cd83:	29 d0                	sub    eax,edx
  69cd85:	89 ca                	mov    edx,ecx
  69cd87:	29 c2                	sub    edx,eax
  69cd89:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  69cd8c:	0f be d8             	movsx  ebx,al
  69cd8f:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69cd96:	b9 01 00 00 00       	mov    ecx,0x1
  69cd9b:	89 de                	mov    esi,ebx
  69cd9d:	48 89 c7             	mov    rdi,rax
  69cda0:	e8 87 f2 f1 ff       	call   5bc02c
  69cda5:	83 bd 64 ff ff ff 02 	cmp    DWORD PTR [rbp-0x9c],0x2
  69cdac:	75 76                	jne    69ce24
  69cdae:	83 bd fc fe ff ff 00 	cmp    DWORD PTR [rbp-0x104],0x0
  69cdb5:	78 6d                	js     69ce24
  69cdb7:	83 bd f8 fe ff ff 00 	cmp    DWORD PTR [rbp-0x108],0x0
  69cdbe:	78 64                	js     69ce24
  69cdc0:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  69cdc3:	89 c3                	mov    ebx,eax
  69cdc5:	0f af 9d f4 fe ff ff 	imul   ebx,DWORD PTR [rbp-0x10c]
  69cdcc:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  69cdcf:	be 40 00 00 00       	mov    esi,0x40
  69cdd4:	89 c7                	mov    edi,eax
  69cdd6:	e8 a3 aa f3 ff       	call   5d787e
  69cddb:	0f af c3             	imul   eax,ebx
  69cdde:	8d 90 ff 03 00 00    	lea    edx,[rax+0x3ff]
  69cde4:	85 c0                	test   eax,eax
  69cde6:	0f 48 c2             	cmovs  eax,edx
  69cde9:	c1 f8 0a             	sar    eax,0xa
  69cdec:	01 85 fc fe ff ff    	add    DWORD PTR [rbp-0x104],eax
  69cdf2:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  69cdf5:	89 c3                	mov    ebx,eax
  69cdf7:	0f af 9d f4 fe ff ff 	imul   ebx,DWORD PTR [rbp-0x10c]
  69cdfe:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  69ce01:	be 40 00 00 00       	mov    esi,0x40
  69ce06:	89 c7                	mov    edi,eax
  69ce08:	e8 47 aa f3 ff       	call   5d7854
  69ce0d:	0f af c3             	imul   eax,ebx
  69ce10:	8d 90 ff 03 00 00    	lea    edx,[rax+0x3ff]
  69ce16:	85 c0                	test   eax,eax
  69ce18:	0f 48 c2             	cmovs  eax,edx
  69ce1b:	c1 f8 0a             	sar    eax,0xa
  69ce1e:	01 85 f8 fe ff ff    	add    DWORD PTR [rbp-0x108],eax
  69ce24:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ce2b:	48 89 c7             	mov    rdi,rax
  69ce2e:	e8 bf 46 01 00       	call   6b14f2
  69ce33:	f3 0f 11 85 68 ff ff 	movss  DWORD PTR [rbp-0x98],xmm0
  69ce3a:	ff 
  69ce3b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69ce42:	48 89 c7             	mov    rdi,rax
  69ce45:	e8 e6 46 01 00       	call   6b1530
  69ce4a:	f3 0f 11 85 6c ff ff 	movss  DWORD PTR [rbp-0x94],xmm0
  69ce51:	ff 
  69ce52:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce56:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  69ce59:	83 f0 01             	xor    eax,0x1
  69ce5c:	84 c0                	test   al,al
  69ce5e:	74 3b                	je     69ce9b
  69ce60:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69ce67:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69ce6a:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce6e:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  69ce71:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce75:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  69ce7c:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce80:	c6 40 0c 01          	mov    BYTE PTR [rax+0xc],0x1
  69ce84:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce88:	c6 40 0d 00          	mov    BYTE PTR [rax+0xd],0x0
  69ce8c:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce90:	c6 40 0e 00          	mov    BYTE PTR [rax+0xe],0x0
  69ce94:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  69ce98:	c6 00 01             	mov    BYTE PTR [rax],0x1
  69ce9b:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  69cea2:	e9 11 0c 00 00       	jmp    69dab8
  69cea7:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69ceaa:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69ceae:	48 63 d0             	movsxd rdx,eax
  69ceb1:	48 89 d0             	mov    rax,rdx
  69ceb4:	48 01 c0             	add    rax,rax
  69ceb7:	48 01 d0             	add    rax,rdx
  69ceba:	48 c1 e0 02          	shl    rax,0x2
  69cebe:	0f b6 44 08 0c       	movzx  eax,BYTE PTR [rax+rcx*1+0xc]
  69cec3:	83 f0 01             	xor    eax,0x1
  69cec6:	84 c0                	test   al,al
  69cec8:	0f 85 d6 0b 00 00    	jne    69daa4
  69cece:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69ced1:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69ced5:	48 63 d0             	movsxd rdx,eax
  69ced8:	48 89 d0             	mov    rax,rdx
  69cedb:	48 01 c0             	add    rax,rax
  69cede:	48 01 d0             	add    rax,rdx
  69cee1:	48 c1 e0 02          	shl    rax,0x2
  69cee5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69cee9:	48 83 c0 08          	add    rax,0x8
  69ceed:	8b 00                	mov    eax,DWORD PTR [rax]
  69ceef:	3b 85 f4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x10c]
  69cef5:	0f 85 62 0b 00 00    	jne    69da5d
  69cefb:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69cefe:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69cf02:	48 63 d0             	movsxd rdx,eax
  69cf05:	48 89 d0             	mov    rax,rdx
  69cf08:	48 01 c0             	add    rax,rax
  69cf0b:	48 01 d0             	add    rax,rdx
  69cf0e:	48 c1 e0 02          	shl    rax,0x2
  69cf12:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69cf16:	48 83 c0 04          	add    rax,0x4
  69cf1a:	8b 00                	mov    eax,DWORD PTR [rax]
  69cf1c:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69cf22:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  69cf28:	b9 00 00 00 00       	mov    ecx,0x0
  69cf2d:	89 c6                	mov    esi,eax
  69cf2f:	48 8b 05 ea 09 7f 01 	mov    rax,QWORD PTR [rip+0x17f09ea]        # 1e8d920
  69cf36:	48 89 c7             	mov    rdi,rax
  69cf39:	e8 02 32 02 00       	call   6c0140
  69cf3e:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  69cf42:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  69cf47:	75 21                	jne    69cf6a
  69cf49:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69cf4c:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69cf50:	48 63 d0             	movsxd rdx,eax
  69cf53:	48 89 d0             	mov    rax,rdx
  69cf56:	48 01 c0             	add    rax,rax
  69cf59:	48 01 d0             	add    rax,rdx
  69cf5c:	48 c1 e0 02          	shl    rax,0x2
  69cf60:	c6 44 08 0c 00       	mov    BYTE PTR [rax+rcx*1+0xc],0x0
  69cf65:	e9 4a 0b 00 00       	jmp    69dab4
  69cf6a:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69cf6d:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69cf71:	48 63 d0             	movsxd rdx,eax
  69cf74:	48 89 d0             	mov    rax,rdx
  69cf77:	48 01 c0             	add    rax,rax
  69cf7a:	48 01 d0             	add    rax,rdx
  69cf7d:	48 c1 e0 02          	shl    rax,0x2
  69cf81:	0f b6 44 08 0e       	movzx  eax,BYTE PTR [rax+rcx*1+0xe]
  69cf86:	83 f0 01             	xor    eax,0x1
  69cf89:	84 c0                	test   al,al
  69cf8b:	0f 84 a7 01 00 00    	je     69d138
  69cf91:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69cf95:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  69cf98:	85 c0                	test   eax,eax
  69cf9a:	0f 8e 98 01 00 00    	jle    69d138
  69cfa0:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69cfa3:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69cfa7:	48 63 d0             	movsxd rdx,eax
  69cfaa:	48 89 d0             	mov    rax,rdx
  69cfad:	48 01 c0             	add    rax,rax
  69cfb0:	48 01 d0             	add    rax,rdx
  69cfb3:	48 c1 e0 02          	shl    rax,0x2
  69cfb7:	c6 44 08 0e 01       	mov    BYTE PTR [rax+rcx*1+0xe],0x1
  69cfbc:	c6 45 cf 00          	mov    BYTE PTR [rbp-0x31],0x0
  69cfc0:	c7 45 d0 09 00 00 00 	mov    DWORD PTR [rbp-0x30],0x9
  69cfc7:	e9 52 01 00 00       	jmp    69d11e
  69cfcc:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69cfcf:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69cfd3:	48 63 d0             	movsxd rdx,eax
  69cfd6:	48 89 d0             	mov    rax,rdx
  69cfd9:	48 01 c0             	add    rax,rax
  69cfdc:	48 01 d0             	add    rax,rdx
  69cfdf:	48 c1 e0 02          	shl    rax,0x2
  69cfe3:	0f b6 44 08 0c       	movzx  eax,BYTE PTR [rax+rcx*1+0xc]
  69cfe8:	83 f0 01             	xor    eax,0x1
  69cfeb:	84 c0                	test   al,al
  69cfed:	0f 84 27 01 00 00    	je     69d11a
  69cff3:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  69cff6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69cffa:	8b 48 50             	mov    ecx,DWORD PTR [rax+0x50]
  69cffd:	48 8b 5d 10          	mov    rbx,QWORD PTR [rbp+0x10]
  69d001:	48 63 d2             	movsxd rdx,edx
  69d004:	48 89 d0             	mov    rax,rdx
  69d007:	48 01 c0             	add    rax,rax
  69d00a:	48 01 d0             	add    rax,rdx
  69d00d:	48 c1 e0 02          	shl    rax,0x2
  69d011:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d015:	48 83 c0 04          	add    rax,0x4
  69d019:	89 08                	mov    DWORD PTR [rax],ecx
  69d01b:	8b 75 d0             	mov    esi,DWORD PTR [rbp-0x30]
  69d01e:	f3 0f 2a 8d f4 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x10c]
  69d025:	ff 
  69d026:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d02c:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  69d030:	48 63 d0             	movsxd rdx,eax
  69d033:	48 89 d0             	mov    rax,rdx
  69d036:	48 c1 e0 02          	shl    rax,0x2
  69d03a:	48 01 d0             	add    rax,rdx
  69d03d:	48 01 c0             	add    rax,rax
  69d040:	48 01 d0             	add    rax,rdx
  69d043:	48 c1 e0 05          	shl    rax,0x5
  69d047:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d04b:	48 05 e4 00 00 00    	add    rax,0xe4
  69d051:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d054:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  69d058:	f3 0f 5e 85 68 ff ff 	divss  xmm0,DWORD PTR [rbp-0x98]
  69d05f:	ff 
  69d060:	f3 0f 58 c1          	addss  xmm0,xmm1
  69d064:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  69d068:	48 8b 5d 10          	mov    rbx,QWORD PTR [rbp+0x10]
  69d06c:	48 63 d6             	movsxd rdx,esi
  69d06f:	48 89 d0             	mov    rax,rdx
  69d072:	48 01 c0             	add    rax,rax
  69d075:	48 01 d0             	add    rax,rdx
  69d078:	48 c1 e0 02          	shl    rax,0x2
  69d07c:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d080:	48 83 c0 08          	add    rax,0x8
  69d084:	89 08                	mov    DWORD PTR [rax],ecx
  69d086:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d089:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d08d:	48 63 d0             	movsxd rdx,eax
  69d090:	48 89 d0             	mov    rax,rdx
  69d093:	48 01 c0             	add    rax,rax
  69d096:	48 01 d0             	add    rax,rdx
  69d099:	48 c1 e0 02          	shl    rax,0x2
  69d09d:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d0a1:	48 83 c0 08          	add    rax,0x8
  69d0a5:	8b 00                	mov    eax,DWORD PTR [rax]
  69d0a7:	3b 85 f4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x10c]
  69d0ad:	75 15                	jne    69d0c4
  69d0af:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d0b2:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  69d0b5:	7d 0d                	jge    69d0c4
  69d0b7:	c6 45 cf 01          	mov    BYTE PTR [rbp-0x31],0x1
  69d0bb:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d0be:	83 e8 01             	sub    eax,0x1
  69d0c1:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  69d0c4:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d0c7:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d0cb:	48 63 d0             	movsxd rdx,eax
  69d0ce:	48 89 d0             	mov    rax,rdx
  69d0d1:	48 01 c0             	add    rax,rax
  69d0d4:	48 01 d0             	add    rax,rdx
  69d0d7:	48 c1 e0 02          	shl    rax,0x2
  69d0db:	c6 44 08 0d 00       	mov    BYTE PTR [rax+rcx*1+0xd],0x0
  69d0e0:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d0e3:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d0e7:	48 63 d0             	movsxd rdx,eax
  69d0ea:	48 89 d0             	mov    rax,rdx
  69d0ed:	48 01 c0             	add    rax,rax
  69d0f0:	48 01 d0             	add    rax,rdx
  69d0f3:	48 c1 e0 02          	shl    rax,0x2
  69d0f7:	c6 44 08 0e 00       	mov    BYTE PTR [rax+rcx*1+0xe],0x0
  69d0fc:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d0ff:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d103:	48 63 d0             	movsxd rdx,eax
  69d106:	48 89 d0             	mov    rax,rdx
  69d109:	48 01 c0             	add    rax,rax
  69d10c:	48 01 d0             	add    rax,rdx
  69d10f:	48 c1 e0 02          	shl    rax,0x2
  69d113:	c6 44 08 0c 01       	mov    BYTE PTR [rax+rcx*1+0xc],0x1
  69d118:	eb 14                	jmp    69d12e
  69d11a:	83 6d d0 01          	sub    DWORD PTR [rbp-0x30],0x1
  69d11e:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  69d121:	f7 d0                	not    eax
  69d123:	c1 e8 1f             	shr    eax,0x1f
  69d126:	84 c0                	test   al,al
  69d128:	0f 85 9e fe ff ff    	jne    69cfcc
  69d12e:	80 7d cf 00          	cmp    BYTE PTR [rbp-0x31],0x0
  69d132:	0f 85 6f 09 00 00    	jne    69daa7
  69d138:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d13c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  69d13f:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  69d142:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69d145:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d149:	48 63 d0             	movsxd rdx,eax
  69d14c:	48 89 d0             	mov    rax,rdx
  69d14f:	48 01 c0             	add    rax,rax
  69d152:	48 01 d0             	add    rax,rdx
  69d155:	48 c1 e0 02          	shl    rax,0x2
  69d159:	0f b6 44 08 0d       	movzx  eax,BYTE PTR [rax+rcx*1+0xd]
  69d15e:	83 f0 01             	xor    eax,0x1
  69d161:	84 c0                	test   al,al
  69d163:	0f 84 29 01 00 00    	je     69d292
  69d169:	83 7d c8 02          	cmp    DWORD PTR [rbp-0x38],0x2
  69d16d:	74 58                	je     69d1c7
  69d16f:	83 7d c8 04          	cmp    DWORD PTR [rbp-0x38],0x4
  69d173:	74 52                	je     69d1c7
  69d175:	83 7d c8 0b          	cmp    DWORD PTR [rbp-0x38],0xb
  69d179:	74 4c                	je     69d1c7
  69d17b:	83 7d c8 0c          	cmp    DWORD PTR [rbp-0x38],0xc
  69d17f:	74 46                	je     69d1c7
  69d181:	83 7d c8 09          	cmp    DWORD PTR [rbp-0x38],0x9
  69d185:	74 40                	je     69d1c7
  69d187:	83 7d c8 0d          	cmp    DWORD PTR [rbp-0x38],0xd
  69d18b:	74 3a                	je     69d1c7
  69d18d:	83 7d c8 11          	cmp    DWORD PTR [rbp-0x38],0x11
  69d191:	74 34                	je     69d1c7
  69d193:	83 7d c8 12          	cmp    DWORD PTR [rbp-0x38],0x12
  69d197:	74 2e                	je     69d1c7
  69d199:	83 7d c8 13          	cmp    DWORD PTR [rbp-0x38],0x13
  69d19d:	74 28                	je     69d1c7
  69d19f:	83 7d c8 14          	cmp    DWORD PTR [rbp-0x38],0x14
  69d1a3:	74 22                	je     69d1c7
  69d1a5:	83 7d c8 15          	cmp    DWORD PTR [rbp-0x38],0x15
  69d1a9:	74 1c                	je     69d1c7
  69d1ab:	83 7d c8 0f          	cmp    DWORD PTR [rbp-0x38],0xf
  69d1af:	74 16                	je     69d1c7
  69d1b1:	83 7d c8 10          	cmp    DWORD PTR [rbp-0x38],0x10
  69d1b5:	74 10                	je     69d1c7
  69d1b7:	83 7d c8 1d          	cmp    DWORD PTR [rbp-0x38],0x1d
  69d1bb:	74 0a                	je     69d1c7
  69d1bd:	83 7d c8 1e          	cmp    DWORD PTR [rbp-0x38],0x1e
  69d1c1:	0f 85 cb 00 00 00    	jne    69d292
  69d1c7:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69d1ca:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d1ce:	48 63 d0             	movsxd rdx,eax
  69d1d1:	48 89 d0             	mov    rax,rdx
  69d1d4:	48 01 c0             	add    rax,rax
  69d1d7:	48 01 d0             	add    rax,rdx
  69d1da:	48 c1 e0 02          	shl    rax,0x2
  69d1de:	c6 44 08 0d 01       	mov    BYTE PTR [rax+rcx*1+0xd],0x1
  69d1e3:	8b 75 bc             	mov    esi,DWORD PTR [rbp-0x44]
  69d1e6:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69d1e9:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d1ed:	48 63 d0             	movsxd rdx,eax
  69d1f0:	48 89 d0             	mov    rax,rdx
  69d1f3:	48 01 c0             	add    rax,rax
  69d1f6:	48 01 d0             	add    rax,rdx
  69d1f9:	48 c1 e0 02          	shl    rax,0x2
  69d1fd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d201:	48 83 c0 08          	add    rax,0x8
  69d205:	8b 08                	mov    ecx,DWORD PTR [rax]
  69d207:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d20d:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  69d211:	48 63 d0             	movsxd rdx,eax
  69d214:	48 89 d0             	mov    rax,rdx
  69d217:	48 c1 e0 02          	shl    rax,0x2
  69d21b:	48 01 d0             	add    rax,rdx
  69d21e:	48 01 c0             	add    rax,rax
  69d221:	48 01 d0             	add    rax,rdx
  69d224:	48 c1 e0 05          	shl    rax,0x5
  69d228:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d22c:	48 05 94 01 00 00    	add    rax,0x194
  69d232:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d235:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  69d239:	f3 0f 5e 85 68 ff ff 	divss  xmm0,DWORD PTR [rbp-0x98]
  69d240:	ff 
  69d241:	f3 0f 2c c0          	cvttss2si eax,xmm0
  69d245:	01 c1                	add    ecx,eax
  69d247:	48 8b 5d 10          	mov    rbx,QWORD PTR [rbp+0x10]
  69d24b:	48 63 d6             	movsxd rdx,esi
  69d24e:	48 89 d0             	mov    rax,rdx
  69d251:	48 01 c0             	add    rax,rax
  69d254:	48 01 d0             	add    rax,rdx
  69d257:	48 c1 e0 02          	shl    rax,0x2
  69d25b:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d25f:	48 83 c0 08          	add    rax,0x8
  69d263:	89 08                	mov    DWORD PTR [rax],ecx
  69d265:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69d268:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d26c:	48 63 d0             	movsxd rdx,eax
  69d26f:	48 89 d0             	mov    rax,rdx
  69d272:	48 01 c0             	add    rax,rax
  69d275:	48 01 d0             	add    rax,rdx
  69d278:	48 c1 e0 02          	shl    rax,0x2
  69d27c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d280:	48 83 c0 08          	add    rax,0x8
  69d284:	8b 00                	mov    eax,DWORD PTR [rax]
  69d286:	3b 85 f4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x10c]
  69d28c:	0f 8f 18 08 00 00    	jg     69daaa
  69d292:	83 bd fc fe ff ff ff 	cmp    DWORD PTR [rbp-0x104],0xffffffff
  69d299:	75 55                	jne    69d2f0
  69d29b:	8b 9d f8 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x108]
  69d2a1:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d2a8:	48 89 c7             	mov    rdi,rax
  69d2ab:	e8 1a cc e1 ff       	call   4b9eca
  69d2b0:	39 c3                	cmp    ebx,eax
  69d2b2:	0f 95 c0             	setne  al
  69d2b5:	84 c0                	test   al,al
  69d2b7:	74 37                	je     69d2f0
  69d2b9:	8b 85 f8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x108]
  69d2bf:	48 98                	cdqe
  69d2c1:	48 89 c2             	mov    rdx,rax
  69d2c4:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d2cb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  69d2d2:	41 b9 00 00 00 00    	mov    r9d,0x0
  69d2d8:	41 b8 00 00 00 00    	mov    r8d,0x0
  69d2de:	b9 00 00 00 00       	mov    ecx,0x0
  69d2e3:	be 09 00 00 00       	mov    esi,0x9
  69d2e8:	48 89 c7             	mov    rdi,rax
  69d2eb:	e8 c0 de f0 ff       	call   5ab1b0
  69d2f0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d2f4:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  69d2f7:	85 c0                	test   eax,eax
  69d2f9:	7f 0f                	jg     69d30a
  69d2fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d2ff:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  69d302:	85 c0                	test   eax,eax
  69d304:	0f 8e b0 06 00 00    	jle    69d9ba
  69d30a:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  69d311:	48 89 c7             	mov    rdi,rax
  69d314:	e8 2b 5a e5 ff       	call   4f2d44
  69d319:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  69d320:	ba 10 00 00 00       	mov    edx,0x10
  69d325:	be 00 00 00 00       	mov    esi,0x0
  69d32a:	48 89 c7             	mov    rdi,rax
  69d32d:	e8 36 df da ff       	call   44b268
  69d332:	48 83 bd 58 ff ff ff 	cmp    QWORD PTR [rbp-0xa8],0x0
  69d339:	00 
  69d33a:	74 4b                	je     69d387
  69d33c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69d343:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69d346:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  69d34d:	89 d6                	mov    esi,edx
  69d34f:	48 89 c7             	mov    rdi,rax
  69d352:	e8 bb 94 e4 ff       	call   4e6812
  69d357:	48 89 c1             	mov    rcx,rax
  69d35a:	48 89 d0             	mov    rax,rdx
  69d35d:	48 89 8d e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rcx
  69d364:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  69d36b:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  69d372:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  69d379:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  69d380:	48 89 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rax
  69d387:	c6 85 2f ff ff ff 00 	mov    BYTE PTR [rbp-0xd1],0x0
  69d38e:	48 83 bd 50 ff ff ff 	cmp    QWORD PTR [rbp-0xb0],0x0
  69d395:	00 
  69d396:	74 19                	je     69d3b1
  69d398:	48 8d 95 2f ff ff ff 	lea    rdx,[rbp-0xd1]
  69d39f:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d3a6:	48 89 d6             	mov    rsi,rdx
  69d3a9:	48 89 c7             	mov    rdi,rax
  69d3ac:	e8 f1 41 01 00       	call   6b15a2
  69d3b1:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  69d3b8:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d3bc:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  69d3bf:	85 c0                	test   eax,eax
  69d3c1:	0f 8e e7 00 00 00    	jle    69d4ae
  69d3c7:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d3cd:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  69d3d1:	48 63 d0             	movsxd rdx,eax
  69d3d4:	48 89 d0             	mov    rax,rdx
  69d3d7:	48 c1 e0 02          	shl    rax,0x2
  69d3db:	48 01 d0             	add    rax,rdx
  69d3de:	48 01 c0             	add    rax,rax
  69d3e1:	48 01 d0             	add    rax,rdx
  69d3e4:	48 c1 e0 05          	shl    rax,0x5
  69d3e8:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d3ec:	48 05 b4 00 00 00    	add    rax,0xb4
  69d3f2:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  69d3f5:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d3fc:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d402:	be 9f 00 00 00       	mov    esi,0x9f
  69d407:	48 89 c7             	mov    rdi,rax
  69d40a:	e8 2b 74 e3 ff       	call   4d483a
  69d40f:	89 c1                	mov    ecx,eax
  69d411:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d417:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  69d41b:	48 63 d0             	movsxd rdx,eax
  69d41e:	48 89 d0             	mov    rax,rdx
  69d421:	48 c1 e0 02          	shl    rax,0x2
  69d425:	48 01 d0             	add    rax,rdx
  69d428:	48 01 c0             	add    rax,rax
  69d42b:	48 01 d0             	add    rax,rdx
  69d42e:	48 c1 e0 05          	shl    rax,0x5
  69d432:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  69d436:	48 05 b8 00 00 00    	add    rax,0xb8
  69d43c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d43f:	0f af c8             	imul   ecx,eax
  69d442:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69d447:	89 c8                	mov    eax,ecx
  69d449:	f7 ea                	imul   edx
  69d44b:	c1 fa 05             	sar    edx,0x5
  69d44e:	89 c8                	mov    eax,ecx
  69d450:	c1 f8 1f             	sar    eax,0x1f
  69d453:	89 d1                	mov    ecx,edx
  69d455:	29 c1                	sub    ecx,eax
  69d457:	89 c8                	mov    eax,ecx
  69d459:	01 c3                	add    ebx,eax
  69d45b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d462:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d468:	be 05 01 00 00       	mov    esi,0x105
  69d46d:	48 89 c7             	mov    rdi,rax
  69d470:	e8 c5 73 e3 ff       	call   4d483a
  69d475:	01 c3                	add    ebx,eax
  69d477:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d47e:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d484:	be e3 00 00 00       	mov    esi,0xe3
  69d489:	48 89 c7             	mov    rdi,rax
  69d48c:	e8 a9 73 e3 ff       	call   4d483a
  69d491:	8d 14 03             	lea    edx,[rbx+rax*1]
  69d494:	0f b7 85 34 ff ff ff 	movzx  eax,WORD PTR [rbp-0xcc]
  69d49b:	98                   	cwde
  69d49c:	01 c2                	add    edx,eax
  69d49e:	0f b6 85 2f ff ff ff 	movzx  eax,BYTE PTR [rbp-0xd1]
  69d4a5:	0f b6 c0             	movzx  eax,al
  69d4a8:	8d 04 02             	lea    eax,[rdx+rax*1]
  69d4ab:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  69d4ae:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  69d4b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d4b9:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  69d4bc:	85 c0                	test   eax,eax
  69d4be:	0f 8e e7 00 00 00    	jle    69d5ab
  69d4c4:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d4ca:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  69d4ce:	48 63 d0             	movsxd rdx,eax
  69d4d1:	48 89 d0             	mov    rax,rdx
  69d4d4:	48 c1 e0 02          	shl    rax,0x2
  69d4d8:	48 01 d0             	add    rax,rdx
  69d4db:	48 01 c0             	add    rax,rax
  69d4de:	48 01 d0             	add    rax,rdx
  69d4e1:	48 c1 e0 05          	shl    rax,0x5
  69d4e5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d4e9:	48 05 bc 00 00 00    	add    rax,0xbc
  69d4ef:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  69d4f2:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d4f9:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d4ff:	be 9f 00 00 00       	mov    esi,0x9f
  69d504:	48 89 c7             	mov    rdi,rax
  69d507:	e8 2e 73 e3 ff       	call   4d483a
  69d50c:	89 c1                	mov    ecx,eax
  69d50e:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d514:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  69d518:	48 63 d0             	movsxd rdx,eax
  69d51b:	48 89 d0             	mov    rax,rdx
  69d51e:	48 c1 e0 02          	shl    rax,0x2
  69d522:	48 01 d0             	add    rax,rdx
  69d525:	48 01 c0             	add    rax,rax
  69d528:	48 01 d0             	add    rax,rdx
  69d52b:	48 c1 e0 05          	shl    rax,0x5
  69d52f:	48 8d 04 06          	lea    rax,[rsi+rax*1]
  69d533:	48 05 c0 00 00 00    	add    rax,0xc0
  69d539:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d53c:	0f af c8             	imul   ecx,eax
  69d53f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  69d544:	89 c8                	mov    eax,ecx
  69d546:	f7 ea                	imul   edx
  69d548:	c1 fa 05             	sar    edx,0x5
  69d54b:	89 c8                	mov    eax,ecx
  69d54d:	c1 f8 1f             	sar    eax,0x1f
  69d550:	89 d1                	mov    ecx,edx
  69d552:	29 c1                	sub    ecx,eax
  69d554:	89 c8                	mov    eax,ecx
  69d556:	01 c3                	add    ebx,eax
  69d558:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d55f:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d565:	be 06 01 00 00       	mov    esi,0x106
  69d56a:	48 89 c7             	mov    rdi,rax
  69d56d:	e8 c8 72 e3 ff       	call   4d483a
  69d572:	01 c3                	add    ebx,eax
  69d574:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d57b:	48 05 c0 01 00 00    	add    rax,0x1c0
  69d581:	be e3 00 00 00       	mov    esi,0xe3
  69d586:	48 89 c7             	mov    rdi,rax
  69d589:	e8 ac 72 e3 ff       	call   4d483a
  69d58e:	8d 14 03             	lea    edx,[rbx+rax*1]
  69d591:	0f b7 85 36 ff ff ff 	movzx  eax,WORD PTR [rbp-0xca]
  69d598:	98                   	cwde
  69d599:	01 c2                	add    edx,eax
  69d59b:	0f b6 85 2f ff ff ff 	movzx  eax,BYTE PTR [rbp-0xd1]
  69d5a2:	0f b6 c0             	movzx  eax,al
  69d5a5:	8d 04 02             	lea    eax,[rdx+rax*1]
  69d5a8:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  69d5ab:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  69d5af:	79 09                	jns    69d5ba
  69d5b1:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  69d5b8:	eb 0d                	jmp    69d5c7
  69d5ba:	83 7d d4 64          	cmp    DWORD PTR [rbp-0x2c],0x64
  69d5be:	7e 07                	jle    69d5c7
  69d5c0:	c7 45 d4 64 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x64
  69d5c7:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  69d5cb:	79 09                	jns    69d5d6
  69d5cd:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  69d5d4:	eb 0d                	jmp    69d5e3
  69d5d6:	83 7d d8 64          	cmp    DWORD PTR [rbp-0x28],0x64
  69d5da:	7e 07                	jle    69d5e3
  69d5dc:	c7 45 d8 64 00 00 00 	mov    DWORD PTR [rbp-0x28],0x64
  69d5e3:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  69d5ea:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d5f1:	be 32 00 00 00       	mov    esi,0x32
  69d5f6:	48 89 c7             	mov    rdi,rax
  69d5f9:	e8 4c a0 f3 ff       	call   5d764a
  69d5fe:	84 c0                	test   al,al
  69d600:	74 42                	je     69d644
  69d602:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  69d605:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d60c:	89 d6                	mov    esi,edx
  69d60e:	48 89 c7             	mov    rdi,rax
  69d611:	e8 34 a0 f3 ff       	call   5d764a
  69d616:	84 c0                	test   al,al
  69d618:	74 09                	je     69d623
  69d61a:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  69d621:	eb 61                	jmp    69d684
  69d623:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69d626:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d62d:	89 d6                	mov    esi,edx
  69d62f:	48 89 c7             	mov    rdi,rax
  69d632:	e8 13 a0 f3 ff       	call   5d764a
  69d637:	84 c0                	test   al,al
  69d639:	74 49                	je     69d684
  69d63b:	c7 45 dc 02 00 00 00 	mov    DWORD PTR [rbp-0x24],0x2
  69d642:	eb 40                	jmp    69d684
  69d644:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  69d647:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d64e:	89 d6                	mov    esi,edx
  69d650:	48 89 c7             	mov    rdi,rax
  69d653:	e8 f2 9f f3 ff       	call   5d764a
  69d658:	84 c0                	test   al,al
  69d65a:	74 09                	je     69d665
  69d65c:	c7 45 dc 02 00 00 00 	mov    DWORD PTR [rbp-0x24],0x2
  69d663:	eb 1f                	jmp    69d684
  69d665:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  69d668:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d66f:	89 d6                	mov    esi,edx
  69d671:	48 89 c7             	mov    rdi,rax
  69d674:	e8 d1 9f f3 ff       	call   5d764a
  69d679:	84 c0                	test   al,al
  69d67b:	74 07                	je     69d684
  69d67d:	c7 45 dc 01 00 00 00 	mov    DWORD PTR [rbp-0x24],0x1
  69d684:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  69d68b:	00 
  69d68c:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  69d690:	74 45                	je     69d6d7
  69d692:	83 7d dc 01          	cmp    DWORD PTR [rbp-0x24],0x1
  69d696:	75 07                	jne    69d69f
  69d698:	b8 16 00 00 00       	mov    eax,0x16
  69d69d:	eb 05                	jmp    69d6a4
  69d69f:	b8 17 00 00 00       	mov    eax,0x17
  69d6a4:	89 c2                	mov    edx,eax
  69d6a6:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d6aa:	48 63 d2             	movsxd rdx,edx
  69d6ad:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  69d6b1:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69d6b7:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  69d6bd:	b9 00 00 00 00       	mov    ecx,0x0
  69d6c2:	89 c6                	mov    esi,eax
  69d6c4:	48 8b 05 55 02 7f 01 	mov    rax,QWORD PTR [rip+0x17f0255]        # 1e8d920
  69d6cb:	48 89 c7             	mov    rdi,rax
  69d6ce:	e8 6d 2a 02 00       	call   6c0140
  69d6d3:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  69d6d7:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  69d6dc:	0f 84 32 02 00 00    	je     69d914
  69d6e2:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  69d6e5:	0f be d0             	movsx  edx,al
  69d6e8:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69d6ef:	89 d6                	mov    esi,edx
  69d6f1:	48 89 c7             	mov    rdi,rax
  69d6f4:	e8 75 3e 01 00       	call   6b156e
  69d6f9:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  69d6ff:	89 85 28 ff ff ff    	mov    DWORD PTR [rbp-0xd8],eax
  69d705:	8b 85 f8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x108]
  69d70b:	89 85 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],eax
  69d711:	48 8b b5 50 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb0]
  69d718:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  69d71e:	48 8d 95 24 ff ff ff 	lea    rdx,[rbp-0xdc]
  69d725:	48 8d 9d 28 ff ff ff 	lea    rbx,[rbp-0xd8]
  69d72c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69d730:	49 89 f0             	mov    r8,rsi
  69d733:	48 89 de             	mov    rsi,rbx
  69d736:	48 89 c7             	mov    rdi,rax
  69d739:	e8 e4 ea ff ff       	call   69c222
  69d73e:	85 c0                	test   eax,eax
  69d740:	0f 95 c0             	setne  al
  69d743:	84 c0                	test   al,al
  69d745:	74 2f                	je     69d776
  69d747:	8b b5 24 ff ff ff    	mov    esi,DWORD PTR [rbp-0xdc]
  69d74d:	8b 8d 28 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xd8]
  69d753:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69d759:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69d75f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69d763:	41 b9 00 00 00 00    	mov    r9d,0x0
  69d769:	41 89 f0             	mov    r8d,esi
  69d76c:	89 de                	mov    esi,ebx
  69d76e:	48 89 c7             	mov    rdi,rax
  69d771:	e8 8e 50 00 00       	call   6a2804
  69d776:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69d77a:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  69d77d:	85 c0                	test   eax,eax
  69d77f:	0f 8e 28 03 00 00    	jle    69daad
  69d785:	c7 45 ec 09 00 00 00 	mov    DWORD PTR [rbp-0x14],0x9
  69d78c:	e9 6e 01 00 00       	jmp    69d8ff
  69d791:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d794:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d798:	48 63 d0             	movsxd rdx,eax
  69d79b:	48 89 d0             	mov    rax,rdx
  69d79e:	48 01 c0             	add    rax,rax
  69d7a1:	48 01 d0             	add    rax,rdx
  69d7a4:	48 c1 e0 02          	shl    rax,0x2
  69d7a8:	0f b6 44 08 0c       	movzx  eax,BYTE PTR [rax+rcx*1+0xc]
  69d7ad:	83 f0 01             	xor    eax,0x1
  69d7b0:	84 c0                	test   al,al
  69d7b2:	0f 84 43 01 00 00    	je     69d8fb
  69d7b8:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  69d7bb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  69d7bf:	8b 48 50             	mov    ecx,DWORD PTR [rax+0x50]
  69d7c2:	48 8b 5d 10          	mov    rbx,QWORD PTR [rbp+0x10]
  69d7c6:	48 63 d2             	movsxd rdx,edx
  69d7c9:	48 89 d0             	mov    rax,rdx
  69d7cc:	48 01 c0             	add    rax,rax
  69d7cf:	48 01 d0             	add    rax,rdx
  69d7d2:	48 c1 e0 02          	shl    rax,0x2
  69d7d6:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d7da:	48 83 c0 04          	add    rax,0x4
  69d7de:	89 08                	mov    DWORD PTR [rax],ecx
  69d7e0:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  69d7e3:	f3 0f 2a 8d f4 fe ff 	cvtsi2ss xmm1,DWORD PTR [rbp-0x10c]
  69d7ea:	ff 
  69d7eb:	8b 85 00 ff ff ff    	mov    eax,DWORD PTR [rbp-0x100]
  69d7f1:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  69d7f5:	48 63 d0             	movsxd rdx,eax
  69d7f8:	48 89 d0             	mov    rax,rdx
  69d7fb:	48 c1 e0 02          	shl    rax,0x2
  69d7ff:	48 01 d0             	add    rax,rdx
  69d802:	48 01 c0             	add    rax,rax
  69d805:	48 01 d0             	add    rax,rdx
  69d808:	48 c1 e0 05          	shl    rax,0x5
  69d80c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d810:	48 05 e4 00 00 00    	add    rax,0xe4
  69d816:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d819:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  69d81d:	f3 0f 5e 85 68 ff ff 	divss  xmm0,DWORD PTR [rbp-0x98]
  69d824:	ff 
  69d825:	f3 0f 58 c1          	addss  xmm0,xmm1
  69d829:	f3 0f 2c c8          	cvttss2si ecx,xmm0
  69d82d:	48 8b 5d 10          	mov    rbx,QWORD PTR [rbp+0x10]
  69d831:	48 63 d6             	movsxd rdx,esi
  69d834:	48 89 d0             	mov    rax,rdx
  69d837:	48 01 c0             	add    rax,rax
  69d83a:	48 01 d0             	add    rax,rdx
  69d83d:	48 c1 e0 02          	shl    rax,0x2
  69d841:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  69d845:	48 83 c0 08          	add    rax,0x8
  69d849:	89 08                	mov    DWORD PTR [rax],ecx
  69d84b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d84e:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d852:	48 63 d0             	movsxd rdx,eax
  69d855:	48 89 d0             	mov    rax,rdx
  69d858:	48 01 c0             	add    rax,rax
  69d85b:	48 01 d0             	add    rax,rdx
  69d85e:	48 c1 e0 02          	shl    rax,0x2
  69d862:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69d866:	48 83 c0 08          	add    rax,0x8
  69d86a:	8b 00                	mov    eax,DWORD PTR [rax]
  69d86c:	3b 85 f4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x10c]
  69d872:	75 2d                	jne    69d8a1
  69d874:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d877:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  69d87a:	7d 25                	jge    69d8a1
  69d87c:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69d87f:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d883:	48 63 d0             	movsxd rdx,eax
  69d886:	48 89 d0             	mov    rax,rdx
  69d889:	48 01 c0             	add    rax,rax
  69d88c:	48 01 d0             	add    rax,rdx
  69d88f:	48 c1 e0 02          	shl    rax,0x2
  69d893:	c6 44 08 0c 00       	mov    BYTE PTR [rax+rcx*1+0xc],0x0
  69d898:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d89b:	83 e8 01             	sub    eax,0x1
  69d89e:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  69d8a1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d8a4:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d8a8:	48 63 d0             	movsxd rdx,eax
  69d8ab:	48 89 d0             	mov    rax,rdx
  69d8ae:	48 01 c0             	add    rax,rax
  69d8b1:	48 01 d0             	add    rax,rdx
  69d8b4:	48 c1 e0 02          	shl    rax,0x2
  69d8b8:	c6 44 08 0d 00       	mov    BYTE PTR [rax+rcx*1+0xd],0x0
  69d8bd:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d8c0:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d8c4:	48 63 d0             	movsxd rdx,eax
  69d8c7:	48 89 d0             	mov    rax,rdx
  69d8ca:	48 01 c0             	add    rax,rax
  69d8cd:	48 01 d0             	add    rax,rdx
  69d8d0:	48 c1 e0 02          	shl    rax,0x2
  69d8d4:	c6 44 08 0e 00       	mov    BYTE PTR [rax+rcx*1+0xe],0x0
  69d8d9:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d8dc:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69d8e0:	48 63 d0             	movsxd rdx,eax
  69d8e3:	48 89 d0             	mov    rax,rdx
  69d8e6:	48 01 c0             	add    rax,rax
  69d8e9:	48 01 d0             	add    rax,rdx
  69d8ec:	48 c1 e0 02          	shl    rax,0x2
  69d8f0:	c6 44 08 0c 01       	mov    BYTE PTR [rax+rcx*1+0xc],0x1
  69d8f5:	90                   	nop
  69d8f6:	e9 b9 01 00 00       	jmp    69dab4
  69d8fb:	83 6d ec 01          	sub    DWORD PTR [rbp-0x14],0x1
  69d8ff:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  69d902:	f7 d0                	not    eax
  69d904:	c1 e8 1f             	shr    eax,0x1f
  69d907:	84 c0                	test   al,al
  69d909:	0f 85 82 fe ff ff    	jne    69d791
  69d90f:	e9 a0 01 00 00       	jmp    69dab4
  69d914:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  69d91a:	89 85 20 ff ff ff    	mov    DWORD PTR [rbp-0xe0],eax
  69d920:	8b 85 f8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x108]
  69d926:	89 85 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],eax
  69d92c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d930:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69d933:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69d93a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d93d:	39 c2                	cmp    edx,eax
  69d93f:	74 31                	je     69d972
  69d941:	48 8b b5 50 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb0]
  69d948:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  69d94e:	48 8d 95 1c ff ff ff 	lea    rdx,[rbp-0xe4]
  69d955:	48 8d 9d 20 ff ff ff 	lea    rbx,[rbp-0xe0]
  69d95c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d960:	49 89 f0             	mov    r8,rsi
  69d963:	48 89 de             	mov    rsi,rbx
  69d966:	48 89 c7             	mov    rdi,rax
  69d969:	e8 b4 e8 ff ff       	call   69c222
  69d96e:	85 c0                	test   eax,eax
  69d970:	74 07                	je     69d979
  69d972:	b8 01 00 00 00       	mov    eax,0x1
  69d977:	eb 05                	jmp    69d97e
  69d979:	b8 00 00 00 00       	mov    eax,0x0
  69d97e:	84 c0                	test   al,al
  69d980:	0f 84 2a 01 00 00    	je     69dab0
  69d986:	8b b5 1c ff ff ff    	mov    esi,DWORD PTR [rbp-0xe4]
  69d98c:	8b 8d 20 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe0]
  69d992:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69d998:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69d99e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d9a2:	41 b9 00 00 00 00    	mov    r9d,0x0
  69d9a8:	41 89 f0             	mov    r8d,esi
  69d9ab:	89 de                	mov    esi,ebx
  69d9ad:	48 89 c7             	mov    rdi,rax
  69d9b0:	e8 4f 4e 00 00       	call   6a2804
  69d9b5:	e9 fa 00 00 00       	jmp    69dab4
  69d9ba:	8b 85 fc fe ff ff    	mov    eax,DWORD PTR [rbp-0x104]
  69d9c0:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  69d9c6:	8b 85 f8 fe ff ff    	mov    eax,DWORD PTR [rbp-0x108]
  69d9cc:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  69d9d2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69d9d6:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69d9d9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69d9e0:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  69d9e3:	39 c2                	cmp    edx,eax
  69d9e5:	74 31                	je     69da18
  69d9e7:	48 8b b5 50 ff ff ff 	mov    rsi,QWORD PTR [rbp-0xb0]
  69d9ee:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  69d9f4:	48 8d 95 14 ff ff ff 	lea    rdx,[rbp-0xec]
  69d9fb:	48 8d 9d 18 ff ff ff 	lea    rbx,[rbp-0xe8]
  69da02:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69da06:	49 89 f0             	mov    r8,rsi
  69da09:	48 89 de             	mov    rsi,rbx
  69da0c:	48 89 c7             	mov    rdi,rax
  69da0f:	e8 0e e8 ff ff       	call   69c222
  69da14:	85 c0                	test   eax,eax
  69da16:	74 07                	je     69da1f
  69da18:	b8 01 00 00 00       	mov    eax,0x1
  69da1d:	eb 05                	jmp    69da24
  69da1f:	b8 00 00 00 00       	mov    eax,0x0
  69da24:	84 c0                	test   al,al
  69da26:	0f 84 87 00 00 00    	je     69dab3
  69da2c:	8b b5 14 ff ff ff    	mov    esi,DWORD PTR [rbp-0xec]
  69da32:	8b 8d 18 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe8]
  69da38:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69da3e:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69da44:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  69da48:	41 b9 00 00 00 00    	mov    r9d,0x0
  69da4e:	41 89 f0             	mov    r8d,esi
  69da51:	89 de                	mov    esi,ebx
  69da53:	48 89 c7             	mov    rdi,rax
  69da56:	e8 a9 4d 00 00       	call   6a2804
  69da5b:	eb 57                	jmp    69dab4
  69da5d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69da60:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69da64:	48 63 d0             	movsxd rdx,eax
  69da67:	48 89 d0             	mov    rax,rdx
  69da6a:	48 01 c0             	add    rax,rax
  69da6d:	48 01 d0             	add    rax,rdx
  69da70:	48 c1 e0 02          	shl    rax,0x2
  69da74:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  69da78:	48 83 c0 08          	add    rax,0x8
  69da7c:	8b 00                	mov    eax,DWORD PTR [rax]
  69da7e:	3b 85 f4 fe ff ff    	cmp    eax,DWORD PTR [rbp-0x10c]
  69da84:	7d 2e                	jge    69dab4
  69da86:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  69da89:	48 8b 4d 10          	mov    rcx,QWORD PTR [rbp+0x10]
  69da8d:	48 63 d0             	movsxd rdx,eax
  69da90:	48 89 d0             	mov    rax,rdx
  69da93:	48 01 c0             	add    rax,rax
  69da96:	48 01 d0             	add    rax,rdx
  69da99:	48 c1 e0 02          	shl    rax,0x2
  69da9d:	c6 44 08 0c 00       	mov    BYTE PTR [rax+rcx*1+0xc],0x0
  69daa2:	eb 10                	jmp    69dab4
  69daa4:	90                   	nop
  69daa5:	eb 0d                	jmp    69dab4
  69daa7:	90                   	nop
  69daa8:	eb 0a                	jmp    69dab4
  69daaa:	90                   	nop
  69daab:	eb 07                	jmp    69dab4
  69daad:	90                   	nop
  69daae:	eb 04                	jmp    69dab4
  69dab0:	90                   	nop
  69dab1:	eb 01                	jmp    69dab4
  69dab3:	90                   	nop
  69dab4:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  69dab8:	83 7d bc 09          	cmp    DWORD PTR [rbp-0x44],0x9
  69dabc:	0f 9e c0             	setle  al
  69dabf:	84 c0                	test   al,al
  69dac1:	0f 85 e0 f3 ff ff    	jne    69cea7
  69dac7:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69dace:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  69dad1:	83 f8 14             	cmp    eax,0x14
  69dad4:	74 07                	je     69dadd
  69dad6:	83 f8 17             	cmp    eax,0x17
  69dad9:	74 39                	je     69db14
  69dadb:	eb 63                	jmp    69db40
  69dadd:	8b bd f4 fe ff ff    	mov    edi,DWORD PTR [rbp-0x10c]
  69dae3:	8b b5 f8 fe ff ff    	mov    esi,DWORD PTR [rbp-0x108]
  69dae9:	8b 8d fc fe ff ff    	mov    ecx,DWORD PTR [rbp-0x104]
  69daef:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69daf5:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69dafb:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69db02:	41 89 f9             	mov    r9d,edi
  69db05:	41 89 f0             	mov    r8d,esi
  69db08:	89 de                	mov    esi,ebx
  69db0a:	48 89 c7             	mov    rdi,rax
  69db0d:	e8 bc be 00 00       	call   6a99ce
  69db12:	eb 2c                	jmp    69db40
  69db14:	8b b5 f8 fe ff ff    	mov    esi,DWORD PTR [rbp-0x108]
  69db1a:	8b 8d fc fe ff ff    	mov    ecx,DWORD PTR [rbp-0x104]
  69db20:	8b 95 00 ff ff ff    	mov    edx,DWORD PTR [rbp-0x100]
  69db26:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  69db2c:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69db33:	41 89 f0             	mov    r8d,esi
  69db36:	89 de                	mov    esi,ebx
  69db38:	48 89 c7             	mov    rdi,rax
  69db3b:	e8 e6 c5 00 00       	call   6aa126
  69db40:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69db47:	48 89 c7             	mov    rdi,rax
  69db4a:	e8 87 41 f0 ff       	call   5a1cd6
  69db4f:	83 f8 07             	cmp    eax,0x7
  69db52:	0f 94 c0             	sete   al
  69db55:	84 c0                	test   al,al
  69db57:	74 42                	je     69db9b
  69db59:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69db60:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69db63:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69db6a:	f3 0f 10 85 68 ff ff 	movss  xmm0,DWORD PTR [rbp-0x98]
  69db71:	ff 
  69db72:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  69db78:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  69db7e:	41 b9 04 00 00 00    	mov    r9d,0x4
  69db84:	41 89 d8             	mov    r8d,ebx
  69db87:	48 89 c6             	mov    rsi,rax
  69db8a:	48 8b 05 8f fd 7e 01 	mov    rax,QWORD PTR [rip+0x17efd8f]        # 1e8d920
  69db91:	48 89 c7             	mov    rdi,rax
  69db94:	e8 b1 36 02 00       	call   6c124a
  69db99:	eb 46                	jmp    69dbe1
  69db9b:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  69dba2:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  69dba5:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  69dbac:	f3 0f 10 85 6c ff ff 	movss  xmm0,DWORD PTR [rbp-0x94]
  69dbb3:	ff 
  69dbb4:	8b 9d f4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x10c]
  69dbba:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  69dbc0:	41 b9 04 00 00 00    	mov    r9d,0x4
  69dbc6:	41 89 d8             	mov    r8d,ebx
  69dbc9:	48 89 c6             	mov    rsi,rax
  69dbcc:	48 8b 05 4d fd 7e 01 	mov    rax,QWORD PTR [rip+0x17efd4d]        # 1e8d920
  69dbd3:	48 89 c7             	mov    rdi,rax
  69dbd6:	e8 6f 36 02 00       	call   6c124a
  69dbdb:	eb 04                	jmp    69dbe1
  69dbdd:	90                   	nop
  69dbde:	eb 01                	jmp    69dbe1
  69dbe0:	90                   	nop
  69dbe1:	48 81 c4 28 01 00 00 	add    rsp,0x128
  69dbe8:	5b                   	pop    rbx
  69dbe9:	c9                   	leave
  69dbea:	c3                   	ret
