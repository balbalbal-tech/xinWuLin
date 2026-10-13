
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000049bc2c:
  49bc2c:	55                   	push   rbp
  49bc2d:	48 89 e5             	mov    rbp,rsp
  49bc30:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  49bc34:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  49bc37:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  49bc3a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  49bc3e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bc41:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  49bc44:	48 98                	cdqe
  49bc46:	48 c1 e0 03          	shl    rax,0x3
  49bc4a:	48 89 c1             	mov    rcx,rax
  49bc4d:	48 c1 e1 04          	shl    rcx,0x4
  49bc51:	48 01 c8             	add    rax,rcx
  49bc54:	48 01 c2             	add    rdx,rax
  49bc57:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  49bc5a:	89 42 60             	mov    DWORD PTR [rdx+0x60],eax
  49bc5d:	c9                   	leave
  49bc5e:	c3                   	ret
