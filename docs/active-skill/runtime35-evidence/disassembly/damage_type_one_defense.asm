
/workspace/scratch/82170c2f696a/inputs/original-gs-static-20261006/SO2GameSvrD.unpacked:     file format elf64-x86-64


Disassembly of section .text:

00000000005c9a48 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9817a>:
  5c9a48:	83 bd ec fc ff ff 01 	cmp    DWORD PTR [rbp-0x314],0x1
  5c9a4f:	0f 85 c7 00 00 00    	jne    5c9b1c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x9824e>
  5c9a55:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9a5c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9a62:	be 1a 00 00 00       	mov    esi,0x1a
  5c9a67:	48 89 c7             	mov    rdi,rax
  5c9a6a:	e8 cb ad f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c9a6f:	89 c3                	mov    ebx,eax
  5c9a71:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5c9a78:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9a7e:	be d1 00 00 00       	mov    esi,0xd1
  5c9a83:	48 89 c7             	mov    rdi,rax
  5c9a86:	e8 af ad f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c9a8b:	ba 64 00 00 00       	mov    edx,0x64
  5c9a90:	89 d1                	mov    ecx,edx
  5c9a92:	29 c1                	sub    ecx,eax
  5c9a94:	89 c8                	mov    eax,ecx
  5c9a96:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c9a9c:	2b 85 fc fd ff ff    	sub    eax,DWORD PTR [rbp-0x204]
  5c9aa2:	89 d9                	mov    ecx,ebx
  5c9aa4:	0f af c8             	imul   ecx,eax
  5c9aa7:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5c9aac:	89 c8                	mov    eax,ecx
  5c9aae:	f7 ea                	imul   edx
  5c9ab0:	c1 fa 05             	sar    edx,0x5
  5c9ab3:	89 c8                	mov    eax,ecx
  5c9ab5:	c1 f8 1f             	sar    eax,0x1f
  5c9ab8:	89 d1                	mov    ecx,edx
  5c9aba:	29 c1                	sub    ecx,eax
  5c9abc:	89 c8                	mov    eax,ecx
  5c9abe:	89 85 f4 fd ff ff    	mov    DWORD PTR [rbp-0x20c],eax
  5c9ac4:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5c9acb:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c9ad1:	be 9d 00 00 00       	mov    esi,0x9d
  5c9ad6:	48 89 c7             	mov    rdi,rax
  5c9ad9:	e8 5c ad f0 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  5c9ade:	89 c2                	mov    edx,eax
  5c9ae0:	0f af 95 8c fd ff ff 	imul   edx,DWORD PTR [rbp-0x274]
  5c9ae7:	b8 64 00 00 00       	mov    eax,0x64
  5c9aec:	2b 85 f8 fd ff ff    	sub    eax,DWORD PTR [rbp-0x208]
  5c9af2:	2b 85 fc fd ff ff    	sub    eax,DWORD PTR [rbp-0x204]
  5c9af8:	89 d1                	mov    ecx,edx
  5c9afa:	0f af c8             	imul   ecx,eax
  5c9afd:	ba ad 8b db 68       	mov    edx,0x68db8bad
  5c9b02:	89 c8                	mov    eax,ecx
  5c9b04:	f7 ea                	imul   edx
  5c9b06:	c1 fa 0c             	sar    edx,0xc
  5c9b09:	89 c8                	mov    eax,ecx
  5c9b0b:	c1 f8 1f             	sar    eax,0x1f
  5c9b0e:	89 d1                	mov    ecx,edx
  5c9b10:	29 c1                	sub    ecx,eax
  5c9b12:	89 c8                	mov    eax,ecx
  5c9b14:	01 85 f4 fd ff ff    	add    DWORD PTR [rbp-0x20c],eax
  5c9b1a:	eb 0a                	jmp    5c9b26 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x98258>
  5c9b1c:	c7 85 f4 fd ff ff 00 	mov    DWORD PTR [rbp-0x20c],0x0
  5c9b23:	00 00 00 
