
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6295a <_ZN8KMemListD1Ev@@Base+0x1d18>:
  f6295a:	55                                              	push   rbp
  f6295b:	48 89 e5                                        	mov    rbp,rsp
  f6295e:	48 83 ec 10                                     	sub    rsp,0x10
  f62962:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  f62966:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  f6296a:	be 00 00 00 00                                  	mov    esi,0x0
  f6296f:	48 89 c7                                        	mov    rdi,rax
  f62972:	e8 d1 8b 4e ff                                  	call   44b548 <gettimeofday@plt>
  f62977:	c9                                              	leave
  f62978:	c3                                              	ret
