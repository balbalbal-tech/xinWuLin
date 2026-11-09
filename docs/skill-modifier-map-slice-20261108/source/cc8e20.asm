Static verified ELF disassembly; nearest-symbol annotations removed.

  cc8e20:	55                   	push   rbp
  cc8e21:	48 89 e5             	mov    rbp,rsp
  cc8e24:	53                   	push   rbx
  cc8e25:	48 83 ec 68          	sub    rsp,0x68
  cc8e29:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  cc8e2d:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  cc8e31:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  cc8e35:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc8e39:	48 89 d6             	mov    rsi,rdx
  cc8e3c:	48 89 c7             	mov    rdi,rax
  cc8e3f:	e8 b6 07 00 00       	call   cc95fa
  cc8e44:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  cc8e48:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc8e4c:	48 89 c7             	mov    rdi,rax
  cc8e4f:	e8 56 fd ff ff       	call   cc8baa
  cc8e54:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  cc8e58:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  cc8e5c:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc8e60:	48 89 d6             	mov    rsi,rdx
  cc8e63:	48 89 c7             	mov    rdi,rax
  cc8e66:	e8 59 fd ff ff       	call   cc8bc4
  cc8e6b:	84 c0                	test   al,al
  cc8e6d:	75 38                	jne    cc8ea7
  cc8e6f:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc8e73:	48 89 c7             	mov    rdi,rax
  cc8e76:	e8 bf 07 00 00       	call   cc963a
  cc8e7b:	48 89 c3             	mov    rbx,rax
  cc8e7e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc8e82:	48 89 c7             	mov    rdi,rax
  cc8e85:	e8 96 07 00 00       	call   cc9620
  cc8e8a:	88 45 bf             	mov    BYTE PTR [rbp-0x41],al
  cc8e8d:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  cc8e91:	48 8d 45 bf          	lea    rax,[rbp-0x41]
  cc8e95:	48 89 da             	mov    rdx,rbx
  cc8e98:	48 89 ce             	mov    rsi,rcx
  cc8e9b:	48 89 c7             	mov    rdi,rax
  cc8e9e:	e8 fd bb 79 ff       	call   464aa0
  cc8ea3:	84 c0                	test   al,al
  cc8ea5:	74 07                	je     cc8eae
  cc8ea7:	b8 01 00 00 00       	mov    eax,0x1
  cc8eac:	eb 05                	jmp    cc8eb3
  cc8eae:	b8 00 00 00 00       	mov    eax,0x0
  cc8eb3:	84 c0                	test   al,al
  cc8eb5:	74 3e                	je     cc8ef5
  cc8eb7:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  cc8ebb:	48 89 c7             	mov    rdi,rax
  cc8ebe:	e8 3d fa ff ff       	call   cc8900
  cc8ec3:	48 8d 55 e0          	lea    rdx,[rbp-0x20]
  cc8ec7:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  cc8ecb:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  cc8ecf:	48 89 ce             	mov    rsi,rcx
  cc8ed2:	48 89 c7             	mov    rdi,rax
  cc8ed5:	e8 76 07 00 00       	call   cc9650
  cc8eda:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  cc8ede:	48 8b 4d a0          	mov    rcx,QWORD PTR [rbp-0x60]
  cc8ee2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  cc8ee6:	48 89 ce             	mov    rsi,rcx
  cc8ee9:	48 89 c7             	mov    rdi,rax
  cc8eec:	e8 95 07 00 00       	call   cc9686
  cc8ef1:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  cc8ef5:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  cc8ef9:	48 89 c7             	mov    rdi,rax
  cc8efc:	e8 39 07 00 00       	call   cc963a
  cc8f01:	48 83 c0 04          	add    rax,0x4
  cc8f05:	48 83 c4 68          	add    rsp,0x68
  cc8f09:	5b                   	pop    rbx
  cc8f0a:	c9                   	leave
  cc8f0b:	c3                   	ret
