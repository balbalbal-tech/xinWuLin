# Original ELF disassembly. Nearest-symbol offset labels are NOT recovered function names.


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ce4aa <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41a0>:
  6ce4aa:	55                   	push   rbp
  6ce4ab:	48 89 e5             	mov    rbp,rsp
  6ce4ae:	53                   	push   rbx
  6ce4af:	48 81 ec 18 01 00 00 	sub    rsp,0x118
  6ce4b6:	48 89 bd f8 fe ff ff 	mov    QWORD PTR [rbp-0x108],rdi
  6ce4bd:	89 b5 f4 fe ff ff    	mov    DWORD PTR [rbp-0x10c],esi
  6ce4c3:	48 89 95 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdx
  6ce4ca:	89 8d e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],ecx
  6ce4d0:	48 83 bd e8 fe ff ff 	cmp    QWORD PTR [rbp-0x118],0x0
  6ce4d7:	00 
  6ce4d8:	74 09                	je     6ce4e3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41d9>
  6ce4da:	83 bd e4 fe ff ff 0b 	cmp    DWORD PTR [rbp-0x11c],0xb
  6ce4e1:	77 0a                	ja     6ce4ed <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x41e3>
  6ce4e3:	b8 00 00 00 00       	mov    eax,0x0
  6ce4e8:	e9 79 01 00 00       	jmp    6ce666 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x435c>
  6ce4ed:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce4f4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4f7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce4fa:	48 8d 5d d0          	lea    rbx,[rbp-0x30]
  6ce4fe:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce505:	ba 0c 00 00 00       	mov    edx,0xc
  6ce50a:	48 89 de             	mov    rsi,rbx
  6ce50d:	48 89 cf             	mov    rdi,rcx
  6ce510:	ff d0                	call   rax
  6ce512:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6ce519:	e9 32 01 00 00       	jmp    6ce650 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4346>
  6ce51e:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce525:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce528:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce52b:	48 8d 9d 00 ff ff ff 	lea    rbx,[rbp-0x100]
  6ce532:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce539:	ba 50 00 00 00       	mov    edx,0x50
  6ce53e:	48 89 de             	mov    rsi,rbx
  6ce541:	48 89 cf             	mov    rdi,rcx
  6ce544:	ff d0                	call   rax
  6ce546:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce54d:	66 83 f8 7f          	cmp    ax,0x7f
  6ce551:	77 74                	ja     6ce5c7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42bd>
  6ce553:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  6ce55a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce55d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6ce560:	0f b7 95 4e ff ff ff 	movzx  edx,WORD PTR [rbp-0xb2]
  6ce567:	0f b7 d2             	movzx  edx,dx
  6ce56a:	48 8d 8d 00 ff ff ff 	lea    rcx,[rbp-0x100]
  6ce571:	48 8d 59 50          	lea    rbx,[rcx+0x50]
  6ce575:	48 8b 8d e8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x118]
  6ce57c:	48 89 de             	mov    rsi,rbx
  6ce57f:	48 89 cf             	mov    rdi,rcx
  6ce582:	ff d0                	call   rax
  6ce584:	0f b7 85 4e ff ff ff 	movzx  eax,WORD PTR [rbp-0xb2]
  6ce58b:	0f b7 c0             	movzx  eax,ax
  6ce58e:	48 98                	cdqe
  6ce590:	c6 84 05 50 ff ff ff 	mov    BYTE PTR [rbp+rax*1-0xb0],0x0
  6ce597:	00 
  6ce598:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce59f:	48 83 c0 50          	add    rax,0x50
  6ce5a3:	48 89 c6             	mov    rsi,rax
  6ce5a6:	48 8b 05 f3 ec 7b 01 	mov    rax,QWORD PTR [rip+0x17becf3]        # 1e8d2a0 <g_LuaScript@@Base-0x283de0>
  6ce5ad:	48 89 c7             	mov    rdi,rax
  6ce5b0:	e8 97 7f 02 00       	call   6f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>
  6ce5b5:	85 c0                	test   eax,eax
  6ce5b7:	0f 94 c0             	sete   al
  6ce5ba:	84 c0                	test   al,al
  6ce5bc:	74 10                	je     6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5be:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5c5:	eb 07                	jmp    6ce5ce <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x42c4>
  6ce5c7:	c6 85 50 ff ff ff 00 	mov    BYTE PTR [rbp-0xb0],0x0
  6ce5ce:	48 8d 85 00 ff ff ff 	lea    rax,[rbp-0x100]
  6ce5d5:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce5dc:	48 8d 5a 20          	lea    rbx,[rdx+0x20]
  6ce5e0:	41 b8 20 00 00 00    	mov    r8d,0x20
  6ce5e6:	b9 20 00 00 00       	mov    ecx,0x20
  6ce5eb:	48 89 c2             	mov    rdx,rax
  6ce5ee:	48 89 de             	mov    rsi,rbx
  6ce5f1:	48 8b 05 d0 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfed0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce5f8:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce5fc:	e8 55 fc df ff       	call   4ce256 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1dc>
  6ce601:	48 8d 95 00 ff ff ff 	lea    rdx,[rbp-0x100]
  6ce608:	8b 85 f4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x10c]
  6ce60e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6ce614:	b9 01 00 00 00       	mov    ecx,0x1
  6ce619:	89 c6                	mov    esi,eax
  6ce61b:	48 8b 05 a6 fe 7b 01 	mov    rax,QWORD PTR [rip+0x17bfea6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ce622:	48 8d 78 28          	lea    rdi,[rax+0x28]
  6ce626:	e8 33 c2 df ff       	call   4ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>
  6ce62b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  6ce62f:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  6ce634:	74 16                	je     6ce64c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4342>
  6ce636:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6ce63a:	ba 01 00 00 00       	mov    edx,0x1
  6ce63f:	be 00 00 00 80       	mov    esi,0x80000000
  6ce644:	48 89 c7             	mov    rdi,rax
  6ce647:	e8 4c ad ed ff       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  6ce64c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6ce650:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  6ce653:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6ce656:	0f 9f c0             	setg   al
  6ce659:	84 c0                	test   al,al
  6ce65b:	0f 85 bd fe ff ff    	jne    6ce51e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4214>
  6ce661:	b8 01 00 00 00       	mov    eax,0x1
  6ce666:	48 81 c4 18 01 00 00 	add    rsp,0x118
  6ce66d:	5b                   	pop    rbx
  6ce66e:	c9                   	leave
  6ce66f:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ca85e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb7e4>:
  4ca85e:	55                   	push   rbp
  4ca85f:	48 89 e5             	mov    rbp,rsp
  4ca862:	41 55                	push   r13
  4ca864:	41 54                	push   r12
  4ca866:	53                   	push   rbx
  4ca867:	48 83 ec 38          	sub    rsp,0x38
  4ca86b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4ca86f:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  4ca872:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  4ca876:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  4ca879:	44 89 45 b0          	mov    DWORD PTR [rbp-0x50],r8d
  4ca87d:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4ca884:	00 
  4ca885:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  4ca889:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4ca88d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca891:	44 8b 68 44          	mov    r13d,DWORD PTR [rax+0x44]
  4ca895:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca899:	44 8b 60 40          	mov    r12d,DWORD PTR [rax+0x40]
  4ca89d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8a1:	ba 00 00 00 00       	mov    edx,0x0
  4ca8a6:	48 89 c6             	mov    rsi,rax
  4ca8a9:	48 8b 05 38 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c2138]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca8b0:	48 89 c7             	mov    rdi,rax
  4ca8b3:	e8 b2 87 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca8b8:	89 c3                	mov    ebx,eax
  4ca8ba:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  4ca8bd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ca8c1:	41 b9 10 00 00 00    	mov    r9d,0x10
  4ca8c7:	45 89 e8             	mov    r8d,r13d
  4ca8ca:	44 89 e1             	mov    ecx,r12d
  4ca8cd:	89 de                	mov    esi,ebx
  4ca8cf:	48 89 c7             	mov    rdi,rax
  4ca8d2:	e8 6b 09 00 00       	call   4cb242 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc1c8>
  4ca8d7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4ca8db:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4ca8e0:	75 40                	jne    4ca922 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb8a8>
  4ca8e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8e6:	48 85 c0             	test   rax,rax
  4ca8e9:	74 06                	je     4ca8f1 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb877>
  4ca8eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca8ef:	eb 07                	jmp    4ca8f8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb87e>
  4ca8f1:	48 8d 05 07 71 e9 00 	lea    rax,[rip+0xe97107]        # 13619ff <IID_IUnknown@@Base+0x43ff>
  4ca8f8:	48 89 c1             	mov    rcx,rax
  4ca8fb:	48 8d 15 de 8b e9 00 	lea    rdx,[rip+0xe98bde]        # 13634e0 <IID_IUnknown@@Base+0x5ee0>
  4ca902:	48 8d 35 fb 70 e9 00 	lea    rsi,[rip+0xe970fb]        # 1361a04 <IID_IUnknown@@Base+0x4404>
  4ca909:	bf 03 00 00 01       	mov    edi,0x1000003
  4ca90e:	b8 00 00 00 00       	mov    eax,0x0
  4ca913:	e8 84 59 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4ca918:	b8 00 00 00 00       	mov    eax,0x0
  4ca91d:	e9 c8 00 00 00       	jmp    4ca9ea <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xb970>
  4ca922:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca926:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  4ca929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca92d:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  4ca933:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca937:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  4ca93a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca93e:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  4ca944:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca948:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4ca94b:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  4ca951:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca955:	48 8d 50 20          	lea    rdx,[rax+0x20]
  4ca959:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca95d:	48 05 ac 00 00 00    	add    rax,0xac
  4ca963:	48 89 d6             	mov    rsi,rdx
  4ca966:	48 89 c7             	mov    rdi,rax
  4ca969:	e8 7a 0a f8 ff       	call   44b3e8 <strcpy@plt>
  4ca96e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca972:	48 05 ac 00 00 00    	add    rax,0xac
  4ca978:	ba 00 00 00 00       	mov    edx,0x0
  4ca97d:	48 89 c6             	mov    rsi,rax
  4ca980:	48 8b 05 61 20 9c 01 	mov    rax,QWORD PTR [rip+0x19c2061]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4ca987:	48 89 c7             	mov    rdi,rax
  4ca98a:	e8 db 86 fe ff       	call   4b306a <Decrypt@@Base+0x589b>
  4ca98f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca993:	89 82 cc 00 00 00    	mov    DWORD PTR [rdx+0xcc],eax
  4ca999:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca99d:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9a3:	48 89 c7             	mov    rdi,rax
  4ca9a6:	e8 c1 5e 12 00       	call   5f086c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xbef9e>
  4ca9ab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9af:	48 8d 48 50          	lea    rcx,[rax+0x50]
  4ca9b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9b7:	48 05 58 10 00 00    	add    rax,0x1058
  4ca9bd:	ba 4f 00 00 00       	mov    edx,0x4f
  4ca9c2:	48 89 ce             	mov    rsi,rcx
  4ca9c5:	48 89 c7             	mov    rdi,rax
  4ca9c8:	e8 3b 06 f8 ff       	call   44b008 <strncpy@plt>
  4ca9cd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ca9d1:	0f b7 40 4e          	movzx  eax,WORD PTR [rax+0x4e]
  4ca9d5:	0f b7 c0             	movzx  eax,ax
  4ca9d8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4ca9dc:	48 98                	cdqe
  4ca9de:	c6 84 02 58 10 00 00 	mov    BYTE PTR [rdx+rax*1+0x1058],0x0
  4ca9e5:	00 
  4ca9e6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4ca9ea:	48 83 c4 38          	add    rsp,0x38
  4ca9ee:	5b                   	pop    rbx
  4ca9ef:	41 5c                	pop    r12
  4ca9f1:	41 5d                	pop    r13
  4ca9f3:	c9                   	leave
  4ca9f4:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004c77fd <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x8783>:
  4c77fd:	48 8d 15 9c 9c e9 00 	lea    rdx,[rip+0xe99c9c]        # 13614a0 <IID_IUnknown@@Base+0x3ea0>
  4c7804:	48 8d 35 ae 9c e9 00 	lea    rsi,[rip+0xe99cae]        # 13614b9 <IID_IUnknown@@Base+0x3eb9>
  4c780b:	48 8b 05 9e 57 9c 01 	mov    rax,QWORD PTR [rip+0x19c579e]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  4c7812:	48 89 c7             	mov    rdi,rax
  4c7815:	e8 d2 f6 12 00       	call   5f6eec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc561e>
  4c781a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4c7821:	48 89 c7             	mov    rdi,rax
  4c7824:	e8 67 66 00 00       	call   4cde90 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xee16>


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cde90 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xee16>:
  4cde90:	55                   	push   rbp
  4cde91:	48 89 e5             	mov    rbp,rsp
  4cde94:	41 54                	push   r12
  4cde96:	53                   	push   rbx
  4cde97:	48 83 ec 30          	sub    rsp,0x30
  4cde9b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4cde9f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cdea3:	c7 80 c0 39 06 00 00 	mov    DWORD PTR [rax+0x639c0],0x0
  4cdeaa:	00 00 00 
  4cdead:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdeb1:	48 89 c7             	mov    rdi,rax
  4cdeb4:	e8 45 cc fe ff       	call   4baafe <Decrypt@@Base+0xd32f>
  4cdeb9:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdebd:	48 89 c7             	mov    rdi,rax
  4cdec0:	e8 39 cc fe ff       	call   4baafe <Decrypt@@Base+0xd32f>
  4cdec5:	ba 00 00 00 00       	mov    edx,0x0
  4cdeca:	be 00 00 00 00       	mov    esi,0x0
  4cdecf:	48 8d 3d fa 3d e9 00 	lea    rdi,[rip+0xe93dfa]        # 1361cd0 <IID_IUnknown@@Base+0x46d0>
  4cded6:	e8 f9 c1 a8 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  4cdedb:	48 89 c2             	mov    rdx,rax
  4cdede:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdee2:	48 89 d6             	mov    rsi,rdx
  4cdee5:	48 89 c7             	mov    rdi,rax
  4cdee8:	e8 e1 cb fe ff       	call   4baace <Decrypt@@Base+0xd2ff>
  4cdeed:	ba 00 00 00 00       	mov    edx,0x0
  4cdef2:	be 00 00 00 00       	mov    esi,0x0
  4cdef7:	48 8d 3d fa 3d e9 00 	lea    rdi,[rip+0xe93dfa]        # 1361cf8 <IID_IUnknown@@Base+0x46f8>
  4cdefe:	e8 d1 c1 a8 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  4cdf03:	48 89 c2             	mov    rdx,rax
  4cdf06:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf0a:	48 89 d6             	mov    rsi,rdx
  4cdf0d:	48 89 c7             	mov    rdi,rax
  4cdf10:	e8 b9 cb fe ff       	call   4baace <Decrypt@@Base+0xd2ff>
  4cdf15:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdf19:	48 89 c7             	mov    rdi,rax
  4cdf1c:	e8 0d cc fe ff       	call   4bab2e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x1a>
  4cdf21:	83 f0 01             	xor    eax,0x1
  4cdf24:	84 c0                	test   al,al
  4cdf26:	75 13                	jne    4cdf3b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeec1>
  4cdf28:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf2c:	48 89 c7             	mov    rdi,rax
  4cdf2f:	e8 fa cb fe ff       	call   4bab2e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x1a>
  4cdf34:	83 f0 01             	xor    eax,0x1
  4cdf37:	84 c0                	test   al,al
  4cdf39:	74 07                	je     4cdf42 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeec8>
  4cdf3b:	b8 01 00 00 00       	mov    eax,0x1
  4cdf40:	eb 05                	jmp    4cdf47 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeecd>
  4cdf42:	b8 00 00 00 00       	mov    eax,0x0
  4cdf47:	84 c0                	test   al,al
  4cdf49:	74 0a                	je     4cdf55 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xeedb>
  4cdf4b:	bb 00 00 00 00       	mov    ebx,0x0
  4cdf50:	e9 bd 02 00 00       	jmp    4ce212 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf198>
  4cdf55:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdf59:	48 89 c7             	mov    rdi,rax
  4cdf5c:	e8 e5 cb fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4cdf61:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdf64:	48 83 c2 28          	add    rdx,0x28
  4cdf68:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdf6b:	48 89 c7             	mov    rdi,rax
  4cdf6e:	ff d2                	call   rdx
  4cdf70:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4cdf73:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf77:	48 89 c7             	mov    rdi,rax
  4cdf7a:	e8 c7 cb fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4cdf7f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdf82:	48 83 c2 28          	add    rdx,0x28
  4cdf86:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdf89:	48 89 c7             	mov    rdi,rax
  4cdf8c:	ff d2                	call   rdx
  4cdf8e:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  4cdf91:	0f 9c c0             	setl   al
  4cdf94:	84 c0                	test   al,al
  4cdf96:	74 1e                	je     4cdfb6 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xef3c>
  4cdf98:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf9c:	48 89 c7             	mov    rdi,rax
  4cdf9f:	e8 a2 cb fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4cdfa4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdfa7:	48 83 c2 28          	add    rdx,0x28
  4cdfab:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdfae:	48 89 c7             	mov    rdi,rax
  4cdfb1:	ff d2                	call   rdx
  4cdfb3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4cdfb6:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4cdfbd:	e9 19 02 00 00       	jmp    4ce1db <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf161>
  4cdfc2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdfc6:	48 89 c7             	mov    rdi,rax
  4cdfc9:	e8 78 cb fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4cdfce:	48 89 c3             	mov    rbx,rax
  4cdfd1:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4cdfd4:	48 83 c0 38          	add    rax,0x38
  4cdfd8:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4cdfdb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4cdfde:	48 98                	cdqe
  4cdfe0:	48 c1 e0 03          	shl    rax,0x3
  4cdfe4:	48 89 c2             	mov    rdx,rax
  4cdfe7:	48 c1 e2 04          	shl    rdx,0x4
  4cdfeb:	48 01 d0             	add    rax,rdx
  4cdfee:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4cdff2:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4cdff6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4cdff9:	83 c0 02             	add    eax,0x2
  4cdffc:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce002:	49 89 d0             	mov    r8,rdx
  4ce005:	48 8d 0d 13 3d e9 00 	lea    rcx,[rip+0xe93d13]        # 1361d1f <IID_IUnknown@@Base+0x471f>
  4ce00c:	ba 01 00 00 00       	mov    edx,0x1
  4ce011:	89 c6                	mov    esi,eax
  4ce013:	48 89 df             	mov    rdi,rbx
  4ce016:	41 ff d2             	call   r10
  4ce019:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce01d:	48 89 c7             	mov    rdi,rax
  4ce020:	e8 21 cb fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4ce025:	48 89 c3             	mov    rbx,rax
  4ce028:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce02b:	48 83 c0 38          	add    rax,0x38
  4ce02f:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce032:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce035:	48 98                	cdqe
  4ce037:	48 c1 e0 03          	shl    rax,0x3
  4ce03b:	48 89 c2             	mov    rdx,rax
  4ce03e:	48 c1 e2 04          	shl    rdx,0x4
  4ce042:	48 01 d0             	add    rax,rdx
  4ce045:	48 83 c0 20          	add    rax,0x20
  4ce049:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce04d:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce051:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce054:	83 c0 02             	add    eax,0x2
  4ce057:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce05d:	49 89 d0             	mov    r8,rdx
  4ce060:	48 8d 0d b8 3c e9 00 	lea    rcx,[rip+0xe93cb8]        # 1361d1f <IID_IUnknown@@Base+0x471f>
  4ce067:	ba 02 00 00 00       	mov    edx,0x2
  4ce06c:	89 c6                	mov    esi,eax
  4ce06e:	48 89 df             	mov    rdi,rbx
  4ce071:	41 ff d2             	call   r10
  4ce074:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce078:	48 89 c7             	mov    rdi,rax
  4ce07b:	e8 c6 ca fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4ce080:	48 89 c3             	mov    rbx,rax
  4ce083:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce086:	48 83 c0 38          	add    rax,0x38
  4ce08a:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce08d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce090:	48 98                	cdqe
  4ce092:	48 c1 e0 03          	shl    rax,0x3
  4ce096:	48 89 c2             	mov    rdx,rax
  4ce099:	48 c1 e2 04          	shl    rdx,0x4
  4ce09d:	48 01 d0             	add    rax,rdx
  4ce0a0:	48 83 c0 40          	add    rax,0x40
  4ce0a4:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce0a8:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce0ac:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce0af:	83 c0 02             	add    eax,0x2
  4ce0b2:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce0b8:	49 89 d0             	mov    r8,rdx
  4ce0bb:	48 8d 0d 5d 3c e9 00 	lea    rcx,[rip+0xe93c5d]        # 1361d1f <IID_IUnknown@@Base+0x471f>
  4ce0c2:	ba 01 00 00 00       	mov    edx,0x1
  4ce0c7:	89 c6                	mov    esi,eax
  4ce0c9:	48 89 df             	mov    rdi,rbx
  4ce0cc:	41 ff d2             	call   r10
  4ce0cf:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce0d3:	48 89 c7             	mov    rdi,rax
  4ce0d6:	e8 6b ca fe ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  4ce0db:	48 89 c3             	mov    rbx,rax
  4ce0de:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce0e1:	48 83 c0 38          	add    rax,0x38
  4ce0e5:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce0e8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce0eb:	48 98                	cdqe
  4ce0ed:	48 c1 e0 03          	shl    rax,0x3
  4ce0f1:	48 89 c2             	mov    rdx,rax
  4ce0f4:	48 c1 e2 04          	shl    rdx,0x4
  4ce0f8:	48 01 d0             	add    rax,rdx
  4ce0fb:	48 83 c0 60          	add    rax,0x60
  4ce0ff:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce103:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce107:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce10a:	83 c0 02             	add    eax,0x2
  4ce10d:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce113:	49 89 d0             	mov    r8,rdx
  4ce116:	48 8d 0d 02 3c e9 00 	lea    rcx,[rip+0xe93c02]        # 1361d1f <IID_IUnknown@@Base+0x471f>
  4ce11d:	ba 02 00 00 00       	mov    edx,0x2
  4ce122:	89 c6                	mov    esi,eax
  4ce124:	48 89 df             	mov    rdi,rbx
  4ce127:	41 ff d2             	call   r10
  4ce12a:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  4ce12d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce130:	48 98                	cdqe
  4ce132:	48 c1 e0 03          	shl    rax,0x3
  4ce136:	48 89 c2             	mov    rdx,rax
  4ce139:	48 c1 e2 04          	shl    rdx,0x4
  4ce13d:	48 01 d0             	add    rax,rdx
  4ce140:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce144:	48 83 c0 08          	add    rax,0x8
  4ce148:	48 89 c7             	mov    rdi,rax
  4ce14b:	e8 1f 86 a8 00       	call   f5676f <_ZN17KStateChessConfigD1Ev@@Base+0x28a9>
  4ce150:	89 c2                	mov    edx,eax
  4ce152:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4ce156:	48 63 c3             	movsxd rax,ebx
  4ce159:	48 c1 e0 03          	shl    rax,0x3
  4ce15d:	48 89 c3             	mov    rbx,rax
  4ce160:	48 c1 e3 04          	shl    rbx,0x4
  4ce164:	48 01 d8             	add    rax,rbx
  4ce167:	89 14 08             	mov    DWORD PTR [rax+rcx*1],edx
  4ce16a:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  4ce16d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce170:	48 98                	cdqe
  4ce172:	48 c1 e0 03          	shl    rax,0x3
  4ce176:	48 89 c2             	mov    rdx,rax
  4ce179:	48 c1 e2 04          	shl    rdx,0x4
  4ce17d:	48 01 d0             	add    rax,rdx
  4ce180:	48 83 c0 20          	add    rax,0x20
  4ce184:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce188:	48 83 c0 08          	add    rax,0x8
  4ce18c:	48 89 c7             	mov    rdi,rax
  4ce18f:	e8 db 85 a8 00       	call   f5676f <_ZN17KStateChessConfigD1Ev@@Base+0x28a9>
  4ce194:	89 c2                	mov    edx,eax
  4ce196:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4ce19a:	48 63 c3             	movsxd rax,ebx
  4ce19d:	48 c1 e0 03          	shl    rax,0x3
  4ce1a1:	48 89 c3             	mov    rbx,rax
  4ce1a4:	48 c1 e3 04          	shl    rbx,0x4
  4ce1a8:	48 01 d8             	add    rax,rbx
  4ce1ab:	89 54 08 04          	mov    DWORD PTR [rax+rcx*1+0x4],edx
  4ce1af:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1b3:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce1b9:	8d 50 01             	lea    edx,[rax+0x1]
  4ce1bc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1c0:	89 90 c0 39 06 00    	mov    DWORD PTR [rax+0x639c0],edx
  4ce1c6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1ca:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce1d0:	3d b8 0b 00 00       	cmp    eax,0xbb8
  4ce1d5:	7f 1a                	jg     4ce1f1 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf177>
  4ce1d7:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4ce1db:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4ce1de:	83 e8 01             	sub    eax,0x1
  4ce1e1:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4ce1e4:	0f 9f c0             	setg   al
  4ce1e7:	84 c0                	test   al,al
  4ce1e9:	0f 85 d3 fd ff ff    	jne    4cdfc2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xef48>
  4ce1ef:	eb 01                	jmp    4ce1f2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf178>
  4ce1f1:	90                   	nop
  4ce1f2:	bb 01 00 00 00       	mov    ebx,0x1
  4ce1f7:	eb 19                	jmp    4ce212 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf198>
  4ce1f9:	89 d3                	mov    ebx,edx
  4ce1fb:	49 89 c4             	mov    r12,rax
  4ce1fe:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce202:	48 89 c7             	mov    rdi,rax
  4ce205:	e8 0a c9 fe ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  4ce20a:	4c 89 e0             	mov    rax,r12
  4ce20d:	48 63 d3             	movsxd rdx,ebx
  4ce210:	eb 0e                	jmp    4ce220 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1a6>
  4ce212:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce216:	48 89 c7             	mov    rdi,rax
  4ce219:	e8 f6 c8 fe ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  4ce21e:	eb 1f                	jmp    4ce23f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1c5>
  4ce220:	89 d3                	mov    ebx,edx
  4ce222:	49 89 c4             	mov    r12,rax
  4ce225:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce229:	48 89 c7             	mov    rdi,rax
  4ce22c:	e8 e3 c8 fe ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  4ce231:	4c 89 e0             	mov    rax,r12
  4ce234:	48 63 d3             	movsxd rdx,ebx
  4ce237:	48 89 c7             	mov    rdi,rax
  4ce23a:	e8 e9 d5 f7 ff       	call   44b828 <_Unwind_Resume@plt>
  4ce23f:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce243:	48 89 c7             	mov    rdi,rax
  4ce246:	e8 c9 c8 fe ff       	call   4bab14 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base>
  4ce24b:	89 d8                	mov    eax,ebx
  4ce24d:	48 83 c4 30          	add    rsp,0x30
  4ce251:	5b                   	pop    rbx
  4ce252:	41 5c                	pop    r12
  4ce254:	c9                   	leave
  4ce255:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004ce256 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf1dc>:
  4ce256:	55                   	push   rbp
  4ce257:	48 89 e5             	mov    rbp,rsp
  4ce25a:	48 83 ec 30          	sub    rsp,0x30
  4ce25e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4ce262:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  4ce266:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  4ce26a:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  4ce26d:	44 89 45 d0          	mov    DWORD PTR [rbp-0x30],r8d
  4ce271:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4ce276:	75 0b                	jne    4ce283 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf209>
  4ce278:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4ce27d:	0f 84 99 01 00 00    	je     4ce41c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a2>
  4ce283:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  4ce287:	7f 0a                	jg     4ce293 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf219>
  4ce289:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  4ce28d:	0f 8e 8c 01 00 00    	jle    4ce41f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a5>
  4ce293:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce297:	48 89 c7             	mov    rdi,rax
  4ce29a:	e8 6c 85 a8 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  4ce29f:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  4ce2a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce2a6:	48 89 c7             	mov    rdi,rax
  4ce2a9:	e8 5d 85 a8 00       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  4ce2ae:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4ce2b1:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  4ce2b8:	e9 a7 00 00 00       	jmp    4ce364 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2ea>
  4ce2bd:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2c0:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2c4:	48 98                	cdqe
  4ce2c6:	48 c1 e0 03          	shl    rax,0x3
  4ce2ca:	48 89 c1             	mov    rcx,rax
  4ce2cd:	48 c1 e1 04          	shl    rcx,0x4
  4ce2d1:	48 01 c8             	add    rax,rcx
  4ce2d4:	8b 04 10             	mov    eax,DWORD PTR [rax+rdx*1]
  4ce2d7:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  4ce2da:	0f 85 80 00 00 00    	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce2e0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce2e3:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  4ce2e7:	48 98                	cdqe
  4ce2e9:	48 c1 e0 03          	shl    rax,0x3
  4ce2ed:	48 89 c1             	mov    rcx,rax
  4ce2f0:	48 c1 e1 04          	shl    rcx,0x4
  4ce2f4:	48 01 c8             	add    rax,rcx
  4ce2f7:	8b 44 10 04          	mov    eax,DWORD PTR [rax+rdx*1+0x4]
  4ce2fb:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  4ce2fe:	75 60                	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce300:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce303:	48 98                	cdqe
  4ce305:	48 c1 e0 03          	shl    rax,0x3
  4ce309:	48 89 c2             	mov    rdx,rax
  4ce30c:	48 c1 e2 04          	shl    rdx,0x4
  4ce310:	48 01 d0             	add    rax,rdx
  4ce313:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce317:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce31b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce31f:	48 89 d6             	mov    rsi,rdx
  4ce322:	48 89 c7             	mov    rdi,rax
  4ce325:	e8 ee d8 f7 ff       	call   44bc18 <strcmp@plt>
  4ce32a:	85 c0                	test   eax,eax
  4ce32c:	75 32                	jne    4ce360 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf2e6>
  4ce32e:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce331:	48 98                	cdqe
  4ce333:	48 c1 e0 03          	shl    rax,0x3
  4ce337:	48 89 c2             	mov    rdx,rax
  4ce33a:	48 c1 e2 04          	shl    rdx,0x4
  4ce33e:	48 01 d0             	add    rax,rdx
  4ce341:	48 83 c0 20          	add    rax,0x20
  4ce345:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce349:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce34d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce351:	48 89 d6             	mov    rsi,rdx
  4ce354:	48 89 c7             	mov    rdi,rax
  4ce357:	e8 bc d8 f7 ff       	call   44bc18 <strcmp@plt>
  4ce35c:	85 c0                	test   eax,eax
  4ce35e:	74 1e                	je     4ce37e <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf304>
  4ce360:	83 45 f4 01          	add    DWORD PTR [rbp-0xc],0x1
  4ce364:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce368:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce36e:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce371:	0f 9f c0             	setg   al
  4ce374:	84 c0                	test   al,al
  4ce376:	0f 85 41 ff ff ff    	jne    4ce2bd <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf243>
  4ce37c:	eb 01                	jmp    4ce37f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf305>
  4ce37e:	90                   	nop
  4ce37f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4ce383:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce389:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  4ce38c:	0f 8e 8e 00 00 00    	jle    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce392:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce395:	48 63 d0             	movsxd rdx,eax
  4ce398:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce39b:	48 98                	cdqe
  4ce39d:	48 c1 e0 03          	shl    rax,0x3
  4ce3a1:	48 89 c1             	mov    rcx,rax
  4ce3a4:	48 c1 e1 04          	shl    rcx,0x4
  4ce3a8:	48 01 c8             	add    rax,rcx
  4ce3ab:	48 83 c0 40          	add    rax,0x40
  4ce3af:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3b3:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3b7:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4ce3bb:	48 89 ce             	mov    rsi,rcx
  4ce3be:	48 89 c7             	mov    rdi,rax
  4ce3c1:	e8 42 cc f7 ff       	call   44b008 <strncpy@plt>
  4ce3c6:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  4ce3c9:	48 98                	cdqe
  4ce3cb:	48 83 e8 01          	sub    rax,0x1
  4ce3cf:	48 03 45 e0          	add    rax,QWORD PTR [rbp-0x20]
  4ce3d3:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce3d6:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce3d9:	48 63 d0             	movsxd rdx,eax
  4ce3dc:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4ce3df:	48 98                	cdqe
  4ce3e1:	48 c1 e0 03          	shl    rax,0x3
  4ce3e5:	48 89 c1             	mov    rcx,rax
  4ce3e8:	48 c1 e1 04          	shl    rcx,0x4
  4ce3ec:	48 01 c8             	add    rax,rcx
  4ce3ef:	48 83 c0 60          	add    rax,0x60
  4ce3f3:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  4ce3f7:	48 8d 48 08          	lea    rcx,[rax+0x8]
  4ce3fb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4ce3ff:	48 89 ce             	mov    rsi,rcx
  4ce402:	48 89 c7             	mov    rdi,rax
  4ce405:	e8 fe cb f7 ff       	call   44b008 <strncpy@plt>
  4ce40a:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  4ce40d:	48 98                	cdqe
  4ce40f:	48 83 e8 01          	sub    rax,0x1
  4ce413:	48 03 45 d8          	add    rax,QWORD PTR [rbp-0x28]
  4ce417:	c6 00 00             	mov    BYTE PTR [rax],0x0
  4ce41a:	eb 04                	jmp    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce41c:	90                   	nop
  4ce41d:	eb 01                	jmp    4ce420 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xf3a6>
  4ce41f:	90                   	nop
  4ce420:	c9                   	leave
  4ce421:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b306a <Decrypt@@Base+0x589b>:
  4b306a:	55                   	push   rbp
  4b306b:	48 89 e5             	mov    rbp,rsp
  4b306e:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  4b3075:	48 89 bd d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdi
  4b307c:	48 89 b5 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rsi
  4b3083:	89 95 cc fe ff ff    	mov    DWORD PTR [rbp-0x134],edx
  4b3089:	48 83 bd d0 fe ff ff 	cmp    QWORD PTR [rbp-0x130],0x0
  4b3090:	00 
  4b3091:	0f 84 1e 01 00 00    	je     4b31b5 <Decrypt@@Base+0x59e6>
  4b3097:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  4b309e:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b30a1:	84 c0                	test   al,al
  4b30a3:	0f 84 0c 01 00 00    	je     4b31b5 <Decrypt@@Base+0x59e6>
  4b30a9:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4b30b0:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  4b30b7:	83 bd cc fe ff ff 00 	cmp    DWORD PTR [rbp-0x134],0x0
  4b30be:	74 64                	je     4b3124 <Decrypt@@Base+0x5955>
  4b30c0:	48 8b 85 d0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x130]
  4b30c7:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b30cb:	eb 42                	jmp    4b310f <Decrypt@@Base+0x5940>
  4b30cd:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  4b30d1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b30d5:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b30d8:	0f be c0             	movsx  eax,al
  4b30db:	0f af 45 fc          	imul   eax,DWORD PTR [rbp-0x4]
  4b30df:	89 c2                	mov    edx,eax
  4b30e1:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  4b30e4:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  4b30ea:	0f 93 c0             	setae  al
  4b30ed:	0f b6 c0             	movzx  eax,al
  4b30f0:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  4b30f6:	89 d1                	mov    ecx,edx
  4b30f8:	29 c1                	sub    ecx,eax
  4b30fa:	89 c8                	mov    eax,ecx
  4b30fc:	89 c2                	mov    edx,eax
  4b30fe:	c1 e2 04             	shl    edx,0x4
  4b3101:	8d 04 02             	lea    eax,[rdx+rax*1]
  4b3104:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4b3107:	f7 5d ec             	neg    DWORD PTR [rbp-0x14]
  4b310a:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  4b310f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3113:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3116:	84 c0                	test   al,al
  4b3118:	0f 95 c0             	setne  al
  4b311b:	84 c0                	test   al,al
  4b311d:	75 ae                	jne    4b30cd <Decrypt@@Base+0x58fe>
  4b311f:	e9 87 00 00 00       	jmp    4b31ab <Decrypt@@Base+0x59dc>
  4b3124:	48 8b 95 d0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x130]
  4b312b:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3132:	48 89 d6             	mov    rsi,rdx
  4b3135:	48 89 c7             	mov    rdi,rax
  4b3138:	e8 ab 82 f9 ff       	call   44b3e8 <strcpy@plt>
  4b313d:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3144:	48 89 c7             	mov    rdi,rax
  4b3147:	e8 d0 1b ab 00       	call   f64d1c <_ZN8KMemListD1Ev@@Base+0x40da>
  4b314c:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  4b3153:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4b3157:	eb 42                	jmp    4b319b <Decrypt@@Base+0x59cc>
  4b3159:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  4b315d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b3161:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b3164:	0f be c0             	movsx  eax,al
  4b3167:	0f af 45 fc          	imul   eax,DWORD PTR [rbp-0x4]
  4b316b:	89 c2                	mov    edx,eax
  4b316d:	03 55 ec             	add    edx,DWORD PTR [rbp-0x14]
  4b3170:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  4b3176:	0f 93 c0             	setae  al
  4b3179:	0f b6 c0             	movzx  eax,al
  4b317c:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  4b3182:	89 d1                	mov    ecx,edx
  4b3184:	29 c1                	sub    ecx,eax
  4b3186:	89 c8                	mov    eax,ecx
  4b3188:	89 c2                	mov    edx,eax
  4b318a:	c1 e2 04             	shl    edx,0x4
  4b318d:	8d 04 02             	lea    eax,[rdx+rax*1]
  4b3190:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4b3193:	f7 5d ec             	neg    DWORD PTR [rbp-0x14]
  4b3196:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  4b319b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4b319f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4b31a2:	84 c0                	test   al,al
  4b31a4:	0f 95 c0             	setne  al
  4b31a7:	84 c0                	test   al,al
  4b31a9:	75 ae                	jne    4b3159 <Decrypt@@Base+0x598a>
  4b31ab:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4b31ae:	35 78 56 34 12       	xor    eax,0x12345678
  4b31b3:	eb 05                	jmp    4b31ba <Decrypt@@Base+0x59eb>
  4b31b5:	b8 00 00 00 00       	mov    eax,0x0
  4b31ba:	c9                   	leave
  4b31bb:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f64d1c <_ZN8KMemListD1Ev@@Base+0x40da>:
  f64d1c:	55                   	push   rbp
  f64d1d:	48 89 e5             	mov    rbp,rsp
  f64d20:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f64d24:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f64d29:	74 47                	je     f64d72 <_ZN8KMemListD1Ev@@Base+0x4130>
  f64d2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d2f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f64d33:	eb 2d                	jmp    f64d62 <_ZN8KMemListD1Ev@@Base+0x4120>
  f64d35:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d39:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d3c:	3c 40                	cmp    al,0x40
  f64d3e:	7e 1d                	jle    f64d5d <_ZN8KMemListD1Ev@@Base+0x411b>
  f64d40:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d44:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d47:	3c 5a                	cmp    al,0x5a
  f64d49:	7f 12                	jg     f64d5d <_ZN8KMemListD1Ev@@Base+0x411b>
  f64d4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d4f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d52:	83 c0 20             	add    eax,0x20
  f64d55:	89 c2                	mov    edx,eax
  f64d57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d5b:	88 10                	mov    BYTE PTR [rax],dl
  f64d5d:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f64d62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d66:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d69:	84 c0                	test   al,al
  f64d6b:	0f 95 c0             	setne  al
  f64d6e:	84 c0                	test   al,al
  f64d70:	75 c3                	jne    f64d35 <_ZN8KMemListD1Ev@@Base+0x40f3>
  f64d72:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d76:	c9                   	leave
  f64d77:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f5676f <_ZN17KStateChessConfigD1Ev@@Base+0x28a9>:
  f5676f:	55                   	push   rbp
  f56770:	48 89 e5             	mov    rbp,rsp
  f56773:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f56777:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  f5677e:	c6 45 fb 00          	mov    BYTE PTR [rbp-0x5],0x0
  f56782:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f56789:	eb 61                	jmp    f567ec <_ZN17KStateChessConfigD1Ev@@Base+0x2926>
  f5678b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5678e:	48 98                	cdqe
  f56790:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f56794:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56797:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  f5679a:	80 7d fb 40          	cmp    BYTE PTR [rbp-0x5],0x40
  f5679e:	7e 10                	jle    f567b0 <_ZN17KStateChessConfigD1Ev@@Base+0x28ea>
  f567a0:	80 7d fb 5a          	cmp    BYTE PTR [rbp-0x5],0x5a
  f567a4:	7f 0a                	jg     f567b0 <_ZN17KStateChessConfigD1Ev@@Base+0x28ea>
  f567a6:	0f b6 45 fb          	movzx  eax,BYTE PTR [rbp-0x5]
  f567aa:	83 c0 20             	add    eax,0x20
  f567ad:	88 45 fb             	mov    BYTE PTR [rbp-0x5],al
  f567b0:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f567b3:	8d 50 01             	lea    edx,[rax+0x1]
  f567b6:	0f be 45 fb          	movsx  eax,BYTE PTR [rbp-0x5]
  f567ba:	0f af c2             	imul   eax,edx
  f567bd:	89 c2                	mov    edx,eax
  f567bf:	03 55 f4             	add    edx,DWORD PTR [rbp-0xc]
  f567c2:	81 fa 0b 00 00 80    	cmp    edx,0x8000000b
  f567c8:	0f 93 c0             	setae  al
  f567cb:	0f b6 c0             	movzx  eax,al
  f567ce:	69 c0 0b 00 00 80    	imul   eax,eax,0x8000000b
  f567d4:	89 d1                	mov    ecx,edx
  f567d6:	29 c1                	sub    ecx,eax
  f567d8:	89 c8                	mov    eax,ecx
  f567da:	89 c2                	mov    edx,eax
  f567dc:	c1 e2 04             	shl    edx,0x4
  f567df:	8d 04 02             	lea    eax,[rdx+rax*1]
  f567e2:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  f567e5:	f7 5d f4             	neg    DWORD PTR [rbp-0xc]
  f567e8:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f567ec:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f567ef:	48 98                	cdqe
  f567f1:	48 03 45 e8          	add    rax,QWORD PTR [rbp-0x18]
  f567f5:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f567f8:	84 c0                	test   al,al
  f567fa:	0f 95 c0             	setne  al
  f567fd:	84 c0                	test   al,al
  f567ff:	75 8a                	jne    f5678b <_ZN17KStateChessConfigD1Ev@@Base+0x28c5>
  f56801:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  f56804:	35 78 56 34 12       	xor    eax,0x12345678
  f56809:	c9                   	leave
  f5680a:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005f6eec <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc561e>:
  5f6eec:	55                   	push   rbp
  5f6eed:	48 89 e5             	mov    rbp,rsp
  5f6ef0:	41 54                	push   r12
  5f6ef2:	53                   	push   rbx
  5f6ef3:	48 81 ec f0 05 00 00 	sub    rsp,0x5f0
  5f6efa:	48 89 bd 38 fa ff ff 	mov    QWORD PTR [rbp-0x5c8],rdi
  5f6f01:	48 89 b5 30 fa ff ff 	mov    QWORD PTR [rbp-0x5d0],rsi
  5f6f08:	48 89 95 28 fa ff ff 	mov    QWORD PTR [rbp-0x5d8],rdx
  5f6f0f:	48 8b 95 28 fa ff ff 	mov    rdx,QWORD PTR [rbp-0x5d8]
  5f6f16:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f6f1d:	48 89 d6             	mov    rsi,rdx
  5f6f20:	48 89 c7             	mov    rdi,rax
  5f6f23:	e8 8a 0e 00 00       	call   5f7db2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc64e4>
  5f6f28:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f2f:	48 89 c7             	mov    rdi,rax
  5f6f32:	e8 c7 3b ec ff       	call   4baafe <Decrypt@@Base+0xd32f>
  5f6f37:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f6f3e:	48 83 c0 60          	add    rax,0x60
  5f6f42:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6f47:	be 00 00 00 00       	mov    esi,0x0
  5f6f4c:	48 89 c7             	mov    rdi,rax
  5f6f4f:	e8 14 43 e5 ff       	call   44b268 <memset@plt>
  5f6f54:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f6f5b:	ba 00 00 00 00       	mov    edx,0x0
  5f6f60:	be 00 00 00 00       	mov    esi,0x0
  5f6f65:	48 89 c7             	mov    rdi,rax
  5f6f68:	e8 67 31 96 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  5f6f6d:	48 89 c2             	mov    rdx,rax
  5f6f70:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f77:	48 89 d6             	mov    rsi,rdx
  5f6f7a:	48 89 c7             	mov    rdi,rax
  5f6f7d:	e8 4c 3b ec ff       	call   4baace <Decrypt@@Base+0xd2ff>
  5f6f82:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f89:	48 89 c7             	mov    rdi,rax
  5f6f8c:	e8 9d 3b ec ff       	call   4bab2e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x1a>
  5f6f91:	84 c0                	test   al,al
  5f6f93:	0f 84 c7 0d 00 00    	je     5f7d60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc6492>
  5f6f99:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fa0:	48 89 c7             	mov    rdi,rax
  5f6fa3:	e8 9e 3b ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f6fa8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6fab:	48 83 c2 28          	add    rdx,0x28
  5f6faf:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  5f6fb2:	48 89 c7             	mov    rdi,rax
  5f6fb5:	ff d2                	call   rdx
  5f6fb7:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5f6fba:	c7 45 e0 02 00 00 00 	mov    DWORD PTR [rbp-0x20],0x2
  5f6fc1:	e9 89 0d 00 00       	jmp    5f7d4f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc6481>
  5f6fc6:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f6fcd:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6fd2:	be 00 00 00 00       	mov    esi,0x0
  5f6fd7:	48 89 c7             	mov    rdi,rax
  5f6fda:	e8 89 42 e5 ff       	call   44b268 <memset@plt>
  5f6fdf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fe6:	48 89 c7             	mov    rdi,rax
  5f6fe9:	e8 58 3b ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f6fee:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6ff1:	48 83 c2 38          	add    rdx,0x38
  5f6ff5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6ff8:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f6fff:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7002:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7008:	49 89 d0             	mov    r8,rdx
  5f700b:	48 8d 0d 06 2a da 00 	lea    rcx,[rip+0xda2a06]        # 1399a18 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x36518>
  5f7012:	ba 01 00 00 00       	mov    edx,0x1
  5f7017:	48 89 c7             	mov    rdi,rax
  5f701a:	ff d3                	call   rbx
  5f701c:	0f b6 85 b0 fb ff ff 	movzx  eax,BYTE PTR [rbp-0x450]
  5f7023:	84 c0                	test   al,al
  5f7025:	0f 84 1f 0d 00 00    	je     5f7d4a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc647c>
  5f702b:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7032:	48 89 c7             	mov    rdi,rax
  5f7035:	e8 9e 43 e5 ff       	call   44b3d8 <strlen@plt>
  5f703a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5f703d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5f7040:	83 f8 3f             	cmp    eax,0x3f
  5f7043:	76 42                	jbe    5f7087 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc57b9>
  5f7045:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  5f7048:	48 8d 8d b0 fb ff ff 	lea    rcx,[rbp-0x450]
  5f704f:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5f7052:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f7059:	48 c7 04 24 40 00 00 	mov    QWORD PTR [rsp],0x40
  5f7060:	00 
  5f7061:	41 89 d9             	mov    r9d,ebx
  5f7064:	49 89 c8             	mov    r8,rcx
  5f7067:	89 d1                	mov    ecx,edx
  5f7069:	48 89 c2             	mov    rdx,rax
  5f706c:	48 8d 35 ad 29 da 00 	lea    rsi,[rip+0xda29ad]        # 1399a20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x36520>
  5f7073:	bf 03 00 00 01       	mov    edi,0x1000003
  5f7078:	b8 00 00 00 00       	mov    eax,0x0
  5f707d:	e8 1a 92 96 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  5f7082:	e9 c4 0c 00 00       	jmp    5f7d4b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc647d>
  5f7087:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f708e:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7095:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  5f7099:	ba 40 00 00 00       	mov    edx,0x40
  5f709e:	48 89 c6             	mov    rsi,rax
  5f70a1:	48 89 cf             	mov    rdi,rcx
  5f70a4:	e8 5f 3f e5 ff       	call   44b008 <strncpy@plt>
  5f70a9:	c6 85 83 fa ff ff 00 	mov    BYTE PTR [rbp-0x57d],0x0
  5f70b0:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f70b7:	48 83 c0 04          	add    rax,0x4
  5f70bb:	ba 00 00 00 00       	mov    edx,0x0
  5f70c0:	48 89 c6             	mov    rsi,rax
  5f70c3:	48 8b 05 1e 59 89 01 	mov    rax,QWORD PTR [rip+0x189591e]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5f70ca:	48 89 c7             	mov    rdi,rax
  5f70cd:	e8 98 bf eb ff       	call   4b306a <Decrypt@@Base+0x589b>
  5f70d2:	89 85 dc fc ff ff    	mov    DWORD PTR [rbp-0x324],eax
  5f70d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f70db:	89 85 40 fa ff ff    	mov    DWORD PTR [rbp-0x5c0],eax
  5f70e1:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f70e8:	48 89 c7             	mov    rdi,rax
  5f70eb:	e8 56 3a ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f70f0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f70f3:	48 83 c2 50          	add    rdx,0x50
  5f70f7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f70fa:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7101:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7104:	49 89 d0             	mov    r8,rdx
  5f7107:	b9 00 00 00 00       	mov    ecx,0x0
  5f710c:	ba 02 00 00 00       	mov    edx,0x2
  5f7111:	48 89 c7             	mov    rdi,rax
  5f7114:	ff d3                	call   rbx
  5f7116:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f711c:	88 85 84 fa ff ff    	mov    BYTE PTR [rbp-0x57c],al


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005f8128 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc685a>:
  5f8128:	55                   	push   rbp
  5f8129:	48 89 e5             	mov    rbp,rsp
  5f812c:	48 83 ec 20          	sub    rsp,0x20
  5f8130:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5f8134:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5f8138:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5f813c:	ba 00 00 00 00       	mov    edx,0x0
  5f8141:	48 89 c6             	mov    rsi,rax
  5f8144:	48 8b 05 9d 48 89 01 	mov    rax,QWORD PTR [rip+0x189489d]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5f814b:	48 89 c7             	mov    rdi,rax
  5f814e:	e8 17 af eb ff       	call   4b306a <Decrypt@@Base+0x589b>
  5f8153:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5f8156:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5f8159:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5f815d:	89 d6                	mov    esi,edx
  5f815f:	48 89 c7             	mov    rdi,rax
  5f8162:	e8 03 00 00 00       	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>
  5f8167:	c9                   	leave
  5f8168:	c3                   	ret
  5f8169:	90                   	nop
  5f816a:	55                   	push   rbp
  5f816b:	48 89 e5             	mov    rbp,rsp
  5f816e:	48 83 ec 30          	sub    rsp,0x30
  5f8172:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5f8176:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5f8179:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f817d:	48 89 c7             	mov    rdi,rax
  5f8180:	e8 b1 63 00 00       	call   5fe536 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xccc68>
  5f8185:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f8189:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  5f818d:	48 89 d6             	mov    rsi,rdx
  5f8190:	48 89 c7             	mov    rdi,rax
  5f8193:	e8 a4 fc fd ff       	call   5d7e3c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa656e>
  5f8198:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5f819c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f81a0:	48 89 c7             	mov    rdi,rax
  5f81a3:	e8 ba fc fd ff       	call   5d7e62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6594>
  5f81a8:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5f81ac:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5f81b0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f81b4:	48 89 d6             	mov    rsi,rdx
  5f81b7:	48 89 c7             	mov    rdi,rax
  5f81ba:	e8 bd fc fd ff       	call   5d7e7c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa65ae>
  5f81bf:	84 c0                	test   al,al
  5f81c1:	74 12                	je     5f81d5 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc6907>
  5f81c3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5f81c7:	48 89 c7             	mov    rdi,rax
  5f81ca:	e8 7d 63 00 00       	call   5fe54c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xccc7e>
  5f81cf:	48 83 c0 04          	add    rax,0x4
  5f81d3:	eb 08                	jmp    5f81dd <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc690f>
  5f81d5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5f81d9:	48 83 c0 60          	add    rax,0x60
  5f81dd:	c9                   	leave
  5f81de:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad414 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb46>:
  5ad414:	83 7d a8 00          	cmp    DWORD PTR [rbp-0x58],0x0
  5ad418:	75 49                	jne    5ad463 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb95>
  5ad41a:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad41d:	89 c6                	mov    esi,eax
  5ad41f:	48 8b 05 8a fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb8a]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  5ad426:	48 89 c7             	mov    rdi,rax
  5ad429:	e8 38 a6 02 00       	call   5d7a66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6198>
  5ad42e:	85 c0                	test   eax,eax
  5ad430:	0f 94 c0             	sete   al
  5ad433:	84 c0                	test   al,al
  5ad435:	74 2c                	je     5ad463 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bb95>
  5ad437:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad43a:	89 c1                	mov    ecx,eax
  5ad43c:	48 8d 15 59 65 de 00 	lea    rdx,[rip+0xde6559]        # 139399c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x3049c>
  5ad443:	48 8d 35 2e a2 dd 00 	lea    rsi,[rip+0xdda22e]        # 1387678 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x24178>
  5ad44a:	bf 04 00 00 00       	mov    edi,0x4
  5ad44f:	b8 00 00 00 00       	mov    eax,0x0
  5ad454:	e8 43 2e 9b 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  5ad459:	b8 00 00 00 00       	mov    eax,0x0
  5ad45e:	e9 7f 0f 00 00       	jmp    5ae3e2 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7cb14>
  5ad463:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad467:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  5ad46a:	89 90 80 13 00 00    	mov    DWORD PTR [rax+0x1380],edx
  5ad470:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  5ad473:	89 c6                	mov    esi,eax
  5ad475:	48 8b 05 34 fb 8d 01 	mov    rax,QWORD PTR [rip+0x18dfb34]        # 1e8cfb0 <g_NpcTemplate@@Base-0x2c58d0>
  5ad47c:	48 89 c7             	mov    rdi,rax
  5ad47f:	e8 e6 ac 04 00       	call   5f816a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc689c>


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d7a66 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6198>:
  5d7a66:	55                   	push   rbp
  5d7a67:	48 89 e5             	mov    rbp,rsp
  5d7a6a:	48 83 ec 30          	sub    rsp,0x30
  5d7a6e:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d7a72:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d7a75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7a79:	48 89 c7             	mov    rdi,rax
  5d7a7c:	e8 e1 03 00 00       	call   5d7e62 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa6594>
  5d7a81:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d7a85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7a89:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  5d7a8d:	48 89 d6             	mov    rsi,rdx
  5d7a90:	48 89 c7             	mov    rdi,rax
  5d7a93:	e8 a4 03 00 00       	call   5d7e3c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa656e>
  5d7a98:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d7a9c:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  5d7aa0:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  5d7aa4:	48 89 d6             	mov    rsi,rdx
  5d7aa7:	48 89 c7             	mov    rdi,rax
  5d7aaa:	e8 cd 03 00 00       	call   5d7e7c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa65ae>
  5d7aaf:	0f b6 c0             	movzx  eax,al
  5d7ab2:	c9                   	leave
  5d7ab3:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad55f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bc91>:
  5ad55f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad563:	48 89 c7             	mov    rdi,rax
  5ad566:	e8 d9 c2 ff ff       	call   5a9844 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77f76>
  5ad56b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad56f:	8b 80 40 18 00 00    	mov    eax,DWORD PTR [rax+0x1840]
  5ad575:	85 c0                	test   eax,eax
  5ad577:	79 15                	jns    5ad58e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7bcc0>
  5ad579:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad57d:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ad581:	0f b6 d0             	movzx  edx,al
  5ad584:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad588:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cab8c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb12>:
  4cab8c:	83 7d 20 10          	cmp    DWORD PTR [rbp+0x20],0x10
  4cab90:	74 0d                	je     4cab9f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xbb25>
  4cab92:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4cab96:	8b 55 20             	mov    edx,DWORD PTR [rbp+0x20]
  4cab99:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006f654c <_ZN11KSortScriptD1Ev@@Base+0xc60>:
  6f654c:	55                   	push   rbp
  6f654d:	48 89 e5             	mov    rbp,rsp
  6f6550:	48 83 ec 10          	sub    rsp,0x10
  6f6554:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  6f6558:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  6f655c:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  6f6561:	74 0b                	je     6f656e <_ZN11KSortScriptD1Ev@@Base+0xc82>
  6f6563:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  6f6567:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  6f656a:	84 c0                	test   al,al
  6f656c:	75 07                	jne    6f6575 <_ZN11KSortScriptD1Ev@@Base+0xc89>
  6f656e:	b8 00 00 00 00       	mov    eax,0x0
  6f6573:	eb 16                	jmp    6f658b <_ZN11KSortScriptD1Ev@@Base+0xc9f>
  6f6575:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  6f6579:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6f657c:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  6f6580:	48 89 d6             	mov    rsi,rdx
  6f6583:	48 89 c7             	mov    rdi,rax
  6f6586:	e8 91 1e 87 00       	call   f6841c <_ZN8KMemListD1Ev@@Base+0x77da>
  6f658b:	c9                   	leave
  6f658c:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6841c <_ZN8KMemListD1Ev@@Base+0x77da>:
  f6841c:	55                   	push   rbp
  f6841d:	48 89 e5             	mov    rbp,rsp
  f68420:	48 83 ec 40          	sub    rsp,0x40
  f68424:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f68428:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f6842c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  f68430:	48 89 c7             	mov    rdi,rax
  f68433:	e8 d3 e3 fe ff       	call   f5680b <_ZN17KStateChessConfigD1Ev@@Base+0x2945>
  f68438:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  f6843b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f6843f:	48 83 c0 08          	add    rax,0x8
  f68443:	48 89 c7             	mov    rdi,rax
  f68446:	e8 f7 04 00 00       	call   f68942 <_ZN8KMemListD1Ev@@Base+0x7d00>
  f6844b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f6844f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f68453:	48 8d 50 08          	lea    rdx,[rax+0x8]
  f68457:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  f6845b:	48 89 c6             	mov    rsi,rax
  f6845e:	48 89 d7             	mov    rdi,rdx
  f68461:	e8 70 05 00 00       	call   f689d6 <_ZN8KMemListD1Ev@@Base+0x7d94>
  f68466:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f6846a:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  f6846e:	48 8d 45 f0          	lea    rax,[rbp-0x10]
  f68472:	48 89 d6             	mov    rsi,rdx
  f68475:	48 89 c7             	mov    rdi,rax
  f68478:	e8 df 04 00 00       	call   f6895c <_ZN8KMemListD1Ev@@Base+0x7d1a>
  f6847d:	0f b6 c0             	movzx  eax,al
  f68480:	c9                   	leave
  f68481:	c3                   	ret


