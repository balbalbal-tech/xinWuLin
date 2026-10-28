
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000055adc6:
  55adc6:	55                   	push   rbp
  55adc7:	48 89 e5             	mov    rbp,rsp
  55adca:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  55adce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55add2:	48 8b 15 af 1c 93 01 	mov    rdx,QWORD PTR [rip+0x1931caf]        # 1e8ca88
  55add9:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  55addd:	48 89 10             	mov    QWORD PTR [rax],rdx
  55ade0:	c9                   	leave
  55ade1:	c3                   	ret
