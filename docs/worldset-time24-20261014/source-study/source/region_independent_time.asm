
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006ced99 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4a8f>:
  6ced99:	bf 00 00 00 00                                  	mov    edi,0x0
  6ced9e:	e8 35 cc d7 ff                                  	call   44b9d8 <time@plt>
  6ceda3:	48 89 45 b8                                     	mov    QWORD PTR [rbp-0x48],rax
  6ceda7:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  6cedab:	48 05 c8 00 00 00                               	add    rax,0xc8
  6cedb1:	48 89 c7                                        	mov    rdi,rax
  6cedb4:	e8 ef 35 e2 ff                                  	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  6cedb9:	48 89 45 90                                     	mov    QWORD PTR [rbp-0x70],rax
  6cedbd:	eb 46                                           	jmp    6cee05 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x4afb>
  6cedbf:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cedc3:	48 89 c7                                        	mov    rdi,rax
  6cedc6:	e8 41 35 e2 ff                                  	call   4f230c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x948a>
  6cedcb:	48 89 45 98                                     	mov    QWORD PTR [rbp-0x68],rax
  6cedcf:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  6cedd3:	8b 50 18                                        	mov    edx,DWORD PTR [rax+0x18]
  6cedd6:	48 8b 05 eb f6 7b 01                            	mov    rax,QWORD PTR [rip+0x17bf6eb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6ceddd:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  6cede4:	89 d6                                           	mov    esi,edx
  6cede6:	48 89 c7                                        	mov    rdi,rax
  6cede9:	e8 4e 61 e0 ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  6cedee:	48 8b 55 b8                                     	mov    rdx,QWORD PTR [rbp-0x48]
  6cedf2:	48 89 d6                                        	mov    rsi,rdx
  6cedf5:	48 89 c7                                        	mov    rdi,rax
  6cedf8:	e8 c5 d2 e0 ff                                  	call   4dc0c2 <_ZN12KNpcTemplateD1Ev@@Base+0x3918>
