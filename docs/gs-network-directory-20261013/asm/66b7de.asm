
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b7de:
  66b7de:	55                   	push   rbp
  66b7df:	48 89 e5             	mov    rbp,rsp
  66b7e2:	48 83 ec 30          	sub    rsp,0x30
  66b7e6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b7ea:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b7ed:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b7f1:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b7f4:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66b7fb:	00 
  66b7fc:	48 8b 05 c5 2c 82 01 	mov    rax,QWORD PTR [rip+0x1822cc5]        # 1e8e4c8
  66b803:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b80a:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b80d:	89 d6                	mov    esi,edx
  66b80f:	48 89 c7             	mov    rdi,rax
  66b812:	e8 25 97 e6 ff       	call   4d4f3c
  66b817:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b81b:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66b820:	74 1c                	je     66b83e
  66b822:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66b826:	74 19                	je     66b841
  66b828:	e8 2e 6d 00 00       	call   67255b
  66b82d:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b831:	48 89 d6             	mov    rsi,rdx
  66b834:	48 89 c7             	mov    rdi,rax
  66b837:	e8 3e c7 4e 00       	call   b57f7a
  66b83c:	eb 04                	jmp    66b842
  66b83e:	90                   	nop
  66b83f:	eb 01                	jmp    66b842
  66b841:	90                   	nop
  66b842:	c9                   	leave
  66b843:	c3                   	ret
