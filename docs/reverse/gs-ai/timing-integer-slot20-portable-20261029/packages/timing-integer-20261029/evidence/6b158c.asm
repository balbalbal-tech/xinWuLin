
sha256-ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:     file format elf64-x86-64


Disassembly of section .text:

00000000006b158c <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x77aa>:
  6b158c:	55                   	push   rbp
  6b158d:	48 89 e5             	mov    rbp,rsp
  6b1590:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b1594:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b1598:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  6b159f:	c9                   	leave
  6b15a0:	c3                   	ret
