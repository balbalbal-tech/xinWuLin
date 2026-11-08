  f6132e:	55                   	push   rbp
  f6132f:	48 89 e5             	mov    rbp,rsp
  f61332:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f61336:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f61339:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f6133d:	7e 3f                	jle    f6137e
  f6133f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61343:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f61346:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f61349:	7e 33                	jle    f6137e
  f6134b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6134f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61352:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f61355:	48 63 d2             	movsxd rdx,edx
  f61358:	48 c1 e2 03          	shl    rdx,0x3
  f6135c:	48 01 d0             	add    rax,rdx
  f6135f:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f61362:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f61365:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61369:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f6136c:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f6136f:	7c 0d                	jl     f6137e
  f61371:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f61375:	7e 07                	jle    f6137e
  f61377:	b8 01 00 00 00       	mov    eax,0x1
  f6137c:	eb 05                	jmp    f61383
  f6137e:	b8 00 00 00 00       	mov    eax,0x0
  f61383:	c9                   	leave
  f61384:	c3                   	ret
