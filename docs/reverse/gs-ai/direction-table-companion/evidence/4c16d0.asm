
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004c16d0:
  4c16d0:	55                   	push   rbp
  4c16d1:	48 89 e5             	mov    rbp,rsp
  4c16d4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4c16d8:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4c16db:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  4c16de:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4c16e2:	78 08                	js     4c16ec
  4c16e4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4c16e7:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  4c16ea:	7c 07                	jl     4c16f3
  4c16ec:	b8 ff ff ff ff       	mov    eax,0xffffffff
  4c16f1:	eb 20                	jmp    4c1713
  4c16f3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4c16f6:	c1 e0 06             	shl    eax,0x6
  4c16f9:	89 c2                	mov    edx,eax
  4c16fb:	c1 fa 1f             	sar    edx,0x1f
  4c16fe:	f7 7d e0             	idiv   DWORD PTR [rbp-0x20]
  4c1701:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4c1704:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4c1707:	48 98                	cdqe
  4c1709:	48 c1 e0 02          	shl    rax,0x2
  4c170d:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4c1711:	8b 00                	mov    eax,DWORD PTR [rax]
  4c1713:	c9                   	leave
  4c1714:	c3                   	ret
