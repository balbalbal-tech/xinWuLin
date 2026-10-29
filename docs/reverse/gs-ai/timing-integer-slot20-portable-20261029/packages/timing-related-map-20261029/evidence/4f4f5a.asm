
verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f4f5a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1bb4>:
  4f4f5a:	55                   	push   rbp
  4f4f5b:	48 89 e5             	mov    rbp,rsp
  4f4f5e:	48 83 ec 10          	sub    rsp,0x10
  4f4f62:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f4f66:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f4f6a:	48 89 c7             	mov    rdi,rax
  4f4f6d:	e8 04 2e 00 00       	call   4f7d76 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x49d0>
  4f4f72:	c9                   	leave
  4f4f73:	c3                   	ret
