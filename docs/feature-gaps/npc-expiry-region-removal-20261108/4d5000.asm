  4d5000:	55                   	push   rbp
  4d5001:	48 89 e5             	mov    rbp,rsp
  4d5004:	48 83 ec 30          	sub    rsp,0x30
  4d5008:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4d500c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4d500f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4d5013:	0f 8e c9 00 00 00    	jle    4d50e2
  4d5019:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d501d:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  4d5020:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  4d5023:	0f 8e b9 00 00 00    	jle    4d50e2
  4d5029:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d502d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4d5030:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4d5033:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4d5036:	89 c2                	mov    edx,eax
  4d5038:	c1 fa 1f             	sar    edx,0x1f
  4d503b:	f7 7d dc             	idiv   DWORD PTR [rbp-0x24]
  4d503e:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4d5041:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5045:	8b 48 0c             	mov    ecx,DWORD PTR [rax+0xc]
  4d5048:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4d504b:	89 c2                	mov    edx,eax
  4d504d:	c1 fa 1f             	sar    edx,0x1f
  4d5050:	f7 f9                	idiv   ecx
  4d5052:	89 55 fc             	mov    DWORD PTR [rbp-0x4],edx
  4d5055:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5059:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d505d:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d5060:	48 63 d2             	movsxd rdx,edx
  4d5063:	48 c1 e2 04          	shl    rdx,0x4
  4d5067:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  4d506b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4d506e:	89 c6                	mov    esi,eax
  4d5070:	48 89 d7             	mov    rdi,rdx
  4d5073:	e8 b6 c2 a8 00       	call   f6132e
  4d5078:	85 c0                	test   eax,eax
  4d507a:	0f 95 c0             	setne  al
  4d507d:	84 c0                	test   al,al
  4d507f:	74 61                	je     4d50e2
  4d5081:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d5085:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d5089:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d508c:	48 63 d2             	movsxd rdx,edx
  4d508f:	48 c1 e2 04          	shl    rdx,0x4
  4d5093:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  4d5097:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4d509a:	89 c6                	mov    esi,eax
  4d509c:	48 89 d7             	mov    rdi,rdx
  4d509f:	e8 ea bf a8 00       	call   f6108e
  4d50a4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50a8:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  4d50ac:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  4d50af:	48 63 d2             	movsxd rdx,edx
  4d50b2:	48 c1 e2 04          	shl    rdx,0x4
  4d50b6:	48 01 d0             	add    rax,rdx
  4d50b9:	48 89 c7             	mov    rdi,rax
  4d50bc:	e8 73 d6 fc ff       	call   4a2734
  4d50c1:	85 c0                	test   eax,eax
  4d50c3:	0f 94 c0             	sete   al
  4d50c6:	84 c0                	test   al,al
  4d50c8:	74 11                	je     4d50db
  4d50ca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50ce:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  4d50d1:	8d 50 01             	lea    edx,[rax+0x1]
  4d50d4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4d50d8:	89 50 14             	mov    DWORD PTR [rax+0x14],edx
  4d50db:	b8 01 00 00 00       	mov    eax,0x1
  4d50e0:	eb 05                	jmp    4d50e7
  4d50e2:	b8 00 00 00 00       	mov    eax,0x0
  4d50e7:	c9                   	leave
  4d50e8:	c3                   	ret
