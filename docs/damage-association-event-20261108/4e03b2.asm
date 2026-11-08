  4e03b2:	55                   	push   rbp
  4e03b3:	48 89 e5             	mov    rbp,rsp
  4e03b6:	53                   	push   rbx
  4e03b7:	48 83 ec 58          	sub    rsp,0x58
  4e03bb:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4e03bf:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4e03c2:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  4e03c5:	48 89 4d c8          	mov    QWORD PTR [rbp-0x38],rcx
  4e03c9:	4c 89 45 c0          	mov    QWORD PTR [rbp-0x40],r8
  4e03cd:	44 89 4d bc          	mov    DWORD PTR [rbp-0x44],r9d
  4e03d1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e03d5:	48 05 a8 03 00 00    	add    rax,0x3a8
  4e03db:	be 0b 00 00 00       	mov    esi,0xb
  4e03e0:	48 89 c7             	mov    rdi,rax
  4e03e3:	e8 94 95 28 00       	call   76997c
  4e03e8:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4e03eb:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4e03ef:	7e 5d                	jle    4e044e
  4e03f1:	48 8b 05 d0 e0 9a 01 	mov    rax,QWORD PTR [rip+0x19ae0d0]        # 1e8e4c8
  4e03f8:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  4e03ff:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4e0402:	89 d6                	mov    esi,edx
  4e0404:	48 89 c7             	mov    rdi,rax
  4e0407:	e8 74 3a 01 00       	call   4f3e80
  4e040c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4e0410:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4e0415:	74 37                	je     4e044e
  4e0417:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e041b:	48 8d b8 d8 52 00 00 	lea    rdi,[rax+0x52d8]
  4e0422:	44 8b 45 bc          	mov    r8d,DWORD PTR [rbp-0x44]
  4e0426:	48 8b 75 c0          	mov    rsi,QWORD PTR [rbp-0x40]
  4e042a:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4e042e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4e0431:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4e0434:	8b 5d 18             	mov    ebx,DWORD PTR [rbp+0x18]
  4e0437:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  4e043b:	8b 5d 10             	mov    ebx,DWORD PTR [rbp+0x10]
  4e043e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  4e0441:	45 89 c1             	mov    r9d,r8d
  4e0444:	49 89 f0             	mov    r8,rsi
  4e0447:	89 c6                	mov    esi,eax
  4e0449:	e8 b2 86 38 00       	call   868b00
  4e044e:	48 83 c4 58          	add    rsp,0x58
  4e0452:	5b                   	pop    rbx
  4e0453:	c9                   	leave
  4e0454:	c3                   	ret
