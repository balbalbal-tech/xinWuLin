
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e76b6 <_ZN12KNpcTemplateD1Ev@@Base+0xef0c>:
  4e76b6:	55                   	push   rbp
  4e76b7:	48 89 e5             	mov    rbp,rsp
  4e76ba:	48 83 ec 10          	sub    rsp,0x10
  4e76be:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  4e76c2:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  4e76c5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e76c9:	48 8d 90 f8 68 00 00 	lea    rdx,[rax+0x68f8]
  4e76d0:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  4e76d3:	89 c6                	mov    esi,eax
  4e76d5:	48 89 d7             	mov    rdi,rdx
  4e76d8:	e8 05 eb 2f 00       	call   7e61e2 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x6f54>
  4e76dd:	c9                   	leave
  4e76de:	c3                   	ret
