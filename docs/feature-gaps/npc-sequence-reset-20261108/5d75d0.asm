Static verified ELF disassembly; nearest-symbol annotations removed.

  5d75d0:	55                   	push   rbp
  5d75d1:	48 89 e5             	mov    rbp,rsp
  5d75d4:	48 83 ec 10          	sub    rsp,0x10
  5d75d8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d75dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d75e0:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5d75e7:	8d 50 01             	lea    edx,[rax+0x1]
  5d75ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d75ee:	88 90 41 14 00 00    	mov    BYTE PTR [rax+0x1441],dl
  5d75f4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d75f8:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5d75ff:	0f b6 d0             	movzx  edx,al
  5d7602:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7606:	89 d6                	mov    esi,edx
  5d7608:	48 89 c7             	mov    rdi,rax
  5d760b:	e8 98 ff ff ff       	call   5d75a8
  5d7610:	c9                   	leave
  5d7611:	c3                   	ret
