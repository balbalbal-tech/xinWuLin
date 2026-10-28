
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005a1d64:
  5a1d64:	55                   	push   rbp
  5a1d65:	48 89 e5             	mov    rbp,rsp
  5a1d68:	48 83 ec 10          	sub    rsp,0x10
  5a1d6c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5a1d70:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1d74:	48 89 c7             	mov    rdi,rax
  5a1d77:	e8 fc 6d 86 00       	call   e08b78
  5a1d7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1d80:	48 8b 15 e1 be 8e 01 	mov    rdx,QWORD PTR [rip+0x18ebee1]        # 1e8dc68
  5a1d87:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  5a1d8b:	48 89 10             	mov    QWORD PTR [rax],rdx
  5a1d8e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1d92:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf1
  5a1d99:	f1 00 00 00 
  5a1d9d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1da1:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  5a1da8:	00 00 00 00 
  5a1dac:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1db0:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  5a1db7:	c1 00 00 00 
  5a1dbb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1dbf:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  5a1dc6:	00 00 00 00 
  5a1dca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1dce:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  5a1dd5:	00 
  5a1dd6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1dda:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  5a1de1:	00 
  5a1de2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1de6:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  5a1ded:	c9 00 00 00 
  5a1df1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1df5:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  5a1dfc:	00 00 00 00 
  5a1e00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e04:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  5a1e0b:	00 
  5a1e0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e10:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  5a1e17:	00 
  5a1e18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e1c:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  5a1e23:	e1 00 00 00 
  5a1e27:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e2b:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  5a1e32:	00 00 00 00 
  5a1e36:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e3a:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  5a1e41:	00 
  5a1e42:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e46:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  5a1e4d:	00 
  5a1e4e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5a1e52:	48 c7 80 d0 00 00 00 	mov    QWORD PTR [rax+0xd0],0x0
  5a1e59:	00 00 00 00 
  5a1e5d:	c9                   	leave
  5a1e5e:	c3                   	ret
