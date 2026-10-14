
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e82c5 <_ZN12KSubWorldSetD1Ev@@Base+0x15af>:
  6e82c5:	e8 0e 2b d6 ff                                  	call   44add8 <clock@plt>
  6e82ca:	2b 45 b4                                        	sub    eax,DWORD PTR [rbp-0x4c]
  6e82cd:	89 45 8c                                        	mov    DWORD PTR [rbp-0x74],eax
  6e82d0:	48 8b 05 69 4f 7a 01                            	mov    rax,QWORD PTR [rip+0x17a4f69]        # 1e8d240 <nActiveRegionCount@@Base-0x924060>
  6e82d7:	c7 00 00 00 00 00                               	mov    DWORD PTR [rax],0x0
  6e82dd:	c7 45 dc 00 00 00 00                            	mov    DWORD PTR [rbp-0x24],0x0
  6e82e4:	e9 ad 00 00 00                                  	jmp    6e8396 <_ZN12KSubWorldSetD1Ev@@Base+0x1680>
  6e82e9:	48 8b 85 78 fd ff ff                            	mov    rax,QWORD PTR [rbp-0x288]
  6e82f0:	48 8b 10                                        	mov    rdx,QWORD PTR [rax]
  6e82f3:	8b 45 dc                                        	mov    eax,DWORD PTR [rbp-0x24]
  6e82f6:	48 98                                           	cdqe
  6e82f8:	48 69 c0 70 0c 00 00                            	imul   rax,rax,0xc70
  6e82ff:	48 8d 04 02                                     	lea    rax,[rdx+rax*1]
  6e8303:	48 89 c7                                        	mov    rdi,rax
  6e8306:	e8 57 14 ff ff                                  	call   6d9762 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0xf458>
