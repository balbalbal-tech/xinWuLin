
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060ce14 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd880>:
  60ce14:	55                                              	push   rbp
  60ce15:	48 89 e5                                        	mov    rbp,rsp
  60ce18:	53                                              	push   rbx
  60ce19:	48 83 ec 38                                     	sub    rsp,0x38
  60ce1d:	48 89 7d c8                                     	mov    QWORD PTR [rbp-0x38],rdi
  60ce21:	48 89 75 c0                                     	mov    QWORD PTR [rbp-0x40],rsi
  60ce25:	48 83 7d c0 00                                  	cmp    QWORD PTR [rbp-0x40],0x0
  60ce2a:	0f 84 df 00 00 00                               	je     60cf0f <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd97b>
  60ce30:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  60ce34:	8b 80 fc 02 00 00                               	mov    eax,DWORD PTR [rax+0x2fc]
  60ce3a:	85 c0                                           	test   eax,eax
  60ce3c:	0f 88 d0 00 00 00                               	js     60cf12 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd97e>
  60ce42:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  60ce46:	48 05 98 0a 00 00                               	add    rax,0xa98
  60ce4c:	48 89 c7                                        	mov    rdi,rax
  60ce4f:	e8 54 55 ee ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  60ce54:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  60ce58:	e9 a0 00 00 00                                  	jmp    60cefd <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd969>
  60ce5d:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  60ce61:	8b 40 18                                        	mov    eax,DWORD PTR [rax+0x18]
  60ce64:	89 c6                                           	mov    esi,eax
  60ce66:	48 8b 05 b3 0a 88 01                            	mov    rax,QWORD PTR [rip+0x1880ab3]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  60ce6d:	48 89 c7                                        	mov    rdi,rax
  60ce70:	e8 99 a5 fc ff                                  	call   5d740e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5b40>
  60ce75:	85 c0                                           	test   eax,eax
  60ce77:	0f 95 c0                                        	setne  al
  60ce7a:	84 c0                                           	test   al,al
  60ce7c:	74 6f                                           	je     60ceed <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd959>
  60ce7e:	c6 45 d0 27                                     	mov    BYTE PTR [rbp-0x30],0x27
  60ce82:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  60ce86:	48 8b 80 90 0a 00 00                            	mov    rax,QWORD PTR [rax+0xa90]
  60ce8d:	48 89 c7                                        	mov    rdi,rax
  60ce90:	e8 35 d0 ea ff                                  	call   4b9eca <Decrypt@@Base+0xc6fb>
  60ce95:	89 45 d5                                        	mov    DWORD PTR [rbp-0x2b],eax
  60ce98:	c6 45 d9 0b                                     	mov    BYTE PTR [rbp-0x27],0xb
  60ce9c:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  60cea0:	8b 50 18                                        	mov    edx,DWORD PTR [rax+0x18]
  60cea3:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  60cea7:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  60ceaa:	c1 e0 10                                        	shl    eax,0x10
  60cead:	8d 04 02                                        	lea    eax,[rdx+rax*1]
  60ceb0:	89 45 da                                        	mov    DWORD PTR [rbp-0x26],eax
  60ceb3:	c7 45 de 01 00 00 00                            	mov    DWORD PTR [rbp-0x22],0x1
  60ceba:	c7 45 e2 00 00 00 00                            	mov    DWORD PTR [rbp-0x1e],0x0
  60cec1:	c6 45 e6 01                                     	mov    BYTE PTR [rbp-0x1a],0x1
  60cec5:	48 8b 05 fc 15 88 01                            	mov    rax,QWORD PTR [rip+0x18815fc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  60cecc:	48 8b 80 20 0b 13 00                            	mov    rax,QWORD PTR [rax+0x130b20]
  60ced3:	48 8b 55 c0                                     	mov    rdx,QWORD PTR [rbp-0x40]
  60ced7:	8b 8a fc 02 00 00                               	mov    ecx,DWORD PTR [rdx+0x2fc]
  60cedd:	48 8d 5d d0                                     	lea    rbx,[rbp-0x30]
  60cee1:	ba 17 00 00 00                                  	mov    edx,0x17
  60cee6:	48 89 de                                        	mov    rsi,rbx
  60cee9:	89 cf                                           	mov    edi,ecx
  60ceeb:	ff d0                                           	call   rax
  60ceed:	48 8b 45 e8                                     	mov    rax,QWORD PTR [rbp-0x18]
  60cef1:	48 89 c7                                        	mov    rdi,rax
  60cef4:	e8 13 54 ee ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  60cef9:	48 89 45 e8                                     	mov    QWORD PTR [rbp-0x18],rax
  60cefd:	48 83 7d e8 00                                  	cmp    QWORD PTR [rbp-0x18],0x0
  60cf02:	0f 95 c0                                        	setne  al
  60cf05:	84 c0                                           	test   al,al
  60cf07:	0f 85 50 ff ff ff                               	jne    60ce5d <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd8c9>
  60cf0d:	eb 04                                           	jmp    60cf13 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd97f>
  60cf0f:	90                                              	nop
  60cf10:	eb 01                                           	jmp    60cf13 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xd97f>
  60cf12:	90                                              	nop
  60cf13:	48 83 c4 38                                     	add    rsp,0x38
  60cf17:	5b                                              	pop    rbx
  60cf18:	c9                                              	leave
  60cf19:	c3                                              	ret
