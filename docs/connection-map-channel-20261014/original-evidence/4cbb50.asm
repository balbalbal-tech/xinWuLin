
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cbb50 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcad6>:
  4cbb50:	55                   	push   rbp
  4cbb51:	48 89 e5             	mov    rbp,rsp
  4cbb54:	48 83 ec 20          	sub    rsp,0x20
  4cbb58:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4cbb5c:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4cbb5f:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  4cbb63:	7f 0d                	jg     4cbb72 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcaf8>
  4cbb65:	81 7d e4 07 07 00 00 	cmp    DWORD PTR [rbp-0x1c],0x707
  4cbb6c:	0f 8f e1 00 00 00    	jg     4cbc53 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbd9>
  4cbb72:	48 8b 05 4f 29 9c 01 	mov    rax,QWORD PTR [rip+0x19c294f]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cbb79:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cbb80:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4cbb83:	89 d6                	mov    esi,edx
  4cbb85:	48 89 c7             	mov    rdi,rax
  4cbb88:	e8 af 93 00 00       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  4cbb8d:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4cbb91:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4cbb96:	74 1c                	je     4cbbb4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcb3a>
  4cbb98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cbb9c:	be 40 00 00 00       	mov    esi,0x40
  4cbba1:	48 89 c7             	mov    rdi,rax
  4cbba4:	e8 0f 8e 00 00       	call   4d49b8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x1593e>
  4cbba9:	85 c0                	test   eax,eax
  4cbbab:	75 07                	jne    4cbbb4 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcb3a>
  4cbbad:	b8 01 00 00 00       	mov    eax,0x1
  4cbbb2:	eb 05                	jmp    4cbbb9 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcb3f>
  4cbbb4:	b8 00 00 00 00       	mov    eax,0x0
  4cbbb9:	84 c0                	test   al,al
  4cbbbb:	74 5f                	je     4cbc1c <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcba2>
  4cbbbd:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  4cbbc0:	89 c6                	mov    esi,eax
  4cbbc2:	48 8b 05 ff 28 9c 01 	mov    rax,QWORD PTR [rip+0x19c28ff]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cbbc9:	48 8d 78 28          	lea    rdi,[rax+0x28]
  4cbbcd:	e8 fa 13 00 00       	call   4ccfcc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xdf52>
  4cbbd2:	85 c0                	test   eax,eax
  4cbbd4:	0f 95 c0             	setne  al
  4cbbd7:	84 c0                	test   al,al
  4cbbd9:	74 29                	je     4cbc04 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcb8a>
  4cbbdb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cbbdf:	be 00 00 00 00       	mov    esi,0x0
  4cbbe4:	48 89 c7             	mov    rdi,rax
  4cbbe7:	e8 4c 79 01 00       	call   4e3538 <_ZN12KNpcTemplateD1Ev@@Base+0xad8e>
  4cbbec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cbbf0:	ba 01 00 00 00       	mov    edx,0x1
  4cbbf5:	be 40 00 00 00       	mov    esi,0x40
  4cbbfa:	48 89 c7             	mov    rdi,rax
  4cbbfd:	e8 a6 12 01 00       	call   4dcea8 <_ZN12KNpcTemplateD1Ev@@Base+0x46fe>
  4cbc02:	eb 50                	jmp    4cbc54 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbda>
  4cbc04:	48 8d 35 e5 5e e9 00 	lea    rsi,[rip+0xe95ee5]        # 1361af0 <IID_IUnknown@@Base+0x44f0>
  4cbc0b:	bf 03 00 00 00       	mov    edi,0x3
  4cbc10:	b8 00 00 00 00       	mov    eax,0x0
  4cbc15:	e8 82 46 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cbc1a:	eb 38                	jmp    4cbc54 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbda>
  4cbc1c:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4cbc21:	74 18                	je     4cbc3b <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbc1>
  4cbc23:	48 8d 35 f6 5e e9 00 	lea    rsi,[rip+0xe95ef6]        # 1361b20 <IID_IUnknown@@Base+0x4520>
  4cbc2a:	bf 04 00 00 00       	mov    edi,0x4
  4cbc2f:	b8 00 00 00 00       	mov    eax,0x0
  4cbc34:	e8 63 46 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cbc39:	eb 19                	jmp    4cbc54 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbda>
  4cbc3b:	48 8d 35 0e 5f e9 00 	lea    rsi,[rip+0xe95f0e]        # 1361b50 <IID_IUnknown@@Base+0x4550>
  4cbc42:	bf 03 00 00 00       	mov    edi,0x3
  4cbc47:	b8 00 00 00 00       	mov    eax,0x0
  4cbc4c:	e8 4b 46 a9 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  4cbc51:	eb 01                	jmp    4cbc54 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xcbda>
  4cbc53:	90                   	nop
  4cbc54:	c9                   	leave
  4cbc55:	c3                   	ret
