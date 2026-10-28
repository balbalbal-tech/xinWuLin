
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4a00:
  4d4a00:	55                   	push   rbp
  4d4a01:	48 89 e5             	mov    rbp,rsp
  4d4a04:	48 83 ec 10          	sub    rsp,0x10
  4d4a08:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  4d4a0b:	bf 64 00 00 00       	mov    edi,0x64
  4d4a10:	e8 b1 de a8 00       	call   f628c6
  4d4a15:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  4d4a18:	0f 9c c0             	setl   al
  4d4a1b:	0f b6 c0             	movzx  eax,al
  4d4a1e:	c9                   	leave
  4d4a1f:	c3                   	ret
