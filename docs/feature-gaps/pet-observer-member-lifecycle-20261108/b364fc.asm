  b364fc:	55                   	push   rbp
  b364fd:	48 89 e5             	mov    rbp,rsp
  b36500:	53                   	push   rbx
  b36501:	48 83 ec 38          	sub    rsp,0x38
  b36505:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  b36509:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  b3650c:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  b3650f:	48 8b 05 b2 7f 35 01 	mov    rax,QWORD PTR [rip+0x1357fb2]        # 1e8e4c8
  b36516:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  b3651d:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  b36520:	89 d6                	mov    esi,edx
  b36522:	48 89 c7             	mov    rdi,rax
  b36525:	e8 04 4f 98 ff       	call   4bb42e
  b3652a:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  b3652e:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  b36533:	75 0a                	jne    b3653f
  b36535:	b8 00 00 00 00       	mov    eax,0x0
  b3653a:	e9 cf 00 00 00       	jmp    b3660e
  b3653f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  b36543:	48 8d 55 c4          	lea    rdx,[rbp-0x3c]
  b36547:	48 89 d6             	mov    rsi,rdx
  b3654a:	48 89 c7             	mov    rdi,rax
  b3654d:	e8 02 61 00 00       	call   b3c654
  b36552:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  b36556:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b3655a:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  b3655d:	83 f8 03             	cmp    eax,0x3
  b36560:	7e 0a                	jle    b3656c
  b36562:	b8 00 00 00 00       	mov    eax,0x0
  b36567:	e9 a2 00 00 00       	jmp    b3660e
  b3656c:	c7 45 e8 ff ff ff ff 	mov    DWORD PTR [rbp-0x18],0xffffffff
  b36573:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  b3657a:	eb 3a                	jmp    b365b6
  b3657c:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  b36580:	79 17                	jns    b36599
  b36582:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  b36585:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b36589:	48 63 d2             	movsxd rdx,edx
  b3658c:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  b3658f:	85 c0                	test   eax,eax
  b36591:	7f 06                	jg     b36599
  b36593:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b36596:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  b36599:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  b3659c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b365a0:	48 63 d2             	movsxd rdx,edx
  b365a3:	8b 04 d0             	mov    eax,DWORD PTR [rax+rdx*8]
  b365a6:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  b365a9:	75 07                	jne    b365b2
  b365ab:	b8 00 00 00 00       	mov    eax,0x0
  b365b0:	eb 5c                	jmp    b3660e
  b365b2:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  b365b6:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  b365ba:	0f 9e c0             	setle  al
  b365bd:	84 c0                	test   al,al
  b365bf:	75 bb                	jne    b3657c
  b365c1:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  b365c5:	78 42                	js     b36609
  b365c7:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  b365ca:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b365ce:	48 63 d2             	movsxd rdx,edx
  b365d1:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  b365d4:	89 0c d0             	mov    DWORD PTR [rax+rdx*8],ecx
  b365d7:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  b365da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b365de:	48 89 c7             	mov    rdi,rax
  b365e1:	e8 e4 38 98 ff       	call   4b9eca
  b365e6:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  b365ea:	48 63 cb             	movsxd rcx,ebx
  b365ed:	89 44 ca 04          	mov    DWORD PTR [rdx+rcx*8+0x4],eax
  b365f1:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b365f5:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  b365f8:	8d 50 01             	lea    edx,[rax+0x1]
  b365fb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  b365ff:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  b36602:	b8 01 00 00 00       	mov    eax,0x1
  b36607:	eb 05                	jmp    b3660e
  b36609:	b8 00 00 00 00       	mov    eax,0x0
  b3660e:	48 83 c4 38          	add    rsp,0x38
  b36612:	5b                   	pop    rbx
  b36613:	c9                   	leave
  b36614:	c3                   	ret
