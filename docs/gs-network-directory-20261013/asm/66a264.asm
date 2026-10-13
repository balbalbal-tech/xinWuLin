
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a264:
  66a264:	55                   	push   rbp
  66a265:	48 89 e5             	mov    rbp,rsp
  66a268:	48 83 ec 20          	sub    rsp,0x20
  66a26c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  66a270:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  66a273:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  66a277:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  66a27a:	8b 4d e4             	mov    ecx,DWORD PTR [rbp-0x1c]
  66a27d:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  66a281:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  66a284:	89 c6                	mov    esi,eax
  66a286:	48 8b 05 b3 2c 82 01 	mov    rax,QWORD PTR [rip+0x1822cb3]        # 1e8cf40
  66a28d:	48 89 c7             	mov    rdi,rax
  66a290:	e8 c7 e7 77 00       	call   de8a5c
  66a295:	c9                   	leave
  66a296:	c3                   	ret
