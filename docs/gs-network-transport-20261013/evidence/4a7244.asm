Disassembly of section .text:

00000000004a7244:
  4a7244:	55                   	push   rbp
  4a7245:	48 89 e5             	mov    rbp,rsp
  4a7248:	53                   	push   rbx
  4a7249:	48 83 ec 38          	sub    rsp,0x38
  4a724d:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  4a7250:	89 75 d8             	mov    DWORD PTR [rbp-0x28],esi
  4a7253:	48 89 55 d0          	mov    QWORD PTR [rbp-0x30],rdx
  4a7257:	89 4d cc             	mov    DWORD PTR [rbp-0x34],ecx
  4a725a:	4c 89 45 c0          	mov    QWORD PTR [rbp-0x40],r8
  4a725e:	c7 45 e0 ff ff ff ff 	mov    DWORD PTR [rbp-0x20],0xffffffff
  4a7265:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  4a726c:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  4a7273:	00 
  4a7274:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4a7278:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4a727b:	48 83 f8 ff          	cmp    rax,0xffffffffffffffff
  4a727f:	74 08                	je     4a7289
  4a7281:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  4a7285:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4a7289:	83 7d d8 ff          	cmp    DWORD PTR [rbp-0x28],0xffffffff
  4a728d:	0f 84 59 01 00 00    	je     4a73ec
  4a7293:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4a7298:	0f 84 4e 01 00 00    	je     4a73ec
  4a729e:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a72a2:	0f 8e 44 01 00 00    	jle    4a73ec
  4a72a8:	e9 1d 01 00 00       	jmp    4a73ca
  4a72ad:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  4a72b1:	74 66                	je     4a7319
  4a72b3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a72b7:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a72ba:	48 89 d6             	mov    rsi,rdx
  4a72bd:	89 c7                	mov    edi,eax
  4a72bf:	e8 c4 fe ff ff       	call   4a7188
  4a72c4:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a72c7:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a72cb:	75 0b                	jne    4a72d8
  4a72cd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a72d0:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4a72d3:	e9 14 01 00 00       	jmp    4a73ec
  4a72d8:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a72dc:	79 17                	jns    4a72f5
  4a72de:	e8 60 fd ff ff       	call   4a7043
  4a72e3:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a72e6:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a72ea:	0f 84 f2 00 00 00    	je     4a73e2
  4a72f0:	e9 d5 00 00 00       	jmp    4a73ca
  4a72f5:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4a72f8:	48 63 d0             	movsxd rdx,eax
  4a72fb:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  4a72ff:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a7302:	b9 00 00 00 00       	mov    ecx,0x0
  4a7307:	48 89 de             	mov    rsi,rbx
  4a730a:	89 c7                	mov    edi,eax
  4a730c:	e8 f7 3f fa ff       	call   44b308
  4a7311:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a7314:	e9 86 00 00 00       	jmp    4a739f
  4a7319:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4a731d:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a7320:	48 89 d6             	mov    rsi,rdx
  4a7323:	89 c7                	mov    edi,eax
  4a7325:	e8 a2 fd ff ff       	call   4a70cc
  4a732a:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a732d:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a7331:	75 0b                	jne    4a733e
  4a7333:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a7336:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  4a7339:	e9 ae 00 00 00       	jmp    4a73ec
  4a733e:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a7342:	79 14                	jns    4a7358
  4a7344:	e8 fa fc ff ff       	call   4a7043
  4a7349:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a734c:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a7350:	0f 84 8f 00 00 00    	je     4a73e5
  4a7356:	eb 72                	jmp    4a73ca
  4a7358:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  4a735b:	48 63 d0             	movsxd rdx,eax
  4a735e:	48 8b 5d d0          	mov    rbx,QWORD PTR [rbp-0x30]
  4a7362:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  4a7365:	b9 00 00 00 00       	mov    ecx,0x0
  4a736a:	48 89 de             	mov    rsi,rbx
  4a736d:	89 c7                	mov    edi,eax
  4a736f:	e8 c4 4a fa ff       	call   44be38
  4a7374:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a7377:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a737a:	3b 45 cc             	cmp    eax,DWORD PTR [rbp-0x34]
  4a737d:	7d 20                	jge    4a739f
  4a737f:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  4a7382:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a7385:	89 d1                	mov    ecx,edx
  4a7387:	89 c2                	mov    edx,eax
  4a7389:	48 8d 35 10 5c eb 00 	lea    rsi,[rip+0xeb5c10]        # 135cfa0
  4a7390:	bf 07 00 00 00       	mov    edi,0x7
  4a7395:	b8 00 00 00 00       	mov    eax,0x0
  4a739a:	e8 fd 8e ab 00       	call   f6029c
  4a739f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a73a3:	74 43                	je     4a73e8
  4a73a5:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a73a9:	79 10                	jns    4a73bb
  4a73ab:	e8 93 fc ff ff       	call   4a7043
  4a73b0:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  4a73b3:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4a73b7:	74 32                	je     4a73eb
  4a73b9:	eb 0f                	jmp    4a73ca
  4a73bb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a73be:	48 98                	cdqe
  4a73c0:	48 01 45 d0          	add    QWORD PTR [rbp-0x30],rax
  4a73c4:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4a73c7:	29 45 cc             	sub    DWORD PTR [rbp-0x34],eax
  4a73ca:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  4a73ce:	0f 9f c0             	setg   al
  4a73d1:	84 c0                	test   al,al
  4a73d3:	0f 85 d4 fe ff ff    	jne    4a72ad
  4a73d9:	c7 45 e0 01 00 00 00 	mov    DWORD PTR [rbp-0x20],0x1
  4a73e0:	eb 0a                	jmp    4a73ec
  4a73e2:	90                   	nop
  4a73e3:	eb 07                	jmp    4a73ec
  4a73e5:	90                   	nop
  4a73e6:	eb 04                	jmp    4a73ec
  4a73e8:	90                   	nop
  4a73e9:	eb 01                	jmp    4a73ec
  4a73eb:	90                   	nop
  4a73ec:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  4a73ef:	48 83 c4 38          	add    rsp,0x38
  4a73f3:	5b                   	pop    rbx
  4a73f4:	c9                   	leave
  4a73f5:	c3                   	ret
