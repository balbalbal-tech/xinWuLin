
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005bf086 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d7b8>:
  5bf086:	55                   	push   rbp
  5bf087:	48 89 e5             	mov    rbp,rsp
  5bf08a:	53                   	push   rbx
  5bf08b:	48 83 ec 18          	sub    rsp,0x18
  5bf08f:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5bf093:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf097:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bf09d:	83 f8 03             	cmp    eax,0x3
  5bf0a0:	0f 84 c4 00 00 00    	je     5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf0a6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0aa:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf0b0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0b4:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf0ba:	39 c2                	cmp    edx,eax
  5bf0bc:	0f 8d a8 00 00 00    	jge    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf0c2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0c6:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf0cc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0d0:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf0d6:	c1 f8 02             	sar    eax,0x2
  5bf0d9:	39 c2                	cmp    edx,eax
  5bf0db:	7e 27                	jle    5bf104 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d836>
  5bf0dd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0e1:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf0e7:	0f be d8             	movsx  ebx,al
  5bf0ea:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf0ee:	b9 00 00 00 00       	mov    ecx,0x0
  5bf0f3:	ba 07 00 00 00       	mov    edx,0x7
  5bf0f8:	89 de                	mov    esi,ebx
  5bf0fa:	48 89 c7             	mov    rdi,rax
  5bf0fd:	e8 2a cf ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf102:	eb 66                	jmp    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf104:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf108:	8b 90 b0 18 00 00    	mov    edx,DWORD PTR [rax+0x18b0]
  5bf10e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf112:	8b 80 f8 12 00 00    	mov    eax,DWORD PTR [rax+0x12f8]
  5bf118:	d1 f8                	sar    eax,1
  5bf11a:	39 c2                	cmp    edx,eax
  5bf11c:	7e 27                	jle    5bf145 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d877>
  5bf11e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf122:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf128:	0f be d8             	movsx  ebx,al
  5bf12b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf12f:	b9 00 00 00 00       	mov    ecx,0x0
  5bf134:	ba 0f 00 00 00       	mov    edx,0xf
  5bf139:	89 de                	mov    esi,ebx
  5bf13b:	48 89 c7             	mov    rdi,rax
  5bf13e:	e8 e9 ce ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf143:	eb 25                	jmp    5bf16a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d89c>
  5bf145:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf149:	8b 80 f4 12 00 00    	mov    eax,DWORD PTR [rax+0x12f4]
  5bf14f:	0f be d8             	movsx  ebx,al
  5bf152:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf156:	b9 00 00 00 00       	mov    ecx,0x0
  5bf15b:	ba 1e 00 00 00       	mov    edx,0x1e
  5bf160:	89 de                	mov    esi,ebx
  5bf162:	48 89 c7             	mov    rdi,rax
  5bf165:	e8 c2 ce ff ff       	call   5bc02c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8a75e>
  5bf16a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf16e:	48 89 c7             	mov    rdi,rax
  5bf171:	e8 40 64 ff ff       	call   5b55b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x83ce8>
  5bf176:	85 c0                	test   eax,eax
  5bf178:	0f 95 c0             	setne  al
  5bf17b:	84 c0                	test   al,al
  5bf17d:	74 60                	je     5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf17f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf183:	be 05 00 00 00       	mov    esi,0x5
  5bf188:	48 89 c7             	mov    rdi,rax
  5bf18b:	e8 76 57 f1 ff       	call   4d4906 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1588c>
  5bf190:	85 c0                	test   eax,eax
  5bf192:	0f 95 c0             	setne  al
  5bf195:	84 c0                	test   al,al
  5bf197:	74 1d                	je     5bf1b6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d8e8>
  5bf199:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf19d:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  5bf1a3:	83 f8 05             	cmp    eax,0x5
  5bf1a6:	74 37                	je     5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1a8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ac:	48 89 c7             	mov    rdi,rax
  5bf1af:	e8 2c af ff ff       	call   5ba0e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88812>
  5bf1b4:	eb 29                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1b6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1ba:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5bf1c0:	83 f8 0b             	cmp    eax,0xb
  5bf1c3:	75 0e                	jne    5bf1d3 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d905>
  5bf1c5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1c9:	48 89 c7             	mov    rdi,rax
  5bf1cc:	e8 8f b2 ff ff       	call   5ba460 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x88b92>
  5bf1d1:	eb 0c                	jmp    5bf1df <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8d911>
  5bf1d3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5bf1d7:	48 89 c7             	mov    rdi,rax
  5bf1da:	e8 97 70 ff ff       	call   5b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>
  5bf1df:	48 83 c4 18          	add    rsp,0x18
  5bf1e3:	5b                   	pop    rbx
  5bf1e4:	c9                   	leave
  5bf1e5:	c3                   	ret
