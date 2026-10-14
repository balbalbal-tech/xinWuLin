
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9ad9 <Decrypt@@Base+0xc30a>:
  4b9ad9:	48 8b 05 e8 49 9d 01                            	mov    rax,QWORD PTR [rip+0x19d49e8]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b9ae0:	48 89 c7                                        	mov    rdi,rax
  4b9ae3:	e8 54 57 00 00                                  	call   4bf23c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1c2>
  4b9ae8:	48 8b 05 39 44 9d 01                            	mov    rax,QWORD PTR [rip+0x19d4439]        # 1e8df28 <_ZN19tagGLOBAL_VARIABLESD1Ev@@Base+0x19cf446>
  4b9aef:	48 8b 15 92 3b 9d 01                            	mov    rdx,QWORD PTR [rip+0x19d3b92]        # 1e8d688 <_ZTV12SysAllocator@@Base+0x4408>
  4b9af6:	48 8b 0d cb 49 9d 01                            	mov    rcx,QWORD PTR [rip+0x19d49cb]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4b9afd:	48 89 ce                                        	mov    rsi,rcx
  4b9b00:	48 89 c7                                        	mov    rdi,rax
  4b9b03:	e8 f0 21 f9 ff                                  	call   44bcf8 <__cxa_atexit@plt>
