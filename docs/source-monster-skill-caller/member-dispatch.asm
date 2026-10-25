
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09052:
  e09052:	55                   	push   rbp
  e09053:	48 89 e5             	mov    rbp,rsp
  e09056:	41 55                	push   r13
  e09058:	41 54                	push   r12
  e0905a:	53                   	push   rbx
  e0905b:	48 83 ec 48          	sub    rsp,0x48
  e0905f:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  e09063:	48 89 75 a0          	mov    QWORD PTR [rbp-0x60],rsi
  e09067:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  e0906b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0906e:	48 83 c0 10          	add    rax,0x10
  e09072:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09075:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  e09079:	48 89 d7             	mov    rdi,rdx
  e0907c:	ff d0                	call   rax
  e0907e:	85 c0                	test   eax,eax
  e09080:	0f 95 c0             	setne  al
  e09083:	84 c0                	test   al,al
  e09085:	0f 84 a7 0a 00 00    	je     e09b32
  e0908b:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  e09092:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  e09096:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e09319:
  e09319:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  e0931d:	0f 84 3e 03 00 00    	je     e09661
  e09323:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09327:	be 05 00 00 00       	mov    esi,0x5
  e0932c:	48 89 c7             	mov    rdi,rax
  e0932f:	e8 d2 b5 6c ff       	call   4d4906
  e09334:	85 c0                	test   eax,eax
  e09336:	0f 95 c0             	setne  al
  e09339:	84 c0                	test   al,al
  e0933b:	0f 84 82 00 00 00    	je     e093c3
  e09341:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09345:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  e0934c:	48 85 c0             	test   rax,rax
  e0934f:	0f 84 dd 07 00 00    	je     e09b32
  e09355:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09359:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  e09360:	83 e0 01             	and    eax,0x1
  e09363:	84 c0                	test   al,al
  e09365:	74 2a                	je     e09391
  e09367:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0936b:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  e09372:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09376:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09379:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0937d:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  e09384:	48 83 e8 01          	sub    rax,0x1
  e09388:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e0938c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0938f:	eb 0b                	jmp    e0939c
  e09391:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09395:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  e0939c:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e093a0:	48 8b 92 88 00 00 00 	mov    rdx,QWORD PTR [rdx+0x88]
  e093a7:	48 89 d1             	mov    rcx,rdx
  e093aa:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e093ae:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e093b2:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e093b6:	48 89 de             	mov    rsi,rbx
  e093b9:	48 89 cf             	mov    rdi,rcx
  e093bc:	ff d0                	call   rax
  e093be:	e9 6f 07 00 00       	jmp    e09b32
  e093c3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e093c7:	be 08 00 00 00       	mov    esi,0x8
  e093cc:	48 89 c7             	mov    rdi,rax
  e093cf:	e8 0e b5 6c ff       	call   4d48e2
  e093d4:	85 c0                	test   eax,eax
  e093d6:	0f 95 c0             	setne  al
  e093d9:	84 c0                	test   al,al
  e093db:	74 3d                	je     e0941a
  e093dd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e093e1:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  e093e8:	00 00 00 
  e093eb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e093ef:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  e093f6:	00 00 00 
  e093f9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e093fd:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  e09404:	00 00 00 
  e09407:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0940b:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  e09412:	00 00 00 
  e09415:	e9 18 07 00 00       	jmp    e09b32
  e0941a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0941e:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e09422:	48 85 c0             	test   rax,rax
  e09425:	74 77                	je     e0949e
  e09427:	48 8b 05 3a 4b 08 01 	mov    rax,QWORD PTR [rip+0x1084b3a]        # 1e8df68
  e0942e:	48 89 c7             	mov    rdi,rax
  e09431:	e8 54 b6 6c ff       	call   4d4a8a
  e09436:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e0943a:	8b 92 1c 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf1c]
  e09440:	41 89 c5             	mov    r13d,eax
  e09443:	41 29 d5             	sub    r13d,edx
  e09446:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0944a:	8b 98 18 0f 00 00    	mov    ebx,DWORD PTR [rax+0xf18]
  e09450:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09454:	44 8b a0 18 0f 00 00 	mov    r12d,DWORD PTR [rax+0xf18]
  e0945b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0945f:	48 05 c0 01 00 00    	add    rax,0x1c0
  e09465:	be 2f 00 00 00       	mov    esi,0x2f
  e0946a:	48 89 c7             	mov    rdi,rax
  e0946d:	e8 c8 b3 6c ff       	call   4d483a
  e09472:	44 89 e1             	mov    ecx,r12d
  e09475:	0f af c8             	imul   ecx,eax
  e09478:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  e0947d:	89 c8                	mov    eax,ecx
  e0947f:	f7 ea                	imul   edx
  e09481:	c1 fa 05             	sar    edx,0x5
  e09484:	89 c8                	mov    eax,ecx
  e09486:	c1 f8 1f             	sar    eax,0x1f
  e09489:	89 d1                	mov    ecx,edx
  e0948b:	29 c1                	sub    ecx,eax
  e0948d:	89 c8                	mov    eax,ecx
  e0948f:	8d 04 03             	lea    eax,[rbx+rax*1]
  e09492:	41 39 c5             	cmp    r13d,eax
  e09495:	7e 07                	jle    e0949e
  e09497:	b8 01 00 00 00       	mov    eax,0x1
  e0949c:	eb 05                	jmp    e094a3
  e0949e:	b8 00 00 00 00       	mov    eax,0x0
  e094a3:	84 c0                	test   al,al
  e094a5:	0f 84 34 01 00 00    	je     e095df
  e094ab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e094af:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e094b3:	83 e0 01             	and    eax,0x1
  e094b6:	84 c0                	test   al,al
  e094b8:	74 24                	je     e094de
  e094ba:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e094be:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  e094c2:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e094c6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e094c9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e094cd:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e094d1:	48 83 e8 01          	sub    rax,0x1
  e094d5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e094d9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e094dc:	eb 08                	jmp    e094e6
  e094de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e094e2:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e094e6:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e094ea:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  e094ee:	48 89 d1             	mov    rcx,rdx
  e094f1:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e094f5:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e094f9:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e094fd:	48 89 de             	mov    rsi,rbx
  e09500:	48 89 cf             	mov    rdi,rcx
  e09503:	ff d0                	call   rax
  e09505:	85 c0                	test   eax,eax
  e09507:	0f 95 c0             	setne  al
  e0950a:	84 c0                	test   al,al
  e0950c:	74 4f                	je     e0955d
  e0950e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09512:	c7 80 68 0f 00 00 00 	mov    DWORD PTR [rax+0xf68],0x0
  e09519:	00 00 00 
  e0951c:	48 8b 05 a5 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084fa5]        # 1e8e4c8
  e09523:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09526:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0952a:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e09530:	48 8b 05 91 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084f91]        # 1e8e4c8
  e09537:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0953a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0953e:	89 90 1c 0f 00 00    	mov    DWORD PTR [rax+0xf1c],edx
  e09544:	48 8b 05 7d 4f 08 01 	mov    rax,QWORD PTR [rip+0x1084f7d]        # 1e8e4c8
  e0954b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e0954e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09552:	89 90 60 0f 00 00    	mov    DWORD PTR [rax+0xf60],edx
  e09558:	e9 d5 05 00 00       	jmp    e09b32
