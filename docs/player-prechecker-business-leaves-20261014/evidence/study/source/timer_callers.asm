
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dc310 <_ZN12KNpcTemplateD1Ev@@Base+0x3b66>:
  4dc310:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc314:	0f b6 80 44 01 00 00                            	movzx  eax,BYTE PTR [rax+0x144]
  4dc31b:	84 c0                                           	test   al,al
  4dc31d:	74 34                                           	je     4dc353 <_ZN12KNpcTemplateD1Ev@@Base+0x3ba9>
  4dc31f:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc323:	8b 80 b0 00 00 00                               	mov    eax,DWORD PTR [rax+0xb0]
  4dc329:	85 c0                                           	test   eax,eax
  4dc32b:	74 13                                           	je     4dc340 <_ZN12KNpcTemplateD1Ev@@Base+0x3b96>
  4dc32d:	48 8b 55 80                                     	mov    rdx,QWORD PTR [rbp-0x80]
  4dc331:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc335:	48 89 d6                                        	mov    rsi,rdx
  4dc338:	48 89 c7                                        	mov    rdi,rax
  4dc33b:	e8 d8 aa 00 00                                  	call   4e6e18 <_ZN12KNpcTemplateD1Ev@@Base+0xe66e>
  4dc340:	48 8b 55 80                                     	mov    rdx,QWORD PTR [rbp-0x80]
  4dc344:	48 8b 45 88                                     	mov    rax,QWORD PTR [rbp-0x78]
  4dc348:	48 89 d6                                        	mov    rsi,rdx
  4dc34b:	48 89 c7                                        	mov    rdi,rax
  4dc34e:	e8 55 ab 00 00                                  	call   4e6ea8 <_ZN12KNpcTemplateD1Ev@@Base+0xe6fe>
