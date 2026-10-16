
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e8251 <_ZN12KSubWorldSetD1Ev@@Base+0x153b>:
  6e8251:	48 8b 05 70 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a6270]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e8258:	8b 40 1c                                        	mov    eax,DWORD PTR [rax+0x1c]
  6e825b:	83 e0 0f                                        	and    eax,0xf
  6e825e:	85 c0                                           	test   eax,eax
  6e8260:	75 63                                           	jne    6e82c5 <_ZN12KSubWorldSetD1Ev@@Base+0x15af>
  6e8262:	bf 00 00 00 00                                  	mov    edi,0x0
  6e8267:	e8 6c 37 d6 ff                                  	call   44b9d8 <time@plt>
  6e826c:	48 89 45 a8                                     	mov    QWORD PTR [rbp-0x58],rax
  6e8270:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  6e8274:	89 c2                                           	mov    edx,eax
  6e8276:	48 8b 05 4b 62 7a 01                            	mov    rax,QWORD PTR [rip+0x17a624b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6e827d:	89 50 24                                        	mov    DWORD PTR [rax+0x24],edx
  6e8280:	48 8d 45 a8                                     	lea    rax,[rbp-0x58]
  6e8284:	48 89 c7                                        	mov    rdi,rax
  6e8287:	e8 dc 35 d6 ff                                  	call   44b868 <localtime@plt>
  6e828c:	48 89 45 d0                                     	mov    QWORD PTR [rbp-0x30],rax
  6e8290:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6e8294:	44 8b 60 04                                     	mov    r12d,DWORD PTR [rax+0x4]
  6e8298:	48 8b 45 d0                                     	mov    rax,QWORD PTR [rbp-0x30]
  6e829c:	8b 58 08                                        	mov    ebx,DWORD PTR [rax+0x8]
  6e829f:	e8 e2 71 67 00                                  	call   d5f486 <_ZN15KSystemTimeTaskD1Ev@@Base+0x52>
  6e82a4:	44 89 e2                                        	mov    edx,r12d
  6e82a7:	89 de                                           	mov    esi,ebx
  6e82a9:	48 89 c7                                        	mov    rdi,rax
  6e82ac:	e8 89 76 67 00                                  	call   d5f93a <_ZN15KSystemTimeTaskD1Ev@@Base+0x506>
  6e82b1:	e8 a4 53 68 00                                  	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  6e82b6:	48 8b 55 d0                                     	mov    rdx,QWORD PTR [rbp-0x30]
  6e82ba:	48 89 d6                                        	mov    rsi,rdx
  6e82bd:	48 89 c7                                        	mov    rdi,rax
  6e82c0:	e8 c5 69 68 00                                  	call   d6ec8a <_ZN12KEventCenterD1Ev@@Base+0x1722>
