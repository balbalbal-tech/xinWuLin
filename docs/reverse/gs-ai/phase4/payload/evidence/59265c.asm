
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059265c:
  59265c:	55                   	push   rbp
  59265d:	48 89 e5             	mov    rbp,rsp
  592660:	48 83 ec 10          	sub    rsp,0x10
  592664:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  592668:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59266c:	48 8d 50 10          	lea    rdx,[rax+0x10]
  592670:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592674:	48 83 c0 30          	add    rax,0x30
  592678:	48 89 d6             	mov    rsi,rdx
  59267b:	48 89 c7             	mov    rdi,rax
  59267e:	e8 ce 0c 00 00       	call   593351
  592683:	c9                   	leave
  592684:	c3                   	ret
