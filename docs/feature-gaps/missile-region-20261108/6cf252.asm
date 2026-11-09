Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  6cf252:	55                   	push   rbp
  6cf253:	48 89 e5             	mov    rbp,rsp
  6cf256:	48 83 ec 10          	sub    rsp,0x10
  6cf25a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6cf25e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  6cf261:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  6cf265:	0f 8e bc 00 00 00    	jle    6cf327
  6cf26b:	48 8b 05 de bf 7b 01 	mov    rax,QWORD PTR [rip+0x17bbfde]        # 1e8b250
  6cf272:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  6cf275:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  6cf278:	0f 8e a9 00 00 00    	jle    6cf327
  6cf27e:	48 8b 05 7b ed 7b 01 	mov    rax,QWORD PTR [rip+0x17bed7b]        # 1e8e000
  6cf285:	48 89 c7             	mov    rdi,rax
  6cf288:	e8 45 86 f0 ff       	call   5d78d2
  6cf28d:	48 89 c1             	mov    rcx,rax
  6cf290:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf293:	48 63 d0             	movsxd rdx,eax
  6cf296:	48 89 d0             	mov    rax,rdx
  6cf299:	48 c1 e0 03          	shl    rax,0x3
  6cf29d:	48 01 d0             	add    rax,rdx
  6cf2a0:	48 c1 e0 05          	shl    rax,0x5
  6cf2a4:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf2a8:	8b 80 14 01 00 00    	mov    eax,DWORD PTR [rax+0x114]
  6cf2ae:	85 c0                	test   eax,eax
  6cf2b0:	0f 9f c0             	setg   al
  6cf2b3:	84 c0                	test   al,al
  6cf2b5:	74 70                	je     6cf327
  6cf2b7:	48 8b 05 42 ed 7b 01 	mov    rax,QWORD PTR [rip+0x17bed42]        # 1e8e000
  6cf2be:	48 89 c7             	mov    rdi,rax
  6cf2c1:	e8 0c 86 f0 ff       	call   5d78d2
  6cf2c6:	48 89 c1             	mov    rcx,rax
  6cf2c9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf2cc:	48 63 d0             	movsxd rdx,eax
  6cf2cf:	48 89 d0             	mov    rax,rdx
  6cf2d2:	48 c1 e0 03          	shl    rax,0x3
  6cf2d6:	48 01 d0             	add    rax,rdx
  6cf2d9:	48 c1 e0 05          	shl    rax,0x5
  6cf2dd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf2e1:	48 05 f8 00 00 00    	add    rax,0xf8
  6cf2e7:	48 89 c7             	mov    rdi,rax
  6cf2ea:	e8 55 30 e2 ff       	call   4f2344
  6cf2ef:	48 8b 05 0a ed 7b 01 	mov    rax,QWORD PTR [rip+0x17bed0a]        # 1e8e000
  6cf2f6:	48 89 c7             	mov    rdi,rax
  6cf2f9:	e8 d4 85 f0 ff       	call   5d78d2
  6cf2fe:	48 89 c1             	mov    rcx,rax
  6cf301:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6cf304:	48 63 d0             	movsxd rdx,eax
  6cf307:	48 89 d0             	mov    rax,rdx
  6cf30a:	48 c1 e0 03          	shl    rax,0x3
  6cf30e:	48 01 d0             	add    rax,rdx
  6cf311:	48 c1 e0 05          	shl    rax,0x5
  6cf315:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6cf319:	48 05 f8 00 00 00    	add    rax,0xf8
  6cf31f:	48 89 c7             	mov    rdi,rax
  6cf322:	e8 85 92 00 00       	call   6d85ac
  6cf327:	c9                   	leave
  6cf328:	c3                   	ret
