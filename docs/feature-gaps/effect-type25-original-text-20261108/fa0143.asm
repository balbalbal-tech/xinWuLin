  fa0143:	55                   	push   rbp
  fa0144:	48 89 e5             	mov    rbp,rsp
  fa0147:	53                   	push   rbx
  fa0148:	48 81 ec 28 01 00 00 	sub    rsp,0x128
  fa014f:	ba 00 00 00 00       	mov    edx,0x0
  fa0154:	be 00 00 00 00       	mov    esi,0x0
  fa0159:	48 8d 3d 20 16 5e 00 	lea    rdi,[rip+0x5e1620]        # 1581780
  fa0160:	e8 6f 9f fb ff       	call   f5a0d4
  fa0165:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  fa0169:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  fa016e:	75 0a                	jne    fa017a
  fa0170:	b8 00 00 00 00       	mov    eax,0x0
  fa0175:	e9 75 01 00 00       	jmp    fa02ef
  fa017a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  fa017e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa0181:	48 83 c0 28          	add    rax,0x28
  fa0185:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa0188:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  fa018c:	48 89 d7             	mov    rdi,rdx
  fa018f:	ff d0                	call   rax
  fa0191:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  fa0194:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  fa0198:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa019b:	48 83 c0 38          	add    rax,0x38
  fa019f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa01a2:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  fa01a9:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  fa01ad:	41 b9 00 01 00 00    	mov    r9d,0x100
  fa01b3:	49 89 d0             	mov    r8,rdx
  fa01b6:	48 8d 0d dc 15 5e 00 	lea    rcx,[rip+0x5e15dc]        # 1581799
  fa01bd:	ba 01 00 00 00       	mov    edx,0x1
  fa01c2:	be 01 00 00 00       	mov    esi,0x1
  fa01c7:	48 89 df             	mov    rdi,rbx
  fa01ca:	ff d0                	call   rax
  fa01cc:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  fa01d3:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  fa01da:	48 8d 35 b9 15 5e 00 	lea    rsi,[rip+0x5e15b9]        # 158179a
  fa01e1:	48 89 c7             	mov    rdi,rax
  fa01e4:	e8 2f ba 4a ff       	call   44bc18
  fa01e9:	85 c0                	test   eax,eax
  fa01eb:	75 09                	jne    fa01f6
  fa01ed:	c7 45 e8 5a 0b 00 00 	mov    DWORD PTR [rbp-0x18],0xb5a
  fa01f4:	eb 2d                	jmp    fa0223
  fa01f6:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  fa01fd:	48 8d 35 a0 15 5e 00 	lea    rsi,[rip+0x5e15a0]        # 15817a4
  fa0204:	48 89 c7             	mov    rdi,rax
  fa0207:	e8 0c ba 4a ff       	call   44bc18
  fa020c:	85 c0                	test   eax,eax
  fa020e:	75 09                	jne    fa0219
  fa0210:	c7 45 e8 e0 01 00 00 	mov    DWORD PTR [rbp-0x18],0x1e0
  fa0217:	eb 0a                	jmp    fa0223
  fa0219:	b8 00 00 00 00       	mov    eax,0x0
  fa021e:	e9 cc 00 00 00       	jmp    fa02ef
  fa0223:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  fa0227:	74 2b                	je     fa0254
  fa0229:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  fa022c:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  fa022f:	74 23                	je     fa0254
  fa0231:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  fa0234:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  fa0237:	89 c6                	mov    esi,eax
  fa0239:	48 8d 3d 70 15 5e 00 	lea    rdi,[rip+0x5e1570]        # 15817b0
  fa0240:	b8 00 00 00 00       	mov    eax,0x0
  fa0245:	e8 1e ac 4a ff       	call   44ae68
  fa024a:	b8 00 00 00 00       	mov    eax,0x0
  fa024f:	e9 9b 00 00 00       	jmp    fa02ef
  fa0254:	c7 45 ec 02 00 00 00 	mov    DWORD PTR [rbp-0x14],0x2
  fa025b:	eb 69                	jmp    fa02c6
  fa025d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  fa0261:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa0264:	48 83 c0 38          	add    rax,0x38
  fa0268:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa026b:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  fa0272:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  fa0275:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  fa0279:	41 b9 00 01 00 00    	mov    r9d,0x100
  fa027f:	49 89 d0             	mov    r8,rdx
  fa0282:	48 8d 0d 10 15 5e 00 	lea    rcx,[rip+0x5e1510]        # 1581799
  fa0289:	ba 02 00 00 00       	mov    edx,0x2
  fa028e:	48 89 df             	mov    rdi,rbx
  fa0291:	ff d0                	call   rax
  fa0293:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  fa0296:	83 e8 01             	sub    eax,0x1
  fa0299:	48 98                	cdqe
  fa029b:	48 89 c2             	mov    rdx,rax
  fa029e:	48 c1 e2 08          	shl    rdx,0x8
  fa02a2:	48 8b 05 17 cf ee 00 	mov    rax,QWORD PTR [rip+0xeecf17]        # 1e8d1c0
  fa02a9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  fa02ad:	48 89 c2             	mov    rdx,rax
  fa02b0:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  fa02b7:	48 89 d6             	mov    rsi,rdx
  fa02ba:	48 89 c7             	mov    rdi,rax
  fa02bd:	e8 8a fd ff ff       	call   fa004c
  fa02c2:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  fa02c6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  fa02c9:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  fa02cc:	0f 9e c0             	setle  al
  fa02cf:	84 c0                	test   al,al
  fa02d1:	75 8a                	jne    fa025d
  fa02d3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  fa02d7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa02da:	48 83 c0 08          	add    rax,0x8
  fa02de:	48 8b 00             	mov    rax,QWORD PTR [rax]
  fa02e1:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  fa02e5:	48 89 d7             	mov    rdi,rdx
  fa02e8:	ff d0                	call   rax
  fa02ea:	b8 01 00 00 00       	mov    eax,0x1
  fa02ef:	48 81 c4 28 01 00 00 	add    rsp,0x128
  fa02f6:	5b                   	pop    rbx
  fa02f7:	c9                   	leave
  fa02f8:	c3                   	ret
