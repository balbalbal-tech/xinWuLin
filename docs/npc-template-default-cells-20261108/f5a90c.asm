
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5a90c <.data+0xb5a90c>:
  f5a90c:	55                   	push   rbp
  f5a90d:	48 89 e5             	mov    rbp,rsp
  f5a910:	48 83 ec 50          	sub    rsp,0x50
  f5a914:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f5a918:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f5a91b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a91f:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a923:	48 85 c0             	test   rax,rax
  f5a926:	74 0b                	je     0xf5a933
  f5a928:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a92c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f5a92f:	85 c0                	test   eax,eax
  f5a931:	75 0a                	jne    0xf5a93d
  f5a933:	b8 01 00 00 00       	mov    eax,0x1
  f5a938:	e9 47 02 00 00       	jmp    0xf5ab84
  f5a93d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a941:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  f5a944:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  f5a947:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a94b:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f5a94f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  f5a953:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f5a95a:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  f5a95e:	0f 84 a7 00 00 00    	je     0xf5aa0b
  f5a964:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a968:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f5a96b:	85 c0                	test   eax,eax
  f5a96d:	74 0b                	je     0xf5a97a
  f5a96f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a973:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5a976:	85 c0                	test   eax,eax
  f5a978:	75 20                	jne    0xf5a99a
  f5a97a:	48 8d 35 b7 15 62 00 	lea    rsi,[rip+0x6215b7]        # 0x157bf38
  f5a981:	bf 03 00 00 01       	mov    edi,0x1000003
  f5a986:	b8 00 00 00 00       	mov    eax,0x0
  f5a98b:	e8 0c 59 00 00       	call   0xf6029c
  f5a990:	b8 00 00 00 00       	mov    eax,0x0
  f5a995:	e9 ea 01 00 00       	jmp    0xf5ab84
  f5a99a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a99e:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f5a9a1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9a5:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f5a9a8:	0f af c2             	imul   eax,edx
  f5a9ab:	48 98                	cdqe
  f5a9ad:	48 c1 e0 03          	shl    rax,0x3
  f5a9b1:	48 89 c7             	mov    rdi,rax
  f5a9b4:	e8 47 a1 3f 00       	call   0x1354b00
  f5a9b9:	48 89 c2             	mov    rdx,rax
  f5a9bc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9c0:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  f5a9c4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9c8:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f5a9cc:	48 85 c0             	test   rax,rax
  f5a9cf:	75 0a                	jne    0xf5a9db
  f5a9d1:	b8 00 00 00 00       	mov    eax,0x0
  f5a9d6:	e9 a9 01 00 00       	jmp    0xf5ab84
  f5a9db:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9df:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f5a9e2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9e6:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f5a9e9:	0f af c2             	imul   eax,edx
  f5a9ec:	48 98                	cdqe
  f5a9ee:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  f5a9f5:	00
  f5a9f6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5a9fa:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  f5a9fe:	be 00 00 00 00       	mov    esi,0x0
  f5aa03:	48 89 c7             	mov    rdi,rax
  f5aa06:	e8 5d 08 4f ff       	call   0x44b268
  f5aa0b:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  f5aa12:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  f5aa19:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  f5aa20:	e9 2c 01 00 00       	jmp    0xf5ab51
  f5aa25:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f5aa2c:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  f5aa33:	e9 fa 00 00 00       	jmp    0xf5ab32
  f5aa38:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5aa3b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5aa3e:	c7 45 f0 00 00 00 00 	mov    DWORD PTR [rbp-0x10],0x0
  f5aa45:	eb 0d                	jmp    0xf5aa54
  f5aa47:	48 83 45 d0 01       	add    QWORD PTR [rbp-0x30],0x1
  f5aa4c:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5aa50:	83 45 f0 01          	add    DWORD PTR [rbp-0x10],0x1
  f5aa54:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5aa57:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f5aa5a:	73 28                	jae    0xf5aa84
  f5aa5c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5aa60:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5aa63:	3c 09                	cmp    al,0x9
  f5aa65:	74 1d                	je     0xf5aa84
  f5aa67:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5aa6b:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5aa6e:	3c 0d                	cmp    al,0xd
  f5aa70:	74 12                	je     0xf5aa84
  f5aa72:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5aa76:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5aa79:	3c 0a                	cmp    al,0xa
  f5aa7b:	74 07                	je     0xf5aa84
  f5aa7d:	b8 01 00 00 00       	mov    eax,0x1
  f5aa82:	eb 05                	jmp    0xf5aa89
  f5aa84:	b8 00 00 00 00       	mov    eax,0x0
  f5aa89:	84 c0                	test   al,al
  f5aa8b:	75 ba                	jne    0xf5aa47
  f5aa8d:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  f5aa91:	74 37                	je     0xf5aaca
  f5aa93:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aa97:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  f5aa9b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5aa9f:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f5aaa2:	0f af 45 e4          	imul   eax,DWORD PTR [rbp-0x1c]
  f5aaa6:	03 45 e8             	add    eax,DWORD PTR [rbp-0x18]
  f5aaa9:	48 98                	cdqe
  f5aaab:	48 c1 e0 03          	shl    rax,0x3
  f5aaaf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f5aab3:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f5aab7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5aabb:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  f5aabe:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  f5aac1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5aac5:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f5aac8:	89 10                	mov    DWORD PTR [rax],edx
  f5aaca:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5aacd:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f5aad0:	72 06                	jb     0xf5aad8
  f5aad2:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  f5aad6:	eb 6b                	jmp    0xf5ab43
  f5aad8:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5aadc:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5aadf:	88 45 f7             	mov    BYTE PTR [rbp-0x9],al
  f5aae2:	48 83 45 d0 01       	add    QWORD PTR [rbp-0x30],0x1
  f5aae7:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5aaeb:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5aaee:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f5aaf1:	72 06                	jb     0xf5aaf9
  f5aaf3:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  f5aaf7:	eb 4a                	jmp    0xf5ab43
  f5aaf9:	80 7d f7 0d          	cmp    BYTE PTR [rbp-0x9],0xd
  f5aafd:	74 06                	je     0xf5ab05
  f5aaff:	80 7d f7 0a          	cmp    BYTE PTR [rbp-0x9],0xa
  f5ab03:	75 29                	jne    0xf5ab2e
  f5ab05:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5ab09:	48 83 e8 01          	sub    rax,0x1
  f5ab0d:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5ab10:	3c 0d                	cmp    al,0xd
  f5ab12:	75 14                	jne    0xf5ab28
  f5ab14:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f5ab18:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5ab1b:	3c 0a                	cmp    al,0xa
  f5ab1d:	75 09                	jne    0xf5ab28
  f5ab1f:	48 83 45 d0 01       	add    QWORD PTR [rbp-0x30],0x1
  f5ab24:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5ab28:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  f5ab2c:	eb 15                	jmp    0xf5ab43
  f5ab2e:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  f5ab32:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5ab35:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f5ab38:	0f 92 c0             	setb   al
  f5ab3b:	84 c0                	test   al,al
  f5ab3d:	0f 85 f5 fe ff ff    	jne    0xf5aa38
  f5ab43:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f5ab46:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  f5ab49:	7e 06                	jle    0xf5ab51
  f5ab4b:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  f5ab4e:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  f5ab51:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f5ab54:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  f5ab57:	0f 92 c0             	setb   al
  f5ab5a:	84 c0                	test   al,al
  f5ab5c:	0f 85 c3 fe ff ff    	jne    0xf5aa25
  f5ab62:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  f5ab66:	75 17                	jne    0xf5ab7f
  f5ab68:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5ab6c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f5ab6f:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f5ab72:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  f5ab75:	8d 50 01             	lea    edx,[rax+0x1]
  f5ab78:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5ab7c:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  f5ab7f:	b8 01 00 00 00       	mov    eax,0x1
  f5ab84:	c9                   	leave
  f5ab85:	c3                   	ret
