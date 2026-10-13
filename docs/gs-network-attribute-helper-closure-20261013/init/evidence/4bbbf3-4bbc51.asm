
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004bbbf3 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x787>:
  4bbbf3:	48 8b 45 a8                                     	mov    rax,QWORD PTR [rbp-0x58]
  4bbbf7:	8b 40 0c                                        	mov    eax,DWORD PTR [rax+0xc]
  4bbbfa:	83 e8 01                                        	sub    eax,0x1
  4bbbfd:	48 63 d8                                        	movsxd rbx,eax
  4bbc00:	48 69 c3 d2 25 01 00                            	imul   rax,rbx,0x125d2
  4bbc07:	48 83 c0 01                                     	add    rax,0x1
  4bbc0b:	48 c1 e0 03                                     	shl    rax,0x3
  4bbc0f:	48 89 c7                                        	mov    rdi,rax
  4bbc12:	e8 e9 93 e9 00                                  	call   1355000 <_Znam@@Base>
  4bbc17:	49 89 c4                                        	mov    r12,rax
  4bbc1a:	4c 89 e0                                        	mov    rax,r12
  4bbc1d:	48 89 18                                        	mov    QWORD PTR [rax],rbx
  4bbc20:	4c 89 e0                                        	mov    rax,r12
  4bbc23:	4c 8d 68 08                                     	lea    r13,[rax+0x8]
  4bbc27:	4d 89 ef                                        	mov    r15,r13
  4bbc2a:	48 8d 43 ff                                     	lea    rax,[rbx-0x1]
  4bbc2e:	49 89 c6                                        	mov    r14,rax
  4bbc31:	eb 13                                           	jmp    4bbc46 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x7da>
  4bbc33:	4c 89 ff                                        	mov    rdi,r15
  4bbc36:	e8 d5 d3 01 00                                  	call   4d9010 <_ZN12KNpcTemplateD1Ev@@Base+0x866>
  4bbc3b:	49 81 c7 90 2e 09 00                            	add    r15,0x92e90
  4bbc42:	49 83 ee 01                                     	sub    r14,0x1
  4bbc46:	49 83 fe ff                                     	cmp    r14,0xffffffffffffffff
  4bbc4a:	0f 95 c0                                        	setne  al
  4bbc4d:	84 c0                                           	test   al,al
  4bbc4f:	75 e2                                           	jne    4bbc33 <_ZNSt6vectorIiSaIiEED1Ev@@Base+0x7c7>
