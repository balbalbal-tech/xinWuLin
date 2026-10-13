
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006696be:
  6696be:	55                   	push   rbp
  6696bf:	48 89 e5             	mov    rbp,rsp
  6696c2:	48 83 ec 30          	sub    rsp,0x30
  6696c6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6696ca:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6696cd:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  6696d1:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  6696d4:	48 8b 05 ed 4d 82 01 	mov    rax,QWORD PTR [rip+0x1824ded]        # 1e8e4c8
  6696db:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6696e2:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6696e5:	89 d6                	mov    esi,edx
  6696e7:	48 89 c7             	mov    rdi,rax
  6696ea:	e8 4d b8 e6 ff       	call   4d4f3c
  6696ef:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6696f3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6696f8:	74 1a                	je     669714
  6696fa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6696fe:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  669702:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  669709:	48 89 c6             	mov    rsi,rax
  66970c:	48 89 d7             	mov    rdi,rdx
  66970f:	e8 d6 8f ed ff       	call   5426ea
  669714:	c9                   	leave
  669715:	c3                   	ret
