
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059278c:
  59278c:	55                   	push   rbp
  59278d:	48 89 e5             	mov    rbp,rsp
  592790:	48 83 ec 10          	sub    rsp,0x10
  592794:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  592798:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59279c:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  5927a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927a4:	48 89 d6             	mov    rsi,rdx
  5927a7:	48 89 c7             	mov    rdi,rax
  5927aa:	e8 bf ff ff ff       	call   59276e
  5927af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927b3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  5927b7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927bb:	48 89 d6             	mov    rsi,rdx
  5927be:	48 89 c7             	mov    rdi,rax
  5927c1:	e8 d0 0b 00 00       	call   593396
  5927c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927ca:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  5927ce:	48 8d 50 08          	lea    rdx,[rax+0x8]
  5927d2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927d6:	48 83 c0 10          	add    rax,0x10
  5927da:	48 89 d6             	mov    rsi,rdx
  5927dd:	48 89 c7             	mov    rdi,rax
  5927e0:	e8 e3 0b 00 00       	call   5933c8
  5927e5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927e9:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  5927ed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5927f1:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  5927f5:	c9                   	leave
  5927f6:	c3                   	ret
