Static verified ELF disassembly; nearest-symbol annotations removed.

  60b4ae:	55                   	push   rbp
  60b4af:	48 89 e5             	mov    rbp,rsp
  60b4b2:	53                   	push   rbx
  60b4b3:	48 83 ec 58          	sub    rsp,0x58
  60b4b7:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  60b4bb:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  60b4bf:	89 55 ac             	mov    DWORD PTR [rbp-0x54],edx
  60b4c2:	89 4d a8             	mov    DWORD PTR [rbp-0x58],ecx
  60b4c5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b4c9:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60b4cc:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  60b4cf:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b4d2:	89 c6                	mov    esi,eax
  60b4d4:	48 8b 05 45 24 88 01 	mov    rax,QWORD PTR [rip+0x1882445]        # 1e8d920
  60b4db:	48 89 c7             	mov    rdi,rax
  60b4de:	e8 f7 b1 00 00       	call   6166da
  60b4e3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  60b4e6:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  60b4ea:	75 05                	jne    60b4f1
  60b4ec:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  60b4ef:	eb 03                	jmp    60b4f4
  60b4f1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  60b4f4:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  60b4f7:	48 8b 05 22 24 88 01 	mov    rax,QWORD PTR [rip+0x1882422]        # 1e8d920
  60b4fe:	48 8d b8 98 00 00 00 	lea    rdi,[rax+0x98]
  60b505:	e8 e8 b9 00 00       	call   616ef2
  60b50a:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  60b50e:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  60b512:	48 89 c6             	mov    rsi,rax
  60b515:	48 8b 05 04 24 88 01 	mov    rax,QWORD PTR [rip+0x1882404]        # 1e8d920
  60b51c:	48 8d b8 98 00 00 00 	lea    rdi,[rax+0x98]
  60b523:	e8 8a b9 00 00       	call   616eb2
  60b528:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60b52c:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  60b530:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  60b534:	48 89 d6             	mov    rsi,rdx
  60b537:	48 89 c7             	mov    rdi,rax
  60b53a:	e8 cd b9 00 00       	call   616f0c
  60b53f:	84 c0                	test   al,al
  60b541:	74 37                	je     60b57a
  60b543:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b547:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b54b:	48 89 d6             	mov    rsi,rdx
  60b54e:	48 89 c7             	mov    rdi,rax
  60b551:	e8 fc fc ff ff       	call   60b252
  60b556:	84 c0                	test   al,al
  60b558:	74 20                	je     60b57a
  60b55a:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  60b55f:	74 62                	je     60b5c3
  60b561:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b565:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60b568:	48 83 c0 08          	add    rax,0x8
  60b56c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60b56f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b573:	48 89 d7             	mov    rdi,rdx
  60b576:	ff d0                	call   rax
  60b578:	eb 4a                	jmp    60b5c4
  60b57a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  60b57e:	0f b6 80 dc 00 00 00 	movzx  eax,BYTE PTR [rax+0xdc]
  60b585:	84 c0                	test   al,al
  60b587:	74 11                	je     60b59a
  60b589:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  60b58c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b590:	89 d6                	mov    esi,edx
  60b592:	48 89 c7             	mov    rdi,rax
  60b595:	e8 2c fe ff ff       	call   60b3c6
  60b59a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b59e:	48 8d 98 98 0a 00 00 	lea    rbx,[rax+0xa98]
  60b5a5:	8b 75 a8             	mov    esi,DWORD PTR [rbp-0x58]
  60b5a8:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  60b5ab:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  60b5af:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  60b5b3:	41 89 f0             	mov    r8d,esi
  60b5b6:	48 89 de             	mov    rsi,rbx
  60b5b9:	48 89 c7             	mov    rdi,rax
  60b5bc:	e8 0f 02 00 00       	call   60b7d0
  60b5c1:	eb 01                	jmp    60b5c4
  60b5c3:	90                   	nop
  60b5c4:	48 83 c4 58          	add    rsp,0x58
  60b5c8:	5b                   	pop    rbx
  60b5c9:	c9                   	leave
  60b5ca:	c3                   	ret
