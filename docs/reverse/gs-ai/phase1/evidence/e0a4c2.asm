
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e0a4c2:
  e0a4c2:	55                   	push   rbp
  e0a4c3:	48 89 e5             	mov    rbp,rsp
  e0a4c6:	53                   	push   rbx
  e0a4c7:	48 83 ec 68          	sub    rsp,0x68
  e0a4cb:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e0a4cf:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  e0a4d3:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e0a4d7:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e0a4de:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  e0a4e3:	0f 84 d2 00 00 00    	je     e0a5bb
  e0a4e9:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  e0a4ee:	0f 84 c7 00 00 00    	je     e0a5bb
  e0a4f4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0a4f8:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  e0a4fc:	48 8d 4d e0          	lea    rcx,[rbp-0x20]
  e0a500:	48 89 ce             	mov    rsi,rcx
  e0a503:	48 89 c7             	mov    rdi,rax
  e0a506:	e8 7f 57 7f ff       	call   5ffc8a
  e0a50b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a50f:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  e0a513:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  e0a517:	48 89 ce             	mov    rsi,rcx
  e0a51a:	48 89 c7             	mov    rdi,rax
  e0a51d:	e8 68 57 7f ff       	call   5ffc8a
  e0a522:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0a525:	8d 14 00             	lea    edx,[rax+rax*1]
  e0a528:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e0a52b:	89 d1                	mov    ecx,edx
  e0a52d:	29 c1                	sub    ecx,eax
  e0a52f:	89 c8                	mov    eax,ecx
  e0a531:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e0a534:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a537:	8d 14 00             	lea    edx,[rax+rax*1]
  e0a53a:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0a53d:	89 d1                	mov    ecx,edx
  e0a53f:	29 c1                	sub    ecx,eax
  e0a541:	89 c8                	mov    eax,ecx
  e0a543:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e0a546:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e0a549:	39 45 e8             	cmp    DWORD PTR [rbp-0x18],eax
  e0a54c:	7e 09                	jle    e0a557
  e0a54e:	81 45 e8 c8 00 00 00 	add    DWORD PTR [rbp-0x18],0xc8
  e0a555:	eb 07                	jmp    e0a55e
  e0a557:	81 6d e8 c8 00 00 00 	sub    DWORD PTR [rbp-0x18],0xc8
  e0a55e:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e0a561:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  e0a564:	7e 09                	jle    e0a56f
  e0a566:	81 45 ec c8 00 00 00 	add    DWORD PTR [rbp-0x14],0xc8
  e0a56d:	eb 07                	jmp    e0a576
  e0a56f:	81 6d ec c8 00 00 00 	sub    DWORD PTR [rbp-0x14],0xc8
  e0a576:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a57a:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  e0a57d:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  e0a580:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e0a583:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  e0a587:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  e0a58e:	00 
  e0a58f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  e0a596:	00 
  e0a597:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  e0a59e:	41 b9 00 00 00 00    	mov    r9d,0x0
  e0a5a4:	41 89 d8             	mov    r8d,ebx
  e0a5a7:	be 02 00 00 00       	mov    esi,0x2
  e0a5ac:	48 89 c7             	mov    rdi,rax
  e0a5af:	e8 9e 24 7a ff       	call   5aca52
  e0a5b4:	c7 45 e4 01 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x1
  e0a5bb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e0a5be:	48 83 c4 68          	add    rsp,0x68
  e0a5c2:	5b                   	pop    rbx
  e0a5c3:	c9                   	leave
  e0a5c4:	c3                   	ret
