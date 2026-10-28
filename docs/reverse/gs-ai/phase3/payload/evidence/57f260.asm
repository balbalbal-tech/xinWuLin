
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000057f260:
  57f260:	55                   	push   rbp
  57f261:	48 89 e5             	mov    rbp,rsp
  57f264:	48 83 ec 10          	sub    rsp,0x10
  57f268:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  57f26c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f270:	48 89 c7             	mov    rdi,rax
  57f273:	e8 00 99 88 00       	call   e08b78
  57f278:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f27c:	48 8b 15 c5 ec 90 01 	mov    rdx,QWORD PTR [rip+0x190ecc5]        # 1e8df48
  57f283:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  57f287:	48 89 10             	mov    QWORD PTR [rax],rdx
  57f28a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f28e:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  57f295:	00 
  57f296:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f29a:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  57f2a1:	00 
  57f2a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2a6:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  57f2ad:	00 
  57f2ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2b2:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  57f2b9:	00 
  57f2ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2be:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  57f2c5:	c1 00 00 00 
  57f2c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2cd:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  57f2d4:	00 00 00 00 
  57f2d8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2dc:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  57f2e3:	c9 00 00 00 
  57f2e7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2eb:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  57f2f2:	00 00 00 00 
  57f2f6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f2fa:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  57f301:	a1 00 00 00 
  57f305:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f309:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  57f310:	00 00 00 00 
  57f314:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f318:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  57f31f:	e1 00 00 00 
  57f323:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57f327:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  57f32e:	00 00 00 00 
  57f332:	c9                   	leave
  57f333:	c3                   	ret
