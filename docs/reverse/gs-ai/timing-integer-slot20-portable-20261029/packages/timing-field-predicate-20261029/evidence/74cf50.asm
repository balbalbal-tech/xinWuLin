
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074cf50 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d37c>:
  74cf50:	55                   	push   rbp
  74cf51:	48 89 e5             	mov    rbp,rsp
  74cf54:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  74cf58:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74cf5c:	0f b6 80 2c 06 00 00 	movzx  eax,BYTE PTR [rax+0x62c]
  74cf63:	0f b6 c0             	movzx  eax,al
  74cf66:	c9                   	leave
  74cf67:	c3                   	ret
