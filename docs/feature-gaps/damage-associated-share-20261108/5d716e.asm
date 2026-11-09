  5d716e:	55                   	push   rbp
  5d716f:	48 89 e5             	mov    rbp,rsp
  5d7172:	48 83 ec 10          	sub    rsp,0x10
  5d7176:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5d717a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5d717d:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  5d7180:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d7184:	89 d6                	mov    esi,edx
  5d7186:	48 89 c7             	mov    rdi,rax
  5d7189:	e8 4c 55 f5 ff       	call   52c6da
  5d718e:	85 c0                	test   eax,eax
  5d7190:	0f 95 c0             	setne  al
  5d7193:	84 c0                	test   al,al
  5d7195:	74 19                	je     5d71b0
  5d7197:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5d719b:	48 8d 55 f4          	lea    rdx,[rbp-0xc]
  5d719f:	48 89 d6             	mov    rsi,rdx
  5d71a2:	48 89 c7             	mov    rdi,rax
  5d71a5:	e8 88 59 f5 ff       	call   52cb32
  5d71aa:	0f b6 40 20          	movzx  eax,BYTE PTR [rax+0x20]
  5d71ae:	eb 05                	jmp    5d71b5
  5d71b0:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5d71b5:	c9                   	leave
  5d71b6:	c3                   	ret
