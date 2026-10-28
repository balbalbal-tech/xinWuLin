
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566eac:
  566eac:	55                   	push   rbp
  566ead:	48 89 e5             	mov    rbp,rsp
  566eb0:	48 83 ec 10          	sub    rsp,0x10
  566eb4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566eb8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ebc:	48 89 c7             	mov    rdi,rax
  566ebf:	e8 7a fc ff ff       	call   566b3e
  566ec4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ec8:	48 8b 15 31 3b 92 01 	mov    rdx,QWORD PTR [rip+0x1923b31]        # 1e8aa00
  566ecf:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566ed3:	48 89 10             	mov    QWORD PTR [rax],rdx
  566ed6:	c9                   	leave
  566ed7:	c3                   	ret
