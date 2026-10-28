
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae9ee:
  5ae9ee:	55                   	push   rbp
  5ae9ef:	48 89 e5             	mov    rbp,rsp
  5ae9f2:	53                   	push   rbx
  5ae9f3:	48 83 ec 78          	sub    rsp,0x78
  5ae9f7:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  5ae9fb:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  5ae9ff:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aea03:	8b 00                	mov    eax,DWORD PTR [rax]
  5aea05:	83 f8 08             	cmp    eax,0x8
  5aea08:	74 0b                	je     5aea15
  5aea0a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aea0e:	8b 00                	mov    eax,DWORD PTR [rax]
  5aea10:	83 f8 09             	cmp    eax,0x9
  5aea13:	75 45                	jne    5aea5a
  5aea15:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aea19:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aea20:	48 0f bf c0          	movsx  rax,ax
  5aea24:	48 89 c2             	mov    rdx,rax
  5aea27:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aea2b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aea32:	41 b9 01 00 00 00    	mov    r9d,0x1
  5aea38:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aea3e:	b9 00 00 00 00       	mov    ecx,0x0
  5aea43:	be 08 00 00 00       	mov    esi,0x8
  5aea48:	48 89 c7             	mov    rdi,rax
  5aea4b:	e8 60 c7 ff ff       	call   5ab1b0
  5aea50:	b8 01 00 00 00       	mov    eax,0x1
  5aea55:	e9 6b 09 00 00       	jmp    5af3c5
  5aea5a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aea5e:	8b 00                	mov    eax,DWORD PTR [rax]
  5aea60:	83 f8 12             	cmp    eax,0x12
  5aea63:	75 45                	jne    5aeaaa
  5aea65:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aea69:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aea70:	48 0f bf c0          	movsx  rax,ax
  5aea74:	48 89 c2             	mov    rdx,rax
  5aea77:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aea7b:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aea82:	41 b9 01 00 00 00    	mov    r9d,0x1
  5aea88:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aea8e:	b9 00 00 00 00       	mov    ecx,0x0
  5aea93:	be 08 00 00 00       	mov    esi,0x8
  5aea98:	48 89 c7             	mov    rdi,rax
  5aea9b:	e8 10 c7 ff ff       	call   5ab1b0
  5aeaa0:	b8 01 00 00 00       	mov    eax,0x1
  5aeaa5:	e9 1b 09 00 00       	jmp    5af3c5
  5aeaaa:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeaae:	8b 00                	mov    eax,DWORD PTR [rax]
  5aeab0:	83 f8 18             	cmp    eax,0x18
  5aeab3:	74 0b                	je     5aeac0
  5aeab5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeab9:	8b 00                	mov    eax,DWORD PTR [rax]
  5aeabb:	83 f8 19             	cmp    eax,0x19
  5aeabe:	75 6b                	jne    5aeb2b
  5aeac0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeac4:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aeacb:	98                   	cwde
  5aeacc:	89 c6                	mov    esi,eax
  5aeace:	48 8b 05 4b ee 8d 01 	mov    rax,QWORD PTR [rip+0x18dee4b]        # 1e8d920
  5aead5:	48 89 c7             	mov    rdi,rax
  5aead8:	e8 73 87 02 00       	call   5d7250
  5aeadd:	85 c0                	test   eax,eax
  5aeadf:	0f 95 c0             	setne  al
  5aeae2:	84 c0                	test   al,al
  5aeae4:	74 45                	je     5aeb2b
  5aeae6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeaea:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aeaf1:	48 0f bf c0          	movsx  rax,ax
  5aeaf5:	48 89 c2             	mov    rdx,rax
  5aeaf8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeafc:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aeb03:	41 b9 01 00 00 00    	mov    r9d,0x1
  5aeb09:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aeb0f:	b9 00 00 00 00       	mov    ecx,0x0
  5aeb14:	be 08 00 00 00       	mov    esi,0x8
  5aeb19:	48 89 c7             	mov    rdi,rax
  5aeb1c:	e8 8f c6 ff ff       	call   5ab1b0
  5aeb21:	b8 01 00 00 00       	mov    eax,0x1
  5aeb26:	e9 9a 08 00 00       	jmp    5af3c5
  5aeb2b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeb2f:	8b 00                	mov    eax,DWORD PTR [rax]
  5aeb31:	83 f8 03             	cmp    eax,0x3
  5aeb34:	75 47                	jne    5aeb7d
  5aeb36:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeb3a:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aeb3d:	25 ff ff 00 00       	and    eax,0xffff
  5aeb42:	89 c6                	mov    esi,eax
  5aeb44:	48 8b 05 d5 ed 8d 01 	mov    rax,QWORD PTR [rip+0x18dedd5]        # 1e8d920
  5aeb4b:	48 89 c7             	mov    rdi,rax
  5aeb4e:	e8 fd 86 02 00       	call   5d7250
  5aeb53:	83 f8 14             	cmp    eax,0x14
  5aeb56:	75 25                	jne    5aeb7d
  5aeb58:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeb5c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aeb62:	be a8 00 00 00       	mov    esi,0xa8
  5aeb67:	48 89 c7             	mov    rdi,rax
  5aeb6a:	e8 cb 5c f2 ff       	call   4d483a
  5aeb6f:	83 e0 02             	and    eax,0x2
  5aeb72:	85 c0                	test   eax,eax
  5aeb74:	74 07                	je     5aeb7d
  5aeb76:	b8 01 00 00 00       	mov    eax,0x1
  5aeb7b:	eb 05                	jmp    5aeb82
  5aeb7d:	b8 00 00 00 00       	mov    eax,0x0
  5aeb82:	84 c0                	test   al,al
  5aeb84:	74 1c                	je     5aeba2
  5aeb86:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeb8a:	48 05 4c 14 00 00    	add    rax,0x144c
  5aeb90:	48 89 c7             	mov    rdi,rax
  5aeb93:	e8 34 bf 02 00       	call   5daacc
  5aeb98:	b8 00 00 00 00       	mov    eax,0x0
  5aeb9d:	e9 23 08 00 00       	jmp    5af3c5
  5aeba2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeba6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aebac:	83 f8 07             	cmp    eax,0x7
  5aebaf:	0f 85 2e 01 00 00    	jne    5aece3
  5aebb5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aebb9:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5aebbf:	85 c0                	test   eax,eax
  5aebc1:	0f 8e 1c 01 00 00    	jle    5aece3
  5aebc7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aebcb:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  5aebd1:	85 c0                	test   eax,eax
  5aebd3:	0f 8e 0a 01 00 00    	jle    5aece3
  5aebd9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aebdd:	8b 00                	mov    eax,DWORD PTR [rax]
  5aebdf:	83 f8 1b             	cmp    eax,0x1b
  5aebe2:	0f 84 fb 00 00 00    	je     5aece3
  5aebe8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aebec:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5aebf2:	48 8b 05 cf f8 8d 01 	mov    rax,QWORD PTR [rip+0x18df8cf]        # 1e8e4c8
  5aebf9:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aec00:	89 d6                	mov    esi,edx
  5aec02:	48 89 c7             	mov    rdi,rax
  5aec05:	e8 24 c8 f0 ff       	call   4bb42e
  5aec0a:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5aec0e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aec12:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aec18:	48 8b 05 a9 f8 8d 01 	mov    rax,QWORD PTR [rip+0x18df8a9]        # 1e8e4c8
  5aec1f:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5aec26:	89 d6                	mov    esi,edx
  5aec28:	48 89 c7             	mov    rdi,rax
  5aec2b:	e8 50 52 f4 ff       	call   4f3e80
  5aec30:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5aec34:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  5aec39:	74 42                	je     5aec7d
  5aec3b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aec3f:	48 89 c7             	mov    rdi,rax
  5aec42:	e8 83 b2 f0 ff       	call   4b9eca
  5aec47:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5aec4b:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5aec51:	39 d0                	cmp    eax,edx
  5aec53:	75 28                	jne    5aec7d
  5aec55:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5aec5a:	74 21                	je     5aec7d
  5aec5c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aec60:	48 89 c7             	mov    rdi,rax
  5aec63:	e8 62 b2 f0 ff       	call   4b9eca
  5aec68:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5aec6c:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5aec72:	39 d0                	cmp    eax,edx
  5aec74:	75 07                	jne    5aec7d
  5aec76:	b8 01 00 00 00       	mov    eax,0x1
  5aec7b:	eb 05                	jmp    5aec82
  5aec7d:	b8 00 00 00 00       	mov    eax,0x0
  5aec82:	84 c0                	test   al,al
  5aec84:	74 5d                	je     5aece3
  5aec86:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aec8a:	be 1c 00 00 00       	mov    esi,0x1c
  5aec8f:	48 89 c7             	mov    rdi,rax
  5aec92:	e8 6f 5c f2 ff       	call   4d4906
  5aec97:	85 c0                	test   eax,eax
  5aec99:	74 23                	je     5aecbe
  5aec9b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aec9f:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5aeca5:	89 c3                	mov    ebx,eax
  5aeca7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aecab:	48 89 c7             	mov    rdi,rax
  5aecae:	e8 17 b2 f0 ff       	call   4b9eca
  5aecb3:	39 c3                	cmp    ebx,eax
  5aecb5:	75 07                	jne    5aecbe
  5aecb7:	b8 01 00 00 00       	mov    eax,0x1
  5aecbc:	eb 05                	jmp    5aecc3
  5aecbe:	b8 00 00 00 00       	mov    eax,0x0
  5aecc3:	84 c0                	test   al,al
  5aecc5:	74 1c                	je     5aece3
  5aecc7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeccb:	48 05 4c 14 00 00    	add    rax,0x144c
  5aecd1:	48 89 c7             	mov    rdi,rax
  5aecd4:	e8 f3 bd 02 00       	call   5daacc
  5aecd9:	b8 00 00 00 00       	mov    eax,0x0
  5aecde:	e9 e2 06 00 00       	jmp    5af3c5
  5aece3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aece7:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aeced:	83 f8 15             	cmp    eax,0x15
  5aecf0:	0f 87 eb 05 00 00    	ja     5af2e1
  5aecf6:	89 c0                	mov    eax,eax
  5aecf8:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  5aecff:	00 
  5aed00:	48 8d 05 89 8a dd 00 	lea    rax,[rip+0xdd8a89]        # 1387790
  5aed07:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  5aed0a:	48 63 d0             	movsxd rdx,eax
  5aed0d:	48 8d 05 7c 8a dd 00 	lea    rax,[rip+0xdd8a7c]        # 1387790
  5aed14:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5aed18:	ff e0                	jmp    rax
  5aed1a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed1e:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed20:	83 f8 0a             	cmp    eax,0xa
  5aed23:	74 15                	je     5aed3a
  5aed25:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed29:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed2b:	83 f8 0b             	cmp    eax,0xb
  5aed2e:	74 0a                	je     5aed3a
  5aed30:	b8 00 00 00 00       	mov    eax,0x0
  5aed35:	e9 8b 06 00 00       	jmp    5af3c5
  5aed3a:	b8 00 00 00 00       	mov    eax,0x0
  5aed3f:	e9 81 06 00 00       	jmp    5af3c5
  5aed44:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed48:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed4a:	83 f8 03             	cmp    eax,0x3
  5aed4d:	74 5c                	je     5aedab
  5aed4f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed53:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed55:	83 f8 0e             	cmp    eax,0xe
  5aed58:	74 51                	je     5aedab
  5aed5a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed5e:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed60:	83 f8 02             	cmp    eax,0x2
  5aed63:	74 46                	je     5aedab
  5aed65:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed69:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed6b:	83 f8 13             	cmp    eax,0x13
  5aed6e:	74 3b                	je     5aedab
  5aed70:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed74:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed76:	83 f8 14             	cmp    eax,0x14
  5aed79:	74 30                	je     5aedab
  5aed7b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed7f:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed81:	83 f8 11             	cmp    eax,0x11
  5aed84:	74 25                	je     5aedab
  5aed86:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed8a:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed8c:	83 f8 0f             	cmp    eax,0xf
  5aed8f:	74 1a                	je     5aedab
  5aed91:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aed95:	8b 00                	mov    eax,DWORD PTR [rax]
  5aed97:	83 f8 04             	cmp    eax,0x4
  5aed9a:	74 0f                	je     5aedab
  5aed9c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeda0:	8b 00                	mov    eax,DWORD PTR [rax]
  5aeda2:	83 f8 1b             	cmp    eax,0x1b
  5aeda5:	0f 85 2c 05 00 00    	jne    5af2d7
  5aedab:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aedaf:	48 05 4c 14 00 00    	add    rax,0x144c
  5aedb5:	48 89 c7             	mov    rdi,rax
  5aedb8:	e8 0f bd 02 00       	call   5daacc
  5aedbd:	b8 00 00 00 00       	mov    eax,0x0
  5aedc2:	e9 fe 05 00 00       	jmp    5af3c5
  5aedc7:	b8 00 00 00 00       	mov    eax,0x0
  5aedcc:	e9 f4 05 00 00       	jmp    5af3c5
  5aedd1:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aedd5:	8b 00                	mov    eax,DWORD PTR [rax]
  5aedd7:	83 f8 03             	cmp    eax,0x3
  5aedda:	0f 85 c8 02 00 00    	jne    5af0a8
  5aede0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aede4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aede7:	25 ff ff 00 00       	and    eax,0xffff
  5aedec:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5aedef:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aedf3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aedf6:	c1 f8 10             	sar    eax,0x10
  5aedf9:	25 ff 00 00 00       	and    eax,0xff
  5aedfe:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  5aee01:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5aee04:	89 c6                	mov    esi,eax
  5aee06:	48 8b 05 13 eb 8d 01 	mov    rax,QWORD PTR [rip+0x18deb13]        # 1e8d920
  5aee0d:	48 89 c7             	mov    rdi,rax
  5aee10:	e8 3b 84 02 00       	call   5d7250
  5aee15:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  5aee18:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aee1c:	48 89 c7             	mov    rdi,rax
  5aee1f:	e8 d4 86 02 00       	call   5d74f8
  5aee24:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5aee28:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  5aee2b:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  5aee2e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5aee34:	b9 00 00 00 00       	mov    ecx,0x0
  5aee39:	89 c6                	mov    esi,eax
  5aee3b:	48 8b 05 de ea 8d 01 	mov    rax,QWORD PTR [rip+0x18deade]        # 1e8d920
  5aee42:	48 89 c7             	mov    rdi,rax
  5aee45:	e8 f6 12 11 00       	call   6c0140
  5aee4a:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5aee4e:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5aee53:	75 0a                	jne    5aee5f
  5aee55:	b8 00 00 00 00       	mov    eax,0x0
  5aee5a:	e9 66 05 00 00       	jmp    5af3c5
  5aee5f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5aee63:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aee66:	48 83 c0 10          	add    rax,0x10
  5aee6a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aee6d:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5aee71:	be 1a 00 00 00       	mov    esi,0x1a
  5aee76:	48 89 d7             	mov    rdi,rdx
  5aee79:	ff d0                	call   rax
  5aee7b:	83 e0 04             	and    eax,0x4
  5aee7e:	85 c0                	test   eax,eax
  5aee80:	0f 95 c0             	setne  al
  5aee83:	84 c0                	test   al,al
  5aee85:	74 61                	je     5aeee8
  5aee87:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aee8b:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aee8e:	48 98                	cdqe
  5aee90:	48 89 c3             	mov    rbx,rax
  5aee93:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aee97:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5aee9a:	48 98                	cdqe
  5aee9c:	48 89 c1             	mov    rcx,rax
  5aee9f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5aeea3:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5aeea6:	48 98                	cdqe
  5aeea8:	48 89 c2             	mov    rdx,rax
  5aeeab:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeeaf:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aeeb6:	41 b9 01 00 00 00    	mov    r9d,0x1
  5aeebc:	49 89 d8             	mov    r8,rbx
  5aeebf:	be 14 00 00 00       	mov    esi,0x14
  5aeec4:	48 89 c7             	mov    rdi,rax
  5aeec7:	e8 e4 c2 ff ff       	call   5ab1b0
  5aeecc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeed0:	48 05 4c 14 00 00    	add    rax,0x144c
  5aeed6:	48 89 c7             	mov    rdi,rax
  5aeed9:	e8 ee bb 02 00       	call   5daacc
  5aeede:	b8 00 00 00 00       	mov    eax,0x0
  5aeee3:	e9 dd 04 00 00       	jmp    5af3c5
  5aeee8:	83 7d c4 17          	cmp    DWORD PTR [rbp-0x3c],0x17
  5aeeec:	0f 85 89 00 00 00    	jne    5aef7b
  5aeef2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeef6:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aeefd:	98                   	cwde
  5aeefe:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  5aef01:	75 78                	jne    5aef7b
  5aef03:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aef07:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aef0e:	98                   	cwde
  5aef0f:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5aef13:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5aef1a:	89 c6                	mov    esi,eax
  5aef1c:	48 89 d7             	mov    rdi,rdx
  5aef1f:	e8 a8 c6 05 00       	call   60b5cc
  5aef24:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aef28:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aef2f:	48 0f bf c0          	movsx  rax,ax
  5aef33:	48 89 c2             	mov    rdx,rax
  5aef36:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aef3a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aef41:	41 b9 01 00 00 00    	mov    r9d,0x1
  5aef47:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aef4d:	b9 00 00 00 00       	mov    ecx,0x0
  5aef52:	be 08 00 00 00       	mov    esi,0x8
  5aef57:	48 89 c7             	mov    rdi,rax
  5aef5a:	e8 51 c2 ff ff       	call   5ab1b0
  5aef5f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aef63:	48 05 4c 14 00 00    	add    rax,0x144c
  5aef69:	48 89 c7             	mov    rdi,rax
  5aef6c:	e8 5b bb 02 00       	call   5daacc
  5aef71:	b8 00 00 00 00       	mov    eax,0x0
  5aef76:	e9 4a 04 00 00       	jmp    5af3c5
  5aef7b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5aef80:	74 59                	je     5aefdb
  5aef82:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aef86:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5aef8d:	98                   	cwde
  5aef8e:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  5aef91:	75 48                	jne    5aefdb
  5aef93:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5aef97:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aef9a:	48 83 c0 10          	add    rax,0x10
  5aef9e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aefa1:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5aefa5:	be 13 00 00 00       	mov    esi,0x13
  5aefaa:	48 89 d7             	mov    rdi,rdx
  5aefad:	ff d0                	call   rax
  5aefaf:	85 c0                	test   eax,eax
  5aefb1:	7e 28                	jle    5aefdb
  5aefb3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5aefb7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aefba:	48 83 c0 10          	add    rax,0x10
  5aefbe:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aefc1:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5aefc5:	be 14 00 00 00       	mov    esi,0x14
  5aefca:	48 89 d7             	mov    rdi,rdx
  5aefcd:	ff d0                	call   rax
  5aefcf:	83 f8 01             	cmp    eax,0x1
  5aefd2:	75 07                	jne    5aefdb
  5aefd4:	b8 01 00 00 00       	mov    eax,0x1
  5aefd9:	eb 05                	jmp    5aefe0
  5aefdb:	b8 00 00 00 00       	mov    eax,0x0
  5aefe0:	84 c0                	test   al,al
  5aefe2:	74 79                	je     5af05d
  5aefe4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aefe8:	48 89 c7             	mov    rdi,rax
  5aefeb:	e8 3c f3 01 00       	call   5ce32c
  5aeff0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5aeff4:	48 05 4c 14 00 00    	add    rax,0x144c
  5aeffa:	48 89 c7             	mov    rdi,rax
  5aeffd:	e8 ca ba 02 00       	call   5daacc
  5af002:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af006:	8b 58 14             	mov    ebx,DWORD PTR [rax+0x14]
  5af009:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af00d:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  5af010:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af014:	8b 78 0c             	mov    edi,DWORD PTR [rax+0xc]
  5af017:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af01b:	8b 70 08             	mov    esi,DWORD PTR [rax+0x8]
  5af01e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af022:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  5af025:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af029:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  5af02d:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  5af030:	41 89 f9             	mov    r9d,edi
  5af033:	41 89 f0             	mov    r8d,esi
  5af036:	89 d1                	mov    ecx,edx
  5af038:	ba 03 00 00 00       	mov    edx,0x3
  5af03d:	48 89 c6             	mov    rsi,rax
  5af040:	48 8b 05 a1 d9 8d 01 	mov    rax,QWORD PTR [rip+0x18dd9a1]        # 1e8c9e8
  5af047:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5af04e:	e8 07 a3 09 00       	call   64935a
  5af053:	b8 00 00 00 00       	mov    eax,0x0
  5af058:	e9 68 03 00 00       	jmp    5af3c5
  5af05d:	83 7d c4 0b          	cmp    DWORD PTR [rbp-0x3c],0xb
  5af061:	74 2e                	je     5af091
  5af063:	83 7d c4 0d          	cmp    DWORD PTR [rbp-0x3c],0xd
  5af067:	75 21                	jne    5af08a
  5af069:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af06d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5af073:	be c2 00 00 00       	mov    esi,0xc2
  5af078:	48 89 c7             	mov    rdi,rax
  5af07b:	e8 ba 57 f2 ff       	call   4d483a
  5af080:	83 e0 01             	and    eax,0x1
  5af083:	83 f0 01             	xor    eax,0x1
  5af086:	84 c0                	test   al,al
  5af088:	74 07                	je     5af091
  5af08a:	b8 01 00 00 00       	mov    eax,0x1
  5af08f:	eb 05                	jmp    5af096
  5af091:	b8 00 00 00 00       	mov    eax,0x0
  5af096:	84 c0                	test   al,al
  5af098:	0f 84 43 02 00 00    	je     5af2e1
  5af09e:	b8 00 00 00 00       	mov    eax,0x0
  5af0a3:	e9 1d 03 00 00       	jmp    5af3c5
  5af0a8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af0ac:	8b 00                	mov    eax,DWORD PTR [rax]
  5af0ae:	83 f8 02             	cmp    eax,0x2
  5af0b1:	74 0f                	je     5af0c2
  5af0b3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af0b7:	8b 00                	mov    eax,DWORD PTR [rax]
  5af0b9:	83 f8 04             	cmp    eax,0x4
  5af0bc:	0f 85 69 01 00 00    	jne    5af22b
  5af0c2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af0c6:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af0cd:	98                   	cwde
  5af0ce:	89 c6                	mov    esi,eax
  5af0d0:	48 8b 05 49 e8 8d 01 	mov    rax,QWORD PTR [rip+0x18de849]        # 1e8d920
  5af0d7:	48 89 c7             	mov    rdi,rax
  5af0da:	e8 71 81 02 00       	call   5d7250
  5af0df:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5af0e2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af0e6:	48 89 c7             	mov    rdi,rax
  5af0e9:	e8 0a 84 02 00       	call   5d74f8
  5af0ee:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5af0f2:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5af0f7:	74 2a                	je     5af123
  5af0f9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5af0fd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af100:	48 83 c0 10          	add    rax,0x10
  5af104:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af107:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5af10b:	be 09 00 00 00       	mov    esi,0x9
  5af110:	48 89 d7             	mov    rdi,rdx
  5af113:	ff d0                	call   rax
  5af115:	83 e0 04             	and    eax,0x4
  5af118:	85 c0                	test   eax,eax
  5af11a:	74 07                	je     5af123
  5af11c:	b8 01 00 00 00       	mov    eax,0x1
  5af121:	eb 05                	jmp    5af128
  5af123:	b8 00 00 00 00       	mov    eax,0x0
  5af128:	84 c0                	test   al,al
  5af12a:	0f 85 aa 01 00 00    	jne    5af2da
  5af130:	83 7d dc 0a          	cmp    DWORD PTR [rbp-0x24],0xa
  5af134:	74 06                	je     5af13c
  5af136:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5af13a:	75 0a                	jne    5af146
  5af13c:	b8 00 00 00 00       	mov    eax,0x0
  5af141:	e9 7f 02 00 00       	jmp    5af3c5
  5af146:	83 7d dc 0d          	cmp    DWORD PTR [rbp-0x24],0xd
  5af14a:	0f 85 87 00 00 00    	jne    5af1d7
  5af150:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af154:	48 89 c7             	mov    rdi,rax
  5af157:	e8 d0 f1 01 00       	call   5ce32c
  5af15c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af160:	c7 80 00 13 00 00 ff 	mov    DWORD PTR [rax+0x1300],0xffffffff
  5af167:	ff ff ff 
  5af16a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af16e:	48 05 4c 14 00 00    	add    rax,0x144c
  5af174:	48 89 c7             	mov    rdi,rax
  5af177:	e8 50 b9 02 00       	call   5daacc
  5af17c:	48 8b 05 e5 ed 8d 01 	mov    rax,QWORD PTR [rip+0x18dede5]        # 1e8df68
  5af183:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af186:	8b 58 10             	mov    ebx,DWORD PTR [rax+0x10]
  5af189:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af18d:	8b 48 08             	mov    ecx,DWORD PTR [rax+0x8]
  5af190:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af194:	8b 50 04             	mov    edx,DWORD PTR [rax+0x4]
  5af197:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af19b:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5af1a2:	00 
  5af1a3:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5af1aa:	41 89 d9             	mov    r9d,ebx
  5af1ad:	41 89 c8             	mov    r8d,ecx
  5af1b0:	89 d1                	mov    ecx,edx
  5af1b2:	ba 02 00 00 00       	mov    edx,0x2
  5af1b7:	48 89 c6             	mov    rsi,rax
  5af1ba:	48 8b 05 27 d8 8d 01 	mov    rax,QWORD PTR [rip+0x18dd827]        # 1e8c9e8
  5af1c1:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5af1c8:	e8 8d a1 09 00       	call   64935a
  5af1cd:	b8 00 00 00 00       	mov    eax,0x0
  5af1d2:	e9 ee 01 00 00       	jmp    5af3c5
  5af1d7:	83 7d dc 14          	cmp    DWORD PTR [rbp-0x24],0x14
  5af1db:	0f 84 fc 00 00 00    	je     5af2dd
  5af1e1:	83 7d dc 17          	cmp    DWORD PTR [rbp-0x24],0x17
  5af1e5:	0f 84 f5 00 00 00    	je     5af2e0
  5af1eb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af1ef:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af1f6:	48 0f bf c0          	movsx  rax,ax
  5af1fa:	48 89 c2             	mov    rdx,rax
  5af1fd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af201:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5af208:	41 b9 01 00 00 00    	mov    r9d,0x1
  5af20e:	41 b8 00 00 00 00    	mov    r8d,0x0
  5af214:	b9 00 00 00 00       	mov    ecx,0x0
  5af219:	be 08 00 00 00       	mov    esi,0x8
  5af21e:	48 89 c7             	mov    rdi,rax
  5af221:	e8 8a bf ff ff       	call   5ab1b0
  5af226:	e9 b6 00 00 00       	jmp    5af2e1
  5af22b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af22f:	8b 00                	mov    eax,DWORD PTR [rax]
  5af231:	83 f8 18             	cmp    eax,0x18
  5af234:	74 0b                	je     5af241
  5af236:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af23a:	8b 00                	mov    eax,DWORD PTR [rax]
  5af23c:	83 f8 1a             	cmp    eax,0x1a
  5af23f:	75 1c                	jne    5af25d
  5af241:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af245:	48 05 4c 14 00 00    	add    rax,0x144c
  5af24b:	48 89 c7             	mov    rdi,rax
  5af24e:	e8 79 b8 02 00       	call   5daacc
  5af253:	b8 00 00 00 00       	mov    eax,0x0
  5af258:	e9 68 01 00 00       	jmp    5af3c5
  5af25d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af261:	8b 00                	mov    eax,DWORD PTR [rax]
  5af263:	83 f8 05             	cmp    eax,0x5
  5af266:	74 16                	je     5af27e
  5af268:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af26c:	8b 00                	mov    eax,DWORD PTR [rax]
  5af26e:	83 f8 0a             	cmp    eax,0xa
  5af271:	74 0b                	je     5af27e
  5af273:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af277:	8b 00                	mov    eax,DWORD PTR [rax]
  5af279:	83 f8 0b             	cmp    eax,0xb
  5af27c:	75 3d                	jne    5af2bb
  5af27e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af282:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5af289:	48 0f bf c0          	movsx  rax,ax
  5af28d:	48 89 c2             	mov    rdx,rax
  5af290:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af294:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5af29b:	41 b9 01 00 00 00    	mov    r9d,0x1
  5af2a1:	41 b8 00 00 00 00    	mov    r8d,0x0
  5af2a7:	b9 00 00 00 00       	mov    ecx,0x0
  5af2ac:	be 08 00 00 00       	mov    esi,0x8
  5af2b1:	48 89 c7             	mov    rdi,rax
  5af2b4:	e8 f7 be ff ff       	call   5ab1b0
  5af2b9:	eb 26                	jmp    5af2e1
  5af2bb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af2bf:	48 05 4c 14 00 00    	add    rax,0x144c
  5af2c5:	48 89 c7             	mov    rdi,rax
  5af2c8:	e8 ff b7 02 00       	call   5daacc
  5af2cd:	b8 00 00 00 00       	mov    eax,0x0
  5af2d2:	e9 ee 00 00 00       	jmp    5af3c5
  5af2d7:	90                   	nop
  5af2d8:	eb 07                	jmp    5af2e1
  5af2da:	90                   	nop
  5af2db:	eb 04                	jmp    5af2e1
  5af2dd:	90                   	nop
  5af2de:	eb 01                	jmp    5af2e1
  5af2e0:	90                   	nop
  5af2e1:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af2e5:	8b 00                	mov    eax,DWORD PTR [rax]
  5af2e7:	83 f8 03             	cmp    eax,0x3
  5af2ea:	0f 85 d0 00 00 00    	jne    5af3c0
  5af2f0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af2f4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5af2f7:	89 c2                	mov    edx,eax
  5af2f9:	c1 fa 10             	sar    edx,0x10
  5af2fc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af300:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5af303:	25 ff ff 00 00       	and    eax,0xffff
  5af308:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5af30e:	b9 00 00 00 00       	mov    ecx,0x0
  5af313:	89 c6                	mov    esi,eax
  5af315:	48 8b 05 04 e6 8d 01 	mov    rax,QWORD PTR [rip+0x18de604]        # 1e8d920
  5af31c:	48 89 c7             	mov    rdi,rax
  5af31f:	e8 1c 0e 11 00       	call   6c0140
  5af324:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5af328:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5af32d:	74 2a                	je     5af359
  5af32f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5af333:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af336:	48 83 c0 10          	add    rax,0x10
  5af33a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5af33d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5af341:	be 1a 00 00 00       	mov    esi,0x1a
  5af346:	48 89 d7             	mov    rdi,rdx
  5af349:	ff d0                	call   rax
  5af34b:	83 e0 04             	and    eax,0x4
  5af34e:	85 c0                	test   eax,eax
  5af350:	74 07                	je     5af359
  5af352:	b8 01 00 00 00       	mov    eax,0x1
  5af357:	eb 05                	jmp    5af35e
  5af359:	b8 00 00 00 00       	mov    eax,0x0
  5af35e:	84 c0                	test   al,al
  5af360:	74 5e                	je     5af3c0
  5af362:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af366:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5af369:	48 98                	cdqe
  5af36b:	48 89 c3             	mov    rbx,rax
  5af36e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af372:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  5af375:	48 98                	cdqe
  5af377:	48 89 c1             	mov    rcx,rax
  5af37a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  5af37e:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5af381:	48 98                	cdqe
  5af383:	48 89 c2             	mov    rdx,rax
  5af386:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af38a:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5af391:	41 b9 01 00 00 00    	mov    r9d,0x1
  5af397:	49 89 d8             	mov    r8,rbx
  5af39a:	be 14 00 00 00       	mov    esi,0x14
  5af39f:	48 89 c7             	mov    rdi,rax
  5af3a2:	e8 09 be ff ff       	call   5ab1b0
  5af3a7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5af3ab:	48 05 4c 14 00 00    	add    rax,0x144c
  5af3b1:	48 89 c7             	mov    rdi,rax
  5af3b4:	e8 13 b7 02 00       	call   5daacc
  5af3b9:	b8 00 00 00 00       	mov    eax,0x0
  5af3be:	eb 05                	jmp    5af3c5
  5af3c0:	b8 01 00 00 00       	mov    eax,0x1
  5af3c5:	48 83 c4 78          	add    rsp,0x78
  5af3c9:	5b                   	pop    rbx
  5af3ca:	c9                   	leave
  5af3cb:	c3                   	ret
