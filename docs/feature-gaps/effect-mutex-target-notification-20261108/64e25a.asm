  64e25a:	55                   	push   rbp
  64e25b:	48 89 e5             	mov    rbp,rsp
  64e25e:	53                   	push   rbx
  64e25f:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  64e266:	48 89 bd 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdi
  64e26d:	89 b5 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],esi
  64e273:	89 d0                	mov    eax,edx
  64e275:	48 89 8d 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rcx
  64e27c:	66 89 85 50 ff ff ff 	mov    WORD PTR [rbp-0xb0],ax
  64e283:	c6 85 60 ff ff ff 51 	mov    BYTE PTR [rbp-0xa0],0x51
  64e28a:	0f b7 85 50 ff ff ff 	movzx  eax,WORD PTR [rbp-0xb0]
  64e291:	66 89 85 65 ff ff ff 	mov    WORD PTR [rbp-0x9b],ax
  64e298:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  64e29f:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  64e2a6:	48 83 c2 07          	add    rdx,0x7
  64e2aa:	48 89 c6             	mov    rsi,rax
  64e2ad:	48 89 d7             	mov    rdi,rdx
  64e2b0:	e8 33 d1 df ff       	call   44b3e8
  64e2b5:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  64e2bc:	48 89 c7             	mov    rdi,rax
  64e2bf:	e8 14 d1 df ff       	call   44b3d8
  64e2c4:	83 c0 07             	add    eax,0x7
  64e2c7:	89 85 61 ff ff ff    	mov    DWORD PTR [rbp-0x9f],eax
  64e2cd:	48 8b 05 f4 01 84 01 	mov    rax,QWORD PTR [rip+0x18401f4]        # 1e8e4c8
  64e2d4:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64e2db:	48 85 c0             	test   rax,rax
  64e2de:	74 2b                	je     64e30b
  64e2e0:	48 8b 05 e1 01 84 01 	mov    rax,QWORD PTR [rip+0x18401e1]        # 1e8e4c8
  64e2e7:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64e2ee:	8b 95 61 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9f]
  64e2f4:	83 c2 01             	add    edx,0x1
  64e2f7:	48 8d 9d 60 ff ff ff 	lea    rbx,[rbp-0xa0]
  64e2fe:	8b 8d 54 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xac]
  64e304:	48 89 de             	mov    rsi,rbx
  64e307:	89 cf                	mov    edi,ecx
  64e309:	ff d0                	call   rax
  64e30b:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  64e312:	5b                   	pop    rbx
  64e313:	c9                   	leave
  64e314:	c3                   	ret
