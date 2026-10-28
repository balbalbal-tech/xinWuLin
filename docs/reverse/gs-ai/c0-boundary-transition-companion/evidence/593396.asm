
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000593396:
  593396:	55                   	push   rbp
  593397:	48 89 e5             	mov    rbp,rsp
  59339a:	48 83 ec 10          	sub    rsp,0x10
  59339e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5933a2:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5933a6:	bf 0c 00 00 00       	mov    edi,0xc
  5933ab:	e8 49 e8 ff ff       	call   591bf9
  5933b0:	48 89 c2             	mov    rdx,rax
  5933b3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5933b7:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  5933bb:	48 89 ce             	mov    rsi,rcx
  5933be:	48 89 c7             	mov    rdi,rax
  5933c1:	e8 f4 07 00 00       	call   593bba
  5933c6:	c9                   	leave
  5933c7:	c3                   	ret
