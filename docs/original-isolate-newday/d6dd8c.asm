
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d6dd8c <_ZN12KEventCenterD1Ev@@Base+0x824>:
  d6dd8c:	55                   	push   rbp
  d6dd8d:	48 89 e5             	mov    rbp,rsp
  d6dd90:	53                   	push   rbx
  d6dd91:	48 83 ec 58          	sub    rsp,0x58
  d6dd95:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  d6dd99:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  d6dd9d:	89 55 bc             	mov    DWORD PTR [rbp-0x44],edx
  d6dda0:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  d6dda7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6ddab:	48 89 c7             	mov    rdi,rax
  d6ddae:	e8 44 6f 21 00       	call   f84cf7 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x33b3>
  d6ddb3:	83 f8 01             	cmp    eax,0x1
  d6ddb6:	0f 9f c0             	setg   al
  d6ddb9:	84 c0                	test   al,al
  d6ddbb:	0f 84 a8 00 00 00    	je     d6de69 <_ZN12KEventCenterD1Ev@@Base+0x901>
  d6ddc1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6ddc5:	48 89 c7             	mov    rdi,rax
  d6ddc8:	e8 9d 74 0c 00       	call   e3526a <_ZN7KAIBase13EnumNpcHandleEP4KNpcS1_@@Base+0x299e6>
  d6ddcd:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  d6ddd0:	48 8b 05 f1 06 12 01 	mov    rax,QWORD PTR [rip+0x11206f1]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  d6ddd7:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  d6ddde:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  d6dde1:	89 d6                	mov    esi,edx
  d6dde3:	48 89 c7             	mov    rdi,rax
  d6dde6:	e8 51 71 76 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  d6ddeb:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  d6ddef:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6ddf3:	be 01 00 00 00       	mov    esi,0x1
  d6ddf8:	48 89 c7             	mov    rdi,rax
  d6ddfb:	e8 fa 78 21 00       	call   f856fa <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3db6>
  d6de00:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  d6de04:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6de08:	be 02 00 00 00       	mov    esi,0x2
  d6de0d:	48 89 c7             	mov    rdi,rax
  d6de10:	e8 85 78 21 00       	call   f8569a <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x3d56>
  d6de15:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  d6de19:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  d6de1c:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  d6de20:	0f 95 c0             	setne  al
  d6de23:	0f b6 d0             	movzx  edx,al
  d6de26:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  d6de2a:	8b 58 04             	mov    ebx,DWORD PTR [rax+0x4]
  d6de2d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  d6de31:	48 8b 4d e0          	mov    rcx,QWORD PTR [rbp-0x20]
  d6de35:	89 54 24 08          	mov    DWORD PTR [rsp+0x8],edx
  d6de39:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  d6de3c:	89 14 24             	mov    DWORD PTR [rsp],edx
  d6de3f:	49 89 c9             	mov    r9,rcx
  d6de42:	4c 8d 05 86 b3 7a 00 	lea    r8,[rip+0x7ab386]        # 15191cf <g_nFightTeamScriptFunsCount@@Base+0x1d603>
  d6de49:	b9 00 00 00 00       	mov    ecx,0x0
  d6de4e:	48 8d 15 7e b3 7a 00 	lea    rdx,[rip+0x7ab37e]        # 15191d3 <g_nFightTeamScriptFunsCount@@Base+0x1d607>
  d6de55:	89 de                	mov    esi,ebx
  d6de57:	48 89 c7             	mov    rdi,rax
  d6de5a:	b8 00 00 00 00       	mov    eax,0x0
  d6de5f:	e8 02 17 00 00       	call   d6f566 <_ZN12KEventCenterD1Ev@@Base+0x1ffe>
  d6de64:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  d6de67:	eb 0c                	jmp    d6de75 <_ZN12KEventCenterD1Ev@@Base+0x90d>
  d6de69:	48 8d 3d 88 b3 7a 00 	lea    rdi,[rip+0x7ab388]        # 15191f8 <g_nFightTeamScriptFunsCount@@Base+0x1d62c>
  d6de70:	e8 f3 e0 6d ff       	call   44bf68 <puts@plt>
  d6de75:	f2 0f 2a 45 d0       	cvtsi2sd xmm0,DWORD PTR [rbp-0x30]
  d6de7a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  d6de7e:	48 89 c7             	mov    rdi,rax
  d6de81:	e8 7e 7b 21 00       	call   f85a04 <_ZN11KRecycleBinI10KAloneFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x40c0>
  d6de86:	b8 01 00 00 00       	mov    eax,0x1
  d6de8b:	48 83 c4 58          	add    rsp,0x58
  d6de8f:	5b                   	pop    rbx
  d6de90:	c9                   	leave
  d6de91:	c3                   	ret
