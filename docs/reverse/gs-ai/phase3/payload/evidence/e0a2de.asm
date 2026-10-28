
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a2de:
  e0a2de:	55                   	push   rbp
  e0a2df:	48 89 e5             	mov    rbp,rsp
  e0a2e2:	53                   	push   rbx
  e0a2e3:	48 83 ec 68          	sub    rsp,0x68
  e0a2e7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0a2eb:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0a2ef:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0a2f3:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  e0a2fa:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a2fe:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  e0a302:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  e0a306:	48 89 ce             	mov    rsi,rcx
  e0a309:	48 89 c7             	mov    rdi,rax
  e0a30c:	e8 79 59 7f ff       	call   5ffc8a
  e0a311:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a315:	48 8d 55 d8          	lea    rdx,[rbp-0x28]
  e0a319:	48 8d 4d dc          	lea    rcx,[rbp-0x24]
  e0a31d:	48 89 ce             	mov    rsi,rcx
  e0a320:	48 89 c7             	mov    rdi,rax
  e0a323:	e8 62 59 7f ff       	call   5ffc8a
  e0a328:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  e0a32b:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e0a32e:	8b 5d e0             	mov    ebx,DWORD PTR [rbp-0x20]
  e0a331:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0a334:	89 de                	mov    esi,ebx
  e0a336:	89 c7                	mov    edi,eax
  e0a338:	e8 db bd 6f ff       	call   506118
  e0a33d:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  e0a341:	8b 92 10 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf10]
  e0a347:	39 d0                	cmp    eax,edx
  e0a349:	0f 9f c0             	setg   al
  e0a34c:	84 c0                	test   al,al
  e0a34e:	74 51                	je     e0a3a1
  e0a350:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a354:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0a357:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a35b:	8b 88 9c 00 00 00    	mov    ecx,DWORD PTR [rax+0x9c]
  e0a361:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a365:	8b 90 98 00 00 00    	mov    edx,DWORD PTR [rax+0x98]
  e0a36b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a36f:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a376:	00 
  e0a377:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a37e:	00 
  e0a37f:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a386:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a38c:	41 89 d8             	mov    r8d,ebx
  e0a38f:	be 02 00 00 00       	mov    esi,0x2
  e0a394:	48 89 c7             	mov    rdi,rax
  e0a397:	e8 b6 26 7a ff       	call   5aca52
  e0a39c:	e9 16 01 00 00       	jmp    e0a4b7
  e0a3a1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3a5:	48 8d 88 f8 0e 00 00 	lea    rcx,[rax+0xef8]
  e0a3ac:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  e0a3b0:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  e0a3b4:	48 89 c6             	mov    rsi,rax
  e0a3b7:	48 89 cf             	mov    rdi,rcx
  e0a3ba:	e8 83 10 78 ff       	call   58b442
  e0a3bf:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a3c2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a3c5:	85 c0                	test   eax,eax
  e0a3c7:	0f 88 ea 00 00 00    	js     e0a4b7
  e0a3cd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3d1:	48 89 c7             	mov    rdi,rax
  e0a3d4:	e8 63 32 76 ff       	call   56d63c
  e0a3d9:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  e0a3dc:	39 d0                	cmp    eax,edx
  e0a3de:	75 13                	jne    e0a3f3
  e0a3e0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a3e4:	48 89 c7             	mov    rdi,rax
  e0a3e7:	e8 66 32 76 ff       	call   56d652
  e0a3ec:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0a3ef:	39 d0                	cmp    eax,edx
  e0a3f1:	74 07                	je     e0a3fa
  e0a3f3:	b8 01 00 00 00       	mov    eax,0x1
  e0a3f8:	eb 05                	jmp    e0a3ff
  e0a3fa:	b8 00 00 00 00       	mov    eax,0x0
  e0a3ff:	84 c0                	test   al,al
  e0a401:	74 14                	je     e0a417
  e0a403:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  e0a406:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  e0a409:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a40d:	89 ce                	mov    esi,ecx
  e0a40f:	48 89 c7             	mov    rdi,rax
  e0a412:	e8 47 6d 7b ff       	call   5c115e
  e0a417:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a41b:	48 89 c7             	mov    rdi,rax
  e0a41e:	e8 99 a4 6c ff       	call   4d48bc
  e0a423:	89 c3                	mov    ebx,eax
  e0a425:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a429:	48 89 c7             	mov    rdi,rax
  e0a42c:	e8 8b a4 6c ff       	call   4d48bc
  e0a431:	89 da                	mov    edx,ebx
  e0a433:	89 c6                	mov    esi,eax
  e0a435:	48 8b 05 8c 40 08 01 	mov    rax,QWORD PTR [rip+0x108408c]        # 1e8e4c8
  e0a43c:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e0a440:	e8 5f fc 6b ff       	call   4ca0a4
  e0a445:	89 c3                	mov    ebx,eax
  e0a447:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a44b:	48 89 c7             	mov    rdi,rax
  e0a44e:	e8 17 32 76 ff       	call   56d66a
  e0a453:	39 c3                	cmp    ebx,eax
  e0a455:	0f 9c c0             	setl   al
  e0a458:	84 c0                	test   al,al
  e0a45a:	74 5b                	je     e0a4b7
  e0a45c:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  e0a45f:	89 c2                	mov    edx,eax
  e0a461:	c1 e2 10             	shl    edx,0x10
  e0a464:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a467:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  e0a46a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a46e:	48 89 c7             	mov    rdi,rax
  e0a471:	e8 54 fa 6a ff       	call   4b9eca
  e0a476:	89 c2                	mov    edx,eax
  e0a478:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a47c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a483:	00 
  e0a484:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a48b:	00 
  e0a48c:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a493:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a499:	41 89 d8             	mov    r8d,ebx
  e0a49c:	89 d1                	mov    ecx,edx
  e0a49e:	ba ff ff ff ff       	mov    edx,0xffffffff
  e0a4a3:	be 03 00 00 00       	mov    esi,0x3
  e0a4a8:	48 89 c7             	mov    rdi,rax
  e0a4ab:	e8 a2 25 7a ff       	call   5aca52
  e0a4b0:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  e0a4b7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e0a4ba:	48 83 c4 68          	add    rsp,0x68
  e0a4be:	5b                   	pop    rbx
  e0a4bf:	c9                   	leave
  e0a4c0:	c3                   	ret
