
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000061b6c8:
  61b6c8:	55                   	push   rbp
  61b6c9:	48 89 e5             	mov    rbp,rsp
  61b6cc:	48 83 ec 10          	sub    rsp,0x10
  61b6d0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61b6d4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b6d8:	48 89 c7             	mov    rdi,rax
  61b6db:	e8 70 15 00 00       	call   61cc50
  61b6e0:	c9                   	leave
  61b6e1:	c3                   	ret
  61b6e2:	55                   	push   rbp
  61b6e3:	48 89 e5             	mov    rbp,rsp
  61b6e6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  61b6ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b6ee:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  61b6f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b6f9:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  61b700:	00 
  61b701:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b705:	48 8d 50 08          	lea    rdx,[rax+0x8]
  61b709:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b70d:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  61b711:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b715:	48 8d 50 08          	lea    rdx,[rax+0x8]
  61b719:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  61b71d:	48 89 50 20          	mov    QWORD PTR [rax+0x20],rdx
  61b721:	c9                   	leave
  61b722:	c3                   	ret
  61b723:	90                   	nop
