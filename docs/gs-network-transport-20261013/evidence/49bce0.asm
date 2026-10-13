Disassembly of section .text:

000000000049bce0:
  49bce0:	55                   	push   rbp
  49bce1:	48 89 e5             	mov    rbp,rsp
  49bce4:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  49bce8:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  49bceb:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  49bcee:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  49bcf2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bcf5:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  49bcf8:	48 98                	cdqe
  49bcfa:	48 c1 e0 03          	shl    rax,0x3
  49bcfe:	48 89 c1             	mov    rcx,rax
  49bd01:	48 c1 e1 04          	shl    rcx,0x4
  49bd05:	48 01 c8             	add    rax,rcx
  49bd08:	48 01 c2             	add    rdx,rax
  49bd0b:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  49bd0e:	89 42 58             	mov    DWORD PTR [rdx+0x58],eax
  49bd11:	c9                   	leave
  49bd12:	c3                   	ret
