
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005735c0:
  5735c0:	55                   	push   rbp
  5735c1:	48 89 e5             	mov    rbp,rsp
  5735c4:	48 83 ec 10          	sub    rsp,0x10
  5735c8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5735cc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5735d0:	48 89 c7             	mov    rdi,rax
  5735d3:	e8 a0 55 89 00       	call   e08b78
  5735d8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5735dc:	48 8b 15 25 65 91 01 	mov    rdx,QWORD PTR [rip+0x1916525]        # 1e89b08
  5735e3:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  5735e7:	48 89 10             	mov    QWORD PTR [rax],rdx
  5735ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5735ee:	48 c7 40 20 51 00 00 	mov    QWORD PTR [rax+0x20],0x51
  5735f5:	00 
  5735f6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5735fa:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  573601:	00 
  573602:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  573606:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  57360d:	00 
  57360e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  573612:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  573619:	00 
  57361a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57361e:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  573625:	c1 00 00 00 
  573629:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57362d:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  573634:	00 00 00 00 
  573638:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57363c:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  573643:	c9 00 00 00 
  573647:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57364b:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  573652:	00 00 00 00 
  573656:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57365a:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  573661:	a1 00 00 00 
  573665:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  573669:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  573670:	00 00 00 00 
  573674:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  573678:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  57367f:	e1 00 00 00 
  573683:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  573687:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  57368e:	00 00 00 00 
  573692:	c9                   	leave
  573693:	c3                   	ret
