
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d0b00:
  5d0b00:	55                   	push   rbp
  5d0b01:	48 89 e5             	mov    rbp,rsp
  5d0b04:	48 83 ec 10          	sub    rsp,0x10
  5d0b08:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d0b0c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d0b10:	be 08 00 00 00       	mov    esi,0x8
  5d0b15:	48 89 c7             	mov    rdi,rax
  5d0b18:	e8 c5 3d f0 ff       	call   4d48e2
  5d0b1d:	85 c0                	test   eax,eax
  5d0b1f:	0f 95 c0             	setne  al
  5d0b22:	84 c0                	test   al,al
  5d0b24:	74 07                	je     5d0b2d
  5d0b26:	b8 00 00 00 00       	mov    eax,0x0
  5d0b2b:	eb 5d                	jmp    5d0b8a
  5d0b2d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d0b31:	48 05 f8 0e 00 00    	add    rax,0xef8
  5d0b37:	48 89 c7             	mov    rdi,rax
  5d0b3a:	e8 b1 63 00 00       	call   5d6ef0
  5d0b3f:	48 85 c0             	test   rax,rax
  5d0b42:	74 31                	je     5d0b75
  5d0b44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d0b48:	48 05 f8 0e 00 00    	add    rax,0xef8
  5d0b4e:	48 89 c7             	mov    rdi,rax
  5d0b51:	e8 9a 63 00 00       	call   5d6ef0
  5d0b56:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5d0b59:	48 83 c2 20          	add    rdx,0x20
  5d0b5d:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  5d0b60:	be 00 00 00 00       	mov    esi,0x0
  5d0b65:	48 89 c7             	mov    rdi,rax
  5d0b68:	ff d2                	call   rdx
  5d0b6a:	85 c0                	test   eax,eax
  5d0b6c:	75 07                	jne    5d0b75
  5d0b6e:	b8 01 00 00 00       	mov    eax,0x1
  5d0b73:	eb 05                	jmp    5d0b7a
  5d0b75:	b8 00 00 00 00       	mov    eax,0x0
  5d0b7a:	84 c0                	test   al,al
  5d0b7c:	74 07                	je     5d0b85
  5d0b7e:	b8 00 00 00 00       	mov    eax,0x0
  5d0b83:	eb 05                	jmp    5d0b8a
  5d0b85:	b8 01 00 00 00       	mov    eax,0x1
  5d0b8a:	c9                   	leave
  5d0b8b:	c3                   	ret
