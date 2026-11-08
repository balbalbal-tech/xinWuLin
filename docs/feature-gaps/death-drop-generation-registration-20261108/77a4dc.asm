  77a4dc:	55                   	push   rbp
  77a4dd:	48 89 e5             	mov    rbp,rsp
  77a4e0:	53                   	push   rbx
  77a4e1:	48 83 ec 48          	sub    rsp,0x48
  77a4e5:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  77a4e9:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  77a4ec:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  77a4ef:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  77a4f2:	4c 89 45 c0          	mov    QWORD PTR [rbp-0x40],r8
  77a4f6:	44 89 4d bc          	mov    DWORD PTR [rbp-0x44],r9d
  77a4fa:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  77a4fe:	8b 5d bc             	mov    ebx,DWORD PTR [rbp-0x44]
  77a501:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a505:	b9 00 00 00 00       	mov    ecx,0x0
  77a50a:	89 de                	mov    esi,ebx
  77a50c:	48 89 c7             	mov    rdi,rax
  77a50f:	e8 e8 fc ff ff       	call   77a1fc
  77a514:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  77a517:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  77a51b:	7e 7d                	jle    77a59a
  77a51d:	8b 7d cc             	mov    edi,DWORD PTR [rbp-0x34]
  77a520:	8b 75 d0             	mov    esi,DWORD PTR [rbp-0x30]
  77a523:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  77a526:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77a529:	8b 5d bc             	mov    ebx,DWORD PTR [rbp-0x44]
  77a52c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a530:	41 89 f9             	mov    r9d,edi
  77a533:	41 89 f0             	mov    r8d,esi
  77a536:	89 de                	mov    esi,ebx
  77a538:	48 89 c7             	mov    rdi,rax
  77a53b:	e8 fe 04 00 00       	call   77aa3e
  77a540:	85 c0                	test   eax,eax
  77a542:	0f 94 c0             	sete   al
  77a545:	84 c0                	test   al,al
  77a547:	74 18                	je     77a561
  77a549:	8b 4d e8             	mov    ecx,DWORD PTR [rbp-0x18]
  77a54c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a550:	ba 00 00 00 00       	mov    edx,0x0
  77a555:	89 ce                	mov    esi,ecx
  77a557:	48 89 c7             	mov    rdi,rax
  77a55a:	e8 b9 f8 ff ff       	call   779e18
  77a55f:	eb 3a                	jmp    77a59b
  77a561:	48 8d 3d 30 30 c7 00 	lea    rdi,[rip+0xc73030]        # 13ed598
  77a568:	e8 9e c2 7d 00       	call   f5680b
  77a56d:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  77a570:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  77a573:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  77a576:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  77a579:	41 89 c8             	mov    r8d,ecx
  77a57c:	89 d1                	mov    ecx,edx
  77a57e:	48 8d 15 32 30 c7 00 	lea    rdx,[rip+0xc73032]        # 13ed5b7
  77a585:	48 8d 35 2e 30 c7 00 	lea    rsi,[rip+0xc7302e]        # 13ed5ba
  77a58c:	89 c7                	mov    edi,eax
  77a58e:	b8 00 00 00 00       	mov    eax,0x0
  77a593:	e8 7d 36 07 00       	call   7edc15
  77a598:	eb 01                	jmp    77a59b
  77a59a:	90                   	nop
  77a59b:	48 83 c4 48          	add    rsp,0x48
  77a59f:	5b                   	pop    rbx
  77a5a0:	c9                   	leave
  77a5a1:	c3                   	ret
