
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566a70:
  566a70:	55                   	push   rbp
  566a71:	48 89 e5             	mov    rbp,rsp
  566a74:	48 83 ec 10          	sub    rsp,0x10
  566a78:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566a7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a80:	48 89 c7             	mov    rdi,rax
  566a83:	e8 f0 20 8a 00       	call   e08b78
  566a88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a8c:	48 8b 15 fd 58 92 01 	mov    rdx,QWORD PTR [rip+0x19258fd]        # 1e8c390
  566a93:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566a97:	48 89 10             	mov    QWORD PTR [rax],rdx
  566a9a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566a9e:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  566aa5:	00 
  566aa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566aaa:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  566ab1:	00 
  566ab2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ab6:	48 c7 40 30 69 00 00 	mov    QWORD PTR [rax+0x30],0x69
  566abd:	00 
  566abe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ac2:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  566ac9:	00 
  566aca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ace:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  566ad5:	00 
  566ad6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ada:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  566ae1:	00 
  566ae2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ae6:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  566aed:	c1 00 00 00 
  566af1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566af5:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  566afc:	00 00 00 00 
  566b00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b04:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xd1
  566b0b:	d1 00 00 00 
  566b0f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b13:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  566b1a:	00 00 00 00 
  566b1e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b22:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  566b29:	a1 00 00 00 
  566b2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b31:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  566b38:	00 00 00 00 
  566b3c:	c9                   	leave
  566b3d:	c3                   	ret
