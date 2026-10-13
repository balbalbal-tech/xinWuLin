
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9edc <Decrypt@@Base+0xc70d>:
  4b9edc:	55                   	push   rbp
  4b9edd:	48 89 e5             	mov    rbp,rsp
  4b9ee0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9ee4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9ee8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4b9eeb:	c9                   	leave
  4b9eec:	c3                   	ret
  4b9eed:	90                   	nop
