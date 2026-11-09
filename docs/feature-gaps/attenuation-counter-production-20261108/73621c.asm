  73621c:	55                   	push   rbp
  73621d:	48 89 e5             	mov    rbp,rsp
  736220:	53                   	push   rbx
  736221:	48 83 ec 58          	sub    rsp,0x58
  736225:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  736229:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  73622d:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  736231:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  736235:	48 89 d6             	mov    rsi,rdx
  736238:	48 89 c7             	mov    rdi,rax
  73623b:	e8 ee 0e 00 00       	call   73712e
  736240:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  736244:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  736248:	48 89 c7             	mov    rdi,rax
  73624b:	e8 9a 0e ee ff       	call   6170ea
  736250:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  736254:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  736258:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  73625c:	48 89 d6             	mov    rsi,rdx
  73625f:	48 89 c7             	mov    rdi,rax
  736262:	e8 1d 0f 00 00       	call   737184
  736267:	84 c0                	test   al,al
  736269:	75 38                	jne    7362a3
  73626b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  73626f:	48 89 c7             	mov    rdi,rax
  736272:	e8 f7 0e 00 00       	call   73716e
  736277:	48 89 c3             	mov    rbx,rax
  73627a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  73627e:	48 89 c7             	mov    rdi,rax
  736281:	e8 ce 0e 00 00       	call   737154
  736286:	88 45 cf             	mov    BYTE PTR [rbp-0x31],al
  736289:	48 8b 4d a0          	mov    rcx,QWORD PTR [rbp-0x60]
  73628d:	48 8d 45 cf          	lea    rax,[rbp-0x31]
  736291:	48 89 da             	mov    rdx,rbx
  736294:	48 89 ce             	mov    rsi,rcx
  736297:	48 89 c7             	mov    rdi,rax
  73629a:	e8 01 e8 d2 ff       	call   464aa0
  73629f:	84 c0                	test   al,al
  7362a1:	74 07                	je     7362aa
  7362a3:	b8 01 00 00 00       	mov    eax,0x1
  7362a8:	eb 05                	jmp    7362af
  7362aa:	b8 00 00 00 00       	mov    eax,0x0
  7362af:	84 c0                	test   al,al
  7362b1:	74 3e                	je     7362f1
  7362b3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  7362b7:	48 89 c7             	mov    rdi,rax
  7362ba:	e8 0d fa ff ff       	call   735ccc
  7362bf:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  7362c3:	48 8b 4d a0          	mov    rcx,QWORD PTR [rbp-0x60]
  7362c7:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  7362cb:	48 89 ce             	mov    rsi,rcx
  7362ce:	48 89 c7             	mov    rdi,rax
  7362d1:	e8 d0 0e 00 00       	call   7371a6
  7362d6:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  7362da:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  7362de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  7362e2:	48 89 ce             	mov    rsi,rcx
  7362e5:	48 89 c7             	mov    rdi,rax
  7362e8:	e8 e7 0e 00 00       	call   7371d4
  7362ed:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  7362f1:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  7362f5:	48 89 c7             	mov    rdi,rax
  7362f8:	e8 71 0e 00 00       	call   73716e
  7362fd:	48 83 c0 04          	add    rax,0x4
  736301:	48 83 c4 58          	add    rsp,0x58
  736305:	5b                   	pop    rbx
  736306:	c9                   	leave
  736307:	c3                   	ret
