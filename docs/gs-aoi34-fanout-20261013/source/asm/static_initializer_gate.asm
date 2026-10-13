
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004b3dbb:
  4b3dbb:	55                   	push   rbp
  4b3dbc:	48 89 e5             	mov    rbp,rsp
  4b3dbf:	41 56                	push   r14
  4b3dc1:	41 55                	push   r13
  4b3dc3:	41 54                	push   r12
  4b3dc5:	53                   	push   rbx
  4b3dc6:	48 81 ec 10 01 00 00 	sub    rsp,0x110
  4b3dcd:	89 bd dc fe ff ff    	mov    DWORD PTR [rbp-0x124],edi
  4b3dd3:	89 b5 d8 fe ff ff    	mov    DWORD PTR [rbp-0x128],esi
  4b3dd9:	83 bd dc fe ff ff 01 	cmp    DWORD PTR [rbp-0x124],0x1
  4b3de0:	0f 85 5f 5e 00 00    	jne    4b9c45
  4b3de6:	81 bd d8 fe ff ff ff 	cmp    DWORD PTR [rbp-0x128],0xffff
  4b3ded:	ff 00 00 
  4b3df0:	0f 85 4f 5e 00 00    	jne    4b9c45
