Disassembly of section .text:

00000000004aa50e:
  4aa50e:	55                   	push   rbp
  4aa50f:	48 89 e5             	mov    rbp,rsp
  4aa512:	48 83 ec 20          	sub    rsp,0x20
  4aa516:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4aa51a:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4aa51e:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4aa525:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  4aa52c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa530:	c7 40 78 00 00 00 00 	mov    DWORD PTR [rax+0x78],0x0
  4aa537:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa53b:	c7 40 7c 00 00 00 00 	mov    DWORD PTR [rax+0x7c],0x0
  4aa542:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa546:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0x0
  4aa54d:	00 00 00 00 
  4aa551:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa555:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  4aa55c:	00 00 00 00 
  4aa560:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa564:	48 c7 40 08 00 00 00 	mov    QWORD PTR [rax+0x8],0x0
  4aa56b:	00 
  4aa56c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa570:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  4aa577:	00 
  4aa578:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa57c:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  4aa583:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa587:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  4aa58e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa592:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa596:	48 85 c0             	test   rax,rax
  4aa599:	74 2b                	je     4aa5c6
  4aa59b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa59f:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  4aa5a3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa5a6:	48 83 c0 10          	add    rax,0x10
  4aa5aa:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa5ad:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4aa5b1:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  4aa5b5:	48 89 d7             	mov    rdi,rdx
  4aa5b8:	ff d0                	call   rax
  4aa5ba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5be:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  4aa5c5:	00 
  4aa5c6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5ca:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  4aa5d1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5d5:	48 c7 40 68 00 00 00 	mov    QWORD PTR [rax+0x68],0x0
  4aa5dc:	00 
  4aa5dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5e1:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  4aa5e8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5ec:	c7 40 74 00 00 00 00 	mov    DWORD PTR [rax+0x74],0x0
  4aa5f3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa5f7:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aa5fa:	83 f8 ff             	cmp    eax,0xffffffff
  4aa5fd:	74 19                	je     4aa618
  4aa5ff:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa603:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aa606:	89 c7                	mov    edi,eax
  4aa608:	e8 79 ca ff ff       	call   4a7086
  4aa60d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa611:	c7 40 28 ff ff ff ff 	mov    DWORD PTR [rax+0x28],0xffffffff
  4aa618:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa61c:	c7 80 98 00 00 00 00 	mov    DWORD PTR [rax+0x98],0x0
  4aa623:	00 00 00 
  4aa626:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4aa629:	c9                   	leave
  4aa62a:	c3                   	ret
