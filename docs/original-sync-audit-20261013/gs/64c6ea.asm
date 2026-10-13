
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000064c6ea:
  64c6ea:	55                   	push   rbp
  64c6eb:	48 89 e5             	mov    rbp,rsp
  64c6ee:	53                   	push   rbx
  64c6ef:	48 83 ec 38          	sub    rsp,0x38
  64c6f3:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  64c6f7:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  64c6fa:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  64c6fd:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  64c700:	c6 45 e0 32          	mov    BYTE PTR [rbp-0x20],0x32
  64c704:	c6 45 e1 03          	mov    BYTE PTR [rbp-0x1f],0x3
  64c708:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  64c70b:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  64c70f:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64c712:	66 89 45 e4          	mov    WORD PTR [rbp-0x1c],ax
  64c716:	48 8b 05 ab 1d 84 01 	mov    rax,QWORD PTR [rip+0x1841dab]        # 1e8e4c8
  64c71d:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64c724:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  64c728:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  64c72b:	ba 06 00 00 00       	mov    edx,0x6
  64c730:	48 89 de             	mov    rsi,rbx
  64c733:	89 cf                	mov    edi,ecx
  64c735:	ff d0                	call   rax
  64c737:	48 83 c4 38          	add    rsp,0x38
  64c73b:	5b                   	pop    rbx
  64c73c:	c9                   	leave
  64c73d:	c3                   	ret
