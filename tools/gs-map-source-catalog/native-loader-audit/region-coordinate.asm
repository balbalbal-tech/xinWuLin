
<STATIC_INPUT_ROOT>/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006d9ade:
  6d9ade:	55                   	push   rbp
  6d9adf:	48 89 e5             	mov    rbp,rsp
  6d9ae2:	48 83 ec 40          	sub    rsp,0x40
  6d9ae6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6d9aea:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6d9aed:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6d9af0:	48 89 4d d8          	mov    QWORD PTR [rbp-0x28],rcx
  6d9af4:	4c 89 45 d0          	mov    QWORD PTR [rbp-0x30],r8
  6d9af8:	4c 89 4d c8          	mov    QWORD PTR [rbp-0x38],r9
  6d9afc:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6d9aff:	8d 90 ff 01 00 00    	lea    edx,[rax+0x1ff]
  6d9b05:	85 c0                	test   eax,eax
  6d9b07:	0f 48 c2             	cmovs  eax,edx
  6d9b0a:	c1 f8 09             	sar    eax,0x9
  6d9b0d:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6d9b10:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  6d9b13:	8d 90 ff 03 00 00    	lea    edx,[rax+0x3ff]
  6d9b19:	85 c0                	test   eax,eax
  6d9b1b:	0f 48 c2             	cmovs  eax,edx
  6d9b1e:	c1 f8 0a             	sar    eax,0xa
  6d9b21:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6d9b24:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d9b28:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9b2e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9b32:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9b38:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  6d9b3c:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9b42:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  6d9b46:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  6d9b4c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b50:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  6d9b53:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b57:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6d9b5a:	8d 04 02             	lea    eax,[rdx+rax*1]
  6d9b5d:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  6d9b60:	7e 2e                	jle    6d9b90
  6d9b62:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b66:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  6d9b69:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b6d:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6d9b70:	8d 04 02             	lea    eax,[rdx+rax*1]
  6d9b73:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6d9b76:	7e 18                	jle    6d9b90
  6d9b78:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b7c:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6d9b7f:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  6d9b82:	7f 0c                	jg     6d9b90
  6d9b84:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9b88:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6d9b8b:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6d9b8e:	7e 0f                	jle    6d9b9f
  6d9b90:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d9b94:	c7 00 ff ff ff ff    	mov    DWORD PTR [rax],0xffffffff
  6d9b9a:	e9 fc 00 00 00       	jmp    6d9c9b
  6d9b9f:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6d9ba2:	0f b7 d0             	movzx  edx,ax
  6d9ba5:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6d9ba8:	c1 e0 10             	shl    eax,0x10
  6d9bab:	09 d0                	or     eax,edx
  6d9bad:	89 c2                	mov    edx,eax
  6d9baf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9bb3:	89 d6                	mov    esi,edx
  6d9bb5:	48 89 c7             	mov    rdi,rax
  6d9bb8:	e8 63 3b 00 00       	call   6dd720
  6d9bbd:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6d9bc1:	89 02                	mov    DWORD PTR [rdx],eax
  6d9bc3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d9bc7:	8b 10                	mov    edx,DWORD PTR [rax]
  6d9bc9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9bcd:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6d9bd0:	39 c2                	cmp    edx,eax
  6d9bd2:	7c 0f                	jl     6d9be3
  6d9bd4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d9bd8:	c7 00 fe ff ff ff    	mov    DWORD PTR [rax],0xfffffffe
  6d9bde:	e9 b8 00 00 00       	jmp    6d9c9b
  6d9be3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9be7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9beb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d9bef:	8b 00                	mov    eax,DWORD PTR [rax]
  6d9bf1:	48 98                	cdqe
  6d9bf3:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9bfa:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9bfe:	8b 80 68 01 00 00    	mov    eax,DWORD PTR [rax+0x168]
  6d9c04:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6d9c07:	89 d1                	mov    ecx,edx
  6d9c09:	29 c1                	sub    ecx,eax
  6d9c0b:	89 c8                	mov    eax,ecx
  6d9c0d:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6d9c10:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6d9c14:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6d9c18:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6d9c1c:	8b 00                	mov    eax,DWORD PTR [rax]
  6d9c1e:	48 98                	cdqe
  6d9c20:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6d9c27:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6d9c2b:	8b 80 6c 01 00 00    	mov    eax,DWORD PTR [rax+0x16c]
  6d9c31:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6d9c34:	89 d1                	mov    ecx,edx
  6d9c36:	29 c1                	sub    ecx,eax
  6d9c38:	89 c8                	mov    eax,ecx
  6d9c3a:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  6d9c3d:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6d9c40:	8d 50 1f             	lea    edx,[rax+0x1f]
  6d9c43:	85 c0                	test   eax,eax
  6d9c45:	0f 48 c2             	cmovs  eax,edx
  6d9c48:	c1 f8 05             	sar    eax,0x5
  6d9c4b:	89 c2                	mov    edx,eax
  6d9c4d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d9c51:	89 10                	mov    DWORD PTR [rax],edx
  6d9c53:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6d9c56:	8d 50 1f             	lea    edx,[rax+0x1f]
  6d9c59:	85 c0                	test   eax,eax
  6d9c5b:	0f 48 c2             	cmovs  eax,edx
  6d9c5e:	c1 f8 05             	sar    eax,0x5
  6d9c61:	89 c2                	mov    edx,eax
  6d9c63:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9c67:	89 10                	mov    DWORD PTR [rax],edx
  6d9c69:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6d9c6d:	8b 00                	mov    eax,DWORD PTR [rax]
  6d9c6f:	c1 e0 05             	shl    eax,0x5
  6d9c72:	f7 d8                	neg    eax
  6d9c74:	03 45 f8             	add    eax,DWORD PTR [rbp-0x8]
  6d9c77:	89 c2                	mov    edx,eax
  6d9c79:	c1 e2 0a             	shl    edx,0xa
  6d9c7c:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  6d9c80:	89 10                	mov    DWORD PTR [rax],edx
  6d9c82:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6d9c86:	8b 00                	mov    eax,DWORD PTR [rax]
  6d9c88:	c1 e0 05             	shl    eax,0x5
  6d9c8b:	f7 d8                	neg    eax
  6d9c8d:	03 45 fc             	add    eax,DWORD PTR [rbp-0x4]
  6d9c90:	89 c2                	mov    edx,eax
  6d9c92:	c1 e2 0a             	shl    edx,0xa
  6d9c95:	48 8b 45 18          	mov    rax,QWORD PTR [rbp+0x18]
  6d9c99:	89 10                	mov    DWORD PTR [rax],edx
  6d9c9b:	c9                   	leave
  6d9c9c:	c3                   	ret
  6d9c9d:	90                   	nop
