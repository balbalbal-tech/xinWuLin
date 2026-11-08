  61664e:	55                   	push   rbp
  61664f:	48 89 e5             	mov    rbp,rsp
  616652:	48 83 ec 30          	sub    rsp,0x30
  616656:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  61665a:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  61665d:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  616661:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  616666:	75 07                	jne    61666f
  616668:	b8 00 00 00 00       	mov    eax,0x0
  61666d:	eb 69                	jmp    6166d8
  61666f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  616673:	c6 00 00             	mov    BYTE PTR [rax],0x0
  616676:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  616679:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61667d:	89 d6                	mov    esi,edx
  61667f:	48 89 c7             	mov    rdi,rax
  616682:	e8 ef 0d fc ff       	call   5d7476
  616687:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  61668a:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  61668e:	79 07                	jns    616697
  616690:	b8 00 00 00 00       	mov    eax,0x0
  616695:	eb 41                	jmp    6166d8
  616697:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  61669b:	48 8b 88 c8 00 00 00 	mov    rcx,QWORD PTR [rax+0xc8]
  6166a2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6166a5:	48 63 d0             	movsxd rdx,eax
  6166a8:	48 89 d0             	mov    rax,rdx
  6166ab:	48 c1 e0 03          	shl    rax,0x3
  6166af:	48 01 d0             	add    rax,rdx
  6166b2:	48 01 c0             	add    rax,rax
  6166b5:	48 01 d0             	add    rax,rdx
  6166b8:	48 c1 e0 02          	shl    rax,0x2
  6166bc:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6166c0:	48 8d 50 04          	lea    rdx,[rax+0x4]
  6166c4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6166c8:	48 89 d6             	mov    rsi,rdx
  6166cb:	48 89 c7             	mov    rdi,rax
  6166ce:	e8 15 4d e3 ff       	call   44b3e8
  6166d3:	b8 01 00 00 00       	mov    eax,0x1
  6166d8:	c9                   	leave
  6166d9:	c3                   	ret
