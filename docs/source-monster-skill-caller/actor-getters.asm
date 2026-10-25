
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d48e2:
  4d48e2:	55                   	push   rbp
  4d48e3:	48 89 e5             	mov    rbp,rsp
  4d48e6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d48ea:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d48ed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d48f1:	8b 90 48 14 00 00    	mov    edx,DWORD PTR [rax+0x1448]
  4d48f7:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4d48fa:	21 d0                	and    eax,edx
  4d48fc:	85 c0                	test   eax,eax
  4d48fe:	0f 95 c0             	setne  al
  4d4901:	0f b6 c0             	movzx  eax,al
  4d4904:	c9                   	leave
  4d4905:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d483a:
  4d483a:	55                   	push   rbp
  4d483b:	48 89 e5             	mov    rbp,rsp
  4d483e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4842:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d4845:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  4d4848:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d484c:	48 63 d2             	movsxd rdx,edx
  4d484f:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  4d4852:	c9                   	leave
  4d4853:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d48ce:
  4d48ce:	55                   	push   rbp
  4d48cf:	48 89 e5             	mov    rbp,rsp
  4d48d2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d48d6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d48da:	8b 80 80 13 00 00    	mov    eax,DWORD PTR [rax+0x1380]
  4d48e0:	c9                   	leave
  4d48e1:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4906:
  4d4906:	55                   	push   rbp
  4d4907:	48 89 e5             	mov    rbp,rsp
  4d490a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d490e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d4911:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4915:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  4d491b:	89 c2                	mov    edx,eax
  4d491d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4d4920:	39 c2                	cmp    edx,eax
  4d4922:	0f 94 c0             	sete   al
  4d4925:	0f b6 c0             	movzx  eax,al
  4d4928:	c9                   	leave
  4d4929:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d48bc:
  4d48bc:	55                   	push   rbp
  4d48bd:	48 89 e5             	mov    rbp,rsp
  4d48c0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d48c4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d48c8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d48cb:	c9                   	leave
  4d48cc:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9eca:
  4b9eca:	55                   	push   rbp
  4b9ecb:	48 89 e5             	mov    rbp,rsp
  4b9ece:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b9ed2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4b9ed6:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4b9ed9:	c9                   	leave
  4b9eda:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d63c:
  56d63c:	55                   	push   rbp
  56d63d:	48 89 e5             	mov    rbp,rsp
  56d640:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d644:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d648:	0f b7 80 90 13 00 00 	movzx  eax,WORD PTR [rax+0x1390]
  56d64f:	98                   	cwde
  56d650:	c9                   	leave
  56d651:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000056d652:
  56d652:	55                   	push   rbp
  56d653:	48 89 e5             	mov    rbp,rsp
  56d656:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  56d65a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  56d65e:	0f b6 80 92 13 00 00 	movzx  eax,BYTE PTR [rax+0x1392]
  56d665:	0f be c0             	movsx  eax,al
  56d668:	c9                   	leave
  56d669:	c3                   	ret
