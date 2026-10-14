
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc2f0 <_ZN12KNpcTemplateD1Ev@@Base+0x3b46>:
  4dc2f0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc2f4:	48 89 c7             	mov    rdi,rax
  4dc2f7:	e8 c4 af 00 00       	call   4e72c0 <_ZN12KNpcTemplateD1Ev@@Base+0xeb16>
  4dc2fc:	e8 c6 e0 fd ff       	call   4ba3c7 <Decrypt@@Base+0xcbf8>
  4dc301:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4dc305:	48 89 d6             	mov    rsi,rdx
  4dc308:	48 89 c7             	mov    rdi,rax
  4dc30b:	e8 5a a7 50 00       	call   9e6a6a <_ZN9KChatCtrlD1Ev@@Base+0x28e>
  4dc310:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4dc314:	0f b6 80 44 01 00 00 	movzx  eax,BYTE PTR [rax+0x144]
  4dc31b:	84 c0                	test   al,al
  4dc31d:	74 34                	je     4dc353 <_ZN12KNpcTemplateD1Ev@@Base+0x3ba9>
