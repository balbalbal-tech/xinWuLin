
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006494b0:
  6494b0:	55                   	push   rbp
  6494b1:	48 89 e5             	mov    rbp,rsp
  6494b4:	53                   	push   rbx
  6494b5:	48 83 ec 48          	sub    rsp,0x48
  6494b9:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  6494bd:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  6494c1:	89 d0                	mov    eax,edx
  6494c3:	89 4d b8             	mov    DWORD PTR [rbp-0x48],ecx
  6494c6:	44 89 45 b4          	mov    DWORD PTR [rbp-0x4c],r8d
  6494ca:	44 89 4d b0          	mov    DWORD PTR [rbp-0x50],r9d
  6494ce:	88 45 bc             	mov    BYTE PTR [rbp-0x44],al
  6494d1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494d5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6494d8:	48 83 c0 10          	add    rax,0x10
  6494dc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6494df:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  6494e3:	48 89 d7             	mov    rdi,rdx
  6494e6:	ff d0                	call   rax
  6494e8:	85 c0                	test   eax,eax
  6494ea:	0f 95 c0             	setne  al
  6494ed:	84 c0                	test   al,al
  6494ef:	74 0a                	je     6494fb
  6494f1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494f5:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6494f9:	eb 46                	jmp    649541
  6494fb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6494ff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649502:	48 83 c0 08          	add    rax,0x8
  649506:	48 8b 00             	mov    rax,QWORD PTR [rax]
  649509:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  64950d:	48 89 d7             	mov    rdi,rdx
  649510:	ff d0                	call   rax
  649512:	85 c0                	test   eax,eax
  649514:	0f 95 c0             	setne  al
  649517:	84 c0                	test   al,al
  649519:	74 7c                	je     649597
  64951b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  64951f:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  649525:	48 8b 05 9c 4f 84 01 	mov    rax,QWORD PTR [rip+0x1844f9c]        # 1e8e4c8
  64952c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  649533:	89 d6                	mov    esi,edx
  649535:	48 89 c7             	mov    rdi,rax
  649538:	e8 f1 1e e7 ff       	call   4bb42e
  64953d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  649541:	c6 45 d0 27          	mov    BYTE PTR [rbp-0x30],0x27
  649545:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  649549:	48 89 c7             	mov    rdi,rax
  64954c:	e8 79 09 e7 ff       	call   4b9eca
  649551:	89 45 d5             	mov    DWORD PTR [rbp-0x2b],eax
  649554:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  649557:	88 45 e6             	mov    BYTE PTR [rbp-0x1a],al
  64955a:	0f b6 45 bc          	movzx  eax,BYTE PTR [rbp-0x44]
  64955e:	88 45 d9             	mov    BYTE PTR [rbp-0x27],al
  649561:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  649564:	89 45 da             	mov    DWORD PTR [rbp-0x26],eax
  649567:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  64956a:	89 45 de             	mov    DWORD PTR [rbp-0x22],eax
  64956d:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  649570:	89 45 e2             	mov    DWORD PTR [rbp-0x1e],eax
  649573:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  649577:	48 8d 55 d0          	lea    rdx,[rbp-0x30]
  64957b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  64957f:	41 b8 64 00 00 00    	mov    r8d,0x64
  649585:	b9 17 00 00 00       	mov    ecx,0x17
  64958a:	48 89 de             	mov    rsi,rbx
  64958d:	48 89 c7             	mov    rdi,rax
  649590:	e8 b5 ee ff ff       	call   64844a
  649595:	eb 01                	jmp    649598
  649597:	90                   	nop
  649598:	48 83 c4 48          	add    rsp,0x48
  64959c:	5b                   	pop    rbx
  64959d:	c9                   	leave
  64959e:	c3                   	ret
