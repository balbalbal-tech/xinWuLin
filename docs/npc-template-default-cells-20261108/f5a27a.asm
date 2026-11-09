
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5a27a <.data+0xb5a27a>:
  f5a27a:	55                   	push   rbp
  f5a27b:	48 89 e5             	mov    rbp,rsp
  f5a27e:	48 83 ec 10          	sub    rsp,0x10
  f5a282:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f5a286:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a28a:	48 89 c7             	mov    rdi,rax
  f5a28d:	e8 ea 1a 00 00       	call   0xf5bd7c
  f5a292:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a296:	48 8b 15 4b 26 f3 00 	mov    rdx,QWORD PTR [rip+0xf3264b]        # 0x1e8c8e8
  f5a29d:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f5a2a1:	48 89 10             	mov    QWORD PTR [rax],rdx
  f5a2a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2a8:	c7 40 08 00 00 00 00 	mov    DWORD PTR [rax+0x8],0x0
  f5a2af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2b3:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  f5a2ba:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2be:	48 c7 40 10 00 00 00 	mov    QWORD PTR [rax+0x10],0x0
  f5a2c5:	00
  f5a2c6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2ca:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  f5a2d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5a2d5:	48 c7 40 20 00 00 00 	mov    QWORD PTR [rax+0x20],0x0
  f5a2dc:	00
  f5a2dd:	c9                   	leave
  f5a2de:	c3                   	ret
