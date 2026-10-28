
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b1530:
  6b1530:	55                   	push   rbp
  6b1531:	48 89 e5             	mov    rbp,rsp
  6b1534:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b1538:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b153c:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6b1542:	83 f8 0e             	cmp    eax,0xe
  6b1545:	75 0a                	jne    6b1551
  6b1547:	f3 0f 10 05 91 ec d0 	movss  xmm0,DWORD PTR [rip+0xd0ec91]        # 13c01e0
  6b154e:	00 
  6b154f:	eb 1a                	jmp    6b156b
  6b1551:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b1555:	8b 80 9c 13 00 00    	mov    eax,DWORD PTR [rax+0x139c]
  6b155b:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  6b155f:	f3 0f 10 0d 7d ec d0 	movss  xmm1,DWORD PTR [rip+0xd0ec7d]        # 13c01e4
  6b1566:	00 
  6b1567:	f3 0f 5e c1          	divss  xmm0,xmm1
  6b156b:	c9                   	leave
  6b156c:	c3                   	ret
