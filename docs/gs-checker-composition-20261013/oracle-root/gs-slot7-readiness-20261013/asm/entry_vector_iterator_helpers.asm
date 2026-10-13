
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000539552 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7c84>:
  539552:	55                   	push   rbp
  539553:	48 89 e5             	mov    rbp,rsp
  539556:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  53955a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  53955e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  539562:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  539565:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  539569:	48 89 10             	mov    QWORD PTR [rax],rdx
  53956c:	c9                   	leave
  53956d:	c3                   	ret
  53956e:	55                   	push   rbp
  53956f:	48 89 e5             	mov    rbp,rsp
  539572:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  539576:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53957a:	c9                   	leave
  53957b:	c3                   	ret
