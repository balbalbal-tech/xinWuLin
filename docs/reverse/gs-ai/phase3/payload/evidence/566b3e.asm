
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566b3e:
  566b3e:	55                   	push   rbp
  566b3f:	48 89 e5             	mov    rbp,rsp
  566b42:	48 83 ec 10          	sub    rsp,0x10
  566b46:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566b4a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b4e:	48 89 c7             	mov    rdi,rax
  566b51:	e8 22 20 8a 00       	call   e08b78
  566b56:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b5a:	48 8b 15 e7 6c 92 01 	mov    rdx,QWORD PTR [rip+0x1926ce7]        # 1e8d848
  566b61:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566b65:	48 89 10             	mov    QWORD PTR [rax],rdx
  566b68:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b6c:	48 c7 40 20 41 00 00 	mov    QWORD PTR [rax+0x20],0x41
  566b73:	00 
  566b74:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b78:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  566b7f:	00 
  566b80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b84:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  566b8b:	00 
  566b8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b90:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  566b97:	00 
  566b98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566b9c:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  566ba3:	00 
  566ba4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ba8:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  566baf:	00 
  566bb0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566bb4:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  566bbb:	c1 00 00 00 
  566bbf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566bc3:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  566bca:	00 00 00 00 
  566bce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566bd2:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  566bd9:	c9 00 00 00 
  566bdd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566be1:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  566be8:	00 00 00 00 
  566bec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566bf0:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xf9
  566bf7:	f9 00 00 00 
  566bfb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566bff:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  566c06:	00 00 00 00 
  566c0a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566c0e:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  566c15:	e1 00 00 00 
  566c19:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566c1d:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  566c24:	00 00 00 00 
  566c28:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566c2c:	48 c7 40 10 39 00 00 	mov    QWORD PTR [rax+0x10],0x39
  566c33:	00 
  566c34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566c38:	48 c7 40 18 00 00 00 	mov    QWORD PTR [rax+0x18],0x0
  566c3f:	00 
  566c40:	c9                   	leave
  566c41:	c3                   	ret
