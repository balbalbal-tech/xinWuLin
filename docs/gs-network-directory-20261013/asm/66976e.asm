
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066976e:
  66976e:	55                   	push   rbp
  66976f:	48 89 e5             	mov    rbp,rsp
  669772:	48 83 ec 30          	sub    rsp,0x30
  669776:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66977a:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66977d:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669781:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669784:	48 8b 05 3d 4d 82 01 	mov    rax,QWORD PTR [rip+0x1824d3d]        # 1e8e4c8
  66978b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669792:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669795:	89 d6                	mov    esi,edx
  669797:	48 89 c7             	mov    rdi,rax
  66979a:	e8 9d b7 e6 ff       	call   4d4f3c
  66979f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6697a3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6697a8:	74 1a                	je     6697c4
  6697aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6697ae:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6697b2:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  6697b9:	48 89 c6             	mov    rsi,rax
  6697bc:	48 89 d7             	mov    rdi,rdx
  6697bf:	e8 ba 83 ed ff       	call   541b7e
  6697c4:	c9                   	leave
  6697c5:	c3                   	ret
