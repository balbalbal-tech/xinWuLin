  ccc202:	55                   	push   rbp
  ccc203:	48 89 e5             	mov    rbp,rsp
  ccc206:	48 83 ec 30          	sub    rsp,0x30
  ccc20a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  ccc20e:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  ccc211:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  ccc215:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  ccc21c:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
  ccc223:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  ccc226:	83 f8 01             	cmp    eax,0x1
  ccc229:	74 2b                	je     ccc256
  ccc22b:	83 f8 02             	cmp    eax,0x2
  ccc22e:	74 3d                	je     ccc26d
  ccc230:	85 c0                	test   eax,eax
  ccc232:	75 58                	jne    ccc28c
  ccc234:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccc238:	48 89 c6             	mov    rsi,rax
  ccc23b:	48 8b 05 a6 07 1c 01 	mov    rax,QWORD PTR [rip+0x11c07a6]        # 1e8c9e8
  ccc242:	48 8d 78 38          	lea    rdi,[rax+0x38]
  ccc246:	e8 89 30 a4 ff       	call   70f2d4
  ccc24b:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  ccc24e:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  ccc252:	7e 39                	jle    ccc28d
  ccc254:	eb 2d                	jmp    ccc283
  ccc256:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccc25a:	48 89 c7             	mov    rdi,rax
  ccc25d:	e8 5a f1 9d ff       	call   6ab3bc
  ccc262:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  ccc265:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  ccc269:	7e 22                	jle    ccc28d
  ccc26b:	eb 16                	jmp    ccc283
  ccc26d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  ccc271:	48 89 c7             	mov    rdi,rax
  ccc274:	e8 7d f2 9d ff       	call   6ab4f6
  ccc279:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  ccc27c:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  ccc280:	78 0b                	js     ccc28d
  ccc282:	90                   	nop
  ccc283:	c7 45 f8 01 00 00 00 	mov    DWORD PTR [rbp-0x8],0x1
  ccc28a:	eb 01                	jmp    ccc28d
  ccc28c:	90                   	nop
  ccc28d:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  ccc291:	75 07                	jne    ccc29a
  ccc293:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
  ccc29a:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  ccc29d:	c9                   	leave
  ccc29e:	c3                   	ret
