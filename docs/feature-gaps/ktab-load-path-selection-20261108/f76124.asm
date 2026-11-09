  f76124:	55                   	push   rbp
  f76125:	48 89 e5             	mov    rbp,rsp
  f76128:	48 83 ec 30          	sub    rsp,0x30
  f7612c:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f76130:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  f76134:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f7613b:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  f76140:	75 08                	jne    f7614a
  f76142:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f76145:	e9 ba 00 00 00       	jmp    f76204
  f7614a:	48 8b 05 4f 68 f1 00 	mov    rax,QWORD PTR [rip+0xf1684f]        # 1e8c9a0
  f76151:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f76154:	83 f0 01             	xor    eax,0x1
  f76157:	84 c0                	test   al,al
  f76159:	74 05                	je     f76160
  f7615b:	e8 ea fc ff ff       	call   f75e4a
  f76160:	48 8b 05 d1 7c f1 00 	mov    rax,QWORD PTR [rip+0xf17cd1]        # 1e8de38
  f76167:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f7616a:	83 f0 01             	xor    eax,0x1
  f7616d:	84 c0                	test   al,al
  f7616f:	74 08                	je     f76179
  f76171:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f76174:	e9 8b 00 00 00       	jmp    f76204
  f76179:	48 8b 05 20 6a f1 00 	mov    rax,QWORD PTR [rip+0xf16a20]        # 1e8cba0
  f76180:	48 89 c7             	mov    rdi,rax
  f76183:	e8 b6 a2 b0 ff       	call   a8043e
  f76188:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f7618c:	eb 49                	jmp    f761d7
  f7618e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f76192:	48 89 c7             	mov    rdi,rax
  f76195:	e8 50 a3 b0 ff       	call   a804ea
  f7619a:	48 89 c7             	mov    rdi,rax
  f7619d:	e8 56 5f 4d ff       	call   44c0f8
  f761a2:	48 89 c2             	mov    rdx,rax
  f761a5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  f761a9:	48 89 d6             	mov    rsi,rdx
  f761ac:	48 89 c7             	mov    rdi,rax
  f761af:	e8 64 5a 4d ff       	call   44bc18
  f761b4:	85 c0                	test   eax,eax
  f761b6:	0f 94 c0             	sete   al
  f761b9:	84 c0                	test   al,al
  f761bb:	74 09                	je     f761c6
  f761bd:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  f761c4:	eb 3b                	jmp    f76201
  f761c6:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f761ca:	be 00 00 00 00       	mov    esi,0x0
  f761cf:	48 89 c7             	mov    rdi,rax
  f761d2:	e8 fb 89 00 00       	call   f7ebd2
  f761d7:	48 8b 05 c2 69 f1 00 	mov    rax,QWORD PTR [rip+0xf169c2]        # 1e8cba0
  f761de:	48 89 c7             	mov    rdi,rax
  f761e1:	e8 7e a2 b0 ff       	call   a80464
  f761e6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f761ea:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  f761ee:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f761f2:	48 89 d6             	mov    rsi,rdx
  f761f5:	48 89 c7             	mov    rdi,rax
  f761f8:	e8 90 a2 b0 ff       	call   a8048d
  f761fd:	84 c0                	test   al,al
  f761ff:	75 8d                	jne    f7618e
  f76201:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f76204:	c9                   	leave
  f76205:	c3                   	ret
