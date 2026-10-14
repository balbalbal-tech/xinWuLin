
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>:
  4e3452:	55                   	push   rbp
  4e3453:	48 89 e5             	mov    rbp,rsp
  4e3456:	48 83 ec 20          	sub    rsp,0x20
  4e345a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4e345e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e3462:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  4e3468:	85 c0                	test   eax,eax
  4e346a:	7e 33                	jle    4e349f <_ZN12KNpcTemplateD1Ev@@Base+0xacf5>
  4e346c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4e3470:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  4e3476:	48 8b 05 4b b0 9a 01 	mov    rax,QWORD PTR [rip+0x19ab04b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4e347d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4e3484:	89 d6                	mov    esi,edx
  4e3486:	48 89 c7             	mov    rdi,rax
  4e3489:	e8 a0 7f fd ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  4e348e:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4e3492:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4e3497:	74 06                	je     4e349f <_ZN12KNpcTemplateD1Ev@@Base+0xacf5>
  4e3499:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4e349d:	eb 05                	jmp    4e34a4 <_ZN12KNpcTemplateD1Ev@@Base+0xacfa>
  4e349f:	b8 00 00 00 00       	mov    eax,0x0
  4e34a4:	c9                   	leave
  4e34a5:	c3                   	ret
