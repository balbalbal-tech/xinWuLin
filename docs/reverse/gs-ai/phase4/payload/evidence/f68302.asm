
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f68302:
  f68302:	55                   	push   rbp
  f68303:	48 89 e5             	mov    rbp,rsp
  f68306:	48 83 ec 30          	sub    rsp,0x30
  f6830a:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  f6830e:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  f68311:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f68315:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f68319:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  f6831d:	48 89 c6             	mov    rsi,rax
  f68320:	48 89 d7             	mov    rdi,rdx
  f68323:	e8 ae 06 00 00       	call   f689d6
  f68328:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f6832c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f68330:	48 83 c0 08          	add    rax,0x8
  f68334:	48 89 c7             	mov    rdi,rax
  f68337:	e8 06 06 00 00       	call   f68942
  f6833c:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f68340:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  f68344:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f68348:	48 89 d6             	mov    rsi,rdx
  f6834b:	48 89 c7             	mov    rdi,rax
  f6834e:	e8 09 06 00 00       	call   f6895c
  f68353:	84 c0                	test   al,al
  f68355:	0f 84 88 00 00 00    	je     f683e3
  f6835b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f6835f:	48 89 c7             	mov    rdi,rax
  f68362:	e8 3f 06 00 00       	call   f689a6
  f68367:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  f6836b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f6836f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f68374:	74 6d                	je     f683e3
  f68376:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f6837a:	48 89 c7             	mov    rdi,rax
  f6837d:	e8 c6 03 00 00       	call   f68748
  f68382:	85 c0                	test   eax,eax
  f68384:	0f 94 c0             	sete   al
  f68387:	84 c0                	test   al,al
  f68389:	74 52                	je     f683dd
  f6838b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f6838f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68392:	48 83 c0 20          	add    rax,0x20
  f68396:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f68399:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f6839d:	48 89 d7             	mov    rdi,rdx
  f683a0:	ff d0                	call   rax
  f683a2:	85 c0                	test   eax,eax
  f683a4:	0f 94 c0             	sete   al
  f683a7:	84 c0                	test   al,al
  f683a9:	74 32                	je     f683dd
  f683ab:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f683af:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f683b2:	48 83 c0 50          	add    rax,0x50
  f683b6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f683b9:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  f683bd:	48 89 d7             	mov    rdi,rdx
  f683c0:	ff d0                	call   rax
  f683c2:	48 89 c6             	mov    rsi,rax
  f683c5:	48 8d 3d dc 46 61 00 	lea    rdi,[rip+0x6146dc]        # 157caa8
  f683cc:	b8 00 00 00 00       	mov    eax,0x0
  f683d1:	e8 92 2a 4e ff       	call   44ae68
  f683d6:	b8 00 00 00 00       	mov    eax,0x0
  f683db:	eb 0b                	jmp    f683e8
  f683dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f683e1:	eb 05                	jmp    f683e8
  f683e3:	b8 00 00 00 00       	mov    eax,0x0
  f683e8:	c9                   	leave
  f683e9:	c3                   	ret
