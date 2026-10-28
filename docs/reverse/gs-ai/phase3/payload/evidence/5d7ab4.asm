
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7ab4:
  5d7ab4:	55                   	push   rbp
  5d7ab5:	48 89 e5             	mov    rbp,rsp
  5d7ab8:	53                   	push   rbx
  5d7ab9:	48 83 ec 38          	sub    rsp,0x38
  5d7abd:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d7ac1:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5d7ac5:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  5d7ac9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7acd:	44 8b 80 a0 00 00 00 	mov    r8d,DWORD PTR [rax+0xa0]
  5d7ad4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7ad8:	8b b0 9c 00 00 00    	mov    esi,DWORD PTR [rax+0x9c]
  5d7ade:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7ae2:	8b 88 98 00 00 00    	mov    ecx,DWORD PTR [rax+0x98]
  5d7ae8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7aec:	8b 90 94 00 00 00    	mov    edx,DWORD PTR [rax+0x94]
  5d7af2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7af6:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  5d7afc:	48 8b 1d 65 64 8b 01 	mov    rbx,QWORD PTR [rip+0x18b6465]        # 1e8df68
  5d7b03:	48 8b 3b             	mov    rdi,QWORD PTR [rbx]
  5d7b06:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5d7b0a:	8b 5b 3c             	mov    ebx,DWORD PTR [rbx+0x3c]
  5d7b0d:	48 63 db             	movsxd rbx,ebx
  5d7b10:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  5d7b17:	48 01 df             	add    rdi,rbx
  5d7b1a:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5d7b1e:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5d7b23:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  5d7b27:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  5d7b2b:	45 89 c1             	mov    r9d,r8d
  5d7b2e:	41 89 f0             	mov    r8d,esi
  5d7b31:	89 c6                	mov    esi,eax
  5d7b33:	e8 98 1e 10 00       	call   6d99d0
  5d7b38:	48 83 c4 38          	add    rsp,0x38
  5d7b3c:	5b                   	pop    rbx
  5d7b3d:	c9                   	leave
  5d7b3e:	c3                   	ret
