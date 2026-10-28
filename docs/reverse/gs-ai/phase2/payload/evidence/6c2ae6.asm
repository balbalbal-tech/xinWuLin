
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006c2ae6:
  6c2ae6:	55                   	push   rbp
  6c2ae7:	48 89 e5             	mov    rbp,rsp
  6c2aea:	53                   	push   rbx
  6c2aeb:	48 81 ec b8 00 00 00 	sub    rsp,0xb8
  6c2af2:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  6c2af6:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  6c2afa:	48 89 55 88          	mov    QWORD PTR [rbp-0x78],rdx
  6c2afe:	89 4d 84             	mov    DWORD PTR [rbp-0x7c],ecx
  6c2b01:	44 89 45 80          	mov    DWORD PTR [rbp-0x80],r8d
  6c2b05:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  6c2b0a:	0f 84 fb 06 00 00    	je     6c320b
  6c2b10:	48 83 7d 88 00       	cmp    QWORD PTR [rbp-0x78],0x0
  6c2b15:	0f 84 f3 06 00 00    	je     6c320e
  6c2b1b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6c2b1f:	8b 80 84 0b 00 00    	mov    eax,DWORD PTR [rax+0xb84]
  6c2b25:	85 c0                	test   eax,eax
  6c2b27:	0f 84 e4 06 00 00    	je     6c3211
  6c2b2d:	83 7d 84 00          	cmp    DWORD PTR [rbp-0x7c],0x0
  6c2b31:	75 24                	jne    6c2b57
  6c2b33:	83 7d 80 00          	cmp    DWORD PTR [rbp-0x80],0x0
  6c2b37:	75 1e                	jne    6c2b57
  6c2b39:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6c2b3d:	8b 80 84 0b 00 00    	mov    eax,DWORD PTR [rax+0xb84]
  6c2b43:	85 c0                	test   eax,eax
  6c2b45:	0f 84 c9 06 00 00    	je     6c3214
  6c2b4b:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  6c2b52:	e9 ac 00 00 00       	jmp    6c2c03
  6c2b57:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6c2b5a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2b5e:	89 d6                	mov    esi,edx
  6c2b60:	48 89 c7             	mov    rdi,rax
  6c2b63:	e8 a6 48 f1 ff       	call   5d740e
  6c2b68:	85 c0                	test   eax,eax
  6c2b6a:	74 21                	je     6c2b8d
  6c2b6c:	83 7d 80 00          	cmp    DWORD PTR [rbp-0x80],0x0
  6c2b70:	7e 1b                	jle    6c2b8d
  6c2b72:	8b 4d 84             	mov    ecx,DWORD PTR [rbp-0x7c]
  6c2b75:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2b79:	ba 01 00 00 00       	mov    edx,0x1
  6c2b7e:	89 ce                	mov    esi,ecx
  6c2b80:	48 89 c7             	mov    rdi,rax
  6c2b83:	e8 30 46 f1 ff       	call   5d71b8
  6c2b88:	3b 45 80             	cmp    eax,DWORD PTR [rbp-0x80]
  6c2b8b:	7d 07                	jge    6c2b94
  6c2b8d:	b8 01 00 00 00       	mov    eax,0x1
  6c2b92:	eb 05                	jmp    6c2b99
  6c2b94:	b8 00 00 00 00       	mov    eax,0x0
  6c2b99:	84 c0                	test   al,al
  6c2b9b:	0f 85 76 06 00 00    	jne    6c3217
  6c2ba1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2ba5:	48 05 e8 02 00 00    	add    rax,0x2e8
  6c2bab:	48 89 c7             	mov    rdi,rax
  6c2bae:	e8 cb 0c e3 ff       	call   4f387e
  6c2bb3:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6c2bb7:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  6c2bba:	c1 e0 10             	shl    eax,0x10
  6c2bbd:	03 45 80             	add    eax,DWORD PTR [rbp-0x80]
  6c2bc0:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  6c2bc3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2bc7:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c2bce:	48 8d 45 c8          	lea    rax,[rbp-0x38]
  6c2bd2:	48 89 c6             	mov    rsi,rax
  6c2bd5:	48 89 d7             	mov    rdi,rdx
  6c2bd8:	e8 7b 0c e3 ff       	call   4f3858
  6c2bdd:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6c2be1:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  6c2be5:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c2be9:	48 89 d6             	mov    rsi,rdx
  6c2bec:	48 89 c7             	mov    rdi,rax
  6c2bef:	e8 10 0e e3 ff       	call   4f3a04
  6c2bf4:	84 c0                	test   al,al
  6c2bf6:	0f 85 1e 06 00 00    	jne    6c321a
  6c2bfc:	c7 45 d0 01 00 00 00 	mov    DWORD PTR [rbp-0x30],0x1
  6c2c03:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  6c2c0a:	e9 c9 01 00 00       	jmp    6c2dd8
  6c2c0f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2c13:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2c1a:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2c1d:	48 98                	cdqe
  6c2c1f:	48 c1 e0 03          	shl    rax,0x3
  6c2c23:	48 89 c1             	mov    rcx,rax
  6c2c26:	48 c1 e1 04          	shl    rcx,0x4
  6c2c2a:	48 89 cb             	mov    rbx,rcx
  6c2c2d:	48 29 c3             	sub    rbx,rax
  6c2c30:	48 89 d8             	mov    rax,rbx
  6c2c33:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2c37:	8b 00                	mov    eax,DWORD PTR [rax]
  6c2c39:	3b 45 d0             	cmp    eax,DWORD PTR [rbp-0x30]
  6c2c3c:	0f 85 91 01 00 00    	jne    6c2dd3
  6c2c42:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6c2c49:	eb 61                	jmp    6c2cac
  6c2c4b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2c4e:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6c2c52:	48 98                	cdqe
  6c2c54:	0f b6 94 02 88 0b 00 	movzx  edx,BYTE PTR [rdx+rax*1+0xb88]
  6c2c5b:	00 
  6c2c5c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2c60:	48 8b 80 20 03 00 00 	mov    rax,QWORD PTR [rax+0x320]
  6c2c67:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  6c2c6a:	48 63 c9             	movsxd rcx,ecx
  6c2c6d:	48 c1 e1 02          	shl    rcx,0x2
  6c2c71:	48 8d 0c 08          	lea    rcx,[rax+rcx*1]
  6c2c75:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2c78:	48 98                	cdqe
  6c2c7a:	0f b6 04 01          	movzx  eax,BYTE PTR [rcx+rax*1]
  6c2c7e:	89 d1                	mov    ecx,edx
  6c2c80:	21 c1                	and    ecx,eax
  6c2c82:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2c86:	48 8b 80 20 03 00 00 	mov    rax,QWORD PTR [rax+0x320]
  6c2c8d:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c2c90:	48 63 d2             	movsxd rdx,edx
  6c2c93:	48 c1 e2 02          	shl    rdx,0x2
  6c2c97:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c2c9b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2c9e:	48 98                	cdqe
  6c2ca0:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6c2ca4:	38 c1                	cmp    cl,al
  6c2ca6:	75 11                	jne    6c2cb9
  6c2ca8:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6c2cac:	83 7d e4 03          	cmp    DWORD PTR [rbp-0x1c],0x3
  6c2cb0:	0f 9e c0             	setle  al
  6c2cb3:	84 c0                	test   al,al
  6c2cb5:	75 94                	jne    6c2c4b
  6c2cb7:	eb 01                	jmp    6c2cba
  6c2cb9:	90                   	nop
  6c2cba:	83 7d e4 03          	cmp    DWORD PTR [rbp-0x1c],0x3
  6c2cbe:	0f 8e 10 01 00 00    	jle    6c2dd4
  6c2cc4:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6c2cc8:	0f 84 85 00 00 00    	je     6c2d53
  6c2cce:	8b 45 84             	mov    eax,DWORD PTR [rbp-0x7c]
  6c2cd1:	c1 e0 10             	shl    eax,0x10
  6c2cd4:	03 45 80             	add    eax,DWORD PTR [rbp-0x80]
  6c2cd7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6c2cda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2cde:	48 8d 90 e8 02 00 00 	lea    rdx,[rax+0x2e8]
  6c2ce5:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  6c2ce9:	48 89 c6             	mov    rsi,rax
  6c2cec:	48 89 d7             	mov    rdi,rdx
  6c2cef:	e8 7c 0a e3 ff       	call   4f3770
  6c2cf4:	8b 00                	mov    eax,DWORD PTR [rax]
  6c2cf6:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  6c2cf9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2cfd:	48 8b 80 28 03 00 00 	mov    rax,QWORD PTR [rax+0x328]
  6c2d04:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c2d07:	48 63 d2             	movsxd rdx,edx
  6c2d0a:	48 c1 e2 02          	shl    rdx,0x2
  6c2d0e:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c2d12:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6c2d15:	8d 48 07             	lea    ecx,[rax+0x7]
  6c2d18:	85 c0                	test   eax,eax
  6c2d1a:	0f 48 c1             	cmovs  eax,ecx
  6c2d1d:	c1 f8 03             	sar    eax,0x3
  6c2d20:	48 98                	cdqe
  6c2d22:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6c2d26:	0f b6 d8             	movzx  ebx,al
  6c2d29:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  6c2d2c:	89 c2                	mov    edx,eax
  6c2d2e:	c1 fa 1f             	sar    edx,0x1f
  6c2d31:	c1 ea 1d             	shr    edx,0x1d
  6c2d34:	01 d0                	add    eax,edx
  6c2d36:	83 e0 07             	and    eax,0x7
  6c2d39:	29 d0                	sub    eax,edx
  6c2d3b:	89 de                	mov    esi,ebx
  6c2d3d:	89 c1                	mov    ecx,eax
  6c2d3f:	d3 fe                	sar    esi,cl
  6c2d41:	89 f0                	mov    eax,esi
  6c2d43:	83 e0 01             	and    eax,0x1
  6c2d46:	84 c0                	test   al,al
  6c2d48:	0f 84 86 00 00 00    	je     6c2dd4
  6c2d4e:	e9 a0 00 00 00       	jmp    6c2df3
  6c2d53:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  6c2d5a:	eb 61                	jmp    6c2dbd
  6c2d5c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2d5f:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  6c2d63:	48 98                	cdqe
  6c2d65:	0f b6 94 02 88 0b 00 	movzx  edx,BYTE PTR [rdx+rax*1+0xb88]
  6c2d6c:	00 
  6c2d6d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2d71:	48 8b 80 28 03 00 00 	mov    rax,QWORD PTR [rax+0x328]
  6c2d78:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  6c2d7b:	48 63 c9             	movsxd rcx,ecx
  6c2d7e:	48 c1 e1 02          	shl    rcx,0x2
  6c2d82:	48 8d 0c 08          	lea    rcx,[rax+rcx*1]
  6c2d86:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2d89:	48 98                	cdqe
  6c2d8b:	0f b6 04 01          	movzx  eax,BYTE PTR [rcx+rax*1]
  6c2d8f:	89 d1                	mov    ecx,edx
  6c2d91:	21 c1                	and    ecx,eax
  6c2d93:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2d97:	48 8b 80 28 03 00 00 	mov    rax,QWORD PTR [rax+0x328]
  6c2d9e:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6c2da1:	48 63 d2             	movsxd rdx,edx
  6c2da4:	48 c1 e2 02          	shl    rdx,0x2
  6c2da8:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  6c2dac:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6c2daf:	48 98                	cdqe
  6c2db1:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  6c2db5:	38 c1                	cmp    cl,al
  6c2db7:	75 11                	jne    6c2dca
  6c2db9:	83 45 e4 01          	add    DWORD PTR [rbp-0x1c],0x1
  6c2dbd:	83 7d e4 03          	cmp    DWORD PTR [rbp-0x1c],0x3
  6c2dc1:	0f 9e c0             	setle  al
  6c2dc4:	84 c0                	test   al,al
  6c2dc6:	75 94                	jne    6c2d5c
  6c2dc8:	eb 01                	jmp    6c2dcb
  6c2dca:	90                   	nop
  6c2dcb:	83 7d e4 03          	cmp    DWORD PTR [rbp-0x1c],0x3
  6c2dcf:	7f 21                	jg     6c2df2
  6c2dd1:	eb 01                	jmp    6c2dd4
  6c2dd3:	90                   	nop
  6c2dd4:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  6c2dd8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2ddc:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c2de2:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  6c2de5:	0f 9f c0             	setg   al
  6c2de8:	84 c0                	test   al,al
  6c2dea:	0f 85 1f fe ff ff    	jne    6c2c0f
  6c2df0:	eb 01                	jmp    6c2df3
  6c2df2:	90                   	nop
  6c2df3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2df7:	8b 80 18 03 00 00    	mov    eax,DWORD PTR [rax+0x318]
  6c2dfd:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  6c2e00:	0f 8e 17 04 00 00    	jle    6c321d
  6c2e06:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  6c2e0d:	00 
  6c2e0e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2e12:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2e19:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2e1c:	48 98                	cdqe
  6c2e1e:	48 c1 e0 03          	shl    rax,0x3
  6c2e22:	48 89 c1             	mov    rcx,rax
  6c2e25:	48 c1 e1 04          	shl    rcx,0x4
  6c2e29:	48 89 cb             	mov    rbx,rcx
  6c2e2c:	48 29 c3             	sub    rbx,rax
  6c2e2f:	48 89 d8             	mov    rax,rbx
  6c2e32:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2e36:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  6c2e39:	85 c0                	test   eax,eax
  6c2e3b:	75 0a                	jne    6c2e47
  6c2e3d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6c2e41:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6c2e45:	eb 38                	jmp    6c2e7f
  6c2e47:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2e4b:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2e52:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2e55:	48 98                	cdqe
  6c2e57:	48 c1 e0 03          	shl    rax,0x3
  6c2e5b:	48 89 c1             	mov    rcx,rax
  6c2e5e:	48 c1 e1 04          	shl    rcx,0x4
  6c2e62:	48 89 ce             	mov    rsi,rcx
  6c2e65:	48 29 c6             	sub    rsi,rax
  6c2e68:	48 89 f0             	mov    rax,rsi
  6c2e6b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2e6f:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  6c2e72:	83 f8 01             	cmp    eax,0x1
  6c2e75:	75 08                	jne    6c2e7f
  6c2e77:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6c2e7b:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6c2e7f:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  6c2e86:	e9 ca 01 00 00       	jmp    6c3055
  6c2e8b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2e8f:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2e96:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2e99:	48 98                	cdqe
  6c2e9b:	48 c1 e0 03          	shl    rax,0x3
  6c2e9f:	48 89 c1             	mov    rcx,rax
  6c2ea2:	48 c1 e1 04          	shl    rcx,0x4
  6c2ea6:	48 89 cb             	mov    rbx,rcx
  6c2ea9:	48 29 c3             	sub    rbx,rax
  6c2eac:	48 89 d8             	mov    rax,rbx
  6c2eaf:	48 01 c2             	add    rdx,rax
  6c2eb2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c2eb5:	48 98                	cdqe
  6c2eb7:	8b 44 82 08          	mov    eax,DWORD PTR [rdx+rax*4+0x8]
  6c2ebb:	85 c0                	test   eax,eax
  6c2ebd:	0f 84 8d 01 00 00    	je     6c3050
  6c2ec3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2ec7:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2ece:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2ed1:	48 98                	cdqe
  6c2ed3:	48 c1 e0 03          	shl    rax,0x3
  6c2ed7:	48 89 c1             	mov    rcx,rax
  6c2eda:	48 c1 e1 04          	shl    rcx,0x4
  6c2ede:	48 89 ce             	mov    rsi,rcx
  6c2ee1:	48 29 c6             	sub    rsi,rax
  6c2ee4:	48 89 f0             	mov    rax,rsi
  6c2ee7:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2eeb:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6c2eee:	48 63 d2             	movsxd rdx,edx
  6c2ef1:	48 83 c2 0c          	add    rdx,0xc
  6c2ef5:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  6c2ef8:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  6c2efb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2eff:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2f06:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2f09:	48 98                	cdqe
  6c2f0b:	48 c1 e0 03          	shl    rax,0x3
  6c2f0f:	48 89 c1             	mov    rcx,rax
  6c2f12:	48 c1 e1 04          	shl    rcx,0x4
  6c2f16:	48 89 cb             	mov    rbx,rcx
  6c2f19:	48 29 c3             	sub    rbx,rax
  6c2f1c:	48 89 d8             	mov    rax,rbx
  6c2f1f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c2f23:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  6c2f26:	48 63 d2             	movsxd rdx,edx
  6c2f29:	48 83 c2 04          	add    rdx,0x4
  6c2f2d:	8b 44 90 0c          	mov    eax,DWORD PTR [rax+rdx*4+0xc]
  6c2f31:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  6c2f34:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2f38:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2f3f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2f42:	48 98                	cdqe
  6c2f44:	48 c1 e0 03          	shl    rax,0x3
  6c2f48:	48 89 c1             	mov    rcx,rax
  6c2f4b:	48 c1 e1 04          	shl    rcx,0x4
  6c2f4f:	48 89 ce             	mov    rsi,rcx
  6c2f52:	48 29 c6             	sub    rsi,rax
  6c2f55:	48 89 f0             	mov    rax,rsi
  6c2f58:	48 01 c2             	add    rdx,rax
  6c2f5b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c2f5e:	48 98                	cdqe
  6c2f60:	8b 44 82 08          	mov    eax,DWORD PTR [rdx+rax*4+0x8]
  6c2f64:	48 8b 75 88          	mov    rsi,QWORD PTR [rbp-0x78]
  6c2f68:	48 8d 5d ac          	lea    rbx,[rbp-0x54]
  6c2f6c:	48 8d 4d a8          	lea    rcx,[rbp-0x58]
  6c2f70:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6c2f74:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6c2f7b:	00 
  6c2f7c:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  6c2f83:	00 
  6c2f84:	49 89 f1             	mov    r9,rsi
  6c2f87:	49 89 d8             	mov    r8,rbx
  6c2f8a:	89 c6                	mov    esi,eax
  6c2f8c:	48 8b 05 55 9a 7c 01 	mov    rax,QWORD PTR [rip+0x17c9a55]        # 1e8c9e8
  6c2f93:	48 8d 78 38          	lea    rdi,[rax+0x38]
  6c2f97:	e8 86 df 04 00       	call   710f22
  6c2f9c:	85 c0                	test   eax,eax
  6c2f9e:	0f 95 c0             	setne  al
  6c2fa1:	84 c0                	test   al,al
  6c2fa3:	0f 84 a8 00 00 00    	je     6c3051
  6c2fa9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c2fad:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c2fb4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c2fb7:	48 98                	cdqe
  6c2fb9:	48 c1 e0 03          	shl    rax,0x3
  6c2fbd:	48 89 c1             	mov    rcx,rax
  6c2fc0:	48 c1 e1 04          	shl    rcx,0x4
  6c2fc4:	48 89 cb             	mov    rbx,rcx
  6c2fc7:	48 29 c3             	sub    rbx,rax
  6c2fca:	48 89 d8             	mov    rax,rbx
  6c2fcd:	48 01 c2             	add    rdx,rax
  6c2fd0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  6c2fd3:	48 98                	cdqe
  6c2fd5:	8b 44 82 08          	mov    eax,DWORD PTR [rdx+rax*4+0x8]
  6c2fd9:	66 89 45 a0          	mov    WORD PTR [rbp-0x60],ax
  6c2fdd:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  6c2fe0:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  6c2fe3:	8b 5d ac             	mov    ebx,DWORD PTR [rbp-0x54]
  6c2fe6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6c2fea:	48 89 c7             	mov    rdi,rax
  6c2fed:	e8 ca 18 e1 ff       	call   4d48bc
  6c2ff2:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  6c2ff6:	c7 44 24 30 00 00 00 	mov    DWORD PTR [rsp+0x30],0x0
  6c2ffd:	00 
  6c2ffe:	c7 44 24 28 00 00 00 	mov    DWORD PTR [rsp+0x28],0x0
  6c3005:	00 
  6c3006:	c7 44 24 20 00 00 00 	mov    DWORD PTR [rsp+0x20],0x0
  6c300d:	00 
  6c300e:	c7 44 24 18 00 00 00 	mov    DWORD PTR [rsp+0x18],0x0
  6c3015:	00 
  6c3016:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  6c301d:	00 
  6c301e:	c7 44 24 08 01 00 00 	mov    DWORD PTR [rsp+0x8],0x1
  6c3025:	00 
  6c3026:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  6c3029:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c302f:	49 89 d0             	mov    r8,rdx
  6c3032:	b9 01 00 00 00       	mov    ecx,0x1
  6c3037:	ba 00 00 01 00       	mov    edx,0x10000
  6c303c:	89 c6                	mov    esi,eax
  6c303e:	48 8b 05 a3 99 7c 01 	mov    rax,QWORD PTR [rip+0x17c99a3]        # 1e8c9e8
  6c3045:	48 8d 78 38          	lea    rdi,[rax+0x38]
  6c3049:	e8 56 c3 04 00       	call   70f3a4
  6c304e:	eb 01                	jmp    6c3051
  6c3050:	90                   	nop
  6c3051:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6c3055:	83 7d ec 04          	cmp    DWORD PTR [rbp-0x14],0x4
  6c3059:	0f 9e c0             	setle  al
  6c305c:	84 c0                	test   al,al
  6c305e:	0f 85 27 fe ff ff    	jne    6c2e8b
  6c3064:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6c306b:	eb 58                	jmp    6c30c5
  6c306d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c3070:	48 63 d0             	movsxd rdx,eax
  6c3073:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c3077:	48 8b 88 30 03 00 00 	mov    rcx,QWORD PTR [rax+0x330]
  6c307e:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3081:	48 98                	cdqe
  6c3083:	48 c1 e0 03          	shl    rax,0x3
  6c3087:	48 89 c3             	mov    rbx,rax
  6c308a:	48 c1 e3 04          	shl    rbx,0x4
  6c308e:	48 89 de             	mov    rsi,rbx
  6c3091:	48 29 c6             	sub    rsi,rax
  6c3094:	48 89 f0             	mov    rax,rsi
  6c3097:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c309b:	48 83 c0 48          	add    rax,0x48
  6c309f:	48 89 d6             	mov    rsi,rdx
  6c30a2:	48 89 c7             	mov    rdi,rax
  6c30a5:	e8 38 1d e1 ff       	call   4d4de2
  6c30aa:	8b 00                	mov    eax,DWORD PTR [rax]
  6c30ac:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6c30b0:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  6c30b7:	89 c6                	mov    esi,eax
  6c30b9:	48 89 d7             	mov    rdi,rdx
  6c30bc:	e8 0b 85 f4 ff       	call   60b5cc
  6c30c1:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6c30c5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c30c9:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c30d0:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c30d3:	48 98                	cdqe
  6c30d5:	48 c1 e0 03          	shl    rax,0x3
  6c30d9:	48 89 c1             	mov    rcx,rax
  6c30dc:	48 c1 e1 04          	shl    rcx,0x4
  6c30e0:	48 89 cb             	mov    rbx,rcx
  6c30e3:	48 29 c3             	sub    rbx,rax
  6c30e6:	48 89 d8             	mov    rax,rbx
  6c30e9:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c30ed:	48 83 c0 48          	add    rax,0x48
  6c30f1:	48 89 c7             	mov    rdi,rax
  6c30f4:	e8 bf 1c e1 ff       	call   4d4db8
  6c30f9:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6c30fc:	0f 9f c0             	setg   al
  6c30ff:	84 c0                	test   al,al
  6c3101:	0f 85 66 ff ff ff    	jne    6c306d
  6c3107:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6c310e:	e9 b4 00 00 00       	jmp    6c31c7
  6c3113:	83 7d d0 00          	cmp    DWORD PTR [rbp-0x30],0x0
  6c3117:	74 56                	je     6c316f
  6c3119:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c311c:	48 63 d0             	movsxd rdx,eax
  6c311f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c3123:	48 8b 88 30 03 00 00 	mov    rcx,QWORD PTR [rax+0x330]
  6c312a:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c312d:	48 98                	cdqe
  6c312f:	48 c1 e0 03          	shl    rax,0x3
  6c3133:	48 89 c3             	mov    rbx,rax
  6c3136:	48 c1 e3 04          	shl    rbx,0x4
  6c313a:	48 89 de             	mov    rsi,rbx
  6c313d:	48 29 c6             	sub    rsi,rax
  6c3140:	48 89 f0             	mov    rax,rsi
  6c3143:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c3147:	48 83 c0 60          	add    rax,0x60
  6c314b:	48 89 d6             	mov    rsi,rdx
  6c314e:	48 89 c7             	mov    rdi,rax
  6c3151:	e8 8c 1c e1 ff       	call   4d4de2
  6c3156:	8b 00                	mov    eax,DWORD PTR [rax]
  6c3158:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6c315c:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  6c3163:	89 c6                	mov    esi,eax
  6c3165:	48 89 d7             	mov    rdi,rdx
  6c3168:	e8 5f 84 f4 ff       	call   60b5cc
  6c316d:	eb 54                	jmp    6c31c3
  6c316f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6c3172:	48 63 d0             	movsxd rdx,eax
  6c3175:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c3179:	48 8b 88 30 03 00 00 	mov    rcx,QWORD PTR [rax+0x330]
  6c3180:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c3183:	48 98                	cdqe
  6c3185:	48 c1 e0 03          	shl    rax,0x3
  6c3189:	48 89 c3             	mov    rbx,rax
  6c318c:	48 c1 e3 04          	shl    rbx,0x4
  6c3190:	48 89 de             	mov    rsi,rbx
  6c3193:	48 29 c6             	sub    rsi,rax
  6c3196:	48 89 f0             	mov    rax,rsi
  6c3199:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6c319d:	48 83 c0 60          	add    rax,0x60
  6c31a1:	48 89 d6             	mov    rsi,rdx
  6c31a4:	48 89 c7             	mov    rdi,rax
  6c31a7:	e8 36 1c e1 ff       	call   4d4de2
  6c31ac:	8b 00                	mov    eax,DWORD PTR [rax]
  6c31ae:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  6c31b2:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  6c31b9:	89 c6                	mov    esi,eax
  6c31bb:	48 89 d7             	mov    rdi,rdx
  6c31be:	e8 09 84 f4 ff       	call   60b5cc
  6c31c3:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  6c31c7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6c31cb:	48 8b 90 30 03 00 00 	mov    rdx,QWORD PTR [rax+0x330]
  6c31d2:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  6c31d5:	48 98                	cdqe
  6c31d7:	48 c1 e0 03          	shl    rax,0x3
  6c31db:	48 89 c1             	mov    rcx,rax
  6c31de:	48 c1 e1 04          	shl    rcx,0x4
  6c31e2:	48 89 cb             	mov    rbx,rcx
  6c31e5:	48 29 c3             	sub    rbx,rax
  6c31e8:	48 89 d8             	mov    rax,rbx
  6c31eb:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6c31ef:	48 83 c0 60          	add    rax,0x60
  6c31f3:	48 89 c7             	mov    rdi,rax
  6c31f6:	e8 bd 1b e1 ff       	call   4d4db8
  6c31fb:	3b 45 e0             	cmp    eax,DWORD PTR [rbp-0x20]
  6c31fe:	0f 9f c0             	setg   al
  6c3201:	84 c0                	test   al,al
  6c3203:	0f 85 0a ff ff ff    	jne    6c3113
  6c3209:	eb 13                	jmp    6c321e
  6c320b:	90                   	nop
  6c320c:	eb 10                	jmp    6c321e
  6c320e:	90                   	nop
  6c320f:	eb 0d                	jmp    6c321e
  6c3211:	90                   	nop
  6c3212:	eb 0a                	jmp    6c321e
  6c3214:	90                   	nop
  6c3215:	eb 07                	jmp    6c321e
  6c3217:	90                   	nop
  6c3218:	eb 04                	jmp    6c321e
  6c321a:	90                   	nop
  6c321b:	eb 01                	jmp    6c321e
  6c321d:	90                   	nop
  6c321e:	48 81 c4 b8 00 00 00 	add    rsp,0xb8
  6c3225:	5b                   	pop    rbx
  6c3226:	c9                   	leave
  6c3227:	c3                   	ret
