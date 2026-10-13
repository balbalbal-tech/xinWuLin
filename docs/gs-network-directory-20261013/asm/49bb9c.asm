
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000049bb9c:
  49bb9c:	55                   	push   rbp
  49bb9d:	48 89 e5             	mov    rbp,rsp
  49bba0:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  49bba4:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  49bba7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  49bbab:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  49bbae:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  49bbb1:	48 98                	cdqe
  49bbb3:	48 c1 e0 03          	shl    rax,0x3
  49bbb7:	48 89 c1             	mov    rcx,rax
  49bbba:	48 c1 e1 04          	shl    rcx,0x4
  49bbbe:	48 01 c8             	add    rax,rcx
  49bbc1:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  49bbc5:	8b 40 60             	mov    eax,DWORD PTR [rax+0x60]
  49bbc8:	c9                   	leave
  49bbc9:	c3                   	ret
