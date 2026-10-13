
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d13e9e <_ZN14KVipCardConfigD1Ev@@Base+0x828>:
  d13e9e:	55                   	push   rbp
  d13e9f:	48 89 e5             	mov    rbp,rsp
  d13ea2:	48 83 ec 20          	sub    rsp,0x20
  d13ea6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  d13eaa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  d13eae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d13eb1:	48 85 c0             	test   rax,rax
  d13eb4:	74 26                	je     d13edc <_ZN14KVipCardConfigD1Ev@@Base+0x866>
  d13eb6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  d13eba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d13ebd:	48 89 c7             	mov    rdi,rax
  d13ec0:	e8 8d f5 7c ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  d13ec5:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  d13ec9:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  d13ece:	74 0c                	je     d13edc <_ZN14KVipCardConfigD1Ev@@Base+0x866>
  d13ed0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  d13ed4:	8b 80 dc 19 00 00    	mov    eax,DWORD PTR [rax+0x19dc]
  d13eda:	eb 05                	jmp    d13ee1 <_ZN14KVipCardConfigD1Ev@@Base+0x86b>
  d13edc:	b8 00 00 00 00       	mov    eax,0x0
  d13ee1:	c9                   	leave
  d13ee2:	c3                   	ret
