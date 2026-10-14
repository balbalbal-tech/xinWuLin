
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006005ae:
  6005ae:	55                   	push   rbp
  6005af:	48 89 e5             	mov    rbp,rsp
  6005b2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6005b6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6005b9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6005bc:	89 c2                	mov    edx,eax
  6005be:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6005c2:	88 90 94 00 00 00    	mov    BYTE PTR [rax+0x94],dl
  6005c8:	c9                   	leave
  6005c9:	c3                   	ret
