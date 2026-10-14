
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e68d0 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7642>:
  7e68d0:	55                   	push   rbp
  7e68d1:	48 89 e5             	mov    rbp,rsp
  7e68d4:	48 83 ec 10          	sub    rsp,0x10
  7e68d8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e68dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e68e0:	c6 80 00 08 04 00 01 	mov    BYTE PTR [rax+0x40800],0x1
  7e68e7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e68eb:	48 89 c7             	mov    rdi,rax
  7e68ee:	e8 3b 00 00 00       	call   7e692e <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x76a0>
  7e68f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e68f7:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e68fe:	48 85 c0             	test   rax,rax
  7e6901:	74 13                	je     7e6916 <_Z25g_MissionTimerCallBackFunPvPc@@Base+0x7688>
  7e6903:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e6907:	48 8b 80 08 08 04 00 	mov    rax,QWORD PTR [rax+0x40808]
  7e690e:	48 89 c7             	mov    rdi,rax
  7e6911:	e8 1c 0e d0 ff       	call   4e7732 <_ZN12KNpcTemplateD1Ev@@Base+0xef88>
  7e6916:	c9                   	leave
  7e6917:	c3                   	ret
