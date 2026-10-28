
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566f22:
  566f22:	55                   	push   rbp
  566f23:	48 89 e5             	mov    rbp,rsp
  566f26:	48 83 ec 10          	sub    rsp,0x10
  566f2a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566f2e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f32:	48 89 c7             	mov    rdi,rax
  566f35:	e8 cc fe ff ff       	call   566e06
  566f3a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f3e:	48 8b 15 83 5c 92 01 	mov    rdx,QWORD PTR [rip+0x1925c83]        # 1e8cbc8
  566f45:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566f49:	48 89 10             	mov    QWORD PTR [rax],rdx
  566f4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f50:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0x101
  566f57:	01 01 00 00 
  566f5b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f5f:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  566f66:	00 00 00 00 
  566f6a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f6e:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0x109
  566f75:	09 01 00 00 
  566f79:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f7d:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  566f84:	00 00 00 00 
  566f88:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f8c:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xe1
  566f93:	e1 00 00 00 
  566f97:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f9b:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  566fa2:	00 00 00 00 
  566fa6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566faa:	48 c7 40 50 00 00 00 	mov    QWORD PTR [rax+0x50],0x0
  566fb1:	00 
  566fb2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566fb6:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  566fbd:	00 
  566fbe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566fc2:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  566fc9:	00 
  566fca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566fce:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  566fd5:	00 
  566fd6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566fda:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  566fe1:	c9 00 00 00 
  566fe5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566fe9:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  566ff0:	00 00 00 00 
  566ff4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ff8:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  566fff:	e1 00 00 00 
  567003:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  567007:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  56700e:	00 00 00 00 
  567012:	c9                   	leave
  567013:	c3                   	ret
