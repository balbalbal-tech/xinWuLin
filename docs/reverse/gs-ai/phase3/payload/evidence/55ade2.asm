
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000055ade2:
  55ade2:	55                   	push   rbp
  55ade3:	48 89 e5             	mov    rbp,rsp
  55ade6:	48 83 ec 10          	sub    rsp,0x10
  55adea:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  55adee:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55adf2:	48 89 c7             	mov    rdi,rax
  55adf5:	e8 cc ff ff ff       	call   55adc6
  55adfa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  55adfe:	48 8b 15 a3 1b 93 01 	mov    rdx,QWORD PTR [rip+0x1931ba3]        # 1e8c9a8
  55ae05:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  55ae09:	48 89 10             	mov    QWORD PTR [rax],rdx
  55ae0c:	c9                   	leave
  55ae0d:	c3                   	ret
