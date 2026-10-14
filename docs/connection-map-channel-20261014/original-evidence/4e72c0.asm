
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e72c0 <_ZN12KNpcTemplateD1Ev@@Base+0xeb16>:
  4e72c0:	55                   	push   rbp
  4e72c1:	48 89 e5             	mov    rbp,rsp
  4e72c4:	41 54                	push   r12
  4e72c6:	53                   	push   rbx
  4e72c7:	48 83 ec 30          	sub    rsp,0x30
  4e72cb:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4e72cf:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e72d3:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e72d9:	48 89 c7             	mov    rdi,rax
  4e72dc:	e8 c7 b0 00 00       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  4e72e1:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4e72e5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e72e9:	be 10 00 00 00       	mov    esi,0x10
  4e72ee:	48 89 c7             	mov    rdi,rax
  4e72f1:	e8 c2 d6 fe ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4e72f6:	85 c0                	test   eax,eax
  4e72f8:	75 15                	jne    4e730f <_ZN12KNpcTemplateD1Ev@@Base+0xeb65>
  4e72fa:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e72fe:	be 40 00 00 00       	mov    esi,0x40
  4e7303:	48 89 c7             	mov    rdi,rax
  4e7306:	e8 ad d6 fe ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4e730b:	85 c0                	test   eax,eax
  4e730d:	74 07                	je     4e7316 <_ZN12KNpcTemplateD1Ev@@Base+0xeb6c>
  4e730f:	b8 01 00 00 00       	mov    eax,0x1
  4e7314:	eb 05                	jmp    4e731b <_ZN12KNpcTemplateD1Ev@@Base+0xeb71>
  4e7316:	b8 00 00 00 00       	mov    eax,0x0
  4e731b:	84 c0                	test   al,al
  4e731d:	0f 84 1c 03 00 00    	je     4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e7323:	48 8b 05 9e 71 9a 01 	mov    rax,QWORD PTR [rip+0x19a719e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e732a:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  4e732d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7331:	8b 80 c8 5f 00 00    	mov    eax,DWORD PTR [rax+0x5fc8]
  4e7337:	89 d1                	mov    ecx,edx
  4e7339:	29 c1                	sub    ecx,eax
  4e733b:	89 c8                	mov    eax,ecx
  4e733d:	83 f8 1d             	cmp    eax,0x1d
  4e7340:	0f 8e 0b 03 00 00    	jle    4e7651 <_ZN12KNpcTemplateD1Ev@@Base+0xeea7>
  4e7346:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4e734b:	0f 84 ee 02 00 00    	je     4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e7351:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e7355:	44 8b 60 24          	mov    r12d,DWORD PTR [rax+0x24]
  4e7359:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e735d:	be 40 00 00 00       	mov    esi,0x40
  4e7362:	48 89 c7             	mov    rdi,rax
  4e7365:	e8 4e d6 fe ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4e736a:	85 c0                	test   eax,eax
  4e736c:	74 09                	je     4e7377 <_ZN12KNpcTemplateD1Ev@@Base+0xebcd>
  4e736e:	48 8d 1d a7 c9 e7 00 	lea    rbx,[rip+0xe7c9a7]        # 1363d1c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x81c>
  4e7375:	eb 07                	jmp    4e737e <_ZN12KNpcTemplateD1Ev@@Base+0xebd4>
  4e7377:	48 8d 1d a2 c9 e7 00 	lea    rbx,[rip+0xe7c9a2]        # 1363d20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x820>
  4e737e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7382:	be 10 00 00 00       	mov    esi,0x10
  4e7387:	48 89 c7             	mov    rdi,rax
  4e738a:	e8 29 d6 fe ff       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4e738f:	85 c0                	test   eax,eax
  4e7391:	74 09                	je     4e739c <_ZN12KNpcTemplateD1Ev@@Base+0xebf2>
  4e7393:	48 8d 05 82 c9 e7 00 	lea    rax,[rip+0xe7c982]        # 1363d1c <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x81c>
  4e739a:	eb 07                	jmp    4e73a3 <_ZN12KNpcTemplateD1Ev@@Base+0xebf9>
  4e739c:	48 8d 05 7d c9 e7 00 	lea    rax,[rip+0xe7c97d]        # 1363d20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x820>
  4e73a3:	45 89 e0             	mov    r8d,r12d
  4e73a6:	48 89 d9             	mov    rcx,rbx
  4e73a9:	48 89 c2             	mov    rdx,rax
  4e73ac:	48 8d 35 75 c9 e7 00 	lea    rsi,[rip+0xe7c975]        # 1363d28 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x828>
  4e73b3:	bf 04 00 00 00       	mov    edi,0x4
  4e73b8:	b8 00 00 00 00       	mov    eax,0x0
  4e73bd:	e8 da 8e a7 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4e73c2:	e9 78 02 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e73c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e73cb:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  4e73ce:	83 f8 01             	cmp    eax,0x1
  4e73d1:	74 79                	je     4e744c <_ZN12KNpcTemplateD1Ev@@Base+0xeca2>
  4e73d3:	83 f8 01             	cmp    eax,0x1
  4e73d6:	7f 0d                	jg     4e73e5 <_ZN12KNpcTemplateD1Ev@@Base+0xec3b>
  4e73d8:	85 c0                	test   eax,eax
  4e73da:	0f 84 3e 01 00 00    	je     4e751e <_ZN12KNpcTemplateD1Ev@@Base+0xed74>
  4e73e0:	e9 5a 02 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e73e5:	83 f8 02             	cmp    eax,0x2
  4e73e8:	74 0e                	je     4e73f8 <_ZN12KNpcTemplateD1Ev@@Base+0xec4e>
  4e73ea:	83 f8 03             	cmp    eax,0x3
  4e73ed:	0f 84 7f 01 00 00    	je     4e7572 <_ZN12KNpcTemplateD1Ev@@Base+0xedc8>
  4e73f3:	e9 47 02 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e73f8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e73fc:	48 89 c7             	mov    rdi,rax
  4e73ff:	e8 40 af 00 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  4e7404:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7408:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4e740b:	89 c6                	mov    esi,eax
  4e740d:	48 8b 05 b4 70 9a 01 	mov    rax,QWORD PTR [rip+0x19a70b4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7414:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4e7418:	e8 4d 5d fe ff       	call   4cd16a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0f0>
  4e741d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7421:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e7427:	48 89 c7             	mov    rdi,rax
  4e742a:	e8 79 af 00 00       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  4e742f:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4e7433:	48 8b 05 8e 70 9a 01 	mov    rax,QWORD PTR [rip+0x19a708e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e743a:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  4e743d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7441:	89 90 c8 5f 00 00    	mov    DWORD PTR [rax+0x5fc8],edx
  4e7447:	e9 f3 01 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e744c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e7450:	48 89 c7             	mov    rdi,rax
  4e7453:	e8 ec ae 00 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  4e7458:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e745c:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  4e7462:	48 8b 05 5f 70 9a 01 	mov    rax,QWORD PTR [rip+0x19a705f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7469:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4e7470:	89 d6                	mov    esi,edx
  4e7472:	48 89 c7             	mov    rdi,rax
  4e7475:	e8 b4 3f fd ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4e747a:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  4e747e:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  4e7483:	74 24                	je     4e74a9 <_ZN12KNpcTemplateD1Ev@@Base+0xecff>
  4e7485:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7489:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4e748c:	89 c6                	mov    esi,eax
  4e748e:	48 8b 05 33 70 9a 01 	mov    rax,QWORD PTR [rip+0x19a7033]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7495:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4e7499:	e8 b8 5b fe ff       	call   4cd056 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xdfdc>
  4e749e:	85 c0                	test   eax,eax
  4e74a0:	74 07                	je     4e74a9 <_ZN12KNpcTemplateD1Ev@@Base+0xecff>
  4e74a2:	b8 01 00 00 00       	mov    eax,0x1
  4e74a7:	eb 05                	jmp    4e74ae <_ZN12KNpcTemplateD1Ev@@Base+0xed04>
  4e74a9:	b8 00 00 00 00       	mov    eax,0x0
  4e74ae:	84 c0                	test   al,al
  4e74b0:	74 3d                	je     4e74ef <_ZN12KNpcTemplateD1Ev@@Base+0xed45>
  4e74b2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  4e74b6:	ba 01 00 00 00       	mov    edx,0x1
  4e74bb:	be 00 02 00 00       	mov    esi,0x200
  4e74c0:	48 89 c7             	mov    rdi,rax
  4e74c3:	e8 d0 1e 0c 00       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  4e74c8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e74cc:	ba 01 00 00 00       	mov    edx,0x1
  4e74d1:	be 10 00 00 00       	mov    esi,0x10
  4e74d6:	48 89 c7             	mov    rdi,rax
  4e74d9:	e8 ca 59 ff ff       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4e74de:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e74e2:	be 01 00 00 00       	mov    esi,0x1
  4e74e7:	48 89 c7             	mov    rdi,rax
  4e74ea:	e8 49 c0 ff ff       	call   4e3538 <_ZN12KNpcTemplateD1Ev@@Base+0xad8e>
  4e74ef:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e74f3:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e74f9:	48 89 c7             	mov    rdi,rax
  4e74fc:	e8 a7 ae 00 00       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  4e7501:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4e7505:	48 8b 05 bc 6f 9a 01 	mov    rax,QWORD PTR [rip+0x19a6fbc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e750c:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  4e750f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7513:	89 90 c8 5f 00 00    	mov    DWORD PTR [rax+0x5fc8],edx
  4e7519:	e9 21 01 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e751e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e7522:	48 89 c7             	mov    rdi,rax
  4e7525:	e8 1a ae 00 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  4e752a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e752e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4e7531:	89 c6                	mov    esi,eax
  4e7533:	48 8b 05 8e 6f 9a 01 	mov    rax,QWORD PTR [rip+0x19a6f8e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e753a:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4e753e:	e8 0d 46 fe ff       	call   4cbb50 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcad6>
  4e7543:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7547:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e754d:	48 89 c7             	mov    rdi,rax
  4e7550:	e8 53 ae 00 00       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  4e7555:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4e7559:	48 8b 05 68 6f 9a 01 	mov    rax,QWORD PTR [rip+0x19a6f68]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7560:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  4e7563:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7567:	89 90 c8 5f 00 00    	mov    DWORD PTR [rax+0x5fc8],edx
  4e756d:	e9 cd 00 00 00       	jmp    4e763f <_ZN12KNpcTemplateD1Ev@@Base+0xee95>
  4e7572:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4e7576:	48 89 c7             	mov    rdi,rax
  4e7579:	e8 c6 ad 00 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  4e757e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7582:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  4e7588:	48 8b 05 39 6f 9a 01 	mov    rax,QWORD PTR [rip+0x19a6f39]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e758f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4e7596:	89 d6                	mov    esi,edx
  4e7598:	48 89 c7             	mov    rdi,rax
  4e759b:	e8 8e 3e fd ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4e75a0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4e75a4:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4e75a9:	74 24                	je     4e75cf <_ZN12KNpcTemplateD1Ev@@Base+0xee25>
  4e75ab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e75af:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  4e75b2:	89 c6                	mov    esi,eax
  4e75b4:	48 8b 05 0d 6f 9a 01 	mov    rax,QWORD PTR [rip+0x19a6f0d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e75bb:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4e75bf:	e8 1c 5b fe ff       	call   4cd0e0 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe066>
  4e75c4:	85 c0                	test   eax,eax
  4e75c6:	74 07                	je     4e75cf <_ZN12KNpcTemplateD1Ev@@Base+0xee25>
  4e75c8:	b8 01 00 00 00       	mov    eax,0x1
  4e75cd:	eb 05                	jmp    4e75d4 <_ZN12KNpcTemplateD1Ev@@Base+0xee2a>
  4e75cf:	b8 00 00 00 00       	mov    eax,0x0
  4e75d4:	84 c0                	test   al,al
  4e75d6:	74 3d                	je     4e7615 <_ZN12KNpcTemplateD1Ev@@Base+0xee6b>
  4e75d8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e75dc:	ba 01 00 00 00       	mov    edx,0x1
  4e75e1:	be 00 02 00 00       	mov    esi,0x200
  4e75e6:	48 89 c7             	mov    rdi,rax
  4e75e9:	e8 aa 1d 0c 00       	call   5a9398 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x77aca>
  4e75ee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e75f2:	ba 01 00 00 00       	mov    edx,0x1
  4e75f7:	be 10 00 00 00       	mov    esi,0x10
  4e75fc:	48 89 c7             	mov    rdi,rax
  4e75ff:	e8 a4 58 ff ff       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4e7604:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7608:	be 01 00 00 00       	mov    esi,0x1
  4e760d:	48 89 c7             	mov    rdi,rax
  4e7610:	e8 23 bf ff ff       	call   4e3538 <_ZN12KNpcTemplateD1Ev@@Base+0xad8e>
  4e7615:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7619:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e761f:	48 89 c7             	mov    rdi,rax
  4e7622:	e8 81 ad 00 00       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  4e7627:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  4e762b:	48 8b 05 96 6e 9a 01 	mov    rax,QWORD PTR [rip+0x19a6e96]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e7632:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  4e7635:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4e7639:	89 90 c8 5f 00 00    	mov    DWORD PTR [rax+0x5fc8],edx
  4e763f:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  4e7644:	0f 95 c0             	setne  al
  4e7647:	84 c0                	test   al,al
  4e7649:	0f 85 78 fd ff ff    	jne    4e73c7 <_ZN12KNpcTemplateD1Ev@@Base+0xec1d>
  4e764f:	eb 01                	jmp    4e7652 <_ZN12KNpcTemplateD1Ev@@Base+0xeea8>
  4e7651:	90                   	nop
  4e7652:	48 83 c4 30          	add    rsp,0x30
  4e7656:	5b                   	pop    rbx
  4e7657:	41 5c                	pop    r12
  4e7659:	c9                   	leave
  4e765a:	c3                   	ret
