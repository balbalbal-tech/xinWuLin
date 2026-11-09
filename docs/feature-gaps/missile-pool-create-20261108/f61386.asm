Static verified ELF disassembly; nearest-symbol annotations removed.

  f61386:	55                   	push   rbp
  f61387:	48 89 e5             	mov    rbp,rsp
  f6138a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f6138e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f61391:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61395:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  f61398:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6139c:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f6139f:	83 e8 01             	sub    eax,0x1
  f613a2:	39 c2                	cmp    edx,eax
  f613a4:	7d 3d                	jge    f613e3
  f613a6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f613aa:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f613ad:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f613b1:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f613b4:	48 98                	cdqe
  f613b6:	48 83 c0 01          	add    rax,0x1
  f613ba:	48 c1 e0 03          	shl    rax,0x3
  f613be:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f613c2:	8b 00                	mov    eax,DWORD PTR [rax]
  f613c4:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f613c7:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f613cb:	74 11                	je     f613de
  f613cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f613d1:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f613d4:	8d 50 01             	lea    edx,[rax+0x1]
  f613d7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f613db:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f613de:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f613e1:	eb 05                	jmp    f613e8
  f613e3:	b8 00 00 00 00       	mov    eax,0x0
  f613e8:	c9                   	leave
  f613e9:	c3                   	ret
