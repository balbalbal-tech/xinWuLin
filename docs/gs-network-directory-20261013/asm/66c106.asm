
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066c106:
  66c106:	55                   	push   rbp
  66c107:	48 89 e5             	mov    rbp,rsp
  66c10a:	48 83 ec 50          	sub    rsp,0x50
  66c10e:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66c112:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66c115:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66c119:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66c11c:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  66c123:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66c127:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66c12b:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  66c132:	00 
  66c133:	48 c7 45 f0 00 00 00 	mov    QWORD PTR [rbp-0x10],0x0
  66c13a:	00 
  66c13b:	48 c7 45 f8 00 00 00 	mov    QWORD PTR [rbp-0x8],0x0
  66c142:	00 
  66c143:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66c148:	0f 84 2f 01 00 00    	je     66c27d
  66c14e:	48 8b 05 73 23 82 01 	mov    rax,QWORD PTR [rip+0x1822373]        # 1e8e4c8
  66c155:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66c15c:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66c15f:	89 d6                	mov    esi,edx
  66c161:	48 89 c7             	mov    rdi,rax
  66c164:	e8 d3 8d e6 ff       	call   4d4f3c
  66c169:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66c16d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  66c172:	0f 84 08 01 00 00    	je     66c280
  66c178:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c17c:	48 89 c7             	mov    rdi,rax
  66c17f:	e8 ce 72 e7 ff       	call   4e3452
  66c184:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66c188:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66c18d:	0f 84 f0 00 00 00    	je     66c283
  66c193:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66c197:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  66c19a:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  66c19e:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66c1a5:	89 c6                	mov    esi,eax
  66c1a7:	48 89 d7             	mov    rdi,rdx
  66c1aa:	e8 67 9c 0f 00       	call   765e16
  66c1af:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66c1b2:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  66c1b6:	0f 8e ca 00 00 00    	jle    66c286
  66c1bc:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  66c1bf:	48 8b 4d f0          	mov    rcx,QWORD PTR [rbp-0x10]
  66c1c3:	48 63 d0             	movsxd rdx,eax
  66c1c6:	48 89 d0             	mov    rax,rdx
  66c1c9:	48 c1 e0 02          	shl    rax,0x2
  66c1cd:	48 01 d0             	add    rax,rdx
  66c1d0:	48 c1 e0 02          	shl    rax,0x2
  66c1d4:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  66c1d8:	48 05 40 06 00 00    	add    rax,0x640
  66c1de:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  66c1e1:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66c1e4:	48 8d 3d 9d f3 d3 00 	lea    rdi,[rip+0xd3f39d]        # 13ab588
  66c1eb:	e8 1b a6 8e 00       	call   f5680b
  66c1f0:	89 c2                	mov    edx,eax
  66c1f2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c1f6:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  66c1f9:	41 b9 01 00 00 00    	mov    r9d,0x1
  66c1ff:	41 89 c8             	mov    r8d,ecx
  66c202:	48 8d 0d af f3 d3 00 	lea    rcx,[rip+0xd3f3af]        # 13ab5b8
  66c209:	48 89 c6             	mov    rsi,rax
  66c20c:	48 8b 05 d5 07 82 01 	mov    rax,QWORD PTR [rip+0x18207d5]        # 1e8c9e8
  66c213:	48 89 c7             	mov    rdi,rax
  66c216:	e8 93 5b e4 ff       	call   4b1dae
  66c21b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66c21f:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  66c225:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66c228:	48 8b 05 99 22 82 01 	mov    rax,QWORD PTR [rip+0x1822299]        # 1e8e4c8
  66c22f:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  66c236:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  66c239:	89 d6                	mov    esi,edx
  66c23b:	48 89 c7             	mov    rdi,rax
  66c23e:	e8 3d 7c e8 ff       	call   4f3e80
  66c243:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66c247:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  66c24c:	74 3b                	je     66c289
  66c24e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66c252:	48 89 c7             	mov    rdi,rax
  66c255:	e8 70 dc e4 ff       	call   4b9eca
  66c25a:	89 c2                	mov    edx,eax
  66c25c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66c260:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66c266:	89 c6                	mov    esi,eax
  66c268:	48 8b 05 79 07 82 01 	mov    rax,QWORD PTR [rip+0x1820779]        # 1e8c9e8
  66c26f:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66c276:	e8 9d 6a fe ff       	call   652d18
  66c27b:	eb 0d                	jmp    66c28a
  66c27d:	90                   	nop
  66c27e:	eb 0a                	jmp    66c28a
  66c280:	90                   	nop
  66c281:	eb 07                	jmp    66c28a
  66c283:	90                   	nop
  66c284:	eb 04                	jmp    66c28a
  66c286:	90                   	nop
  66c287:	eb 01                	jmp    66c28a
  66c289:	90                   	nop
  66c28a:	c9                   	leave
  66c28b:	c3                   	ret
