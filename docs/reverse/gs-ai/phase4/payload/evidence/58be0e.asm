
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058be0e:
  58be0e:	55                   	push   rbp
  58be0f:	48 89 e5             	mov    rbp,rsp
  58be12:	48 83 ec 10          	sub    rsp,0x10
  58be16:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58be1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58be1e:	48 05 10 01 00 00    	add    rax,0x110
  58be24:	48 89 c7             	mov    rdi,rax
  58be27:	e8 84 60 00 00       	call   591eb0
  58be2c:	84 c0                	test   al,al
  58be2e:	74 07                	je     58be37
  58be30:	b8 00 00 00 00       	mov    eax,0x0
  58be35:	eb 12                	jmp    58be49
  58be37:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58be3b:	48 05 10 01 00 00    	add    rax,0x110
  58be41:	48 89 c7             	mov    rdi,rax
  58be44:	e8 81 60 00 00       	call   591eca
  58be49:	c9                   	leave
  58be4a:	c3                   	ret
