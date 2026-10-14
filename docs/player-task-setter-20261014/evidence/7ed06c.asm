
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007ed06c <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62d2>:
  7ed06c:	55                   	push   rbp
  7ed06d:	48 89 e5             	mov    rbp,rsp
  7ed070:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7ed074:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7ed077:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  7ed07a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7ed07e:	48 63 d2             	movsxd rdx,edx
  7ed081:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  7ed084:	c9                   	leave
  7ed085:	c3                   	ret
