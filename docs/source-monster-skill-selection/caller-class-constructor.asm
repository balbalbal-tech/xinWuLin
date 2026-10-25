
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000dfcec0:
  dfcec0:	55                   	push   rbp
  dfcec1:	48 89 e5             	mov    rbp,rsp
  dfcec4:	48 83 ec 10          	sub    rsp,0x10
  dfcec8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  dfcecc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfced0:	48 89 c7             	mov    rdi,rax
  dfced3:	e8 a0 bc 00 00       	call   e08b78
  dfced8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcedc:	48 8b 15 dd f9 08 01 	mov    rdx,QWORD PTR [rip+0x108f9dd]        # 1e8c8c0
  dfcee3:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  dfcee7:	48 89 10             	mov    QWORD PTR [rax],rdx
  dfceea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfceee:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  dfcef5:	00 
  dfcef6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcefa:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  dfcf01:	00 
  dfcf02:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf06:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  dfcf0d:	00 
  dfcf0e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf12:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  dfcf19:	00 
