Disassembly of section .text:

00000000004863e4:
  4863e4:	55                   	push   rbp
  4863e5:	48 89 e5             	mov    rbp,rsp
  4863e8:	48 83 ec 20          	sub    rsp,0x20
  4863ec:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4863f0:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4863f3:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4863f6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4863fa:	89 d6                	mov    esi,edx
  4863fc:	48 89 c7             	mov    rdi,rax
  4863ff:	e8 0a 5c 01 00       	call   49c00e
  486404:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  486408:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  48640d:	74 26                	je     486435
  48640f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  486413:	48 8b 00             	mov    rax,QWORD PTR [rax]
  486416:	48 83 c0 10          	add    rax,0x10
  48641a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  48641d:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  486421:	48 89 d7             	mov    rdi,rdx
  486424:	ff d0                	call   rax
  486426:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  48642d:	00 
  48642e:	b8 01 00 00 00       	mov    eax,0x1
  486433:	eb 05                	jmp    48643a
  486435:	b8 00 00 00 00       	mov    eax,0x0
  48643a:	c9                   	leave
  48643b:	c3                   	ret
