
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000051f0e0 <_ZN15KPlayerEventManD1Ev@@Base+0xf08a>:
  51f0e0:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  51f0e4:	48 8b 4d c0          	mov    rcx,QWORD PTR [rbp-0x40]
  51f0e8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  51f0ec:	48 89 ce             	mov    rsi,rcx
  51f0ef:	48 89 c7             	mov    rdi,rax
  51f0f2:	e8 5d 35 00 00       	call   522654 <_ZN15KPlayerEventManD1Ev@@Base+0x125fe>
  51f0f7:	89 45 d0             	mov    DWORD PTR [rbp-0x30],eax
  51f0fa:	83 7d d0 01          	cmp    DWORD PTR [rbp-0x30],0x1
  51f0fe:	0f 94 c0             	sete   al
  51f101:	84 c0                	test   al,al
  51f103:	74 25                	je     51f12a <_ZN15KPlayerEventManD1Ev@@Base+0xf0d4>
