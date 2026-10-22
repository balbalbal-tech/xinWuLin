
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5e8e8 <_ZN9KPackListD1Ev@@Base+0x190>:
  f5e8e8:	55                   	push   rbp
  f5e8e9:	48 89 e5             	mov    rbp,rsp
  f5e8ec:	41 55                	push   r13
  f5e8ee:	41 54                	push   r12
  f5e8f0:	53                   	push   rbx
  f5e8f1:	48 81 ec 98 01 00 00 	sub    rsp,0x198
  f5e8f8:	48 89 bd 68 fe ff ff 	mov    QWORD PTR [rbp-0x198],rdi
  f5e8ff:	48 89 b5 60 fe ff ff 	mov    QWORD PTR [rbp-0x1a0],rsi
  f5e906:	48 89 95 58 fe ff ff 	mov    QWORD PTR [rbp-0x1a8],rdx
  f5e90d:	89 8d 54 fe ff ff    	mov    DWORD PTR [rbp-0x1ac],ecx
  f5e913:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5e91a:	48 89 c7             	mov    rdi,rax
  f5e91d:	e8 50 fe ff ff       	call   f5e772 <_ZN9KPackListD1Ev@@Base+0x1a>
  f5e922:	e8 3d 31 02 00       	call   f81a64 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  f5e927:	85 c0                	test   eax,eax
  f5e929:	0f 94 c0             	sete   al
  f5e92c:	84 c0                	test   al,al
  f5e92e:	74 0a                	je     f5e93a <_ZN9KPackListD1Ev@@Base+0x1e2>
  f5e930:	bb 00 00 00 00       	mov    ebx,0x0
  f5e935:	e9 d7 03 00 00       	jmp    f5ed11 <_ZN9KPackListD1Ev@@Base+0x5b9>
  f5e93a:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e93e:	48 89 c7             	mov    rdi,rax
  f5e941:	e8 8c cf 4f ff       	call   45b8d2 <_ZN6KMutexD1Ev@@Base+0x1c6>
  f5e946:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  f5e94d:	ba 00 00 00 00       	mov    edx,0x0
  f5e952:	be 01 00 00 00       	mov    esi,0x1
  f5e957:	48 89 c7             	mov    rdi,rax
  f5e95a:	e8 c9 81 ff ff       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  f5e95f:	48 89 c2             	mov    rdx,rax
  f5e962:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e966:	48 89 d6             	mov    rsi,rdx
  f5e969:	48 89 c7             	mov    rdi,rax
  f5e96c:	e8 91 cf 4f ff       	call   45b902 <_ZN6KMutexD1Ev@@Base+0x1f6>
  f5e971:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e975:	48 89 c7             	mov    rdi,rax
  f5e978:	e8 b5 cf 4f ff       	call   45b932 <_ZN6KMutexD1Ev@@Base+0x226>
  f5e97d:	83 f0 01             	xor    eax,0x1
  f5e980:	84 c0                	test   al,al
  f5e982:	74 25                	je     f5e9a9 <_ZN9KPackListD1Ev@@Base+0x251>
  f5e984:	48 8b 85 60 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1a0]
  f5e98b:	48 89 c6             	mov    rsi,rax
  f5e98e:	48 8d 3d 3b d6 61 00 	lea    rdi,[rip+0x61d63b]        # 157bfd0 <__lzo_copyright@@Base+0x5148d>
  f5e995:	b8 00 00 00 00       	mov    eax,0x0
  f5e99a:	e8 c9 c4 4e ff       	call   44ae68 <printf@plt>
  f5e99f:	bb 00 00 00 00       	mov    ebx,0x0
  f5e9a4:	e9 5c 03 00 00       	jmp    f5ed05 <_ZN9KPackListD1Ev@@Base+0x5ad>
  f5e9a9:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5e9ad:	48 89 c7             	mov    rdi,rax
  f5e9b0:	e8 95 cf 4f ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  f5e9b5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f5e9b8:	48 83 c2 48          	add    rdx,0x48
  f5e9bc:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f5e9bf:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  f5e9c3:	48 8b b5 58 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x1a8]
  f5e9ca:	41 b9 40 00 00 00    	mov    r9d,0x40
  f5e9d0:	49 89 d0             	mov    r8,rdx
  f5e9d3:	48 8d 0d 19 d6 61 00 	lea    rcx,[rip+0x61d619]        # 157bff3 <__lzo_copyright@@Base+0x514b0>
  f5e9da:	48 8d 15 13 d6 61 00 	lea    rdx,[rip+0x61d613]        # 157bff4 <__lzo_copyright@@Base+0x514b1>
  f5e9e1:	48 89 c7             	mov    rdi,rax
  f5e9e4:	ff d3                	call   rbx
  f5e9e6:	85 c0                	test   eax,eax
  f5e9e8:	0f 95 c0             	setne  al
  f5e9eb:	84 c0                	test   al,al
  f5e9ed:	74 18                	je     f5ea07 <_ZN9KPackListD1Ev@@Base+0x2af>
  f5e9ef:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  f5e9f3:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  f5e9fa:	48 89 d6             	mov    rsi,rdx
  f5e9fd:	48 89 c7             	mov    rdi,rax
  f5ea00:	e8 e3 c9 4e ff       	call   44b3e8 <strcpy@plt>
  f5ea05:	eb 0f                	jmp    f5ea16 <_ZN9KPackListD1Ev@@Base+0x2be>
  f5ea07:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  f5ea0e:	48 89 c7             	mov    rdi,rax
  f5ea11:	e8 4b 75 ff ff       	call   f55f61 <_ZN17KStateChessConfigD1Ev@@Base+0x209b>
  f5ea16:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  f5ea1d:	48 89 c7             	mov    rdi,rax
  f5ea20:	e8 b3 c9 4e ff       	call   44b3d8 <strlen@plt>
  f5ea25:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  f5ea28:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f5ea2b:	83 e8 01             	sub    eax,0x1
  f5ea2e:	48 98                	cdqe
  f5ea30:	0f b6 84 05 70 fe ff 	movzx  eax,BYTE PTR [rbp+rax*1-0x190]
  f5ea37:	ff 
  f5ea38:	3c 5c                	cmp    al,0x5c
  f5ea3a:	75 14                	jne    f5ea50 <_ZN9KPackListD1Ev@@Base+0x2f8>
  f5ea3c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f5ea3f:	83 e8 01             	sub    eax,0x1
  f5ea42:	48 98                	cdqe
  f5ea44:	0f b6 84 05 70 fe ff 	movzx  eax,BYTE PTR [rbp+rax*1-0x190]
  f5ea4b:	ff 
  f5ea4c:	3c 2f                	cmp    al,0x2f
  f5ea4e:	74 1e                	je     f5ea6e <_ZN9KPackListD1Ev@@Base+0x316>
  f5ea50:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f5ea53:	48 98                	cdqe
  f5ea55:	c6 84 05 70 fe ff ff 	mov    BYTE PTR [rbp+rax*1-0x190],0x2f
  f5ea5c:	2f 
  f5ea5d:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  f5ea61:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f5ea64:	48 98                	cdqe
  f5ea66:	c6 84 05 70 fe ff ff 	mov    BYTE PTR [rbp+rax*1-0x190],0x0
  f5ea6d:	00 
  f5ea6e:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f5ea75:	e9 50 02 00 00       	jmp    f5ecca <_ZN9KPackListD1Ev@@Base+0x572>
  f5ea7a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  f5ea7d:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5ea81:	48 8d 35 71 d5 61 00 	lea    rsi,[rip+0x61d571]        # 157bff9 <__lzo_copyright@@Base+0x514b6>
  f5ea88:	48 89 c7             	mov    rdi,rax
  f5ea8b:	b8 00 00 00 00       	mov    eax,0x0
  f5ea90:	e8 23 d5 4e ff       	call   44bfb8 <sprintf@plt>
  f5ea95:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5ea99:	48 89 c7             	mov    rdi,rax
  f5ea9c:	e8 a9 ce 4f ff       	call   45b94a <_ZN6KMutexD1Ev@@Base+0x23e>
  f5eaa1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f5eaa4:	48 83 c2 48          	add    rdx,0x48
  f5eaa8:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f5eaab:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  f5eaaf:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f5eab3:	48 8b b5 58 fe ff ff 	mov    rsi,QWORD PTR [rbp-0x1a8]
  f5eaba:	41 b9 40 00 00 00    	mov    r9d,0x40
  f5eac0:	49 89 c8             	mov    r8,rcx
  f5eac3:	48 8d 0d 29 d5 61 00 	lea    rcx,[rip+0x61d529]        # 157bff3 <__lzo_copyright@@Base+0x514b0>
  f5eaca:	48 89 c7             	mov    rdi,rax
  f5eacd:	ff d3                	call   rbx
  f5eacf:	85 c0                	test   eax,eax
  f5ead1:	0f 94 c0             	sete   al
  f5ead4:	84 c0                	test   al,al
  f5ead6:	0f 85 ff 01 00 00    	jne    f5ecdb <_ZN9KPackListD1Ev@@Base+0x583>
  f5eadc:	0f b6 45 80          	movzx  eax,BYTE PTR [rbp-0x80]
  f5eae0:	84 c0                	test   al,al
  f5eae2:	0f 84 f6 01 00 00    	je     f5ecde <_ZN9KPackListD1Ev@@Base+0x586>
  f5eae8:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  f5eaeb:	48 63 d0             	movsxd rdx,eax
  f5eaee:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  f5eaf5:	48 01 d0             	add    rax,rdx
  f5eaf8:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  f5eafc:	48 89 d6             	mov    rsi,rdx
  f5eaff:	48 89 c7             	mov    rdi,rax
  f5eb02:	e8 e1 c8 4e ff       	call   44b3e8 <strcpy@plt>
  f5eb07:	bf 40 00 00 00       	mov    edi,0x40
  f5eb0c:	e8 ef 64 3f 00       	call   1355000 <_Znam@@Base>
  f5eb11:	48 89 c3             	mov    rbx,rax
  f5eb14:	48 89 d8             	mov    rax,rbx
  f5eb17:	48 89 c7             	mov    rdi,rax
  f5eb1a:	e8 0b 30 02 00       	call   f81b2a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x1e6>
  f5eb1f:	eb 19                	jmp    f5eb3a <_ZN9KPackListD1Ev@@Base+0x3e2>
  f5eb21:	41 89 d4             	mov    r12d,edx
  f5eb24:	49 89 c5             	mov    r13,rax
  f5eb27:	48 89 df             	mov    rdi,rbx
  f5eb2a:	e8 91 58 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f5eb2f:	4c 89 e8             	mov    rax,r13
  f5eb32:	49 63 d4             	movsxd rdx,r12d
  f5eb35:	e9 ac 01 00 00       	jmp    f5ece6 <_ZN9KPackListD1Ev@@Base+0x58e>
  f5eb3a:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb41:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5eb47:	48 89 d9             	mov    rcx,rbx
  f5eb4a:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb51:	48 63 d2             	movsxd rdx,edx
  f5eb54:	48 89 0c d0          	mov    QWORD PTR [rax+rdx*8],rcx
  f5eb58:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb5f:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5eb65:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb6c:	48 63 d2             	movsxd rdx,edx
  f5eb6f:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  f5eb73:	48 85 c0             	test   rax,rax
  f5eb76:	0f 84 4a 01 00 00    	je     f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5eb7c:	83 bd 54 fe ff ff 00 	cmp    DWORD PTR [rbp-0x1ac],0x0
  f5eb83:	0f 85 9e 00 00 00    	jne    f5ec27 <_ZN9KPackListD1Ev@@Base+0x4cf>
  f5eb89:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb90:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5eb96:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5eb9d:	8b 88 00 01 00 00    	mov    ecx,DWORD PTR [rax+0x100]
  f5eba3:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ebaa:	48 63 c9             	movsxd rcx,ecx
  f5ebad:	48 8b 04 c8          	mov    rax,QWORD PTR [rax+rcx*8]
  f5ebb1:	48 8d 8d 70 fe ff ff 	lea    rcx,[rbp-0x190]
  f5ebb8:	48 89 ce             	mov    rsi,rcx
  f5ebbb:	48 89 c7             	mov    rdi,rax
  f5ebbe:	e8 01 30 02 00       	call   f81bc4 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x280>
  f5ebc3:	85 c0                	test   eax,eax
  f5ebc5:	0f 95 c0             	setne  al
  f5ebc8:	84 c0                	test   al,al
  f5ebca:	74 22                	je     f5ebee <_ZN9KPackListD1Ev@@Base+0x496>
  f5ebcc:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ebd3:	8b 80 00 01 00 00    	mov    eax,DWORD PTR [rax+0x100]
  f5ebd9:	8d 50 01             	lea    edx,[rax+0x1]
  f5ebdc:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ebe3:	89 90 00 01 00 00    	mov    DWORD PTR [rax+0x100],edx
  f5ebe9:	e9 d8 00 00 00       	jmp    f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ebee:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ebf5:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5ebfb:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec02:	48 63 d2             	movsxd rdx,edx
  f5ec05:	48 8b 1c d0          	mov    rbx,QWORD PTR [rax+rdx*8]
  f5ec09:	48 85 db             	test   rbx,rbx
  f5ec0c:	0f 84 b4 00 00 00    	je     f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ec12:	48 89 df             	mov    rdi,rbx
  f5ec15:	e8 58 2f 02 00       	call   f81b72 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x22e>
  f5ec1a:	48 89 df             	mov    rdi,rbx
  f5ec1d:	e8 9e 57 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f5ec22:	e9 9f 00 00 00       	jmp    f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ec27:	83 bd 54 fe ff ff 01 	cmp    DWORD PTR [rbp-0x1ac],0x1
  f5ec2e:	0f 85 92 00 00 00    	jne    f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ec34:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec3b:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5ec41:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec48:	8b 88 00 01 00 00    	mov    ecx,DWORD PTR [rax+0x100]
  f5ec4e:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec55:	48 63 c9             	movsxd rcx,ecx
  f5ec58:	48 8b 04 c8          	mov    rax,QWORD PTR [rax+rcx*8]
  f5ec5c:	48 8d 8d 70 fe ff ff 	lea    rcx,[rbp-0x190]
  f5ec63:	48 89 ce             	mov    rsi,rcx
  f5ec66:	48 89 c7             	mov    rdi,rax
  f5ec69:	e8 46 31 02 00       	call   f81db4 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x470>
  f5ec6e:	85 c0                	test   eax,eax
  f5ec70:	0f 95 c0             	setne  al
  f5ec73:	84 c0                	test   al,al
  f5ec75:	74 1f                	je     f5ec96 <_ZN9KPackListD1Ev@@Base+0x53e>
  f5ec77:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec7e:	8b 80 00 01 00 00    	mov    eax,DWORD PTR [rax+0x100]
  f5ec84:	8d 50 01             	lea    edx,[rax+0x1]
  f5ec87:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec8e:	89 90 00 01 00 00    	mov    DWORD PTR [rax+0x100],edx
  f5ec94:	eb 30                	jmp    f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ec96:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ec9d:	8b 90 00 01 00 00    	mov    edx,DWORD PTR [rax+0x100]
  f5eca3:	48 8b 85 68 fe ff ff 	mov    rax,QWORD PTR [rbp-0x198]
  f5ecaa:	48 63 d2             	movsxd rdx,edx
  f5ecad:	48 8b 1c d0          	mov    rbx,QWORD PTR [rax+rdx*8]
  f5ecb1:	48 85 db             	test   rbx,rbx
  f5ecb4:	74 10                	je     f5ecc6 <_ZN9KPackListD1Ev@@Base+0x56e>
  f5ecb6:	48 89 df             	mov    rdi,rbx
  f5ecb9:	e8 b4 2e 02 00       	call   f81b72 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x22e>
  f5ecbe:	48 89 df             	mov    rdi,rbx
  f5ecc1:	e8 fa 56 3f 00       	call   13543c0 <_ZdaPv@@Base>
  f5ecc6:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f5ecca:	83 7d dc 1f          	cmp    DWORD PTR [rbp-0x24],0x1f
  f5ecce:	0f 9e c0             	setle  al
  f5ecd1:	84 c0                	test   al,al
  f5ecd3:	0f 85 a1 fd ff ff    	jne    f5ea7a <_ZN9KPackListD1Ev@@Base+0x322>
  f5ecd9:	eb 04                	jmp    f5ecdf <_ZN9KPackListD1Ev@@Base+0x587>
  f5ecdb:	90                   	nop
  f5ecdc:	eb 01                	jmp    f5ecdf <_ZN9KPackListD1Ev@@Base+0x587>
  f5ecde:	90                   	nop
  f5ecdf:	bb 01 00 00 00       	mov    ebx,0x1
  f5ece4:	eb 1f                	jmp    f5ed05 <_ZN9KPackListD1Ev@@Base+0x5ad>
  f5ece6:	89 d3                	mov    ebx,edx
  f5ece8:	49 89 c4             	mov    r12,rax
  f5eceb:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5ecef:	48 89 c7             	mov    rdi,rax
  f5ecf2:	e8 f1 cb 4f ff       	call   45b8e8 <_ZN6KMutexD1Ev@@Base+0x1dc>
  f5ecf7:	4c 89 e0             	mov    rax,r12
  f5ecfa:	48 63 d3             	movsxd rdx,ebx
  f5ecfd:	48 89 c7             	mov    rdi,rax
  f5ed00:	e8 23 cb 4e ff       	call   44b828 <_Unwind_Resume@plt>
  f5ed05:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f5ed09:	48 89 c7             	mov    rdi,rax
  f5ed0c:	e8 d7 cb 4f ff       	call   45b8e8 <_ZN6KMutexD1Ev@@Base+0x1dc>
  f5ed11:	89 d8                	mov    eax,ebx
  f5ed13:	48 81 c4 98 01 00 00 	add    rsp,0x198
  f5ed1a:	5b                   	pop    rbx
  f5ed1b:	41 5c                	pop    r12
  f5ed1d:	41 5d                	pop    r13
  f5ed1f:	c9                   	leave
  f5ed20:	c3                   	ret
  f5ed21:	90                   	nop
  f5ed22:	55                   	push   rbp
  f5ed23:	48 89 e5             	mov    rbp,rsp
