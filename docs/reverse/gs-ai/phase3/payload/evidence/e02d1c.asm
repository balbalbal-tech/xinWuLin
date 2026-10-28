
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e02d1c:
  e02d1c:	55                   	push   rbp
  e02d1d:	48 89 e5             	mov    rbp,rsp
  e02d20:	48 83 ec 10          	sub    rsp,0x10
  e02d24:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e02d28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d2c:	48 89 c7             	mov    rdi,rax
  e02d2f:	e8 44 5e 00 00       	call   e08b78
  e02d34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d38:	48 8b 15 d1 94 08 01 	mov    rdx,QWORD PTR [rip+0x10894d1]        # 1e8c210
  e02d3f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  e02d43:	48 89 10             	mov    QWORD PTR [rax],rdx
  e02d46:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d4a:	48 c7 40 20 41 00 00 	mov    QWORD PTR [rax+0x20],0x41
  e02d51:	00 
  e02d52:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d56:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  e02d5d:	00 
  e02d5e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d62:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  e02d69:	00 
  e02d6a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d6e:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  e02d75:	00 
  e02d76:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d7a:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  e02d81:	00 
  e02d82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d86:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  e02d8d:	00 
  e02d8e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02d92:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  e02d99:	c1 00 00 00 
  e02d9d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02da1:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  e02da8:	00 00 00 00 
  e02dac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02db0:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  e02db7:	c9 00 00 00 
  e02dbb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02dbf:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  e02dc6:	00 00 00 00 
  e02dca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02dce:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  e02dd5:	a1 00 00 00 
  e02dd9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02ddd:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  e02de4:	00 00 00 00 
  e02de8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02dec:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  e02df3:	e1 00 00 00 
  e02df7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e02dfb:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  e02e02:	00 00 00 00 
  e02e06:	c9                   	leave
  e02e07:	c3                   	ret
