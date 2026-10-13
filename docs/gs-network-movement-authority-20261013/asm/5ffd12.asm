SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
00000000005ffd12:
  5ffd12:	55                   	push   rbp
  5ffd13:	48 89 e5             	mov    rbp,rsp
  5ffd16:	53                   	push   rbx
  5ffd17:	48 83 ec 38          	sub    rsp,0x38
  5ffd1b:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5ffd1f:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5ffd22:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  5ffd25:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  5ffd29:	4c 89 45 d0          	mov    QWORD PTR [rbp-0x30],r8
  5ffd2d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffd31:	8b 88 84 00 00 00    	mov    ecx,DWORD PTR [rax+0x84]
  5ffd37:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffd3b:	8b 90 80 00 00 00    	mov    edx,DWORD PTR [rax+0x80]
  5ffd41:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ffd45:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5ffd48:	48 8b 1d 19 e2 88 01 	mov    rbx,QWORD PTR [rip+0x188e219]        # 1e8df68
  5ffd4f:	48 8b 33             	mov    rsi,QWORD PTR [rbx]
  5ffd52:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  5ffd56:	8b 5b 74             	mov    ebx,DWORD PTR [rbx+0x74]
  5ffd59:	48 63 db             	movsxd rbx,ebx
  5ffd5c:	48 69 db 70 0c 00 00 	imul   rbx,rbx,0xc70
  5ffd63:	48 8d 3c 1e          	lea    rdi,[rsi+rbx*1]
  5ffd67:	44 8b 45 e0          	mov    r8d,DWORD PTR [rbp-0x20]
  5ffd6b:	8b 75 e4             	mov    esi,DWORD PTR [rbp-0x1c]
  5ffd6e:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  5ffd72:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  5ffd77:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5ffd7b:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  5ffd7f:	45 89 c1             	mov    r9d,r8d
  5ffd82:	41 89 f0             	mov    r8d,esi
  5ffd85:	89 c6                	mov    esi,eax
  5ffd87:	e8 44 9c 0d 00       	call   6d99d0
  5ffd8c:	48 83 c4 38          	add    rsp,0x38
  5ffd90:	5b                   	pop    rbx
  5ffd91:	c9                   	leave
  5ffd92:	c3                   	ret
