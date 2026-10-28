
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b96c:
  e0b96c:	55                   	push   rbp
  e0b96d:	48 89 e5             	mov    rbp,rsp
  e0b970:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e0b974:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  e0b977:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e0b97b:	78 16                	js     e0b993
  e0b97d:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e0b981:	7f 10                	jg     e0b993
  e0b983:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e0b986:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b98a:	48 63 d2             	movsxd rdx,edx
  e0b98d:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  e0b991:	eb 05                	jmp    e0b998
  e0b993:	b8 ff ff ff ff       	mov    eax,0xffffffff
  e0b998:	c9                   	leave
  e0b999:	c3                   	ret
