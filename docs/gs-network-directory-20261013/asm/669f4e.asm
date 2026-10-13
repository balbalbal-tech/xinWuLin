
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669f4e:
  669f4e:	55                   	push   rbp
  669f4f:	48 89 e5             	mov    rbp,rsp
  669f52:	53                   	push   rbx
  669f53:	48 83 ec 38          	sub    rsp,0x38
  669f57:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  669f5b:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  669f5e:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  669f62:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  669f65:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  669f69:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  669f6d:	48 8b 05 54 45 82 01 	mov    rax,QWORD PTR [rip+0x1824554]        # 1e8e4c8
  669f74:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669f7b:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  669f7e:	89 d6                	mov    esi,edx
  669f80:	48 89 c7             	mov    rdi,rax
  669f83:	e8 b4 af e6 ff       	call   4d4f3c
  669f88:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  669f8c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  669f91:	74 44                	je     669fd7
  669f93:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669f97:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  669f9b:	0f b7 f0             	movzx  esi,ax
  669f9e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669fa2:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  669fa6:	0f b6 c8             	movzx  ecx,al
  669fa9:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669fad:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  669fb1:	0f b6 d0             	movzx  edx,al
  669fb4:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  669fb8:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669fbc:	0f b6 c0             	movzx  eax,al
  669fbf:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  669fc3:	48 81 c3 a8 03 00 00 	add    rbx,0x3a8
  669fca:	41 89 f0             	mov    r8d,esi
  669fcd:	89 c6                	mov    esi,eax
  669fcf:	48 89 df             	mov    rdi,rbx
  669fd2:	e8 73 1a 10 00       	call   76ba4a
  669fd7:	48 83 c4 38          	add    rsp,0x38
  669fdb:	5b                   	pop    rbx
  669fdc:	c9                   	leave
  669fdd:	c3                   	ret
