
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad5a2:
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665
  5ad5b5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5b9:	0f b6 40 5a          	movzx  eax,BYTE PTR [rax+0x5a]
  5ad5bd:	0f be d0             	movsx  edx,al
  5ad5c0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5c4:	be 00 40 00 00       	mov    esi,0x4000
  5ad5c9:	48 89 c7             	mov    rdi,rax
  5ad5cc:	e8 c7 bd ff ff       	call   5a9398
  5ad5d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5d5:	0f b6 50 5a          	movzx  edx,BYTE PTR [rax+0x5a]
  5ad5d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5dd:	88 90 d0 00 00 00    	mov    BYTE PTR [rax+0xd0],dl
  5ad5e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad5e7:	8b 40 5c             	mov    eax,DWORD PTR [rax+0x5c]
  5ad5ea:	89 c2                	mov    edx,eax
  5ad5ec:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5f0:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
