
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>:
  7e6212:	55                   	push   rbp
  7e6213:	48 89 e5             	mov    rbp,rsp
  7e6216:	53                   	push   rbx
  7e6217:	48 81 ec 68 02 00 00 	sub    rsp,0x268
  7e621e:	48 89 bd b8 fd ff ff 	mov    QWORD PTR [rbp-0x248],rdi
  7e6225:	89 b5 b4 fd ff ff    	mov    DWORD PTR [rbp-0x24c],esi
  7e622b:	89 95 b0 fd ff ff    	mov    DWORD PTR [rbp-0x250],edx
  7e6231:	89 8d ac fd ff ff    	mov    DWORD PTR [rbp-0x254],ecx
  7e6237:	44 89 85 a8 fd ff ff 	mov    DWORD PTR [rbp-0x258],r8d
  7e623e:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  7e6245:	83 bd b4 fd ff ff 00 	cmp    DWORD PTR [rbp-0x24c],0x0
  7e624c:	78 0c                	js     7e625a <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6fcc>
  7e624e:	81 bd b4 fd ff ff ff 	cmp    DWORD PTR [rbp-0x24c],0xffff
  7e6255:	ff 00 00 
  7e6258:	7e 08                	jle    7e6262 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6fd4>
  7e625a:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  7e625d:	e9 92 02 00 00       	jmp    7e64f4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7266>
  7e6262:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e6268:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e626f:	48 63 d2             	movsxd rdx,edx
  7e6272:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  7e6275:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  7e6278:	e8 57 0a 00 00       	call   7e6cd4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7a46>
  7e627d:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e6283:	89 d6                	mov    esi,edx
  7e6285:	48 89 c7             	mov    rdi,rax
  7e6288:	e8 df 6d 00 00       	call   7ed06c <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62d2>
  7e628d:	3b 85 a8 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x258]
  7e6293:	0f 95 c0             	setne  al
  7e6296:	84 c0                	test   al,al
  7e6298:	0f 84 8b 00 00 00    	je     7e6329 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x709b>
  7e629e:	e8 31 0a 00 00       	call   7e6cd4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7a46>
  7e62a3:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e62a9:	89 d6                	mov    esi,edx
  7e62ab:	48 89 c7             	mov    rdi,rax
  7e62ae:	e8 b9 6d 00 00       	call   7ed06c <_ZN17KPlayerTaskConfigD1Ev@@Base+0x62d2>
  7e62b3:	8b bd a8 fd ff ff    	mov    edi,DWORD PTR [rbp-0x258]
  7e62b9:	8b b5 ac fd ff ff    	mov    esi,DWORD PTR [rbp-0x254]
  7e62bf:	8b 8d b0 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x250]
  7e62c5:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e62cb:	48 8d 9d c0 fd ff ff 	lea    rbx,[rbp-0x240]
  7e62d2:	89 04 24             	mov    DWORD PTR [rsp],eax
  7e62d5:	41 89 f9             	mov    r9d,edi
  7e62d8:	41 89 f0             	mov    r8d,esi
  7e62db:	48 8d 35 1e b9 c1 00 	lea    rsi,[rip+0xc1b91e]        # 1401c00 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x16780>
  7e62e2:	48 89 df             	mov    rdi,rbx
  7e62e5:	b8 00 00 00 00       	mov    eax,0x0
  7e62ea:	e8 c9 5c c6 ff       	call   44bfb8 <sprintf@plt>
  7e62ef:	48 8d 85 c0 fd ff ff 	lea    rax,[rbp-0x240]
  7e62f6:	48 89 c6             	mov    rsi,rax
  7e62f9:	bf 03 00 00 00       	mov    edi,0x3
  7e62fe:	b8 00 00 00 00       	mov    eax,0x0
  7e6303:	e8 94 9f 77 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  7e6308:	48 8d 85 c0 fd ff ff 	lea    rax,[rbp-0x240]
  7e630f:	48 89 c6             	mov    rsi,rax
  7e6312:	bf 01 00 00 00       	mov    edi,0x1
  7e6317:	b8 00 00 00 00       	mov    eax,0x0
  7e631c:	e8 17 f8 0e 00       	call   8d5b38 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2ad10>
  7e6321:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  7e6324:	e9 cb 01 00 00       	jmp    7e64f4 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7266>
  7e6329:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e632f:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e6336:	48 63 d2             	movsxd rdx,edx
  7e6339:	8b 8d b0 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x250]
  7e633f:	89 0c 90             	mov    DWORD PTR [rax+rdx*4],ecx
  7e6342:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e6349:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e6350:	48 85 c0             	test   rax,rax
  7e6353:	0f 84 b5 00 00 00    	je     7e640e <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7180>
  7e6359:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  7e6360:	e9 9a 00 00 00       	jmp    7e63ff <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7171>
  7e6365:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e636c:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e6373:	48 8d 90 a8 03 00 00 	lea    rdx,[rax+0x3a8]
  7e637a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  7e637d:	89 c6                	mov    esi,eax
  7e637f:	48 89 d7             	mov    rdi,rdx
  7e6382:	e8 f5 35 f8 ff       	call   76997c <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x39da8>
  7e6387:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  7e638a:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  7e638e:	7e 67                	jle    7e63f7 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7169>
  7e6390:	48 8b 05 31 81 6a 01 	mov    rax,QWORD PTR [rip+0x16a8131]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  7e6397:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  7e639e:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  7e63a1:	89 d6                	mov    esi,edx
  7e63a3:	48 89 c7             	mov    rdi,rax
  7e63a6:	e8 d5 da d0 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  7e63ab:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  7e63af:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  7e63b4:	74 44                	je     7e63fa <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x716c>
  7e63b6:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e63bc:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e63c3:	48 63 d2             	movsxd rdx,edx
  7e63c6:	8b 1c 90             	mov    ebx,DWORD PTR [rax+rdx*4]
  7e63c9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  7e63cd:	48 89 c7             	mov    rdi,rax
  7e63d0:	e8 97 c0 d0 ff       	call   4f246c <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x95ea>
  7e63d5:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  7e63d8:	8b 95 b4 fd ff ff    	mov    edx,DWORD PTR [rbp-0x24c]
  7e63de:	41 89 c8             	mov    r8d,ecx
  7e63e1:	89 d9                	mov    ecx,ebx
  7e63e3:	be 01 00 02 00       	mov    esi,0x20001
  7e63e8:	48 89 c7             	mov    rdi,rax
  7e63eb:	b8 00 00 00 00       	mov    eax,0x0
  7e63f0:	e8 75 f8 59 00       	call   d85c6a <_ZN4KMisD1Ev@@Base+0xd498>
  7e63f5:	eb 04                	jmp    7e63fb <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x716d>
  7e63f7:	90                   	nop
  7e63f8:	eb 01                	jmp    7e63fb <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x716d>
  7e63fa:	90                   	nop
  7e63fb:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  7e63ff:	83 7d e0 23          	cmp    DWORD PTR [rbp-0x20],0x23
  7e6403:	0f 9e c0             	setle  al
  7e6406:	84 c0                	test   al,al
  7e6408:	0f 85 57 ff ff ff    	jne    7e6365 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x70d7>
  7e640e:	83 bd ac fd ff ff 00 	cmp    DWORD PTR [rbp-0x254],0x0
  7e6415:	74 57                	je     7e646e <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x71e0>
  7e6417:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  7e641a:	3b 85 b0 fd ff ff    	cmp    eax,DWORD PTR [rbp-0x250]
  7e6420:	74 4c                	je     7e646e <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x71e0>
  7e6422:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e6429:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e6430:	48 89 c3             	mov    rbx,rax
  7e6433:	e8 22 72 58 00       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  7e6438:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  7e643b:	8b 8d b4 fd ff ff    	mov    ecx,DWORD PTR [rbp-0x24c]
  7e6441:	8b 95 b0 fd ff ff    	mov    edx,DWORD PTR [rbp-0x250]
  7e6447:	89 14 24             	mov    DWORD PTR [rsp],edx
  7e644a:	41 89 f1             	mov    r9d,esi
  7e644d:	41 89 c8             	mov    r8d,ecx
  7e6450:	48 8d 0d 11 b8 c1 00 	lea    rcx,[rip+0xc1b811]        # 1401c68 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x167e8>
  7e6457:	48 8d 15 28 b8 c1 00 	lea    rdx,[rip+0xc1b828]        # 1401c86 <_ZN9KItemList21m_ItemPart2ForbidSoltE@@Base+0x16806>
  7e645e:	48 89 de             	mov    rsi,rbx
  7e6461:	48 89 c7             	mov    rdi,rax
  7e6464:	b8 00 00 00 00       	mov    eax,0x0
  7e6469:	e8 06 73 58 00       	call   d6d774 <_ZN12KEventCenterD1Ev@@Base+0x20c>
  7e646e:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e6475:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e647c:	48 85 c0             	test   rax,rax
  7e647f:	74 69                	je     7e64ea <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x725c>
  7e6481:	48 8b 85 b8 fd ff ff 	mov    rax,QWORD PTR [rbp-0x248]
  7e6488:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e648f:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  7e6495:	85 c0                	test   eax,eax
  7e6497:	78 51                	js     7e64ea <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x725c>
  7e6499:	83 bd ac fd ff ff 00 	cmp    DWORD PTR [rbp-0x254],0x0
  7e64a0:	74 48                	je     7e64ea <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x725c>
  7e64a2:	c6 45 c0 50          	mov    BYTE PTR [rbp-0x40],0x50
  7e64a6:	8b 85 b4 fd ff ff    	mov    eax,DWORD PTR [rbp-0x24c]
  7e64ac:	89 45 c1             	mov    DWORD PTR [rbp-0x3f],eax
  7e64af:	8b 85 b0 fd ff ff    	mov    eax,DWORD PTR [rbp-0x250]
  7e64b5:	89 45 c5             	mov    DWORD PTR [rbp-0x3b],eax
  7e64b8:	48 8b 05 09 80 6a 01 	mov    rax,QWORD PTR [rip+0x16a8009]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  7e64bf:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  7e64c6:	48 8b 95 b8 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x248]
  7e64cd:	48 8b 92 08 08 04 00 	mov    rdx,QWORD PTR [rdx+0x40808]
  7e64d4:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  7e64da:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  7e64de:	ba 09 00 00 00       	mov    edx,0x9
  7e64e3:	48 89 de             	mov    rsi,rbx
  7e64e6:	89 cf                	mov    edi,ecx
  7e64e8:	ff d0                	call   rax
  7e64ea:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  7e64f1:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  7e64f4:	48 81 c4 68 02 00 00 	add    rsp,0x268
  7e64fb:	5b                   	pop    rbx
  7e64fc:	c9                   	leave
  7e64fd:	c3                   	ret
