
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b712:
  66b712:	55                   	push   rbp
  66b713:	48 89 e5             	mov    rbp,rsp
  66b716:	48 83 ec 30          	sub    rsp,0x30
  66b71a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b71e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b721:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b725:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b728:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66b72f:	00 
  66b730:	48 8b 05 91 2d 82 01 	mov    rax,QWORD PTR [rip+0x1822d91]        # 1e8e4c8
  66b737:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b73e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b741:	89 d6                	mov    esi,edx
  66b743:	48 89 c7             	mov    rdi,rax
  66b746:	e8 f1 97 e6 ff       	call   4d4f3c
  66b74b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b74f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66b754:	74 1c                	je     66b772
  66b756:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  66b75a:	74 19                	je     66b775
  66b75c:	e8 ed 6d 00 00       	call   67254e
  66b761:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66b765:	48 89 d6             	mov    rsi,rdx
  66b768:	48 89 c7             	mov    rdi,rax
  66b76b:	e8 82 1a 4e 00       	call   b4d1f2
  66b770:	eb 04                	jmp    66b776
  66b772:	90                   	nop
  66b773:	eb 01                	jmp    66b776
  66b775:	90                   	nop
  66b776:	c9                   	leave
  66b777:	c3                   	ret
