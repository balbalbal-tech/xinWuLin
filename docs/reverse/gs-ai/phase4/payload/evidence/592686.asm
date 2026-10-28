
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000592686:
  592686:	55                   	push   rbp
  592687:	48 89 e5             	mov    rbp,rsp
  59268a:	48 83 ec 30          	sub    rsp,0x30
  59268e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  592692:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  592696:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  59269a:	48 89 d6             	mov    rsi,rdx
  59269d:	48 89 c7             	mov    rdi,rax
  5926a0:	e8 c5 fc ff ff       	call   59236a
  5926a5:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5926a9:	48 89 c7             	mov    rdi,rax
  5926ac:	e8 c3 0c 00 00       	call   593374
  5926b1:	c9                   	leave
  5926b2:	c3                   	ret
