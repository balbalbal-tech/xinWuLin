
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005adb17:
  5adb17:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adb1b:	8b 50 54             	mov    edx,DWORD PTR [rax+0x54]
  5adb1e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adb22:	89 90 c0 18 00 00    	mov    DWORD PTR [rax+0x18c0],edx


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad58e:
  5ad58e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad592:	8b 90 f0 00 00 00    	mov    edx,DWORD PTR [rax+0xf0]
  5ad598:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad59c:	89 90 d0 14 00 00    	mov    DWORD PTR [rax+0x14d0],edx
  5ad5a2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad5a6:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ad5ac:	83 f8 05             	cmp    eax,0x5
  5ad5af:	0f 84 b0 00 00 00    	je     5ad665
