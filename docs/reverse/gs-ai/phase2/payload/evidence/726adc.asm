
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000726adc:
  726adc:	55                   	push   rbp
  726add:	48 89 e5             	mov    rbp,rsp
  726ae0:	53                   	push   rbx
  726ae1:	48 83 ec 28          	sub    rsp,0x28
  726ae5:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  726ae9:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  726aec:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  726af0:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  726af3:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  726af6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  726afa:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  726afd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  726b01:	41 b8 49 01 00 00    	mov    r8d,0x149
  726b07:	89 de                	mov    esi,ebx
  726b09:	48 89 c7             	mov    rdi,rax
  726b0c:	e8 ff 02 00 00       	call   726e10
  726b11:	48 83 c4 28          	add    rsp,0x28
  726b15:	5b                   	pop    rbx
  726b16:	c9                   	leave
  726b17:	c3                   	ret
