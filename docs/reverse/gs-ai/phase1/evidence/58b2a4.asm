
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b2a4:
  58b2a4:	55                   	push   rbp
  58b2a5:	48 89 e5             	mov    rbp,rsp
  58b2a8:	48 83 ec 10          	sub    rsp,0x10
  58b2ac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58b2b0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b2b4:	48 8b 88 b0 00 00 00 	mov    rcx,QWORD PTR [rax+0xb0]
  58b2bb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b2bf:	ba 00 00 00 00       	mov    edx,0x0
  58b2c4:	48 89 ce             	mov    rsi,rcx
  58b2c7:	48 89 c7             	mov    rdi,rax
  58b2ca:	e8 ed fe ff ff       	call   58b1bc
  58b2cf:	c9                   	leave
  58b2d0:	c3                   	ret
