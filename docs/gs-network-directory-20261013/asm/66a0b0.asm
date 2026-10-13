
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a0b0:
  66a0b0:	55                   	push   rbp
  66a0b1:	48 89 e5             	mov    rbp,rsp
  66a0b4:	48 83 ec 30          	sub    rsp,0x30
  66a0b8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66a0bc:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66a0bf:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66a0c3:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66a0c6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a0ca:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66a0ce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a0d2:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66a0d5:	85 c0                	test   eax,eax
  66a0d7:	74 0c                	je     66a0e5
  66a0d9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66a0dc:	89 c7                	mov    edi,eax
  66a0de:	e8 17 bc 78 00       	call   df5cfa
  66a0e3:	eb 0a                	jmp    66a0ef
  66a0e5:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66a0e8:	89 c7                	mov    edi,eax
  66a0ea:	e8 17 c1 78 00       	call   df6206
  66a0ef:	c9                   	leave
  66a0f0:	c3                   	ret
