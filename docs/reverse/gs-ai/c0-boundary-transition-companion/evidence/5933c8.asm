
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005933c8:
  5933c8:	55                   	push   rbp
  5933c9:	48 89 e5             	mov    rbp,rsp
  5933cc:	53                   	push   rbx
  5933cd:	48 83 ec 18          	sub    rsp,0x18
  5933d1:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5933d5:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5933d9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5933dd:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  5933e1:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  5933e5:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5933e9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5933ec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5933f0:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  5933f4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5933f8:	48 8b 58 08          	mov    rbx,QWORD PTR [rax+0x8]
  5933fc:	e8 84 ff ff ff       	call   593385
  593401:	48 89 c2             	mov    rdx,rax
  593404:	48 89 d0             	mov    rax,rdx
  593407:	48 01 c0             	add    rax,rax
  59340a:	48 01 d0             	add    rax,rdx
  59340d:	48 c1 e0 02          	shl    rax,0x2
  593411:	48 8d 14 03          	lea    rdx,[rbx+rax*1]
  593415:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  593419:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  59341d:	48 83 c4 18          	add    rsp,0x18
  593421:	5b                   	pop    rbx
  593422:	c9                   	leave
  593423:	c3                   	ret
