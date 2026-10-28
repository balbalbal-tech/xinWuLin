
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0aa56:
  e0aa56:	55                   	push   rbp
  e0aa57:	48 89 e5             	mov    rbp,rsp
  e0aa5a:	53                   	push   rbx
  e0aa5b:	48 83 ec 68          	sub    rsp,0x68
  e0aa5f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0aa63:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0aa67:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0aa6b:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e0aa72:	e8 71 14 64 ff       	call   44bee8
  e0aa77:	83 e0 0f             	and    eax,0xf
  e0aa7a:	85 c0                	test   eax,eax
  e0aa7c:	0f 94 c0             	sete   al
  e0aa7f:	84 c0                	test   al,al
  e0aa81:	0f 84 88 00 00 00    	je     e0ab0f
  e0aa87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aa8b:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  e0aa8f:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  e0aa93:	48 89 ce             	mov    rsi,rcx
  e0aa96:	48 89 c7             	mov    rdi,rax
  e0aa99:	e8 ec 51 7f ff       	call   5ffc8a
  e0aa9e:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e0aaa1:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0aaa4:	48 8d 5d e4          	lea    rbx,[rbp-0x1c]
  e0aaa8:	48 8d 4d e8          	lea    rcx,[rbp-0x18]
  e0aaac:	41 b9 00 02 00 00    	mov    r9d,0x200
  e0aab2:	49 89 d8             	mov    r8,rbx
  e0aab5:	89 c6                	mov    esi,eax
  e0aab7:	48 8b 05 2a 1f 08 01 	mov    rax,QWORD PTR [rip+0x1081f2a]        # 1e8c9e8
  e0aabe:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0aac5:	e8 ea 67 83 ff       	call   6412b4
  e0aaca:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aace:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0aad1:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e0aad4:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0aad7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0aadb:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0aae2:	00 
  e0aae3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0aaea:	00 
  e0aaeb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0aaf2:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0aaf8:	41 89 d8             	mov    r8d,ebx
  e0aafb:	be 02 00 00 00       	mov    esi,0x2
  e0ab00:	48 89 c7             	mov    rdi,rax
  e0ab03:	e8 4a 1f 7a ff       	call   5aca52
  e0ab08:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e0ab0f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0ab12:	48 83 c4 68          	add    rsp,0x68
  e0ab16:	5b                   	pop    rbx
  e0ab17:	c9                   	leave
  e0ab18:	c3                   	ret
