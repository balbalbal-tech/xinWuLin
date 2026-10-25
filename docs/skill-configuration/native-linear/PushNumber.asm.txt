
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f85a04:
  f85a04:	55                   	push   rbp
  f85a05:	48 89 e5             	mov    rbp,rsp
  f85a08:	48 83 ec 10          	sub    rsp,0x10
  f85a0c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f85a10:	f2 0f 11 45 f0       	movsd  QWORD PTR [rbp-0x10],xmm0
  f85a15:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a19:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85a1c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f85a20:	48 89 50 08          	mov    QWORD PTR [rax+0x8],rdx
  f85a24:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a28:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85a2b:	c7 00 02 00 00 00    	mov    DWORD PTR [rax],0x2
  f85a31:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a35:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f85a38:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a3c:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f85a40:	48 39 c2             	cmp    rdx,rax
  f85a43:	75 11                	jne    f85a56
  f85a45:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a49:	be 01 00 00 00       	mov    esi,0x1
  f85a4e:	48 89 c7             	mov    rdi,rax
  f85a51:	e8 74 32 00 00       	call   f88cca
  f85a56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f85a5d:	48 8d 50 10          	lea    rdx,[rax+0x10]
  f85a61:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f85a65:	48 89 10             	mov    QWORD PTR [rax],rdx
  f85a68:	c9                   	leave
  f85a69:	c3                   	ret
