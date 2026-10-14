
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc7a0 <_ZN12KNpcTemplateD1Ev@@Base+0x3ff6>:
  4dc7a0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7a4:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7aa:	85 c0                	test   eax,eax
  4dc7ac:	7e 38                	jle    4dc7e6 <_ZN12KNpcTemplateD1Ev@@Base+0x403c>
  4dc7ae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7b2:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7b8:	8d 50 ff             	lea    edx,[rax-0x1]
  4dc7bb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7bf:	89 90 1c 73 08 00    	mov    DWORD PTR [rax+0x8731c],edx
  4dc7c5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7c9:	8b 80 1c 73 08 00    	mov    eax,DWORD PTR [rax+0x8731c]
  4dc7cf:	85 c0                	test   eax,eax
  4dc7d1:	75 13                	jne    4dc7e6 <_ZN12KNpcTemplateD1Ev@@Base+0x403c>
  4dc7d3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7d7:	c7 80 fc 02 00 00 ff 	mov    DWORD PTR [rax+0x2fc],0xffffffff
  4dc7de:	ff ff ff 
  4dc7e1:	e9 ba 06 00 00       	jmp    4dcea0 <_ZN12KNpcTemplateD1Ev@@Base+0x46f6>
  4dc7e6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc7ea:	48 05 f0 5c 00 00    	add    rax,0x5cf0
  4dc7f0:	48 89 c7             	mov    rdi,rax
  4dc7f3:	e8 56 2f 05 00       	call   52f74e <_ZN15KPlayerEventManD1Ev@@Base+0x1f6f8>
