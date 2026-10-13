
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004889ec:
  4889ec:	55                   	push   rbp
  4889ed:	48 89 e5             	mov    rbp,rsp
  4889f0:	53                   	push   rbx
  4889f1:	48 83 ec 48          	sub    rsp,0x48
  4889f5:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  4889f9:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  4889fc:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  4889ff:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  488a06:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  488a0d:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  488a14:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  488a1b:	eb 01                	jmp    488a1e
  488a1d:	90                   	nop
  488a1e:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  488a21:	83 f8 0b             	cmp    eax,0xb
  488a24:	0f 94 c0             	sete   al
  488a27:	0f b6 c0             	movzx  eax,al
  488a2a:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  488a2d:	48 8b 05 4c 2f ad 01 	mov    rax,QWORD PTR [rip+0x1ad2f4c]        # 1f5b980
  488a34:	48 8d 75 e0          	lea    rsi,[rbp-0x20]
  488a38:	48 8d 4d e4          	lea    rcx,[rbp-0x1c]
  488a3c:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  488a3f:	8b 5d b0             	mov    ebx,DWORD PTR [rbp-0x50]
  488a42:	49 89 f0             	mov    r8,rsi
  488a45:	89 de                	mov    esi,ebx
  488a47:	48 89 c7             	mov    rdi,rax
  488a4a:	e8 29 ba 1e 00       	call   674478
  488a4f:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  488a52:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  488a56:	0f 85 b0 00 00 00    	jne    488b0c
  488a5c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  488a5f:	89 c6                	mov    esi,eax
  488a61:	bf 20 b2 35 01       	mov    edi,0x135b220
  488a66:	b8 00 00 00 00       	mov    eax,0x0
  488a6b:	e8 f8 23 fc ff       	call   44ae68
  488a70:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488a74:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  488a77:	ba 01 00 00 00       	mov    edx,0x1
  488a7c:	89 ce                	mov    esi,ecx
  488a7e:	48 89 c7             	mov    rdi,rax
  488a81:	e8 5a 32 01 00       	call   49bce0
  488a86:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  488a8d:	00 
  488a8e:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  488a95:	00 
  488a96:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  488a9d:	00 
  488a9e:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  488aa5:	00 
  488aa6:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  488aaa:	7e 1e                	jle    488aca
  488aac:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  488aaf:	48 63 c8             	movsxd rcx,eax
  488ab2:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  488ab6:	48 8b 05 c3 2e ad 01 	mov    rax,QWORD PTR [rip+0x1ad2ec3]        # 1f5b980
  488abd:	be 00 00 00 00       	mov    esi,0x0
  488ac2:	48 89 c7             	mov    rdi,rax
  488ac5:	e8 8c ca 1e 00       	call   675556
  488aca:	8b 5d e4             	mov    ebx,DWORD PTR [rbp-0x1c]
  488acd:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488ad0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488ad4:	89 d6                	mov    esi,edx
  488ad6:	48 89 c7             	mov    rdi,rax
  488ad9:	e8 a0 d8 ff ff       	call   48637e
  488ade:	48 89 c1             	mov    rcx,rax
  488ae1:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488ae4:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  488ae8:	41 89 d9             	mov    r9d,ebx
  488aeb:	49 89 c8             	mov    r8,rcx
  488aee:	89 d1                	mov    ecx,edx
  488af0:	48 89 c2             	mov    rdx,rax
  488af3:	be 48 b2 35 01       	mov    esi,0x135b248
  488af8:	bf 06 00 00 00       	mov    edi,0x6
  488afd:	b8 00 00 00 00       	mov    eax,0x0
  488b02:	e8 95 77 ad 00       	call   f6029c
  488b07:	e9 d7 00 00 00       	jmp    488be3
  488b0c:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  488b10:	0f 84 07 ff ff ff    	je     488a1d
  488b16:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488b1a:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  488b1d:	ba 02 00 00 00       	mov    edx,0x2
  488b22:	89 ce                	mov    esi,ecx
  488b24:	48 89 c7             	mov    rdi,rax
  488b27:	e8 00 31 01 00       	call   49bc2c
  488b2c:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488b2f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488b33:	89 d6                	mov    esi,edx
  488b35:	48 89 c7             	mov    rdi,rax
  488b38:	e8 ff d8 ff ff       	call   48643c
  488b3d:	83 f0 01             	xor    eax,0x1
  488b40:	84 c0                	test   al,al
  488b42:	0f 84 9a 00 00 00    	je     488be2
  488b48:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  488b4f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488b53:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  488b56:	ba 01 00 00 00       	mov    edx,0x1
  488b5b:	89 ce                	mov    esi,ecx
  488b5d:	48 89 c7             	mov    rdi,rax
  488b60:	e8 7b 31 01 00       	call   49bce0
  488b65:	48 c7 45 c0 00 00 00 	mov    QWORD PTR [rbp-0x40],0x0
  488b6c:	00 
  488b6d:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  488b74:	00 
  488b75:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  488b7c:	00 
  488b7d:	48 c7 45 d8 00 00 00 	mov    QWORD PTR [rbp-0x28],0x0
  488b84:	00 
  488b85:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  488b89:	7e 1e                	jle    488ba9
  488b8b:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  488b8e:	48 63 c8             	movsxd rcx,eax
  488b91:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  488b95:	48 8b 05 e4 2d ad 01 	mov    rax,QWORD PTR [rip+0x1ad2de4]        # 1f5b980
  488b9c:	be 00 00 00 00       	mov    esi,0x0
  488ba1:	48 89 c7             	mov    rdi,rax
  488ba4:	e8 ad c9 1e 00       	call   675556
  488ba9:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488bac:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  488bb0:	89 d6                	mov    esi,edx
  488bb2:	48 89 c7             	mov    rdi,rax
  488bb5:	e8 c4 d7 ff ff       	call   48637e
  488bba:	48 89 c1             	mov    rcx,rax
  488bbd:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  488bc0:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  488bc4:	49 89 c8             	mov    r8,rcx
  488bc7:	89 d1                	mov    ecx,edx
  488bc9:	48 89 c2             	mov    rdx,rax
  488bcc:	be a0 b2 35 01       	mov    esi,0x135b2a0
  488bd1:	bf 06 00 00 00       	mov    edi,0x6
  488bd6:	b8 00 00 00 00       	mov    eax,0x0
  488bdb:	e8 bc 76 ad 00       	call   f6029c
  488be0:	eb 01                	jmp    488be3
  488be2:	90                   	nop
  488be3:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  488be6:	48 83 c4 48          	add    rsp,0x48
  488bea:	5b                   	pop    rbx
  488beb:	c9                   	leave
  488bec:	c3                   	ret
