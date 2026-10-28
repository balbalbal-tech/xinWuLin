
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7854:
  5d7854:	55                   	push   rbp
  5d7855:	48 89 e5             	mov    rbp,rsp
  5d7858:	48 83 ec 10          	sub    rsp,0x10
  5d785c:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  5d785f:	89 75 f8             	mov    DWORD PTR [rbp-0x8],esi
  5d7862:	48 8b 05 47 30 8b 01 	mov    rax,QWORD PTR [rip+0x18b3047]        # 1e8a8b0
  5d7869:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5d786c:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5d786f:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  5d7872:	89 ce                	mov    esi,ecx
  5d7874:	48 89 c7             	mov    rdi,rax
  5d7877:	e8 54 9e ee ff       	call   4c16d0
  5d787c:	c9                   	leave
  5d787d:	c3                   	ret
