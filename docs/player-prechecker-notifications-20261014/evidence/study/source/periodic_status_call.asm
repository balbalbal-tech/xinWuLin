
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc582 <_ZN12KNpcTemplateD1Ev@@Base+0x3dd8>:
  4dc582:	48 8b 05 3f 1f 9b 01                            	mov    rax,QWORD PTR [rip+0x19b1f3f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4dc589:	8b 48 1c                                        	mov    ecx,DWORD PTR [rax+0x1c]
  4dc58c:	ba b7 60 0b b6                                  	mov    edx,0xb60b60b7
  4dc591:	89 c8                                           	mov    eax,ecx
  4dc593:	f7 ea                                           	imul   edx
  4dc595:	8d 04 0a                                        	lea    eax,[rdx+rcx*1]
  4dc598:	89 c2                                           	mov    edx,eax
  4dc59a:	c1 fa 06                                        	sar    edx,0x6
  4dc59d:	89 c8                                           	mov    eax,ecx
  4dc59f:	c1 f8 1f                                        	sar    eax,0x1f
  4dc5a2:	89 d3                                           	mov    ebx,edx
  4dc5a4:	29 c3                                           	sub    ebx,eax
  4dc5a6:	89 d8                                           	mov    eax,ebx
  4dc5a8:	6b c0 5a                                        	imul   eax,eax,0x5a
  4dc5ab:	89 ca                                           	mov    edx,ecx
  4dc5ad:	29 c2                                           	sub    edx,eax
  4dc5af:	89 d0                                           	mov    eax,edx
  4dc5b1:	85 c0                                           	test   eax,eax
  4dc5b3:	0f 85 87 00 00 00                               	jne    4dc640 <_ZN12KNpcTemplateD1Ev@@Base+0x3e96>
  4dc5b9:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc5bd:	be 00 80 00 00                                  	mov    esi,0x8000
  4dc5c2:	48 89 c7                                        	mov    rdi,rax
  4dc5c5:	e8 ee 83 ff ff                                  	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4dc5ca:	85 c0                                           	test   eax,eax
  4dc5cc:	0f 94 c0                                        	sete   al
  4dc5cf:	84 c0                                           	test   al,al
  4dc5d1:	74 6d                                           	je     4dc640 <_ZN12KNpcTemplateD1Ev@@Base+0x3e96>
  4dc5d3:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc5d7:	48 05 f8 68 00 00                               	add    rax,0x68f8
  4dc5dd:	be 25 0a 00 00                                  	mov    esi,0xa25
  4dc5e2:	48 89 c7                                        	mov    rdi,rax
  4dc5e5:	e8 f8 9b 30 00                                  	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4dc5ea:	89 45 d8                                        	mov    DWORD PTR [rbp-0x28],eax
  4dc5ed:	83 45 d8 05                                     	add    DWORD PTR [rbp-0x28],0x5
  4dc5f1:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc5f5:	48 8d 98 f8 68 00 00                            	lea    rbx,[rax+0x68f8]
  4dc5fc:	8b 45 d8                                        	mov    eax,DWORD PTR [rbp-0x28]
  4dc5ff:	41 b8 00 00 00 00                               	mov    r8d,0x0
  4dc605:	b9 01 00 00 00                                  	mov    ecx,0x1
  4dc60a:	89 c2                                           	mov    edx,eax
  4dc60c:	be 25 0a 00 00                                  	mov    esi,0xa25
  4dc611:	48 89 df                                        	mov    rdi,rbx
  4dc614:	e8 f9 9b 30 00                                  	call   7e6212 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f84>
  4dc619:	8b 55 d8                                        	mov    edx,DWORD PTR [rbp-0x28]
  4dc61c:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc620:	89 90 3c 68 00 00                               	mov    DWORD PTR [rax+0x683c],edx
  4dc626:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc62a:	48 89 c6                                        	mov    rsi,rax
  4dc62d:	48 8b 05 b4 03 9b 01                            	mov    rax,QWORD PTR [rip+0x19b03b4]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  4dc634:	48 8d b8 50 29 00 00                            	lea    rdi,[rax+0x2950]
  4dc63b:	e8 2e cc 16 00                                  	call   64926e <_ZN11KResListSvrD1Ev@@Base+0x1f0be>
