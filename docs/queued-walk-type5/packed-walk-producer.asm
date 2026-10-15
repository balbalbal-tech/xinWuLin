
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005b67a0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ed2>:
  5b67a0:	5b                   	pop    rbx
  5b67a1:	00 00                	add    BYTE PTR [rax],al
  5b67a3:	3c 03                	cmp    al,0x3
  5b67a5:	7f 21                	jg     5b67c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84efa>
  5b67a7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67ab:	8b 98 24 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b24]
  5b67b1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67b5:	48 89 c7             	mov    rdi,rax
  5b67b8:	e8 0d 37 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5b67bd:	39 c3                	cmp    ebx,eax
  5b67bf:	75 07                	jne    5b67c8 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84efa>
  5b67c1:	b8 01 00 00 00       	mov    eax,0x1
  5b67c6:	eb 05                	jmp    5b67cd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84eff>
  5b67c8:	b8 00 00 00 00       	mov    eax,0x0
  5b67cd:	84 c0                	test   al,al
  5b67cf:	0f 84 08 01 00 00    	je     5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b67d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b67d9:	8b 88 20 5b 00 00    	mov    ecx,DWORD PTR [rax+0x5b20]
  5b67df:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67e3:	8b 50 7c             	mov    edx,DWORD PTR [rax+0x7c]
  5b67e6:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b67ea:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  5b67ed:	89 c6                	mov    esi,eax
  5b67ef:	48 8b 05 f2 61 8d 01 	mov    rax,QWORD PTR [rip+0x18d61f2]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5b67f6:	48 8d b8 20 34 00 00 	lea    rdi,[rax+0x3420]
  5b67fd:	e8 08 ac 08 00       	call   64140a <_ZN11KResListSvrD1Ev@@Base+0x1725a>
  5b6802:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5b6805:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5b6809:	0f 8e ce 00 00 00    	jle    5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b680f:	48 8b 05 b2 7c 8d 01 	mov    rax,QWORD PTR [rip+0x18d7cb2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5b6816:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  5b681d:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  5b6820:	89 d6                	mov    esi,edx
  5b6822:	48 89 c7             	mov    rdi,rax
  5b6825:	e8 04 4c f0 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  5b682a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5b682e:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5b6833:	0f 84 92 00 00 00    	je     5b68cb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84ffd>
  5b6839:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b683d:	be 00 00 00 02       	mov    esi,0x2000000
  5b6842:	48 89 c7             	mov    rdi,rax
  5b6845:	e8 98 e0 f1 ff       	call   4d48e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15868>
  5b684a:	85 c0                	test   eax,eax
  5b684c:	74 07                	je     5b6855 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f87>
  5b684e:	b8 9a 00 00 00       	mov    eax,0x9a
  5b6853:	eb 05                	jmp    5b685a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x84f8c>
  5b6855:	b8 99 00 00 00       	mov    eax,0x99
  5b685a:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  5b685e:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5b6865:	89 c6                	mov    esi,eax
  5b6867:	48 89 d7             	mov    rdi,rdx
  5b686a:	e8 cb df f1 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5b686f:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5b6872:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5b6875:	89 c2                	mov    edx,eax
  5b6877:	c1 e2 10             	shl    edx,0x10
  5b687a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b687e:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  5b6881:	8d 1c 02             	lea    ebx,[rdx+rax*1]
  5b6884:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6888:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5b688e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5b6892:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5b6898:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5b689c:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  5b68a3:	00 
  5b68a4:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  5b68ab:	00 
  5b68ac:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  5b68b3:	41 b9 00 00 00 00    	mov    r9d,0x0
  5b68b9:	41 89 d8             	mov    r8d,ebx
  5b68bc:	be 02 00 00 00       	mov    esi,0x2
  5b68c1:	48 89 c7             	mov    rdi,rax
  5b68c4:	e8 89 61 ff ff       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  5b68c9:	eb 12                	jmp    5b68dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x8500f>
  5b68cb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5b68cf:	48 05 20 5b 00 00    	add    rax,0x5b20
  5b68d5:	48 89 c7             	mov    rdi,rax
  5b68d8:	e8 d7 a4 f5 ff       	call   510db4 <_ZN15KPlayerEventManD1Ev@@Base+0xd5e>
  5b68dd:	48                   	rex.W
  5b68de:	8b                   	.byte 0x8b
  5b68df:	45                   	rex.RB
