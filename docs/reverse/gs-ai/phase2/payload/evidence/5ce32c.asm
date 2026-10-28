
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ce32c:
  5ce32c:	55                   	push   rbp
  5ce32d:	48 89 e5             	mov    rbp,rsp
  5ce330:	53                   	push   rbx
  5ce331:	48 83 ec 38          	sub    rsp,0x38
  5ce335:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5ce339:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce33d:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5ce343:	83 f8 07             	cmp    eax,0x7
  5ce346:	74 0a                	je     5ce352
  5ce348:	b8 00 00 00 00       	mov    eax,0x0
  5ce34d:	e9 16 01 00 00       	jmp    5ce468
  5ce352:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce356:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ce35d:	0f be d0             	movsx  edx,al
  5ce360:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce364:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ce36b:	98                   	cwde
  5ce36c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5ce372:	b9 00 00 00 00       	mov    ecx,0x0
  5ce377:	89 c6                	mov    esi,eax
  5ce379:	48 8b 05 a0 f5 8b 01 	mov    rax,QWORD PTR [rip+0x18bf5a0]        # 1e8d920
  5ce380:	48 89 c7             	mov    rdi,rax
  5ce383:	e8 b8 1d 0f 00       	call   6c0140
  5ce388:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5ce38c:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5ce391:	75 0a                	jne    5ce39d
  5ce393:	b8 00 00 00 00       	mov    eax,0x0
  5ce398:	e9 cb 00 00 00       	jmp    5ce468
  5ce39d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5ce3a1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ce3a4:	48 83 c0 20          	add    rax,0x20
  5ce3a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5ce3ab:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5ce3af:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5ce3b6:	0f be d2             	movsx  edx,dl
  5ce3b9:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  5ce3bd:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  5ce3c1:	be 10 00 00 00       	mov    esi,0x10
  5ce3c6:	48 89 df             	mov    rdi,rbx
  5ce3c9:	ff d0                	call   rax
  5ce3cb:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ce3ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce3d2:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  5ce3d8:	85 c0                	test   eax,eax
  5ce3da:	7e 20                	jle    5ce3fc
  5ce3dc:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5ce3df:	6b c0 64             	imul   eax,eax,0x64
  5ce3e2:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  5ce3e6:	8b 92 98 13 00 00    	mov    edx,DWORD PTR [rdx+0x1398]
  5ce3ec:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  5ce3ef:	89 c2                	mov    edx,eax
  5ce3f1:	c1 fa 1f             	sar    edx,0x1f
  5ce3f4:	f7 7d cc             	idiv   DWORD PTR [rbp-0x34]
  5ce3f7:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5ce3fa:	eb 07                	jmp    5ce403
  5ce3fc:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5ce403:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce407:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5ce40a:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5ce410:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce414:	8b 90 ac 18 00 00    	mov    edx,DWORD PTR [rax+0x18ac]
  5ce41a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce41e:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5ce424:	89 d1                	mov    ecx,edx
  5ce426:	29 c1                	sub    ecx,eax
  5ce428:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce42c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5ce433:	0f be d0             	movsx  edx,al
  5ce436:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ce43a:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5ce441:	98                   	cwde
  5ce442:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  5ce446:	48 81 c3 d8 14 00 00 	add    rbx,0x14d8
  5ce44d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5ce453:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ce459:	89 c6                	mov    esi,eax
  5ce45b:	48 89 df             	mov    rdi,rbx
  5ce45e:	e8 bb 5d 0e 00       	call   6b421e
  5ce463:	b8 01 00 00 00       	mov    eax,0x1
  5ce468:	48 83 c4 38          	add    rsp,0x38
  5ce46c:	5b                   	pop    rbx
  5ce46d:	c9                   	leave
  5ce46e:	c3                   	ret
