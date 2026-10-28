
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005546b6:
  5546b6:	55                   	push   rbp
  5546b7:	48 89 e5             	mov    rbp,rsp
  5546ba:	48 83 ec 20          	sub    rsp,0x20
  5546be:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5546c2:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5546c9:	eb 3f                	jmp    55470a
  5546cb:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5546ce:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5546d2:	48 63 d2             	movsxd rdx,edx
  5546d5:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  5546d9:	48 85 c0             	test   rax,rax
  5546dc:	74 28                	je     554706
  5546de:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5546e1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5546e5:	48 63 d2             	movsxd rdx,edx
  5546e8:	48 8b 04 d0          	mov    rax,QWORD PTR [rax+rdx*8]
  5546ec:	48 89 c7             	mov    rdi,rax
  5546ef:	e8 cc fc df 00       	call   13543c0
  5546f4:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5546f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5546fb:	48 63 d2             	movsxd rdx,edx
  5546fe:	48 c7 04 d0 00 00 00 	mov    QWORD PTR [rax+rdx*8],0x0
  554705:	00 
  554706:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  55470a:	83 7d fc 17          	cmp    DWORD PTR [rbp-0x4],0x17
  55470e:	0f 9e c0             	setle  al
  554711:	84 c0                	test   al,al
  554713:	75 b6                	jne    5546cb
  554715:	c9                   	leave
  554716:	c3                   	ret
