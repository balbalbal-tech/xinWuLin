
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669582:
  669582:	55                   	push   rbp
  669583:	48 89 e5             	mov    rbp,rsp
  669586:	48 83 ec 30          	sub    rsp,0x30
  66958a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66958e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669591:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669595:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669598:	48 8b 05 29 4f 82 01 	mov    rax,QWORD PTR [rip+0x1824f29]        # 1e8e4c8
  66959f:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  6695a6:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6695a9:	89 d6                	mov    esi,edx
  6695ab:	48 89 c7             	mov    rdi,rax
  6695ae:	e8 89 b9 e6 ff       	call   4d4f3c
  6695b3:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  6695b7:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6695bc:	74 1d                	je     6695db
  6695be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6695c2:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6695c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6695ca:	8b 50 01             	mov    edx,DWORD PTR [rax+0x1]
  6695cd:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6695d1:	89 d6                	mov    esi,edx
  6695d3:	48 89 c7             	mov    rdi,rax
  6695d6:	e8 5b 3d e7 ff       	call   4dd336
  6695db:	c9                   	leave
  6695dc:	c3                   	ret
