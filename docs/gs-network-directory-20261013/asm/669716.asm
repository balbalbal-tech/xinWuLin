
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669716:
  669716:	55                   	push   rbp
  669717:	48 89 e5             	mov    rbp,rsp
  66971a:	48 83 ec 30          	sub    rsp,0x30
  66971e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669722:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669725:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669729:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66972c:	48 8b 05 95 4d 82 01 	mov    rax,QWORD PTR [rip+0x1824d95]        # 1e8e4c8
  669733:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66973a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66973d:	89 d6                	mov    esi,edx
  66973f:	48 89 c7             	mov    rdi,rax
  669742:	e8 f5 b7 e6 ff       	call   4d4f3c
  669747:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66974b:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669750:	74 1a                	je     66976c
  669752:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669756:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66975a:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  669761:	48 89 c6             	mov    rsi,rax
  669764:	48 89 d7             	mov    rdi,rdx
  669767:	e8 f2 8c ed ff       	call   54245e
  66976c:	c9                   	leave
  66976d:	c3                   	ret
