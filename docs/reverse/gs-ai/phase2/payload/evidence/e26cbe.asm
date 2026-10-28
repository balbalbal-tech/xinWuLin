
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e26cbe:
  e26cbe:	55                   	push   rbp
  e26cbf:	48 89 e5             	mov    rbp,rsp
  e26cc2:	53                   	push   rbx
  e26cc3:	48 83 ec 48          	sub    rsp,0x48
  e26cc7:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e26ccb:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  e26cce:	89 55 c0             	mov    DWORD PTR [rbp-0x40],edx
  e26cd1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26cd5:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e26cdb:	85 c0                	test   eax,eax
  e26cdd:	79 0a                	jns    e26ce9
  e26cdf:	b8 00 00 00 00       	mov    eax,0x0
  e26ce4:	e9 6f 03 00 00       	jmp    e27058
  e26ce9:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26ced:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e26cf1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26cf4:	48 83 c0 10          	add    rax,0x10
  e26cf8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e26cfb:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e26cff:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e26d03:	be 21 00 00 00       	mov    esi,0x21
  e26d08:	48 89 d7             	mov    rdi,rdx
  e26d0b:	ff d0                	call   rax
  e26d0d:	85 c0                	test   eax,eax
  e26d0f:	0f 95 c0             	setne  al
  e26d12:	84 c0                	test   al,al
  e26d14:	0f 84 c6 00 00 00    	je     e26de0
  e26d1a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d1e:	8b 80 ac 00 00 00    	mov    eax,DWORD PTR [rax+0xac]
  e26d24:	89 c2                	mov    edx,eax
  e26d26:	03 55 c4             	add    edx,DWORD PTR [rbp-0x3c]
  e26d29:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d2d:	89 90 ac 00 00 00    	mov    DWORD PTR [rax+0xac],edx
  e26d33:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d37:	8b 80 b0 00 00 00    	mov    eax,DWORD PTR [rax+0xb0]
  e26d3d:	89 c2                	mov    edx,eax
  e26d3f:	03 55 c0             	add    edx,DWORD PTR [rbp-0x40]
  e26d42:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d46:	89 90 b0 00 00 00    	mov    DWORD PTR [rax+0xb0],edx
  e26d4c:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  e26d50:	48 8d 4d d8          	lea    rcx,[rbp-0x28]
  e26d54:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d58:	48 89 ce             	mov    rsi,rcx
  e26d5b:	48 89 c7             	mov    rdi,rax
  e26d5e:	e8 fd 02 00 00       	call   e27060
  e26d63:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d67:	8b 80 b0 00 00 00    	mov    eax,DWORD PTR [rax+0xb0]
  e26d6d:	89 c2                	mov    edx,eax
  e26d6f:	c1 fa 0a             	sar    edx,0xa
  e26d72:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  e26d75:	8d 3c 02             	lea    edi,[rdx+rax*1]
  e26d78:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d7c:	8b 80 ac 00 00 00    	mov    eax,DWORD PTR [rax+0xac]
  e26d82:	89 c2                	mov    edx,eax
  e26d84:	c1 fa 0a             	sar    edx,0xa
  e26d87:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  e26d8a:	8d 34 02             	lea    esi,[rdx+rax*1]
  e26d8d:	48 8b 05 d4 71 06 01 	mov    rax,QWORD PTR [rip+0x10671d4]        # 1e8df68
  e26d94:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e26d97:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26d9b:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26d9e:	48 98                	cdqe
  e26da0:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e26da7:	48 8d 1c 02          	lea    rbx,[rdx+rax*1]
  e26dab:	4c 8d 45 e4          	lea    r8,[rbp-0x1c]
  e26daf:	48 8d 4d e8          	lea    rcx,[rbp-0x18]
  e26db3:	48 8d 45 ec          	lea    rax,[rbp-0x14]
  e26db7:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  e26dbb:	48 89 54 24 08       	mov    QWORD PTR [rsp+0x8],rdx
  e26dc0:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  e26dc4:	48 89 14 24          	mov    QWORD PTR [rsp],rdx
  e26dc8:	4d 89 c1             	mov    r9,r8
  e26dcb:	49 89 c8             	mov    r8,rcx
  e26dce:	48 89 c1             	mov    rcx,rax
  e26dd1:	89 fa                	mov    edx,edi
  e26dd3:	48 89 df             	mov    rdi,rbx
  e26dd6:	e8 03 2d 8b ff       	call   6d9ade
  e26ddb:	e9 24 02 00 00       	jmp    e27004
  e26de0:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  e26de4:	75 10                	jne    e26df6
  e26de6:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  e26dea:	75 0a                	jne    e26df6
  e26dec:	b8 01 00 00 00       	mov    eax,0x1
  e26df1:	e9 62 02 00 00       	jmp    e27058
  e26df6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26dfa:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e26e00:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e26e03:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26e07:	8b 80 94 00 00 00    	mov    eax,DWORD PTR [rax+0x94]
  e26e0d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e26e10:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26e14:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e26e1a:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e26e1d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26e21:	8b 80 9c 00 00 00    	mov    eax,DWORD PTR [rax+0x9c]
  e26e27:	03 45 c4             	add    eax,DWORD PTR [rbp-0x3c]
  e26e2a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e26e2d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26e31:	8b 80 a0 00 00 00    	mov    eax,DWORD PTR [rax+0xa0]
  e26e37:	03 45 c0             	add    eax,DWORD PTR [rbp-0x40]
  e26e3a:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e26e3d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e26e40:	85 c0                	test   eax,eax
  e26e42:	79 16                	jns    e26e5a
  e26e44:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26e47:	83 e8 01             	sub    eax,0x1
  e26e4a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e26e4d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e26e50:	05 00 80 00 00       	add    eax,0x8000
  e26e55:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e26e58:	eb 1e                	jmp    e26e78
  e26e5a:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e26e5d:	3d 00 80 00 00       	cmp    eax,0x8000
  e26e62:	7e 14                	jle    e26e78
  e26e64:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26e67:	83 c0 01             	add    eax,0x1
  e26e6a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e26e6d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e26e70:	2d 00 80 00 00       	sub    eax,0x8000
  e26e75:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e26e78:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e26e7b:	85 c0                	test   eax,eax
  e26e7d:	79 16                	jns    e26e95
  e26e7f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26e82:	83 e8 01             	sub    eax,0x1
  e26e85:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e26e88:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e26e8b:	05 00 80 00 00       	add    eax,0x8000
  e26e90:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e26e93:	eb 1e                	jmp    e26eb3
  e26e95:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e26e98:	3d 00 80 00 00       	cmp    eax,0x8000
  e26e9d:	7e 14                	jle    e26eb3
  e26e9f:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26ea2:	83 c0 01             	add    eax,0x1
  e26ea5:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e26ea8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e26eab:	2d 00 80 00 00       	sub    eax,0x8000
  e26eb0:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e26eb3:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26eb6:	85 c0                	test   eax,eax
  e26eb8:	79 4d                	jns    e26f07
  e26eba:	48 8b 05 a7 70 06 01 	mov    rax,QWORD PTR [rip+0x10670a7]        # 1e8df68
  e26ec1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e26ec4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26ec8:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26ecb:	48 98                	cdqe
  e26ecd:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e26ed4:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26ed8:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26edc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26ee0:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e26ee6:	48 98                	cdqe
  e26ee8:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26eef:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26ef3:	8b 80 30 01 00 00    	mov    eax,DWORD PTR [rax+0x130]
  e26ef9:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e26efc:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26eff:	83 c0 10             	add    eax,0x10
  e26f02:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e26f05:	eb 53                	jmp    e26f5a
  e26f07:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26f0a:	83 f8 0f             	cmp    eax,0xf
  e26f0d:	7e 4b                	jle    e26f5a
  e26f0f:	48 8b 05 52 70 06 01 	mov    rax,QWORD PTR [rip+0x1067052]        # 1e8df68
  e26f16:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e26f19:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26f1d:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26f20:	48 98                	cdqe
  e26f22:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e26f29:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26f2d:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26f31:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26f35:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e26f3b:	48 98                	cdqe
  e26f3d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26f44:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26f48:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  e26f4e:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e26f51:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e26f54:	83 e8 10             	sub    eax,0x10
  e26f57:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e26f5a:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e26f5d:	85 c0                	test   eax,eax
  e26f5f:	79 0a                	jns    e26f6b
  e26f61:	b8 00 00 00 00       	mov    eax,0x0
  e26f66:	e9 ed 00 00 00       	jmp    e27058
  e26f6b:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26f6e:	85 c0                	test   eax,eax
  e26f70:	79 46                	jns    e26fb8
  e26f72:	48 8b 05 ef 6f 06 01 	mov    rax,QWORD PTR [rip+0x1066fef]        # 1e8df68
  e26f79:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e26f7c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26f80:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26f83:	48 98                	cdqe
  e26f85:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e26f8c:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26f90:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26f94:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e26f97:	48 98                	cdqe
  e26f99:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26fa0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26fa4:	8b 80 38 01 00 00    	mov    eax,DWORD PTR [rax+0x138]
  e26faa:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e26fad:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26fb0:	83 c0 20             	add    eax,0x20
  e26fb3:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e26fb6:	eb 4c                	jmp    e27004
  e26fb8:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26fbb:	83 f8 1f             	cmp    eax,0x1f
  e26fbe:	7e 44                	jle    e27004
  e26fc0:	48 8b 05 a1 6f 06 01 	mov    rax,QWORD PTR [rip+0x1066fa1]        # 1e8df68
  e26fc7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e26fca:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e26fce:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e26fd1:	48 98                	cdqe
  e26fd3:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e26fda:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26fde:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  e26fe2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e26fe5:	48 98                	cdqe
  e26fe7:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  e26fee:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e26ff2:	8b 80 28 01 00 00    	mov    eax,DWORD PTR [rax+0x128]
  e26ff8:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e26ffb:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  e26ffe:	83 e8 20             	sub    eax,0x20
  e27001:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e27004:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e27007:	85 c0                	test   eax,eax
  e27009:	79 07                	jns    e27012
  e2700b:	b8 00 00 00 00       	mov    eax,0x0
  e27010:	eb 46                	jmp    e27058
  e27012:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e27015:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27019:	89 90 90 00 00 00    	mov    DWORD PTR [rax+0x90],edx
  e2701f:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  e27022:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27026:	89 90 94 00 00 00    	mov    DWORD PTR [rax+0x94],edx
  e2702c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e2702f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27033:	89 90 98 00 00 00    	mov    DWORD PTR [rax+0x98],edx
  e27039:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  e2703c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e27040:	89 90 9c 00 00 00    	mov    DWORD PTR [rax+0x9c],edx
  e27046:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e27049:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e2704d:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  e27053:	b8 01 00 00 00       	mov    eax,0x1
  e27058:	48 83 c4 48          	add    rsp,0x48
  e2705c:	5b                   	pop    rbx
  e2705d:	c9                   	leave
  e2705e:	c3                   	ret
