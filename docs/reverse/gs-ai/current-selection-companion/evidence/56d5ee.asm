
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
