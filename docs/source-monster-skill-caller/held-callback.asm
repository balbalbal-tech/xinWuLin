
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058b392:
  58b392:	55                   	push   rbp
  58b393:	48 89 e5             	mov    rbp,rsp
  58b396:	48 83 ec 10          	sub    rsp,0x10
  58b39a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  58b39e:	48 8b 05 c3 2b 90 01 	mov    rax,QWORD PTR [rip+0x1902bc3]        # 1e8df68
  58b3a5:	48 89 c7             	mov    rdi,rax
  58b3a8:	e8 dd 96 f4 ff       	call   4d4a8a
  58b3ad:	89 c2                	mov    edx,eax
  58b3af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b3b3:	8b 00                	mov    eax,DWORD PTR [rax]
  58b3b5:	29 c2                	sub    edx,eax
  58b3b7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b3bb:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  58b3be:	39 c2                	cmp    edx,eax
  58b3c0:	0f 97 c0             	seta   al
  58b3c3:	84 c0                	test   al,al
  58b3c5:	74 74                	je     58b43b
  58b3c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b3cb:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58b3d2:	48 85 c0             	test   rax,rax
  58b3d5:	74 46                	je     58b41d
  58b3d7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b3db:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  58b3e2:	48 85 c0             	test   rax,rax
  58b3e5:	74 36                	je     58b41d
  58b3e7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b3eb:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  58b3f2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58b3f5:	48 83 c0 10          	add    rax,0x10
  58b3f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  58b3fc:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  58b400:	48 8b 92 b8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xb8]
  58b407:	48 89 d1             	mov    rcx,rdx
  58b40a:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  58b40e:	48 8b 92 a8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xa8]
  58b415:	48 89 ce             	mov    rsi,rcx
  58b418:	48 89 d7             	mov    rdi,rdx
  58b41b:	ff d0                	call   rax
  58b41d:	48 8b 05 44 2b 90 01 	mov    rax,QWORD PTR [rip+0x1902b44]        # 1e8df68
  58b424:	48 89 c7             	mov    rdi,rax
  58b427:	e8 5e 96 f4 ff       	call   4d4a8a
  58b42c:	89 c2                	mov    edx,eax
  58b42e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  58b432:	89 10                	mov    DWORD PTR [rax],edx
  58b434:	b8 01 00 00 00       	mov    eax,0x1
  58b439:	eb 05                	jmp    58b440
  58b43b:	b8 00 00 00 00       	mov    eax,0x0
  58b440:	c9                   	leave
  58b441:	c3                   	ret


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4a8a:
  4d4a8a:	55                   	push   rbp
  4d4a8b:	48 89 e5             	mov    rbp,rsp
  4d4a8e:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d4a92:	48 8b 05 2f 9a 9b 01 	mov    rax,QWORD PTR [rip+0x19b9a2f]        # 1e8e4c8
  4d4a99:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  4d4a9c:	c9                   	leave
  4d4a9d:	c3                   	ret
