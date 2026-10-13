
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b9eee <Decrypt@@Base+0xc71f>:
  4b9eee:	55                                              	push   rbp
  4b9eef:	48 89 e5                                        	mov    rbp,rsp
  4b9ef2:	48 89 7d f8                                     	mov    QWORD PTR [rbp-0x8],rdi
  4b9ef6:	48 8b 45 f8                                     	mov    rax,QWORD PTR [rbp-0x8]
  4b9efa:	8b 80 38 01 00 00                               	mov    eax,DWORD PTR [rax+0x138]
  4b9f00:	25 00 02 00 00                                  	and    eax,0x200
  4b9f05:	c9                                              	leave
  4b9f06:	c3                                              	ret
