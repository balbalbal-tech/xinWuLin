
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c28c:
  66c28c:	55                   	push   rbp
  66c28d:	48 89 e5             	mov    rbp,rsp
  66c290:	48 83 ec 50          	sub    rsp,0x50
  66c294:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66c298:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66c29b:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66c29f:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66c2a2:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  66c2a9:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  66c2b0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66c2b4:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c2b8:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  66c2bf:	00 
  66c2c0:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66c2c7:	00 
  66c2c8:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  66c2cf:	00 
  66c2d0:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66c2d5:	0f 84 39 01 00 00    	je     66c414
  66c2db:	48 8b 05 e6 21 82 01 	mov    rax,QWORD PTR [rip+0x18221e6]        # 1e8e4c8
  66c2e2:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c2e9:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66c2ec:	89 d6                	mov    esi,edx
  66c2ee:	48 89 c7             	mov    rdi,rax
  66c2f1:	e8 46 8c e6 ff       	call   4d4f3c
  66c2f6:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66c2fa:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  66c2ff:	0f 84 12 01 00 00    	je     66c417
  66c305:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c309:	48 89 c7             	mov    rdi,rax
  66c30c:	e8 41 71 e7 ff       	call   4e3452
  66c311:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c315:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c31a:	0f 84 fa 00 00 00    	je     66c41a
  66c320:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c324:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66c327:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  66c32b:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66c332:	89 c6                	mov    esi,eax
  66c334:	48 89 d7             	mov    rdi,rdx
  66c337:	e8 da 9a 0f 00       	call   765e16
  66c33c:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  66c33f:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  66c343:	0f 8e d4 00 00 00    	jle    66c41d
  66c349:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  66c34c:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  66c350:	48 63 d0             	movsxd rdx,eax
  66c353:	48 89 d0             	mov    rax,rdx
  66c356:	48 c1 e0 02          	shl    rax,0x2
  66c35a:	48 01 d0             	add    rax,rdx
  66c35d:	48 c1 e0 02          	shl    rax,0x2
  66c361:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  66c365:	48 05 40 06 00 00    	add    rax,0x640
  66c36b:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  66c36e:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  66c371:	48 8b 05 50 21 82 01 	mov    rax,QWORD PTR [rip+0x1822150]        # 1e8e4c8
  66c378:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  66c37f:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  66c382:	89 d6                	mov    esi,edx
  66c384:	48 89 c7             	mov    rdi,rax
  66c387:	e8 f4 7a e8 ff       	call   4f3e80
  66c38c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66c390:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66c395:	0f 84 85 00 00 00    	je     66c420
  66c39b:	48 8d 3d 2e f2 d3 00 	lea    rdi,[rip+0xd3f22e]        # 13ab5d0
  66c3a2:	e8 64 a4 8e 00       	call   f5680b
  66c3a7:	89 c2                	mov    edx,eax
  66c3a9:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c3ad:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  66c3b0:	41 b9 01 00 00 00    	mov    r9d,0x1
  66c3b6:	41 89 c8             	mov    r8d,ecx
  66c3b9:	48 8d 0d 37 f2 d3 00 	lea    rcx,[rip+0xd3f237]        # 13ab5f7
  66c3c0:	48 89 c6             	mov    rsi,rax
  66c3c3:	48 8b 05 1e 06 82 01 	mov    rax,QWORD PTR [rip+0x182061e]        # 1e8c9e8
  66c3ca:	48 89 c7             	mov    rdi,rax
  66c3cd:	e8 dc 59 e4 ff       	call   4b1dae
  66c3d2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c3d6:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  66c3dc:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66c3df:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  66c3e3:	74 3e                	je     66c423
  66c3e5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66c3e9:	48 89 c7             	mov    rdi,rax
  66c3ec:	e8 d9 da e4 ff       	call   4b9eca
  66c3f1:	89 c2                	mov    edx,eax
  66c3f3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c3f7:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66c3fd:	89 c6                	mov    esi,eax
  66c3ff:	48 8b 05 e2 05 82 01 	mov    rax,QWORD PTR [rip+0x18205e2]        # 1e8c9e8
  66c406:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66c40d:	e8 86 69 fe ff       	call   652d98
  66c412:	eb 10                	jmp    66c424
  66c414:	90                   	nop
  66c415:	eb 0d                	jmp    66c424
  66c417:	90                   	nop
  66c418:	eb 0a                	jmp    66c424
  66c41a:	90                   	nop
  66c41b:	eb 07                	jmp    66c424
  66c41d:	90                   	nop
  66c41e:	eb 04                	jmp    66c424
  66c420:	90                   	nop
  66c421:	eb 01                	jmp    66c424
  66c423:	90                   	nop
  66c424:	c9                   	leave
  66c425:	c3                   	ret
