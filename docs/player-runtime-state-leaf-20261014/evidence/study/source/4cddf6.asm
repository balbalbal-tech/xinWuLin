
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cddf6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xed7c>:
  4cddf6:	55                   	push   rbp
  4cddf7:	48 89 e5             	mov    rbp,rsp
  4cddfa:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4cddfe:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4cde01:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cde05:	8b 90 3c 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f3c]
  4cde0b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cde0f:	8b 80 40 6f 12 00    	mov    eax,DWORD PTR [rax+0x126f40]
  4cde15:	0f af 45 f4          	imul   eax,DWORD PTR [rbp-0xc]
  4cde19:	8d 04 02             	lea    eax,[rdx+rax*1]
  4cde1c:	c9                   	leave
  4cde1d:	c3                   	ret
