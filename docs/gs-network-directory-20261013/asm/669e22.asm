
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669e22:
  669e22:	55                   	push   rbp
  669e23:	48 89 e5             	mov    rbp,rsp
  669e26:	48 83 ec 30          	sub    rsp,0x30
  669e2a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669e2e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669e31:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669e35:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669e38:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669e3c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  669e40:	48 8b 05 81 46 82 01 	mov    rax,QWORD PTR [rip+0x1824681]        # 1e8e4c8
  669e47:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669e4e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669e51:	89 d6                	mov    esi,edx
  669e53:	48 89 c7             	mov    rdi,rax
  669e56:	e8 e1 b0 e6 ff       	call   4d4f3c
  669e5b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669e5f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669e64:	74 27                	je     669e8d
  669e66:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669e6a:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669e6e:	0f be d0             	movsx  edx,al
  669e71:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669e75:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  669e78:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  669e7c:	48 81 c1 20 5b 00 00 	add    rcx,0x5b20
  669e83:	89 c6                	mov    esi,eax
  669e85:	48 89 cf             	mov    rdi,rcx
  669e88:	e8 d5 62 ea ff       	call   510162
  669e8d:	c9                   	leave
  669e8e:	c3                   	ret
