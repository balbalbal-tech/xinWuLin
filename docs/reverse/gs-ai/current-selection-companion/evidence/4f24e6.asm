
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
