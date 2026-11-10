
fixed-hash-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000074f234:
  74f234:	55                   	push   rbp
  74f235:	48 89 e5             	mov    rbp,rsp
  74f238:	48 83 ec 20          	sub    rsp,0x20
  74f23c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  74f240:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  74f244:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  74f24b:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  74f252:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  74f256:	48 05 f8 68 00 00    	add    rax,0x68f8
  74f25c:	be 50 01 00 00       	mov    esi,0x150
  74f261:	48 89 c7             	mov    rdi,rax
  74f264:	e8 79 6f 09 00       	call   7e61e2
  74f269:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  74f26c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  74f270:	8b 80 dc 04 00 00    	mov    eax,DWORD PTR [rax+0x4dc]
  74f276:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  74f279:	0f 9e c0             	setle  al
  74f27c:	0f b6 c0             	movzx  eax,al
  74f27f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  74f282:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  74f285:	c9                   	leave
  74f286:	c3                   	ret
