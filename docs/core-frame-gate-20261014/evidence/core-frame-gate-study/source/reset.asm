
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067df64 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x2db2>:
  67df64:	55                                              	push   rbp
  67df65:	48 89 e5                                        	mov    rbp,rsp
  67df68:	48 83 ec 10                                     	sub    rsp,0x10
  67df6c:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  67df70:	48 8b 05 51 05 81 01                            	mov    rax,QWORD PTR [rip+0x1810551]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67df77:	8b 50 1c                                        	mov    edx,DWORD PTR [rax+0x1c]
  67df7a:	48 8b 05 47 05 81 01                            	mov    rax,QWORD PTR [rip+0x1810547]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67df81:	89 50 20                                        	mov    DWORD PTR [rax+0x20],edx
  67df84:	48 8b 05 3d 05 81 01                            	mov    rax,QWORD PTR [rip+0x181053d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67df8b:	c7 40 14 00 00 00 00                            	mov    DWORD PTR [rax+0x14],0x0
  67df92:	48 8b 05 2f 05 81 01                            	mov    rax,QWORD PTR [rip+0x181052f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67df99:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  67dfa0:	e8 d5 49 8e 00                                  	call   f6297a <_ZN8KMemListD1Ev@@Base+0x1d38>
  67dfa5:	48 8b 05 1c 05 81 01                            	mov    rax,QWORD PTR [rip+0x181051c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67dfac:	48 8d b8 b8 a9 12 00                            	lea    rdi,[rax+0x12a9b8]
  67dfb3:	e8 a2 49 8e 00                                  	call   f6295a <_ZN8KMemListD1Ev@@Base+0x1d18>
  67dfb8:	c9                                              	leave
  67dfb9:	c3                                              	ret
