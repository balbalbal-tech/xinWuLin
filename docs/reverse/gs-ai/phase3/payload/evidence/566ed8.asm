
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000566ed8:
  566ed8:	55                   	push   rbp
  566ed9:	48 89 e5             	mov    rbp,rsp
  566edc:	48 83 ec 10          	sub    rsp,0x10
  566ee0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  566ee4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ee8:	48 89 c7             	mov    rdi,rax
  566eeb:	e8 4e fc ff ff       	call   566b3e
  566ef0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566ef4:	48 8b 15 cd 3b 92 01 	mov    rdx,QWORD PTR [rip+0x1923bcd]        # 1e8aac8
  566efb:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  566eff:	48 89 10             	mov    QWORD PTR [rax],rdx
  566f02:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f06:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xb1
  566f0d:	b1 00 00 00 
  566f11:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  566f15:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  566f1c:	00 00 00 00 
  566f20:	c9                   	leave
  566f21:	c3                   	ret
