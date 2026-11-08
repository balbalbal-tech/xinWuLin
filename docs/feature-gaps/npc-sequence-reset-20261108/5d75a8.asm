Static verified ELF disassembly; nearest-symbol annotations removed.

  5d75a8:	55                   	push   rbp
  5d75a9:	48 89 e5             	mov    rbp,rsp
  5d75ac:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d75b0:	89 f0                	mov    eax,esi
  5d75b2:	88 45 f4             	mov    BYTE PTR [rbp-0xc],al
  5d75b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d75b9:	0f b6 55 f4          	movzx  edx,BYTE PTR [rbp-0xc]
  5d75bd:	88 90 41 14 00 00    	mov    BYTE PTR [rax+0x1441],dl
  5d75c3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d75c7:	c6 80 42 14 00 00 01 	mov    BYTE PTR [rax+0x1442],0x1
  5d75ce:	c9                   	leave
  5d75cf:	c3                   	ret
