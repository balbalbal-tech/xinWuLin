  52cb32:	55                   	push   rbp
  52cb33:	48 89 e5             	mov    rbp,rsp
  52cb36:	41 54                	push   r12
  52cb38:	53                   	push   rbx
  52cb39:	48 81 ec b0 03 00 00 	sub    rsp,0x3b0
  52cb40:	48 89 bd 48 fc ff ff 	mov    QWORD PTR [rbp-0x3b8],rdi
  52cb47:	48 89 b5 40 fc ff ff 	mov    QWORD PTR [rbp-0x3c0],rsi
  52cb4e:	48 8b 95 40 fc ff ff 	mov    rdx,QWORD PTR [rbp-0x3c0]
  52cb55:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  52cb5c:	48 89 d6             	mov    rsi,rdx
  52cb5f:	48 89 c7             	mov    rdi,rax
  52cb62:	e8 3f 06 00 00       	call   52d1a6
  52cb67:	48 89 85 50 fc ff ff 	mov    QWORD PTR [rbp-0x3b0],rax
  52cb6e:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  52cb75:	48 89 c7             	mov    rdi,rax
  52cb78:	e8 1b ff ff ff       	call   52ca98
  52cb7d:	48 89 85 60 fc ff ff 	mov    QWORD PTR [rbp-0x3a0],rax
  52cb84:	48 8d 95 60 fc ff ff 	lea    rdx,[rbp-0x3a0]
  52cb8b:	48 8d 85 50 fc ff ff 	lea    rax,[rbp-0x3b0]
  52cb92:	48 89 d6             	mov    rsi,rdx
  52cb95:	48 89 c7             	mov    rdi,rax
  52cb98:	e8 5f 06 00 00       	call   52d1fc
  52cb9d:	84 c0                	test   al,al
  52cb9f:	75 47                	jne    52cbe8
  52cba1:	48 8d 85 50 fc ff ff 	lea    rax,[rbp-0x3b0]
  52cba8:	48 89 c7             	mov    rdi,rax
  52cbab:	e8 36 06 00 00       	call   52d1e6
  52cbb0:	48 89 c3             	mov    rbx,rax
  52cbb3:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  52cbba:	48 89 c7             	mov    rdi,rax
  52cbbd:	e8 0a 06 00 00       	call   52d1cc
  52cbc2:	88 85 6f fc ff ff    	mov    BYTE PTR [rbp-0x391],al
  52cbc8:	48 8b 8d 40 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c0]
  52cbcf:	48 8d 85 6f fc ff ff 	lea    rax,[rbp-0x391]
  52cbd6:	48 89 da             	mov    rdx,rbx
  52cbd9:	48 89 ce             	mov    rsi,rcx
  52cbdc:	48 89 c7             	mov    rdi,rax
  52cbdf:	e8 c4 07 f3 ff       	call   45d3a8
  52cbe4:	84 c0                	test   al,al
  52cbe6:	74 07                	je     52cbef
  52cbe8:	b8 01 00 00 00       	mov    eax,0x1
  52cbed:	eb 05                	jmp    52cbf4
  52cbef:	b8 00 00 00 00       	mov    eax,0x0
  52cbf4:	84 c0                	test   al,al
  52cbf6:	0f 84 d4 00 00 00    	je     52ccd0
  52cbfc:	48 8d 95 30 fe ff ff 	lea    rdx,[rbp-0x1d0]
  52cc03:	b8 00 00 00 00       	mov    eax,0x0
  52cc08:	b9 36 00 00 00       	mov    ecx,0x36
  52cc0d:	48 89 d7             	mov    rdi,rdx
  52cc10:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  52cc13:	48 89 fa             	mov    rdx,rdi
  52cc16:	89 02                	mov    DWORD PTR [rdx],eax
  52cc18:	48 83 c2 04          	add    rdx,0x4
  52cc1c:	48 8d 85 30 fe ff ff 	lea    rax,[rbp-0x1d0]
  52cc23:	48 89 c7             	mov    rdi,rax
  52cc26:	e8 a9 fe ff ff       	call   52cad4
  52cc2b:	48 8d 95 30 fe ff ff 	lea    rdx,[rbp-0x1d0]
  52cc32:	48 8b 8d 40 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3c0]
  52cc39:	48 8d 85 70 fc ff ff 	lea    rax,[rbp-0x390]
  52cc40:	48 89 ce             	mov    rsi,rcx
  52cc43:	48 89 c7             	mov    rdi,rax
  52cc46:	e8 b1 08 00 00       	call   52d4fc
  52cc4b:	48 8d 95 70 fc ff ff 	lea    rdx,[rbp-0x390]
  52cc52:	48 8b 8d 50 fc ff ff 	mov    rcx,QWORD PTR [rbp-0x3b0]
  52cc59:	48 8b 85 48 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3b8]
  52cc60:	48 89 ce             	mov    rsi,rcx
  52cc63:	48 89 c7             	mov    rdi,rax
  52cc66:	e8 cb 08 00 00       	call   52d536
  52cc6b:	48 89 85 50 fc ff ff 	mov    QWORD PTR [rbp-0x3b0],rax
  52cc72:	48 8d 85 70 fc ff ff 	lea    rax,[rbp-0x390]
  52cc79:	48 89 c7             	mov    rdi,rax
  52cc7c:	e8 93 fe ff ff       	call   52cb14
  52cc81:	eb 3e                	jmp    52ccc1
  52cc83:	89 d3                	mov    ebx,edx
  52cc85:	49 89 c4             	mov    r12,rax
  52cc88:	48 8d 85 70 fc ff ff 	lea    rax,[rbp-0x390]
  52cc8f:	48 89 c7             	mov    rdi,rax
  52cc92:	e8 7d fe ff ff       	call   52cb14
  52cc97:	4c 89 e0             	mov    rax,r12
  52cc9a:	48 63 d3             	movsxd rdx,ebx
  52cc9d:	eb 00                	jmp    52cc9f
  52cc9f:	89 d3                	mov    ebx,edx
  52cca1:	49 89 c4             	mov    r12,rax
  52cca4:	48 8d 85 30 fe ff ff 	lea    rax,[rbp-0x1d0]
  52ccab:	48 89 c7             	mov    rdi,rax
  52ccae:	e8 41 fe ff ff       	call   52caf4
  52ccb3:	4c 89 e0             	mov    rax,r12
  52ccb6:	48 63 d3             	movsxd rdx,ebx
  52ccb9:	48 89 c7             	mov    rdi,rax
  52ccbc:	e8 67 eb f1 ff       	call   44b828
  52ccc1:	48 8d 85 30 fe ff ff 	lea    rax,[rbp-0x1d0]
  52ccc8:	48 89 c7             	mov    rdi,rax
  52cccb:	e8 24 fe ff ff       	call   52caf4
  52ccd0:	48 8d 85 50 fc ff ff 	lea    rax,[rbp-0x3b0]
  52ccd7:	48 89 c7             	mov    rdi,rax
  52ccda:	e8 07 05 00 00       	call   52d1e6
  52ccdf:	48 83 c0 08          	add    rax,0x8
  52cce3:	48 81 c4 b0 03 00 00 	add    rsp,0x3b0
  52ccea:	5b                   	pop    rbx
  52cceb:	41 5c                	pop    r12
  52cced:	c9                   	leave
  52ccee:	c3                   	ret
