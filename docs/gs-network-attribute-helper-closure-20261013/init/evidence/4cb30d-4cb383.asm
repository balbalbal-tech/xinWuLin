
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cb30d <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc293>:
  4cb30d:	48 8b 05 b4 31 9c 01                            	mov    rax,QWORD PTR [rip+0x19c31b4]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cb314:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cb31b:	48 8d 55 c0                                     	lea    rdx,[rbp-0x40]
  4cb31f:	48 89 d6                                        	mov    rsi,rdx
  4cb322:	48 89 c7                                        	mov    rdi,rax
  4cb325:	e8 a8 9f 00 00                                  	call   4d52d2 <_ZN9KBlueBossD1Ev@@Base+0x7ec>
  4cb32a:	89 45 d4                                        	mov    DWORD PTR [rbp-0x2c],eax
  4cb32d:	83 7d d4 00                                     	cmp    DWORD PTR [rbp-0x2c],0x0
  4cb331:	75 38                                           	jne    4cb36b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc2f1>
  4cb333:	48 8b 05 8e 31 9c 01                            	mov    rax,QWORD PTR [rip+0x19c318e]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cb33a:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cb341:	48 89 c7                                        	mov    rdi,rax
  4cb344:	e8 e5 9f 00 00                                  	call   4d532e <_ZN9KBlueBossD1Ev@@Base+0x848>
  4cb349:	89 c2                                           	mov    edx,eax
  4cb34b:	48 8d 35 2e 67 e9 00                            	lea    rsi,[rip+0xe9672e]        # 1361a80 <IID_IUnknown@@Base+0x4480>
  4cb352:	bf 04 00 00 00                                  	mov    edi,0x4
  4cb357:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb35c:	e8 3b 4f a9 00                                  	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cb361:	b8 00 00 00 00                                  	mov    eax,0x0
  4cb366:	e9 77 02 00 00                                  	jmp    4cb5e2 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xc568>
  4cb36b:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb36f:	48 89 c7                                        	mov    rdi,rax
  4cb372:	e8 5f f9 00 00                                  	call   4dacd6 <_ZN12KNpcTemplateD1Ev@@Base+0x252c>
  4cb377:	48 8b 45 c0                                     	mov    rax,QWORD PTR [rbp-0x40]
  4cb37b:	8b 55 d4                                        	mov    edx,DWORD PTR [rbp-0x2c]
  4cb37e:	89 d6                                           	mov    esi,edx
  4cb380:	48 89 c7                                        	mov    rdi,rax
