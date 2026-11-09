  61c25e:	55                   	push   rbp
  61c25f:	48 89 e5             	mov    rbp,rsp
  61c262:	53                   	push   rbx
  61c263:	48 83 ec 58          	sub    rsp,0x58
  61c267:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  61c26b:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  61c26f:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  61c273:	48 89 4d a0          	mov    QWORD PTR [rbp-0x60],rcx
  61c277:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  61c27c:	75 4d                	jne    61c2cb
  61c27e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c282:	48 89 c7             	mov    rdi,rax
  61c285:	e8 b8 e2 ff ff       	call   61a542
  61c28a:	48 3b 45 a8          	cmp    rax,QWORD PTR [rbp-0x58]
  61c28e:	74 3b                	je     61c2cb
  61c290:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  61c294:	48 89 c7             	mov    rdi,rax
  61c297:	e8 4a e3 ff ff       	call   61a5e6
  61c29c:	48 89 c3             	mov    rbx,rax
  61c29f:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  61c2a3:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  61c2a7:	48 89 d6             	mov    rsi,rdx
  61c2aa:	48 89 c7             	mov    rdi,rax
  61c2ad:	e8 88 ff ff ff       	call   61c23a
  61c2b2:	48 89 c1             	mov    rcx,rax
  61c2b5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c2b9:	48 89 da             	mov    rdx,rbx
  61c2bc:	48 89 ce             	mov    rsi,rcx
  61c2bf:	48 89 c7             	mov    rdi,rax
  61c2c2:	e8 e1 10 e4 ff       	call   45d3a8
  61c2c7:	84 c0                	test   al,al
  61c2c9:	74 07                	je     61c2d2
  61c2cb:	b8 01 00 00 00       	mov    eax,0x1
  61c2d0:	eb 05                	jmp    61c2d7
  61c2d2:	b8 00 00 00 00       	mov    eax,0x0
  61c2d7:	88 45 e7             	mov    BYTE PTR [rbp-0x19],al
  61c2da:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  61c2de:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c2e2:	48 89 d6             	mov    rsi,rdx
  61c2e5:	48 89 c7             	mov    rdi,rax
  61c2e8:	e8 5f 0d 00 00       	call   61d04c
  61c2ed:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  61c2f1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c2f5:	48 8d 48 08          	lea    rcx,[rax+0x8]
  61c2f9:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  61c2fd:	0f b6 45 e7          	movzx  eax,BYTE PTR [rbp-0x19]
  61c301:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  61c305:	48 89 de             	mov    rsi,rbx
  61c308:	89 c7                	mov    edi,eax
  61c30a:	e8 49 fd e2 ff       	call   44c058
  61c30f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c313:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  61c317:	48 8d 50 01          	lea    rdx,[rax+0x1]
  61c31b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  61c31f:	48 89 50 28          	mov    QWORD PTR [rax+0x28],rdx
  61c323:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  61c327:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  61c32b:	48 89 d6             	mov    rsi,rdx
  61c32e:	48 89 c7             	mov    rdi,rax
  61c331:	e8 dc e2 ff ff       	call   61a612
  61c336:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  61c33a:	48 83 c4 58          	add    rsp,0x58
  61c33e:	5b                   	pop    rbx
  61c33f:	c9                   	leave
  61c340:	c3                   	ret
