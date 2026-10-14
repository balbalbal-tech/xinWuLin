
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b04e7 <Decrypt@@Base+0x2d18>:
  4b04e7:	48 8d 45 a8                                     	lea    rax,[rbp-0x58]
  4b04eb:	48 89 c7                                        	mov    rdi,rax
  4b04ee:	e8 e5 b4 f9 ff                                  	call   44b9d8 <time@plt>
  4b04f3:	89 c7                                           	mov    edi,eax
  4b04f5:	e8 9e bc f9 ff                                  	call   44c198 <srand@plt>
  4b04fa:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4b04fe:	89 c7                                           	mov    edi,eax
  4b0500:	e8 af 23 ab 00                                  	call   f628b4 <_ZN8KMemListD1Ev@@Base+0x1c72>
  4b0505:	48 8b 05 bc df 9d 01                            	mov    rax,QWORD PTR [rip+0x19ddfbc]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b050c:	c7 80 00 ef 12 00 00 00 00 00                   	mov    DWORD PTR [rax+0x12ef00],0x0
  4b0516:	48 8b 05 ab df 9d 01                            	mov    rax,QWORD PTR [rip+0x19ddfab]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b051d:	c7 40 1c 00 00 00 00                            	mov    DWORD PTR [rax+0x1c],0x0
  4b0524:	48 8b 05 9d df 9d 01                            	mov    rax,QWORD PTR [rip+0x19ddf9d]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b052b:	c7 40 20 00 00 00 00                            	mov    DWORD PTR [rax+0x20],0x0
  4b0532:	48 8b 05 8f df 9d 01                            	mov    rax,QWORD PTR [rip+0x19ddf8f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b0539:	c7 80 04 ef 12 00 00 00 00 00                   	mov    DWORD PTR [rax+0x12ef04],0x0
