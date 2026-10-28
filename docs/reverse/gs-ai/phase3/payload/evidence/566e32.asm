
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566e32:
  566e32:	55                   	push   rbp
  566e33:	48 89 e5             	mov    rbp,rsp
  566e36:	48 83 ec 10          	sub    rsp,0x10
  566e3a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566e3e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e42:	48 89 c7             	mov    rdi,rax
  566e45:	e8 f4 fc ff ff       	call   566b3e
  566e4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e4e:	48 8b 15 fb 55 92 01 	mov    rdx,QWORD PTR [rip+0x19255fb]        # 1e8c450
  566e55:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566e59:	48 89 10             	mov    QWORD PTR [rax],rdx
  566e5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e60:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  566e67:	00 
  566e68:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e6c:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  566e73:	00 
  566e74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e78:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  566e7f:	00 
  566e80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e84:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  566e8b:	00 
  566e8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e90:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0x0
  566e97:	00 00 00 00 
  566e9b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566e9f:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  566ea6:	00 00 00 00 
  566eaa:	c9                   	leave
  566eab:	c3                   	ret
