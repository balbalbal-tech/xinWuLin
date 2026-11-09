  64b370:	55                   	push   rbp
  64b371:	48 89 e5             	mov    rbp,rsp
  64b374:	53                   	push   rbx
  64b375:	48 83 ec 38          	sub    rsp,0x38
  64b379:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  64b37d:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  64b381:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  64b384:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64b388:	48 89 c7             	mov    rdi,rax
  64b38b:	e8 c2 80 e9 ff       	call   4e3452
  64b390:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  64b394:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  64b399:	74 79                	je     64b414
  64b39b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  64b39f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  64b3a5:	85 c0                	test   eax,eax
  64b3a7:	78 6e                	js     64b417
  64b3a9:	48 8b 05 18 31 84 01 	mov    rax,QWORD PTR [rip+0x1843118]        # 1e8e4c8
  64b3b0:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64b3b7:	48 85 c0             	test   rax,rax
  64b3ba:	74 5e                	je     64b41a
  64b3bc:	c6 45 e0 76          	mov    BYTE PTR [rbp-0x20],0x76
  64b3c0:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64b3c3:	66 89 45 e1          	mov    WORD PTR [rbp-0x1f],ax
  64b3c7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  64b3cb:	48 89 c7             	mov    rdi,rax
  64b3ce:	e8 f7 ea e6 ff       	call   4b9eca
  64b3d3:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  64b3d6:	89 c6                	mov    esi,eax
  64b3d8:	48 8b 05 21 2c 84 01 	mov    rax,QWORD PTR [rip+0x1842c21]        # 1e8e000
  64b3df:	48 89 c7             	mov    rdi,rax
  64b3e2:	e8 6d a7 04 00       	call   695b54
  64b3e7:	88 45 e3             	mov    BYTE PTR [rbp-0x1d],al
  64b3ea:	48 8b 05 d7 30 84 01 	mov    rax,QWORD PTR [rip+0x18430d7]        # 1e8e4c8
  64b3f1:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64b3f8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64b3fc:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  64b402:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  64b406:	ba 04 00 00 00       	mov    edx,0x4
  64b40b:	48 89 de             	mov    rsi,rbx
  64b40e:	89 cf                	mov    edi,ecx
  64b410:	ff d0                	call   rax
  64b412:	eb 07                	jmp    64b41b
  64b414:	90                   	nop
  64b415:	eb 04                	jmp    64b41b
  64b417:	90                   	nop
  64b418:	eb 01                	jmp    64b41b
  64b41a:	90                   	nop
  64b41b:	48 83 c4 38          	add    rsp,0x38
  64b41f:	5b                   	pop    rbx
  64b420:	c9                   	leave
  64b421:	c3                   	ret
