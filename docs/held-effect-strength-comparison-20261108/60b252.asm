
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000060b252 <.data+0x20b252>:
  60b252:	55                   	push   rbp
  60b253:	48 89 e5             	mov    rbp,rsp
  60b256:	48 83 ec 30          	sub    rsp,0x30
  60b25a:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  60b25e:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  60b262:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b266:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b269:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  60b26c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b26f:	89 c6                	mov    esi,eax
  60b271:	48 8b 05 a8 26 88 01 	mov    rax,QWORD PTR [rip+0x18826a8]        # 0x1e8d920
  60b278:	48 89 c7             	mov    rdi,rax
  60b27b:	e8 5a b4 00 00       	call   0x6166da
  60b280:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60b283:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60b287:	48 05 98 0a 00 00    	add    rax,0xa98
  60b28d:	48 89 c7             	mov    rdi,rax
  60b290:	e8 13 71 ee ff       	call   0x4f23a8
  60b295:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b299:	e9 11 01 00 00       	jmp    0x60b3af
  60b29e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2a2:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b2a5:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b2a8:	39 c2                	cmp    edx,eax
  60b2aa:	74 4f                	je     0x60b2fb
  60b2ac:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2b0:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  60b2b3:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60b2b6:	39 c2                	cmp    edx,eax
  60b2b8:	74 41                	je     0x60b2fb
  60b2ba:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2be:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b2c1:	89 c6                	mov    esi,eax
  60b2c3:	48 8b 05 56 26 88 01 	mov    rax,QWORD PTR [rip+0x1882656]        # 0x1e8d920
  60b2ca:	48 89 c7             	mov    rdi,rax
  60b2cd:	e8 08 b4 00 00       	call   0x6166da
  60b2d2:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  60b2d5:	74 24                	je     0x60b2fb
  60b2d7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b2db:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b2de:	89 c6                	mov    esi,eax
  60b2e0:	48 8b 05 39 26 88 01 	mov    rax,QWORD PTR [rip+0x1882639]        # 0x1e8d920
  60b2e7:	48 89 c7             	mov    rdi,rax
  60b2ea:	e8 eb b3 00 00       	call   0x6166da
  60b2ef:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  60b2f2:	74 07                	je     0x60b2fb
  60b2f4:	b8 01 00 00 00       	mov    eax,0x1
  60b2f9:	eb 05                	jmp    0x60b300
  60b2fb:	b8 00 00 00 00       	mov    eax,0x0
  60b300:	84 c0                	test   al,al
  60b302:	74 15                	je     0x60b319
  60b304:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b308:	48 89 c7             	mov    rdi,rax
  60b30b:	e8 fc 6f ee ff       	call   0x4f230c
  60b310:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  60b314:	e9 96 00 00 00       	jmp    0x60b3af
  60b319:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  60b320:	eb 62                	jmp    0x60b384
  60b322:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  60b325:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b329:	48 63 d2             	movsxd rdx,edx
  60b32c:	48 83 c2 06          	add    rdx,0x6
  60b330:	8b 54 d0 10          	mov    edx,DWORD PTR [rax+rdx*8+0x10]
  60b334:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  60b337:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b33b:	48 63 c9             	movsxd rcx,ecx
  60b33e:	48 83 c1 06          	add    rcx,0x6
  60b342:	8b 44 c8 10          	mov    eax,DWORD PTR [rax+rcx*8+0x10]
  60b346:	39 c2                	cmp    edx,eax
  60b348:	7e 07                	jle    0x60b351
  60b34a:	b8 01 00 00 00       	mov    eax,0x1
  60b34f:	eb 73                	jmp    0x60b3c4
  60b351:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  60b354:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b358:	48 63 d2             	movsxd rdx,edx
  60b35b:	48 83 c2 06          	add    rdx,0x6
  60b35f:	8b 54 d0 10          	mov    edx,DWORD PTR [rax+rdx*8+0x10]
  60b363:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  60b366:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b36a:	48 63 c9             	movsxd rcx,ecx
  60b36d:	48 83 c1 06          	add    rcx,0x6
  60b371:	8b 44 c8 10          	mov    eax,DWORD PTR [rax+rcx*8+0x10]
  60b375:	39 c2                	cmp    edx,eax
  60b377:	7d 07                	jge    0x60b380
  60b379:	b8 00 00 00 00       	mov    eax,0x0
  60b37e:	eb 44                	jmp    0x60b3c4
  60b380:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  60b384:	83 7d fc 13          	cmp    DWORD PTR [rbp-0x4],0x13
  60b388:	0f 9e c0             	setle  al
  60b38b:	84 c0                	test   al,al
  60b38d:	75 93                	jne    0x60b322
  60b38f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  60b393:	8b 50 2c             	mov    edx,DWORD PTR [rax+0x2c]
  60b396:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60b39a:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  60b39d:	39 c2                	cmp    edx,eax
  60b39f:	76 07                	jbe    0x60b3a8
  60b3a1:	b8 01 00 00 00       	mov    eax,0x1
  60b3a6:	eb 1c                	jmp    0x60b3c4
  60b3a8:	b8 00 00 00 00       	mov    eax,0x0
  60b3ad:	eb 15                	jmp    0x60b3c4
  60b3af:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  60b3b4:	0f 95 c0             	setne  al
  60b3b7:	84 c0                	test   al,al
  60b3b9:	0f 85 df fe ff ff    	jne    0x60b29e
  60b3bf:	b8 00 00 00 00       	mov    eax,0x0
  60b3c4:	c9                   	leave
  60b3c5:	c3                   	ret
