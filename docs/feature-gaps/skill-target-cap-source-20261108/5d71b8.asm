Static verified ELF disassembly; nearest-symbol annotations removed.

  5d71b8:	55                   	push   rbp
  5d71b9:	48 89 e5             	mov    rbp,rsp
  5d71bc:	48 83 ec 20          	sub    rsp,0x20
  5d71c0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d71c4:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d71c7:	89 d0                	mov    eax,edx
  5d71c9:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  5d71cc:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5d71cf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d71d3:	89 d6                	mov    esi,edx
  5d71d5:	48 89 c7             	mov    rdi,rax
  5d71d8:	e8 99 02 00 00       	call   5d7476
  5d71dd:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5d71e0:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  5d71e4:	7f 07                	jg     5d71ed
  5d71e6:	b8 ff ff ff ff       	mov    eax,0xffffffff
  5d71eb:	eb 60                	jmp    5d724d
  5d71ed:	80 7d e0 00          	cmp    BYTE PTR [rbp-0x20],0x0
  5d71f1:	74 2e                	je     5d7221
  5d71f3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d71f7:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  5d71fe:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5d7201:	48 63 d0             	movsxd rdx,eax
  5d7204:	48 89 d0             	mov    rax,rdx
  5d7207:	48 c1 e0 03          	shl    rax,0x3
  5d720b:	48 01 d0             	add    rax,rdx
  5d720e:	48 01 c0             	add    rax,rax
  5d7211:	48 01 d0             	add    rax,rdx
  5d7214:	48 c1 e0 02          	shl    rax,0x2
  5d7218:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5d721c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  5d721f:	eb 2c                	jmp    5d724d
  5d7221:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d7225:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  5d722c:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5d722f:	48 63 d0             	movsxd rdx,eax
  5d7232:	48 89 d0             	mov    rax,rdx
  5d7235:	48 c1 e0 03          	shl    rax,0x3
  5d7239:	48 01 d0             	add    rax,rdx
  5d723c:	48 01 c0             	add    rax,rax
  5d723f:	48 01 d0             	add    rax,rdx
  5d7242:	48 c1 e0 02          	shl    rax,0x2
  5d7246:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5d724a:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  5d724d:	c9                   	leave
  5d724e:	c3                   	ret
