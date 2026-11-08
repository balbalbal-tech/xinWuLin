  60ca9a:	55                   	push   rbp
  60ca9b:	48 89 e5             	mov    rbp,rsp
  60ca9e:	53                   	push   rbx
  60ca9f:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  60caa6:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  60caad:	89 b5 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],esi
  60cab3:	48 89 95 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdx
  60caba:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  60cac1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cac8:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60cacf:	48 89 c7             	mov    rdi,rax
  60cad2:	e8 bd 30 ff ff       	call   5ffb94
  60cad7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60cadb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60cae2:	48 89 c7             	mov    rdi,rax
  60cae5:	e8 be 58 ee ff       	call   4f23a8
  60caea:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60caee:	e9 03 03 00 00       	jmp    60cdf6
  60caf3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60caf7:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cafa:	85 c0                	test   eax,eax
  60cafc:	75 15                	jne    60cb13
  60cafe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb02:	48 89 c7             	mov    rdi,rax
  60cb05:	e8 02 58 ee ff       	call   4f230c
  60cb0a:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cb0e:	e9 e3 02 00 00       	jmp    60cdf6
  60cb13:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb17:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60cb1a:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  60cb20:	39 c2                	cmp    edx,eax
  60cb22:	0f 85 be 02 00 00    	jne    60cde6
  60cb28:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cb2c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cb2f:	89 c6                	mov    esi,eax
  60cb31:	48 8b 05 e8 0d 88 01 	mov    rax,QWORD PTR [rip+0x1880de8]        # 1e8d920
  60cb38:	48 89 c7             	mov    rdi,rax
  60cb3b:	e8 10 a7 fc ff       	call   5d7250
  60cb40:	83 f8 19             	cmp    eax,0x19
  60cb43:	75 0e                	jne    60cb53
  60cb45:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60cb4a:	74 07                	je     60cb53
  60cb4c:	b8 01 00 00 00       	mov    eax,0x1
  60cb51:	eb 05                	jmp    60cb58
  60cb53:	b8 00 00 00 00       	mov    eax,0x0
  60cb58:	84 c0                	test   al,al
  60cb5a:	0f 84 cd 00 00 00    	je     60cc2d
  60cb60:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60cb67:	00 00 00 00
  60cb6b:	48 8d 9d 68 ff ff ff 	lea    rbx,[rbp-0x98]
  60cb72:	b8 00 00 00 00       	mov    eax,0x0
  60cb77:	ba 07 00 00 00       	mov    edx,0x7
  60cb7c:	48 89 df             	mov    rdi,rbx
  60cb7f:	48 89 d1             	mov    rcx,rdx
  60cb82:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  60cb85:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  60cb8c:	00
  60cb8d:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  60cb94:	00
  60cb95:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60cb9c:	00
  60cb9d:	48 c7 45 b8 00 00 00 	mov    QWORD PTR [rbp-0x48],0x0
  60cba4:	00
  60cba5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cba9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cbac:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  60cbb0:	89 c6                	mov    esi,eax
  60cbb2:	48 8b 05 67 0d 88 01 	mov    rax,QWORD PTR [rip+0x1880d67]        # 1e8d920
  60cbb9:	48 89 c7             	mov    rdi,rax
  60cbbc:	e8 8d 9a 00 00       	call   61664e
  60cbc1:	85 c0                	test   eax,eax
  60cbc3:	0f 95 c0             	setne  al
  60cbc6:	84 c0                	test   al,al
  60cbc8:	74 63                	je     60cc2d
  60cbca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cbce:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60cbd1:	48 8b 05 e8 05 88 01 	mov    rax,QWORD PTR [rip+0x18805e8]        # 1e8d1c0
  60cbd8:	48 8d 90 00 39 02 00 	lea    rdx,[rax+0x23900]
  60cbdf:	48 8d 5d a0          	lea    rbx,[rbp-0x60]
  60cbe3:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60cbea:	49 89 d8             	mov    r8,rbx
  60cbed:	be 40 00 00 00       	mov    esi,0x40
  60cbf2:	48 89 c7             	mov    rdi,rax
  60cbf5:	b8 00 00 00 00       	mov    eax,0x0
  60cbfa:	e8 89 e9 e3 ff       	call   44b588
  60cbff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60cc03:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60cc09:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60cc10:	48 89 d1             	mov    rcx,rdx
  60cc13:	ba 3b 00 00 00       	mov    edx,0x3b
  60cc18:	89 c6                	mov    esi,eax
  60cc1a:	48 8b 05 c7 fd 87 01 	mov    rax,QWORD PTR [rip+0x187fdc7]        # 1e8c9e8
  60cc21:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60cc28:	e8 2d 16 04 00       	call   64e25a
  60cc2d:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60cc32:	0f 84 c6 00 00 00    	je     60ccfe
  60cc38:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60cc3f:	e9 8b 00 00 00       	jmp    60cccf
  60cc44:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60cc47:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cc4e:	48 63 d2             	movsxd rdx,edx
  60cc51:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60cc58:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60cc5c:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  60cc62:	39 c2                	cmp    edx,eax
  60cc64:	75 65                	jne    60cccb
  60cc66:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60cc69:	48 98                	cdqe
  60cc6b:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60cc72:	00
  60cc73:	48 8d 05 46 15 d9 00 	lea    rax,[rip+0xd91546]        # 139e1c0
  60cc7a:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60cc7d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60cc81:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60cc88:	41 b9 00 00 00 00    	mov    r9d,0x0
  60cc8e:	41 b8 00 00 00 00    	mov    r8d,0x0
  60cc94:	b9 00 00 00 00       	mov    ecx,0x0
  60cc99:	48 89 c6             	mov    rsi,rax
  60cc9c:	48 8b 05 45 fd 87 01 	mov    rax,QWORD PTR [rip+0x187fd45]        # 1e8c9e8
  60cca3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60ccaa:	e8 b1 f8 03 00       	call   64c560
  60ccaf:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60ccb2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60ccb9:	48 63 d2             	movsxd rdx,edx
  60ccbc:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60ccc3:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60ccca:	00
  60cccb:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60cccf:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  60ccd3:	0f 9e c0             	setle  al
  60ccd6:	84 c0                	test   al,al
  60ccd8:	0f 85 66 ff ff ff    	jne    60cc44
  60ccde:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cce5:	48 8d 90 f8 0a 00 00 	lea    rdx,[rax+0xaf8]
  60ccec:	48 8d 85 54 ff ff ff 	lea    rax,[rbp-0xac]
  60ccf3:	48 89 c6             	mov    rsi,rax
  60ccf6:	48 89 d7             	mov    rdi,rdx
  60ccf9:	e8 30 a2 00 00       	call   616f2e
  60ccfe:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  60cd05:	00
  60cd06:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd0a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cd0d:	89 c2                	mov    edx,eax
  60cd0f:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cd16:	89 d6                	mov    esi,edx
  60cd18:	48 89 c7             	mov    rdi,rax
  60cd1b:	e8 16 1e 00 00       	call   60eb36
  60cd20:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd24:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60cd28:	84 c0                	test   al,al
  60cd2a:	74 6f                	je     60cd9b
  60cd2c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd30:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60cd34:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd38:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60cd3b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd3f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60cd42:	89 c1                	mov    ecx,eax
  60cd44:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd48:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60cd4c:	0f be d0             	movsx  edx,al
  60cd4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd53:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60cd57:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60cd5e:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60cd65:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60cd6c:	00
  60cd6d:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60cd74:	00 00
  60cd76:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60cd7d:	41 89 f1             	mov    r9d,esi
  60cd80:	41 89 c8             	mov    r8d,ecx
  60cd83:	89 d1                	mov    ecx,edx
  60cd85:	48 89 da             	mov    rdx,rbx
  60cd88:	48 89 c6             	mov    rsi,rax
  60cd8b:	48 8b 05 56 fc 87 01 	mov    rax,QWORD PTR [rip+0x187fc56]        # 1e8c9e8
  60cd92:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60cd96:	e8 63 3e 10 00       	call   710bfe
  60cd9b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cd9f:	48 89 c7             	mov    rdi,rax
  60cda2:	e8 65 55 ee ff       	call   4f230c
  60cda7:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60cdab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdaf:	48 89 c7             	mov    rdi,rax
  60cdb2:	e8 8d 55 ee ff       	call   4f2344
  60cdb7:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60cdbc:	74 17                	je     60cdd5
  60cdbe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdc2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60cdc5:	48 83 c0 08          	add    rax,0x8
  60cdc9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60cdcc:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  60cdd0:	48 89 d7             	mov    rdi,rdx
  60cdd3:	ff d0                	call   rax
  60cdd5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  60cdd9:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cddd:	c7 45 cc 01 00 00 00 	mov    DWORD PTR [rbp-0x34],0x1
  60cde4:	eb 10                	jmp    60cdf6
  60cde6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60cdea:	48 89 c7             	mov    rdi,rax
  60cded:	e8 1a 55 ee ff       	call   4f230c
  60cdf2:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  60cdf6:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  60cdfb:	0f 95 c0             	setne  al
  60cdfe:	84 c0                	test   al,al
  60ce00:	0f 85 ed fc ff ff    	jne    60caf3
  60ce06:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  60ce09:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  60ce10:	5b                   	pop    rbx
  60ce11:	c9                   	leave
  60ce12:	c3                   	ret
