
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000078a288:
  78a288:	55                   	push   rbp
  78a289:	48 89 e5             	mov    rbp,rsp
  78a28c:	41 54                	push   r12
  78a28e:	53                   	push   rbx
  78a28f:	48 81 ec 20 04 00 00 	sub    rsp,0x420
  78a296:	48 89 bd e8 fb ff ff 	mov    QWORD PTR [rbp-0x418],rdi
  78a29d:	48 89 b5 e0 fb ff ff 	mov    QWORD PTR [rbp-0x420],rsi
  78a2a4:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a2ab:	48 89 c7             	mov    rdi,rax
  78a2ae:	e8 4b 08 d3 ff       	call   4baafe
  78a2b3:	48 8b 85 e0 fb ff ff 	mov    rax,QWORD PTR [rbp-0x420]
  78a2ba:	ba 00 00 00 00       	mov    edx,0x0
  78a2bf:	be 00 00 00 00       	mov    esi,0x0
  78a2c4:	48 89 c7             	mov    rdi,rax
  78a2c7:	e8 08 fe 7c 00       	call   f5a0d4
  78a2cc:	48 89 c2             	mov    rdx,rax
  78a2cf:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a2d6:	48 89 d6             	mov    rsi,rdx
  78a2d9:	48 89 c7             	mov    rdi,rax
  78a2dc:	e8 ed 07 d3 ff       	call   4baace
  78a2e1:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a2e8:	48 89 c7             	mov    rdi,rax
  78a2eb:	e8 3e 08 d3 ff       	call   4bab2e
  78a2f0:	84 c0                	test   al,al
  78a2f2:	0f 84 0a 1e 00 00    	je     78c102
  78a2f8:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a2ff:	48 89 c7             	mov    rdi,rax
  78a302:	e8 3f 08 d3 ff       	call   4bab46
  78a307:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  78a30a:	48 83 c2 28          	add    rdx,0x28
  78a30e:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  78a311:	48 89 c7             	mov    rdi,rax
  78a314:	ff d2                	call   rdx
  78a316:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  78a319:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  78a320:	e9 a8 1d 00 00       	jmp    78c0cd
  78a325:	48 8d 85 f0 fb ff ff 	lea    rax,[rbp-0x410]
  78a32c:	ba 14 01 00 00       	mov    edx,0x114
  78a331:	be 00 00 00 00       	mov    esi,0x0
  78a336:	48 89 c7             	mov    rdi,rax
  78a339:	e8 2a 0f cc ff       	call   44b268
  78a33e:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a345:	48 89 c7             	mov    rdi,rax
  78a348:	e8 f9 07 d3 ff       	call   4bab46
  78a34d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  78a350:	48 83 c2 38          	add    rdx,0x38
  78a354:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  78a357:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  78a35a:	8d 72 01             	lea    esi,[rdx+0x1]
  78a35d:	48 8d 95 f0 fb ff ff 	lea    rdx,[rbp-0x410]
  78a364:	41 b9 20 00 00 00    	mov    r9d,0x20
  78a36a:	49 89 d0             	mov    r8,rdx
  78a36d:	48 8d 0d 03 4e c6 00 	lea    rcx,[rip+0xc64e03]        # 13ef177
  78a374:	ba 01 00 00 00       	mov    edx,0x1
  78a379:	48 89 c7             	mov    rdi,rax
  78a37c:	ff d3                	call   rbx
  78a37e:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  78a381:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  78a385:	0f 88 34 1d 00 00    	js     78c0bf
  78a38b:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a392:	48 89 c7             	mov    rdi,rax
  78a395:	e8 ac 07 d3 ff       	call   4bab46
  78a39a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  78a39d:	48 83 c2 50          	add    rdx,0x50
  78a3a1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  78a3a4:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  78a3a7:	8d 72 01             	lea    esi,[rdx+0x1]
  78a3aa:	48 8d 95 3c fd ff ff 	lea    rdx,[rbp-0x2c4]
  78a3b1:	49 89 d0             	mov    r8,rdx
  78a3b4:	b9 00 00 00 00       	mov    ecx,0x0
  78a3b9:	ba 02 00 00 00       	mov    edx,0x2
  78a3be:	48 89 c7             	mov    rdi,rax
  78a3c1:	ff d3                	call   rbx
  78a3c3:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  78a3c6:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  78a3ca:	0f 88 f2 1c 00 00    	js     78c0c2
  78a3d0:	8b 85 3c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c4]
  78a3d6:	88 85 40 fd ff ff    	mov    BYTE PTR [rbp-0x2c0],al
  78a3dc:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a3e3:	48 89 c7             	mov    rdi,rax
  78a3e6:	e8 5b 07 d3 ff       	call   4bab46
  78a3eb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  78a3ee:	48 83 c2 50          	add    rdx,0x50
  78a3f2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  78a3f5:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  78a3f8:	8d 72 01             	lea    esi,[rdx+0x1]
  78a3fb:	48 8d 95 3c fd ff ff 	lea    rdx,[rbp-0x2c4]
  78a402:	49 89 d0             	mov    r8,rdx
  78a405:	b9 00 00 00 00       	mov    ecx,0x0
  78a40a:	ba 03 00 00 00       	mov    edx,0x3
  78a40f:	48 89 c7             	mov    rdi,rax
  78a412:	ff d3                	call   rbx
  78a414:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  78a417:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  78a41b:	0f 88 a4 1c 00 00    	js     78c0c5
  78a421:	8b 85 3c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c4]
  78a427:	88 85 41 fd ff ff    	mov    BYTE PTR [rbp-0x2bf],al
  78a42d:	48 8d 85 50 fd ff ff 	lea    rax,[rbp-0x2b0]
  78a434:	48 89 c7             	mov    rdi,rax
  78a437:	e8 0a 07 d3 ff       	call   4bab46
  78a43c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  78a43f:	48 83 c2 50          	add    rdx,0x50
  78a443:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  78a446:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  78a449:	8d 72 01             	lea    esi,[rdx+0x1]
  78a44c:	48 8d 95 3c fd ff ff 	lea    rdx,[rbp-0x2c4]
  78a453:	49 89 d0             	mov    r8,rdx
  78a456:	b9 00 00 00 00       	mov    ecx,0x0
  78a45b:	ba 04 00 00 00       	mov    edx,0x4
  78a460:	48 89 c7             	mov    rdi,rax
  78a463:	ff d3                	call   rbx
  78a465:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  78a468:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  78a46c:	0f 88 56 1c 00 00    	js     78c0c8
  78a472:	8b 85 3c fd ff ff    	mov    eax,DWORD PTR [rbp-0x2c4]
  78a478:	66 89 85 42 fd ff ff 	mov    WORD PTR [rbp-0x2be],ax
