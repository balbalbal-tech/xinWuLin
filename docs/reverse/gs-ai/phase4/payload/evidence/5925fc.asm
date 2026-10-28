
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005925fc:
  5925fc:	55                   	push   rbp
  5925fd:	48 89 e5             	mov    rbp,rsp
  592600:	48 83 ec 10          	sub    rsp,0x10
  592604:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  592608:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59260c:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  592610:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592614:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  592618:	48 83 e8 14          	sub    rax,0x14
  59261c:	48 39 c2             	cmp    rdx,rax
  59261f:	74 2d                	je     59264e
  592621:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592625:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  592629:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59262d:	48 89 d6             	mov    rsi,rdx
  592630:	48 89 c7             	mov    rdi,rax
  592633:	e8 90 0c 00 00       	call   5932c8
  592638:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  59263c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  592640:	48 8d 50 14          	lea    rdx,[rax+0x14]
  592644:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592648:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  59264c:	eb 0c                	jmp    59265a
  59264e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  592652:	48 89 c7             	mov    rdi,rax
  592655:	e8 8c 0c 00 00       	call   5932e6
  59265a:	c9                   	leave
  59265b:	c3                   	ret
