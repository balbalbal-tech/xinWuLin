
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067b9ec <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x83a>:
  67b9ec:	55                   	push   rbp
  67b9ed:	48 89 e5             	mov    rbp,rsp
  67b9f0:	48 83 ec 20          	sub    rsp,0x20
  67b9f4:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67b9f8:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  67b9fb:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  67b9ff:	7e 09                	jle    67ba0a <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x858>
  67ba01:	81 7d e4 07 07 00 00 	cmp    DWORD PTR [rbp-0x1c],0x707
  67ba08:	7e 07                	jle    67ba11 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x85f>
  67ba0a:	b8 00 00 00 00       	mov    eax,0x0
  67ba0f:	eb 58                	jmp    67ba69 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8b7>
  67ba11:	48 8b 05 b0 2a 81 01 	mov    rax,QWORD PTR [rip+0x1812ab0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67ba18:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  67ba1f:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  67ba22:	89 d6                	mov    esi,edx
  67ba24:	48 89 c7             	mov    rdi,rax
  67ba27:	e8 10 95 e5 ff       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  67ba2c:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  67ba30:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  67ba35:	74 18                	je     67ba4f <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x89d>
  67ba37:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67ba3b:	48 89 c7             	mov    rdi,rax
  67ba3e:	e8 a9 25 e6 ff       	call   4ddfec <_ZN12KNpcTemplateD1Ev@@Base+0x5842>
  67ba43:	48 85 c0             	test   rax,rax
  67ba46:	74 07                	je     67ba4f <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x89d>
  67ba48:	b8 01 00 00 00       	mov    eax,0x1
  67ba4d:	eb 05                	jmp    67ba54 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8a2>
  67ba4f:	b8 00 00 00 00       	mov    eax,0x0
  67ba54:	84 c0                	test   al,al
  67ba56:	74 0c                	je     67ba64 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8b2>
  67ba58:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67ba5c:	48 05 20 71 04 00    	add    rax,0x47120
  67ba62:	eb 05                	jmp    67ba69 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8b7>
  67ba64:	b8 00 00 00 00       	mov    eax,0x0
  67ba69:	c9                   	leave
  67ba6a:	c3                   	ret
  67ba6b:	90                   	nop
  67ba6c:	55                   	push   rbp
  67ba6d:	48 89 e5             	mov    rbp,rsp
  67ba70:	48 83 ec 20          	sub    rsp,0x20
  67ba74:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67ba78:	48 8b 05 49 2a 81 01 	mov    rax,QWORD PTR [rip+0x1812a49]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67ba7f:	48 8d b8 68 0a 13 00 	lea    rdi,[rax+0x130a68]
  67ba86:	e8 1d 69 e7 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  67ba8b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  67ba8f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  67ba94:	74 1b                	je     67bab1 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8ff>
  67ba96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67ba9a:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  67ba9d:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  67baa0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67baa4:	48 89 c7             	mov    rdi,rax
  67baa7:	e8 98 68 e7 ff       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  67baac:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  67baaf:	eb 05                	jmp    67bab6 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x904>
  67bab1:	b8 00 00 00 00       	mov    eax,0x0
  67bab6:	c9                   	leave
  67bab7:	c3                   	ret
  67bab8:	55                   	push   rbp
  67bab9:	48 89 e5             	mov    rbp,rsp
  67babc:	48 83 ec 20          	sub    rsp,0x20
  67bac0:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67bac4:	48 8b 05 fd 29 81 01 	mov    rax,QWORD PTR [rip+0x18129fd]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67bacb:	48 8d b8 38 0a 13 00 	lea    rdi,[rax+0x130a38]
  67bad2:	e8 d1 68 e7 ff       	call   4f23a8 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9526>
  67bad7:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  67badb:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  67bae0:	74 1b                	je     67bafd <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x94b>
  67bae2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67bae6:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  67bae9:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  67baec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  67baf0:	48 89 c7             	mov    rdi,rax
  67baf3:	e8 4c 68 e7 ff       	call   4f2344 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x94c2>
  67baf8:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  67bafb:	eb 05                	jmp    67bb02 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x950>
  67bafd:	b8 00 00 00 00       	mov    eax,0x0
  67bb02:	c9                   	leave
  67bb03:	c3                   	ret
  67bb04:	55                   	push   rbp
  67bb05:	48 89 e5             	mov    rbp,rsp
  67bb08:	48 83 ec 20          	sub    rsp,0x20
  67bb0c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  67bb10:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
  67bb17:	48 8b 05 aa 29 81 01 	mov    rax,QWORD PTR [rip+0x18129aa]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67bb1e:	48 8d b8 28 2f 1a 00 	lea    rdi,[rax+0x1a2f28]
  67bb25:	e8 12 c4 f5 ff       	call   5d7f3c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa666e>
  67bb2a:	83 f0 01             	xor    eax,0x1
  67bb2d:	84 c0                	test   al,al
  67bb2f:	74 2b                	je     67bb5c <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x9aa>
  67bb31:	48 8b 05 90 29 81 01 	mov    rax,QWORD PTR [rip+0x1812990]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67bb38:	48 8d b8 28 2f 1a 00 	lea    rdi,[rax+0x1a2f28]
  67bb3f:	e8 f8 85 00 00       	call   68413c <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8f8a>
  67bb44:	8b 00                	mov    eax,DWORD PTR [rax]
  67bb46:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  67bb49:	48 8b 05 78 29 81 01 	mov    rax,QWORD PTR [rip+0x1812978]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  67bb50:	48 8d b8 28 2f 1a 00 	lea    rdi,[rax+0x1a2f28]
  67bb57:	e8 0a 86 00 00       	call   684166 <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8fb4>
  67bb5c:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  67bb5f:	c9                   	leave
  67bb60:	c3                   	ret
  67bb61:	90                   	nop
