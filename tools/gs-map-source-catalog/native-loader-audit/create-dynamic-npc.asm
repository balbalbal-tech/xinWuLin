
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e:
  4ca85e:	55                   	push   rbp
  4ca85f:	48 89 e5             	mov    rbp,rsp
  4ca862:	41 55                	push   r13
  4ca864:	41 54                	push   r12
  4ca866:	53                   	push   rbx
  4ca867:	48 83 ec 38          	sub    rsp,0x38
  4ca86b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ca86f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ca872:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ca876:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  4ca879:	44 89 45 b0          	mov    DWORD PTR [rbp-0x50],r8d
  4ca87d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4ca889:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca88d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca891:	44 8b 68 44          	mov    r13d,DWORD PTR [rax+0x44]
  4ca895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca899:	44 8b 60 40          	mov    r12d,DWORD PTR [rax+0x40]
  4ca89d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8a1:	ba 00 00 00 00       	mov    edx,0x0
  4ca8a6:	48 89 c6             	mov    rsi,rax
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c2138]        # 1e8c9e8
  4ca8b0:	48 89 c7             	mov    rdi,rax
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a
  4ca8b8:	89 c3                	mov    ebx,eax
  4ca8ba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4ca8bd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ca8c1:	41 b9 10 00 00 00    	mov    r9d,0x10
  4ca8c7:	45 89 e8             	mov    r8d,r13d
  4ca8ca:	44 89 e1             	mov    ecx,r12d
  4ca8cd:	89 de                	mov    esi,ebx
  4ca8cf:	48 89 c7             	mov    rdi,rax
  4ca8d2:	e8 6b 09 00 00       	call   4cb242
  4ca8d7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ca8db:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4ca8e0:	75 40                	jne    4ca922
  4ca8e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8e6:	48 85 c0             	test   rax,rax
  4ca8e9:	74 06                	je     4ca8f1
  4ca8eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8ef:	eb 07                	jmp    4ca8f8
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    rax,[rip+0xe97107]        # 13619ff
  4ca8f8:	48 89 c1             	mov    rcx,rax
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    rdx,[rip+0xe98bde]        # 13634e0
  4ca902:	48 8d 35 fb 70 e9 00 	lea    rsi,[rip+0xe970fb]        # 1361a04
  4ca909:	bf 03 00 00 01       	mov    edi,0x1000003
  4ca90e:	b8 00 00 00 00       	mov    eax,0x0
  4ca913:	e8 84 59 a9 00       	call   f6029c
  4ca918:	b8 00 00 00 00       	mov    eax,0x0
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea
  4ca922:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca926:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ca929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca92d:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ca933:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca937:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  4ca93a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca93e:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  4ca944:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca948:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca94b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  4ca951:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca955:	48 8d 50 20          	lea    rdx,[rax+0x20]
  4ca959:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca95d:	48 05 ac 00 00 00    	add    rax,0xac
  4ca963:	48 89 d6             	mov    rsi,rdx
  4ca966:	48 89 c7             	mov    rdi,rax
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8
  4ca96e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca972:	48 05 ac 00 00 00    	add    rax,0xac
  4ca978:	ba 00 00 00 00       	mov    edx,0x0
  4ca97d:	48 89 c6             	mov    rsi,rax
  4ca980:	48 8b 05 61 20 9c 01 	mov    rax,QWORD PTR [rip+0x19c2061]        # 1e8c9e8
  4ca987:	48 89 c7             	mov    rdi,rax
  4ca98a:	e8 db 86 fe ff       	call   4b306a
  4ca98f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca993:	89 82 cc 00 00 00    	mov    DWORD PTR [rdx+0xcc],eax
  4ca999:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca99d:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9a3:	48 89 c7             	mov    rdi,rax
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c
  4ca9ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9af:	48 8d 48 50          	lea    rcx,[rax+0x50]
  4ca9b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9b7:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9bd:	ba 4f 00 00 00       	mov    edx,0x4f
  4ca9c2:	48 89 ce             	mov    rsi,rcx
  4ca9c5:	48 89 c7             	mov    rdi,rax
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008
  4ca9cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9d1:	0f b7 40 4e          	movzx  eax,WORD PTR [rax+0x4e]
  4ca9d5:	0f b7 c0             	movzx  eax,ax
  4ca9d8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca9dc:	48 98                	cdqe
  4ca9de:	c6 84 02 58 10 00 00 	mov    BYTE PTR [rdx+rax*1+0x1058],0x0
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9ea:	48 83 c4 38          	add    rsp,0x38
  4ca9ee:	5b                   	pop    rbx
  4ca9ef:	41 5c                	pop    r12
  4ca9f1:	41 5d                	pop    r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret
  4ca9f5:	90                   	nop
  4ca9f6:	55                   	push   rbp
  4ca9f7:	48 89 e5             	mov    rbp,rsp
  4ca9fa:	53                   	push   rbx
  4ca9fb:	48 83 ec 68          	sub    rsp,0x68
  4ca9ff:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4caa03:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4caa06:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  4caa09:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  4caa0c:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  4caa10:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  4caa14:	48 8b 05 ad 3a 9c 01 	mov    rax,QWORD PTR [rip+0x19c3aad]        # 1e8e4c8
  4caa1b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4caa22:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  4caa26:	48 89 d6             	mov    rsi,rdx
  4caa29:	48 89 c7             	mov    rdi,rax
  4caa2c:	e8 ef a7 00 00       	call   4d5220
  4caa31:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4caa34:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4caa38:	75 60                	jne    4caa9a
  4caa3a:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4caa3d:	89 c6                	mov    esi,eax
  4caa3f:	48 8b 05 6a 25 9c 01 	mov    rax,QWORD PTR [rip+0x19c256a]        # 1e8cfb0
  4caa46:	48 89 c7             	mov    rdi,rax
  4caa49:	e8 1c d7 12 00       	call   5f816a
  4caa4e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4caa52:	48 8b 05 6f 3a 9c 01 	mov    rax,QWORD PTR [rip+0x19c3a6f]        # 1e8e4c8
  4caa59:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4caa60:	48 89 c7             	mov    rdi,rax
  4caa63:	e8 14 a8 00 00       	call   4d527c
  4caa68:	89 c2                	mov    edx,eax
  4caa6a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4caa6e:	48 8d 48 04          	lea    rcx,[rax+0x4]
  4caa72:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4caa75:	41 89 d0             	mov    r8d,edx
  4caa78:	89 c2                	mov    edx,eax
  4caa7a:	48 8d 35 9f 6f e9 00 	lea    rsi,[rip+0xe96f9f]        # 1361a20
  4caa81:	bf 04 00 00 00       	mov    edi,0x4
  4caa86:	b8 00 00 00 00       	mov    eax,0x0
  4caa8b:	e8 0c 58 a9 00       	call   f6029c
  4caa90:	b8 00 00 00 00       	mov    eax,0x0
  4caa95:	e9 a1 07 00 00       	jmp    4cb23b
  4caa9a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caa9e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaa1:	89 d6                	mov    esi,edx
  4caaa3:	48 89 c7             	mov    rdi,rax
  4caaa6:	e8 43 39 0e 00       	call   5ae3ee
  4caaab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caaaf:	48 89 c7             	mov    rdi,rax
  4caab2:	e8 7b 10 00 00       	call   4cbb32
  4caab7:	89 c2                	mov    edx,eax
  4caab9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caabd:	89 d6                	mov    esi,edx
  4caabf:	48 89 c7             	mov    rdi,rax
  4caac2:	e8 b1 9d 00 00       	call   4d4878
  4caac7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caacb:	48 89 c7             	mov    rdi,rax
  4caace:	e8 f7 f3 fe ff       	call   4b9eca
  4caad3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4caad6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4caada:	48 8d 90 80 a8 12 00 	lea    rdx,[rax+0x12a880]
  4caae1:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4caae5:	48 89 c6             	mov    rsi,rax
  4caae8:	48 89 d7             	mov    rdi,rdx
  4caaeb:	e8 68 a1 00 00       	call   4d4c58
  4caaf0:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4caaf3:	89 10                	mov    DWORD PTR [rax],edx
  4caaf5:	83 7d c4 ff          	cmp    DWORD PTR [rbp-0x3c],0xffffffff
  4caaf9:	75 07                	jne    4cab02
  4caafb:	b8 01 00 00 00       	mov    eax,0x1
  4cab00:	eb 05                	jmp    4cab07
  4cab02:	b8 00 00 00 00       	mov    eax,0x0
  4cab07:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4cab0b:	8b 4d 20             	mov    ecx,DWORD PTR [rbp+0x20]
  4cab0e:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cab11:	8b 75 c4             	mov    esi,DWORD PTR [rbp-0x3c]
  4cab14:	41 89 c0             	mov    r8d,eax
  4cab17:	48 89 df             	mov    rdi,rbx
  4cab1a:	e8 d7 28 0e 00       	call   5ad3f6
  4cab1f:	85 c0                	test   eax,eax
  4cab21:	0f 94 c0             	sete   al
  4cab24:	84 c0                	test   al,al
  4cab26:	74 64                	je     4cab8c
  4cab28:	48 8b 05 99 39 9c 01 	mov    rax,QWORD PTR [rip+0x19c3999]        # 1e8e4c8
  4cab2f:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  4cab32:	8b 75 b4             	mov    esi,DWORD PTR [rbp-0x4c]
  4cab35:	8b 5d b8             	mov    ebx,DWORD PTR [rbp-0x48]
  4cab38:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cab3b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4cab3e:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  4cab41:	41 89 f1             	mov    r9d,esi
  4cab44:	41 89 d8             	mov    r8d,ebx
  4cab47:	89 d1                	mov    ecx,edx
  4cab49:	89 c2                	mov    edx,eax
  4cab4b:	48 8d 35 fe 6e e9 00 	lea    rsi,[rip+0xe96efe]        # 1361a50
  4cab52:	bf 04 00 00 00       	mov    edi,0x4
  4cab57:	b8 00 00 00 00       	mov    eax,0x0
  4cab5c:	e8 3b 57 a9 00       	call   f6029c
  4cab61:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cab65:	48 89 c7             	mov    rdi,rax
  4cab68:	e8 4f 9d 00 00       	call   4d48bc
  4cab6d:	89 c1                	mov    ecx,eax
  4cab6f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cab73:	ba 00 00 00 00       	mov    edx,0x0
  4cab78:	89 ce                	mov    esi,ecx
  4cab7a:	48 89 c7             	mov    rdi,rax
  4cab7d:	e8 a2 f7 ff ff       	call   4ca324
  4cab82:	b8 00 00 00 00       	mov    eax,0x0
  4cab87:	e9 af 06 00 00       	jmp    4cb23b
  4cab8c:	83 7d 20 10          	cmp    DWORD PTR [rbp+0x20],0x10
  4cab90:	74 0d                	je     4cab9f
  4cab92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cab96:	8b 55 20             	mov    edx,DWORD PTR [rbp+0x20]
  4cab99:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  4cab9f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4caba3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4caba9:	83 f8 07             	cmp    eax,0x7
  4cabac:	74 36                	je     4cabe4
  4cabae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cabb2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4cabb8:	83 f8 0d             	cmp    eax,0xd
  4cabbb:	74 27                	je     4cabe4
  4cabbd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cabc1:	48 89 c7             	mov    rdi,rax
  4cabc4:	e8 05 9d 00 00       	call   4d48ce
  4cabc9:	89 c6                	mov    esi,eax
  4cabcb:	48 8b 05 de 23 9c 01 	mov    rax,QWORD PTR [rip+0x19c23de]        # 1e8cfb0
  4cabd2:	48 89 c7             	mov    rdi,rax
  4cabd5:	e8 90 d5 12 00       	call   5f816a
  4cabda:	0f b7 40 7c          	movzx  eax,WORD PTR [rax+0x7c]
  4cabde:	66 83 f8 08          	cmp    ax,0x8
  4cabe2:	75 07                	jne    4cabeb
  4cabe4:	b8 01 00 00 00       	mov    eax,0x1
  4cabe9:	eb 05                	jmp    4cabf0
  4cabeb:	b8 00 00 00 00       	mov    eax,0x0
  4cabf0:	84 c0                	test   al,al
  4cabf2:	74 11                	je     4cac05
  4cabf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cabf8:	be 01 00 00 00       	mov    esi,0x1
  4cabfd:	48 89 c7             	mov    rdi,rax
  4cac00:	e8 5d 3c 10 00       	call   5ce862
  4cac05:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac09:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cac0c:	89 50 74             	mov    DWORD PTR [rax+0x74],edx
  4cac0f:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  4cac13:	7e 25                	jle    4cac3a
  4cac15:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac19:	48 8b 15 48 33 9c 01 	mov    rdx,QWORD PTR [rip+0x19c3348]        # 1e8df68
  4cac20:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  4cac23:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cac26:	48 63 d2             	movsxd rdx,edx
  4cac29:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  4cac30:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  4cac34:	8b 52 0c             	mov    edx,DWORD PTR [rdx+0xc]
  4cac37:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  4cac3a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac3e:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4cac41:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  4cac44:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac48:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4cac4b:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  4cac51:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac55:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4cac58:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  4cac5e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac62:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  4cac65:	89 90 8c 00 00 00    	mov    DWORD PTR [rax+0x8c],edx
  4cac6b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cac6f:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  4cac72:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  4cac78:	83 7d c0 ff          	cmp    DWORD PTR [rbp-0x40],0xffffffff
  4cac7c:	0f 84 b5 05 00 00    	je     4cb237
  4cac82:	83 7d bc ff          	cmp    DWORD PTR [rbp-0x44],0xffffffff
  4cac86:	0f 84 ab 05 00 00    	je     4cb237
  4cac8c:	83 7d b8 ff          	cmp    DWORD PTR [rbp-0x48],0xffffffff
  4cac90:	0f 84 a1 05 00 00    	je     4cb237
  4cac96:	83 7d b4 ff          	cmp    DWORD PTR [rbp-0x4c],0xffffffff
  4cac9a:	0f 84 97 05 00 00    	je     4cb237
  4caca0:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  4caca4:	0f 88 8d 05 00 00    	js     4cb237
  4cacaa:	48 8b 05 b7 32 9c 01 	mov    rax,QWORD PTR [rip+0x19c32b7]        # 1e8df68
  4cacb1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cacb4:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cacb7:	48 98                	cdqe
  4cacb9:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cacc0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cacc4:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4cacc7:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  4cacca:	0f 8e 67 05 00 00    	jle    4cb237
  4cacd0:	48 8b 05 91 32 9c 01 	mov    rax,QWORD PTR [rip+0x19c3291]        # 1e8df68
  4cacd7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cacda:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cacdd:	48 98                	cdqe
  4cacdf:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cace6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cacea:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cacee:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cacf1:	48 98                	cdqe
  4cacf3:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cacfa:	48 01 c2             	add    rdx,rax
  4cacfd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4cad00:	89 c6                	mov    esi,eax
  4cad02:	48 89 d7             	mov    rdi,rdx
  4cad05:	e8 f2 42 20 00       	call   6ceffc
  4cad0a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cad0e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4cad14:	83 f8 04             	cmp    eax,0x4
  4cad17:	0f 85 d1 04 00 00    	jne    4cb1ee
  4cad1d:	48 8b 05 44 32 9c 01 	mov    rax,QWORD PTR [rip+0x19c3244]        # 1e8df68
  4cad24:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cad27:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cad2a:	48 98                	cdqe
  4cad2c:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cad33:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cad37:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cad3b:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cad3e:	48 98                	cdqe
  4cad40:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cad47:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4cad4b:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4cad4e:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cad51:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cad58:	00 00 
  4cad5a:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cad61:	00 
  4cad62:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cad69:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cad6f:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cad75:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cad7a:	89 c6                	mov    esi,eax
  4cad7c:	48 89 df             	mov    rdi,rbx
  4cad7f:	e8 26 75 20 00       	call   6d22aa
  4cad84:	48 85 c0             	test   rax,rax
  4cad87:	0f 85 a3 03 00 00    	jne    4cb130
  4cad8d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4cad90:	8d 50 ff             	lea    edx,[rax-0x1]
  4cad93:	48 8b 05 ce 31 9c 01 	mov    rax,QWORD PTR [rip+0x19c31ce]        # 1e8df68
  4cad9a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4cad9d:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cada0:	48 98                	cdqe
  4cada2:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cada9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cadad:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4cadb1:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cadb4:	48 98                	cdqe
  4cadb6:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cadbd:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  4cadc1:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cadc4:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cadcb:	00 00 
  4cadcd:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cadd4:	00 
  4cadd5:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4caddc:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cade2:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cade8:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4caded:	89 c6                	mov    esi,eax
  4cadef:	48 89 df             	mov    rdi,rbx
  4cadf2:	e8 b3 74 20 00       	call   6d22aa
  4cadf7:	48 85 c0             	test   rax,rax
  4cadfa:	0f 85 30 03 00 00    	jne    4cb130
  4cae00:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4cae03:	8d 50 01             	lea    edx,[rax+0x1]
  4cae06:	48 8b 05 5b 31 9c 01 	mov    rax,QWORD PTR [rip+0x19c315b]        # 1e8df68
  4cae0d:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4cae10:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cae13:	48 98                	cdqe
  4cae15:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cae1c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cae20:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4cae24:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cae27:	48 98                	cdqe
  4cae29:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cae30:	48 8d 1c 01          	lea    rbx,[rcx+rax*1]
  4cae34:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cae37:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cae3e:	00 00 
  4cae40:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cae47:	00 
  4cae48:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cae4f:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cae55:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cae5b:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cae60:	89 c6                	mov    esi,eax
  4cae62:	48 89 df             	mov    rdi,rbx
  4cae65:	e8 40 74 20 00       	call   6d22aa
  4cae6a:	48 85 c0             	test   rax,rax
  4cae6d:	0f 85 bd 02 00 00    	jne    4cb130
  4cae73:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cae76:	8d 70 ff             	lea    esi,[rax-0x1]
  4cae79:	48 8b 05 e8 30 9c 01 	mov    rax,QWORD PTR [rip+0x19c30e8]        # 1e8df68
  4cae80:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cae83:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cae86:	48 98                	cdqe
  4cae88:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cae8f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cae93:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cae97:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cae9a:	48 98                	cdqe
  4cae9c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4caea3:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4caea7:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4caeaa:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4caeb1:	00 00 
  4caeb3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4caeba:	00 
  4caebb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4caec2:	41 b9 00 00 00 00    	mov    r9d,0x0
  4caec8:	41 b8 00 00 00 00    	mov    r8d,0x0
  4caece:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4caed3:	89 c2                	mov    edx,eax
  4caed5:	48 89 df             	mov    rdi,rbx
  4caed8:	e8 cd 73 20 00       	call   6d22aa
  4caedd:	48 85 c0             	test   rax,rax
  4caee0:	0f 85 4a 02 00 00    	jne    4cb130
  4caee6:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4caee9:	8d 50 ff             	lea    edx,[rax-0x1]
  4caeec:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4caeef:	8d 58 ff             	lea    ebx,[rax-0x1]
  4caef2:	48 8b 05 6f 30 9c 01 	mov    rax,QWORD PTR [rip+0x19c306f]        # 1e8df68
  4caef9:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4caefc:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4caeff:	48 98                	cdqe
  4caf01:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4caf08:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4caf0c:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4caf10:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4caf13:	48 98                	cdqe
  4caf15:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4caf1c:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4caf20:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4caf27:	00 00 
  4caf29:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4caf30:	00 
  4caf31:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4caf38:	41 b9 00 00 00 00    	mov    r9d,0x0
  4caf3e:	41 b8 00 00 00 00    	mov    r8d,0x0
  4caf44:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4caf49:	89 de                	mov    esi,ebx
  4caf4b:	48 89 c7             	mov    rdi,rax
  4caf4e:	e8 57 73 20 00       	call   6d22aa
  4caf53:	48 85 c0             	test   rax,rax
  4caf56:	0f 85 d4 01 00 00    	jne    4cb130
  4caf5c:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4caf5f:	8d 50 01             	lea    edx,[rax+0x1]
  4caf62:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4caf65:	8d 58 ff             	lea    ebx,[rax-0x1]
  4caf68:	48 8b 05 f9 2f 9c 01 	mov    rax,QWORD PTR [rip+0x19c2ff9]        # 1e8df68
  4caf6f:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4caf72:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4caf75:	48 98                	cdqe
  4caf77:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4caf7e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4caf82:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4caf86:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4caf89:	48 98                	cdqe
  4caf8b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4caf92:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4caf96:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4caf9d:	00 00 
  4caf9f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cafa6:	00 
  4cafa7:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cafae:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cafb4:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cafba:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cafbf:	89 de                	mov    esi,ebx
  4cafc1:	48 89 c7             	mov    rdi,rax
  4cafc4:	e8 e1 72 20 00       	call   6d22aa
  4cafc9:	48 85 c0             	test   rax,rax
  4cafcc:	0f 85 5e 01 00 00    	jne    4cb130
  4cafd2:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cafd5:	8d 70 01             	lea    esi,[rax+0x1]
  4cafd8:	48 8b 05 89 2f 9c 01 	mov    rax,QWORD PTR [rip+0x19c2f89]        # 1e8df68
  4cafdf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cafe2:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cafe5:	48 98                	cdqe
  4cafe7:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cafee:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4caff2:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4caff6:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4caff9:	48 98                	cdqe
  4caffb:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb002:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4cb006:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4cb009:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cb010:	00 00 
  4cb012:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cb019:	00 
  4cb01a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cb021:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cb027:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb02d:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cb032:	89 c2                	mov    edx,eax
  4cb034:	48 89 df             	mov    rdi,rbx
  4cb037:	e8 6e 72 20 00       	call   6d22aa
  4cb03c:	48 85 c0             	test   rax,rax
  4cb03f:	0f 85 eb 00 00 00    	jne    4cb130
  4cb045:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4cb048:	8d 50 ff             	lea    edx,[rax-0x1]
  4cb04b:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cb04e:	8d 58 01             	lea    ebx,[rax+0x1]
  4cb051:	48 8b 05 10 2f 9c 01 	mov    rax,QWORD PTR [rip+0x19c2f10]        # 1e8df68
  4cb058:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4cb05b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb05e:	48 98                	cdqe
  4cb060:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb067:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cb06b:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4cb06f:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb072:	48 98                	cdqe
  4cb074:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb07b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cb07f:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cb086:	00 00 
  4cb088:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cb08f:	00 
  4cb090:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cb097:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cb09d:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb0a3:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cb0a8:	89 de                	mov    esi,ebx
  4cb0aa:	48 89 c7             	mov    rdi,rax
  4cb0ad:	e8 f8 71 20 00       	call   6d22aa
  4cb0b2:	48 85 c0             	test   rax,rax
  4cb0b5:	75 79                	jne    4cb130
  4cb0b7:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  4cb0ba:	8d 50 01             	lea    edx,[rax+0x1]
  4cb0bd:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cb0c0:	8d 58 01             	lea    ebx,[rax+0x1]
  4cb0c3:	48 8b 05 9e 2e 9c 01 	mov    rax,QWORD PTR [rip+0x19c2e9e]        # 1e8df68
  4cb0ca:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  4cb0cd:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb0d0:	48 98                	cdqe
  4cb0d2:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb0d9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cb0dd:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  4cb0e1:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb0e4:	48 98                	cdqe
  4cb0e6:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb0ed:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cb0f1:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  4cb0f8:	00 00 
  4cb0fa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  4cb101:	00 
  4cb102:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  4cb109:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cb10f:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb115:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  4cb11a:	89 de                	mov    esi,ebx
  4cb11c:	48 89 c7             	mov    rdi,rax
  4cb11f:	e8 86 71 20 00       	call   6d22aa
  4cb124:	48 85 c0             	test   rax,rax
  4cb127:	75 07                	jne    4cb130
  4cb129:	b8 01 00 00 00       	mov    eax,0x1
  4cb12e:	eb 05                	jmp    4cb135
  4cb130:	b8 00 00 00 00       	mov    eax,0x0
  4cb135:	84 c0                	test   al,al
  4cb137:	74 5c                	je     4cb195
  4cb139:	48 8b 05 28 2e 9c 01 	mov    rax,QWORD PTR [rip+0x19c2e28]        # 1e8df68
  4cb140:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cb143:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb146:	48 98                	cdqe
  4cb148:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb14f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cb153:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cb157:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb15a:	48 98                	cdqe
  4cb15c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb163:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4cb167:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4cb16a:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cb16d:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb173:	b9 02 00 00 00       	mov    ecx,0x2
  4cb178:	89 c6                	mov    esi,eax
  4cb17a:	48 89 df             	mov    rdi,rbx
  4cb17d:	e8 34 49 20 00       	call   6cfab6
  4cb182:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cb186:	c7 80 54 13 00 00 00 	mov    DWORD PTR [rax+0x1354],0x0
  4cb18d:	00 00 00 
  4cb190:	e9 a2 00 00 00       	jmp    4cb237
  4cb195:	48 8b 05 cc 2d 9c 01 	mov    rax,QWORD PTR [rip+0x19c2dcc]        # 1e8df68
  4cb19c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cb19f:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb1a2:	48 98                	cdqe
  4cb1a4:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb1ab:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cb1af:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cb1b3:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb1b6:	48 98                	cdqe
  4cb1b8:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb1bf:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4cb1c3:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4cb1c6:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cb1c9:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb1cf:	b9 00 00 00 00       	mov    ecx,0x0
  4cb1d4:	89 c6                	mov    esi,eax
  4cb1d6:	48 89 df             	mov    rdi,rbx
  4cb1d9:	e8 d8 48 20 00       	call   6cfab6
  4cb1de:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cb1e2:	c7 80 54 13 00 00 01 	mov    DWORD PTR [rax+0x1354],0x1
  4cb1e9:	00 00 00 
  4cb1ec:	eb 49                	jmp    4cb237
  4cb1ee:	48 8b 05 73 2d 9c 01 	mov    rax,QWORD PTR [rip+0x19c2d73]        # 1e8df68
  4cb1f5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cb1f8:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb1fb:	48 98                	cdqe
  4cb1fd:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb204:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cb208:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  4cb20c:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb20f:	48 98                	cdqe
  4cb211:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  4cb218:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  4cb21c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  4cb21f:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cb222:	41 b8 00 00 00 00    	mov    r8d,0x0
  4cb228:	b9 00 00 00 00       	mov    ecx,0x0
  4cb22d:	89 c6                	mov    esi,eax
  4cb22f:	48 89 df             	mov    rdi,rbx
  4cb232:	e8 7f 48 20 00       	call   6cfab6
  4cb237:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cb23b:	48                   	rex.W


