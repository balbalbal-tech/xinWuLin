  b2f974:	55                   	push   rbp
  b2f975:	48 89 e5             	mov    rbp,rsp
  b2f978:	48 83 ec 20          	sub    rsp,0x20
  b2f97c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  b2f980:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  b2f983:	89 d0                	mov    eax,edx
  b2f985:	88 45 e0             	mov    BYTE PTR [rbp-0x20],al
  b2f988:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  b2f98d:	75 0a                	jne    b2f999
  b2f98f:	b8 00 00 00 00       	mov    eax,0x0
  b2f994:	e9 eb 00 00 00       	jmp    b2fa84
  b2f999:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b2f99c:	89 c7                	mov    edi,eax
  b2f99e:	e8 09 fd ff ff       	call   b2f6ac
  b2f9a3:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  b2f9a7:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  b2f9ac:	75 0a                	jne    b2f9b8
  b2f9ae:	b8 00 00 00 00       	mov    eax,0x0
  b2f9b3:	e9 cc 00 00 00       	jmp    b2fa84
  b2f9b8:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b2f9bc:	48 89 c7             	mov    rdi,rax
  b2f9bf:	e8 f8 4e 9a ff       	call   4d48bc
  b2f9c4:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  b2f9c7:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  b2f9ce:	00
  b2f9cf:	0f b6 4d e0          	movzx  ecx,BYTE PTR [rbp-0x20]
  b2f9d3:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  b2f9d6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2f9da:	48 89 c6             	mov    rsi,rax
  b2f9dd:	48 8b 05 44 b3 35 01 	mov    rax,QWORD PTR [rip+0x135b344]        # 1e8ad28
  b2f9e4:	48 89 c7             	mov    rdi,rax
  b2f9e7:	e8 cc e7 00 00       	call   b3e1b8
  b2f9ec:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  b2f9ef:	89 c7                	mov    edi,eax
  b2f9f1:	e8 b6 fc ff ff       	call   b2f6ac
  b2f9f6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  b2f9fa:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  b2fa01:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  b2fa06:	74 0f                	je     b2fa17
  b2fa08:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  b2fa0c:	48 89 c7             	mov    rdi,rax
  b2fa0f:	e8 c8 a4 98 ff       	call   4b9edc
  b2fa14:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  b2fa17:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  b2fa1a:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  b2fa1d:	74 53                	je     b2fa72
  b2fa1f:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  b2fa23:	7e 20                	jle    b2fa45
  b2fa25:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2fa29:	48 89 c7             	mov    rdi,rax
  b2fa2c:	e8 99 a4 98 ff       	call   4b9eca
  b2fa31:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  b2fa34:	89 c6                	mov    esi,eax
  b2fa36:	48 8b 05 73 d6 35 01 	mov    rax,QWORD PTR [rip+0x135d673]        # 1e8d0b0
  b2fa3d:	48 89 c7             	mov    rdi,rax
  b2fa40:	e8 d1 6b 00 00       	call   b36616
  b2fa45:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  b2fa49:	7e 27                	jle    b2fa72
  b2fa4b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  b2fa4f:	48 89 c7             	mov    rdi,rax
  b2fa52:	e8 73 a4 98 ff       	call   4b9eca
  b2fa57:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  b2fa5a:	89 c6                	mov    esi,eax
  b2fa5c:	48 8b 05 4d d6 35 01 	mov    rax,QWORD PTR [rip+0x135d64d]        # 1e8d0b0
  b2fa63:	48 89 c7             	mov    rdi,rax
  b2fa66:	e8 91 6a 00 00       	call   b364fc
  b2fa6b:	b8 01 00 00 00       	mov    eax,0x1
  b2fa70:	eb 12                	jmp    b2fa84
  b2fa72:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  b2fa76:	7e 07                	jle    b2fa7f
  b2fa78:	b8 01 00 00 00       	mov    eax,0x1
  b2fa7d:	eb 05                	jmp    b2fa84
  b2fa7f:	b8 00 00 00 00       	mov    eax,0x0
  b2fa84:	c9                   	leave
  b2fa85:	c3                   	ret
