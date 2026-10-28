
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
  e0909a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0909e:	8b 80 64 0f 00 00    	mov    eax,DWORD PTR [rax+0xf64]
  e090a4:	85 c0                	test   eax,eax
  e090a6:	0f 8e 94 00 00 00    	jle    e09140
  e090ac:	48 8b 05 15 54 08 01 	mov    rax,QWORD PTR [rip+0x1085415]        # 1e8e4c8
  e090b3:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e090b6:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e090ba:	8b 80 64 0f 00 00    	mov    eax,DWORD PTR [rax+0xf64]
  e090c0:	89 d1                	mov    ecx,edx
  e090c2:	29 c1                	sub    ecx,eax
  e090c4:	48 8b 05 fd 53 08 01 	mov    rax,QWORD PTR [rip+0x10853fd]        # 1e8e4c8
  e090cb:	8b 90 94 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f94]
  e090d1:	89 d0                	mov    eax,edx
  e090d3:	c1 e0 03             	shl    eax,0x3
  e090d6:	01 d0                	add    eax,edx
  e090d8:	01 c0                	add    eax,eax
  e090da:	39 c1                	cmp    ecx,eax
  e090dc:	7e 62                	jle    e09140
  e090de:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e090e2:	48 05 f8 0e 00 00    	add    rax,0xef8
  e090e8:	48 89 c7             	mov    rdi,rax
  e090eb:	e8 b4 21 78 ff       	call   58b2a4
  e090f0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e090f4:	c7 80 64 0f 00 00 00 	mov    DWORD PTR [rax+0xf64],0x0
  e090fb:	00 00 00 
  e090fe:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09102:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  e09109:	00 00 00 
  e0910c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09110:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  e09117:	00 00 00 
  e0911a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0911e:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  e09125:	00 00 00 
  e09128:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0912c:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  e09133:	00 00 00 
  e09136:	b8 01 00 00 00       	mov    eax,0x1
  e0913b:	e9 f7 09 00 00       	jmp    e09b37
  e09140:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09144:	8b 80 fc 0e 00 00    	mov    eax,DWORD PTR [rax+0xefc]
  e0914a:	85 c0                	test   eax,eax
  e0914c:	0f 84 4c 05 00 00    	je     e0969e
  e09152:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  e09159:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  e09160:	00 
  e09161:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09165:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  e0916c:	48 85 c0             	test   rax,rax
  e0916f:	0f 84 a4 01 00 00    	je     e09319
  e09175:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09179:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  e09180:	83 e0 01             	and    eax,0x1
  e09183:	84 c0                	test   al,al
  e09185:	74 2a                	je     e091b1
  e09187:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0918b:	48 8b 80 a8 00 00 00 	mov    rax,QWORD PTR [rax+0xa8]
  e09192:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09196:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09199:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0919d:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  e091a4:	48 83 e8 01          	sub    rax,0x1
  e091a8:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e091ac:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e091af:	eb 0b                	jmp    e091bc
  e091b1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e091b5:	48 8b 80 a0 00 00 00 	mov    rax,QWORD PTR [rax+0xa0]
  e091bc:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e091c0:	48 8b 92 a8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xa8]
  e091c7:	48 89 d1             	mov    rcx,rdx
  e091ca:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e091ce:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e091d2:	ba 00 00 00 00       	mov    edx,0x0
  e091d7:	48 89 de             	mov    rsi,rbx
  e091da:	48 89 cf             	mov    rdi,rcx
  e091dd:	ff d0                	call   rax
  e091df:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  e091e2:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  e091e6:	0f 8e 2d 01 00 00    	jle    e09319
  e091ec:	48 8b 05 d5 52 08 01 	mov    rax,QWORD PTR [rip+0x10852d5]        # 1e8e4c8
  e091f3:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e091fa:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e091fd:	89 d6                	mov    esi,edx
  e091ff:	48 89 c7             	mov    rdi,rax
  e09202:	e8 27 22 6b ff       	call   4bb42e
  e09207:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e0920b:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e09210:	0f 84 f3 00 00 00    	je     e09309
  e09216:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0921a:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e09221:	0f bf d8             	movsx  ebx,ax
  e09224:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09228:	48 05 c0 01 00 00    	add    rax,0x1c0
  e0922e:	be c0 00 00 00       	mov    esi,0xc0
  e09233:	48 89 c7             	mov    rdi,rax
  e09236:	e8 ff b5 6c ff       	call   4d483a
  e0923b:	39 c3                	cmp    ebx,eax
  e0923d:	7f 44                	jg     e09283
  e0923f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09243:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  e0924a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0924e:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e09255:	66 39 c2             	cmp    dx,ax
  e09258:	7f 29                	jg     e09283
  e0925a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0925e:	48 89 c7             	mov    rdi,rax
  e09261:	e8 88 0c 6b ff       	call   4b9eee
  e09266:	85 c0                	test   eax,eax
  e09268:	75 19                	jne    e09283
  e0926a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0926e:	be 00 40 00 00       	mov    esi,0x4000
  e09273:	48 89 c7             	mov    rdi,rax
  e09276:	e8 67 b6 6c ff       	call   4d48e2
  e0927b:	85 c0                	test   eax,eax
  e0927d:	0f 84 86 00 00 00    	je     e09309
  e09283:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09287:	48 89 c7             	mov    rdi,rax
  e0928a:	e8 8b 79 7c ff       	call   5d0c1a
  e0928f:	85 c0                	test   eax,eax
  e09291:	75 76                	jne    e09309
  e09293:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09297:	be 00 40 00 00       	mov    esi,0x4000
  e0929c:	48 89 c7             	mov    rdi,rax
  e0929f:	e8 3e b6 6c ff       	call   4d48e2
  e092a4:	85 c0                	test   eax,eax
  e092a6:	75 5a                	jne    e09302
  e092a8:	48 8b 05 19 52 08 01 	mov    rax,QWORD PTR [rip+0x1085219]        # 1e8e4c8
  e092af:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e092b2:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e092b6:	8b 80 20 0f 00 00    	mov    eax,DWORD PTR [rax+0xf20]
  e092bc:	89 d1                	mov    ecx,edx
  e092be:	29 c1                	sub    ecx,eax
  e092c0:	48 8b 05 01 52 08 01 	mov    rax,QWORD PTR [rip+0x1085201]        # 1e8e4c8
  e092c7:	8b 90 88 6f 12 00    	mov    edx,DWORD PTR [rax+0x126f88]
  e092cd:	89 d0                	mov    eax,edx
  e092cf:	c1 e0 03             	shl    eax,0x3
  e092d2:	01 d0                	add    eax,edx
  e092d4:	01 c0                	add    eax,eax
  e092d6:	39 c1                	cmp    ecx,eax
  e092d8:	7c 28                	jl     e09302
  e092da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e092de:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e092e2:	48 83 f8 41          	cmp    rax,0x41
  e092e6:	75 21                	jne    e09309
  e092e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e092ec:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  e092f0:	48 85 c0             	test   rax,rax
  e092f3:	74 0d                	je     e09302
  e092f5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e092f9:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e092fd:	48 85 c0             	test   rax,rax
  e09300:	75 07                	jne    e09309
  e09302:	b8 01 00 00 00       	mov    eax,0x1
  e09307:	eb 05                	jmp    e0930e
  e09309:	b8 00 00 00 00       	mov    eax,0x0
  e0930e:	84 c0                	test   al,al
  e09310:	74 07                	je     e09319
  e09312:	c7 45 c4 01 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x1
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
  e0955d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09561:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e09568:	48 85 c0             	test   rax,rax
  e0956b:	0f 84 c1 05 00 00    	je     e09b32
  e09571:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09575:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0957c:	83 e0 01             	and    eax,0x1
  e0957f:	84 c0                	test   al,al
  e09581:	74 2a                	je     e095ad
  e09583:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09587:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  e0958e:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09592:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09595:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09599:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095a0:	48 83 e8 01          	sub    rax,0x1
  e095a4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e095a8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e095ab:	eb 0b                	jmp    e095b8
  e095ad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e095b1:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095b8:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e095bc:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  e095c3:	48 89 d1             	mov    rcx,rdx
  e095c6:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e095ca:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e095ce:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e095d2:	48 89 de             	mov    rsi,rbx
  e095d5:	48 89 cf             	mov    rdi,rcx
  e095d8:	ff d0                	call   rax
  e095da:	e9 53 05 00 00       	jmp    e09b32
  e095df:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e095e3:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095ea:	48 85 c0             	test   rax,rax
  e095ed:	0f 84 3f 05 00 00    	je     e09b32
  e095f3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e095f7:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e095fe:	83 e0 01             	and    eax,0x1
  e09601:	84 c0                	test   al,al
  e09603:	74 2a                	je     e0962f
  e09605:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09609:	48 8b 80 c8 00 00 00 	mov    rax,QWORD PTR [rax+0xc8]
  e09610:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09614:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09617:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0961b:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e09622:	48 83 e8 01          	sub    rax,0x1
  e09626:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e0962a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e0962d:	eb 0b                	jmp    e0963a
  e0962f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09633:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  e0963a:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e0963e:	48 8b 92 c8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc8]
  e09645:	48 89 d1             	mov    rcx,rdx
  e09648:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e0964c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e09650:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e09654:	48 89 de             	mov    rsi,rbx
  e09657:	48 89 cf             	mov    rdi,rcx
  e0965a:	ff d0                	call   rax
  e0965c:	e9 d1 04 00 00       	jmp    e09b32
  e09661:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09665:	c7 80 fc 0e 00 00 00 	mov    DWORD PTR [rax+0xefc],0x0
  e0966c:	00 00 00 
  e0966f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09673:	c7 80 00 0f 00 00 00 	mov    DWORD PTR [rax+0xf00],0x0
  e0967a:	00 00 00 
  e0967d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09681:	c7 80 24 0f 00 00 01 	mov    DWORD PTR [rax+0xf24],0x1
  e09688:	00 00 00 
  e0968b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0968f:	c7 80 5c 0f 00 00 00 	mov    DWORD PTR [rax+0xf5c],0x0
  e09696:	00 00 00 
  e09699:	e9 94 04 00 00       	jmp    e09b32
  e0969e:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e096a2:	8b 80 08 0f 00 00    	mov    eax,DWORD PTR [rax+0xf08]
  e096a8:	85 c0                	test   eax,eax
  e096aa:	0f 8e e8 00 00 00    	jle    e09798
  e096b0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e096b4:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  e096bb:	48 85 c0             	test   rax,rax
  e096be:	74 3f                	je     e096ff
  e096c0:	48 8b 05 59 2c 08 01 	mov    rax,QWORD PTR [rip+0x1082c59]        # 1e8c320
  e096c7:	48 89 c7             	mov    rdi,rax
  e096ca:	e8 43 8d 6e ff       	call   4f2412
  e096cf:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e096d3:	8b 92 08 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf08]
  e096d9:	48 63 d2             	movsxd rdx,edx
  e096dc:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  e096e3:	48 01 d0             	add    rax,rdx
  e096e6:	8b 00                	mov    eax,DWORD PTR [rax]
  e096e8:	89 c2                	mov    edx,eax
  e096ea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e096ee:	8b 80 04 0f 00 00    	mov    eax,DWORD PTR [rax+0xf04]
  e096f4:	39 c2                	cmp    edx,eax
  e096f6:	75 07                	jne    e096ff
  e096f8:	b8 01 00 00 00       	mov    eax,0x1
  e096fd:	eb 05                	jmp    e09704
  e096ff:	b8 00 00 00 00       	mov    eax,0x0
  e09704:	84 c0                	test   al,al
  e09706:	74 6f                	je     e09777
  e09708:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0970c:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  e09713:	83 e0 01             	and    eax,0x1
  e09716:	84 c0                	test   al,al
  e09718:	74 2a                	je     e09744
  e0971a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0971e:	48 8b 80 98 00 00 00 	mov    rax,QWORD PTR [rax+0x98]
  e09725:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09729:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e0972c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09730:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  e09737:	48 83 e8 01          	sub    rax,0x1
  e0973b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e0973f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09742:	eb 0b                	jmp    e0974f
  e09744:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09748:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  e0974f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e09753:	48 8b 92 98 00 00 00 	mov    rdx,QWORD PTR [rdx+0x98]
  e0975a:	48 89 d1             	mov    rcx,rdx
  e0975d:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e09761:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e09765:	ba 00 00 00 00       	mov    edx,0x0
  e0976a:	48 89 de             	mov    rsi,rbx
  e0976d:	48 89 cf             	mov    rdi,rcx
  e09770:	ff d0                	call   rax
  e09772:	e9 bb 03 00 00       	jmp    e09b32
  e09777:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0977b:	c7 80 08 0f 00 00 00 	mov    DWORD PTR [rax+0xf08],0x0
  e09782:	00 00 00 
  e09785:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09789:	c7 80 04 0f 00 00 00 	mov    DWORD PTR [rax+0xf04],0x0
  e09790:	00 00 00 
  e09793:	e9 9a 03 00 00       	jmp    e09b32
  e09798:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0979c:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  e097a0:	48 85 c0             	test   rax,rax
  e097a3:	74 6b                	je     e09810
  e097a5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e097a9:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  e097ad:	83 e0 01             	and    eax,0x1
  e097b0:	84 c0                	test   al,al
  e097b2:	74 24                	je     e097d8
  e097b4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e097b8:	48 8b 40 68          	mov    rax,QWORD PTR [rax+0x68]
  e097bc:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e097c0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e097c3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e097c7:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  e097cb:	48 83 e8 01          	sub    rax,0x1
  e097cf:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e097d3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e097d6:	eb 08                	jmp    e097e0
  e097d8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e097dc:	48 8b 40 60          	mov    rax,QWORD PTR [rax+0x60]
  e097e0:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e097e4:	48 8b 52 68          	mov    rdx,QWORD PTR [rdx+0x68]
  e097e8:	48 89 d1             	mov    rcx,rdx
  e097eb:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e097ef:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e097f3:	ba 00 00 00 00       	mov    edx,0x0
  e097f8:	48 89 de             	mov    rsi,rbx
  e097fb:	48 89 cf             	mov    rdi,rcx
  e097fe:	ff d0                	call   rax
  e09800:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  e09803:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  e09807:	74 07                	je     e09810
  e09809:	b8 01 00 00 00       	mov    eax,0x1
  e0980e:	eb 05                	jmp    e09815
  e09810:	b8 00 00 00 00       	mov    eax,0x0
  e09815:	84 c0                	test   al,al
  e09817:	74 3f                	je     e09858
  e09819:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0981d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e09820:	89 90 08 0f 00 00    	mov    DWORD PTR [rax+0xf08],edx
  e09826:	48 8b 05 f3 2a 08 01 	mov    rax,QWORD PTR [rip+0x1082af3]        # 1e8c320
  e0982d:	48 89 c7             	mov    rdi,rax
  e09830:	e8 dd 8b 6e ff       	call   4f2412
  e09835:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e09838:	48 63 d2             	movsxd rdx,edx
  e0983b:	48 69 d2 f4 00 00 00 	imul   rdx,rdx,0xf4
  e09842:	48 01 d0             	add    rax,rdx
  e09845:	8b 00                	mov    eax,DWORD PTR [rax]
  e09847:	89 c2                	mov    edx,eax
  e09849:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0984d:	89 90 04 0f 00 00    	mov    DWORD PTR [rax+0xf04],edx
  e09853:	e9 da 02 00 00       	jmp    e09b32
  e09858:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0985c:	48 8b 40 70          	mov    rax,QWORD PTR [rax+0x70]
  e09860:	48 85 c0             	test   rax,rax
  e09863:	74 6b                	je     e098d0
  e09865:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09869:	48 8b 40 70          	mov    rax,QWORD PTR [rax+0x70]
  e0986d:	83 e0 01             	and    eax,0x1
  e09870:	84 c0                	test   al,al
  e09872:	74 24                	je     e09898
  e09874:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09878:	48 8b 40 78          	mov    rax,QWORD PTR [rax+0x78]
  e0987c:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09880:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09883:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09887:	48 8b 40 70          	mov    rax,QWORD PTR [rax+0x70]
  e0988b:	48 83 e8 01          	sub    rax,0x1
  e0988f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e09893:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09896:	eb 08                	jmp    e098a0
  e09898:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0989c:	48 8b 40 70          	mov    rax,QWORD PTR [rax+0x70]
  e098a0:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e098a4:	48 8b 52 78          	mov    rdx,QWORD PTR [rdx+0x78]
  e098a8:	48 89 d1             	mov    rcx,rdx
  e098ab:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e098af:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e098b3:	ba 00 00 00 00       	mov    edx,0x0
  e098b8:	48 89 de             	mov    rsi,rbx
  e098bb:	48 89 cf             	mov    rdi,rcx
  e098be:	ff d0                	call   rax
  e098c0:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  e098c3:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  e098c7:	74 07                	je     e098d0
  e098c9:	b8 01 00 00 00       	mov    eax,0x1
  e098ce:	eb 05                	jmp    e098d5
  e098d0:	b8 00 00 00 00       	mov    eax,0x0
  e098d5:	84 c0                	test   al,al
  e098d7:	74 52                	je     e0992b
  e098d9:	48 8b 05 e8 4b 08 01 	mov    rax,QWORD PTR [rip+0x1084be8]        # 1e8e4c8
  e098e0:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e098e7:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e098ea:	89 d6                	mov    esi,edx
  e098ec:	48 89 c7             	mov    rdi,rax
  e098ef:	e8 3a 1b 6b ff       	call   4bb42e
  e098f4:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  e098f8:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e098fd:	0f 84 2f 02 00 00    	je     e09b32
  e09903:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e09907:	48 89 c7             	mov    rdi,rax
  e0990a:	e8 bb 05 6b ff       	call   4b9eca
  e0990f:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e09913:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  e09919:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e0991d:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e09920:	89 90 00 0f 00 00    	mov    DWORD PTR [rax+0xf00],edx
  e09926:	e9 07 02 00 00       	jmp    e09b32
  e0992b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0992f:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  e09933:	48 85 c0             	test   rax,rax
  e09936:	74 6b                	je     e099a3
  e09938:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0993c:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  e09940:	83 e0 01             	and    eax,0x1
  e09943:	84 c0                	test   al,al
  e09945:	74 24                	je     e0996b
  e09947:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0994b:	48 8b 40 58          	mov    rax,QWORD PTR [rax+0x58]
  e0994f:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09953:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09956:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0995a:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  e0995e:	48 83 e8 01          	sub    rax,0x1
  e09962:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e09966:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09969:	eb 08                	jmp    e09973
  e0996b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e0996f:	48 8b 40 50          	mov    rax,QWORD PTR [rax+0x50]
  e09973:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e09977:	48 8b 52 58          	mov    rdx,QWORD PTR [rdx+0x58]
  e0997b:	48 89 d1             	mov    rcx,rdx
  e0997e:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e09982:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e09986:	ba 00 00 00 00       	mov    edx,0x0
  e0998b:	48 89 de             	mov    rsi,rbx
  e0998e:	48 89 cf             	mov    rdi,rcx
  e09991:	ff d0                	call   rax
  e09993:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  e09996:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  e0999a:	74 07                	je     e099a3
  e0999c:	b8 01 00 00 00       	mov    eax,0x1
  e099a1:	eb 05                	jmp    e099a8
  e099a3:	b8 00 00 00 00       	mov    eax,0x0
  e099a8:	84 c0                	test   al,al
  e099aa:	0f 84 08 01 00 00    	je     e09ab8
  e099b0:	48 8b 05 11 4b 08 01 	mov    rax,QWORD PTR [rip+0x1084b11]        # 1e8e4c8
  e099b7:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e099be:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e099c1:	89 d6                	mov    esi,edx
  e099c3:	48 89 c7             	mov    rdi,rax
  e099c6:	e8 63 1a 6b ff       	call   4bb42e
  e099cb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e099cf:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  e099d4:	0f 84 8a 00 00 00    	je     e09a64
  e099da:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e099de:	48 89 c7             	mov    rdi,rax
  e099e1:	e8 d6 ae 6c ff       	call   4d48bc
  e099e6:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e099e9:	89 c6                	mov    esi,eax
  e099eb:	48 8b 05 d6 4a 08 01 	mov    rax,QWORD PTR [rip+0x1084ad6]        # 1e8e4c8
  e099f2:	48 8d 78 28          	lea    rdi,[rax+0x28]
  e099f6:	e8 a9 06 6c ff       	call   4ca0a4
  e099fb:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e099ff:	8b 92 10 0f 00 00    	mov    edx,DWORD PTR [rdx+0xf10]
  e09a05:	39 d0                	cmp    eax,edx
  e09a07:	7d 5b                	jge    e09a64
  e09a09:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09a0d:	48 89 c7             	mov    rdi,rax
  e09a10:	e8 d9 04 6b ff       	call   4b9eee
  e09a15:	85 c0                	test   eax,eax
  e09a17:	75 44                	jne    e09a5d
  e09a19:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09a1d:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e09a24:	0f bf d8             	movsx  ebx,ax
  e09a27:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09a2b:	48 05 c0 01 00 00    	add    rax,0x1c0
  e09a31:	be c0 00 00 00       	mov    esi,0xc0
  e09a36:	48 89 c7             	mov    rdi,rax
  e09a39:	e8 fc ad 6c ff       	call   4d483a
  e09a3e:	39 c3                	cmp    ebx,eax
  e09a40:	7f 1b                	jg     e09a5d
  e09a42:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09a46:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  e09a4d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09a51:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  e09a58:	66 39 c2             	cmp    dx,ax
  e09a5b:	7e 07                	jle    e09a64
  e09a5d:	b8 01 00 00 00       	mov    eax,0x1
  e09a62:	eb 05                	jmp    e09a69
  e09a64:	b8 00 00 00 00       	mov    eax,0x0
  e09a69:	84 c0                	test   al,al
  e09a6b:	0f 84 c1 00 00 00    	je     e09b32
  e09a71:	48 8b 05 50 4a 08 01 	mov    rax,QWORD PTR [rip+0x1084a50]        # 1e8e4c8
  e09a78:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e09a7b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09a7f:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e09a85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e09a89:	48 89 c7             	mov    rdi,rax
  e09a8c:	e8 39 04 6b ff       	call   4b9eca
  e09a91:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e09a95:	89 82 fc 0e 00 00    	mov    DWORD PTR [rdx+0xefc],eax
  e09a9b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09a9f:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  e09aa2:	89 90 00 0f 00 00    	mov    DWORD PTR [rax+0xf00],edx
  e09aa8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e09aac:	c7 80 24 0f 00 00 00 	mov    DWORD PTR [rax+0xf24],0x0
  e09ab3:	00 00 00 
  e09ab6:	eb 7a                	jmp    e09b32
  e09ab8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09abc:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  e09ac3:	48 85 c0             	test   rax,rax
  e09ac6:	74 6a                	je     e09b32
  e09ac8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09acc:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  e09ad3:	83 e0 01             	and    eax,0x1
  e09ad6:	84 c0                	test   al,al
  e09ad8:	74 2a                	je     e09b04
  e09ada:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09ade:	48 8b 80 b8 00 00 00 	mov    rax,QWORD PTR [rax+0xb8]
  e09ae5:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  e09ae9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09aec:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09af0:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  e09af7:	48 83 e8 01          	sub    rax,0x1
  e09afb:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e09aff:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09b02:	eb 0b                	jmp    e09b0f
  e09b04:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e09b08:	48 8b 80 b0 00 00 00 	mov    rax,QWORD PTR [rax+0xb0]
  e09b0f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e09b13:	48 8b 92 b8 00 00 00 	mov    rdx,QWORD PTR [rdx+0xb8]
  e09b1a:	48 89 d1             	mov    rcx,rdx
  e09b1d:	48 03 4d a8          	add    rcx,QWORD PTR [rbp-0x58]
  e09b21:	48 8b 5d b8          	mov    rbx,QWORD PTR [rbp-0x48]
  e09b25:	ba 00 00 00 00       	mov    edx,0x0
  e09b2a:	48 89 de             	mov    rsi,rbx
  e09b2d:	48 89 cf             	mov    rdi,rcx
  e09b30:	ff d0                	call   rax
  e09b32:	b8 01 00 00 00       	mov    eax,0x1
  e09b37:	48 83 c4 48          	add    rsp,0x48
  e09b3b:	5b                   	pop    rbx
  e09b3c:	41 5c                	pop    r12
  e09b3e:	41 5d                	pop    r13
  e09b40:	c9                   	leave
  e09b41:	c3                   	ret
