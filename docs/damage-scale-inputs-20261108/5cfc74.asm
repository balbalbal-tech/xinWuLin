
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005cfc74 <.data+0x1cfc74>:
  5cfc74:	55                   	push   rbp
  5cfc75:	48 89 e5             	mov    rbp,rsp
  5cfc78:	48 83 ec 30          	sub    rsp,0x30
  5cfc7c:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5cfc80:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  5cfc84:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  5cfc88:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  5cfc8f:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5cfc96:	c7 45 fc e8 03 00 00 	mov    DWORD PTR [rbp-0x4],0x3e8
  5cfc9d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5cfca2:	0f 84 eb 00 00 00    	je     0x5cfd93
  5cfca8:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  5cfcad:	0f 84 e0 00 00 00    	je     0x5cfd93
  5cfcb3:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5cfcb7:	48 89 c7             	mov    rdi,rax
  5cfcba:	e8 2f a2 ee ff       	call   0x4b9eee
  5cfcbf:	85 c0                	test   eax,eax
  5cfcc1:	74 17                	je     0x5cfcda
  5cfcc3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cfcc7:	48 89 c7             	mov    rdi,rax
  5cfcca:	e8 1f a2 ee ff       	call   0x4b9eee
  5cfccf:	85 c0                	test   eax,eax
  5cfcd1:	74 07                	je     0x5cfcda
  5cfcd3:	b8 01 00 00 00       	mov    eax,0x1
  5cfcd8:	eb 05                	jmp    0x5cfcdf
  5cfcda:	b8 00 00 00 00       	mov    eax,0x0
  5cfcdf:	84 c0                	test   al,al
  5cfce1:	74 2c                	je     0x5cfd0f
  5cfce3:	e8 40 89 75 00       	call   0xd28628
  5cfce8:	be 1e 00 00 00       	mov    esi,0x1e
  5cfced:	48 89 c7             	mov    rdi,rax
  5cfcf0:	e8 4f 91 75 00       	call   0xd28e44
  5cfcf5:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  5cfcf8:	e8 2b 89 75 00       	call   0xd28628
  5cfcfd:	be 1f 00 00 00       	mov    esi,0x1f
  5cfd02:	48 89 c7             	mov    rdi,rax
  5cfd05:	e8 3a 91 75 00       	call   0xd28e44
  5cfd0a:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5cfd0d:	eb 2a                	jmp    0x5cfd39
  5cfd0f:	e8 14 89 75 00       	call   0xd28628
  5cfd14:	be 1c 00 00 00       	mov    esi,0x1c
  5cfd19:	48 89 c7             	mov    rdi,rax
  5cfd1c:	e8 23 91 75 00       	call   0xd28e44
  5cfd21:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  5cfd24:	e8 ff 88 75 00       	call   0xd28628
  5cfd29:	be 1d 00 00 00       	mov    esi,0x1d
  5cfd2e:	48 89 c7             	mov    rdi,rax
  5cfd31:	e8 0e 91 75 00       	call   0xd28e44
  5cfd36:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5cfd39:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5cfd3d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cfd43:	be db 01 00 00       	mov    esi,0x1db
  5cfd48:	48 89 c7             	mov    rdi,rax
  5cfd4b:	e8 ea 4a f0 ff       	call   0x4d483a
  5cfd50:	01 45 fc             	add    DWORD PTR [rbp-0x4],eax
  5cfd53:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5cfd57:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cfd5d:	be dc 01 00 00       	mov    esi,0x1dc
  5cfd62:	48 89 c7             	mov    rdi,rax
  5cfd65:	e8 d0 4a f0 ff       	call   0x4d483a
  5cfd6a:	29 45 fc             	sub    DWORD PTR [rbp-0x4],eax
  5cfd6d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5cfd70:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  5cfd73:	7e 05                	jle    0x5cfd7a
  5cfd75:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5cfd78:	eb 03                	jmp    0x5cfd7d
  5cfd7a:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  5cfd7d:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5cfd80:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5cfd83:	3b 45 f8             	cmp    eax,DWORD PTR [rbp-0x8]
  5cfd86:	7d 05                	jge    0x5cfd8d
  5cfd88:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5cfd8b:	eb 03                	jmp    0x5cfd90
  5cfd8d:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  5cfd90:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5cfd93:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5cfd96:	c9                   	leave
  5cfd97:	c3                   	ret
