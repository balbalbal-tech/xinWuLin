
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059276e:
  59276e:	55                   	push   rbp
  59276f:	48 89 e5             	mov    rbp,rsp
  592772:	48 83 ec 10          	sub    rsp,0x10
  592776:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  59277a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  59277e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  592782:	48 89 c7             	mov    rdi,rax
  592785:	e8 da ff ff ff       	call   592764
  59278a:	c9                   	leave
  59278b:	c3                   	ret
