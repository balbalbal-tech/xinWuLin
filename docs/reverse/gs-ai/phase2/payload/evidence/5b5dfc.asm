
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005b5dfc:
  5b5dfc:	55                   	push   rbp
  5b5dfd:	48 89 e5             	mov    rbp,rsp
  5b5e00:	53                   	push   rbx
  5b5e01:	48 81 ec 98 00 00 00 	sub    rsp,0x98
  5b5e08:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5b5e0c:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  5b5e0f:	89 55 a0             	mov    DWORD PTR [rbp-0x60],edx
  5b5e12:	89 4d 9c             	mov    DWORD PTR [rbp-0x64],ecx
  5b5e15:	44 89 45 98          	mov    DWORD PTR [rbp-0x68],r8d
  5b5e19:	44 89 c8             	mov    eax,r9d
  5b5e1c:	88 45 94             	mov    BYTE PTR [rbp-0x6c],al
  5b5e1f:	48 8b 05 a2 86 8d 01 	mov    rax,QWORD PTR [rip+0x18d86a2]        # 1e8e4c8
  5b5e26:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b5e2d:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  5b5e30:	89 d6                	mov    esi,edx
  5b5e32:	48 89 c7             	mov    rdi,rax
  5b5e35:	e8 f4 55 f0 ff       	call   4bb42e
  5b5e3a:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5b5e3e:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5b5e41:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  5b5e44:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5b5e4a:	b9 00 00 00 00       	mov    ecx,0x0
  5b5e4f:	89 c6                	mov    esi,eax
  5b5e51:	48 8b 05 c8 7a 8d 01 	mov    rax,QWORD PTR [rip+0x18d7ac8]        # 1e8d920
  5b5e58:	48 89 c7             	mov    rdi,rax
  5b5e5b:	e8 e0 a2 10 00       	call   6c0140
  5b5e60:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5b5e64:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5b5e69:	74 07                	je     5b5e72
  5b5e6b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5b5e70:	75 0a                	jne    5b5e7c
  5b5e72:	b8 00 00 00 00       	mov    eax,0x0
  5b5e77:	e9 f0 03 00 00       	jmp    5b626c
  5b5e7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b5e80:	48 89 c7             	mov    rdi,rax
  5b5e83:	e8 54 40 f0 ff       	call   4b9edc
  5b5e88:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5b5e8c:	89 82 40 12 00 00    	mov    DWORD PTR [rdx+0x1240],eax
  5b5e92:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5e96:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5e9c:	be 5f 01 00 00       	mov    esi,0x15f
  5b5ea1:	48 89 c7             	mov    rdi,rax
  5b5ea4:	e8 91 e9 f1 ff       	call   4d483a
  5b5ea9:	85 c0                	test   eax,eax
  5b5eab:	7e 10                	jle    5b5ebd
  5b5ead:	81 7d a0 6e 01 00 00 	cmp    DWORD PTR [rbp-0x60],0x16e
  5b5eb4:	74 07                	je     5b5ebd
  5b5eb6:	b8 01 00 00 00       	mov    eax,0x1
  5b5ebb:	eb 05                	jmp    5b5ec2
  5b5ebd:	b8 00 00 00 00       	mov    eax,0x0
  5b5ec2:	84 c0                	test   al,al
  5b5ec4:	0f 84 9f 00 00 00    	je     5b5f69
  5b5eca:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b5ece:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5ed1:	48 83 c0 10          	add    rax,0x10
  5b5ed5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5ed8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b5edc:	be 06 00 00 00       	mov    esi,0x6
  5b5ee1:	48 89 d7             	mov    rdi,rdx
  5b5ee4:	ff d0                	call   rax
  5b5ee6:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b5ee9:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  5b5eed:	74 18                	je     5b5f07
  5b5eef:	83 7d ec 0b          	cmp    DWORD PTR [rbp-0x14],0xb
  5b5ef3:	74 12                	je     5b5f07
  5b5ef5:	83 7d ec 0d          	cmp    DWORD PTR [rbp-0x14],0xd
  5b5ef9:	74 0c                	je     5b5f07
  5b5efb:	83 7d ec 10          	cmp    DWORD PTR [rbp-0x14],0x10
  5b5eff:	74 06                	je     5b5f07
  5b5f01:	83 7d ec 12          	cmp    DWORD PTR [rbp-0x14],0x12
  5b5f05:	75 62                	jne    5b5f69
  5b5f07:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5f0b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5f11:	b9 01 00 00 00       	mov    ecx,0x1
  5b5f16:	ba ff ff ff ff       	mov    edx,0xffffffff
  5b5f1b:	be 5f 01 00 00       	mov    esi,0x15f
  5b5f20:	48 89 c7             	mov    rdi,rax
  5b5f23:	e8 b8 4c 05 00       	call   60abe0
  5b5f28:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5f2c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5f32:	be 5f 01 00 00       	mov    esi,0x15f
  5b5f37:	48 89 c7             	mov    rdi,rax
  5b5f3a:	e8 fb e8 f1 ff       	call   4d483a
  5b5f3f:	85 c0                	test   eax,eax
  5b5f41:	0f 9e c0             	setle  al
  5b5f44:	84 c0                	test   al,al
  5b5f46:	74 17                	je     5b5f5f
  5b5f48:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b5f4c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b5f52:	be 57 01 00 00       	mov    esi,0x157
  5b5f57:	48 89 c7             	mov    rdi,rax
  5b5f5a:	e8 35 88 05 00       	call   60e794
  5b5f5f:	b8 00 00 00 00       	mov    eax,0x0
  5b5f64:	e9 03 03 00 00       	jmp    5b626c
  5b5f69:	c6 45 c7 00          	mov    BYTE PTR [rbp-0x39],0x0
  5b5f6d:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  5b5f74:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  5b5f7b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b5f7f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5f82:	48 83 c0 10          	add    rax,0x10
  5b5f86:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5f89:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b5f8d:	be 06 00 00 00       	mov    esi,0x6
  5b5f92:	48 89 d7             	mov    rdi,rdx
  5b5f95:	ff d0                	call   rax
  5b5f97:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5b5f9a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b5f9e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5fa1:	48 83 c0 10          	add    rax,0x10
  5b5fa5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5b5fa8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b5fac:	be 08 00 00 00       	mov    esi,0x8
  5b5fb1:	48 89 d7             	mov    rdi,rdx
  5b5fb4:	ff d0                	call   rax
  5b5fb6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5b5fb9:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  5b5fbd:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  5b5fc1:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  5b5fc4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b5fc8:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b5fce:	89 de                	mov    esi,ebx
  5b5fd0:	48 89 c7             	mov    rdi,rax
  5b5fd3:	e8 52 d7 00 00       	call   5c372a
  5b5fd8:	83 7d d8 12          	cmp    DWORD PTR [rbp-0x28],0x12
  5b5fdc:	77 47                	ja     5b6025
  5b5fde:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5b5fe1:	48 98                	cdqe
  5b5fe3:	ba 01 00 00 00       	mov    edx,0x1
  5b5fe8:	48 89 d3             	mov    rbx,rdx
  5b5feb:	89 c1                	mov    ecx,eax
  5b5fed:	48 d3 e3             	shl    rbx,cl
  5b5ff0:	48 89 d8             	mov    rax,rbx
  5b5ff3:	25 ff 0a 05 00       	and    eax,0x50aff
  5b5ff8:	48 85 c0             	test   rax,rax
  5b5ffb:	74 28                	je     5b6025
  5b5ffd:	48 8b 05 c4 84 8d 01 	mov    rax,QWORD PTR [rip+0x18d84c4]        # 1e8e4c8
  5b6004:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5b6007:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b600b:	89 90 dc 18 00 00    	mov    DWORD PTR [rax+0x18dc],edx
  5b6011:	48 8b 05 b0 84 8d 01 	mov    rax,QWORD PTR [rip+0x18d84b0]        # 1e8e4c8
  5b6018:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5b601b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b601f:	89 90 dc 18 00 00    	mov    DWORD PTR [rax+0x18dc],edx
  5b6025:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5b6028:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b602c:	be 00 00 00 00       	mov    esi,0x0
  5b6031:	48 89 c7             	mov    rdi,rax
  5b6034:	e8 13 0f 02 00       	call   5d6f4c
  5b6039:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5b603c:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5b6040:	7e 46                	jle    5b6088
  5b6042:	0f b6 75 94          	movzx  esi,BYTE PTR [rbp-0x6c]
  5b6046:	44 8b 4d bc          	mov    r9d,DWORD PTR [rbp-0x44]
  5b604a:	44 8b 45 c0          	mov    r8d,DWORD PTR [rbp-0x40]
  5b604e:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5b6052:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b6056:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  5b6059:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b605d:	8b 7d 10             	mov    edi,DWORD PTR [rbp+0x10]
  5b6060:	89 7c 24 20          	mov    DWORD PTR [rsp+0x20],edi
  5b6064:	48 8d 7d c7          	lea    rdi,[rbp-0x39]
  5b6068:	48 89 7c 24 18       	mov    QWORD PTR [rsp+0x18],rdi
  5b606d:	89 74 24 10          	mov    DWORD PTR [rsp+0x10],esi
  5b6071:	8b 75 98             	mov    esi,DWORD PTR [rbp-0x68]
  5b6074:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5b6078:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  5b607b:	89 34 24             	mov    DWORD PTR [rsp],esi
  5b607e:	89 de                	mov    esi,ebx
  5b6080:	48 89 c7             	mov    rdi,rax
  5b6083:	e8 ca fc 00 00       	call   5c5d52
  5b6088:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5b608b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b608f:	be 01 00 00 00       	mov    esi,0x1
  5b6094:	48 89 c7             	mov    rdi,rax
  5b6097:	e8 b0 0e 02 00       	call   5d6f4c
  5b609c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5b609f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b60a3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b60a9:	83 f8 04             	cmp    eax,0x4
  5b60ac:	74 58                	je     5b6106
  5b60ae:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b60b2:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b60b8:	83 f8 0e             	cmp    eax,0xe
  5b60bb:	74 49                	je     5b6106
  5b60bd:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5b60c1:	7e 43                	jle    5b6106
  5b60c3:	44 8b 45 bc          	mov    r8d,DWORD PTR [rbp-0x44]
  5b60c7:	8b 7d c0             	mov    edi,DWORD PTR [rbp-0x40]
  5b60ca:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5b60ce:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b60d2:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  5b60d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b60d9:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  5b60dc:	89 74 24 18          	mov    DWORD PTR [rsp+0x18],esi
  5b60e0:	48 8d 75 c7          	lea    rsi,[rbp-0x39]
  5b60e4:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
  5b60e9:	8b 75 98             	mov    esi,DWORD PTR [rbp-0x68]
  5b60ec:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5b60f0:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  5b60f3:	89 34 24             	mov    DWORD PTR [rsp],esi
  5b60f6:	45 89 c1             	mov    r9d,r8d
  5b60f9:	41 89 f8             	mov    r8d,edi
  5b60fc:	89 de                	mov    esi,ebx
  5b60fe:	48 89 c7             	mov    rdi,rax
  5b6101:	e8 fe e7 00 00       	call   5c4904
  5b6106:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5b6109:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5b610d:	be 02 00 00 00       	mov    esi,0x2
  5b6112:	48 89 c7             	mov    rdi,rax
  5b6115:	e8 32 0e 02 00       	call   5d6f4c
  5b611a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5b611d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b6121:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b6127:	83 f8 04             	cmp    eax,0x4
  5b612a:	74 58                	je     5b6184
  5b612c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b6130:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5b6136:	83 f8 0e             	cmp    eax,0xe
  5b6139:	74 49                	je     5b6184
  5b613b:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5b613f:	7e 43                	jle    5b6184
  5b6141:	44 8b 45 bc          	mov    r8d,DWORD PTR [rbp-0x44]
  5b6145:	8b 7d c0             	mov    edi,DWORD PTR [rbp-0x40]
  5b6148:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  5b614c:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5b6150:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  5b6153:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b6157:	8b 75 10             	mov    esi,DWORD PTR [rbp+0x10]
  5b615a:	89 74 24 18          	mov    DWORD PTR [rsp+0x18],esi
  5b615e:	48 8d 75 c7          	lea    rsi,[rbp-0x39]
  5b6162:	48 89 74 24 10       	mov    QWORD PTR [rsp+0x10],rsi
  5b6167:	8b 75 98             	mov    esi,DWORD PTR [rbp-0x68]
  5b616a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5b616e:	8b 75 9c             	mov    esi,DWORD PTR [rbp-0x64]
  5b6171:	89 34 24             	mov    DWORD PTR [rsp],esi
  5b6174:	45 89 c1             	mov    r9d,r8d
  5b6177:	41 89 f8             	mov    r8d,edi
  5b617a:	89 de                	mov    esi,ebx
  5b617c:	48 89 c7             	mov    rdi,rax
  5b617f:	e8 84 de 00 00       	call   5c4008
  5b6184:	8b 5d 9c             	mov    ebx,DWORD PTR [rbp-0x64]
  5b6187:	8b 4d a0             	mov    ecx,DWORD PTR [rbp-0x60]
  5b618a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5b618e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b6192:	41 89 d8             	mov    r8d,ebx
  5b6195:	48 89 c6             	mov    rsi,rax
  5b6198:	48 8b 05 81 77 8d 01 	mov    rax,QWORD PTR [rip+0x18d7781]        # 1e8d920
  5b619f:	48 89 c7             	mov    rdi,rax
  5b61a2:	e8 3f c9 10 00       	call   6c2ae6
  5b61a7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b61ab:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b61b1:	be 02 00 00 00       	mov    esi,0x2
  5b61b6:	48 89 c7             	mov    rdi,rax
  5b61b9:	e8 7c e6 f1 ff       	call   4d483a
  5b61be:	85 c0                	test   eax,eax
  5b61c0:	0f 9e c0             	setle  al
  5b61c3:	84 c0                	test   al,al
  5b61c5:	74 40                	je     5b6207
  5b61c7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5b61cb:	48 89 c7             	mov    rdi,rax
  5b61ce:	e8 1b 3d f0 ff       	call   4b9eee
  5b61d3:	85 c0                	test   eax,eax
  5b61d5:	74 07                	je     5b61de
  5b61d7:	b8 05 00 00 00       	mov    eax,0x5
  5b61dc:	eb 05                	jmp    5b61e3
  5b61de:	b8 04 00 00 00       	mov    eax,0x4
  5b61e3:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5b61e7:	48 8d 9a 30 0c 00 00 	lea    rbx,[rdx+0xc30]
  5b61ee:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5b61f2:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b61f8:	b9 00 00 00 00       	mov    ecx,0x0
  5b61fd:	89 c6                	mov    esi,eax
  5b61ff:	48 89 df             	mov    rdi,rbx
  5b6202:	e8 5d 1c 56 00       	call   b17e64
  5b6207:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b620b:	48 05 c0 01 00 00    	add    rax,0x1c0
  5b6211:	be 02 00 00 00       	mov    esi,0x2
  5b6216:	48 89 c7             	mov    rdi,rax
  5b6219:	e8 1c e6 f1 ff       	call   4d483a
  5b621e:	85 c0                	test   eax,eax
  5b6220:	0f 9e c0             	setle  al
  5b6223:	84 c0                	test   al,al
  5b6225:	74 40                	je     5b6267
  5b6227:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b622b:	48 89 c7             	mov    rdi,rax
  5b622e:	e8 bb 3c f0 ff       	call   4b9eee
  5b6233:	85 c0                	test   eax,eax
  5b6235:	74 07                	je     5b623e
  5b6237:	b8 05 00 00 00       	mov    eax,0x5
  5b623c:	eb 05                	jmp    5b6243
  5b623e:	b8 04 00 00 00       	mov    eax,0x4
  5b6243:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5b6247:	48 8d 9a 30 0c 00 00 	lea    rbx,[rdx+0xc30]
  5b624e:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5b6252:	41 b8 00 00 00 00    	mov    r8d,0x0
  5b6258:	b9 00 00 00 00       	mov    ecx,0x0
  5b625d:	89 c6                	mov    esi,eax
  5b625f:	48 89 df             	mov    rdi,rbx
  5b6262:	e8 fd 1b 56 00       	call   b17e64
  5b6267:	b8 01 00 00 00       	mov    eax,0x1
  5b626c:	48 81 c4 98 00 00 00 	add    rsp,0x98
  5b6273:	5b                   	pop    rbx
  5b6274:	c9                   	leave
  5b6275:	c3                   	ret
