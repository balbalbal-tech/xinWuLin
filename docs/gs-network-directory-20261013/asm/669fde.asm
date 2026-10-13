
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000669fde:
  669fde:	55                   	push   rbp
  669fdf:	48 89 e5             	mov    rbp,rsp
  669fe2:	48 83 ec 30          	sub    rsp,0x30
  669fe6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  669fea:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  669fed:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  669ff1:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  669ff4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669ff8:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  669ffc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66a000:	48 8d 50 01          	lea    rdx,[rax+0x1]
  66a004:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  66a007:	48 89 d6             	mov    rsi,rdx
  66a00a:	89 c7                	mov    edi,eax
  66a00c:	e8 37 ba 78 00       	call   df5a48
  66a011:	c9                   	leave
  66a012:	c3                   	ret
