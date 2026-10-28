
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005e2022:
  5e2022:	55                   	push   rbp
  5e2023:	48 89 e5             	mov    rbp,rsp
  5e2026:	48 83 ec 10          	sub    rsp,0x10
  5e202a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5e202e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e2032:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  5e2039:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e203d:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  5e2044:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e2048:	c6 40 10 00          	mov    BYTE PTR [rax+0x10],0x0
  5e204c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e2050:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  5e2056:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e205a:	c7 40 04 00 00 00 00 	mov    DWORD PTR [rax+0x4],0x0
  5e2061:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e2065:	48 83 c0 78          	add    rax,0x78
  5e2069:	ba 0c 00 00 00       	mov    edx,0xc
  5e206e:	be 00 00 00 00       	mov    esi,0x0
  5e2073:	48 89 c7             	mov    rdi,rax
  5e2076:	e8 ed 91 e6 ff       	call   44b268
  5e207b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e207f:	48 05 84 00 00 00    	add    rax,0x84
  5e2085:	ba 0c 00 00 00       	mov    edx,0xc
  5e208a:	be 00 00 00 00       	mov    esi,0x0
  5e208f:	48 89 c7             	mov    rdi,rax
  5e2092:	e8 d1 91 e6 ff       	call   44b268
  5e2097:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e209b:	48 05 90 00 00 00    	add    rax,0x90
  5e20a1:	ba 0c 00 00 00       	mov    edx,0xc
  5e20a6:	be 00 00 00 00       	mov    esi,0x0
  5e20ab:	48 89 c7             	mov    rdi,rax
  5e20ae:	e8 b5 91 e6 ff       	call   44b268
  5e20b3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5e20b7:	48 05 9c 00 00 00    	add    rax,0x9c
  5e20bd:	ba 06 00 00 00       	mov    edx,0x6
  5e20c2:	be 00 00 00 00       	mov    esi,0x0
  5e20c7:	48 89 c7             	mov    rdi,rax
  5e20ca:	e8 99 91 e6 ff       	call   44b268
  5e20cf:	c9                   	leave
  5e20d0:	c3                   	ret
