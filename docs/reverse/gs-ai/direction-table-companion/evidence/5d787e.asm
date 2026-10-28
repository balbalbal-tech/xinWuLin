
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d787e:
  5d787e:	55                   	push   rbp
  5d787f:	48 89 e5             	mov    rbp,rsp
  5d7882:	48 83 ec 10          	sub    rsp,0x10
  5d7886:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  5d7889:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
  5d788c:	48 8b 05 bd 47 8b 01 	mov    rax,QWORD PTR [rip+0x18b47bd]        # 1e8c050
  5d7893:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d7896:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5d7899:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5d789c:	89 ce                	mov    esi,ecx
  5d789e:	48 89 c7             	mov    rdi,rax
  5d78a1:	e8 2a 9e ee ff       	call   4c16d0
  5d78a6:	c9                   	leave
  5d78a7:	c3                   	ret
