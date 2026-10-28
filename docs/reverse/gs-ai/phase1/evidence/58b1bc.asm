
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b1bc:
  58b1bc:	55                   	push   rbp
  58b1bd:	48 89 e5             	mov    rbp,rsp
  58b1c0:	48 83 ec 20          	sub    rsp,0x20
  58b1c4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58b1c8:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  58b1cc:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  58b1cf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b1d3:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58b1da:	48 85 c0             	test   rax,rax
  58b1dd:	74 25                	je     58b204
  58b1df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b1e3:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58b1ea:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58b1ed:	48 83 c0 30          	add    rax,0x30
  58b1f1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58b1f4:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  58b1f8:	48 8b 92 a8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xa8]
  58b1ff:	48 89 d7             	mov    rdi,rdx
  58b202:	ff d0                	call   rax
  58b204:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b208:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  58b20c:	48 89 90 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],rdx
  58b213:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  58b217:	74 0f                	je     58b228
  58b219:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b21d:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  58b221:	48 89 90 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],rdx
  58b228:	c9                   	leave
  58b229:	c3                   	ret
