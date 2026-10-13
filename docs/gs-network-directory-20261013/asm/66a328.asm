
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066a328:
  66a328:	55                   	push   rbp
  66a329:	48 89 e5             	mov    rbp,rsp
  66a32c:	48 83 ec 40          	sub    rsp,0x40
  66a330:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  66a334:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  66a337:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  66a33b:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  66a33e:	48 8b 05 83 41 82 01 	mov    rax,QWORD PTR [rip+0x1824183]        # 1e8e4c8
  66a345:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66a34c:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66a34f:	89 d6                	mov    esi,edx
  66a351:	48 89 c7             	mov    rdi,rax
  66a354:	e8 e3 ab e6 ff       	call   4d4f3c
  66a359:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66a35d:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66a362:	74 60                	je     66a3c4
  66a364:	48 8b 05 5d 41 82 01 	mov    rax,QWORD PTR [rip+0x182415d]        # 1e8e4c8
  66a36b:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  66a36e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a372:	8b 80 a4 71 08 00    	mov    eax,DWORD PTR [rax+0x871a4]
  66a378:	89 d1                	mov    ecx,edx
  66a37a:	29 c1                	sub    ecx,eax
  66a37c:	89 c8                	mov    eax,ecx
  66a37e:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  66a381:	83 7d f4 2c          	cmp    DWORD PTR [rbp-0xc],0x2c
  66a385:	7e 2f                	jle    66a3b6
  66a387:	81 7d f4 87 00 00 00 	cmp    DWORD PTR [rbp-0xc],0x87
  66a38e:	7f 26                	jg     66a3b6
  66a390:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66a394:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66a398:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  66a39c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a3a0:	48 89 c6             	mov    rsi,rax
  66a3a3:	48 8b 05 1e 41 82 01 	mov    rax,QWORD PTR [rip+0x182411e]        # 1e8e4c8
  66a3aa:	48 8d b8 28 e7 12 00 	lea    rdi,[rax+0x12e728]
  66a3b1:	e8 74 99 38 00       	call   9f3d2a
  66a3b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66a3ba:	c7 80 a4 71 08 00 00 	mov    DWORD PTR [rax+0x871a4],0x0
  66a3c1:	00 00 00 
  66a3c4:	c9                   	leave
  66a3c5:	c3                   	ret