/workspace/scratch/82170c2f696a/jianxia2-recovery-20261003/analysis-inputs/SO2GameSvrD.decoder-verified.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005f7cc9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc63fb>:
  5f7cc9:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7cd0:	48 8d 8d dc fc ff ff 	lea    rcx,[rbp-0x324]
  5f7cd7:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  5f7cde:	48 89 ce             	mov    rsi,rcx
  5f7ce1:	48 89 c7             	mov    rdi,rax
  5f7ce4:	e8 53 65 00 00       	call   5fe23c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xcc96e>
  5f7ce9:	48 8d 95 70 fe ff ff 	lea    rdx,[rbp-0x190]
  5f7cf0:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5f7cf7:	48 89 d6             	mov    rsi,rdx
  5f7cfa:	48 89 c7             	mov    rdi,rax
  5f7cfd:	e8 e2 65 00 00       	call   5fe2e4 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xcca16>
  5f7d02:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f7d09:	48 8d 95 00 fd ff ff 	lea    rdx,[rbp-0x300]
  5f7d10:	48 89 d6             	mov    rsi,rdx
  5f7d13:	48 89 c7             	mov    rdi,rax
  5f7d16:	e8 6f 66 00 00       	call   5fe38a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xccabc>
  5f7d1b:	48 89 c1             	mov    rcx,rax
  5f7d1e:	89 d0                	mov    eax,edx
  5f7d20:	48 89 8d 10 fa ff ff 	mov    QWORD PTR [rbp-0x5f0],rcx
  5f7d27:	89 85 18 fa ff ff    	mov    DWORD PTR [rbp-0x5e8],eax
  5f7d2d:	48 8b 85 10 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5f0]
  5f7d34:	48 89 85 f0 fc ff ff 	mov    QWORD PTR [rbp-0x310],rax
  5f7d3b:	0f b6 85 18 fa ff ff 	movzx  eax,BYTE PTR [rbp-0x5e8]
  5f7d42:	88 85 f8 fc ff ff    	mov    BYTE PTR [rbp-0x308],al
  5f7d48:	eb 01                	jmp    5f7d4b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc647d>
  5f7d4a:	90                   	nop
  5f7d4b:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  5f7d4f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f7d52:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5f7d55:	0f 9e c0             	setle  al
  5f7d58:	84 c0                	test   al,al
  5f7d5a:	0f                   	.byte 0xf
  5f7d5b:	85 66 f2             	test   DWORD PTR [rsi-0xe],esp
