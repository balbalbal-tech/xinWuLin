
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005931a0:
  5931a0:	55                   	push   rbp
  5931a1:	48 89 e5             	mov    rbp,rsp
  5931a4:	48 83 ec 20          	sub    rsp,0x20
  5931a8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5931ac:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5931b0:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5931b4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5931b8:	48 89 c6             	mov    rsi,rax
  5931bb:	bf 14 00 00 00       	mov    edi,0x14
  5931c0:	e8 71 9f ec ff       	call   45d136
  5931c5:	48 89 c2             	mov    rdx,rax
  5931c8:	48 85 d2             	test   rdx,rdx
  5931cb:	74 18                	je     5931e5
  5931cd:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5931d1:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5931d4:	48 89 08             	mov    QWORD PTR [rax],rcx
  5931d7:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  5931db:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  5931df:	8b 52 10             	mov    edx,DWORD PTR [rdx+0x10]
  5931e2:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  5931e5:	c9                   	leave
  5931e6:	c3                   	ret
