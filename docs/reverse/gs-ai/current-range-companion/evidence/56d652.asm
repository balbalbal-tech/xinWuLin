
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d652:
  56d652:	55                   	push   rbp
  56d653:	48 89 e5             	mov    rbp,rsp
  56d656:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d65a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d65e:	0f b6 80 92 13 00 00 	movzx  eax,BYTE PTR [rax+0x1392]
  56d665:	0f be c0             	movsx  eax,al
  56d668:	c9                   	leave
  56d669:	c3                   	ret
