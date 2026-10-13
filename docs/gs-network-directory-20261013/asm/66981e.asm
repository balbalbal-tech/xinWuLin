
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066981e:
  66981e:	55                   	push   rbp
  66981f:	48 89 e5             	mov    rbp,rsp
  669822:	48 83 ec 30          	sub    rsp,0x30
  669826:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66982a:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66982d:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669831:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669834:	48 8b 05 8d 4c 82 01 	mov    rax,QWORD PTR [rip+0x1824c8d]        # 1e8e4c8
  66983b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669842:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669845:	89 d6                	mov    esi,edx
  669847:	48 89 c7             	mov    rdi,rax
  66984a:	e8 ed b6 e6 ff       	call   4d4f3c
  66984f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669853:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669858:	74 1a                	je     669874
  66985a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66985e:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  669862:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  669869:	48 89 c6             	mov    rsi,rax
  66986c:	48 89 d7             	mov    rdi,rdx
  66986f:	e8 44 87 ed ff       	call   541fb8
  669874:	c9                   	leave
  669875:	c3                   	ret
