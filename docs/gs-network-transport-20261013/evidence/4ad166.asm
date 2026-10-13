Disassembly of section .text:

00000000004ad166:
  4ad166:	55                   	push   rbp
  4ad167:	48 89 e5             	mov    rbp,rsp
  4ad16a:	48 83 ec 30          	sub    rsp,0x30
  4ad16e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ad172:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ad176:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4ad17a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ad17e:	8b 00                	mov    eax,DWORD PTR [rax]
  4ad180:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ad183:	48 8d 55 fc          	lea    rdx,[rbp-0x4]
  4ad187:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  4ad18b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ad18f:	48 89 ce             	mov    rsi,rcx
  4ad192:	48 89 c7             	mov    rdi,rax
  4ad195:	90                   	nop
  4ad196:	90                   	nop
  4ad197:	90                   	nop
  4ad198:	90                   	nop
  4ad199:	90                   	nop
  4ad19a:	c9                   	leave
  4ad19b:	c3                   	ret
