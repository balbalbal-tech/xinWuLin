
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad56b:
  5ad56b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad56f:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5ad575:	85 c0                	test   eax,eax
  5ad577:	79 15                	jns    5ad58e
  5ad579:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad57d:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad581:	0f b6 d0             	movzx  edx,al
  5ad584:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad588:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005adaed:
  5adaed:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adaf1:	0f b7 40 7a          	movzx  eax,WORD PTR [rax+0x7a]
  5adaf5:	0f bf d0             	movsx  edx,ax
  5adaf8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adafc:	89 90 10 0f 00 00    	mov    DWORD PTR [rax+0xf10],edx
  5adb02:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb06:	0f b7 40 7e          	movzx  eax,WORD PTR [rax+0x7e]
  5adb0a:	0f bf d0             	movsx  edx,ax
  5adb0d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adb11:	89 90 14 0f 00 00    	mov    DWORD PTR [rax+0xf14],edx


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae04a:
  5ae04a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae04e:	0f b7 40 58          	movzx  eax,WORD PTR [rax+0x58]
  5ae052:	0f bf d0             	movsx  edx,ax
  5ae055:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae059:	89 90 18 0f 00 00    	mov    DWORD PTR [rax+0xf18],edx
