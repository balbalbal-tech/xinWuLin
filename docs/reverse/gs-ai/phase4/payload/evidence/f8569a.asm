
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f8569a:
  f8569a:	55                   	push   rbp
  f8569b:	48 89 e5             	mov    rbp,rsp
  f8569e:	48 83 ec 30          	sub    rsp,0x30
  f856a2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f856a6:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f856a9:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f856ac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f856b0:	89 d6                	mov    esi,edx
  f856b2:	48 89 c7             	mov    rdi,rax
  f856b5:	e8 54 f5 ff ff       	call   f84c0e
  f856ba:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f856be:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f856c3:	74 25                	je     f856ea
  f856c5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f856c9:	8b 00                	mov    eax,DWORD PTR [rax]
  f856cb:	83 f8 02             	cmp    eax,0x2
  f856ce:	74 10                	je     f856e0
  f856d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f856d4:	48 89 c7             	mov    rdi,rax
  f856d7:	e8 f0 ca 00 00       	call   f921cc
  f856dc:	85 c0                	test   eax,eax
  f856de:	75 0a                	jne    f856ea
  f856e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f856e4:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f856e8:	eb 05                	jmp    f856ef
  f856ea:	b8 00 00 00 00       	mov    eax,0x0
  f856ef:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f856f3:	f2 0f 10 45 d8       	movsd  xmm0,QWORD PTR [rbp-0x28]
  f856f8:	c9                   	leave
  f856f9:	c3                   	ret
