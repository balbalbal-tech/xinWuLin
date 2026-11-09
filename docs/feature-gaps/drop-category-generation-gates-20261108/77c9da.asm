  77c9da:	55                   	push   rbp
  77c9db:	48 89 e5             	mov    rbp,rsp
  77c9de:	41 54                	push   r12
  77c9e0:	53                   	push   rbx
  77c9e1:	48 81 ec 60 01 00 00 	sub    rsp,0x160
  77c9e8:	48 89 bd b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdi
  77c9ef:	89 b5 b4 fe ff ff    	mov    DWORD PTR [rbp-0x14c],esi
  77c9f5:	48 89 95 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rdx
  77c9fc:	48 83 bd a8 fe ff ff 	cmp    QWORD PTR [rbp-0x158],0x0
  77ca03:	00
  77ca04:	74 42                	je     77ca48
  77ca06:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca0d:	48 89 c7             	mov    rdi,rax
  77ca10:	e8 3b 05 fd ff       	call   74cf50
  77ca15:	85 c0                	test   eax,eax
  77ca17:	75 2f                	jne    77ca48
  77ca19:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca20:	48 89 c7             	mov    rdi,rax
  77ca23:	e8 5e 05 fd ff       	call   74cf86
  77ca28:	83 f8 6b             	cmp    eax,0x6b
  77ca2b:	74 14                	je     77ca41
  77ca2d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca34:	48 89 c7             	mov    rdi,rax
  77ca37:	e8 4a 05 fd ff       	call   74cf86
  77ca3c:	83 f8 70             	cmp    eax,0x70
  77ca3f:	75 07                	jne    77ca48
  77ca41:	b8 01 00 00 00       	mov    eax,0x1
  77ca46:	eb 05                	jmp    77ca4d
  77ca48:	b8 00 00 00 00       	mov    eax,0x0
  77ca4d:	84 c0                	test   al,al
  77ca4f:	0f 84 62 05 00 00    	je     77cfb7
  77ca55:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca5c:	48 89 c7             	mov    rdi,rax
  77ca5f:	e8 5a 05 fd ff       	call   74cfbe
  77ca64:	41 89 c4             	mov    r12d,eax
  77ca67:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca6e:	48 89 c7             	mov    rdi,rax
  77ca71:	e8 10 05 fd ff       	call   74cf86
  77ca76:	89 c3                	mov    ebx,eax
  77ca78:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ca7f:	48 89 c7             	mov    rdi,rax
  77ca82:	e8 c9 04 fd ff       	call   74cf50
  77ca87:	44 89 e1             	mov    ecx,r12d
  77ca8a:	89 da                	mov    edx,ebx
  77ca8c:	89 c6                	mov    esi,eax
  77ca8e:	48 8b 05 cb 0b 71 01 	mov    rax,QWORD PTR [rip+0x1710bcb]        # 1e8d660
  77ca95:	48 89 c7             	mov    rdi,rax
  77ca98:	e8 25 fb 00 00       	call   78c5c2
  77ca9d:	48 8d 95 c0 fe ff ff 	lea    rdx,[rbp-0x140]
  77caa4:	b9 22 00 00 00       	mov    ecx,0x22
  77caa9:	48 89 d7             	mov    rdi,rdx
  77caac:	48 89 c6             	mov    rsi,rax
  77caaf:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  77cab2:	48 89 f0             	mov    rax,rsi
  77cab5:	48 89 fa             	mov    rdx,rdi
  77cab8:	8b 08                	mov    ecx,DWORD PTR [rax]
  77caba:	89 0a                	mov    DWORD PTR [rdx],ecx
  77cabc:	48 83 c2 04          	add    rdx,0x4
  77cac0:	48 83 c0 04          	add    rax,0x4
  77cac4:	e8 7a 5e 7e 00       	call   f62943
  77cac9:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  77cacc:	8b 85 b4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x14c]
  77cad2:	89 c7                	mov    edi,eax
  77cad4:	e8 db 5d 7e 00       	call   f628b4
  77cad9:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cae0:	48 89 c7             	mov    rdi,rax
  77cae3:	e8 9e 04 fd ff       	call   74cf86
  77cae8:	83 f8 6b             	cmp    eax,0x6b
  77caeb:	0f 94 c0             	sete   al
  77caee:	84 c0                	test   al,al
  77caf0:	0f 84 f8 03 00 00    	je     77ceee
  77caf6:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77cafc:	25 ff ff 00 00       	and    eax,0xffff
  77cb01:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cb04:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  77cb0a:	c1 f8 10             	sar    eax,0x10
  77cb0d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cb10:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb13:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cb16:	7e 06                	jle    77cb1e
  77cb18:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb1b:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cb1e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb21:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cb24:	89 d1                	mov    ecx,edx
  77cb26:	29 c1                	sub    ecx,eax
  77cb28:	89 c8                	mov    eax,ecx
  77cb2a:	89 c7                	mov    edi,eax
  77cb2c:	e8 95 5d 7e 00       	call   f628c6
  77cb31:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cb34:	01 d0                	add    eax,edx
  77cb36:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cb3c:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cb41:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cb47:	f7 e2                	mul    edx
  77cb49:	89 d0                	mov    eax,edx
  77cb4b:	c1 e8 03             	shr    eax,0x3
  77cb4e:	89 c2                	mov    edx,eax
  77cb50:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cb57:	88 90 54 05 00 00    	mov    BYTE PTR [rax+0x554],dl
  77cb5d:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77cb63:	25 ff ff 00 00       	and    eax,0xffff
  77cb68:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cb6b:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  77cb71:	c1 f8 10             	sar    eax,0x10
  77cb74:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cb77:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb7a:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cb7d:	7e 06                	jle    77cb85
  77cb7f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb82:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cb85:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cb88:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cb8b:	89 d1                	mov    ecx,edx
  77cb8d:	29 c1                	sub    ecx,eax
  77cb8f:	89 c8                	mov    eax,ecx
  77cb91:	89 c7                	mov    edi,eax
  77cb93:	e8 2e 5d 7e 00       	call   f628c6
  77cb98:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cb9b:	01 d0                	add    eax,edx
  77cb9d:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cba3:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cba8:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cbae:	f7 e2                	mul    edx
  77cbb0:	89 d0                	mov    eax,edx
  77cbb2:	c1 e8 03             	shr    eax,0x3
  77cbb5:	89 c2                	mov    edx,eax
  77cbb7:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cbbe:	88 90 5a 05 00 00    	mov    BYTE PTR [rax+0x55a],dl
  77cbc4:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  77cbc7:	25 ff ff 00 00       	and    eax,0xffff
  77cbcc:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cbcf:	8b 45 80             	mov    eax,DWORD PTR [rbp-0x80]
  77cbd2:	c1 f8 10             	sar    eax,0x10
  77cbd5:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cbd8:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cbdb:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cbde:	7e 06                	jle    77cbe6
  77cbe0:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cbe3:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cbe6:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cbe9:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cbec:	89 d1                	mov    ecx,edx
  77cbee:	29 c1                	sub    ecx,eax
  77cbf0:	89 c8                	mov    eax,ecx
  77cbf2:	89 c7                	mov    edi,eax
  77cbf4:	e8 cd 5c 7e 00       	call   f628c6
  77cbf9:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cbfc:	01 d0                	add    eax,edx
  77cbfe:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cc04:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cc09:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cc0f:	f7 e2                	mul    edx
  77cc11:	89 d0                	mov    eax,edx
  77cc13:	c1 e8 03             	shr    eax,0x3
  77cc16:	89 c2                	mov    edx,eax
  77cc18:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cc1f:	88 90 55 05 00 00    	mov    BYTE PTR [rax+0x555],dl
  77cc25:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77cc28:	25 ff ff 00 00       	and    eax,0xffff
  77cc2d:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cc30:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  77cc33:	c1 f8 10             	sar    eax,0x10
  77cc36:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cc39:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cc3c:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cc3f:	7e 06                	jle    77cc47
  77cc41:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cc44:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cc47:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cc4a:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cc4d:	89 d1                	mov    ecx,edx
  77cc4f:	29 c1                	sub    ecx,eax
  77cc51:	89 c8                	mov    eax,ecx
  77cc53:	89 c7                	mov    edi,eax
  77cc55:	e8 6c 5c 7e 00       	call   f628c6
  77cc5a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cc5d:	01 d0                	add    eax,edx
  77cc5f:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cc65:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cc6a:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cc70:	f7 e2                	mul    edx
  77cc72:	89 d0                	mov    eax,edx
  77cc74:	c1 e8 03             	shr    eax,0x3
  77cc77:	89 c2                	mov    edx,eax
  77cc79:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cc80:	88 90 5b 05 00 00    	mov    BYTE PTR [rax+0x55b],dl
  77cc86:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  77cc89:	25 ff ff 00 00       	and    eax,0xffff
  77cc8e:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cc91:	8b 45 88             	mov    eax,DWORD PTR [rbp-0x78]
  77cc94:	c1 f8 10             	sar    eax,0x10
  77cc97:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cc9a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cc9d:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cca0:	7e 06                	jle    77cca8
  77cca2:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cca5:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cca8:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ccab:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77ccae:	89 d1                	mov    ecx,edx
  77ccb0:	29 c1                	sub    ecx,eax
  77ccb2:	89 c8                	mov    eax,ecx
  77ccb4:	89 c7                	mov    edi,eax
  77ccb6:	e8 0b 5c 7e 00       	call   f628c6
  77ccbb:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77ccbe:	01 d0                	add    eax,edx
  77ccc0:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77ccc6:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cccb:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77ccd1:	f7 e2                	mul    edx
  77ccd3:	89 d0                	mov    eax,edx
  77ccd5:	c1 e8 03             	shr    eax,0x3
  77ccd8:	89 c2                	mov    edx,eax
  77ccda:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cce1:	88 90 56 05 00 00    	mov    BYTE PTR [rax+0x556],dl
  77cce7:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  77ccea:	25 ff ff 00 00       	and    eax,0xffff
  77ccef:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77ccf2:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  77ccf5:	c1 f8 10             	sar    eax,0x10
  77ccf8:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77ccfb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ccfe:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cd01:	7e 06                	jle    77cd09
  77cd03:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cd06:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cd09:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cd0c:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cd0f:	89 d1                	mov    ecx,edx
  77cd11:	29 c1                	sub    ecx,eax
  77cd13:	89 c8                	mov    eax,ecx
  77cd15:	89 c7                	mov    edi,eax
  77cd17:	e8 aa 5b 7e 00       	call   f628c6
  77cd1c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cd1f:	01 d0                	add    eax,edx
  77cd21:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cd27:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cd2c:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cd32:	f7 e2                	mul    edx
  77cd34:	89 d0                	mov    eax,edx
  77cd36:	c1 e8 03             	shr    eax,0x3
  77cd39:	89 c2                	mov    edx,eax
  77cd3b:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cd42:	88 90 5c 05 00 00    	mov    BYTE PTR [rax+0x55c],dl
  77cd48:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77cd4b:	25 ff ff 00 00       	and    eax,0xffff
  77cd50:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cd53:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  77cd56:	c1 f8 10             	sar    eax,0x10
  77cd59:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cd5c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cd5f:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cd62:	7e 06                	jle    77cd6a
  77cd64:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cd67:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cd6a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cd6d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cd70:	89 d1                	mov    ecx,edx
  77cd72:	29 c1                	sub    ecx,eax
  77cd74:	89 c8                	mov    eax,ecx
  77cd76:	89 c7                	mov    edi,eax
  77cd78:	e8 49 5b 7e 00       	call   f628c6
  77cd7d:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cd80:	01 d0                	add    eax,edx
  77cd82:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cd88:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cd8d:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cd93:	f7 e2                	mul    edx
  77cd95:	89 d0                	mov    eax,edx
  77cd97:	c1 e8 03             	shr    eax,0x3
  77cd9a:	89 c2                	mov    edx,eax
  77cd9c:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cda3:	88 90 57 05 00 00    	mov    BYTE PTR [rax+0x557],dl
  77cda9:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77cdac:	25 ff ff 00 00       	and    eax,0xffff
  77cdb1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cdb4:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  77cdb7:	c1 f8 10             	sar    eax,0x10
  77cdba:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cdbd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cdc0:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cdc3:	7e 06                	jle    77cdcb
  77cdc5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cdc8:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cdcb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cdce:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cdd1:	89 d1                	mov    ecx,edx
  77cdd3:	29 c1                	sub    ecx,eax
  77cdd5:	89 c8                	mov    eax,ecx
  77cdd7:	89 c7                	mov    edi,eax
  77cdd9:	e8 e8 5a 7e 00       	call   f628c6
  77cdde:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cde1:	01 d0                	add    eax,edx
  77cde3:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cde9:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cdee:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cdf4:	f7 e2                	mul    edx
  77cdf6:	89 d0                	mov    eax,edx
  77cdf8:	c1 e8 03             	shr    eax,0x3
  77cdfb:	89 c2                	mov    edx,eax
  77cdfd:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ce04:	88 90 5d 05 00 00    	mov    BYTE PTR [rax+0x55d],dl
  77ce0a:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77ce0d:	25 ff ff 00 00       	and    eax,0xffff
  77ce12:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77ce15:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  77ce18:	c1 f8 10             	sar    eax,0x10
  77ce1b:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77ce1e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ce21:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77ce24:	7e 06                	jle    77ce2c
  77ce26:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ce29:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77ce2c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ce2f:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77ce32:	89 d1                	mov    ecx,edx
  77ce34:	29 c1                	sub    ecx,eax
  77ce36:	89 c8                	mov    eax,ecx
  77ce38:	89 c7                	mov    edi,eax
  77ce3a:	e8 87 5a 7e 00       	call   f628c6
  77ce3f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77ce42:	01 d0                	add    eax,edx
  77ce44:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77ce4a:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77ce4f:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77ce55:	f7 e2                	mul    edx
  77ce57:	89 d0                	mov    eax,edx
  77ce59:	c1 e8 03             	shr    eax,0x3
  77ce5c:	89 c2                	mov    edx,eax
  77ce5e:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ce65:	88 90 58 05 00 00    	mov    BYTE PTR [rax+0x558],dl
  77ce6b:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ce72:	0f b6 80 58 05 00 00 	movzx  eax,BYTE PTR [rax+0x558]
  77ce79:	3c 04                	cmp    al,0x4
  77ce7b:	76 0e                	jbe    77ce8b
  77ce7d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77ce84:	c6 80 58 05 00 00 04 	mov    BYTE PTR [rax+0x558],0x4
  77ce8b:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  77ce8e:	25 ff ff 00 00       	and    eax,0xffff
  77ce93:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77ce96:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  77ce99:	c1 f8 10             	sar    eax,0x10
  77ce9c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77ce9f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cea2:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cea5:	7e 06                	jle    77cead
  77cea7:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ceaa:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cead:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77ceb0:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77ceb3:	89 d1                	mov    ecx,edx
  77ceb5:	29 c1                	sub    ecx,eax
  77ceb7:	89 c8                	mov    eax,ecx
  77ceb9:	89 c7                	mov    edi,eax
  77cebb:	e8 06 5a 7e 00       	call   f628c6
  77cec0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cec3:	01 d0                	add    eax,edx
  77cec5:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cecb:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77ced0:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77ced6:	f7 e2                	mul    edx
  77ced8:	89 d0                	mov    eax,edx
  77ceda:	c1 e8 03             	shr    eax,0x3
  77cedd:	89 c2                	mov    edx,eax
  77cedf:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cee6:	88 90 5e 05 00 00    	mov    BYTE PTR [rax+0x55e],dl
  77ceec:	eb 40                	jmp    77cf2e
  77ceee:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  77cef5:	eb 2c                	jmp    77cf23
  77cef7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77cefa:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  77cf01:	48 98                	cdqe
  77cf03:	c6 84 02 54 05 00 00 	mov    BYTE PTR [rdx+rax*1+0x554],0x0
  77cf0a:	00
  77cf0b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77cf0e:	48 8b 95 a8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x158]
  77cf15:	48 98                	cdqe
  77cf17:	c6 84 02 5a 05 00 00 	mov    BYTE PTR [rdx+rax*1+0x55a],0x0
  77cf1e:	00
  77cf1f:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  77cf23:	83 7d ec 04          	cmp    DWORD PTR [rbp-0x14],0x4
  77cf27:	0f 9e c0             	setle  al
  77cf2a:	84 c0                	test   al,al
  77cf2c:	75 c9                	jne    77cef7
  77cf2e:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  77cf31:	c1 f8 10             	sar    eax,0x10
  77cf34:	85 c0                	test   eax,eax
  77cf36:	75 14                	jne    77cf4c
  77cf38:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  77cf3b:	89 c2                	mov    edx,eax
  77cf3d:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cf44:	88 90 5f 05 00 00    	mov    BYTE PTR [rax+0x55f],dl
  77cf4a:	eb 61                	jmp    77cfad
  77cf4c:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  77cf4f:	25 ff ff 00 00       	and    eax,0xffff
  77cf54:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  77cf57:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  77cf5a:	c1 f8 10             	sar    eax,0x10
  77cf5d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cf60:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cf63:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  77cf66:	7e 06                	jle    77cf6e
  77cf68:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cf6b:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77cf6e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  77cf71:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77cf74:	89 d1                	mov    ecx,edx
  77cf76:	29 c1                	sub    ecx,eax
  77cf78:	89 c8                	mov    eax,ecx
  77cf7a:	89 c7                	mov    edi,eax
  77cf7c:	e8 45 59 7e 00       	call   f628c6
  77cf81:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  77cf84:	01 d0                	add    eax,edx
  77cf86:	89 85 9c fe ff ff    	mov    DWORD PTR [rbp-0x164],eax
  77cf8c:	ba cd cc cc cc       	mov    edx,0xcccccccd
  77cf91:	8b 85 9c fe ff ff    	mov    eax,DWORD PTR [rbp-0x164]
  77cf97:	f7 e2                	mul    edx
  77cf99:	89 d0                	mov    eax,edx
  77cf9b:	c1 e8 03             	shr    eax,0x3
  77cf9e:	89 c2                	mov    edx,eax
  77cfa0:	48 8b 85 a8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x158]
  77cfa7:	88 90 5f 05 00 00    	mov    BYTE PTR [rax+0x55f],dl
  77cfad:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  77cfb0:	89 c7                	mov    edi,eax
  77cfb2:	e8 fd 58 7e 00       	call   f628b4
  77cfb7:	48 81 c4 60 01 00 00 	add    rsp,0x160
  77cfbe:	5b                   	pop    rbx
  77cfbf:	41 5c                	pop    r12
  77cfc1:	c9                   	leave
  77cfc2:	c3                   	ret
