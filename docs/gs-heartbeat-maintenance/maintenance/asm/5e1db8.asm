
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005e1db8:
  5e1db8:	55                   	push   rbp
  5e1db9:	48 89 e5             	mov    rbp,rsp
  5e1dbc:	48 83 ec 30          	sub    rsp,0x30
  5e1dc0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5e1dc4:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5e1dcb:	e9 7b 01 00 00       	jmp    5e1f4b
  5e1dd0:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5e1dd7:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1dda:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1dde:	48 63 d2             	movsxd rdx,edx
  5e1de1:	48 83 c2 1c          	add    rdx,0x1c
  5e1de5:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1de9:	85 c0                	test   eax,eax
  5e1deb:	0f 8e 24 01 00 00    	jle    5e1f15
  5e1df1:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1df4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1df8:	48 63 d2             	movsxd rdx,edx
  5e1dfb:	48 83 c2 1c          	add    rdx,0x1c
  5e1dff:	8b 54 90 08          	mov    edx,DWORD PTR [rax+rdx*4+0x8]
  5e1e03:	48 8b 05 be c6 8a 01 	mov    rax,QWORD PTR [rip+0x18ac6be]        # 1e8e4c8
  5e1e0a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5e1e11:	89 d6                	mov    esi,edx
  5e1e13:	48 89 c7             	mov    rdi,rax
  5e1e16:	e8 13 96 ed ff       	call   4bb42e
  5e1e1b:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5e1e1f:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5e1e24:	0f 84 e4 00 00 00    	je     5e1f0e
  5e1e2a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e2e:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5e1e31:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1e35:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1e3c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5e1e3f:	39 c2                	cmp    edx,eax
  5e1e41:	75 2a                	jne    5e1e6d
  5e1e43:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e47:	be 05 00 00 00       	mov    esi,0x5
  5e1e4c:	48 89 c7             	mov    rdi,rax
  5e1e4f:	e8 b2 2a ef ff       	call   4d4906
  5e1e54:	85 c0                	test   eax,eax
  5e1e56:	75 15                	jne    5e1e6d
  5e1e58:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5e1e5c:	be 06 00 00 00       	mov    esi,0x6
  5e1e61:	48 89 c7             	mov    rdi,rax
  5e1e64:	e8 9d 2a ef ff       	call   4d4906
  5e1e69:	85 c0                	test   eax,eax
  5e1e6b:	74 07                	je     5e1e74
  5e1e6d:	b8 01 00 00 00       	mov    eax,0x1
  5e1e72:	eb 05                	jmp    5e1e79
  5e1e74:	b8 00 00 00 00       	mov    eax,0x0
  5e1e79:	84 c0                	test   al,al
  5e1e7b:	74 0c                	je     5e1e89
  5e1e7d:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1e84:	e9 8c 00 00 00       	jmp    5e1f15
  5e1e89:	48 8b 05 38 c6 8a 01 	mov    rax,QWORD PTR [rip+0x18ac638]        # 1e8e4c8
  5e1e90:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5e1e93:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e1e96:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1e9a:	48 63 c9             	movsxd rcx,ecx
  5e1e9d:	48 83 c1 24          	add    rcx,0x24
  5e1ea1:	8b 04 88             	mov    eax,DWORD PTR [rax+rcx*4]
  5e1ea4:	89 d1                	mov    ecx,edx
  5e1ea6:	29 c1                	sub    ecx,eax
  5e1ea8:	89 c8                	mov    eax,ecx
  5e1eaa:	3d 0e 01 00 00       	cmp    eax,0x10e
  5e1eaf:	7e 09                	jle    5e1eba
  5e1eb1:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1eb8:	eb 5b                	jmp    5e1f15
  5e1eba:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1ebe:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  5e1ec5:	48 89 c7             	mov    rdi,rax
  5e1ec8:	e8 ef 29 ef ff       	call   4d48bc
  5e1ecd:	89 c2                	mov    edx,eax
  5e1ecf:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5e1ed2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1ed6:	48 63 c9             	movsxd rcx,ecx
  5e1ed9:	48 83 c1 1c          	add    rcx,0x1c
  5e1edd:	8b 44 88 08          	mov    eax,DWORD PTR [rax+rcx*4+0x8]
  5e1ee1:	89 c6                	mov    esi,eax
  5e1ee3:	48 8b 05 de c5 8a 01 	mov    rax,QWORD PTR [rip+0x18ac5de]        # 1e8e4c8
  5e1eea:	48 8d 78 28          	lea    rdi,[rax+0x28]
  5e1eee:	e8 b1 81 ee ff       	call   4ca0a4
  5e1ef3:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5e1ef6:	81 7d f8 20 03 00 00 	cmp    DWORD PTR [rbp-0x8],0x320
  5e1efd:	7f 06                	jg     5e1f05
  5e1eff:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  5e1f03:	79 10                	jns    5e1f15
  5e1f05:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1f0c:	eb 07                	jmp    5e1f15
  5e1f0e:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  5e1f15:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5e1f19:	74 2c                	je     5e1f47
  5e1f1b:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1f1e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1f22:	48 63 d2             	movsxd rdx,edx
  5e1f25:	48 83 c2 1c          	add    rdx,0x1c
  5e1f29:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  5e1f30:	00 
  5e1f31:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5e1f34:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5e1f38:	48 63 d2             	movsxd rdx,edx
  5e1f3b:	48 83 c2 20          	add    rdx,0x20
  5e1f3f:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  5e1f46:	00 
  5e1f47:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  5e1f4b:	83 7d fc 02          	cmp    DWORD PTR [rbp-0x4],0x2
  5e1f4f:	0f 9e c0             	setle  al
  5e1f52:	84 c0                	test   al,al
  5e1f54:	0f 85 76 fe ff ff    	jne    5e1dd0
  5e1f5a:	c9                   	leave
  5e1f5b:	c3                   	ret
  5e1f5c:	55                   	push   rbp
  5e1f5d:	48 89 e5             	mov    rbp,rsp
  5e1f60:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5e1f64:	c7 45 f0 ff ff ff ff 	mov    DWORD PTR [rbp-0x10],0xffffffff
  5e1f6b:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  5e1f72:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5e1f79:	eb 76                	jmp    5e1ff1
  5e1f7b:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5e1f7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1f82:	48 63 d2             	movsxd rdx,edx
  5e1f85:	48 83 c2 20          	add    rdx,0x20
  5e1f89:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  5e1f8d:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  5e1f90:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1f94:	48 63 c9             	movsxd rcx,ecx
  5e1f97:	48 83 c1 48          	add    rcx,0x48
  5e1f9b:	0f b7 44 48 0c       	movzx  eax,WORD PTR [rax+rcx*2+0xc]
  5e1fa0:	98                   	cwde
  5e1fa1:	83 c0 64             	add    eax,0x64
  5e1fa4:	89 d1                	mov    ecx,edx
  5e1fa6:	0f af c8             	imul   ecx,eax
  5e1fa9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5e1fae:	89 c8                	mov    eax,ecx
  5e1fb0:	f7 ea                	imul   edx
  5e1fb2:	c1 fa 05             	sar    edx,0x5
  5e1fb5:	89 c8                	mov    eax,ecx
  5e1fb7:	c1 f8 1f             	sar    eax,0x1f
  5e1fba:	89 d1                	mov    ecx,edx
  5e1fbc:	29 c1                	sub    ecx,eax
  5e1fbe:	89 c8                	mov    eax,ecx
  5e1fc0:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5e1fc3:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5e1fc6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1fca:	48 63 d2             	movsxd rdx,edx
  5e1fcd:	48 83 c2 1c          	add    rdx,0x1c
  5e1fd1:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1fd5:	85 c0                	test   eax,eax
  5e1fd7:	7e 14                	jle    5e1fed
  5e1fd9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5e1fdc:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  5e1fdf:	7e 0c                	jle    5e1fed
  5e1fe1:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  5e1fe4:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  5e1fe7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5e1fea:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  5e1fed:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  5e1ff1:	83 7d f8 02          	cmp    DWORD PTR [rbp-0x8],0x2
  5e1ff5:	0f 9e c0             	setle  al
  5e1ff8:	84 c0                	test   al,al
  5e1ffa:	0f 85 7b ff ff ff    	jne    5e1f7b
  5e2000:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  5e2004:	78 14                	js     5e201a
  5e2006:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  5e2009:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e200d:	48 63 d2             	movsxd rdx,edx
  5e2010:	48 83 c2 1c          	add    rdx,0x1c
  5e2014:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e2018:	eb 05                	jmp    5e201f
  5e201a:	b8 00 00 00 00       	mov    eax,0x0
  5e201f:	c9                   	leave
  5e2020:	c3                   	ret
  5e2021:	90                   	nop
