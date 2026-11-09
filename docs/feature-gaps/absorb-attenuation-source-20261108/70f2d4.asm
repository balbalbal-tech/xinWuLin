  70f2d4:	55                   	push   rbp
  70f2d5:	48 89 e5             	mov    rbp,rsp
  70f2d8:	48 83 ec 20          	sub    rsp,0x20
  70f2dc:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  70f2e0:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  70f2e4:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  70f2e9:	0f 84 ae 00 00 00    	je     70f39d
  70f2ef:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f2f3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  70f2f6:	84 c0                	test   al,al
  70f2f8:	0f 84 9f 00 00 00    	je     70f39d
  70f2fe:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  70f305:	eb 36                	jmp    70f33d
  70f307:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  70f30a:	48 98                	cdqe
  70f30c:	48 89 c2             	mov    rdx,rax
  70f30f:	48 c1 e2 06          	shl    rdx,0x6
  70f313:	48 8d 05 e6 bd cc 00 	lea    rax,[rip+0xccbde6]        # 13db100
  70f31a:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  70f31e:	48 89 c2             	mov    rdx,rax
  70f321:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f325:	48 89 d6             	mov    rsi,rdx
  70f328:	48 89 c7             	mov    rdi,rax
  70f32b:	e8 e8 c8 d3 ff       	call   44bc18
  70f330:	85 c0                	test   eax,eax
  70f332:	75 05                	jne    70f339
  70f334:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  70f337:	eb 69                	jmp    70f3a2
  70f339:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  70f33d:	81 7d f8 41 02 00 00 	cmp    DWORD PTR [rbp-0x8],0x241
  70f344:	0f 9e c0             	setle  al
  70f347:	84 c0                	test   al,al
  70f349:	75 bc                	jne    70f307
  70f34b:	c7 45 fc 42 02 00 00 	mov    DWORD PTR [rbp-0x4],0x242
  70f352:	eb 3b                	jmp    70f38f
  70f354:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  70f357:	2d 42 02 00 00       	sub    eax,0x242
  70f35c:	48 98                	cdqe
  70f35e:	48 89 c2             	mov    rdx,rax
  70f361:	48 c1 e2 06          	shl    rdx,0x6
  70f365:	48 8d 05 14 4e cd 00 	lea    rax,[rip+0xcd4e14]        # 13e4180
  70f36c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  70f370:	48 89 c2             	mov    rdx,rax
  70f373:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  70f377:	48 89 d6             	mov    rsi,rdx
  70f37a:	48 89 c7             	mov    rdi,rax
  70f37d:	e8 96 c8 d3 ff       	call   44bc18
  70f382:	85 c0                	test   eax,eax
  70f384:	75 05                	jne    70f38b
  70f386:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  70f389:	eb 17                	jmp    70f3a2
  70f38b:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  70f38f:	81 7d fc 81 02 00 00 	cmp    DWORD PTR [rbp-0x4],0x281
  70f396:	0f 9e c0             	setle  al
  70f399:	84 c0                	test   al,al
  70f39b:	75 b7                	jne    70f354
  70f39d:	b8 00 00 00 00       	mov    eax,0x0
  70f3a2:	c9                   	leave
  70f3a3:	c3                   	ret
