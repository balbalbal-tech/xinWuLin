
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000668b88:
  668b88:	55                   	push   rbp
  668b89:	48 89 e5             	mov    rbp,rsp
  668b8c:	48 83 ec 40          	sub    rsp,0x40
  668b90:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  668b94:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  668b97:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  668b9b:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  668b9e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668ba2:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  668ba6:	48 8b 05 1b 59 82 01 	mov    rax,QWORD PTR [rip+0x182591b]        # 1e8e4c8
  668bad:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  668bb4:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  668bb7:	89 d6                	mov    esi,edx
  668bb9:	48 89 c7             	mov    rdi,rax
  668bbc:	e8 7b c3 e6 ff       	call   4d4f3c
  668bc1:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  668bc5:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  668bca:	0f 84 d1 01 00 00    	je     668da1
  668bd0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668bd4:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  668bd8:	0f b6 c0             	movzx  eax,al
  668bdb:	83 f8 0c             	cmp    eax,0xc
  668bde:	0f 87 be 01 00 00    	ja     668da2
  668be4:	89 c0                	mov    eax,eax
  668be6:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  668bed:	00 
  668bee:	48 8d 05 0b 27 d4 00 	lea    rax,[rip+0xd4270b]        # 13ab300
  668bf5:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  668bf8:	48 63 d0             	movsxd rdx,eax
  668bfb:	48 8d 05 fe 26 d4 00 	lea    rax,[rip+0xd426fe]        # 13ab300
  668c02:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  668c06:	ff e0                	jmp    rax
  668c08:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  668c0c:	48 05 28 5f 00 00    	add    rax,0x5f28
  668c12:	48 89 c7             	mov    rdi,rax
  668c15:	e8 5e 16 ed ff       	call   53a278
  668c1a:	e9 83 01 00 00       	jmp    668da2
  668c1f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  668c23:	48 05 28 5f 00 00    	add    rax,0x5f28
  668c29:	48 89 c7             	mov    rdi,rax
  668c2c:	e8 83 17 ed ff       	call   53a3b4
  668c31:	e9 6c 01 00 00       	jmp    668da2
  668c36:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  668c3a:	48 05 28 5f 00 00    	add    rax,0x5f28
  668c40:	48 89 c7             	mov    rdi,rax
  668c43:	e8 ae 18 ed ff       	call   53a4f6
  668c48:	e9 55 01 00 00       	jmp    668da2
  668c4d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668c51:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  668c55:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  668c59:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668c5c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668c60:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668c67:	89 c6                	mov    esi,eax
  668c69:	48 89 d7             	mov    rdi,rdx
  668c6c:	e8 21 20 ed ff       	call   53ac92
  668c71:	e9 2c 01 00 00       	jmp    668da2
  668c76:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  668c7a:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  668c7e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  668c82:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668c85:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668c89:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668c90:	89 c6                	mov    esi,eax
  668c92:	48 89 d7             	mov    rdi,rdx
  668c95:	e8 c2 20 ed ff       	call   53ad5c
  668c9a:	e9 03 01 00 00       	jmp    668da2
  668c9f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  668ca3:	48 05 28 5f 00 00    	add    rax,0x5f28
  668ca9:	be 00 00 00 00       	mov    esi,0x0
  668cae:	48 89 c7             	mov    rdi,rax
  668cb1:	e8 86 17 ed ff       	call   53a43c
  668cb6:	e9 e7 00 00 00       	jmp    668da2
  668cbb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668cbf:	8b 50 06             	mov    edx,DWORD PTR [rax+0x6]
  668cc2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668cc6:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668cc9:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  668ccd:	48 81 c1 28 5f 00 00 	add    rcx,0x5f28
  668cd4:	89 c6                	mov    esi,eax
  668cd6:	48 89 cf             	mov    rdi,rcx
  668cd9:	e8 0a 19 ed ff       	call   53a5e8
  668cde:	e9 bf 00 00 00       	jmp    668da2
  668ce3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668ce7:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668cea:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668cee:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668cf5:	89 c6                	mov    esi,eax
  668cf7:	48 89 d7             	mov    rdi,rdx
  668cfa:	e8 8b 1e ed ff       	call   53ab8a
  668cff:	e9 9e 00 00 00       	jmp    668da2
  668d04:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d08:	8b 50 06             	mov    edx,DWORD PTR [rax+0x6]
  668d0b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d0f:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668d12:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  668d16:	48 81 c1 28 5f 00 00 	add    rcx,0x5f28
  668d1d:	89 c6                	mov    esi,eax
  668d1f:	48 89 cf             	mov    rdi,rcx
  668d22:	e8 d1 1b ed ff       	call   53a8f8
  668d27:	eb 79                	jmp    668da2
  668d29:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d2d:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  668d30:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668d34:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668d3b:	89 c6                	mov    esi,eax
  668d3d:	48 89 d7             	mov    rdi,rdx
  668d40:	e8 e9 22 ed ff       	call   53b02e
  668d45:	eb 5b                	jmp    668da2
  668d47:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d4b:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  668d4e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668d52:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668d59:	89 c6                	mov    esi,eax
  668d5b:	48 89 d7             	mov    rdi,rdx
  668d5e:	e8 2d 24 ed ff       	call   53b190
  668d63:	eb 3d                	jmp    668da2
  668d65:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d69:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  668d6c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668d70:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668d77:	89 c6                	mov    esi,eax
  668d79:	48 89 d7             	mov    rdi,rdx
  668d7c:	e8 a9 24 ed ff       	call   53b22a
  668d81:	eb 1f                	jmp    668da2
  668d83:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  668d87:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  668d8a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  668d8e:	48 81 c2 28 5f 00 00 	add    rdx,0x5f28
  668d95:	89 c6                	mov    esi,eax
  668d97:	48 89 d7             	mov    rdi,rdx
  668d9a:	e8 e9 24 ed ff       	call   53b288
  668d9f:	eb 01                	jmp    668da2
  668da1:	90                   	nop
  668da2:	c9                   	leave
  668da3:	c3                   	ret
