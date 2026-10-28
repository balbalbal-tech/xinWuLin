
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000085a438:
  85a438:	55                   	push   rbp
  85a439:	48 89 e5             	mov    rbp,rsp
  85a43c:	48 83 ec 10          	sub    rsp,0x10
  85a440:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  85a444:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a448:	48 89 c7             	mov    rdi,rax
  85a44b:	e8 28 e7 5a 00       	call   e08b78
  85a450:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a454:	48 8b 15 6d 25 63 01 	mov    rdx,QWORD PTR [rip+0x163256d]        # 1e8c9c8
  85a45b:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  85a45f:	48 89 10             	mov    QWORD PTR [rax],rdx
  85a462:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a466:	c7 80 d8 00 00 00 4c 	mov    DWORD PTR [rax+0xd8],0x4c
  85a46d:	00 00 00 
  85a470:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a474:	c7 80 dc 00 00 00 4e 	mov    DWORD PTR [rax+0xdc],0x4e
  85a47b:	00 00 00 
  85a47e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a482:	48 c7 40 20 41 00 00 	mov    QWORD PTR [rax+0x20],0x41
  85a489:	00 
  85a48a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a48e:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  85a495:	00 
  85a496:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a49a:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  85a4a1:	00 
  85a4a2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4a6:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  85a4ad:	00 
  85a4ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4b2:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  85a4b9:	00 
  85a4ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4be:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  85a4c5:	00 
  85a4c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4ca:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  85a4d1:	c1 00 00 00 
  85a4d5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4d9:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  85a4e0:	00 00 00 00 
  85a4e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4e8:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  85a4ef:	c9 00 00 00 
  85a4f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a4f7:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  85a4fe:	00 00 00 00 
  85a502:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a506:	48 c7 80 90 00 00 00 	mov    QWORD PTR [rax+0x90],0xd9
  85a50d:	d9 00 00 00 
  85a511:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a515:	48 c7 80 98 00 00 00 	mov    QWORD PTR [rax+0x98],0x0
  85a51c:	00 00 00 00 
  85a520:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a524:	48 c7 40 60 89 00 00 	mov    QWORD PTR [rax+0x60],0x89
  85a52b:	00 
  85a52c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a530:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  85a537:	00 
  85a538:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a53c:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  85a543:	a1 00 00 00 
  85a547:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a54b:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  85a552:	00 00 00 00 
  85a556:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a55a:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  85a561:	e1 00 00 00 
  85a565:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  85a569:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  85a570:	00 00 00 00 
  85a574:	c9                   	leave
  85a575:	c3                   	ret
