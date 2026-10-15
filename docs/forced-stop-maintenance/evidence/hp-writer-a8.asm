
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000060addb <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb847>:
  60addb:	83 7d 94 02          	cmp    DWORD PTR [rbp-0x6c],0x2
  60addf:	0f 85 29 02 00 00    	jne    60b00e <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xba7a>
  60ade5:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  60ade9:	79 4a                	jns    60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60adeb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60adef:	8b 80 a0 02 00 00    	mov    eax,DWORD PTR [rax+0x2a0]
  60adf5:	c1 f8 06             	sar    eax,0x6
  60adf8:	83 f8 03             	cmp    eax,0x3
  60adfb:	75 38                	jne    60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60adfd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae01:	8b 80 d4 05 00 00    	mov    eax,DWORD PTR [rax+0x5d4]
  60ae07:	89 c7                	mov    edi,eax
  60ae09:	e8 f2 9b ec ff       	call   4d4a00 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15986>
  60ae0e:	85 c0                	test   eax,eax
  60ae10:	0f 94 c0             	sete   al
  60ae13:	84 c0                	test   al,al
  60ae15:	74 1e                	je     60ae35 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb8a1>
  60ae17:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  60ae1b:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60ae22:	48 05 c0 01 00 00    	add    rax,0x1c0
  60ae28:	be 64 00 00 00       	mov    esi,0x64
  60ae2d:	48 89 c7             	mov    rdi,rax
  60ae30:	e8 5f 39 00 00       	call   60e794 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xf200>
