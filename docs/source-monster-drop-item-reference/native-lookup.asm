
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000078c5c2:
  78c5c2:	55                   	push   rbp
  78c5c3:	48 89 e5             	mov    rbp,rsp
  78c5c6:	48 83 ec 50          	sub    rsp,0x50
  78c5ca:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  78c5ce:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  78c5d1:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  78c5d4:	89 4d bc             	mov    DWORD PTR [rbp-0x44],ecx
  78c5d7:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c5db:	48 89 c7             	mov    rdi,rax
  78c5de:	e8 21 66 00 00       	call   792c04
  78c5e3:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  78c5e6:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  78c5e9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  78c5ec:	88 45 e1             	mov    BYTE PTR [rbp-0x1f],al
  78c5ef:	0f b6 45 e0          	movzx  eax,BYTE PTR [rbp-0x20]
  78c5f3:	3c 02                	cmp    al,0x2
  78c5f5:	75 08                	jne    78c5ff
  78c5f7:	0f b6 45 e1          	movzx  eax,BYTE PTR [rbp-0x1f]
  78c5fb:	3c 0e                	cmp    al,0xe
  78c5fd:	74 10                	je     78c60f
  78c5ff:	0f b6 45 e0          	movzx  eax,BYTE PTR [rbp-0x20]
  78c603:	3c 01                	cmp    al,0x1
  78c605:	75 10                	jne    78c617
  78c607:	0f b6 45 e1          	movzx  eax,BYTE PTR [rbp-0x1f]
  78c60b:	3c 06                	cmp    al,0x6
  78c60d:	75 08                	jne    78c617
  78c60f:	66 c7 45 e2 01 00    	mov    WORD PTR [rbp-0x1e],0x1
  78c615:	eb 07                	jmp    78c61e
  78c617:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  78c61a:	66 89 45 e2          	mov    WORD PTR [rbp-0x1e],ax
  78c61e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  78c622:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  78c626:	48 89 d6             	mov    rsi,rdx
  78c629:	48 89 c7             	mov    rdi,rax
  78c62c:	e8 f5 62 00 00       	call   792926
  78c631:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  78c635:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  78c639:	48 89 c7             	mov    rdi,rax
  78c63c:	e8 0b 63 00 00       	call   79294c
  78c641:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  78c645:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  78c649:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c64d:	48 89 d6             	mov    rsi,rdx
  78c650:	48 89 c7             	mov    rdi,rax
  78c653:	e8 0e 63 00 00       	call   792966
  78c658:	84 c0                	test   al,al
  78c65a:	74 12                	je     78c66e
  78c65c:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  78c660:	48 89 c7             	mov    rdi,rax
  78c663:	e8 b2 65 00 00       	call   792c1a
  78c668:	48 83 c0 04          	add    rax,0x4
  78c66c:	eb 08                	jmp    78c676
  78c66e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  78c672:	48 83 c0 60          	add    rax,0x60
  78c676:	c9                   	leave
  78c677:	c3                   	ret
