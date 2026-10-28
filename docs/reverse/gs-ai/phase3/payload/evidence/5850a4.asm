
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005850a4:
  5850a4:	55                   	push   rbp
  5850a5:	48 89 e5             	mov    rbp,rsp
  5850a8:	48 83 ec 10          	sub    rsp,0x10
  5850ac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5850b0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850b4:	48 89 c7             	mov    rdi,rax
  5850b7:	e8 bc 3a 88 00       	call   e08b78
  5850bc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850c0:	48 8b 15 69 6a 90 01 	mov    rdx,QWORD PTR [rip+0x1906a69]        # 1e8bb30
  5850c7:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  5850cb:	48 89 10             	mov    QWORD PTR [rax],rdx
  5850ce:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850d2:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  5850d9:	00 
  5850da:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850de:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  5850e5:	00 
  5850e6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850ea:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  5850f1:	00 
  5850f2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5850f6:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  5850fd:	00 
  5850fe:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585102:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  585109:	c1 00 00 00 
  58510d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585111:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  585118:	00 00 00 00 
  58511c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585120:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  585127:	c9 00 00 00 
  58512b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58512f:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  585136:	00 00 00 00 
  58513a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58513e:	48 c7 80 90 00 00 00 	mov    QWORD PTR [rax+0x90],0xd9
  585145:	d9 00 00 00 
  585149:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58514d:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  585154:	00 00 00 00 
  585158:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58515c:	48 c7 40 60 89 00 00 	mov    QWORD PTR [rax+0x60],0x89
  585163:	00 
  585164:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585168:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  58516f:	00 
  585170:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585174:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  58517b:	a1 00 00 00 
  58517f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585183:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  58518a:	00 00 00 00 
  58518e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  585192:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  585199:	e1 00 00 00 
  58519d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5851a1:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  5851a8:	00 00 00 00 
  5851ac:	c9                   	leave
  5851ad:	c3                   	ret
