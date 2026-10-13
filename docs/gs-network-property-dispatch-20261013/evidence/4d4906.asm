
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>:
  4d4906:	55                   	push   rbp
  4d4907:	48 89 e5             	mov    rbp,rsp
  4d490a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4d490e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4d4911:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4d4915:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  4d491b:	89 c2                	mov    edx,eax
  4d491d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4d4920:	39 c2                	cmp    edx,eax
  4d4922:	0f 94 c0             	sete   al
  4d4925:	0f b6 c0             	movzx  eax,al
  4d4928:	c9                   	leave
  4d4929:	c3                   	ret
