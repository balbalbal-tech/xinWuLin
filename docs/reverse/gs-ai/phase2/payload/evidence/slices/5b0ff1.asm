# Bounded decoded slice; enclosing FDE 5afb1a..5b4483; not a full function
  5b0f76:	48 89 c7             	mov    rdi,rax
  5b0f79:	e8 ee a4 f0 ff       	call   4bb46c
  5b0f7e:	4c 89 e0             	mov    rax,r12
  5b0f81:	48 63 d3             	movsxd rdx,ebx
  5b0f84:	48 89 c7             	mov    rdi,rax
  5b0f87:	e8 9c a8 e9 ff       	call   44b828
  5b0f8c:	48 8d 85 90 fc ff ff 	lea    rax,[rbp-0x370]
  5b0f93:	48 89 c7             	mov    rdi,rax
  5b0f96:	e8 d1 a4 f0 ff       	call   4bb46c
  5b0f9b:	48 8b 05 c6 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcfc6]        # 1e8df68
  5b0fa2:	48 89 c7             	mov    rdi,rax
  5b0fa5:	e8 e0 3a f2 ff       	call   4d4a8a
  5b0faa:	89 c1                	mov    ecx,eax
  5b0fac:	ba b7 60 0b b6       	mov    edx,0xb60b60b7
  5b0fb1:	89 c8                	mov    eax,ecx
  5b0fb3:	f7 ea                	imul   edx
  5b0fb5:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5b0fb8:	89 c2                	mov    edx,eax
  5b0fba:	c1 fa 07             	sar    edx,0x7
  5b0fbd:	89 c8                	mov    eax,ecx
  5b0fbf:	c1 f8 1f             	sar    eax,0x1f
  5b0fc2:	89 d3                	mov    ebx,edx
  5b0fc4:	29 c3                	sub    ebx,eax
  5b0fc6:	89 d8                	mov    eax,ebx
  5b0fc8:	69 c0 b4 00 00 00    	imul   eax,eax,0xb4
  5b0fce:	89 ca                	mov    edx,ecx
  5b0fd0:	29 c2                	sub    edx,eax
  5b0fd2:	89 d0                	mov    eax,edx
  5b0fd4:	85 c0                	test   eax,eax
  5b0fd6:	0f 94 c0             	sete   al
  5b0fd9:	84 c0                	test   al,al
  5b0fdb:	0f 84 d4 0b 00 00    	je     5b1bb5
  5b0fe1:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0fe8:	48 05 40 12 00 00    	add    rax,0x1240
  5b0fee:	48 89 c7             	mov    rdi,rax
  5b0ff1:	e8 c2 0d 03 00       	call   5e1db8
  5b0ff6:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b0ffd:	48 89 c7             	mov    rdi,rax
  5b1000:	e8 e9 8e f0 ff       	call   4b9eee
  5b1005:	85 c0                	test   eax,eax
  5b1007:	0f 95 c0             	setne  al
  5b100a:	84 c0                	test   al,al
  5b100c:	0f 84 b5 00 00 00    	je     5b10c7
  5b1012:	48 8b 85 88 fb ff ff 	mov    rax,QWORD PTR [rbp-0x478]
  5b1019:	48 89 c7             	mov    rdi,rax
  5b101c:	e8 73 eb 04 00       	call   5ffb94
  5b1021:	48 89 85 20 fe ff ff 	mov    QWORD PTR [rbp-0x1e0],rax
  5b1028:	48 8b 85 20 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1e0]
  5b102f:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  5b1035:	48 89 c7             	mov    rdi,rax
  5b1038:	e8 7d 78 f6 ff       	call   5188ba
