
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae21f:
  5ae21f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae223:	0f b6 40 4f          	movzx  eax,BYTE PTR [rax+0x4f]
  5ae227:	66 0f be d0          	movsx  dx,al
  5ae22b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae22f:	66 89 90 ba 18 00 00 	mov    WORD PTR [rax+0x18ba],dx
  5ae236:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae23a:	0f b6 40 51          	movzx  eax,BYTE PTR [rax+0x51]
  5ae23e:	66 0f be d0          	movsx  dx,al
  5ae242:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae246:	66 89 90 bc 18 00 00 	mov    WORD PTR [rax+0x18bc],dx
  5ae24d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae251:	0f b6 40 50          	movzx  eax,BYTE PTR [rax+0x50]
  5ae255:	66 0f be d0          	movsx  dx,al
  5ae259:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae25d:	66 89 90 be 18 00 00 	mov    WORD PTR [rax+0x18be],dx
