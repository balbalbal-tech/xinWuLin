
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b442 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x290>:
  67b442:	55                                              	push   rbp
  67b443:	48 89 e5                                        	mov    rbp,rsp
  67b446:	53                                              	push   rbx
  67b447:	48 81 ec 98 00 00 00                            	sub    rsp,0x98
  67b44e:	48 89 7d 98                                     	mov    QWORD PTR [rbp-0x68],rdi
  67b452:	48 89 75 90                                     	mov    QWORD PTR [rbp-0x70],rsi
  67b456:	48 8b 05 6b 30 81 01                            	mov    rax,QWORD PTR [rip+0x181306b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b45d:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  67b464:	e8 35 75 8e 00                                  	call   f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>
  67b469:	89 45 c4                                        	mov    DWORD PTR [rbp-0x3c],eax
  67b46c:	8b 45 c4                                        	mov    eax,DWORD PTR [rbp-0x3c]
  67b46f:	89 c7                                           	mov    edi,eax
  67b471:	e8 6f fe ff ff                                  	call   67b2e5 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x133>
  67b476:	85 c0                                           	test   eax,eax
  67b478:	0f 95 c0                                        	setne  al
  67b47b:	84 c0                                           	test   al,al
  67b47d:	0f 84 92 03 00 00                               	je     67b815 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x663>
  67b483:	c7 45 a0 00 00 00 00                            	mov    DWORD PTR [rbp-0x60],0x0
  67b48a:	c7 45 a4 00 00 00 00                            	mov    DWORD PTR [rbp-0x5c],0x0
  67b491:	c7 45 a8 00 00 00 00                            	mov    DWORD PTR [rbp-0x58],0x0
  67b498:	c7 45 ac 00 00 00 00                            	mov    DWORD PTR [rbp-0x54],0x0
  67b49f:	c7 45 b0 00 00 00 00                            	mov    DWORD PTR [rbp-0x50],0x0
  67b4a6:	c7 45 b4 00 00 00 00                            	mov    DWORD PTR [rbp-0x4c],0x0
  67b4ad:	e8 26 f9 dc ff                                  	call   44add8 <clock@plt>
  67b4b2:	89 45 c8                                        	mov    DWORD PTR [rbp-0x38],eax
  67b4b5:	48 8b 45 90                                     	mov    rax,QWORD PTR [rbp-0x70]
  67b4b9:	c7 00 00 00 00 00                               	mov    DWORD PTR [rax],0x0
  67b4bf:	48 8b 05 02 30 81 01                            	mov    rax,QWORD PTR [rip+0x1813002]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b4c6:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  67b4c9:	8d 50 01                                        	lea    edx,[rax+0x1]
  67b4cc:	48 8b 05 f5 2f 81 01                            	mov    rax,QWORD PTR [rip+0x1812ff5]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b4d3:	89 50 1c                                        	mov    DWORD PTR [rax+0x1c],edx
