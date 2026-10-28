
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d6eda:
  5d6eda:	55                   	push   rbp
  5d6edb:	48 89 e5             	mov    rbp,rsp
  5d6ede:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d6ee2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d6ee6:	0f b6 40 78          	movzx  eax,BYTE PTR [rax+0x78]
  5d6eea:	0f be c0             	movsx  eax,al
  5d6eed:	c9                   	leave
  5d6eee:	c3                   	ret
