
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d8590:
  6d8590:	55                   	push   rbp
  6d8591:	48 89 e5             	mov    rbp,rsp
  6d8594:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6d8598:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d859c:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  6d859f:	8d 50 01             	lea    edx,[rax+0x1]
  6d85a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6d85a6:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6d85a9:	c9                   	leave
  6d85aa:	c3                   	ret
