
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cd16a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe0f0>:
  4cd16a:	55                   	push   rbp
  4cd16b:	48 89 e5             	mov    rbp,rsp
  4cd16e:	48 83 ec 30          	sub    rsp,0x30
  4cd172:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4cd176:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  4cd179:	48 8b 05 48 13 9c 01 	mov    rax,QWORD PTR [rip+0x19c1348]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd180:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cd187:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  4cd18a:	89 d6                	mov    esi,edx
  4cd18c:	48 89 c7             	mov    rdi,rax
  4cd18f:	e8 a8 7d 00 00       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  4cd194:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4cd198:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4cd19d:	0f 84 98 00 00 00    	je     4cd23b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe1c1>
  4cd1a3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cd1a7:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd1ad:	48 89 c7             	mov    rdi,rax
  4cd1b0:	e8 27 76 00 00       	call   4d47dc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15762>
  4cd1b5:	85 c0                	test   eax,eax
  4cd1b7:	0f 94 c0             	sete   al
  4cd1ba:	84 c0                	test   al,al
  4cd1bc:	74 27                	je     4cd1e5 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe16b>
  4cd1be:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cd1c2:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd1c8:	48 89 c6             	mov    rsi,rax
  4cd1cb:	48 8b 05 f6 12 9c 01 	mov    rax,QWORD PTR [rip+0x19c12f6]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd1d2:	48 8d b8 38 0a 13 00 	lea    rdi,[rax+0x130a38]
  4cd1d9:	e8 32 76 00 00       	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  4cd1de:	b8 01 00 00 00       	mov    eax,0x1
  4cd1e3:	eb 5b                	jmp    4cd240 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe1c6>
  4cd1e5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cd1e9:	48 89 c7             	mov    rdi,rax
  4cd1ec:	e8 61 62 01 00       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  4cd1f1:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4cd1f5:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4cd1fa:	74 0c                	je     4cd208 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe18e>
  4cd1fc:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4cd200:	48 05 ac 00 00 00    	add    rax,0xac
  4cd206:	eb 07                	jmp    4cd20f <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe195>
  4cd208:	48 8d 05 21 4a e9 00 	lea    rax,[rip+0xe94a21]        # 1361c30 <IID_IUnknown@@Base+0x4630>
  4cd20f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4cd213:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4cd217:	48 8d 90 80 03 00 00 	lea    rdx,[rax+0x380]
  4cd21e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cd222:	48 89 c1             	mov    rcx,rax
  4cd225:	48 8d 35 06 4a e9 00 	lea    rsi,[rip+0xe94a06]        # 1361c32 <IID_IUnknown@@Base+0x4632>
  4cd22c:	bf 04 00 00 00       	mov    edi,0x4
  4cd231:	b8 00 00 00 00       	mov    eax,0x0
  4cd236:	e8 61 30 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cd23b:	b8 00 00 00 00       	mov    eax,0x0
  4cd240:	c9                   	leave
  4cd241:	c3                   	ret
