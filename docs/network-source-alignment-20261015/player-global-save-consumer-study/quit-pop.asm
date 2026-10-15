
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000067ba6c <_Z26DummyServerSendMsgToClientiPKvi@@Base+0x8ba>:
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
