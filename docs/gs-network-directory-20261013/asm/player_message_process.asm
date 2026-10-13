
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000486894:
  486894:	55                   	push   rbp
  486895:	48 89 e5             	mov    rbp,rsp
  486898:	41 54                	push   r12
  48689a:	53                   	push   rbx
  48689b:	48 81 ec 60 01 00 00 	sub    rsp,0x160
  4868a2:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  4868a9:	89 b5 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],esi
  4868af:	48 89 95 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rdx
  4868b6:	48 89 8d a0 fe ff ff 	mov    QWORD PTR [rbp-0x160],rcx
  4868bd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4868c4:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  4868ca:	89 d6                	mov    esi,edx
  4868cc:	48 89 c7             	mov    rdi,rax
  4868cf:	e8 c8 52 01 00       	call   49bb9c
  4868d4:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4868d7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4868de:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  4868e4:	89 d6                	mov    esi,edx
  4868e6:	48 89 c7             	mov    rdi,rax
  4868e9:	e8 9a 4e fd ff       	call   45b788
  4868ee:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4868f1:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  4868f7:	48 63 d8             	movsxd rbx,eax
  4868fa:	48 8b b5 a0 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x160]
  486901:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  486908:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  48690b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486912:	49 89 f0             	mov    r8,rsi
  486915:	48 89 de             	mov    rsi,rbx
  486918:	48 89 c7             	mov    rdi,rax
  48691b:	e8 b6 0b 00 00       	call   4874d6
  486920:	85 c0                	test   eax,eax
  486922:	0f 95 c0             	setne  al
  486925:	84 c0                	test   al,al
  486927:	74 0a                	je     486933
  486929:	b8 01 00 00 00       	mov    eax,0x1
  48692e:	e9 96 0b 00 00       	jmp    4874c9
  486933:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  48693a:	89 c2                	mov    edx,eax
  48693c:	48 8b 05 3d 50 ad 01 	mov    rax,QWORD PTR [rip+0x1ad503d]        # 1f5b980
  486943:	48 8b 8d a8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x158]
  48694a:	48 89 ce             	mov    rsi,rcx
  48694d:	48 89 c7             	mov    rdi,rax
  486950:	e8 df 4e 1f 00       	call   67b834
  486955:	85 c0                	test   eax,eax
  486957:	0f 94 c0             	sete   al
  48695a:	84 c0                	test   al,al
  48695c:	0f 84 20 01 00 00    	je     486a82
  486962:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486968:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48696f:	89 d6                	mov    esi,edx
  486971:	48 89 c7             	mov    rdi,rax
  486974:	e8 05 fa ff ff       	call   48637e
  486979:	48 89 c1             	mov    rcx,rax
  48697c:	48 8b 05 fd 4f ad 01 	mov    rax,QWORD PTR [rip+0x1ad4ffd]        # 1f5b980
  486983:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486989:	49 89 c8             	mov    r8,rcx
  48698c:	89 d1                	mov    ecx,edx
  48698e:	ba e0 ae 35 01       	mov    edx,0x135aee0
  486993:	be 01 00 00 00       	mov    esi,0x1
  486998:	48 89 c7             	mov    rdi,rax
  48699b:	b8 00 00 00 00       	mov    eax,0x0
  4869a0:	e8 37 6f 1f 00       	call   67d8dc
  4869a5:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4869ac:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  4869b2:	ba 01 00 00 00       	mov    edx,0x1
  4869b7:	89 ce                	mov    esi,ecx
  4869b9:	48 89 c7             	mov    rdi,rax
  4869bc:	e8 1f 53 01 00       	call   49bce0
  4869c1:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  4869c8:	00 00 00 00 
  4869cc:	48 c7 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],0x0
  4869d3:	00 00 00 00 
  4869d7:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  4869de:	00 
  4869df:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  4869e6:	00 
  4869e7:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4869eb:	7e 21                	jle    486a0e
  4869ed:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4869f0:	48 63 c8             	movsxd rcx,eax
  4869f3:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  4869fa:	48 8b 05 7f 4f ad 01 	mov    rax,QWORD PTR [rip+0x1ad4f7f]        # 1f5b980
  486a01:	be 00 00 00 00       	mov    esi,0x0
  486a06:	48 89 c7             	mov    rdi,rax
  486a09:	e8 48 eb 1e 00       	call   675556
  486a0e:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486a15:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  486a18:	0f be d8             	movsx  ebx,al
  486a1b:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486a21:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486a28:	89 d6                	mov    esi,edx
  486a2a:	48 89 c7             	mov    rdi,rax
  486a2d:	e8 4c f9 ff ff       	call   48637e
  486a32:	48 89 c1             	mov    rcx,rax
  486a35:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486a3b:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  486a42:	41 89 d9             	mov    r9d,ebx
  486a45:	49 89 c8             	mov    r8,rcx
  486a48:	89 d1                	mov    ecx,edx
  486a4a:	48 89 c2             	mov    rdx,rax
  486a4d:	be 20 af 35 01       	mov    esi,0x135af20
  486a52:	bf 06 00 00 00       	mov    edi,0x6
  486a57:	b8 00 00 00 00       	mov    eax,0x0
  486a5c:	e8 3b 98 ad 00       	call   f6029c
  486a61:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486a67:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486a6e:	89 d6                	mov    esi,edx
  486a70:	48 89 c7             	mov    rdi,rax
  486a73:	e8 6c f9 ff ff       	call   4863e4
  486a78:	b8 00 00 00 00       	mov    eax,0x0
  486a7d:	e9 47 0a 00 00       	jmp    4874c9
  486a82:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  486a85:	83 f8 04             	cmp    eax,0x4
  486a88:	0f 87 36 0a 00 00    	ja     4874c4
  486a8e:	89 c0                	mov    eax,eax
  486a90:	48 8b 04 c5 98 b0 35 	mov    rax,QWORD PTR [rax*8+0x135b098]
  486a97:	01 
  486a98:	ff e0                	jmp    rax
  486a9a:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  486a9e:	0f 84 07 0a 00 00    	je     4874ab
  486aa4:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486aab:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  486aae:	3c 20                	cmp    al,0x20
  486ab0:	75 36                	jne    486ae8
  486ab2:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  486ab9:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486ac0:	8b 9d b4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x14c]
  486ac6:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486acd:	89 de                	mov    esi,ebx
  486acf:	48 89 c7             	mov    rdi,rax
  486ad2:	e8 df 13 00 00       	call   487eb6
  486ad7:	83 f0 01             	xor    eax,0x1
  486ada:	84 c0                	test   al,al
  486adc:	74 0a                	je     486ae8
  486ade:	b8 00 00 00 00       	mov    eax,0x0
  486ae3:	e9 e1 09 00 00       	jmp    4874c9
  486ae8:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486aef:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  486af2:	3c 73                	cmp    al,0x73
  486af4:	75 27                	jne    486b1d
  486af6:	8b 5d bc             	mov    ebx,DWORD PTR [rbp-0x44]
  486af9:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  486b00:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486b07:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486b0e:	89 de                	mov    esi,ebx
  486b10:	48 89 c7             	mov    rdi,rax
  486b13:	e8 50 15 00 00       	call   488068
  486b18:	e9 a7 09 00 00       	jmp    4874c4
  486b1d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486b24:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  486b27:	3c 26                	cmp    al,0x26
  486b29:	75 30                	jne    486b5b
  486b2b:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486b32:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  486b36:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  486b3a:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  486b3e:	84 c0                	test   al,al
  486b40:	74 30                	je     486b72
  486b42:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486b49:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486b4f:	89 d6                	mov    esi,edx
  486b51:	48 89 c7             	mov    rdi,rax
  486b54:	e8 bb 51 01 00       	call   49bd14
  486b59:	eb 17                	jmp    486b72
  486b5b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486b62:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486b68:	89 d6                	mov    esi,edx
  486b6a:	48 89 c7             	mov    rdi,rax
  486b6d:	e8 a2 51 01 00       	call   49bd14
  486b72:	48 8b 85 a0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x160]
  486b79:	89 c1                	mov    ecx,eax
  486b7b:	48 8b 05 fe 4d ad 01 	mov    rax,QWORD PTR [rip+0x1ad4dfe]        # 1f5b980
  486b82:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486b89:	8b 5d bc             	mov    ebx,DWORD PTR [rbp-0x44]
  486b8c:	41 b8 00 00 00 00    	mov    r8d,0x0
  486b92:	89 de                	mov    esi,ebx
  486b94:	48 89 c7             	mov    rdi,rax
  486b97:	e8 24 e4 1e 00       	call   674fc0
  486b9c:	e9 23 09 00 00       	jmp    4874c4
  486ba1:	8b 9d b4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x14c]
  486ba7:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  486bae:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486bb5:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486bbc:	89 de                	mov    esi,ebx
  486bbe:	48 89 c7             	mov    rdi,rax
  486bc1:	e8 5c 19 00 00       	call   488522
  486bc6:	85 c0                	test   eax,eax
  486bc8:	0f 95 c0             	setne  al
  486bcb:	84 c0                	test   al,al
  486bcd:	0f 84 db 08 00 00    	je     4874ae
  486bd3:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486bd9:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486be0:	89 d6                	mov    esi,edx
  486be2:	48 89 c7             	mov    rdi,rax
  486be5:	e8 04 20 00 00       	call   488bee
  486bea:	85 c0                	test   eax,eax
  486bec:	0f 95 c0             	setne  al
  486bef:	84 c0                	test   al,al
  486bf1:	0f 84 ba 08 00 00    	je     4874b1
  486bf7:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486bfe:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  486c04:	ba 02 00 00 00       	mov    edx,0x2
  486c09:	89 ce                	mov    esi,ecx
  486c0b:	48 89 c7             	mov    rdi,rax
  486c0e:	e8 19 50 01 00       	call   49bc2c
  486c13:	e9 ac 08 00 00       	jmp    4874c4
  486c18:	8b 9d b4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x14c]
  486c1e:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  486c25:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486c2c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486c33:	89 de                	mov    esi,ebx
  486c35:	48 89 c7             	mov    rdi,rax
  486c38:	e8 77 14 00 00       	call   4880b4
  486c3d:	85 c0                	test   eax,eax
  486c3f:	0f 95 c0             	setne  al
  486c42:	84 c0                	test   al,al
  486c44:	0f 84 6a 08 00 00    	je     4874b4
  486c4a:	bf 00 b9 f5 01       	mov    edi,0x1f5b900
  486c4f:	e8 a2 06 ff ff       	call   4772f6
  486c54:	89 c2                	mov    edx,eax
  486c56:	48 8b 05 23 4d ad 01 	mov    rax,QWORD PTR [rip+0x1ad4d23]        # 1f5b980
  486c5d:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  486c60:	89 ce                	mov    esi,ecx
  486c62:	48 89 c7             	mov    rdi,rax
  486c65:	e8 fc 6f 1f 00       	call   67dc66
  486c6a:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486c71:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  486c77:	ba 03 00 00 00       	mov    edx,0x3
  486c7c:	89 ce                	mov    esi,ecx
  486c7e:	48 89 c7             	mov    rdi,rax
  486c81:	e8 a6 4f 01 00       	call   49bc2c
  486c86:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486c8d:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486c93:	89 d6                	mov    esi,edx
  486c95:	48 89 c7             	mov    rdi,rax
  486c98:	e8 dd 50 01 00       	call   49bd7a
  486c9d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486ca0:	48 63 d0             	movsxd rdx,eax
  486ca3:	48 8b 05 d6 4c ad 01 	mov    rax,QWORD PTR [rip+0x1ad4cd6]        # 1f5b980
  486caa:	b9 00 00 00 00       	mov    ecx,0x0
  486caf:	be 08 00 00 00       	mov    esi,0x8
  486cb4:	48 89 c7             	mov    rdi,rax
  486cb7:	e8 9a e8 1e 00       	call   675556
  486cbc:	85 c0                	test   eax,eax
  486cbe:	0f 95 c0             	setne  al
  486cc1:	88 45 cf             	mov    BYTE PTR [rbp-0x31],al
  486cc4:	48 8b 05 b5 4c ad 01 	mov    rax,QWORD PTR [rip+0x1ad4cb5]        # 1f5b980
  486ccb:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  486cce:	89 d6                	mov    esi,edx
  486cd0:	48 89 c7             	mov    rdi,rax
  486cd3:	e8 fe d8 1e 00       	call   6745d6
  486cd8:	c6 85 c0 fe ff ff 00 	mov    BYTE PTR [rbp-0x140],0x0
  486cdf:	c6 85 c1 fe ff ff 22 	mov    BYTE PTR [rbp-0x13f],0x22
  486ce6:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486ce9:	48 63 d0             	movsxd rdx,eax
  486cec:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  486cf3:	48 8d 58 02          	lea    rbx,[rax+0x2]
  486cf7:	48 8b 05 82 4c ad 01 	mov    rax,QWORD PTR [rip+0x1ad4c82]        # 1f5b980
  486cfe:	48 89 d1             	mov    rcx,rdx
  486d01:	48 89 da             	mov    rdx,rbx
  486d04:	be 02 00 00 00       	mov    esi,0x2
  486d09:	48 89 c7             	mov    rdi,rax
  486d0c:	e8 45 e8 1e 00       	call   675556
  486d11:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486d14:	48 63 d0             	movsxd rdx,eax
  486d17:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  486d1e:	48 8d 58 22          	lea    rbx,[rax+0x22]
  486d22:	48 8b 05 57 4c ad 01 	mov    rax,QWORD PTR [rip+0x1ad4c57]        # 1f5b980
  486d29:	48 89 d1             	mov    rcx,rdx
  486d2c:	48 89 da             	mov    rdx,rbx
  486d2f:	be 00 00 00 00       	mov    esi,0x0
  486d34:	48 89 c7             	mov    rdi,rax
  486d37:	e8 1a e8 1e 00       	call   675556
  486d3c:	48 8b 0d 3d 4c ad 01 	mov    rcx,QWORD PTR [rip+0x1ad4c3d]        # 1f5b980
  486d43:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  486d47:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  486d4a:	48 89 ce             	mov    rsi,rcx
  486d4d:	48 89 c7             	mov    rdi,rax
  486d50:	e8 5d 6c 1f 00       	call   67d9b2
  486d55:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  486d59:	48 89 c7             	mov    rdi,rax
  486d5c:	e8 97 53 fc ff       	call   44c0f8
  486d61:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  486d68:	48 8d 4a 42          	lea    rcx,[rdx+0x42]
  486d6c:	ba 10 00 00 00       	mov    edx,0x10
  486d71:	48 89 c6             	mov    rsi,rax
  486d74:	48 89 cf             	mov    rdi,rcx
  486d77:	e8 8c 42 fc ff       	call   44b008
  486d7c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  486d80:	48 89 c7             	mov    rdi,rax
  486d83:	e8 20 54 fc ff       	call   44c1a8
  486d88:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  486d8e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486d95:	89 d6                	mov    esi,edx
  486d97:	48 89 c7             	mov    rdi,rax
  486d9a:	e8 df f5 ff ff       	call   48637e
  486d9f:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  486da3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  486da8:	75 21                	jne    486dcb
  486daa:	eb 40                	jmp    486dec
  486dac:	89 d3                	mov    ebx,edx
  486dae:	49 89 c4             	mov    r12,rax
  486db1:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  486db5:	48 89 c7             	mov    rdi,rax
  486db8:	e8 eb 53 fc ff       	call   44c1a8
  486dbd:	4c 89 e0             	mov    rax,r12
  486dc0:	48 63 d3             	movsxd rdx,ebx
  486dc3:	48 89 c7             	mov    rdi,rax
  486dc6:	e8 5d 4a fc ff       	call   44b828
  486dcb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  486dcf:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  486dd6:	48 8d 4a 6a          	lea    rcx,[rdx+0x6a]
  486dda:	ba 10 00 00 00       	mov    edx,0x10
  486ddf:	48 89 c6             	mov    rsi,rax
  486de2:	48 89 cf             	mov    rdi,rcx
  486de5:	e8 1e 42 fc ff       	call   44b008
  486dea:	eb 07                	jmp    486df3
  486dec:	c6 85 2a ff ff ff 00 	mov    BYTE PTR [rbp-0xd6],0x0
  486df3:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  486df9:	89 85 1a ff ff ff    	mov    DWORD PTR [rbp-0xe6],eax
  486dff:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486e02:	48 63 d0             	movsxd rdx,eax
  486e05:	48 8b 05 74 4b ad 01 	mov    rax,QWORD PTR [rip+0x1ad4b74]        # 1f5b980
  486e0c:	b9 00 00 00 00       	mov    ecx,0x0
  486e11:	be 08 00 00 00       	mov    esi,0x8
  486e16:	48 89 c7             	mov    rdi,rax
  486e19:	e8 38 e7 1e 00       	call   675556
  486e1e:	85 c0                	test   eax,eax
  486e20:	0f 95 c0             	setne  al
  486e23:	0f b6 c0             	movzx  eax,al
  486e26:	89 85 16 ff ff ff    	mov    DWORD PTR [rbp-0xea],eax
  486e2c:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486e2f:	48 63 d0             	movsxd rdx,eax
  486e32:	48 8b 05 47 4b ad 01 	mov    rax,QWORD PTR [rip+0x1ad4b47]        # 1f5b980
  486e39:	b9 00 00 00 00       	mov    ecx,0x0
  486e3e:	be 03 00 00 00       	mov    esi,0x3
  486e43:	48 89 c7             	mov    rdi,rax
  486e46:	e8 0b e7 1e 00       	call   675556
  486e4b:	89 85 12 ff ff ff    	mov    DWORD PTR [rbp-0xee],eax
  486e51:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486e54:	48 63 d0             	movsxd rdx,eax
  486e57:	48 8b 05 22 4b ad 01 	mov    rax,QWORD PTR [rip+0x1ad4b22]        # 1f5b980
  486e5e:	48 89 d1             	mov    rcx,rdx
  486e61:	ba 00 00 00 00       	mov    edx,0x0
  486e66:	be 20 00 00 00       	mov    esi,0x20
  486e6b:	48 89 c7             	mov    rdi,rax
  486e6e:	e8 e3 e6 1e 00       	call   675556
  486e73:	88 85 1e ff ff ff    	mov    BYTE PTR [rbp-0xe2],al
  486e79:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486e7c:	48 63 d0             	movsxd rdx,eax
  486e7f:	48 8b 05 fa 4a ad 01 	mov    rax,QWORD PTR [rip+0x1ad4afa]        # 1f5b980
  486e86:	48 89 d1             	mov    rcx,rdx
  486e89:	ba 00 00 00 00       	mov    edx,0x0
  486e8e:	be 45 00 00 00       	mov    esi,0x45
  486e93:	48 89 c7             	mov    rdi,rax
  486e96:	e8 bb e6 1e 00       	call   675556
  486e9b:	88 85 1f ff ff ff    	mov    BYTE PTR [rbp-0xe1],al
  486ea1:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  486ea4:	48 63 d0             	movsxd rdx,eax
  486ea7:	48 8b 05 d2 4a ad 01 	mov    rax,QWORD PTR [rip+0x1ad4ad2]        # 1f5b980
  486eae:	b9 00 00 00 00       	mov    ecx,0x0
  486eb3:	be 09 00 00 00       	mov    esi,0x9
  486eb8:	48 89 c7             	mov    rdi,rax
  486ebb:	e8 96 e6 1e 00       	call   675556
  486ec0:	66 89 85 20 ff ff ff 	mov    WORD PTR [rbp-0xe0],ax
  486ec7:	c7 85 26 ff ff ff c2 	mov    DWORD PTR [rbp-0xda],0xbc2
  486ece:	0b 00 00 
  486ed1:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  486ed8:	ba 7a 00 00 00       	mov    edx,0x7a
  486edd:	48 89 c6             	mov    rsi,rax
  486ee0:	bf 20 de f5 01       	mov    edi,0x1f5de20
  486ee5:	e8 be e7 00 00       	call   4956a8
  486eea:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  486ef1:	48 8d 50 22          	lea    rdx,[rax+0x22]
  486ef5:	48 8b 05 84 4a ad 01 	mov    rax,QWORD PTR [rip+0x1ad4a84]        # 1f5b980
  486efc:	b9 00 00 00 00       	mov    ecx,0x0
  486f01:	be 37 00 00 00       	mov    esi,0x37
  486f06:	48 89 c7             	mov    rdi,rax
  486f09:	e8 08 fb 1e 00       	call   676a16
  486f0e:	c6 45 af 78          	mov    BYTE PTR [rbp-0x51],0x78
  486f12:	48 8d 4d af          	lea    rcx,[rbp-0x51]
  486f16:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  486f1c:	ba 01 00 00 00       	mov    edx,0x1
  486f21:	48 89 ce             	mov    rsi,rcx
  486f24:	89 c7                	mov    edi,eax
  486f26:	e8 c9 ee ff ff       	call   485df4
  486f2b:	c6 85 40 ff ff ff 25 	mov    BYTE PTR [rbp-0xc0],0x25
  486f32:	c6 85 41 ff ff ff 01 	mov    BYTE PTR [rbp-0xbf],0x1
  486f39:	48 8d 85 c0 fe ff ff 	lea    rax,[rbp-0x140]
  486f40:	48 8d 50 22          	lea    rdx,[rax+0x22]
  486f44:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  486f4b:	48 83 c0 02          	add    rax,0x2
  486f4f:	48 89 d6             	mov    rsi,rdx
  486f52:	48 89 c7             	mov    rdi,rax
  486f55:	e8 8e 44 fc ff       	call   44b3e8
  486f5a:	48 8d 85 40 ff ff ff 	lea    rax,[rbp-0xc0]
  486f61:	ba 22 00 00 00       	mov    edx,0x22
  486f66:	48 89 c6             	mov    rsi,rax
  486f69:	bf 20 61 f6 01       	mov    edi,0x1f66120
  486f6e:	e8 8b 7e 00 00       	call   48edfe
  486f73:	bf a0 d5 f5 01       	mov    edi,0x1f5d5a0
  486f78:	e8 f9 47 fd ff       	call   45b776
  486f7d:	48 85 c0             	test   rax,rax
  486f80:	0f 94 c0             	sete   al
  486f83:	84 c0                	test   al,al
  486f85:	0f 84 2c 05 00 00    	je     4874b7
  486f8b:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  486f91:	41 b8 03 00 00 00    	mov    r8d,0x3
  486f97:	b9 00 00 00 00       	mov    ecx,0x0
  486f9c:	ba 00 00 00 00       	mov    edx,0x0
  486fa1:	be 6e af 35 01       	mov    esi,0x135af6e
  486fa6:	89 c7                	mov    edi,eax
  486fa8:	e8 8d ee ff ff       	call   485e3a
  486fad:	e9 12 05 00 00       	jmp    4874c4
  486fb2:	c7 45 a8 00 00 00 00 	mov    DWORD PTR [rbp-0x58],0x0
  486fb9:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  486fc0:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  486fc4:	8b 9d b4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x14c]
  486fca:	48 8d 75 a8          	lea    rsi,[rbp-0x58]
  486fce:	48 8b 8d a0 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x160]
  486fd5:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  486fdc:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  486fe3:	49 89 f0             	mov    r8,rsi
  486fe6:	89 de                	mov    esi,ebx
  486fe8:	48 89 c7             	mov    rdi,rax
  486feb:	e8 f0 10 00 00       	call   4880e0
  486ff0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  486ff3:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  486ff7:	0f 85 b9 00 00 00    	jne    4870b6
  486ffd:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  487003:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48700a:	89 d6                	mov    esi,edx
  48700c:	48 89 c7             	mov    rdi,rax
  48700f:	e8 6a f3 ff ff       	call   48637e
  487014:	48 89 c1             	mov    rcx,rax
  487017:	48 8b 05 62 49 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4962]        # 1f5b980
  48701e:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  487024:	49 89 c8             	mov    r8,rcx
  487027:	89 d1                	mov    ecx,edx
  487029:	ba 78 af 35 01       	mov    edx,0x135af78
  48702e:	be 01 00 00 00       	mov    esi,0x1
  487033:	48 89 c7             	mov    rdi,rax
  487036:	b8 00 00 00 00       	mov    eax,0x0
  48703b:	e8 9c 68 1f 00       	call   67d8dc
  487040:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487047:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  48704d:	ba 01 00 00 00       	mov    edx,0x1
  487052:	89 ce                	mov    esi,ecx
  487054:	48 89 c7             	mov    rdi,rax
  487057:	e8 84 4c 01 00       	call   49bce0
  48705c:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  487062:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487069:	89 d6                	mov    esi,edx
  48706b:	48 89 c7             	mov    rdi,rax
  48706e:	e8 0b f3 ff ff       	call   48637e
  487073:	48 89 c2             	mov    rdx,rax
  487076:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  48707c:	48 89 d1             	mov    rcx,rdx
  48707f:	89 c2                	mov    edx,eax
  487081:	be c0 af 35 01       	mov    esi,0x135afc0
  487086:	bf 06 00 00 00       	mov    edi,0x6
  48708b:	b8 00 00 00 00       	mov    eax,0x0
  487090:	e8 07 92 ad 00       	call   f6029c
  487095:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  48709b:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4870a2:	89 d6                	mov    esi,edx
  4870a4:	48 89 c7             	mov    rdi,rax
  4870a7:	e8 38 f3 ff ff       	call   4863e4
  4870ac:	b8 00 00 00 00       	mov    eax,0x0
  4870b1:	e9 13 04 00 00       	jmp    4874c9
  4870b6:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  4870b9:	85 c0                	test   eax,eax
  4870bb:	0f 84 df 00 00 00    	je     4871a0
  4870c1:	48 8b 05 b8 48 ad 01 	mov    rax,QWORD PTR [rip+0x1ad48b8]        # 1f5b980
  4870c8:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4870cb:	89 d6                	mov    esi,edx
  4870cd:	48 89 c7             	mov    rdi,rax
  4870d0:	e8 f7 dc 1e 00       	call   674dcc
  4870d5:	85 c0                	test   eax,eax
  4870d7:	0f 95 c0             	setne  al
  4870da:	84 c0                	test   al,al
  4870dc:	0f 85 d8 03 00 00    	jne    4874ba
  4870e2:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  4870e8:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4870ef:	89 d6                	mov    esi,edx
  4870f1:	48 89 c7             	mov    rdi,rax
  4870f4:	e8 43 f3 ff ff       	call   48643c
  4870f9:	83 f0 01             	xor    eax,0x1
  4870fc:	84 c0                	test   al,al
  4870fe:	0f 85 b9 03 00 00    	jne    4874bd
  487104:	c6 45 a7 21          	mov    BYTE PTR [rbp-0x59],0x21
  487108:	48 8d 4d a7          	lea    rcx,[rbp-0x59]
  48710c:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  487112:	ba 01 00 00 00       	mov    edx,0x1
  487117:	48 89 ce             	mov    rsi,rcx
  48711a:	89 c7                	mov    edi,eax
  48711c:	e8 d3 ec ff ff       	call   485df4
  487121:	83 f0 01             	xor    eax,0x1
  487124:	84 c0                	test   al,al
  487126:	0f 85 94 03 00 00    	jne    4874c0
  48712c:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  487132:	89 c6                	mov    esi,eax
  487134:	bf 08 b0 35 01       	mov    edi,0x135b008
  487139:	b8 00 00 00 00       	mov    eax,0x0
  48713e:	e8 21 7e ad 00       	call   f5ef64
  487143:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  487149:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487150:	89 d6                	mov    esi,edx
  487152:	48 89 c7             	mov    rdi,rax
  487155:	e8 e2 f2 ff ff       	call   48643c
  48715a:	83 f0 01             	xor    eax,0x1
  48715d:	84 c0                	test   al,al
  48715f:	0f 85 5e 03 00 00    	jne    4874c3
  487165:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48716c:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487172:	ba 02 00 00 00       	mov    edx,0x2
  487177:	89 ce                	mov    esi,ecx
  487179:	48 89 c7             	mov    rdi,rax
  48717c:	e8 ab 4a 01 00       	call   49bc2c
  487181:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487188:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  48718b:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487191:	89 ce                	mov    esi,ecx
  487193:	48 89 c7             	mov    rdi,rax
  487196:	e8 5d 4a 01 00       	call   49bbf8
  48719b:	e9 2c 02 00 00       	jmp    4873cc
  4871a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4871a4:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  4871a7:	83 f8 09             	cmp    eax,0x9
  4871aa:	75 63                	jne    48720f
  4871ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4871b0:	0f b7 40 05          	movzx  eax,WORD PTR [rax+0x5]
  4871b4:	66 83 f8 0e          	cmp    ax,0xe
  4871b8:	75 55                	jne    48720f
  4871ba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4871be:	0f b7 40 07          	movzx  eax,WORD PTR [rax+0x7]
  4871c2:	66 83 f8 09          	cmp    ax,0x9
  4871c6:	75 47                	jne    48720f
  4871c8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4871cc:	0f b6 40 09          	movzx  eax,BYTE PTR [rax+0x9]
  4871d0:	3c 0e                	cmp    al,0xe
  4871d2:	75 3b                	jne    48720f
  4871d4:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4871db:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  4871e1:	ba 03 00 00 00       	mov    edx,0x3
  4871e6:	89 ce                	mov    esi,ecx
  4871e8:	48 89 c7             	mov    rdi,rax
  4871eb:	e8 3c 4a 01 00       	call   49bc2c
  4871f0:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4871f7:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4871fa:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487200:	89 ce                	mov    esi,ecx
  487202:	48 89 c7             	mov    rdi,rax
  487205:	e8 ee 49 01 00       	call   49bbf8
  48720a:	e9 bd 01 00 00       	jmp    4873cc
  48720f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  487212:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487218:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48721f:	89 ce                	mov    esi,ecx
  487221:	48 89 c7             	mov    rdi,rax
  487224:	e8 c3 17 00 00       	call   4889ec
  487229:	85 c0                	test   eax,eax
  48722b:	0f 95 c0             	setne  al
  48722e:	84 c0                	test   al,al
  487230:	0f 84 1e 01 00 00    	je     487354
  487236:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  487239:	48 63 c8             	movsxd rcx,eax
  48723c:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  487243:	48 8b 05 36 47 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4736]        # 1f5b980
  48724a:	be 02 00 00 00       	mov    esi,0x2
  48724f:	48 89 c7             	mov    rdi,rax
  487252:	e8 ff e2 1e 00       	call   675556
  487257:	48 8b 05 b2 e6 ad 01 	mov    rax,QWORD PTR [rip+0x1ade6b2]        # 1f65910
  48725e:	48 85 c0             	test   rax,rax
  487261:	74 30                	je     487293
  487263:	48 8b 05 a6 e6 ad 01 	mov    rax,QWORD PTR [rip+0x1ade6a6]        # 1f65910
  48726a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48726d:	48 83 c0 28          	add    rax,0x28
  487271:	48 8b 00             	mov    rax,QWORD PTR [rax]
  487274:	48 8b 0d 95 e6 ad 01 	mov    rcx,QWORD PTR [rip+0x1ade695]        # 1f65910
  48727b:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  48727f:	48 8d 9d 70 ff ff ff 	lea    rbx,[rbp-0x90]
  487286:	48 89 de             	mov    rsi,rbx
  487289:	48 89 cf             	mov    rdi,rcx
  48728c:	ff d0                	call   rax
  48728e:	0f b6 c0             	movzx  eax,al
  487291:	eb 05                	jmp    487298
  487293:	b8 00 00 00 00       	mov    eax,0x0
  487298:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  48729b:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  48729f:	74 57                	je     4872f8
  4872a1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4872a8:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  4872ae:	ba 01 00 00 00       	mov    edx,0x1
  4872b3:	89 ce                	mov    esi,ecx
  4872b5:	48 89 c7             	mov    rdi,rax
  4872b8:	e8 6f 49 01 00       	call   49bc2c
  4872bd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4872c4:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4872c7:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  4872cd:	89 ce                	mov    esi,ecx
  4872cf:	48 89 c7             	mov    rdi,rax
  4872d2:	e8 21 49 01 00       	call   49bbf8
  4872d7:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  4872dd:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4872e4:	ba 00 00 00 00       	mov    edx,0x0
  4872e9:	89 ce                	mov    esi,ecx
  4872eb:	48 89 c7             	mov    rdi,rax
  4872ee:	e8 6d 13 00 00       	call   488660
  4872f3:	e9 d4 00 00 00       	jmp    4873cc
  4872f8:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  4872fe:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487305:	89 d6                	mov    esi,edx
  487307:	48 89 c7             	mov    rdi,rax
  48730a:	e8 df 18 00 00       	call   488bee
  48730f:	85 c0                	test   eax,eax
  487311:	0f 95 c0             	setne  al
  487314:	84 c0                	test   al,al
  487316:	0f 84 b0 00 00 00    	je     4873cc
  48731c:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487323:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487329:	ba 02 00 00 00       	mov    edx,0x2
  48732e:	89 ce                	mov    esi,ecx
  487330:	48 89 c7             	mov    rdi,rax
  487333:	e8 f4 48 01 00       	call   49bc2c
  487338:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48733f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  487342:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487348:	89 ce                	mov    esi,ecx
  48734a:	48 89 c7             	mov    rdi,rax
  48734d:	e8 a6 48 01 00       	call   49bbf8
  487352:	eb 78                	jmp    4873cc
  487354:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  48735b:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487361:	ba 00 00 00 00       	mov    edx,0x0
  487366:	89 ce                	mov    esi,ecx
  487368:	48 89 c7             	mov    rdi,rax
  48736b:	e8 bc 48 01 00       	call   49bc2c
  487370:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487377:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  48737a:	8b 8d b4 fe ff ff    	mov    ecx,DWORD PTR [rbp-0x14c]
  487380:	89 ce                	mov    esi,ecx
  487382:	48 89 c7             	mov    rdi,rax
  487385:	e8 6e 48 01 00       	call   49bbf8
  48738a:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  487390:	89 c1                	mov    ecx,eax
  487392:	ba c0 b8 35 01       	mov    edx,0x135b8c0
  487397:	be 20 b0 35 01       	mov    esi,0x135b020
  48739c:	bf 07 00 00 00       	mov    edi,0x7
  4873a1:	b8 00 00 00 00       	mov    eax,0x0
  4873a6:	e8 f1 8e ad 00       	call   f6029c
  4873ab:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  4873b1:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  4873b8:	89 d6                	mov    esi,edx
  4873ba:	48 89 c7             	mov    rdi,rax
  4873bd:	e8 22 f0 ff ff       	call   4863e4
  4873c2:	b8 00 00 00 00       	mov    eax,0x0
  4873c7:	e9 fd 00 00 00       	jmp    4874c9
  4873cc:	c6 85 40 ff ff ff 00 	mov    BYTE PTR [rbp-0xc0],0x0
  4873d3:	c6 85 c0 fe ff ff 00 	mov    BYTE PTR [rbp-0x140],0x0
  4873da:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4873dd:	48 63 c8             	movsxd rcx,eax
  4873e0:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  4873e7:	48 8b 05 92 45 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4592]        # 1f5b980
  4873ee:	be 00 00 00 00       	mov    esi,0x0
  4873f3:	48 89 c7             	mov    rdi,rax
  4873f6:	e8 5b e1 1e 00       	call   675556
  4873fb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4873fe:	48 63 c8             	movsxd rcx,eax
  487401:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  487408:	48 8b 05 71 45 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4571]        # 1f5b980
  48740f:	be 02 00 00 00       	mov    esi,0x2
  487414:	48 89 c7             	mov    rdi,rax
  487417:	e8 3a e1 1e 00       	call   675556
  48741c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  48741f:	48 63 d0             	movsxd rdx,eax
  487422:	48 8b 05 57 45 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4557]        # 1f5b980
  487429:	b9 00 00 00 00       	mov    ecx,0x0
  48742e:	be 09 00 00 00       	mov    esi,0x9
  487433:	48 89 c7             	mov    rdi,rax
  487436:	e8 1b e1 1e 00       	call   675556
  48743b:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  48743e:	48 8b 85 b8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x148]
  487445:	8b 95 b4 fe ff ff    	mov    edx,DWORD PTR [rbp-0x14c]
  48744b:	89 d6                	mov    esi,edx
  48744d:	48 89 c7             	mov    rdi,rax
  487450:	e8 47 47 01 00       	call   49bb9c
  487455:	85 c0                	test   eax,eax
  487457:	74 07                	je     487460
  487459:	b8 41 b0 35 01       	mov    eax,0x135b041
  48745e:	eb 05                	jmp    487465
  487460:	b8 49 b0 35 01       	mov    eax,0x135b049
  487465:	48 8d b5 c0 fe ff ff 	lea    rsi,[rbp-0x140]
  48746c:	8b 9d b4 fe ff ff    	mov    ebx,DWORD PTR [rbp-0x14c]
  487472:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  487475:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  487478:	89 4c 24 08          	mov    DWORD PTR [rsp+0x8],ecx
  48747c:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  487483:	48 89 0c 24          	mov    QWORD PTR [rsp],rcx
  487487:	49 89 f1             	mov    r9,rsi
  48748a:	41 89 d8             	mov    r8d,ebx
  48748d:	89 d1                	mov    ecx,edx
  48748f:	48 89 c2             	mov    rdx,rax
  487492:	be 50 b0 35 01       	mov    esi,0x135b050
  487497:	bf 06 00 00 00       	mov    edi,0x6
  48749c:	b8 00 00 00 00       	mov    eax,0x0
  4874a1:	e8 f6 8d ad 00       	call   f6029c
  4874a6:	eb 1c                	jmp    4874c4
  4874a8:	90                   	nop
  4874a9:	eb 19                	jmp    4874c4
  4874ab:	90                   	nop
  4874ac:	eb 16                	jmp    4874c4
  4874ae:	90                   	nop
  4874af:	eb 13                	jmp    4874c4
  4874b1:	90                   	nop
  4874b2:	eb 10                	jmp    4874c4
  4874b4:	90                   	nop
  4874b5:	eb 0d                	jmp    4874c4
  4874b7:	90                   	nop
  4874b8:	eb 0a                	jmp    4874c4
  4874ba:	90                   	nop
  4874bb:	eb 07                	jmp    4874c4
  4874bd:	90                   	nop
  4874be:	eb 04                	jmp    4874c4
  4874c0:	90                   	nop
  4874c1:	eb 01                	jmp    4874c4
  4874c3:	90                   	nop
  4874c4:	b8 01 00 00 00       	mov    eax,0x1
  4874c9:	48 81 c4 60 01 00 00 	add    rsp,0x160
  4874d0:	5b                   	pop    rbx
  4874d1:	41 5c                	pop    r12
  4874d3:	c9                   	leave
  4874d4:	c3                   	ret
  4874d5:	90                   	nop
  4874d6:	55                   	push   rbp
  4874d7:	48 89 e5             	mov    rbp,rsp
  4874da:	53                   	push   rbx
  4874db:	48 83 ec 78          	sub    rsp,0x78
  4874df:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  4874e3:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  4874e7:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  4874ea:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  4874ee:	4c 89 45 88          	mov    QWORD PTR [rbp-0x78],r8
  4874f2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  4874f6:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4874f9:	88 45 bf             	mov    BYTE PTR [rbp-0x41],al
  4874fc:	80 7d bf 6f          	cmp    BYTE PTR [rbp-0x41],0x6f
  487500:	77 0a                	ja     48750c
  487502:	b8 00 00 00 00       	mov    eax,0x0
  487507:	e9 51 01 00 00       	jmp    48765d
  48750c:	83 7d 9c 00          	cmp    DWORD PTR [rbp-0x64],0x0
  487510:	74 07                	je     487519
  487512:	48 83 7d 88 05       	cmp    QWORD PTR [rbp-0x78],0x5
  487517:	77 0a                	ja     487523
  487519:	b8 01 00 00 00       	mov    eax,0x1
  48751e:	e9 3a 01 00 00       	jmp    48765d
  487523:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  48752a:	00 
  48752b:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  487532:	0f b6 45 bf          	movzx  eax,BYTE PTR [rbp-0x41]
  487536:	83 f8 71             	cmp    eax,0x71
  487539:	74 07                	je     487542
  48753b:	83 f8 72             	cmp    eax,0x72
  48753e:	74 34                	je     487574
  487540:	eb 47                	jmp    487589
  487542:	48 c7 45 c0 0c 5b 46 	mov    QWORD PTR [rbp-0x40],0x465b0c
  487549:	00 
  48754a:	c6 45 cf 26          	mov    BYTE PTR [rbp-0x31],0x26
  48754e:	48 8b 75 88          	mov    rsi,QWORD PTR [rbp-0x78]
  487552:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  487556:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  487559:	48 8b 5d a0          	mov    rbx,QWORD PTR [rbp-0x60]
  48755d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487561:	49 89 f0             	mov    r8,rsi
  487564:	48 89 de             	mov    rsi,rbx
  487567:	48 89 c7             	mov    rdi,rax
  48756a:	e8 f5 00 00 00       	call   487664
  48756f:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  487572:	eb 1f                	jmp    487593
  487574:	48 c7 45 c0 1c 89 47 	mov    QWORD PTR [rbp-0x40],0x47891c
  48757b:	00 
  48757c:	c6 45 cf 23          	mov    BYTE PTR [rbp-0x31],0x23
  487580:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  487587:	eb 0a                	jmp    487593
  487589:	b8 01 00 00 00       	mov    eax,0x1
  48758e:	e9 ca 00 00 00       	jmp    48765d
  487593:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  487598:	0f 84 ba 00 00 00    	je     487658
  48759e:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4875a2:	0f 84 b0 00 00 00    	je     487658
  4875a8:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  4875ab:	48 63 d0             	movsxd rdx,eax
  4875ae:	48 8b 05 cb 43 ad 01 	mov    rax,QWORD PTR [rip+0x1ad43cb]        # 1f5b980
  4875b5:	b9 00 00 00 00       	mov    ecx,0x0
  4875ba:	be 03 00 00 00       	mov    esi,0x3
  4875bf:	48 89 c7             	mov    rdi,rax
  4875c2:	e8 8f df 1e 00       	call   675556
  4875c7:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  4875ca:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4875ce:	48 83 c0 08          	add    rax,0x8
  4875d2:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4875d6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4875da:	48 83 c0 0f          	add    rax,0xf
  4875de:	48 83 c0 0f          	add    rax,0xf
  4875e2:	48 c1 e8 04          	shr    rax,0x4
  4875e6:	48 c1 e0 04          	shl    rax,0x4
  4875ea:	48 29 c4             	sub    rsp,rax
  4875ed:	48 89 e0             	mov    rax,rsp
  4875f0:	48 83 c0 0f          	add    rax,0xf
  4875f4:	48 c1 e8 04          	shr    rax,0x4
  4875f8:	48 c1 e0 04          	shl    rax,0x4
  4875fc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  487600:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  487604:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  487608:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48760c:	48 89 ce             	mov    rsi,rcx
  48760f:	48 89 c7             	mov    rdi,rax
  487612:	e8 b1 49 fc ff       	call   44bfc8
  487617:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48761b:	0f b6 55 cf          	movzx  edx,BYTE PTR [rbp-0x31]
  48761f:	88 10                	mov    BYTE PTR [rax],dl
  487621:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  487625:	48 03 45 88          	add    rax,QWORD PTR [rbp-0x78]
  487629:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  48762d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  487630:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487634:	89 10                	mov    DWORD PTR [rax],edx
  487636:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  48763a:	89 c2                	mov    edx,eax
  48763c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487640:	89 50 04             	mov    DWORD PTR [rax+0x4],edx
  487643:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  487647:	89 c1                	mov    ecx,eax
  487649:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  48764d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  487651:	89 ce                	mov    esi,ecx
  487653:	48 89 d7             	mov    rdi,rdx
  487656:	ff d0                	call   rax
  487658:	b8 01 00 00 00       	mov    eax,0x1
  48765d:	48 8b 5d f8          	mov    rbx,QWORD PTR [rbp-0x8]
  487661:	c9                   	leave
  487662:	c3                   	ret
  487663:	90                   	nop
  487664:	55                   	push   rbp
  487665:	48 89 e5             	mov    rbp,rsp
  487668:	53                   	push   rbx
  487669:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  487670:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  487674:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  487678:	89 95 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],edx
  48767e:	48 89 8d 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rcx
  487685:	4c 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],r8
  48768c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  487693:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  487697:	83 bd 7c ff ff ff 00 	cmp    DWORD PTR [rbp-0x84],0x0
  48769e:	0f 8e c2 00 00 00    	jle    487766
  4876a4:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  4876aa:	48 63 d0             	movsxd rdx,eax
  4876ad:	48 8b 05 cc 42 ad 01 	mov    rax,QWORD PTR [rip+0x1ad42cc]        # 1f5b980
  4876b4:	b9 00 00 00 00       	mov    ecx,0x0
  4876b9:	be 09 00 00 00       	mov    esi,0x9
  4876be:	48 89 c7             	mov    rdi,rax
  4876c1:	e8 90 de 1e 00       	call   675556
  4876c6:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  4876c9:	83 7d ac 09          	cmp    DWORD PTR [rbp-0x54],0x9
  4876cd:	0f 8f 93 00 00 00    	jg     487766
  4876d3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4876d7:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  4876db:	0f b6 c0             	movzx  eax,al
  4876de:	83 f8 08             	cmp    eax,0x8
  4876e1:	74 2f                	je     487712
  4876e3:	83 f8 0a             	cmp    eax,0xa
  4876e6:	74 07                	je     4876ef
  4876e8:	83 f8 07             	cmp    eax,0x7
  4876eb:	74 51                	je     48773e
  4876ed:	eb 77                	jmp    487766
  4876ef:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  4876f6:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  4876fa:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4876fe:	0f b7 40 09          	movzx  eax,WORD PTR [rax+0x9]
  487702:	66 83 f8 0e          	cmp    ax,0xe
  487706:	76 57                	jbe    48775f
  487708:	b8 00 00 00 00       	mov    eax,0x0
  48770d:	e9 2a 04 00 00       	jmp    487b3c
  487712:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  487719:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  48771d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487721:	8b 40 0b             	mov    eax,DWORD PTR [rax+0xb]
  487724:	85 c0                	test   eax,eax
  487726:	74 3a                	je     487762
  487728:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  48772c:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  487730:	3c 10                	cmp    al,0x10
  487732:	76 31                	jbe    487765
  487734:	b8 00 00 00 00       	mov    eax,0x0
  487739:	e9 fe 03 00 00       	jmp    487b3c
  48773e:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  487745:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  487749:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  48774d:	0f b6 40 2a          	movzx  eax,BYTE PTR [rax+0x2a]
  487751:	3c 10                	cmp    al,0x10
  487753:	76 11                	jbe    487766
  487755:	b8 00 00 00 00       	mov    eax,0x0
  48775a:	e9 dd 03 00 00       	jmp    487b3c
  48775f:	90                   	nop
  487760:	eb 04                	jmp    487766
  487762:	90                   	nop
  487763:	eb 01                	jmp    487766
  487765:	90                   	nop
  487766:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48776a:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  48776e:	3c 0a                	cmp    al,0xa
  487770:	75 2c                	jne    48779e
  487772:	48 8b 05 07 42 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4207]        # 1f5b980
  487779:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  487780:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  487784:	8b 9d 7c ff ff ff    	mov    ebx,DWORD PTR [rbp-0x84]
  48778a:	89 de                	mov    esi,ebx
  48778c:	48 89 c7             	mov    rdi,rax
  48778f:	e8 20 5d 1f 00       	call   67d4b4
  487794:	b8 00 00 00 00       	mov    eax,0x0
  487799:	e9 9e 03 00 00       	jmp    487b3c
  48779e:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  4877a5:	00 
  4877a6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4877aa:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  4877ae:	3c 08                	cmp    al,0x8
  4877b0:	0f 85 8d 02 00 00    	jne    487a43
  4877b6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  4877ba:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4877be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4877c2:	8b 40 0b             	mov    eax,DWORD PTR [rax+0xb]
  4877c5:	85 c0                	test   eax,eax
  4877c7:	0f 84 52 01 00 00    	je     48791f
  4877cd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4877d1:	48 83 c0 12          	add    rax,0x12
  4877d5:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4877d9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4877dd:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  4877e1:	0f b6 f0             	movzx  esi,al
  4877e4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4877e8:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  4877ec:	0f b6 d0             	movzx  edx,al
  4877ef:	48 8b 05 8a 41 ad 01 	mov    rax,QWORD PTR [rip+0x1ad418a]        # 1f5b980
  4877f6:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  4877fa:	8b 9d 7c ff ff ff    	mov    ebx,DWORD PTR [rbp-0x84]
  487800:	41 89 f0             	mov    r8d,esi
  487803:	89 de                	mov    esi,ebx
  487805:	48 89 c7             	mov    rdi,rax
  487808:	e8 5d 62 1f 00       	call   67da6a
  48780d:	85 c0                	test   eax,eax
  48780f:	0f 94 c0             	sete   al
  487812:	84 c0                	test   al,al
  487814:	74 0a                	je     487820
  487816:	b8 00 00 00 00       	mov    eax,0x0
  48781b:	e9 1c 03 00 00       	jmp    487b3c
  487820:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487824:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  487828:	84 c0                	test   al,al
  48782a:	74 2d                	je     487859
  48782c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487830:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  487834:	0f b6 d0             	movzx  edx,al
  487837:	48 8b 05 42 41 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4142]        # 1f5b980
  48783e:	8b 8d 7c ff ff ff    	mov    ecx,DWORD PTR [rbp-0x84]
  487844:	89 ce                	mov    esi,ecx
  487846:	48 89 c7             	mov    rdi,rax
  487849:	e8 1c 54 1f 00       	call   67cc6a
  48784e:	85 c0                	test   eax,eax
  487850:	75 07                	jne    487859
  487852:	b8 01 00 00 00       	mov    eax,0x1
  487857:	eb 05                	jmp    48785e
  487859:	b8 00 00 00 00       	mov    eax,0x0
  48785e:	84 c0                	test   al,al
  487860:	74 0a                	je     48786c
  487862:	b8 00 00 00 00       	mov    eax,0x0
  487867:	e9 d0 02 00 00       	jmp    487b3c
  48786c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487870:	0f b6 40 11          	movzx  eax,BYTE PTR [rax+0x11]
  487874:	0f b6 d0             	movzx  edx,al
  487877:	48 8b 05 02 41 ad 01 	mov    rax,QWORD PTR [rip+0x1ad4102]        # 1f5b980
  48787e:	8b 8d 7c ff ff ff    	mov    ecx,DWORD PTR [rbp-0x84]
  487884:	89 ce                	mov    esi,ecx
  487886:	48 89 c7             	mov    rdi,rax
  487889:	e8 3a 53 1f 00       	call   67cbc8
  48788e:	85 c0                	test   eax,eax
  487890:	0f 94 c0             	sete   al
  487893:	84 c0                	test   al,al
  487895:	74 0a                	je     4878a1
  487897:	b8 00 00 00 00       	mov    eax,0x0
  48789c:	e9 9b 02 00 00       	jmp    487b3c
  4878a1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4878a5:	0f b6 40 0f          	movzx  eax,BYTE PTR [rax+0xf]
  4878a9:	0f b6 d0             	movzx  edx,al
  4878ac:	48 8b 05 cd 40 ad 01 	mov    rax,QWORD PTR [rip+0x1ad40cd]        # 1f5b980
  4878b3:	8b 8d 7c ff ff ff    	mov    ecx,DWORD PTR [rbp-0x84]
  4878b9:	89 ce                	mov    esi,ecx
  4878bb:	48 89 c7             	mov    rdi,rax
  4878be:	e8 53 50 1f 00       	call   67c916
  4878c3:	85 c0                	test   eax,eax
  4878c5:	0f 94 c0             	sete   al
  4878c8:	84 c0                	test   al,al
  4878ca:	74 0a                	je     4878d6
  4878cc:	b8 00 00 00 00       	mov    eax,0x0
  4878d1:	e9 66 02 00 00       	jmp    487b3c
  4878d6:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4878da:	89 c2                	mov    edx,eax
  4878dc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4878e0:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  4878e3:	89 c0                	mov    eax,eax
  4878e5:	48 8d 70 01          	lea    rsi,[rax+0x1]
  4878e9:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  4878ed:	48 8d 4d 94          	lea    rcx,[rbp-0x6c]
  4878f1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4878f5:	49 89 c8             	mov    r8,rcx
  4878f8:	89 d1                	mov    ecx,edx
  4878fa:	48 89 f2             	mov    rdx,rsi
  4878fd:	48 89 de             	mov    rsi,rbx
  487900:	48 89 c7             	mov    rdi,rax
  487903:	e8 3e 02 00 00       	call   487b46
  487908:	85 c0                	test   eax,eax
  48790a:	0f 95 c0             	setne  al
  48790d:	84 c0                	test   al,al
  48790f:	0f 84 20 01 00 00    	je     487a35
  487915:	b8 00 00 00 00       	mov    eax,0x0
  48791a:	e9 1d 02 00 00       	jmp    487b3c
  48791f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487923:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  487927:	0f b6 f0             	movzx  esi,al
  48792a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48792e:	48 8d 48 12          	lea    rcx,[rax+0x12]
  487932:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  487936:	89 c3                	mov    ebx,eax
  487938:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  48793e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487942:	41 89 f0             	mov    r8d,esi
  487945:	89 de                	mov    esi,ebx
  487947:	48 89 c7             	mov    rdi,rax
  48794a:	e8 ad 04 00 00       	call   487dfc
  48794f:	85 c0                	test   eax,eax
  487951:	75 0a                	jne    48795d
  487953:	8b 05 cf 3f ad 01    	mov    eax,DWORD PTR [rip+0x1ad3fcf]        # 1f5b928
  487959:	85 c0                	test   eax,eax
  48795b:	74 07                	je     487964
  48795d:	b8 01 00 00 00       	mov    eax,0x1
  487962:	eb 05                	jmp    487969
  487964:	b8 00 00 00 00       	mov    eax,0x0
  487969:	0f b6 c0             	movzx  eax,al
  48796c:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  48796f:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  487973:	75 34                	jne    4879a9
  487975:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487979:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  48797d:	0f b6 f0             	movzx  esi,al
  487980:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487984:	48 8d 48 12          	lea    rcx,[rax+0x12]
  487988:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  48798c:	89 c3                	mov    ebx,eax
  48798e:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  487994:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487998:	41 89 f0             	mov    r8d,esi
  48799b:	89 de                	mov    esi,ebx
  48799d:	48 89 c7             	mov    rdi,rax
  4879a0:	e8 97 0f 00 00       	call   48893c
  4879a5:	85 c0                	test   eax,eax
  4879a7:	74 07                	je     4879b0
  4879a9:	b8 01 00 00 00       	mov    eax,0x1
  4879ae:	eb 05                	jmp    4879b5
  4879b0:	b8 00 00 00 00       	mov    eax,0x0
  4879b5:	84 c0                	test   al,al
  4879b7:	74 3b                	je     4879f4
  4879b9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4879bd:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  4879c1:	0f b6 d0             	movzx  edx,al
  4879c4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4879c8:	48 8d 58 12          	lea    rbx,[rax+0x12]
  4879cc:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  4879d2:	b9 00 00 00 00       	mov    ecx,0x0
  4879d7:	48 89 de             	mov    rsi,rbx
  4879da:	89 c7                	mov    edi,eax
  4879dc:	e8 ab c3 36 00       	call   7f3d8c
  4879e1:	85 c0                	test   eax,eax
  4879e3:	0f 95 c0             	setne  al
  4879e6:	84 c0                	test   al,al
  4879e8:	74 0a                	je     4879f4
  4879ea:	b8 00 00 00 00       	mov    eax,0x0
  4879ef:	e9 48 01 00 00       	jmp    487b3c
  4879f4:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  4879f8:	74 3b                	je     487a35
  4879fa:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4879fe:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  487a02:	0f b6 d0             	movzx  edx,al
  487a05:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487a09:	48 8d 58 12          	lea    rbx,[rax+0x12]
  487a0d:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  487a13:	b9 01 00 00 00       	mov    ecx,0x1
  487a18:	48 89 de             	mov    rsi,rbx
  487a1b:	89 c7                	mov    edi,eax
  487a1d:	e8 6a c3 36 00       	call   7f3d8c
  487a22:	85 c0                	test   eax,eax
  487a24:	0f 95 c0             	setne  al
  487a27:	84 c0                	test   al,al
  487a29:	74 0a                	je     487a35
  487a2b:	b8 00 00 00 00       	mov    eax,0x0
  487a30:	e9 07 01 00 00       	jmp    487b3c
  487a35:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487a39:	48 83 c0 12          	add    rax,0x12
  487a3d:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  487a41:	eb 70                	jmp    487ab3
  487a43:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  487a47:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  487a4b:	3c 07                	cmp    al,0x7
  487a4d:	75 64                	jne    487ab3
  487a4f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  487a53:	48 83 c0 2b          	add    rax,0x2b
  487a57:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  487a5b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  487a5f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  487a63:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  487a67:	48 83 c0 2b          	add    rax,0x2b
  487a6b:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  487a6f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  487a73:	0f b6 40 2a          	movzx  eax,BYTE PTR [rax+0x2a]
  487a77:	0f b6 c8             	movzx  ecx,al
  487a7a:	48 8b 05 ff 3e ad 01 	mov    rax,QWORD PTR [rip+0x1ad3eff]        # 1f5b980
  487a81:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  487a85:	8b 9d 7c ff ff ff    	mov    ebx,DWORD PTR [rbp-0x84]
  487a8b:	41 89 c8             	mov    r8d,ecx
  487a8e:	48 89 d1             	mov    rcx,rdx
  487a91:	ba ff ff ff ff       	mov    edx,0xffffffff
  487a96:	89 de                	mov    esi,ebx
  487a98:	48 89 c7             	mov    rdi,rax
  487a9b:	e8 ca 5f 1f 00       	call   67da6a
  487aa0:	85 c0                	test   eax,eax
  487aa2:	0f 94 c0             	sete   al
  487aa5:	84 c0                	test   al,al
  487aa7:	74 0a                	je     487ab3
  487aa9:	b8 00 00 00 00       	mov    eax,0x0
  487aae:	e9 89 00 00 00       	jmp    487b3c
  487ab3:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  487ab8:	74 7d                	je     487b37
  487aba:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  487abe:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  487ac1:	3c 1b                	cmp    al,0x1b
  487ac3:	75 72                	jne    487b37
  487ac5:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  487ac9:	48 83 c0 01          	add    rax,0x1
  487acd:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  487ad0:	0f b6 c0             	movzx  eax,al
  487ad3:	83 e0 08             	and    eax,0x8
  487ad6:	85 c0                	test   eax,eax
  487ad8:	74 07                	je     487ae1
  487ada:	b8 00 00 00 00       	mov    eax,0x0
  487adf:	eb 5b                	jmp    487b3c
  487ae1:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  487ae5:	48 83 c0 01          	add    rax,0x1
  487ae9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  487aec:	0f b6 c0             	movzx  eax,al
  487aef:	83 e0 10             	and    eax,0x10
  487af2:	85 c0                	test   eax,eax
  487af4:	74 31                	je     487b27
  487af6:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  487afc:	48 63 d0             	movsxd rdx,eax
  487aff:	48 8b 05 7a 3e ad 01 	mov    rax,QWORD PTR [rip+0x1ad3e7a]        # 1f5b980
  487b06:	48 89 d1             	mov    rcx,rdx
  487b09:	ba 00 00 00 00       	mov    edx,0x0
  487b0e:	be 34 00 00 00       	mov    esi,0x34
  487b13:	48 89 c7             	mov    rdi,rax
  487b16:	e8 3b da 1e 00       	call   675556
  487b1b:	83 f8 04             	cmp    eax,0x4
  487b1e:	74 07                	je     487b27
  487b20:	b8 01 00 00 00       	mov    eax,0x1
  487b25:	eb 05                	jmp    487b2c
  487b27:	b8 00 00 00 00       	mov    eax,0x0
  487b2c:	84 c0                	test   al,al
  487b2e:	74 07                	je     487b37
  487b30:	b8 00 00 00 00       	mov    eax,0x0
  487b35:	eb 05                	jmp    487b3c
  487b37:	b8 01 00 00 00       	mov    eax,0x1
  487b3c:	48 81 c4 98 00 00 00 	add    rsp,0x98
  487b43:	5b                   	pop    rbx
  487b44:	c9                   	leave
  487b45:	c3                   	ret
  487b46:	55                   	push   rbp
  487b47:	48 89 e5             	mov    rbp,rsp
  487b4a:	53                   	push   rbx
  487b4b:	48 83 ec 78          	sub    rsp,0x78
  487b4f:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  487b53:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  487b57:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  487b5b:	89 4d 94             	mov    DWORD PTR [rbp-0x6c],ecx
  487b5e:	4c 89 45 88          	mov    QWORD PTR [rbp-0x78],r8
  487b62:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487b66:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  487b6c:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  487b70:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  487b74:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  487b7b:	eb 27                	jmp    487ba4
  487b7d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  487b80:	48 63 d0             	movsxd rdx,eax
  487b83:	48 89 d0             	mov    rax,rdx
  487b86:	48 01 c0             	add    rax,rax
  487b89:	48 01 d0             	add    rax,rdx
  487b8c:	48 01 c0             	add    rax,rax
  487b8f:	8b 90 00 ba f5 01    	mov    edx,DWORD PTR [rax+0x1f5ba00]
  487b95:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487b99:	8b 40 0b             	mov    eax,DWORD PTR [rax+0xb]
  487b9c:	39 c2                	cmp    edx,eax
  487b9e:	74 16                	je     487bb6
  487ba0:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  487ba4:	8b 05 52 3e ad 01    	mov    eax,DWORD PTR [rip+0x1ad3e52]        # 1f5b9fc
  487baa:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  487bad:	0f 9c c0             	setl   al
  487bb0:	84 c0                	test   al,al
  487bb2:	75 c9                	jne    487b7d
  487bb4:	eb 01                	jmp    487bb7
  487bb6:	90                   	nop
  487bb7:	8b 05 3f 3e ad 01    	mov    eax,DWORD PTR [rip+0x1ad3e3f]        # 1f5b9fc
  487bbd:	39 45 dc             	cmp    DWORD PTR [rbp-0x24],eax
  487bc0:	7c 0a                	jl     487bcc
  487bc2:	b8 00 00 00 00       	mov    eax,0x0
  487bc7:	e9 29 02 00 00       	jmp    487df5
  487bcc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487bd0:	0f b6 48 0f          	movzx  ecx,BYTE PTR [rax+0xf]
  487bd4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  487bd7:	48 63 d0             	movsxd rdx,eax
  487bda:	48 89 d0             	mov    rax,rdx
  487bdd:	48 01 c0             	add    rax,rax
  487be0:	48 01 d0             	add    rax,rdx
  487be3:	48 01 c0             	add    rax,rax
  487be6:	0f b6 80 04 ba f5 01 	movzx  eax,BYTE PTR [rax+0x1f5ba04]
  487bed:	38 c1                	cmp    cl,al
  487bef:	74 0a                	je     487bfb
  487bf1:	b8 01 00 00 00       	mov    eax,0x1
  487bf6:	e9 fa 01 00 00       	jmp    487df5
  487bfb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487bff:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  487c02:	89 d6                	mov    esi,edx
  487c04:	48 89 c7             	mov    rdi,rax
  487c07:	e8 7c 3b fd ff       	call   45b788
  487c0c:	48 63 c8             	movsxd rcx,eax
  487c0f:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  487c13:	48 8b 05 66 3d ad 01 	mov    rax,QWORD PTR [rip+0x1ad3d66]        # 1f5b980
  487c1a:	be 00 00 00 00       	mov    esi,0x0
  487c1f:	48 89 c7             	mov    rdi,rax
  487c22:	e8 2f d9 1e 00       	call   675556
  487c27:	85 c0                	test   eax,eax
  487c29:	0f 94 c0             	sete   al
  487c2c:	84 c0                	test   al,al
  487c2e:	74 0a                	je     487c3a
  487c30:	b8 01 00 00 00       	mov    eax,0x1
  487c35:	e9 bb 01 00 00       	jmp    487df5
  487c3a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487c3e:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  487c42:	0f b6 c0             	movzx  eax,al
  487c45:	83 c0 2f             	add    eax,0x2f
  487c48:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  487c4b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  487c4e:	48 83 c0 0f          	add    rax,0xf
  487c52:	48 83 c0 0f          	add    rax,0xf
  487c56:	48 c1 e8 04          	shr    rax,0x4
  487c5a:	48 c1 e0 04          	shl    rax,0x4
  487c5e:	48 29 c4             	sub    rsp,rax
  487c61:	48 89 e0             	mov    rax,rsp
  487c64:	48 83 c0 0f          	add    rax,0xf
  487c68:	48 c1 e8 04          	shr    rax,0x4
  487c6c:	48 c1 e0 04          	shl    rax,0x4
  487c70:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  487c74:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  487c79:	75 0a                	jne    487c85
  487c7b:	b8 01 00 00 00       	mov    eax,0x1
  487c80:	e9 70 01 00 00       	jmp    487df5
  487c85:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487c89:	c6 00 3d             	mov    BYTE PTR [rax],0x3d
  487c8c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  487c8f:	83 e8 01             	sub    eax,0x1
  487c92:	0f b7 d0             	movzx  edx,ax
  487c95:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487c99:	89 50 01             	mov    DWORD PTR [rax+0x1],edx
  487c9c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487ca0:	c6 40 05 08          	mov    BYTE PTR [rax+0x5],0x8
  487ca4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487ca8:	c7 40 06 ff ff ff ff 	mov    DWORD PTR [rax+0x6],0xffffffff
  487caf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487cb3:	48 8d 50 0a          	lea    rdx,[rax+0xa]
  487cb7:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  487cbb:	48 89 c6             	mov    rsi,rax
  487cbe:	48 89 d7             	mov    rdi,rdx
  487cc1:	e8 22 37 fc ff       	call   44b3e8
  487cc6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487cca:	8b 50 0b             	mov    edx,DWORD PTR [rax+0xb]
  487ccd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487cd1:	89 50 2a             	mov    DWORD PTR [rax+0x2a],edx
  487cd4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487cd8:	0f b6 50 10          	movzx  edx,BYTE PTR [rax+0x10]
  487cdc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  487ce0:	88 50 2e             	mov    BYTE PTR [rax+0x2e],dl
  487ce3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  487ce7:	0f b6 40 10          	movzx  eax,BYTE PTR [rax+0x10]
  487ceb:	0f b6 c0             	movzx  eax,al
  487cee:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  487cf2:	48 8d 5a 12          	lea    rbx,[rdx+0x12]
  487cf6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  487cfa:	48 8d 4a 2f          	lea    rcx,[rdx+0x2f]
  487cfe:	48 89 c2             	mov    rdx,rax
  487d01:	48 89 de             	mov    rsi,rbx
  487d04:	48 89 cf             	mov    rdi,rcx
  487d07:	e8 bc 42 fc ff       	call   44bfc8
  487d0c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  487d0f:	48 63 d0             	movsxd rdx,eax
  487d12:	48 89 d0             	mov    rax,rdx
  487d15:	48 01 c0             	add    rax,rax
  487d18:	48 01 d0             	add    rax,rdx
  487d1b:	48 01 c0             	add    rax,rax
  487d1e:	0f b6 80 05 ba f5 01 	movzx  eax,BYTE PTR [rax+0x1f5ba05]
  487d25:	0f b6 c0             	movzx  eax,al
  487d28:	83 f8 53             	cmp    eax,0x53
  487d2b:	74 5a                	je     487d87
  487d2d:	83 f8 54             	cmp    eax,0x54
  487d30:	74 0a                	je     487d3c
  487d32:	83 f8 42             	cmp    eax,0x42
  487d35:	74 75                	je     487dac
  487d37:	e9 87 00 00 00       	jmp    487dc3
  487d3c:	c6 45 e1 00          	mov    BYTE PTR [rbp-0x1f],0x0
  487d40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487d44:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  487d47:	89 d6                	mov    esi,edx
  487d49:	48 89 c7             	mov    rdi,rax
  487d4c:	e8 37 3a fd ff       	call   45b788
  487d51:	48 63 d0             	movsxd rdx,eax
  487d54:	48 8b 05 25 3c ad 01 	mov    rax,QWORD PTR [rip+0x1ad3c25]        # 1f5b980
  487d5b:	48 89 d1             	mov    rcx,rdx
  487d5e:	ba 00 00 00 00       	mov    edx,0x0
  487d63:	be 35 00 00 00       	mov    esi,0x35
  487d68:	48 89 c7             	mov    rdi,rax
  487d6b:	e8 e6 d7 1e 00       	call   675556
  487d70:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  487d74:	66 83 7d e2 00       	cmp    WORD PTR [rbp-0x1e],0x0
  487d79:	74 47                	je     487dc2
  487d7b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487d7f:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  487d85:	eb 3c                	jmp    487dc3
  487d87:	c6 45 e1 03          	mov    BYTE PTR [rbp-0x1f],0x3
  487d8b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487d8f:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  487d92:	89 d6                	mov    esi,edx
  487d94:	48 89 c7             	mov    rdi,rax
  487d97:	e8 ec 39 fd ff       	call   45b788
  487d9c:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  487da0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487da4:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  487daa:	eb 17                	jmp    487dc3
  487dac:	c6 45 e1 04          	mov    BYTE PTR [rbp-0x1f],0x4
  487db0:	66 c7 45 e2 00 00    	mov    WORD PTR [rbp-0x1e],0x0
  487db6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487dba:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  487dc0:	eb 01                	jmp    487dc3
  487dc2:	90                   	nop
  487dc3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  487dc7:	8b 00                	mov    eax,DWORD PTR [rax]
  487dc9:	85 c0                	test   eax,eax
  487dcb:	74 23                	je     487df0
  487dcd:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  487dd0:	0f b7 55 e2          	movzx  edx,WORD PTR [rbp-0x1e]
  487dd4:	0f b6 5d e1          	movzx  ebx,BYTE PTR [rbp-0x1f]
  487dd8:	48 8b 05 a1 3b ad 01 	mov    rax,QWORD PTR [rip+0x1ad3ba1]        # 1f5b980
  487ddf:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  487de3:	49 89 f0             	mov    r8,rsi
  487de6:	89 de                	mov    esi,ebx
  487de8:	48 89 c7             	mov    rdi,rax
  487deb:	e8 54 4a 1f 00       	call   67c844
  487df0:	b8 01 00 00 00       	mov    eax,0x1
  487df5:	48 8b 5d f8          	mov    rbx,QWORD PTR [rbp-0x8]
  487df9:	c9                   	leave
  487dfa:	c3                   	ret
  487dfb:	90                   	nop
  487dfc:	55                   	push   rbp
  487dfd:	48 89 e5             	mov    rbp,rsp
  487e00:	48 83 ec 50          	sub    rsp,0x50
  487e04:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  487e08:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  487e0b:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  487e0e:	48 89 4d b8          	mov    QWORD PTR [rbp-0x48],rcx
  487e12:	44 89 45 b4          	mov    DWORD PTR [rbp-0x4c],r8d
  487e16:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  487e19:	48 63 c8             	movsxd rcx,eax
  487e1c:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  487e20:	48 8b 05 59 3b ad 01 	mov    rax,QWORD PTR [rip+0x1ad3b59]        # 1f5b980
  487e27:	be 02 00 00 00       	mov    esi,0x2
  487e2c:	48 89 c7             	mov    rdi,rax
  487e2f:	e8 22 d7 1e 00       	call   675556
  487e34:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  487e38:	be c0 b0 35 01       	mov    esi,0x135b0c0
  487e3d:	48 89 c7             	mov    rdi,rax
  487e40:	e8 d3 3d fc ff       	call   44bc18
  487e45:	85 c0                	test   eax,eax
  487e47:	74 15                	je     487e5e
  487e49:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  487e4d:	be c8 b0 35 01       	mov    esi,0x135b0c8
  487e52:	48 89 c7             	mov    rdi,rax
  487e55:	e8 be 3d fc ff       	call   44bc18
  487e5a:	85 c0                	test   eax,eax
  487e5c:	75 51                	jne    487eaf
  487e5e:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  487e61:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  487e65:	89 d6                	mov    esi,edx
  487e67:	48 89 c7             	mov    rdi,rax
  487e6a:	e8 0f e5 ff ff       	call   48637e
  487e6f:	48 89 c7             	mov    rdi,rax
  487e72:	e8 8d 68 fd ff       	call   45e704
  487e77:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  487e7a:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  487e81:	eb 21                	jmp    487ea4
  487e83:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  487e86:	48 98                	cdqe
  487e88:	48 c1 e0 02          	shl    rax,0x2
  487e8c:	48 05 00 f1 e8 01    	add    rax,0x1e8f100
  487e92:	8b 00                	mov    eax,DWORD PTR [rax]
  487e94:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  487e97:	75 07                	jne    487ea0
  487e99:	b8 01 00 00 00       	mov    eax,0x1
  487e9e:	eb 14                	jmp    487eb4
  487ea0:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  487ea4:	83 7d fc 0a          	cmp    DWORD PTR [rbp-0x4],0xa
  487ea8:	0f 9e c0             	setle  al
  487eab:	84 c0                	test   al,al
  487ead:	75 d4                	jne    487e83
  487eaf:	b8 00 00 00 00       	mov    eax,0x0
  487eb4:	c9                   	leave
  487eb5:	c3                   	ret
  487eb6:	55                   	push   rbp
  487eb7:	48 89 e5             	mov    rbp,rsp
  487eba:	48 83 ec 60          	sub    rsp,0x60
  487ebe:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  487ec2:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  487ec5:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  487ec9:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  487ecd:	48 83 7d a0 05       	cmp    QWORD PTR [rbp-0x60],0x5
  487ed2:	0f 85 bb 00 00 00    	jne    487f93
  487ed8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487edc:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487edf:	89 d6                	mov    esi,edx
  487ee1:	48 89 c7             	mov    rdi,rax
  487ee4:	e8 9f 38 fd ff       	call   45b788
  487ee9:	85 c0                	test   eax,eax
  487eeb:	7e 1f                	jle    487f0c
  487eed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487ef1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487ef4:	89 d6                	mov    esi,edx
  487ef6:	48 89 c7             	mov    rdi,rax
  487ef9:	e8 8a 38 fd ff       	call   45b788
  487efe:	3d 07 07 00 00       	cmp    eax,0x707
  487f03:	7f 07                	jg     487f0c
  487f05:	b8 01 00 00 00       	mov    eax,0x1
  487f0a:	eb 05                	jmp    487f11
  487f0c:	b8 00 00 00 00       	mov    eax,0x0
  487f11:	84 c0                	test   al,al
  487f13:	74 74                	je     487f89
  487f15:	8b 05 f5 39 ad 01    	mov    eax,DWORD PTR [rip+0x1ad39f5]        # 1f5b910
  487f1b:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  487f1e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487f22:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487f25:	89 d6                	mov    esi,edx
  487f27:	48 89 c7             	mov    rdi,rax
  487f2a:	e8 59 38 fd ff       	call   45b788
  487f2f:	89 c1                	mov    ecx,eax
  487f31:	48 8b 05 48 3a ad 01 	mov    rax,QWORD PTR [rip+0x1ad3a48]        # 1f5b980
  487f38:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  487f3b:	89 ce                	mov    esi,ecx
  487f3d:	48 89 c7             	mov    rdi,rax
  487f40:	e8 21 5d 1f 00       	call   67dc66
  487f45:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  487f49:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  487f4d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487f51:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487f54:	89 d6                	mov    esi,edx
  487f56:	48 89 c7             	mov    rdi,rax
  487f59:	e8 1c 3e 01 00       	call   49bd7a
  487f5e:	c6 45 e0 20          	mov    BYTE PTR [rbp-0x20],0x20
  487f62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  487f66:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  487f69:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  487f6c:	c7 45 e5 00 00 00 00 	mov    DWORD PTR [rbp-0x1b],0x0
  487f73:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  487f77:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  487f7a:	ba 09 00 00 00       	mov    edx,0x9
  487f7f:	48 89 ce             	mov    rsi,rcx
  487f82:	89 c7                	mov    edi,eax
  487f84:	e8 6b de ff ff       	call   485df4
  487f89:	b8 01 00 00 00       	mov    eax,0x1
  487f8e:	e9 d3 00 00 00       	jmp    488066
  487f93:	bf d8 b0 35 01       	mov    edi,0x135b0d8
  487f98:	e8 cb 3f fc ff       	call   44bf68
  487f9d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487fa1:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  487fa4:	ba 01 00 00 00       	mov    edx,0x1
  487fa9:	89 ce                	mov    esi,ecx
  487fab:	48 89 c7             	mov    rdi,rax
  487fae:	e8 2d 3d 01 00       	call   49bce0
  487fb3:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  487fba:	00 
  487fbb:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  487fc2:	00 
  487fc3:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  487fca:	00 
  487fcb:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  487fd2:	00 
  487fd3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487fd7:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487fda:	89 d6                	mov    esi,edx
  487fdc:	48 89 c7             	mov    rdi,rax
  487fdf:	e8 a4 37 fd ff       	call   45b788
  487fe4:	85 c0                	test   eax,eax
  487fe6:	0f 9f c0             	setg   al
  487fe9:	84 c0                	test   al,al
  487feb:	74 2c                	je     488019
  487fed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  487ff1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  487ff4:	89 d6                	mov    esi,edx
  487ff6:	48 89 c7             	mov    rdi,rax
  487ff9:	e8 8a 37 fd ff       	call   45b788
  487ffe:	48 63 c8             	movsxd rcx,eax
  488001:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  488005:	48 8b 05 74 39 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3974]        # 1f5b980
  48800c:	be 00 00 00 00       	mov    esi,0x0
  488011:	48 89 c7             	mov    rdi,rax
  488014:	e8 3d d5 1e 00       	call   675556
  488019:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  48801c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488020:	89 d6                	mov    esi,edx
  488022:	48 89 c7             	mov    rdi,rax
  488025:	e8 54 e3 ff ff       	call   48637e
  48802a:	48 89 c1             	mov    rcx,rax
  48802d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488030:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  488034:	49 89 c8             	mov    r8,rcx
  488037:	89 d1                	mov    ecx,edx
  488039:	48 89 c2             	mov    rdx,rax
  48803c:	be 10 b1 35 01       	mov    esi,0x135b110
  488041:	bf 06 00 00 00       	mov    edi,0x6
  488046:	b8 00 00 00 00       	mov    eax,0x0
  48804b:	e8 4c 82 ad 00       	call   f6029c
  488050:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488053:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488057:	89 d6                	mov    esi,edx
  488059:	48 89 c7             	mov    rdi,rax
  48805c:	e8 83 e3 ff ff       	call   4863e4
  488061:	b8 00 00 00 00       	mov    eax,0x0
  488066:	c9                   	leave
  488067:	c3                   	ret
  488068:	55                   	push   rbp
  488069:	48 89 e5             	mov    rbp,rsp
  48806c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  488070:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  488073:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  488077:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  48807b:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  488080:	74 29                	je     4880ab
  488082:	48 83 7d d0 05       	cmp    QWORD PTR [rbp-0x30],0x5
  488087:	76 25                	jbe    4880ae
  488089:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  48808d:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  488090:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  488093:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  488096:	8d 50 01             	lea    edx,[rax+0x1]
  488099:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48809d:	39 c2                	cmp    edx,eax
  48809f:	7f 10                	jg     4880b1
  4880a1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4880a5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4880a9:	eb 07                	jmp    4880b2
  4880ab:	90                   	nop
  4880ac:	eb 04                	jmp    4880b2
  4880ae:	90                   	nop
  4880af:	eb 01                	jmp    4880b2
  4880b1:	90                   	nop
  4880b2:	c9                   	leave
  4880b3:	c3                   	ret
  4880b4:	55                   	push   rbp
  4880b5:	48 89 e5             	mov    rbp,rsp
  4880b8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4880bc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4880bf:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4880c3:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  4880c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4880cb:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4880cf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4880d3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4880d6:	3c 22                	cmp    al,0x22
  4880d8:	0f 94 c0             	sete   al
  4880db:	0f b6 c0             	movzx  eax,al
  4880de:	c9                   	leave
  4880df:	c3                   	ret
  4880e0:	55                   	push   rbp
  4880e1:	48 89 e5             	mov    rbp,rsp
  4880e4:	41 54                	push   r12
  4880e6:	53                   	push   rbx
  4880e7:	48 81 ec 20 01 00 00 	sub    rsp,0x120
  4880ee:	48 89 bd 08 ff ff ff 	mov    QWORD PTR [rbp-0xf8],rdi
  4880f5:	89 b5 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],esi
  4880fb:	48 89 95 f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdx
  488102:	48 89 8d f0 fe ff ff 	mov    QWORD PTR [rbp-0x110],rcx
  488109:	4c 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],r8
  488110:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  488117:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  48811b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48811f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488122:	3c 21                	cmp    al,0x21
  488124:	74 0a                	je     488130
  488126:	b8 00 00 00 00       	mov    eax,0x0
  48812b:	e9 e6 03 00 00       	jmp    488516
  488130:	48 8b 85 f8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x108]
  488137:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  48813b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48813f:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  488142:	83 f8 09             	cmp    eax,0x9
  488145:	75 6c                	jne    4881b3
  488147:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48814b:	0f b7 40 05          	movzx  eax,WORD PTR [rax+0x5]
  48814f:	66 83 f8 0e          	cmp    ax,0xe
  488153:	75 5e                	jne    4881b3
  488155:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488159:	0f b7 40 07          	movzx  eax,WORD PTR [rax+0x7]
  48815d:	66 83 f8 09          	cmp    ax,0x9
  488161:	75 50                	jne    4881b3
  488163:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488167:	0f b6 40 09          	movzx  eax,BYTE PTR [rax+0x9]
  48816b:	3c 0e                	cmp    al,0xe
  48816d:	75 44                	jne    4881b3
  48816f:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  488175:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  48817c:	89 d6                	mov    esi,edx
  48817e:	48 89 c7             	mov    rdi,rax
  488181:	e8 f8 e1 ff ff       	call   48637e
  488186:	48 89 c2             	mov    rdx,rax
  488189:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  48818d:	48 8d 58 11          	lea    rbx,[rax+0x11]
  488191:	8b 85 04 ff ff ff    	mov    eax,DWORD PTR [rbp-0xfc]
  488197:	49 89 d0             	mov    r8,rdx
  48819a:	89 c1                	mov    ecx,eax
  48819c:	48 89 da             	mov    rdx,rbx
  48819f:	be 5a b1 35 01       	mov    esi,0x135b15a
  4881a4:	bf 03 00 00 00       	mov    edi,0x3
  4881a9:	b8 00 00 00 00       	mov    eax,0x0
  4881ae:	e8 e9 80 ad 00       	call   f6029c
  4881b3:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4881b9:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4881c0:	89 d6                	mov    esi,edx
  4881c2:	48 89 c7             	mov    rdi,rax
  4881c5:	e8 b4 e1 ff ff       	call   48637e
  4881ca:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4881ce:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4881d3:	75 0a                	jne    4881df
  4881d5:	b8 00 00 00 00       	mov    eax,0x0
  4881da:	e9 37 03 00 00       	jmp    488516
  4881df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4881e3:	48 89 c7             	mov    rdi,rax
  4881e6:	e8 19 65 fd ff       	call   45e704
  4881eb:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4881ee:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  4881f2:	48 89 c7             	mov    rdi,rax
  4881f5:	e8 6e 3c fc ff       	call   44be68
  4881fa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4881fe:	48 8d 48 31          	lea    rcx,[rax+0x31]
  488202:	48 8d 55 c7          	lea    rdx,[rbp-0x39]
  488206:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  48820a:	48 89 ce             	mov    rsi,rcx
  48820d:	48 89 c7             	mov    rdi,rax
  488210:	e8 b3 3f fc ff       	call   44c1c8
  488215:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488219:	48 8d 70 01          	lea    rsi,[rax+0x1]
  48821d:	48 8b 05 5c 37 ad 01 	mov    rax,QWORD PTR [rip+0x1ad375c]        # 1f5b980
  488224:	48 8d 7d b0          	lea    rdi,[rbp-0x50]
  488228:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  48822c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  48822f:	8b 9d 04 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xfc]
  488235:	49 89 f9             	mov    r9,rdi
  488238:	49 89 c8             	mov    r8,rcx
  48823b:	89 d1                	mov    ecx,edx
  48823d:	48 89 f2             	mov    rdx,rsi
  488240:	89 de                	mov    esi,ebx
  488242:	48 89 c7             	mov    rdi,rax
  488245:	e8 da 36 1f 00       	call   67b924
  48824a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  48824d:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  488251:	48 89 c7             	mov    rdi,rax
  488254:	e8 4f 3f fc ff       	call   44c1a8
  488259:	eb 38                	jmp    488293
  48825b:	89 d3                	mov    ebx,edx
  48825d:	49 89 c4             	mov    r12,rax
  488260:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  488264:	48 89 c7             	mov    rdi,rax
  488267:	e8 3c 3f fc ff       	call   44c1a8
  48826c:	4c 89 e0             	mov    rax,r12
  48826f:	48 63 d3             	movsxd rdx,ebx
  488272:	eb 00                	jmp    488274
  488274:	89 d3                	mov    ebx,edx
  488276:	49 89 c4             	mov    r12,rax
  488279:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  48827d:	48 89 c7             	mov    rdi,rax
  488280:	e8 53 40 fc ff       	call   44c2d8
  488285:	4c 89 e0             	mov    rax,r12
  488288:	48 63 d3             	movsxd rdx,ebx
  48828b:	48 89 c7             	mov    rdi,rax
  48828e:	e8 95 35 fc ff       	call   44b828
  488293:	48 8d 45 c7          	lea    rax,[rbp-0x39]
  488297:	48 89 c7             	mov    rdi,rax
  48829a:	e8 39 40 fc ff       	call   44c2d8
  48829f:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4882a3:	0f 84 03 02 00 00    	je     4884ac
  4882a9:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  4882b0:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4882b6:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4882bc:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4882c3:	89 d6                	mov    esi,edx
  4882c5:	48 89 c7             	mov    rdi,rax
  4882c8:	e8 4f 3b 01 00       	call   49be1c
  4882cd:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4882d0:	48 63 d0             	movsxd rdx,eax
  4882d3:	48 8b 05 a6 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad36a6]        # 1f5b980
  4882da:	b9 00 00 00 00       	mov    ecx,0x0
  4882df:	be 08 00 00 00       	mov    esi,0x8
  4882e4:	48 89 c7             	mov    rdi,rax
  4882e7:	e8 6a d2 1e 00       	call   675556
  4882ec:	85 c0                	test   eax,eax
  4882ee:	0f 95 c0             	setne  al
  4882f1:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  4882f4:	c6 85 50 ff ff ff 23 	mov    BYTE PTR [rbp-0xb0],0x23
  4882fb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4882fe:	48 63 d0             	movsxd rdx,eax
  488301:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  488308:	48 8d 58 01          	lea    rbx,[rax+0x1]
  48830c:	48 8b 05 6d 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad366d]        # 1f5b980
  488313:	48 89 d1             	mov    rcx,rdx
  488316:	48 89 da             	mov    rdx,rbx
  488319:	be 02 00 00 00       	mov    esi,0x2
  48831e:	48 89 c7             	mov    rdi,rax
  488321:	e8 30 d2 1e 00       	call   675556
  488326:	48 8b 05 53 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3653]        # 1f5b980
  48832d:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  488334:	48 8d 4a 01          	lea    rcx,[rdx+0x1]
  488338:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  48833b:	49 89 c8             	mov    r8,rcx
  48833e:	89 d1                	mov    ecx,edx
  488340:	ba 78 b1 35 01       	mov    edx,0x135b178
  488345:	be 00 00 00 00       	mov    esi,0x0
  48834a:	48 89 c7             	mov    rdi,rax
  48834d:	b8 00 00 00 00       	mov    eax,0x0
  488352:	e8 85 55 1f 00       	call   67d8dc
  488357:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  48835a:	48 63 c8             	movsxd rcx,eax
  48835d:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  488361:	48 8b 05 18 36 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3618]        # 1f5b980
  488368:	be 00 00 00 00       	mov    esi,0x0
  48836d:	48 89 c7             	mov    rdi,rax
  488370:	e8 e1 d1 1e 00       	call   675556
  488375:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488379:	4c 8d 60 31          	lea    r12,[rax+0x31]
  48837d:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  488383:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  48838a:	89 d6                	mov    esi,edx
  48838c:	48 89 c7             	mov    rdi,rax
  48838f:	e8 ea df ff ff       	call   48637e
  488394:	48 89 c2             	mov    rdx,rax
  488397:	48 8d 5d 80          	lea    rbx,[rbp-0x80]
  48839b:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  4883a2:	48 8d 48 01          	lea    rcx,[rax+0x1]
  4883a6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4883a9:	4c 89 24 24          	mov    QWORD PTR [rsp],r12
  4883ad:	49 89 d1             	mov    r9,rdx
  4883b0:	49 89 d8             	mov    r8,rbx
  4883b3:	89 c2                	mov    edx,eax
  4883b5:	be a8 b1 35 01       	mov    esi,0x135b1a8
  4883ba:	bf 06 00 00 00       	mov    edi,0x6
  4883bf:	b8 00 00 00 00       	mov    eax,0x0
  4883c4:	e8 d3 7e ad 00       	call   f6029c
  4883c9:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4883cf:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4883d6:	89 d6                	mov    esi,edx
  4883d8:	48 89 c7             	mov    rdi,rax
  4883db:	e8 9e df ff ff       	call   48637e
  4883e0:	48 89 c1             	mov    rcx,rax
  4883e3:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  4883ea:	ba 10 00 00 00       	mov    edx,0x10
  4883ef:	48 89 ce             	mov    rsi,rcx
  4883f2:	48 89 c7             	mov    rdi,rax
  4883f5:	e8 0e 2c fc ff       	call   44b008
  4883fa:	c6 85 1f ff ff ff 00 	mov    BYTE PTR [rbp-0xe1],0x0
  488401:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  488408:	be e3 b1 35 01       	mov    esi,0x135b1e3
  48840d:	48 89 c7             	mov    rdi,rax
  488410:	e8 f3 2d fc ff       	call   44b208
  488415:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488419:	48 8d 48 31          	lea    rcx,[rax+0x31]
  48841d:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  488424:	48 83 c0 10          	add    rax,0x10
  488428:	ba 10 00 00 00       	mov    edx,0x10
  48842d:	48 89 ce             	mov    rsi,rcx
  488430:	48 89 c7             	mov    rdi,rax
  488433:	e8 d0 2b fc ff       	call   44b008
  488438:	c6 85 2f ff ff ff 00 	mov    BYTE PTR [rbp-0xd1],0x0
  48843f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  488443:	48 8d 48 41          	lea    rcx,[rax+0x41]
  488447:	48 8d 85 10 ff ff ff 	lea    rax,[rbp-0xf0]
  48844e:	48 83 c0 20          	add    rax,0x20
  488452:	ba 20 00 00 00       	mov    edx,0x20
  488457:	48 89 ce             	mov    rsi,rcx
  48845a:	48 89 c7             	mov    rdi,rax
  48845d:	e8 66 3b fc ff       	call   44bfc8
  488462:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  488465:	48 63 c8             	movsxd rcx,eax
  488468:	48 8d 95 10 ff ff ff 	lea    rdx,[rbp-0xf0]
  48846f:	48 8b 05 0a 35 ad 01 	mov    rax,QWORD PTR [rip+0x1ad350a]        # 1f5b980
  488476:	be 35 00 00 00       	mov    esi,0x35
  48847b:	48 89 c7             	mov    rdi,rax
  48847e:	e8 93 e5 1e 00       	call   676a16
  488483:	0f b6 45 ef          	movzx  eax,BYTE PTR [rbp-0x11]
  488487:	83 f0 01             	xor    eax,0x1
  48848a:	84 c0                	test   al,al
  48848c:	74 19                	je     4884a7
  48848e:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  488495:	ba 21 00 00 00       	mov    edx,0x21
  48849a:	48 89 c6             	mov    rsi,rax
  48849d:	bf 80 4f f6 01       	mov    edi,0x1f64f80
  4884a2:	e8 c7 6f ff ff       	call   47f46e
  4884a7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4884aa:	eb 6a                	jmp    488516
  4884ac:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4884b0:	48 8d 50 01          	lea    rdx,[rax+0x1]
  4884b4:	48 8b 05 c5 34 ad 01 	mov    rax,QWORD PTR [rip+0x1ad34c5]        # 1f5b980
  4884bb:	8b 8d 04 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xfc]
  4884c1:	89 ce                	mov    esi,ecx
  4884c3:	48 89 c7             	mov    rdi,rax
  4884c6:	e8 c9 c8 1e 00       	call   674d94
  4884cb:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  4884ce:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  4884d2:	74 3d                	je     488511
  4884d4:	8b 95 04 ff ff ff    	mov    edx,DWORD PTR [rbp-0xfc]
  4884da:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  4884e1:	89 d6                	mov    esi,edx
  4884e3:	48 89 c7             	mov    rdi,rax
  4884e6:	e8 31 39 01 00       	call   49be1c
  4884eb:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  4884f2:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  4884f8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4884fb:	89 c6                	mov    esi,eax
  4884fd:	bf e8 b1 35 01       	mov    edi,0x135b1e8
  488502:	b8 00 00 00 00       	mov    eax,0x0
  488507:	e8 5c 29 fc ff       	call   44ae68
  48850c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  48850f:	eb 05                	jmp    488516
  488511:	b8 00 00 00 00       	mov    eax,0x0
  488516:	48 81 c4 20 01 00 00 	add    rsp,0x120
  48851d:	5b                   	pop    rbx
  48851e:	41 5c                	pop    r12
  488520:	c9                   	leave
  488521:	c3                   	ret
  488522:	55                   	push   rbp
  488523:	48 89 e5             	mov    rbp,rsp
  488526:	53                   	push   rbx
  488527:	48 83 ec 68          	sub    rsp,0x68
  48852b:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  48852f:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  488532:	48 89 55 98          	mov    QWORD PTR [rbp-0x68],rdx
  488536:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  48853a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48853e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  488542:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  488546:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488549:	3c 5d                	cmp    al,0x5d
  48854b:	75 20                	jne    48856d
  48854d:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488550:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  488554:	ba 00 00 00 00       	mov    edx,0x0
  488559:	89 ce                	mov    esi,ecx
  48855b:	48 89 c7             	mov    rdi,rax
  48855e:	e8 33 02 00 00       	call   488796
  488563:	b8 00 00 00 00       	mov    eax,0x0
  488568:	e9 eb 00 00 00       	jmp    488658
  48856d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  488571:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  488574:	3c 5e                	cmp    al,0x5e
  488576:	0f 85 d7 00 00 00    	jne    488653
  48857c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  488580:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  488584:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  488587:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48858b:	89 d6                	mov    esi,edx
  48858d:	48 89 c7             	mov    rdi,rax
  488590:	e8 f3 31 fd ff       	call   45b788
  488595:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  488598:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  48859b:	48 63 c8             	movsxd rcx,eax
  48859e:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  4885a2:	48 8b 05 d7 33 ad 01 	mov    rax,QWORD PTR [rip+0x1ad33d7]        # 1f5b980
  4885a9:	be 02 00 00 00       	mov    esi,0x2
  4885ae:	48 89 c7             	mov    rdi,rax
  4885b1:	e8 a0 cf 1e 00       	call   675556
  4885b6:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4885bd:	48 8b 05 4c d3 ad 01 	mov    rax,QWORD PTR [rip+0x1add34c]        # 1f65910
  4885c4:	48 85 c0             	test   rax,rax
  4885c7:	74 3e                	je     488607
  4885c9:	48 8b 05 40 d3 ad 01 	mov    rax,QWORD PTR [rip+0x1add340]        # 1f65910
  4885d0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4885d3:	48 83 c0 20          	add    rax,0x20
  4885d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4885da:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  4885de:	48 8d 7a 01          	lea    rdi,[rdx+0x1]
  4885e2:	48 8b 1d 27 d3 ad 01 	mov    rbx,QWORD PTR [rip+0x1add327]        # 1f65910
  4885e9:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  4885ed:	48 8d 75 b0          	lea    rsi,[rbp-0x50]
  4885f1:	48 89 d1             	mov    rcx,rdx
  4885f4:	48 89 fa             	mov    rdx,rdi
  4885f7:	48 89 df             	mov    rdi,rbx
  4885fa:	ff d0                	call   rax
  4885fc:	84 c0                	test   al,al
  4885fe:	74 07                	je     488607
  488600:	b8 01 00 00 00       	mov    eax,0x1
  488605:	eb 05                	jmp    48860c
  488607:	b8 00 00 00 00       	mov    eax,0x0
  48860c:	84 c0                	test   al,al
  48860e:	74 07                	je     488617
  488610:	b8 01 00 00 00       	mov    eax,0x1
  488615:	eb 41                	jmp    488658
  488617:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  48861a:	85 c0                	test   eax,eax
  48861c:	75 18                	jne    488636
  48861e:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488621:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  488625:	ba 01 00 00 00       	mov    edx,0x1
  48862a:	89 ce                	mov    esi,ecx
  48862c:	48 89 c7             	mov    rdi,rax
  48862f:	e8 b4 37 01 00       	call   49bde8
  488634:	eb 16                	jmp    48864c
  488636:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  488639:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  48863d:	ba 01 00 00 00       	mov    edx,0x1
  488642:	89 ce                	mov    esi,ecx
  488644:	48 89 c7             	mov    rdi,rax
  488647:	e8 14 00 00 00       	call   488660
  48864c:	b8 00 00 00 00       	mov    eax,0x0
  488651:	eb 05                	jmp    488658
  488653:	b8 00 00 00 00       	mov    eax,0x0
  488658:	48 83 c4 68          	add    rsp,0x68
  48865c:	5b                   	pop    rbx
  48865d:	c9                   	leave
  48865e:	c3                   	ret
  48865f:	90                   	nop
  488660:	55                   	push   rbp
  488661:	48 89 e5             	mov    rbp,rsp
  488664:	53                   	push   rbx
  488665:	48 83 ec 68          	sub    rsp,0x68
  488669:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  48866d:	89 75 94             	mov    DWORD PTR [rbp-0x6c],esi
  488670:	89 55 90             	mov    DWORD PTR [rbp-0x70],edx
  488673:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  488677:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  48867a:	89 d6                	mov    esi,edx
  48867c:	48 89 c7             	mov    rdi,rax
  48867f:	e8 04 31 fd ff       	call   45b788
  488684:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  488687:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  48868a:	48 63 c8             	movsxd rcx,eax
  48868d:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  488691:	48 8b 05 e8 32 ad 01 	mov    rax,QWORD PTR [rip+0x1ad32e8]        # 1f5b980
  488698:	be 02 00 00 00       	mov    esi,0x2
  48869d:	48 89 c7             	mov    rdi,rax
  4886a0:	e8 b1 ce 1e 00       	call   675556
  4886a5:	48 8b 05 64 d2 ad 01 	mov    rax,QWORD PTR [rip+0x1add264]        # 1f65910
  4886ac:	48 85 c0             	test   rax,rax
  4886af:	0f 84 d4 00 00 00    	je     488789
  4886b5:	c6 45 e0 8a          	mov    BYTE PTR [rbp-0x20],0x8a
  4886b9:	48 8b 05 50 d2 ad 01 	mov    rax,QWORD PTR [rip+0x1add250]        # 1f65910
  4886c0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4886c3:	48 83 c0 28          	add    rax,0x28
  4886c7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4886ca:	48 8b 0d 3f d2 ad 01 	mov    rcx,QWORD PTR [rip+0x1add23f]        # 1f65910
  4886d1:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  4886d5:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  4886d9:	48 89 de             	mov    rsi,rbx
  4886dc:	48 89 cf             	mov    rdi,rcx
  4886df:	ff d0                	call   rax
  4886e1:	84 c0                	test   al,al
  4886e3:	0f 84 a0 00 00 00    	je     488789
  4886e9:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  4886ec:	88 45 e1             	mov    BYTE PTR [rbp-0x1f],al
  4886ef:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4886f2:	88 45 e2             	mov    BYTE PTR [rbp-0x1e],al
  4886f5:	bf 00 b9 f5 01       	mov    edi,0x1f5b900
  4886fa:	e8 f7 eb fe ff       	call   4772f6
  4886ff:	89 c1                	mov    ecx,eax
  488701:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488704:	89 d0                	mov    eax,edx
  488706:	c1 e0 03             	shl    eax,0x3
  488709:	01 d0                	add    eax,edx
  48870b:	01 c0                	add    eax,eax
  48870d:	8d 04 01             	lea    eax,[rcx+rax*1]
  488710:	83 e8 5a             	sub    eax,0x5a
  488713:	89 45 e3             	mov    DWORD PTR [rbp-0x1d],eax
  488716:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  48871a:	48 8d 50 08          	lea    rdx,[rax+0x8]
  48871e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  488722:	48 83 c0 07          	add    rax,0x7
  488726:	48 89 d6             	mov    rsi,rdx
  488729:	48 89 c7             	mov    rdi,rax
  48872c:	e8 b7 2c fc ff       	call   44b3e8
  488731:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  488734:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  488738:	89 d6                	mov    esi,edx
  48873a:	48 89 c7             	mov    rdi,rax
  48873d:	e8 fa dc ff ff       	call   48643c
  488742:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  488746:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  488749:	ba 0a 00 00 00       	mov    edx,0xa
  48874e:	48 89 ce             	mov    rsi,rcx
  488751:	89 c7                	mov    edi,eax
  488753:	e8 9c d6 ff ff       	call   485df4
  488758:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  48875b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  48875f:	89 d6                	mov    esi,edx
  488761:	48 89 c7             	mov    rdi,rax
  488764:	e8 d3 dc ff ff       	call   48643c
  488769:	8b 45 e3             	mov    eax,DWORD PTR [rbp-0x1d]
  48876c:	83 c0 5a             	add    eax,0x5a
  48876f:	89 c2                	mov    edx,eax
  488771:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  488775:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  488778:	89 ce                	mov    esi,ecx
  48877a:	48 89 c7             	mov    rdi,rax
  48877d:	e8 66 36 01 00       	call   49bde8
  488782:	b8 01 00 00 00       	mov    eax,0x1
  488787:	eb 05                	jmp    48878e
  488789:	b8 00 00 00 00       	mov    eax,0x0
  48878e:	48 83 c4 68          	add    rsp,0x68
  488792:	5b                   	pop    rbx
  488793:	c9                   	leave
  488794:	c3                   	ret
  488795:	90                   	nop
  488796:	55                   	push   rbp
  488797:	48 89 e5             	mov    rbp,rsp
  48879a:	53                   	push   rbx
  48879b:	48 81 ec 78 04 00 00 	sub    rsp,0x478
  4887a2:	48 89 bd 98 fb ff ff 	mov    QWORD PTR [rbp-0x468],rdi
  4887a9:	89 b5 94 fb ff ff    	mov    DWORD PTR [rbp-0x46c],esi
  4887af:	48 89 95 88 fb ff ff 	mov    QWORD PTR [rbp-0x478],rdx
  4887b6:	83 bd 94 fb ff ff 00 	cmp    DWORD PTR [rbp-0x46c],0x0
  4887bd:	78 3a                	js     4887f9
  4887bf:	48 8b 85 98 fb ff ff 	mov    rax,QWORD PTR [rbp-0x468]
  4887c6:	8b 95 94 fb ff ff    	mov    edx,DWORD PTR [rbp-0x46c]
  4887cc:	89 d6                	mov    esi,edx
  4887ce:	48 89 c7             	mov    rdi,rax
  4887d1:	e8 b2 2f fd ff       	call   45b788
  4887d6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4887d9:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4887dc:	48 63 c8             	movsxd rcx,eax
  4887df:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  4887e3:	48 8b 05 96 31 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3196]        # 1f5b980
  4887ea:	be 02 00 00 00       	mov    esi,0x2
  4887ef:	48 89 c7             	mov    rdi,rax
  4887f2:	e8 5f cd 1e 00       	call   675556
  4887f7:	eb 43                	jmp    48883c
  4887f9:	48 83 bd 88 fb ff ff 	cmp    QWORD PTR [rbp-0x478],0x0
  488800:	00 
  488801:	74 2f                	je     488832
  488803:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  48880a:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  48880d:	84 c0                	test   al,al
  48880f:	74 21                	je     488832
  488811:	48 8b 8d 88 fb ff ff 	mov    rcx,QWORD PTR [rbp-0x478]
  488818:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  48881c:	ba 20 00 00 00       	mov    edx,0x20
  488821:	48 89 ce             	mov    rsi,rcx
  488824:	48 89 c7             	mov    rdi,rax
  488827:	e8 dc 27 fc ff       	call   44b008
  48882c:	c6 45 bf 00          	mov    BYTE PTR [rbp-0x41],0x0
  488830:	eb 0a                	jmp    48883c
  488832:	b8 00 00 00 00       	mov    eax,0x0
  488837:	e9 f5 00 00 00       	jmp    488931
  48883c:	48 8b 05 cd d0 ad 01 	mov    rax,QWORD PTR [rip+0x1add0cd]        # 1f65910
  488843:	48 85 c0             	test   rax,rax
  488846:	0f 84 e0 00 00 00    	je     48892c
  48884c:	48 8b 05 bd d0 ad 01 	mov    rax,QWORD PTR [rip+0x1add0bd]        # 1f65910
  488853:	48 8b 00             	mov    rax,QWORD PTR [rax]
  488856:	48 83 c0 10          	add    rax,0x10
  48885a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48885d:	48 8b 1d ac d0 ad 01 	mov    rbx,QWORD PTR [rip+0x1add0ac]        # 1f65910
  488864:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  488868:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  48886c:	48 8d 75 a0          	lea    rsi,[rbp-0x60]
  488870:	48 89 df             	mov    rdi,rbx
  488873:	ff d0                	call   rax
  488875:	84 c0                	test   al,al
  488877:	0f 84 af 00 00 00    	je     48892c
  48887d:	48 8d 85 a0 fb ff ff 	lea    rax,[rbp-0x460]
  488884:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  488888:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48888c:	c6 00 00             	mov    BYTE PTR [rax],0x0
  48888f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  488893:	c6 40 01 54          	mov    BYTE PTR [rax+0x1],0x54
  488897:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  48889b:	48 83 c0 02          	add    rax,0x2
  48889f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4888a3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888a7:	c6 00 20             	mov    BYTE PTR [rax],0x20
  4888aa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888ae:	c6 40 03 0d          	mov    BYTE PTR [rax+0x3],0xd
  4888b2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888b6:	48 83 c0 0c          	add    rax,0xc
  4888ba:	ba 08 00 00 00       	mov    edx,0x8
  4888bf:	be 11 b2 35 01       	mov    esi,0x135b211
  4888c4:	48 89 c7             	mov    rdi,rax
  4888c7:	e8 fc 36 fc ff       	call   44bfc8
  4888cc:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4888cf:	89 c2                	mov    edx,eax
  4888d1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888d5:	66 89 50 18          	mov    WORD PTR [rax+0x18],dx
  4888d9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4888dd:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4888e1:	48 83 c2 1a          	add    rdx,0x1a
  4888e5:	48 89 c6             	mov    rsi,rax
  4888e8:	48 89 d7             	mov    rdi,rdx
  4888eb:	e8 f8 2a fc ff       	call   44b3e8
  4888f0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888f4:	0f b7 40 18          	movzx  eax,WORD PTR [rax+0x18]
  4888f8:	8d 50 19             	lea    edx,[rax+0x19]
  4888fb:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4888ff:	66 89 50 01          	mov    WORD PTR [rax+0x1],dx
  488903:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  488907:	0f b7 40 01          	movzx  eax,WORD PTR [rax+0x1]
  48890b:	0f b7 c0             	movzx  eax,ax
  48890e:	8d 50 03             	lea    edx,[rax+0x3]
  488911:	48 8d 85 a0 fb ff ff 	lea    rax,[rbp-0x460]
  488918:	48 89 c6             	mov    rsi,rax
  48891b:	bf 20 de f5 01       	mov    edi,0x1f5de20
  488920:	e8 83 cd 00 00       	call   4956a8
  488925:	b8 01 00 00 00       	mov    eax,0x1
  48892a:	eb 05                	jmp    488931
  48892c:	b8 00 00 00 00       	mov    eax,0x0
  488931:	48 81 c4 78 04 00 00 	add    rsp,0x478
  488938:	5b                   	pop    rbx
  488939:	c9                   	leave
  48893a:	c3                   	ret
  48893b:	90                   	nop
  48893c:	55                   	push   rbp
  48893d:	48 89 e5             	mov    rbp,rsp
  488940:	48 83 ec 50          	sub    rsp,0x50
  488944:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  488948:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  48894b:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  48894e:	48 89 4d b8          	mov    QWORD PTR [rbp-0x48],rcx
  488952:	44 89 45 b4          	mov    DWORD PTR [rbp-0x4c],r8d
  488956:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  488959:	48 63 c8             	movsxd rcx,eax
  48895c:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  488960:	48 8b 05 19 30 ad 01 	mov    rax,QWORD PTR [rip+0x1ad3019]        # 1f5b980
  488967:	be 02 00 00 00       	mov    esi,0x2
  48896c:	48 89 c7             	mov    rdi,rax
  48896f:	e8 e2 cb 1e 00       	call   675556
  488974:	0f b6 45 d0          	movzx  eax,BYTE PTR [rbp-0x30]
  488978:	3c 67                	cmp    al,0x67
  48897a:	74 08                	je     488984
  48897c:	0f b6 45 d0          	movzx  eax,BYTE PTR [rbp-0x30]
  488980:	3c 47                	cmp    al,0x47
  488982:	75 61                	jne    4889e5
  488984:	0f b6 45 d1          	movzx  eax,BYTE PTR [rbp-0x2f]
  488988:	3c 6d                	cmp    al,0x6d
  48898a:	74 08                	je     488994
  48898c:	0f b6 45 d1          	movzx  eax,BYTE PTR [rbp-0x2f]
  488990:	3c 4d                	cmp    al,0x4d
  488992:	75 51                	jne    4889e5
  488994:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488997:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  48899b:	89 d6                	mov    esi,edx
  48899d:	48 89 c7             	mov    rdi,rax
  4889a0:	e8 d9 d9 ff ff       	call   48637e
  4889a5:	48 89 c7             	mov    rdi,rax
  4889a8:	e8 57 5d fd ff       	call   45e704
  4889ad:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4889b0:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4889b7:	eb 21                	jmp    4889da
  4889b9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4889bc:	48 98                	cdqe
  4889be:	48 c1 e0 02          	shl    rax,0x2
  4889c2:	48 05 c0 f0 e8 01    	add    rax,0x1e8f0c0
  4889c8:	8b 00                	mov    eax,DWORD PTR [rax]
  4889ca:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4889cd:	75 07                	jne    4889d6
  4889cf:	b8 01 00 00 00       	mov    eax,0x1
  4889d4:	eb 14                	jmp    4889ea
  4889d6:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  4889da:	83 7d fc 0a          	cmp    DWORD PTR [rbp-0x4],0xa
  4889de:	0f 9e c0             	setle  al
  4889e1:	84 c0                	test   al,al
  4889e3:	75 d4                	jne    4889b9
  4889e5:	b8 00 00 00 00       	mov    eax,0x0
  4889ea:	c9                   	leave
  4889eb:	c3                   	ret
