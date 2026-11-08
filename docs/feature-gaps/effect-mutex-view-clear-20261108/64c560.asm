  64c560:	55                   	push   rbp
  64c561:	48 89 e5             	mov    rbp,rsp
  64c564:	53                   	push   rbx
  64c565:	48 83 ec 38          	sub    rsp,0x38
  64c569:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  64c56d:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  64c571:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  64c574:	89 4d c8             	mov    DWORD PTR [rbp-0x38],ecx
  64c577:	44 89 c2             	mov    edx,r8d
  64c57a:	44 89 c8             	mov    eax,r9d
  64c57d:	66 89 55 c4          	mov    WORD PTR [rbp-0x3c],dx
  64c581:	66 89 45 c0          	mov    WORD PTR [rbp-0x40],ax
  64c585:	83 7d c8 00          	cmp    DWORD PTR [rbp-0x38],0x0
  64c589:	74 5e                	je     64c5e9
  64c58b:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  64c58e:	89 c2                	mov    edx,eax
  64c590:	c1 e2 0f             	shl    edx,0xf
  64c593:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64c596:	8d 04 02             	lea    eax,[rdx+rax*1]
  64c599:	66 89 45 ee          	mov    WORD PTR [rbp-0x12],ax
  64c59d:	c6 45 e0 81          	mov    BYTE PTR [rbp-0x20],0x81
  64c5a1:	0f b7 45 ee          	movzx  eax,WORD PTR [rbp-0x12]
  64c5a5:	66 89 45 e1          	mov    WORD PTR [rbp-0x1f],ax
  64c5a9:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  64c5ac:	89 45 e3             	mov    DWORD PTR [rbp-0x1d],eax
  64c5af:	0f b7 45 c4          	movzx  eax,WORD PTR [rbp-0x3c]
  64c5b3:	66 89 45 e7          	mov    WORD PTR [rbp-0x19],ax
  64c5b7:	0f b7 45 c0          	movzx  eax,WORD PTR [rbp-0x40]
  64c5bb:	66 89 45 e9          	mov    WORD PTR [rbp-0x17],ax
  64c5bf:	48 8b 05 02 1f 84 01 	mov    rax,QWORD PTR [rip+0x1841f02]        # 1e8e4c8
  64c5c6:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64c5cd:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64c5d1:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  64c5d7:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  64c5db:	ba 0b 00 00 00       	mov    edx,0xb
  64c5e0:	48 89 de             	mov    rsi,rbx
  64c5e3:	89 cf                	mov    edi,ecx
  64c5e5:	ff d0                	call   rax
  64c5e7:	eb 21                	jmp    64c60a
  64c5e9:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  64c5ec:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  64c5f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  64c5f4:	41 b8 00 00 00 00    	mov    r8d,0x0
  64c5fa:	b9 00 00 00 00       	mov    ecx,0x0
  64c5ff:	48 89 de             	mov    rsi,rbx
  64c602:	48 89 c7             	mov    rdi,rax
  64c605:	e8 e8 fe ff ff       	call   64c4f2
  64c60a:	48 83 c4 38          	add    rsp,0x38
  64c60e:	5b                   	pop    rbx
  64c60f:	c9                   	leave
  64c610:	c3                   	ret
