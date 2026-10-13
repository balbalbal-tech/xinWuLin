
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000045d3a8 <_ZN6KMutexD1Ev@@Base+0x1c9c>:
  45d3a8:	55                   	push   rbp
  45d3a9:	48 89 e5             	mov    rbp,rsp
  45d3ac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  45d3b0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  45d3b4:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  45d3b8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  45d3bc:	8b 10                	mov    edx,DWORD PTR [rax]
  45d3be:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  45d3c2:	8b 00                	mov    eax,DWORD PTR [rax]
  45d3c4:	39 c2                	cmp    edx,eax
  45d3c6:	0f 92 c0             	setb   al
  45d3c9:	c9                   	leave
  45d3ca:	c3                   	ret
  45d3cb:	90                   	nop
