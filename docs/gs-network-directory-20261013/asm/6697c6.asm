
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006697c6:
  6697c6:	55                   	push   rbp
  6697c7:	48 89 e5             	mov    rbp,rsp
  6697ca:	48 83 ec 30          	sub    rsp,0x30
  6697ce:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6697d2:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6697d5:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  6697d9:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  6697dc:	48 8b 05 e5 4c 82 01 	mov    rax,QWORD PTR [rip+0x1824ce5]        # 1e8e4c8
  6697e3:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6697ea:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6697ed:	89 d6                	mov    esi,edx
  6697ef:	48 89 c7             	mov    rdi,rax
  6697f2:	e8 45 b7 e6 ff       	call   4d4f3c
  6697f7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6697fb:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669800:	74 1a                	je     66981c
  669802:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669806:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66980a:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  669811:	48 89 c6             	mov    rsi,rax
  669814:	48 89 d7             	mov    rdi,rdx
  669817:	e8 30 86 ed ff       	call   541e4c
  66981c:	c9                   	leave
  66981d:	c3                   	ret
