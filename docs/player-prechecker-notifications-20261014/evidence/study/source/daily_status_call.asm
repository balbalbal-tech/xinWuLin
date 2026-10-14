
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc46b <_ZN12KNpcTemplateD1Ev@@Base+0x3cc1>:
  4dc46b:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc46f:	be 00 80 00 00                                  	mov    esi,0x8000
  4dc474:	48 89 c7                                        	mov    rdi,rax
  4dc477:	e8 3c 85 ff ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc47c:	85 c0                                           	test   eax,eax
  4dc47e:	0f 94 c0                                        	sete   al
  4dc481:	84 c0                                           	test   al,al
  4dc483:	0f 84 f9 00 00 00                               	je     4dc582 <_ZN12KNpcTemplateD1Ev@@Base+0x3dd8>
  4dc489:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc48d:	48 05 f8 68 00 00                               	add    rax,0x68f8
  4dc493:	be 26 0a 00 00                                  	mov    esi,0xa26
  4dc498:	48 89 c7                                        	mov    rdi,rax
  4dc49b:	e8 42 9d 30 00                                  	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dc4a0:	89 45 c4                                        	mov    DWORD PTR [rbp-0x3c],eax
  4dc4a3:	48 8d 45 80                                     	lea    rax,[rbp-0x80]
  4dc4a7:	48 89 c7                                        	mov    rdi,rax
  4dc4aa:	e8 b9 f3 f6 ff                                  	call   44b868 <localtime@plt>
  4dc4af:	48 89 45 c8                                     	mov    QWORD PTR [rbp-0x38],rax
  4dc4b3:	48 c7 45 90 00 00 00 00                         	mov    QWORD PTR [rbp-0x70],0x0
  4dc4bb:	c6 45 98 00                                     	mov    BYTE PTR [rbp-0x68],0x0
  4dc4bf:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4dc4c3:	8b 48 0c                                        	mov    ecx,DWORD PTR [rax+0xc]
  4dc4c6:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4dc4ca:	8b 40 10                                        	mov    eax,DWORD PTR [rax+0x10]
  4dc4cd:	8d 58 01                                        	lea    ebx,[rax+0x1]
  4dc4d0:	48 8b 45 c8                                     	mov    rax,QWORD PTR [rbp-0x38]
  4dc4d4:	8b 40 14                                        	mov    eax,DWORD PTR [rax+0x14]
  4dc4d7:	8d 90 6c 07 00 00                               	lea    edx,[rax+0x76c]
  4dc4dd:	48 8d 45 90                                     	lea    rax,[rbp-0x70]
  4dc4e1:	41 89 c9                                        	mov    r9d,ecx
  4dc4e4:	41 89 d8                                        	mov    r8d,ebx
  4dc4e7:	89 d1                                           	mov    ecx,edx
  4dc4e9:	48 8d 15 2d 70 e8 00                            	lea    rdx,[rip+0xe8702d]        # 136351d <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x1d>
  4dc4f0:	be 09 00 00 00                                  	mov    esi,0x9
  4dc4f5:	48 89 c7                                        	mov    rdi,rax
  4dc4f8:	b8 00 00 00 00                                  	mov    eax,0x0
  4dc4fd:	e8 86 f0 f6 ff                                  	call   44b588 <snprintf@plt>
  4dc502:	48 8d 45 90                                     	lea    rax,[rbp-0x70]
  4dc506:	48 89 c7                                        	mov    rdi,rax
  4dc509:	e8 8a ed f6 ff                                  	call   44b298 <atoi@plt>
  4dc50e:	89 45 d4                                        	mov    DWORD PTR [rbp-0x2c],eax
  4dc511:	8b 45 d4                                        	mov    eax,DWORD PTR [rbp-0x2c]
  4dc514:	3b 45 c4                                        	cmp    eax,DWORD PTR [rbp-0x3c]
  4dc517:	7e 69                                           	jle    4dc582 <_ZN12KNpcTemplateD1Ev@@Base+0x3dd8>
  4dc519:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc51d:	48 8d 98 f8 68 00 00                            	lea    rbx,[rax+0x68f8]
  4dc524:	8b 45 d4                                        	mov    eax,DWORD PTR [rbp-0x2c]
  4dc527:	41 b8 00 00 00 00                               	mov    r8d,0x0
  4dc52d:	b9 01 00 00 00                                  	mov    ecx,0x1
  4dc532:	89 c2                                           	mov    edx,eax
  4dc534:	be 26 0a 00 00                                  	mov    esi,0xa26
  4dc539:	48 89 df                                        	mov    rdi,rbx
  4dc53c:	e8 d1 9c 30 00                                  	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc541:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc545:	48 05 f8 68 00 00                               	add    rax,0x68f8
  4dc54b:	41 b8 00 00 00 00                               	mov    r8d,0x0
  4dc551:	b9 01 00 00 00                                  	mov    ecx,0x1
  4dc556:	ba 00 00 00 00                                  	mov    edx,0x0
  4dc55b:	be 25 0a 00 00                                  	mov    esi,0xa25
  4dc560:	48 89 c7                                        	mov    rdi,rax
  4dc563:	e8 aa 9c 30 00                                  	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc568:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc56c:	48 89 c6                                        	mov    rsi,rax
  4dc56f:	48 8b 05 72 04 9b 01                            	mov    rax,QWORD PTR [rip+0x19b0472]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc576:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  4dc57d:	e8 ec cc 16 00                                  	call   64926e <_ZN11KResListSvrD1Ev@@Base+0x1f0be>
