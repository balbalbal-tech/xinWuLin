
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058bdee:
  58bdee:	55                   	push   rbp
  58bdef:	48 89 e5             	mov    rbp,rsp
  58bdf2:	48 83 ec 10          	sub    rsp,0x10
  58bdf6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58bdfa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58bdfe:	48 05 10 01 00 00    	add    rax,0x110
  58be04:	48 89 c7             	mov    rdi,rax
  58be07:	e8 8a 60 00 00       	call   591e96
  58be0c:	c9                   	leave
  58be0d:	c3                   	ret
