
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f57404:
  f57404:	55                   	push   rbp
  f57405:	48 89 e5             	mov    rbp,rsp
  f57408:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5740c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f57410:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f57414:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57418:	eb 10                	jmp    f5742a
  f5741a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5741e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57421:	3c 3d                	cmp    al,0x3d
  f57423:	74 17                	je     f5743c
  f57425:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f5742a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5742e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57431:	84 c0                	test   al,al
  f57433:	0f 95 c0             	setne  al
  f57436:	84 c0                	test   al,al
  f57438:	75 e0                	jne    f5741a
  f5743a:	eb 01                	jmp    f5743d
  f5743c:	90                   	nop
  f5743d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57441:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f57444:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57448:	48 83 c0 01          	add    rax,0x1
  f5744c:	c9                   	leave
  f5744d:	c3                   	ret
