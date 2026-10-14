
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b638 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x486>:
  67b638:	e8 a3 a6 25 00                                  	call   8d5ce0 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x2aeb8>
  67b63d:	e8 96 f7 dc ff                                  	call   44add8 <clock@plt>
  67b642:	2b 45 c8                                        	sub    eax,DWORD PTR [rbp-0x38]
  67b645:	89 45 a8                                        	mov    DWORD PTR [rbp-0x58],eax
  67b648:	48 8b 05 79 2e 81 01                            	mov    rax,QWORD PTR [rip+0x1812e79]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b64f:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  67b656:	e8 43 73 8e 00                                  	call   f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>
  67b65b:	89 45 dc                                        	mov    DWORD PTR [rbp-0x24],eax
  67b65e:	48 8b 05 03 29 81 01                            	mov    rax,QWORD PTR [rip+0x1812903]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  67b665:	48 89 c7                                        	mov    rdi,rax
  67b668:	e8 d7 d0 06 00                                  	call   6e8744 <_ZN12KSubWorldSetD1Ev@@Base+0x1a2e>
  67b66d:	e8 66 f7 dc ff                                  	call   44add8 <clock@plt>
  67b672:	2b 45 c8                                        	sub    eax,DWORD PTR [rbp-0x38]
  67b675:	89 45 ac                                        	mov    DWORD PTR [rbp-0x54],eax
  67b678:	48 8b 05 49 2e 81 01                            	mov    rax,QWORD PTR [rip+0x1812e49]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67b67f:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  67b686:	e8 13 73 8e 00                                  	call   f6299e <_ZN8KMemListD1Ev@@Base+0x1d5c>
  67b68b:	89 45 e0                                        	mov    DWORD PTR [rbp-0x20],eax
  67b68e:	48 8b 05 d3 28 81 01                            	mov    rax,QWORD PTR [rip+0x18128d3]        # 1e8df68 <g_SubWorldSet@@Base-0x280398>
  67b695:	48 89 c7                                        	mov    rdi,rax
  67b698:	e8 b1 c8 06 00                                  	call   6e7f4e <_ZN12KSubWorldSetD1Ev@@Base+0x1238>
