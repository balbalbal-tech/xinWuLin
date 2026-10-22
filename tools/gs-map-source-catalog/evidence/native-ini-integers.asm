
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000f58aae <_ZN17KStateChessConfigD1Ev@@Base+0x4be8>:
  f58aae:	55                   	push   rbp
  f58aaf:	48 89 e5             	mov    rbp,rsp
  f58ab2:	53                   	push   rbx
  f58ab3:	48 81 ec 48 01 00 00 	sub    rsp,0x148
  f58aba:	48 89 bd d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdi
  f58ac1:	48 89 b5 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rsi
  f58ac8:	48 89 95 c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rdx
  f58acf:	48 89 8d c0 fe ff ff 	mov    QWORD PTR [rbp-0x140],rcx
  f58ad6:	44 89 85 bc fe ff ff 	mov    DWORD PTR [rbp-0x144],r8d
  f58add:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f58ae4:	83 bd bc fe ff ff 00 	cmp    DWORD PTR [rbp-0x144],0x0
  f58aeb:	0f 8e a8 00 00 00    	jle    f58b99 <_ZN17KStateChessConfigD1Ev@@Base+0x4cd3>
  f58af1:	83 bd bc fe ff ff 10 	cmp    DWORD PTR [rbp-0x144],0x10
  f58af8:	0f 8f 9b 00 00 00    	jg     f58b99 <_ZN17KStateChessConfigD1Ev@@Base+0x4cd3>
  f58afe:	48 8d 8d e0 fe ff ff 	lea    rcx,[rbp-0x120]
  f58b05:	48 8b 95 c8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x138]
  f58b0c:	48 8b 9d d0 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x130]
  f58b13:	48 8b 85 d8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x128]
  f58b1a:	41 b8 00 01 00 00    	mov    r8d,0x100
  f58b20:	48 89 de             	mov    rsi,rbx
  f58b23:	48 89 c7             	mov    rdi,rax
  f58b26:	e8 e7 f0 ff ff       	call   f57c12 <_ZN17KStateChessConfigD1Ev@@Base+0x3d4c>
  f58b2b:	85 c0                	test   eax,eax
  f58b2d:	0f 95 c0             	setne  al
  f58b30:	84 c0                	test   al,al
  f58b32:	74 65                	je     f58b99 <_ZN17KStateChessConfigD1Ev@@Base+0x4cd3>
  f58b34:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f58b3b:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f58b3f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f58b42:	48 98                	cdqe
  f58b44:	48 c1 e0 02          	shl    rax,0x2
  f58b48:	48 89 c3             	mov    rbx,rax
  f58b4b:	48 03 9d c0 fe ff ff 	add    rbx,QWORD PTR [rbp-0x140]
  f58b52:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f58b56:	be 00 00 00 00       	mov    esi,0x0
  f58b5b:	48 89 c7             	mov    rdi,rax
  f58b5e:	e8 e5 93 00 00       	call   f61f48 <_ZN8KMemListD1Ev@@Base+0x1306>
  f58b63:	89 03                	mov    DWORD PTR [rbx],eax
  f58b65:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f58b69:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f58b6c:	3b 85 bc fe ff ff    	cmp    eax,DWORD PTR [rbp-0x144]
  f58b72:	7d 1c                	jge    f58b90 <_ZN17KStateChessConfigD1Ev@@Base+0x4cca>
  f58b74:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  f58b78:	be 2c 00 00 00       	mov    esi,0x2c
  f58b7d:	48 89 c7             	mov    rdi,rax
  f58b80:	e8 15 95 00 00       	call   f6209a <_ZN8KMemListD1Ev@@Base+0x1458>
  f58b85:	84 c0                	test   al,al
  f58b87:	74 07                	je     f58b90 <_ZN17KStateChessConfigD1Ev@@Base+0x4cca>
  f58b89:	b8 01 00 00 00       	mov    eax,0x1
  f58b8e:	eb 05                	jmp    f58b95 <_ZN17KStateChessConfigD1Ev@@Base+0x4ccf>
  f58b90:	b8 00 00 00 00       	mov    eax,0x0
  f58b95:	84 c0                	test   al,al
  f58b97:	75 a6                	jne    f58b3f <_ZN17KStateChessConfigD1Ev@@Base+0x4c79>
  f58b99:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f58b9c:	48 81 c4 48 01 00 00 	add    rsp,0x148
  f58ba3:	5b                   	pop    rbx
  f58ba4:	c9                   	leave
  f58ba5:	c3                   	ret
  f58ba6:	55                   	push   rbp
  f58ba7:	48 89 e5             	mov    rbp,rsp
  f58baa:	53                   	push   rbx
  f58bab:	48 81 ec d8 01 00 00 	sub    rsp,0x1d8
  f58bb2:	48 89 bd 48 fe ff ff 	mov    QWORD PTR [rbp-0x1b8],rdi
  f58bb9:	48 89 b5 40 fe ff ff 	mov    QWORD PTR [rbp-0x1c0],rsi
  f58bc0:	48 89 95 38 fe ff ff 	mov    QWORD PTR [rbp-0x1c8],rdx
  f58bc7:	48 89 8d 30 fe ff ff 	mov    QWORD PTR [rbp-0x1d0],rcx
  f58bce:	44 89 85 2c fe ff ff 	mov    DWORD PTR [rbp-0x1d4],r8d
  f58bd5:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  f58bdc:	83 bd 2c fe ff ff 00 	cmp    DWORD PTR [rbp-0x1d4],0x0
  f58be3:	0f 8e da 00 00 00    	jle    f58cc3 <_ZN17KStateChessConfigD1Ev@@Base+0x4dfd>
  f58be9:	83 bd 2c fe ff ff 10 	cmp    DWORD PTR [rbp-0x1d4],0x10
  f58bf0:	0f 8f cd 00 00 00    	jg     f58cc3 <_ZN17KStateChessConfigD1Ev@@Base+0x4dfd>
  f58bf6:	48 8d 8d 50 fe ff ff 	lea    rcx,[rbp-0x1b0]
  f58bfd:	48 8b 95 38 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x1c8]
  f58c04:	48 8b 9d 40 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x1c0]
  f58c0b:	48 8b 85 48 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1b8]
  f58c12:	41 b8 80 01 00 00    	mov    r8d,0x180
  f58c18:	48 89 de             	mov    rsi,rbx
  f58c1b:	48 89 c7             	mov    rdi,rax
  f58c1e:	e8 ef ef ff ff       	call   f57c12 <_ZN17KStateChessConfigD1Ev@@Base+0x3d4c>
  f58c23:	85 c0                	test   eax,eax
  f58c25:	0f 95 c0             	setne  al
  f58c28:	84 c0                	test   al,al
  f58c2a:	0f 84 93 00 00 00    	je     f58cc3 <_ZN17KStateChessConfigD1Ev@@Base+0x4dfd>
  f58c30:	48 8d 85 50 fe ff ff 	lea    rax,[rbp-0x1b0]
  f58c37:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f58c3b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f58c3f:	be 2c 00 00 00       	mov    esi,0x2c
  f58c44:	48 89 c7             	mov    rdi,rax
  f58c47:	e8 7c 29 4f ff       	call   44b5c8 <strchr@plt>
  f58c4c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f58c50:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f58c55:	74 07                	je     f58c5e <_ZN17KStateChessConfigD1Ev@@Base+0x4d98>
  f58c57:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f58c5b:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f58c5e:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f58c61:	48 98                	cdqe
  f58c63:	48 c1 e0 02          	shl    rax,0x2
  f58c67:	48 89 c3             	mov    rbx,rax
  f58c6a:	48 03 9d 30 fe ff ff 	add    rbx,QWORD PTR [rbp-0x1d0]
  f58c71:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f58c75:	48 89 c7             	mov    rdi,rax
  f58c78:	e8 cb 2a 4f ff       	call   44b748 <atol@plt>
  f58c7d:	89 03                	mov    DWORD PTR [rbx],eax
  f58c7f:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  f58c83:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f58c88:	74 0a                	je     f58c94 <_ZN17KStateChessConfigD1Ev@@Base+0x4dce>
  f58c8a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f58c8e:	48 83 c0 01          	add    rax,0x1
  f58c92:	eb 05                	jmp    f58c99 <_ZN17KStateChessConfigD1Ev@@Base+0x4dd3>
  f58c94:	b8 00 00 00 00       	mov    eax,0x0
  f58c99:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f58c9d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f58ca0:	3b 85 2c fe ff ff    	cmp    eax,DWORD PTR [rbp-0x1d4]
  f58ca6:	7d 0e                	jge    f58cb6 <_ZN17KStateChessConfigD1Ev@@Base+0x4df0>
  f58ca8:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f58cad:	74 07                	je     f58cb6 <_ZN17KStateChessConfigD1Ev@@Base+0x4df0>
  f58caf:	b8 01 00 00 00       	mov    eax,0x1
  f58cb4:	eb 05                	jmp    f58cbb <_ZN17KStateChessConfigD1Ev@@Base+0x4df5>
  f58cb6:	b8 00 00 00 00       	mov    eax,0x0
  f58cbb:	84 c0                	test   al,al
  f58cbd:	0f 85 78 ff ff ff    	jne    f58c3b <_ZN17KStateChessConfigD1Ev@@Base+0x4d75>
  f58cc3:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  f58cc6:	48 81 c4 d8 01 00 00 	add    rsp,0x1d8
  f58ccd:	5b                   	pop    rbx
  f58cce:	c9                   	leave
  f58ccf:	c3                   	ret
