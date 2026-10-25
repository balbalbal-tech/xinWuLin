
bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f6fc6:
  5f6fc6:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f6fcd:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6fd2:	be 00 00 00 00       	mov    esi,0x0
  5f6fd7:	48 89 c7             	mov    rdi,rax
  5f6fda:	e8 89 42 e5 ff       	call   44b268
  5f6fdf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fe6:	48 89 c7             	mov    rdi,rax
  5f6fe9:	e8 58 3b ec ff       	call   4bab46
  5f6fee:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6ff1:	48 83 c2 38          	add    rdx,0x38
  5f6ff5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6ff8:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f6fff:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7002:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7008:	49 89 d0             	mov    r8,rdx
  5f700b:	48 8d 0d 06 2a da 00 	lea    rcx,[rip+0xda2a06]        # 1399a18
  5f7012:	ba 01 00 00 00       	mov    edx,0x1
  5f7017:	48 89 c7             	mov    rdi,rax
  5f701a:	ff d3                	call   rbx
  5f701c:	0f b6 85 b0 fb ff ff 	movzx  eax,BYTE PTR [rbp-0x450]
  5f7023:	84 c0                	test   al,al
  5f7025:	0f 84 1f 0d 00 00    	je     5f7d4a
  5f702b:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7032:	48 89 c7             	mov    rdi,rax
  5f7035:	e8 9e 43 e5 ff       	call   44b3d8
  5f703a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5f703d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5f7040:	83 f8 3f             	cmp    eax,0x3f
  5f7043:	76 42                	jbe    5f7087
  5f7045:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  5f7048:	48 8d 8d b0 fb ff ff 	lea    rcx,[rbp-0x450]
  5f704f:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5f7052:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f7059:	48 c7 04 24 40 00 00 	mov    QWORD PTR [rsp],0x40
  5f7060:	00 
  5f7061:	41 89 d9             	mov    r9d,ebx
  5f7064:	49 89 c8             	mov    r8,rcx
  5f7067:	89 d1                	mov    ecx,edx
  5f7069:	48 89 c2             	mov    rdx,rax
  5f706c:	48 8d 35 ad 29 da 00 	lea    rsi,[rip+0xda29ad]        # 1399a20
  5f7073:	bf 03 00 00 01       	mov    edi,0x1000003
  5f7078:	b8 00 00 00 00       	mov    eax,0x0
  5f707d:	e8 1a 92 96 00       	call   f6029c
  5f7082:	e9 c4 0c 00 00       	jmp    5f7d4b
  5f7087:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f708e:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7095:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  5f7099:	ba 40 00 00 00       	mov    edx,0x40
  5f709e:	48 89 c6             	mov    rsi,rax
  5f70a1:	48 89 cf             	mov    rdi,rcx
  5f70a4:	e8 5f 3f e5 ff       	call   44b008
  5f70a9:	c6 85 83 fa ff ff 00 	mov    BYTE PTR [rbp-0x57d],0x0
  5f70b0:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f70b7:	48 83 c0 04          	add    rax,0x4
  5f70bb:	ba 00 00 00 00       	mov    edx,0x0
  5f70c0:	48 89 c6             	mov    rsi,rax
  5f70c3:	48 8b 05 1e 59 89 01 	mov    rax,QWORD PTR [rip+0x189591e]        # 1e8c9e8
  5f70ca:	48 89 c7             	mov    rdi,rax
  5f70cd:	e8 98 bf eb ff       	call   4b306a
  5f70d2:	89 85 dc fc ff ff    	mov    DWORD PTR [rbp-0x324],eax
  5f70d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f70db:	89 85 40 fa ff ff    	mov    DWORD PTR [rbp-0x5c0],eax


bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f7c60:
  5f7c60:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7c67:	48 89 c7             	mov    rdi,rax
  5f7c6a:	e8 d7 2e ec ff       	call   4bab46
  5f7c6f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7c72:	48 83 c2 38          	add    rdx,0x38
  5f7c76:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7c79:	48 8d 95 30 fc ff ff 	lea    rdx,[rbp-0x3d0]
  5f7c80:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7c83:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f7c89:	49 89 d0             	mov    r8,rdx
  5f7c8c:	48 8d 0d 85 1d da 00 	lea    rcx,[rip+0xda1d85]        # 1399a18
  5f7c93:	ba 35 00 00 00       	mov    edx,0x35
  5f7c98:	48 89 c7             	mov    rdi,rax
  5f7c9b:	ff d3                	call   rbx
  5f7c9d:	0f b6 85 30 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x3d0]
  5f7ca4:	84 c0                	test   al,al
  5f7ca6:	74 17                	je     5f7cbf
  5f7ca8:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  5f7caf:	48 89 c7             	mov    rdi,rax
  5f7cb2:	e8 54 eb 95 00       	call   f5680b
  5f7cb7:	89 85 94 fb ff ff    	mov    DWORD PTR [rbp-0x46c],eax
  5f7cbd:	eb 0a                	jmp    5f7cc9
  5f7cbf:	c7 85 94 fb ff ff 00 	mov    DWORD PTR [rbp-0x46c],0x0
  5f7cc6:	00 00 00 
