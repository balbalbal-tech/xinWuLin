
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a656:
  e0a656:	55                   	push   rbp
  e0a657:	48 89 e5             	mov    rbp,rsp
  e0a65a:	48 83 ec 30          	sub    rsp,0x30
  e0a65e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  e0a662:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  e0a666:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  e0a66a:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  e0a671:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0a675:	8b 90 10 0f 00 00    	mov    edx,DWORD PTR [rax+0xf10]
  e0a67b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e0a67f:	48 89 c6             	mov    rsi,rax
  e0a682:	48 8b 05 5f 23 08 01 	mov    rax,QWORD PTR [rip+0x108235f]        # 1e8c9e8
  e0a689:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0a690:	e8 9d 75 83 ff       	call   641c32
  e0a695:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e0a699:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e0a69e:	74 1c                	je     e0a6bc
  e0a6a0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0a6a4:	be 00 00 08 00       	mov    esi,0x80000
  e0a6a9:	48 89 c7             	mov    rdi,rax
  e0a6ac:	e8 31 a2 6c ff       	call   4d48e2
  e0a6b1:	85 c0                	test   eax,eax
  e0a6b3:	75 07                	jne    e0a6bc
  e0a6b5:	b8 01 00 00 00       	mov    eax,0x1
  e0a6ba:	eb 05                	jmp    e0a6c1
  e0a6bc:	b8 00 00 00 00       	mov    eax,0x0
  e0a6c1:	84 c0                	test   al,al
  e0a6c3:	74 0f                	je     e0a6d4
  e0a6c5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e0a6c9:	48 89 c7             	mov    rdi,rax
  e0a6cc:	e8 eb a1 6c ff       	call   4d48bc
  e0a6d1:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  e0a6d4:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  e0a6d7:	c9                   	leave
  e0a6d8:	c3                   	ret
