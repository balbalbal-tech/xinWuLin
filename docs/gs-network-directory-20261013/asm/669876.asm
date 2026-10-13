
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669876:
  669876:	55                   	push   rbp
  669877:	48 89 e5             	mov    rbp,rsp
  66987a:	48 83 ec 30          	sub    rsp,0x30
  66987e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669882:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669885:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669889:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66988c:	48 8b 05 35 4c 82 01 	mov    rax,QWORD PTR [rip+0x1824c35]        # 1e8e4c8
  669893:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66989a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66989d:	89 d6                	mov    esi,edx
  66989f:	48 89 c7             	mov    rdi,rax
  6698a2:	e8 95 b6 e6 ff       	call   4d4f3c
  6698a7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6698ab:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6698b0:	74 1a                	je     6698cc
  6698b2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6698b6:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  6698ba:	48 81 c2 48 51 00 00 	add    rdx,0x5148
  6698c1:	48 89 c6             	mov    rsi,rax
  6698c4:	48 89 d7             	mov    rdi,rdx
  6698c7:	e8 d0 8f ed ff       	call   54289c
  6698cc:	c9                   	leave
  6698cd:	c3                   	ret
