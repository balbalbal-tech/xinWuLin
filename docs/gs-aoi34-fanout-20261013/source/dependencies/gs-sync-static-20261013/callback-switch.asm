
/workspace/scratch/82170c2f696a/gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000676a4f:
  676a4f:	83 bd f4 ef ff ff 41 	cmp    DWORD PTR [rbp-0x100c],0x41
  676a56:	0f 87 b1 45 00 00    	ja     67b00d
  676a5c:	8b 85 f4 ef ff ff    	mov    eax,DWORD PTR [rbp-0x100c]
  676a62:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  676a69:	00 
  676a6a:	48 8d 05 cf 6d d3 00 	lea    rax,[rip+0xd36dcf]        # 13ad840
  676a71:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  676a74:	48 63 d0             	movsxd rdx,eax
  676a77:	48 8d 05 c2 6d d3 00 	lea    rax,[rip+0xd36dc2]        # 13ad840
  676a7e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  676a82:	ff e0                	jmp    rax
  676a84:	48 8b 85 e0 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1020]
  676a8b:	89 c2                	mov    edx,eax
  676a8d:	48 8b 85 e8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1018]
  676a94:	48 89 c6             	mov    rsi,rax
  676a97:	48 8b 05 2a 7a 81 01 	mov    rax,QWORD PTR [rip+0x1817a2a]        # 1e8e4c8
  676a9e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  676aa2:	e8 29 61 e5 ff       	call   4ccbd0
  676aa7:	c7 85 84 fb ff ff 01 	mov    DWORD PTR [rbp-0x47c],0x1
  676aae:	00 00 00 
  676ab1:	e9 e4 46 00 00       	jmp    67b19a
  676ab6:	48 8b 95 e0 ef ff ff 	mov    rdx,QWORD PTR [rbp-0x1020]
  676abd:	48 8b 8d e8 ef ff ff 	mov    rcx,QWORD PTR [rbp-0x1018]
  676ac4:	48 8b 85 f8 ef ff ff 	mov    rax,QWORD PTR [rbp-0x1008]
  676acb:	48 89 ce             	mov    rsi,rcx
  676ace:	48 89 c7             	mov    rdi,rax
  676ad1:	e8 f2 46 00 00       	call   67b1c8
  676ad6:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  676adc:	e9 b9 46 00 00       	jmp    67b19a
