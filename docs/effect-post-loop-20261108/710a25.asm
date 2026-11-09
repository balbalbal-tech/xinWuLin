  710a25:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710a2b:	89 c6                	mov    esi,eax
  710a2d:	48 8b 05 ec ce 77 01 	mov    rax,QWORD PTR [rip+0x177ceec]        # 1e8d920
  710a34:	48 89 c7             	mov    rdi,rax
  710a37:	e8 d2 69 ec ff       	call   5d740e
  710a3c:	85 c0                	test   eax,eax
  710a3e:	74 24                	je     710a64
  710a40:	8b 95 3c f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c4]
  710a46:	48 8b 05 7b da 77 01 	mov    rax,QWORD PTR [rip+0x177da7b]        # 1e8e4c8
  710a4d:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710a50:	39 c2                	cmp    edx,eax
  710a52:	7f 09                	jg     710a5d
  710a54:	83 bd 3c f8 ff ff ff 	cmp    DWORD PTR [rbp-0x7c4],0xffffffff
  710a5b:	75 07                	jne    710a64
  710a5d:	b8 01 00 00 00       	mov    eax,0x1
  710a62:	eb 05                	jmp    710a69
  710a64:	b8 00 00 00 00       	mov    eax,0x0
  710a69:	84 c0                	test   al,al
  710a6b:	0f 84 c9 00 00 00    	je     710b3a
  710a71:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710a75:	48 89 c7             	mov    rdi,rax
  710a78:	e8 17 f1 ee ff       	call   5ffb94
  710a7d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  710a81:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  710a86:	74 6c                	je     710af4
  710a88:	83 bd 3c f8 ff ff ff 	cmp    DWORD PTR [rbp-0x7c4],0xffffffff
  710a8f:	75 28                	jne    710ab9
  710a91:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  710a95:	8b 9d 40 f8 ff ff    	mov    ebx,DWORD PTR [rbp-0x7c0]
  710a9b:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710aa2:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  710aa8:	b9 01 00 00 00       	mov    ecx,0x1
  710aad:	89 de                	mov    esi,ebx
  710aaf:	48 89 c7             	mov    rdi,rax
  710ab2:	e8 e9 ec ff ff       	call   70f7a0
  710ab7:	eb 3b                	jmp    710af4
  710ab9:	48 8b 05 08 da 77 01 	mov    rax,QWORD PTR [rip+0x177da08]        # 1e8e4c8
  710ac0:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710ac3:	8b 95 3c f8 ff ff    	mov    edx,DWORD PTR [rbp-0x7c4]
  710ac9:	89 d1                	mov    ecx,edx
  710acb:	29 c1                	sub    ecx,eax
  710acd:	89 c8                	mov    eax,ecx
  710acf:	89 c1                	mov    ecx,eax
  710ad1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  710ad5:	8b 9d 40 f8 ff ff    	mov    ebx,DWORD PTR [rbp-0x7c0]
  710adb:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  710ae2:	41 89 c8             	mov    r8d,ecx
  710ae5:	b9 01 00 00 00       	mov    ecx,0x1
  710aea:	89 de                	mov    esi,ebx
  710aec:	48 89 c7             	mov    rdi,rax
  710aef:	e8 ac ec ff ff       	call   70f7a0
  710af4:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  710af7:	c1 e0 10             	shl    eax,0x10
  710afa:	03 85 40 f8 ff ff    	add    eax,DWORD PTR [rbp-0x7c0]
  710b00:	48 98                	cdqe
  710b02:	48 89 c2             	mov    rdx,rax
  710b05:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  710b09:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  710b10:	41 b9 01 00 00 00    	mov    r9d,0x1
  710b16:	41 b8 00 00 00 00    	mov    r8d,0x0
  710b1c:	b9 01 00 00 00       	mov    ecx,0x1
  710b21:	be 0b 00 00 00       	mov    esi,0xb
  710b26:	48 89 c7             	mov    rdi,rax
  710b29:	e8 82 a6 e9 ff       	call   5ab1b0
  710b2e:	eb 0a                	jmp    710b3a
  710b30:	90                   	nop
  710b31:	eb 07                	jmp    710b3a
  710b33:	90                   	nop
  710b34:	eb 04                	jmp    710b3a
  710b36:	90                   	nop
  710b37:	eb 01                	jmp    710b3a
  710b39:	90                   	nop
  710b3a:	48 8b 05 87 d9 77 01 	mov    rax,QWORD PTR [rip+0x177d987]        # 1e8e4c8
  710b41:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  710b44:	3b 85 3c f8 ff ff    	cmp    eax,DWORD PTR [rbp-0x7c4]
  710b4a:	73 26                	jae    710b72
  710b4c:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  710b50:	8b 85 40 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x7c0]
  710b56:	48 89 d1             	mov    rcx,rdx
  710b59:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  710b5c:	89 c6                	mov    esi,eax
  710b5e:	48 8b 05 bb cd 77 01 	mov    rax,QWORD PTR [rip+0x177cdbb]        # 1e8d920
  710b65:	48 89 c7             	mov    rdi,rax
  710b68:	e8 1d 1c fb ff       	call   6c278a
  710b6d:	eb 04                	jmp    710b73
  710b6f:	90                   	nop
  710b70:	eb 01                	jmp    710b73
  710b72:	90                   	nop
