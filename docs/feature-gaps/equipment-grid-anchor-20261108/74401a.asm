  74401a:	55                   	push   rbp
  74401b:	48 89 e5             	mov    rbp,rsp
  74401e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  744022:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  744025:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  744028:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  74402c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  74402f:	48 85 c0             	test   rax,rax
  744032:	75 0a                	jne    74403e
  744034:	b8 ff ff ff ff       	mov    eax,0xffffffff
  744039:	e9 b7 00 00 00       	jmp    7440f5
  74403e:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  744042:	78 1e                	js     744062
  744044:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  744048:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  74404b:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  74404e:	7e 12                	jle    744062
  744050:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  744054:	78 0c                	js     744062
  744056:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  74405a:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  74405d:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  744060:	7f 0a                	jg     74406c
  744062:	b8 ff ff ff ff       	mov    eax,0xffffffff
  744067:	e9 89 00 00 00       	jmp    7440f5
  74406c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  744070:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  744073:	0f af 45 d0          	imul   eax,DWORD PTR [rbp-0x30]
  744077:	03 45 d4             	add    eax,DWORD PTR [rbp-0x2c]
  74407a:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  74407d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  744081:	48 8b 00             	mov    rax,QWORD PTR [rax]
  744084:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  744087:	48 63 d2             	movsxd rdx,edx
  74408a:	48 c1 e2 02          	shl    rdx,0x2
  74408e:	48 01 d0             	add    rax,rdx
  744091:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  744095:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  744099:	8b 00                	mov    eax,DWORD PTR [rax]
  74409b:	85 c0                	test   eax,eax
  74409d:	7f 07                	jg     7440a6
  74409f:	b8 00 00 00 00       	mov    eax,0x0
  7440a4:	eb 4f                	jmp    7440f5
  7440a6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7440aa:	8b 00                	mov    eax,DWORD PTR [rax]
  7440ac:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  7440af:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  7440b3:	7e 0f                	jle    7440c4
  7440b5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7440b9:	48 83 e8 04          	sub    rax,0x4
  7440bd:	8b 00                	mov    eax,DWORD PTR [rax]
  7440bf:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  7440c2:	74 27                	je     7440eb
  7440c4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7440c8:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  7440cb:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7440ce:	7f 22                	jg     7440f2
  7440d0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  7440d4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  7440d7:	48 98                	cdqe
  7440d9:	48 c1 e0 02          	shl    rax,0x2
  7440dd:	48 f7 d8             	neg    rax
  7440e0:	48 03 45 f0          	add    rax,QWORD PTR [rbp-0x10]
  7440e4:	8b 00                	mov    eax,DWORD PTR [rax]
  7440e6:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  7440e9:	75 07                	jne    7440f2
  7440eb:	b8 ff ff ff ff       	mov    eax,0xffffffff
  7440f0:	eb 03                	jmp    7440f5
  7440f2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  7440f5:	c9                   	leave
  7440f6:	c3                   	ret
