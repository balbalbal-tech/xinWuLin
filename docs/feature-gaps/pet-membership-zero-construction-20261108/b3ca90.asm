  b3ca90:	55                   	push   rbp
  b3ca91:	48 89 e5             	mov    rbp,rsp
  b3ca94:	41 54                	push   r12
  b3ca96:	53                   	push   rbx
  b3ca97:	48 81 ec b0 00 00 00 	sub    rsp,0xb0
  b3ca9e:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  b3caa5:	48 89 b5 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rsi
  b3caac:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  b3cab3:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  b3caba:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cac1:	48 89 c7             	mov    rdi,rax
  b3cac4:	e8 f1 93 ff ff       	call   b35eba
  b3cac9:	48 39 c3             	cmp    rbx,rax
  b3cacc:	0f 94 c0             	sete   al
  b3cacf:	84 c0                	test   al,al
  b3cad1:	0f 84 ee 00 00 00    	je     b3cbc5
  b3cad7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cade:	48 89 c7             	mov    rdi,rax
  b3cae1:	e8 f4 92 ff ff       	call   b35dda
  b3cae6:	48 85 c0             	test   rax,rax
  b3cae9:	74 56                	je     b3cb41
  b3caeb:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3caf2:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  b3caf6:	48 89 d6             	mov    rsi,rdx
  b3caf9:	48 89 c7             	mov    rdi,rax
  b3cafc:	e8 4d 97 ff ff       	call   b3624e
  b3cb01:	48 89 c3             	mov    rbx,rax
  b3cb04:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cb0b:	48 89 c7             	mov    rdi,rax
  b3cb0e:	e8 db 97 ff ff       	call   b362ee
  b3cb13:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b3cb16:	48 89 c7             	mov    rdi,rax
  b3cb19:	e8 32 04 00 00       	call   b3cf50
  b3cb1e:	48 89 c1             	mov    rcx,rax
  b3cb21:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cb28:	48 89 da             	mov    rdx,rbx
  b3cb2b:	48 89 ce             	mov    rsi,rcx
  b3cb2e:	48 89 c7             	mov    rdi,rax
  b3cb31:	e8 72 08 92 ff       	call   45d3a8
  b3cb36:	84 c0                	test   al,al
  b3cb38:	74 07                	je     b3cb41
  b3cb3a:	b8 01 00 00 00       	mov    eax,0x1
  b3cb3f:	eb 05                	jmp    b3cb46
  b3cb41:	b8 00 00 00 00       	mov    eax,0x0
  b3cb46:	84 c0                	test   al,al
  b3cb48:	74 32                	je     b3cb7c
  b3cb4a:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cb51:	48 89 c7             	mov    rdi,rax
  b3cb54:	e8 95 97 ff ff       	call   b362ee
  b3cb59:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  b3cb5c:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3cb63:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cb6a:	be 00 00 00 00       	mov    esi,0x0
  b3cb6f:	48 89 c7             	mov    rdi,rax
  b3cb72:	e8 61 04 00 00       	call   b3cfd8
  b3cb77:	e9 c8 03 00 00       	jmp    b3cf44
  b3cb7c:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cb83:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cb8a:	48 89 d6             	mov    rsi,rdx
  b3cb8d:	48 89 c7             	mov    rdi,rax
  b3cb90:	e8 27 05 00 00       	call   b3d0bc
  b3cb95:	48 89 c1             	mov    rcx,rax
  b3cb98:	89 d0                	mov    eax,edx
  b3cb9a:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  b3cba1:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  b3cba7:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  b3cbae:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  b3cbb2:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  b3cbb9:	88 45 98             	mov    BYTE PTR [rbp-0x68],al
  b3cbbc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  b3cbc0:	e9 7f 03 00 00       	jmp    b3cf44
  b3cbc5:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3cbcc:	48 89 c7             	mov    rdi,rax
  b3cbcf:	e8 7c 03 00 00       	call   b3cf50
  b3cbd4:	48 89 c3             	mov    rbx,rax
  b3cbd7:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cbde:	48 8d 45 ae          	lea    rax,[rbp-0x52]
  b3cbe2:	48 89 d6             	mov    rsi,rdx
  b3cbe5:	48 89 c7             	mov    rdi,rax
  b3cbe8:	e8 61 96 ff ff       	call   b3624e
  b3cbed:	48 89 c1             	mov    rcx,rax
  b3cbf0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cbf7:	48 89 da             	mov    rdx,rbx
  b3cbfa:	48 89 ce             	mov    rsi,rcx
  b3cbfd:	48 89 c7             	mov    rdi,rax
  b3cc00:	e8 a3 07 92 ff       	call   45d3a8
  b3cc05:	84 c0                	test   al,al
  b3cc07:	0f 84 71 01 00 00    	je     b3cd7e
  b3cc0d:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3cc14:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  b3cc18:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  b3cc1f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cc26:	48 89 c7             	mov    rdi,rax
  b3cc29:	e8 9c 96 ff ff       	call   b362ca
  b3cc2e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b3cc31:	48 39 c3             	cmp    rbx,rax
  b3cc34:	0f 94 c0             	sete   al
  b3cc37:	84 c0                	test   al,al
  b3cc39:	74 48                	je     b3cc83
  b3cc3b:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cc42:	48 89 c7             	mov    rdi,rax
  b3cc45:	e8 80 96 ff ff       	call   b362ca
  b3cc4a:	4c 8b 20             	mov    r12,QWORD PTR [rax]
  b3cc4d:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cc54:	48 89 c7             	mov    rdi,rax
  b3cc57:	e8 6e 96 ff ff       	call   b362ca
  b3cc5c:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  b3cc5f:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cc66:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cc6d:	48 89 d1             	mov    rcx,rdx
  b3cc70:	4c 89 e2             	mov    rdx,r12
  b3cc73:	48 89 de             	mov    rsi,rbx
  b3cc76:	48 89 c7             	mov    rdi,rax
  b3cc79:	e8 5a 03 00 00       	call   b3cfd8
  b3cc7e:	e9 c1 02 00 00       	jmp    b3cf44
  b3cc83:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cc8a:	48 8d 45 af          	lea    rax,[rbp-0x51]
  b3cc8e:	48 89 d6             	mov    rsi,rdx
  b3cc91:	48 89 c7             	mov    rdi,rax
  b3cc94:	e8 b5 95 ff ff       	call   b3624e
  b3cc99:	48 89 c3             	mov    rbx,rax
  b3cc9c:	48 8d 45 80          	lea    rax,[rbp-0x80]
  b3cca0:	48 89 c7             	mov    rdi,rax
  b3cca3:	e8 86 06 00 00       	call   b3d32e
  b3cca8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b3ccab:	48 89 c7             	mov    rdi,rax
  b3ccae:	e8 9d 02 00 00       	call   b3cf50
  b3ccb3:	48 89 c1             	mov    rcx,rax
  b3ccb6:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ccbd:	48 89 da             	mov    rdx,rbx
  b3ccc0:	48 89 ce             	mov    rsi,rcx
  b3ccc3:	48 89 c7             	mov    rdi,rax
  b3ccc6:	e8 dd 06 92 ff       	call   45d3a8
  b3cccb:	84 c0                	test   al,al
  b3cccd:	74 66                	je     b3cd35
  b3cccf:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  b3ccd3:	48 89 c7             	mov    rdi,rax
  b3ccd6:	e8 7b 06 00 00       	call   b3d356
  b3ccdb:	48 85 c0             	test   rax,rax
  b3ccde:	0f 94 c0             	sete   al
  b3cce1:	84 c0                	test   al,al
  b3cce3:	74 24                	je     b3cd09
  b3cce5:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  b3cce9:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3ccf0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ccf7:	be 00 00 00 00       	mov    esi,0x0
  b3ccfc:	48 89 c7             	mov    rdi,rax
  b3ccff:	e8 d4 02 00 00       	call   b3cfd8
  b3cd04:	e9 3b 02 00 00       	jmp    b3cf44
  b3cd09:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  b3cd10:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  b3cd17:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3cd1e:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cd25:	48 89 de             	mov    rsi,rbx
  b3cd28:	48 89 c7             	mov    rdi,rax
  b3cd2b:	e8 a8 02 00 00       	call   b3cfd8
  b3cd30:	e9 0f 02 00 00       	jmp    b3cf44
  b3cd35:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cd3c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cd43:	48 89 d6             	mov    rsi,rdx
  b3cd46:	48 89 c7             	mov    rdi,rax
  b3cd49:	e8 6e 03 00 00       	call   b3d0bc
  b3cd4e:	48 89 c1             	mov    rcx,rax
  b3cd51:	89 d0                	mov    eax,edx
  b3cd53:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  b3cd5a:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  b3cd60:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  b3cd67:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  b3cd6b:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  b3cd72:	88 45 b8             	mov    BYTE PTR [rbp-0x48],al
  b3cd75:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  b3cd79:	e9 c6 01 00 00       	jmp    b3cf44
  b3cd7e:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cd85:	48 8d 45 ce          	lea    rax,[rbp-0x32]
  b3cd89:	48 89 d6             	mov    rsi,rdx
  b3cd8c:	48 89 c7             	mov    rdi,rax
  b3cd8f:	e8 ba 94 ff ff       	call   b3624e
  b3cd94:	48 89 c3             	mov    rbx,rax
  b3cd97:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3cd9e:	48 89 c7             	mov    rdi,rax
  b3cda1:	e8 aa 01 00 00       	call   b3cf50
  b3cda6:	48 89 c1             	mov    rcx,rax
  b3cda9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cdb0:	48 89 da             	mov    rdx,rbx
  b3cdb3:	48 89 ce             	mov    rsi,rcx
  b3cdb6:	48 89 c7             	mov    rdi,rax
  b3cdb9:	e8 ea 05 92 ff       	call   45d3a8
  b3cdbe:	84 c0                	test   al,al
  b3cdc0:	0f 84 61 01 00 00    	je     b3cf27
  b3cdc6:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3cdcd:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  b3cdd4:	48 8b 9d 60 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xa0]
  b3cddb:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cde2:	48 89 c7             	mov    rdi,rax
  b3cde5:	e8 04 95 ff ff       	call   b362ee
  b3cdea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b3cded:	48 39 c3             	cmp    rbx,rax
  b3cdf0:	0f 94 c0             	sete   al
  b3cdf3:	84 c0                	test   al,al
  b3cdf5:	74 32                	je     b3ce29
  b3cdf7:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cdfe:	48 89 c7             	mov    rdi,rax
  b3ce01:	e8 e8 94 ff ff       	call   b362ee
  b3ce06:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  b3ce09:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3ce10:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ce17:	be 00 00 00 00       	mov    esi,0x0
  b3ce1c:	48 89 c7             	mov    rdi,rax
  b3ce1f:	e8 b4 01 00 00       	call   b3cfd8
  b3ce24:	e9 1b 01 00 00       	jmp    b3cf44
  b3ce29:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  b3ce30:	48 89 c7             	mov    rdi,rax
  b3ce33:	e8 30 05 00 00       	call   b3d368
  b3ce38:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b3ce3b:	48 89 c7             	mov    rdi,rax
  b3ce3e:	e8 0d 01 00 00       	call   b3cf50
  b3ce43:	48 89 c3             	mov    rbx,rax
  b3ce46:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3ce4d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  b3ce51:	48 89 d6             	mov    rsi,rdx
  b3ce54:	48 89 c7             	mov    rdi,rax
  b3ce57:	e8 f2 93 ff ff       	call   b3624e
  b3ce5c:	48 89 c1             	mov    rcx,rax
  b3ce5f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ce66:	48 89 da             	mov    rdx,rbx
  b3ce69:	48 89 ce             	mov    rsi,rcx
  b3ce6c:	48 89 c7             	mov    rdi,rax
  b3ce6f:	e8 34 05 92 ff       	call   45d3a8
  b3ce74:	84 c0                	test   al,al
  b3ce76:	74 69                	je     b3cee1
  b3ce78:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3ce7f:	48 89 c7             	mov    rdi,rax
  b3ce82:	e8 cf 04 00 00       	call   b3d356
  b3ce87:	48 85 c0             	test   rax,rax
  b3ce8a:	0f 94 c0             	sete   al
  b3ce8d:	84 c0                	test   al,al
  b3ce8f:	74 27                	je     b3ceb8
  b3ce91:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  b3ce98:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3ce9f:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3cea6:	be 00 00 00 00       	mov    esi,0x0
  b3ceab:	48 89 c7             	mov    rdi,rax
  b3ceae:	e8 25 01 00 00       	call   b3cfd8
  b3ceb3:	e9 8c 00 00 00       	jmp    b3cf44
  b3ceb8:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  b3cebf:	48 8b 9d 70 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x90]
  b3cec6:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  b3cecd:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ced4:	48 89 de             	mov    rsi,rbx
  b3ced7:	48 89 c7             	mov    rdi,rax
  b3ceda:	e8 f9 00 00 00       	call   b3cfd8
  b3cedf:	eb 63                	jmp    b3cf44
  b3cee1:	48 8b 95 58 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa8]
  b3cee8:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  b3ceef:	48 89 d6             	mov    rsi,rdx
  b3cef2:	48 89 c7             	mov    rdi,rax
  b3cef5:	e8 c2 01 00 00       	call   b3d0bc
  b3cefa:	48 89 c1             	mov    rcx,rax
  b3cefd:	89 d0                	mov    eax,edx
  b3ceff:	48 89 8d 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rcx
  b3cf06:	89 85 48 ff ff ff    	mov    DWORD PTR [rbp-0xb8],eax
  b3cf0c:	48 8b 85 40 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc0]
  b3cf13:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  b3cf17:	0f b6 85 48 ff ff ff 	movzx  eax,BYTE PTR [rbp-0xb8]
  b3cf1e:	88 45 d8             	mov    BYTE PTR [rbp-0x28],al
  b3cf21:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  b3cf25:	eb 1d                	jmp    b3cf44
  b3cf27:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  b3cf2e:	48 89 c2             	mov    rdx,rax
  b3cf31:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  b3cf35:	48 89 d6             	mov    rsi,rdx
  b3cf38:	48 89 c7             	mov    rdi,rax
  b3cf3b:	e8 2e 91 ff ff       	call   b3606e
  b3cf40:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b3cf44:	48 81 c4 b0 00 00 00 	add    rsp,0xb0
  b3cf4b:	5b                   	pop    rbx
  b3cf4c:	41 5c                	pop    r12
  b3cf4e:	c9                   	leave
  b3cf4f:	c3                   	ret
