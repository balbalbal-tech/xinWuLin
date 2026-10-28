
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d9394:
  5d9394:	55                   	push   rbp
  5d9395:	48 89 e5             	mov    rbp,rsp
  5d9398:	48 83 ec 30          	sub    rsp,0x30
  5d939c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d93a0:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5d93a4:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  5d93a8:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  5d93ac:	eb 53                	jmp    5d9401
  5d93ae:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d93b2:	48 89 c7             	mov    rdi,rax
  5d93b5:	e8 f9 0c 00 00       	call   5da0b3
  5d93ba:	48 89 c1             	mov    rcx,rax
  5d93bd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d93c1:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  5d93c5:	48 89 ce             	mov    rsi,rcx
  5d93c8:	48 89 c7             	mov    rdi,rax
  5d93cb:	e8 d8 3f e8 ff       	call   45d3a8
  5d93d0:	83 f0 01             	xor    eax,0x1
  5d93d3:	84 c0                	test   al,al
  5d93d5:	74 1a                	je     5d93f1
  5d93d7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d93db:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5d93df:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d93e3:	48 89 c7             	mov    rdi,rax
  5d93e6:	e8 fb e8 ef ff       	call   4d7ce6
  5d93eb:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d93ef:	eb 10                	jmp    5d9401
  5d93f1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5d93f5:	48 89 c7             	mov    rdi,rax
  5d93f8:	e8 fb e8 ef ff       	call   4d7cf8
  5d93fd:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d9401:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5d9406:	0f 95 c0             	setne  al
  5d9409:	84 c0                	test   al,al
  5d940b:	75 a1                	jne    5d93ae
  5d940d:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5d9411:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d9415:	48 89 d6             	mov    rsi,rdx
  5d9418:	48 89 c7             	mov    rdi,rax
  5d941b:	e8 54 00 00 00       	call   5d9474
  5d9420:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5d9424:	c9                   	leave
  5d9425:	c3                   	ret
