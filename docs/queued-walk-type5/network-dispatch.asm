
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663a7a <_ZN16KProtocolProcessD1Ev@@Base+0xa>:
  663a7a:	55                   	push   rbp
  663a7b:	48 89 e5             	mov    rbp,rsp
  663a7e:	53                   	push   rbx
  663a7f:	48 83 ec 38          	sub    rsp,0x38
  663a83:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  663a87:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  663a8a:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  663a8e:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  663a91:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  663a96:	74 16                	je     663aae <_ZN16KProtocolProcessD1Ev@@Base+0x3e>
  663a98:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663a9c:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  663a9f:	3c 1f                	cmp    al,0x1f
  663aa1:	76 0b                	jbe    663aae <_ZN16KProtocolProcessD1Ev@@Base+0x3e>
  663aa3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663aa7:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  663aaa:	3c 73                	cmp    al,0x73
  663aac:	76 48                	jbe    663af6 <_ZN16KProtocolProcessD1Ev@@Base+0x86>
  663aae:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  663ab3:	74 0c                	je     663ac1 <_ZN16KProtocolProcessD1Ev@@Base+0x51>
  663ab5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663ab9:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  663abc:	0f b6 c0             	movzx  eax,al
  663abf:	eb 05                	jmp    663ac6 <_ZN16KProtocolProcessD1Ev@@Base+0x56>
  663ac1:	b8 ff ff ff ff       	mov    eax,0xffffffff
  663ac6:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  663ac9:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  663acc:	41 89 c9             	mov    r9d,ecx
  663acf:	41 89 d0             	mov    r8d,edx
  663ad2:	89 c1                	mov    ecx,eax
  663ad4:	48 8d 15 ae 94 d4 00 	lea    rdx,[rip+0xd494ae]        # 13acf89 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x49a89>
  663adb:	48 8d 35 fe 6c d4 00 	lea    rsi,[rip+0xd46cfe]        # 13aa7e0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x472e0>
  663ae2:	bf 03 00 00 01       	mov    edi,0x1000003
  663ae7:	b8 00 00 00 00       	mov    eax,0x0
  663aec:	e8 ab c7 8f 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  663af1:	e9 d7 00 00 00       	jmp    663bcd <_ZN16KProtocolProcessD1Ev@@Base+0x15d>
  663af6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  663afa:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  663afd:	88 45 ef             	mov    BYTE PTR [rbp-0x11],al
  663b00:	0f b6 55 ef          	movzx  edx,BYTE PTR [rbp-0x11]
  663b04:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663b08:	48 63 d2             	movsxd rdx,edx
  663b0b:	48 c1 e2 04          	shl    rdx,0x4
  663b0f:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  663b13:	48 85 c0             	test   rax,rax
  663b16:	0f 84 b1 00 00 00    	je     663bcd <_ZN16KProtocolProcessD1Ev@@Base+0x15d>
  663b1c:	e8 2f 47 a6 00       	call   10c8250 <_ZN8CryptoPP18PK_SignatureScheme11KeyTooShortD1Ev@@Base+0x10fca>
  663b21:	84 c0                	test   al,al
  663b23:	0f 94 c0             	sete   al
  663b26:	84 c0                	test   al,al
  663b28:	0f 85 9e 00 00 00    	jne    663bcc <_ZN16KProtocolProcessD1Ev@@Base+0x15c>
  663b2e:	0f b6 55 ef          	movzx  edx,BYTE PTR [rbp-0x11]
  663b32:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663b36:	48 63 d2             	movsxd rdx,edx
  663b39:	48 c1 e2 04          	shl    rdx,0x4
  663b3d:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  663b41:	83 e0 01             	and    eax,0x1
  663b44:	84 c0                	test   al,al
  663b46:	74 40                	je     663b88 <_ZN16KProtocolProcessD1Ev@@Base+0x118>
  663b48:	0f b6 55 ef          	movzx  edx,BYTE PTR [rbp-0x11]
  663b4c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663b50:	48 63 d2             	movsxd rdx,edx
  663b53:	48 c1 e2 04          	shl    rdx,0x4
  663b57:	48 01 d0             	add    rax,rdx
  663b5a:	48 83 c0 08          	add    rax,0x8
  663b5e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  663b61:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  663b65:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  663b68:	0f b6 4d ef          	movzx  ecx,BYTE PTR [rbp-0x11]
  663b6c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663b70:	48 63 c9             	movsxd rcx,ecx
  663b73:	48 c1 e1 04          	shl    rcx,0x4
  663b77:	48 8b 04 01          	mov    rax,QWORD PTR [rcx+rax*1]
  663b7b:	48 83 e8 01          	sub    rax,0x1
  663b7f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  663b83:	48 8b 00             	mov    rax,QWORD PTR [rax]
  663b86:	eb 13                	jmp    663b9b <_ZN16KProtocolProcessD1Ev@@Base+0x12b>
  663b88:	0f b6 55 ef          	movzx  edx,BYTE PTR [rbp-0x11]
  663b8c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  663b90:	48 63 d2             	movsxd rdx,edx
  663b93:	48 c1 e2 04          	shl    rdx,0x4
  663b97:	48 8b 04 02          	mov    rax,QWORD PTR [rdx+rax*1]
  663b9b:	0f b6 4d ef          	movzx  ecx,BYTE PTR [rbp-0x11]
  663b9f:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  663ba3:	48 63 c9             	movsxd rcx,ecx
  663ba6:	48 c1 e1 04          	shl    rcx,0x4
  663baa:	48 01 ca             	add    rdx,rcx
  663bad:	48 83 c2 08          	add    rdx,0x8
  663bb1:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  663bb4:	48 89 d3             	mov    rbx,rdx
  663bb7:	48 03 5d d8          	add    rbx,QWORD PTR [rbp-0x28]
  663bbb:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  663bbe:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  663bc2:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  663bc5:	48 89 df             	mov    rdi,rbx
  663bc8:	ff d0                	call   rax
  663bca:	eb 01                	jmp    663bcd <_ZN16KProtocolProcessD1Ev@@Base+0x15d>
  663bcc:	90                   	nop
  663bcd:	48 83 c4 38          	add    rsp,0x38
  663bd1:	5b                   	pop    rbx
  663bd2:	c9                   	leave
  663bd3:	c3                   	ret
