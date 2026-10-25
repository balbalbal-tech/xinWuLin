
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f57e12:
  f57e12:	55                   	push   rbp
  f57e13:	48 89 e5             	mov    rbp,rsp
  f57e16:	53                   	push   rbx
  f57e17:	48 83 ec 58          	sub    rsp,0x58
  f57e1b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f57e1f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f57e23:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f57e27:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  f57e2a:	4c 89 45 a8          	mov    QWORD PTR [rbp-0x58],r8
  f57e2e:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  f57e32:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f57e36:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  f57e3a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f57e3e:	41 b8 20 00 00 00    	mov    r8d,0x20
  f57e44:	48 89 de             	mov    rsi,rbx
  f57e47:	48 89 c7             	mov    rdi,rax
  f57e4a:	e8 c3 fd ff ff       	call   f57c12
  f57e4f:	85 c0                	test   eax,eax
  f57e51:	0f 95 c0             	setne  al
  f57e54:	84 c0                	test   al,al
  f57e56:	74 19                	je     f57e71
  f57e58:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f57e5c:	48 89 c7             	mov    rdi,rax
  f57e5f:	e8 34 34 4f ff       	call   44b298
  f57e64:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f57e68:	89 02                	mov    DWORD PTR [rdx],eax
  f57e6a:	b8 01 00 00 00       	mov    eax,0x1
  f57e6f:	eb 0e                	jmp    f57e7f
  f57e71:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  f57e75:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  f57e78:	89 10                	mov    DWORD PTR [rax],edx
  f57e7a:	b8 00 00 00 00       	mov    eax,0x0
  f57e7f:	48 83 c4 58          	add    rsp,0x58
  f57e83:	5b                   	pop    rbx
  f57e84:	c9                   	leave
  f57e85:	c3                   	ret
