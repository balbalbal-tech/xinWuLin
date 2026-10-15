
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067c6be <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x150c>:
  67c6be:	55                   	push   rbp
  67c6bf:	48 89 e5             	mov    rbp,rsp
  67c6c2:	48 83 ec 20          	sub    rsp,0x20
  67c6c6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67c6ca:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  67c6cd:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  67c6d0:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  67c6d4:	7e 3e                	jle    67c714 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1562>
  67c6d6:	81 7d e4 07 07 00 00 	cmp    DWORD PTR [rbp-0x1c],0x707
  67c6dd:	7f 38                	jg     67c717 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1565>
  67c6df:	48 8b 05 e2 1d 81 01 	mov    rax,QWORD PTR [rip+0x1811de2]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67c6e6:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  67c6ed:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67c6f0:	89 d6                	mov    esi,edx
  67c6f2:	48 89 c7             	mov    rdi,rax
  67c6f5:	e8 42 88 e5 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  67c6fa:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  67c6fe:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  67c703:	74 13                	je     67c718 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1566>
  67c705:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67c709:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  67c70c:	89 90 58 03 00 00    	mov    DWORD PTR [rax+0x358],edx
  67c712:	eb 04                	jmp    67c718 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1566>
  67c714:	90                   	nop
  67c715:	eb 01                	jmp    67c718 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1566>
  67c717:	90                   	nop
  67c718:	c9                   	leave
  67c719:	c3                   	ret
  67c71a:	55                   	push   rbp
  67c71b:	48 89 e5             	mov    rbp,rsp
  67c71e:	48 83 ec 20          	sub    rsp,0x20
  67c722:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67c726:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  67c729:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  67c72d:	7e 09                	jle    67c738 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x1586>
  67c72f:	81 7d e4 07 07 00 00 	cmp    DWORD PTR [rbp-0x1c],0x707
  67c736:	7e 07                	jle    67c73f <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x158d>
  67c738:	b8 00 00 00 00       	mov    eax,0x0
  67c73d:	eb 37                	jmp    67c776 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x15c4>
  67c73f:	48 8b 05 82 1d 81 01 	mov    rax,QWORD PTR [rip+0x1811d82]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67c746:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  67c74d:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67c750:	89 d6                	mov    esi,edx
  67c752:	48 89 c7             	mov    rdi,rax
  67c755:	e8 e2 87 e5 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  67c75a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  67c75e:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  67c763:	74 0c                	je     67c771 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x15bf>
  67c765:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67c769:	8b 80 58 03 00 00    	mov    eax,DWORD PTR [rax+0x358]
  67c76f:	eb 05                	jmp    67c776 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x15c4>
  67c771:	b8 00 00 00 00       	mov    eax,0x0
  67c776:	c9                   	leave
  67c777:	c3                   	ret
