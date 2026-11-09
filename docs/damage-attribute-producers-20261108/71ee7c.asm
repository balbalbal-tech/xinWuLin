
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000071ee7c <.data+0x31ee7c>:
  71ee7c:	55                   	push   rbp
  71ee7d:	48 89 e5             	mov    rbp,rsp
  71ee80:	53                   	push   rbx
  71ee81:	48 83 ec 28          	sub    rsp,0x28
  71ee85:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  71ee89:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  71ee8c:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  71ee90:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  71ee93:	83 7d d4 00          	cmp    DWORD PTR [rbp-0x2c],0x0
  71ee97:	74 25                	je     0x71eebe
  71ee99:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71ee9c:	89 c2                	mov    edx,eax
  71ee9e:	f7 da                	neg    edx
  71eea0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71eea4:	48 05 c0 01 00 00    	add    rax,0x1c0
  71eeaa:	b9 01 00 00 00       	mov    ecx,0x1
  71eeaf:	be 94 00 00 00       	mov    esi,0x94
  71eeb4:	48 89 c7             	mov    rdi,rax
  71eeb7:	e8 24 bd ee ff       	call   0x60abe0
  71eebc:	eb 22                	jmp    0x71eee0
  71eebe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  71eec2:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  71eec9:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  71eecc:	b9 01 00 00 00       	mov    ecx,0x1
  71eed1:	89 c2                	mov    edx,eax
  71eed3:	be 94 00 00 00       	mov    esi,0x94
  71eed8:	48 89 df             	mov    rdi,rbx
  71eedb:	e8 00 bd ee ff       	call   0x60abe0
  71eee0:	48 83 c4 28          	add    rsp,0x28
  71eee4:	5b                   	pop    rbx
  71eee5:	c9                   	leave
  71eee6:	c3                   	ret
