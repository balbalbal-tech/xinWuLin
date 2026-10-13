
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066999e:
  66999e:	55                   	push   rbp
  66999f:	48 89 e5             	mov    rbp,rsp
  6699a2:	48 83 ec 50          	sub    rsp,0x50
  6699a6:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6699aa:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  6699ad:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  6699b1:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  6699b4:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6699bb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6699bf:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6699c3:	48 8b 05 fe 4a 82 01 	mov    rax,QWORD PTR [rip+0x1824afe]        # 1e8e4c8
  6699ca:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6699d1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6699d4:	89 d6                	mov    esi,edx
  6699d6:	48 89 c7             	mov    rdi,rax
  6699d9:	e8 5e b5 e6 ff       	call   4d4f3c
  6699de:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6699e2:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6699e7:	0f 84 b1 02 00 00    	je     669c9e
  6699ed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6699f1:	48 05 a8 03 00 00    	add    rax,0x3a8
  6699f7:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6699fb:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  669a00:	0f 84 9b 02 00 00    	je     669ca1
  669a06:	48 8d 35 39 19 d4 00 	lea    rsi,[rip+0xd41939]        # 13ab346
  669a0d:	48 8b 05 8c 38 82 01 	mov    rax,QWORD PTR [rip+0x182388c]        # 1e8d2a0
  669a14:	48 89 c7             	mov    rdi,rax
  669a17:	e8 70 ca 08 00       	call   6f648c
  669a1c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669a20:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669a25:	75 27                	jne    669a4e
  669a27:	48 8b 05 92 37 82 01 	mov    rax,QWORD PTR [rip+0x1823792]        # 1e8d1c0
  669a2e:	48 8d 80 00 57 03 00 	lea    rax,[rax+0x35700]
  669a35:	48 8d 35 0a 19 d4 00 	lea    rsi,[rip+0xd4190a]        # 13ab346
  669a3c:	48 89 c7             	mov    rdi,rax
  669a3f:	b8 00 00 00 00       	mov    eax,0x0
  669a44:	e8 1b 55 8f 00       	call   f5ef64
  669a49:	e9 54 02 00 00       	jmp    669ca2
  669a4e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669a52:	48 89 c7             	mov    rdi,rax
  669a55:	e8 9a 34 e7 ff       	call   4dcef4
  669a5a:	f2 0f 2a c0          	cvtsi2sd xmm0,eax
  669a5e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  669a62:	48 89 c7             	mov    rdi,rax
  669a65:	e8 3c e1 8f 00       	call   f67ba6
  669a6a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  669a6e:	48 8d 35 06 13 d4 00 	lea    rsi,[rip+0xd41306]        # 13aad7b
  669a75:	48 89 c7             	mov    rdi,rax
  669a78:	e8 2d e0 8f 00       	call   f67aaa
  669a7d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669a81:	48 89 c7             	mov    rdi,rax
  669a84:	e8 41 04 e5 ff       	call   4b9eca
  669a89:	89 c0                	mov    eax,eax
  669a8b:	48 85 c0             	test   rax,rax
  669a8e:	78 07                	js     669a97
  669a90:	f2 48 0f 2a c0       	cvtsi2sd xmm0,rax
  669a95:	eb 15                	jmp    669aac
  669a97:	48 89 c2             	mov    rdx,rax
  669a9a:	48 d1 ea             	shr    rdx,1
  669a9d:	83 e0 01             	and    eax,0x1
  669aa0:	48 09 c2             	or     rdx,rax
  669aa3:	f2 48 0f 2a c2       	cvtsi2sd xmm0,rdx
  669aa8:	f2 0f 58 c0          	addsd  xmm0,xmm0
  669aac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  669ab0:	48 89 c7             	mov    rdi,rax
  669ab3:	e8 ee e0 8f 00       	call   f67ba6
  669ab8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  669abc:	48 8d 35 9d 18 d4 00 	lea    rsi,[rip+0xd4189d]        # 13ab360
  669ac3:	48 89 c7             	mov    rdi,rax
  669ac6:	e8 df df 8f 00       	call   f67aaa
  669acb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669acf:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669ad3:	0f b6 c0             	movzx  eax,al
  669ad6:	83 f8 08             	cmp    eax,0x8
  669ad9:	0f 87 c3 01 00 00    	ja     669ca2
  669adf:	89 c0                	mov    eax,eax
  669ae1:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  669ae8:	00 
  669ae9:	48 8d 05 7c 18 d4 00 	lea    rax,[rip+0xd4187c]        # 13ab36c
  669af0:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  669af3:	48 63 d0             	movsxd rdx,eax
  669af6:	48 8d 05 6f 18 d4 00 	lea    rax,[rip+0xd4186f]        # 13ab36c
  669afd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  669b01:	ff e0                	jmp    rax
  669b03:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669b07:	48 89 c7             	mov    rdi,rax
  669b0a:	e8 59 8a 00 00       	call   672568
  669b0f:	e9 8e 01 00 00       	jmp    669ca2
  669b14:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b18:	48 8d 50 02          	lea    rdx,[rax+0x2]
  669b1c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669b20:	48 89 d6             	mov    rsi,rdx
  669b23:	48 89 c7             	mov    rdi,rax
  669b26:	e8 f5 24 10 00       	call   76c020
  669b2b:	e9 72 01 00 00       	jmp    669ca2
  669b30:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b34:	48 8d 50 02          	lea    rdx,[rax+0x2]
  669b38:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669b3c:	48 89 d6             	mov    rsi,rdx
  669b3f:	48 89 c7             	mov    rdi,rax
  669b42:	e8 2f 29 10 00       	call   76c476
  669b47:	e9 56 01 00 00       	jmp    669ca2
  669b4c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b50:	48 8d 50 42          	lea    rdx,[rax+0x42]
  669b54:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b58:	48 8d 48 02          	lea    rcx,[rax+0x2]
  669b5c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669b60:	48 89 ce             	mov    rsi,rcx
  669b63:	48 89 c7             	mov    rdi,rax
  669b66:	e8 e9 2b 10 00       	call   76c754
  669b6b:	e9 32 01 00 00       	jmp    669ca2
  669b70:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b74:	48 8d 48 42          	lea    rcx,[rax+0x42]
  669b78:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  669b7c:	ba 04 00 00 00       	mov    edx,0x4
  669b81:	48 89 ce             	mov    rsi,rcx
  669b84:	48 89 c7             	mov    rdi,rax
  669b87:	e8 3c 24 de ff       	call   44bfc8
  669b8c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  669b8f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669b93:	48 8d 48 02          	lea    rcx,[rax+0x2]
  669b97:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669b9b:	48 89 ce             	mov    rsi,rcx
  669b9e:	48 89 c7             	mov    rdi,rax
  669ba1:	e8 ae 30 10 00       	call   76cc54
  669ba6:	e9 f7 00 00 00       	jmp    669ca2
  669bab:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669baf:	48 8d 48 42          	lea    rcx,[rax+0x42]
  669bb3:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  669bb7:	ba 04 00 00 00       	mov    edx,0x4
  669bbc:	48 89 ce             	mov    rsi,rcx
  669bbf:	48 89 c7             	mov    rdi,rax
  669bc2:	e8 01 24 de ff       	call   44bfc8
  669bc7:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  669bca:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669bce:	48 8d 48 02          	lea    rcx,[rax+0x2]
  669bd2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669bd6:	48 89 ce             	mov    rsi,rcx
  669bd9:	48 89 c7             	mov    rdi,rax
  669bdc:	e8 dd 33 10 00       	call   76cfbe
  669be1:	e9 bc 00 00 00       	jmp    669ca2
  669be6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669bea:	48 89 c7             	mov    rdi,rax
  669bed:	e8 94 25 10 00       	call   76c186
  669bf2:	e9 ab 00 00 00       	jmp    669ca2
  669bf7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669bfb:	48 8d 48 02          	lea    rcx,[rax+0x2]
  669bff:	48 8d 45 d8          	lea    rax,[rbp-0x28]
  669c03:	ba 04 00 00 00       	mov    edx,0x4
  669c08:	48 89 ce             	mov    rsi,rcx
  669c0b:	48 89 c7             	mov    rdi,rax
  669c0e:	e8 b5 23 de ff       	call   44bfc8
  669c13:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  669c16:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669c1a:	89 d6                	mov    esi,edx
  669c1c:	48 89 c7             	mov    rdi,rax
  669c1f:	e8 2e 2d 10 00       	call   76c952
  669c24:	eb 7c                	jmp    669ca2
  669c26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669c2a:	48 8d 48 02          	lea    rcx,[rax+0x2]
  669c2e:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  669c32:	ba 04 00 00 00       	mov    edx,0x4
  669c37:	48 89 ce             	mov    rsi,rcx
  669c3a:	48 89 c7             	mov    rdi,rax
  669c3d:	e8 86 23 de ff       	call   44bfc8
  669c42:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  669c45:	83 f8 01             	cmp    eax,0x1
  669c48:	74 2a                	je     669c74
  669c4a:	83 f8 01             	cmp    eax,0x1
  669c4d:	72 0c                	jb     669c5b
  669c4f:	83 f8 02             	cmp    eax,0x2
  669c52:	74 2e                	je     669c82
  669c54:	83 f8 03             	cmp    eax,0x3
  669c57:	74 37                	je     669c90
  669c59:	eb 47                	jmp    669ca2
  669c5b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669c5f:	48 8d 50 42          	lea    rdx,[rax+0x42]
  669c63:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669c67:	48 89 d6             	mov    rsi,rdx
  669c6a:	48 89 c7             	mov    rdi,rax
  669c6d:	e8 60 27 10 00       	call   76c3d2
  669c72:	eb 2e                	jmp    669ca2
  669c74:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669c78:	48 89 c7             	mov    rdi,rax
  669c7b:	e8 2c 2a 10 00       	call   76c6ac
  669c80:	eb 20                	jmp    669ca2
  669c82:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669c86:	48 89 c7             	mov    rdi,rax
  669c89:	e8 7c 32 10 00       	call   76cf0a
  669c8e:	eb 12                	jmp    669ca2
  669c90:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669c94:	48 89 c7             	mov    rdi,rax
  669c97:	e8 2a 36 10 00       	call   76d2c6
  669c9c:	eb 04                	jmp    669ca2
  669c9e:	90                   	nop
  669c9f:	eb 01                	jmp    669ca2
  669ca1:	90                   	nop
  669ca2:	c9                   	leave
  669ca3:	c3                   	ret
