
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000058bd76:
  58bd76:	55                   	push   rbp
  58bd77:	48 89 e5             	mov    rbp,rsp
  58bd7a:	48 83 ec 40          	sub    rsp,0x40
  58bd7e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  58bd82:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  58bd85:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  58bd88:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  58bd8b:	44 89 45 c8          	mov    DWORD PTR [rbp-0x38],r8d
  58bd8f:	44 89 4d c4          	mov    DWORD PTR [rbp-0x3c],r9d
  58bd93:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  58bd97:	48 05 10 01 00 00    	add    rax,0x110
  58bd9d:	48 89 c7             	mov    rdi,rax
  58bda0:	e8 b1 60 00 00       	call   591e56
  58bda5:	48 83 f8 09          	cmp    rax,0x9
  58bda9:	0f 97 c0             	seta   al
  58bdac:	84 c0                	test   al,al
  58bdae:	75 3a                	jne    58bdea
  58bdb0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  58bdb3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  58bdb6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  58bdb9:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  58bdbc:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  58bdbf:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  58bdc2:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  58bdc5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  58bdc8:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  58bdcb:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  58bdce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  58bdd2:	48 8d 90 10 01 00 00 	lea    rdx,[rax+0x110]
  58bdd9:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  58bddd:	48 89 c6             	mov    rsi,rax
  58bde0:	48 89 d7             	mov    rdi,rdx
  58bde3:	e8 88 60 00 00       	call   591e70
  58bde8:	eb 01                	jmp    58bdeb
  58bdea:	90                   	nop
  58bdeb:	c9                   	leave
  58bdec:	c3                   	ret
