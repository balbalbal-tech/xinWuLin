
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006495a0 <_ZN11KResListSvrD1Ev@@Base+0x1f3f0>:
  6495a0:	55                                              	push   rbp
  6495a1:	48 89 e5                                        	mov    rbp,rsp
  6495a4:	41 54                                           	push   r12
  6495a6:	53                                              	push   rbx
  6495a7:	48 81 ec f0 01 00 00                            	sub    rsp,0x1f0
  6495ae:	48 89 bd 28 fe ff ff                            	mov    QWORD PTR [rbp-0x1d8],rdi
  6495b5:	48 89 b5 20 fe ff ff                            	mov    QWORD PTR [rbp-0x1e0],rsi
  6495bc:	48 89 95 18 fe ff ff                            	mov    QWORD PTR [rbp-0x1e8],rdx
  6495c3:	48 c7 45 b0 00 00 00 00                         	mov    QWORD PTR [rbp-0x50],0x0
  6495cb:	48 c7 45 b8 00 00 00 00                         	mov    QWORD PTR [rbp-0x48],0x0
  6495d3:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  6495da:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6495dd:	48 83 c0 08                                     	add    rax,0x8
  6495e1:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  6495e4:	48 8b 95 20 fe ff ff                            	mov    rdx,QWORD PTR [rbp-0x1e0]
  6495eb:	48 89 d7                                        	mov    rdi,rdx
  6495ee:	ff d0                                           	call   rax
  6495f0:	85 c0                                           	test   eax,eax
  6495f2:	0f 95 c0                                        	setne  al
  6495f5:	84 c0                                           	test   al,al
  6495f7:	74 33                                           	je     64962c <_ZN11KResListSvrD1Ev@@Base+0x1f47c>
  6495f9:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  649600:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  649604:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649608:	8b 90 78 01 00 00                               	mov    edx,DWORD PTR [rax+0x178]
  64960e:	48 8b 05 b3 4e 84 01                            	mov    rax,QWORD PTR [rip+0x1844eb3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649615:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  64961c:	89 d6                                           	mov    esi,edx
  64961e:	48 89 c7                                        	mov    rdi,rax
  649621:	e8 08 1e e7 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  649626:	48 89 45 b0                                     	mov    QWORD PTR [rbp-0x50],rax
  64962a:	eb 5a                                           	jmp    649686 <_ZN11KResListSvrD1Ev@@Base+0x1f4d6>
  64962c:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  649633:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  649636:	48 83 c0 10                                     	add    rax,0x10
  64963a:	48 8b 00                                        	mov    rax,QWORD PTR [rax]
  64963d:	48 8b 95 20 fe ff ff                            	mov    rdx,QWORD PTR [rbp-0x1e0]
  649644:	48 89 d7                                        	mov    rdi,rdx
  649647:	ff d0                                           	call   rax
  649649:	85 c0                                           	test   eax,eax
  64964b:	0f 95 c0                                        	setne  al
  64964e:	84 c0                                           	test   al,al
  649650:	0f 84 a6 0a 00 00                               	je     64a0fc <_ZN11KResListSvrD1Ev@@Base+0x1ff4c>
  649656:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  64965d:	48 89 45 b0                                     	mov    QWORD PTR [rbp-0x50],rax
  649661:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649665:	48 89 c7                                        	mov    rdi,rax
  649668:	e8 81 08 e7 ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  64966d:	85 c0                                           	test   eax,eax
  64966f:	0f 95 c0                                        	setne  al
  649672:	84 c0                                           	test   al,al
  649674:	74 10                                           	je     649686 <_ZN11KResListSvrD1Ev@@Base+0x1f4d6>
  649676:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64967a:	48 89 c7                                        	mov    rdi,rax
  64967d:	e8 12 65 fb ff                                  	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  649682:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  649686:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  64968d:	ba 4b 01 00 00                                  	mov    edx,0x14b
  649692:	be 00 00 00 00                                  	mov    esi,0x0
  649697:	48 89 c7                                        	mov    rdi,rax
  64969a:	e8 c9 1b e0 ff                                  	call   44b268 <memset@plt>
  64969f:	48 8d 45 80                                     	lea    rax,[rbp-0x80]
  6496a3:	ba 20 00 00 00                                  	mov    edx,0x20
  6496a8:	be 00 00 00 00                                  	mov    esi,0x0
  6496ad:	48 89 c7                                        	mov    rdi,rax
  6496b0:	e8 b3 1b e0 ff                                  	call   44b268 <memset@plt>
  6496b5:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  6496ba:	74 1a                                           	je     6496d6 <_ZN11KResListSvrD1Ev@@Base+0x1f526>
  6496bc:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6496c0:	48 8d 90 c0 00 00 00                            	lea    rdx,[rax+0xc0]
  6496c7:	48 8d 45 80                                     	lea    rax,[rbp-0x80]
  6496cb:	48 89 c6                                        	mov    rsi,rax
  6496ce:	48 89 d7                                        	mov    rdi,rdx
  6496d1:	e8 a8 7c fe ff                                  	call   63137e <_ZN11KResListSvrD1Ev@@Base+0x71ce>
  6496d6:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6496da:	48 05 ac 00 00 00                               	add    rax,0xac
  6496e0:	48 89 c7                                        	mov    rdi,rax
  6496e3:	e8 f0 1c e0 ff                                  	call   44b3d8 <strlen@plt>
  6496e8:	05 2c 01 00 00                                  	add    eax,0x12c
  6496ed:	89 45 c4                                        	mov    DWORD PTR [rbp-0x3c],eax
  6496f0:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  6496f3:	83 e8 01                                        	sub    eax,0x1
  6496f6:	66 89 45 ca                                     	mov    WORD PTR [rbp-0x36],ax
  6496fa:	0f b7 45 ca                                     	movzx  eax,WORD PTR [rbp-0x36]
  6496fe:	89 85 31 fe ff ff                               	mov    DWORD PTR [rbp-0x1cf],eax
  649704:	c6 85 30 fe ff ff 24                            	mov    BYTE PTR [rbp-0x1d0],0x24
  64970b:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64970f:	48 89 c7                                        	mov    rdi,rax
  649712:	e8 b3 07 e7 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  649717:	89 85 35 fe ff ff                               	mov    DWORD PTR [rbp-0x1cb],eax
  64971d:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649721:	48 89 c7                                        	mov    rdi,rax
  649724:	e8 a5 b1 e8 ff                                  	call   4d48ce <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15854>
  649729:	89 85 43 fe ff ff                               	mov    DWORD PTR [rbp-0x1bd],eax
  64972f:	48 8d 55 ac                                     	lea    rdx,[rbp-0x54]
  649733:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  64973a:	48 8d 58 09                                     	lea    rbx,[rax+0x9]
  64973e:	48 8b 85 20 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1e0]
  649745:	48 89 d1                                        	mov    rcx,rdx
  649748:	48 89 da                                        	mov    rdx,rbx
  64974b:	48 89 c6                                        	mov    rsi,rax
  64974e:	48 8b 05 93 32 84 01                            	mov    rax,QWORD PTR [rip+0x1843293]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  649755:	48 8d b8 20 34 00 00                            	lea    rdi,[rax+0x3420]
  64975c:	e8 9f 6e ff ff                                  	call   640600 <_ZN11KResListSvrD1Ev@@Base+0x16450>
  649761:	8b 85 39 fe ff ff                               	mov    eax,DWORD PTR [rbp-0x1c7]
  649767:	8b 55 ac                                        	mov    edx,DWORD PTR [rbp-0x54]
  64976a:	c1 e2 18                                        	shl    edx,0x18
  64976d:	01 d0                                           	add    eax,edx
  64976f:	89 85 39 fe ff ff                               	mov    DWORD PTR [rbp-0x1c7],eax
  649775:	8b 45 ac                                        	mov    eax,DWORD PTR [rbp-0x54]
  649778:	25 00 ff ff 00                                  	and    eax,0xffff00
  64977d:	c1 f8 08                                        	sar    eax,0x8
  649780:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  649786:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64978a:	48 05 c0 01 00 00                               	add    rax,0x1c0
  649790:	be 01 00 00 00                                  	mov    esi,0x1
  649795:	48 89 c7                                        	mov    rdi,rax
  649798:	e8 9d b0 e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64979d:	3d 10 27 00 00                                  	cmp    eax,0x2710
  6497a2:	0f 9f c0                                        	setg   al
  6497a5:	84 c0                                           	test   al,al
  6497a7:	74 78                                           	je     649821 <_ZN11KResListSvrD1Ev@@Base+0x1f671>
  6497a9:	44 8b a5 3d fe ff ff                            	mov    r12d,DWORD PTR [rbp-0x1c3]
  6497b0:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6497b4:	48 05 c0 01 00 00                               	add    rax,0x1c0
  6497ba:	be 02 00 00 00                                  	mov    esi,0x2
  6497bf:	48 89 c7                                        	mov    rdi,rax
  6497c2:	e8 73 b0 e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6497c7:	89 c3                                           	mov    ebx,eax
  6497c9:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6497cd:	48 05 c0 01 00 00                               	add    rax,0x1c0
  6497d3:	be 01 00 00 00                                  	mov    esi,0x1
  6497d8:	48 89 c7                                        	mov    rdi,rax
  6497db:	e8 5a b0 e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6497e0:	89 c1                                           	mov    ecx,eax
  6497e2:	ba 1f 85 eb 51                                  	mov    edx,0x51eb851f
  6497e7:	89 c8                                           	mov    eax,ecx
  6497e9:	f7 ea                                           	imul   edx
  6497eb:	c1 fa 05                                        	sar    edx,0x5
  6497ee:	89 c8                                           	mov    eax,ecx
  6497f0:	c1 f8 1f                                        	sar    eax,0x1f
  6497f3:	89 d1                                           	mov    ecx,edx
  6497f5:	29 c1                                           	sub    ecx,eax
  6497f7:	89 8d 08 fe ff ff                               	mov    DWORD PTR [rbp-0x1f8],ecx
  6497fd:	89 da                                           	mov    edx,ebx
  6497ff:	89 d0                                           	mov    eax,edx
  649801:	c1 fa 1f                                        	sar    edx,0x1f
  649804:	f7 bd 08 fe ff ff                               	idiv   DWORD PTR [rbp-0x1f8]
  64980a:	25 ff 00 00 00                                  	and    eax,0xff
  64980f:	c1 e0 10                                        	shl    eax,0x10
  649812:	41 8d 04 04                                     	lea    eax,[r12+rax*1]
  649816:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  64981c:	e9 81 00 00 00                                  	jmp    6498a2 <_ZN11KResListSvrD1Ev@@Base+0x1f6f2>
  649821:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649825:	48 05 c0 01 00 00                               	add    rax,0x1c0
  64982b:	be 01 00 00 00                                  	mov    esi,0x1
  649830:	48 89 c7                                        	mov    rdi,rax
  649833:	e8 02 b0 e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  649838:	85 c0                                           	test   eax,eax
  64983a:	0f 9f c0                                        	setg   al
  64983d:	84 c0                                           	test   al,al
  64983f:	74 61                                           	je     6498a2 <_ZN11KResListSvrD1Ev@@Base+0x1f6f2>
  649841:	44 8b a5 3d fe ff ff                            	mov    r12d,DWORD PTR [rbp-0x1c3]
  649848:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64984c:	48 05 c0 01 00 00                               	add    rax,0x1c0
  649852:	be 02 00 00 00                                  	mov    esi,0x2
  649857:	48 89 c7                                        	mov    rdi,rax
  64985a:	e8 db af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64985f:	6b d8 64                                        	imul   ebx,eax,0x64
  649862:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649866:	48 05 c0 01 00 00                               	add    rax,0x1c0
  64986c:	be 01 00 00 00                                  	mov    esi,0x1
  649871:	48 89 c7                                        	mov    rdi,rax
  649874:	e8 c1 af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  649879:	89 85 0c fe ff ff                               	mov    DWORD PTR [rbp-0x1f4],eax
  64987f:	89 da                                           	mov    edx,ebx
  649881:	89 d0                                           	mov    eax,edx
  649883:	c1 fa 1f                                        	sar    edx,0x1f
  649886:	f7 bd 0c fe ff ff                               	idiv   DWORD PTR [rbp-0x1f4]
  64988c:	89 c1                                           	mov    ecx,eax
  64988e:	89 c8                                           	mov    eax,ecx
  649890:	25 ff 00 00 00                                  	and    eax,0xff
  649895:	c1 e0 10                                        	shl    eax,0x10
  649898:	41 8d 04 04                                     	lea    eax,[r12+rax*1]
  64989c:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  6498a2:	8b 95 3d fe ff ff                               	mov    edx,DWORD PTR [rbp-0x1c3]
  6498a8:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498ac:	0f b6 80 94 00 00 00                            	movzx  eax,BYTE PTR [rax+0x94]
  6498b3:	0f be c0                                        	movsx  eax,al
  6498b6:	83 e0 3f                                        	and    eax,0x3f
  6498b9:	c1 e0 18                                        	shl    eax,0x18
  6498bc:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  6498bf:	89 85 3d fe ff ff                               	mov    DWORD PTR [rbp-0x1c3],eax
  6498c5:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498c9:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  6498cf:	88 85 47 fe ff ff                               	mov    BYTE PTR [rbp-0x1b9],al
  6498d5:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498d9:	0f b6 80 d0 00 00 00                            	movzx  eax,BYTE PTR [rax+0xd0]
  6498e0:	88 85 48 fe ff ff                               	mov    BYTE PTR [rbp-0x1b8],al
  6498e6:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6498ea:	48 05 c0 01 00 00                               	add    rax,0x1c0
  6498f0:	be 99 00 00 00                                  	mov    esi,0x99
  6498f5:	48 89 c7                                        	mov    rdi,rax
  6498f8:	e8 3d af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6498fd:	88 85 6d fe ff ff                               	mov    BYTE PTR [rbp-0x193],al
  649903:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649907:	48 05 c0 01 00 00                               	add    rax,0x1c0
  64990d:	be 9a 00 00 00                                  	mov    esi,0x9a
  649912:	48 89 c7                                        	mov    rdi,rax
  649915:	e8 20 af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  64991a:	88 85 6e fe ff ff                               	mov    BYTE PTR [rbp-0x192],al
  649920:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649924:	48 05 c0 01 00 00                               	add    rax,0x1c0
  64992a:	be 2d 00 00 00                                  	mov    esi,0x2d
  64992f:	48 89 c7                                        	mov    rdi,rax
  649932:	e8 03 af e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  649937:	66 89 85 6f fe ff ff                            	mov    WORD PTR [rbp-0x191],ax
  64993e:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649942:	0f b6 80 d2 00 00 00                            	movzx  eax,BYTE PTR [rax+0xd2]
  649949:	88 85 72 fe ff ff                               	mov    BYTE PTR [rbp-0x18e],al
  64994f:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649953:	48 05 c0 01 00 00                               	add    rax,0x1c0
  649959:	be 9f 00 00 00                                  	mov    esi,0x9f
  64995e:	48 89 c7                                        	mov    rdi,rax
  649961:	e8 d4 ae e8 ff                                  	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  649966:	88 85 71 fe ff ff                               	mov    BYTE PTR [rbp-0x18f],al
  64996c:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649970:	48 89 c7                                        	mov    rdi,rax
  649973:	e8 5e 83 f5 ff                                  	call   5a1cd6 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x70408>
  649978:	88 85 6c fe ff ff                               	mov    BYTE PTR [rbp-0x194],al
  64997e:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649982:	8b 80 f4 12 00 00                               	mov    eax,DWORD PTR [rax+0x12f4]
  649988:	89 85 73 fe ff ff                               	mov    DWORD PTR [rbp-0x18d],eax
  64998e:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649992:	8b 80 f8 12 00 00                               	mov    eax,DWORD PTR [rax+0x12f8]
  649998:	89 85 77 fe ff ff                               	mov    DWORD PTR [rbp-0x189],eax
  64999e:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6499a2:	8b 80 fc 12 00 00                               	mov    eax,DWORD PTR [rax+0x12fc]
  6499a8:	89 85 7b fe ff ff                               	mov    DWORD PTR [rbp-0x185],eax
  6499ae:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6499b2:	8b 80 00 13 00 00                               	mov    eax,DWORD PTR [rax+0x1300]
  6499b8:	89 85 7f fe ff ff                               	mov    DWORD PTR [rbp-0x181],eax
  6499be:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  6499c2:	8b 80 04 13 00 00                               	mov    eax,DWORD PTR [rax+0x1304]
  6499c8:	89 85 83 fe ff ff                               	mov    DWORD PTR [rbp-0x17d],eax
  6499ce:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  6499d3:	0f 84 8f 00 00 00                               	je     649a68 <_ZN11KResListSvrD1Ev@@Base+0x1f8b8>
  6499d9:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6499dd:	0f b6 80 2d 5b 00 00                            	movzx  eax,BYTE PTR [rax+0x5b2d]
  6499e4:	84 c0                                           	test   al,al
  6499e6:	74 23                                           	je     649a0b <_ZN11KResListSvrD1Ev@@Base+0x1f85b>
  6499e8:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6499ec:	0f b6 80 2c 5b 00 00                            	movzx  eax,BYTE PTR [rax+0x5b2c]
  6499f3:	88 85 89 fe ff ff                               	mov    BYTE PTR [rbp-0x177],al
  6499f9:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  6499fd:	8b 80 20 5b 00 00                               	mov    eax,DWORD PTR [rax+0x5b20]
  649a03:	89 85 8a fe ff ff                               	mov    DWORD PTR [rbp-0x176],eax
  649a09:	eb 11                                           	jmp    649a1c <_ZN11KResListSvrD1Ev@@Base+0x1f86c>
  649a0b:	c6 85 89 fe ff ff ff                            	mov    BYTE PTR [rbp-0x177],0xff
  649a12:	c7 85 8a fe ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0x176],0x0
  649a1c:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649a20:	48 05 d0 5f 00 00                               	add    rax,0x5fd0
  649a26:	48 89 c7                                        	mov    rdi,rax
  649a29:	e8 8c ee ec ff                                  	call   5188ba <_ZN15KPlayerEventManD1Ev@@Base+0x8864>
  649a2e:	88 85 87 fe ff ff                               	mov    BYTE PTR [rbp-0x179],al
  649a34:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649a38:	48 05 d0 5f 00 00                               	add    rax,0x5fd0
  649a3e:	48 89 c7                                        	mov    rdi,rax
  649a41:	e8 a0 db ec ff                                  	call   5175e6 <_ZN15KPlayerEventManD1Ev@@Base+0x7590>
  649a46:	89 c3                                           	mov    ebx,eax
  649a48:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649a4c:	48 05 d0 5f 00 00                               	add    rax,0x5fd0
  649a52:	48 89 c7                                        	mov    rdi,rax
  649a55:	e8 fa ad e8 ff                                  	call   4d4854 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157da>
  649a5a:	c1 e0 04                                        	shl    eax,0x4
  649a5d:	8d 04 03                                        	lea    eax,[rbx+rax*1]
  649a60:	88 85 88 fe ff ff                               	mov    BYTE PTR [rbp-0x178],al
  649a66:	eb 45                                           	jmp    649aad <_ZN11KResListSvrD1Ev@@Base+0x1f8fd>
  649a68:	c6 85 89 fe ff ff ff                            	mov    BYTE PTR [rbp-0x177],0xff
  649a6f:	c7 85 8a fe ff ff 00 00 00 00                   	mov    DWORD PTR [rbp-0x176],0x0
  649a79:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649a7d:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  649a83:	83 f8 0d                                        	cmp    eax,0xd
  649a86:	75 1e                                           	jne    649aa6 <_ZN11KResListSvrD1Ev@@Base+0x1f8f6>
  649a88:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  649a8c:	48 8b 85 28 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1d8]
  649a93:	48 89 d6                                        	mov    rsi,rdx
  649a96:	48 89 c7                                        	mov    rdi,rax
  649a99:	e8 6e 4d 00 00                                  	call   64e80c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3cec>
  649a9e:	88 85 87 fe ff ff                               	mov    BYTE PTR [rbp-0x179],al
  649aa4:	eb 07                                           	jmp    649aad <_ZN11KResListSvrD1Ev@@Base+0x1f8fd>
  649aa6:	c6 85 87 fe ff ff 00                            	mov    BYTE PTR [rbp-0x179],0x0
  649aad:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ab1:	0f b7 80 9c 01 00 00                            	movzx  eax,WORD PTR [rax+0x19c]
  649ab8:	66 89 85 4f fe ff ff                            	mov    WORD PTR [rbp-0x1b1],ax
  649abf:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ac3:	0f b7 80 96 01 00 00                            	movzx  eax,WORD PTR [rax+0x196]
  649aca:	66 89 85 4d fe ff ff                            	mov    WORD PTR [rbp-0x1b3],ax
  649ad1:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ad5:	0f b7 80 9a 01 00 00                            	movzx  eax,WORD PTR [rax+0x19a]
  649adc:	66 89 85 4b fe ff ff                            	mov    WORD PTR [rbp-0x1b5],ax
  649ae3:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ae7:	0f b7 80 94 01 00 00                            	movzx  eax,WORD PTR [rax+0x194]
  649aee:	66 89 85 49 fe ff ff                            	mov    WORD PTR [rbp-0x1b7],ax
  649af5:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649af9:	0f b7 80 9e 01 00 00                            	movzx  eax,WORD PTR [rax+0x19e]
  649b00:	66 89 85 5a fe ff ff                            	mov    WORD PTR [rbp-0x1a6],ax
  649b07:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649b0b:	0f b7 80 98 01 00 00                            	movzx  eax,WORD PTR [rax+0x198]
  649b12:	66 89 85 58 fe ff ff                            	mov    WORD PTR [rbp-0x1a8],ax
  649b19:	c7 45 cc 00 00 00 00                            	mov    DWORD PTR [rbp-0x34],0x0
  649b20:	eb 7c                                           	jmp    649b9e <_ZN11KResListSvrD1Ev@@Base+0x1f9ee>
  649b22:	8b 55 cc                                        	mov    edx,DWORD PTR [rbp-0x34]
  649b25:	8b 4d cc                                        	mov    ecx,DWORD PTR [rbp-0x34]
  649b28:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649b2c:	48 63 c9                                        	movsxd rcx,ecx
  649b2f:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  649b36:	0f b7 44 48 08                                  	movzx  eax,WORD PTR [rax+rcx*2+0x8]
  649b3b:	48 63 d2                                        	movsxd rdx,edx
  649b3e:	48 83 c2 10                                     	add    rdx,0x10
  649b42:	66 89 84 55 3e fe ff ff                         	mov    WORD PTR [rbp+rdx*2-0x1c2],ax
  649b4a:	8b 55 cc                                        	mov    edx,DWORD PTR [rbp-0x34]
  649b4d:	8b 4d cc                                        	mov    ecx,DWORD PTR [rbp-0x34]
  649b50:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649b54:	48 63 c9                                        	movsxd rcx,ecx
  649b57:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  649b5e:	0f b7 44 48 0c                                  	movzx  eax,WORD PTR [rax+rcx*2+0xc]
  649b63:	48 63 d2                                        	movsxd rdx,edx
  649b66:	48 83 c2 18                                     	add    rdx,0x18
  649b6a:	66 89 84 55 32 fe ff ff                         	mov    WORD PTR [rbp+rdx*2-0x1ce],ax
  649b72:	8b 55 cc                                        	mov    edx,DWORD PTR [rbp-0x34]
  649b75:	8b 4d cc                                        	mov    ecx,DWORD PTR [rbp-0x34]
  649b78:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649b7c:	48 63 c9                                        	movsxd rcx,ecx
  649b7f:	48 81 c1 d0 00 00 00                            	add    rcx,0xd0
  649b86:	0f b7 44 48 10                                  	movzx  eax,WORD PTR [rax+rcx*2+0x10]
  649b8b:	48 63 d2                                        	movsxd rdx,edx
  649b8e:	48 83 c2 18                                     	add    rdx,0x18
  649b92:	66 89 84 55 36 fe ff ff                         	mov    WORD PTR [rbp+rdx*2-0x1ca],ax
  649b9a:	83 45 cc 01                                     	add    DWORD PTR [rbp-0x34],0x1
  649b9e:	83 7d cc 01                                     	cmp    DWORD PTR [rbp-0x34],0x1
  649ba2:	0f 9e c0                                        	setle  al
  649ba5:	84 c0                                           	test   al,al
  649ba7:	0f 85 75 ff ff ff                               	jne    649b22 <_ZN11KResListSvrD1Ev@@Base+0x1f972>
  649bad:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649bb1:	0f b7 80 a0 01 00 00                            	movzx  eax,WORD PTR [rax+0x1a0]
  649bb8:	66 89 85 51 fe ff ff                            	mov    WORD PTR [rbp-0x1af],ax
  649bbf:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649bc3:	48 89 c7                                        	mov    rdi,rax
  649bc6:	e8 1b ec 46 00                                  	call   ab87e6 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x23978>
  649bcb:	84 c0                                           	test   al,al
  649bcd:	0f 84 8c 00 00 00                               	je     649c5f <_ZN11KResListSvrD1Ev@@Base+0x1faaf>
  649bd3:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649bd7:	48 05 a8 03 00 00                               	add    rax,0x3a8
  649bdd:	be 02 00 00 00                                  	mov    esi,0x2
  649be2:	48 89 c7                                        	mov    rdi,rax
  649be5:	e8 92 fd 11 00                                  	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  649bea:	89 c2                                           	mov    edx,eax
  649bec:	48 8b 05 d5 48 84 01                            	mov    rax,QWORD PTR [rip+0x18448d5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649bf3:	48 8b 80 f8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9f8]
  649bfa:	89 d6                                           	mov    esi,edx
  649bfc:	48 89 c7                                        	mov    rdi,rax
  649bff:	e8 7c a2 ea ff                                  	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  649c04:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  649c08:	48 83 7d d0 00                                  	cmp    QWORD PTR [rbp-0x30],0x0
  649c0d:	74 47                                           	je     649c56 <_ZN11KResListSvrD1Ev@@Base+0x1faa6>
  649c0f:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649c13:	48 05 60 10 09 00                               	add    rax,0x91060
  649c19:	48 89 c7                                        	mov    rdi,rax
  649c1c:	e8 49 f3 00 00                                  	call   658f6a <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe44a>
  649c21:	89 c3                                           	mov    ebx,eax
  649c23:	66 81 e3 ff 07                                  	and    bx,0x7ff
  649c28:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  649c2c:	48 89 c7                                        	mov    rdi,rax
  649c2f:	e8 52 33 10 00                                  	call   74cf86 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d3b2>
  649c34:	c1 e0 0b                                        	shl    eax,0xb
  649c37:	85 c0                                           	test   eax,eax
  649c39:	74 07                                           	je     649c42 <_ZN11KResListSvrD1Ev@@Base+0x1fa92>
  649c3b:	b8 01 00 00 00                                  	mov    eax,0x1
  649c40:	eb 05                                           	jmp    649c47 <_ZN11KResListSvrD1Ev@@Base+0x1fa97>
  649c42:	b8 00 00 00 00                                  	mov    eax,0x0
  649c47:	0f b6 c0                                        	movzx  eax,al
  649c4a:	8d 04 03                                        	lea    eax,[rbx+rax*1]
  649c4d:	66 89 85 53 fe ff ff                            	mov    WORD PTR [rbp-0x1ad],ax
  649c54:	eb 09                                           	jmp    649c5f <_ZN11KResListSvrD1Ev@@Base+0x1faaf>
  649c56:	66 c7 85 53 fe ff ff 00 00                      	mov    WORD PTR [rbp-0x1ad],0x0
  649c5f:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649c63:	be 01 00 00 00                                  	mov    esi,0x1
  649c68:	48 89 c7                                        	mov    rdi,rax
  649c6b:	e8 ac f1 00 00                                  	call   658e1c <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe2fc>
  649c70:	66 89 85 55 fe ff ff                            	mov    WORD PTR [rbp-0x1ab],ax
  649c77:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649c7b:	0f b6 80 a2 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1a2]
  649c82:	88 85 57 fe ff ff                               	mov    BYTE PTR [rbp-0x1a9],al
  649c88:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649c8c:	0f b7 80 a4 01 00 00                            	movzx  eax,WORD PTR [rax+0x1a4]
  649c93:	66 89 85 5c fe ff ff                            	mov    WORD PTR [rbp-0x1a4],ax
  649c9a:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649c9e:	0f b6 80 b7 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1b7]
  649ca5:	84 c0                                           	test   al,al
  649ca7:	74 34                                           	je     649cdd <_ZN11KResListSvrD1Ev@@Base+0x1fb2d>
  649ca9:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649cad:	0f b6 80 b6 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1b6]
  649cb4:	88 85 f3 fe ff ff                               	mov    BYTE PTR [rbp-0x10d],al
  649cba:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649cbe:	0f b6 80 b7 01 00 00                            	movzx  eax,BYTE PTR [rax+0x1b7]
  649cc5:	88 85 f4 fe ff ff                               	mov    BYTE PTR [rbp-0x10c],al
  649ccb:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ccf:	0f b7 80 b8 01 00 00                            	movzx  eax,WORD PTR [rax+0x1b8]
  649cd6:	66 89 85 f5 fe ff ff                            	mov    WORD PTR [rbp-0x10b],ax
  649cdd:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649ce1:	48 8b 80 d8 00 00 00                            	mov    rax,QWORD PTR [rax+0xd8]
  649ce8:	48 85 c0                                        	test   rax,rax
  649ceb:	74 21                                           	je     649d0e <_ZN11KResListSvrD1Ev@@Base+0x1fb5e>
  649ced:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649cf1:	48 8b 80 d8 00 00 00                            	mov    rax,QWORD PTR [rax+0xd8]
  649cf8:	48 89 c7                                        	mov    rdi,rax
  649cfb:	e8 6c 35 31 00                                  	call   95d26c <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x2ef81>
  649d00:	48 89 c7                                        	mov    rdi,rax
  649d03:	e8 e1 c9 90 00                                  	call   f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>
  649d08:	89 85 f7 fe ff ff                               	mov    DWORD PTR [rbp-0x109],eax
  649d0e:	48 8b 55 b0                                     	mov    rdx,QWORD PTR [rbp-0x50]
  649d12:	48 8b 85 28 fe ff ff                            	mov    rax,QWORD PTR [rbp-0x1d8]
  649d19:	48 89 d6                                        	mov    rsi,rdx
  649d1c:	48 89 c7                                        	mov    rdi,rax
  649d1f:	e8 00 49 00 00                                  	call   64e624 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0x3b04>
  649d24:	66 89 85 6a fe ff ff                            	mov    WORD PTR [rbp-0x196],ax
  649d2b:	48 83 7d b8 00                                  	cmp    QWORD PTR [rbp-0x48],0x0
  649d30:	0f 84 d9 02 00 00                               	je     64a00f <_ZN11KResListSvrD1Ev@@Base+0x1fe5f>
  649d36:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649d3a:	48 05 c0 00 00 00                               	add    rax,0xc0
  649d40:	48 89 c7                                        	mov    rdi,rax
  649d43:	e8 a2 8c ea ff                                  	call   4f29ea <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9b68>
  649d48:	48 89 45 d8                                     	mov    QWORD PTR [rbp-0x28],rax
  649d4c:	48 83 7d d8 00                                  	cmp    QWORD PTR [rbp-0x28],0x0
  649d51:	74 26                                           	je     649d79 <_ZN11KResListSvrD1Ev@@Base+0x1fbc9>
  649d53:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  649d57:	0f b6 40 06                                     	movzx  eax,BYTE PTR [rax+0x6]
  649d5b:	0f b6 c0                                        	movzx  eax,al
  649d5e:	89 c2                                           	mov    edx,eax
  649d60:	c1 e2 10                                        	shl    edx,0x10
  649d63:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  649d67:	0f b7 40 08                                     	movzx  eax,WORD PTR [rax+0x8]
  649d6b:	0f b7 c0                                        	movzx  eax,ax
  649d6e:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  649d71:	89 85 a6 fe ff ff                               	mov    DWORD PTR [rbp-0x15a],eax
  649d77:	eb 2a                                           	jmp    649da3 <_ZN11KResListSvrD1Ev@@Base+0x1fbf3>
  649d79:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649d7d:	0f b6 80 29 01 00 00                            	movzx  eax,BYTE PTR [rax+0x129]
  649d84:	0f b6 c0                                        	movzx  eax,al
  649d87:	89 c2                                           	mov    edx,eax
  649d89:	c1 e2 10                                        	shl    edx,0x10
  649d8c:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649d90:	0f b7 80 2a 01 00 00                            	movzx  eax,WORD PTR [rax+0x12a]
  649d97:	0f b7 c0                                        	movzx  eax,ax
  649d9a:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  649d9d:	89 85 a6 fe ff ff                               	mov    DWORD PTR [rbp-0x15a],eax
  649da3:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  649daa:	48 8d 88 cb 00 00 00                            	lea    rcx,[rax+0xcb]
  649db1:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  649db5:	ba 20 00 00 00                                  	mov    edx,0x20
  649dba:	48 89 ce                                        	mov    rsi,rcx
  649dbd:	48 89 c7                                        	mov    rdi,rax
  649dc0:	e8 75 3e f8 ff                                  	call   5cdc3a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9c36c>
  649dc5:	48 8d 45 80                                     	lea    rax,[rbp-0x80]
  649dc9:	48 8d 95 30 fe ff ff                            	lea    rdx,[rbp-0x1d0]
  649dd0:	48 8d 8a eb 00 00 00                            	lea    rcx,[rdx+0xeb]
  649dd7:	ba 20 00 00 00                                  	mov    edx,0x20
  649ddc:	48 89 c6                                        	mov    rsi,rax
  649ddf:	48 89 cf                                        	mov    rdi,rcx
  649de2:	e8 21 12 e0 ff                                  	call   44b008 <strncpy@plt>
  649de7:	c6 85 3a ff ff ff 00                            	mov    BYTE PTR [rbp-0xc6],0x0
  649dee:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649df2:	48 05 a0 01 00 00                               	add    rax,0x1a0
  649df8:	48 89 c7                                        	mov    rdi,rax
  649dfb:	e8 1e 2b ee ff                                  	call   52c91e <_ZN15KPlayerEventManD1Ev@@Base+0x1c8c8>
  649e00:	48 8d 95 30 fe ff ff                            	lea    rdx,[rbp-0x1d0]
  649e07:	48 8d 4a 7e                                     	lea    rcx,[rdx+0x7e]
  649e0b:	ba 20 00 00 00                                  	mov    edx,0x20
  649e10:	48 89 c6                                        	mov    rsi,rax
  649e13:	48 89 cf                                        	mov    rdi,rcx
  649e16:	e8 ed 11 e0 ff                                  	call   44b008 <strncpy@plt>
  649e1b:	c6 85 cd fe ff ff 00                            	mov    BYTE PTR [rbp-0x133],0x0
  649e22:	0f b6 85 ae fe ff ff                            	movzx  eax,BYTE PTR [rbp-0x152]
  649e29:	84 c0                                           	test   al,al
  649e2b:	74 15                                           	je     649e42 <_ZN11KResListSvrD1Ev@@Base+0x1fc92>
  649e2d:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  649e34:	48 83 c0 7e                                     	add    rax,0x7e
  649e38:	48 89 c7                                        	mov    rdi,rax
  649e3b:	e8 a9 c8 90 00                                  	call   f566e9 <_ZN17KStateChessConfigD1Ev@@Base+0x2823>
  649e40:	eb 05                                           	jmp    649e47 <_ZN11KResListSvrD1Ev@@Base+0x1fc97>
  649e42:	b8 00 00 00 00                                  	mov    eax,0x0
  649e47:	89 85 aa fe ff ff                               	mov    DWORD PTR [rbp-0x156],eax
  649e4d:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649e51:	48 05 a0 01 00 00                               	add    rax,0x1a0
  649e57:	48 89 c7                                        	mov    rdi,rax
  649e5a:	e8 4d f0 00 00                                  	call   658eac <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe38c>
  649e5f:	48 85 c0                                        	test   rax,rax
  649e62:	0f 95 c0                                        	setne  al
  649e65:	84 c0                                           	test   al,al
  649e67:	74 32                                           	je     649e9b <_ZN11KResListSvrD1Ev@@Base+0x1fceb>
  649e69:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649e6d:	48 05 a0 01 00 00                               	add    rax,0x1a0
  649e73:	48 89 c7                                        	mov    rdi,rax
  649e76:	e8 31 f0 00 00                                  	call   658eac <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe38c>
  649e7b:	48 8d 95 30 fe ff ff                            	lea    rdx,[rbp-0x1d0]
  649e82:	48 8d 8a 9e 00 00 00                            	lea    rcx,[rdx+0x9e]
  649e89:	ba 20 00 00 00                                  	mov    edx,0x20
  649e8e:	48 89 c6                                        	mov    rsi,rax
  649e91:	48 89 cf                                        	mov    rdi,rcx
  649e94:	e8 6f 11 e0 ff                                  	call   44b008 <strncpy@plt>
  649e99:	eb 21                                           	jmp    649ebc <_ZN11KResListSvrD1Ev@@Base+0x1fd0c>
  649e9b:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  649ea2:	48 05 9e 00 00 00                               	add    rax,0x9e
  649ea8:	ba 20 00 00 00                                  	mov    edx,0x20
  649ead:	48 8d 35 ec d7 d5 00                            	lea    rsi,[rip+0xd5d7ec]        # 13a76a0 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x441a0>
  649eb4:	48 89 c7                                        	mov    rdi,rax
  649eb7:	e8 4c 11 e0 ff                                  	call   44b008 <strncpy@plt>
  649ebc:	c6 85 ed fe ff ff 00                            	mov    BYTE PTR [rbp-0x113],0x0
  649ec3:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649ec7:	48 05 a0 01 00 00                               	add    rax,0x1a0
  649ecd:	48 89 c7                                        	mov    rdi,rax
  649ed0:	e8 8f ef 00 00                                  	call   658e64 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe344>
  649ed5:	89 85 ee fe ff ff                               	mov    DWORD PTR [rbp-0x112],eax
  649edb:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649edf:	48 05 a0 01 00 00                               	add    rax,0x1a0
  649ee5:	48 89 c7                                        	mov    rdi,rax
  649ee8:	e8 65 ef 00 00                                  	call   658e52 <_ZN11KNetCommand27NpcSyncMinWitoutPosModifierEPcP4KNpcS2_@@Base+0xe332>
  649eed:	88 85 f2 fe ff ff                               	mov    BYTE PTR [rbp-0x10e],al
  649ef3:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  649efa:	48 83 c0 5e                                     	add    rax,0x5e
  649efe:	ba 14 00 00 00                                  	mov    edx,0x14
  649f03:	be 00 00 00 00                                  	mov    esi,0x0
  649f08:	48 89 c7                                        	mov    rdi,rax
  649f0b:	e8 58 13 e0 ff                                  	call   44b268 <memset@plt>
  649f10:	c7 45 e4 00 00 00 00                            	mov    DWORD PTR [rbp-0x1c],0x0
  649f17:	e9 c2 00 00 00                                  	jmp    649fde <_ZN11KResListSvrD1Ev@@Base+0x1fe2e>
  649f1c:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  649f1f:	48 98                                           	cdqe
  649f21:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  649f25:	48 81 c2 c8 68 00 00                            	add    rdx,0x68c8
  649f2c:	48 89 c6                                        	mov    rsi,rax
  649f2f:	48 89 d7                                        	mov    rdi,rdx
  649f32:	e8 85 30 ee ff                                  	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  649f37:	8b 10                                           	mov    edx,DWORD PTR [rax]
  649f39:	48 8b 05 88 45 84 01                            	mov    rax,QWORD PTR [rip+0x1844588]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  649f40:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  649f47:	89 d6                                           	mov    esi,edx
  649f49:	48 89 c7                                        	mov    rdi,rax
  649f4c:	e8 dd 14 e7 ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  649f51:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  649f55:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  649f5a:	74 46                                           	je     649fa2 <_ZN11KResListSvrD1Ev@@Base+0x1fdf2>
  649f5c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  649f60:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  649f66:	83 f8 0d                                        	cmp    eax,0xd
  649f69:	75 37                                           	jne    649fa2 <_ZN11KResListSvrD1Ev@@Base+0x1fdf2>
  649f6b:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  649f6f:	48 89 c7                                        	mov    rdi,rax
  649f72:	e8 53 ff e6 ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  649f77:	89 c3                                           	mov    ebx,eax
  649f79:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  649f7c:	48 98                                           	cdqe
  649f7e:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  649f82:	48 81 c2 c8 68 00 00                            	add    rdx,0x68c8
  649f89:	48 89 c6                                        	mov    rsi,rax
  649f8c:	48 89 d7                                        	mov    rdi,rdx
  649f8f:	e8 28 30 ee ff                                  	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  649f94:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  649f97:	39 c3                                           	cmp    ebx,eax
  649f99:	75 07                                           	jne    649fa2 <_ZN11KResListSvrD1Ev@@Base+0x1fdf2>
  649f9b:	b8 01 00 00 00                                  	mov    eax,0x1
  649fa0:	eb 05                                           	jmp    649fa7 <_ZN11KResListSvrD1Ev@@Base+0x1fdf7>
  649fa2:	b8 00 00 00 00                                  	mov    eax,0x0
  649fa7:	84 c0                                           	test   al,al
  649fa9:	74 2f                                           	je     649fda <_ZN11KResListSvrD1Ev@@Base+0x1fe2a>
  649fab:	8b 5d e4                                        	mov    ebx,DWORD PTR [rbp-0x1c]
  649fae:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  649fb1:	48 98                                           	cdqe
  649fb3:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  649fb7:	48 81 c2 c8 68 00 00                            	add    rdx,0x68c8
  649fbe:	48 89 c6                                        	mov    rsi,rax
  649fc1:	48 89 d7                                        	mov    rdi,rdx
  649fc4:	e8 f3 2f ee ff                                  	call   52cfbc <_ZN15KPlayerEventManD1Ev@@Base+0x1cf66>
  649fc9:	8b 40 04                                        	mov    eax,DWORD PTR [rax+0x4]
  649fcc:	48 63 d3                                        	movsxd rdx,ebx
  649fcf:	48 83 c2 14                                     	add    rdx,0x14
  649fd3:	89 84 95 3e fe ff ff                            	mov    DWORD PTR [rbp+rdx*4-0x1c2],eax
  649fda:	83 45 e4 01                                     	add    DWORD PTR [rbp-0x1c],0x1
  649fde:	83 7d e4 04                                     	cmp    DWORD PTR [rbp-0x1c],0x4
  649fe2:	7f 1e                                           	jg     64a002 <_ZN11KResListSvrD1Ev@@Base+0x1fe52>
  649fe4:	48 8b 45 b8                                     	mov    rax,QWORD PTR [rbp-0x48]
  649fe8:	48 05 c8 68 00 00                               	add    rax,0x68c8
  649fee:	48 89 c7                                        	mov    rdi,rax
  649ff1:	e8 8c 2f ee ff                                  	call   52cf82 <_ZN15KPlayerEventManD1Ev@@Base+0x1cf2c>
  649ff6:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  649ff9:	7e 07                                           	jle    64a002 <_ZN11KResListSvrD1Ev@@Base+0x1fe52>
  649ffb:	b8 01 00 00 00                                  	mov    eax,0x1
  64a000:	eb 05                                           	jmp    64a007 <_ZN11KResListSvrD1Ev@@Base+0x1fe57>
  64a002:	b8 00 00 00 00                                  	mov    eax,0x0
  64a007:	84 c0                                           	test   al,al
  64a009:	0f 85 0d ff ff ff                               	jne    649f1c <_ZN11KResListSvrD1Ev@@Base+0x1fd6c>
  64a00f:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a013:	48 8d 88 ac 00 00 00                            	lea    rcx,[rax+0xac]
  64a01a:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  64a021:	48 05 2b 01 00 00                               	add    rax,0x12b
  64a027:	ba 20 00 00 00                                  	mov    edx,0x20
  64a02c:	48 89 ce                                        	mov    rsi,rcx
  64a02f:	48 89 c7                                        	mov    rdi,rax
  64a032:	e8 d1 0f e0 ff                                  	call   44b008 <strncpy@plt>
  64a037:	c6 85 7a ff ff ff 00                            	mov    BYTE PTR [rbp-0x86],0x0
  64a03e:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a042:	48 8d 88 60 13 00 00                            	lea    rcx,[rax+0x1360]
  64a049:	48 8d 85 30 fe ff ff                            	lea    rax,[rbp-0x1d0]
  64a050:	48 05 0b 01 00 00                               	add    rax,0x10b
  64a056:	ba 20 00 00 00                                  	mov    edx,0x20
  64a05b:	48 89 ce                                        	mov    rsi,rcx
  64a05e:	48 89 c7                                        	mov    rdi,rax
  64a061:	e8 a2 0f e0 ff                                  	call   44b008 <strncpy@plt>
  64a066:	c6 85 5a ff ff ff 00                            	mov    BYTE PTR [rbp-0xa6],0x0
  64a06d:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a071:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  64a077:	83 f8 0d                                        	cmp    eax,0xd
  64a07a:	75 10                                           	jne    64a08c <_ZN11KResListSvrD1Ev@@Base+0x1fedc>
  64a07c:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a080:	8b 80 ec 00 00 00                               	mov    eax,DWORD PTR [rax+0xec]
  64a086:	89 85 a2 fe ff ff                               	mov    DWORD PTR [rbp-0x15e],eax
  64a08c:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a090:	8b 80 5c 01 00 00                               	mov    eax,DWORD PTR [rax+0x15c]
  64a096:	83 f8 07                                        	cmp    eax,0x7
  64a099:	75 20                                           	jne    64a0bb <_ZN11KResListSvrD1Ev@@Base+0x1ff0b>
  64a09b:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a09f:	8b 80 ec 00 00 00                               	mov    eax,DWORD PTR [rax+0xec]
  64a0a5:	89 85 a2 fe ff ff                               	mov    DWORD PTR [rbp-0x15e],eax
  64a0ab:	48 8b 45 b0                                     	mov    rax,QWORD PTR [rbp-0x50]
  64a0af:	8b 80 44 13 00 00                               	mov    eax,DWORD PTR [rax+0x1344]
  64a0b5:	89 85 8e fe ff ff                               	mov    DWORD PTR [rbp-0x172],eax
  64a0bb:	48 8b 05 06 44 84 01                            	mov    rax,QWORD PTR [rip+0x1844406]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a0c2:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64a0c9:	48 85 c0                                        	test   rax,rax
  64a0cc:	74 2f                                           	je     64a0fd <_ZN11KResListSvrD1Ev@@Base+0x1ff4d>
  64a0ce:	48 8b 05 f3 43 84 01                            	mov    rax,QWORD PTR [rip+0x18443f3]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  64a0d5:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  64a0dc:	48 8b 95 18 fe ff ff                            	mov    rdx,QWORD PTR [rbp-0x1e8]
  64a0e3:	8b 8a fc 02 00 00                               	mov    ecx,DWORD PTR [rdx+0x2fc]
  64a0e9:	8b 55 c4                                        	mov    edx,DWORD PTR [rbp-0x3c]
  64a0ec:	48 8d 9d 30 fe ff ff                            	lea    rbx,[rbp-0x1d0]
  64a0f3:	48 89 de                                        	mov    rsi,rbx
  64a0f6:	89 cf                                           	mov    edi,ecx
  64a0f8:	ff d0                                           	call   rax
  64a0fa:	eb 01                                           	jmp    64a0fd <_ZN11KResListSvrD1Ev@@Base+0x1ff4d>
  64a0fc:	90                                              	nop
  64a0fd:	48 81 c4 f0 01 00 00                            	add    rsp,0x1f0
  64a104:	5b                                              	pop    rbx
  64a105:	41 5c                                           	pop    r12
  64a107:	c9                                              	leave
  64a108:	c3                                              	ret
