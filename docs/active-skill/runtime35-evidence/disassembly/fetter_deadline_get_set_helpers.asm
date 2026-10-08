
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000735c82 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x60ae>:
  735c82:	55                   	push   rbp
  735c83:	48 89 e5             	mov    rbp,rsp
  735c86:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735c8a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  735c8d:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  735c90:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735c93:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735c97:	48 63 d2             	movsxd rdx,edx
  735c9a:	48 8d 8a 28 03 00 00 	lea    rcx,[rdx+0x328]
  735ca1:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  735ca4:	89 54 88 08          	mov    DWORD PTR [rax+rcx*4+0x8],edx
  735ca8:	c9                   	leave
  735ca9:	c3                   	ret
  735caa:	55                   	push   rbp
  735cab:	48 89 e5             	mov    rbp,rsp
  735cae:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735cb2:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  735cb5:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735cb8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735cbc:	48 63 d2             	movsxd rdx,edx
  735cbf:	48 81 c2 28 03 00 00 	add    rdx,0x328
  735cc6:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  735cca:	c9                   	leave
  735ccb:	c3                   	ret
