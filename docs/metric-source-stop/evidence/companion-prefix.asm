
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b6276 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x849a8>:
  5b6276:	55                   	push   rbp
  5b6277:	48 89 e5             	mov    rbp,rsp
  5b627a:	53                   	push   rbx
  5b627b:	48 83 ec 58          	sub    rsp,0x58
  5b627f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5b6283:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6287:	48 89 c7             	mov    rdi,rax
  5b628a:	e8 5f 3c f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5b628f:	85 c0                	test   eax,eax
  5b6291:	0f 95 c0             	setne  al
  5b6294:	84 c0                	test   al,al
  5b6296:	0f 84 0a 01 00 00    	je     5b63a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ad8>
  5b629c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62a0:	48 89 c7             	mov    rdi,rax
  5b62a3:	e8 ec 98 04 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5b62a8:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  5b62ac:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62b0:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62b7:	3c ff                	cmp    al,0xff
  5b62b9:	74 30                	je     5b62eb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84a1d>
  5b62bb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62bf:	0f b6 80 2c 5b 00 00 	movzx  eax,BYTE PTR [rax+0x5b2c]
  5b62c6:	3c 03                	cmp    al,0x3
  5b62c8:	7f 21                	jg     5b62eb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84a1d>
  5b62ca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62ce:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b62d4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b62d8:	48 89 c7             	mov    rdi,rax
  5b62db:	e8 ea 3b f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b62e0:	39 c3                	cmp    ebx,eax
  5b62e2:	75 07                	jne    5b62eb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84a1d>
  5b62e4:	b8 01 00 00 00       	mov    eax,0x1
  5b62e9:	eb 05                	jmp    5b62f0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84a22>
  5b62eb:	b8 00 00 00 00       	mov    eax,0x0
  5b62f0:	84 c0                	test   al,al
  5b62f2:	0f 84 ae 00 00 00    	je     5b63a6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ad8>
  5b62f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b62fc:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b6302:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b6306:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b6309:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5b630d:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b6310:	89 c6                	mov    esi,eax
  5b6312:	48 8b 05 cf 66 8d 01 	mov    rax,QWORD PTR [rip+0x18d66cf]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b6319:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b6320:	e8 e5 b0 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
