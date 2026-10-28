
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a4a92:
  6a4a92:	55                   	push   rbp
  6a4a93:	48 89 e5             	mov    rbp,rsp
  6a4a96:	41 54                	push   r12
  6a4a98:	53                   	push   rbx
  6a4a99:	48 83 c4 80          	add    rsp,0xffffffffffffff80
  6a4a9d:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  6a4aa1:	89 75 84             	mov    DWORD PTR [rbp-0x7c],esi
  6a4aa4:	89 55 80             	mov    DWORD PTR [rbp-0x80],edx
  6a4aa7:	89 8d 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],ecx
  6a4aad:	44 89 85 78 ff ff ff 	mov    DWORD PTR [rbp-0x88],r8d
  6a4ab4:	44 89 8d 74 ff ff ff 	mov    DWORD PTR [rbp-0x8c],r9d
  6a4abb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4abf:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a4ac2:	85 c0                	test   eax,eax
  6a4ac4:	7e 0e                	jle    6a4ad4
  6a4ac6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4aca:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a4acd:	3d ff ff 00 00       	cmp    eax,0xffff
  6a4ad2:	7e 0a                	jle    6a4ade
  6a4ad4:	b8 00 00 00 00       	mov    eax,0x0
  6a4ad9:	e9 a8 0a 00 00       	jmp    6a5586
  6a4ade:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4ae2:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a4ae5:	89 c6                	mov    esi,eax
  6a4ae7:	48 8b 05 12 4b 7e 01 	mov    rax,QWORD PTR [rip+0x17e4b12]        # 1e89600
  6a4aee:	48 89 c7             	mov    rdi,rax
  6a4af1:	e8 2a 6f ff ff       	call   69ba20
  6a4af6:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  6a4afa:	48 8b 05 c7 99 7e 01 	mov    rax,QWORD PTR [rip+0x17e99c7]        # 1e8e4c8
  6a4b01:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a4b08:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  6a4b0e:	89 d6                	mov    esi,edx
  6a4b10:	48 89 c7             	mov    rdi,rax
  6a4b13:	e8 16 69 e1 ff       	call   4bb42e
  6a4b18:	48 89 45 98          	mov    QWORD PTR [rbp-0x68],rax
  6a4b1c:	48 c7 45 a0 00 00 00 	mov    QWORD PTR [rbp-0x60],0x0
  6a4b23:	00 
  6a4b24:	48 83 7d 98 00       	cmp    QWORD PTR [rbp-0x68],0x0
  6a4b29:	75 0a                	jne    6a4b35
  6a4b2b:	b8 00 00 00 00       	mov    eax,0x0
  6a4b30:	e9 51 0a 00 00       	jmp    6a5586
  6a4b35:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a4b39:	48 89 c7             	mov    rdi,rax
  6a4b3c:	e8 53 b0 f5 ff       	call   5ffb94
  6a4b41:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  6a4b45:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4b49:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6a4b4c:	83 f8 01             	cmp    eax,0x1
  6a4b4f:	0f 94 c0             	sete   al
  6a4b52:	0f b6 d8             	movzx  ebx,al
  6a4b55:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a4b59:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  6a4b5c:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  6a4b5f:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a4b62:	41 89 d8             	mov    r8d,ebx
  6a4b65:	89 c6                	mov    esi,eax
  6a4b67:	48 8b 05 92 94 7e 01 	mov    rax,QWORD PTR [rip+0x17e9492]        # 1e8e000
  6a4b6e:	48 89 c7             	mov    rdi,rax
  6a4b71:	e8 90 ca 00 00       	call   6b1606
  6a4b76:	89 45 ac             	mov    DWORD PTR [rbp-0x54],eax
  6a4b79:	83 7d ac 00          	cmp    DWORD PTR [rbp-0x54],0x0
  6a4b7d:	7f 0a                	jg     6a4b89
  6a4b7f:	b8 00 00 00 00       	mov    eax,0x0
  6a4b84:	e9 fd 09 00 00       	jmp    6a5586
  6a4b89:	48 8b 05 70 94 7e 01 	mov    rax,QWORD PTR [rip+0x17e9470]        # 1e8e000
  6a4b90:	48 89 c7             	mov    rdi,rax
  6a4b93:	e8 3a 2d f3 ff       	call   5d78d2
  6a4b98:	48 89 c1             	mov    rcx,rax
  6a4b9b:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6a4b9e:	48 63 d0             	movsxd rdx,eax
  6a4ba1:	48 89 d0             	mov    rax,rdx
  6a4ba4:	48 c1 e0 03          	shl    rax,0x3
  6a4ba8:	48 01 d0             	add    rax,rdx
  6a4bab:	48 c1 e0 05          	shl    rax,0x5
  6a4baf:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a4bb3:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6a4bb7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4bbb:	0f b6 80 78 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d78]
  6a4bc2:	84 c0                	test   al,al
  6a4bc4:	74 28                	je     6a4bee
  6a4bc6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4bca:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4bcd:	48 83 c0 20          	add    rax,0x20
  6a4bd1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4bd4:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4bd8:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4bde:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4be2:	be 4c 00 00 00       	mov    esi,0x4c
  6a4be7:	48 89 df             	mov    rdi,rbx
  6a4bea:	ff d0                	call   rax
  6a4bec:	eb 07                	jmp    6a4bf5
  6a4bee:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4bf2:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6a4bf5:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4bf9:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  6a4bfc:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c00:	0f b6 80 79 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d79]
  6a4c07:	84 c0                	test   al,al
  6a4c09:	74 28                	je     6a4c33
  6a4c0b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c0f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4c12:	48 83 c0 20          	add    rax,0x20
  6a4c16:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4c19:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4c1d:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4c23:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4c27:	be 4d 00 00 00       	mov    esi,0x4d
  6a4c2c:	48 89 df             	mov    rdi,rbx
  6a4c2f:	ff d0                	call   rax
  6a4c31:	eb 07                	jmp    6a4c3a
  6a4c33:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4c37:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6a4c3a:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4c3e:	89 42 0c             	mov    DWORD PTR [rdx+0xc],eax
  6a4c41:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c45:	0f b6 80 7a 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7a]
  6a4c4c:	84 c0                	test   al,al
  6a4c4e:	74 28                	je     6a4c78
  6a4c50:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c54:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4c57:	48 83 c0 20          	add    rax,0x20
  6a4c5b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4c5e:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4c62:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4c68:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4c6c:	be 4e 00 00 00       	mov    esi,0x4e
  6a4c71:	48 89 df             	mov    rdi,rbx
  6a4c74:	ff d0                	call   rax
  6a4c76:	eb 07                	jmp    6a4c7f
  6a4c78:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4c7c:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a4c7f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4c83:	89 42 10             	mov    DWORD PTR [rdx+0x10],eax
  6a4c86:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c8a:	0f b6 80 7b 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7b]
  6a4c91:	84 c0                	test   al,al
  6a4c93:	74 28                	je     6a4cbd
  6a4c95:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4c99:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4c9c:	48 83 c0 20          	add    rax,0x20
  6a4ca0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4ca3:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4ca7:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4cad:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4cb1:	be 4f 00 00 00       	mov    esi,0x4f
  6a4cb6:	48 89 df             	mov    rdi,rbx
  6a4cb9:	ff d0                	call   rax
  6a4cbb:	eb 07                	jmp    6a4cc4
  6a4cbd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4cc1:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6a4cc4:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4cc8:	88 42 14             	mov    BYTE PTR [rdx+0x14],al
  6a4ccb:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4ccf:	0f b6 80 7c 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7c]
  6a4cd6:	84 c0                	test   al,al
  6a4cd8:	74 28                	je     6a4d02
  6a4cda:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4cde:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4ce1:	48 83 c0 20          	add    rax,0x20
  6a4ce5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4ce8:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4cec:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4cf2:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4cf6:	be 50 00 00 00       	mov    esi,0x50
  6a4cfb:	48 89 df             	mov    rdi,rbx
  6a4cfe:	ff d0                	call   rax
  6a4d00:	eb 07                	jmp    6a4d09
  6a4d02:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4d06:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  6a4d09:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4d0d:	88 42 15             	mov    BYTE PTR [rdx+0x15],al
  6a4d10:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4d14:	0f b6 80 7d 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7d]
  6a4d1b:	84 c0                	test   al,al
  6a4d1d:	74 28                	je     6a4d47
  6a4d1f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4d23:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4d26:	48 83 c0 20          	add    rax,0x20
  6a4d2a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4d2d:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4d31:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4d37:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4d3b:	be 51 00 00 00       	mov    esi,0x51
  6a4d40:	48 89 df             	mov    rdi,rbx
  6a4d43:	ff d0                	call   rax
  6a4d45:	eb 07                	jmp    6a4d4e
  6a4d47:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4d4b:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  6a4d4e:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4d52:	88 42 16             	mov    BYTE PTR [rdx+0x16],al
  6a4d55:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4d59:	0f b6 80 7e 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7e]
  6a4d60:	84 c0                	test   al,al
  6a4d62:	74 28                	je     6a4d8c
  6a4d64:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4d68:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4d6b:	48 83 c0 20          	add    rax,0x20
  6a4d6f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4d72:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4d76:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4d7c:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4d80:	be 52 00 00 00       	mov    esi,0x52
  6a4d85:	48 89 df             	mov    rdi,rbx
  6a4d88:	ff d0                	call   rax
  6a4d8a:	eb 07                	jmp    6a4d93
  6a4d8c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4d90:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  6a4d93:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4d97:	88 42 17             	mov    BYTE PTR [rdx+0x17],al
  6a4d9a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4d9e:	0f b6 80 7f 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d7f]
  6a4da5:	84 c0                	test   al,al
  6a4da7:	74 28                	je     6a4dd1
  6a4da9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4dad:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4db0:	48 83 c0 20          	add    rax,0x20
  6a4db4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4db7:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4dbb:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4dc1:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4dc5:	be 53 00 00 00       	mov    esi,0x53
  6a4dca:	48 89 df             	mov    rdi,rbx
  6a4dcd:	ff d0                	call   rax
  6a4dcf:	eb 07                	jmp    6a4dd8
  6a4dd1:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4dd5:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  6a4dd8:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4ddc:	88 42 18             	mov    BYTE PTR [rdx+0x18],al
  6a4ddf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4de3:	0f b6 80 80 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d80]
  6a4dea:	84 c0                	test   al,al
  6a4dec:	74 28                	je     6a4e16
  6a4dee:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4df2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4df5:	48 83 c0 20          	add    rax,0x20
  6a4df9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4dfc:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4e00:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4e06:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4e0a:	be 54 00 00 00       	mov    esi,0x54
  6a4e0f:	48 89 df             	mov    rdi,rbx
  6a4e12:	ff d0                	call   rax
  6a4e14:	eb 07                	jmp    6a4e1d
  6a4e16:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4e1a:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  6a4e1d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4e21:	88 42 19             	mov    BYTE PTR [rdx+0x19],al
  6a4e24:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4e28:	0f b6 80 81 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d81]
  6a4e2f:	84 c0                	test   al,al
  6a4e31:	74 28                	je     6a4e5b
  6a4e33:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4e37:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4e3a:	48 83 c0 20          	add    rax,0x20
  6a4e3e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4e41:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4e45:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4e4b:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4e4f:	be 55 00 00 00       	mov    esi,0x55
  6a4e54:	48 89 df             	mov    rdi,rbx
  6a4e57:	ff d0                	call   rax
  6a4e59:	eb 07                	jmp    6a4e62
  6a4e5b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4e5f:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  6a4e62:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4e66:	89 42 1c             	mov    DWORD PTR [rdx+0x1c],eax
  6a4e69:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4e6d:	0f b6 80 82 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d82]
  6a4e74:	84 c0                	test   al,al
  6a4e76:	74 28                	je     6a4ea0
  6a4e78:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4e7c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4e7f:	48 83 c0 20          	add    rax,0x20
  6a4e83:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4e86:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4e8a:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4e90:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4e94:	be 56 00 00 00       	mov    esi,0x56
  6a4e99:	48 89 df             	mov    rdi,rbx
  6a4e9c:	ff d0                	call   rax
  6a4e9e:	eb 07                	jmp    6a4ea7
  6a4ea0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4ea4:	8b 40 4c             	mov    eax,DWORD PTR [rax+0x4c]
  6a4ea7:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4eab:	89 42 20             	mov    DWORD PTR [rdx+0x20],eax
  6a4eae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4eb2:	0f b6 80 83 1d 00 00 	movzx  eax,BYTE PTR [rax+0x1d83]
  6a4eb9:	84 c0                	test   al,al
  6a4ebb:	74 28                	je     6a4ee5
  6a4ebd:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4ec1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4ec4:	48 83 c0 20          	add    rax,0x20
  6a4ec8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a4ecb:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a4ecf:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a4ed5:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a4ed9:	be 57 00 00 00       	mov    esi,0x57
  6a4ede:	48 89 df             	mov    rdi,rbx
  6a4ee1:	ff d0                	call   rax
  6a4ee3:	eb 07                	jmp    6a4eec
  6a4ee5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a4ee9:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  6a4eec:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4ef0:	88 42 24             	mov    BYTE PTR [rdx+0x24],al
  6a4ef3:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a4ef7:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a4efd:	be 00 01 00 00       	mov    esi,0x100
  6a4f02:	48 89 c7             	mov    rdi,rax
  6a4f05:	e8 30 f9 e2 ff       	call   4d483a
  6a4f0a:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  6a4f0d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f11:	0f b6 40 16          	movzx  eax,BYTE PTR [rax+0x16]
  6a4f15:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6a4f18:	01 d2                	add    edx,edx
  6a4f1a:	8d 14 10             	lea    edx,[rax+rdx*1]
  6a4f1d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f21:	88 50 16             	mov    BYTE PTR [rax+0x16],dl
  6a4f24:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f28:	0f b6 40 17          	movzx  eax,BYTE PTR [rax+0x17]
  6a4f2c:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6a4f2f:	01 d2                	add    edx,edx
  6a4f31:	8d 14 10             	lea    edx,[rax+rdx*1]
  6a4f34:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f38:	88 50 17             	mov    BYTE PTR [rax+0x17],dl
  6a4f3b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f3f:	0f b6 40 18          	movzx  eax,BYTE PTR [rax+0x18]
  6a4f43:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6a4f46:	01 d2                	add    edx,edx
  6a4f48:	8d 14 10             	lea    edx,[rax+rdx*1]
  6a4f4b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f4f:	88 50 18             	mov    BYTE PTR [rax+0x18],dl
  6a4f52:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f56:	0f b6 40 19          	movzx  eax,BYTE PTR [rax+0x19]
  6a4f5a:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  6a4f5d:	01 d2                	add    edx,edx
  6a4f5f:	8d 14 10             	lea    edx,[rax+rdx*1]
  6a4f62:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f66:	88 50 19             	mov    BYTE PTR [rax+0x19],dl
  6a4f69:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a4f6d:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  6a4f70:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f74:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  6a4f77:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f7b:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  6a4f7e:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  6a4f81:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f85:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  6a4f89:	48 89 50 30          	mov    QWORD PTR [rax+0x30],rdx
  6a4f8d:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  6a4f93:	89 c2                	mov    edx,eax
  6a4f95:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4f99:	88 50 38             	mov    BYTE PTR [rax+0x38],dl
  6a4f9c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a4fa0:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  6a4fa3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4fa7:	89 50 3c             	mov    DWORD PTR [rax+0x3c],edx
  6a4faa:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4fae:	8b 55 84             	mov    edx,DWORD PTR [rbp-0x7c]
  6a4fb1:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  6a4fb4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4fb8:	8b 55 80             	mov    edx,DWORD PTR [rbp-0x80]
  6a4fbb:	89 50 44             	mov    DWORD PTR [rax+0x44],edx
  6a4fbe:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  6a4fc4:	89 c2                	mov    edx,eax
  6a4fc6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4fca:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  6a4fcd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4fd1:	8b 95 74 ff ff ff    	mov    edx,DWORD PTR [rbp-0x8c]
  6a4fd7:	89 50 4c             	mov    DWORD PTR [rax+0x4c],edx
  6a4fda:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a4fde:	48 89 c7             	mov    rdi,rax
  6a4fe1:	e8 e4 4e e1 ff       	call   4b9eca
  6a4fe6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a4fea:	89 42 50             	mov    DWORD PTR [rdx+0x50],eax
  6a4fed:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a4ff1:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  6a4ff4:	89 50 54             	mov    DWORD PTR [rax+0x54],edx
  6a4ff7:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  6a4ffb:	7e 48                	jle    6a5045
  6a4ffd:	48 8b 05 c4 94 7e 01 	mov    rax,QWORD PTR [rip+0x17e94c4]        # 1e8e4c8
  6a5004:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a500b:	8b 55 18             	mov    edx,DWORD PTR [rbp+0x18]
  6a500e:	89 d6                	mov    esi,edx
  6a5010:	48 89 c7             	mov    rdi,rax
  6a5013:	e8 16 64 e1 ff       	call   4bb42e
  6a5018:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6a501c:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6a5021:	74 15                	je     6a5038
  6a5023:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6a5027:	48 89 c7             	mov    rdi,rax
  6a502a:	e8 9b 4e e1 ff       	call   4b9eca
  6a502f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5033:	89 42 58             	mov    DWORD PTR [rdx+0x58],eax
  6a5036:	eb 18                	jmp    6a5050
  6a5038:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a503c:	c7 40 58 00 00 00 00 	mov    DWORD PTR [rax+0x58],0x0
  6a5043:	eb 0b                	jmp    6a5050
  6a5045:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5049:	c7 40 58 00 00 00 00 	mov    DWORD PTR [rax+0x58],0x0
  6a5050:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5054:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  6a5057:	89 50 64             	mov    DWORD PTR [rax+0x64],edx
  6a505a:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  6a505e:	7e 4b                	jle    6a50ab
  6a5060:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5064:	4c 8d a0 80 00 00 00 	lea    r12,[rax+0x80]
  6a506b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a506f:	48 8d 58 7c          	lea    rbx,[rax+0x7c]
  6a5073:	48 8b 05 86 8f 7e 01 	mov    rax,QWORD PTR [rip+0x17e8f86]        # 1e8e000
  6a507a:	48 89 c7             	mov    rdi,rax
  6a507d:	e8 50 28 f3 ff       	call   5d78d2
  6a5082:	48 89 c1             	mov    rcx,rax
  6a5085:	8b 45 10             	mov    eax,DWORD PTR [rbp+0x10]
  6a5088:	48 63 d0             	movsxd rdx,eax
  6a508b:	48 89 d0             	mov    rax,rdx
  6a508e:	48 c1 e0 03          	shl    rax,0x3
  6a5092:	48 01 d0             	add    rax,rdx
  6a5095:	48 c1 e0 05          	shl    rax,0x5
  6a5099:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a509d:	4c 89 e2             	mov    rdx,r12
  6a50a0:	48 89 de             	mov    rsi,rbx
  6a50a3:	48 89 c7             	mov    rdi,rax
  6a50a6:	e8 09 2a f3 ff       	call   5d7ab4
  6a50ab:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a50af:	48 89 c7             	mov    rdi,rax
  6a50b2:	e8 3b c4 00 00       	call   6b14f2
  6a50b7:	f3 0f 11 45 c8       	movss  DWORD PTR [rbp-0x38],xmm0
  6a50bc:	83 7d 20 00          	cmp    DWORD PTR [rbp+0x20],0x0
  6a50c0:	79 0d                	jns    6a50cf
  6a50c2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a50c6:	c7 40 68 00 00 00 00 	mov    DWORD PTR [rax+0x68],0x0
  6a50cd:	eb 7d                	jmp    6a514c
  6a50cf:	0f 57 c9             	xorps  xmm1,xmm1
  6a50d2:	f3 0f 10 45 c8       	movss  xmm0,DWORD PTR [rbp-0x38]
  6a50d7:	0f 2e c1             	ucomiss xmm0,xmm1
  6a50da:	0f 97 c0             	seta   al
  6a50dd:	84 c0                	test   al,al
  6a50df:	74 5f                	je     6a5140
  6a50e1:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  6a50e7:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  6a50eb:	48 63 d0             	movsxd rdx,eax
  6a50ee:	48 89 d0             	mov    rax,rdx
  6a50f1:	48 c1 e0 02          	shl    rax,0x2
  6a50f5:	48 01 d0             	add    rax,rdx
  6a50f8:	48 01 c0             	add    rax,rax
  6a50fb:	48 01 d0             	add    rax,rdx
  6a50fe:	48 c1 e0 05          	shl    rax,0x5
  6a5102:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6a5106:	48 05 94 01 00 00    	add    rax,0x194
  6a510c:	44 8b 60 08          	mov    r12d,DWORD PTR [rax+0x8]
  6a5110:	8b 8d 74 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x8c]
  6a5116:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a511c:	8b 5d 20             	mov    ebx,DWORD PTR [rbp+0x20]
  6a511f:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a5123:	89 de                	mov    esi,ebx
  6a5125:	48 89 c7             	mov    rdi,rax
  6a5128:	e8 39 26 00 00       	call   6a7766
  6a512d:	41 8d 04 04          	lea    eax,[r12+rax*1]
  6a5131:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  6a5135:	f3 0f 5e 45 c8       	divss  xmm0,DWORD PTR [rbp-0x38]
  6a513a:	f3 0f 2c c0          	cvttss2si eax,xmm0
  6a513e:	eb 05                	jmp    6a5145
  6a5140:	b8 00 00 00 00       	mov    eax,0x0
  6a5145:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5149:	89 42 68             	mov    DWORD PTR [rdx+0x68],eax
  6a514c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5150:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  6a5153:	83 f8 01             	cmp    eax,0x1
  6a5156:	7e 11                	jle    6a5169
  6a5158:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a515c:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  6a515f:	8d 50 ff             	lea    edx,[rax-0x1]
  6a5162:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5166:	89 50 68             	mov    DWORD PTR [rax+0x68],edx
  6a5169:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a516d:	8b 58 08             	mov    ebx,DWORD PTR [rax+0x8]
  6a5170:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5174:	44 8b 60 08          	mov    r12d,DWORD PTR [rax+0x8]
  6a5178:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a517c:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a5182:	be 67 00 00 00       	mov    esi,0x67
  6a5187:	48 89 c7             	mov    rdi,rax
  6a518a:	e8 ab f6 e2 ff       	call   4d483a
  6a518f:	44 89 e1             	mov    ecx,r12d
  6a5192:	0f af c8             	imul   ecx,eax
  6a5195:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a519a:	89 c8                	mov    eax,ecx
  6a519c:	f7 ea                	imul   edx
  6a519e:	c1 fa 05             	sar    edx,0x5
  6a51a1:	89 c8                	mov    eax,ecx
  6a51a3:	c1 f8 1f             	sar    eax,0x1f
  6a51a6:	89 d1                	mov    ecx,edx
  6a51a8:	29 c1                	sub    ecx,eax
  6a51aa:	89 c8                	mov    eax,ecx
  6a51ac:	8d 14 03             	lea    edx,[rbx+rax*1]
  6a51af:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51b3:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  6a51b6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51ba:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  6a51bd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51c1:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  6a51c4:	01 c2                	add    edx,eax
  6a51c6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51ca:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  6a51cd:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51d1:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a51d4:	85 c0                	test   eax,eax
  6a51d6:	7e 11                	jle    6a51e9
  6a51d8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51dc:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6a51df:	8d 50 04             	lea    edx,[rax+0x4]
  6a51e2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51e6:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  6a51e9:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a51ed:	c7 80 88 00 00 00 00 	mov    DWORD PTR [rax+0x88],0x0
  6a51f4:	00 00 00 
  6a51f7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  6a51fb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a51fe:	48 83 c0 20          	add    rax,0x20
  6a5202:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5205:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a5209:	8b 95 78 ff ff ff    	mov    edx,DWORD PTR [rbp-0x88]
  6a520f:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  6a5213:	be 44 00 00 00       	mov    esi,0x44
  6a5218:	48 89 df             	mov    rdi,rbx
  6a521b:	ff d0                	call   rax
  6a521d:	85 c0                	test   eax,eax
  6a521f:	0f 9f c2             	setg   dl
  6a5222:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5226:	88 50 6c             	mov    BYTE PTR [rax+0x6c],dl
  6a5229:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a522d:	48 8d 50 78          	lea    rdx,[rax+0x78]
  6a5231:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5235:	48 8d 48 74          	lea    rcx,[rax+0x74]
  6a5239:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a523d:	48 89 ce             	mov    rsi,rcx
  6a5240:	48 89 c7             	mov    rdi,rax
  6a5243:	e8 42 aa f5 ff       	call   5ffc8a
  6a5248:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a524c:	c7 40 70 00 00 00 00 	mov    DWORD PTR [rax+0x70],0x0
  6a5253:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  6a5258:	0f 84 6f 01 00 00    	je     6a53cd
  6a525e:	c7 45 cc 35 00 00 00 	mov    DWORD PTR [rbp-0x34],0x35
  6a5265:	eb 3e                	jmp    6a52a5
  6a5267:	8b 85 78 ff ff ff    	mov    eax,DWORD PTR [rbp-0x88]
  6a526d:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  6a5270:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  6a5274:	48 63 da             	movsxd rbx,edx
  6a5277:	48 63 d0             	movsxd rdx,eax
  6a527a:	48 89 d0             	mov    rax,rdx
  6a527d:	48 c1 e0 02          	shl    rax,0x2
  6a5281:	48 01 d0             	add    rax,rdx
  6a5284:	48 01 c0             	add    rax,rax
  6a5287:	48 01 d0             	add    rax,rdx
  6a528a:	48 c1 e0 03          	shl    rax,0x3
  6a528e:	48 01 d8             	add    rax,rbx
  6a5291:	48 83 c0 24          	add    rax,0x24
  6a5295:	8b 44 81 08          	mov    eax,DWORD PTR [rcx+rax*4+0x8]
  6a5299:	c1 e8 10             	shr    eax,0x10
  6a529c:	83 f8 0b             	cmp    eax,0xb
  6a529f:	74 11                	je     6a52b2
  6a52a1:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  6a52a5:	83 7d cc 39          	cmp    DWORD PTR [rbp-0x34],0x39
  6a52a9:	0f 9e c0             	setle  al
  6a52ac:	84 c0                	test   al,al
  6a52ae:	75 b7                	jne    6a5267
  6a52b0:	eb 01                	jmp    6a52b3
  6a52b2:	90                   	nop
  6a52b3:	83 7d cc 39          	cmp    DWORD PTR [rbp-0x34],0x39
  6a52b7:	0f 8f 10 01 00 00    	jg     6a53cd
  6a52bd:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a52c1:	48 05 a8 03 00 00    	add    rax,0x3a8
  6a52c7:	b9 0c 00 00 00       	mov    ecx,0xc
  6a52cc:	ba 00 00 00 00       	mov    edx,0x0
  6a52d1:	be 01 00 00 00       	mov    esi,0x1
  6a52d6:	48 89 c7             	mov    rdi,rax
  6a52d9:	e8 d2 32 0c 00       	call   7685b0
  6a52de:	89 c2                	mov    edx,eax
  6a52e0:	48 8b 05 e1 91 7e 01 	mov    rax,QWORD PTR [rip+0x17e91e1]        # 1e8e4c8
  6a52e7:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6a52ee:	89 d6                	mov    esi,edx
  6a52f0:	48 89 c7             	mov    rdi,rax
  6a52f3:	e8 88 eb e4 ff       	call   4f3e80
  6a52f8:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6a52fc:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  6a5301:	74 13                	je     6a5316
  6a5303:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  6a5307:	48 89 c7             	mov    rdi,rax
  6a530a:	e8 af 7c 0a 00       	call   74cfbe
  6a530f:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5313:	89 42 70             	mov    DWORD PTR [rdx+0x70],eax
  6a5316:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a531a:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  6a531d:	85 c0                	test   eax,eax
  6a531f:	0f 8e a8 00 00 00    	jle    6a53cd
  6a5325:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5329:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  6a532c:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  6a5332:	b9 00 00 00 00       	mov    ecx,0x0
  6a5337:	89 c2                	mov    edx,eax
  6a5339:	be 3b 00 00 00       	mov    esi,0x3b
  6a533e:	48 8b 05 db 85 7e 01 	mov    rax,QWORD PTR [rip+0x17e85db]        # 1e8d920
  6a5345:	48 89 c7             	mov    rdi,rax
  6a5348:	e8 f3 ad 01 00       	call   6c0140
  6a534d:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  6a5351:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  6a5356:	74 75                	je     6a53cd
  6a5358:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a535c:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  6a5360:	83 f0 01             	xor    eax,0x1
  6a5363:	84 c0                	test   al,al
  6a5365:	74 66                	je     6a53cd
  6a5367:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a536b:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  6a536f:	3c 01                	cmp    al,0x1
  6a5371:	74 0c                	je     6a537f
  6a5373:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5377:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  6a537b:	3c 02                	cmp    al,0x2
  6a537d:	75 4e                	jne    6a53cd
  6a537f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6a5383:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5386:	48 83 c0 20          	add    rax,0x20
  6a538a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a538d:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5391:	8b 52 70             	mov    edx,DWORD PTR [rdx+0x70]
  6a5394:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  6a5398:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  6a539c:	be 44 00 00 00       	mov    esi,0x44
  6a53a1:	48 89 df             	mov    rdi,rbx
  6a53a4:	ff d0                	call   rax
  6a53a6:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  6a53a9:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  6a53ad:	7e 1e                	jle    6a53cd
  6a53af:	83 7d e0 64          	cmp    DWORD PTR [rbp-0x20],0x64
  6a53b3:	7f 18                	jg     6a53cd
  6a53b5:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6a53b8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a53bc:	89 d6                	mov    esi,edx
  6a53be:	48 89 c7             	mov    rdi,rax
  6a53c1:	e8 84 22 f3 ff       	call   5d764a
  6a53c6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a53ca:	88 42 6c             	mov    BYTE PTR [rdx+0x6c],al
  6a53cd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a53d1:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6a53d4:	83 f8 01             	cmp    eax,0x1
  6a53d7:	74 71                	je     6a544a
  6a53d9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a53dd:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6a53e0:	83 f8 02             	cmp    eax,0x2
  6a53e3:	74 65                	je     6a544a
  6a53e5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a53e9:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  6a53ed:	83 f0 01             	xor    eax,0x1
  6a53f0:	84 c0                	test   al,al
  6a53f2:	74 56                	je     6a544a
  6a53f4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a53f8:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  6a53fc:	3c 01                	cmp    al,0x1
  6a53fe:	74 0c                	je     6a540c
  6a5400:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5404:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  6a5408:	3c 02                	cmp    al,0x2
  6a540a:	75 3e                	jne    6a544a
  6a540c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a5410:	48 05 c0 01 00 00    	add    rax,0x1c0
  6a5416:	be 44 01 00 00       	mov    esi,0x144
  6a541b:	48 89 c7             	mov    rdi,rax
  6a541e:	e8 17 f4 e2 ff       	call   4d483a
  6a5423:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  6a5426:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  6a542a:	7e 1e                	jle    6a544a
  6a542c:	83 7d e4 64          	cmp    DWORD PTR [rbp-0x1c],0x64
  6a5430:	7f 18                	jg     6a544a
  6a5432:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6a5435:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a5439:	89 d6                	mov    esi,edx
  6a543b:	48 89 c7             	mov    rdi,rax
  6a543e:	e8 07 22 f3 ff       	call   5d764a
  6a5443:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5447:	88 42 6c             	mov    BYTE PTR [rdx+0x6c],al
  6a544a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  6a544e:	48 89 c7             	mov    rdi,rax
  6a5451:	e8 36 c1 00 00       	call   6b158c
  6a5456:	84 c0                	test   al,al
  6a5458:	0f 9f c2             	setg   dl
  6a545b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a545f:	88 90 84 00 00 00    	mov    BYTE PTR [rax+0x84],dl
  6a5465:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5469:	c7 40 60 00 00 00 00 	mov    DWORD PTR [rax+0x60],0x0
  6a5470:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5474:	c7 40 5c ff ff ff ff 	mov    DWORD PTR [rax+0x5c],0xffffffff
  6a547b:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a547f:	48 89 c7             	mov    rdi,rax
  6a5482:	e8 9f e6 77 00       	call   e23b26
  6a5487:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6a548b:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6a548e:	83 f8 01             	cmp    eax,0x1
  6a5491:	75 60                	jne    6a54f3
  6a5493:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5497:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a549a:	89 c6                	mov    esi,eax
  6a549c:	48 8b 05 45 75 7e 01 	mov    rax,QWORD PTR [rip+0x17e7545]        # 1e8c9e8
  6a54a3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6a54aa:	e8 8f 59 fa ff       	call   64ae3e
  6a54af:	48 83 7d a0 00       	cmp    QWORD PTR [rbp-0x60],0x0
  6a54b4:	74 21                	je     6a54d7
  6a54b6:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a54ba:	8b 50 28             	mov    edx,DWORD PTR [rax+0x28]
  6a54bd:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  6a54c1:	48 89 c6             	mov    rsi,rax
  6a54c4:	48 8b 05 1d 75 7e 01 	mov    rax,QWORD PTR [rip+0x17e751d]        # 1e8c9e8
  6a54cb:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6a54d2:	e8 99 5e fa ff       	call   64b370
  6a54d7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a54db:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a54de:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  6a54e2:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  6a54e9:	89 c6                	mov    esi,eax
  6a54eb:	48 89 d7             	mov    rdi,rdx
  6a54ee:	e8 9d fc 00 00       	call   6b5190
  6a54f3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a54f7:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  6a54fb:	48 85 c0             	test   rax,rax
  6a54fe:	74 30                	je     6a5530
  6a5500:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5504:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  6a5508:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a550b:	48 83 c0 10          	add    rax,0x10
  6a550f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5512:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6a5516:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  6a551a:	be 04 00 00 00       	mov    esi,0x4
  6a551f:	48 89 d7             	mov    rdi,rdx
  6a5522:	ff d0                	call   rax
  6a5524:	83 f8 1c             	cmp    eax,0x1c
  6a5527:	75 07                	jne    6a5530
  6a5529:	b8 01 00 00 00       	mov    eax,0x1
  6a552e:	eb 05                	jmp    6a5535
  6a5530:	b8 00 00 00 00       	mov    eax,0x0
  6a5535:	84 c0                	test   al,al
  6a5537:	74 46                	je     6a557f
  6a5539:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a553d:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  6a5540:	48 8b 05 81 8f 7e 01 	mov    rax,QWORD PTR [rip+0x17e8f81]        # 1e8e4c8
  6a5547:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6a554e:	89 d6                	mov    esi,edx
  6a5550:	48 89 c7             	mov    rdi,rax
  6a5553:	e8 d6 5e e1 ff       	call   4bb42e
  6a5558:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  6a555c:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  6a5561:	74 1c                	je     6a557f
  6a5563:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5567:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a556a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a556e:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  6a5575:	89 c6                	mov    esi,eax
  6a5577:	48 89 d7             	mov    rdi,rdx
  6a557a:	e8 a5 ff 00 00       	call   6b5524
  6a557f:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6a5583:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6a5586:	48 83 ec 80          	sub    rsp,0xffffffffffffff80
  6a558a:	5b                   	pop    rbx
  6a558b:	41 5c                	pop    r12
  6a558d:	c9                   	leave
  6a558e:	c3                   	ret
