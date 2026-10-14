
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cd0e0 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe066>:
  4cd0e0:	55                   	push   rbp
  4cd0e1:	48 89 e5             	mov    rbp,rsp
  4cd0e4:	48 83 ec 20          	sub    rsp,0x20
  4cd0e8:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4cd0ec:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4cd0ef:	48 8b 05 d2 13 9c 01 	mov    rax,QWORD PTR [rip+0x19c13d2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd0f6:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cd0fd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4cd100:	89 d6                	mov    esi,edx
  4cd102:	48 89 c7             	mov    rdi,rax
  4cd105:	e8 32 7e 00 00       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  4cd10a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4cd10e:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4cd113:	74 1d                	je     4cd132 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0b8>
  4cd115:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cd119:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd11f:	48 89 c7             	mov    rdi,rax
  4cd122:	e8 b5 76 00 00       	call   4d47dc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15762>
  4cd127:	85 c0                	test   eax,eax
  4cd129:	75 07                	jne    4cd132 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0b8>
  4cd12b:	b8 01 00 00 00       	mov    eax,0x1
  4cd130:	eb 05                	jmp    4cd137 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0bd>
  4cd132:	b8 00 00 00 00       	mov    eax,0x0
  4cd137:	84 c0                	test   al,al
  4cd139:	74 27                	je     4cd162 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0e8>
  4cd13b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cd13f:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd145:	48 89 c6             	mov    rsi,rax
  4cd148:	48 8b 05 79 13 9c 01 	mov    rax,QWORD PTR [rip+0x19c1379]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd14f:	48 8d b8 f0 0a 13 00 	lea    rdi,[rax+0x130af0]
  4cd156:	e8 b5 76 00 00       	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  4cd15b:	b8 01 00 00 00       	mov    eax,0x1
  4cd160:	eb 05                	jmp    4cd167 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0ed>
  4cd162:	b8 00 00 00 00       	mov    eax,0x0
  4cd167:	c9                   	leave
  4cd168:	c3                   	ret
