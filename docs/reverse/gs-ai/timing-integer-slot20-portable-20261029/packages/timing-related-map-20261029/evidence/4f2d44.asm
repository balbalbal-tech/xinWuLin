
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f2d44 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9ec2>:
  4f2d44:	55                   	push   rbp
  4f2d45:	48 89 e5             	mov    rbp,rsp
  4f2d48:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f2d4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d50:	66 c7 00 00 00       	mov    WORD PTR [rax],0x0
  4f2d55:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d59:	66 c7 40 02 00 00    	mov    WORD PTR [rax+0x2],0x0
  4f2d5f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d63:	66 c7 40 04 00 00    	mov    WORD PTR [rax+0x4],0x0
  4f2d69:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d6d:	66 c7 40 06 00 00    	mov    WORD PTR [rax+0x6],0x0
  4f2d73:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d77:	c6 40 08 00          	mov    BYTE PTR [rax+0x8],0x0
  4f2d7b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d7f:	66 c7 40 0a 00 00    	mov    WORD PTR [rax+0xa],0x0
  4f2d85:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d89:	66 c7 40 0c 00 00    	mov    WORD PTR [rax+0xc],0x0
  4f2d8f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2d93:	66 c7 40 0e 00 00    	mov    WORD PTR [rax+0xe],0x0
  4f2d99:	c9                   	leave
  4f2d9a:	c3                   	ret
