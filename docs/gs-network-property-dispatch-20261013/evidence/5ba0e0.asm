
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ba0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88812>:
  5ba0e0:	55                   	push   rbp
  5ba0e1:	48 89 e5             	mov    rbp,rsp
  5ba0e4:	53                   	push   rbx
  5ba0e5:	48 83 ec 48          	sub    rsp,0x48
  5ba0e9:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  5ba0ed:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba0f1:	48 05 4c 14 00 00    	add    rax,0x144c
  5ba0f7:	48 89 c7             	mov    rdi,rax
  5ba0fa:	e8 2b 0a 02 00       	call   5dab2a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa925c>
  5ba0ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba103:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5ba109:	83 f8 0d             	cmp    eax,0xd
  5ba10c:	75 0a                	jne    5ba118 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8884a>
  5ba10e:	b8 00 00 00 00       	mov    eax,0x0
  5ba113:	e9 1f 02 00 00       	jmp    5ba337 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88a69>
  5ba118:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba11c:	48 89 c7             	mov    rdi,rax
  5ba11f:	e8 ca fd ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5ba124:	85 c0                	test   eax,eax
  5ba126:	0f 95 c0             	setne  al
  5ba129:	84 c0                	test   al,al
  5ba12b:	0f 84 84 00 00 00    	je     5ba1b5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x888e7>
  5ba131:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba135:	48 89 c7             	mov    rdi,rax
  5ba138:	e8 57 5a 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5ba13d:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5ba141:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  5ba148:	eb 4c                	jmp    5ba196 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x888c8>
  5ba14a:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  5ba14d:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5ba151:	48 81 c2 c8 68 00 00 	add    rdx,0x68c8
  5ba158:	48 89 c6             	mov    rsi,rax
  5ba15b:	48 89 d7             	mov    rdi,rdx
  5ba15e:	e8 59 2e f7 ff       	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  5ba163:	8b 10                	mov    edx,DWORD PTR [rax]
  5ba165:	48 8b 05 5c 43 8d 01 	mov    rax,QWORD PTR [rip+0x18d435c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ba16c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ba173:	89 d6                	mov    esi,edx
  5ba175:	48 89 c7             	mov    rdi,rax
  5ba178:	e8 b1 12 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5ba17d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5ba181:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5ba185:	be 00 00 00 00       	mov    esi,0x0
  5ba18a:	48 89 c7             	mov    rdi,rax
  5ba18d:	e8 34 0d ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5ba192:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  5ba196:	8b 5d d4             	mov    ebx,DWORD PTR [rbp-0x2c]
  5ba199:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5ba19d:	48 05 c8 68 00 00    	add    rax,0x68c8
  5ba1a3:	48 89 c7             	mov    rdi,rax
  5ba1a6:	e8 d7 2d f7 ff       	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  5ba1ab:	48 39 c3             	cmp    rbx,rax
  5ba1ae:	0f 92 c0             	setb   al
  5ba1b1:	84 c0                	test   al,al
  5ba1b3:	75 95                	jne    5ba14a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8887c>
  5ba1b5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba1b9:	48 89 c7             	mov    rdi,rax
  5ba1bc:	e8 2d fd ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5ba1c1:	85 c0                	test   eax,eax
  5ba1c3:	0f 95 c0             	setne  al
  5ba1c6:	84 c0                	test   al,al
  5ba1c8:	74 33                	je     5ba1fd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8892f>
  5ba1ca:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba1ce:	8b 90 c0 18 00 00    	mov    edx,DWORD PTR [rax+0x18c0]
  5ba1d4:	48 8b 05 ed 42 8d 01 	mov    rax,QWORD PTR [rip+0x18d42ed]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ba1db:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ba1de:	01 c2                	add    edx,eax
  5ba1e0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba1e4:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5ba1ea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba1ee:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5ba1f5:	00 00 00 
  5ba1f8:	e9 19 01 00 00       	jmp    5ba316 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88a48>
  5ba1fd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba201:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5ba207:	85 c0                	test   eax,eax
  5ba209:	7f 12                	jg     5ba21d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8894f>
  5ba20b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba20f:	8b 80 ec 00 00 00    	mov    eax,DWORD PTR [rax+0xec]
  5ba215:	85 c0                	test   eax,eax
  5ba217:	0f 84 a6 00 00 00    	je     5ba2c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889f5>
  5ba21d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba221:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5ba227:	48 8b 05 9a 42 8d 01 	mov    rax,QWORD PTR [rip+0x18d429a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ba22e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5ba235:	89 d6                	mov    esi,edx
  5ba237:	48 89 c7             	mov    rdi,rax
  5ba23a:	e8 ef 11 f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5ba23f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5ba243:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5ba248:	74 31                	je     5ba27b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889ad>
  5ba24a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5ba24e:	48 89 c7             	mov    rdi,rax
  5ba251:	e8 74 fc ef ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5ba256:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ba25a:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5ba260:	39 d0                	cmp    eax,edx
  5ba262:	75 17                	jne    5ba27b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889ad>
  5ba264:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5ba268:	48 89 c7             	mov    rdi,rax
  5ba26b:	e8 7e fc ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5ba270:	85 c0                	test   eax,eax
  5ba272:	74 07                	je     5ba27b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889ad>
  5ba274:	b8 01 00 00 00       	mov    eax,0x1
  5ba279:	eb 05                	jmp    5ba280 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889b2>
  5ba27b:	b8 00 00 00 00       	mov    eax,0x0
  5ba280:	84 c0                	test   al,al
  5ba282:	74 3f                	je     5ba2c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889f5>
  5ba284:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5ba288:	48 89 c7             	mov    rdi,rax
  5ba28b:	e8 78 fc ef ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5ba290:	89 c2                	mov    edx,eax
  5ba292:	48 8b 05 2f 42 8d 01 	mov    rax,QWORD PTR [rip+0x18d422f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ba299:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ba2a0:	89 d6                	mov    esi,edx
  5ba2a2:	48 89 c7             	mov    rdi,rax
  5ba2a5:	e8 92 ac f1 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5ba2aa:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5ba2ae:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5ba2b3:	74 0e                	je     5ba2c3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x889f5>
  5ba2b5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5ba2b9:	c7 80 c0 68 00 00 01 	mov    DWORD PTR [rax+0x68c0],0x1
  5ba2c0:	00 00 00 
  5ba2c3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba2c7:	8b 90 c0 18 00 00    	mov    edx,DWORD PTR [rax+0x18c0]
  5ba2cd:	48 8b 05 f4 41 8d 01 	mov    rax,QWORD PTR [rip+0x18d41f4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ba2d4:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5ba2d7:	01 c2                	add    edx,eax
  5ba2d9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba2dd:	89 90 ac 18 00 00    	mov    DWORD PTR [rax+0x18ac],edx
  5ba2e3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba2e7:	c7 80 b0 18 00 00 00 	mov    DWORD PTR [rax+0x18b0],0x0
  5ba2ee:	00 00 00 
  5ba2f1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba2f5:	8b 80 44 18 00 00    	mov    eax,DWORD PTR [rax+0x1844]
  5ba2fb:	85 c0                	test   eax,eax
  5ba2fd:	7e 17                	jle    5ba316 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88a48>
  5ba2ff:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba303:	8b 80 44 18 00 00    	mov    eax,DWORD PTR [rax+0x1844]
  5ba309:	8d 50 ff             	lea    edx,[rax-0x1]
  5ba30c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba310:	89 90 44 18 00 00    	mov    DWORD PTR [rax+0x1844],edx
  5ba316:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba31a:	c6 80 82 0f 00 00 64 	mov    BYTE PTR [rax+0xf82],0x64
  5ba321:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ba325:	be 06 00 00 00       	mov    esi,0x6
  5ba32a:	48 89 c7             	mov    rdi,rax
  5ba32d:	e8 94 0b ff ff       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5ba332:	b8 01 00 00 00       	mov    eax,0x1
  5ba337:	48 83 c4 48          	add    rsp,0x48
  5ba33b:	5b                   	pop    rbx
  5ba33c:	c9                   	leave
  5ba33d:	c3                   	ret
