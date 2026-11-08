  779c3a:	55                   	push   rbp
  779c3b:	48 89 e5             	mov    rbp,rsp
  779c3e:	41 54                	push   r12
  779c40:	53                   	push   rbx
  779c41:	48 81 ec 50 07 00 00 	sub    rsp,0x750
  779c48:	48 89 bd b8 f8 ff ff 	mov    QWORD PTR [rbp-0x748],rdi
  779c4f:	89 b5 b4 f8 ff ff    	mov    DWORD PTR [rbp-0x74c],esi
  779c55:	89 95 b0 f8 ff ff    	mov    DWORD PTR [rbp-0x750],edx
  779c5b:	89 8d ac f8 ff ff    	mov    DWORD PTR [rbp-0x754],ecx
  779c61:	44 89 85 a8 f8 ff ff 	mov    DWORD PTR [rbp-0x758],r8d
  779c68:	44 89 8d a4 f8 ff ff 	mov    DWORD PTR [rbp-0x75c],r9d
  779c6f:	48 8b 05 52 48 71 01 	mov    rax,QWORD PTR [rip+0x1714852]        # 1e8e4c8
  779c76:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  779c7d:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  779c81:	48 89 d6             	mov    rsi,rdx
  779c84:	48 89 c7             	mov    rdi,rax
  779c87:	e8 e4 b7 00 00       	call   785470
  779c8c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  779c8f:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  779c93:	0f 84 6b 01 00 00    	je     779e04
  779c99:	48 8d 85 c0 f8 ff ff 	lea    rax,[rbp-0x740]
  779ca0:	48 89 c7             	mov    rdi,rax
  779ca3:	e8 5c 0e fd ff       	call   74ab04
  779ca8:	48 8d b5 c0 f8 ff ff 	lea    rsi,[rbp-0x740]
  779caf:	8b 8d a4 f8 ff ff    	mov    ecx,DWORD PTR [rbp-0x75c]
  779cb5:	8b 95 a8 f8 ff ff    	mov    edx,DWORD PTR [rbp-0x758]
  779cbb:	8b 9d b4 f8 ff ff    	mov    ebx,DWORD PTR [rbp-0x74c]
  779cc1:	48 8b 85 b8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x748]
  779cc8:	49 89 f1             	mov    r9,rsi
  779ccb:	41 b8 00 00 00 00    	mov    r8d,0x0
  779cd1:	89 de                	mov    esi,ebx
  779cd3:	48 89 c7             	mov    rdi,rax
  779cd6:	e8 cb 11 00 00       	call   77aea6
  779cdb:	83 bd b4 f8 ff ff 00 	cmp    DWORD PTR [rbp-0x74c],0x0
  779ce2:	75 0c                	jne    779cf0
  779ce4:	8b 85 b0 f8 ff ff    	mov    eax,DWORD PTR [rbp-0x750]
  779cea:	89 85 30 f9 ff ff    	mov    DWORD PTR [rbp-0x6d0],eax
  779cf0:	83 bd ac f8 ff ff 00 	cmp    DWORD PTR [rbp-0x754],0x0
  779cf7:	7e 0d                	jle    779d06
  779cf9:	8b 85 ac f8 ff ff    	mov    eax,DWORD PTR [rbp-0x754]
  779cff:	66 89 85 34 f9 ff ff 	mov    WORD PTR [rbp-0x6cc],ax
  779d06:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d0a:	48 8d 90 c0 05 00 00 	lea    rdx,[rax+0x5c0]
  779d11:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  779d15:	48 89 d6             	mov    rsi,rdx
  779d18:	48 89 c7             	mov    rdi,rax
  779d1b:	e8 a8 a3 00 00       	call   7840c8
  779d20:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d24:	48 8d 95 c0 f8 ff ff 	lea    rdx,[rbp-0x740]
  779d2b:	48 89 d6             	mov    rsi,rdx
  779d2e:	48 89 c7             	mov    rdi,rax
  779d31:	e8 9e a5 00 00       	call   7842d4
  779d36:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d3a:	48 8d 90 c0 05 00 00 	lea    rdx,[rax+0x5c0]
  779d41:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  779d45:	48 89 c6             	mov    rsi,rax
  779d48:	48 89 d7             	mov    rdi,rdx
  779d4b:	e8 40 a5 00 00       	call   784290
  779d50:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d54:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  779d57:	89 d6                	mov    esi,edx
  779d59:	48 89 c7             	mov    rdi,rax
  779d5c:	e8 27 55 fd ff       	call   74f288
  779d61:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  779d65:	48 8b 85 b8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x748]
  779d6c:	48 89 d6             	mov    rsi,rdx
  779d6f:	48 89 c7             	mov    rdi,rax
  779d72:	e8 fd 10 00 00       	call   77ae74
  779d77:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d7b:	48 89 c7             	mov    rdi,rax
  779d7e:	e8 03 2b fd ff       	call   74c886
  779d83:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779d87:	be 01 00 00 00       	mov    esi,0x1
  779d8c:	48 89 c7             	mov    rdi,rax
  779d8f:	e8 88 01 d4 ff       	call   4b9f1c
  779d94:	85 c0                	test   eax,eax
  779d96:	0f 95 c0             	setne  al
  779d99:	84 c0                	test   al,al
  779d9b:	74 0c                	je     779da9
  779d9d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  779da1:	48 89 c7             	mov    rdi,rax
  779da4:	e8 c5 2b fd ff       	call   74c96e
  779da9:	8b 5d ec             	mov    ebx,DWORD PTR [rbp-0x14]
  779dac:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  779db0:	48 89 c7             	mov    rdi,rax
  779db3:	e8 08 4b d4 ff       	call   4be8c0
  779db8:	48 8d 85 c0 f8 ff ff 	lea    rax,[rbp-0x740]
  779dbf:	48 89 c7             	mov    rdi,rax
  779dc2:	e8 1f 0f fd ff       	call   74ace6
  779dc7:	eb 40                	jmp    779e09
  779dc9:	89 d3                	mov    ebx,edx
  779dcb:	49 89 c4             	mov    r12,rax
  779dce:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  779dd2:	48 89 c7             	mov    rdi,rax
  779dd5:	e8 e6 4a d4 ff       	call   4be8c0
  779dda:	4c 89 e0             	mov    rax,r12
  779ddd:	48 63 d3             	movsxd rdx,ebx
  779de0:	eb 00                	jmp    779de2
  779de2:	89 d3                	mov    ebx,edx
  779de4:	49 89 c4             	mov    r12,rax
  779de7:	48 8d 85 c0 f8 ff ff 	lea    rax,[rbp-0x740]
  779dee:	48 89 c7             	mov    rdi,rax
  779df1:	e8 f0 0e fd ff       	call   74ace6
  779df6:	4c 89 e0             	mov    rax,r12
  779df9:	48 63 d3             	movsxd rdx,ebx
  779dfc:	48 89 c7             	mov    rdi,rax
  779dff:	e8 24 1a cd ff       	call   44b828
  779e04:	bb 00 00 00 00       	mov    ebx,0x0
  779e09:	89 d8                	mov    eax,ebx
  779e0b:	48 81 c4 50 07 00 00 	add    rsp,0x750
  779e12:	5b                   	pop    rbx
  779e13:	41 5c                	pop    r12
  779e15:	c9                   	leave
  779e16:	c3                   	ret
