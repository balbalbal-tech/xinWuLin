
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b778:
  66b778:	55                   	push   rbp
  66b779:	48 89 e5             	mov    rbp,rsp
  66b77c:	48 83 ec 30          	sub    rsp,0x30
  66b780:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b784:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b787:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b78b:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b78e:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66b795:	00 
  66b796:	48 8b 05 2b 2d 82 01 	mov    rax,QWORD PTR [rip+0x1822d2b]        # 1e8e4c8
  66b79d:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b7a4:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b7a7:	89 d6                	mov    esi,edx
  66b7a9:	48 89 c7             	mov    rdi,rax
  66b7ac:	e8 8b 97 e6 ff       	call   4d4f3c
  66b7b1:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b7b5:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66b7ba:	74 1c                	je     66b7d8
  66b7bc:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66b7c0:	74 19                	je     66b7db
  66b7c2:	e8 87 6d 00 00       	call   67254e
  66b7c7:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b7cb:	48 89 d6             	mov    rsi,rdx
  66b7ce:	48 89 c7             	mov    rdi,rax
  66b7d1:	e8 f8 1e 4e 00       	call   b4d6ce
  66b7d6:	eb 04                	jmp    66b7dc
  66b7d8:	90                   	nop
  66b7d9:	eb 01                	jmp    66b7dc
  66b7db:	90                   	nop
  66b7dc:	c9                   	leave
  66b7dd:	c3                   	ret
