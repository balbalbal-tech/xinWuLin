
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005c97fc <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97f2e>:
  5c97fc:	c7 85 f4 fd ff ff 00 	mov    DWORD PTR [rbp-0x20c],0x0
  5c9803:	00 00 00 
  5c9806:	c7 85 f8 fd ff ff 00 	mov    DWORD PTR [rbp-0x208],0x0
  5c980d:	00 00 00 
  5c9810:	c7 85 fc fd ff ff 00 	mov    DWORD PTR [rbp-0x204],0x0
  5c9817:	00 00 00 
  5c981a:	c7 85 00 fe ff ff 00 	mov    DWORD PTR [rbp-0x200],0x0
  5c9821:	00 00 00 
  5c9824:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c982b:	48 89 c7             	mov    rdi,rax
  5c982e:	e8 bb 06 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5c9833:	85 c0                	test   eax,eax
  5c9835:	74 63                	je     5c989a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fcc>
  5c9837:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c983e:	48 89 c7             	mov    rdi,rax
  5c9841:	e8 a8 06 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5c9846:	85 c0                	test   eax,eax
  5c9848:	74 50                	je     5c989a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fcc>
  5c984a:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9851:	0f b7 90 d6 00 00 00 	movzx  edx,WORD PTR [rax+0xd6]
  5c9858:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c985f:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c9866:	66 39 c2             	cmp    dx,ax
  5c9869:	7e 2f                	jle    5c989a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fcc>
  5c986b:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9872:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c9879:	66 83 f8 4f          	cmp    ax,0x4f
  5c987d:	7e 1b                	jle    5c989a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fcc>
  5c987f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9886:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c988d:	66 83 f8 4a          	cmp    ax,0x4a
  5c9891:	7e 07                	jle    5c989a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fcc>
  5c9893:	b8 01 00 00 00       	mov    eax,0x1
  5c9898:	eb 05                	jmp    5c989f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x97fd1>
  5c989a:	b8 00 00 00 00       	mov    eax,0x0
  5c989f:	84 c0                	test   al,al
  5c98a1:	74 58                	je     5c98fb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9802d>
  5c98a3:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c98aa:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c98b1:	0f bf d0             	movsx  edx,ax
  5c98b4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c98bb:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  5c98c2:	98                   	cwde
  5c98c3:	89 d3                	mov    ebx,edx
  5c98c5:	29 c3                	sub    ebx,eax
  5c98c7:	89 d8                	mov    eax,ebx
  5c98c9:	89 85 04 fe ff ff    	mov    DWORD PTR [rbp-0x1fc],eax
  5c98cf:	8b 95 04 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1fc]
  5c98d5:	89 d0                	mov    eax,edx
  5c98d7:	01 c0                	add    eax,eax
  5c98d9:	01 d0                	add    eax,edx
  5c98db:	89 85 f8 fd ff ff    	mov    DWORD PTR [rbp-0x208],eax
  5c98e1:	83 85 f8 fd ff ff 07 	add    DWORD PTR [rbp-0x208],0x7
  5c98e8:	83 bd f8 fd ff ff 19 	cmp    DWORD PTR [rbp-0x208],0x19
  5c98ef:	7e 0a                	jle    5c98fb <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9802d>
  5c98f1:	c7 85 f8 fd ff ff 19 	mov    DWORD PTR [rbp-0x208],0x19
  5c98f8:	00 00 00 
  5c98fb:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9902:	48 89 c7             	mov    rdi,rax
  5c9905:	e8 e4 05 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5c990a:	85 c0                	test   eax,eax
  5c990c:	74 1a                	je     5c9928 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9805a>
  5c990e:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9915:	48 89 c7             	mov    rdi,rax
  5c9918:	e8 d1 05 ef ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5c991d:	85 c0                	test   eax,eax
  5c991f:	74 07                	je     5c9928 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9805a>
  5c9921:	b8 01 00 00 00       	mov    eax,0x1
  5c9926:	eb 05                	jmp    5c992d <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9805f>
  5c9928:	b8 00 00 00 00       	mov    eax,0x0
  5c992d:	84 c0                	test   al,al
  5c992f:	74 40                	je     5c9971 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x980a3>
  5c9931:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9938:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c993e:	be d6 01 00 00       	mov    esi,0x1d6
  5c9943:	48 89 c7             	mov    rdi,rax
  5c9946:	e8 ef ae f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c994b:	89 85 00 fe ff ff    	mov    DWORD PTR [rbp-0x200],eax
  5c9951:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9958:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c995e:	be d7 01 00 00       	mov    esi,0x1d7
  5c9963:	48 89 c7             	mov    rdi,rax
  5c9966:	e8 cf ae f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c996b:	89 85 fc fd ff ff    	mov    DWORD PTR [rbp-0x204],eax
