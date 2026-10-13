
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b844:
  66b844:	55                   	push   rbp
  66b845:	48 89 e5             	mov    rbp,rsp
  66b848:	48 83 ec 30          	sub    rsp,0x30
  66b84c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b850:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b853:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b857:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b85a:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66b861:	00 
  66b862:	48 8b 05 5f 2c 82 01 	mov    rax,QWORD PTR [rip+0x1822c5f]        # 1e8e4c8
  66b869:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b870:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b873:	89 d6                	mov    esi,edx
  66b875:	48 89 c7             	mov    rdi,rax
  66b878:	e8 bf 96 e6 ff       	call   4d4f3c
  66b87d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b881:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66b886:	74 1c                	je     66b8a4
  66b888:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66b88c:	74 19                	je     66b8a7
  66b88e:	e8 c8 6c 00 00       	call   67255b
  66b893:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b897:	48 89 d6             	mov    rsi,rdx
  66b89a:	48 89 c7             	mov    rdi,rax
  66b89d:	e8 bc cd 4e 00       	call   b5865e
  66b8a2:	eb 04                	jmp    66b8a8
  66b8a4:	90                   	nop
  66b8a5:	eb 01                	jmp    66b8a8
  66b8a7:	90                   	nop
  66b8a8:	c9                   	leave
  66b8a9:	c3                   	ret
