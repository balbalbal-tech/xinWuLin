
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000059258c:
  59258c:	55                   	push   rbp
  59258d:	48 89 e5             	mov    rbp,rsp
  592590:	48 83 ec 10          	sub    rsp,0x10
  592594:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  592598:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  59259c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925a0:	48 8b 50 30          	mov    rdx,QWORD PTR [rax+0x30]
  5925a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925a8:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  5925ac:	48 83 e8 14          	sub    rax,0x14
  5925b0:	48 39 c2             	cmp    rdx,rax
  5925b3:	74 31                	je     5925e6
  5925b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925b9:	48 8b 48 30          	mov    rcx,QWORD PTR [rax+0x30]
  5925bd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925c1:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5925c5:	48 89 ce             	mov    rsi,rcx
  5925c8:	48 89 c7             	mov    rdi,rax
  5925cb:	e8 d0 0b 00 00       	call   5931a0
  5925d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925d4:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  5925d8:	48 8d 50 14          	lea    rdx,[rax+0x14]
  5925dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925e0:	48 89 50 30          	mov    QWORD PTR [rax+0x30],rdx
  5925e4:	eb 13                	jmp    5925f9
  5925e6:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5925ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5925ee:	48 89 d6             	mov    rsi,rdx
  5925f1:	48 89 c7             	mov    rdi,rax
  5925f4:	e8 ef 0b 00 00       	call   5931e8
  5925f9:	c9                   	leave
  5925fa:	c3                   	ret
