
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9762 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf458>:
  6d9762:	55                                              	push   rbp
  6d9763:	48 89 e5                                        	mov    rbp,rsp
  6d9766:	48 83 ec 30                                     	sub    rsp,0x30
  6d976a:	48 89 7d d8                                     	mov    QWORD PTR [rbp-0x28],rdi
  6d976e:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9772:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  6d9775:	83 f8 ff                                        	cmp    eax,0xffffffff
  6d9778:	75 0a                                           	jne    6d9784 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf47a>
  6d977a:	b8 01 00 00 00                                  	mov    eax,0x1
  6d977f:	e9 de 01 00 00                                  	jmp    6d9962 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf658>
  6d9784:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9788:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  6d978b:	83 f8 ff                                        	cmp    eax,0xffffffff
  6d978e:	75 0a                                           	jne    6d979a <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf490>
  6d9790:	b8 01 00 00 00                                  	mov    eax,0x1
  6d9795:	e9 c8 01 00 00                                  	jmp    6d9962 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf658>
  6d979a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d979e:	48 89 c7                                        	mov    rdi,rax
  6d97a1:	e8 5c f7 ff ff                                  	call   6d8f02 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xebf8>
  6d97a6:	c7 45 f8 00 00 00 00                            	mov    DWORD PTR [rbp-0x8],0x0
  6d97ad:	eb 6c                                           	jmp    6d981b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf511>
  6d97af:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d97b3:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6d97b7:	8b 45 f8                                        	mov    eax,DWORD PTR [rbp-0x8]
  6d97ba:	48 98                                           	cdqe
  6d97bc:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6d97c3:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6d97c7:	48 89 c7                                        	mov    rdi,rax
  6d97ca:	e8 1d 22 fc ff                                  	call   69b9ec <_ZN10KMissleSetD1Ev@@Base+0x66fa>
  6d97cf:	85 c0                                           	test   eax,eax
  6d97d1:	0f 95 c0                                        	setne  al
  6d97d4:	84 c0                                           	test   al,al
  6d97d6:	74 3f                                           	je     6d9817 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf50d>
  6d97d8:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d97dc:	8b 40 08                                        	mov    eax,DWORD PTR [rax+0x8]
  6d97df:	48 8b 55 d8                                     	mov    rdx,QWORD PTR [rbp-0x28]
  6d97e3:	48 8b 4a 18                                     	mov    rcx,QWORD PTR [rdx+0x18]
  6d97e7:	8b 55 f8                                        	mov    edx,DWORD PTR [rbp-0x8]
  6d97ea:	48 63 d2                                        	movsxd rdx,edx
  6d97ed:	48 69 d2 88 1f 00 00                            	imul   rdx,rdx,0x1f88
  6d97f4:	48 8d 14 11                                     	lea    rdx,[rcx+rdx*1]
  6d97f8:	89 c6                                           	mov    esi,eax
  6d97fa:	48 89 d7                                        	mov    rdi,rdx
  6d97fd:	e8 a2 4e ff ff                                  	call   6ce6a4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x439a>
  6d9802:	48 8b 05 37 3a 7b 01                            	mov    rax,QWORD PTR [rip+0x17b3a37]        # 1e8d240 <nActiveRegionCount@@Base-0x924060>
  6d9809:	8b 00                                           	mov    eax,DWORD PTR [rax]
  6d980b:	8d 50 01                                        	lea    edx,[rax+0x1]
  6d980e:	48 8b 05 2b 3a 7b 01                            	mov    rax,QWORD PTR [rip+0x17b3a2b]        # 1e8d240 <nActiveRegionCount@@Base-0x924060>
  6d9815:	89 10                                           	mov    DWORD PTR [rax],edx
  6d9817:	83 45 f8 01                                     	add    DWORD PTR [rbp-0x8],0x1
  6d981b:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d981f:	8b 40 28                                        	mov    eax,DWORD PTR [rax+0x28]
  6d9822:	3b 45 f8                                        	cmp    eax,DWORD PTR [rbp-0x8]
  6d9825:	0f 9f c0                                        	setg   al
  6d9828:	84 c0                                           	test   al,al
  6d982a:	75 83                                           	jne    6d97af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf4a5>
  6d982c:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9830:	48 83 c0 68                                     	add    rax,0x68
  6d9834:	48 89 c7                                        	mov    rdi,rax
  6d9837:	e8 6c 8b e1 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6d983c:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  6d9840:	eb 37                                           	jmp    6d9879 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf56f>
  6d9842:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  6d9846:	8b 50 18                                        	mov    edx,DWORD PTR [rax+0x18]
  6d9849:	48 8b 05 78 4c 7b 01                            	mov    rax,QWORD PTR [rip+0x17b4c78]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d9850:	48 8b 80 e8 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e8]
  6d9857:	89 d6                                           	mov    esi,edx
  6d9859:	48 89 c7                                        	mov    rdi,rax
  6d985c:	e8 cd 1b de ff                                  	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6d9861:	48 89 c7                                        	mov    rdi,rax
  6d9864:	e8 2b 08 ed ff                                  	call   5aa094 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x787c6>
  6d9869:	48 8b 45 f0                                     	mov    rax,QWORD PTR [rbp-0x10]
  6d986d:	48 89 c7                                        	mov    rdi,rax
  6d9870:	e8 97 8a e1 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6d9875:	48 89 45 f0                                     	mov    QWORD PTR [rbp-0x10],rax
  6d9879:	48 83 7d f0 00                                  	cmp    QWORD PTR [rbp-0x10],0x0
  6d987e:	0f 95 c0                                        	setne  al
  6d9881:	84 c0                                           	test   al,al
  6d9883:	75 bd                                           	jne    6d9842 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf538>
  6d9885:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9889:	48 8b 80 c8 0a 00 00                            	mov    rax,QWORD PTR [rax+0xac8]
  6d9890:	48 85 c0                                        	test   rax,rax
  6d9893:	74 52                                           	je     6d98e7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf5dd>
  6d9895:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9899:	48 8b 80 c8 0a 00 00                            	mov    rax,QWORD PTR [rax+0xac8]
  6d98a0:	48 89 c7                                        	mov    rdi,rax
  6d98a3:	e8 68 05 1f 00                                  	call   8c9e10 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1efe8>
  6d98a8:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  6d98ab:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98af:	8b 40 34                                        	mov    eax,DWORD PTR [rax+0x34]
  6d98b2:	3b 45 fc                                        	cmp    eax,DWORD PTR [rbp-0x4]
  6d98b5:	74 30                                           	je     6d98e7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf5dd>
  6d98b7:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98bb:	8b 55 fc                                        	mov    edx,DWORD PTR [rbp-0x4]
  6d98be:	89 50 34                                        	mov    DWORD PTR [rax+0x34],edx
  6d98c1:	c6 45 e0 68                                     	mov    BYTE PTR [rbp-0x20],0x68
  6d98c5:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98c9:	8b 40 34                                        	mov    eax,DWORD PTR [rax+0x34]
  6d98cc:	88 45 e1                                        	mov    BYTE PTR [rbp-0x1f],al
  6d98cf:	48 8d 4d e0                                     	lea    rcx,[rbp-0x20]
  6d98d3:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98d7:	ba 02 00 00 00                                  	mov    edx,0x2
  6d98dc:	48 89 ce                                        	mov    rsi,rcx
  6d98df:	48 89 c7                                        	mov    rdi,rax
  6d98e2:	e8 a7 45 00 00                                  	call   6dde8e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13b84>
  6d98e7:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98eb:	48 05 c0 00 00 00                               	add    rax,0xc0
  6d98f1:	48 89 c7                                        	mov    rdi,rax
  6d98f4:	e8 3d b1 00 00                                  	call   6e4a36 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1a72c>
  6d98f9:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d98fd:	8b 80 bc 0a 00 00                               	mov    eax,DWORD PTR [rax+0xabc]
  6d9903:	85 c0                                           	test   eax,eax
  6d9905:	7e 56                                           	jle    6d995d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf653>
  6d9907:	48 8b 05 ba 4b 7b 01                            	mov    rax,QWORD PTR [rip+0x17b4bba]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d990e:	8b 50 24                                        	mov    edx,DWORD PTR [rax+0x24]
  6d9911:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9915:	8b 80 bc 0a 00 00                               	mov    eax,DWORD PTR [rax+0xabc]
  6d991b:	29 c2                                           	sub    edx,eax
  6d991d:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d9921:	8b 80 c0 0a 00 00                               	mov    eax,DWORD PTR [rax+0xac0]
  6d9927:	39 c2                                           	cmp    edx,eax
  6d9929:	7e 32                                           	jle    6d995d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf653>
  6d992b:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d992f:	48 89 c7                                        	mov    rdi,rax
  6d9932:	e8 cf f7 ff ff                                  	call   6d9106 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xedfc>
  6d9937:	85 c0                                           	test   eax,eax
  6d9939:	0f 9f c0                                        	setg   al
  6d993c:	84 c0                                           	test   al,al
  6d993e:	74 16                                           	je     6d9956 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf64c>
  6d9940:	48 8b 05 81 4b 7b 01                            	mov    rax,QWORD PTR [rip+0x17b4b81]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6d9947:	8b 50 24                                        	mov    edx,DWORD PTR [rax+0x24]
  6d994a:	48 8b 45 d8                                     	mov    rax,QWORD PTR [rbp-0x28]
  6d994e:	89 90 bc 0a 00 00                               	mov    DWORD PTR [rax+0xabc],edx
  6d9954:	eb 07                                           	jmp    6d995d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf653>
  6d9956:	b8 00 00 00 00                                  	mov    eax,0x0
  6d995b:	eb 05                                           	jmp    6d9962 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf658>
  6d995d:	b8 01 00 00 00                                  	mov    eax,0x1
  6d9962:	c9                                              	leave
  6d9963:	c3                                              	ret
