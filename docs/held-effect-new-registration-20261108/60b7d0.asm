Static verified ELF disassembly; nearest-symbol annotations removed.

  60b7d0:	55                   	push   rbp
  60b7d1:	48 89 e5             	mov    rbp,rsp
  60b7d4:	53                   	push   rbx
  60b7d5:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  60b7dc:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  60b7e3:	48 89 b5 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rsi
  60b7ea:	48 89 95 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rdx
  60b7f1:	89 8d 44 ff ff ff    	mov    DWORD PTR [rbp-0xbc],ecx
  60b7f7:	44 89 85 40 ff ff ff 	mov    DWORD PTR [rbp-0xc0],r8d
  60b7fe:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60b805:	00 
  60b806:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b80d:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  60b810:	85 c0                	test   eax,eax
  60b812:	7e 54                	jle    60b868
  60b814:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b81b:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  60b81e:	48 8b 05 a3 2c 88 01 	mov    rax,QWORD PTR [rip+0x1882ca3]        # 1e8e4c8
  60b825:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  60b82c:	89 d6                	mov    esi,edx
  60b82e:	48 89 c7             	mov    rdi,rax
  60b831:	e8 f8 fb ea ff       	call   4bb42e
  60b836:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  60b83a:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  60b83f:	74 27                	je     60b868
  60b841:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b845:	48 89 c7             	mov    rdi,rax
  60b848:	e8 7d e6 ea ff       	call   4b9eca
  60b84d:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60b854:	8b 52 24             	mov    edx,DWORD PTR [rdx+0x24]
  60b857:	39 d0                	cmp    eax,edx
  60b859:	0f 95 c0             	setne  al
  60b85c:	84 c0                	test   al,al
  60b85e:	74 08                	je     60b868
  60b860:	48 c7 45 b0 00 00 00 	mov    QWORD PTR [rbp-0x50],0x0
  60b867:	00 
  60b868:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  60b86f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b876:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b879:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  60b87c:	89 c6                	mov    esi,eax
  60b87e:	48 8b 05 9b 20 88 01 	mov    rax,QWORD PTR [rip+0x188209b]        # 1e8d920
  60b885:	48 89 c7             	mov    rdi,rax
  60b888:	e8 a3 84 0b 00       	call   6c3d30
  60b88d:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  60b890:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  60b894:	7e 6d                	jle    60b903
  60b896:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  60b899:	89 c6                	mov    esi,eax
  60b89b:	48 8b 05 7e 20 88 01 	mov    rax,QWORD PTR [rip+0x188207e]        # 1e8d920
  60b8a2:	48 89 c7             	mov    rdi,rax
  60b8a5:	e8 a6 b9 fc ff       	call   5d7250
  60b8aa:	83 f8 19             	cmp    eax,0x19
  60b8ad:	0f 94 c0             	sete   al
  60b8b0:	84 c0                	test   al,al
  60b8b2:	74 24                	je     60b8d8
  60b8b4:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8bb:	48 8d 90 58 0b 00 00 	lea    rdx,[rax+0xb58]
  60b8c2:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b8c5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8cc:	89 ce                	mov    esi,ecx
  60b8ce:	48 89 c7             	mov    rdi,rax
  60b8d1:	e8 36 0d 00 00       	call   60c60c
  60b8d6:	eb 22                	jmp    60b8fa
  60b8d8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8df:	48 8d 90 98 0a 00 00 	lea    rdx,[rax+0xa98]
  60b8e6:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  60b8e9:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b8f0:	89 ce                	mov    esi,ecx
  60b8f2:	48 89 c7             	mov    rdi,rax
  60b8f5:	e8 12 0d 00 00       	call   60c60c
  60b8fa:	83 45 c0 01          	add    DWORD PTR [rbp-0x40],0x1
  60b8fe:	e9 6c ff ff ff       	jmp    60b86f
  60b903:	90                   	nop
  60b904:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60b90b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60b912:	48 89 c7             	mov    rdi,rax
  60b915:	e8 7a 42 ff ff       	call   5ffb94
  60b91a:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  60b91e:	83 bd 40 ff ff ff 00 	cmp    DWORD PTR [rbp-0xc0],0x0
  60b925:	0f 84 be 0a 00 00    	je     60c3e9
  60b92b:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60b932:	48 89 c7             	mov    rdi,rax
  60b935:	e8 6e 6a ee ff       	call   4f23a8
  60b93a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60b93e:	c6 45 d7 00          	mov    BYTE PTR [rbp-0x29],0x0
  60b942:	e9 11 03 00 00       	jmp    60bc58
  60b947:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b94b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b94e:	85 c0                	test   eax,eax
  60b950:	75 15                	jne    60b967
  60b952:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b956:	48 89 c7             	mov    rdi,rax
  60b959:	e8 ae 69 ee ff       	call   4f230c
  60b95e:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60b962:	e9 f1 02 00 00       	jmp    60bc58
  60b967:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b96b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b96e:	89 c6                	mov    esi,eax
  60b970:	48 8b 05 a9 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881fa9]        # 1e8d920
  60b977:	48 89 c7             	mov    rdi,rax
  60b97a:	e8 8f ba fc ff       	call   5d740e
  60b97f:	85 c0                	test   eax,eax
  60b981:	74 3b                	je     60b9be
  60b983:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b98a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b98d:	89 c6                	mov    esi,eax
  60b98f:	48 8b 05 8a 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f8a]        # 1e8d920
  60b996:	48 89 c7             	mov    rdi,rax
  60b999:	e8 70 ba fc ff       	call   5d740e
  60b99e:	85 c0                	test   eax,eax
  60b9a0:	74 1c                	je     60b9be
  60b9a2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b9a6:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b9a9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b9b0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9b3:	39 c2                	cmp    edx,eax
  60b9b5:	74 07                	je     60b9be
  60b9b7:	b8 01 00 00 00       	mov    eax,0x1
  60b9bc:	eb 05                	jmp    60b9c3
  60b9be:	b8 00 00 00 00       	mov    eax,0x0
  60b9c3:	84 c0                	test   al,al
  60b9c5:	0f 84 86 00 00 00    	je     60ba51
  60b9cb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60b9cf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9d2:	89 c6                	mov    esi,eax
  60b9d4:	48 8b 05 45 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f45]        # 1e8d920
  60b9db:	48 89 c7             	mov    rdi,rax
  60b9de:	e8 f7 ac 00 00       	call   6166da
  60b9e3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  60b9e6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60b9ed:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b9f0:	89 c6                	mov    esi,eax
  60b9f2:	48 8b 05 27 1f 88 01 	mov    rax,QWORD PTR [rip+0x1881f27]        # 1e8d920
  60b9f9:	48 89 c7             	mov    rdi,rax
  60b9fc:	e8 d9 ac 00 00       	call   6166da
  60ba01:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  60ba04:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba07:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60ba0a:	7d 05                	jge    60ba11
  60ba0c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba0f:	eb 03                	jmp    60ba14
  60ba11:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  60ba14:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  60ba17:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba1a:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  60ba1d:	7e 05                	jle    60ba24
  60ba1f:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  60ba22:	eb 03                	jmp    60ba27
  60ba24:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  60ba27:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  60ba2a:	81 7d e0 84 00 00 00 	cmp    DWORD PTR [rbp-0x20],0x84
  60ba31:	75 1e                	jne    60ba51
  60ba33:	81 7d e4 67 01 00 00 	cmp    DWORD PTR [rbp-0x1c],0x167
  60ba3a:	75 15                	jne    60ba51
  60ba3c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba40:	48 89 c7             	mov    rdi,rax
  60ba43:	e8 c4 68 ee ff       	call   4f230c
  60ba48:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60ba4c:	e9 07 02 00 00       	jmp    60bc58
  60ba51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba55:	0f b6 40 35          	movzx  eax,BYTE PTR [rax+0x35]
  60ba59:	84 c0                	test   al,al
  60ba5b:	74 13                	je     60ba70
  60ba5d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60ba64:	0f b6 40 35          	movzx  eax,BYTE PTR [rax+0x35]
  60ba68:	84 c0                	test   al,al
  60ba6a:	0f 85 fa 01 00 00    	jne    60bc6a
  60ba70:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba74:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60ba77:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60ba7e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ba81:	39 c2                	cmp    edx,eax
  60ba83:	0f 84 f2 00 00 00    	je     60bb7b
  60ba89:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60ba8d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60ba90:	89 c6                	mov    esi,eax
  60ba92:	48 8b 05 87 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e87]        # 1e8d920
  60ba99:	48 89 c7             	mov    rdi,rax
  60ba9c:	e8 6d b9 fc ff       	call   5d740e
  60baa1:	85 c0                	test   eax,eax
  60baa3:	0f 84 d9 00 00 00    	je     60bb82
  60baa9:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bab0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bab3:	89 c6                	mov    esi,eax
  60bab5:	48 8b 05 64 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e64]        # 1e8d920
  60babc:	48 89 c7             	mov    rdi,rax
  60babf:	e8 4a b9 fc ff       	call   5d740e
  60bac4:	85 c0                	test   eax,eax
  60bac6:	0f 84 b6 00 00 00    	je     60bb82
  60bacc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bad0:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bad3:	89 c6                	mov    esi,eax
  60bad5:	48 8b 05 44 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e44]        # 1e8d920
  60badc:	48 89 c7             	mov    rdi,rax
  60badf:	e8 f6 ab 00 00       	call   6166da
  60bae4:	89 c3                	mov    ebx,eax
  60bae6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60baed:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60baf0:	89 c6                	mov    esi,eax
  60baf2:	48 8b 05 27 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e27]        # 1e8d920
  60baf9:	48 89 c7             	mov    rdi,rax
  60bafc:	e8 d9 ab 00 00       	call   6166da
  60bb01:	39 c3                	cmp    ebx,eax
  60bb03:	74 76                	je     60bb7b
  60bb05:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb09:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb0c:	89 c6                	mov    esi,eax
  60bb0e:	48 8b 05 0b 1e 88 01 	mov    rax,QWORD PTR [rip+0x1881e0b]        # 1e8d920
  60bb15:	48 89 c7             	mov    rdi,rax
  60bb18:	e8 33 b7 fc ff       	call   5d7250
  60bb1d:	83 f8 0a             	cmp    eax,0xa
  60bb20:	75 60                	jne    60bb82
  60bb22:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bb29:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb2c:	89 c6                	mov    esi,eax
  60bb2e:	48 8b 05 eb 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881deb]        # 1e8d920
  60bb35:	48 89 c7             	mov    rdi,rax
  60bb38:	e8 13 b7 fc ff       	call   5d7250
  60bb3d:	83 f8 0a             	cmp    eax,0xa
  60bb40:	75 40                	jne    60bb82
  60bb42:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb46:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb49:	89 c6                	mov    esi,eax
  60bb4b:	48 8b 05 ce 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881dce]        # 1e8d920
  60bb52:	48 89 c7             	mov    rdi,rax
  60bb55:	e8 42 b8 fc ff       	call   5d739c
  60bb5a:	89 c3                	mov    ebx,eax
  60bb5c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bb63:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb66:	89 c6                	mov    esi,eax
  60bb68:	48 8b 05 b1 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881db1]        # 1e8d920
  60bb6f:	48 89 c7             	mov    rdi,rax
  60bb72:	e8 25 b8 fc ff       	call   5d739c
  60bb77:	39 c3                	cmp    ebx,eax
  60bb79:	75 07                	jne    60bb82
  60bb7b:	b8 01 00 00 00       	mov    eax,0x1
  60bb80:	eb 05                	jmp    60bb87
  60bb82:	b8 00 00 00 00       	mov    eax,0x0
  60bb87:	84 c0                	test   al,al
  60bb89:	74 2f                	je     60bbba
  60bb8b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bb8f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bb92:	89 c6                	mov    esi,eax
  60bb94:	48 8b 05 85 1d 88 01 	mov    rax,QWORD PTR [rip+0x1881d85]        # 1e8d920
  60bb9b:	48 89 c7             	mov    rdi,rax
  60bb9e:	e8 ad b6 fc ff       	call   5d7250
  60bba3:	83 f8 19             	cmp    eax,0x19
  60bba6:	0f 95 c0             	setne  al
  60bba9:	84 c0                	test   al,al
  60bbab:	0f 84 bc 00 00 00    	je     60bc6d
  60bbb1:	c6 45 d7 01          	mov    BYTE PTR [rbp-0x29],0x1
  60bbb5:	e9 ba 00 00 00       	jmp    60bc74
  60bbba:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbbe:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbc2:	3c 11                	cmp    al,0x11
  60bbc4:	75 14                	jne    60bbda
  60bbc6:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bbcd:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbd1:	3c 11                	cmp    al,0x11
  60bbd3:	75 73                	jne    60bc48
  60bbd5:	e9 9a 00 00 00       	jmp    60bc74
  60bbda:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbde:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbe2:	3c 12                	cmp    al,0x12
  60bbe4:	74 62                	je     60bc48
  60bbe6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bbea:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbee:	3c 13                	cmp    al,0x13
  60bbf0:	74 56                	je     60bc48
  60bbf2:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bbf9:	0f b6 40 32          	movzx  eax,BYTE PTR [rax+0x32]
  60bbfd:	3c 12                	cmp    al,0x12
  60bbff:	74 47                	je     60bc48
  60bc01:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc05:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc09:	84 c0                	test   al,al
  60bc0b:	74 20                	je     60bc2d
  60bc0d:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc14:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc18:	0f b6 d0             	movzx  edx,al
  60bc1b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc1f:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc23:	0f b6 c0             	movzx  eax,al
  60bc26:	83 c0 01             	add    eax,0x1
  60bc29:	39 c2                	cmp    edx,eax
  60bc2b:	74 43                	je     60bc70
  60bc2d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc31:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc35:	3c 04                	cmp    al,0x4
  60bc37:	75 0f                	jne    60bc48
  60bc39:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc40:	0f b6 40 31          	movzx  eax,BYTE PTR [rax+0x31]
  60bc44:	3c 01                	cmp    al,0x1
  60bc46:	74 2b                	je     60bc73
  60bc48:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc4c:	48 89 c7             	mov    rdi,rax
  60bc4f:	e8 b8 66 ee ff       	call   4f230c
  60bc54:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  60bc58:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60bc5d:	0f 95 c0             	setne  al
  60bc60:	84 c0                	test   al,al
  60bc62:	0f 85 df fc ff ff    	jne    60b947
  60bc68:	eb 0a                	jmp    60bc74
  60bc6a:	90                   	nop
  60bc6b:	eb 07                	jmp    60bc74
  60bc6d:	90                   	nop
  60bc6e:	eb 04                	jmp    60bc74
  60bc70:	90                   	nop
  60bc71:	eb 01                	jmp    60bc74
  60bc73:	90                   	nop
  60bc74:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  60bc79:	0f 84 66 06 00 00    	je     60c2e5
  60bc7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc83:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bc86:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bc8d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bc90:	39 c2                	cmp    edx,eax
  60bc92:	0f 84 f2 00 00 00    	je     60bd8a
  60bc98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bc9c:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bc9f:	89 c6                	mov    esi,eax
  60bca1:	48 8b 05 78 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c78]        # 1e8d920
  60bca8:	48 89 c7             	mov    rdi,rax
  60bcab:	e8 5e b7 fc ff       	call   5d740e
  60bcb0:	85 c0                	test   eax,eax
  60bcb2:	0f 84 d9 00 00 00    	je     60bd91
  60bcb8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bcbf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bcc2:	89 c6                	mov    esi,eax
  60bcc4:	48 8b 05 55 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c55]        # 1e8d920
  60bccb:	48 89 c7             	mov    rdi,rax
  60bcce:	e8 3b b7 fc ff       	call   5d740e
  60bcd3:	85 c0                	test   eax,eax
  60bcd5:	0f 84 b6 00 00 00    	je     60bd91
  60bcdb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bcdf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bce2:	89 c6                	mov    esi,eax
  60bce4:	48 8b 05 35 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c35]        # 1e8d920
  60bceb:	48 89 c7             	mov    rdi,rax
  60bcee:	e8 e7 a9 00 00       	call   6166da
  60bcf3:	89 c3                	mov    ebx,eax
  60bcf5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bcfc:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bcff:	89 c6                	mov    esi,eax
  60bd01:	48 8b 05 18 1c 88 01 	mov    rax,QWORD PTR [rip+0x1881c18]        # 1e8d920
  60bd08:	48 89 c7             	mov    rdi,rax
  60bd0b:	e8 ca a9 00 00       	call   6166da
  60bd10:	39 c3                	cmp    ebx,eax
  60bd12:	74 76                	je     60bd8a
  60bd14:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd18:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd1b:	89 c6                	mov    esi,eax
  60bd1d:	48 8b 05 fc 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bfc]        # 1e8d920
  60bd24:	48 89 c7             	mov    rdi,rax
  60bd27:	e8 24 b5 fc ff       	call   5d7250
  60bd2c:	83 f8 0a             	cmp    eax,0xa
  60bd2f:	75 60                	jne    60bd91
  60bd31:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bd38:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd3b:	89 c6                	mov    esi,eax
  60bd3d:	48 8b 05 dc 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bdc]        # 1e8d920
  60bd44:	48 89 c7             	mov    rdi,rax
  60bd47:	e8 04 b5 fc ff       	call   5d7250
  60bd4c:	83 f8 0a             	cmp    eax,0xa
  60bd4f:	75 40                	jne    60bd91
  60bd51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd55:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd58:	89 c6                	mov    esi,eax
  60bd5a:	48 8b 05 bf 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881bbf]        # 1e8d920
  60bd61:	48 89 c7             	mov    rdi,rax
  60bd64:	e8 33 b6 fc ff       	call   5d739c
  60bd69:	89 c3                	mov    ebx,eax
  60bd6b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bd72:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bd75:	89 c6                	mov    esi,eax
  60bd77:	48 8b 05 a2 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881ba2]        # 1e8d920
  60bd7e:	48 89 c7             	mov    rdi,rax
  60bd81:	e8 16 b6 fc ff       	call   5d739c
  60bd86:	39 c3                	cmp    ebx,eax
  60bd88:	75 07                	jne    60bd91
  60bd8a:	b8 01 00 00 00       	mov    eax,0x1
  60bd8f:	eb 05                	jmp    60bd96
  60bd91:	b8 00 00 00 00       	mov    eax,0x0
  60bd96:	88 45 eb             	mov    BYTE PTR [rbp-0x15],al
  60bd99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bd9d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bda0:	89 c6                	mov    esi,eax
  60bda2:	48 8b 05 77 1b 88 01 	mov    rax,QWORD PTR [rip+0x1881b77]        # 1e8d920
  60bda9:	48 89 c7             	mov    rdi,rax
  60bdac:	e8 9f b4 fc ff       	call   5d7250
  60bdb1:	83 f8 19             	cmp    eax,0x19
  60bdb4:	75 22                	jne    60bdd8
  60bdb6:	80 7d eb 00          	cmp    BYTE PTR [rbp-0x15],0x0
  60bdba:	74 1c                	je     60bdd8
  60bdbc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bdc0:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60bdc3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bdca:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60bdcd:	39 c2                	cmp    edx,eax
  60bdcf:	75 07                	jne    60bdd8
  60bdd1:	b8 01 00 00 00       	mov    eax,0x1
  60bdd6:	eb 05                	jmp    60bddd
  60bdd8:	b8 00 00 00 00       	mov    eax,0x0
  60bddd:	84 c0                	test   al,al
  60bddf:	74 48                	je     60be29
  60bde1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bde5:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bde8:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bdef:	89 d6                	mov    esi,edx
  60bdf1:	48 89 c7             	mov    rdi,rax
  60bdf4:	e8 a9 f9 ff ff       	call   60b7a2
  60bdf9:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60be00:	00 
  60be01:	0f 84 f3 07 00 00    	je     60c5fa
  60be07:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be0e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be11:	48 83 c0 08          	add    rax,0x8
  60be15:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be18:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60be1f:	48 89 d7             	mov    rdi,rdx
  60be22:	ff d0                	call   rax
  60be24:	e9 d8 07 00 00       	jmp    60c601
  60be29:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be2d:	0f b6 40 33          	movzx  eax,BYTE PTR [rax+0x33]
  60be31:	3c 06                	cmp    al,0x6
  60be33:	75 4e                	jne    60be83
  60be35:	80 7d eb 00          	cmp    BYTE PTR [rbp-0x15],0x0
  60be39:	74 48                	je     60be83
  60be3b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be3f:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60be42:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60be49:	89 d6                	mov    esi,edx
  60be4b:	48 89 c7             	mov    rdi,rax
  60be4e:	e8 79 f7 ff ff       	call   60b5cc
  60be53:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60be5a:	00 
  60be5b:	0f 84 9c 07 00 00    	je     60c5fd
  60be61:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be6b:	48 83 c0 08          	add    rax,0x8
  60be6f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60be72:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60be79:	48 89 d7             	mov    rdi,rdx
  60be7c:	ff d0                	call   rax
  60be7e:	e9 7e 07 00 00       	jmp    60c601
  60be83:	0f b6 45 d7          	movzx  eax,BYTE PTR [rbp-0x29]
  60be87:	83 f0 01             	xor    eax,0x1
  60be8a:	84 c0                	test   al,al
  60be8c:	75 19                	jne    60bea7
  60be8e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60be92:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60be95:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60be9c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  60be9f:	39 c2                	cmp    edx,eax
  60bea1:	0f 8f 0e 04 00 00    	jg     60c2b5
  60bea7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60beae:	c7 80 c0 09 00 00 01 	mov    DWORD PTR [rax+0x9c0],0x1
  60beb5:	00 00 00 
  60beb8:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60bebd:	0f 84 c9 00 00 00    	je     60bf8c
  60bec3:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  60beca:	e9 8c 00 00 00       	jmp    60bf5b
  60becf:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60bed2:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bed9:	48 63 d2             	movsxd rdx,edx
  60bedc:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60bee3:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  60bee7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60beeb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60beee:	39 c2                	cmp    edx,eax
  60bef0:	75 65                	jne    60bf57
  60bef2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60bef5:	48 98                	cdqe
  60bef7:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  60befe:	00 
  60beff:	48 8d 05 ba 22 d9 00 	lea    rax,[rip+0xd922ba]        # 139e1c0
  60bf06:	8b 14 02             	mov    edx,DWORD PTR [rdx+rax*1]
  60bf09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60bf0d:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  60bf14:	41 b9 00 00 00 00    	mov    r9d,0x0
  60bf1a:	41 b8 00 00 00 00    	mov    r8d,0x0
  60bf20:	b9 00 00 00 00       	mov    ecx,0x0
  60bf25:	48 89 c6             	mov    rsi,rax
  60bf28:	48 8b 05 b9 0a 88 01 	mov    rax,QWORD PTR [rip+0x1880ab9]        # 1e8c9e8
  60bf2f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60bf36:	e8 25 06 04 00       	call   64c560
  60bf3b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60bf3e:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bf45:	48 63 d2             	movsxd rdx,edx
  60bf48:	48 81 c2 c8 02 00 00 	add    rdx,0x2c8
  60bf4f:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  60bf56:	00 
  60bf57:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  60bf5b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60bf5e:	83 f8 27             	cmp    eax,0x27
  60bf61:	0f 96 c0             	setbe  al
  60bf64:	84 c0                	test   al,al
  60bf66:	0f 85 63 ff ff ff    	jne    60becf
  60bf6c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bf70:	48 8d 50 18          	lea    rdx,[rax+0x18]
  60bf74:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60bf7b:	48 05 f8 0a 00 00    	add    rax,0xaf8
  60bf81:	48 89 d6             	mov    rsi,rdx
  60bf84:	48 89 c7             	mov    rdi,rax
  60bf87:	e8 a2 af 00 00       	call   616f2e
  60bf8c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bf90:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60bf94:	84 c0                	test   al,al
  60bf96:	0f 84 8d 00 00 00    	je     60c029
  60bf9c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bfa0:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60bfa4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60bfa8:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60bfab:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60bfb2:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60bfb5:	39 c2                	cmp    edx,eax
  60bfb7:	74 07                	je     60bfc0
  60bfb9:	b8 01 00 00 00       	mov    eax,0x1
  60bfbe:	eb 05                	jmp    60bfc5
  60bfc0:	b8 00 00 00 00       	mov    eax,0x0
  60bfc5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfc9:	44 8b 42 38          	mov    r8d,DWORD PTR [rdx+0x38]
  60bfcd:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfd1:	8b 52 18             	mov    edx,DWORD PTR [rdx+0x18]
  60bfd4:	89 d7                	mov    edi,edx
  60bfd6:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  60bfda:	0f b6 52 34          	movzx  edx,BYTE PTR [rdx+0x34]
  60bfde:	0f be d2             	movsx  edx,dl
  60bfe1:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  60bfe5:	48 8d 71 3c          	lea    rsi,[rcx+0x3c]
  60bfe9:	48 8b 8d 58 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xa8]
  60bff0:	48 8b 99 90 0a 00 00 	mov    rbx,QWORD PTR [rcx+0xa90]
  60bff7:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60bffe:	00 
  60bfff:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60c006:	00 00 
  60c008:	89 04 24             	mov    DWORD PTR [rsp],eax
  60c00b:	45 89 c1             	mov    r9d,r8d
  60c00e:	41 89 f8             	mov    r8d,edi
  60c011:	89 d1                	mov    ecx,edx
  60c013:	48 89 f2             	mov    rdx,rsi
  60c016:	48 89 de             	mov    rsi,rbx
  60c019:	48 8b 05 c8 09 88 01 	mov    rax,QWORD PTR [rip+0x18809c8]        # 1e8c9e8
  60c020:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c024:	e8 d5 4b 10 00       	call   710bfe
  60c029:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c02d:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c030:	89 c6                	mov    esi,eax
  60c032:	48 8b 05 e7 18 88 01 	mov    rax,QWORD PTR [rip+0x18818e7]        # 1e8d920
  60c039:	48 89 c7             	mov    rdi,rax
  60c03c:	e8 0f b2 fc ff       	call   5d7250
  60c041:	83 f8 19             	cmp    eax,0x19
  60c044:	75 0e                	jne    60c054
  60c046:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60c04b:	74 07                	je     60c054
  60c04d:	b8 01 00 00 00       	mov    eax,0x1
  60c052:	eb 05                	jmp    60c059
  60c054:	b8 00 00 00 00       	mov    eax,0x0
  60c059:	84 c0                	test   al,al
  60c05b:	0f 84 58 01 00 00    	je     60c1b9
  60c061:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60c068:	00 00 00 00 
  60c06c:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  60c073:	00 00 00 00 
  60c077:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  60c07e:	00 00 00 00 
  60c082:	48 c7 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],0x0
  60c089:	00 00 00 00 
  60c08d:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c094:	00 
  60c095:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c09c:	00 
  60c09d:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c0a4:	00 
  60c0a5:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c0ac:	00 
  60c0ad:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c0b1:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c0b4:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c0b8:	89 c6                	mov    esi,eax
  60c0ba:	48 8b 05 5f 18 88 01 	mov    rax,QWORD PTR [rip+0x188185f]        # 1e8d920
  60c0c1:	48 89 c7             	mov    rdi,rax
  60c0c4:	e8 85 a5 00 00       	call   61664e
  60c0c9:	85 c0                	test   eax,eax
  60c0cb:	0f 95 c0             	setne  al
  60c0ce:	84 c0                	test   al,al
  60c0d0:	74 5e                	je     60c130
  60c0d2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c0d6:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c0d9:	48 8b 05 e0 10 88 01 	mov    rax,QWORD PTR [rip+0x18810e0]        # 1e8d1c0
  60c0e0:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c0e7:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c0eb:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60c0f2:	48 89 de             	mov    rsi,rbx
  60c0f5:	48 89 c7             	mov    rdi,rax
  60c0f8:	b8 00 00 00 00       	mov    eax,0x0
  60c0fd:	e8 b6 fe e3 ff       	call   44bfb8
  60c102:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c106:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c10c:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c113:	48 89 d1             	mov    rcx,rdx
  60c116:	ba 3b 00 00 00       	mov    edx,0x3b
  60c11b:	89 c6                	mov    esi,eax
  60c11d:	48 8b 05 c4 08 88 01 	mov    rax,QWORD PTR [rip+0x18808c4]        # 1e8c9e8
  60c124:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c12b:	e8 2a 21 04 00       	call   64e25a
  60c130:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c137:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c13a:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c13e:	89 c6                	mov    esi,eax
  60c140:	48 8b 05 d9 17 88 01 	mov    rax,QWORD PTR [rip+0x18817d9]        # 1e8d920
  60c147:	48 89 c7             	mov    rdi,rax
  60c14a:	e8 ff a4 00 00       	call   61664e
  60c14f:	85 c0                	test   eax,eax
  60c151:	0f 95 c0             	setne  al
  60c154:	84 c0                	test   al,al
  60c156:	74 61                	je     60c1b9
  60c158:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c15f:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c162:	48 8b 05 57 10 88 01 	mov    rax,QWORD PTR [rip+0x1881057]        # 1e8d1c0
  60c169:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c170:	48 8d 4d 80          	lea    rcx,[rbp-0x80]
  60c174:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  60c17b:	48 89 de             	mov    rsi,rbx
  60c17e:	48 89 c7             	mov    rdi,rax
  60c181:	b8 00 00 00 00       	mov    eax,0x0
  60c186:	e8 2d fe e3 ff       	call   44bfb8
  60c18b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c18f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c195:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c19c:	48 89 d1             	mov    rcx,rdx
  60c19f:	ba 3c 00 00 00       	mov    edx,0x3c
  60c1a4:	89 c6                	mov    esi,eax
  60c1a6:	48 8b 05 3b 08 88 01 	mov    rax,QWORD PTR [rip+0x188083b]        # 1e8c9e8
  60c1ad:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c1b4:	e8 a1 20 04 00       	call   64e25a
  60c1b9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c1c0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1c4:	48 89 d6             	mov    rsi,rdx
  60c1c7:	48 89 c7             	mov    rdi,rax
  60c1ca:	e8 2b a3 00 00       	call   6164fa
  60c1cf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c1d6:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c1dd:	84 c0                	test   al,al
  60c1df:	0f 84 87 00 00 00    	je     60c26c
  60c1e5:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c1ec:	74 7e                	je     60c26c
  60c1ee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1f2:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c1f6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c1fa:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c1fd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c201:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c204:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c208:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c20c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c210:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c213:	89 c7                	mov    edi,eax
  60c215:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c219:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c21d:	0f be d0             	movsx  edx,al
  60c220:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c224:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c228:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c22f:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c236:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c23d:	00 
  60c23e:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c242:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c246:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c24b:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c24e:	45 89 c1             	mov    r9d,r8d
  60c251:	41 89 f8             	mov    r8d,edi
  60c254:	89 d1                	mov    ecx,edx
  60c256:	48 89 f2             	mov    rdx,rsi
  60c259:	48 89 c6             	mov    rsi,rax
  60c25c:	48 8b 05 85 07 88 01 	mov    rax,QWORD PTR [rip+0x1880785]        # 1e8c9e8
  60c263:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c267:	e8 42 36 10 00       	call   70f8ae
  60c26c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c273:	c7 80 c0 09 00 00 00 	mov    DWORD PTR [rax+0x9c0],0x0
  60c27a:	00 00 00 
  60c27d:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60c284:	00 
  60c285:	74 1d                	je     60c2a4
  60c287:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c28e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c291:	48 83 c0 08          	add    rax,0x8
  60c295:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c298:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c29f:	48 89 d7             	mov    rdi,rdx
  60c2a2:	ff d0                	call   rax
  60c2a4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  60c2a8:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  60c2af:	90                   	nop
  60c2b0:	e9 33 02 00 00       	jmp    60c4e8
  60c2b5:	48 83 bd 48 ff ff ff 	cmp    QWORD PTR [rbp-0xb8],0x0
  60c2bc:	00 
  60c2bd:	0f 84 3d 03 00 00    	je     60c600
  60c2c3:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c2ca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c2cd:	48 83 c0 08          	add    rax,0x8
  60c2d1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c2d4:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c2db:	48 89 d7             	mov    rdi,rdx
  60c2de:	ff d0                	call   rax
  60c2e0:	e9 1c 03 00 00       	jmp    60c601
  60c2e5:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c2ec:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60c2f3:	48 89 d6             	mov    rsi,rdx
  60c2f6:	48 89 c7             	mov    rdi,rax
  60c2f9:	e8 12 85 ec ff       	call   4d4810
  60c2fe:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c305:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c30c:	84 c0                	test   al,al
  60c30e:	0f 84 a0 00 00 00    	je     60c3b4
  60c314:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c31b:	0f 84 93 00 00 00    	je     60c3b4
  60c321:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c328:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c32c:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c333:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c336:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c33d:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c340:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c347:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c34b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c352:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c355:	89 c7                	mov    edi,eax
  60c357:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c35e:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c362:	0f be d0             	movsx  edx,al
  60c365:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c36c:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c370:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c377:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c37e:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c385:	00 
  60c386:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c38a:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c38e:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c393:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c396:	45 89 c1             	mov    r9d,r8d
  60c399:	41 89 f8             	mov    r8d,edi
  60c39c:	89 d1                	mov    ecx,edx
  60c39e:	48 89 f2             	mov    rdx,rsi
  60c3a1:	48 89 c6             	mov    rsi,rax
  60c3a4:	48 8b 05 3d 06 88 01 	mov    rax,QWORD PTR [rip+0x188063d]        # 1e8c9e8
  60c3ab:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c3af:	e8 fa 34 10 00       	call   70f8ae
  60c3b4:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c3bb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c3be:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  60c3c1:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c3c8:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60c3cf:	48 8d 45 a8          	lea    rax,[rbp-0x58]
  60c3d3:	48 89 c6             	mov    rsi,rax
  60c3d6:	48 89 d7             	mov    rdi,rdx
  60c3d9:	e8 92 73 ee ff       	call   4f3770
  60c3de:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  60c3e4:	e9 ff 00 00 00       	jmp    60c4e8
  60c3e9:	48 8b 95 48 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xb8]
  60c3f0:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  60c3f7:	48 89 d6             	mov    rsi,rdx
  60c3fa:	48 89 c7             	mov    rdi,rax
  60c3fd:	e8 0e 84 ec ff       	call   4d4810
  60c402:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c409:	0f b6 80 d4 0c 00 00 	movzx  eax,BYTE PTR [rax+0xcd4]
  60c410:	84 c0                	test   al,al
  60c412:	0f 84 a0 00 00 00    	je     60c4b8
  60c418:	83 bd 44 ff ff ff 00 	cmp    DWORD PTR [rbp-0xbc],0x0
  60c41f:	0f 84 93 00 00 00    	je     60c4b8
  60c425:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c42c:	c6 40 36 01          	mov    BYTE PTR [rax+0x36],0x1
  60c430:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c437:	8b 58 38             	mov    ebx,DWORD PTR [rax+0x38]
  60c43a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c441:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  60c444:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c44b:	44 8b 40 2c          	mov    r8d,DWORD PTR [rax+0x2c]
  60c44f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c456:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c459:	89 c7                	mov    edi,eax
  60c45b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c462:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c466:	0f be d0             	movsx  edx,al
  60c469:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c470:	48 8d 70 3c          	lea    rsi,[rax+0x3c]
  60c474:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c47b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c482:	c7 44 24 18 01 00 00 	mov    DWORD PTR [rsp+0x18],0x1
  60c489:	00 
  60c48a:	89 5c 24 10          	mov    DWORD PTR [rsp+0x10],ebx
  60c48e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  60c492:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  60c497:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  60c49a:	45 89 c1             	mov    r9d,r8d
  60c49d:	41 89 f8             	mov    r8d,edi
  60c4a0:	89 d1                	mov    ecx,edx
  60c4a2:	48 89 f2             	mov    rdx,rsi
  60c4a5:	48 89 c6             	mov    rsi,rax
  60c4a8:	48 8b 05 39 05 88 01 	mov    rax,QWORD PTR [rip+0x1880539]        # 1e8c9e8
  60c4af:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c4b3:	e8 f6 33 10 00       	call   70f8ae
  60c4b8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c4bf:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c4c2:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  60c4c5:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  60c4cc:	48 8d 90 b8 0b 00 00 	lea    rdx,[rax+0xbb8]
  60c4d3:	48 8d 45 ac          	lea    rax,[rbp-0x54]
  60c4d7:	48 89 c6             	mov    rsi,rax
  60c4da:	48 89 d7             	mov    rdi,rdx
  60c4dd:	e8 8e 72 ee ff       	call   4f3770
  60c4e2:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  60c4e8:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c4ef:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c4f2:	89 c6                	mov    esi,eax
  60c4f4:	48 8b 05 25 14 88 01 	mov    rax,QWORD PTR [rip+0x1881425]        # 1e8d920
  60c4fb:	48 89 c7             	mov    rdi,rax
  60c4fe:	e8 4d ad fc ff       	call   5d7250
  60c503:	83 f8 19             	cmp    eax,0x19
  60c506:	75 0e                	jne    60c516
  60c508:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  60c50d:	74 07                	je     60c516
  60c50f:	b8 01 00 00 00       	mov    eax,0x1
  60c514:	eb 05                	jmp    60c51b
  60c516:	b8 00 00 00 00       	mov    eax,0x0
  60c51b:	84 c0                	test   al,al
  60c51d:	0f 84 de 00 00 00    	je     60c601
  60c523:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  60c52a:	00 
  60c52b:	48 c7 45 88 00 00 00 	mov    QWORD PTR [rbp-0x78],0x0
  60c532:	00 
  60c533:	48 c7 45 90 00 00 00 	mov    QWORD PTR [rbp-0x70],0x0
  60c53a:	00 
  60c53b:	48 c7 45 98 00 00 00 	mov    QWORD PTR [rbp-0x68],0x0
  60c542:	00 
  60c543:	48 c7 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],0x0
  60c54a:	00 00 00 00 
  60c54e:	48 c7 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],0x0
  60c555:	00 00 00 00 
  60c559:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  60c560:	00 00 00 00 
  60c564:	48 c7 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],0x0
  60c56b:	00 00 00 00 
  60c56f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c576:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c579:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  60c580:	89 c6                	mov    esi,eax
  60c582:	48 8b 05 97 13 88 01 	mov    rax,QWORD PTR [rip+0x1881397]        # 1e8d920
  60c589:	48 89 c7             	mov    rdi,rax
  60c58c:	e8 bd a0 00 00       	call   61664e
  60c591:	85 c0                	test   eax,eax
  60c593:	0f 95 c0             	setne  al
  60c596:	84 c0                	test   al,al
  60c598:	74 67                	je     60c601
  60c59a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  60c5a1:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  60c5a4:	48 8b 05 15 0c 88 01 	mov    rax,QWORD PTR [rip+0x1880c15]        # 1e8d1c0
  60c5ab:	48 8d 98 00 39 02 00 	lea    rbx,[rax+0x23900]
  60c5b2:	48 8d 8d 60 ff ff ff 	lea    rcx,[rbp-0xa0]
  60c5b9:	48 8d 45 80          	lea    rax,[rbp-0x80]
  60c5bd:	48 89 de             	mov    rsi,rbx
  60c5c0:	48 89 c7             	mov    rdi,rax
  60c5c3:	b8 00 00 00 00       	mov    eax,0x0
  60c5c8:	e8 eb f9 e3 ff       	call   44bfb8
  60c5cd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60c5d1:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  60c5d7:	48 8d 55 80          	lea    rdx,[rbp-0x80]
  60c5db:	48 89 d1             	mov    rcx,rdx
  60c5de:	ba 3c 00 00 00       	mov    edx,0x3c
  60c5e3:	89 c6                	mov    esi,eax
  60c5e5:	48 8b 05 fc 03 88 01 	mov    rax,QWORD PTR [rip+0x18803fc]        # 1e8c9e8
  60c5ec:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  60c5f3:	e8 62 1c 04 00       	call   64e25a
  60c5f8:	eb 07                	jmp    60c601
  60c5fa:	90                   	nop
  60c5fb:	eb 04                	jmp    60c601
  60c5fd:	90                   	nop
  60c5fe:	eb 01                	jmp    60c601
  60c600:	90                   	nop
  60c601:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  60c608:	5b                   	pop    rbx
  60c609:	c9                   	leave
  60c60a:	c3                   	ret
