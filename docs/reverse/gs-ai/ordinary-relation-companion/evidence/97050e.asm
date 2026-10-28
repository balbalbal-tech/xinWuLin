
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000097050e:
  97050e:	55                   	push   rbp
  97050f:	48 89 e5             	mov    rbp,rsp
  970512:	48 83 ec 10          	sub    rsp,0x10
  970516:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  97051a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  97051e:	48 89 c7             	mov    rdi,rax
  970521:	e8 e8 01 00 00       	call   97070e
  970526:	c9                   	leave
  970527:	c3                   	ret
