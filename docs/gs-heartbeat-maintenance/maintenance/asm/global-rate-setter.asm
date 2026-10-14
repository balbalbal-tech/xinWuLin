
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b134c:
  4b134c:	55                   	push   rbp
  4b134d:	48 89 e5             	mov    rbp,rsp
  4b1350:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b1354:	48 8b 05 6d d1 9d 01 	mov    rax,QWORD PTR [rip+0x19dd16d]        # 1e8e4c8
  4b135b:	8b 88 08 ef 12 00    	mov    ecx,DWORD PTR [rax+0x12ef08]
  4b1361:	ba 39 8e e3 38       	mov    edx,0x38e38e39
  4b1366:	89 c8                	mov    eax,ecx
  4b1368:	f7 ea                	imul   edx
  4b136a:	c1 fa 02             	sar    edx,0x2
  4b136d:	89 c8                	mov    eax,ecx
  4b136f:	c1 f8 1f             	sar    eax,0x1f
  4b1372:	89 d1                	mov    ecx,edx
  4b1374:	29 c1                	sub    ecx,eax
  4b1376:	89 c8                	mov    eax,ecx
  4b1378:	c9                   	leave
  4b1379:	c3                   	ret
  4b137a:	55                   	push   rbp
  4b137b:	48 89 e5             	mov    rbp,rsp
  4b137e:	48 83 ec 10          	sub    rsp,0x10
  4b1382:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4b1386:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4b1389:	48 8b 05 38 d1 9d 01 	mov    rax,QWORD PTR [rip+0x19dd138]        # 1e8e4c8
  4b1390:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  4b1396:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4b1399:	74 56                	je     4b13f1
  4b139b:	b8 00 00 00 00       	mov    eax,0x0
  4b13a0:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  4b13a4:	89 c2                	mov    edx,eax
  4b13a6:	0f 49 55 f4          	cmovns edx,DWORD PTR [rbp-0xc]
  4b13aa:	48 8b 05 17 d1 9d 01 	mov    rax,QWORD PTR [rip+0x19dd117]        # 1e8e4c8
  4b13b1:	89 90 08 ef 12 00    	mov    DWORD PTR [rax+0x12ef08],edx
  4b13b7:	48 8b 05 0a d1 9d 01 	mov    rax,QWORD PTR [rip+0x19dd10a]        # 1e8e4c8
  4b13be:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  4b13c1:	48 8b 05 00 d1 9d 01 	mov    rax,QWORD PTR [rip+0x19dd100]        # 1e8e4c8
  4b13c8:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  4b13cb:	48 8b 05 f6 d0 9d 01 	mov    rax,QWORD PTR [rip+0x19dd0f6]        # 1e8e4c8
  4b13d2:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  4b13d9:	e8 9c 15 ab 00       	call   f6297a
  4b13de:	48 8b 05 e3 d0 9d 01 	mov    rax,QWORD PTR [rip+0x19dd0e3]        # 1e8e4c8
  4b13e5:	48 8d b8 b8 a9 12 00 	lea    rdi,[rax+0x12a9b8]
  4b13ec:	e8 69 15 ab 00       	call   f6295a
  4b13f1:	48 8b 05 d0 d0 9d 01 	mov    rax,QWORD PTR [rip+0x19dd0d0]        # 1e8e4c8
  4b13f8:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  4b13fe:	c9                   	leave
  4b13ff:	c3                   	ret
