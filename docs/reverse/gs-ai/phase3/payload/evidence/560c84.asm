
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000560c84:
  560c84:	55                   	push   rbp
  560c85:	48 89 e5             	mov    rbp,rsp
  560c88:	48 83 ec 10          	sub    rsp,0x10
  560c8c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  560c90:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560c94:	48 89 c7             	mov    rdi,rax
  560c97:	e8 dc 7e 8a 00       	call   e08b78
  560c9c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560ca0:	48 8b 15 69 9a 92 01 	mov    rdx,QWORD PTR [rip+0x1929a69]        # 1e8a710
  560ca7:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  560cab:	48 89 10             	mov    QWORD PTR [rax],rdx
  560cae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560cb2:	48 c7 40 10 39 00 00 	mov    QWORD PTR [rax+0x10],0x39
  560cb9:	00 
  560cba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560cbe:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  560cc5:	00 
  560cc6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560cca:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa9
  560cd1:	a9 00 00 00 
  560cd5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  560cd9:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  560ce0:	00 00 00 00 
  560ce4:	c9                   	leave
  560ce5:	c3                   	ret
