# Bounded decoded slice; enclosing FDE 5afb1a..5b4483; not a full function
  5b0a4d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a53:	be 01 00 00 00       	mov    esi,0x1
  5b0a58:	48 89 c7             	mov    rdi,rax
  5b0a5b:	e8 da 3d f2 ff       	call   4d483a
  5b0a60:	3d 40 0d 03 00       	cmp    eax,0x30d40
  5b0a65:	0f 9f c0             	setg   al
  5b0a68:	84 c0                	test   al,al
  5b0a6a:	74 47                	je     5b0ab3
  5b0a6c:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0a73:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0a79:	be 01 00 00 00       	mov    esi,0x1
  5b0a7e:	48 89 c7             	mov    rdi,rax
  5b0a81:	e8 b4 3d f2 ff       	call   4d483a
  5b0a86:	89 c1                	mov    ecx,eax
  5b0a88:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b0a8d:	89 c8                	mov    eax,ecx
  5b0a8f:	f7 ea                	imul   edx
  5b0a91:	c1 fa 0c             	sar    edx,0xc
  5b0a94:	89 c8                	mov    eax,ecx
  5b0a96:	c1 f8 1f             	sar    eax,0x1f
  5b0a99:	29 c2                	sub    edx,eax
  5b0a9b:	48 8b 05 26 da 8d 01 	mov    rax,QWORD PTR [rip+0x18dda26]        # 1e8e4c8
  5b0aa2:	8b 80 80 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f80]
  5b0aa8:	0f af c2             	imul   eax,edx
  5b0aab:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
  5b0ab1:	eb 49                	jmp    5b0afc
  5b0ab3:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0aba:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0ac0:	be 01 00 00 00       	mov    esi,0x1
  5b0ac5:	48 89 c7             	mov    rdi,rax
  5b0ac8:	e8 6d 3d f2 ff       	call   4d483a
  5b0acd:	48 8b 15 f4 d9 8d 01 	mov    rdx,QWORD PTR [rip+0x18dd9f4]        # 1e8e4c8
  5b0ad4:	8b 92 80 6f 12 00    	mov    edx,DWORD PTR [rdx+0x126f80]
  5b0ada:	89 c1                	mov    ecx,eax
  5b0adc:	0f af ca             	imul   ecx,edx
  5b0adf:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5b0ae4:	89 c8                	mov    eax,ecx
  5b0ae6:	f7 ea                	imul   edx
  5b0ae8:	c1 fa 0c             	sar    edx,0xc
  5b0aeb:	89 c8                	mov    eax,ecx
  5b0aed:	c1 f8 1f             	sar    eax,0x1f
  5b0af0:	89 d1                	mov    ecx,edx
  5b0af2:	29 c1                	sub    ecx,eax
  5b0af4:	89 c8                	mov    eax,ecx
  5b0af6:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
  5b0afc:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b03:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  5b0b0a:	8b 85 fc fd ff ff    	mov    eax,DWORD PTR [rbp-0x204]
  5b0b10:	b9 01 00 00 00       	mov    ecx,0x1
  5b0b15:	89 c2                	mov    edx,eax
  5b0b17:	be 02 00 00 00       	mov    esi,0x2
  5b0b1c:	48 89 df             	mov    rdi,rbx
  5b0b1f:	e8 bc a0 05 00       	call   60abe0
  5b0b24:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b31:	be 02 00 00 00       	mov    esi,0x2
  5b0b36:	48 89 c7             	mov    rdi,rax
  5b0b39:	e8 fc 3c f2 ff       	call   4d483a
  5b0b3e:	89 c3                	mov    ebx,eax
  5b0b40:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b47:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b4d:	be 01 00 00 00       	mov    esi,0x1
  5b0b52:	48 89 c7             	mov    rdi,rax
  5b0b55:	e8 e0 3c f2 ff       	call   4d483a
  5b0b5a:	39 c3                	cmp    ebx,eax
  5b0b5c:	0f 9f c0             	setg   al
  5b0b5f:	84 c0                	test   al,al
  5b0b61:	74 4d                	je     5b0bb0
  5b0b63:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0b6a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b0b70:	be 01 00 00 00       	mov    esi,0x1
  5b0b75:	48 89 c7             	mov    rdi,rax
  5b0b78:	e8 bd 3c f2 ff       	call   4d483a
  5b0b7d:	48 8b 95 88 fb ff ff 	mov    rdx,QWORD PTR [rbp-0x478]
  5b0b84:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5b0b8b:	b9 00 00 00 00       	mov    ecx,0x0
  5b0b90:	89 c2                	mov    edx,eax
  5b0b92:	be 02 00 00 00       	mov    esi,0x2
  5b0b97:	48 89 df             	mov    rdi,rbx
  5b0b9a:	e8 41 a0 05 00       	call   60abe0
  5b0b9f:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0ba6:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  5b0bad:	00 00 00 
  5b0bb0:	48 8b 05 b1 d3 8d 01 	mov    rax,QWORD PTR [rip+0x18dd3b1]        # 1e8df68
  5b0bb7:	48 89 c7             	mov    rdi,rax
  5b0bba:	e8 cb 3e f2 ff       	call   4d4a8a
