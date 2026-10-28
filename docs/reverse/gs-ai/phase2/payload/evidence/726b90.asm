
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726b90:
  726b90:	55                   	push   rbp
  726b91:	48 89 e5             	mov    rbp,rsp
  726b94:	53                   	push   rbx
  726b95:	48 83 ec 28          	sub    rsp,0x28
  726b99:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726b9d:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726ba0:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726ba4:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726ba7:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726baa:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726bae:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726bb1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726bb5:	41 b8 47 01 00 00    	mov    r8d,0x147
  726bbb:	89 de                	mov    esi,ebx
  726bbd:	48 89 c7             	mov    rdi,rax
  726bc0:	e8 bb 00 00 00       	call   726c80
  726bc5:	48 83 c4 28          	add    rsp,0x28
  726bc9:	5b                   	pop    rbx
  726bca:	c9                   	leave
  726bcb:	c3                   	ret
