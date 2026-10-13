
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669efe:
  669efe:	55                   	push   rbp
  669eff:	48 89 e5             	mov    rbp,rsp
  669f02:	48 83 ec 30          	sub    rsp,0x30
  669f06:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669f0a:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669f0d:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669f11:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669f14:	48 8b 05 ad 45 82 01 	mov    rax,QWORD PTR [rip+0x18245ad]        # 1e8e4c8
  669f1b:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  669f22:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  669f25:	89 d6                	mov    esi,edx
  669f27:	48 89 c7             	mov    rdi,rax
  669f2a:	e8 0d b0 e6 ff       	call   4d4f3c
  669f2f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669f33:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  669f38:	74 12                	je     669f4c
  669f3a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  669f3e:	48 05 20 5b 00 00    	add    rax,0x5b20
  669f44:	48 89 c7             	mov    rdi,rax
  669f47:	e8 68 6e ea ff       	call   510db4
  669f4c:	c9                   	leave
  669f4d:	c3                   	ret
