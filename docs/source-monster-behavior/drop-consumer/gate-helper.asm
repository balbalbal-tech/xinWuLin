
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000aaa0e8:
  aaa0e8:	55                   	push   rbp
  aaa0e9:	48 89 e5             	mov    rbp,rsp
  aaa0ec:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  aaa0f0:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  aaa0f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  aaa0fb:	8b 00                	mov    eax,DWORD PTR [rax]
  aaa0fd:	85 c0                	test   eax,eax
  aaa0ff:	74 15                	je     aaa116
  aaa101:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  aaa105:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  aaa108:	3d 30 2a 00 00       	cmp    eax,0x2a30
  aaa10d:	76 07                	jbe    aaa116
  aaa10f:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  aaa116:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  aaa119:	c9                   	leave
  aaa11a:	c3                   	ret
