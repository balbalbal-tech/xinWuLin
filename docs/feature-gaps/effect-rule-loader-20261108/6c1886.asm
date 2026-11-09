Static verified ELF disassembly; nearest-symbol annotations removed.

  6c1886:	55                   	push   rbp
  6c1887:	48 89 e5             	mov    rbp,rsp
  6c188a:	41 57                	push   r15
  6c188c:	41 56                	push   r14
  6c188e:	41 55                	push   r13
  6c1890:	41 54                	push   r12
  6c1892:	53                   	push   rbx
  6c1893:	48 81 ec 18 01 00 00 	sub    rsp,0x118
  6c189a:	48 89 bd d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdi
  6c18a1:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c18a8:	48 89 c7             	mov    rdi,rax
  6c18ab:	e8 4e 92 df ff       	call   4baafe
  6c18b0:	ba 00 00 00 00       	mov    edx,0x0
  6c18b5:	be 00 00 00 00       	mov    esi,0x0
  6c18ba:	48 8d 3d 1f 08 d0 00 	lea    rdi,[rip+0xd0081f]        # 13c20e0
  6c18c1:	e8 0e 88 89 00       	call   f5a0d4
  6c18c6:	48 89 c2             	mov    rdx,rax
  6c18c9:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c18d0:	48 89 d6             	mov    rsi,rdx
  6c18d3:	48 89 c7             	mov    rdi,rax
  6c18d6:	e8 f3 91 df ff       	call   4baace
  6c18db:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c18e2:	48 89 c7             	mov    rdi,rax
  6c18e5:	e8 44 92 df ff       	call   4bab2e
  6c18ea:	83 f0 01             	xor    eax,0x1
  6c18ed:	84 c0                	test   al,al
  6c18ef:	74 27                	je     6c1918
  6c18f1:	48 8d 15 e8 07 d0 00 	lea    rdx,[rip+0xd007e8]        # 13c20e0
  6c18f8:	48 8d 35 09 08 d0 00 	lea    rsi,[rip+0xd00809]        # 13c2108
  6c18ff:	bf 03 00 00 00       	mov    edi,0x3
  6c1904:	b8 00 00 00 00       	mov    eax,0x0
  6c1909:	e8 8e e9 89 00       	call   f6029c
  6c190e:	bb 00 00 00 00       	mov    ebx,0x0
  6c1913:	e9 4e 0e 00 00       	jmp    6c2766
  6c1918:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  6c191f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1926:	48 05 e8 02 00 00    	add    rax,0x2e8
  6c192c:	48 89 c7             	mov    rdi,rax
  6c192f:	e8 f2 20 e3 ff       	call   4f3a26
  6c1934:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c193b:	48 89 c7             	mov    rdi,rax
  6c193e:	e8 03 92 df ff       	call   4bab46
  6c1943:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c1946:	48 83 c2 28          	add    rdx,0x28
  6c194a:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6c194d:	48 89 c7             	mov    rdi,rax
  6c1950:	ff d2                	call   rdx
  6c1952:	8d 50 ff             	lea    edx,[rax-0x1]
  6c1955:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c195c:	89 90 18 03 00 00    	mov    DWORD PTR [rax+0x318],edx
  6c1962:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1969:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c196f:	48 98                	cdqe
  6c1971:	48 c1 e0 02          	shl    rax,0x2
  6c1975:	48 89 c7             	mov    rdi,rax
  6c1978:	e8 83 36 c9 00       	call   1355000
  6c197d:	48 89 c2             	mov    rdx,rax
  6c1980:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1987:	48 89 90 20 03 00 00 	mov    QWORD PTR [rax+0x320],rdx
  6c198e:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1995:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c199b:	48 98                	cdqe
  6c199d:	48 c1 e0 02          	shl    rax,0x2
  6c19a1:	48 89 c7             	mov    rdi,rax
  6c19a4:	e8 57 36 c9 00       	call   1355000
  6c19a9:	48 89 c2             	mov    rdx,rax
  6c19ac:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c19b3:	48 89 90 28 03 00 00 	mov    QWORD PTR [rax+0x328],rdx
  6c19ba:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c19c1:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c19c7:	48 63 d8             	movsxd rbx,eax
  6c19ca:	48 89 d8             	mov    rax,rbx
  6c19cd:	48 c1 e0 04          	shl    rax,0x4
  6c19d1:	48 29 d8             	sub    rax,rbx
  6c19d4:	48 83 c0 01          	add    rax,0x1
  6c19d8:	48 c1 e0 03          	shl    rax,0x3
  6c19dc:	48 89 c7             	mov    rdi,rax
  6c19df:	e8 1c 36 c9 00       	call   1355000
  6c19e4:	49 89 c4             	mov    r12,rax
  6c19e7:	4c 89 e0             	mov    rax,r12
  6c19ea:	48 89 18             	mov    QWORD PTR [rax],rbx
  6c19ed:	4c 89 e0             	mov    rax,r12
  6c19f0:	4c 8d 68 08          	lea    r13,[rax+0x8]
  6c19f4:	4d 89 ef             	mov    r15,r13
  6c19f7:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6c19fb:	49 89 c6             	mov    r14,rax
  6c19fe:	eb 10                	jmp    6c1a10
  6c1a00:	4c 89 ff             	mov    rdi,r15
  6c1a03:	e8 26 8e 00 00       	call   6ca82e
  6c1a08:	49 83 c7 78          	add    r15,0x78
  6c1a0c:	49 83 ee 01          	sub    r14,0x1
  6c1a10:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  6c1a14:	0f 95 c0             	setne  al
  6c1a17:	84 c0                	test   al,al
  6c1a19:	75 e5                	jne    6c1a00
  6c1a1b:	eb 64                	jmp    6c1a81
  6c1a1d:	41 89 d7             	mov    r15d,edx
  6c1a20:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  6c1a27:	4d 85 ed             	test   r13,r13
  6c1a2a:	74 33                	je     6c1a5f
  6c1a2c:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6c1a30:	4c 29 f0             	sub    rax,r14
  6c1a33:	48 c1 e0 03          	shl    rax,0x3
  6c1a37:	48 89 c2             	mov    rdx,rax
  6c1a3a:	48 c1 e2 04          	shl    rdx,0x4
  6c1a3e:	48 89 d1             	mov    rcx,rdx
  6c1a41:	48 29 c1             	sub    rcx,rax
  6c1a44:	48 89 c8             	mov    rax,rcx
  6c1a47:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  6c1a4c:	4c 39 eb             	cmp    rbx,r13
  6c1a4f:	74 0e                	je     6c1a5f
  6c1a51:	48 83 eb 78          	sub    rbx,0x78
  6c1a55:	48 89 df             	mov    rdi,rbx
  6c1a58:	e8 73 8d 00 00       	call   6ca7d0
  6c1a5d:	eb ed                	jmp    6c1a4c
  6c1a5f:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  6c1a66:	49 63 d7             	movsxd rdx,r15d
  6c1a69:	89 d3                	mov    ebx,edx
  6c1a6b:	49 89 c5             	mov    r13,rax
  6c1a6e:	4c 89 e7             	mov    rdi,r12
  6c1a71:	e8 4a 29 c9 00       	call   13543c0
  6c1a76:	4c 89 e8             	mov    rax,r13
  6c1a79:	48 63 d3             	movsxd rdx,ebx
  6c1a7c:	e9 c3 0c 00 00       	jmp    6c2744
  6c1a81:	4c 89 e0             	mov    rax,r12
  6c1a84:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6c1a88:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1a8f:	48 89 90 30 03 00 00 	mov    QWORD PTR [rax+0x330],rdx
  6c1a96:	c7 45 b8 02 00 00 00 	mov    DWORD PTR [rbp-0x48],0x2
  6c1a9d:	e9 7d 0c 00 00       	jmp    6c271f
  6c1aa2:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6c1aa5:	83 e8 02             	sub    eax,0x2
  6c1aa8:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  6c1aab:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1ab2:	48 8b 80 20 03 00 00 	mov    rax,QWORD PTR [rax+0x320]
  6c1ab9:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6c1abc:	48 63 d2             	movsxd rdx,edx
  6c1abf:	48 c1 e2 02          	shl    rdx,0x2
  6c1ac3:	48 01 d0             	add    rax,rdx
  6c1ac6:	ba 04 00 00 00       	mov    edx,0x4
  6c1acb:	be 00 00 00 00       	mov    esi,0x0
  6c1ad0:	48 89 c7             	mov    rdi,rax
  6c1ad3:	e8 90 97 d8 ff       	call   44b268
  6c1ad8:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1adf:	48 8b 80 28 03 00 00 	mov    rax,QWORD PTR [rax+0x328]
  6c1ae6:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6c1ae9:	48 63 d2             	movsxd rdx,edx
  6c1aec:	48 c1 e2 02          	shl    rdx,0x2
  6c1af0:	48 01 d0             	add    rax,rdx
  6c1af3:	ba 04 00 00 00       	mov    edx,0x4
  6c1af8:	be 00 00 00 00       	mov    esi,0x0
  6c1afd:	48 89 c7             	mov    rdi,rax
  6c1b00:	e8 63 97 d8 ff       	call   44b268
  6c1b05:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1b0c:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1b13:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1b16:	48 98                	cdqe
  6c1b18:	48 c1 e0 03          	shl    rax,0x3
  6c1b1c:	48 89 c1             	mov    rcx,rax
  6c1b1f:	48 c1 e1 04          	shl    rcx,0x4
  6c1b23:	48 89 cb             	mov    rbx,rcx
  6c1b26:	48 29 c3             	sub    rbx,rax
  6c1b29:	48 89 d8             	mov    rax,rbx
  6c1b2c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1b30:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6c1b36:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1b3d:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1b44:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1b47:	48 98                	cdqe
  6c1b49:	48 c1 e0 03          	shl    rax,0x3
  6c1b4d:	48 89 c1             	mov    rcx,rax
  6c1b50:	48 c1 e1 04          	shl    rcx,0x4
  6c1b54:	48 89 ce             	mov    rsi,rcx
  6c1b57:	48 29 c6             	sub    rsi,rax
  6c1b5a:	48 89 f0             	mov    rax,rsi
  6c1b5d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1b61:	c7 40 04 00 00 00 00 	mov    DWORD PTR [rax+0x4],0x0
  6c1b68:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1b6f:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1b76:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1b79:	48 98                	cdqe
  6c1b7b:	48 c1 e0 03          	shl    rax,0x3
  6c1b7f:	48 89 c1             	mov    rcx,rax
  6c1b82:	48 c1 e1 04          	shl    rcx,0x4
  6c1b86:	48 89 cf             	mov    rdi,rcx
  6c1b89:	48 29 c7             	sub    rdi,rax
  6c1b8c:	48 89 f8             	mov    rax,rdi
  6c1b8f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1b93:	48 83 c0 08          	add    rax,0x8
  6c1b97:	ba 14 00 00 00       	mov    edx,0x14
  6c1b9c:	be 00 00 00 00       	mov    esi,0x0
  6c1ba1:	48 89 c7             	mov    rdi,rax
  6c1ba4:	e8 bf 96 d8 ff       	call   44b268
  6c1ba9:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1bb0:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1bb7:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1bba:	48 98                	cdqe
  6c1bbc:	48 c1 e0 03          	shl    rax,0x3
  6c1bc0:	48 89 c1             	mov    rcx,rax
  6c1bc3:	48 c1 e1 04          	shl    rcx,0x4
  6c1bc7:	49 89 c8             	mov    r8,rcx
  6c1bca:	49 29 c0             	sub    r8,rax
  6c1bcd:	4c 89 c0             	mov    rax,r8
  6c1bd0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1bd4:	48 83 c0 1c          	add    rax,0x1c
  6c1bd8:	ba 14 00 00 00       	mov    edx,0x14
  6c1bdd:	be 00 00 00 00       	mov    esi,0x0
  6c1be2:	48 89 c7             	mov    rdi,rax
  6c1be5:	e8 7e 96 d8 ff       	call   44b268
  6c1bea:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1bf1:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1bf8:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1bfb:	48 98                	cdqe
  6c1bfd:	48 c1 e0 03          	shl    rax,0x3
  6c1c01:	48 89 c1             	mov    rcx,rax
  6c1c04:	48 c1 e1 04          	shl    rcx,0x4
  6c1c08:	48 89 cb             	mov    rbx,rcx
  6c1c0b:	48 29 c3             	sub    rbx,rax
  6c1c0e:	48 89 d8             	mov    rax,rbx
  6c1c11:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1c15:	48 83 c0 30          	add    rax,0x30
  6c1c19:	ba 14 00 00 00       	mov    edx,0x14
  6c1c1e:	be 00 00 00 00       	mov    esi,0x0
  6c1c23:	48 89 c7             	mov    rdi,rax
  6c1c26:	e8 3d 96 d8 ff       	call   44b268
  6c1c2b:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1c32:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1c39:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1c3c:	48 98                	cdqe
  6c1c3e:	48 c1 e0 03          	shl    rax,0x3
  6c1c42:	48 89 c1             	mov    rcx,rax
  6c1c45:	48 c1 e1 04          	shl    rcx,0x4
  6c1c49:	48 89 ce             	mov    rsi,rcx
  6c1c4c:	48 29 c6             	sub    rsi,rax
  6c1c4f:	48 89 f0             	mov    rax,rsi
  6c1c52:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1c56:	48 83 c0 48          	add    rax,0x48
  6c1c5a:	48 89 c7             	mov    rdi,rax
  6c1c5d:	e8 d2 33 e3 ff       	call   4f5034
  6c1c62:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1c69:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1c70:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1c73:	48 98                	cdqe
  6c1c75:	48 c1 e0 03          	shl    rax,0x3
  6c1c79:	48 89 c1             	mov    rcx,rax
  6c1c7c:	48 c1 e1 04          	shl    rcx,0x4
  6c1c80:	48 89 cf             	mov    rdi,rcx
  6c1c83:	48 29 c7             	sub    rdi,rax
  6c1c86:	48 89 f8             	mov    rax,rdi
  6c1c89:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1c8d:	48 83 c0 60          	add    rax,0x60
  6c1c91:	48 89 c7             	mov    rdi,rax
  6c1c94:	e8 9b 33 e3 ff       	call   4f5034
  6c1c99:	48 c7 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],0x0
  6c1ca0:	00 00 00 00 
  6c1ca4:	48 c7 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],0x0
  6c1cab:	00 00 00 00 
  6c1caf:	48 c7 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],0x0
  6c1cb6:	00 00 00 00 
  6c1cba:	48 c7 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],0x0
  6c1cc1:	00 00 00 00 
  6c1cc5:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  6c1ccc:	eb 01                	jmp    6c1ccf
  6c1cce:	90                   	nop
  6c1ccf:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  6c1cd3:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c1cd6:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c1cdd:	48 8d 35 45 04 d0 00 	lea    rsi,[rip+0xd00445]        # 13c2129
  6c1ce4:	48 89 c7             	mov    rdi,rax
  6c1ce7:	b8 00 00 00 00       	mov    eax,0x0
  6c1cec:	e8 c7 a2 d8 ff       	call   44bfb8
  6c1cf1:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  6c1cf8:	00 00 00 
  6c1cfb:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c1d02:	48 89 c7             	mov    rdi,rax
  6c1d05:	e8 3c 8e df ff       	call   4bab46
  6c1d0a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c1d0d:	48 83 c2 48          	add    rdx,0x48
  6c1d11:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c1d14:	48 8d 8d 5c ff ff ff 	lea    rcx,[rbp-0xa4]
  6c1d1b:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c1d22:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c1d25:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c1d2b:	49 89 c8             	mov    r8,rcx
  6c1d2e:	b9 00 00 00 00       	mov    ecx,0x0
  6c1d33:	48 89 c7             	mov    rdi,rax
  6c1d36:	ff d3                	call   rbx
  6c1d38:	85 c0                	test   eax,eax
  6c1d3a:	0f 94 c0             	sete   al
  6c1d3d:	84 c0                	test   al,al
  6c1d3f:	0f 85 c9 02 00 00    	jne    6c200e
  6c1d45:	8b 95 5c ff ff ff    	mov    edx,DWORD PTR [rbp-0xa4]
  6c1d4b:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1d52:	89 d6                	mov    esi,edx
  6c1d54:	48 89 c7             	mov    rdi,rax
  6c1d57:	e8 b2 56 f1 ff       	call   5d740e
  6c1d5c:	85 c0                	test   eax,eax
  6c1d5e:	0f 94 c0             	sete   al
  6c1d61:	84 c0                	test   al,al
  6c1d63:	74 05                	je     6c1d6a
  6c1d65:	e9 9f 02 00 00       	jmp    6c2009
  6c1d6a:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c1d6d:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c1d74:	48 8d 35 c2 03 d0 00 	lea    rsi,[rip+0xd003c2]        # 13c213d
  6c1d7b:	48 89 c7             	mov    rdi,rax
  6c1d7e:	b8 00 00 00 00       	mov    eax,0x0
  6c1d83:	e8 30 a2 d8 ff       	call   44bfb8
  6c1d88:	c7 85 58 ff ff ff 00 	mov    DWORD PTR [rbp-0xa8],0x0
  6c1d8f:	00 00 00 
  6c1d92:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c1d99:	48 89 c7             	mov    rdi,rax
  6c1d9c:	e8 a5 8d df ff       	call   4bab46
  6c1da1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c1da4:	48 83 c2 48          	add    rdx,0x48
  6c1da8:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c1dab:	48 8d 8d 58 ff ff ff 	lea    rcx,[rbp-0xa8]
  6c1db2:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c1db9:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c1dbc:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c1dc2:	49 89 c8             	mov    r8,rcx
  6c1dc5:	b9 00 00 00 00       	mov    ecx,0x0
  6c1dca:	48 89 c7             	mov    rdi,rax
  6c1dcd:	ff d3                	call   rbx
  6c1dcf:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6c1dd5:	85 c0                	test   eax,eax
  6c1dd7:	7e 26                	jle    6c1dff
  6c1dd9:	8b 8d 5c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xa4]
  6c1ddf:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1de6:	ba 01 00 00 00       	mov    edx,0x1
  6c1deb:	89 ce                	mov    esi,ecx
  6c1ded:	48 89 c7             	mov    rdi,rax
  6c1df0:	e8 c3 53 f1 ff       	call   5d71b8
  6c1df5:	8b 95 58 ff ff ff    	mov    edx,DWORD PTR [rbp-0xa8]
  6c1dfb:	39 d0                	cmp    eax,edx
  6c1dfd:	7d 07                	jge    6c1e06
  6c1dff:	b8 01 00 00 00       	mov    eax,0x1
  6c1e04:	eb 05                	jmp    6c1e0b
  6c1e06:	b8 00 00 00 00       	mov    eax,0x0
  6c1e0b:	84 c0                	test   al,al
  6c1e0d:	74 05                	je     6c1e14
  6c1e0f:	e9 f5 01 00 00       	jmp    6c2009
  6c1e14:	8b 85 5c ff ff ff    	mov    eax,DWORD PTR [rbp-0xa4]
  6c1e1a:	89 c2                	mov    edx,eax
  6c1e1c:	c1 e2 10             	shl    edx,0x10
  6c1e1f:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  6c1e25:	8d 04 02             	lea    eax,[rdx+rax*1]
  6c1e28:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  6c1e2e:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1e35:	48 05 e8 02 00 00    	add    rax,0x2e8
  6c1e3b:	48 89 c7             	mov    rdi,rax
  6c1e3e:	e8 3b 1a e3 ff       	call   4f387e
  6c1e43:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  6c1e4a:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1e51:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c1e58:	48 8d 85 54 ff ff ff 	lea    rax,[rbp-0xac]
  6c1e5f:	48 89 c6             	mov    rsi,rax
  6c1e62:	48 89 d7             	mov    rdi,rdx
  6c1e65:	e8 ee 19 e3 ff       	call   4f3858
  6c1e6a:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  6c1e6e:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  6c1e75:	48 8d 45 80          	lea    rax,[rbp-0x80]
  6c1e79:	48 89 d6             	mov    rsi,rdx
  6c1e7c:	48 89 c7             	mov    rdi,rax
  6c1e7f:	e8 80 1b e3 ff       	call   4f3a04
  6c1e84:	84 c0                	test   al,al
  6c1e86:	74 31                	je     6c1eb9
  6c1e88:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6c1e8b:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6c1e8e:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1e95:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c1e9c:	48 8d 85 54 ff ff ff 	lea    rax,[rbp-0xac]
  6c1ea3:	48 89 c6             	mov    rsi,rax
  6c1ea6:	48 89 d7             	mov    rdi,rdx
  6c1ea9:	e8 c2 18 e3 ff       	call   4f3770
  6c1eae:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6c1eb1:	89 10                	mov    DWORD PTR [rax],edx
  6c1eb3:	83 45 b4 01          	add    DWORD PTR [rbp-0x4c],0x1
  6c1eb7:	eb 25                	jmp    6c1ede
  6c1eb9:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1ec0:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c1ec7:	48 8d 85 54 ff ff ff 	lea    rax,[rbp-0xac]
  6c1ece:	48 89 c6             	mov    rsi,rax
  6c1ed1:	48 89 d7             	mov    rdi,rdx
  6c1ed4:	e8 97 18 e3 ff       	call   4f3770
  6c1ed9:	8b 00                	mov    eax,DWORD PTR [rax]
  6c1edb:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6c1ede:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1ee5:	48 8b 80 20 03 00 00 	mov    rax,QWORD PTR [rax+0x320]
  6c1eec:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6c1eef:	48 63 d2             	movsxd rdx,edx
  6c1ef2:	48 c1 e2 02          	shl    rdx,0x2
  6c1ef6:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6c1efa:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6c1efd:	8d 50 07             	lea    edx,[rax+0x7]
  6c1f00:	85 c0                	test   eax,eax
  6c1f02:	0f 48 c2             	cmovs  eax,edx
  6c1f05:	c1 f8 03             	sar    eax,0x3
  6c1f08:	89 c6                	mov    esi,eax
  6c1f0a:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  6c1f11:	48 8b 92 20 03 00 00 	mov    rdx,QWORD PTR [rdx+0x320]
  6c1f18:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  6c1f1b:	48 63 c9             	movsxd rcx,ecx
  6c1f1e:	48 c1 e1 02          	shl    rcx,0x2
  6c1f22:	48 01 ca             	add    rdx,rcx
  6c1f25:	48 98                	cdqe
  6c1f27:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6c1f2b:	89 c7                	mov    edi,eax
  6c1f2d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6c1f30:	89 c2                	mov    edx,eax
  6c1f32:	c1 fa 1f             	sar    edx,0x1f
  6c1f35:	c1 ea 1d             	shr    edx,0x1d
  6c1f38:	01 d0                	add    eax,edx
  6c1f3a:	83 e0 07             	and    eax,0x7
  6c1f3d:	29 d0                	sub    eax,edx
  6c1f3f:	ba 01 00 00 00       	mov    edx,0x1
  6c1f44:	41 89 d0             	mov    r8d,edx
  6c1f47:	89 c1                	mov    ecx,eax
  6c1f49:	41 d3 e0             	shl    r8d,cl
  6c1f4c:	44 89 c0             	mov    eax,r8d
  6c1f4f:	09 f8                	or     eax,edi
  6c1f51:	89 c2                	mov    edx,eax
  6c1f53:	48 63 c6             	movsxd rax,esi
  6c1f56:	88 14 03             	mov    BYTE PTR [rbx+rax*1],dl
  6c1f59:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c1f5c:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c1f63:	48 8d 35 ea 01 d0 00 	lea    rsi,[rip+0xd001ea]        # 13c2154
  6c1f6a:	48 89 c7             	mov    rdi,rax
  6c1f6d:	b8 00 00 00 00       	mov    eax,0x0
  6c1f72:	e8 41 a0 d8 ff       	call   44bfb8
  6c1f77:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c1f7e:	48 89 c7             	mov    rdi,rax
  6c1f81:	e8 c0 8b df ff       	call   4bab46
  6c1f86:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c1f89:	48 83 c2 48          	add    rdx,0x48
  6c1f8d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c1f90:	48 8d 8d 50 ff ff ff 	lea    rcx,[rbp-0xb0]
  6c1f97:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c1f9e:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c1fa1:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c1fa7:	49 89 c8             	mov    r8,rcx
  6c1faa:	b9 00 00 00 00       	mov    ecx,0x0
  6c1faf:	48 89 c7             	mov    rdi,rax
  6c1fb2:	ff d3                	call   rbx
  6c1fb4:	8b 85 50 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb0]
  6c1fba:	83 f8 01             	cmp    eax,0x1
  6c1fbd:	0f 85 0b fd ff ff    	jne    6c1cce
  6c1fc3:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c1fca:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c1fd1:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c1fd4:	48 98                	cdqe
  6c1fd6:	48 c1 e0 03          	shl    rax,0x3
  6c1fda:	48 89 c1             	mov    rcx,rax
  6c1fdd:	48 c1 e1 04          	shl    rcx,0x4
  6c1fe1:	48 89 cb             	mov    rbx,rcx
  6c1fe4:	48 29 c3             	sub    rbx,rax
  6c1fe7:	48 89 d8             	mov    rax,rbx
  6c1fea:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c1fee:	48 8d 50 48          	lea    rdx,[rax+0x48]
  6c1ff2:	48 8d 85 5c ff ff ff 	lea    rax,[rbp-0xa4]
  6c1ff9:	48 89 c6             	mov    rsi,rax
  6c1ffc:	48 89 d7             	mov    rdi,rdx
  6c1fff:	e8 54 30 e3 ff       	call   4f5058
  6c2004:	e9 c6 fc ff ff       	jmp    6c1ccf
  6c2009:	e9 c1 fc ff ff       	jmp    6c1ccf
  6c200e:	90                   	nop
  6c200f:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  6c2016:	eb 01                	jmp    6c2019
  6c2018:	90                   	nop
  6c2019:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  6c201d:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c2020:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c2027:	48 8d 35 39 01 d0 00 	lea    rsi,[rip+0xd00139]        # 13c2167
  6c202e:	48 89 c7             	mov    rdi,rax
  6c2031:	b8 00 00 00 00       	mov    eax,0x0
  6c2036:	e8 7d 9f d8 ff       	call   44bfb8
  6c203b:	c7 85 4c ff ff ff 00 	mov    DWORD PTR [rbp-0xb4],0x0
  6c2042:	00 00 00 
  6c2045:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c204c:	48 89 c7             	mov    rdi,rax
  6c204f:	e8 f2 8a df ff       	call   4bab46
  6c2054:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c2057:	48 83 c2 48          	add    rdx,0x48
  6c205b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c205e:	48 8d 8d 4c ff ff ff 	lea    rcx,[rbp-0xb4]
  6c2065:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c206c:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c206f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c2075:	49 89 c8             	mov    r8,rcx
  6c2078:	b9 00 00 00 00       	mov    ecx,0x0
  6c207d:	48 89 c7             	mov    rdi,rax
  6c2080:	ff d3                	call   rbx
  6c2082:	85 c0                	test   eax,eax
  6c2084:	0f 94 c0             	sete   al
  6c2087:	84 c0                	test   al,al
  6c2089:	0f 85 c3 02 00 00    	jne    6c2352
  6c208f:	8b 95 4c ff ff ff    	mov    edx,DWORD PTR [rbp-0xb4]
  6c2095:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c209c:	89 d6                	mov    esi,edx
  6c209e:	48 89 c7             	mov    rdi,rax
  6c20a1:	e8 68 53 f1 ff       	call   5d740e
  6c20a6:	85 c0                	test   eax,eax
  6c20a8:	0f 94 c0             	sete   al
  6c20ab:	84 c0                	test   al,al
  6c20ad:	74 05                	je     6c20b4
  6c20af:	e9 99 02 00 00       	jmp    6c234d
  6c20b4:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c20b7:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c20be:	48 8d 35 b4 00 d0 00 	lea    rsi,[rip+0xd000b4]        # 13c2179
  6c20c5:	48 89 c7             	mov    rdi,rax
  6c20c8:	b8 00 00 00 00       	mov    eax,0x0
  6c20cd:	e8 e6 9e d8 ff       	call   44bfb8
  6c20d2:	c7 85 48 ff ff ff 00 	mov    DWORD PTR [rbp-0xb8],0x0
  6c20d9:	00 00 00 
  6c20dc:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c20e3:	48 89 c7             	mov    rdi,rax
  6c20e6:	e8 5b 8a df ff       	call   4bab46
  6c20eb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c20ee:	48 83 c2 48          	add    rdx,0x48
  6c20f2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c20f5:	48 8d 8d 48 ff ff ff 	lea    rcx,[rbp-0xb8]
  6c20fc:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c2103:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c2106:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c210c:	49 89 c8             	mov    r8,rcx
  6c210f:	b9 00 00 00 00       	mov    ecx,0x0
  6c2114:	48 89 c7             	mov    rdi,rax
  6c2117:	ff d3                	call   rbx
  6c2119:	8b 85 48 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb8]
  6c211f:	85 c0                	test   eax,eax
  6c2121:	7e 26                	jle    6c2149
  6c2123:	8b 8d 4c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xb4]
  6c2129:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2130:	ba 01 00 00 00       	mov    edx,0x1
  6c2135:	89 ce                	mov    esi,ecx
  6c2137:	48 89 c7             	mov    rdi,rax
  6c213a:	e8 79 50 f1 ff       	call   5d71b8
  6c213f:	8b 95 48 ff ff ff    	mov    edx,DWORD PTR [rbp-0xb8]
  6c2145:	39 d0                	cmp    eax,edx
  6c2147:	7d 07                	jge    6c2150
  6c2149:	b8 01 00 00 00       	mov    eax,0x1
  6c214e:	eb 05                	jmp    6c2155
  6c2150:	b8 00 00 00 00       	mov    eax,0x0
  6c2155:	84 c0                	test   al,al
  6c2157:	74 05                	je     6c215e
  6c2159:	e9 ef 01 00 00       	jmp    6c234d
  6c215e:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  6c2164:	89 c2                	mov    edx,eax
  6c2166:	c1 e2 10             	shl    edx,0x10
  6c2169:	8b 85 48 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb8]
  6c216f:	8d 04 02             	lea    eax,[rdx+rax*1]
  6c2172:	89 85 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],eax
  6c2178:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c217f:	48 05 e8 02 00 00    	add    rax,0x2e8
  6c2185:	48 89 c7             	mov    rdi,rax
  6c2188:	e8 f1 16 e3 ff       	call   4f387e
  6c218d:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6c2191:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2198:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c219f:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  6c21a6:	48 89 c6             	mov    rsi,rax
  6c21a9:	48 89 d7             	mov    rdi,rdx
  6c21ac:	e8 a7 16 e3 ff       	call   4f3858
  6c21b1:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6c21b5:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6c21b9:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  6c21bd:	48 89 d6             	mov    rsi,rdx
  6c21c0:	48 89 c7             	mov    rdi,rax
  6c21c3:	e8 3c 18 e3 ff       	call   4f3a04
  6c21c8:	84 c0                	test   al,al
  6c21ca:	74 31                	je     6c21fd
  6c21cc:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  6c21cf:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6c21d2:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c21d9:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c21e0:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  6c21e7:	48 89 c6             	mov    rsi,rax
  6c21ea:	48 89 d7             	mov    rdi,rdx
  6c21ed:	e8 7e 15 e3 ff       	call   4f3770
  6c21f2:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6c21f5:	89 10                	mov    DWORD PTR [rax],edx
  6c21f7:	83 45 b4 01          	add    DWORD PTR [rbp-0x4c],0x1
  6c21fb:	eb 25                	jmp    6c2222
  6c21fd:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2204:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c220b:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  6c2212:	48 89 c6             	mov    rsi,rax
  6c2215:	48 89 d7             	mov    rdi,rdx
  6c2218:	e8 53 15 e3 ff       	call   4f3770
  6c221d:	8b 00                	mov    eax,DWORD PTR [rax]
  6c221f:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6c2222:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2229:	48 8b 80 28 03 00 00 	mov    rax,QWORD PTR [rax+0x328]
  6c2230:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6c2233:	48 63 d2             	movsxd rdx,edx
  6c2236:	48 c1 e2 02          	shl    rdx,0x2
  6c223a:	48 8d 1c 10          	lea    rbx,[rax+rdx*1]
  6c223e:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  6c2241:	8d 50 07             	lea    edx,[rax+0x7]
  6c2244:	85 c0                	test   eax,eax
  6c2246:	0f 48 c2             	cmovs  eax,edx
  6c2249:	c1 f8 03             	sar    eax,0x3
  6c224c:	89 c6                	mov    esi,eax
  6c224e:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  6c2255:	48 8b 92 28 03 00 00 	mov    rdx,QWORD PTR [rdx+0x328]
  6c225c:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  6c225f:	48 63 c9             	movsxd rcx,ecx
  6c2262:	48 c1 e1 02          	shl    rcx,0x2
  6c2266:	48 01 ca             	add    rdx,rcx
  6c2269:	48 98                	cdqe
  6c226b:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6c226f:	89 c7                	mov    edi,eax
  6c2271:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  6c2274:	89 c2                	mov    edx,eax
  6c2276:	c1 fa 1f             	sar    edx,0x1f
  6c2279:	c1 ea 1d             	shr    edx,0x1d
  6c227c:	01 d0                	add    eax,edx
  6c227e:	83 e0 07             	and    eax,0x7
  6c2281:	29 d0                	sub    eax,edx
  6c2283:	ba 01 00 00 00       	mov    edx,0x1
  6c2288:	41 89 d0             	mov    r8d,edx
  6c228b:	89 c1                	mov    ecx,eax
  6c228d:	41 d3 e0             	shl    r8d,cl
  6c2290:	44 89 c0             	mov    eax,r8d
  6c2293:	09 f8                	or     eax,edi
  6c2295:	89 c2                	mov    edx,eax
  6c2297:	48 63 c6             	movsxd rax,esi
  6c229a:	88 14 03             	mov    BYTE PTR [rbx+rax*1],dl
  6c229d:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c22a0:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c22a7:	48 8d 35 e0 fe cf 00 	lea    rsi,[rip+0xcffee0]        # 13c218e
  6c22ae:	48 89 c7             	mov    rdi,rax
  6c22b1:	b8 00 00 00 00       	mov    eax,0x0
  6c22b6:	e8 fd 9c d8 ff       	call   44bfb8
  6c22bb:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c22c2:	48 89 c7             	mov    rdi,rax
  6c22c5:	e8 7c 88 df ff       	call   4bab46
  6c22ca:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c22cd:	48 83 c2 48          	add    rdx,0x48
  6c22d1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c22d4:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  6c22db:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c22e2:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c22e5:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c22eb:	49 89 c8             	mov    r8,rcx
  6c22ee:	b9 00 00 00 00       	mov    ecx,0x0
  6c22f3:	48 89 c7             	mov    rdi,rax
  6c22f6:	ff d3                	call   rbx
  6c22f8:	8b 85 40 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc0]
  6c22fe:	83 f8 01             	cmp    eax,0x1
  6c2301:	0f 85 11 fd ff ff    	jne    6c2018
  6c2307:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c230e:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2315:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c2318:	48 98                	cdqe
  6c231a:	48 c1 e0 03          	shl    rax,0x3
  6c231e:	48 89 c1             	mov    rcx,rax
  6c2321:	48 c1 e1 04          	shl    rcx,0x4
  6c2325:	48 89 cb             	mov    rbx,rcx
  6c2328:	48 29 c3             	sub    rbx,rax
  6c232b:	48 89 d8             	mov    rax,rbx
  6c232e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2332:	48 8d 50 60          	lea    rdx,[rax+0x60]
  6c2336:	48 8d 85 4c ff ff ff 	lea    rax,[rbp-0xb4]
  6c233d:	48 89 c6             	mov    rsi,rax
  6c2340:	48 89 d7             	mov    rdi,rdx
  6c2343:	e8 10 2d e3 ff       	call   4f5058
  6c2348:	e9 cc fc ff ff       	jmp    6c2019
  6c234d:	e9 c7 fc ff ff       	jmp    6c2019
  6c2352:	90                   	nop
  6c2353:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c235a:	48 89 c7             	mov    rdi,rax
  6c235d:	e8 e4 87 df ff       	call   4bab46
  6c2362:	48 89 c3             	mov    rbx,rax
  6c2365:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6c2368:	48 83 c0 48          	add    rax,0x48
  6c236c:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  6c236f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2376:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c237d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c2380:	48 98                	cdqe
  6c2382:	48 c1 e0 03          	shl    rax,0x3
  6c2386:	48 89 c1             	mov    rcx,rax
  6c2389:	48 c1 e1 04          	shl    rcx,0x4
  6c238d:	48 89 ce             	mov    rsi,rcx
  6c2390:	48 29 c6             	sub    rsi,rax
  6c2393:	48 89 f0             	mov    rax,rsi
  6c2396:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c239a:	48 89 c2             	mov    rdx,rax
  6c239d:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6c23a0:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c23a6:	49 89 d0             	mov    r8,rdx
  6c23a9:	b9 00 00 00 00       	mov    ecx,0x0
  6c23ae:	48 8d 15 ea fd cf 00 	lea    rdx,[rip+0xcffdea]        # 13c219f
  6c23b5:	89 c6                	mov    esi,eax
  6c23b7:	48 89 df             	mov    rdi,rbx
  6c23ba:	41 ff d2             	call   r10
  6c23bd:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c23c4:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c23cb:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c23ce:	48 98                	cdqe
  6c23d0:	48 c1 e0 03          	shl    rax,0x3
  6c23d4:	48 89 c1             	mov    rcx,rax
  6c23d7:	48 c1 e1 04          	shl    rcx,0x4
  6c23db:	48 89 cf             	mov    rdi,rcx
  6c23de:	48 29 c7             	sub    rdi,rax
  6c23e1:	48 89 f8             	mov    rax,rdi
  6c23e4:	48 01 c2             	add    rdx,rax
  6c23e7:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c23ee:	48 8b 88 30 03 00 00 	mov    rcx,QWORD PTR [rax+0x330]
  6c23f5:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c23f8:	48 98                	cdqe
  6c23fa:	48 c1 e0 03          	shl    rax,0x3
  6c23fe:	48 89 c3             	mov    rbx,rax
  6c2401:	48 c1 e3 04          	shl    rbx,0x4
  6c2405:	49 89 d8             	mov    r8,rbx
  6c2408:	49 29 c0             	sub    r8,rax
  6c240b:	4c 89 c0             	mov    rax,r8
  6c240e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c2412:	8b 00                	mov    eax,DWORD PTR [rax]
  6c2414:	85 c0                	test   eax,eax
  6c2416:	0f 95 c0             	setne  al
  6c2419:	0f b6 c0             	movzx  eax,al
  6c241c:	89 02                	mov    DWORD PTR [rdx],eax
  6c241e:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c2425:	48 89 c7             	mov    rdi,rax
  6c2428:	e8 19 87 df ff       	call   4bab46
  6c242d:	48 89 c3             	mov    rbx,rax
  6c2430:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6c2433:	48 83 c0 48          	add    rax,0x48
  6c2437:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  6c243a:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2441:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2448:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c244b:	48 98                	cdqe
  6c244d:	48 c1 e0 03          	shl    rax,0x3
  6c2451:	48 89 c1             	mov    rcx,rax
  6c2454:	48 c1 e1 04          	shl    rcx,0x4
  6c2458:	48 89 ce             	mov    rsi,rcx
  6c245b:	48 29 c6             	sub    rsi,rax
  6c245e:	48 89 f0             	mov    rax,rsi
  6c2461:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2465:	48 8d 50 04          	lea    rdx,[rax+0x4]
  6c2469:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6c246c:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c2472:	49 89 d0             	mov    r8,rdx
  6c2475:	b9 00 00 00 00       	mov    ecx,0x0
  6c247a:	48 8d 15 29 fd cf 00 	lea    rdx,[rip+0xcffd29]        # 13c21aa
  6c2481:	89 c6                	mov    esi,eax
  6c2483:	48 89 df             	mov    rdi,rbx
  6c2486:	41 ff d2             	call   r10
  6c2489:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  6c2490:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  6c2494:	83 7d c0 05          	cmp    DWORD PTR [rbp-0x40],0x5
  6c2498:	0f 8f 79 02 00 00    	jg     6c2717
  6c249e:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c24a1:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c24a8:	48 8d 35 07 fd cf 00 	lea    rsi,[rip+0xcffd07]        # 13c21b6
  6c24af:	48 89 c7             	mov    rdi,rax
  6c24b2:	b8 00 00 00 00       	mov    eax,0x0
  6c24b7:	e8 fc 9a d8 ff       	call   44bfb8
  6c24bc:	48 c7 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],0x0
  6c24c3:	00 00 00 00 
  6c24c7:	48 8d 9d e8 fe ff ff 	lea    rbx,[rbp-0x118]
  6c24ce:	b8 00 00 00 00       	mov    eax,0x0
  6c24d3:	ba 07 00 00 00       	mov    edx,0x7
  6c24d8:	48 89 df             	mov    rdi,rbx
  6c24db:	48 89 d1             	mov    rcx,rdx
  6c24de:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  6c24e1:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c24e8:	48 89 c7             	mov    rdi,rax
  6c24eb:	e8 56 86 df ff       	call   4bab46
  6c24f0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c24f3:	48 83 c2 30          	add    rdx,0x30
  6c24f7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c24fa:	48 8d 8d e0 fe ff ff 	lea    rcx,[rbp-0x120]
  6c2501:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c2508:	8b 75 b8             	mov    esi,DWORD PTR [rbp-0x48]
  6c250b:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6c2512:	41 b9 40 00 00 00    	mov    r9d,0x40
  6c2518:	49 89 c8             	mov    r8,rcx
  6c251b:	48 8d 0d d1 f8 cf 00 	lea    rcx,[rip+0xcff8d1]        # 13c1df3
  6c2522:	48 89 c7             	mov    rdi,rax
  6c2525:	ff d3                	call   rbx
  6c2527:	85 c0                	test   eax,eax
  6c2529:	0f 94 c0             	sete   al
  6c252c:	84 c0                	test   al,al
  6c252e:	0f 85 e6 01 00 00    	jne    6c271a
  6c2534:	0f b6 85 e0 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x120]
  6c253b:	84 c0                	test   al,al
  6c253d:	75 05                	jne    6c2544
  6c253f:	e9 ce 01 00 00       	jmp    6c2712
  6c2544:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  6c254b:	eb 70                	jmp    6c25bd
  6c254d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6c2550:	48 98                	cdqe
  6c2552:	48 89 c2             	mov    rdx,rax
  6c2555:	48 c1 e2 06          	shl    rdx,0x6
  6c2559:	48 8d 05 e0 1a d0 00 	lea    rax,[rip+0xd01ae0]        # 13c4040
  6c2560:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2564:	48 89 c2             	mov    rdx,rax
  6c2567:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  6c256e:	48 89 d6             	mov    rsi,rdx
  6c2571:	48 89 c7             	mov    rdi,rax
  6c2574:	e8 9f 96 d8 ff       	call   44bc18
  6c2579:	85 c0                	test   eax,eax
  6c257b:	75 3c                	jne    6c25b9
  6c257d:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2584:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c258b:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c258e:	48 98                	cdqe
  6c2590:	48 c1 e0 03          	shl    rax,0x3
  6c2594:	48 89 c1             	mov    rcx,rax
  6c2597:	48 c1 e1 04          	shl    rcx,0x4
  6c259b:	49 89 c8             	mov    r8,rcx
  6c259e:	49 29 c0             	sub    r8,rax
  6c25a1:	4c 89 c0             	mov    rax,r8
  6c25a4:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  6c25a8:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6c25ab:	83 e8 01             	sub    eax,0x1
  6c25ae:	48 98                	cdqe
  6c25b0:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6c25b3:	89 54 81 08          	mov    DWORD PTR [rcx+rax*4+0x8],edx
  6c25b7:	eb 12                	jmp    6c25cb
  6c25b9:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6c25bd:	81 7d cc 41 02 00 00 	cmp    DWORD PTR [rbp-0x34],0x241
  6c25c4:	0f 9e c0             	setle  al
  6c25c7:	84 c0                	test   al,al
  6c25c9:	75 82                	jne    6c254d
  6c25cb:	81 7d cc 41 02 00 00 	cmp    DWORD PTR [rbp-0x34],0x241
  6c25d2:	7e 05                	jle    6c25d9
  6c25d4:	e9 39 01 00 00       	jmp    6c2712
  6c25d9:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c25dc:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c25e3:	48 8d 35 db fb cf 00 	lea    rsi,[rip+0xcffbdb]        # 13c21c5
  6c25ea:	48 89 c7             	mov    rdi,rax
  6c25ed:	b8 00 00 00 00       	mov    eax,0x0
  6c25f2:	e8 c1 99 d8 ff       	call   44bfb8
  6c25f7:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c25fe:	48 89 c7             	mov    rdi,rax
  6c2601:	e8 40 85 df ff       	call   4bab46
  6c2606:	48 89 c3             	mov    rbx,rax
  6c2609:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6c260c:	48 83 c0 48          	add    rax,0x48
  6c2610:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  6c2613:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c261a:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2621:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c2624:	48 98                	cdqe
  6c2626:	48 c1 e0 03          	shl    rax,0x3
  6c262a:	48 89 c1             	mov    rcx,rax
  6c262d:	48 c1 e1 04          	shl    rcx,0x4
  6c2631:	48 89 ce             	mov    rsi,rcx
  6c2634:	48 29 c6             	sub    rsi,rax
  6c2637:	48 89 f0             	mov    rax,rsi
  6c263a:	48 01 c2             	add    rdx,rax
  6c263d:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6c2640:	83 e8 01             	sub    eax,0x1
  6c2643:	48 98                	cdqe
  6c2645:	48 83 c0 04          	add    rax,0x4
  6c2649:	48 c1 e0 02          	shl    rax,0x2
  6c264d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2651:	48 8d 48 0c          	lea    rcx,[rax+0xc]
  6c2655:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c265c:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6c265f:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c2665:	49 89 c8             	mov    r8,rcx
  6c2668:	b9 00 00 00 00       	mov    ecx,0x0
  6c266d:	89 c6                	mov    esi,eax
  6c266f:	48 89 df             	mov    rdi,rbx
  6c2672:	41 ff d2             	call   r10
  6c2675:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  6c2678:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  6c267f:	48 8d 35 4d fb cf 00 	lea    rsi,[rip+0xcffb4d]        # 13c21d3
  6c2686:	48 89 c7             	mov    rdi,rax
  6c2689:	b8 00 00 00 00       	mov    eax,0x0
  6c268e:	e8 25 99 d8 ff       	call   44bfb8
  6c2693:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c269a:	48 89 c7             	mov    rdi,rax
  6c269d:	e8 a4 84 df ff       	call   4bab46
  6c26a2:	48 89 c3             	mov    rbx,rax
  6c26a5:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  6c26a8:	48 83 c0 48          	add    rax,0x48
  6c26ac:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  6c26af:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c26b6:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c26bd:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  6c26c0:	48 98                	cdqe
  6c26c2:	48 c1 e0 03          	shl    rax,0x3
  6c26c6:	48 89 c1             	mov    rcx,rax
  6c26c9:	48 c1 e1 04          	shl    rcx,0x4
  6c26cd:	48 89 cf             	mov    rdi,rcx
  6c26d0:	48 29 c7             	sub    rdi,rax
  6c26d3:	48 89 f8             	mov    rax,rdi
  6c26d6:	48 01 c2             	add    rdx,rax
  6c26d9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6c26dc:	83 e8 01             	sub    eax,0x1
  6c26df:	48 98                	cdqe
  6c26e1:	48 83 c0 0c          	add    rax,0xc
  6c26e5:	48 c1 e0 02          	shl    rax,0x2
  6c26e9:	48 8d 0c 02          	lea    rcx,[rdx+rax*1]
  6c26ed:	48 8d 95 20 ff ff ff 	lea    rdx,[rbp-0xe0]
  6c26f4:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  6c26f7:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c26fd:	49 89 c8             	mov    r8,rcx
  6c2700:	b9 00 00 00 00       	mov    ecx,0x0
  6c2705:	89 c6                	mov    esi,eax
  6c2707:	48 89 df             	mov    rdi,rbx
  6c270a:	41 ff d2             	call   r10
  6c270d:	e9 7e fd ff ff       	jmp    6c2490
  6c2712:	e9 79 fd ff ff       	jmp    6c2490
  6c2717:	90                   	nop
  6c2718:	eb 01                	jmp    6c271b
  6c271a:	90                   	nop
  6c271b:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6c271f:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  6c2726:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c272c:	83 c0 02             	add    eax,0x2
  6c272f:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6c2732:	0f 9f c0             	setg   al
  6c2735:	84 c0                	test   al,al
  6c2737:	0f 85 65 f3 ff ff    	jne    6c1aa2
  6c273d:	bb 01 00 00 00       	mov    ebx,0x1
  6c2742:	eb 22                	jmp    6c2766
  6c2744:	89 d3                	mov    ebx,edx
  6c2746:	49 89 c4             	mov    r12,rax
  6c2749:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c2750:	48 89 c7             	mov    rdi,rax
  6c2753:	e8 bc 83 df ff       	call   4bab14
  6c2758:	4c 89 e0             	mov    rax,r12
  6c275b:	48 63 d3             	movsxd rdx,ebx
  6c275e:	48 89 c7             	mov    rdi,rax
  6c2761:	e8 c2 90 d8 ff       	call   44b828
  6c2766:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  6c276d:	48 89 c7             	mov    rdi,rax
  6c2770:	e8 9f 83 df ff       	call   4bab14
  6c2775:	89 d8                	mov    eax,ebx
  6c2777:	48 81 c4 18 01 00 00 	add    rsp,0x118
  6c277e:	5b                   	pop    rbx
  6c277f:	41 5c                	pop    r12
  6c2781:	41 5d                	pop    r13
  6c2783:	41 5e                	pop    r14
  6c2785:	41 5f                	pop    r15
  6c2787:	c9                   	leave
  6c2788:	c3                   	ret
