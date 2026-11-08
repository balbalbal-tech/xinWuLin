Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  6d85f4:	55                   	push   rbp
  6d85f5:	48 89 e5             	mov    rbp,rsp
  6d85f8:	53                   	push   rbx
  6d85f9:	48 83 ec 38          	sub    rsp,0x38
  6d85fd:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6d8601:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6d8604:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6d8607:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  6d860a:	44 89 45 c8          	mov    DWORD PTR [rbp-0x38],r8d
  6d860e:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  6d8615:	00 
  6d8616:	bf 28 00 00 00       	mov    edi,0x28
  6d861b:	e8 e0 c9 c7 00       	call   1355000
  6d8620:	48 89 c3             	mov    rbx,rax
  6d8623:	48 89 d8             	mov    rax,rbx
  6d8626:	48 89 c7             	mov    rdi,rax
  6d8629:	e8 9a ff ff ff       	call   6d85c8
  6d862e:	48 89 5d e8          	mov    QWORD PTR [rbp-0x18],rbx
  6d8632:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6d8637:	75 07                	jne    6d8640
  6d8639:	b8 00 00 00 00       	mov    eax,0x0
  6d863e:	eb 40                	jmp    6d8680
  6d8640:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d8644:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6d8647:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  6d864a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d864e:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6d8651:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6d8654:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d8658:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6d865b:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  6d865e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d8662:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  6d8665:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  6d8668:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6d866c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d8670:	48 89 d6             	mov    rsi,rdx
  6d8673:	48 89 c7             	mov    rdi,rax
  6d8676:	e8 95 c1 df ff       	call   4d4810
  6d867b:	b8 01 00 00 00       	mov    eax,0x1
  6d8680:	48 83 c4 38          	add    rsp,0x38
  6d8684:	5b                   	pop    rbx
  6d8685:	c9                   	leave
  6d8686:	c3                   	ret
