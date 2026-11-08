  5c58cf:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  5c58d6:	0f 84 07 04 00 00    	je     5c5ce3
  5c58dc:	83 bd 54 ff ff ff 03 	cmp    DWORD PTR [rbp-0xac],0x3
  5c58e3:	74 09                	je     5c58ee
  5c58e5:	83 bd 54 ff ff ff 19 	cmp    DWORD PTR [rbp-0xac],0x19
  5c58ec:	75 0c                	jne    5c58fa
  5c58ee:	c7 45 c0 ff ff ff ff 	mov    DWORD PTR [rbp-0x40],0xffffffff
  5c58f5:	e9 25 03 00 00       	jmp    5c5c1f
  5c58fa:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  5c5900:	89 c6                	mov    esi,eax
  5c5902:	48 8b 05 17 80 8c 01 	mov    rax,QWORD PTR [rip+0x18c8017]        # 1e8d920
  5c5909:	48 89 c7             	mov    rdi,rax
  5c590c:	e8 8b 1a 01 00       	call   5d739c
  5c5911:	89 85 40 ff ff ff    	mov    DWORD PTR [rbp-0xc0],eax
  5c5917:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c591e:	48 8d 90 90 09 00 00 	lea    rdx,[rax+0x990]
  5c5925:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  5c592c:	48 89 c6             	mov    rsi,rax
  5c592f:	48 89 d7             	mov    rdi,rdx
  5c5932:	e8 39 de f2 ff       	call   4f3770
  5c5937:	8b 00                	mov    eax,DWORD PTR [rax]
  5c5939:	3d fe ff 00 00       	cmp    eax,0xfffe
  5c593e:	0f 9f c0             	setg   al
  5c5941:	84 c0                	test   al,al
  5c5943:	74 1d                	je     5c5962
  5c5945:	48 8b 05 7c 8b 8c 01 	mov    rax,QWORD PTR [rip+0x18c8b7c]        # 1e8e4c8
  5c594c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5c594f:	ba ff ff ff 7f       	mov    edx,0x7fffffff
  5c5954:	89 d1                	mov    ecx,edx
  5c5956:	29 c1                	sub    ecx,eax
  5c5958:	89 c8                	mov    eax,ecx
  5c595a:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5c595d:	e9 bd 02 00 00       	jmp    5c5c1f
  5c5962:	8b 85 2c ff ff ff    	mov    eax,DWORD PTR [rbp-0xd4]
  5c5968:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5c596b:	c7 45 c8 00 00 00 00 	mov    DWORD PTR [rbp-0x38],0x0
  5c5972:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5979:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c597c:	48 83 c0 10          	add    rax,0x10
  5c5980:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5983:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c598a:	be 18 00 00 00       	mov    esi,0x18
  5c598f:	48 89 d7             	mov    rdi,rdx
  5c5992:	ff d0                	call   rax
  5c5994:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5c5997:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5c599b:	75 1f                	jne    5c59bc
  5c599d:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c59a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c59aa:	be 3f 00 00 00       	mov    esi,0x3f
  5c59af:	48 89 c7             	mov    rdi,rax
  5c59b2:	e8 83 ee f0 ff       	call   4d483a
  5c59b7:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c59ba:	eb 45                	jmp    5c5a01
  5c59bc:	83 7d cc 01          	cmp    DWORD PTR [rbp-0x34],0x1
  5c59c0:	75 3f                	jne    5c5a01
  5c59c2:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c59c9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c59cf:	be 3e 00 00 00       	mov    esi,0x3e
  5c59d4:	48 89 c7             	mov    rdi,rax
  5c59d7:	e8 5e ee f0 ff       	call   4d483a
  5c59dc:	89 c3                	mov    ebx,eax
  5c59de:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c59e5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c59eb:	be 15 01 00 00       	mov    esi,0x115
  5c59f0:	48 89 c7             	mov    rdi,rax
  5c59f3:	e8 42 ee f0 ff       	call   4d483a
  5c59f8:	89 da                	mov    edx,ebx
  5c59fa:	29 c2                	sub    edx,eax
  5c59fc:	89 d0                	mov    eax,edx
  5c59fe:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5a01:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5a08:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5a0e:	be 0c 01 00 00       	mov    esi,0x10c
  5c5a13:	48 89 c7             	mov    rdi,rax
  5c5a16:	e8 1f ee f0 ff       	call   4d483a
  5c5a1b:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5a1e:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5a25:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5a2b:	be 0d 01 00 00       	mov    esi,0x10d
  5c5a30:	48 89 c7             	mov    rdi,rax
  5c5a33:	e8 02 ee f0 ff       	call   4d483a
  5c5a38:	29 45 c8             	sub    DWORD PTR [rbp-0x38],eax
  5c5a3b:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c5a42:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5a48:	be 1a 01 00 00       	mov    esi,0x11a
  5c5a4d:	48 89 c7             	mov    rdi,rax
  5c5a50:	e8 e5 ed f0 ff       	call   4d483a
  5c5a55:	29 45 c8             	sub    DWORD PTR [rbp-0x38],eax
  5c5a58:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  5c5a5e:	89 c6                	mov    esi,eax
  5c5a60:	48 8b 05 b9 7e 8c 01 	mov    rax,QWORD PTR [rip+0x18c7eb9]        # 1e8d920
  5c5a67:	48 89 c7             	mov    rdi,rax
  5c5a6a:	e8 2d 19 01 00       	call   5d739c
  5c5a6f:	89 85 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],eax
  5c5a75:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5a7c:	48 8d 90 90 09 00 00 	lea    rdx,[rax+0x990]
  5c5a83:	48 8d 85 44 ff ff ff 	lea    rax,[rbp-0xbc]
  5c5a8a:	48 89 c6             	mov    rsi,rax
  5c5a8d:	48 89 d7             	mov    rdi,rdx
  5c5a90:	e8 db dc f2 ff       	call   4f3770
  5c5a95:	8b 00                	mov    eax,DWORD PTR [rax]
  5c5a97:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5a9a:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5aa1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5aa4:	48 83 c0 10          	add    rax,0x10
  5c5aa8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5aab:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c5ab2:	be 06 00 00 00       	mov    esi,0x6
  5c5ab7:	48 89 d7             	mov    rdi,rdx
  5c5aba:	ff d0                	call   rax
  5c5abc:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5c5abf:	83 7d d0 08          	cmp    DWORD PTR [rbp-0x30],0x8
  5c5ac3:	75 1f                	jne    5c5ae4
  5c5ac5:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5acc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5ad2:	be dc 00 00 00       	mov    esi,0xdc
  5c5ad7:	48 89 c7             	mov    rdi,rax
  5c5ada:	e8 5b ed f0 ff       	call   4d483a
  5c5adf:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5ae2:	eb 4e                	jmp    5c5b32
  5c5ae4:	83 7d d0 0a          	cmp    DWORD PTR [rbp-0x30],0xa
  5c5ae8:	75 1f                	jne    5c5b09
  5c5aea:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5af1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5af7:	be dd 00 00 00       	mov    esi,0xdd
  5c5afc:	48 89 c7             	mov    rdi,rax
  5c5aff:	e8 36 ed f0 ff       	call   4d483a
  5c5b04:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5b07:	eb 29                	jmp    5c5b32
  5c5b09:	83 7d d0 0f          	cmp    DWORD PTR [rbp-0x30],0xf
  5c5b0d:	7e 23                	jle    5c5b32
  5c5b0f:	83 7d d0 13          	cmp    DWORD PTR [rbp-0x30],0x13
  5c5b13:	7f 1d                	jg     5c5b32
  5c5b15:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5b1c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5b22:	be 70 01 00 00       	mov    esi,0x170
  5c5b27:	48 89 c7             	mov    rdi,rax
  5c5b2a:	e8 0b ed f0 ff       	call   4d483a
  5c5b2f:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5b32:	83 bd 54 ff ff ff 0a 	cmp    DWORD PTR [rbp-0xac],0xa
  5c5b39:	75 1d                	jne    5c5b58
  5c5b3b:	48 8b 85 40 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1c0]
  5c5b42:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c5b48:	be 7d 00 00 00       	mov    esi,0x7d
  5c5b4d:	48 89 c7             	mov    rdi,rax
  5c5b50:	e8 e5 ec f0 ff       	call   4d483a
  5c5b55:	01 45 c8             	add    DWORD PTR [rbp-0x38],eax
  5c5b58:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5b5f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5b62:	48 83 c0 10          	add    rax,0x10
  5c5b66:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5b69:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c5b70:	be 22 00 00 00       	mov    esi,0x22
  5c5b75:	48 89 d7             	mov    rdi,rdx
  5c5b78:	ff d0                	call   rax
  5c5b7a:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5c5b7d:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5c5b80:	89 c1                	mov    ecx,eax
  5c5b82:	0f af 4d d4          	imul   ecx,DWORD PTR [rbp-0x2c]
  5c5b86:	ba d3 4d 62 10       	mov    edx,0x10624dd3
  5c5b8b:	89 c8                	mov    eax,ecx
  5c5b8d:	f7 ea                	imul   edx
  5c5b8f:	c1 fa 06             	sar    edx,0x6
  5c5b92:	89 c8                	mov    eax,ecx
  5c5b94:	c1 f8 1f             	sar    eax,0x1f
  5c5b97:	89 d1                	mov    ecx,edx
  5c5b99:	29 c1                	sub    ecx,eax
  5c5b9b:	89 c8                	mov    eax,ecx
  5c5b9d:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  5c5ba0:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  5c5ba3:	83 c0 64             	add    eax,0x64
  5c5ba6:	89 c1                	mov    ecx,eax
  5c5ba8:	0f af 4d c0          	imul   ecx,DWORD PTR [rbp-0x40]
  5c5bac:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c5bb1:	89 c8                	mov    eax,ecx
  5c5bb3:	f7 ea                	imul   edx
  5c5bb5:	c1 fa 05             	sar    edx,0x5
  5c5bb8:	89 c8                	mov    eax,ecx
  5c5bba:	c1 f8 1f             	sar    eax,0x1f
  5c5bbd:	89 d1                	mov    ecx,edx
  5c5bbf:	29 c1                	sub    ecx,eax
  5c5bc1:	89 c8                	mov    eax,ecx
  5c5bc3:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5c5bc6:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5c5bca:	7e 46                	jle    5c5c12
  5c5bcc:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5bd3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5bd6:	48 83 c0 10          	add    rax,0x10
  5c5bda:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5bdd:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c5be4:	be 23 00 00 00       	mov    esi,0x23
  5c5be9:	48 89 d7             	mov    rdi,rdx
  5c5bec:	ff d0                	call   rax
  5c5bee:	89 c2                	mov    edx,eax
  5c5bf0:	89 d0                	mov    eax,edx
  5c5bf2:	c1 e0 03             	shl    eax,0x3
  5c5bf5:	01 d0                	add    eax,edx
  5c5bf7:	01 c0                	add    eax,eax
  5c5bf9:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5c5bfc:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5c5c00:	7e 1d                	jle    5c5c1f
  5c5c02:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5c5c05:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  5c5c08:	7e 15                	jle    5c5c1f
  5c5c0a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c5c0d:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5c5c10:	eb 0d                	jmp    5c5c1f
  5c5c12:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5c5c16:	79 07                	jns    5c5c1f
  5c5c18:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  5c5c1f:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5c26:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5c29:	48 83 c0 10          	add    rax,0x10
  5c5c2d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5c30:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c5c37:	be 07 00 00 00       	mov    esi,0x7
  5c5c3c:	48 89 d7             	mov    rdi,rdx
  5c5c3f:	ff d0                	call   rax
  5c5c41:	85 c0                	test   eax,eax
  5c5c43:	0f 94 c0             	sete   al
  5c5c46:	0f b6 c0             	movzx  eax,al
  5c5c49:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5c5c4c:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  5c5c50:	0f 84 8d 00 00 00    	je     5c5ce3
  5c5c56:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  5c5c5d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5c60:	48 83 c0 10          	add    rax,0x10
  5c5c64:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5c5c67:	48 8b 95 48 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1b8]
  5c5c6e:	be 00 00 00 00       	mov    esi,0x0
  5c5c73:	48 89 d7             	mov    rdi,rdx
  5c5c76:	ff d0                	call   rax
  5c5c78:	89 c2                	mov    edx,eax
  5c5c7a:	48 8b 85 58 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a8]
  5c5c81:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5c5c84:	8b b5 7c ff ff ff    	mov    esi,DWORD PTR [rbp-0x84]
  5c5c8a:	48 8d 9d 60 fe ff ff 	lea    rbx,[rbp-0x1a0]
  5c5c91:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  5c5c98:	00
  5c5c99:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  5c5c9c:	89 4c 24 28          	mov    DWORD PTR [rsp+0x28],ecx
  5c5ca0:	8b 8d 50 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xb0]
  5c5ca6:	89 4c 24 20          	mov    DWORD PTR [rsp+0x20],ecx
  5c5caa:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  5c5cb1:	00
  5c5cb2:	c7 44 24 10 01 00 00 	mov    DWORD PTR [rsp+0x10],0x1
  5c5cb9:	00
  5c5cba:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  5c5cc1:	00
  5c5cc2:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  5c5cc5:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  5c5cc8:	41 89 f1             	mov    r9d,esi
  5c5ccb:	49 89 d8             	mov    r8,rbx
  5c5cce:	8b 4d 10             	mov    ecx,DWORD PTR [rbp+0x10]
  5c5cd1:	89 c6                	mov    esi,eax
  5c5cd3:	48 8b 05 0e 6d 8c 01 	mov    rax,QWORD PTR [rip+0x18c6d0e]        # 1e8c9e8
  5c5cda:	48 8d 78 38          	lea    rdi,[rax+0x38]
  5c5cde:	e8 c1 96 14 00       	call   70f3a4
