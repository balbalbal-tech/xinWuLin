
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d74f8:
  5d74f8:	55                   	push   rbp
  5d74f9:	48 89 e5             	mov    rbp,rsp
  5d74fc:	48 83 ec 10          	sub    rsp,0x10
  5d7500:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d7504:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7508:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5d750e:	83 f8 07             	cmp    eax,0x7
  5d7511:	74 43                	je     5d7556
  5d7513:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7517:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5d751d:	83 f8 08             	cmp    eax,0x8
  5d7520:	74 34                	je     5d7556
  5d7522:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7526:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5d752c:	83 f8 0f             	cmp    eax,0xf
  5d752f:	74 25                	je     5d7556
  5d7531:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7535:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5d753b:	83 f8 0e             	cmp    eax,0xe
  5d753e:	74 16                	je     5d7556
  5d7540:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7544:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5d754a:	83 f8 10             	cmp    eax,0x10
  5d754d:	74 07                	je     5d7556
  5d754f:	b8 00 00 00 00       	mov    eax,0x0
  5d7554:	eb 36                	jmp    5d758c
  5d7556:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d755a:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5d7561:	0f be d0             	movsx  edx,al
  5d7564:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7568:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5d756f:	98                   	cwde
  5d7570:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5d7576:	b9 00 00 00 00       	mov    ecx,0x0
  5d757b:	89 c6                	mov    esi,eax
  5d757d:	48 8b 05 9c 63 8b 01 	mov    rax,QWORD PTR [rip+0x18b639c]        # 1e8d920
  5d7584:	48 89 c7             	mov    rdi,rax
  5d7587:	e8 b4 8b 0e 00       	call   6c0140
  5d758c:	c9                   	leave
  5d758d:	c3                   	ret
