
sha256-ecc288-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000dfcec0 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x132ca>:
  dfcec0:	55                   	push   rbp
  dfcec1:	48 89 e5             	mov    rbp,rsp
  dfcec4:	48 83 ec 10          	sub    rsp,0x10
  dfcec8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  dfcecc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfced0:	48 89 c7             	mov    rdi,rax
  dfced3:	e8 a0 bc 00 00       	call   e08b78 <_ZN14KWantedBossMgr22ProcessR2SShowBaseInfoEPv@@Base+0x1ef82>
  dfced8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcedc:	48 8b 15 dd f9 08 01 	mov    rdx,QWORD PTR [rip+0x108f9dd]        # 1e8c8c0 <_ZTV16KActiveAttack2AI@@Base+0x266e00>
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
  dfcf1a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf1e:	48 c7 40 50 79 00 00 	mov    QWORD PTR [rax+0x50],0x79
  dfcf25:	00 
  dfcf26:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf2a:	48 c7 40 58 00 00 00 	mov    QWORD PTR [rax+0x58],0x0
  dfcf31:	00 
  dfcf32:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf36:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  dfcf3d:	c1 00 00 00 
  dfcf41:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf45:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  dfcf4c:	00 00 00 00 
  dfcf50:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf54:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  dfcf5b:	c9 00 00 00 
  dfcf5f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf63:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  dfcf6a:	00 00 00 00 
  dfcf6e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf72:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  dfcf79:	a1 00 00 00 
  dfcf7d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf81:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  dfcf88:	00 00 00 00 
  dfcf8c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf90:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  dfcf97:	e1 00 00 00 
  dfcf9b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  dfcf9f:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  dfcfa6:	00 00 00 00 
  dfcfaa:	c9                   	leave
  dfcfab:	c3                   	ret
