
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000488bee:
  488bee:	55                   	push   rbp
  488bef:	48 89 e5             	mov    rbp,rsp
  488bf2:	48 83 ec 40          	sub    rsp,0x40
  488bf6:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  488bfa:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  488bfd:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  488c04:	c6 45 f7 21          	mov    BYTE PTR [rbp-0x9],0x21
  488c08:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488c0c:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488c0f:	89 d6                	mov    esi,edx
  488c11:	48 89 c7             	mov    rdi,rax
  488c14:	e8 6f 2b fd ff       	call   45b788
  488c19:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  488c1c:	48 8d 4d f7          	lea    rcx,[rbp-0x9]
  488c20:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  488c23:	ba 01 00 00 00       	mov    edx,0x1
  488c28:	48 89 ce             	mov    rsi,rcx
  488c2b:	89 c7                	mov    edi,eax
  488c2d:	e8 c2 d1 ff ff       	call   485df4
  488c32:	83 f0 01             	xor    eax,0x1
  488c35:	84 c0                	test   al,al
  488c37:	0f 84 9f 00 00 00    	je     488cdc
  488c3d:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  488c44:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488c48:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  488c4b:	ba 01 00 00 00       	mov    edx,0x1
  488c50:	89 ce                	mov    esi,ecx
  488c52:	48 89 c7             	mov    rdi,rax
  488c55:	e8 86 30 01 00       	call   49bce0
  488c5a:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  488c61:	00 
  488c62:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  488c69:	00 
  488c6a:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  488c71:	00 
  488c72:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  488c79:	00 
  488c7a:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  488c7e:	7e 1e                	jle    488c9e
  488c80:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  488c83:	48 63 c8             	movsxd rcx,eax
  488c86:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  488c8a:	48 8b 05 ef 2c ad 01 	mov    rax,QWORD PTR [rip+0x1ad2cef]        # 1f5b980
  488c91:	be 00 00 00 00       	mov    esi,0x0
  488c96:	48 89 c7             	mov    rdi,rax
  488c99:	e8 b8 c8 1e 00       	call   675556
  488c9e:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488ca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488ca5:	89 d6                	mov    esi,edx
  488ca7:	48 89 c7             	mov    rdi,rax
  488caa:	e8 cf d6 ff ff       	call   48637e
  488caf:	48 89 c1             	mov    rcx,rax
  488cb2:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488cb5:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  488cb9:	49 89 c8             	mov    r8,rcx
  488cbc:	89 d1                	mov    ecx,edx
  488cbe:	48 89 c2             	mov    rdx,rax
  488cc1:	be f0 b2 35 01       	mov    esi,0x135b2f0
  488cc6:	bf 06 00 00 00       	mov    edi,0x6
  488ccb:	b8 00 00 00 00       	mov    eax,0x0
  488cd0:	e8 c7 75 ad 00       	call   f6029c
  488cd5:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  488cdc:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  488ce0:	74 18                	je     488cfa
  488ce2:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488ce5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488ce9:	89 d6                	mov    esi,edx
  488ceb:	48 89 c7             	mov    rdi,rax
  488cee:	e8 49 d7 ff ff       	call   48643c
  488cf3:	83 f0 01             	xor    eax,0x1
  488cf6:	84 c0                	test   al,al
  488cf8:	74 07                	je     488d01
  488cfa:	b8 01 00 00 00       	mov    eax,0x1
  488cff:	eb 05                	jmp    488d06
  488d01:	b8 00 00 00 00       	mov    eax,0x0
  488d06:	84 c0                	test   al,al
  488d08:	0f 84 98 00 00 00    	je     488da6
  488d0e:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  488d15:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488d19:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  488d1c:	ba 01 00 00 00       	mov    edx,0x1
  488d21:	89 ce                	mov    esi,ecx
  488d23:	48 89 c7             	mov    rdi,rax
  488d26:	e8 b5 2f 01 00       	call   49bce0
  488d2b:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  488d32:	00 
  488d33:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  488d3a:	00 
  488d3b:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  488d42:	00 
  488d43:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  488d4a:	00 
  488d4b:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  488d4f:	7e 1e                	jle    488d6f
  488d51:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  488d54:	48 63 c8             	movsxd rcx,eax
  488d57:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  488d5b:	48 8b 05 1e 2c ad 01 	mov    rax,QWORD PTR [rip+0x1ad2c1e]        # 1f5b980
  488d62:	be 00 00 00 00       	mov    esi,0x0
  488d67:	48 89 c7             	mov    rdi,rax
  488d6a:	e8 e7 c7 1e 00       	call   675556
  488d6f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488d72:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  488d76:	89 d6                	mov    esi,edx
  488d78:	48 89 c7             	mov    rdi,rax
  488d7b:	e8 fe d5 ff ff       	call   48637e
  488d80:	48 89 c1             	mov    rcx,rax
  488d83:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  488d86:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  488d8a:	49 89 c8             	mov    r8,rcx
  488d8d:	89 d1                	mov    ecx,edx
  488d8f:	48 89 c2             	mov    rdx,rax
  488d92:	be 48 b3 35 01       	mov    esi,0x135b348
  488d97:	bf 06 00 00 00       	mov    edi,0x6
  488d9c:	b8 00 00 00 00       	mov    eax,0x0
  488da1:	e8 f6 74 ad 00       	call   f6029c
  488da6:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  488da9:	c9                   	leave
  488daa:	c3                   	ret
