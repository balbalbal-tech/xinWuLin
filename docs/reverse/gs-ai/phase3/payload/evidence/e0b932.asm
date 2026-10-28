
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0b932:
  e0b932:	55                   	push   rbp
  e0b933:	48 89 e5             	mov    rbp,rsp
  e0b936:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  e0b93a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  e0b93d:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  e0b940:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e0b944:	78 1e                	js     e0b964
  e0b946:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e0b94a:	7f 18                	jg     e0b964
  e0b94c:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  e0b94f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0b953:	48 63 d2             	movsxd rdx,edx
  e0b956:	8b 4d f0             	mov    ecx,DWORD PTR [rbp-0x10]
  e0b959:	89 4c 90 08          	mov    DWORD PTR [rax+rdx*4+0x8],ecx
  e0b95d:	b8 01 00 00 00       	mov    eax,0x1
  e0b962:	eb 05                	jmp    e0b969
  e0b964:	b8 00 00 00 00       	mov    eax,0x0
  e0b969:	c9                   	leave
  e0b96a:	c3                   	ret
