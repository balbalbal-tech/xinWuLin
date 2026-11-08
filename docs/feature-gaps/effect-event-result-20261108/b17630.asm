Static verified ELF disassembly; nearest-symbol annotations removed.

  b17630:	55                   	push   rbp
  b17631:	48 89 e5             	mov    rbp,rsp
  b17634:	53                   	push   rbx
  b17635:	48 83 ec 58          	sub    rsp,0x58
  b17639:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  b1763d:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  b17641:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  b17645:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  b17648:	44 89 45 c0          	mov    DWORD PTR [rbp-0x40],r8d
  b1764c:	44 89 4d bc          	mov    DWORD PTR [rbp-0x44],r9d
  b17650:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  b17655:	75 0a                	jne    b17661
  b17657:	b8 00 00 00 00       	mov    eax,0x0
  b1765c:	e9 e0 00 00 00       	jmp    b17741
  b17661:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17665:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b17668:	48 83 c0 20          	add    rax,0x20
  b1766c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b1766f:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  b17672:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  b17676:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  b1767a:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b1767e:	44 8b 45 10          	mov    r8d,DWORD PTR [rbp+0x10]
  b17682:	48 89 df             	mov    rdi,rbx
  b17685:	ff d0                	call   rax
  b17687:	85 c0                	test   eax,eax
  b17689:	0f 94 c0             	sete   al
  b1768c:	84 c0                	test   al,al
  b1768e:	74 0a                	je     b1769a
  b17690:	b8 02 00 00 00       	mov    eax,0x2
  b17695:	e9 a7 00 00 00       	jmp    b17741
  b1769a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1769e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b176a1:	48 83 c0 28          	add    rax,0x28
  b176a5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  b176a8:	44 8b 4d bc          	mov    r9d,DWORD PTR [rbp-0x44]
  b176ac:	44 8b 45 c0          	mov    r8d,DWORD PTR [rbp-0x40]
  b176b0:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  b176b3:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  b176b7:	48 8b 75 d0          	mov    rsi,QWORD PTR [rbp-0x30]
  b176bb:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  b176bf:	8b 7d 10             	mov    edi,DWORD PTR [rbp+0x10]
  b176c2:	89 3c 24             	mov    DWORD PTR [rsp],edi
  b176c5:	48 89 df             	mov    rdi,rbx
  b176c8:	ff d0                	call   rax
  b176ca:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  b176cd:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b176d0:	83 e0 01             	and    eax,0x1
  b176d3:	84 c0                	test   al,al
  b176d5:	74 67                	je     b1773e
  b176d7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b176db:	0f b6 40 0e          	movzx  eax,BYTE PTR [rax+0xe]
  b176df:	84 c0                	test   al,al
  b176e1:	74 22                	je     b17705
  b176e3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b176e7:	0f b6 40 0e          	movzx  eax,BYTE PTR [rax+0xe]
  b176eb:	8d 50 ff             	lea    edx,[rax-0x1]
  b176ee:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b176f2:	88 50 0e             	mov    BYTE PTR [rax+0xe],dl
  b176f5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b176f9:	0f b6 40 0e          	movzx  eax,BYTE PTR [rax+0xe]
  b176fd:	84 c0                	test   al,al
  b176ff:	75 04                	jne    b17705
  b17701:	83 4d ec 04          	or     DWORD PTR [rbp-0x14],0x4
  b17705:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17709:	0f b6 40 0f          	movzx  eax,BYTE PTR [rax+0xf]
  b1770d:	84 c0                	test   al,al
  b1770f:	74 04                	je     b17715
  b17711:	83 4d ec 08          	or     DWORD PTR [rbp-0x14],0x8
  b17715:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17719:	0f b7 40 10          	movzx  eax,WORD PTR [rax+0x10]
  b1771d:	66 85 c0             	test   ax,ax
  b17720:	7e 1c                	jle    b1773e
  b17722:	48 8b 05 9f 6d 37 01 	mov    rax,QWORD PTR [rip+0x1376d9f]        # 1e8e4c8
  b17729:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  b1772c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b17730:	0f b7 40 10          	movzx  eax,WORD PTR [rax+0x10]
  b17734:	98                   	cwde
  b17735:	01 c2                	add    edx,eax
  b17737:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  b1773b:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  b1773e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  b17741:	48 83 c4 58          	add    rsp,0x58
  b17745:	5b                   	pop    rbx
  b17746:	c9                   	leave
  b17747:	c3                   	ret
