  5cf376:	55                   	push   rbp
  5cf377:	48 89 e5             	mov    rbp,rsp
  5cf37a:	53                   	push   rbx
  5cf37b:	48 83 ec 18          	sub    rsp,0x18
  5cf37f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5cf383:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf387:	8b 80 00 11 00 00    	mov    eax,DWORD PTR [rax+0x1100]
  5cf38d:	85 c0                	test   eax,eax
  5cf38f:	0f 84 93 00 00 00    	je     5cf428
  5cf395:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf399:	48 8d 98 ac 00 00 00 	lea    rbx,[rax+0xac]
  5cf3a0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf3a4:	48 89 c7             	mov    rdi,rax
  5cf3a7:	e8 30 ab ee ff       	call   4b9edc
  5cf3ac:	89 c2                	mov    edx,eax
  5cf3ae:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf3b2:	8b 80 00 11 00 00    	mov    eax,DWORD PTR [rax+0x1100]
  5cf3b8:	49 89 d8             	mov    r8,rbx
  5cf3bb:	89 d1                	mov    ecx,edx
  5cf3bd:	48 8d 15 8a 86 db 00 	lea    rdx,[rip+0xdb868a]        # 1387a4e
  5cf3c4:	48 8d 35 86 86 db 00 	lea    rsi,[rip+0xdb8686]        # 1387a51
  5cf3cb:	89 c7                	mov    edi,eax
  5cf3cd:	b8 00 00 00 00       	mov    eax,0x0
  5cf3d2:	e8 3e e8 21 00       	call   7edc15
  5cf3d7:	85 c0                	test   eax,eax
  5cf3d9:	0f 94 c0             	sete   al
  5cf3dc:	84 c0                	test   al,al
  5cf3de:	74 34                	je     5cf414
  5cf3e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf3e4:	8b 80 00 11 00 00    	mov    eax,DWORD PTR [rax+0x1100]
  5cf3ea:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  5cf3ee:	48 81 c2 ac 00 00 00 	add    rdx,0xac
  5cf3f5:	89 c1                	mov    ecx,eax
  5cf3f7:	48 8d 35 62 86 db 00 	lea    rsi,[rip+0xdb8662]        # 1387a60
  5cf3fe:	bf 03 00 00 00       	mov    edi,0x3
  5cf403:	b8 00 00 00 00       	mov    eax,0x0
  5cf408:	e8 8f 0e 99 00       	call   f6029c
  5cf40d:	b8 00 00 00 00       	mov    eax,0x0
  5cf412:	eb 19                	jmp    5cf42d
  5cf414:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5cf418:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  5cf41e:	85 c0                	test   eax,eax
  5cf420:	0f 95 c0             	setne  al
  5cf423:	0f b6 c0             	movzx  eax,al
  5cf426:	eb 05                	jmp    5cf42d
  5cf428:	b8 01 00 00 00       	mov    eax,0x1
  5cf42d:	48 83 c4 18          	add    rsp,0x18
  5cf431:	5b                   	pop    rbx
  5cf432:	c9                   	leave
  5cf433:	c3                   	ret
