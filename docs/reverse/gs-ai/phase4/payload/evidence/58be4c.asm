
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058be4c:
  58be4c:	55                   	push   rbp
  58be4d:	48 89 e5             	mov    rbp,rsp
  58be50:	48 83 ec 10          	sub    rsp,0x10
  58be54:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58be58:	eb 12                	jmp    58be6c
  58be5a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58be5e:	48 05 10 01 00 00    	add    rax,0x110
  58be64:	48 89 c7             	mov    rdi,rax
  58be67:	e8 2a 60 00 00       	call   591e96
  58be6c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58be70:	48 05 10 01 00 00    	add    rax,0x110
  58be76:	48 89 c7             	mov    rdi,rax
  58be79:	e8 d8 5f 00 00       	call   591e56
  58be7e:	48 85 c0             	test   rax,rax
  58be81:	0f 95 c0             	setne  al
  58be84:	84 c0                	test   al,al
  58be86:	75 d2                	jne    58be5a
  58be88:	c9                   	leave
  58be89:	c3                   	ret
