
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669ca4:
  669ca4:	55                   	push   rbp
  669ca5:	48 89 e5             	mov    rbp,rsp
  669ca8:	53                   	push   rbx
  669ca9:	48 83 ec 58          	sub    rsp,0x58
  669cad:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  669cb1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  669cb4:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  669cb8:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  669cbb:	48 8b 05 06 48 82 01 	mov    rax,QWORD PTR [rip+0x1824806]        # 1e8e4c8
  669cc2:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669cc9:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  669ccc:	89 d6                	mov    esi,edx
  669cce:	48 89 c7             	mov    rdi,rax
  669cd1:	e8 66 b2 e6 ff       	call   4d4f3c
  669cd6:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  669cda:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  669cdf:	0f 84 22 01 00 00    	je     669e07
  669ce5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  669ce9:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  669cef:	48 8b 05 d2 47 82 01 	mov    rax,QWORD PTR [rip+0x18247d2]        # 1e8e4c8
  669cf6:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  669cfd:	89 d6                	mov    esi,edx
  669cff:	48 89 c7             	mov    rdi,rax
  669d02:	e8 27 17 e5 ff       	call   4bb42e
  669d07:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  669d0b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  669d10:	0f 84 f4 00 00 00    	je     669e0a
  669d16:	48 8b 05 4b 42 82 01 	mov    rax,QWORD PTR [rip+0x182424b]        # 1e8df68
  669d1d:	48 89 c7             	mov    rdi,rax
  669d20:	e8 65 ad e6 ff       	call   4d4a8a
  669d25:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  669d29:	8b 92 6c 68 00 00    	mov    edx,DWORD PTR [rdx+0x686c]
  669d2f:	29 d0                	sub    eax,edx
  669d31:	83 f8 1d             	cmp    eax,0x1d
  669d34:	0f 9e c0             	setle  al
  669d37:	84 c0                	test   al,al
  669d39:	0f 85 ce 00 00 00    	jne    669e0d
  669d3f:	48 8b 05 22 42 82 01 	mov    rax,QWORD PTR [rip+0x1824222]        # 1e8df68
  669d46:	48 89 c7             	mov    rdi,rax
  669d49:	e8 3c ad e6 ff       	call   4d4a8a
  669d4e:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  669d52:	89 82 6c 68 00 00    	mov    DWORD PTR [rdx+0x686c],eax
  669d58:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  669d5c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  669d60:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  669d64:	8b 58 01             	mov    ebx,DWORD PTR [rax+0x1]
  669d67:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669d6b:	48 89 c7             	mov    rdi,rax
  669d6e:	e8 57 01 e5 ff       	call   4b9eca
  669d73:	39 c3                	cmp    ebx,eax
  669d75:	0f 94 c0             	sete   al
  669d78:	84 c0                	test   al,al
  669d7a:	0f 85 90 00 00 00    	jne    669e10
  669d80:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669d84:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  669d87:	85 c0                	test   eax,eax
  669d89:	0f 88 84 00 00 00    	js     669e13
  669d8f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669d93:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  669d96:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  669d99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669d9d:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  669da0:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  669da3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  669da7:	8b 48 01             	mov    ecx,DWORD PTR [rax+0x1]
  669daa:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  669dad:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  669db0:	89 c6                	mov    esi,eax
  669db2:	48 8b 05 2f 2c 82 01 	mov    rax,QWORD PTR [rip+0x1822c2f]        # 1e8c9e8
  669db9:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  669dc0:	e8 eb 79 fd ff       	call   6417b0
  669dc5:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  669dc8:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  669dcc:	7e 48                	jle    669e16
  669dce:	48 8b 05 f3 46 82 01 	mov    rax,QWORD PTR [rip+0x18246f3]        # 1e8e4c8
  669dd5:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669ddc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669ddf:	89 d6                	mov    esi,edx
  669de1:	48 89 c7             	mov    rdi,rax
  669de4:	e8 53 b1 e6 ff       	call   4d4f3c
  669de9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669ded:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  669df2:	74 25                	je     669e19
  669df4:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  669df7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  669dfb:	89 d6                	mov    esi,edx
  669dfd:	48 89 c7             	mov    rdi,rax
  669e00:	e8 f1 6a e7 ff       	call   4e08f6
  669e05:	eb 13                	jmp    669e1a
  669e07:	90                   	nop
  669e08:	eb 10                	jmp    669e1a
  669e0a:	90                   	nop
  669e0b:	eb 0d                	jmp    669e1a
  669e0d:	90                   	nop
  669e0e:	eb 0a                	jmp    669e1a
  669e10:	90                   	nop
  669e11:	eb 07                	jmp    669e1a
  669e13:	90                   	nop
  669e14:	eb 04                	jmp    669e1a
  669e16:	90                   	nop
  669e17:	eb 01                	jmp    669e1a
  669e19:	90                   	nop
  669e1a:	48 83 c4 58          	add    rsp,0x58
  669e1e:	5b                   	pop    rbx
  669e1f:	c9                   	leave
  669e20:	c3                   	ret
