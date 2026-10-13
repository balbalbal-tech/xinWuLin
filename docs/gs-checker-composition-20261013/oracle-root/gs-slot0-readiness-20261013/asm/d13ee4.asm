
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000d13ee4 <_ZN14KVipCardConfigD1Ev@@Base+0x86e>:
  d13ee4:	55                   	push   rbp
  d13ee5:	48 89 e5             	mov    rbp,rsp
  d13ee8:	48 83 ec 20          	sub    rsp,0x20
  d13eec:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  d13ef0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  d13ef4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d13ef7:	48 85 c0             	test   rax,rax
  d13efa:	74 26                	je     d13f22 <_ZN14KVipCardConfigD1Ev@@Base+0x8ac>
  d13efc:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  d13f00:	48 8b 00             	mov    rax,QWORD PTR [rax]
  d13f03:	48 89 c7             	mov    rdi,rax
  d13f06:	e8 47 f5 7c ff       	call   4e3452 <_ZN12KNpcTemplateD1Ev@@Base+0xaca8>
  d13f0b:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  d13f0f:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  d13f14:	74 0c                	je     d13f22 <_ZN14KVipCardConfigD1Ev@@Base+0x8ac>
  d13f16:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  d13f1a:	8b 80 e0 19 00 00    	mov    eax,DWORD PTR [rax+0x19e0]
  d13f20:	eb 05                	jmp    d13f27 <_ZN14KVipCardConfigD1Ev@@Base+0x8b1>
  d13f22:	b8 00 00 00 00       	mov    eax,0x0
  d13f27:	c9                   	leave
  d13f28:	c3                   	ret
