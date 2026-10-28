
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7476:
  5d7476:	55                   	push   rbp
  5d7477:	48 89 e5             	mov    rbp,rsp
  5d747a:	48 83 ec 30          	sub    rsp,0x30
  5d747e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d7482:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d7485:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7489:	48 8d 90 08 01 00 00 	lea    rdx,[rax+0x108]
  5d7490:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  5d7494:	48 89 c6             	mov    rsi,rax
  5d7497:	48 89 d7             	mov    rdi,rdx
  5d749a:	e8 b9 c3 f1 ff       	call   4f3858
  5d749f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d74a3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d74a7:	48 05 08 01 00 00    	add    rax,0x108
  5d74ad:	48 89 c7             	mov    rdi,rax
  5d74b0:	e8 c9 c3 f1 ff       	call   4f387e
  5d74b5:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d74b9:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d74bd:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d74c1:	48 89 d6             	mov    rsi,rdx
  5d74c4:	48 89 c7             	mov    rdi,rax
  5d74c7:	e8 f2 3a f7 ff       	call   54afbe
  5d74cc:	84 c0                	test   al,al
  5d74ce:	74 11                	je     5d74e1
  5d74d0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d74d4:	48 89 c7             	mov    rdi,rax
  5d74d7:	e8 04 3b f7 ff       	call   54afe0
  5d74dc:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  5d74df:	eb 05                	jmp    5d74e6
  5d74e1:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5d74e6:	c9                   	leave
  5d74e7:	c3                   	ret
