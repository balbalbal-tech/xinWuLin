# Excerpt of the fixed original ELF; not a complete function.
  f9ef31:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  f9ef35:	48 89 d7             	mov    rdi,rdx
  f9ef38:	ff d0                	call   rax
  f9ef3a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f9ef3e:	89 02                	mov    DWORD PTR [rdx],eax
  f9ef40:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9ef44:	8b 00                	mov    eax,DWORD PTR [rax]
  f9ef46:	83 f8 2d             	cmp    eax,0x2d
  f9ef49:	74 0a                	je     f9ef55 <lua_dostring@@Base+0x15615>
  f9ef4b:	b8 2d 00 00 00       	mov    eax,0x2d
  f9ef50:	e9 11 08 00 00       	jmp    f9f766 <lua_dostring@@Base+0x15e26>
  f9ef55:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9ef59:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f9ef5d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f9ef60:	48 85 d2             	test   rdx,rdx
  f9ef63:	0f 95 c1             	setne  cl
  f9ef66:	48 83 ea 01          	sub    rdx,0x1
  f9ef6a:	48 89 10             	mov    QWORD PTR [rax],rdx
  f9ef6d:	84 c9                	test   cl,cl
  f9ef6f:	74 1c                	je     f9ef8d <lua_dostring@@Base+0x1564d>
  f9ef71:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9ef75:	48 8b 50 38          	mov    rdx,QWORD PTR [rax+0x38]
  f9ef79:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  f9ef7d:	0f b6 01             	movzx  eax,BYTE PTR [rcx]
  f9ef80:	0f b6 c0             	movzx  eax,al
  f9ef83:	48 83 c1 01          	add    rcx,0x1
  f9ef87:	48 89 4a 08          	mov    QWORD PTR [rdx+0x8],rcx
  f9ef8b:	eb 19                	jmp    f9efa6 <lua_dostring@@Base+0x15666>
  f9ef8d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9ef91:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f9ef95:	48 8b 40 10          	mov    rax,QWORD PTR [rax+0x10]
  f9ef99:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f9ef9d:	48 8b 52 38          	mov    rdx,QWORD PTR [rdx+0x38]
  f9efa1:	48 89 d7             	mov    rdi,rdx
  f9efa4:	ff d0                	call   rax
  f9efa6:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f9efaa:	89 02                	mov    DWORD PTR [rdx],eax
  f9efac:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9efb0:	8b 00                	mov    eax,DWORD PTR [rax]
  f9efb2:	83 f8 0a             	cmp    eax,0xa
  f9efb5:	74 0b                	je     f9efc2 <lua_dostring@@Base+0x15682>
  f9efb7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9efbb:	8b 00                	mov    eax,DWORD PTR [rax]
  f9efbd:	83 f8 ff             	cmp    eax,0xffffffff
  f9efc0:	75 93                	jne    f9ef55 <lua_dostring@@Base+0x15615>
  f9efc2:	e9 9a 07 00 00       	jmp    f9f761 <lua_dostring@@Base+0x15e21>
  f9efc7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f9efcb:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f9efcf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
