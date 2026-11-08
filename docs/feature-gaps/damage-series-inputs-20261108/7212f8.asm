  7212f8:	55                   	push   rbp
  7212f9:	48 89 e5             	mov    rbp,rsp
  7212fc:	48 83 ec 20          	sub    rsp,0x20
  721300:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  721304:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  721307:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  72130b:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  72130e:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  721312:	74 23                	je     721337
  721314:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  721318:	48 05 c0 01 00 00    	add    rax,0x1c0
  72131e:	b9 00 00 00 00       	mov    ecx,0x0
  721323:	ba 00 00 00 00       	mov    edx,0x0
  721328:	be 02 01 00 00       	mov    esi,0x102
  72132d:	48 89 c7             	mov    rdi,rax
  721330:	e8 ab 98 ee ff       	call   60abe0
  721335:	eb 21                	jmp    721358
  721337:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  72133b:	48 05 c0 01 00 00    	add    rax,0x1c0
  721341:	b9 00 00 00 00       	mov    ecx,0x0
  721346:	ba 01 00 00 00       	mov    edx,0x1
  72134b:	be 02 01 00 00       	mov    esi,0x102
  721350:	48 89 c7             	mov    rdi,rax
  721353:	e8 88 98 ee ff       	call   60abe0
  721358:	c9                   	leave
  721359:	c3                   	ret
