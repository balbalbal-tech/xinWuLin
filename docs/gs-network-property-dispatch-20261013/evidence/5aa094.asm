
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005aa094 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787c6>:
  5aa094:	55                   	push   rbp
  5aa095:	48 89 e5             	mov    rbp,rsp
  5aa098:	53                   	push   rbx
  5aa099:	48 81 ec 88 00 00 00 	sub    rsp,0x88
  5aa0a0:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  5aa0a4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0a8:	8b 90 e8 18 00 00    	mov    edx,DWORD PTR [rax+0x18e8]
  5aa0ae:	48 8b 05 13 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4413]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0b5:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  5aa0b8:	39 c2                	cmp    edx,eax
  5aa0ba:	0f 84 df 0d 00 00    	je     5aae9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d1>
  5aa0c0:	48 8b 05 01 44 8e 01 	mov    rax,QWORD PTR [rip+0x18e4401]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa0c7:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aa0ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0ce:	89 90 e8 18 00 00    	mov    DWORD PTR [rax+0x18e8],edx
  5aa0d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0d8:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0de:	83 f8 0b             	cmp    eax,0xb
  5aa0e1:	0f 84 bb 0d 00 00    	je     5aaea2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d4>
  5aa0e7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0eb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa0f1:	83 f8 04             	cmp    eax,0x4
  5aa0f4:	0f 85 94 06 00 00    	jne    5aa78e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec0>
  5aa0fa:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa0fe:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aa104:	48 8b 05 bd 43 8e 01 	mov    rax,QWORD PTR [rip+0x18e43bd]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa10b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa112:	89 d6                	mov    esi,edx
  5aa114:	48 89 c7             	mov    rdi,rax
  5aa117:	e8 12 13 f1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5aa11c:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5aa120:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5aa125:	74 2c                	je     5aa153 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78885>
  5aa127:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aa12b:	48 89 c7             	mov    rdi,rax
  5aa12e:	e8 97 fd f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5aa133:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa137:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5aa13d:	39 d0                	cmp    eax,edx
  5aa13f:	75 12                	jne    5aa153 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78885>
  5aa141:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5aa145:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5aa148:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa14c:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa14f:	39 c2                	cmp    edx,eax
  5aa151:	74 07                	je     5aa15a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7888c>
  5aa153:	b8 01 00 00 00       	mov    eax,0x1
  5aa158:	eb 05                	jmp    5aa15f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78891>
  5aa15a:	b8 00 00 00 00       	mov    eax,0x0
  5aa15f:	84 c0                	test   al,al
  5aa161:	74 13                	je     5aa176 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x788a8>
  5aa163:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa167:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa16e:	00 00 00 
  5aa171:	e9 45 0d 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa176:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa17a:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa180:	be 02 00 00 00       	mov    esi,0x2
  5aa185:	48 89 c7             	mov    rdi,rax
  5aa188:	e8 ad a6 f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aa18d:	85 c0                	test   eax,eax
  5aa18f:	0f 9e c0             	setle  al
  5aa192:	84 c0                	test   al,al
  5aa194:	74 13                	je     5aa1a9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x788db>
  5aa196:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa19a:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa1a1:	00 00 00 
  5aa1a4:	e9 12 0d 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa1a9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ad:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa1b0:	85 c0                	test   eax,eax
  5aa1b2:	0f 88 ed 0c 00 00    	js     5aaea5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795d7>
  5aa1b8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1bc:	8b 80 54 13 00 00    	mov    eax,DWORD PTR [rax+0x1354]
  5aa1c2:	85 c0                	test   eax,eax
  5aa1c4:	0f 84 de 0c 00 00    	je     5aaea8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795da>
  5aa1ca:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1ce:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa1d4:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa1d8:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa1de:	48 8b 0d 83 3d 8e 01 	mov    rcx,QWORD PTR [rip+0x18e3d83]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa1e5:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa1e8:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa1ec:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa1ef:	48 63 c9             	movsxd rcx,ecx
  5aa1f2:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa1f9:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa1fd:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa201:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa205:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa208:	48 63 c9             	movsxd rcx,ecx
  5aa20b:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa212:	48 01 cb             	add    rbx,rcx
  5aa215:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa21c:	00 00 
  5aa21e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa225:	00 
  5aa226:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa22d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa233:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa239:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa23e:	89 c6                	mov    esi,eax
  5aa240:	48 89 df             	mov    rdi,rbx
  5aa243:	e8 62 80 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa248:	48 85 c0             	test   rax,rax
  5aa24b:	0f 85 63 04 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa251:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa255:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa25b:	8d 70 ff             	lea    esi,[rax-0x1]
  5aa25e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa262:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa268:	48 8b 15 f9 3c 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3cf9]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa26f:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa272:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa276:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa279:	48 63 d2             	movsxd rdx,edx
  5aa27c:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa283:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa287:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa28b:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa28f:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa292:	48 63 d2             	movsxd rdx,edx
  5aa295:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa29c:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa2a0:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa2a7:	00 00 
  5aa2a9:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa2b0:	00 
  5aa2b1:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa2b8:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa2be:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa2c4:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa2c9:	89 f2                	mov    edx,esi
  5aa2cb:	89 c6                	mov    esi,eax
  5aa2cd:	48 89 df             	mov    rdi,rbx
  5aa2d0:	e8 d5 7f 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa2d5:	48 85 c0             	test   rax,rax
  5aa2d8:	0f 85 d6 03 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa2de:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa2e2:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa2e8:	8d 70 01             	lea    esi,[rax+0x1]
  5aa2eb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa2ef:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa2f5:	48 8b 15 6c 3c 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3c6c]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa2fc:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa2ff:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa303:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa306:	48 63 d2             	movsxd rdx,edx
  5aa309:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa310:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa314:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa318:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa31c:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa31f:	48 63 d2             	movsxd rdx,edx
  5aa322:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa329:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa32d:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa334:	00 00 
  5aa336:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa33d:	00 
  5aa33e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa345:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa34b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa351:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa356:	89 f2                	mov    edx,esi
  5aa358:	89 c6                	mov    esi,eax
  5aa35a:	48 89 df             	mov    rdi,rbx
  5aa35d:	e8 48 7f 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa362:	48 85 c0             	test   rax,rax
  5aa365:	0f 85 49 03 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa36b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa36f:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa375:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa379:	8b 92 80 00 00 00    	mov    edx,DWORD PTR [rdx+0x80]
  5aa37f:	8d 72 ff             	lea    esi,[rdx-0x1]
  5aa382:	48 8b 15 df 3b 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3bdf]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa389:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa38c:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa390:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa393:	48 63 d2             	movsxd rdx,edx
  5aa396:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa39d:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa3a1:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa3a5:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa3a9:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa3ac:	48 63 d2             	movsxd rdx,edx
  5aa3af:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa3b6:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa3ba:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa3c1:	00 00 
  5aa3c3:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa3ca:	00 
  5aa3cb:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa3d2:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa3d8:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa3de:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa3e3:	89 c2                	mov    edx,eax
  5aa3e5:	48 89 df             	mov    rdi,rbx
  5aa3e8:	e8 bd 7e 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa3ed:	48 85 c0             	test   rax,rax
  5aa3f0:	0f 85 be 02 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa3f6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa3fa:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa400:	8d 50 ff             	lea    edx,[rax-0x1]
  5aa403:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa407:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa40d:	8d 58 ff             	lea    ebx,[rax-0x1]
  5aa410:	48 8b 05 51 3b 8e 01 	mov    rax,QWORD PTR [rip+0x18e3b51]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa417:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa41a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa41e:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa421:	48 98                	cdqe
  5aa423:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa42a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa42e:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa432:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa436:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa439:	48 98                	cdqe
  5aa43b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa442:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa446:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa44d:	00 00 
  5aa44f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa456:	00 
  5aa457:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa45e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa464:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa46a:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa46f:	89 de                	mov    esi,ebx
  5aa471:	48 89 c7             	mov    rdi,rax
  5aa474:	e8 31 7e 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa479:	48 85 c0             	test   rax,rax
  5aa47c:	0f 85 32 02 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa482:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa486:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa48c:	8d 50 01             	lea    edx,[rax+0x1]
  5aa48f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa493:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa499:	8d 58 ff             	lea    ebx,[rax-0x1]
  5aa49c:	48 8b 05 c5 3a 8e 01 	mov    rax,QWORD PTR [rip+0x18e3ac5]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa4a3:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa4a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa4aa:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa4ad:	48 98                	cdqe
  5aa4af:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa4b6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa4ba:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa4be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa4c2:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa4c5:	48 98                	cdqe
  5aa4c7:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa4ce:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa4d2:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa4d9:	00 00 
  5aa4db:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa4e2:	00 
  5aa4e3:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa4ea:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa4f0:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa4f6:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa4fb:	89 de                	mov    esi,ebx
  5aa4fd:	48 89 c7             	mov    rdi,rax
  5aa500:	e8 a5 7d 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa505:	48 85 c0             	test   rax,rax
  5aa508:	0f 85 a6 01 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa50e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa512:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa518:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa51c:	8b 92 80 00 00 00    	mov    edx,DWORD PTR [rdx+0x80]
  5aa522:	8d 72 01             	lea    esi,[rdx+0x1]
  5aa525:	48 8b 15 3c 3a 8e 01 	mov    rdx,QWORD PTR [rip+0x18e3a3c]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa52c:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  5aa52f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa533:	8b 52 74             	mov    edx,DWORD PTR [rdx+0x74]
  5aa536:	48 63 d2             	movsxd rdx,edx
  5aa539:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  5aa540:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5aa544:	48 8b 4a 18          	mov    rcx,QWORD PTR [rdx+0x18]
  5aa548:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa54c:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  5aa54f:	48 63 d2             	movsxd rdx,edx
  5aa552:	48 69 d2 88 1f 00 00 	imul   rdx,rdx,0x1f88
  5aa559:	48 8d 1c 11          	lea    rbx,[rcx+rdx*1]
  5aa55d:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa564:	00 00 
  5aa566:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa56d:	00 
  5aa56e:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa575:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa57b:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa581:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa586:	89 c2                	mov    edx,eax
  5aa588:	48 89 df             	mov    rdi,rbx
  5aa58b:	e8 1a 7d 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa590:	48 85 c0             	test   rax,rax
  5aa593:	0f 85 1b 01 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa599:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa59d:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa5a3:	8d 50 ff             	lea    edx,[rax-0x1]
  5aa5a6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5aa:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa5b0:	8d 58 01             	lea    ebx,[rax+0x1]
  5aa5b3:	48 8b 05 ae 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e39ae]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa5ba:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa5bd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5c1:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa5c4:	48 98                	cdqe
  5aa5c6:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa5cd:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa5d1:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa5d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa5d9:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa5dc:	48 98                	cdqe
  5aa5de:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa5e5:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa5e9:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa5f0:	00 00 
  5aa5f2:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa5f9:	00 
  5aa5fa:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa601:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa607:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa60d:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa612:	89 de                	mov    esi,ebx
  5aa614:	48 89 c7             	mov    rdi,rax
  5aa617:	e8 8e 7c 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa61c:	48 85 c0             	test   rax,rax
  5aa61f:	0f 85 8f 00 00 00    	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa625:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa629:	8b 80 84 00 00 00    	mov    eax,DWORD PTR [rax+0x84]
  5aa62f:	8d 50 01             	lea    edx,[rax+0x1]
  5aa632:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa636:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa63c:	8d 58 01             	lea    ebx,[rax+0x1]
  5aa63f:	48 8b 05 22 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e3922]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa646:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  5aa649:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa64d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa650:	48 98                	cdqe
  5aa652:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  5aa659:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa65d:	48 8b 48 18          	mov    rcx,QWORD PTR [rax+0x18]
  5aa661:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa665:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5aa668:	48 98                	cdqe
  5aa66a:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  5aa671:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa675:	48 c7 44 24 10 00 00 	mov    QWORD PTR [rsp+0x10],0x0
  5aa67c:	00 00 
  5aa67e:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aa685:	00 
  5aa686:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aa68d:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aa693:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa699:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  5aa69e:	89 de                	mov    esi,ebx
  5aa6a0:	48 89 c7             	mov    rdi,rax
  5aa6a3:	e8 02 7c 12 00       	call   6d22aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x7fa0>
  5aa6a8:	48 85 c0             	test   rax,rax
  5aa6ab:	75 07                	jne    5aa6b4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78de6>
  5aa6ad:	b8 01 00 00 00       	mov    eax,0x1
  5aa6b2:	eb 05                	jmp    5aa6b9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78deb>
  5aa6b4:	b8 00 00 00 00       	mov    eax,0x0
  5aa6b9:	84 c0                	test   al,al
  5aa6bb:	0f 84 ea 07 00 00    	je     5aaeab <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795dd>
  5aa6c1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa6c5:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa6cb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa6cf:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa6d5:	48 8b 0d 8c 38 8e 01 	mov    rcx,QWORD PTR [rip+0x18e388c]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa6dc:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa6df:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6e3:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa6e6:	48 63 c9             	movsxd rcx,ecx
  5aa6e9:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa6f0:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa6f4:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa6f8:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa6fc:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa6ff:	48 63 c9             	movsxd rcx,ecx
  5aa702:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa709:	48 01 cb             	add    rbx,rcx
  5aa70c:	b9 00 00 00 00       	mov    ecx,0x0
  5aa711:	89 c6                	mov    esi,eax
  5aa713:	48 89 df             	mov    rdi,rbx
  5aa716:	e8 71 5d 12 00       	call   6d048c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6182>
  5aa71b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa71f:	8b 90 84 00 00 00    	mov    edx,DWORD PTR [rax+0x84]
  5aa725:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa729:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5aa72f:	48 8b 0d 32 38 8e 01 	mov    rcx,QWORD PTR [rip+0x18e3832]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  5aa736:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  5aa739:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa73d:	8b 49 74             	mov    ecx,DWORD PTR [rcx+0x74]
  5aa740:	48 63 c9             	movsxd rcx,ecx
  5aa743:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  5aa74a:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  5aa74e:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  5aa752:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  5aa756:	8b 49 7c             	mov    ecx,DWORD PTR [rcx+0x7c]
  5aa759:	48 63 c9             	movsxd rcx,ecx
  5aa75c:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  5aa763:	48 01 cb             	add    rbx,rcx
  5aa766:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aa76c:	b9 02 00 00 00       	mov    ecx,0x2
  5aa771:	89 c6                	mov    esi,eax
  5aa773:	48 89 df             	mov    rdi,rbx
  5aa776:	e8 3b 53 12 00       	call   6cfab6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x57ac>
  5aa77b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa77f:	c7 80 54 13 00 00 00 	mov    DWORD PTR [rax+0x1354],0x0
  5aa786:	00 00 00 
  5aa789:	e9 2d 07 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa78e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa792:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aa798:	83 f8 0e             	cmp    eax,0xe
  5aa79b:	0f 85 0e 01 00 00    	jne    5aa8af <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78fe1>
  5aa7a1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa7a5:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aa7ab:	48 8b 05 16 3d 8e 01 	mov    rax,QWORD PTR [rip+0x18e3d16]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aa7b2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aa7b9:	89 d6                	mov    esi,edx
  5aa7bb:	48 89 c7             	mov    rdi,rax
  5aa7be:	e8 6b 0c f1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5aa7c3:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  5aa7c7:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  5aa7cc:	74 2c                	je     5aa7fa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f2c>
  5aa7ce:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5aa7d2:	48 89 c7             	mov    rdi,rax
  5aa7d5:	e8 f0 f6 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5aa7da:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa7de:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  5aa7e4:	39 d0                	cmp    eax,edx
  5aa7e6:	75 12                	jne    5aa7fa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f2c>
  5aa7e8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5aa7ec:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  5aa7ef:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa7f3:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5aa7f6:	39 c2                	cmp    edx,eax
  5aa7f8:	74 07                	je     5aa801 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f33>
  5aa7fa:	b8 01 00 00 00       	mov    eax,0x1
  5aa7ff:	eb 05                	jmp    5aa806 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f38>
  5aa801:	b8 00 00 00 00       	mov    eax,0x0
  5aa806:	84 c0                	test   al,al
  5aa808:	74 13                	je     5aa81d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f4f>
  5aa80a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa80e:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa815:	00 00 00 
  5aa818:	e9 9e 06 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa81d:	48 8b 05 dc 37 8e 01 	mov    rax,QWORD PTR [rip+0x18e37dc]        # 1e8e000 <g_MissleSet@@Base-0x85db60>
  5aa824:	48 89 c7             	mov    rdi,rax
  5aa827:	e8 a6 d0 02 00       	call   5d78d2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6004>
  5aa82c:	48 89 c1             	mov    rcx,rax
  5aa82f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa833:	8b 80 54 13 00 00    	mov    eax,DWORD PTR [rax+0x1354]
  5aa839:	48 63 d0             	movsxd rdx,eax
  5aa83c:	48 89 d0             	mov    rax,rdx
  5aa83f:	48 c1 e0 03          	shl    rax,0x3
  5aa843:	48 01 d0             	add    rax,rdx
  5aa846:	48 c1 e0 05          	shl    rax,0x5
  5aa84a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  5aa84e:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5aa852:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5aa857:	74 0c                	je     5aa865 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78f97>
  5aa859:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5aa85d:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  5aa860:	83 f8 ff             	cmp    eax,0xffffffff
  5aa863:	75 13                	jne    5aa878 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78faa>
  5aa865:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa869:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa870:	00 00 00 
  5aa873:	e9 43 06 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa878:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa87c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa882:	be 02 00 00 00       	mov    esi,0x2
  5aa887:	48 89 c7             	mov    rdi,rax
  5aa88a:	e8 ab 9f f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aa88f:	85 c0                	test   eax,eax
  5aa891:	0f 9e c0             	setle  al
  5aa894:	84 c0                	test   al,al
  5aa896:	0f 84 12 06 00 00    	je     5aaeae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e0>
  5aa89c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8a0:	c7 80 40 18 00 00 00 	mov    DWORD PTR [rax+0x1840],0x0
  5aa8a7:	00 00 00 
  5aa8aa:	e9 0c 06 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa8af:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8b3:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  5aa8b6:	85 c0                	test   eax,eax
  5aa8b8:	0f 8e f3 05 00 00    	jle    5aaeb1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e3>
  5aa8be:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8c2:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8c8:	25 00 02 00 00       	and    eax,0x200
  5aa8cd:	85 c0                	test   eax,eax
  5aa8cf:	0f 85 df 05 00 00    	jne    5aaeb4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e6>
  5aa8d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8d9:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aa8df:	25 00 00 00 10       	and    eax,0x10000000
  5aa8e4:	85 c0                	test   eax,eax
  5aa8e6:	74 6f                	je     5aa957 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79089>
  5aa8e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ec:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5aa8f2:	83 f8 05             	cmp    eax,0x5
  5aa8f5:	0f 84 bc 05 00 00    	je     5aaeb7 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795e9>
  5aa8fb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa8ff:	be 05 00 00 00       	mov    esi,0x5
  5aa904:	48 89 c7             	mov    rdi,rax
  5aa907:	e8 ba 05 00 00       	call   5aaec6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795f8>
  5aa90c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa910:	c7 80 f4 12 00 00 00 	mov    DWORD PTR [rax+0x12f4],0x0
  5aa917:	00 00 00 
  5aa91a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa91e:	c7 80 f8 12 00 00 00 	mov    DWORD PTR [rax+0x12f8],0x0
  5aa925:	00 00 00 
  5aa928:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa92c:	c7 80 fc 12 00 00 00 	mov    DWORD PTR [rax+0x12fc],0x0
  5aa933:	00 00 00 
  5aa936:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa93a:	c7 80 00 13 00 00 00 	mov    DWORD PTR [rax+0x1300],0x0
  5aa941:	00 00 00 
  5aa944:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa948:	c7 80 04 13 00 00 00 	mov    DWORD PTR [rax+0x1304],0x0
  5aa94f:	00 00 00 
  5aa952:	e9 64 05 00 00       	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aa957:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa95b:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5aa961:	8d 50 01             	lea    edx,[rax+0x1]
  5aa964:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa968:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5aa96e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa972:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aa978:	be 02 00 00 00       	mov    esi,0x2
  5aa97d:	48 89 c7             	mov    rdi,rax
  5aa980:	e8 b5 9e f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aa985:	85 c0                	test   eax,eax
  5aa987:	0f 9e c0             	setle  al
  5aa98a:	84 c0                	test   al,al
  5aa98c:	0f 84 a5 00 00 00    	je     5aaa37 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79169>
  5aa992:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa996:	8b 80 48 12 00 00    	mov    eax,DWORD PTR [rax+0x1248]
  5aa99c:	6b c0 64             	imul   eax,eax,0x64
  5aa99f:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aa9a3:	8b 92 08 18 00 00    	mov    edx,DWORD PTR [rdx+0x1808]
  5aa9a9:	83 c2 01             	add    edx,0x1
  5aa9ac:	89 55 9c             	mov    DWORD PTR [rbp-0x64],edx
  5aa9af:	89 c2                	mov    edx,eax
  5aa9b1:	c1 fa 1f             	sar    edx,0x1f
  5aa9b4:	f7 7d 9c             	idiv   DWORD PTR [rbp-0x64]
  5aa9b7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  5aa9ba:	83 7d cc 64          	cmp    DWORD PTR [rbp-0x34],0x64
  5aa9be:	7e 09                	jle    5aa9c9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x790fb>
  5aa9c0:	c7 45 cc 64 00 00 00 	mov    DWORD PTR [rbp-0x34],0x64
  5aa9c7:	eb 0d                	jmp    5aa9d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79108>
  5aa9c9:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  5aa9cd:	79 07                	jns    5aa9d6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79108>
  5aa9cf:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  5aa9d6:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  5aa9d9:	8d 0c c5 00 00 00 00 	lea    ecx,[rax*8+0x0]
  5aa9e0:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5aa9e5:	89 c8                	mov    eax,ecx
  5aa9e7:	f7 ea                	imul   edx
  5aa9e9:	c1 fa 05             	sar    edx,0x5
  5aa9ec:	89 c8                	mov    eax,ecx
  5aa9ee:	c1 f8 1f             	sar    eax,0x1f
  5aa9f1:	89 d1                	mov    ecx,edx
  5aa9f3:	29 c1                	sub    ecx,eax
  5aa9f5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aa9f9:	0f b6 80 95 00 00 00 	movzx  eax,BYTE PTR [rax+0x95]
  5aaa00:	0f be d0             	movsx  edx,al
  5aaa03:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa07:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5aaa0e:	00 
  5aaa0f:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5aaa16:	00 
  5aaa17:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5aaa1e:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aaa24:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aaa2a:	be 08 00 00 00       	mov    esi,0x8
  5aaa2f:	48 89 c7             	mov    rdi,rax
  5aaa32:	e8 1b 20 00 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5aaa37:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa3b:	be 02 00 00 00       	mov    esi,0x2
  5aaa40:	48 89 c7             	mov    rdi,rax
  5aaa43:	e8 76 c4 02 00       	call   5d6ebe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa55f0>
  5aaa48:	85 c0                	test   eax,eax
  5aaa4a:	0f 94 c0             	sete   al
  5aaa4d:	84 c0                	test   al,al
  5aaa4f:	74 12                	je     5aaa63 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79195>
  5aaa51:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa55:	48 05 f8 0e 00 00    	add    rax,0xef8
  5aaa5b:	48 89 c7             	mov    rdi,rax
  5aaa5e:	e8 2f 09 fe ff       	call   58b392 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x59ac4>
  5aaa63:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa67:	48 89 c7             	mov    rdi,rax
  5aaa6a:	e8 5d 49 00 00       	call   5af3cc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7dafe>
  5aaa6f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa73:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa7a:	48 85 c0             	test   rax,rax
  5aaa7d:	74 5b                	je     5aaada <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7920c>
  5aaa7f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa83:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaa8a:	83 e0 01             	and    eax,0x1
  5aaa8d:	84 c0                	test   al,al
  5aaa8f:	74 2a                	je     5aaabb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x791ed>
  5aaa91:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaa95:	48 8b 80 50 01 00 00 	mov    rax,QWORD PTR [rax+0x150]
  5aaa9c:	48 03 45 a8          	add    rax,QWORD PTR [rbp-0x58]
  5aaaa0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5aaaa3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaa7:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaaae:	48 83 e8 01          	sub    rax,0x1
  5aaab2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  5aaab6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5aaab9:	eb 0b                	jmp    5aaac6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x791f8>
  5aaabb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaabf:	48 8b 80 48 01 00 00 	mov    rax,QWORD PTR [rax+0x148]
  5aaac6:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aaaca:	48 8b 92 50 01 00 00 	mov    rdx,QWORD PTR [rdx+0x150]
  5aaad1:	48 03 55 a8          	add    rdx,QWORD PTR [rbp-0x58]
  5aaad5:	48 89 d7             	mov    rdi,rdx
  5aaad8:	ff d0                	call   rax
  5aaada:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaade:	8b 80 48 14 00 00    	mov    eax,DWORD PTR [rax+0x1448]
  5aaae4:	25 80 00 00 00       	and    eax,0x80
  5aaae9:	85 c0                	test   eax,eax
  5aaaeb:	75 0c                	jne    5aaaf9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7922b>
  5aaaed:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaaf1:	48 89 c7             	mov    rdi,rax
  5aaaf4:	e8 21 50 00 00       	call   5afb1a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e24c>
  5aaaf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aaafd:	48 89 c7             	mov    rdi,rax
  5aab00:	e8 e9 f3 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5aab05:	85 c0                	test   eax,eax
  5aab07:	0f 95 c0             	setne  al
  5aab0a:	84 c0                	test   al,al
  5aab0c:	74 6c                	je     5aab7a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x792ac>
  5aab0e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab12:	48 89 c7             	mov    rdi,rax
  5aab15:	e8 ee f3 f0 ff       	call   4b9f08 <Decrypt@@Base+0xc739>
  5aab1a:	89 c2                	mov    edx,eax
  5aab1c:	48 8b 05 a5 39 8e 01 	mov    rax,QWORD PTR [rip+0x18e39a5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aab23:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  5aab2a:	89 d6                	mov    esi,edx
  5aab2c:	48 89 c7             	mov    rdi,rax
  5aab2f:	e8 08 a4 f2 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5aab34:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5aab38:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5aab3d:	74 1c                	je     5aab5b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7928d>
  5aab3f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5aab43:	be 00 00 04 00       	mov    esi,0x40000
  5aab48:	48 89 c7             	mov    rdi,rax
  5aab4b:	e8 68 9e f2 ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  5aab50:	85 c0                	test   eax,eax
  5aab52:	74 07                	je     5aab5b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7928d>
  5aab54:	b8 01 00 00 00       	mov    eax,0x1
  5aab59:	eb 05                	jmp    5aab60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79292>
  5aab5b:	b8 00 00 00 00       	mov    eax,0x0
  5aab60:	84 c0                	test   al,al
  5aab62:	0f 85 52 03 00 00    	jne    5aaeba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ec>
  5aab68:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab6c:	48 05 d8 14 00 00    	add    rax,0x14d8
  5aab72:	48 89 c7             	mov    rdi,rax
  5aab75:	e8 84 9f 10 00       	call   6b4afe <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xad1c>
  5aab7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab7e:	be 00 10 00 00       	mov    esi,0x1000
  5aab83:	48 89 c7             	mov    rdi,rax
  5aab86:	e8 57 9d f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5aab8b:	85 c0                	test   eax,eax
  5aab8d:	0f 95 c0             	setne  al
  5aab90:	84 c0                	test   al,al
  5aab92:	74 45                	je     5aabd9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7930b>
  5aab94:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aab98:	48 89 c7             	mov    rdi,rax
  5aab9b:	e8 f6 8a 01 00       	call   5c3696 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x91dc8>
  5aaba0:	85 c0                	test   eax,eax
  5aaba2:	0f 94 c0             	sete   al
  5aaba5:	84 c0                	test   al,al
  5aaba7:	74 30                	je     5aabd9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7930b>
  5aaba9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabad:	66 c7 80 b8 18 00 00 	mov    WORD PTR [rax+0x18b8],0x0
  5aabb4:	00 00 
  5aabb6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabba:	66 c7 80 b6 18 00 00 	mov    WORD PTR [rax+0x18b6],0x0
  5aabc1:	00 00 
  5aabc3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabc7:	ba 00 00 00 00       	mov    edx,0x0
  5aabcc:	be 00 10 00 00       	mov    esi,0x1000
  5aabd1:	48 89 c7             	mov    rdi,rax
  5aabd4:	e8 bf e7 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5aabd9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabdd:	be 00 00 40 00       	mov    esi,0x400000
  5aabe2:	48 89 c7             	mov    rdi,rax
  5aabe5:	e8 f8 9c f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5aabea:	85 c0                	test   eax,eax
  5aabec:	0f 95 c0             	setne  al
  5aabef:	84 c0                	test   al,al
  5aabf1:	0f 84 fc 00 00 00    	je     5aacf3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79425>
  5aabf7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aabfb:	8b 50 70             	mov    edx,DWORD PTR [rax+0x70]
  5aabfe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac02:	8b 80 a8 13 00 00    	mov    eax,DWORD PTR [rax+0x13a8]
  5aac08:	39 c2                	cmp    edx,eax
  5aac0a:	74 1b                	je     5aac27 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79359>
  5aac0c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac10:	ba 00 00 00 00       	mov    edx,0x0
  5aac15:	be 00 00 40 00       	mov    esi,0x400000
  5aac1a:	48 89 c7             	mov    rdi,rax
  5aac1d:	e8 76 e7 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5aac22:	e9 cc 00 00 00       	jmp    5aacf3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79425>
  5aac27:	48 8b 05 9a 38 8e 01 	mov    rax,QWORD PTR [rip+0x18e389a]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aac2e:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aac31:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac35:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aac3b:	39 c2                	cmp    edx,eax
  5aac3d:	0f 85 82 00 00 00    	jne    5aacc5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x793f7>
  5aac43:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac47:	8b 88 b0 13 00 00    	mov    ecx,DWORD PTR [rax+0x13b0]
  5aac4d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac51:	8b 90 ac 13 00 00    	mov    edx,DWORD PTR [rax+0x13ac]
  5aac57:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac5b:	41 b9 00 00 00 00    	mov    r9d,0x0
  5aac61:	41 b8 00 00 00 00    	mov    r8d,0x0
  5aac67:	48 89 c6             	mov    rsi,rax
  5aac6a:	48 8b 05 77 1d 8e 01 	mov    rax,QWORD PTR [rip+0x18e1d77]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5aac71:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5aac78:	e8 73 55 09 00       	call   6401f0 <_ZN11KResListSvrD1Ev@@Base+0x16040>
  5aac7d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac81:	be 04 00 00 00       	mov    esi,0x4
  5aac86:	48 89 c7             	mov    rdi,rax
  5aac89:	e8 54 9c f2 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5aac8e:	85 c0                	test   eax,eax
  5aac90:	0f 94 c0             	sete   al
  5aac93:	84 c0                	test   al,al
  5aac95:	74 5c                	je     5aacf3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79425>
  5aac97:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aac9b:	ba 01 00 00 00       	mov    edx,0x1
  5aaca0:	be 04 00 00 00       	mov    esi,0x4
  5aaca5:	48 89 c7             	mov    rdi,rax
  5aaca8:	e8 eb e6 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5aacad:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacb1:	ba 00 00 00 00       	mov    edx,0x0
  5aacb6:	be 08 00 00 00       	mov    esi,0x8
  5aacbb:	48 89 c7             	mov    rdi,rax
  5aacbe:	e8 d5 e6 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5aacc3:	eb 2e                	jmp    5aacf3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79425>
  5aacc5:	48 8b 05 fc 37 8e 01 	mov    rax,QWORD PTR [rip+0x18e37fc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aaccc:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  5aaccf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacd3:	8b 80 bc 13 00 00    	mov    eax,DWORD PTR [rax+0x13bc]
  5aacd9:	39 c2                	cmp    edx,eax
  5aacdb:	7e 16                	jle    5aacf3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79425>
  5aacdd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aace1:	ba 00 00 00 00       	mov    edx,0x0
  5aace6:	be 00 00 40 00       	mov    esi,0x400000
  5aaceb:	48 89 c7             	mov    rdi,rax
  5aacee:	e8 a5 e6 ff ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  5aacf3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aacf7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aacfd:	be c1 00 00 00       	mov    esi,0xc1
  5aad02:	48 89 c7             	mov    rdi,rax
  5aad05:	e8 30 9b f2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5aad0a:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5aad0d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad11:	48 89 c7             	mov    rdi,rax
  5aad14:	e8 0b 60 02 00       	call   5d0d24 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9f456>
  5aad19:	85 c0                	test   eax,eax
  5aad1b:	0f 95 c0             	setne  al
  5aad1e:	84 c0                	test   al,al
  5aad20:	74 26                	je     5aad48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7947a>
  5aad22:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad25:	89 c2                	mov    edx,eax
  5aad27:	80 ce 40             	or     dh,0x40
  5aad2a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad2e:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad34:	b9 00 00 00 00       	mov    ecx,0x0
  5aad39:	be c1 00 00 00       	mov    esi,0xc1
  5aad3e:	48 89 c7             	mov    rdi,rax
  5aad41:	e8 9a fe 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5aad46:	eb 24                	jmp    5aad6c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7949e>
  5aad48:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5aad4b:	89 c2                	mov    edx,eax
  5aad4d:	80 e6 bf             	and    dh,0xbf
  5aad50:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad54:	48 05 c0 01 00 00    	add    rax,0x1c0
  5aad5a:	b9 00 00 00 00       	mov    ecx,0x0
  5aad5f:	be c1 00 00 00       	mov    esi,0xc1
  5aad64:	48 89 c7             	mov    rdi,rax
  5aad67:	e8 74 fe 05 00       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  5aad6c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad70:	8b 80 20 19 00 00    	mov    eax,DWORD PTR [rax+0x1920]
  5aad76:	85 c0                	test   eax,eax
  5aad78:	7e 0c                	jle    5aad86 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x794b8>
  5aad7a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad7e:	48 89 c7             	mov    rdi,rax
  5aad81:	e8 ea 36 02 00       	call   5ce470 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9cba2>
  5aad86:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad8a:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5aad90:	83 f8 07             	cmp    eax,0x7
  5aad93:	0f 85 22 01 00 00    	jne    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aad99:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aad9d:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  5aada3:	85 c0                	test   eax,eax
  5aada5:	0f 8e 10 01 00 00    	jle    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aadab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadaf:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  5aadb5:	85 c0                	test   eax,eax
  5aadb7:	0f 8e fe 00 00 00    	jle    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aadbd:	e8 73 ca 02 00       	call   5d7835 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5f67>
  5aadc2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5aadc5:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  5aadc9:	0f 8e ec 00 00 00    	jle    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aadcf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadd3:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadd9:	8d 50 01             	lea    edx,[rax+0x1]
  5aaddc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aade0:	89 90 e0 18 00 00    	mov    DWORD PTR [rax+0x18e0],edx
  5aade6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadea:	8b 80 e0 18 00 00    	mov    eax,DWORD PTR [rax+0x18e0]
  5aadf0:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  5aadf3:	0f 8c c2 00 00 00    	jl     5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aadf9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aadfd:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  5aae03:	48 8b 05 be 36 8e 01 	mov    rax,QWORD PTR [rip+0x18e36be]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5aae0a:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5aae11:	89 d6                	mov    esi,edx
  5aae13:	48 89 c7             	mov    rdi,rax
  5aae16:	e8 13 06 f1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5aae1b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5aae1f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5aae24:	74 31                	je     5aae57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79589>
  5aae26:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae2a:	48 89 c7             	mov    rdi,rax
  5aae2d:	e8 98 f0 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5aae32:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  5aae36:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  5aae3c:	39 d0                	cmp    eax,edx
  5aae3e:	75 17                	jne    5aae57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79589>
  5aae40:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae44:	48 89 c7             	mov    rdi,rax
  5aae47:	e8 a2 f0 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5aae4c:	85 c0                	test   eax,eax
  5aae4e:	74 07                	je     5aae57 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x79589>
  5aae50:	b8 01 00 00 00       	mov    eax,0x1
  5aae55:	eb 05                	jmp    5aae5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7958e>
  5aae57:	b8 00 00 00 00       	mov    eax,0x0
  5aae5c:	84 c0                	test   al,al
  5aae5e:	74 2f                	je     5aae8f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795c1>
  5aae60:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5aae64:	48 89 c7             	mov    rdi,rax
  5aae67:	e8 28 4d 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5aae6c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5aae70:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5aae75:	74 18                	je     5aae8f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795c1>
  5aae77:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae7b:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  5aae81:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5aae85:	89 d6                	mov    esi,edx
  5aae87:	48 89 c7             	mov    rdi,rax
  5aae8a:	e8 1d 49 58 00       	call   b2f7ac <_ZN12KPetObserverD1Ev@@Base+0x125c>
  5aae8f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5aae93:	c7 80 e0 18 00 00 00 	mov    DWORD PTR [rax+0x18e0],0x0
  5aae9a:	00 00 00 
  5aae9d:	eb 1c                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aae9f:	90                   	nop
  5aaea0:	eb 19                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaea2:	90                   	nop
  5aaea3:	eb 16                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaea5:	90                   	nop
  5aaea6:	eb 13                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaea8:	90                   	nop
  5aaea9:	eb 10                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeab:	90                   	nop
  5aaeac:	eb 0d                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeae:	90                   	nop
  5aaeaf:	eb 0a                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeb1:	90                   	nop
  5aaeb2:	eb 07                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeb4:	90                   	nop
  5aaeb5:	eb 04                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeb7:	90                   	nop
  5aaeb8:	eb 01                	jmp    5aaebb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x795ed>
  5aaeba:	90                   	nop
  5aaebb:	48 81 c4 88 00 00 00 	add    rsp,0x88
  5aaec2:	5b                   	pop    rbx
  5aaec3:	c9                   	leave
  5aaec4:	c3                   	ret
