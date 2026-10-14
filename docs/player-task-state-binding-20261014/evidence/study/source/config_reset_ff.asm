
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000007e70b4 <_ZN17KPlayerTaskConfigD1Ev@@Base+0x31a>:
  7e70b4:	55                   	push   rbp
  7e70b5:	48 89 e5             	mov    rbp,rsp
  7e70b8:	48 83 ec 10          	sub    rsp,0x10
  7e70bc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7e70c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7e70c4:	ba 00 00 08 00       	mov    edx,0x80000
  7e70c9:	be ff 00 00 00       	mov    esi,0xff
  7e70ce:	48 89 c7             	mov    rdi,rax
  7e70d1:	e8 92 41 c6 ff       	call   44b268 <memset@plt>
  7e70d6:	c9                   	leave
  7e70d7:	c3                   	ret
