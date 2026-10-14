
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ddb00 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x137f6>:
  6ddb00:	55                                              	push   rbp
  6ddb01:	48 89 e5                                        	mov    rbp,rsp
  6ddb04:	48 83 ec 20                                     	sub    rsp,0x20
  6ddb08:	48 89 7d e8                                     	mov    QWORD PTR [rbp-0x18],rdi
  6ddb0c:	89 75 e4                                        	mov    DWORD PTR [rbp-0x1c],esi
  6ddb0f:	89 55 e0                                        	mov    DWORD PTR [rbp-0x20],edx
  6ddb12:	83 7d e4 00                                     	cmp    DWORD PTR [rbp-0x1c],0x0
  6ddb16:	0f 88 ef 00 00 00                               	js     6ddc0b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13901>
  6ddb1c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddb20:	8b 40 28                                        	mov    eax,DWORD PTR [rax+0x28]
  6ddb23:	3b 45 e4                                        	cmp    eax,DWORD PTR [rbp-0x1c]
  6ddb26:	0f 8e e2 00 00 00                               	jle    6ddc0e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13904>
  6ddb2c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddb30:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6ddb34:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6ddb37:	48 98                                           	cdqe
  6ddb39:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6ddb40:	48 01 c2                                        	add    rdx,rax
  6ddb43:	8b 45 e0                                        	mov    eax,DWORD PTR [rbp-0x20]
  6ddb46:	89 c6                                           	mov    esi,eax
  6ddb48:	48 89 d7                                        	mov    rdi,rdx
  6ddb4b:	e8 94 33 ff ff                                  	call   6d0ee4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x6bda>
  6ddb50:	85 c0                                           	test   eax,eax
  6ddb52:	0f 95 c0                                        	setne  al
  6ddb55:	84 c0                                           	test   al,al
  6ddb57:	0f 84 b2 00 00 00                               	je     6ddc0f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13905>
  6ddb5d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddb61:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6ddb65:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6ddb68:	48 98                                           	cdqe
  6ddb6a:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6ddb71:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6ddb75:	48 89 c7                                        	mov    rdi,rax
  6ddb78:	e8 e3 92 ef ff                                  	call   5d6e60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5592>
  6ddb7d:	c7 45 f8 00 00 00 00                            	mov    DWORD PTR [rbp-0x8],0x0
  6ddb84:	eb 56                                           	jmp    6ddbdc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x138d2>
  6ddb86:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddb8a:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6ddb8e:	8b 45 e4                                        	mov    eax,DWORD PTR [rbp-0x1c]
  6ddb91:	48 98                                           	cdqe
  6ddb93:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6ddb9a:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6ddb9e:	8b 55 f8                                        	mov    edx,DWORD PTR [rbp-0x8]
  6ddba1:	48 63 d2                                        	movsxd rdx,edx
  6ddba4:	48 83 c2 48                                     	add    rdx,0x48
  6ddba8:	8b 44 90 08                                     	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6ddbac:	89 45 fc                                        	mov    DWORD PTR [rbp-0x4],eax
  6ddbaf:	83 7d fc ff                                     	cmp    DWORD PTR [rbp-0x4],0xffffffff
  6ddbb3:	74 22                                           	je     6ddbd7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x138cd>
  6ddbb5:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddbb9:	48 8b 50 18                                     	mov    rdx,QWORD PTR [rax+0x18]
  6ddbbd:	8b 45 fc                                        	mov    eax,DWORD PTR [rbp-0x4]
  6ddbc0:	48 98                                           	cdqe
  6ddbc2:	48 69 c0 88 1f 00 00                            	imul   rax,rax,0x1f88
  6ddbc9:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6ddbcd:	48 89 c7                                        	mov    rdi,rax
  6ddbd0:	e8 8b 92 ef ff                                  	call   5d6e60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5592>
  6ddbd5:	eb 01                                           	jmp    6ddbd8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x138ce>
  6ddbd7:	90                                              	nop
  6ddbd8:	83 45 f8 01                                     	add    DWORD PTR [rbp-0x8],0x1
  6ddbdc:	83 7d f8 07                                     	cmp    DWORD PTR [rbp-0x8],0x7
  6ddbe0:	0f 9e c0                                        	setle  al
  6ddbe3:	84 c0                                           	test   al,al
  6ddbe5:	75 9f                                           	jne    6ddb86 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1387c>
  6ddbe7:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddbeb:	8b 80 bc 0a 00 00                               	mov    eax,DWORD PTR [rax+0xabc]
  6ddbf1:	85 c0                                           	test   eax,eax
  6ddbf3:	7e 1a                                           	jle    6ddc0f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13905>
  6ddbf5:	48 8b 05 cc 08 7b 01                            	mov    rax,QWORD PTR [rip+0x17b08cc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ddbfc:	8b 50 24                                        	mov    edx,DWORD PTR [rax+0x24]
  6ddbff:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  6ddc03:	89 90 bc 0a 00 00                               	mov    DWORD PTR [rax+0xabc],edx
  6ddc09:	eb 04                                           	jmp    6ddc0f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13905>
  6ddc0b:	90                                              	nop
  6ddc0c:	eb 01                                           	jmp    6ddc0f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x13905>
  6ddc0e:	90                                              	nop
  6ddc0f:	c9                                              	leave
  6ddc10:	c3                                              	ret
