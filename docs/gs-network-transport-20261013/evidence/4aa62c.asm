Disassembly of section .text:

00000000004aa62c:
  4aa62c:	55                   	push   rbp
  4aa62d:	48 89 e5             	mov    rbp,rsp
  4aa630:	48 83 ec 20          	sub    rsp,0x20
  4aa634:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4aa638:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4aa63f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa643:	be 00 00 00 00       	mov    esi,0x0
  4aa648:	48 89 c7             	mov    rdi,rax
  4aa64b:	e8 be fe ff ff       	call   4aa50e
  4aa650:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4aa655:	74 18                	je     4aa66f
  4aa657:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa65b:	48 89 c7             	mov    rdi,rax
  4aa65e:	e8 4b fc ff ff       	call   4aa2ae
  4aa663:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4aa667:	48 89 c7             	mov    rdi,rax
  4aa66a:	e8 51 9d ea 00       	call   13543c0
  4aa66f:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  4aa676:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4aa679:	c9                   	leave
  4aa67a:	c3                   	ret
