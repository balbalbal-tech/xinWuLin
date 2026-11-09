  676a16:	55                   	push   rbp
  676a17:	48 89 e5             	mov    rbp,rsp
  676a1a:	41 57                	push   r15
  676a1c:	41 56                	push   r14
  676a1e:	41 55                	push   r13
  676a20:	41 54                	push   r12
  676a22:	53                   	push   rbx
  676a23:	48 81 ec 68 10 00 00 	sub    rsp,0x1068
  676a2a:	48 89 bd f8 ef ff ff 	mov    QWORD PTR [rbp-0x1008],rdi
  676a31:	89 b5 f4 ef ff ff    	mov    DWORD PTR [rbp-0x100c],esi
  676a37:	48 89 95 e8 ef ff ff 	mov    QWORD PTR [rbp-0x1018],rdx
  676a3e:	48 89 8d e0 ef ff ff 	mov    QWORD PTR [rbp-0x1020],rcx
  676a45:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676a4c:	00 00 00
  676a4f:	83 bd f4 ef ff ff 41 	cmp    DWORD PTR [rbp-0x100c],0x41
  676a56:	0f 87 b1 45 00 00    	ja     67b00d
  676a5c:	8b 85 f4 ef ff ff    	mov    eax,DWORD PTR [rbp-0x100c]
  676a62:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  676a69:	00
  676a6a:	48 8d 05 cf 6d d3 00 	lea    rax,[rip+0xd36dcf]        # 13ad840
  676a71:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  676a74:	48 63 d0             	movsxd rdx,eax
  676a77:	48 8d 05 c2 6d d3 00 	lea    rax,[rip+0xd36dc2]        # 13ad840
  676a7e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  676a82:	ff e0                	jmp    rax
  676a84:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  676a8b:	89 c2                	mov    edx,eax
  676a8d:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676a94:	48 89 c6             	mov    rsi,rax
  676a97:	48 8b 05 2a 7a 81 01 	mov    rax,QWORD PTR [rip+0x1817a2a]        # 1e8e4c8
  676a9e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  676aa2:	e8 29 61 e5 ff       	call   4ccbd0
  676aa7:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  676aae:	00 00 00
  676ab1:	e9 e4 46 00 00       	jmp    67b19a
  676ab6:	48 8b 95 e0 ef ff ff 	mov    rdx,QWORD PTR [rbp-0x1020]
  676abd:	48 8b 8d e8 ef ff ff 	mov    rcx,QWORD PTR [rbp-0x1018]
  676ac4:	48 8b 85 f8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1008]
  676acb:	48 89 ce             	mov    rsi,rcx
  676ace:	48 89 c7             	mov    rdi,rax
  676ad1:	e8 f2 46 00 00       	call   67b1c8
  676ad6:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  676adc:	e9 b9 46 00 00       	jmp    67b19a
  676ae1:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676ae8:	48 89 c7             	mov    rdi,rax
  676aeb:	e8 8c d1 ff ff       	call   673c7c
  676af0:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  676af7:	00 00 00
  676afa:	e9 9b 46 00 00       	jmp    67b19a
  676aff:	48 8b 85 f8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1008]
  676b06:	48 89 c7             	mov    rdi,rax
  676b09:	e8 c8 47 00 00       	call   67b2d6
  676b0e:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  676b14:	e9 81 46 00 00       	jmp    67b19a
  676b19:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676b20:	00 00 00
  676b23:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676b2a:	48 89 85 88 fb ff ff 	mov    QWORD PTR [rbp-0x478],rax
  676b31:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  676b38:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  676b3b:	85 c0                	test   eax,eax
  676b3d:	0f 8e df 44 00 00    	jle    67b022
  676b43:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  676b4a:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  676b4d:	3d 07 07 00 00       	cmp    eax,0x707
  676b52:	0f 8f d0 44 00 00    	jg     67b028
  676b58:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  676b5f:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  676b62:	48 8b 05 5f 79 81 01 	mov    rax,QWORD PTR [rip+0x181795f]        # 1e8e4c8
  676b69:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  676b70:	89 d6                	mov    esi,edx
  676b72:	48 89 c7             	mov    rdi,rax
  676b75:	e8 c2 e3 e5 ff       	call   4d4f3c
  676b7a:	48 89 85 90 fb ff ff 	mov    QWORD PTR [rbp-0x470],rax
  676b81:	48 83 bd 90 fb ff ff 	cmp    QWORD PTR [rbp-0x470],0x0
  676b88:	00
  676b89:	0f 84 9f 44 00 00    	je     67b02e
  676b8f:	48 8b 85 90 fb ff ff 	mov    rax,QWORD PTR [rbp-0x470]
  676b96:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  676b9c:	48 8b 05 25 79 81 01 	mov    rax,QWORD PTR [rip+0x1817925]        # 1e8e4c8
  676ba3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  676baa:	89 d6                	mov    esi,edx
  676bac:	48 89 c7             	mov    rdi,rax
  676baf:	e8 7a 48 e4 ff       	call   4bb42e
  676bb4:	48 89 85 98 fb ff ff 	mov    QWORD PTR [rbp-0x468],rax
  676bbb:	48 83 bd 98 fb ff ff 	cmp    QWORD PTR [rbp-0x468],0x0
  676bc2:	00
  676bc3:	0f 84 6b 44 00 00    	je     67b034
  676bc9:	48 8b 85 98 fb ff ff 	mov    rax,QWORD PTR [rbp-0x468]
  676bd0:	48 05 ac 00 00 00    	add    rax,0xac
  676bd6:	48 89 c7             	mov    rdi,rax
  676bd9:	e8 91 fb 8d 00       	call   f5676f
  676bde:	89 85 a4 fb ff ff    	mov    DWORD PTR [rbp-0x45c],eax
  676be4:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  676beb:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  676bee:	3b 85 a4 fb ff ff    	cmp    eax,DWORD PTR [rbp-0x45c]
  676bf4:	0f 85 40 44 00 00    	jne    67b03a
  676bfa:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676c01:	00 00 00
  676c04:	e9 91 45 00 00       	jmp    67b19a
  676c09:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  676c10:	00
  676c11:	0f 84 29 44 00 00    	je     67b040
  676c17:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676c1e:	48 89 85 a8 fb ff ff 	mov    QWORD PTR [rbp-0x458],rax
  676c25:	48 8b 85 a8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x458]
  676c2c:	8b 00                	mov    eax,DWORD PTR [rax]
  676c2e:	85 c0                	test   eax,eax
  676c30:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676c37:	00 00 00
  676c3a:	e9 5b 45 00 00       	jmp    67b19a
  676c3f:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  676c46:	00
  676c47:	0f 84 f9 43 00 00    	je     67b046
  676c4d:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676c54:	00 00 00
  676c57:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676c5e:	48 89 85 b0 fb ff ff 	mov    QWORD PTR [rbp-0x450],rax
  676c65:	48 8b 85 b0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x450]
  676c6c:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  676c6f:	85 c0                	test   eax,eax
  676c71:	0f 8e d5 43 00 00    	jle    67b04c
  676c77:	48 8b 85 b0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x450]
  676c7e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  676c81:	3d 07 07 00 00       	cmp    eax,0x707
  676c86:	0f 8f c6 43 00 00    	jg     67b052
  676c8c:	48 8b 85 b0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x450]
  676c93:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  676c96:	48 8b 05 2b 78 81 01 	mov    rax,QWORD PTR [rip+0x181782b]        # 1e8e4c8
  676c9d:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  676ca4:	89 d6                	mov    esi,edx
  676ca6:	48 89 c7             	mov    rdi,rax
  676ca9:	e8 8e e2 e5 ff       	call   4d4f3c
  676cae:	48 89 85 b8 fb ff ff 	mov    QWORD PTR [rbp-0x448],rax
  676cb5:	48 83 bd b8 fb ff ff 	cmp    QWORD PTR [rbp-0x448],0x0
  676cbc:	00
  676cbd:	0f 84 95 43 00 00    	je     67b058
  676cc3:	48 8b 85 b8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x448]
  676cca:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  676cd0:	48 8b 05 f1 77 81 01 	mov    rax,QWORD PTR [rip+0x18177f1]        # 1e8e4c8
  676cd7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  676cde:	89 d6                	mov    esi,edx
  676ce0:	48 89 c7             	mov    rdi,rax
  676ce3:	e8 46 47 e4 ff       	call   4bb42e
  676ce8:	48 89 85 c0 fb ff ff 	mov    QWORD PTR [rbp-0x440],rax
  676cef:	48 83 bd c0 fb ff ff 	cmp    QWORD PTR [rbp-0x440],0x0
  676cf6:	00
  676cf7:	0f 84 61 43 00 00    	je     67b05e
  676cfd:	48 8b 85 c0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x440]
  676d04:	48 05 ac 00 00 00    	add    rax,0xac
  676d0a:	48 89 c7             	mov    rdi,rax
  676d0d:	e8 5d fa 8d 00       	call   f5676f
  676d12:	48 8b 95 b0 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x450]
  676d19:	8b 52 08             	mov    edx,DWORD PTR [rdx+0x8]
  676d1c:	39 d0                	cmp    eax,edx
  676d1e:	0f 95 c0             	setne  al
  676d21:	84 c0                	test   al,al
  676d23:	0f 85 3b 43 00 00    	jne    67b064
  676d29:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  676d30:	00 00 00
  676d33:	e9 62 44 00 00       	jmp    67b19a
  676d38:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  676d3f:	00
  676d40:	0f 84 24 43 00 00    	je     67b06a
  676d46:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  676d4d:	00
  676d4e:	0f 8e 1c 43 00 00    	jle    67b070
  676d54:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  676d5b:	48 89 c2             	mov    rdx,rax
  676d5e:	48 8d 35 1b 65 d3 00 	lea    rsi,[rip+0xd3651b]        # 13ad280
  676d65:	bf 01 00 00 00       	mov    edi,0x1
  676d6a:	b8 00 00 00 00       	mov    eax,0x0
  676d6f:	e8 c4 ed 25 00       	call   8d5b38
  676d74:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676d7b:	48 89 85 c8 fb ff ff 	mov    QWORD PTR [rbp-0x438],rax
  676d82:	e9 11 01 00 00       	jmp    676e98
  676d87:	48 8b 95 e0 ef ff ff 	mov    rdx,QWORD PTR [rbp-0x1020]
  676d8e:	48 89 d0             	mov    rax,rdx
  676d91:	48 01 c0             	add    rax,rax
  676d94:	48 01 d0             	add    rax,rdx
  676d97:	48 01 c0             	add    rax,rax
  676d9a:	48 03 85 c8 fb ff ff 	add    rax,QWORD PTR [rbp-0x438]
  676da1:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  676da5:	0f bf c8             	movsx  ecx,ax
  676da8:	48 8b 95 e0 ef ff ff 	mov    rdx,QWORD PTR [rbp-0x1020]
  676daf:	48 89 d0             	mov    rax,rdx
  676db2:	48 01 c0             	add    rax,rax
  676db5:	48 01 d0             	add    rax,rdx
  676db8:	48 01 c0             	add    rax,rax
  676dbb:	48 03 85 c8 fb ff ff 	add    rax,QWORD PTR [rbp-0x438]
  676dc2:	8b 00                	mov    eax,DWORD PTR [rax]
  676dc4:	89 ca                	mov    edx,ecx
  676dc6:	89 c6                	mov    esi,eax
  676dc8:	48 8b 05 99 71 81 01 	mov    rax,QWORD PTR [rip+0x1817199]        # 1e8df68
  676dcf:	48 89 c7             	mov    rdi,rax
  676dd2:	e8 cf 1b 07 00       	call   6e89a6
  676dd7:	0f b6 c0             	movzx  eax,al
  676dda:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  676de0:	83 bd 84 fb ff ff 00 	cmp    DWORD PTR [rbp-0x47c],0x0
  676de7:	0f 85 ab 00 00 00    	jne    676e98
  676ded:	48 8d 35 b4 64 d3 00 	lea    rsi,[rip+0xd364b4]        # 13ad2a8
  676df4:	bf 01 00 00 00       	mov    edi,0x1
  676df9:	b8 00 00 00 00       	mov    eax,0x0
  676dfe:	e8 35 ed 25 00       	call   8d5b38
  676e03:	c7 85 d4 fb ff ff 00 	mov    DWORD PTR [rbp-0x42c],0x0
  676e0a:	00 00 00
  676e0d:	eb 6c                	jmp    676e7b
  676e0f:	48 8b 05 52 71 81 01 	mov    rax,QWORD PTR [rip+0x1817152]        # 1e8df68
  676e16:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  676e19:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  676e1f:	48 98                	cdqe
  676e21:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  676e28:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  676e2c:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  676e2f:	83 f8 ff             	cmp    eax,0xffffffff
  676e32:	74 63                	je     676e97
  676e34:	48 8b 05 2d 71 81 01 	mov    rax,QWORD PTR [rip+0x181712d]        # 1e8df68
  676e3b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  676e3e:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  676e44:	48 98                	cdqe
  676e46:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  676e4d:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  676e51:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  676e54:	8b 85 d4 fb ff ff    	mov    eax,DWORD PTR [rbp-0x42c]
  676e5a:	89 d1                	mov    ecx,edx
  676e5c:	89 c2                	mov    edx,eax
  676e5e:	48 8d 35 6c 64 d3 00 	lea    rsi,[rip+0xd3646c]        # 13ad2d1
  676e65:	bf 01 00 00 00       	mov    edi,0x1
  676e6a:	b8 00 00 00 00       	mov    eax,0x0
  676e6f:	e8 c4 ec 25 00       	call   8d5b38
  676e74:	83 85 d4 fb ff ff 01 	add    DWORD PTR [rbp-0x42c],0x1
  676e7b:	48 8b 05 ce 43 81 01 	mov    rax,QWORD PTR [rip+0x18143ce]        # 1e8b250
  676e82:	8b 00                	mov    eax,DWORD PTR [rax]
  676e84:	3b 85 d4 fb ff ff    	cmp    eax,DWORD PTR [rbp-0x42c]
  676e8a:	0f 9f c0             	setg   al
  676e8d:	84 c0                	test   al,al
  676e8f:	0f 85 7a ff ff ff    	jne    676e0f
  676e95:	eb 01                	jmp    676e98
  676e97:	90                   	nop
  676e98:	48 83 ad e0 ef ff ff 	sub    QWORD PTR [rbp-0x1020],0x1
  676e9f:	01
  676ea0:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  676ea7:	48 f7 d0             	not    rax
  676eaa:	48 c1 e8 3f          	shr    rax,0x3f
  676eae:	84 c0                	test   al,al
  676eb0:	0f 85 d1 fe ff ff    	jne    676d87
  676eb6:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  676ebd:	00 00 00
  676ec0:	e9 d5 42 00 00       	jmp    67b19a
  676ec5:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  676ecc:	89 c2                	mov    edx,eax
  676ece:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676ed5:	48 89 c6             	mov    rsi,rax
  676ed8:	48 8b 05 b9 27 81 01 	mov    rax,QWORD PTR [rip+0x18127b9]        # 1e89698
  676edf:	48 89 c7             	mov    rdi,rax
  676ee2:	e8 89 52 26 00       	call   8dc170
  676ee7:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  676eed:	e9 a8 42 00 00       	jmp    67b19a
  676ef2:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  676ef9:	00
  676efa:	0f 84 76 41 00 00    	je     67b076
  676f00:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  676f07:	00
  676f08:	0f 88 6e 41 00 00    	js     67b07c
  676f0e:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676f15:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  676f19:	0f b6 c0             	movzx  eax,al
  676f1c:	83 f8 46             	cmp    eax,0x46
  676f1f:	0f 84 97 01 00 00    	je     6770bc
  676f25:	83 f8 50             	cmp    eax,0x50
  676f28:	74 0e                	je     676f38
  676f2a:	83 f8 0c             	cmp    eax,0xc
  676f2d:	0f 84 ea 02 00 00    	je     67721d
  676f33:	e9 62 42 00 00       	jmp    67b19a
  676f38:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676f3f:	48 89 85 d8 fb ff ff 	mov    QWORD PTR [rbp-0x428],rax
  676f46:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  676f4d:	48 89 c7             	mov    rdi,rax
  676f50:	e8 8d cf 00 00       	call   683ee2
  676f55:	c7 85 e4 fb ff ff 00 	mov    DWORD PTR [rbp-0x41c],0x0
  676f5c:	00 00 00
  676f5f:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  676f66:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  676f6d:	8b 40 03             	mov    eax,DWORD PTR [rax+0x3]
  676f70:	b9 7c 01 00 00       	mov    ecx,0x17c
  676f75:	89 c6                	mov    esi,eax
  676f77:	48 8b 05 42 61 81 01 	mov    rax,QWORD PTR [rip+0x1816142]        # 1e8d0c0
  676f7e:	48 89 c7             	mov    rdi,rax
  676f81:	e8 66 39 34 00       	call   9ba8ec
  676f86:	89 85 e4 fb ff ff    	mov    DWORD PTR [rbp-0x41c],eax
  676f8c:	83 bd e4 fb ff ff 00 	cmp    DWORD PTR [rbp-0x41c],0x0
  676f93:	75 05                	jne    676f9a
  676f95:	e9 2b 08 00 00       	jmp    6777c5
  676f9a:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  676fa1:	8b 40 03             	mov    eax,DWORD PTR [rax+0x3]
  676fa4:	89 c6                	mov    esi,eax
  676fa6:	48 8b 05 13 61 81 01 	mov    rax,QWORD PTR [rip+0x1816113]        # 1e8d0c0
  676fad:	48 89 c7             	mov    rdi,rax
  676fb0:	e8 41 3a 34 00       	call   9ba9f6
  676fb5:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  676fbb:	85 c0                	test   eax,eax
  676fbd:	7e 0d                	jle    676fcc
  676fbf:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  676fc5:	3d 07 07 00 00       	cmp    eax,0x707
  676fca:	7e 05                	jle    676fd1
  676fcc:	e9 f4 07 00 00       	jmp    6777c5
  676fd1:	8b 95 f4 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x90c]
  676fd7:	48 8b 05 ea 74 81 01 	mov    rax,QWORD PTR [rip+0x18174ea]        # 1e8e4c8
  676fde:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  676fe5:	89 d6                	mov    esi,edx
  676fe7:	48 89 c7             	mov    rdi,rax
  676fea:	e8 4d df e5 ff       	call   4d4f3c
  676fef:	48 89 85 e8 fb ff ff 	mov    QWORD PTR [rbp-0x418],rax
  676ff6:	48 83 bd e8 fb ff ff 	cmp    QWORD PTR [rbp-0x418],0x0
  676ffd:	00
  676ffe:	75 05                	jne    677005
  677000:	e9 c0 07 00 00       	jmp    6777c5
  677005:	48 8b 85 e8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x418]
  67700c:	48 89 c7             	mov    rdi,rax
  67700f:	e8 b6 2e e4 ff       	call   4b9eca
  677014:	8b 95 f0 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x910]
  67701a:	39 d0                	cmp    eax,edx
  67701c:	0f 95 c0             	setne  al
  67701f:	84 c0                	test   al,al
  677021:	74 05                	je     677028
  677023:	e9 9d 07 00 00       	jmp    6777c5
  677028:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  67702f:	48 83 c0 08          	add    rax,0x8
  677033:	48 89 c7             	mov    rdi,rax
  677036:	e8 d0 f7 8d 00       	call   f5680b
  67703b:	89 85 f4 fb ff ff    	mov    DWORD PTR [rbp-0x40c],eax
  677041:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  677048:	48 8d 70 08          	lea    rsi,[rax+0x8]
  67704c:	48 8b 85 d8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x428]
  677053:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  677057:	0f b6 c8             	movzx  ecx,al
  67705a:	48 8b 85 e8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x418]
  677061:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  677068:	48 8d 9a 0c 01 00 00 	lea    rbx,[rdx+0x10c]
  67706f:	8b 95 f4 fb ff ff    	mov    edx,DWORD PTR [rbp-0x40c]
  677075:	48 8d bd f0 f6 ff ff 	lea    rdi,[rbp-0x910]
  67707c:	48 81 c7 5c 01 00 00 	add    rdi,0x15c
  677083:	48 89 7c 24 10       	mov    QWORD PTR [rsp+0x10],rdi
  677088:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  67708d:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  677090:	4c 8d 0d 49 62 d3 00 	lea    r9,[rip+0xd36249]        # 13ad2e0
  677097:	41 b8 00 00 00 00    	mov    r8d,0x0
  67709d:	48 89 d9             	mov    rcx,rbx
  6770a0:	48 89 c6             	mov    rsi,rax
  6770a3:	48 8b 05 3e 59 81 01 	mov    rax,QWORD PTR [rip+0x181593e]        # 1e8c9e8
  6770aa:	48 89 c7             	mov    rdi,rax
  6770ad:	b8 00 00 00 00       	mov    eax,0x0
  6770b2:	e8 83 b1 e3 ff       	call   4b223a
  6770b7:	e9 09 07 00 00       	jmp    6777c5
  6770bc:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  6770c3:	48 89 85 f8 fb ff ff 	mov    QWORD PTR [rbp-0x408],rax
  6770ca:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6770d1:	48 89 c7             	mov    rdi,rax
  6770d4:	e8 93 cd 00 00       	call   683e6c
  6770d9:	c7 85 04 fc ff ff 00 	mov    DWORD PTR [rbp-0x3fc],0x0
  6770e0:	00 00 00
  6770e3:	48 8d 95 70 f8 ff ff 	lea    rdx,[rbp-0x790]
  6770ea:	48 8b 85 f8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x408]
  6770f1:	8b 40 03             	mov    eax,DWORD PTR [rax+0x3]
  6770f4:	b9 5c 01 00 00       	mov    ecx,0x15c
  6770f9:	89 c6                	mov    esi,eax
  6770fb:	48 8b 05 be 5f 81 01 	mov    rax,QWORD PTR [rip+0x1815fbe]        # 1e8d0c0
  677102:	48 89 c7             	mov    rdi,rax
  677105:	e8 e2 37 34 00       	call   9ba8ec
  67710a:	89 85 04 fc ff ff    	mov    DWORD PTR [rbp-0x3fc],eax
  677110:	83 bd 04 fc ff ff 00 	cmp    DWORD PTR [rbp-0x3fc],0x0
  677117:	75 05                	jne    67711e
  677119:	e9 a7 06 00 00       	jmp    6777c5
  67711e:	48 8b 85 f8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x408]
  677125:	8b 40 03             	mov    eax,DWORD PTR [rax+0x3]
  677128:	89 c6                	mov    esi,eax
  67712a:	48 8b 05 8f 5f 81 01 	mov    rax,QWORD PTR [rip+0x1815f8f]        # 1e8d0c0
  677131:	48 89 c7             	mov    rdi,rax
  677134:	e8 bd 38 34 00       	call   9ba9f6
  677139:	8b 85 74 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x78c]
  67713f:	85 c0                	test   eax,eax
  677141:	7e 0d                	jle    677150
  677143:	8b 85 74 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x78c]
  677149:	3d 07 07 00 00       	cmp    eax,0x707
  67714e:	7e 05                	jle    677155
  677150:	e9 70 06 00 00       	jmp    6777c5
  677155:	8b 95 74 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x78c]
  67715b:	48 8b 05 66 73 81 01 	mov    rax,QWORD PTR [rip+0x1817366]        # 1e8e4c8
  677162:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  677169:	89 d6                	mov    esi,edx
  67716b:	48 89 c7             	mov    rdi,rax
  67716e:	e8 c9 dd e5 ff       	call   4d4f3c
  677173:	48 89 85 08 fc ff ff 	mov    QWORD PTR [rbp-0x3f8],rax
  67717a:	48 83 bd 08 fc ff ff 	cmp    QWORD PTR [rbp-0x3f8],0x0
  677181:	00
  677182:	75 05                	jne    677189
  677184:	e9 3c 06 00 00       	jmp    6777c5
  677189:	48 8b 85 08 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3f8]
  677190:	48 89 c7             	mov    rdi,rax
  677193:	e8 32 2d e4 ff       	call   4b9eca
  677198:	8b 95 70 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x790]
  67719e:	39 d0                	cmp    eax,edx
  6771a0:	0f 95 c0             	setne  al
  6771a3:	84 c0                	test   al,al
  6771a5:	74 05                	je     6771ac
  6771a7:	e9 19 06 00 00       	jmp    6777c5
  6771ac:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6771b3:	48 83 c0 08          	add    rax,0x8
  6771b7:	48 89 c7             	mov    rdi,rax
  6771ba:	e8 4c f6 8d 00       	call   f5680b
  6771bf:	89 85 14 fc ff ff    	mov    DWORD PTR [rbp-0x3ec],eax
  6771c5:	48 8b 85 f8 fb ff ff 	mov    rax,QWORD PTR [rbp-0x408]
  6771cc:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  6771d0:	0f b6 c8             	movzx  ecx,al
  6771d3:	48 8b 85 08 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3f8]
  6771da:	48 8d 95 70 f8 ff ff 	lea    rdx,[rbp-0x790]
  6771e1:	48 8d 9a 0c 01 00 00 	lea    rbx,[rdx+0x10c]
  6771e8:	8b 95 14 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3ec]
  6771ee:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  6771f1:	4c 8d 0d ec 60 d3 00 	lea    r9,[rip+0xd360ec]        # 13ad2e4
  6771f8:	41 b8 00 00 00 00    	mov    r8d,0x0
  6771fe:	48 89 d9             	mov    rcx,rbx
  677201:	48 89 c6             	mov    rsi,rax
  677204:	48 8b 05 dd 57 81 01 	mov    rax,QWORD PTR [rip+0x18157dd]        # 1e8c9e8
  67720b:	48 89 c7             	mov    rdi,rax
  67720e:	b8 00 00 00 00       	mov    eax,0x0
  677213:	e8 22 b0 e3 ff       	call   4b223a
  677218:	e9 a8 05 00 00       	jmp    6777c5
  67721d:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677224:	48 89 85 18 fc ff ff 	mov    QWORD PTR [rbp-0x3e8],rax
  67722b:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  677232:	48 89 c7             	mov    rdi,rax
  677235:	e8 32 cc 00 00       	call   683e6c
  67723a:	c7 85 24 fc ff ff 00 	mov    DWORD PTR [rbp-0x3dc],0x0
  677241:	00 00 00
  677244:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  67724b:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677252:	8b 40 2a             	mov    eax,DWORD PTR [rax+0x2a]
  677255:	b9 5c 01 00 00       	mov    ecx,0x15c
  67725a:	89 c6                	mov    esi,eax
  67725c:	48 8b 05 5d 5e 81 01 	mov    rax,QWORD PTR [rip+0x1815e5d]        # 1e8d0c0
  677263:	48 89 c7             	mov    rdi,rax
  677266:	e8 81 36 34 00       	call   9ba8ec
  67726b:	89 85 24 fc ff ff    	mov    DWORD PTR [rbp-0x3dc],eax
  677271:	83 bd 24 fc ff ff 00 	cmp    DWORD PTR [rbp-0x3dc],0x0
  677278:	75 05                	jne    67727f
  67727a:	e9 46 05 00 00       	jmp    6777c5
  67727f:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677286:	8b 40 2a             	mov    eax,DWORD PTR [rax+0x2a]
  677289:	89 c6                	mov    esi,eax
  67728b:	48 8b 05 2e 5e 81 01 	mov    rax,QWORD PTR [rip+0x1815e2e]        # 1e8d0c0
  677292:	48 89 c7             	mov    rdi,rax
  677295:	e8 5c 37 34 00       	call   9ba9f6
  67729a:	8b 85 f0 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x910]
  6772a0:	85 c0                	test   eax,eax
  6772a2:	0f 85 3a 02 00 00    	jne    6774e2
  6772a8:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  6772ae:	85 c0                	test   eax,eax
  6772b0:	0f 85 2c 02 00 00    	jne    6774e2
  6772b6:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  6772bd:	48 83 c0 08          	add    rax,0x8
  6772c1:	48 89 c7             	mov    rdi,rax
  6772c4:	e8 42 f5 8d 00       	call   f5680b
  6772c9:	89 85 34 fc ff ff    	mov    DWORD PTR [rbp-0x3cc],eax
  6772cf:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6772d6:	0f b6 40 2f          	movzx  eax,BYTE PTR [rax+0x2f]
  6772da:	3c ff                	cmp    al,0xff
  6772dc:	0f 85 80 00 00 00    	jne    677362
  6772e2:	0f b6 85 f8 f6 ff ff 	movzx  eax,BYTE PTR [rbp-0x908]
  6772e9:	84 c0                	test   al,al
  6772eb:	74 75                	je     677362
  6772ed:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6772f4:	8b 48 26             	mov    ecx,DWORD PTR [rax+0x26]
  6772f7:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6772fe:	8b 50 22             	mov    edx,DWORD PTR [rax+0x22]
  677301:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677308:	48 8d 70 02          	lea    rsi,[rax+0x2]
  67730c:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  677313:	48 8d 98 0c 01 00 00 	lea    rbx,[rax+0x10c]
  67731a:	8b 85 34 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3cc]
  677320:	89 4c 24 18          	mov    DWORD PTR [rsp+0x18],ecx
  677324:	89 54 24 10          	mov    DWORD PTR [rsp+0x10],edx
  677328:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  67732d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  677334:	41 b9 00 00 00 00    	mov    r9d,0x0
  67733a:	41 b8 00 00 00 00    	mov    r8d,0x0
  677340:	48 8d 0d 9f 5f d3 00 	lea    rcx,[rip+0xd35f9f]        # 13ad2e6
  677347:	48 8d 15 99 5f d3 00 	lea    rdx,[rip+0xd35f99]        # 13ad2e7
  67734e:	48 89 de             	mov    rsi,rbx
  677351:	89 c7                	mov    edi,eax
  677353:	b8 00 00 00 00       	mov    eax,0x0
  677358:	e8 b8 68 17 00       	call   7edc15
  67735d:	e9 63 04 00 00       	jmp    6777c5
  677362:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677369:	48 89 c7             	mov    rdi,rax
  67736c:	e8 af 26 31 00       	call   989a20
  677371:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677378:	0f b6 40 2f          	movzx  eax,BYTE PTR [rax+0x2f]
  67737c:	0f b6 f0             	movzx  esi,al
  67737f:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677386:	8b 48 26             	mov    ecx,DWORD PTR [rax+0x26]
  677389:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677390:	8b 50 22             	mov    edx,DWORD PTR [rax+0x22]
  677393:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  67739a:	48 8d 58 02          	lea    rbx,[rax+0x2]
  67739e:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6773a5:	41 89 f0             	mov    r8d,esi
  6773a8:	48 89 de             	mov    rsi,rbx
  6773ab:	48 89 c7             	mov    rdi,rax
  6773ae:	e8 87 26 31 00       	call   989a3a
  6773b3:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6773ba:	8b 50 30             	mov    edx,DWORD PTR [rax+0x30]
  6773bd:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6773c4:	48 83 c0 34          	add    rax,0x34
  6773c8:	48 89 c1             	mov    rcx,rax
  6773cb:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6773d2:	48 89 ce             	mov    rsi,rcx
  6773d5:	48 89 c7             	mov    rdi,rax
  6773d8:	e8 b3 27 31 00       	call   989b90
  6773dd:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  6773e3:	83 bd 84 fb ff ff 00 	cmp    DWORD PTR [rbp-0x47c],0x0
  6773ea:	74 4e                	je     67743a
  6773ec:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6773f3:	8b 50 26             	mov    edx,DWORD PTR [rax+0x26]
  6773f6:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6773fd:	8b 40 22             	mov    eax,DWORD PTR [rax+0x22]
  677400:	48 8b 8d 18 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3e8]
  677407:	48 8d 59 02          	lea    rbx,[rcx+0x2]
  67740b:	89 d1                	mov    ecx,edx
  67740d:	89 c2                	mov    edx,eax
  67740f:	48 89 de             	mov    rsi,rbx
  677412:	48 8b 05 a7 5c 81 01 	mov    rax,QWORD PTR [rip+0x1815ca7]        # 1e8d0c0
  677419:	48 89 c7             	mov    rdi,rax
  67741c:	e8 e3 29 31 00       	call   989e04
  677421:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677428:	48 89 c6             	mov    rsi,rax
  67742b:	48 8b 05 8e 5c 81 01 	mov    rax,QWORD PTR [rip+0x1815c8e]        # 1e8d0c0
  677432:	48 89 c7             	mov    rdi,rax
  677435:	e8 9c 29 31 00       	call   989dd6
  67743a:	0f b6 85 f8 f6 ff ff 	movzx  eax,BYTE PTR [rbp-0x908]
  677441:	84 c0                	test   al,al
  677443:	0f 84 85 00 00 00    	je     6774ce
  677449:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677450:	48 89 c7             	mov    rdi,rax
  677453:	e8 fa c9 00 00       	call   683e52
  677458:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  67745f:	8b 7a 26             	mov    edi,DWORD PTR [rdx+0x26]
  677462:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  677469:	8b 4a 22             	mov    ecx,DWORD PTR [rdx+0x22]
  67746c:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  677473:	48 83 c2 02          	add    rdx,0x2
  677477:	48 8d 9d f0 f6 ff ff 	lea    rbx,[rbp-0x910]
  67747e:	48 8d b3 0c 01 00 00 	lea    rsi,[rbx+0x10c]
  677485:	8b 9d 34 fc ff ff    	mov    ebx,DWORD PTR [rbp-0x3cc]
  67748b:	89 04 24             	mov    DWORD PTR [rsp],eax
  67748e:	41 89 f9             	mov    r9d,edi
  677491:	41 89 c8             	mov    r8d,ecx
  677494:	48 89 d1             	mov    rcx,rdx
  677497:	48 8d 15 51 5e d3 00 	lea    rdx,[rip+0xd35e51]        # 13ad2ef
  67749e:	89 df                	mov    edi,ebx
  6774a0:	b8 00 00 00 00       	mov    eax,0x0
  6774a5:	e8 6b 67 17 00       	call   7edc15
  6774aa:	eb 22                	jmp    6774ce
  6774ac:	89 d3                	mov    ebx,edx
  6774ae:	49 89 c4             	mov    r12,rax
  6774b1:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6774b8:	48 89 c7             	mov    rdi,rax
  6774bb:	e8 78 c9 00 00       	call   683e38
  6774c0:	4c 89 e0             	mov    rax,r12
  6774c3:	48 63 d3             	movsxd rdx,ebx
  6774c6:	48 89 c7             	mov    rdi,rax
  6774c9:	e8 5a 43 dd ff       	call   44b828
  6774ce:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  6774d5:	48 89 c7             	mov    rdi,rax
  6774d8:	e8 5b c9 00 00       	call   683e38
  6774dd:	e9 b8 3c 00 00       	jmp    67b19a
  6774e2:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  6774e8:	85 c0                	test   eax,eax
  6774ea:	7e 0d                	jle    6774f9
  6774ec:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  6774f2:	3d 07 07 00 00       	cmp    eax,0x707
  6774f7:	7e 05                	jle    6774fe
  6774f9:	e9 c7 02 00 00       	jmp    6777c5
  6774fe:	8b 95 f4 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x90c]
  677504:	48 8b 05 bd 6f 81 01 	mov    rax,QWORD PTR [rip+0x1816fbd]        # 1e8e4c8
  67750b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  677512:	89 d6                	mov    esi,edx
  677514:	48 89 c7             	mov    rdi,rax
  677517:	e8 20 da e5 ff       	call   4d4f3c
  67751c:	48 89 85 28 fc ff ff 	mov    QWORD PTR [rbp-0x3d8],rax
  677523:	48 83 bd 28 fc ff ff 	cmp    QWORD PTR [rbp-0x3d8],0x0
  67752a:	00
  67752b:	75 05                	jne    677532
  67752d:	e9 93 02 00 00       	jmp    6777c5
  677532:	48 8b 85 28 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d8]
  677539:	48 89 c7             	mov    rdi,rax
  67753c:	e8 89 29 e4 ff       	call   4b9eca
  677541:	8b 95 f0 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x910]
  677547:	39 d0                	cmp    eax,edx
  677549:	0f 95 c0             	setne  al
  67754c:	84 c0                	test   al,al
  67754e:	74 05                	je     677555
  677550:	e9 70 02 00 00       	jmp    6777c5
  677555:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  67755c:	48 83 c0 08          	add    rax,0x8
  677560:	48 89 c7             	mov    rdi,rax
  677563:	e8 a3 f2 8d 00       	call   f5680b
  677568:	89 85 30 fc ff ff    	mov    DWORD PTR [rbp-0x3d0],eax
  67756e:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677575:	0f b6 40 2f          	movzx  eax,BYTE PTR [rax+0x2f]
  677579:	3c ff                	cmp    al,0xff
  67757b:	0f 85 a5 00 00 00    	jne    677626
  677581:	0f b6 85 f8 f6 ff ff 	movzx  eax,BYTE PTR [rbp-0x908]
  677588:	84 c0                	test   al,al
  67758a:	0f 84 96 00 00 00    	je     677626
  677590:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677597:	8b 58 26             	mov    ebx,DWORD PTR [rax+0x26]
  67759a:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6775a1:	8b 48 22             	mov    ecx,DWORD PTR [rax+0x22]
  6775a4:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6775ab:	48 8d 78 02          	lea    rdi,[rax+0x2]
  6775af:	48 8b 85 28 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d8]
  6775b6:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  6775bd:	48 8d b2 0c 01 00 00 	lea    rsi,[rdx+0x10c]
  6775c4:	8b 95 30 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3d0]
  6775ca:	89 5c 24 30          	mov    DWORD PTR [rsp+0x30],ebx
  6775ce:	89 4c 24 28          	mov    DWORD PTR [rsp+0x28],ecx
  6775d2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
  6775d7:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  6775de:	00
  6775df:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  6775e6:	00
  6775e7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6775ee:	00
  6775ef:	48 8d 0d f0 5c d3 00 	lea    rcx,[rip+0xd35cf0]        # 13ad2e6
  6775f6:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  6775fa:	4c 8d 0d e6 5c d3 00 	lea    r9,[rip+0xd35ce6]        # 13ad2e7
  677601:	41 b8 00 00 00 00    	mov    r8d,0x0
  677607:	48 89 f1             	mov    rcx,rsi
  67760a:	48 89 c6             	mov    rsi,rax
  67760d:	48 8b 05 d4 53 81 01 	mov    rax,QWORD PTR [rip+0x18153d4]        # 1e8c9e8
  677614:	48 89 c7             	mov    rdi,rax
  677617:	b8 00 00 00 00       	mov    eax,0x0
  67761c:	e8 19 ac e3 ff       	call   4b223a
  677621:	e9 9f 01 00 00       	jmp    6777c5
  677626:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  67762d:	48 89 c7             	mov    rdi,rax
  677630:	e8 eb 23 31 00       	call   989a20
  677635:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  67763c:	0f b6 40 2f          	movzx  eax,BYTE PTR [rax+0x2f]
  677640:	0f b6 f0             	movzx  esi,al
  677643:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  67764a:	8b 48 26             	mov    ecx,DWORD PTR [rax+0x26]
  67764d:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677654:	8b 50 22             	mov    edx,DWORD PTR [rax+0x22]
  677657:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  67765e:	48 8d 58 02          	lea    rbx,[rax+0x2]
  677662:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677669:	41 89 f0             	mov    r8d,esi
  67766c:	48 89 de             	mov    rsi,rbx
  67766f:	48 89 c7             	mov    rdi,rax
  677672:	e8 c3 23 31 00       	call   989a3a
  677677:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  67767e:	8b 50 30             	mov    edx,DWORD PTR [rax+0x30]
  677681:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  677688:	48 83 c0 34          	add    rax,0x34
  67768c:	48 89 c1             	mov    rcx,rax
  67768f:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677696:	48 89 ce             	mov    rsi,rcx
  677699:	48 89 c7             	mov    rdi,rax
  67769c:	e8 ef 24 31 00       	call   989b90
  6776a1:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  6776a7:	83 bd 84 fb ff ff 00 	cmp    DWORD PTR [rbp-0x47c],0x0
  6776ae:	74 4e                	je     6776fe
  6776b0:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6776b7:	8b 50 26             	mov    edx,DWORD PTR [rax+0x26]
  6776ba:	48 8b 85 18 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3e8]
  6776c1:	8b 40 22             	mov    eax,DWORD PTR [rax+0x22]
  6776c4:	48 8b 8d 18 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3e8]
  6776cb:	48 8d 59 02          	lea    rbx,[rcx+0x2]
  6776cf:	89 d1                	mov    ecx,edx
  6776d1:	89 c2                	mov    edx,eax
  6776d3:	48 89 de             	mov    rsi,rbx
  6776d6:	48 8b 05 e3 59 81 01 	mov    rax,QWORD PTR [rip+0x18159e3]        # 1e8d0c0
  6776dd:	48 89 c7             	mov    rdi,rax
  6776e0:	e8 1f 27 31 00       	call   989e04
  6776e5:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  6776ec:	48 89 c6             	mov    rsi,rax
  6776ef:	48 8b 05 ca 59 81 01 	mov    rax,QWORD PTR [rip+0x18159ca]        # 1e8d0c0
  6776f6:	48 89 c7             	mov    rdi,rax
  6776f9:	e8 d8 26 31 00       	call   989dd6
  6776fe:	0f b6 85 f8 f6 ff ff 	movzx  eax,BYTE PTR [rbp-0x908]
  677705:	84 c0                	test   al,al
  677707:	0f 84 a4 00 00 00    	je     6777b1
  67770d:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677714:	48 89 c7             	mov    rdi,rax
  677717:	e8 36 c7 00 00       	call   683e52
  67771c:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  677723:	8b 72 26             	mov    esi,DWORD PTR [rdx+0x26]
  677726:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  67772d:	8b 4a 22             	mov    ecx,DWORD PTR [rdx+0x22]
  677730:	48 8b 95 18 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3e8]
  677737:	4c 8d 42 02          	lea    r8,[rdx+0x2]
  67773b:	48 8b 9d 28 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3d8]
  677742:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  677749:	48 8d ba 0c 01 00 00 	lea    rdi,[rdx+0x10c]
  677750:	8b 95 30 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3d0]
  677756:	89 44 24 18          	mov    DWORD PTR [rsp+0x18],eax
  67775a:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  67775e:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  677762:	4c 89 04 24          	mov    QWORD PTR [rsp],r8
  677766:	4c 8d 0d 82 5b d3 00 	lea    r9,[rip+0xd35b82]        # 13ad2ef
  67776d:	41 b8 00 00 00 00    	mov    r8d,0x0
  677773:	48 89 f9             	mov    rcx,rdi
  677776:	48 89 de             	mov    rsi,rbx
  677779:	48 8b 05 68 52 81 01 	mov    rax,QWORD PTR [rip+0x1815268]        # 1e8c9e8
  677780:	48 89 c7             	mov    rdi,rax
  677783:	b8 00 00 00 00       	mov    eax,0x0
  677788:	e8 ad aa e3 ff       	call   4b223a
  67778d:	eb 22                	jmp    6777b1
  67778f:	89 d3                	mov    ebx,edx
  677791:	49 89 c4             	mov    r12,rax
  677794:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  67779b:	48 89 c7             	mov    rdi,rax
  67779e:	e8 95 c6 00 00       	call   683e38
  6777a3:	4c 89 e0             	mov    rax,r12
  6777a6:	48 63 d3             	movsxd rdx,ebx
  6777a9:	48 89 c7             	mov    rdi,rax
  6777ac:	e8 77 40 dd ff       	call   44b828
  6777b1:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  6777b8:	48 89 c7             	mov    rdi,rax
  6777bb:	e8 78 c6 00 00       	call   683e38
  6777c0:	e9 d5 39 00 00       	jmp    67b19a
  6777c5:	e9 d0 39 00 00       	jmp    67b19a
  6777ca:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  6777d1:	00
  6777d2:	0f 84 aa 38 00 00    	je     67b082
  6777d8:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  6777df:	00
  6777e0:	0f 88 a2 38 00 00    	js     67b088
  6777e6:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  6777ed:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  6777f1:	0f b6 c0             	movzx  eax,al
  6777f4:	83 e8 0d             	sub    eax,0xd
  6777f7:	83 f8 01             	cmp    eax,0x1
  6777fa:	0f 87 8e 38 00 00    	ja     67b08e
  677800:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677807:	48 89 85 38 fc ff ff 	mov    QWORD PTR [rbp-0x3c8],rax
  67780e:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  677815:	48 89 c7             	mov    rdi,rax
  677818:	e8 4f c6 00 00       	call   683e6c
  67781d:	c7 85 44 fc ff ff 00 	mov    DWORD PTR [rbp-0x3bc],0x0
  677824:	00 00 00
  677827:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  67782e:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677835:	8b 40 2e             	mov    eax,DWORD PTR [rax+0x2e]
  677838:	b9 5c 01 00 00       	mov    ecx,0x15c
  67783d:	89 c6                	mov    esi,eax
  67783f:	48 8b 05 7a 58 81 01 	mov    rax,QWORD PTR [rip+0x181587a]        # 1e8d0c0
  677846:	48 89 c7             	mov    rdi,rax
  677849:	e8 9e 30 34 00       	call   9ba8ec
  67784e:	89 85 44 fc ff ff    	mov    DWORD PTR [rbp-0x3bc],eax
  677854:	83 bd 44 fc ff ff 00 	cmp    DWORD PTR [rbp-0x3bc],0x0
  67785b:	75 05                	jne    677862
  67785d:	e9 44 05 00 00       	jmp    677da6
  677862:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677869:	8b 40 2e             	mov    eax,DWORD PTR [rax+0x2e]
  67786c:	89 c6                	mov    esi,eax
  67786e:	48 8b 05 4b 58 81 01 	mov    rax,QWORD PTR [rip+0x181584b]        # 1e8d0c0
  677875:	48 89 c7             	mov    rdi,rax
  677878:	e8 79 31 34 00       	call   9ba9f6
  67787d:	8b 85 f0 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x910]
  677883:	85 c0                	test   eax,eax
  677885:	0f 85 1c 02 00 00    	jne    677aa7
  67788b:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  677891:	85 c0                	test   eax,eax
  677893:	0f 85 0e 02 00 00    	jne    677aa7
  677899:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  6778a0:	48 83 c0 08          	add    rax,0x8
  6778a4:	48 89 c7             	mov    rdi,rax
  6778a7:	e8 5f ef 8d 00       	call   f5680b
  6778ac:	89 85 54 fc ff ff    	mov    DWORD PTR [rbp-0x3ac],eax
  6778b2:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6778b9:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  6778bd:	3c ff                	cmp    al,0xff
  6778bf:	75 75                	jne    677936
  6778c1:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6778c8:	8b 48 2a             	mov    ecx,DWORD PTR [rax+0x2a]
  6778cb:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6778d2:	8b 50 26             	mov    edx,DWORD PTR [rax+0x26]
  6778d5:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6778dc:	48 8d 70 06          	lea    rsi,[rax+0x6]
  6778e0:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  6778e7:	48 8d 98 0c 01 00 00 	lea    rbx,[rax+0x10c]
  6778ee:	8b 85 54 fc ff ff    	mov    eax,DWORD PTR [rbp-0x3ac]
  6778f4:	89 4c 24 18          	mov    DWORD PTR [rsp+0x18],ecx
  6778f8:	89 54 24 10          	mov    DWORD PTR [rsp+0x10],edx
  6778fc:	48 89 74 24 08       	mov    QWORD PTR [rsp+0x8],rsi
  677901:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  677908:	41 b9 00 00 00 00    	mov    r9d,0x0
  67790e:	41 b8 00 00 00 00    	mov    r8d,0x0
  677914:	48 8d 0d cb 59 d3 00 	lea    rcx,[rip+0xd359cb]        # 13ad2e6
  67791b:	48 8d 15 c5 59 d3 00 	lea    rdx,[rip+0xd359c5]        # 13ad2e7
  677922:	48 89 de             	mov    rsi,rbx
  677925:	89 c7                	mov    edi,eax
  677927:	b8 00 00 00 00       	mov    eax,0x0
  67792c:	e8 e4 62 17 00       	call   7edc15
  677931:	e9 70 04 00 00       	jmp    677da6
  677936:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  67793d:	48 89 c7             	mov    rdi,rax
  677940:	e8 db 20 31 00       	call   989a20
  677945:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  67794c:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  677950:	0f b6 f0             	movzx  esi,al
  677953:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  67795a:	8b 48 2a             	mov    ecx,DWORD PTR [rax+0x2a]
  67795d:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677964:	8b 50 26             	mov    edx,DWORD PTR [rax+0x26]
  677967:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  67796e:	48 8d 58 06          	lea    rbx,[rax+0x6]
  677972:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677979:	41 89 f0             	mov    r8d,esi
  67797c:	48 89 de             	mov    rsi,rbx
  67797f:	48 89 c7             	mov    rdi,rax
  677982:	e8 b3 20 31 00       	call   989a3a
  677987:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  67798e:	8b 50 34             	mov    edx,DWORD PTR [rax+0x34]
  677991:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677998:	48 83 c0 38          	add    rax,0x38
  67799c:	48 89 c1             	mov    rcx,rax
  67799f:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  6779a6:	48 89 ce             	mov    rsi,rcx
  6779a9:	48 89 c7             	mov    rdi,rax
  6779ac:	e8 df 21 31 00       	call   989b90
  6779b1:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  6779b7:	83 bd 84 fb ff ff 00 	cmp    DWORD PTR [rbp-0x47c],0x0
  6779be:	74 4e                	je     677a0e
  6779c0:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6779c7:	8b 50 2a             	mov    edx,DWORD PTR [rax+0x2a]
  6779ca:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  6779d1:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  6779d4:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  6779db:	48 8d 59 06          	lea    rbx,[rcx+0x6]
  6779df:	89 d1                	mov    ecx,edx
  6779e1:	89 c2                	mov    edx,eax
  6779e3:	48 89 de             	mov    rsi,rbx
  6779e6:	48 8b 05 d3 56 81 01 	mov    rax,QWORD PTR [rip+0x18156d3]        # 1e8d0c0
  6779ed:	48 89 c7             	mov    rdi,rax
  6779f0:	e8 0f 24 31 00       	call   989e04
  6779f5:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  6779fc:	48 89 c6             	mov    rsi,rax
  6779ff:	48 8b 05 ba 56 81 01 	mov    rax,QWORD PTR [rip+0x18156ba]        # 1e8d0c0
  677a06:	48 89 c7             	mov    rdi,rax
  677a09:	e8 c8 23 31 00       	call   989dd6
  677a0e:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677a15:	48 89 c7             	mov    rdi,rax
  677a18:	e8 35 c4 00 00       	call   683e52
  677a1d:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677a24:	8b 7a 2a             	mov    edi,DWORD PTR [rdx+0x2a]
  677a27:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677a2e:	8b 4a 26             	mov    ecx,DWORD PTR [rdx+0x26]
  677a31:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677a38:	48 83 c2 06          	add    rdx,0x6
  677a3c:	48 8d 9d f0 f6 ff ff 	lea    rbx,[rbp-0x910]
  677a43:	48 8d b3 0c 01 00 00 	lea    rsi,[rbx+0x10c]
  677a4a:	8b 9d 54 fc ff ff    	mov    ebx,DWORD PTR [rbp-0x3ac]
  677a50:	89 04 24             	mov    DWORD PTR [rsp],eax
  677a53:	41 89 f9             	mov    r9d,edi
  677a56:	41 89 c8             	mov    r8d,ecx
  677a59:	48 89 d1             	mov    rcx,rdx
  677a5c:	48 8d 15 8c 58 d3 00 	lea    rdx,[rip+0xd3588c]        # 13ad2ef
  677a63:	89 df                	mov    edi,ebx
  677a65:	b8 00 00 00 00       	mov    eax,0x0
  677a6a:	e8 a6 61 17 00       	call   7edc15
  677a6f:	eb 22                	jmp    677a93
  677a71:	89 d3                	mov    ebx,edx
  677a73:	49 89 c4             	mov    r12,rax
  677a76:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677a7d:	48 89 c7             	mov    rdi,rax
  677a80:	e8 b3 c3 00 00       	call   683e38
  677a85:	4c 89 e0             	mov    rax,r12
  677a88:	48 63 d3             	movsxd rdx,ebx
  677a8b:	48 89 c7             	mov    rdi,rax
  677a8e:	e8 95 3d dd ff       	call   44b828
  677a93:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  677a9a:	48 89 c7             	mov    rdi,rax
  677a9d:	e8 96 c3 00 00       	call   683e38
  677aa2:	e9 f3 36 00 00       	jmp    67b19a
  677aa7:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  677aad:	85 c0                	test   eax,eax
  677aaf:	7e 0d                	jle    677abe
  677ab1:	8b 85 f4 f6 ff ff    	mov    eax,DWORD PTR [rbp-0x90c]
  677ab7:	3d 07 07 00 00       	cmp    eax,0x707
  677abc:	7e 05                	jle    677ac3
  677abe:	e9 e3 02 00 00       	jmp    677da6
  677ac3:	8b 95 f4 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x90c]
  677ac9:	48 8b 05 f8 69 81 01 	mov    rax,QWORD PTR [rip+0x18169f8]        # 1e8e4c8
  677ad0:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  677ad7:	89 d6                	mov    esi,edx
  677ad9:	48 89 c7             	mov    rdi,rax
  677adc:	e8 5b d4 e5 ff       	call   4d4f3c
  677ae1:	48 89 85 48 fc ff ff 	mov    QWORD PTR [rbp-0x3b8],rax
  677ae8:	48 83 bd 48 fc ff ff 	cmp    QWORD PTR [rbp-0x3b8],0x0
  677aef:	00
  677af0:	75 05                	jne    677af7
  677af2:	e9 af 02 00 00       	jmp    677da6
  677af7:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  677afe:	48 89 c7             	mov    rdi,rax
  677b01:	e8 c4 23 e4 ff       	call   4b9eca
  677b06:	8b 95 f0 f6 ff ff    	mov    edx,DWORD PTR [rbp-0x910]
  677b0c:	39 d0                	cmp    eax,edx
  677b0e:	0f 95 c0             	setne  al
  677b11:	84 c0                	test   al,al
  677b13:	74 05                	je     677b1a
  677b15:	e9 8c 02 00 00       	jmp    677da6
  677b1a:	48 8d 85 f0 f6 ff ff 	lea    rax,[rbp-0x910]
  677b21:	48 83 c0 08          	add    rax,0x8
  677b25:	48 89 c7             	mov    rdi,rax
  677b28:	e8 de ec 8d 00       	call   f5680b
  677b2d:	89 85 50 fc ff ff    	mov    DWORD PTR [rbp-0x3b0],eax
  677b33:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b3a:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  677b3e:	3c ff                	cmp    al,0xff
  677b40:	0f 85 d0 00 00 00    	jne    677c16
  677b46:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b4d:	8b 48 2a             	mov    ecx,DWORD PTR [rax+0x2a]
  677b50:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b57:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  677b5a:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677b61:	48 83 c2 06          	add    rdx,0x6
  677b65:	41 89 c8             	mov    r8d,ecx
  677b68:	89 c1                	mov    ecx,eax
  677b6a:	48 8d 35 87 57 d3 00 	lea    rsi,[rip+0xd35787]        # 13ad2f8
  677b71:	bf 04 00 00 00       	mov    edi,0x4
  677b76:	b8 00 00 00 00       	mov    eax,0x0
  677b7b:	e8 1c 87 8e 00       	call   f6029c
  677b80:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b87:	8b 58 2a             	mov    ebx,DWORD PTR [rax+0x2a]
  677b8a:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b91:	8b 48 26             	mov    ecx,DWORD PTR [rax+0x26]
  677b94:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677b9b:	48 8d 78 06          	lea    rdi,[rax+0x6]
  677b9f:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  677ba6:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  677bad:	48 8d b2 0c 01 00 00 	lea    rsi,[rdx+0x10c]
  677bb4:	8b 95 50 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3b0]
  677bba:	89 5c 24 30          	mov    DWORD PTR [rsp+0x30],ebx
  677bbe:	89 4c 24 28          	mov    DWORD PTR [rsp+0x28],ecx
  677bc2:	48 89 7c 24 20       	mov    QWORD PTR [rsp+0x20],rdi
  677bc7:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  677bce:	00
  677bcf:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  677bd6:	00
  677bd7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  677bde:	00
  677bdf:	48 8d 0d 00 57 d3 00 	lea    rcx,[rip+0xd35700]        # 13ad2e6
  677be6:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  677bea:	4c 8d 0d f6 56 d3 00 	lea    r9,[rip+0xd356f6]        # 13ad2e7
  677bf1:	41 b8 00 00 00 00    	mov    r8d,0x0
  677bf7:	48 89 f1             	mov    rcx,rsi
  677bfa:	48 89 c6             	mov    rsi,rax
  677bfd:	48 8b 05 e4 4d 81 01 	mov    rax,QWORD PTR [rip+0x1814de4]        # 1e8c9e8
  677c04:	48 89 c7             	mov    rdi,rax
  677c07:	b8 00 00 00 00       	mov    eax,0x0
  677c0c:	e8 29 a6 e3 ff       	call   4b223a
  677c11:	e9 90 01 00 00       	jmp    677da6
  677c16:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677c1d:	48 89 c7             	mov    rdi,rax
  677c20:	e8 fb 1d 31 00       	call   989a20
  677c25:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c2c:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  677c30:	0f b6 f0             	movzx  esi,al
  677c33:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c3a:	8b 48 2a             	mov    ecx,DWORD PTR [rax+0x2a]
  677c3d:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c44:	8b 50 26             	mov    edx,DWORD PTR [rax+0x26]
  677c47:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c4e:	48 8d 58 06          	lea    rbx,[rax+0x6]
  677c52:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677c59:	41 89 f0             	mov    r8d,esi
  677c5c:	48 89 de             	mov    rsi,rbx
  677c5f:	48 89 c7             	mov    rdi,rax
  677c62:	e8 d3 1d 31 00       	call   989a3a
  677c67:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c6e:	8b 50 34             	mov    edx,DWORD PTR [rax+0x34]
  677c71:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677c78:	48 83 c0 38          	add    rax,0x38
  677c7c:	48 89 c1             	mov    rcx,rax
  677c7f:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677c86:	48 89 ce             	mov    rsi,rcx
  677c89:	48 89 c7             	mov    rdi,rax
  677c8c:	e8 ff 1e 31 00       	call   989b90
  677c91:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  677c97:	83 bd 84 fb ff ff 00 	cmp    DWORD PTR [rbp-0x47c],0x0
  677c9e:	74 4e                	je     677cee
  677ca0:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677ca7:	8b 50 2a             	mov    edx,DWORD PTR [rax+0x2a]
  677caa:	48 8b 85 38 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3c8]
  677cb1:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  677cb4:	48 8b 8d 38 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c8]
  677cbb:	48 8d 59 06          	lea    rbx,[rcx+0x6]
  677cbf:	89 d1                	mov    ecx,edx
  677cc1:	89 c2                	mov    edx,eax
  677cc3:	48 89 de             	mov    rsi,rbx
  677cc6:	48 8b 05 f3 53 81 01 	mov    rax,QWORD PTR [rip+0x18153f3]        # 1e8d0c0
  677ccd:	48 89 c7             	mov    rdi,rax
  677cd0:	e8 2f 21 31 00       	call   989e04
  677cd5:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677cdc:	48 89 c6             	mov    rsi,rax
  677cdf:	48 8b 05 da 53 81 01 	mov    rax,QWORD PTR [rip+0x18153da]        # 1e8d0c0
  677ce6:	48 89 c7             	mov    rdi,rax
  677ce9:	e8 e8 20 31 00       	call   989dd6
  677cee:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677cf5:	48 89 c7             	mov    rdi,rax
  677cf8:	e8 55 c1 00 00       	call   683e52
  677cfd:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677d04:	8b 72 2a             	mov    esi,DWORD PTR [rdx+0x2a]
  677d07:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677d0e:	8b 4a 26             	mov    ecx,DWORD PTR [rdx+0x26]
  677d11:	48 8b 95 38 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c8]
  677d18:	4c 8d 42 06          	lea    r8,[rdx+0x6]
  677d1c:	48 8b 9d 48 fc ff ff 	mov    rbx,QWORD PTR [rbp-0x3b8]
  677d23:	48 8d 95 f0 f6 ff ff 	lea    rdx,[rbp-0x910]
  677d2a:	48 8d ba 0c 01 00 00 	lea    rdi,[rdx+0x10c]
  677d31:	8b 95 50 fc ff ff    	mov    edx,DWORD PTR [rbp-0x3b0]
  677d37:	89 44 24 18          	mov    DWORD PTR [rsp+0x18],eax
  677d3b:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  677d3f:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  677d43:	4c 89 04 24          	mov    QWORD PTR [rsp],r8
  677d47:	4c 8d 0d a1 55 d3 00 	lea    r9,[rip+0xd355a1]        # 13ad2ef
  677d4e:	41 b8 00 00 00 00    	mov    r8d,0x0
  677d54:	48 89 f9             	mov    rcx,rdi
  677d57:	48 89 de             	mov    rsi,rbx
  677d5a:	48 8b 05 87 4c 81 01 	mov    rax,QWORD PTR [rip+0x1814c87]        # 1e8c9e8
  677d61:	48 89 c7             	mov    rdi,rax
  677d64:	b8 00 00 00 00       	mov    eax,0x0
  677d69:	e8 cc a4 e3 ff       	call   4b223a
  677d6e:	eb 22                	jmp    677d92
  677d70:	89 d3                	mov    ebx,edx
  677d72:	49 89 c4             	mov    r12,rax
  677d75:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677d7c:	48 89 c7             	mov    rdi,rax
  677d7f:	e8 b4 c0 00 00       	call   683e38
  677d84:	4c 89 e0             	mov    rax,r12
  677d87:	48 63 d3             	movsxd rdx,ebx
  677d8a:	48 89 c7             	mov    rdi,rax
  677d8d:	e8 96 3a dd ff       	call   44b828
  677d92:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  677d99:	48 89 c7             	mov    rdi,rax
  677d9c:	e8 97 c0 00 00       	call   683e38
  677da1:	e9 f4 33 00 00       	jmp    67b19a
  677da6:	e9 ef 33 00 00       	jmp    67b19a
  677dab:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  677db2:	00
  677db3:	0f 84 db 32 00 00    	je     67b094
  677db9:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  677dc0:	48 83 f8 0e          	cmp    rax,0xe
  677dc4:	0f 86 d0 32 00 00    	jbe    67b09a
  677dca:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677dd1:	48 89 85 58 fc ff ff 	mov    QWORD PTR [rbp-0x3a8],rax
  677dd8:	e9 bd 33 00 00       	jmp    67b19a
  677ddd:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  677de4:	00
  677de5:	0f 84 b5 32 00 00    	je     67b0a0
  677deb:	48 81 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x707
  677df2:	07 07 00 00
  677df6:	0f 87 aa 32 00 00    	ja     67b0a6
  677dfc:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677e03:	89 c2                	mov    edx,eax
  677e05:	48 8b 05 bc 66 81 01 	mov    rax,QWORD PTR [rip+0x18166bc]        # 1e8e4c8
  677e0c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  677e13:	89 d6                	mov    esi,edx
  677e15:	48 89 c7             	mov    rdi,rax
  677e18:	e8 1f d1 e5 ff       	call   4d4f3c
  677e1d:	48 89 85 60 fc ff ff 	mov    QWORD PTR [rbp-0x3a0],rax
  677e24:	48 83 bd 60 fc ff ff 	cmp    QWORD PTR [rbp-0x3a0],0x0
  677e2b:	00
  677e2c:	0f 84 7a 32 00 00    	je     67b0ac
  677e32:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  677e39:	48 8b 95 60 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3a0]
  677e40:	48 81 c2 44 01 00 00 	add    rdx,0x144
  677e47:	48 89 c6             	mov    rsi,rax
  677e4a:	48 89 d7             	mov    rdi,rdx
  677e4d:	e8 96 35 dd ff       	call   44b3e8
  677e52:	e9 43 33 00 00       	jmp    67b19a
  677e57:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  677e5e:	00
  677e5f:	0f 84 4d 32 00 00    	je     67b0b2
  677e65:	48 81 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x707
  677e6c:	07 07 00 00
  677e70:	0f 87 42 32 00 00    	ja     67b0b8
  677e76:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677e7d:	89 c2                	mov    edx,eax
  677e7f:	48 8b 05 42 66 81 01 	mov    rax,QWORD PTR [rip+0x1816642]        # 1e8e4c8
  677e86:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  677e8d:	89 d6                	mov    esi,edx
  677e8f:	48 89 c7             	mov    rdi,rax
  677e92:	e8 a5 d0 e5 ff       	call   4d4f3c
  677e97:	48 89 85 68 fc ff ff 	mov    QWORD PTR [rbp-0x398],rax
  677e9e:	48 83 bd 68 fc ff ff 	cmp    QWORD PTR [rbp-0x398],0x0
  677ea5:	00
  677ea6:	0f 84 12 32 00 00    	je     67b0be
  677eac:	48 8b 85 68 fc ff ff 	mov    rax,QWORD PTR [rbp-0x398]
  677eb3:	0f b6 80 44 01 00 00 	movzx  eax,BYTE PTR [rax+0x144]
  677eba:	84 c0                	test   al,al
  677ebc:	0f 84 02 32 00 00    	je     67b0c4
  677ec2:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x1
  677ec9:	01
  677eca:	74 0a                	je     677ed6
  677ecc:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x3
  677ed3:	03
  677ed4:	75 07                	jne    677edd
  677ed6:	b8 01 00 00 00       	mov    eax,0x1
  677edb:	eb 05                	jmp    677ee2
  677edd:	b8 00 00 00 00       	mov    eax,0x0
  677ee2:	0f b6 d0             	movzx  edx,al
  677ee5:	48 8b 85 68 fc ff ff 	mov    rax,QWORD PTR [rbp-0x398]
  677eec:	89 d6                	mov    esi,edx
  677eee:	48 89 c7             	mov    rdi,rax
  677ef1:	e8 5e ee e6 ff       	call   4e6d54
  677ef6:	e9 9f 32 00 00       	jmp    67b19a
  677efb:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677f02:	48 89 85 70 fc ff ff 	mov    QWORD PTR [rbp-0x390],rax
  677f09:	48 8b 85 70 fc ff ff 	mov    rax,QWORD PTR [rbp-0x390]
  677f10:	8b 40 22             	mov    eax,DWORD PTR [rax+0x22]
  677f13:	48 8b 95 70 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x390]
  677f1a:	48 83 c2 26          	add    rdx,0x26
  677f1e:	48 8b 8d 70 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x390]
  677f25:	48 8d 59 02          	lea    rbx,[rcx+0x2]
  677f29:	89 c1                	mov    ecx,eax
  677f2b:	48 89 de             	mov    rsi,rbx
  677f2e:	48 8b 05 93 65 81 01 	mov    rax,QWORD PTR [rip+0x1816593]        # 1e8e4c8
  677f35:	48 8d b8 d0 ee 12 00 	lea    rdi,[rax+0x12eed0]
  677f3c:	e8 2b b5 33 00       	call   9b346c
  677f41:	e9 54 32 00 00       	jmp    67b19a
  677f46:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  677f4d:	00
  677f4e:	0f 84 76 31 00 00    	je     67b0ca
  677f54:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677f5b:	48 89 85 78 fc ff ff 	mov    QWORD PTR [rbp-0x388],rax
  677f62:	48 8b 95 78 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x388]
  677f69:	48 8b 85 f8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1008]
  677f70:	48 89 d6             	mov    rsi,rdx
  677f73:	48 89 c7             	mov    rdi,rax
  677f76:	e8 43 5d 00 00       	call   67dcbe
  677f7b:	85 c0                	test   eax,eax
  677f7d:	0f 95 c0             	setne  al
  677f80:	84 c0                	test   al,al
  677f82:	0f 84 48 31 00 00    	je     67b0d0
  677f88:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  677f8f:	00 00 00
  677f92:	e9 03 32 00 00       	jmp    67b19a
  677f97:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  677f9e:	00
  677f9f:	0f 84 31 31 00 00    	je     67b0d6
  677fa5:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  677fac:	48 89 85 80 fc ff ff 	mov    QWORD PTR [rbp-0x380],rax
  677fb3:	48 8b 95 80 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x380]
  677fba:	48 8b 85 f8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1008]
  677fc1:	48 89 d6             	mov    rsi,rdx
  677fc4:	48 89 c7             	mov    rdi,rax
  677fc7:	e8 6a 5e 00 00       	call   67de36
  677fcc:	85 c0                	test   eax,eax
  677fce:	0f 95 c0             	setne  al
  677fd1:	84 c0                	test   al,al
  677fd3:	0f 84 03 31 00 00    	je     67b0dc
  677fd9:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  677fe0:	00 00 00
  677fe3:	e9 b2 31 00 00       	jmp    67b19a
  677fe8:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  677fef:	00
  677ff0:	0f 84 ec 30 00 00    	je     67b0e2
  677ff6:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  677ffd:	48 89 85 90 fc ff ff 	mov    QWORD PTR [rbp-0x370],rax
  678004:	48 8b 85 90 fc ff ff 	mov    rax,QWORD PTR [rbp-0x370]
  67800b:	48 89 c6             	mov    rsi,rax
  67800e:	48 8b 05 b3 64 81 01 	mov    rax,QWORD PTR [rip+0x18164b3]        # 1e8e4c8
  678015:	48 8d 78 28          	lea    rdi,[rax+0x28]
  678019:	e8 60 65 e5 ff       	call   4ce57e
  67801e:	48 89 85 88 fc ff ff 	mov    QWORD PTR [rbp-0x378],rax
  678025:	48 83 bd 88 fc ff ff 	cmp    QWORD PTR [rbp-0x378],0x0
  67802c:	00
  67802d:	0f 84 eb 00 00 00    	je     67811e
  678033:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67803a:	89 c2                	mov    edx,eax
  67803c:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  678043:	89 90 4c 03 00 00    	mov    DWORD PTR [rax+0x34c],edx
  678049:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  678050:	ba 01 00 00 00       	mov    edx,0x1
  678055:	be 00 00 20 00       	mov    esi,0x200000
  67805a:	48 89 c7             	mov    rdi,rax
  67805d:	e8 46 4e e6 ff       	call   4dcea8
  678062:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  678069:	be 00 80 00 00       	mov    esi,0x8000
  67806e:	48 89 c7             	mov    rdi,rax
  678071:	e8 42 c9 e5 ff       	call   4d49b8
  678076:	85 c0                	test   eax,eax
  678078:	0f 95 c0             	setne  al
  67807b:	84 c0                	test   al,al
  67807d:	74 19                	je     678098
  67807f:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  678086:	ba 01 00 00 00       	mov    edx,0x1
  67808b:	be 00 00 01 00       	mov    esi,0x10000
  678090:	48 89 c7             	mov    rdi,rax
  678093:	e8 10 4e e6 ff       	call   4dcea8
  678098:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  67809f:	be 00 00 04 00       	mov    esi,0x40000
  6780a4:	48 89 c7             	mov    rdi,rax
  6780a7:	e8 0c c9 e5 ff       	call   4d49b8
  6780ac:	85 c0                	test   eax,eax
  6780ae:	0f 95 c0             	setne  al
  6780b1:	84 c0                	test   al,al
  6780b3:	74 19                	je     6780ce
  6780b5:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  6780bc:	ba 01 00 00 00       	mov    edx,0x1
  6780c1:	be 00 00 08 00       	mov    esi,0x80000
  6780c6:	48 89 c7             	mov    rdi,rax
  6780c9:	e8 da 4d e6 ff       	call   4dcea8
  6780ce:	48 8b 85 90 fc ff ff 	mov    rax,QWORD PTR [rbp-0x370]
  6780d5:	48 89 c2             	mov    rdx,rax
  6780d8:	48 8d 35 51 52 d3 00 	lea    rsi,[rip+0xd35251]        # 13ad330
  6780df:	bf 06 00 00 00       	mov    edi,0x6
  6780e4:	b8 00 00 00 00       	mov    eax,0x0
  6780e9:	e8 ae 81 8e 00       	call   f6029c
  6780ee:	48 8b 85 88 fc ff ff 	mov    rax,QWORD PTR [rbp-0x378]
  6780f5:	48 89 c7             	mov    rdi,rax
  6780f8:	e8 df 1d e4 ff       	call   4b9edc
  6780fd:	89 c6                	mov    esi,eax
  6780ff:	48 8b 05 c2 63 81 01 	mov    rax,QWORD PTR [rip+0x18163c2]        # 1e8e4c8
  678106:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67810a:	e8 41 3a e5 ff       	call   4cbb50
  67810f:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  678116:	00 00 00
  678119:	e9 7c 30 00 00       	jmp    67b19a
  67811e:	48 8b 85 90 fc ff ff 	mov    rax,QWORD PTR [rbp-0x370]
  678125:	48 89 c2             	mov    rdx,rax
  678128:	48 8d 35 21 52 d3 00 	lea    rsi,[rip+0xd35221]        # 13ad350
  67812f:	bf 06 00 00 00       	mov    edi,0x6
  678134:	b8 00 00 00 00       	mov    eax,0x0
  678139:	e8 5e 81 8e 00       	call   f6029c
  67813e:	e9 57 30 00 00       	jmp    67b19a
  678143:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67814a:	48 89 85 98 fc ff ff 	mov    QWORD PTR [rbp-0x368],rax
  678151:	48 8b 85 98 fc ff ff 	mov    rax,QWORD PTR [rbp-0x368]
  678158:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  67815b:	48 8b 05 66 63 81 01 	mov    rax,QWORD PTR [rip+0x1816366]        # 1e8e4c8
  678162:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  678169:	89 d6                	mov    esi,edx
  67816b:	48 89 c7             	mov    rdi,rax
  67816e:	e8 bb 32 e4 ff       	call   4bb42e
  678173:	48 89 85 a0 fc ff ff 	mov    QWORD PTR [rbp-0x360],rax
  67817a:	48 8b 85 98 fc ff ff 	mov    rax,QWORD PTR [rbp-0x368]
  678181:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  678184:	48 8b 05 3d 63 81 01 	mov    rax,QWORD PTR [rip+0x181633d]        # 1e8e4c8
  67818b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  678192:	89 d6                	mov    esi,edx
  678194:	48 89 c7             	mov    rdi,rax
  678197:	e8 92 32 e4 ff       	call   4bb42e
  67819c:	48 89 85 a8 fc ff ff 	mov    QWORD PTR [rbp-0x358],rax
  6781a3:	48 83 bd a0 fc ff ff 	cmp    QWORD PTR [rbp-0x360],0x0
  6781aa:	00
  6781ab:	74 4a                	je     6781f7
  6781ad:	48 83 bd a8 fc ff ff 	cmp    QWORD PTR [rbp-0x358],0x0
  6781b4:	00
  6781b5:	74 40                	je     6781f7
  6781b7:	48 8b 85 a0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x360]
  6781be:	48 89 c7             	mov    rdi,rax
  6781c1:	e8 04 1d e4 ff       	call   4b9eca
  6781c6:	48 8b 95 98 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x368]
  6781cd:	8b 12                	mov    edx,DWORD PTR [rdx]
  6781cf:	39 d0                	cmp    eax,edx
  6781d1:	75 24                	jne    6781f7
  6781d3:	48 8b 85 a8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x358]
  6781da:	48 89 c7             	mov    rdi,rax
  6781dd:	e8 e8 1c e4 ff       	call   4b9eca
  6781e2:	48 8b 95 98 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x368]
  6781e9:	8b 52 04             	mov    edx,DWORD PTR [rdx+0x4]
  6781ec:	39 d0                	cmp    eax,edx
  6781ee:	75 07                	jne    6781f7
  6781f0:	b8 01 00 00 00       	mov    eax,0x1
  6781f5:	eb 05                	jmp    6781fc
  6781f7:	b8 00 00 00 00       	mov    eax,0x0
  6781fc:	84 c0                	test   al,al
  6781fe:	0f 84 e4 2e 00 00    	je     67b0e8
  678204:	48 8b 85 a0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x360]
  67820b:	48 89 c7             	mov    rdi,rax
  67820e:	e8 81 79 f8 ff       	call   5ffb94
  678213:	48 89 85 b0 fc ff ff 	mov    QWORD PTR [rbp-0x350],rax
  67821a:	48 8b 85 a8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x358]
  678221:	48 89 c7             	mov    rdi,rax
  678224:	e8 6b 79 f8 ff       	call   5ffb94
  678229:	48 89 85 b8 fc ff ff 	mov    QWORD PTR [rbp-0x348],rax
  678230:	48 83 bd b0 fc ff ff 	cmp    QWORD PTR [rbp-0x350],0x0
  678237:	00
  678238:	74 43                	je     67827d
  67823a:	48 83 bd b8 fc ff ff 	cmp    QWORD PTR [rbp-0x348],0x0
  678241:	00
  678242:	74 39                	je     67827d
  678244:	48 8b 85 b0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x350]
  67824b:	48 05 28 5f 00 00    	add    rax,0x5f28
  678251:	48 89 c7             	mov    rdi,rax
  678254:	e8 ed 32 ec ff       	call   53b546
  678259:	48 89 c3             	mov    rbx,rax
  67825c:	48 8b 85 b8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x348]
  678263:	48 05 28 5f 00 00    	add    rax,0x5f28
  678269:	48 89 c7             	mov    rdi,rax
  67826c:	e8 d5 32 ec ff       	call   53b546
  678271:	48 39 c3             	cmp    rbx,rax
  678274:	75 07                	jne    67827d
  678276:	b8 01 00 00 00       	mov    eax,0x1
  67827b:	eb 05                	jmp    678282
  67827d:	b8 00 00 00 00       	mov    eax,0x0
  678282:	84 c0                	test   al,al
  678284:	0f 84 64 2e 00 00    	je     67b0ee
  67828a:	48 8b 85 b0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x350]
  678291:	48 05 28 5f 00 00    	add    rax,0x5f28
  678297:	48 89 c7             	mov    rdi,rax
  67829a:	e8 a7 32 ec ff       	call   53b546
  67829f:	48 89 85 c0 fc ff ff 	mov    QWORD PTR [rbp-0x340],rax
  6782a6:	48 83 bd c0 fc ff ff 	cmp    QWORD PTR [rbp-0x340],0x0
  6782ad:	00
  6782ae:	0f 84 40 2e 00 00    	je     67b0f4
  6782b4:	48 8b 85 b0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x350]
  6782bb:	48 89 c7             	mov    rdi,rax
  6782be:	e8 07 1c e4 ff       	call   4b9eca
  6782c3:	89 c2                	mov    edx,eax
  6782c5:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  6782cc:	89 d6                	mov    esi,edx
  6782ce:	48 89 c7             	mov    rdi,rax
  6782d1:	e8 3c 31 ed ff       	call   54b412
  6782d6:	89 85 c8 fc ff ff    	mov    DWORD PTR [rbp-0x338],eax
  6782dc:	48 8b 85 b8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x348]
  6782e3:	48 89 c7             	mov    rdi,rax
  6782e6:	e8 df 1b e4 ff       	call   4b9eca
  6782eb:	89 c2                	mov    edx,eax
  6782ed:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  6782f4:	89 d6                	mov    esi,edx
  6782f6:	48 89 c7             	mov    rdi,rax
  6782f9:	e8 14 31 ed ff       	call   54b412
  6782fe:	89 85 cc fc ff ff    	mov    DWORD PTR [rbp-0x334],eax
  678304:	48 8b 85 98 fc ff ff 	mov    rax,QWORD PTR [rbp-0x368]
  67830b:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  67830f:	0f b6 c8             	movzx  ecx,al
  678312:	8b 95 cc fc ff ff    	mov    edx,DWORD PTR [rbp-0x334]
  678318:	8b 9d c8 fc ff ff    	mov    ebx,DWORD PTR [rbp-0x338]
  67831e:	48 8b 85 c0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x340]
  678325:	89 de                	mov    esi,ebx
  678327:	48 89 c7             	mov    rdi,rax
  67832a:	e8 61 31 ed ff       	call   54b490
  67832f:	e9 66 2e 00 00       	jmp    67b19a
  678334:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67833b:	48 89 85 d0 fc ff ff 	mov    QWORD PTR [rbp-0x330],rax
  678342:	48 8b 85 d0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x330]
  678349:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  67834c:	48 8b 05 75 61 81 01 	mov    rax,QWORD PTR [rip+0x1816175]        # 1e8e4c8
  678353:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  67835a:	89 d6                	mov    esi,edx
  67835c:	48 89 c7             	mov    rdi,rax
  67835f:	e8 ca 30 e4 ff       	call   4bb42e
  678364:	48 89 85 d8 fc ff ff 	mov    QWORD PTR [rbp-0x328],rax
  67836b:	48 8b 85 d0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x330]
  678372:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  678375:	48 8b 05 4c 61 81 01 	mov    rax,QWORD PTR [rip+0x181614c]        # 1e8e4c8
  67837c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  678383:	89 d6                	mov    esi,edx
  678385:	48 89 c7             	mov    rdi,rax
  678388:	e8 a1 30 e4 ff       	call   4bb42e
  67838d:	48 89 85 e0 fc ff ff 	mov    QWORD PTR [rbp-0x320],rax
  678394:	48 83 bd d8 fc ff ff 	cmp    QWORD PTR [rbp-0x328],0x0
  67839b:	00
  67839c:	74 4a                	je     6783e8
  67839e:	48 83 bd e0 fc ff ff 	cmp    QWORD PTR [rbp-0x320],0x0
  6783a5:	00
  6783a6:	74 40                	je     6783e8
  6783a8:	48 8b 85 d8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x328]
  6783af:	48 89 c7             	mov    rdi,rax
  6783b2:	e8 13 1b e4 ff       	call   4b9eca
  6783b7:	48 8b 95 d0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x330]
  6783be:	8b 12                	mov    edx,DWORD PTR [rdx]
  6783c0:	39 d0                	cmp    eax,edx
  6783c2:	75 24                	jne    6783e8
  6783c4:	48 8b 85 e0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x320]
  6783cb:	48 89 c7             	mov    rdi,rax
  6783ce:	e8 f7 1a e4 ff       	call   4b9eca
  6783d3:	48 8b 95 d0 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x330]
  6783da:	8b 52 04             	mov    edx,DWORD PTR [rdx+0x4]
  6783dd:	39 d0                	cmp    eax,edx
  6783df:	75 07                	jne    6783e8
  6783e1:	b8 01 00 00 00       	mov    eax,0x1
  6783e6:	eb 05                	jmp    6783ed
  6783e8:	b8 00 00 00 00       	mov    eax,0x0
  6783ed:	84 c0                	test   al,al
  6783ef:	0f 84 05 2d 00 00    	je     67b0fa
  6783f5:	48 8b 85 d8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x328]
  6783fc:	48 89 c7             	mov    rdi,rax
  6783ff:	e8 90 77 f8 ff       	call   5ffb94
  678404:	48 89 85 e8 fc ff ff 	mov    QWORD PTR [rbp-0x318],rax
  67840b:	48 8b 85 e0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x320]
  678412:	48 89 c7             	mov    rdi,rax
  678415:	e8 7a 77 f8 ff       	call   5ffb94
  67841a:	48 89 85 f0 fc ff ff 	mov    QWORD PTR [rbp-0x310],rax
  678421:	48 83 bd e8 fc ff ff 	cmp    QWORD PTR [rbp-0x318],0x0
  678428:	00
  678429:	74 43                	je     67846e
  67842b:	48 83 bd f0 fc ff ff 	cmp    QWORD PTR [rbp-0x310],0x0
  678432:	00
  678433:	74 39                	je     67846e
  678435:	48 8b 85 e8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x318]
  67843c:	48 05 28 5f 00 00    	add    rax,0x5f28
  678442:	48 89 c7             	mov    rdi,rax
  678445:	e8 fc 30 ec ff       	call   53b546
  67844a:	48 89 c3             	mov    rbx,rax
  67844d:	48 8b 85 f0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x310]
  678454:	48 05 28 5f 00 00    	add    rax,0x5f28
  67845a:	48 89 c7             	mov    rdi,rax
  67845d:	e8 e4 30 ec ff       	call   53b546
  678462:	48 39 c3             	cmp    rbx,rax
  678465:	75 07                	jne    67846e
  678467:	b8 01 00 00 00       	mov    eax,0x1
  67846c:	eb 05                	jmp    678473
  67846e:	b8 00 00 00 00       	mov    eax,0x0
  678473:	84 c0                	test   al,al
  678475:	0f 84 85 2c 00 00    	je     67b100
  67847b:	48 8b 85 e8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x318]
  678482:	48 05 28 5f 00 00    	add    rax,0x5f28
  678488:	48 89 c7             	mov    rdi,rax
  67848b:	e8 b6 30 ec ff       	call   53b546
  678490:	48 89 85 f8 fc ff ff 	mov    QWORD PTR [rbp-0x308],rax
  678497:	48 83 bd f8 fc ff ff 	cmp    QWORD PTR [rbp-0x308],0x0
  67849e:	00
  67849f:	0f 84 61 2c 00 00    	je     67b106
  6784a5:	48 8b 85 e8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x318]
  6784ac:	48 89 c7             	mov    rdi,rax
  6784af:	e8 16 1a e4 ff       	call   4b9eca
  6784b4:	89 c2                	mov    edx,eax
  6784b6:	48 8b 85 f8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x308]
  6784bd:	89 d6                	mov    esi,edx
  6784bf:	48 89 c7             	mov    rdi,rax
  6784c2:	e8 4b 2f ed ff       	call   54b412
  6784c7:	89 85 00 fd ff ff    	mov    DWORD PTR [rbp-0x300],eax
  6784cd:	48 8b 85 f0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x310]
  6784d4:	48 89 c7             	mov    rdi,rax
  6784d7:	e8 ee 19 e4 ff       	call   4b9eca
  6784dc:	89 c2                	mov    edx,eax
  6784de:	48 8b 85 f8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x308]
  6784e5:	89 d6                	mov    esi,edx
  6784e7:	48 89 c7             	mov    rdi,rax
  6784ea:	e8 23 2f ed ff       	call   54b412
  6784ef:	89 85 04 fd ff ff    	mov    DWORD PTR [rbp-0x2fc],eax
  6784f5:	48 8b 85 d0 fc ff ff 	mov    rax,QWORD PTR [rbp-0x330]
  6784fc:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  6784ff:	8b 95 04 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2fc]
  678505:	8b 9d 00 fd ff ff    	mov    ebx,DWORD PTR [rbp-0x300]
  67850b:	48 8b 85 f8 fc ff ff 	mov    rax,QWORD PTR [rbp-0x308]
  678512:	89 de                	mov    esi,ebx
  678514:	48 89 c7             	mov    rdi,rax
  678517:	e8 34 30 ed ff       	call   54b550
  67851c:	e9 79 2c 00 00       	jmp    67b19a
  678521:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678528:	48 89 c7             	mov    rdi,rax
  67852b:	e8 6a 43 1a 00       	call   81c89a
  678530:	e9 65 2c 00 00       	jmp    67b19a
  678535:	48 81 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x707
  67853c:	07 07 00 00
  678540:	0f 87 c6 2b 00 00    	ja     67b10c
  678546:	48 c7 85 08 fd ff ff 	mov    QWORD PTR [rbp-0x2f8],0x0
  67854d:	00 00 00 00
  678551:	48 c7 85 10 fd ff ff 	mov    QWORD PTR [rbp-0x2f0],0x0
  678558:	00 00 00 00
  67855c:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678563:	89 c2                	mov    edx,eax
  678565:	48 8b 05 5c 5f 81 01 	mov    rax,QWORD PTR [rip+0x1815f5c]        # 1e8e4c8
  67856c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  678573:	89 d6                	mov    esi,edx
  678575:	48 89 c7             	mov    rdi,rax
  678578:	e8 bf c9 e5 ff       	call   4d4f3c
  67857d:	48 89 85 08 fd ff ff 	mov    QWORD PTR [rbp-0x2f8],rax
  678584:	48 83 bd 08 fd ff ff 	cmp    QWORD PTR [rbp-0x2f8],0x0
  67858b:	00
  67858c:	74 37                	je     6785c5
  67858e:	48 8b 85 08 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f8]
  678595:	be 00 20 00 00       	mov    esi,0x2000
  67859a:	48 89 c7             	mov    rdi,rax
  67859d:	e8 16 c4 e5 ff       	call   4d49b8
  6785a2:	85 c0                	test   eax,eax
  6785a4:	75 18                	jne    6785be
  6785a6:	48 8b 85 08 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f8]
  6785ad:	be 08 00 00 00       	mov    esi,0x8
  6785b2:	48 89 c7             	mov    rdi,rax
  6785b5:	e8 fe c3 e5 ff       	call   4d49b8
  6785ba:	85 c0                	test   eax,eax
  6785bc:	74 07                	je     6785c5
  6785be:	b8 01 00 00 00       	mov    eax,0x1
  6785c3:	eb 05                	jmp    6785ca
  6785c5:	b8 00 00 00 00       	mov    eax,0x0
  6785ca:	84 c0                	test   al,al
  6785cc:	0f 84 40 2b 00 00    	je     67b112
  6785d2:	48 8b 85 08 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f8]
  6785d9:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  6785df:	48 8b 05 e2 5e 81 01 	mov    rax,QWORD PTR [rip+0x1815ee2]        # 1e8e4c8
  6785e6:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6785ed:	89 d6                	mov    esi,edx
  6785ef:	48 89 c7             	mov    rdi,rax
  6785f2:	e8 37 2e e4 ff       	call   4bb42e
  6785f7:	48 89 85 10 fd ff ff 	mov    QWORD PTR [rbp-0x2f0],rax
  6785fe:	48 83 bd 10 fd ff ff 	cmp    QWORD PTR [rbp-0x2f0],0x0
  678605:	00
  678606:	0f 84 0c 2b 00 00    	je     67b118
  67860c:	48 8b 85 10 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f0]
  678613:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  67861a:	98                   	cwde
  67861b:	89 85 18 fd ff ff    	mov    DWORD PTR [rbp-0x2e8],eax
  678621:	48 8b 85 08 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f8]
  678628:	be 07 00 00 00       	mov    esi,0x7
  67862d:	48 89 c7             	mov    rdi,rax
  678630:	e8 c5 c4 e6 ff       	call   4e4afa
  678635:	89 85 1c fd ff ff    	mov    DWORD PTR [rbp-0x2e4],eax
  67863b:	8b 85 18 fd ff ff    	mov    eax,DWORD PTR [rbp-0x2e8]
  678641:	3b 85 1c fd ff ff    	cmp    eax,DWORD PTR [rbp-0x2e4]
  678647:	0f 8e ce 2a 00 00    	jle    67b11b
  67864d:	8b 95 18 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2e8]
  678653:	48 8b 85 08 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2f8]
  67865a:	be 07 00 00 00       	mov    esi,0x7
  67865f:	48 89 c7             	mov    rdi,rax
  678662:	e8 d7 c6 e6 ff       	call   4e4d3e
  678667:	e9 2e 2b 00 00       	jmp    67b19a
  67866c:	48 8b 05 f5 58 81 01 	mov    rax,QWORD PTR [rip+0x18158f5]        # 1e8df68
  678673:	48 89 c7             	mov    rdi,rax
  678676:	e8 45 b8 00 00       	call   683ec0
  67867b:	48 89 c1             	mov    rcx,rax
  67867e:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678685:	ba 40 00 00 00       	mov    edx,0x40
  67868a:	48 89 ce             	mov    rsi,rcx
  67868d:	48 89 c7             	mov    rdi,rax
  678690:	e8 33 39 dd ff       	call   44bfc8
  678695:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  67869c:	00 00 00
  67869f:	e9 f6 2a 00 00       	jmp    67b19a
  6786a4:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  6786ab:	ba 80 00 00 00       	mov    edx,0x80
  6786b0:	48 89 c6             	mov    rsi,rax
  6786b3:	48 8b 05 0e 5e 81 01 	mov    rax,QWORD PTR [rip+0x1815e0e]        # 1e8e4c8
  6786ba:	48 8d b8 c0 2b 17 00 	lea    rdi,[rax+0x172bc0]
  6786c1:	e8 02 39 dd ff       	call   44bfc8
  6786c6:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  6786cd:	00 00 00
  6786d0:	e9 c5 2a 00 00       	jmp    67b19a
  6786d5:	48 c7 85 20 fd ff ff 	mov    QWORD PTR [rbp-0x2e0],0x0
  6786dc:	00 00 00 00
  6786e0:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  6786e7:	89 c2                	mov    edx,eax
  6786e9:	48 8b 05 d8 5d 81 01 	mov    rax,QWORD PTR [rip+0x1815dd8]        # 1e8e4c8
  6786f0:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6786f7:	89 d6                	mov    esi,edx
  6786f9:	48 89 c7             	mov    rdi,rax
  6786fc:	e8 3b c8 e5 ff       	call   4d4f3c
  678701:	48 89 85 20 fd ff ff 	mov    QWORD PTR [rbp-0x2e0],rax
  678708:	48 83 bd 20 fd ff ff 	cmp    QWORD PTR [rbp-0x2e0],0x0
  67870f:	00
  678710:	74 1f                	je     678731
  678712:	48 8b 85 20 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2e0]
  678719:	be 00 20 00 00       	mov    esi,0x2000
  67871e:	48 89 c7             	mov    rdi,rax
  678721:	e8 92 c2 e5 ff       	call   4d49b8
  678726:	85 c0                	test   eax,eax
  678728:	74 07                	je     678731
  67872a:	b8 01 00 00 00       	mov    eax,0x1
  67872f:	eb 05                	jmp    678736
  678731:	b8 00 00 00 00       	mov    eax,0x0
  678736:	84 c0                	test   al,al
  678738:	0f 84 e0 29 00 00    	je     67b11e
  67873e:	48 8b 85 20 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2e0]
  678745:	48 05 28 73 08 00    	add    rax,0x87328
  67874b:	48 89 c7             	mov    rdi,rax
  67874e:	e8 b9 d1 27 00       	call   8f590c
  678753:	e9 42 2a 00 00       	jmp    67b19a
  678758:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  67875f:	00
  678760:	0f 84 bb 29 00 00    	je     67b121
  678766:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67876d:	48 89 85 28 fd ff ff 	mov    QWORD PTR [rbp-0x2d8],rax
  678774:	48 8b 85 28 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d8]
  67877b:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  67877e:	89 85 30 fd ff ff    	mov    DWORD PTR [rbp-0x2d0],eax
  678784:	48 8b 85 28 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d8]
  67878b:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  67878e:	89 85 34 fd ff ff    	mov    DWORD PTR [rbp-0x2cc],eax
  678794:	48 8b 05 2d 5d 81 01 	mov    rax,QWORD PTR [rip+0x1815d2d]        # 1e8e4c8
  67879b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6787a2:	8b 95 30 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2d0]
  6787a8:	89 d6                	mov    esi,edx
  6787aa:	48 89 c7             	mov    rdi,rax
  6787ad:	e8 8a c7 e5 ff       	call   4d4f3c
  6787b2:	48 89 85 38 fd ff ff 	mov    QWORD PTR [rbp-0x2c8],rax
  6787b9:	48 83 bd 38 fd ff ff 	cmp    QWORD PTR [rbp-0x2c8],0x0
  6787c0:	00
  6787c1:	74 20                	je     6787e3
  6787c3:	48 8b 85 38 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c8]
  6787ca:	48 89 c7             	mov    rdi,rax
  6787cd:	e8 f8 16 e4 ff       	call   4b9eca
  6787d2:	8b 95 34 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2cc]
  6787d8:	39 d0                	cmp    eax,edx
  6787da:	75 07                	jne    6787e3
  6787dc:	b8 01 00 00 00       	mov    eax,0x1
  6787e1:	eb 05                	jmp    6787e8
  6787e3:	b8 00 00 00 00       	mov    eax,0x0
  6787e8:	84 c0                	test   al,al
  6787ea:	0f 84 34 29 00 00    	je     67b124
  6787f0:	48 8b 85 28 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d8]
  6787f7:	8b 40 12             	mov    eax,DWORD PTR [rax+0x12]
  6787fa:	c1 e0 05             	shl    eax,0x5
  6787fd:	89 c3                	mov    ebx,eax
  6787ff:	48 8b 85 28 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d8]
  678806:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  678809:	c1 e0 05             	shl    eax,0x5
  67880c:	89 c1                	mov    ecx,eax
  67880e:	48 8b 85 28 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2d8]
  678815:	8b 50 0a             	mov    edx,DWORD PTR [rax+0xa]
  678818:	48 8b 85 38 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c8]
  67881f:	41 b9 00 00 00 00    	mov    r9d,0x0
  678825:	41 89 d8             	mov    r8d,ebx
  678828:	48 89 c6             	mov    rsi,rax
  67882b:	48 8b 05 b6 41 81 01 	mov    rax,QWORD PTR [rip+0x18141b6]        # 1e8c9e8
  678832:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  678839:	e8 9c 7e fc ff       	call   6406da
  67883e:	e9 57 29 00 00       	jmp    67b19a
  678843:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  67884a:	00
  67884b:	0f 84 d6 28 00 00    	je     67b127
  678851:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678858:	48 89 85 40 fd ff ff 	mov    QWORD PTR [rbp-0x2c0],rax
  67885f:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  678866:	8b 50 02             	mov    edx,DWORD PTR [rax+0x2]
  678869:	48 8b 05 58 5c 81 01 	mov    rax,QWORD PTR [rip+0x1815c58]        # 1e8e4c8
  678870:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  678877:	89 d6                	mov    esi,edx
  678879:	48 89 c7             	mov    rdi,rax
  67887c:	e8 bb c6 e5 ff       	call   4d4f3c
  678881:	48 89 85 48 fd ff ff 	mov    QWORD PTR [rbp-0x2b8],rax
  678888:	48 83 bd 48 fd ff ff 	cmp    QWORD PTR [rbp-0x2b8],0x0
  67888f:	00
  678890:	74 24                	je     6788b6
  678892:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  678899:	48 89 c7             	mov    rdi,rax
  67889c:	e8 29 16 e4 ff       	call   4b9eca
  6788a1:	48 8b 95 40 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x2c0]
  6788a8:	8b 52 06             	mov    edx,DWORD PTR [rdx+0x6]
  6788ab:	39 d0                	cmp    eax,edx
  6788ad:	75 07                	jne    6788b6
  6788af:	b8 01 00 00 00       	mov    eax,0x1
  6788b4:	eb 05                	jmp    6788bb
  6788b6:	b8 00 00 00 00       	mov    eax,0x0
  6788bb:	84 c0                	test   al,al
  6788bd:	0f 84 67 28 00 00    	je     67b12a
  6788c3:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  6788ca:	48 83 c0 4e          	add    rax,0x4e
  6788ce:	48 89 c7             	mov    rdi,rax
  6788d1:	e8 35 df 8d 00       	call   f5680b
  6788d6:	89 85 54 fd ff ff    	mov    DWORD PTR [rbp-0x2ac],eax
  6788dc:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  6788e3:	44 8b 40 2a          	mov    r8d,DWORD PTR [rax+0x2a]
  6788e7:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  6788ee:	8b 78 16             	mov    edi,DWORD PTR [rax+0x16]
  6788f1:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  6788f8:	8b 70 12             	mov    esi,DWORD PTR [rax+0x12]
  6788fb:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  678902:	8b 58 0e             	mov    ebx,DWORD PTR [rax+0xe]
  678905:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  67890c:	8b 48 0a             	mov    ecx,DWORD PTR [rax+0xa]
  67890f:	48 8b 85 40 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2c0]
  678916:	4c 8d 50 2e          	lea    r10,[rax+0x2e]
  67891a:	48 8b 85 48 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2b8]
  678921:	8b 95 54 fd ff ff    	mov    edx,DWORD PTR [rbp-0x2ac]
  678927:	44 89 44 24 20       	mov    DWORD PTR [rsp+0x20],r8d
  67892c:	89 7c 24 18          	mov    DWORD PTR [rsp+0x18],edi
  678930:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  678934:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  678938:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  67893b:	4c 8d 0d 33 4a d3 00 	lea    r9,[rip+0xd34a33]        # 13ad375
  678942:	41 b8 00 00 00 00    	mov    r8d,0x0
  678948:	4c 89 d1             	mov    rcx,r10
  67894b:	48 89 c6             	mov    rsi,rax
  67894e:	48 8b 05 93 40 81 01 	mov    rax,QWORD PTR [rip+0x1814093]        # 1e8c9e8
  678955:	48 89 c7             	mov    rdi,rax
  678958:	b8 00 00 00 00       	mov    eax,0x0
  67895d:	e8 d8 98 e3 ff       	call   4b223a
  678962:	e9 33 28 00 00       	jmp    67b19a
  678967:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67896e:	48 89 85 58 fd ff ff 	mov    QWORD PTR [rbp-0x2a8],rax
  678975:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  67897c:	48 83 c0 02          	add    rax,0x2
  678980:	48 89 c6             	mov    rsi,rax
  678983:	48 8b 05 3e 5b 81 01 	mov    rax,QWORD PTR [rip+0x1815b3e]        # 1e8e4c8
  67898a:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67898e:	e8 9f 5c e5 ff       	call   4ce632
  678993:	48 89 85 60 fd ff ff 	mov    QWORD PTR [rbp-0x2a0],rax
  67899a:	48 83 bd 60 fd ff ff 	cmp    QWORD PTR [rbp-0x2a0],0x0
  6789a1:	00
  6789a2:	0f 84 85 27 00 00    	je     67b12d
  6789a8:	48 8b 85 60 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a0]
  6789af:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  6789b5:	85 c0                	test   eax,eax
  6789b7:	0f 8e 73 27 00 00    	jle    67b130
  6789bd:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  6789c4:	0f b6 40 22          	movzx  eax,BYTE PTR [rax+0x22]
  6789c8:	84 c0                	test   al,al
  6789ca:	74 45                	je     678a11
  6789cc:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  6789d3:	48 8d 58 42          	lea    rbx,[rax+0x42]
  6789d7:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  6789de:	48 8d 48 22          	lea    rcx,[rax+0x22]
  6789e2:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  6789e9:	48 8d 50 62          	lea    rdx,[rax+0x62]
  6789ed:	48 8b 85 60 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a0]
  6789f4:	41 b9 00 00 00 00    	mov    r9d,0x0
  6789fa:	49 89 d8             	mov    r8,rbx
  6789fd:	48 89 c6             	mov    rsi,rax
  678a00:	48 8b 05 e1 3f 81 01 	mov    rax,QWORD PTR [rip+0x1813fe1]        # 1e8c9e8
  678a07:	48 89 c7             	mov    rdi,rax
  678a0a:	e8 d5 8b e3 ff       	call   4b15e4
  678a0f:	eb 2e                	jmp    678a3f
  678a11:	48 8b 85 58 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a8]
  678a18:	48 8d 50 62          	lea    rdx,[rax+0x62]
  678a1c:	48 8b 85 60 fd ff ff 	mov    rax,QWORD PTR [rbp-0x2a0]
  678a23:	48 89 d1             	mov    rcx,rdx
  678a26:	48 8d 15 4e 49 d3 00 	lea    rdx,[rip+0xd3494e]        # 13ad37b
  678a2d:	48 89 c6             	mov    rsi,rax
  678a30:	48 8b 05 b1 3f 81 01 	mov    rax,QWORD PTR [rip+0x1813fb1]        # 1e8c9e8
  678a37:	48 89 c7             	mov    rdi,rax
  678a3a:	e8 ef 89 e3 ff       	call   4b142e
  678a3f:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  678a46:	00 00 00
  678a49:	e9 4c 27 00 00       	jmp    67b19a
  678a4e:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678a55:	48 89 85 68 fd ff ff 	mov    QWORD PTR [rbp-0x298],rax
  678a5c:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678a63:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  678a66:	89 c6                	mov    esi,eax
  678a68:	48 8b 05 59 5a 81 01 	mov    rax,QWORD PTR [rip+0x1815a59]        # 1e8e4c8
  678a6f:	48 8d 78 28          	lea    rdi,[rax+0x28]
  678a73:	e8 6e 5c e5 ff       	call   4ce6e6
  678a78:	48 89 85 70 fd ff ff 	mov    QWORD PTR [rbp-0x290],rax
  678a7f:	48 83 bd 70 fd ff ff 	cmp    QWORD PTR [rbp-0x290],0x0
  678a86:	00
  678a87:	0f 84 a6 26 00 00    	je     67b133
  678a8d:	48 8b 85 70 fd ff ff 	mov    rax,QWORD PTR [rbp-0x290]
  678a94:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  678a9a:	85 c0                	test   eax,eax
  678a9c:	0f 8e 94 26 00 00    	jle    67b136
  678aa2:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678aa9:	0f b6 40 06          	movzx  eax,BYTE PTR [rax+0x6]
  678aad:	84 c0                	test   al,al
  678aaf:	74 45                	je     678af6
  678ab1:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678ab8:	48 8d 58 26          	lea    rbx,[rax+0x26]
  678abc:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678ac3:	48 8d 48 06          	lea    rcx,[rax+0x6]
  678ac7:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678ace:	48 8d 50 46          	lea    rdx,[rax+0x46]
  678ad2:	48 8b 85 70 fd ff ff 	mov    rax,QWORD PTR [rbp-0x290]
  678ad9:	41 b9 00 00 00 00    	mov    r9d,0x0
  678adf:	49 89 d8             	mov    r8,rbx
  678ae2:	48 89 c6             	mov    rsi,rax
  678ae5:	48 8b 05 fc 3e 81 01 	mov    rax,QWORD PTR [rip+0x1813efc]        # 1e8c9e8
  678aec:	48 89 c7             	mov    rdi,rax
  678aef:	e8 f0 8a e3 ff       	call   4b15e4
  678af4:	eb 2e                	jmp    678b24
  678af6:	48 8b 85 68 fd ff ff 	mov    rax,QWORD PTR [rbp-0x298]
  678afd:	48 8d 50 46          	lea    rdx,[rax+0x46]
  678b01:	48 8b 85 70 fd ff ff 	mov    rax,QWORD PTR [rbp-0x290]
  678b08:	48 89 d1             	mov    rcx,rdx
  678b0b:	48 8d 15 69 48 d3 00 	lea    rdx,[rip+0xd34869]        # 13ad37b
  678b12:	48 89 c6             	mov    rsi,rax
  678b15:	48 8b 05 cc 3e 81 01 	mov    rax,QWORD PTR [rip+0x1813ecc]        # 1e8c9e8
  678b1c:	48 89 c7             	mov    rdi,rax
  678b1f:	e8 0a 89 e3 ff       	call   4b142e
  678b24:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  678b2b:	00 00 00
  678b2e:	e9 67 26 00 00       	jmp    67b19a
  678b33:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678b3a:	48 89 85 78 fd ff ff 	mov    QWORD PTR [rbp-0x288],rax
  678b41:	48 8b 85 78 fd ff ff 	mov    rax,QWORD PTR [rbp-0x288]
  678b48:	48 8d 50 26          	lea    rdx,[rax+0x26]
  678b4c:	48 8b 85 78 fd ff ff 	mov    rax,QWORD PTR [rbp-0x288]
  678b53:	48 8d 58 06          	lea    rbx,[rax+0x6]
  678b57:	48 8b 85 78 fd ff ff 	mov    rax,QWORD PTR [rbp-0x288]
  678b5e:	48 83 c0 46          	add    rax,0x46
  678b62:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  678b67:	48 89 de             	mov    rsi,rbx
  678b6a:	48 89 c7             	mov    rdi,rax
  678b6d:	e8 97 4e 17 00       	call   7eda09
  678b72:	e9 23 26 00 00       	jmp    67b19a
  678b77:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678b7e:	48 89 85 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rax
  678b85:	48 83 bd 80 fd ff ff 	cmp    QWORD PTR [rbp-0x280],0x0
  678b8c:	00
  678b8d:	0f 84 a6 25 00 00    	je     67b139
  678b93:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  678b9a:	00
  678b9b:	0f 8e 9b 25 00 00    	jle    67b13c
  678ba1:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  678ba8:	89 c2                	mov    edx,eax
  678baa:	48 8b 05 17 59 81 01 	mov    rax,QWORD PTR [rip+0x1815917]        # 1e8e4c8
  678bb1:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  678bb8:	89 d6                	mov    esi,edx
  678bba:	48 89 c7             	mov    rdi,rax
  678bbd:	e8 7a c3 e5 ff       	call   4d4f3c
  678bc2:	48 89 85 88 fd ff ff 	mov    QWORD PTR [rbp-0x278],rax
  678bc9:	48 83 bd 88 fd ff ff 	cmp    QWORD PTR [rbp-0x278],0x0
  678bd0:	00
  678bd1:	74 1a                	je     678bed
  678bd3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  678bda:	48 89 c7             	mov    rdi,rax
  678bdd:	e8 fa 12 e4 ff       	call   4b9edc
  678be2:	85 c0                	test   eax,eax
  678be4:	7e 07                	jle    678bed
  678be6:	b8 01 00 00 00       	mov    eax,0x1
  678beb:	eb 05                	jmp    678bf2
  678bed:	b8 00 00 00 00       	mov    eax,0x0
  678bf2:	84 c0                	test   al,al
  678bf4:	0f 84 45 25 00 00    	je     67b13f
  678bfa:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  678c01:	48 8d 50 0c          	lea    rdx,[rax+0xc]
  678c05:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  678c0c:	48 05 44 01 00 00    	add    rax,0x144
  678c12:	48 89 d6             	mov    rsi,rdx
  678c15:	48 89 c7             	mov    rdi,rax
  678c18:	e8 fb 2f dd ff       	call   44bc18
  678c1d:	85 c0                	test   eax,eax
  678c1f:	0f 85 1d 25 00 00    	jne    67b142
  678c25:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  678c2c:	0f b6 40 06          	movzx  eax,BYTE PTR [rax+0x6]
  678c30:	3c 03                	cmp    al,0x3
  678c32:	0f 84 0d 25 00 00    	je     67b145
  678c38:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  678c3f:	c6 80 44 01 00 00 00 	mov    BYTE PTR [rax+0x144],0x0
  678c46:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  678c4d:	41 b9 00 00 00 00    	mov    r9d,0x0
  678c53:	4c 8d 05 8c 46 d3 00 	lea    r8,[rip+0xd3468c]        # 13ad2e6
  678c5a:	48 8d 0d 2f 47 d3 00 	lea    rcx,[rip+0xd3472f]        # 13ad390
  678c61:	48 8d 15 32 47 d3 00 	lea    rdx,[rip+0xd34732]        # 13ad39a
  678c68:	48 89 c6             	mov    rsi,rax
  678c6b:	48 8b 05 76 3d 81 01 	mov    rax,QWORD PTR [rip+0x1813d76]        # 1e8c9e8
  678c72:	48 89 c7             	mov    rdi,rax
  678c75:	e8 6a 89 e3 ff       	call   4b15e4
  678c7a:	e9 1b 25 00 00       	jmp    67b19a
  678c7f:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678c86:	48 89 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],rax
  678c8d:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x0
  678c94:	00
  678c95:	0f 84 ad 24 00 00    	je     67b148
  678c9b:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678ca2:	8b 48 41             	mov    ecx,DWORD PTR [rax+0x41]
  678ca5:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678cac:	8b 50 29             	mov    edx,DWORD PTR [rax+0x29]
  678caf:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678cb6:	8b 78 25             	mov    edi,DWORD PTR [rax+0x25]
  678cb9:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678cc0:	48 8b 70 39          	mov    rsi,QWORD PTR [rax+0x39]
  678cc4:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678ccb:	8b 40 2d             	mov    eax,DWORD PTR [rax+0x2d]
  678cce:	48 8b 9d 90 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x270]
  678cd5:	48 83 c3 05          	add    rbx,0x5
  678cd9:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  678cdd:	89 14 24             	mov    DWORD PTR [rsp],edx
  678ce0:	41 89 f9             	mov    r9d,edi
  678ce3:	49 89 f0             	mov    r8,rsi
  678ce6:	89 c1                	mov    ecx,eax
  678ce8:	48 89 da             	mov    rdx,rbx
  678ceb:	48 8d 35 c6 46 d3 00 	lea    rsi,[rip+0xd346c6]        # 13ad3b8
  678cf2:	bf 06 00 00 00       	mov    edi,0x6
  678cf7:	b8 00 00 00 00       	mov    eax,0x0
  678cfc:	e8 9b 75 8e 00       	call   f6029c
  678d01:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d08:	8b 70 41             	mov    esi,DWORD PTR [rax+0x41]
  678d0b:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d12:	8b 58 29             	mov    ebx,DWORD PTR [rax+0x29]
  678d15:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d1c:	8b 48 25             	mov    ecx,DWORD PTR [rax+0x25]
  678d1f:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d26:	44 8b 48 35          	mov    r9d,DWORD PTR [rax+0x35]
  678d2a:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d31:	44 8b 40 31          	mov    r8d,DWORD PTR [rax+0x31]
  678d35:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d3c:	8b 50 2d             	mov    edx,DWORD PTR [rax+0x2d]
  678d3f:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  678d46:	48 8b 40 39          	mov    rax,QWORD PTR [rax+0x39]
  678d4a:	48 8b bd 90 fd ff ff 	mov    rdi,QWORD PTR [rbp-0x270]
  678d51:	48 83 c7 05          	add    rdi,0x5
  678d55:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  678d59:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  678d5d:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  678d60:	89 d1                	mov    ecx,edx
  678d62:	48 89 c2             	mov    rdx,rax
  678d65:	48 89 fe             	mov    rsi,rdi
  678d68:	48 8b 05 79 3c 81 01 	mov    rax,QWORD PTR [rip+0x1813c79]        # 1e8c9e8
  678d6f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  678d76:	e8 85 7c fd ff       	call   650a00
  678d7b:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  678d82:	00 00 00
  678d85:	e9 10 24 00 00       	jmp    67b19a
  678d8a:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  678d91:	48 89 85 98 fd ff ff 	mov    QWORD PTR [rbp-0x268],rax
  678d98:	48 83 bd 98 fd ff ff 	cmp    QWORD PTR [rbp-0x268],0x0
  678d9f:	00
  678da0:	0f 84 a5 23 00 00    	je     67b14b
  678da6:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678dad:	8b 40 62             	mov    eax,DWORD PTR [rax+0x62]
  678db0:	c1 e8 18             	shr    eax,0x18
  678db3:	89 85 a0 fd ff ff    	mov    DWORD PTR [rbp-0x260],eax
  678db9:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678dc0:	8b 40 62             	mov    eax,DWORD PTR [rax+0x62]
  678dc3:	c1 f8 10             	sar    eax,0x10
  678dc6:	25 ff 00 00 00       	and    eax,0xff
  678dcb:	89 85 a4 fd ff ff    	mov    DWORD PTR [rbp-0x25c],eax
  678dd1:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678dd8:	8b 40 62             	mov    eax,DWORD PTR [rax+0x62]
  678ddb:	25 ff ff 00 00       	and    eax,0xffff
  678de0:	89 85 a8 fd ff ff    	mov    DWORD PTR [rbp-0x258],eax
  678de6:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678ded:	8b 40 76             	mov    eax,DWORD PTR [rax+0x76]
  678df0:	83 f8 01             	cmp    eax,0x1
  678df3:	0f 85 55 23 00 00    	jne    67b14e
  678df9:	48 8d 85 00 f0 ff ff 	lea    rax,[rbp-0x1000]
  678e00:	48 89 c7             	mov    rdi,rax
  678e03:	e8 fc 1c 0d 00       	call   74ab04
  678e08:	48 8d 9d 00 f0 ff ff 	lea    rbx,[rbp-0x1000]
  678e0f:	8b 8d a8 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x258]
  678e15:	8b 95 a4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x25c]
  678e1b:	8b 85 a0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x260]
  678e21:	49 89 d9             	mov    r9,rbx
  678e24:	41 b8 00 00 00 00    	mov    r8d,0x0
  678e2a:	89 c6                	mov    esi,eax
  678e2c:	48 8b 05 95 56 81 01 	mov    rax,QWORD PTR [rip+0x1815695]        # 1e8e4c8
  678e33:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  678e3a:	e8 67 20 10 00       	call   77aea6
  678e3f:	8b 8d a8 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x258]
  678e45:	8b 95 a4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x25c]
  678e4b:	8b 85 a0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x260]
  678e51:	41 b8 00 00 00 00    	mov    r8d,0x0
  678e57:	89 c6                	mov    esi,eax
  678e59:	48 8b 05 68 56 81 01 	mov    rax,QWORD PTR [rip+0x1815668]        # 1e8e4c8
  678e60:	48 8d b8 88 cd 12 00 	lea    rdi,[rax+0x12cd88]
  678e67:	e8 f4 f9 0d 00       	call   758860
  678e6c:	85 c0                	test   eax,eax
  678e6e:	0f 95 c0             	setne  al
  678e71:	84 c0                	test   al,al
  678e73:	74 5a                	je     678ecf
  678e75:	0f b7 85 74 f0 ff ff 	movzx  eax,WORD PTR [rbp-0xf8c]
  678e7c:	98                   	cwde
  678e7d:	8b bd a4 fd ff ff    	mov    edi,DWORD PTR [rbp-0x25c]
  678e83:	8b 8d a0 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x260]
  678e89:	48 8d 95 00 f0 ff ff 	lea    rdx,[rbp-0x1000]
  678e90:	48 8d b2 5a 05 00 00 	lea    rsi,[rdx+0x55a]
  678e97:	48 8d 95 00 f0 ff ff 	lea    rdx,[rbp-0x1000]
  678e9e:	48 8d 9a 54 05 00 00 	lea    rbx,[rdx+0x554]
  678ea5:	8b 95 a8 fd ff ff    	mov    edx,DWORD PTR [rbp-0x258]
  678eab:	89 14 24             	mov    DWORD PTR [rsp],edx
  678eae:	41 89 f9             	mov    r9d,edi
  678eb1:	41 89 c8             	mov    r8d,ecx
  678eb4:	89 c1                	mov    ecx,eax
  678eb6:	48 89 f2             	mov    rdx,rsi
  678eb9:	48 89 de             	mov    rsi,rbx
  678ebc:	48 8b 05 05 56 81 01 	mov    rax,QWORD PTR [rip+0x1815605]        # 1e8e4c8
  678ec3:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  678eca:	e8 59 41 10 00       	call   77d028
  678ecf:	48 8d 85 00 f0 ff ff 	lea    rax,[rbp-0x1000]
  678ed6:	ba 01 00 00 00       	mov    edx,0x1
  678edb:	be 01 00 00 00       	mov    esi,0x1
  678ee0:	48 89 c7             	mov    rdi,rax
  678ee3:	e8 fe 3f 0d 00       	call   74cee6
  678ee8:	48 8d 85 00 f0 ff ff 	lea    rax,[rbp-0x1000]
  678eef:	ba 00 00 00 00       	mov    edx,0x0
  678ef4:	48 89 c6             	mov    rsi,rax
  678ef7:	48 8b 05 ca 55 81 01 	mov    rax,QWORD PTR [rip+0x18155ca]        # 1e8e4c8
  678efe:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  678f05:	e8 ee f9 0f 00       	call   7788f8
  678f0a:	89 85 ac fd ff ff    	mov    DWORD PTR [rbp-0x254],eax
  678f10:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678f17:	48 83 c0 22          	add    rax,0x22
  678f1b:	48 89 c6             	mov    rsi,rax
  678f1e:	48 8b 05 a3 55 81 01 	mov    rax,QWORD PTR [rip+0x18155a3]        # 1e8e4c8
  678f25:	48 8d 78 28          	lea    rdi,[rax+0x28]
  678f29:	e8 04 57 e5 ff       	call   4ce632
  678f2e:	48 89 85 b0 fd ff ff 	mov    QWORD PTR [rbp-0x250],rax
  678f35:	83 bd ac fd ff ff 00 	cmp    DWORD PTR [rbp-0x254],0x0
  678f3c:	0f 84 56 07 00 00    	je     679698
  678f42:	48 8b 05 7f 55 81 01 	mov    rax,QWORD PTR [rip+0x181557f]        # 1e8e4c8
  678f49:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  678f50:	8b 95 ac fd ff ff    	mov    edx,DWORD PTR [rbp-0x254]
  678f56:	89 d6                	mov    esi,edx
  678f58:	48 89 c7             	mov    rdi,rax
  678f5b:	e8 20 af e7 ff       	call   4f3e80
  678f60:	48 89 85 b8 fd ff ff 	mov    QWORD PTR [rbp-0x248],rax
  678f67:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  678f6e:	ba 01 00 00 00       	mov    edx,0x1
  678f73:	be 00 02 00 00       	mov    esi,0x200
  678f78:	48 89 c7             	mov    rdi,rax
  678f7b:	e8 66 3f 0d 00       	call   74cee6
  678f80:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678f87:	48 8b 50 5a          	mov    rdx,QWORD PTR [rax+0x5a]
  678f8b:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  678f92:	48 89 90 48 05 00 00 	mov    QWORD PTR [rax+0x548],rdx
  678f99:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  678fa0:	ba 01 00 00 00       	mov    edx,0x1
  678fa5:	be 00 01 00 00       	mov    esi,0x100
  678faa:	48 89 c7             	mov    rdi,rax
  678fad:	e8 34 3f 0d 00       	call   74cee6
  678fb2:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678fb9:	8b 50 72             	mov    edx,DWORD PTR [rax+0x72]
  678fbc:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  678fc3:	89 90 50 05 00 00    	mov    DWORD PTR [rax+0x550],edx
  678fc9:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  678fd0:	8b 40 66             	mov    eax,DWORD PTR [rax+0x66]
  678fd3:	25 00 01 00 00       	and    eax,0x100
  678fd8:	85 c0                	test   eax,eax
  678fda:	74 19                	je     678ff5
  678fdc:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  678fe3:	ba 01 00 00 00       	mov    edx,0x1
  678fe8:	be 00 04 00 00       	mov    esi,0x400
  678fed:	48 89 c7             	mov    rdi,rax
  678ff0:	e8 f1 3e 0d 00       	call   74cee6
  678ff5:	48 83 bd b0 fd ff ff 	cmp    QWORD PTR [rbp-0x250],0x0
  678ffc:	00
  678ffd:	0f 84 87 05 00 00    	je     67958a
  679003:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67900a:	c7 80 d8 02 00 00 00 	mov    DWORD PTR [rax+0x2d8],0x0
  679011:	00 00 00
  679014:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67901b:	c7 80 f0 68 00 00 00 	mov    DWORD PTR [rax+0x68f0],0x0
  679022:	00 00 00
  679025:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67902c:	8b 90 28 68 00 00    	mov    edx,DWORD PTR [rax+0x6828]
  679032:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679039:	8b 40 6a             	mov    eax,DWORD PTR [rax+0x6a]
  67903c:	29 c2                	sub    edx,eax
  67903e:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  679045:	89 90 28 68 00 00    	mov    DWORD PTR [rax+0x6828],edx
  67904b:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  679052:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  679059:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  67905f:	41 b9 00 00 00 00    	mov    r9d,0x0
  679065:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  67906b:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  679070:	ba 02 00 00 00       	mov    edx,0x2
  679075:	89 c6                	mov    esi,eax
  679077:	48 89 df             	mov    rdi,rbx
  67907a:	e8 0f 97 0e 00       	call   76278e
  67907f:	85 c0                	test   eax,eax
  679081:	7f 38                	jg     6790bb
  679083:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67908a:	48 8d 98 a8 03 00 00 	lea    rbx,[rax+0x3a8]
  679091:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  679097:	41 b9 00 00 00 00    	mov    r9d,0x0
  67909d:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6790a3:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6790a8:	ba 00 00 00 00       	mov    edx,0x0
  6790ad:	89 c6                	mov    esi,eax
  6790af:	48 89 df             	mov    rdi,rbx
  6790b2:	e8 d7 96 0e 00       	call   76278e
  6790b7:	85 c0                	test   eax,eax
  6790b9:	7e 07                	jle    6790c2
  6790bb:	b8 01 00 00 00       	mov    eax,0x1
  6790c0:	eb 05                	jmp    6790c7
  6790c2:	b8 00 00 00 00       	mov    eax,0x0
  6790c7:	84 c0                	test   al,al
  6790c9:	0f 84 22 03 00 00    	je     6793f1
  6790cf:	48 8d 3d 42 43 d3 00 	lea    rdi,[rip+0xd34342]        # 13ad418
  6790d6:	e8 30 d7 8d 00       	call   f5680b
  6790db:	89 85 c4 fd ff ff    	mov    DWORD PTR [rbp-0x23c],eax
  6790e1:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6790e8:	48 89 c7             	mov    rdi,rax
  6790eb:	e8 04 3e e6 ff       	call   4dcef4
  6790f0:	89 c1                	mov    ecx,eax
  6790f2:	8b 95 ac fd ff ff    	mov    edx,DWORD PTR [rbp-0x254]
  6790f8:	8b 85 c4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x23c]
  6790fe:	41 89 c8             	mov    r8d,ecx
  679101:	89 d1                	mov    ecx,edx
  679103:	48 8d 15 2d 43 d3 00 	lea    rdx,[rip+0xd3432d]        # 13ad437
  67910a:	48 8d 35 29 43 d3 00 	lea    rsi,[rip+0xd34329]        # 13ad43a
  679111:	89 c7                	mov    edi,eax
  679113:	b8 00 00 00 00       	mov    eax,0x0
  679118:	e8 f8 4a 17 00       	call   7edc15
  67911d:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679124:	8b 40 6e             	mov    eax,DWORD PTR [rax+0x6e]
  679127:	89 c2                	mov    edx,eax
  679129:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  679130:	89 90 54 68 00 00    	mov    DWORD PTR [rax+0x6854],edx
  679136:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67913d:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  679143:	48 8b 05 7e 53 81 01 	mov    rax,QWORD PTR [rip+0x181537e]        # 1e8e4c8
  67914a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  679151:	89 d6                	mov    esi,edx
  679153:	48 89 c7             	mov    rdi,rax
  679156:	e8 d3 22 e4 ff       	call   4bb42e
  67915b:	48 89 85 c8 fd ff ff 	mov    QWORD PTR [rbp-0x238],rax
  679162:	e8 e1 47 61 00       	call   c8d948
  679167:	48 8b 8d b8 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x248]
  67916e:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  679175:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  67917c:	00
  67917d:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  679184:	00
  679185:	49 89 c9             	mov    r9,rcx
  679188:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  67918e:	48 89 d1             	mov    rcx,rdx
  679191:	48 8d 15 b2 42 d3 00 	lea    rdx,[rip+0xd342b2]        # 13ad44a
  679198:	be 00 00 00 00       	mov    esi,0x0
  67919d:	48 89 c7             	mov    rdi,rax
  6791a0:	e8 85 48 61 00       	call   c8da2a
  6791a5:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  6791ac:	0f b7 80 5e 05 00 00 	movzx  eax,WORD PTR [rax+0x55e]
  6791b3:	0f b7 c0             	movzx  eax,ax
  6791b6:	89 85 d8 ef ff ff    	mov    DWORD PTR [rbp-0x1028],eax
  6791bc:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  6791c3:	0f b7 80 5c 05 00 00 	movzx  eax,WORD PTR [rax+0x55c]
  6791ca:	0f b7 c0             	movzx  eax,ax
  6791cd:	89 85 dc ef ff ff    	mov    DWORD PTR [rbp-0x1024],eax
  6791d3:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  6791da:	0f b7 80 5a 05 00 00 	movzx  eax,WORD PTR [rax+0x55a]
  6791e1:	44 0f b7 f8          	movzx  r15d,ax
  6791e5:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  6791ec:	0f b7 80 58 05 00 00 	movzx  eax,WORD PTR [rax+0x558]
  6791f3:	44 0f b7 f0          	movzx  r14d,ax
  6791f7:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  6791fe:	0f b7 80 56 05 00 00 	movzx  eax,WORD PTR [rax+0x556]
  679205:	44 0f b7 e8          	movzx  r13d,ax
  679209:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  679210:	0f b7 80 54 05 00 00 	movzx  eax,WORD PTR [rax+0x554]
  679217:	44 0f b7 e0          	movzx  r12d,ax
  67921b:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  679222:	8b 98 70 05 00 00    	mov    ebx,DWORD PTR [rax+0x570]
  679228:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  67922f:	48 89 c7             	mov    rdi,rax
  679232:	e8 0f 3f 0d 00       	call   74d146
  679237:	48 8b 95 c8 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x238]
  67923e:	48 8d 8a ac 00 00 00 	lea    rcx,[rdx+0xac]
  679245:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  67924c:	48 81 c2 80 03 00 00 	add    rdx,0x380
  679253:	8b bd a4 fd ff ff    	mov    edi,DWORD PTR [rbp-0x25c]
  679259:	8b b5 a0 fd ff ff    	mov    esi,DWORD PTR [rbp-0x260]
  67925f:	44 8b 85 d8 ef ff ff 	mov    r8d,DWORD PTR [rbp-0x1028]
  679266:	44 89 44 24 40       	mov    DWORD PTR [rsp+0x40],r8d
  67926b:	44 8b 85 dc ef ff ff 	mov    r8d,DWORD PTR [rbp-0x1024]
  679272:	44 89 44 24 38       	mov    DWORD PTR [rsp+0x38],r8d
  679277:	44 89 7c 24 30       	mov    DWORD PTR [rsp+0x30],r15d
  67927c:	44 89 74 24 28       	mov    DWORD PTR [rsp+0x28],r14d
  679281:	44 89 6c 24 20       	mov    DWORD PTR [rsp+0x20],r13d
  679286:	44 89 64 24 18       	mov    DWORD PTR [rsp+0x18],r12d
  67928b:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  67928f:	89 44 24 08          	mov    DWORD PTR [rsp+0x8],eax
  679293:	8b 85 a8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x258]
  679299:	89 04 24             	mov    DWORD PTR [rsp],eax
  67929c:	41 89 f9             	mov    r9d,edi
  67929f:	41 89 f0             	mov    r8d,esi
  6792a2:	48 8d 35 af 41 d3 00 	lea    rsi,[rip+0xd341af]        # 13ad458
  6792a9:	bf 06 00 00 00       	mov    edi,0x6
  6792ae:	b8 00 00 00 00       	mov    eax,0x0
  6792b3:	e8 e4 6f 8e 00       	call   f6029c
  6792b8:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6792bf:	48 05 e0 02 00 00    	add    rax,0x2e0
  6792c5:	48 89 c7             	mov    rdi,rax
  6792c8:	e8 3d 97 ff ff       	call   672a0a
  6792cd:	48 85 c0             	test   rax,rax
  6792d0:	74 37                	je     679309
  6792d2:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6792d9:	be 00 00 04 00       	mov    esi,0x40000
  6792de:	48 89 c7             	mov    rdi,rax
  6792e1:	e8 d2 b6 e5 ff       	call   4d49b8
  6792e6:	85 c0                	test   eax,eax
  6792e8:	75 1f                	jne    679309
  6792ea:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6792f1:	be 40 00 00 00       	mov    esi,0x40
  6792f6:	48 89 c7             	mov    rdi,rax
  6792f9:	e8 ba b6 e5 ff       	call   4d49b8
  6792fe:	85 c0                	test   eax,eax
  679300:	75 07                	jne    679309
  679302:	b8 01 00 00 00       	mov    eax,0x1
  679307:	eb 05                	jmp    67930e
  679309:	b8 00 00 00 00       	mov    eax,0x0
  67930e:	84 c0                	test   al,al
  679310:	0f 84 4e 02 00 00    	je     679564
  679316:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67931d:	48 05 e0 02 00 00    	add    rax,0x2e0
  679323:	be 00 00 00 00       	mov    esi,0x0
  679328:	48 89 c7             	mov    rdi,rax
  67932b:	e8 1c ad 00 00       	call   68404c
  679330:	48 89 85 d0 fd ff ff 	mov    QWORD PTR [rbp-0x230],rax
  679337:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  67933e:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679342:	0f b6 c0             	movzx  eax,al
  679345:	89 85 d8 fd ff ff    	mov    DWORD PTR [rbp-0x228],eax
  67934b:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  679352:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  679356:	0f b6 c0             	movzx  eax,al
  679359:	89 85 dc fd ff ff    	mov    DWORD PTR [rbp-0x224],eax
  67935f:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  679366:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  67936a:	0f b7 c0             	movzx  eax,ax
  67936d:	89 85 e0 fd ff ff    	mov    DWORD PTR [rbp-0x220],eax
  679373:	48 8b 85 d0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x230]
  67937a:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  67937d:	89 85 e4 fd ff ff    	mov    DWORD PTR [rbp-0x21c],eax
  679383:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67938a:	48 05 e0 02 00 00    	add    rax,0x2e0
  679390:	48 89 c7             	mov    rdi,rax
  679393:	e8 c2 a1 ff ff       	call   67355a
  679398:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  67939f:	48 81 c2 e0 02 00 00 	add    rdx,0x2e0
  6793a6:	48 89 c6             	mov    rsi,rax
  6793a9:	48 89 d7             	mov    rdi,rdx
  6793ac:	e8 c5 ac 00 00       	call   684076
  6793b1:	8b b5 e4 fd ff ff    	mov    esi,DWORD PTR [rbp-0x21c]
  6793b7:	8b 9d e0 fd ff ff    	mov    ebx,DWORD PTR [rbp-0x220]
  6793bd:	8b 8d dc fd ff ff    	mov    ecx,DWORD PTR [rbp-0x224]
  6793c3:	8b 95 d8 fd ff ff    	mov    edx,DWORD PTR [rbp-0x228]
  6793c9:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6793d0:	41 89 f1             	mov    r9d,esi
  6793d3:	41 89 d8             	mov    r8d,ebx
  6793d6:	48 89 c6             	mov    rsi,rax
  6793d9:	48 8b 05 e8 50 81 01 	mov    rax,QWORD PTR [rip+0x18150e8]        # 1e8e4c8
  6793e0:	48 8d b8 e8 09 13 00 	lea    rdi,[rax+0x1309e8]
  6793e7:	e8 5e 19 30 00       	call   97ad4a
  6793ec:	e9 73 01 00 00       	jmp    679564
  6793f1:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6793f8:	48 05 e0 02 00 00    	add    rax,0x2e0
  6793fe:	48 89 c7             	mov    rdi,rax
  679401:	e8 0c b3 e7 ff       	call   4f4712
  679406:	e8 3d 45 61 00       	call   c8d948
  67940b:	48 8b 8d b8 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x248]
  679412:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  679419:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  679420:	00
  679421:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  679428:	00
  679429:	49 89 c9             	mov    r9,rcx
  67942c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  679432:	48 89 d1             	mov    rcx,rdx
  679435:	48 8d 15 a2 40 d3 00 	lea    rdx,[rip+0xd340a2]        # 13ad4de
  67943c:	be 09 00 00 00       	mov    esi,0x9
  679441:	48 89 c7             	mov    rdi,rax
  679444:	e8 e1 45 61 00       	call   c8da2a
  679449:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  67944f:	ba 00 00 00 00       	mov    edx,0x0
  679454:	89 c6                	mov    esi,eax
  679456:	48 8b 05 6b 50 81 01 	mov    rax,QWORD PTR [rip+0x181506b]        # 1e8e4c8
  67945d:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  679464:	e8 af 09 10 00       	call   779e18
  679469:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  679470:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  679476:	48 8b 05 4b 50 81 01 	mov    rax,QWORD PTR [rip+0x181504b]        # 1e8e4c8
  67947d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  679484:	89 d6                	mov    esi,edx
  679486:	48 89 c7             	mov    rdi,rax
  679489:	e8 a0 1f e4 ff       	call   4bb42e
  67948e:	48 89 85 e8 fd ff ff 	mov    QWORD PTR [rbp-0x218],rax
  679495:	48 8b 85 e8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x218]
  67949c:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  6794a3:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  6794aa:	48 8d 90 80 03 00 00 	lea    rdx,[rax+0x380]
  6794b1:	8b b5 a4 fd ff ff    	mov    esi,DWORD PTR [rbp-0x25c]
  6794b7:	8b 9d a0 fd ff ff    	mov    ebx,DWORD PTR [rbp-0x260]
  6794bd:	8b 85 a8 fd ff ff    	mov    eax,DWORD PTR [rbp-0x258]
  6794c3:	89 04 24             	mov    DWORD PTR [rsp],eax
  6794c6:	41 89 f1             	mov    r9d,esi
  6794c9:	41 89 d8             	mov    r8d,ebx
  6794cc:	48 8d 35 1d 40 d3 00 	lea    rsi,[rip+0xd3401d]        # 13ad4f0
  6794d3:	bf 06 00 00 00       	mov    edi,0x6
  6794d8:	b8 00 00 00 00       	mov    eax,0x0
  6794dd:	e8 ba 6d 8e 00       	call   f6029c
  6794e2:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6794e9:	8b 50 6a             	mov    edx,DWORD PTR [rax+0x6a]
  6794ec:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6794f3:	8b 78 66             	mov    edi,DWORD PTR [rax+0x66]
  6794f6:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6794fd:	8b 48 62             	mov    ecx,DWORD PTR [rax+0x62]
  679500:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679507:	8b 40 6e             	mov    eax,DWORD PTR [rax+0x6e]
  67950a:	48 8b 9d 98 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x268]
  679511:	48 8d 73 22          	lea    rsi,[rbx+0x22]
  679515:	48 8b 9d 98 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x268]
  67951c:	48 83 c3 02          	add    rbx,0x2
  679520:	c7 44 24 20 03 00 00 	mov    DWORD PTR [rsp+0x20],0x3
  679527:	00
  679528:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  67952f:	00
  679530:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  679537:	00
  679538:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  67953c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  679543:	41 89 f9             	mov    r9d,edi
  679546:	41 89 c8             	mov    r8d,ecx
  679549:	89 c1                	mov    ecx,eax
  67954b:	48 89 f2             	mov    rdx,rsi
  67954e:	48 89 de             	mov    rsi,rbx
  679551:	48 8b 05 90 34 81 01 	mov    rax,QWORD PTR [rip+0x1813490]        # 1e8c9e8
  679558:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  67955f:	e8 c0 73 fd ff       	call   650924
  679564:	48 8b 85 b0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x250]
  67956b:	48 89 c7             	mov    rdi,rax
  67956e:	e8 81 39 e6 ff       	call   4dcef4
  679573:	89 c6                	mov    esi,eax
  679575:	48 8b 05 4c 4f 81 01 	mov    rax,QWORD PTR [rip+0x1814f4c]        # 1e8e4c8
  67957c:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679580:	e8 e5 3b e5 ff       	call   4cd16a
  679585:	e9 ac 01 00 00       	jmp    679736
  67958a:	e8 b9 43 61 00       	call   c8d948
  67958f:	48 8b 8d b8 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x248]
  679596:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  67959d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6795a4:	00
  6795a5:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  6795ac:	00
  6795ad:	49 89 c9             	mov    r9,rcx
  6795b0:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6795b6:	48 89 d1             	mov    rcx,rdx
  6795b9:	48 8d 15 1e 3f d3 00 	lea    rdx,[rip+0xd33f1e]        # 13ad4de
  6795c0:	be 09 00 00 00       	mov    esi,0x9
  6795c5:	48 89 c7             	mov    rdi,rax
  6795c8:	e8 5d 44 61 00       	call   c8da2a
  6795cd:	8b 85 ac fd ff ff    	mov    eax,DWORD PTR [rbp-0x254]
  6795d3:	ba 00 00 00 00       	mov    edx,0x0
  6795d8:	89 c6                	mov    esi,eax
  6795da:	48 8b 05 e7 4e 81 01 	mov    rax,QWORD PTR [rip+0x1814ee7]        # 1e8e4c8
  6795e1:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  6795e8:	e8 2b 08 10 00       	call   779e18
  6795ed:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6795f4:	48 83 c0 02          	add    rax,0x2
  6795f8:	48 89 c2             	mov    rdx,rax
  6795fb:	48 8d 35 46 3f d3 00 	lea    rsi,[rip+0xd33f46]        # 13ad548
  679602:	bf 06 00 00 00       	mov    edi,0x6
  679607:	b8 00 00 00 00       	mov    eax,0x0
  67960c:	e8 8b 6c 8e 00       	call   f6029c
  679611:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679618:	8b 50 6a             	mov    edx,DWORD PTR [rax+0x6a]
  67961b:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679622:	8b 78 66             	mov    edi,DWORD PTR [rax+0x66]
  679625:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  67962c:	8b 48 62             	mov    ecx,DWORD PTR [rax+0x62]
  67962f:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  679636:	8b 40 6e             	mov    eax,DWORD PTR [rax+0x6e]
  679639:	48 8b 9d 98 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x268]
  679640:	48 8d 73 22          	lea    rsi,[rbx+0x22]
  679644:	48 8b 9d 98 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x268]
  67964b:	48 83 c3 02          	add    rbx,0x2
  67964f:	c7 44 24 20 03 00 00 	mov    DWORD PTR [rsp+0x20],0x3
  679656:	00
  679657:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  67965e:	00
  67965f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  679666:	00
  679667:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  67966b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  679672:	41 89 f9             	mov    r9d,edi
  679675:	41 89 c8             	mov    r8d,ecx
  679678:	89 c1                	mov    ecx,eax
  67967a:	48 89 f2             	mov    rdx,rsi
  67967d:	48 89 de             	mov    rsi,rbx
  679680:	48 8b 05 61 33 81 01 	mov    rax,QWORD PTR [rip+0x1813361]        # 1e8c9e8
  679687:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  67968e:	e8 91 72 fd ff       	call   650924
  679693:	e9 9e 00 00 00       	jmp    679736
  679698:	e8 ab 42 61 00       	call   c8d948
  67969d:	48 8b 95 b0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x250]
  6796a4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6796ab:	00
  6796ac:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  6796b3:	00
  6796b4:	41 b9 00 00 00 00    	mov    r9d,0x0
  6796ba:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6796c0:	48 89 d1             	mov    rcx,rdx
  6796c3:	48 8d 15 b1 3e d3 00 	lea    rdx,[rip+0xd33eb1]        # 13ad57b
  6796ca:	be 09 00 00 00       	mov    esi,0x9
  6796cf:	48 89 c7             	mov    rdi,rax
  6796d2:	e8 53 43 61 00       	call   c8da2a
  6796d7:	48 8b 85 98 fd ff ff 	mov    rax,QWORD PTR [rbp-0x268]
  6796de:	48 8d 50 02          	lea    rdx,[rax+0x2]
  6796e2:	8b 9d a8 fd ff ff    	mov    ebx,DWORD PTR [rbp-0x258]
  6796e8:	8b 8d a4 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x25c]
  6796ee:	8b 85 a0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x260]
  6796f4:	41 89 d9             	mov    r9d,ebx
  6796f7:	41 89 c8             	mov    r8d,ecx
  6796fa:	89 c1                	mov    ecx,eax
  6796fc:	48 8d 35 95 3e d3 00 	lea    rsi,[rip+0xd33e95]        # 13ad598
  679703:	bf 06 00 00 00       	mov    edi,0x6
  679708:	b8 00 00 00 00       	mov    eax,0x0
  67970d:	e8 8a 6b 8e 00       	call   f6029c
  679712:	eb 22                	jmp    679736
  679714:	89 d3                	mov    ebx,edx
  679716:	49 89 c4             	mov    r12,rax
  679719:	48 8d 85 00 f0 ff ff 	lea    rax,[rbp-0x1000]
  679720:	48 89 c7             	mov    rdi,rax
  679723:	e8 be 15 0d 00       	call   74ace6
  679728:	4c 89 e0             	mov    rax,r12
  67972b:	48 63 d3             	movsxd rdx,ebx
  67972e:	48 89 c7             	mov    rdi,rax
  679731:	e8 f2 20 dd ff       	call   44b828
  679736:	48 8d 85 00 f0 ff ff 	lea    rax,[rbp-0x1000]
  67973d:	48 89 c7             	mov    rdi,rax
  679740:	e8 a1 15 0d 00       	call   74ace6
  679745:	e9 50 1a 00 00       	jmp    67b19a
  67974a:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679751:	48 89 85 f0 fd ff ff 	mov    QWORD PTR [rbp-0x210],rax
  679758:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  67975f:	8b 40 46             	mov    eax,DWORD PTR [rax+0x46]
  679762:	85 c0                	test   eax,eax
  679764:	0f 85 e7 19 00 00    	jne    67b151
  67976a:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  679771:	48 83 c0 02          	add    rax,0x2
  679775:	48 89 c6             	mov    rsi,rax
  679778:	48 8b 05 49 4d 81 01 	mov    rax,QWORD PTR [rip+0x1814d49]        # 1e8e4c8
  67977f:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679783:	e8 aa 4e e5 ff       	call   4ce632
  679788:	48 89 85 f8 fd ff ff 	mov    QWORD PTR [rbp-0x208],rax
  67978f:	48 83 bd f8 fd ff ff 	cmp    QWORD PTR [rbp-0x208],0x0
  679796:	00
  679797:	74 73                	je     67980c
  679799:	48 8d 3d 58 3e d3 00 	lea    rdi,[rip+0xd33e58]        # 13ad5f8
  6797a0:	e8 66 d0 8d 00       	call   f5680b
  6797a5:	89 85 04 fe ff ff    	mov    DWORD PTR [rbp-0x1fc],eax
  6797ab:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6797b2:	8b 70 62             	mov    esi,DWORD PTR [rax+0x62]
  6797b5:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6797bc:	8b 58 5e             	mov    ebx,DWORD PTR [rax+0x5e]
  6797bf:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6797c6:	8b 48 52             	mov    ecx,DWORD PTR [rax+0x52]
  6797c9:	48 8b 85 f8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x208]
  6797d0:	8b 95 04 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1fc]
  6797d6:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  6797da:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  6797de:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  6797e1:	4c 8d 0d 49 3e d3 00 	lea    r9,[rip+0xd33e49]        # 13ad631
  6797e8:	41 b8 00 00 00 00    	mov    r8d,0x0
  6797ee:	48 8d 0d 40 3e d3 00 	lea    rcx,[rip+0xd33e40]        # 13ad635
  6797f5:	48 89 c6             	mov    rsi,rax
  6797f8:	48 8b 05 e9 31 81 01 	mov    rax,QWORD PTR [rip+0x18131e9]        # 1e8c9e8
  6797ff:	48 89 c7             	mov    rdi,rax
  679802:	b8 00 00 00 00       	mov    eax,0x0
  679807:	e8 2e 8a e3 ff       	call   4b223a
  67980c:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  679813:	8b 40 52             	mov    eax,DWORD PTR [rax+0x52]
  679816:	48 8b 95 f0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x210]
  67981d:	8b 52 4e             	mov    edx,DWORD PTR [rdx+0x4e]
  679820:	0f b7 da             	movzx  ebx,dx
  679823:	48 8b 95 f0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x210]
  67982a:	8b 52 4e             	mov    edx,DWORD PTR [rdx+0x4e]
  67982d:	c1 fa 10             	sar    edx,0x10
  679830:	0f b6 fa             	movzx  edi,dl
  679833:	48 8b 95 f0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x210]
  67983a:	8b 52 4e             	mov    edx,DWORD PTR [rdx+0x4e]
  67983d:	89 d6                	mov    esi,edx
  67983f:	c1 fe 18             	sar    esi,0x18
  679842:	48 8b 95 f0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x210]
  679849:	48 8d 4a 02          	lea    rcx,[rdx+0x2]
  67984d:	48 8b 95 f0 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x210]
  679854:	48 83 c2 22          	add    rdx,0x22
  679858:	89 44 24 08          	mov    DWORD PTR [rsp+0x8],eax
  67985c:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  67985f:	41 89 f9             	mov    r9d,edi
  679862:	41 89 f0             	mov    r8d,esi
  679865:	48 8d 35 dc 3d d3 00 	lea    rsi,[rip+0xd33ddc]        # 13ad648
  67986c:	bf 06 00 00 00       	mov    edi,0x6
  679871:	b8 00 00 00 00       	mov    eax,0x0
  679876:	e8 21 6a 8e 00       	call   f6029c
  67987b:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  679882:	8b 50 4a             	mov    edx,DWORD PTR [rax+0x4a]
  679885:	48 8b 05 3c 4c 81 01 	mov    rax,QWORD PTR [rip+0x1814c3c]        # 1e8e4c8
  67988c:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  67988f:	41 89 d0             	mov    r8d,edx
  679892:	41 29 c0             	sub    r8d,eax
  679895:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  67989c:	8b 48 52             	mov    ecx,DWORD PTR [rax+0x52]
  67989f:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6798a6:	8b 78 4a             	mov    edi,DWORD PTR [rax+0x4a]
  6798a9:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6798b0:	8b 70 56             	mov    esi,DWORD PTR [rax+0x56]
  6798b3:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6798ba:	8b 40 4e             	mov    eax,DWORD PTR [rax+0x4e]
  6798bd:	89 c2                	mov    edx,eax
  6798bf:	48 8b 85 f0 fd ff ff 	mov    rax,QWORD PTR [rbp-0x210]
  6798c6:	8b 40 42             	mov    eax,DWORD PTR [rax+0x42]
  6798c9:	48 8b 9d f0 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x210]
  6798d0:	48 83 c3 22          	add    rbx,0x22
  6798d4:	44 89 44 24 08       	mov    DWORD PTR [rsp+0x8],r8d
  6798d9:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  6798dc:	41 89 f9             	mov    r9d,edi
  6798df:	41 89 f0             	mov    r8d,esi
  6798e2:	89 d1                	mov    ecx,edx
  6798e4:	89 c2                	mov    edx,eax
  6798e6:	48 89 de             	mov    rsi,rbx
  6798e9:	48 8b 05 f8 30 81 01 	mov    rax,QWORD PTR [rip+0x18130f8]        # 1e8c9e8
  6798f0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6798f7:	e8 2e 6e fd ff       	call   65072a
  6798fc:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  679903:	00 00 00
  679906:	e9 8f 18 00 00       	jmp    67b19a
  67990b:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679912:	48 89 85 08 fe ff ff 	mov    QWORD PTR [rbp-0x1f8],rax
  679919:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  679920:	48 83 c0 06          	add    rax,0x6
  679924:	48 89 c6             	mov    rsi,rax
  679927:	48 8b 05 9a 4b 81 01 	mov    rax,QWORD PTR [rip+0x1814b9a]        # 1e8e4c8
  67992e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679932:	e8 fb 4c e5 ff       	call   4ce632
  679937:	48 89 85 10 fe ff ff 	mov    QWORD PTR [rbp-0x1f0],rax
  67993e:	48 83 bd 10 fe ff ff 	cmp    QWORD PTR [rbp-0x1f0],0x0
  679945:	00
  679946:	0f 84 08 18 00 00    	je     67b154
  67994c:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  679953:	48 8d 78 2f          	lea    rdi,[rax+0x2f]
  679957:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  67995e:	8b 70 2b             	mov    esi,DWORD PTR [rax+0x2b]
  679961:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  679968:	8b 48 27             	mov    ecx,DWORD PTR [rax+0x27]
  67996b:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  679972:	0f b6 40 26          	movzx  eax,BYTE PTR [rax+0x26]
  679976:	0f b6 d0             	movzx  edx,al
  679979:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  679980:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  679984:	0f b6 c0             	movzx  eax,al
  679987:	48 8b 9d 10 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x1f0]
  67998e:	48 81 c3 e8 0b 09 00 	add    rbx,0x90be8
  679995:	49 89 f9             	mov    r9,rdi
  679998:	41 89 f0             	mov    r8d,esi
  67999b:	89 c6                	mov    esi,eax
  67999d:	48 89 df             	mov    rdi,rbx
  6799a0:	e8 7f b6 40 00       	call   a85024
  6799a5:	e9 f0 17 00 00       	jmp    67b19a
  6799aa:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  6799b1:	48 89 85 18 fe ff ff 	mov    QWORD PTR [rbp-0x1e8],rax
  6799b8:	48 8b 85 18 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e8]
  6799bf:	48 83 c0 06          	add    rax,0x6
  6799c3:	48 89 c6             	mov    rsi,rax
  6799c6:	48 8b 05 fb 4a 81 01 	mov    rax,QWORD PTR [rip+0x1814afb]        # 1e8e4c8
  6799cd:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6799d1:	e8 5c 4c e5 ff       	call   4ce632
  6799d6:	48 89 85 20 fe ff ff 	mov    QWORD PTR [rbp-0x1e0],rax
  6799dd:	48 83 bd 20 fe ff ff 	cmp    QWORD PTR [rbp-0x1e0],0x0
  6799e4:	00
  6799e5:	0f 84 6c 17 00 00    	je     67b157
  6799eb:	48 8b 85 20 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e0]
  6799f2:	48 8d 90 e8 0b 09 00 	lea    rdx,[rax+0x90be8]
  6799f9:	48 8b 85 18 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e8]
  679a00:	48 89 c6             	mov    rsi,rax
  679a03:	48 89 d7             	mov    rdi,rdx
  679a06:	e8 49 c9 40 00       	call   a86354
  679a0b:	e9 8a 17 00 00       	jmp    67b19a
  679a10:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679a17:	48 89 85 28 fe ff ff 	mov    QWORD PTR [rbp-0x1d8],rax
  679a1e:	48 8b 85 28 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1d8]
  679a25:	48 83 c0 06          	add    rax,0x6
  679a29:	48 89 c6             	mov    rsi,rax
  679a2c:	48 8b 05 95 4a 81 01 	mov    rax,QWORD PTR [rip+0x1814a95]        # 1e8e4c8
  679a33:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679a37:	e8 f6 4b e5 ff       	call   4ce632
  679a3c:	48 89 85 30 fe ff ff 	mov    QWORD PTR [rbp-0x1d0],rax
  679a43:	48 83 bd 30 fe ff ff 	cmp    QWORD PTR [rbp-0x1d0],0x0
  679a4a:	00
  679a4b:	0f 84 09 17 00 00    	je     67b15a
  679a51:	48 8b 85 30 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1d0]
  679a58:	48 8d 90 e8 0b 09 00 	lea    rdx,[rax+0x90be8]
  679a5f:	48 8b 85 28 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1d8]
  679a66:	48 89 c6             	mov    rsi,rax
  679a69:	48 89 d7             	mov    rdi,rdx
  679a6c:	e8 93 c5 40 00       	call   a86004
  679a71:	e9 24 17 00 00       	jmp    67b19a
  679a76:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  679a7d:	89 c2                	mov    edx,eax
  679a7f:	48 8b 05 42 4a 81 01 	mov    rax,QWORD PTR [rip+0x1814a42]        # 1e8e4c8
  679a86:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  679a8d:	89 d6                	mov    esi,edx
  679a8f:	48 89 c7             	mov    rdi,rax
  679a92:	e8 a5 b4 e5 ff       	call   4d4f3c
  679a97:	48 89 85 38 fe ff ff 	mov    QWORD PTR [rbp-0x1c8],rax
  679a9e:	48 83 bd 38 fe ff ff 	cmp    QWORD PTR [rbp-0x1c8],0x0
  679aa5:	00
  679aa6:	0f 84 b1 16 00 00    	je     67b15d
  679aac:	48 8b 85 38 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c8]
  679ab3:	48 05 e8 0b 09 00    	add    rax,0x90be8
  679ab9:	b9 00 00 00 00       	mov    ecx,0x0
  679abe:	ba 00 00 00 00       	mov    edx,0x0
  679ac3:	be 00 00 00 00       	mov    esi,0x0
  679ac8:	48 89 c7             	mov    rdi,rax
  679acb:	e8 52 a8 40 00       	call   a84322
  679ad0:	e9 c5 16 00 00       	jmp    67b19a
  679ad5:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679adc:	48 89 85 40 fe ff ff 	mov    QWORD PTR [rbp-0x1c0],rax
  679ae3:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  679aea:	48 83 c0 02          	add    rax,0x2
  679aee:	48 89 c6             	mov    rsi,rax
  679af1:	48 8b 05 d0 49 81 01 	mov    rax,QWORD PTR [rip+0x18149d0]        # 1e8e4c8
  679af8:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679afc:	e8 31 4b e5 ff       	call   4ce632
  679b01:	48 89 85 48 fe ff ff 	mov    QWORD PTR [rbp-0x1b8],rax
  679b08:	48 83 bd 48 fe ff ff 	cmp    QWORD PTR [rbp-0x1b8],0x0
  679b0f:	00
  679b10:	0f 84 4a 16 00 00    	je     67b160
  679b16:	48 8d 3d 8b 3b d3 00 	lea    rdi,[rip+0xd33b8b]        # 13ad6a8
  679b1d:	e8 e9 cc 8d 00       	call   f5680b
  679b22:	89 85 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],eax
  679b28:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  679b2f:	8b 48 22             	mov    ecx,DWORD PTR [rax+0x22]
  679b32:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  679b39:	8b 95 54 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ac]
  679b3f:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  679b42:	4c 8d 0d 9b 37 d3 00 	lea    r9,[rip+0xd3379b]        # 13ad2e4
  679b49:	41 b8 00 00 00 00    	mov    r8d,0x0
  679b4f:	48 8d 0d 7e 3b d3 00 	lea    rcx,[rip+0xd33b7e]        # 13ad6d4
  679b56:	48 89 c6             	mov    rsi,rax
  679b59:	48 8b 05 88 2e 81 01 	mov    rax,QWORD PTR [rip+0x1812e88]        # 1e8c9e8
  679b60:	48 89 c7             	mov    rdi,rax
  679b63:	b8 00 00 00 00       	mov    eax,0x0
  679b68:	e8 cd 86 e3 ff       	call   4b223a
  679b6d:	e9 28 16 00 00       	jmp    67b19a
  679b72:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679b79:	48 89 85 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],rax
  679b80:	48 8b 05 41 49 81 01 	mov    rax,QWORD PTR [rip+0x1814941]        # 1e8e4c8
  679b87:	48 8b 95 58 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1a8]
  679b8e:	48 89 90 38 0b 13 00 	mov    QWORD PTR [rax+0x130b38],rdx
  679b95:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  679b9c:	00 00 00
  679b9f:	e9 f6 15 00 00       	jmp    67b19a
  679ba4:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679bab:	48 89 85 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rax
  679bb2:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679bb9:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  679bbc:	89 85 6c fe ff ff    	mov    DWORD PTR [rbp-0x194],eax
  679bc2:	83 bd 6c fe ff ff 00 	cmp    DWORD PTR [rbp-0x194],0x0
  679bc9:	7e 0c                	jle    679bd7
  679bcb:	81 bd 6c fe ff ff 07 	cmp    DWORD PTR [rbp-0x194],0x707
  679bd2:	07 00 00
  679bd5:	7e 23                	jle    679bfa
  679bd7:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  679bdd:	89 c2                	mov    edx,eax
  679bdf:	48 8d 35 fa 3a d3 00 	lea    rsi,[rip+0xd33afa]        # 13ad6e0
  679be6:	bf 03 00 00 00       	mov    edi,0x3
  679beb:	b8 00 00 00 00       	mov    eax,0x0
  679bf0:	e8 a7 66 8e 00       	call   f6029c
  679bf5:	e9 a0 15 00 00       	jmp    67b19a
  679bfa:	48 8b 05 c7 48 81 01 	mov    rax,QWORD PTR [rip+0x18148c7]        # 1e8e4c8
  679c01:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  679c08:	8b 95 6c fe ff ff    	mov    edx,DWORD PTR [rbp-0x194]
  679c0e:	89 d6                	mov    esi,edx
  679c10:	48 89 c7             	mov    rdi,rax
  679c13:	e8 24 b3 e5 ff       	call   4d4f3c
  679c18:	48 89 85 70 fe ff ff 	mov    QWORD PTR [rbp-0x190],rax
  679c1f:	48 83 bd 70 fe ff ff 	cmp    QWORD PTR [rbp-0x190],0x0
  679c26:	00
  679c27:	75 23                	jne    679c4c
  679c29:	8b 85 6c fe ff ff    	mov    eax,DWORD PTR [rbp-0x194]
  679c2f:	89 c2                	mov    edx,eax
  679c31:	48 8d 35 e0 3a d3 00 	lea    rsi,[rip+0xd33ae0]        # 13ad718
  679c38:	bf 03 00 00 00       	mov    edi,0x3
  679c3d:	b8 00 00 00 00       	mov    eax,0x0
  679c42:	e8 55 66 8e 00       	call   f6029c
  679c47:	e9 4e 15 00 00       	jmp    67b19a
  679c4c:	c7 85 70 f8 ff ff 5c 	mov    DWORD PTR [rbp-0x790],0x7263735c
  679c53:	73 63 72
  679c56:	c7 85 74 f8 ff ff 69 	mov    DWORD PTR [rbp-0x78c],0x5c747069
  679c5d:	70 74 5c
  679c60:	c7 85 78 f8 ff ff 6d 	mov    DWORD PTR [rbp-0x788],0x6373696d
  679c67:	69 73 63
  679c6a:	c7 85 7c f8 ff ff 5c 	mov    DWORD PTR [rbp-0x784],0x6e65725c
  679c71:	72 65 6e
  679c74:	c7 85 80 f8 ff ff 61 	mov    DWORD PTR [rbp-0x780],0x5c656d61
  679c7b:	6d 65 5c
  679c7e:	c7 85 84 f8 ff ff 63 	mov    DWORD PTR [rbp-0x77c],0x6c6c6163
  679c85:	61 6c 6c
  679c88:	c7 85 88 f8 ff ff 62 	mov    DWORD PTR [rbp-0x778],0x6b636162
  679c8f:	61 63 6b
  679c92:	c7 85 8c f8 ff ff 2e 	mov    DWORD PTR [rbp-0x774],0x61756c2e
  679c99:	6c 75 61
  679c9c:	c6 85 90 f8 ff ff 00 	mov    BYTE PTR [rbp-0x770],0x0
  679ca3:	c7 85 b0 fa ff ff 52 	mov    DWORD PTR [rbp-0x550],0x616e6552
  679caa:	65 6e 61
  679cad:	c7 85 b4 fa ff ff 6d 	mov    DWORD PTR [rbp-0x54c],0x7551656d
  679cb4:	65 51 75
  679cb7:	c7 85 b8 fa ff ff 65 	mov    DWORD PTR [rbp-0x548],0x53797265
  679cbe:	72 79 53
  679cc1:	c7 85 bc fa ff ff 75 	mov    DWORD PTR [rbp-0x544],0x696d6275
  679cc8:	62 6d 69
  679ccb:	c7 85 c0 fa ff ff 74 	mov    DWORD PTR [rbp-0x540],0x4e646574
  679cd2:	65 64 4e
  679cd5:	c7 85 c4 fa ff ff 61 	mov    DWORD PTR [rbp-0x53c],0x43656d61
  679cdc:	6d 65 43
  679cdf:	c7 85 c8 fa ff ff 61 	mov    DWORD PTR [rbp-0x538],0x426c6c61
  679ce6:	6c 6c 42
  679ce9:	c7 85 cc fa ff ff 61 	mov    DWORD PTR [rbp-0x534],0x6b6361
  679cf0:	63 6b 00
  679cf3:	c7 85 00 fb ff ff 52 	mov    DWORD PTR [rbp-0x500],0x616e6552
  679cfa:	65 6e 61
  679cfd:	c7 85 04 fb ff ff 6d 	mov    DWORD PTR [rbp-0x4fc],0x7553656d
  679d04:	65 53 75
  679d07:	c7 85 08 fb ff ff 6d 	mov    DWORD PTR [rbp-0x4f8],0x7469626d
  679d0e:	62 69 74
  679d11:	c7 85 0c fb ff ff 43 	mov    DWORD PTR [rbp-0x4f4],0x6c6c6143
  679d18:	61 6c 6c
  679d1b:	c7 85 10 fb ff ff 42 	mov    DWORD PTR [rbp-0x4f0],0x6b636142
  679d22:	61 63 6b
  679d25:	c6 85 14 fb ff ff 00 	mov    BYTE PTR [rbp-0x4ec],0x0
  679d2c:	c7 85 7c fe ff ff 00 	mov    DWORD PTR [rbp-0x184],0x0
  679d33:	00 00 00
  679d36:	48 c7 85 80 fe ff ff 	mov    QWORD PTR [rbp-0x180],0x0
  679d3d:	00 00 00 00
  679d41:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679d48:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679d4c:	3c 01                	cmp    al,0x1
  679d4e:	75 1d                	jne    679d6d
  679d50:	c7 85 7c fe ff ff 01 	mov    DWORD PTR [rbp-0x184],0x1
  679d57:	00 00 00
  679d5a:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  679d61:	48 89 85 80 fe ff ff 	mov    QWORD PTR [rbp-0x180],rax
  679d68:	e9 a6 00 00 00       	jmp    679e13
  679d6d:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679d74:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679d78:	3c 03                	cmp    al,0x3
  679d7a:	75 1a                	jne    679d96
  679d7c:	c7 85 7c fe ff ff 02 	mov    DWORD PTR [rbp-0x184],0x2
  679d83:	00 00 00
  679d86:	48 8d 85 b0 fa ff ff 	lea    rax,[rbp-0x550]
  679d8d:	48 89 85 80 fe ff ff 	mov    QWORD PTR [rbp-0x180],rax
  679d94:	eb 7d                	jmp    679e13
  679d96:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679d9d:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679da1:	3c 05                	cmp    al,0x5
  679da3:	75 1a                	jne    679dbf
  679da5:	c7 85 7c fe ff ff 01 	mov    DWORD PTR [rbp-0x184],0x1
  679dac:	00 00 00
  679daf:	48 8d 85 00 fb ff ff 	lea    rax,[rbp-0x500]
  679db6:	48 89 85 80 fe ff ff 	mov    QWORD PTR [rbp-0x180],rax
  679dbd:	eb 54                	jmp    679e13
  679dbf:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679dc6:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679dca:	3c 07                	cmp    al,0x7
  679dcc:	75 1a                	jne    679de8
  679dce:	c7 85 7c fe ff ff 02 	mov    DWORD PTR [rbp-0x184],0x2
  679dd5:	00 00 00
  679dd8:	48 8d 85 00 fb ff ff 	lea    rax,[rbp-0x500]
  679ddf:	48 89 85 80 fe ff ff 	mov    QWORD PTR [rbp-0x180],rax
  679de6:	eb 2b                	jmp    679e13
  679de8:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679def:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  679df3:	0f b6 c0             	movzx  eax,al
  679df6:	89 c2                	mov    edx,eax
  679df8:	48 8d 35 61 39 d3 00 	lea    rsi,[rip+0xd33961]        # 13ad760
  679dff:	bf 03 00 00 00       	mov    edi,0x3
  679e04:	b8 00 00 00 00       	mov    eax,0x0
  679e09:	e8 8e 64 8e 00       	call   f6029c
  679e0e:	e9 87 13 00 00       	jmp    67b19a
  679e13:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679e1a:	4c 8d 68 28          	lea    r13,[rax+0x28]
  679e1e:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679e25:	4c 8d 60 08          	lea    r12,[rax+0x8]
  679e29:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  679e30:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  679e34:	0f be d8             	movsx  ebx,al
  679e37:	48 8d 85 70 f8 ff ff 	lea    rax,[rbp-0x790]
  679e3e:	48 89 c7             	mov    rdi,rax
  679e41:	e8 c5 c9 8d 00       	call   f5680b
  679e46:	89 c2                	mov    edx,eax
  679e48:	48 8b 85 70 fe ff ff 	mov    rax,QWORD PTR [rbp-0x190]
  679e4f:	48 8b 8d 80 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x180]
  679e56:	8b b5 7c fe ff ff    	mov    esi,DWORD PTR [rbp-0x184]
  679e5c:	89 74 24 18          	mov    DWORD PTR [rsp+0x18],esi
  679e60:	4c 89 6c 24 10       	mov    QWORD PTR [rsp+0x10],r13
  679e65:	4c 89 64 24 08       	mov    QWORD PTR [rsp+0x8],r12
  679e6a:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  679e6d:	4c 8d 0d 24 39 d3 00 	lea    r9,[rip+0xd33924]        # 13ad798
  679e74:	41 b8 00 00 00 00    	mov    r8d,0x0
  679e7a:	48 89 c6             	mov    rsi,rax
  679e7d:	48 8b 05 64 2b 81 01 	mov    rax,QWORD PTR [rip+0x1812b64]        # 1e8c9e8
  679e84:	48 89 c7             	mov    rdi,rax
  679e87:	b8 00 00 00 00       	mov    eax,0x0
  679e8c:	e8 a9 83 e3 ff       	call   4b223a
  679e91:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679e98:	48 89 85 88 fe ff ff 	mov    QWORD PTR [rbp-0x178],rax
  679e9f:	48 83 bd 88 fe ff ff 	cmp    QWORD PTR [rbp-0x178],0x0
  679ea6:	00
  679ea7:	0f 84 b6 12 00 00    	je     67b163
  679ead:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  679eb4:	8b 50 2e             	mov    edx,DWORD PTR [rax+0x2e]
  679eb7:	48 8b 05 0a 46 81 01 	mov    rax,QWORD PTR [rip+0x181460a]        # 1e8e4c8
  679ebe:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  679ec5:	89 d6                	mov    esi,edx
  679ec7:	48 89 c7             	mov    rdi,rax
  679eca:	e8 6d b0 e5 ff       	call   4d4f3c
  679ecf:	48 89 85 90 fe ff ff 	mov    QWORD PTR [rbp-0x170],rax
  679ed6:	48 83 bd 90 fe ff ff 	cmp    QWORD PTR [rbp-0x170],0x0
  679edd:	00
  679ede:	74 24                	je     679f04
  679ee0:	48 8b 85 90 fe ff ff 	mov    rax,QWORD PTR [rbp-0x170]
  679ee7:	48 89 c7             	mov    rdi,rax
  679eea:	e8 db ff e3 ff       	call   4b9eca
  679eef:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  679ef6:	8b 52 32             	mov    edx,DWORD PTR [rdx+0x32]
  679ef9:	39 d0                	cmp    eax,edx
  679efb:	75 07                	jne    679f04
  679efd:	b8 01 00 00 00       	mov    eax,0x1
  679f02:	eb 05                	jmp    679f09
  679f04:	b8 00 00 00 00       	mov    eax,0x0
  679f09:	84 c0                	test   al,al
  679f0b:	0f 84 55 12 00 00    	je     67b166
  679f11:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  679f18:	8b 40 2a             	mov    eax,DWORD PTR [rax+0x2a]
  679f1b:	89 c7                	mov    edi,eax
  679f1d:	c1 e7 05             	shl    edi,0x5
  679f20:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  679f27:	8b 40 26             	mov    eax,DWORD PTR [rax+0x26]
  679f2a:	89 c2                	mov    edx,eax
  679f2c:	c1 e2 05             	shl    edx,0x5
  679f2f:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  679f36:	8b 40 22             	mov    eax,DWORD PTR [rax+0x22]
  679f39:	48 8b 8d 88 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x178]
  679f40:	48 8d 71 02          	lea    rsi,[rcx+0x2]
  679f44:	48 8b 8d 90 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x170]
  679f4b:	48 8d 99 e0 71 08 00 	lea    rbx,[rcx+0x871e0]
  679f52:	41 89 f8             	mov    r8d,edi
  679f55:	89 d1                	mov    ecx,edx
  679f57:	89 c2                	mov    edx,eax
  679f59:	48 89 df             	mov    rdi,rbx
  679f5c:	e8 41 a3 fa ff       	call   6242a2
  679f61:	e9 34 12 00 00       	jmp    67b19a
  679f66:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679f6d:	48 89 85 98 fe ff ff 	mov    QWORD PTR [rbp-0x168],rax
  679f74:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  679f7b:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  679f7f:	0f b6 c0             	movzx  eax,al
  679f82:	83 f8 01             	cmp    eax,0x1
  679f85:	74 78                	je     679fff
  679f87:	83 f8 02             	cmp    eax,0x2
  679f8a:	0f 84 eb 00 00 00    	je     67a07b
  679f90:	85 c0                	test   eax,eax
  679f92:	0f 85 d1 11 00 00    	jne    67b169
  679f98:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  679f9f:	48 89 85 a0 fe ff ff 	mov    QWORD PTR [rbp-0x160],rax
  679fa6:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  679fad:	48 83 c0 06          	add    rax,0x6
  679fb1:	48 89 c6             	mov    rsi,rax
  679fb4:	48 8b 05 0d 45 81 01 	mov    rax,QWORD PTR [rip+0x181450d]        # 1e8e4c8
  679fbb:	48 8d 78 28          	lea    rdi,[rax+0x28]
  679fbf:	e8 6e 46 e5 ff       	call   4ce632
  679fc4:	48 89 85 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rax
  679fcb:	48 83 bd a8 fe ff ff 	cmp    QWORD PTR [rbp-0x158],0x0
  679fd2:	00
  679fd3:	75 05                	jne    679fda
  679fd5:	e9 07 01 00 00       	jmp    67a0e1
  679fda:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  679fe1:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  679fe8:	48 81 c2 88 0e 09 00 	add    rdx,0x90e88
  679fef:	48 89 c6             	mov    rsi,rax
  679ff2:	48 89 d7             	mov    rdi,rdx
  679ff5:	e8 f4 f6 e6 ff       	call   4e96ee
  679ffa:	e9 e2 00 00 00       	jmp    67a0e1
  679fff:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a006:	48 89 85 b0 fe ff ff 	mov    QWORD PTR [rbp-0x150],rax
  67a00d:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  67a014:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  67a018:	84 c0                	test   al,al
  67a01a:	7e 5d                	jle    67a079
  67a01c:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  67a023:	48 83 c0 06          	add    rax,0x6
  67a027:	48 89 c6             	mov    rsi,rax
  67a02a:	48 8b 05 97 44 81 01 	mov    rax,QWORD PTR [rip+0x1814497]        # 1e8e4c8
  67a031:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67a035:	e8 f8 45 e5 ff       	call   4ce632
  67a03a:	48 89 85 b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rax
  67a041:	48 83 bd b8 fe ff ff 	cmp    QWORD PTR [rbp-0x148],0x0
  67a048:	00
  67a049:	74 2e                	je     67a079
  67a04b:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  67a052:	8b 50 2e             	mov    edx,DWORD PTR [rax+0x2e]
  67a055:	48 8b 85 b0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x150]
  67a05c:	48 8b 40 26          	mov    rax,QWORD PTR [rax+0x26]
  67a060:	48 8b 8d b8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x148]
  67a067:	48 81 c1 88 0e 09 00 	add    rcx,0x90e88
  67a06e:	48 89 c6             	mov    rsi,rax
  67a071:	48 89 cf             	mov    rdi,rcx
  67a074:	e8 19 fb e6 ff       	call   4e9b92
  67a079:	eb 66                	jmp    67a0e1
  67a07b:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a082:	48 89 85 c0 fe ff ff 	mov    QWORD PTR [rbp-0x140],rax
  67a089:	48 8b 85 c0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x140]
  67a090:	48 83 c0 06          	add    rax,0x6
  67a094:	48 89 c6             	mov    rsi,rax
  67a097:	48 8b 05 2a 44 81 01 	mov    rax,QWORD PTR [rip+0x181442a]        # 1e8e4c8
  67a09e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67a0a2:	e8 8b 45 e5 ff       	call   4ce632
  67a0a7:	48 89 85 c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rax
  67a0ae:	48 83 bd c8 fe ff ff 	cmp    QWORD PTR [rbp-0x138],0x0
  67a0b5:	00
  67a0b6:	0f 84 b0 10 00 00    	je     67b16c
  67a0bc:	48 8b 85 c0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x140]
  67a0c3:	48 8b 95 c8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x138]
  67a0ca:	48 81 c2 88 0e 09 00 	add    rdx,0x90e88
  67a0d1:	48 89 c6             	mov    rsi,rax
  67a0d4:	48 89 d7             	mov    rdi,rdx
  67a0d7:	e8 a8 0a e7 ff       	call   4eab84
  67a0dc:	e9 b9 10 00 00       	jmp    67b19a
  67a0e1:	e9 b4 10 00 00       	jmp    67b19a
  67a0e6:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  67a0ed:	00
  67a0ee:	0f 84 7b 10 00 00    	je     67b16f
  67a0f4:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  67a0fb:	00
  67a0fc:	0f 8e 70 10 00 00    	jle    67b172
  67a102:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a109:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  67a110:	48 8d 3d 89 36 d3 00 	lea    rdi,[rip+0xd33689]        # 13ad7a0
  67a117:	e8 ef c6 8d 00       	call   f5680b
  67a11c:	89 85 dc fe ff ff    	mov    DWORD PTR [rbp-0x124],eax
  67a122:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  67a129:	89 c2                	mov    edx,eax
  67a12b:	48 8b 05 96 43 81 01 	mov    rax,QWORD PTR [rip+0x1814396]        # 1e8e4c8
  67a132:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  67a139:	89 d6                	mov    esi,edx
  67a13b:	48 89 c7             	mov    rdi,rax
  67a13e:	e8 f9 ad e5 ff       	call   4d4f3c
  67a143:	48 89 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rax
  67a14a:	48 83 bd e0 fe ff ff 	cmp    QWORD PTR [rbp-0x120],0x0
  67a151:	00
  67a152:	0f 84 1d 10 00 00    	je     67b175
  67a158:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  67a15f:	48 8d 48 20          	lea    rcx,[rax+0x20]
  67a163:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  67a16a:	48 05 28 03 00 00    	add    rax,0x328
  67a170:	ba 20 00 00 00       	mov    edx,0x20
  67a175:	48 89 ce             	mov    rsi,rcx
  67a178:	48 89 c7             	mov    rdi,rax
  67a17b:	e8 48 1e dd ff       	call   44bfc8
  67a180:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  67a187:	c6 80 48 03 00 00 00 	mov    BYTE PTR [rax+0x348],0x0
  67a18e:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  67a195:	48 8d 48 10          	lea    rcx,[rax+0x10]
  67a199:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  67a1a0:	48 05 18 03 00 00    	add    rax,0x318
  67a1a6:	ba 10 00 00 00       	mov    edx,0x10
  67a1ab:	48 89 ce             	mov    rsi,rcx
  67a1ae:	48 89 c7             	mov    rdi,rax
  67a1b1:	e8 12 1e dd ff       	call   44bfc8
  67a1b6:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  67a1bd:	48 8d 58 10          	lea    rbx,[rax+0x10]
  67a1c1:	48 8b 8d d0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x130]
  67a1c8:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  67a1cf:	8b 95 dc fe ff ff    	mov    edx,DWORD PTR [rbp-0x124]
  67a1d5:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  67a1da:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  67a1de:	4c 8d 0d e3 35 d3 00 	lea    r9,[rip+0xd335e3]        # 13ad7c8
  67a1e5:	41 b8 00 00 00 00    	mov    r8d,0x0
  67a1eb:	48 8d 0d d9 35 d3 00 	lea    rcx,[rip+0xd335d9]        # 13ad7cb
  67a1f2:	48 89 c6             	mov    rsi,rax
  67a1f5:	48 8b 05 ec 27 81 01 	mov    rax,QWORD PTR [rip+0x18127ec]        # 1e8c9e8
  67a1fc:	48 89 c7             	mov    rdi,rax
  67a1ff:	b8 00 00 00 00       	mov    eax,0x0
  67a204:	e8 31 80 e3 ff       	call   4b223a
  67a209:	e9 8c 0f 00 00       	jmp    67b19a
  67a20e:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a215:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  67a21c:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  67a223:	48 83 c0 05          	add    rax,0x5
  67a227:	48 89 c6             	mov    rsi,rax
  67a22a:	48 8b 05 97 42 81 01 	mov    rax,QWORD PTR [rip+0x1814297]        # 1e8e4c8
  67a231:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67a235:	e8 44 43 e5 ff       	call   4ce57e
  67a23a:	48 89 85 f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rax
  67a241:	48 83 bd f0 fe ff ff 	cmp    QWORD PTR [rbp-0x110],0x0
  67a248:	00
  67a249:	0f 84 29 0f 00 00    	je     67b178
  67a24f:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  67a256:	8b 40 29             	mov    eax,DWORD PTR [rax+0x29]
  67a259:	83 f8 01             	cmp    eax,0x1
  67a25c:	75 16                	jne    67a274
  67a25e:	48 8b 85 f0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x110]
  67a265:	c7 80 30 68 00 00 01 	mov    DWORD PTR [rax+0x6830],0x1
  67a26c:	00 00 00
  67a26f:	e9 26 0f 00 00       	jmp    67b19a
  67a274:	48 8b 85 f0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x110]
  67a27b:	c7 80 fc 02 00 00 ff 	mov    DWORD PTR [rax+0x2fc],0xffffffff
  67a282:	ff ff ff
  67a285:	e9 10 0f 00 00       	jmp    67b19a
  67a28a:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a291:	48 89 85 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rax
  67a298:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  67a29f:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  67a2a3:	0f b6 c0             	movzx  eax,al
  67a2a6:	83 f8 0d             	cmp    eax,0xd
  67a2a9:	0f 87 3e 05 00 00    	ja     67a7ed
  67a2af:	89 c0                	mov    eax,eax
  67a2b1:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  67a2b8:	00
  67a2b9:	48 8d 05 88 36 d3 00 	lea    rax,[rip+0xd33688]        # 13ad948
  67a2c0:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  67a2c3:	48 63 d0             	movsxd rdx,eax
  67a2c6:	48 8d 05 7b 36 d3 00 	lea    rax,[rip+0xd3367b]        # 13ad948
  67a2cd:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  67a2d1:	ff e0                	jmp    rax
  67a2d3:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a2da:	48 89 85 00 ff ff ff 	mov    QWORD PTR [rbp-0x100],rax
  67a2e1:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  67a2e8:	44 8b 60 2e          	mov    r12d,DWORD PTR [rax+0x2e]
  67a2ec:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  67a2f3:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  67a2f7:	48 8d 85 2f fb ff ff 	lea    rax,[rbp-0x4d1]
  67a2fe:	48 89 c7             	mov    rdi,rax
  67a301:	e8 62 1b dd ff       	call   44be68
  67a306:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  67a30d:	48 8d 48 06          	lea    rcx,[rax+0x6]
  67a311:	48 8d 95 2f fb ff ff 	lea    rdx,[rbp-0x4d1]
  67a318:	48 8d 85 20 fb ff ff 	lea    rax,[rbp-0x4e0]
  67a31f:	48 89 ce             	mov    rsi,rcx
  67a322:	48 89 c7             	mov    rdi,rax
  67a325:	e8 9e 1e dd ff       	call   44c1c8
  67a32a:	48 8d 85 20 fb ff ff 	lea    rax,[rbp-0x4e0]
  67a331:	44 89 e1             	mov    ecx,r12d
  67a334:	48 89 da             	mov    rdx,rbx
  67a337:	48 89 c6             	mov    rsi,rax
  67a33a:	48 8b 05 87 41 81 01 	mov    rax,QWORD PTR [rip+0x1814187]        # 1e8e4c8
  67a341:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a348:	e8 3d 6e 5b 00       	call   c3118a
  67a34d:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a353:	48 8d 85 20 fb ff ff 	lea    rax,[rbp-0x4e0]
  67a35a:	48 89 c7             	mov    rdi,rax
  67a35d:	e8 46 1e dd ff       	call   44c1a8
  67a362:	eb 3e                	jmp    67a3a2
  67a364:	89 d3                	mov    ebx,edx
  67a366:	49 89 c4             	mov    r12,rax
  67a369:	48 8d 85 20 fb ff ff 	lea    rax,[rbp-0x4e0]
  67a370:	48 89 c7             	mov    rdi,rax
  67a373:	e8 30 1e dd ff       	call   44c1a8
  67a378:	4c 89 e0             	mov    rax,r12
  67a37b:	48 63 d3             	movsxd rdx,ebx
  67a37e:	eb 00                	jmp    67a380
  67a380:	89 d3                	mov    ebx,edx
  67a382:	49 89 c4             	mov    r12,rax
  67a385:	48 8d 85 2f fb ff ff 	lea    rax,[rbp-0x4d1]
  67a38c:	48 89 c7             	mov    rdi,rax
  67a38f:	e8 44 1f dd ff       	call   44c2d8
  67a394:	4c 89 e0             	mov    rax,r12
  67a397:	48 63 d3             	movsxd rdx,ebx
  67a39a:	48 89 c7             	mov    rdi,rax
  67a39d:	e8 86 14 dd ff       	call   44b828
  67a3a2:	48 8d 85 2f fb ff ff 	lea    rax,[rbp-0x4d1]
  67a3a9:	48 89 c7             	mov    rdi,rax
  67a3ac:	e8 27 1f dd ff       	call   44c2d8
  67a3b1:	e9 46 04 00 00       	jmp    67a7fc
  67a3b6:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a3bd:	48 89 85 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rax
  67a3c4:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  67a3cb:	48 83 c0 06          	add    rax,0x6
  67a3cf:	48 89 85 10 ff ff ff 	mov    QWORD PTR [rbp-0xf0],rax
  67a3d6:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  67a3dd:	48 89 c6             	mov    rsi,rax
  67a3e0:	48 8b 05 e1 40 81 01 	mov    rax,QWORD PTR [rip+0x18140e1]        # 1e8e4c8
  67a3e7:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a3ee:	e8 53 71 5b 00       	call   c31546
  67a3f3:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a3f9:	e9 fe 03 00 00       	jmp    67a7fc
  67a3fe:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a405:	48 89 85 18 ff ff ff 	mov    QWORD PTR [rbp-0xe8],rax
  67a40c:	48 8d 85 3f fb ff ff 	lea    rax,[rbp-0x4c1]
  67a413:	48 89 c7             	mov    rdi,rax
  67a416:	e8 4d 1a dd ff       	call   44be68
  67a41b:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  67a422:	48 8d 48 06          	lea    rcx,[rax+0x6]
  67a426:	48 8d 95 3f fb ff ff 	lea    rdx,[rbp-0x4c1]
  67a42d:	48 8d 85 30 fb ff ff 	lea    rax,[rbp-0x4d0]
  67a434:	48 89 ce             	mov    rsi,rcx
  67a437:	48 89 c7             	mov    rdi,rax
  67a43a:	e8 89 1d dd ff       	call   44c1c8
  67a43f:	48 8d 85 30 fb ff ff 	lea    rax,[rbp-0x4d0]
  67a446:	48 89 c6             	mov    rsi,rax
  67a449:	48 8b 05 78 40 81 01 	mov    rax,QWORD PTR [rip+0x1814078]        # 1e8e4c8
  67a450:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a457:	e8 c8 71 5b 00       	call   c31624
  67a45c:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a462:	48 8d 85 30 fb ff ff 	lea    rax,[rbp-0x4d0]
  67a469:	48 89 c7             	mov    rdi,rax
  67a46c:	e8 37 1d dd ff       	call   44c1a8
  67a471:	eb 3e                	jmp    67a4b1
  67a473:	89 d3                	mov    ebx,edx
  67a475:	49 89 c4             	mov    r12,rax
  67a478:	48 8d 85 30 fb ff ff 	lea    rax,[rbp-0x4d0]
  67a47f:	48 89 c7             	mov    rdi,rax
  67a482:	e8 21 1d dd ff       	call   44c1a8
  67a487:	4c 89 e0             	mov    rax,r12
  67a48a:	48 63 d3             	movsxd rdx,ebx
  67a48d:	eb 00                	jmp    67a48f
  67a48f:	89 d3                	mov    ebx,edx
  67a491:	49 89 c4             	mov    r12,rax
  67a494:	48 8d 85 3f fb ff ff 	lea    rax,[rbp-0x4c1]
  67a49b:	48 89 c7             	mov    rdi,rax
  67a49e:	e8 35 1e dd ff       	call   44c2d8
  67a4a3:	4c 89 e0             	mov    rax,r12
  67a4a6:	48 63 d3             	movsxd rdx,ebx
  67a4a9:	48 89 c7             	mov    rdi,rax
  67a4ac:	e8 77 13 dd ff       	call   44b828
  67a4b1:	48 8d 85 3f fb ff ff 	lea    rax,[rbp-0x4c1]
  67a4b8:	48 89 c7             	mov    rdi,rax
  67a4bb:	e8 18 1e dd ff       	call   44c2d8
  67a4c0:	e9 37 03 00 00       	jmp    67a7fc
  67a4c5:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a4cc:	48 89 85 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rax
  67a4d3:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  67a4da:	48 83 c0 06          	add    rax,0x6
  67a4de:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  67a4e5:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  67a4ec:	48 89 c6             	mov    rsi,rax
  67a4ef:	48 8b 05 d2 3f 81 01 	mov    rax,QWORD PTR [rip+0x1813fd2]        # 1e8e4c8
  67a4f6:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a4fd:	e8 3e 6c 5b 00       	call   c31140
  67a502:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a508:	e9 ef 02 00 00       	jmp    67a7fc
  67a50d:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a514:	48 89 85 30 ff ff ff 	mov    QWORD PTR [rbp-0xd0],rax
  67a51b:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  67a522:	44 8b 60 2e          	mov    r12d,DWORD PTR [rax+0x2e]
  67a526:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  67a52d:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  67a531:	48 8d 85 4f fb ff ff 	lea    rax,[rbp-0x4b1]
  67a538:	48 89 c7             	mov    rdi,rax
  67a53b:	e8 28 19 dd ff       	call   44be68
  67a540:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  67a547:	48 8d 48 06          	lea    rcx,[rax+0x6]
  67a54b:	48 8d 95 4f fb ff ff 	lea    rdx,[rbp-0x4b1]
  67a552:	48 8d 85 40 fb ff ff 	lea    rax,[rbp-0x4c0]
  67a559:	48 89 ce             	mov    rsi,rcx
  67a55c:	48 89 c7             	mov    rdi,rax
  67a55f:	e8 64 1c dd ff       	call   44c1c8
  67a564:	48 8d 85 40 fb ff ff 	lea    rax,[rbp-0x4c0]
  67a56b:	44 89 e1             	mov    ecx,r12d
  67a56e:	48 89 da             	mov    rdx,rbx
  67a571:	48 89 c6             	mov    rsi,rax
  67a574:	48 8b 05 4d 3f 81 01 	mov    rax,QWORD PTR [rip+0x1813f4d]        # 1e8e4c8
  67a57b:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a582:	e8 37 75 5b 00       	call   c31abe
  67a587:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a58d:	48 8d 85 40 fb ff ff 	lea    rax,[rbp-0x4c0]
  67a594:	48 89 c7             	mov    rdi,rax
  67a597:	e8 0c 1c dd ff       	call   44c1a8
  67a59c:	eb 3e                	jmp    67a5dc
  67a59e:	89 d3                	mov    ebx,edx
  67a5a0:	49 89 c4             	mov    r12,rax
  67a5a3:	48 8d 85 40 fb ff ff 	lea    rax,[rbp-0x4c0]
  67a5aa:	48 89 c7             	mov    rdi,rax
  67a5ad:	e8 f6 1b dd ff       	call   44c1a8
  67a5b2:	4c 89 e0             	mov    rax,r12
  67a5b5:	48 63 d3             	movsxd rdx,ebx
  67a5b8:	eb 00                	jmp    67a5ba
  67a5ba:	89 d3                	mov    ebx,edx
  67a5bc:	49 89 c4             	mov    r12,rax
  67a5bf:	48 8d 85 4f fb ff ff 	lea    rax,[rbp-0x4b1]
  67a5c6:	48 89 c7             	mov    rdi,rax
  67a5c9:	e8 0a 1d dd ff       	call   44c2d8
  67a5ce:	4c 89 e0             	mov    rax,r12
  67a5d1:	48 63 d3             	movsxd rdx,ebx
  67a5d4:	48 89 c7             	mov    rdi,rax
  67a5d7:	e8 4c 12 dd ff       	call   44b828
  67a5dc:	48 8d 85 4f fb ff ff 	lea    rax,[rbp-0x4b1]
  67a5e3:	48 89 c7             	mov    rdi,rax
  67a5e6:	e8 ed 1c dd ff       	call   44c2d8
  67a5eb:	e9 0c 02 00 00       	jmp    67a7fc
  67a5f0:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a5f7:	48 89 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rax
  67a5fe:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  67a605:	44 8b 60 2e          	mov    r12d,DWORD PTR [rax+0x2e]
  67a609:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  67a610:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  67a614:	48 8d 85 5f fb ff ff 	lea    rax,[rbp-0x4a1]
  67a61b:	48 89 c7             	mov    rdi,rax
  67a61e:	e8 45 18 dd ff       	call   44be68
  67a623:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  67a62a:	48 8d 48 06          	lea    rcx,[rax+0x6]
  67a62e:	48 8d 95 5f fb ff ff 	lea    rdx,[rbp-0x4a1]
  67a635:	48 8d 85 50 fb ff ff 	lea    rax,[rbp-0x4b0]
  67a63c:	48 89 ce             	mov    rsi,rcx
  67a63f:	48 89 c7             	mov    rdi,rax
  67a642:	e8 81 1b dd ff       	call   44c1c8
  67a647:	48 8d 85 50 fb ff ff 	lea    rax,[rbp-0x4b0]
  67a64e:	44 89 e1             	mov    ecx,r12d
  67a651:	48 89 da             	mov    rdx,rbx
  67a654:	48 89 c6             	mov    rsi,rax
  67a657:	48 8b 05 6a 3e 81 01 	mov    rax,QWORD PTR [rip+0x1813e6a]        # 1e8e4c8
  67a65e:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a665:	e8 da 76 5b 00       	call   c31d44
  67a66a:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a670:	48 8d 85 50 fb ff ff 	lea    rax,[rbp-0x4b0]
  67a677:	48 89 c7             	mov    rdi,rax
  67a67a:	e8 29 1b dd ff       	call   44c1a8
  67a67f:	eb 3e                	jmp    67a6bf
  67a681:	89 d3                	mov    ebx,edx
  67a683:	49 89 c4             	mov    r12,rax
  67a686:	48 8d 85 50 fb ff ff 	lea    rax,[rbp-0x4b0]
  67a68d:	48 89 c7             	mov    rdi,rax
  67a690:	e8 13 1b dd ff       	call   44c1a8
  67a695:	4c 89 e0             	mov    rax,r12
  67a698:	48 63 d3             	movsxd rdx,ebx
  67a69b:	eb 00                	jmp    67a69d
  67a69d:	89 d3                	mov    ebx,edx
  67a69f:	49 89 c4             	mov    r12,rax
  67a6a2:	48 8d 85 5f fb ff ff 	lea    rax,[rbp-0x4a1]
  67a6a9:	48 89 c7             	mov    rdi,rax
  67a6ac:	e8 27 1c dd ff       	call   44c2d8
  67a6b1:	4c 89 e0             	mov    rax,r12
  67a6b4:	48 63 d3             	movsxd rdx,ebx
  67a6b7:	48 89 c7             	mov    rdi,rax
  67a6ba:	e8 69 11 dd ff       	call   44b828
  67a6bf:	48 8d 85 5f fb ff ff 	lea    rax,[rbp-0x4a1]
  67a6c6:	48 89 c7             	mov    rdi,rax
  67a6c9:	e8 0a 1c dd ff       	call   44c2d8
  67a6ce:	e9 29 01 00 00       	jmp    67a7fc
  67a6d3:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a6da:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  67a6e1:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  67a6e8:	48 83 c0 06          	add    rax,0x6
  67a6ec:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  67a6f3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  67a6fa:	48 89 c6             	mov    rsi,rax
  67a6fd:	48 8b 05 c4 3d 81 01 	mov    rax,QWORD PTR [rip+0x1813dc4]        # 1e8e4c8
  67a704:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a70b:	e8 d6 76 5b 00       	call   c31de6
  67a710:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a716:	e9 e1 00 00 00       	jmp    67a7fc
  67a71b:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a722:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  67a729:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  67a730:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  67a734:	48 8d 85 6f fb ff ff 	lea    rax,[rbp-0x491]
  67a73b:	48 89 c7             	mov    rdi,rax
  67a73e:	e8 25 17 dd ff       	call   44be68
  67a743:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  67a74a:	48 8d 48 06          	lea    rcx,[rax+0x6]
  67a74e:	48 8d 95 6f fb ff ff 	lea    rdx,[rbp-0x491]
  67a755:	48 8d 85 60 fb ff ff 	lea    rax,[rbp-0x4a0]
  67a75c:	48 89 ce             	mov    rsi,rcx
  67a75f:	48 89 c7             	mov    rdi,rax
  67a762:	e8 61 1a dd ff       	call   44c1c8
  67a767:	48 8d 85 60 fb ff ff 	lea    rax,[rbp-0x4a0]
  67a76e:	48 89 da             	mov    rdx,rbx
  67a771:	48 89 c6             	mov    rsi,rax
  67a774:	48 8b 05 4d 3d 81 01 	mov    rax,QWORD PTR [rip+0x1813d4d]        # 1e8e4c8
  67a77b:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a782:	e8 ab 76 5b 00       	call   c31e32
  67a787:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a78d:	48 8d 85 60 fb ff ff 	lea    rax,[rbp-0x4a0]
  67a794:	48 89 c7             	mov    rdi,rax
  67a797:	e8 0c 1a dd ff       	call   44c1a8
  67a79c:	eb 3e                	jmp    67a7dc
  67a79e:	89 d3                	mov    ebx,edx
  67a7a0:	49 89 c4             	mov    r12,rax
  67a7a3:	48 8d 85 60 fb ff ff 	lea    rax,[rbp-0x4a0]
  67a7aa:	48 89 c7             	mov    rdi,rax
  67a7ad:	e8 f6 19 dd ff       	call   44c1a8
  67a7b2:	4c 89 e0             	mov    rax,r12
  67a7b5:	48 63 d3             	movsxd rdx,ebx
  67a7b8:	eb 00                	jmp    67a7ba
  67a7ba:	89 d3                	mov    ebx,edx
  67a7bc:	49 89 c4             	mov    r12,rax
  67a7bf:	48 8d 85 6f fb ff ff 	lea    rax,[rbp-0x491]
  67a7c6:	48 89 c7             	mov    rdi,rax
  67a7c9:	e8 0a 1b dd ff       	call   44c2d8
  67a7ce:	4c 89 e0             	mov    rax,r12
  67a7d1:	48 63 d3             	movsxd rdx,ebx
  67a7d4:	48 89 c7             	mov    rdi,rax
  67a7d7:	e8 4c 10 dd ff       	call   44b828
  67a7dc:	48 8d 85 6f fb ff ff 	lea    rax,[rbp-0x491]
  67a7e3:	48 89 c7             	mov    rdi,rax
  67a7e6:	e8 ed 1a dd ff       	call   44c2d8
  67a7eb:	eb 0f                	jmp    67a7fc
  67a7ed:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  67a7f4:	00 00 00
  67a7f7:	e9 9e 09 00 00       	jmp    67b19a
  67a7fc:	e9 99 09 00 00       	jmp    67b19a
  67a801:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  67a808:	00
  67a809:	0f 88 6c 09 00 00    	js     67b17b
  67a80f:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x1
  67a816:	01
  67a817:	0f 8f 61 09 00 00    	jg     67b17e
  67a81d:	48 83 bd e8 ef ff ff 	cmp    QWORD PTR [rbp-0x1018],0x0
  67a824:	00
  67a825:	0f 84 56 09 00 00    	je     67b181
  67a82b:	48 8d 85 83 fb ff ff 	lea    rax,[rbp-0x47d]
  67a832:	48 89 c7             	mov    rdi,rax
  67a835:	e8 2e 16 dd ff       	call   44be68
  67a83a:	48 8b 8d e8 ef ff ff 	mov    rcx,QWORD PTR [rbp-0x1018]
  67a841:	48 8d 95 83 fb ff ff 	lea    rdx,[rbp-0x47d]
  67a848:	48 8d 85 70 fb ff ff 	lea    rax,[rbp-0x490]
  67a84f:	48 89 ce             	mov    rsi,rcx
  67a852:	48 89 c7             	mov    rdi,rax
  67a855:	e8 6e 19 dd ff       	call   44c1c8
  67a85a:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  67a861:	48 8d 95 70 fb ff ff 	lea    rdx,[rbp-0x490]
  67a868:	89 c6                	mov    esi,eax
  67a86a:	48 8b 05 57 3c 81 01 	mov    rax,QWORD PTR [rip+0x1813c57]        # 1e8e4c8
  67a871:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  67a878:	e8 a7 5e 5b 00       	call   c30724
  67a87d:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67a883:	48 8d 85 70 fb ff ff 	lea    rax,[rbp-0x490]
  67a88a:	48 89 c7             	mov    rdi,rax
  67a88d:	e8 16 19 dd ff       	call   44c1a8
  67a892:	eb 3e                	jmp    67a8d2
  67a894:	89 d3                	mov    ebx,edx
  67a896:	49 89 c4             	mov    r12,rax
  67a899:	48 8d 85 70 fb ff ff 	lea    rax,[rbp-0x490]
  67a8a0:	48 89 c7             	mov    rdi,rax
  67a8a3:	e8 00 19 dd ff       	call   44c1a8
  67a8a8:	4c 89 e0             	mov    rax,r12
  67a8ab:	48 63 d3             	movsxd rdx,ebx
  67a8ae:	eb 00                	jmp    67a8b0
  67a8b0:	89 d3                	mov    ebx,edx
  67a8b2:	49 89 c4             	mov    r12,rax
  67a8b5:	48 8d 85 83 fb ff ff 	lea    rax,[rbp-0x47d]
  67a8bc:	48 89 c7             	mov    rdi,rax
  67a8bf:	e8 14 1a dd ff       	call   44c2d8
  67a8c4:	4c 89 e0             	mov    rax,r12
  67a8c7:	48 63 d3             	movsxd rdx,ebx
  67a8ca:	48 89 c7             	mov    rdi,rax
  67a8cd:	e8 56 0f dd ff       	call   44b828
  67a8d2:	48 8d 85 83 fb ff ff 	lea    rax,[rbp-0x47d]
  67a8d9:	48 89 c7             	mov    rdi,rax
  67a8dc:	e8 f7 19 dd ff       	call   44c2d8
  67a8e1:	e9 b4 08 00 00       	jmp    67b19a
  67a8e6:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67a8ed:	48 89 85 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rax
  67a8f4:	48 8d 85 50 fa ff ff 	lea    rax,[rbp-0x5b0]
  67a8fb:	ba 5e 00 00 00       	mov    edx,0x5e
  67a900:	be 00 00 00 00       	mov    esi,0x0
  67a905:	48 89 c7             	mov    rdi,rax
  67a908:	e8 5b 09 dd ff       	call   44b268
  67a90d:	c6 85 50 fa ff ff 00 	mov    BYTE PTR [rbp-0x5b0],0x0
  67a914:	c6 85 51 fa ff ff 57 	mov    BYTE PTR [rbp-0x5af],0x57
  67a91b:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a922:	48 8d 48 2d          	lea    rcx,[rax+0x2d]
  67a926:	48 8d 85 50 fa ff ff 	lea    rax,[rbp-0x5b0]
  67a92d:	48 83 c0 22          	add    rax,0x22
  67a931:	ba 20 00 00 00       	mov    edx,0x20
  67a936:	48 89 ce             	mov    rsi,rcx
  67a939:	48 89 c7             	mov    rdi,rax
  67a93c:	e8 c7 06 dd ff       	call   44b008
  67a941:	c6 85 91 fa ff ff 00 	mov    BYTE PTR [rbp-0x56f],0x0
  67a948:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a94f:	48 8d 48 0d          	lea    rcx,[rax+0xd]
  67a953:	48 8d 85 50 fa ff ff 	lea    rax,[rbp-0x5b0]
  67a95a:	48 83 c0 02          	add    rax,0x2
  67a95e:	ba 20 00 00 00       	mov    edx,0x20
  67a963:	48 89 ce             	mov    rsi,rcx
  67a966:	48 89 c7             	mov    rdi,rax
  67a969:	e8 9a 06 dd ff       	call   44b008
  67a96e:	c6 85 71 fa ff ff 00 	mov    BYTE PTR [rbp-0x58f],0x0
  67a975:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a97c:	8b 40 59             	mov    eax,DWORD PTR [rax+0x59]
  67a97f:	89 85 9a fa ff ff    	mov    DWORD PTR [rbp-0x566],eax
  67a985:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a98c:	8b 40 51             	mov    eax,DWORD PTR [rax+0x51]
  67a98f:	89 85 92 fa ff ff    	mov    DWORD PTR [rbp-0x56e],eax
  67a995:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a99c:	8b 40 55             	mov    eax,DWORD PTR [rax+0x55]
  67a99f:	89 85 96 fa ff ff    	mov    DWORD PTR [rbp-0x56a],eax
  67a9a5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a9ac:	8b 40 5d             	mov    eax,DWORD PTR [rax+0x5d]
  67a9af:	89 85 9e fa ff ff    	mov    DWORD PTR [rbp-0x562],eax
  67a9b5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a9bc:	48 8b 40 05          	mov    rax,QWORD PTR [rax+0x5]
  67a9c0:	48 89 85 a6 fa ff ff 	mov    QWORD PTR [rbp-0x55a],rax
  67a9c7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  67a9ce:	8b 40 4d             	mov    eax,DWORD PTR [rax+0x4d]
  67a9d1:	89 85 a2 fa ff ff    	mov    DWORD PTR [rbp-0x55e],eax
  67a9d7:	48 8d 85 50 fa ff ff 	lea    rax,[rbp-0x5b0]
  67a9de:	ba 5e 00 00 00       	mov    edx,0x5e
  67a9e3:	48 89 c6             	mov    rsi,rax
  67a9e6:	48 8b 05 8b 0f 81 01 	mov    rax,QWORD PTR [rip+0x1810f8b]        # 1e8b978
  67a9ed:	48 89 c7             	mov    rdi,rax
  67a9f0:	e8 8b 03 fe ff       	call   65ad80
  67a9f5:	e9 a0 07 00 00       	jmp    67b19a
  67a9fa:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67aa01:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  67aa08:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67aa0f:	ba 5e 00 00 00       	mov    edx,0x5e
  67aa14:	be 00 00 00 00       	mov    esi,0x0
  67aa19:	48 89 c7             	mov    rdi,rax
  67aa1c:	e8 47 08 dd ff       	call   44b268
  67aa21:	c6 85 d0 f9 ff ff 00 	mov    BYTE PTR [rbp-0x630],0x0
  67aa28:	c6 85 d1 f9 ff ff 57 	mov    BYTE PTR [rbp-0x62f],0x57
  67aa2f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aa36:	48 8d 48 31          	lea    rcx,[rax+0x31]
  67aa3a:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67aa41:	48 83 c0 22          	add    rax,0x22
  67aa45:	ba 20 00 00 00       	mov    edx,0x20
  67aa4a:	48 89 ce             	mov    rsi,rcx
  67aa4d:	48 89 c7             	mov    rdi,rax
  67aa50:	e8 b3 05 dd ff       	call   44b008
  67aa55:	c6 85 11 fa ff ff 00 	mov    BYTE PTR [rbp-0x5ef],0x0
  67aa5c:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aa63:	48 8d 48 11          	lea    rcx,[rax+0x11]
  67aa67:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67aa6e:	48 83 c0 02          	add    rax,0x2
  67aa72:	ba 20 00 00 00       	mov    edx,0x20
  67aa77:	48 89 ce             	mov    rsi,rcx
  67aa7a:	48 89 c7             	mov    rdi,rax
  67aa7d:	e8 86 05 dd ff       	call   44b008
  67aa82:	c6 85 f1 f9 ff ff 00 	mov    BYTE PTR [rbp-0x60f],0x0
  67aa89:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aa90:	8b 40 5d             	mov    eax,DWORD PTR [rax+0x5d]
  67aa93:	89 85 1a fa ff ff    	mov    DWORD PTR [rbp-0x5e6],eax
  67aa99:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aaa0:	8b 40 55             	mov    eax,DWORD PTR [rax+0x55]
  67aaa3:	89 85 12 fa ff ff    	mov    DWORD PTR [rbp-0x5ee],eax
  67aaa9:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aab0:	8b 40 59             	mov    eax,DWORD PTR [rax+0x59]
  67aab3:	89 85 16 fa ff ff    	mov    DWORD PTR [rbp-0x5ea],eax
  67aab9:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aac0:	8b 40 65             	mov    eax,DWORD PTR [rax+0x65]
  67aac3:	89 85 1e fa ff ff    	mov    DWORD PTR [rbp-0x5e2],eax
  67aac9:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aad0:	48 8b 40 05          	mov    rax,QWORD PTR [rax+0x5]
  67aad4:	48 89 85 26 fa ff ff 	mov    QWORD PTR [rbp-0x5da],rax
  67aadb:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  67aae2:	8b 40 51             	mov    eax,DWORD PTR [rax+0x51]
  67aae5:	89 85 22 fa ff ff    	mov    DWORD PTR [rbp-0x5de],eax
  67aaeb:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67aaf2:	ba 5e 00 00 00       	mov    edx,0x5e
  67aaf7:	48 89 c6             	mov    rsi,rax
  67aafa:	48 8b 05 77 0e 81 01 	mov    rax,QWORD PTR [rip+0x1810e77]        # 1e8b978
  67ab01:	48 89 c7             	mov    rdi,rax
  67ab04:	e8 77 02 fe ff       	call   65ad80
  67ab09:	e9 8c 06 00 00       	jmp    67b19a
  67ab0e:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67ab15:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  67ab1c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  67ab23:	8b 40 4e             	mov    eax,DWORD PTR [rax+0x4e]
  67ab26:	83 f8 01             	cmp    eax,0x1
  67ab29:	0f 85 55 06 00 00    	jne    67b184
  67ab2f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  67ab36:	48 83 c0 22          	add    rax,0x22
  67ab3a:	48 89 c6             	mov    rsi,rax
  67ab3d:	48 8b 05 84 39 81 01 	mov    rax,QWORD PTR [rip+0x1813984]        # 1e8e4c8
  67ab44:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67ab48:	e8 31 3a e5 ff       	call   4ce57e
  67ab4d:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  67ab54:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  67ab5b:	00
  67ab5c:	74 26                	je     67ab84
  67ab5e:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  67ab65:	8b 90 28 68 00 00    	mov    edx,DWORD PTR [rax+0x6828]
  67ab6b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  67ab72:	8b 40 4a             	mov    eax,DWORD PTR [rax+0x4a]
  67ab75:	29 c2                	sub    edx,eax
  67ab77:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  67ab7e:	89 90 28 68 00 00    	mov    DWORD PTR [rax+0x6828],edx
  67ab84:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  67ab8b:	48 83 c0 02          	add    rax,0x2
  67ab8f:	48 89 c6             	mov    rsi,rax
  67ab92:	48 8b 05 2f 39 81 01 	mov    rax,QWORD PTR [rip+0x181392f]        # 1e8e4c8
  67ab99:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67ab9d:	e8 dc 39 e5 ff       	call   4ce57e
  67aba2:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  67aba9:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  67abb0:	00
  67abb1:	0f 84 d0 05 00 00    	je     67b187
  67abb7:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  67abbe:	8b 90 28 68 00 00    	mov    edx,DWORD PTR [rax+0x6828]
  67abc4:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  67abcb:	8b 40 4a             	mov    eax,DWORD PTR [rax+0x4a]
  67abce:	01 c2                	add    edx,eax
  67abd0:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  67abd7:	89 90 28 68 00 00    	mov    DWORD PTR [rax+0x6828],edx
  67abdd:	e9 b8 05 00 00       	jmp    67b19a
  67abe2:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67abe9:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  67abf0:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67abf7:	48 83 c0 05          	add    rax,0x5
  67abfb:	48 89 c6             	mov    rsi,rax
  67abfe:	48 8b 05 c3 38 81 01 	mov    rax,QWORD PTR [rip+0x18138c3]        # 1e8e4c8
  67ac05:	48 8d 78 28          	lea    rdi,[rax+0x28]
  67ac09:	e8 70 39 e5 ff       	call   4ce57e
  67ac0e:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  67ac12:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  67ac17:	0f 84 6d 05 00 00    	je     67b18a
  67ac1d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67ac24:	8b 40 31             	mov    eax,DWORD PTR [rax+0x31]
  67ac27:	83 f8 01             	cmp    eax,0x1
  67ac2a:	74 3b                	je     67ac67
  67ac2c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67ac33:	8b 48 29             	mov    ecx,DWORD PTR [rax+0x29]
  67ac36:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67ac3d:	8b 50 2d             	mov    edx,DWORD PTR [rax+0x2d]
  67ac40:	48 8b 05 79 25 81 01 	mov    rax,QWORD PTR [rip+0x1812579]        # 1e8d1c0
  67ac47:	48 8d 98 00 92 09 00 	lea    rbx,[rax+0x99200]
  67ac4e:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67ac55:	48 89 de             	mov    rsi,rbx
  67ac58:	48 89 c7             	mov    rdi,rax
  67ac5b:	b8 00 00 00 00       	mov    eax,0x0
  67ac60:	e8 53 13 dd ff       	call   44bfb8
  67ac65:	eb 71                	jmp    67acd8
  67ac67:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67ac6e:	8b 40 29             	mov    eax,DWORD PTR [rax+0x29]
  67ac71:	89 85 cc ef ff ff    	mov    DWORD PTR [rbp-0x1034],eax
  67ac77:	ba 07 45 2e c2       	mov    edx,0xc22e4507
  67ac7c:	8b 85 cc ef ff ff    	mov    eax,DWORD PTR [rbp-0x1034]
  67ac82:	f7 e2                	mul    edx
  67ac84:	89 d1                	mov    ecx,edx
  67ac86:	c1 e9 10             	shr    ecx,0x10
  67ac89:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67ac90:	8b 50 2d             	mov    edx,DWORD PTR [rax+0x2d]
  67ac93:	48 8b 05 26 25 81 01 	mov    rax,QWORD PTR [rip+0x1812526]        # 1e8d1c0
  67ac9a:	48 8d 98 00 93 09 00 	lea    rbx,[rax+0x99300]
  67aca1:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67aca8:	48 89 de             	mov    rsi,rbx
  67acab:	48 89 c7             	mov    rdi,rax
  67acae:	b8 00 00 00 00       	mov    eax,0x0
  67acb3:	e8 00 13 dd ff       	call   44bfb8
  67acb8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  67acbc:	8b 90 28 68 00 00    	mov    edx,DWORD PTR [rax+0x6828]
  67acc2:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  67acc9:	8b 40 2d             	mov    eax,DWORD PTR [rax+0x2d]
  67accc:	29 c2                	sub    edx,eax
  67acce:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  67acd2:	89 90 28 68 00 00    	mov    DWORD PTR [rax+0x6828],edx
  67acd8:	48 8d 85 d0 f9 ff ff 	lea    rax,[rbp-0x630]
  67acdf:	48 89 c7             	mov    rdi,rax
  67ace2:	e8 f1 06 dd ff       	call   44b3d8
  67ace7:	41 89 c4             	mov    r12d,eax
  67acea:	48 8b 05 cf 24 81 01 	mov    rax,QWORD PTR [rip+0x18124cf]        # 1e8d1c0
  67acf1:	48 8d 98 00 c4 05 00 	lea    rbx,[rax+0x5c400]
  67acf8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  67acfc:	48 89 c7             	mov    rdi,rax
  67acff:	e8 d8 f1 e3 ff       	call   4b9edc
  67ad04:	48 8d 95 d0 f9 ff ff 	lea    rdx,[rbp-0x630]
  67ad0b:	44 89 e1             	mov    ecx,r12d
  67ad0e:	48 89 de             	mov    rsi,rbx
  67ad11:	89 c7                	mov    edi,eax
  67ad13:	e8 54 90 08 00       	call   703d6c
  67ad18:	e9 7d 04 00 00       	jmp    67b19a
  67ad1d:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67ad24:	48 89 45 88          	mov    QWORD PTR [rbp-0x78],rax
  67ad28:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  67ad2c:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  67ad2f:	89 c3                	mov    ebx,eax
  67ad31:	e8 5f 7c ff ff       	call   672995
  67ad36:	89 de                	mov    esi,ebx
  67ad38:	48 89 c7             	mov    rdi,rax
  67ad3b:	e8 60 7a ff ff       	call   6727a0
  67ad40:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  67ad44:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  67ad49:	0f 84 3e 04 00 00    	je     67b18d
  67ad4f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  67ad53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  67ad56:	48 83 c0 28          	add    rax,0x28
  67ad5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  67ad5d:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  67ad61:	44 8b 42 01          	mov    r8d,DWORD PTR [rdx+0x1]
  67ad65:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  67ad69:	48 8d 7a 10          	lea    rdi,[rdx+0x10]
  67ad6d:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  67ad71:	8b 52 0a             	mov    edx,DWORD PTR [rdx+0xa]
  67ad74:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  67ad78:	0f b6 49 05          	movzx  ecx,BYTE PTR [rcx+0x5]
  67ad7c:	0f b6 f1             	movzx  esi,cl
  67ad7f:	48 8b 5d 90          	mov    rbx,QWORD PTR [rbp-0x70]
  67ad83:	48 89 f9             	mov    rcx,rdi
  67ad86:	48 89 df             	mov    rdi,rbx
  67ad89:	ff d0                	call   rax
  67ad8b:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  67ad92:	00 00 00
  67ad95:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67ad9c:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  67ada0:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  67ada5:	0f 84 e5 03 00 00    	je     67b190
  67adab:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  67adaf:	44 8b 60 01          	mov    r12d,DWORD PTR [rax+0x1]
  67adb3:	48 8b 5d 98          	mov    rbx,QWORD PTR [rbp-0x68]
  67adb7:	e8 18 f6 e3 ff       	call   4ba3d4
  67adbc:	44 89 e2             	mov    edx,r12d
  67adbf:	48 89 de             	mov    rsi,rbx
  67adc2:	48 89 c7             	mov    rdi,rax
  67adc5:	e8 28 40 62 00       	call   c9edf2
  67adca:	e9 cb 03 00 00       	jmp    67b19a
  67adcf:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67add6:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  67adda:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  67addf:	0f 84 ae 03 00 00    	je     67b193
  67ade5:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  67ade9:	48 83 c0 02          	add    rax,0x2
  67aded:	ba 20 00 00 00       	mov    edx,0x20
  67adf2:	48 89 c6             	mov    rsi,rax
  67adf5:	48 8b 05 cc 36 81 01 	mov    rax,QWORD PTR [rip+0x18136cc]        # 1e8e4c8
  67adfc:	48 8d b8 e9 2f 1a 00 	lea    rdi,[rax+0x1a2fe9]
  67ae03:	e8 00 02 dd ff       	call   44b008
  67ae08:	48 8b 05 b9 36 81 01 	mov    rax,QWORD PTR [rip+0x18136b9]        # 1e8e4c8
  67ae0f:	c6 80 08 30 1a 00 00 	mov    BYTE PTR [rax+0x1a3008],0x0
  67ae16:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  67ae1a:	48 83 c0 22          	add    rax,0x22
  67ae1e:	48 89 c6             	mov    rsi,rax
  67ae21:	48 8b 05 50 0b 81 01 	mov    rax,QWORD PTR [rip+0x1810b50]        # 1e8b978
  67ae28:	48 89 c7             	mov    rdi,rax
  67ae2b:	e8 56 01 fe ff       	call   65af86
  67ae30:	e9 65 03 00 00       	jmp    67b19a
  67ae35:	e8 9a f5 e3 ff       	call   4ba3d4
  67ae3a:	b9 00 00 00 00       	mov    ecx,0x0
  67ae3f:	ba 00 00 00 00       	mov    edx,0x0
  67ae44:	be 01 00 00 00       	mov    esi,0x1
  67ae49:	48 89 c7             	mov    rdi,rax
  67ae4c:	e8 07 92 62 00       	call   ca4058
  67ae51:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  67ae58:	00 00 00
  67ae5b:	e9 3a 03 00 00       	jmp    67b19a
  67ae60:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67ae67:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  67ae6b:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  67ae72:	00
  67ae73:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  67ae77:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  67ae7b:	0f b6 c0             	movzx  eax,al
  67ae7e:	83 f8 02             	cmp    eax,0x2
  67ae81:	74 25                	je     67aea8
  67ae83:	83 f8 02             	cmp    eax,0x2
  67ae86:	7f 07                	jg     67ae8f
  67ae88:	83 f8 01             	cmp    eax,0x1
  67ae8b:	74 0e                	je     67ae9b
  67ae8d:	eb 3e                	jmp    67aecd
  67ae8f:	83 f8 03             	cmp    eax,0x3
  67ae92:	74 21                	je     67aeb5
  67ae94:	83 f8 04             	cmp    eax,0x4
  67ae97:	74 29                	je     67aec2
  67ae99:	eb 32                	jmp    67aecd
  67ae9b:	48 8d 05 3a 29 d3 00 	lea    rax,[rip+0xd3293a]        # 13ad7dc
  67aea2:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  67aea6:	eb 25                	jmp    67aecd
  67aea8:	48 8d 05 35 29 d3 00 	lea    rax,[rip+0xd32935]        # 13ad7e4
  67aeaf:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  67aeb3:	eb 18                	jmp    67aecd
  67aeb5:	48 8d 05 2f 29 d3 00 	lea    rax,[rip+0xd3292f]        # 13ad7eb
  67aebc:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  67aec0:	eb 0b                	jmp    67aecd
  67aec2:	48 8d 05 28 29 d3 00 	lea    rax,[rip+0xd32928]        # 13ad7f1
  67aec9:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  67aecd:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  67aed4:	00 00 00
  67aed7:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  67aedc:	0f 84 b4 02 00 00    	je     67b196
  67aee2:	bf 00 00 00 00       	mov    edi,0x0
  67aee7:	e8 65 79 8e 00       	call   f62851
  67aeec:	84 c0                	test   al,al
  67aeee:	74 26                	je     67af16
  67aef0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  67aef4:	8b 50 03             	mov    edx,DWORD PTR [rax+0x3]
  67aef7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  67aefb:	48 89 c6             	mov    rsi,rax
  67aefe:	bf 00 00 00 00       	mov    edi,0x0
  67af03:	e8 5c 77 8e 00       	call   f62664
  67af08:	83 f0 01             	xor    eax,0x1
  67af0b:	84 c0                	test   al,al
  67af0d:	74 07                	je     67af16
  67af0f:	b8 01 00 00 00       	mov    eax,0x1
  67af14:	eb 05                	jmp    67af1b
  67af16:	b8 00 00 00 00       	mov    eax,0x0
  67af1b:	84 c0                	test   al,al
  67af1d:	74 2c                	je     67af4b
  67af1f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  67af23:	48 89 c2             	mov    rdx,rax
  67af26:	48 8d 35 cb 28 d3 00 	lea    rsi,[rip+0xd328cb]        # 13ad7f8
  67af2d:	bf 03 00 00 01       	mov    edi,0x1000003
  67af32:	b8 00 00 00 00       	mov    eax,0x0
  67af37:	e8 60 53 8e 00       	call   f6029c
  67af3c:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  67af43:	00 00 00
  67af46:	e9 4f 02 00 00       	jmp    67b19a
  67af4b:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  67af52:	00 00 00
  67af55:	e9 40 02 00 00       	jmp    67b19a
  67af5a:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67af61:	89 c2                	mov    edx,eax
  67af63:	48 8b 05 5e 35 81 01 	mov    rax,QWORD PTR [rip+0x181355e]        # 1e8e4c8
  67af6a:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  67af71:	89 d6                	mov    esi,edx
  67af73:	48 89 c7             	mov    rdi,rax
  67af76:	e8 c1 9f e5 ff       	call   4d4f3c
  67af7b:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  67af7f:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  67af84:	0f 84 0f 02 00 00    	je     67b199
  67af8a:	48 83 bd e0 ef ff ff 	cmp    QWORD PTR [rbp-0x1020],0x0
  67af91:	00
  67af92:	74 09                	je     67af9d
  67af94:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  67af9b:	eb 07                	jmp    67afa4
  67af9d:	48 8d 05 42 23 d3 00 	lea    rax,[rip+0xd32342]        # 13ad2e6
  67afa4:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  67afa8:	e8 9b 29 61 00       	call   c8d948
  67afad:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  67afb1:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  67afb5:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  67afbc:	00
  67afbd:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  67afc4:	00
  67afc5:	41 b9 00 00 00 00    	mov    r9d,0x0
  67afcb:	41 b8 00 00 00 00    	mov    r8d,0x0
  67afd1:	be 0e 00 00 00       	mov    esi,0xe
  67afd6:	48 89 c7             	mov    rdi,rax
  67afd9:	e8 4c 2a 61 00       	call   c8da2a
  67afde:	e9 b7 01 00 00       	jmp    67b19a
  67afe3:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  67afea:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  67afee:	e8 e1 8e 00 00       	call   683ed4
  67aff3:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  67aff7:	48 89 d6             	mov    rsi,rdx
  67affa:	48 89 c7             	mov    rdi,rax
  67affd:	e8 68 7f 73 00       	call   db2f6a
  67b002:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  67b008:	e9 8d 01 00 00       	jmp    67b19a
  67b00d:	c7 85 84 fb ff ff 00 	mov    DWORD PTR [rbp-0x47c],0x0
  67b014:	00 00 00
  67b017:	e9 7e 01 00 00       	jmp    67b19a
  67b01c:	90                   	nop
  67b01d:	e9 78 01 00 00       	jmp    67b19a
  67b022:	90                   	nop
  67b023:	e9 72 01 00 00       	jmp    67b19a
  67b028:	90                   	nop
  67b029:	e9 6c 01 00 00       	jmp    67b19a
  67b02e:	90                   	nop
  67b02f:	e9 66 01 00 00       	jmp    67b19a
  67b034:	90                   	nop
  67b035:	e9 60 01 00 00       	jmp    67b19a
  67b03a:	90                   	nop
  67b03b:	e9 5a 01 00 00       	jmp    67b19a
  67b040:	90                   	nop
  67b041:	e9 54 01 00 00       	jmp    67b19a
  67b046:	90                   	nop
  67b047:	e9 4e 01 00 00       	jmp    67b19a
  67b04c:	90                   	nop
  67b04d:	e9 48 01 00 00       	jmp    67b19a
  67b052:	90                   	nop
  67b053:	e9 42 01 00 00       	jmp    67b19a
  67b058:	90                   	nop
  67b059:	e9 3c 01 00 00       	jmp    67b19a
  67b05e:	90                   	nop
  67b05f:	e9 36 01 00 00       	jmp    67b19a
  67b064:	90                   	nop
  67b065:	e9 30 01 00 00       	jmp    67b19a
  67b06a:	90                   	nop
  67b06b:	e9 2a 01 00 00       	jmp    67b19a
  67b070:	90                   	nop
  67b071:	e9 24 01 00 00       	jmp    67b19a
  67b076:	90                   	nop
  67b077:	e9 1e 01 00 00       	jmp    67b19a
  67b07c:	90                   	nop
  67b07d:	e9 18 01 00 00       	jmp    67b19a
  67b082:	90                   	nop
  67b083:	e9 12 01 00 00       	jmp    67b19a
  67b088:	90                   	nop
  67b089:	e9 0c 01 00 00       	jmp    67b19a
  67b08e:	90                   	nop
  67b08f:	e9 06 01 00 00       	jmp    67b19a
  67b094:	90                   	nop
  67b095:	e9 00 01 00 00       	jmp    67b19a
  67b09a:	90                   	nop
  67b09b:	e9 fa 00 00 00       	jmp    67b19a
  67b0a0:	90                   	nop
  67b0a1:	e9 f4 00 00 00       	jmp    67b19a
  67b0a6:	90                   	nop
  67b0a7:	e9 ee 00 00 00       	jmp    67b19a
  67b0ac:	90                   	nop
  67b0ad:	e9 e8 00 00 00       	jmp    67b19a
  67b0b2:	90                   	nop
  67b0b3:	e9 e2 00 00 00       	jmp    67b19a
  67b0b8:	90                   	nop
  67b0b9:	e9 dc 00 00 00       	jmp    67b19a
  67b0be:	90                   	nop
  67b0bf:	e9 d6 00 00 00       	jmp    67b19a
  67b0c4:	90                   	nop
  67b0c5:	e9 d0 00 00 00       	jmp    67b19a
  67b0ca:	90                   	nop
  67b0cb:	e9 ca 00 00 00       	jmp    67b19a
  67b0d0:	90                   	nop
  67b0d1:	e9 c4 00 00 00       	jmp    67b19a
  67b0d6:	90                   	nop
  67b0d7:	e9 be 00 00 00       	jmp    67b19a
  67b0dc:	90                   	nop
  67b0dd:	e9 b8 00 00 00       	jmp    67b19a
  67b0e2:	90                   	nop
  67b0e3:	e9 b2 00 00 00       	jmp    67b19a
  67b0e8:	90                   	nop
  67b0e9:	e9 ac 00 00 00       	jmp    67b19a
  67b0ee:	90                   	nop
  67b0ef:	e9 a6 00 00 00       	jmp    67b19a
  67b0f4:	90                   	nop
  67b0f5:	e9 a0 00 00 00       	jmp    67b19a
  67b0fa:	90                   	nop
  67b0fb:	e9 9a 00 00 00       	jmp    67b19a
  67b100:	90                   	nop
  67b101:	e9 94 00 00 00       	jmp    67b19a
  67b106:	90                   	nop
  67b107:	e9 8e 00 00 00       	jmp    67b19a
  67b10c:	90                   	nop
  67b10d:	e9 88 00 00 00       	jmp    67b19a
  67b112:	90                   	nop
  67b113:	e9 82 00 00 00       	jmp    67b19a
  67b118:	90                   	nop
  67b119:	eb 7f                	jmp    67b19a
  67b11b:	90                   	nop
  67b11c:	eb 7c                	jmp    67b19a
  67b11e:	90                   	nop
  67b11f:	eb 79                	jmp    67b19a
  67b121:	90                   	nop
  67b122:	eb 76                	jmp    67b19a
  67b124:	90                   	nop
  67b125:	eb 73                	jmp    67b19a
  67b127:	90                   	nop
  67b128:	eb 70                	jmp    67b19a
  67b12a:	90                   	nop
  67b12b:	eb 6d                	jmp    67b19a
  67b12d:	90                   	nop
  67b12e:	eb 6a                	jmp    67b19a
  67b130:	90                   	nop
  67b131:	eb 67                	jmp    67b19a
  67b133:	90                   	nop
  67b134:	eb 64                	jmp    67b19a
  67b136:	90                   	nop
  67b137:	eb 61                	jmp    67b19a
  67b139:	90                   	nop
  67b13a:	eb 5e                	jmp    67b19a
  67b13c:	90                   	nop
  67b13d:	eb 5b                	jmp    67b19a
  67b13f:	90                   	nop
  67b140:	eb 58                	jmp    67b19a
  67b142:	90                   	nop
  67b143:	eb 55                	jmp    67b19a
  67b145:	90                   	nop
  67b146:	eb 52                	jmp    67b19a
  67b148:	90                   	nop
  67b149:	eb 4f                	jmp    67b19a
  67b14b:	90                   	nop
  67b14c:	eb 4c                	jmp    67b19a
  67b14e:	90                   	nop
  67b14f:	eb 49                	jmp    67b19a
  67b151:	90                   	nop
  67b152:	eb 46                	jmp    67b19a
  67b154:	90                   	nop
  67b155:	eb 43                	jmp    67b19a
  67b157:	90                   	nop
  67b158:	eb 40                	jmp    67b19a
  67b15a:	90                   	nop
  67b15b:	eb 3d                	jmp    67b19a
  67b15d:	90                   	nop
  67b15e:	eb 3a                	jmp    67b19a
  67b160:	90                   	nop
  67b161:	eb 37                	jmp    67b19a
  67b163:	90                   	nop
  67b164:	eb 34                	jmp    67b19a
  67b166:	90                   	nop
  67b167:	eb 31                	jmp    67b19a
  67b169:	90                   	nop
  67b16a:	eb 2e                	jmp    67b19a
  67b16c:	90                   	nop
  67b16d:	eb 2b                	jmp    67b19a
  67b16f:	90                   	nop
  67b170:	eb 28                	jmp    67b19a
  67b172:	90                   	nop
  67b173:	eb 25                	jmp    67b19a
  67b175:	90                   	nop
  67b176:	eb 22                	jmp    67b19a
  67b178:	90                   	nop
  67b179:	eb 1f                	jmp    67b19a
  67b17b:	90                   	nop
  67b17c:	eb 1c                	jmp    67b19a
  67b17e:	90                   	nop
  67b17f:	eb 19                	jmp    67b19a
  67b181:	90                   	nop
  67b182:	eb 16                	jmp    67b19a
  67b184:	90                   	nop
  67b185:	eb 13                	jmp    67b19a
  67b187:	90                   	nop
  67b188:	eb 10                	jmp    67b19a
  67b18a:	90                   	nop
  67b18b:	eb 0d                	jmp    67b19a
  67b18d:	90                   	nop
  67b18e:	eb 0a                	jmp    67b19a
  67b190:	90                   	nop
  67b191:	eb 07                	jmp    67b19a
  67b193:	90                   	nop
  67b194:	eb 04                	jmp    67b19a
  67b196:	90                   	nop
  67b197:	eb 01                	jmp    67b19a
  67b199:	90                   	nop
  67b19a:	8b 85 84 fb ff ff    	mov    eax,DWORD PTR [rbp-0x47c]
  67b1a0:	48 81 c4 68 10 00 00 	add    rsp,0x1068
  67b1a7:	5b                   	pop    rbx
  67b1a8:	41 5c                	pop    r12
  67b1aa:	41 5d                	pop    r13
  67b1ac:	41 5e                	pop    r14
  67b1ae:	41 5f                	pop    r15
  67b1b0:	c9                   	leave
  67b1b1:	c3                   	ret
