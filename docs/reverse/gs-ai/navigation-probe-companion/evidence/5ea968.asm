
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ea968:
  5ea968:	55                   	push   rbp
  5ea969:	48 89 e5             	mov    rbp,rsp
  5ea96c:	53                   	push   rbx
  5ea96d:	48 83 ec 58          	sub    rsp,0x58
  5ea971:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5ea975:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  5ea978:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  5ea97b:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  5ea97e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea982:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ea985:	48 83 c0 70          	add    rax,0x70
  5ea989:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5ea98d:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ea990:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  5ea993:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  5ea996:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  5ea999:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ea99d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ea9a0:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  5ea9a4:	48 8d 4d c4          	lea    rcx,[rbp-0x3c]
  5ea9a8:	48 89 ce             	mov    rsi,rcx
  5ea9ab:	48 89 c7             	mov    rdi,rax
  5ea9ae:	e8 d7 52 01 00       	call   5ffc8a
  5ea9b3:	8b 5d c0             	mov    ebx,DWORD PTR [rbp-0x40]
  5ea9b6:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  5ea9b9:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5ea9bc:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  5ea9bf:	89 de                	mov    esi,ebx
  5ea9c1:	89 c7                	mov    edi,eax
  5ea9c3:	e8 b9 c3 f2 ff       	call   516d81
  5ea9c8:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ea9cb:	c7 45 dc 64 00 00 00 	mov    DWORD PTR [rbp-0x24],0x64
  5ea9d2:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  5ea9d9:	e9 bf 00 00 00       	jmp    5eaa9d
  5ea9de:	83 45 e0 1f          	add    DWORD PTR [rbp-0x20],0x1f
  5ea9e2:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5ea9e5:	be 40 00 00 00       	mov    esi,0x40
  5ea9ea:	89 c7                	mov    edi,eax
  5ea9ec:	e8 8d ce fe ff       	call   5d787e
  5ea9f1:	0f af 45 e0          	imul   eax,DWORD PTR [rbp-0x20]
  5ea9f5:	c1 f8 0a             	sar    eax,0xa
  5ea9f8:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5ea9fb:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5ea9fe:	be 40 00 00 00       	mov    esi,0x40
  5eaa03:	89 c7                	mov    edi,eax
  5eaa05:	e8 4a ce fe ff       	call   5d7854
  5eaa0a:	0f af 45 e0          	imul   eax,DWORD PTR [rbp-0x20]
  5eaa0e:	c1 f8 0a             	sar    eax,0xa
  5eaa11:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5eaa14:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5eaa17:	89 c2                	mov    edx,eax
  5eaa19:	03 55 e8             	add    edx,DWORD PTR [rbp-0x18]
  5eaa1c:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  5eaa1f:	03 45 e4             	add    eax,DWORD PTR [rbp-0x1c]
  5eaa22:	48 8b 0d 3f 35 8a 01 	mov    rcx,QWORD PTR [rip+0x18a353f]        # 1e8df68
  5eaa29:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5eaa2c:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  5eaa30:	48 8b 09             	mov    rcx,QWORD PTR [rcx]
  5eaa33:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5eaa36:	48 63 c9             	movsxd rcx,ecx
  5eaa39:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5eaa40:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5eaa44:	89 c6                	mov    esi,eax
  5eaa46:	48 89 cf             	mov    rdi,rcx
  5eaa49:	e8 50 f2 0e 00       	call   6d9c9e
  5eaa4e:	0f b6 c0             	movzx  eax,al
  5eaa51:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5eaa54:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5eaa57:	3b 45 ac             	cmp    eax,DWORD PTR [rbp-0x54]
  5eaa5a:	75 07                	jne    5eaa63
  5eaa5c:	b8 00 00 00 00       	mov    eax,0x0
  5eaa61:	eb 56                	jmp    5eaab9
  5eaa63:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5eaa66:	89 c2                	mov    edx,eax
  5eaa68:	03 55 e8             	add    edx,DWORD PTR [rbp-0x18]
  5eaa6b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  5eaa6e:	89 c3                	mov    ebx,eax
  5eaa70:	03 5d e4             	add    ebx,DWORD PTR [rbp-0x1c]
  5eaa73:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  5eaa76:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  5eaa79:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5eaa7d:	41 b9 1f 00 00 00    	mov    r9d,0x1f
  5eaa83:	41 89 f0             	mov    r8d,esi
  5eaa86:	89 de                	mov    esi,ebx
  5eaa88:	48 89 c7             	mov    rdi,rax
  5eaa8b:	e8 60 fb ff ff       	call   5ea5f0
  5eaa90:	85 c0                	test   eax,eax
  5eaa92:	0f 94 c0             	sete   al
  5eaa95:	84 c0                	test   al,al
  5eaa97:	75 15                	jne    5eaaae
  5eaa99:	83 6d dc 01          	sub    DWORD PTR [rbp-0x24],0x1
  5eaa9d:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5eaaa1:	0f 9f c0             	setg   al
  5eaaa4:	84 c0                	test   al,al
  5eaaa6:	0f 85 32 ff ff ff    	jne    5ea9de
  5eaaac:	eb 01                	jmp    5eaaaf
  5eaaae:	90                   	nop
  5eaaaf:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5eaab3:	0f 9f c0             	setg   al
  5eaab6:	0f b6 c0             	movzx  eax,al
  5eaab9:	48 83 c4 58          	add    rsp,0x58
  5eaabd:	5b                   	pop    rbx
  5eaabe:	c9                   	leave
  5eaabf:	c3                   	ret
