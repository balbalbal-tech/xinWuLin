
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004f230c:
  4f230c:	55                   	push   rbp
  4f230d:	48 89 e5             	mov    rbp,rsp
  4f2310:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4f2314:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2318:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f231c:	48 85 c0             	test   rax,rax
  4f231f:	74 1b                	je     4f233c
  4f2321:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2325:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f2329:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f232d:	48 85 c0             	test   rax,rax
  4f2330:	74 0a                	je     4f233c
  4f2332:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4f2336:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4f233a:	eb 05                	jmp    4f2341
  4f233c:	b8 00 00 00 00       	mov    eax,0x0
  4f2341:	c9                   	leave
  4f2342:	c3                   	ret
