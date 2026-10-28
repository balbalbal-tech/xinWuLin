
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006b14f2:
  6b14f2:	55                   	push   rbp
  6b14f3:	48 89 e5             	mov    rbp,rsp
  6b14f6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6b14fa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b14fe:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6b1504:	83 f8 0e             	cmp    eax,0xe
  6b1507:	75 0a                	jne    6b1513
  6b1509:	f3 0f 10 05 cf ec d0 	movss  xmm0,DWORD PTR [rip+0xd0eccf]        # 13c01e0
  6b1510:	00 
  6b1511:	eb 1a                	jmp    6b152d
  6b1513:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6b1517:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  6b151d:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  6b1521:	f3 0f 10 0d bb ec d0 	movss  xmm1,DWORD PTR [rip+0xd0ecbb]        # 13c01e4
  6b1528:	00 
  6b1529:	f3 0f 5e c1          	divss  xmm0,xmm1
  6b152d:	c9                   	leave
  6b152e:	c3                   	ret
