
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000592562:
  592562:	55                   	push   rbp
  592563:	48 89 e5             	mov    rbp,rsp
  592566:	48 83 ec 10          	sub    rsp,0x10
  59256a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  59256e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592572:	48 8d 50 10          	lea    rdx,[rax+0x10]
  592576:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59257a:	48 83 c0 30          	add    rax,0x30
  59257e:	48 89 d6             	mov    rsi,rdx
  592581:	48 89 c7             	mov    rdi,rax
  592584:	e8 67 0b 00 00       	call   5930f0
  592589:	c9                   	leave
  59258a:	c3                   	ret
