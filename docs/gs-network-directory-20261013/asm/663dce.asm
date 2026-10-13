
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663dce:
  663dce:	55                   	push   rbp
  663dcf:	48 89 e5             	mov    rbp,rsp
  663dd2:	53                   	push   rbx
  663dd3:	48 83 ec 58          	sub    rsp,0x58
  663dd7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  663ddb:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  663dde:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  663de2:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  663de5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  663de9:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  663ded:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663df1:	0f b6 40 04          	movzx  eax,BYTE PTR [rax+0x4]
  663df5:	0f b6 c0             	movzx  eax,al
  663df8:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  663dfb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663dff:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  663e03:	0f b6 c0             	movzx  eax,al
  663e06:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  663e09:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663e0d:	0f b6 40 06          	movzx  eax,BYTE PTR [rax+0x6]
  663e11:	0f b6 c0             	movzx  eax,al
  663e14:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  663e17:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663e1b:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  663e1f:	0f b6 c0             	movzx  eax,al
  663e22:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  663e25:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663e29:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  663e2d:	0f b6 c0             	movzx  eax,al
  663e30:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  663e33:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  663e37:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  663e3b:	0f b6 c0             	movzx  eax,al
  663e3e:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  663e41:	48 8b 05 80 a6 82 01 	mov    rax,QWORD PTR [rip+0x182a680]        # 1e8e4c8
  663e48:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663e4f:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  663e52:	89 d6                	mov    esi,edx
  663e54:	48 89 c7             	mov    rdi,rax
  663e57:	e8 e0 10 e7 ff       	call   4d4f3c
  663e5c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  663e60:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  663e65:	74 20                	je     663e87
  663e67:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  663e6b:	8b 75 c8             	mov    esi,DWORD PTR [rbp-0x38]
  663e6e:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  663e72:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  663e75:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  663e79:	41 89 f0             	mov    r8d,esi
  663e7c:	48 89 de             	mov    rsi,rbx
  663e7f:	48 89 c7             	mov    rdi,rax
  663e82:	e8 e5 9e e7 ff       	call   4ddd6c
  663e87:	48 83 c4 58          	add    rsp,0x58
  663e8b:	5b                   	pop    rbx
  663e8c:	c9                   	leave
  663e8d:	c3                   	ret
