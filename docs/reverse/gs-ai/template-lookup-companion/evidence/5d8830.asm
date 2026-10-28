
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d8830:
  5d8830:	55                   	push   rbp
  5d8831:	48 89 e5             	mov    rbp,rsp
  5d8834:	41 54                	push   r12
  5d8836:	53                   	push   rbx
  5d8837:	48 83 ec 30          	sub    rsp,0x30
  5d883b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5d883f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  5d8843:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d8847:	48 89 c7             	mov    rdi,rax
  5d884a:	e8 33 0b 00 00       	call   5d9382
  5d884f:	49 89 c4             	mov    r12,rax
  5d8852:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d8856:	48 89 c7             	mov    rdi,rax
  5d8859:	e8 a2 e3 ef ff       	call   4d6c00
  5d885e:	48 89 c3             	mov    rbx,rax
  5d8861:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  5d8865:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d8869:	48 89 d1             	mov    rcx,rdx
  5d886c:	4c 89 e2             	mov    rdx,r12
  5d886f:	48 89 de             	mov    rsi,rbx
  5d8872:	48 89 c7             	mov    rdi,rax
  5d8875:	e8 1a 0b 00 00       	call   5d9394
  5d887a:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5d887e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d8882:	48 89 c7             	mov    rdi,rax
  5d8885:	e8 5c 00 00 00       	call   5d88e6
  5d888a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d888e:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  5d8892:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5d8896:	48 89 d6             	mov    rsi,rdx
  5d8899:	48 89 c7             	mov    rdi,rax
  5d889c:	e8 b1 0b 00 00       	call   5d9452
  5d88a1:	84 c0                	test   al,al
  5d88a3:	75 26                	jne    5d88cb
  5d88a5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5d88a9:	48 89 c7             	mov    rdi,rax
  5d88ac:	e8 75 0b 00 00       	call   5d9426
  5d88b1:	48 89 c2             	mov    rdx,rax
  5d88b4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d88b8:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  5d88bc:	48 89 ce             	mov    rsi,rcx
  5d88bf:	48 89 c7             	mov    rdi,rax
  5d88c2:	e8 e1 4a e8 ff       	call   45d3a8
  5d88c7:	84 c0                	test   al,al
  5d88c9:	74 0e                	je     5d88d9
  5d88cb:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5d88cf:	48 89 c7             	mov    rdi,rax
  5d88d2:	e8 0f 00 00 00       	call   5d88e6
  5d88d7:	eb 04                	jmp    5d88dd
  5d88d9:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5d88dd:	48 83 c4 30          	add    rsp,0x30
  5d88e1:	5b                   	pop    rbx
  5d88e2:	41 5c                	pop    r12
  5d88e4:	c9                   	leave
  5d88e5:	c3                   	ret
