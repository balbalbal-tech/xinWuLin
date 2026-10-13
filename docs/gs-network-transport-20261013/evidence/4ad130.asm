Disassembly of section .text:

00000000004ad130:
  4ad130:	55                   	push   rbp
  4ad131:	48 89 e5             	mov    rbp,rsp
  4ad134:	48 83 ec 30          	sub    rsp,0x30
  4ad138:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ad13c:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ad140:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4ad144:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ad148:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad14a:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ad14d:	48 8d 55 fc          	lea    rdx,[rbp-0x4]
  4ad151:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  4ad155:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad159:	48 89 ce             	mov    rsi,rcx
  4ad15c:	48 89 c7             	mov    rdi,rax
  4ad15f:	90                   	nop
  4ad160:	90                   	nop
  4ad161:	90                   	nop
  4ad162:	90                   	nop
  4ad163:	90                   	nop
  4ad164:	c9                   	leave
  4ad165:	c3                   	ret
