
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>:
  7e61e2:	55                   	push   rbp
  7e61e3:	48 89 e5             	mov    rbp,rsp
  7e61e6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e61ea:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  7e61ed:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  7e61f1:	78 09                	js     7e61fc <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f6e>
  7e61f3:	81 7d f4 ff ff 00 00 	cmp    DWORD PTR [rbp-0xc],0xffff
  7e61fa:	7e 07                	jle    7e6203 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f75>
  7e61fc:	b8 00 00 00 00       	mov    eax,0x0
  7e6201:	eb 0d                	jmp    7e6210 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f82>
  7e6203:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  7e6206:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e620a:	48 63 d2             	movsxd rdx,edx
  7e620d:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  7e6210:	c9                   	leave
  7e6211:	c3                   	ret
