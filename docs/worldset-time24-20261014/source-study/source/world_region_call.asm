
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
