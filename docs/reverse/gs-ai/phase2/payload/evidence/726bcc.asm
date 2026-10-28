
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726bcc:
  726bcc:	55                   	push   rbp
  726bcd:	48 89 e5             	mov    rbp,rsp
  726bd0:	53                   	push   rbx
  726bd1:	48 83 ec 28          	sub    rsp,0x28
  726bd5:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726bd9:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726bdc:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726be0:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726be3:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726be6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726bea:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726bed:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726bf1:	41 b8 4b 01 00 00    	mov    r8d,0x14b
  726bf7:	89 de                	mov    esi,ebx
  726bf9:	48 89 c7             	mov    rdi,rax
  726bfc:	e8 0f 02 00 00       	call   726e10
  726c01:	48 83 c4 28          	add    rsp,0x28
  726c05:	5b                   	pop    rbx
  726c06:	c9                   	leave
  726c07:	c3                   	ret
