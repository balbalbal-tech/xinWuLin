  6c3b52:	55                   	push   rbp
  6c3b53:	48 89 e5             	mov    rbp,rsp
  6c3b56:	41 54                	push   r12
  6c3b58:	53                   	push   rbx
  6c3b59:	48 83 ec 60          	sub    rsp,0x60
  6c3b5d:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  6c3b61:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3b65:	48 89 c7             	mov    rdi,rax
  6c3b68:	e8 91 6f df ff       	call   4baafe
  6c3b6d:	ba 00 00 00 00       	mov    edx,0x0
  6c3b72:	be 00 00 00 00       	mov    esi,0x0
  6c3b77:	48 8d 3d aa e7 cf 00 	lea    rdi,[rip+0xcfe7aa]        # 13c2328
  6c3b7e:	e8 51 65 89 00       	call   f5a0d4
  6c3b83:	48 89 c2             	mov    rdx,rax
  6c3b86:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3b8a:	48 89 d6             	mov    rsi,rdx
  6c3b8d:	48 89 c7             	mov    rdi,rax
  6c3b90:	e8 39 6f df ff       	call   4baace
  6c3b95:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3b99:	48 89 c7             	mov    rdi,rax
  6c3b9c:	e8 8d 6f df ff       	call   4bab2e
  6c3ba1:	83 f0 01             	xor    eax,0x1
  6c3ba4:	84 c0                	test   al,al
  6c3ba6:	74 27                	je     6c3bcf
  6c3ba8:	48 8d 15 79 e7 cf 00 	lea    rdx,[rip+0xcfe779]        # 13c2328
  6c3baf:	48 8d 35 52 e5 cf 00 	lea    rsi,[rip+0xcfe552]        # 13c2108
  6c3bb6:	bf 03 00 00 01       	mov    edi,0x1000003
  6c3bbb:	b8 00 00 00 00       	mov    eax,0x0
  6c3bc0:	e8 d7 c6 89 00       	call   f6029c
  6c3bc5:	bb 00 00 00 00       	mov    ebx,0x0
  6c3bca:	e9 e1 00 00 00       	jmp    6c3cb0
  6c3bcf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6c3bd3:	48 05 48 13 00 00    	add    rax,0x1348
  6c3bd9:	48 89 c7             	mov    rdi,rax
  6c3bdc:	e8 b5 71 00 00       	call   6cad96
  6c3be1:	c7 45 ec 02 00 00 00 	mov    DWORD PTR [rbp-0x14],0x2
  6c3be8:	eb 77                	jmp    6c3c61
  6c3bea:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6c3bf1:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3bf5:	48 89 c7             	mov    rdi,rax
  6c3bf8:	e8 49 6f df ff       	call   4bab46
  6c3bfd:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c3c00:	48 83 c2 48          	add    rdx,0x48
  6c3c04:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6c3c07:	48 8d 55 bc          	lea    rdx,[rbp-0x44]
  6c3c0b:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  6c3c0e:	41 b9 01 00 00 00    	mov    r9d,0x1
  6c3c14:	49 89 d0             	mov    r8,rdx
  6c3c17:	b9 00 00 00 00       	mov    ecx,0x0
  6c3c1c:	48 8d 15 31 e7 cf 00 	lea    rdx,[rip+0xcfe731]        # 13c2354
  6c3c23:	48 89 c7             	mov    rdi,rax
  6c3c26:	ff d3                	call   rbx
  6c3c28:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6c3c2c:	48 8d 90 48 13 00 00 	lea    rdx,[rax+0x1348]
  6c3c33:	48 8d 45 bc          	lea    rax,[rbp-0x44]
  6c3c37:	48 89 c6             	mov    rsi,rax
  6c3c3a:	48 89 d7             	mov    rdi,rdx
  6c3c3d:	e8 d0 70 00 00       	call   6cad12
  6c3c42:	48 89 c1             	mov    rcx,rax
  6c3c45:	89 d0                	mov    eax,edx
  6c3c47:	48 89 4d 90          	mov    QWORD PTR [rbp-0x70],rcx
  6c3c4b:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  6c3c4e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6c3c52:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  6c3c56:	0f b6 45 98          	movzx  eax,BYTE PTR [rbp-0x68]
  6c3c5a:	88 45 d8             	mov    BYTE PTR [rbp-0x28],al
  6c3c5d:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  6c3c61:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3c65:	48 89 c7             	mov    rdi,rax
  6c3c68:	e8 d9 6e df ff       	call   4bab46
  6c3c6d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6c3c70:	48 83 c2 28          	add    rdx,0x28
  6c3c74:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  6c3c77:	48 89 c7             	mov    rdi,rax
  6c3c7a:	ff d2                	call   rdx
  6c3c7c:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  6c3c7f:	0f 9d c0             	setge  al
  6c3c82:	84 c0                	test   al,al
  6c3c84:	0f 85 60 ff ff ff    	jne    6c3bea
  6c3c8a:	bb 01 00 00 00       	mov    ebx,0x1
  6c3c8f:	eb 1f                	jmp    6c3cb0
  6c3c91:	89 d3                	mov    ebx,edx
  6c3c93:	49 89 c4             	mov    r12,rax
  6c3c96:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3c9a:	48 89 c7             	mov    rdi,rax
  6c3c9d:	e8 72 6e df ff       	call   4bab14
  6c3ca2:	4c 89 e0             	mov    rax,r12
  6c3ca5:	48 63 d3             	movsxd rdx,ebx
  6c3ca8:	48 89 c7             	mov    rdi,rax
  6c3cab:	e8 78 7b d8 ff       	call   44b828
  6c3cb0:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  6c3cb4:	48 89 c7             	mov    rdi,rax
  6c3cb7:	e8 58 6e df ff       	call   4bab14
  6c3cbc:	89 d8                	mov    eax,ebx
  6c3cbe:	48 83 c4 60          	add    rsp,0x60
  6c3cc2:	5b                   	pop    rbx
  6c3cc3:	41 5c                	pop    r12
  6c3cc5:	c9                   	leave
  6c3cc6:	c3                   	ret
