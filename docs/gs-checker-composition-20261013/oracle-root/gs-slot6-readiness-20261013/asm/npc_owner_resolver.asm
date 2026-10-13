
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>:
  5ffb94:	55                                              	push   rbp
  5ffb95:	48 89 e5                                        	mov    rbp,rsp
  5ffb98:	48 83 ec 10                                     	sub    rsp,0x10
  5ffb9c:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  5ffba0:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5ffba4:	48 89 c7                                        	mov    rdi,rax
  5ffba7:	e8 42 a3 eb ff                                  	call   4b9eee <Decrypt@@Base+0xc71f>
  5ffbac:	85 c0                                           	test   eax,eax
  5ffbae:	0f 95 c0                                        	setne  al
  5ffbb1:	84 c0                                           	test   al,al
  5ffbb3:	74 24                                           	je     5ffbd9 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x645>
  5ffbb5:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  5ffbb9:	8b 90 3c 01 00 00                               	mov    edx,DWORD PTR [rax+0x13c]
  5ffbbf:	48 8b 05 02 e9 88 01                            	mov    rax,QWORD PTR [rip+0x188e902]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  5ffbc6:	48 8b 80 e0 a9 12 00                            	mov    rax,QWORD PTR [rax+0x12a9e0]
  5ffbcd:	89 d6                                           	mov    esi,edx
  5ffbcf:	48 89 c7                                        	mov    rdi,rax
  5ffbd2:	e8 65 53 ed ff                                  	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  5ffbd7:	eb 05                                           	jmp    5ffbde <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x64a>
  5ffbd9:	b8 00 00 00 00                                  	mov    eax,0x0
  5ffbde:	c9                                              	leave
  5ffbdf:	c3                                              	ret
