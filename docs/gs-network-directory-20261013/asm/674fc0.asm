
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000674fc0:
  674fc0:	55                   	push   rbp
  674fc1:	48 89 e5             	mov    rbp,rsp
  674fc4:	48 83 ec 20          	sub    rsp,0x20
  674fc8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  674fcc:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  674fcf:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  674fd3:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  674fd6:	44 89 45 e0          	mov    DWORD PTR [rbp-0x20],r8d
  674fda:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  674fde:	74 4a                	je     67502a
  674fe0:	48 8b 05 e1 94 81 01 	mov    rax,QWORD PTR [rip+0x18194e1]        # 1e8e4c8
  674fe7:	48 8b 80 a8 07 13 00 	mov    rax,QWORD PTR [rax+0x1307a8]
  674fee:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  674ff1:	89 d6                	mov    esi,edx
  674ff3:	48 89 c7             	mov    rdi,rax
  674ff6:	e8 e5 03 e6 ff       	call   4d53e0
  674ffb:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  674ffe:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  675002:	41 89 c8             	mov    r8d,ecx
  675005:	48 89 d1             	mov    rcx,rdx
  675008:	48 89 c2             	mov    rdx,rax
  67500b:	48 8b 05 66 6b 81 01 	mov    rax,QWORD PTR [rip+0x1816b66]        # 1e8bb78
  675012:	48 89 c6             	mov    rsi,rax
  675015:	48 8b 05 cc 79 81 01 	mov    rax,QWORD PTR [rip+0x18179cc]        # 1e8c9e8
  67501c:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  675023:	e8 12 36 fd ff       	call   64863a
  675028:	eb 48                	jmp    675072
  67502a:	48 8b 05 97 94 81 01 	mov    rax,QWORD PTR [rip+0x1819497]        # 1e8e4c8
  675031:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  675038:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  67503b:	89 d6                	mov    esi,edx
  67503d:	48 89 c7             	mov    rdi,rax
  675040:	e8 f7 fe e5 ff       	call   4d4f3c
  675045:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  675048:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  67504c:	41 89 c8             	mov    r8d,ecx
  67504f:	48 89 d1             	mov    rcx,rdx
  675052:	48 89 c2             	mov    rdx,rax
  675055:	48 8b 05 1c 6b 81 01 	mov    rax,QWORD PTR [rip+0x1816b1c]        # 1e8bb78
  67505c:	48 89 c6             	mov    rsi,rax
  67505f:	48 8b 05 82 79 81 01 	mov    rax,QWORD PTR [rip+0x1817982]        # 1e8c9e8
  675066:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  67506d:	e8 c8 35 fd ff       	call   64863a
  675072:	c9                   	leave
  675073:	c3                   	ret
