
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e7024 <_ZN12KNpcTemplateD1Ev@@Base+0xe87a>:
  4e7024:	55                   	push   rbp
  4e7025:	48 89 e5             	mov    rbp,rsp
  4e7028:	48 83 ec 10          	sub    rsp,0x10
  4e702c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e7030:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7034:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4e703a:	48 89 c7             	mov    rdi,rax
  4e703d:	e8 9a d7 fe ff       	call   4d47dc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15762>
  4e7042:	85 c0                	test   eax,eax
  4e7044:	0f 95 c0             	setne  al
  4e7047:	84 c0                	test   al,al
  4e7049:	74 20                	je     4e706b <_ZN12KNpcTemplateD1Ev@@Base+0xe8c1>
  4e704b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e704f:	8b 80 c4 5f 00 00    	mov    eax,DWORD PTR [rax+0x5fc4]
  4e7055:	85 c0                	test   eax,eax
  4e7057:	74 42                	je     4e709b <_ZN12KNpcTemplateD1Ev@@Base+0xe8f1>
  4e7059:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e705d:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4e7063:	48 89 c7             	mov    rdi,rax
  4e7066:	e8 d9 b2 00 00       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  4e706b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e706f:	c7 80 c4 5f 00 00 00 	mov    DWORD PTR [rax+0x5fc4],0x0
  4e7076:	00 00 00 
  4e7079:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e707d:	48 8d 90 a0 5f 00 00 	lea    rdx,[rax+0x5fa0]
  4e7084:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e7088:	48 05 70 5f 00 00    	add    rax,0x5f70
  4e708e:	48 89 d6             	mov    rsi,rdx
  4e7091:	48 89 c7             	mov    rdi,rax
  4e7094:	e8 77 d7 fe ff       	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  4e7099:	eb 01                	jmp    4e709c <_ZN12KNpcTemplateD1Ev@@Base+0xe8f2>
  4e709b:	90                   	nop
  4e709c:	c9                   	leave
  4e709d:	c3                   	ret
