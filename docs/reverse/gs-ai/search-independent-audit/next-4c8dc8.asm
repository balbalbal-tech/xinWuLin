
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000004c8dc8:
  4c8dc8:	55                   	push   rbp
  4c8dc9:	48 89 e5             	mov    rbp,rsp
  4c8dcc:	48 83 ec 40          	sub    rsp,0x40
  4c8dd0:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4c8dd4:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  4c8dd8:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  4c8ddc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c8de0:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c8de6:	83 f8 07             	cmp    eax,0x7
  4c8de9:	75 35                	jne    4c8e20
  4c8deb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c8def:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  4c8df5:	48 8b 05 cc 56 9c 01 	mov    rax,QWORD PTR [rip+0x19c56cc]        # 1e8e4c8
  4c8dfc:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4c8e03:	89 d6                	mov    esi,edx
  4c8e05:	48 89 c7             	mov    rdi,rax
  4c8e08:	e8 21 26 ff ff       	call   4bb42e
  4c8e0d:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  4c8e11:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  4c8e16:	74 08                	je     4c8e20
  4c8e18:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  4c8e1c:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4c8e20:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4c8e24:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  4c8e2a:	83 f8 07             	cmp    eax,0x7
  4c8e2d:	75 35                	jne    4c8e64
  4c8e2f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4c8e33:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  4c8e39:	48 8b 05 88 56 9c 01 	mov    rax,QWORD PTR [rip+0x19c5688]        # 1e8e4c8
  4c8e40:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4c8e47:	89 d6                	mov    esi,edx
  4c8e49:	48 89 c7             	mov    rdi,rax
  4c8e4c:	e8 dd 25 ff ff       	call   4bb42e
  4c8e51:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  4c8e55:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  4c8e5a:	74 08                	je     4c8e64
  4c8e5c:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  4c8e60:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4c8e64:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  4c8e69:	0f 84 93 00 00 00    	je     4c8f02
  4c8e6f:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4c8e74:	0f 84 88 00 00 00    	je     4c8f02
  4c8e7a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c8e7e:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  4c8e85:	48 85 c0             	test   rax,rax
  4c8e88:	74 4a                	je     4c8ed4
  4c8e8a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4c8e8e:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  4c8e95:	48 85 c0             	test   rax,rax
  4c8e98:	74 3a                	je     4c8ed4
  4c8e9a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4c8e9e:	48 8b 90 d8 00 00 00 	mov    rdx,QWORD PTR [rax+0xd8]
  4c8ea5:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c8ea9:	48 8b 80 d8 00 00 00 	mov    rax,QWORD PTR [rax+0xd8]
  4c8eb0:	48 89 c6             	mov    rsi,rax
  4c8eb3:	48 8b 05 0e 56 9c 01 	mov    rax,QWORD PTR [rip+0x19c560e]        # 1e8e4c8
  4c8eba:	48 8d b8 b0 2f 1a 00 	lea    rdi,[rax+0x1a2fb0]
  4c8ec1:	e8 92 14 4a 00       	call   96a358
  4c8ec6:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  4c8ec9:	83 7d fc 01          	cmp    DWORD PTR [rbp-0x4],0x1
  4c8ecd:	74 05                	je     4c8ed4
  4c8ecf:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  4c8ed2:	eb 33                	jmp    4c8f07
  4c8ed4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4c8ed8:	8b 88 5c 01 00 00    	mov    ecx,DWORD PTR [rax+0x15c]
  4c8ede:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4c8ee2:	8b 90 5c 01 00 00    	mov    edx,DWORD PTR [rax+0x15c]
  4c8ee8:	48 8b 05 c1 10 9c 01 	mov    rax,QWORD PTR [rip+0x19c10c1]        # 1e89fb0
  4c8eef:	48 63 d2             	movsxd rdx,edx
  4c8ef2:	48 63 c9             	movsxd rcx,ecx
  4c8ef5:	48 c1 e1 04          	shl    rcx,0x4
  4c8ef9:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  4c8efd:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  4c8f00:	eb 05                	jmp    4c8f07
  4c8f02:	b8 01 00 00 00       	mov    eax,0x1
  4c8f07:	c9                   	leave
  4c8f08:	c3                   	ret
