
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0ab1a:
  e0ab1a:	55                   	push   rbp
  e0ab1b:	48 89 e5             	mov    rbp,rsp
  e0ab1e:	53                   	push   rbx
  e0ab1f:	48 83 ec 58          	sub    rsp,0x58
  e0ab23:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e0ab27:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  e0ab2b:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  e0ab2f:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  e0ab36:	e8 ad 13 64 ff       	call   44bee8
  e0ab3b:	83 e0 0f             	and    eax,0xf
  e0ab3e:	85 c0                	test   eax,eax
  e0ab40:	75 15                	jne    e0ab57
  e0ab42:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab46:	8b 80 10 0f 00 00    	mov    eax,DWORD PTR [rax+0xf10]
  e0ab4c:	85 c0                	test   eax,eax
  e0ab4e:	7e 07                	jle    e0ab57
  e0ab50:	b8 01 00 00 00       	mov    eax,0x1
  e0ab55:	eb 05                	jmp    e0ab5c
  e0ab57:	b8 00 00 00 00       	mov    eax,0x0
  e0ab5c:	84 c0                	test   al,al
  e0ab5e:	0f 84 86 00 00 00    	je     e0abea
  e0ab64:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab68:	8b b0 10 0f 00 00    	mov    esi,DWORD PTR [rax+0xf10]
  e0ab6e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab72:	8b 90 9c 00 00 00    	mov    edx,DWORD PTR [rax+0x9c]
  e0ab78:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0ab7c:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e0ab82:	48 8d 5d e4          	lea    rbx,[rbp-0x1c]
  e0ab86:	48 8d 4d e8          	lea    rcx,[rbp-0x18]
  e0ab8a:	41 89 f1             	mov    r9d,esi
  e0ab8d:	49 89 d8             	mov    r8,rbx
  e0ab90:	89 c6                	mov    esi,eax
  e0ab92:	48 8b 05 4f 1e 08 01 	mov    rax,QWORD PTR [rip+0x1081e4f]        # 1e8c9e8
  e0ab99:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  e0aba0:	e8 0f 67 83 ff       	call   6412b4
  e0aba5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0aba9:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0abac:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  e0abaf:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0abb2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e0abb6:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0abbd:	00 
  e0abbe:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0abc5:	00 
  e0abc6:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0abcd:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0abd3:	41 89 d8             	mov    r8d,ebx
  e0abd6:	be 02 00 00 00       	mov    esi,0x2
  e0abdb:	48 89 c7             	mov    rdi,rax
  e0abde:	e8 6f 1e 7a ff       	call   5aca52
  e0abe3:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e0abea:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e0abed:	48 83 c4 58          	add    rsp,0x58
  e0abf1:	5b                   	pop    rbx
  e0abf2:	c9                   	leave
  e0abf3:	c3                   	ret
