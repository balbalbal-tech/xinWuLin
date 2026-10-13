
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a0f2:
  66a0f2:	55                   	push   rbp
  66a0f3:	48 89 e5             	mov    rbp,rsp
  66a0f6:	48 83 ec 30          	sub    rsp,0x30
  66a0fa:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66a0fe:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66a101:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66a105:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66a108:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66a10c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66a110:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66a114:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66a117:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  66a11a:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  66a11d:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66a120:	89 d6                	mov    esi,edx
  66a122:	89 c7                	mov    edi,eax
  66a124:	e8 63 c3 78 00       	call   df648c
  66a129:	c9                   	leave
  66a12a:	c3                   	ret
