
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726c80:
  726c80:	55                   	push   rbp
  726c81:	48 89 e5             	mov    rbp,rsp
  726c84:	53                   	push   rbx
  726c85:	48 83 ec 38          	sub    rsp,0x38
  726c89:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  726c8d:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  726c90:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  726c94:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  726c97:	44 89 45 c0          	mov    DWORD PTR [rbp-0x40],r8d
  726c9b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  726c9e:	3d 44 01 00 00       	cmp    eax,0x144
  726ca3:	0f 8e 59 01 00 00    	jle    726e02
  726ca9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  726cac:	3d 48 01 00 00       	cmp    eax,0x148
  726cb1:	0f 8f 4e 01 00 00    	jg     726e05
  726cb7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  726cba:	25 ff ff 00 00       	and    eax,0xffff
  726cbf:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  726cc2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  726cc5:	c1 e8 10             	shr    eax,0x10
  726cc8:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  726ccb:	c7 45 e8 ff ff ff ff 	mov    DWORD PTR [rbp-0x18],0xffffffff
  726cd2:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  726cd6:	74 30                	je     726d08
  726cd8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  726cdb:	89 c6                	mov    esi,eax
  726cdd:	48 8b 05 3c 6c 76 01 	mov    rax,QWORD PTR [rip+0x1766c3c]        # 1e8d920
  726ce4:	48 89 c7             	mov    rdi,rax
  726ce7:	e8 64 05 eb ff       	call   5d7250
  726cec:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  726cef:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  726cf3:	78 0c                	js     726d01
  726cf5:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  726cf9:	74 06                	je     726d01
  726cfb:	83 7d e8 19          	cmp    DWORD PTR [rbp-0x18],0x19
  726cff:	75 07                	jne    726d08
  726d01:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  726d08:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  726d0c:	74 30                	je     726d3e
  726d0e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  726d11:	89 c6                	mov    esi,eax
  726d13:	48 8b 05 06 6c 76 01 	mov    rax,QWORD PTR [rip+0x1766c06]        # 1e8d920
  726d1a:	48 89 c7             	mov    rdi,rax
  726d1d:	e8 2e 05 eb ff       	call   5d7250
  726d22:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  726d25:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  726d29:	78 0c                	js     726d37
  726d2b:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  726d2f:	74 06                	je     726d37
  726d31:	83 7d e8 19          	cmp    DWORD PTR [rbp-0x18],0x19
  726d35:	75 07                	jne    726d3e
  726d37:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  726d3e:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  726d42:	75 0a                	jne    726d4e
  726d44:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  726d48:	0f 84 ba 00 00 00    	je     726e08
  726d4e:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  726d52:	74 4d                	je     726da1
  726d54:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  726d58:	48 8d 90 c0 01 00 00 	lea    rdx,[rax+0x1c0]
  726d5f:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  726d62:	89 c6                	mov    esi,eax
  726d64:	48 89 d7             	mov    rdi,rdx
  726d67:	e8 ce da da ff       	call   4d483a
  726d6c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  726d6f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  726d72:	c1 e0 10             	shl    eax,0x10
  726d75:	03 45 e0             	add    eax,DWORD PTR [rbp-0x20]
  726d78:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  726d7b:	75 4c                	jne    726dc9
  726d7d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  726d81:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  726d88:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  726d8b:	b9 00 00 00 00       	mov    ecx,0x0
  726d90:	ba 00 00 00 00       	mov    edx,0x0
  726d95:	89 c6                	mov    esi,eax
  726d97:	48 89 df             	mov    rdi,rbx
  726d9a:	e8 41 3e ee ff       	call   60abe0
  726d9f:	eb 28                	jmp    726dc9
  726da1:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  726da4:	c1 e0 10             	shl    eax,0x10
  726da7:	89 c2                	mov    edx,eax
  726da9:	03 55 e0             	add    edx,DWORD PTR [rbp-0x20]
  726dac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  726db0:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  726db7:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  726dba:	b9 00 00 00 00       	mov    ecx,0x0
  726dbf:	89 c6                	mov    esi,eax
  726dc1:	48 89 df             	mov    rdi,rbx
  726dc4:	e8 17 3e ee ff       	call   60abe0
  726dc9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  726dcd:	48 89 c7             	mov    rdi,rax
  726dd0:	e8 19 31 d9 ff       	call   4b9eee
  726dd5:	85 c0                	test   eax,eax
  726dd7:	0f 95 c0             	setne  al
  726dda:	84 c0                	test   al,al
  726ddc:	74 2b                	je     726e09
  726dde:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  726de1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  726de5:	b9 00 00 00 00       	mov    ecx,0x0
  726dea:	48 89 c6             	mov    rsi,rax
  726ded:	48 8b 05 f4 5b 76 01 	mov    rax,QWORD PTR [rip+0x1765bf4]        # 1e8c9e8
  726df4:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  726dfb:	e8 00 56 f2 ff       	call   64c400
  726e00:	eb 07                	jmp    726e09
  726e02:	90                   	nop
  726e03:	eb 04                	jmp    726e09
  726e05:	90                   	nop
  726e06:	eb 01                	jmp    726e09
  726e08:	90                   	nop
  726e09:	48 83 c4 38          	add    rsp,0x38
  726e0d:	5b                   	pop    rbx
  726e0e:	c9                   	leave
  726e0f:	c3                   	ret
