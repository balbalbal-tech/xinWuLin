
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f6297a <_ZN8KMemListD1Ev@@Base+0x1d38>:
  f6297a:	55                                              	push   rbp
  f6297b:	48 89 e5                                        	mov    rbp,rsp
  f6297e:	48 83 ec 10                                     	sub    rsp,0x10
  f62982:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  f62986:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  f6298a:	48 83 c0 10                                     	add    rax,0x10
  f6298e:	be 00 00 00 00                                  	mov    esi,0x0
  f62993:	48 89 c7                                        	mov    rdi,rax
  f62996:	e8 ad 8b 4e ff                                  	call   44b548 <gettimeofday@plt>
  f6299b:	c9                                              	leave
  f6299c:	c3                                              	ret
