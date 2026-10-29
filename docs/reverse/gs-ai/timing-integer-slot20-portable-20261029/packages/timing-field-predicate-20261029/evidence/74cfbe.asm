
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074cfbe <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3ea>:
  74cfbe:	55                   	push   rbp
  74cfbf:	48 89 e5             	mov    rbp,rsp
  74cfc2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  74cfc6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  74cfca:	0f b7 80 2e 06 00 00 	movzx  eax,WORD PTR [rax+0x62e]
  74cfd1:	0f b7 c0             	movzx  eax,ax
  74cfd4:	c9                   	leave
  74cfd5:	c3                   	ret
