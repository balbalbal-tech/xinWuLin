
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669e90:
  669e90:	55                   	push   rbp
  669e91:	48 89 e5             	mov    rbp,rsp
  669e94:	48 83 ec 30          	sub    rsp,0x30
  669e98:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669e9c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669e9f:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669ea3:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669ea6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669eaa:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  669eae:	48 8b 05 13 46 82 01 	mov    rax,QWORD PTR [rip+0x1824613]        # 1e8e4c8
  669eb5:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669ebc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669ebf:	89 d6                	mov    esi,edx
  669ec1:	48 89 c7             	mov    rdi,rax
  669ec4:	e8 73 b0 e6 ff       	call   4d4f3c
  669ec9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669ecd:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669ed2:	74 27                	je     669efb
  669ed4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669ed8:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  669edc:	0f b6 d0             	movzx  edx,al
  669edf:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  669ee3:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  669ee6:	48 8b 4d f8          	mov    rcx,QWORD PTR [rbp-0x8]
  669eea:	48 81 c1 20 5b 00 00 	add    rcx,0x5b20
  669ef1:	89 c6                	mov    esi,eax
  669ef3:	48 89 cf             	mov    rdi,rcx
  669ef6:	e8 73 65 ea ff       	call   51046e
  669efb:	c9                   	leave
  669efc:	c3                   	ret
