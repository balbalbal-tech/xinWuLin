
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000060d976 <.data+0x20d976>:
  60d976:	55                   	push   rbp
  60d977:	48 89 e5             	mov    rbp,rsp
  60d97a:	53                   	push   rbx
  60d97b:	48 83 ec 48          	sub    rsp,0x48
  60d97f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  60d983:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60d987:	c6 80 d4 0c 00 00 00 	mov    BYTE PTR [rax+0xcd4],0x0
  60d98e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60d992:	48 05 98 0a 00 00    	add    rax,0xa98
  60d998:	48 89 c7             	mov    rdi,rax
  60d99b:	e8 08 4a ee ff       	call   0x4f23a8
  60d9a0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60d9a4:	e9 88 00 00 00       	jmp    0x60da31
  60d9a9:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9ad:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60d9b1:	84 c0                	test   al,al
  60d9b3:	74 6c                	je     0x60da21
  60d9b5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9b9:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60d9bd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9c1:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60d9c4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9c8:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60d9cb:	89 c1                	mov    ecx,eax
  60d9cd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9d1:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60d9d5:	0f be d0             	movsx  edx,al
  60d9d8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60d9dc:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60d9e0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60d9e4:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60d9eb:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60d9f2:	00
  60d9f3:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60d9fa:	00 00
  60d9fc:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60da03:	41 89 f1             	mov    r9d,esi
  60da06:	41 89 c8             	mov    r8d,ecx
  60da09:	89 d1                	mov    ecx,edx
  60da0b:	48 89 da             	mov    rdx,rbx
  60da0e:	48 89 c6             	mov    rsi,rax
  60da11:	48 8b 05 d0 ef 87 01 	mov    rax,QWORD PTR [rip+0x187efd0]        # 0x1e8c9e8
  60da18:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60da1c:	e8 dd 31 10 00       	call   0x710bfe
  60da21:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da25:	48 89 c7             	mov    rdi,rax
  60da28:	e8 df 48 ee ff       	call   0x4f230c
  60da2d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60da31:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60da36:	0f 95 c0             	setne  al
  60da39:	84 c0                	test   al,al
  60da3b:	0f 85 68 ff ff ff    	jne    0x60d9a9
  60da41:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60da45:	48 05 c8 0a 00 00    	add    rax,0xac8
  60da4b:	48 89 c7             	mov    rdi,rax
  60da4e:	e8 55 49 ee ff       	call   0x4f23a8
  60da53:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60da57:	e9 88 00 00 00       	jmp    0x60dae4
  60da5c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da60:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60da64:	84 c0                	test   al,al
  60da66:	74 6c                	je     0x60dad4
  60da68:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da6c:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60da70:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da74:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60da77:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da7b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60da7e:	89 c1                	mov    ecx,eax
  60da80:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da84:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60da88:	0f be d0             	movsx  edx,al
  60da8b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60da8f:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60da93:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60da97:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60da9e:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60daa5:	00
  60daa6:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60daad:	00 00
  60daaf:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60dab6:	41 89 f1             	mov    r9d,esi
  60dab9:	41 89 c8             	mov    r8d,ecx
  60dabc:	89 d1                	mov    ecx,edx
  60dabe:	48 89 da             	mov    rdx,rbx
  60dac1:	48 89 c6             	mov    rsi,rax
  60dac4:	48 8b 05 1d ef 87 01 	mov    rax,QWORD PTR [rip+0x187ef1d]        # 0x1e8c9e8
  60dacb:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60dacf:	e8 2a 31 10 00       	call   0x710bfe
  60dad4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60dad8:	48 89 c7             	mov    rdi,rax
  60dadb:	e8 2c 48 ee ff       	call   0x4f230c
  60dae0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60dae4:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60dae9:	0f 95 c0             	setne  al
  60daec:	84 c0                	test   al,al
  60daee:	0f 85 68 ff ff ff    	jne    0x60da5c
  60daf4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60daf8:	48 05 58 0b 00 00    	add    rax,0xb58
  60dafe:	48 89 c7             	mov    rdi,rax
  60db01:	e8 a2 48 ee ff       	call   0x4f23a8
  60db06:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60db0a:	e9 88 00 00 00       	jmp    0x60db97
  60db0f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db13:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60db17:	84 c0                	test   al,al
  60db19:	74 6c                	je     0x60db87
  60db1b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db1f:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60db23:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db27:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60db2a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db2e:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60db31:	89 c1                	mov    ecx,eax
  60db33:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db37:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60db3b:	0f be d0             	movsx  edx,al
  60db3e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db42:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60db46:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  60db4a:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60db51:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60db58:	00
  60db59:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60db60:	00 00
  60db62:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60db69:	41 89 f1             	mov    r9d,esi
  60db6c:	41 89 c8             	mov    r8d,ecx
  60db6f:	89 d1                	mov    ecx,edx
  60db71:	48 89 da             	mov    rdx,rbx
  60db74:	48 89 c6             	mov    rsi,rax
  60db77:	48 8b 05 6a ee 87 01 	mov    rax,QWORD PTR [rip+0x187ee6a]        # 0x1e8c9e8
  60db7e:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60db82:	e8 77 30 10 00       	call   0x710bfe
  60db87:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  60db8b:	48 89 c7             	mov    rdi,rax
  60db8e:	e8 79 47 ee ff       	call   0x4f230c
  60db93:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  60db97:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  60db9c:	0f 95 c0             	setne  al
  60db9f:	84 c0                	test   al,al
  60dba1:	0f 85 68 ff ff ff    	jne    0x60db0f
  60dba7:	48 83 c4 48          	add    rsp,0x48
  60dbab:	5b                   	pop    rbx
  60dbac:	c9                   	leave
  60dbad:	c3                   	ret
