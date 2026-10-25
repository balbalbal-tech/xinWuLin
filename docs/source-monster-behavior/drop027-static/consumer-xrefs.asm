  5adbb0:	8b 90 e4 00 00 00    	mov    edx,DWORD PTR [rax+0xe4]
  5adbb6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5adbba:	89 90 20 12 00 00    	mov    DWORD PTR [rax+0x1220],edx
  5adbc0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbc4:	0f b6 80 94 00 00 00 	movzx  eax,BYTE PTR [rax+0x94]
  5adbcb:	84 c0                	test   al,al
  5adbcd:	74 1d                	je     5adbec
  5adbcf:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbd3:	48 05 94 00 00 00    	add    rax,0x94
  5adbd9:	48 89 c7             	mov    rdi,rax
  5adbdc:	e8 95 90 04 00       	call   5f6c76
  5adbe1:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5adbe5:	48 89 82 18 12 00 00 	mov    QWORD PTR [rdx+0x1218],rax
  5adbec:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5adbf3:	e9 4a 01 00 00       	jmp    5add42
  5adbf8:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  5adbfb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5adbff:	48 63 d2             	movsxd rdx,edx
  5adc02:	48 83 c2 40          	add    rdx,0x40
  5adc06:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  5adc0a:	66 85 c0             	test   ax,ax
  5adc0d:	74 18                	je     5adc27
  5adc0f:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
--
  5f6d0d:	48 89 c6             	mov    rsi,rax
  5f6d10:	48 8b 05 81 6d 89 01 	mov    rax,QWORD PTR [rip+0x1896d81]        # 1e8da98
  5f6d17:	48 89 c7             	mov    rdi,rax
  5f6d1a:	e8 43 73 00 00       	call   5fe062
  5f6d1f:	84 c0                	test   al,al
  5f6d21:	74 0c                	je     5f6d2f
  5f6d23:	48 8b 9d 50 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x1b0]
  5f6d2a:	e9 e6 00 00 00       	jmp    5f6e15
  5f6d2f:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6d36:	48 89 c7             	mov    rdi,rax
  5f6d39:	e8 ee fa ff ff       	call   5f682c
  5f6d3e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5f6d42:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5f6d47:	0f 84 84 00 00 00    	je     5f6dd1
  5f6d4d:	48 8d 85 80 fd ff ff 	lea    rax,[rbp-0x280]
  5f6d54:	48 89 c7             	mov    rdi,rax
  5f6d57:	e8 ba 72 00 00       	call   5fe016
  5f6d5c:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6d63:	48 8d 95 80 fd ff ff 	lea    rdx,[rbp-0x280]
  5f6d6a:	48 83 c2 08          	add    rdx,0x8
  5f6d6e:	48 89 c6             	mov    rsi,rax
  5f6d71:	48 89 d7             	mov    rdi,rdx
  5f6d74:	e8 6f 46 e5 ff       	call   44b3e8
--
  905da4:	41 b9 04 01 00 00    	mov    r9d,0x104
  905daa:	49 89 d0             	mov    r8,rdx
  905dad:	48 8d 0d eb 71 b3 00 	lea    rcx,[rip+0xb371eb]        # 143cf9f
  905db4:	48 8d 15 e5 71 b3 00 	lea    rdx,[rip+0xb371e5]        # 143cfa0
  905dbb:	48 89 c7             	mov    rdi,rax
  905dbe:	ff d3                	call   rbx
  905dc0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905dc3:	44 8d 60 fe          	lea    r12d,[rax-0x2]
  905dc7:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  905dce:	48 89 c7             	mov    rdi,rax
  905dd1:	e8 a0 0e cf ff       	call   5f6c76
  905dd6:	48 89 c1             	mov    rcx,rax
  905dd9:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905de0:	49 63 d4             	movsxd rdx,r12d
  905de3:	48 89 d0             	mov    rax,rdx
  905de6:	48 01 c0             	add    rax,rax
  905de9:	48 01 d0             	add    rax,rdx
  905dec:	48 c1 e0 04          	shl    rax,0x4
  905df0:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905df4:	48 83 c0 30          	add    rax,0x30
  905df8:	48 89 08             	mov    QWORD PTR [rax],rcx
  905dfb:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  905dff:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
