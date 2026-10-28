
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000591bf9:
  591bf9:	55                   	push   rbp
  591bfa:	48 89 e5             	mov    rbp,rsp
  591bfd:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  591c01:	48 81 7d f8 ff 01 00 	cmp    QWORD PTR [rbp-0x8],0x1ff
  591c08:	00 
  591c09:	77 10                	ja     591c1b
  591c0b:	b8 00 02 00 00       	mov    eax,0x200
  591c10:	ba 00 00 00 00       	mov    edx,0x0
  591c15:	48 f7 75 f8          	div    QWORD PTR [rbp-0x8]
  591c19:	eb 05                	jmp    591c20
  591c1b:	b8 01 00 00 00       	mov    eax,0x1
  591c20:	c9                   	leave
  591c21:	c3                   	ret
