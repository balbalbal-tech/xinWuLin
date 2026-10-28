
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e08d96:
  e08d96:	55                   	push   rbp
  e08d97:	48 89 e5             	mov    rbp,rsp
  e08d9a:	53                   	push   rbx
  e08d9b:	48 83 ec 58          	sub    rsp,0x58
  e08d9f:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e08da3:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  e08da6:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  e08daa:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  e08dae:	4c 89 45 a8          	mov    QWORD PTR [rbp-0x58],r8
  e08db2:	4c 89 4d a0          	mov    QWORD PTR [rbp-0x60],r9
  e08db6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  e08dbd:	48 c7 45 e0 00 00 00 	mov    QWORD PTR [rbp-0x20],0x0
  e08dc4:	00 
  e08dc5:	48 c7 45 e8 00 00 00 	mov    QWORD PTR [rbp-0x18],0x0
  e08dcc:	00 
  e08dcd:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e08dd1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08dd4:	48 83 c0 08          	add    rax,0x8
  e08dd8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08ddb:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e08ddf:	48 89 d7             	mov    rdi,rdx
  e08de2:	ff d0                	call   rax
  e08de4:	85 c0                	test   eax,eax
  e08de6:	0f 95 c0             	setne  al
  e08de9:	84 c0                	test   al,al
  e08deb:	74 28                	je     e08e15
  e08ded:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e08df1:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e08df7:	48 8b 05 ca 56 08 01 	mov    rax,QWORD PTR [rip+0x10856ca]        # 1e8e4c8
  e08dfe:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e08e05:	89 d6                	mov    esi,edx
  e08e07:	48 89 c7             	mov    rdi,rax
  e08e0a:	e8 1f 26 6b ff       	call   4bb42e
  e08e0f:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e08e13:	eb 28                	jmp    e08e3d
  e08e15:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e08e19:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e1c:	48 83 c0 10          	add    rax,0x10
  e08e20:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e23:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  e08e27:	48 89 d7             	mov    rdi,rdx
  e08e2a:	ff d0                	call   rax
  e08e2c:	85 c0                	test   eax,eax
  e08e2e:	0f 95 c0             	setne  al
  e08e31:	84 c0                	test   al,al
  e08e33:	74 08                	je     e08e3d
  e08e35:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e08e39:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e08e3d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e08e41:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e44:	48 83 c0 08          	add    rax,0x8
  e08e48:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e4b:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  e08e4f:	48 89 d7             	mov    rdi,rdx
  e08e52:	ff d0                	call   rax
  e08e54:	85 c0                	test   eax,eax
  e08e56:	0f 95 c0             	setne  al
  e08e59:	84 c0                	test   al,al
  e08e5b:	74 28                	je     e08e85
  e08e5d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e08e61:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e08e67:	48 8b 05 5a 56 08 01 	mov    rax,QWORD PTR [rip+0x108565a]        # 1e8e4c8
  e08e6e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e08e75:	89 d6                	mov    esi,edx
  e08e77:	48 89 c7             	mov    rdi,rax
  e08e7a:	e8 af 25 6b ff       	call   4bb42e
  e08e7f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e08e83:	eb 28                	jmp    e08ead
  e08e85:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e08e89:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e8c:	48 83 c0 10          	add    rax,0x10
  e08e90:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08e93:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  e08e97:	48 89 d7             	mov    rdi,rdx
  e08e9a:	ff d0                	call   rax
  e08e9c:	85 c0                	test   eax,eax
  e08e9e:	0f 95 c0             	setne  al
  e08ea1:	84 c0                	test   al,al
  e08ea3:	74 08                	je     e08ead
  e08ea5:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  e08ea9:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e08ead:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  e08eb2:	0f 84 8f 01 00 00    	je     e09047
  e08eb8:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e08ebd:	0f 84 84 01 00 00    	je     e09047
  e08ec3:	48 8b 05 fe 55 08 01 	mov    rax,QWORD PTR [rip+0x10855fe]        # 1e8e4c8
  e08eca:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  e08ecd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e08ed1:	89 90 20 0f 00 00    	mov    DWORD PTR [rax+0xf20],edx
  e08ed7:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e08eda:	83 f8 01             	cmp    eax,0x1
  e08edd:	0f 84 84 00 00 00    	je     e08f67
  e08ee3:	83 f8 02             	cmp    eax,0x2
  e08ee6:	0f 84 eb 00 00 00    	je     e08fd7
  e08eec:	85 c0                	test   eax,eax
  e08eee:	0f 85 53 01 00 00    	jne    e09047
  e08ef4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08ef8:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e08efc:	48 85 c0             	test   rax,rax
  e08eff:	0f 84 3e 01 00 00    	je     e09043
  e08f05:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f09:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e08f0d:	83 e0 01             	and    eax,0x1
  e08f10:	84 c0                	test   al,al
  e08f12:	74 24                	je     e08f38
  e08f14:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f18:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  e08f1c:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  e08f20:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e08f23:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f27:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e08f2b:	48 83 e8 01          	sub    rax,0x1
  e08f2f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e08f33:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08f36:	eb 08                	jmp    e08f40
  e08f38:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f3c:	48 8b 40 20          	mov    rax,QWORD PTR [rax+0x20]
  e08f40:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e08f44:	48 8b 52 28          	mov    rdx,QWORD PTR [rdx+0x28]
  e08f48:	48 89 d1             	mov    rcx,rdx
  e08f4b:	48 03 4d c8          	add    rcx,QWORD PTR [rbp-0x38]
  e08f4f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e08f53:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  e08f57:	48 89 de             	mov    rsi,rbx
  e08f5a:	48 89 cf             	mov    rdi,rcx
  e08f5d:	ff d0                	call   rax
  e08f5f:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e08f62:	e9 e0 00 00 00       	jmp    e09047
  e08f67:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f6b:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e08f6f:	48 85 c0             	test   rax,rax
  e08f72:	0f 84 ce 00 00 00    	je     e09046
  e08f78:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f7c:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e08f80:	83 e0 01             	and    eax,0x1
  e08f83:	84 c0                	test   al,al
  e08f85:	74 24                	je     e08fab
  e08f87:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f8b:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  e08f8f:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  e08f93:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e08f96:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08f9a:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e08f9e:	48 83 e8 01          	sub    rax,0x1
  e08fa2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e08fa6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e08fa9:	eb 08                	jmp    e08fb3
  e08fab:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08faf:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e08fb3:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e08fb7:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  e08fbb:	48 89 d1             	mov    rcx,rdx
  e08fbe:	48 03 4d c8          	add    rcx,QWORD PTR [rbp-0x38]
  e08fc2:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e08fc6:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  e08fca:	48 89 de             	mov    rsi,rbx
  e08fcd:	48 89 cf             	mov    rdi,rcx
  e08fd0:	ff d0                	call   rax
  e08fd2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e08fd5:	eb 70                	jmp    e09047
  e08fd7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08fdb:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  e08fdf:	48 85 c0             	test   rax,rax
  e08fe2:	74 63                	je     e09047
  e08fe4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08fe8:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  e08fec:	83 e0 01             	and    eax,0x1
  e08fef:	84 c0                	test   al,al
  e08ff1:	74 24                	je     e09017
  e08ff3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e08ff7:	48 8b 40 48          	mov    rax,QWORD PTR [rax+0x48]
  e08ffb:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  e08fff:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e09002:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e09006:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  e0900a:	48 83 e8 01          	sub    rax,0x1
  e0900e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  e09012:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e09015:	eb 08                	jmp    e0901f
  e09017:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e0901b:	48 8b 40 40          	mov    rax,QWORD PTR [rax+0x40]
  e0901f:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  e09023:	48 8b 52 48          	mov    rdx,QWORD PTR [rdx+0x48]
  e09027:	48 89 d1             	mov    rcx,rdx
  e0902a:	48 03 4d c8          	add    rcx,QWORD PTR [rbp-0x38]
  e0902e:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  e09032:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  e09036:	48 89 de             	mov    rsi,rbx
  e09039:	48 89 cf             	mov    rdi,rcx
  e0903c:	ff d0                	call   rax
  e0903e:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e09041:	eb 04                	jmp    e09047
  e09043:	90                   	nop
  e09044:	eb 01                	jmp    e09047
  e09046:	90                   	nop
  e09047:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e0904a:	48 83 c4 58          	add    rsp,0x58
  e0904e:	5b                   	pop    rbx
  e0904f:	c9                   	leave
  e09050:	c3                   	ret
