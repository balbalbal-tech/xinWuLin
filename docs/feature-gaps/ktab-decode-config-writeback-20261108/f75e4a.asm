  f75e4a:	55                   	push   rbp
  f75e4b:	48 89 e5             	mov    rbp,rsp
  f75e4e:	41 54                	push   r12
  f75e50:	53                   	push   rbx
  f75e51:	48 81 ec 80 01 00 00 	sub    rsp,0x180
  f75e58:	c7 45 d0 5c 73 65 74 	mov    DWORD PTR [rbp-0x30],0x7465735c
  f75e5f:	c7 45 d4 74 69 6e 67 	mov    DWORD PTR [rbp-0x2c],0x676e6974
  f75e66:	c7 45 d8 73 5c 78 78 	mov    DWORD PTR [rbp-0x28],0x78785c73
  f75e6d:	c7 45 dc 5f 63 6f 6e 	mov    DWORD PTR [rbp-0x24],0x6e6f635f
  f75e74:	c7 45 e0 66 69 67 2e 	mov    DWORD PTR [rbp-0x20],0x2e676966
  f75e7b:	c7 45 e4 69 6e 69 00 	mov    DWORD PTR [rbp-0x1c],0x696e69
  f75e82:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75e86:	48 89 c7             	mov    rdi,rax
  f75e89:	e8 44 5a 4e ff       	call   45b8d2
  f75e8e:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  f75e95:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f75e99:	ba 00 00 00 00       	mov    edx,0x0
  f75e9e:	be 00 00 00 00       	mov    esi,0x0
  f75ea3:	48 89 c7             	mov    rdi,rax
  f75ea6:	e8 7d 0c fe ff       	call   f56b28
  f75eab:	48 89 c2             	mov    rdx,rax
  f75eae:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75eb2:	48 89 d6             	mov    rsi,rdx
  f75eb5:	48 89 c7             	mov    rdi,rax
  f75eb8:	e8 45 5a 4e ff       	call   45b902
  f75ebd:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75ec1:	48 89 c7             	mov    rdi,rax
  f75ec4:	e8 69 5a 4e ff       	call   45b932
  f75ec9:	83 f0 01             	xor    eax,0x1
  f75ecc:	84 c0                	test   al,al
  f75ece:	74 0a                	je     f75eda
  f75ed0:	bb 00 00 00 00       	mov    ebx,0x0
  f75ed5:	e9 f2 01 00 00       	jmp    f760cc
  f75eda:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75ede:	48 89 c7             	mov    rdi,rax
  f75ee1:	e8 64 5a 4e ff       	call   45b94a
  f75ee6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f75ee9:	48 83 c2 50          	add    rdx,0x50
  f75eed:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f75ef0:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  f75ef4:	49 89 d0             	mov    r8,rdx
  f75ef7:	b9 00 00 00 00       	mov    ecx,0x0
  f75efc:	48 8d 15 0b 76 60 00 	lea    rdx,[rip+0x60760b]        # 157d50e
  f75f03:	48 8d 35 0b 76 60 00 	lea    rsi,[rip+0x60760b]        # 157d515
  f75f0a:	48 89 c7             	mov    rdi,rax
  f75f0d:	ff d3                	call   rbx
  f75f0f:	85 c0                	test   eax,eax
  f75f11:	0f 95 c0             	setne  al
  f75f14:	84 c0                	test   al,al
  f75f16:	74 1e                	je     f75f36
  f75f18:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  f75f1b:	83 f8 01             	cmp    eax,0x1
  f75f1e:	75 0c                	jne    f75f2c
  f75f20:	48 8b 05 11 7f f1 00 	mov    rax,QWORD PTR [rip+0xf17f11]        # 1e8de38
  f75f27:	c6 00 01             	mov    BYTE PTR [rax],0x1
  f75f2a:	eb 0a                	jmp    f75f36
  f75f2c:	48 8b 05 05 7f f1 00 	mov    rax,QWORD PTR [rip+0xf17f05]        # 1e8de38
  f75f33:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f75f36:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75f3a:	48 89 c7             	mov    rdi,rax
  f75f3d:	e8 08 5a 4e ff       	call   45b94a
  f75f42:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f75f45:	48 83 c2 50          	add    rdx,0x50
  f75f49:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f75f4c:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  f75f50:	49 89 d0             	mov    r8,rdx
  f75f53:	b9 00 00 00 00       	mov    ecx,0x0
  f75f58:	48 8d 15 bb 75 60 00 	lea    rdx,[rip+0x6075bb]        # 157d51a
  f75f5f:	48 8d 35 ba 75 60 00 	lea    rsi,[rip+0x6075ba]        # 157d520
  f75f66:	48 89 c7             	mov    rdi,rax
  f75f69:	ff d3                	call   rbx
  f75f6b:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  f75f72:	e9 14 01 00 00       	jmp    f7608b
  f75f77:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  f75f7a:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  f75f81:	89 d1                	mov    ecx,edx
  f75f83:	48 8d 15 a1 75 60 00 	lea    rdx,[rip+0x6075a1]        # 157d52b
  f75f8a:	48 8d 35 9d 75 60 00 	lea    rsi,[rip+0x60759d]        # 157d52e
  f75f91:	48 89 c7             	mov    rdi,rax
  f75f94:	b8 00 00 00 00       	mov    eax,0x0
  f75f99:	e8 1a 60 4d ff       	call   44bfb8
  f75f9e:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f75fa2:	48 89 c7             	mov    rdi,rax
  f75fa5:	e8 a0 59 4e ff       	call   45b94a
  f75faa:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f75fad:	48 83 c2 48          	add    rdx,0x48
  f75fb1:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  f75fb4:	48 8d 8d 70 fe ff ff 	lea    rcx,[rbp-0x190]
  f75fbb:	48 8d 95 70 ff ff ff 	lea    rdx,[rbp-0x90]
  f75fc2:	41 b9 00 01 00 00    	mov    r9d,0x100
  f75fc8:	49 89 c8             	mov    r8,rcx
  f75fcb:	48 8d 0d 3b 75 60 00 	lea    rcx,[rip+0x60753b]        # 157d50d
  f75fd2:	48 8d 35 47 75 60 00 	lea    rsi,[rip+0x607547]        # 157d520
  f75fd9:	48 89 c7             	mov    rdi,rax
  f75fdc:	ff d3                	call   rbx
  f75fde:	85 c0                	test   eax,eax
  f75fe0:	0f 95 c0             	setne  al
  f75fe3:	84 c0                	test   al,al
  f75fe5:	0f 84 9c 00 00 00    	je     f76087
  f75feb:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  f75ff2:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f75ff5:	84 c0                	test   al,al
  f75ff7:	0f 84 8a 00 00 00    	je     f76087
  f75ffd:	48 8d 45 eb          	lea    rax,[rbp-0x15]
  f76001:	48 89 c7             	mov    rdi,rax
  f76004:	e8 5f 5e 4d ff       	call   44be68
  f76009:	48 8d 55 eb          	lea    rdx,[rbp-0x15]
  f7600d:	48 8d 8d 70 fe ff ff 	lea    rcx,[rbp-0x190]
  f76014:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f76018:	48 89 ce             	mov    rsi,rcx
  f7601b:	48 89 c7             	mov    rdi,rax
  f7601e:	e8 a5 61 4d ff       	call   44c1c8
  f76023:	eb 19                	jmp    f7603e
  f76025:	89 d3                	mov    ebx,edx
  f76027:	49 89 c4             	mov    r12,rax
  f7602a:	48 8d 45 eb          	lea    rax,[rbp-0x15]
  f7602e:	48 89 c7             	mov    rdi,rax
  f76031:	e8 a2 62 4d ff       	call   44c2d8
  f76036:	4c 89 e0             	mov    rax,r12
  f76039:	48 63 d3             	movsxd rdx,ebx
  f7603c:	eb 6f                	jmp    f760ad
  f7603e:	48 8d 45 eb          	lea    rax,[rbp-0x15]
  f76042:	48 89 c7             	mov    rdi,rax
  f76045:	e8 8e 62 4d ff       	call   44c2d8
  f7604a:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f7604e:	48 89 c6             	mov    rsi,rax
  f76051:	48 8b 05 48 6b f1 00 	mov    rax,QWORD PTR [rip+0xf16b48]        # 1e8cba0
  f76058:	48 89 c7             	mov    rdi,rax
  f7605b:	e8 4e a3 b0 ff       	call   a803ae
  f76060:	eb 19                	jmp    f7607b
  f76062:	89 d3                	mov    ebx,edx
  f76064:	49 89 c4             	mov    r12,rax
  f76067:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f7606b:	48 89 c7             	mov    rdi,rax
  f7606e:	e8 35 61 4d ff       	call   44c1a8
  f76073:	4c 89 e0             	mov    rax,r12
  f76076:	48 63 d3             	movsxd rdx,ebx
  f76079:	eb 32                	jmp    f760ad
  f7607b:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  f7607f:	48 89 c7             	mov    rdi,rax
  f76082:	e8 21 61 4d ff       	call   44c1a8
  f76087:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  f7608b:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  f7608e:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  f76091:	0f 9e c0             	setle  al
  f76094:	84 c0                	test   al,al
  f76096:	0f 85 db fe ff ff    	jne    f75f77
  f7609c:	48 8b 05 fd 68 f1 00 	mov    rax,QWORD PTR [rip+0xf168fd]        # 1e8c9a0
  f760a3:	c6 00 01             	mov    BYTE PTR [rax],0x1
  f760a6:	bb 01 00 00 00       	mov    ebx,0x1
  f760ab:	eb 1f                	jmp    f760cc
  f760ad:	89 d3                	mov    ebx,edx
  f760af:	49 89 c4             	mov    r12,rax
  f760b2:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f760b6:	48 89 c7             	mov    rdi,rax
  f760b9:	e8 2a 58 4e ff       	call   45b8e8
  f760be:	4c 89 e0             	mov    rax,r12
  f760c1:	48 63 d3             	movsxd rdx,ebx
  f760c4:	48 89 c7             	mov    rdi,rax
  f760c7:	e8 5c 57 4d ff       	call   44b828
  f760cc:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f760d0:	48 89 c7             	mov    rdi,rax
  f760d3:	e8 10 58 4e ff       	call   45b8e8
  f760d8:	89 d8                	mov    eax,ebx
  f760da:	48 81 c4 80 01 00 00 	add    rsp,0x180
  f760e1:	5b                   	pop    rbx
  f760e2:	41 5c                	pop    r12
  f760e4:	c9                   	leave
  f760e5:	c3                   	ret
