
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a230:
  66a230:	55                   	push   rbp
  66a231:	48 89 e5             	mov    rbp,rsp
  66a234:	48 83 ec 20          	sub    rsp,0x20
  66a238:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  66a23c:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  66a23f:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  66a243:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  66a246:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  66a249:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  66a24d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66a250:	89 c6                	mov    esi,eax
  66a252:	48 8b 05 bf f3 81 01 	mov    rax,QWORD PTR [rip+0x181f3bf]        # 1e89618
  66a259:	48 89 c7             	mov    rdi,rax
  66a25c:	e8 a5 56 1c 00       	call   82f906
  66a261:	c9                   	leave
  66a262:	c3                   	ret
