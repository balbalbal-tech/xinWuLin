
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005c115e:
  5c115e:	55                   	push   rbp
  5c115f:	48 89 e5             	mov    rbp,rsp
  5c1162:	48 83 ec 10          	sub    rsp,0x10
  5c1166:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5c116a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5c116d:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  5c1170:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c1174:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  5c117b:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c117e:	89 c6                	mov    esi,eax
  5c1180:	48 89 d7             	mov    rdi,rdx
  5c1183:	e8 66 c4 fa ff       	call   56d5ee
  5c1188:	85 c0                	test   eax,eax
  5c118a:	74 2f                	je     5c11bb
  5c118c:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  5c1190:	7e 29                	jle    5c11bb
  5c1192:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c1196:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  5c119d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c11a0:	ba 01 00 00 00       	mov    edx,0x1
  5c11a5:	89 c6                	mov    esi,eax
  5c11a7:	48 89 cf             	mov    rdi,rcx
  5c11aa:	e8 37 13 f3 ff       	call   4f24e6
  5c11af:	3b 45 f0             	cmp    eax,DWORD PTR [rbp-0x10]
  5c11b2:	7c 07                	jl     5c11bb
  5c11b4:	b8 01 00 00 00       	mov    eax,0x1
  5c11b9:	eb 05                	jmp    5c11c0
  5c11bb:	b8 00 00 00 00       	mov    eax,0x0
  5c11c0:	84 c0                	test   al,al
  5c11c2:	74 26                	je     5c11ea
  5c11c4:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5c11c7:	89 c2                	mov    edx,eax
  5c11c9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c11cd:	66 89 90 90 13 00 00 	mov    WORD PTR [rax+0x1390],dx
  5c11d4:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5c11d7:	89 c2                	mov    edx,eax
  5c11d9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5c11dd:	88 90 92 13 00 00    	mov    BYTE PTR [rax+0x1392],dl
  5c11e3:	b8 01 00 00 00       	mov    eax,0x1
  5c11e8:	eb 05                	jmp    5c11ef
  5c11ea:	b8 00 00 00 00       	mov    eax,0x0
  5c11ef:	c9                   	leave
  5c11f0:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d5ee:
  56d5ee:	55                   	push   rbp
  56d5ef:	48 89 e5             	mov    rbp,rsp
  56d5f2:	48 83 ec 10          	sub    rsp,0x10
  56d5f6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d5fa:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  56d5fd:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  56d600:	85 c0                	test   eax,eax
  56d602:	7e 0a                	jle    56d60e
  56d604:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  56d607:	3d ff ff 00 00       	cmp    eax,0xffff
  56d60c:	7e 07                	jle    56d615
  56d60e:	b8 00 00 00 00       	mov    eax,0x0
  56d613:	eb 24                	jmp    56d639
  56d615:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d619:	48 8d 90 48 02 00 00 	lea    rdx,[rax+0x248]
  56d620:	48 8d 45 f4          	lea    rax,[rbp-0xc]
  56d624:	48 89 c6             	mov    rsi,rax
  56d627:	48 89 d7             	mov    rdi,rdx
  56d62a:	e8 41 61 f8 ff       	call   4f3770
  56d62f:	8b 00                	mov    eax,DWORD PTR [rax]
  56d631:	85 c0                	test   eax,eax
  56d633:	0f 9f c0             	setg   al
  56d636:	0f b6 c0             	movzx  eax,al
  56d639:	c9                   	leave
  56d63a:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f24e6:
  4f24e6:	55                   	push   rbp
  4f24e7:	48 89 e5             	mov    rbp,rsp
  4f24ea:	48 83 ec 20          	sub    rsp,0x20
  4f24ee:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f24f2:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4f24f5:	89 d0                	mov    eax,edx
  4f24f7:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  4f24fa:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4f24fd:	85 c0                	test   eax,eax
  4f24ff:	75 07                	jne    4f2508
  4f2501:	b8 00 00 00 00       	mov    eax,0x0
  4f2506:	eb 60                	jmp    4f2568
  4f2508:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f250c:	48 8d 90 48 02 00 00 	lea    rdx,[rax+0x248]
  4f2513:	48 8d 45 e4          	lea    rax,[rbp-0x1c]
  4f2517:	48 89 c6             	mov    rsi,rax
  4f251a:	48 89 d7             	mov    rdi,rdx
  4f251d:	e8 4e 12 00 00       	call   4f3770
  4f2522:	8b 00                	mov    eax,DWORD PTR [rax]
  4f2524:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4f2527:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  4f252b:	7f 07                	jg     4f2534
  4f252d:	b8 00 00 00 00       	mov    eax,0x0
  4f2532:	eb 34                	jmp    4f2568
  4f2534:	80 7d e0 00          	cmp    BYTE PTR [rbp-0x20],0x0
  4f2538:	74 18                	je     4f2552
  4f253a:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  4f253d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f2541:	48 63 d2             	movsxd rdx,edx
  4f2544:	48 83 c2 06          	add    rdx,0x6
  4f2548:	0f b6 44 d0 09       	movzx  eax,BYTE PTR [rax+rdx*8+0x9]
  4f254d:	0f b6 c0             	movzx  eax,al
  4f2550:	eb 16                	jmp    4f2568
  4f2552:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  4f2555:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f2559:	48 63 d2             	movsxd rdx,edx
  4f255c:	48 83 c2 06          	add    rdx,0x6
  4f2560:	0f b6 44 d0 08       	movzx  eax,BYTE PTR [rax+rdx*8+0x8]
  4f2565:	0f b6 c0             	movzx  eax,al
  4f2568:	c9                   	leave
  4f2569:	c3                   	ret
