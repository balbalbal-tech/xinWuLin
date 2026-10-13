SO2GameSvrD.unpacked.elf:     file format elf64-x86-64
Disassembly of section .text:
0000000000516edb:
  516edb:	55                   	push   rbp
  516edc:	48 89 e5             	mov    rbp,rsp
  516edf:	89 7d ec             	mov    DWORD PTR [rbp-0x14],edi
  516ee2:	89 75 e8             	mov    DWORD PTR [rbp-0x18],esi
  516ee5:	c7 45 fc ff ff ff ff 	mov    DWORD PTR [rbp-0x4],0xffffffff
  516eec:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  516ef0:	7f 05                	jg     516ef7
  516ef2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  516ef5:	eb 10                	jmp    516f07
  516ef7:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  516efa:	0f af 45 ec          	imul   eax,DWORD PTR [rbp-0x14]
  516efe:	c1 f8 06             	sar    eax,0x6
  516f01:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  516f04:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  516f07:	c9                   	leave
  516f08:	c3                   	ret
