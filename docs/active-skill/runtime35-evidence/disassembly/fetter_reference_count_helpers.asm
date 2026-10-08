
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

0000000000735a9e <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5eca>:
  735a9e:	55                   	push   rbp
  735a9f:	48 89 e5             	mov    rbp,rsp
  735aa2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735aa6:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  735aa9:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  735aac:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  735ab0:	48 63 c8             	movsxd rcx,eax
  735ab3:	48 81 c1 04 03 00 00 	add    rcx,0x304
  735aba:	8b 54 8a 08          	mov    edx,DWORD PTR [rdx+rcx*4+0x8]
  735abe:	8d 4a 01             	lea    ecx,[rdx+0x1]
  735ac1:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  735ac5:	48 98                	cdqe
  735ac7:	48 05 04 03 00 00    	add    rax,0x304
  735acd:	89 4c 82 08          	mov    DWORD PTR [rdx+rax*4+0x8],ecx
  735ad1:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735ad4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735ad8:	48 63 d2             	movsxd rdx,edx
  735adb:	48 81 c2 04 03 00 00 	add    rdx,0x304
  735ae2:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  735ae6:	85 c0                	test   eax,eax
  735ae8:	7f 19                	jg     735b03 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5f2f>
  735aea:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735aed:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735af1:	48 63 d2             	movsxd rdx,edx
  735af4:	48 81 c2 04 03 00 00 	add    rdx,0x304
  735afb:	c7 44 90 08 01 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x1
  735b02:	00 
  735b03:	c9                   	leave
  735b04:	c3                   	ret
  735b05:	90                   	nop
  735b06:	55                   	push   rbp
  735b07:	48 89 e5             	mov    rbp,rsp
  735b0a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735b0e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  735b11:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  735b14:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  735b18:	48 63 c8             	movsxd rcx,eax
  735b1b:	48 81 c1 04 03 00 00 	add    rcx,0x304
  735b22:	8b 54 8a 08          	mov    edx,DWORD PTR [rdx+rcx*4+0x8]
  735b26:	8d 4a ff             	lea    ecx,[rdx-0x1]
  735b29:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  735b2d:	48 98                	cdqe
  735b2f:	48 05 04 03 00 00    	add    rax,0x304
  735b35:	89 4c 82 08          	mov    DWORD PTR [rdx+rax*4+0x8],ecx
  735b39:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735b3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735b40:	48 63 d2             	movsxd rdx,edx
  735b43:	48 81 c2 04 03 00 00 	add    rdx,0x304
  735b4a:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  735b4e:	85 c0                	test   eax,eax
  735b50:	79 19                	jns    735b6b <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x5f97>
  735b52:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735b55:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735b59:	48 63 d2             	movsxd rdx,edx
  735b5c:	48 81 c2 04 03 00 00 	add    rdx,0x304
  735b63:	c7 44 90 08 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x8],0x0
  735b6a:	00 
  735b6b:	c9                   	leave
  735b6c:	c3                   	ret
  735b6d:	90                   	nop
  735b6e:	55                   	push   rbp
  735b6f:	48 89 e5             	mov    rbp,rsp
  735b72:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  735b76:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  735b79:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  735b7c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735b80:	48 63 d2             	movsxd rdx,edx
  735b83:	48 81 c2 04 03 00 00 	add    rdx,0x304
  735b8a:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  735b8e:	c9                   	leave
  735b8f:	c3                   	ret
