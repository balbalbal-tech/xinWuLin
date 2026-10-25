
cloudlane-task-native-inventory/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005f6c76:
  5f6c76:	55                   	push   rbp
  5f6c77:	48 89 e5             	mov    rbp,rsp
  5f6c7a:	41 54                	push   r12
  5f6c7c:	53                   	push   rbx
  5f6c7d:	48 81 ec 80 02 00 00 	sub    rsp,0x280
  5f6c84:	48 89 bd 78 fd ff ff 	mov    QWORD PTR [rbp-0x288],rdi
  5f6c8b:	48 83 bd 78 fd ff ff 	cmp    QWORD PTR [rbp-0x288],0x0
  5f6c92:	00 
  5f6c93:	74 0e                	je     5f6ca3
  5f6c95:	48 8b 85 78 fd ff ff 	mov    rax,QWORD PTR [rbp-0x288]
  5f6c9c:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  5f6c9f:	84 c0                	test   al,al
  5f6ca1:	75 0a                	jne    5f6cad
  5f6ca3:	bb 00 00 00 00       	mov    ebx,0x0
  5f6ca8:	e9 77 01 00 00       	jmp    5f6e24
  5f6cad:	48 8b 8d 78 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x288]
  5f6cb4:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6cbb:	ba c8 00 00 00       	mov    edx,0xc8
  5f6cc0:	48 89 ce             	mov    rsi,rcx
  5f6cc3:	48 89 c7             	mov    rdi,rax
  5f6cc6:	e8 3d 43 e5 ff       	call   44b008
  5f6ccb:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6cd2:	48 89 c7             	mov    rdi,rax
  5f6cd5:	e8 42 e0 96 00       	call   f64d1c
  5f6cda:	48 8d 85 50 fe ff ff 	lea    rax,[rbp-0x1b0]
  5f6ce1:	48 89 c7             	mov    rdi,rax
  5f6ce4:	e8 2d 73 00 00       	call   5fe016
  5f6ce9:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6cf0:	48 8d 95 50 fe ff ff 	lea    rdx,[rbp-0x1b0]
  5f6cf7:	48 83 c2 08          	add    rdx,0x8
  5f6cfb:	48 89 c6             	mov    rsi,rax
  5f6cfe:	48 89 d7             	mov    rdi,rdx
  5f6d01:	e8 e2 46 e5 ff       	call   44b3e8
  5f6d06:	48 8d 85 50 fe ff ff 	lea    rax,[rbp-0x1b0]
  5f6d0d:	48 89 c6             	mov    rsi,rax
  5f6d10:	48 8b 05 81 6d 89 01 	mov    rax,QWORD PTR [rip+0x1896d81]        # 1e8da98
  5f6d17:	48 89 c7             	mov    rdi,rax
  5f6d1a:	e8 43 73 00 00       	call   5fe062
  5f6d1f:	84 c0                	test   al,al
  5f6d21:	74 0c                	je     5f6d2f
  5f6d23:	48 8b 9d 50 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x1b0]
  5f6d2a:	e9 e6 00 00 00       	jmp    5f6e15
  5f6d2f:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6d36:	48 89 c7             	mov    rdi,rax
  5f6d39:	e8 ee fa ff ff       	call   5f682c
  5f6d3e:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5f6d42:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5f6d47:	0f 84 84 00 00 00    	je     5f6dd1
  5f6d4d:	48 8d 85 80 fd ff ff 	lea    rax,[rbp-0x280]
  5f6d54:	48 89 c7             	mov    rdi,rax
  5f6d57:	e8 ba 72 00 00       	call   5fe016
  5f6d5c:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6d63:	48 8d 95 80 fd ff ff 	lea    rdx,[rbp-0x280]
  5f6d6a:	48 83 c2 08          	add    rdx,0x8
  5f6d6e:	48 89 c6             	mov    rsi,rax
  5f6d71:	48 89 d7             	mov    rdi,rdx
  5f6d74:	e8 6f 46 e5 ff       	call   44b3e8
  5f6d79:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5f6d7d:	48 89 85 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rax
  5f6d84:	48 8d 85 80 fd ff ff 	lea    rax,[rbp-0x280]
  5f6d8b:	48 89 c6             	mov    rsi,rax
  5f6d8e:	48 8b 05 03 6d 89 01 	mov    rax,QWORD PTR [rip+0x1896d03]        # 1e8da98
  5f6d95:	48 89 c7             	mov    rdi,rax
  5f6d98:	e8 37 73 00 00       	call   5fe0d4
  5f6d9d:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  5f6da4:	48 8d 85 80 fd ff ff 	lea    rax,[rbp-0x280]
  5f6dab:	48 89 c7             	mov    rdi,rax
  5f6dae:	e8 79 72 00 00       	call   5fe02c
  5f6db3:	eb 60                	jmp    5f6e15
  5f6db5:	89 d3                	mov    ebx,edx
  5f6db7:	49 89 c4             	mov    r12,rax
  5f6dba:	48 8d 85 80 fd ff ff 	lea    rax,[rbp-0x280]
  5f6dc1:	48 89 c7             	mov    rdi,rax
  5f6dc4:	e8 63 72 00 00       	call   5fe02c
  5f6dc9:	4c 89 e0             	mov    rax,r12
  5f6dcc:	48 63 d3             	movsxd rdx,ebx
  5f6dcf:	eb 22                	jmp    5f6df3
  5f6dd1:	48 8d 85 20 ff ff ff 	lea    rax,[rbp-0xe0]
  5f6dd8:	48 89 c6             	mov    rsi,rax
  5f6ddb:	48 8d 3d 16 2c da 00 	lea    rdi,[rip+0xda2c16]        # 13999f8
  5f6de2:	b8 00 00 00 00       	mov    eax,0x0
  5f6de7:	e8 7c 40 e5 ff       	call   44ae68
  5f6dec:	bb 00 00 00 00       	mov    ebx,0x0
  5f6df1:	eb 22                	jmp    5f6e15
  5f6df3:	89 d3                	mov    ebx,edx
  5f6df5:	49 89 c4             	mov    r12,rax
  5f6df8:	48 8d 85 50 fe ff ff 	lea    rax,[rbp-0x1b0]
  5f6dff:	48 89 c7             	mov    rdi,rax
  5f6e02:	e8 25 72 00 00       	call   5fe02c
  5f6e07:	4c 89 e0             	mov    rax,r12
  5f6e0a:	48 63 d3             	movsxd rdx,ebx
  5f6e0d:	48 89 c7             	mov    rdi,rax
  5f6e10:	e8 13 4a e5 ff       	call   44b828
  5f6e15:	48 8d 85 50 fe ff ff 	lea    rax,[rbp-0x1b0]
  5f6e1c:	48 89 c7             	mov    rdi,rax
  5f6e1f:	e8 08 72 00 00       	call   5fe02c
  5f6e24:	48 89 d8             	mov    rax,rbx
  5f6e27:	48 81 c4 80 02 00 00 	add    rsp,0x280
  5f6e2e:	5b                   	pop    rbx
  5f6e2f:	41 5c                	pop    r12
  5f6e31:	c9                   	leave
  5f6e32:	c3                   	ret
