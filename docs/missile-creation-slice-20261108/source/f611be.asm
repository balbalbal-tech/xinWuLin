Static verified ELF disassembly; nearest-symbol annotations removed.

  f611be:	55                   	push   rbp
  f611bf:	48 89 e5             	mov    rbp,rsp
  f611c2:	48 83 ec 20          	sub    rsp,0x20
  f611c6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f611ca:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f611cd:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f611d1:	0f 8e f5 00 00 00    	jle    f612cc
  f611d7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f611db:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f611de:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f611e1:	0f 8e e5 00 00 00    	jle    f612cc
  f611e7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f611eb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f611ee:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f611f1:	48 63 d2             	movsxd rdx,edx
  f611f4:	48 c1 e2 03          	shl    rdx,0x3
  f611f8:	48 01 d0             	add    rax,rdx
  f611fb:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f611fe:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f61201:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61205:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61208:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f6120b:	0f 8d da 00 00 00    	jge    f612eb
  f61211:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61215:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61218:	8d 50 01             	lea    edx,[rax+0x1]
  f6121b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6121f:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f61222:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61226:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61229:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f6122c:	0f 8d bc 00 00 00    	jge    f612ee
  f61232:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61236:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61239:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f6123c:	48 63 d2             	movsxd rdx,edx
  f6123f:	48 c1 e2 03          	shl    rdx,0x3
  f61243:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61247:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6124b:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f6124e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61252:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61255:	48 98                	cdqe
  f61257:	48 c1 e0 03          	shl    rax,0x3
  f6125b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f6125f:	8b 00                	mov    eax,DWORD PTR [rax]
  f61261:	89 02                	mov    DWORD PTR [rdx],eax
  f61263:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61267:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f6126a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6126e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61271:	48 98                	cdqe
  f61273:	48 c1 e0 03          	shl    rax,0x3
  f61277:	48 01 c2             	add    rdx,rax
  f6127a:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f6127d:	89 02                	mov    DWORD PTR [rdx],eax
  f6127f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61283:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61286:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f61289:	48 63 d2             	movsxd rdx,edx
  f6128c:	48 c1 e2 03          	shl    rdx,0x3
  f61290:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61294:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61298:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f6129b:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f6129e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f612a2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f612a5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f612a9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f612ac:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  f612af:	48 63 c9             	movsxd rcx,ecx
  f612b2:	48 c1 e1 03          	shl    rcx,0x3
  f612b6:	48 01 c8             	add    rax,rcx
  f612b9:	8b 00                	mov    eax,DWORD PTR [rax]
  f612bb:	48 98                	cdqe
  f612bd:	48 c1 e0 03          	shl    rax,0x3
  f612c1:	48 01 c2             	add    rdx,rax
  f612c4:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f612c7:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f612ca:	eb 23                	jmp    f612ef
  f612cc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f612d0:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f612d3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f612d6:	89 c6                	mov    esi,eax
  f612d8:	48 8d 3d b1 b0 61 00 	lea    rdi,[rip+0x61b0b1]        # 157c390
  f612df:	b8 00 00 00 00       	mov    eax,0x0
  f612e4:	e8 7b dc ff ff       	call   f5ef64
  f612e9:	eb 04                	jmp    f612ef
  f612eb:	90                   	nop
  f612ec:	eb 01                	jmp    f612ef
  f612ee:	90                   	nop
  f612ef:	c9                   	leave
  f612f0:	c3                   	ret
