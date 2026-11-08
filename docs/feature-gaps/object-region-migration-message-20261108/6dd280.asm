  6dd280:	55                   	push   rbp
  6dd281:	48 89 e5             	mov    rbp,rsp
  6dd284:	53                   	push   rbx
  6dd285:	48 83 ec 38          	sub    rsp,0x38
  6dd289:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  6dd28d:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  6dd290:	89 55 d0             	mov    DWORD PTR [rbp-0x30],edx
  6dd293:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  6dd296:	83 7d d0 ff          	cmp    DWORD PTR [rbp-0x30],0xffffffff
  6dd29a:	75 5e                	jne    6dd2fa
  6dd29c:	48 8b 05 c5 0c 7b 01 	mov    rax,QWORD PTR [rip+0x17b0cc5]        # 1e8df68
  6dd2a3:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6dd2a6:	48 8b 05 73 f0 7a 01 	mov    rax,QWORD PTR [rip+0x17af073]        # 1e8c320
  6dd2ad:	48 89 c7             	mov    rdi,rax
  6dd2b0:	e8 5d 51 e1 ff       	call   4f2412
  6dd2b5:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6dd2b8:	48 63 d2             	movsxd rdx,edx
  6dd2bb:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  6dd2c2:	48 01 d0             	add    rax,rdx
  6dd2c5:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6dd2c8:	48 98                	cdqe
  6dd2ca:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6dd2d1:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  6dd2d5:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd2d9:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6dd2dc:	48 98                	cdqe
  6dd2de:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd2e5:	48 01 c2             	add    rdx,rax
  6dd2e8:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dd2eb:	89 c6                	mov    esi,eax
  6dd2ed:	48 89 d7             	mov    rdi,rdx
  6dd2f0:	e8 07 22 ff ff       	call   6cf4fc
  6dd2f5:	e9 93 00 00 00       	jmp    6dd38d
  6dd2fa:	83 7d d4 ff          	cmp    DWORD PTR [rbp-0x2c],0xffffffff
  6dd2fe:	75 26                	jne    6dd326
  6dd300:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dd304:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd308:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6dd30b:	48 98                	cdqe
  6dd30d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd314:	48 01 c2             	add    rdx,rax
  6dd317:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dd31a:	89 c6                	mov    esi,eax
  6dd31c:	48 89 d7             	mov    rdi,rdx
  6dd31f:	e8 06 20 ff ff       	call   6cf32a
  6dd324:	eb 67                	jmp    6dd38d
  6dd326:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6dd32a:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dd32e:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6dd331:	48 98                	cdqe
  6dd333:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dd33a:	48 01 c2             	add    rdx,rax
  6dd33d:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dd340:	89 c6                	mov    esi,eax
  6dd342:	48 89 d7             	mov    rdi,rdx
  6dd345:	e8 76 48 ff ff       	call   6d1bc0
  6dd34a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6dd34e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6dd353:	74 38                	je     6dd38d
  6dd355:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd359:	48 89 c7             	mov    rdi,rax
  6dd35c:	e8 e3 4f e1 ff       	call   4f2344
  6dd361:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6dd365:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6dd369:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  6dd36d:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  6dd370:	48 63 d2             	movsxd rdx,edx
  6dd373:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  6dd37a:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  6dd37e:	48 83 c2 68          	add    rdx,0x68
  6dd382:	48 89 c6             	mov    rsi,rax
  6dd385:	48 89 d7             	mov    rdi,rdx
  6dd388:	e8 83 74 df ff       	call   4d4810
  6dd38d:	48 83 c4 38          	add    rsp,0x38
  6dd391:	5b                   	pop    rbx
  6dd392:	c9                   	leave
  6dd393:	c3                   	ret
