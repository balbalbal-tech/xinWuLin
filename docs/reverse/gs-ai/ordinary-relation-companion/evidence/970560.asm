
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000970560:
  970560:	55                   	push   rbp
  970561:	48 89 e5             	mov    rbp,rsp
  970564:	48 83 ec 10          	sub    rsp,0x10
  970568:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  97056c:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  970570:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  970574:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  970578:	48 89 d6             	mov    rsi,rdx
  97057b:	48 89 c7             	mov    rdi,rax
  97057e:	e8 b7 01 00 00       	call   97073a
  970583:	c9                   	leave
  970584:	c3                   	ret
