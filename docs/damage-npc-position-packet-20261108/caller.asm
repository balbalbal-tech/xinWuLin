  64a280:	c6 45 c0 25          	mov    BYTE PTR [rbp-0x40],0x25
  64a284:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64a288:	48 89 c7             	mov    rdi,rax
  64a28b:	e8 3a fc e6 ff       	call   4b9eca
  64a290:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  64a293:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  64a297:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  64a29b:	48 8d 58 05          	lea    rbx,[rax+0x5]
  64a29f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  64a2a3:	48 89 d1             	mov    rcx,rdx
  64a2a6:	48 89 da             	mov    rdx,rbx
  64a2a9:	48 89 c6             	mov    rsi,rax
  64a2ac:	48 8b 05 35 27 84 01 	mov    rax,QWORD PTR [rip+0x1842735]        # 1e8c9e8
  64a2b3:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  64a2ba:	e8 41 63 ff ff       	call   640600
  64a2bf:	8b 45 c5             	mov    eax,DWORD PTR [rbp-0x3b]
  64a2c2:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  64a2c5:	c1 e2 18             	shl    edx,0x18
  64a2c8:	01 d0                	add    eax,edx
  64a2ca:	89 45 c5             	mov    DWORD PTR [rbp-0x3b],eax
  64a2cd:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  64a2d0:	25 00 ff ff 00       	and    eax,0xffff00
  64a2d5:	c1 f8 08             	sar    eax,0x8
  64a2d8:	89 45 c9             	mov    DWORD PTR [rbp-0x37],eax
