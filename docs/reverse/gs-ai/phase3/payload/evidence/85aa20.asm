
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000085aa20:
  85aa20:	55                   	push   rbp
  85aa21:	48 89 e5             	mov    rbp,rsp
  85aa24:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  85aa28:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  85aa2b:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  85aa2e:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  85aa31:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85aa35:	48 63 d2             	movsxd rdx,edx
  85aa38:	48 8d 4a 34          	lea    rcx,[rdx+0x34]
  85aa3c:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  85aa3f:	89 14 88             	mov    DWORD PTR [rax+rcx*4],edx
  85aa42:	b8 01 00 00 00       	mov    eax,0x1
  85aa47:	c9                   	leave
  85aa48:	c3                   	ret
