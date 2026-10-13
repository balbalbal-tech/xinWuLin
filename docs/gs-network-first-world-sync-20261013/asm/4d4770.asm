
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4770:
  4d4770:	55                   	push   rbp
  4d4771:	48 89 e5             	mov    rbp,rsp
  4d4774:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4778:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  4d477c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4d4781:	74 52                	je     4d47d5
  4d4783:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4787:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d478b:	48 85 c0             	test   rax,rax
  4d478e:	74 48                	je     4d47d8
  4d4790:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d4794:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4d4798:	48 85 c0             	test   rax,rax
  4d479b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d479f:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  4d47a3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d47a7:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4d47ab:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4d47af:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4d47b3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4d47b7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47bb:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  4d47bf:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4d47c3:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  4d47c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d47cb:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  4d47cf:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  4d47d3:	eb 04                	jmp    4d47d9
  4d47d5:	90                   	nop
  4d47d6:	eb 01                	jmp    4d47d9
  4d47d8:	90                   	nop
  4d47d9:	c9                   	leave
  4d47da:	c3                   	ret
