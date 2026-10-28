
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004f940a:
  4f940a:	55                   	push   rbp
  4f940b:	48 89 e5             	mov    rbp,rsp
  4f940e:	48 83 ec 30          	sub    rsp,0x30
  4f9412:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4f9416:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4f941a:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4f941e:	48 89 4d d0          	mov    QWORD PTR [rbp-0x30],rcx
  4f9422:	eb 53                	jmp    4f9477
  4f9424:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4f9428:	48 89 c7             	mov    rdi,rax
  4f942b:	e8 53 35 00 00       	call   4fc983
  4f9430:	48 89 c1             	mov    rcx,rax
  4f9433:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4f9437:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4f943b:	48 89 ce             	mov    rsi,rcx
  4f943e:	48 89 c7             	mov    rdi,rax
  4f9441:	e8 5a b6 f6 ff       	call   464aa0
  4f9446:	83 f0 01             	xor    eax,0x1
  4f9449:	84 c0                	test   al,al
  4f944b:	74 1a                	je     4f9467
  4f944d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4f9451:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4f9455:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4f9459:	48 89 c7             	mov    rdi,rax
  4f945c:	e8 cb 05 00 00       	call   4f9a2c
  4f9461:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4f9465:	eb 10                	jmp    4f9477
  4f9467:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4f946b:	48 89 c7             	mov    rdi,rax
  4f946e:	e8 a7 05 00 00       	call   4f9a1a
  4f9473:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4f9477:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4f947c:	0f 95 c0             	setne  al
  4f947f:	84 c0                	test   al,al
  4f9481:	75 a1                	jne    4f9424
  4f9483:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4f9487:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  4f948b:	48 89 d6             	mov    rsi,rdx
  4f948e:	48 89 c7             	mov    rdi,rax
  4f9491:	e8 32 00 00 00       	call   4f94c8
  4f9496:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4f949a:	c9                   	leave
  4f949b:	c3                   	ret
