
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>:
  74cf86:	55                   	push   rbp
  74cf87:	48 89 e5             	mov    rbp,rsp
  74cf8a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  74cf8e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74cf92:	0f b6 80 2d 06 00 00 	movzx  eax,BYTE PTR [rax+0x62d]
  74cf99:	0f b6 c0             	movzx  eax,al
  74cf9c:	c9                   	leave
  74cf9d:	c3                   	ret
