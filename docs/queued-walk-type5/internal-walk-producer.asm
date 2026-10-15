
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000566dbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x354f0>:
  566dbe:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dc2:	8b 58 70             	mov    ebx,DWORD PTR [rax+0x70]
  566dc5:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  566dc8:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  566dcb:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  566dcf:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  566dd6:	00 
  566dd7:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  566dde:	00 
  566ddf:	c7 04 24 00 00 00 00 	mov    DWORD PTR [rsp],0x0
  566de6:	41 b9 00 00 00 00    	mov    r9d,0x0
  566dec:	41 89 d8             	mov    r8d,ebx
  566def:	be 02 00 00 00       	mov    esi,0x2
  566df4:	48 89 c7             	mov    rdi,rax
  566df7:	e8 56 5c 04 00       	call   5aca52 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7b184>
  566dfc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  566dff:	48 83 c4 68          	add    rsp,0x68
  566e03:	5b                   	pop    rbx
  566e04:	c9                   	leave
  566e05:	c3                   	ret
