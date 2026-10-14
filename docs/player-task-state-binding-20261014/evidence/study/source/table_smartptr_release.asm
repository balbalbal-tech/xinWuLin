
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bba54 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x5e8>:
  4bba54:	55                   	push   rbp
  4bba55:	48 89 e5             	mov    rbp,rsp
  4bba58:	48 83 ec 10          	sub    rsp,0x10
  4bba5c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4bba60:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bba64:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bba67:	48 85 c0             	test   rax,rax
  4bba6a:	74 28                	je     4bba94 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x628>
  4bba6c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bba70:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bba73:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bba76:	48 83 c0 08          	add    rax,0x8
  4bba7a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4bba7d:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  4bba81:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4bba84:	48 89 d7             	mov    rdi,rdx
  4bba87:	ff d0                	call   rax
  4bba89:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4bba8d:	48 c7 00 00 00 00 00 	mov    QWORD PTR [rax],0x0
  4bba94:	c9                   	leave
  4bba95:	c3                   	ret