<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cb242:
  4cb242:	55                   	push   rbp
  4cb243:	48 89 e5             	mov    rbp,rsp
  4cb246:	53                   	push   rbx
  4cb247:	48 83 ec 68          	sub    rsp,0x68
  4cb24b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4cb24f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4cb252:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  4cb255:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  4cb258:	44 89 45 b8          	mov    DWORD PTR [rbp-0x48],r8d
  4cb25c:	44 89 4d b4          	mov    DWORD PTR [rbp-0x4c],r9d
  4cb260:	48 8b 05 01 2d 9c 01 	mov    rax,QWORD PTR [rip+0x19c2d01]        # 1e8df68
  4cb267:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cb26a:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  4cb26d:	48 98                	cdqe
  4cb26f:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  4cb276:	48 8d 3c 02          	lea    rdi,[rdx+rax*1]
  4cb27a:	4c 8d 45 dc          	lea    r8,[rbp-0x24]
  4cb27e:	48 8d 75 e0          	lea    rsi,[rbp-0x20]
  4cb282:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  4cb286:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4cb289:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cb28c:	48 8d 5d d4          	lea    rbx,[rbp-0x2c]
  4cb290:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  4cb295:	48 8d 5d d8          	lea    rbx,[rbp-0x28]
  4cb299:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  4cb29d:	4d 89 c1             	mov    r9,r8
  4cb2a0:	49 89 f0             	mov    r8,rsi
  4cb2a3:	89 c6                	mov    esi,eax
  4cb2a5:	e8 34 e8 20 00       	call   6d9ade
  4cb2aa:	8b 7d d4             	mov    edi,DWORD PTR [rbp-0x2c]
  4cb2ad:	8b 75 d8             	mov    esi,DWORD PTR [rbp-0x28]
  4cb2b0:	44 8b 4d dc          	mov    r9d,DWORD PTR [rbp-0x24]
  4cb2b4:	44 8b 55 e0          	mov    r10d,DWORD PTR [rbp-0x20]
  4cb2b8:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  4cb2bb:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  4cb2be:	8b 5d c4             	mov    ebx,DWORD PTR [rbp-0x3c]
  4cb2c1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cb2c5:	44 8b 45 b4          	mov    r8d,DWORD PTR [rbp-0x4c]
  4cb2c9:	44 89 44 24 10       	mov    DWORD PTR [rsp+0x10],r8d
  4cb2ce:	89 7c 24 08          	mov    DWORD PTR [rsp+0x8],edi
  4cb2d2:	89 34 24             	mov    DWORD PTR [rsp],esi
  4cb2d5:	45 89 d0             	mov    r8d,r10d
  4cb2d8:	89 de                	mov    esi,ebx
  4cb2da:	48 89 c7             	mov    rdi,rax
  4cb2dd:	e8 14 f7 ff ff       	call   4ca9f6
  4cb2e2:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4cb2e6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cb2ea:	48 83 c4 68          	add    rsp,0x68
  4cb2ee:	5b                   	pop    rbx
  4cb2ef:	c9                   	leave
  4cb2f0:	c3                   	ret
  4cb2f1:	90                   	nop
