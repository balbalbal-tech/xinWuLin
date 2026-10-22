
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000045220e <_ZN6KMutexD1Ev@@Base-0x94fe>:
  45220e:	55                   	push   rbp
  45220f:	48 89 e5             	mov    rbp,rsp
  452212:	41 54                	push   r12
  452214:	53                   	push   rbx
  452215:	48 81 ec e0 24 00 00 	sub    rsp,0x24e0
  45221c:	48 89 bd 38 db ff ff 	mov    QWORD PTR [rbp-0x24c8],rdi
  452223:	48 8b 85 38 db ff ff 	mov    rax,QWORD PTR [rbp-0x24c8]
  45222a:	c7 40 7c 01 00 00 00 	mov    DWORD PTR [rax+0x7c],0x1
  452231:	be 01 00 00 00       	mov    esi,0x1
  452236:	bf 00 00 00 00       	mov    edi,0x0
  45223b:	e8 76 3c b0 00       	call   f55eb6 <_ZN17KStateChessConfigD1Ev@@Base+0x1ff0>
  452240:	bf 82 6b 35 01       	mov    edi,0x1356b82
  452245:	e8 59 3d b0 00       	call   f55fa3 <_ZN17KStateChessConfigD1Ev@@Base+0x20dd>
  45224a:	ba 01 00 00 00       	mov    edx,0x1
  45224f:	be 84 6b 35 01       	mov    esi,0x1356b84
  452254:	bf 8c 6b 35 01       	mov    edi,0x1356b8c
  452259:	e8 b0 36 b0 00       	call   f5590e <_ZN17KStateChessConfigD1Ev@@Base+0x1a48>
  45225e:	bf 00 00 00 00       	mov    edi,0x0
  452263:	e8 94 36 b0 00       	call   f558fc <_ZN17KStateChessConfigD1Ev@@Base+0x1a36>
