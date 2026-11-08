
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000006bff01 <.data+0x2bff01>:
  6bff01:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6bff08:	48 89 c7             	mov    rdi,rax
  6bff0b:	e8 ee ab df ff       	call   0x4baafe
  6bff10:	ba 00 00 00 00       	mov    edx,0x0
  6bff15:	be 00 00 00 00       	mov    esi,0x0
  6bff1a:	48 8d 3d af 1f d0 00 	lea    rdi,[rip+0xd01faf]        # 0x13c1ed0
  6bff21:	e8 ae a1 89 00       	call   0xf5a0d4
  6bff26:	48 89 c2             	mov    rdx,rax
  6bff29:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6bff30:	48 89 d6             	mov    rsi,rdx
  6bff33:	48 89 c7             	mov    rdi,rax
  6bff36:	e8 93 ab df ff       	call   0x4baace
  6bff3b:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6bff42:	48 89 c7             	mov    rdi,rax
  6bff45:	e8 e4 ab df ff       	call   0x4bab2e
  6bff4a:	83 f0 01             	xor    eax,0x1
  6bff4d:	84 c0                	test   al,al
  6bff4f:	74 1b                	je     0x6bff6c
  6bff51:	48 8d 3d 98 1f d0 00 	lea    rdi,[rip+0xd01f98]        # 0x13c1ef0
  6bff58:	b8 00 00 00 00       	mov    eax,0x0
  6bff5d:	e8 06 af d8 ff       	call   0x44ae68
  6bff62:	bb 00 00 00 00       	mov    ebx,0x0
  6bff67:	e9 b2 01 00 00       	jmp    0x6c011e
  6bff6c:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  6bff73:	e9 83 00 00 00       	jmp    0x6bfffb
  6bff78:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6bff7f:	eb 6b                	jmp    0x6bffec
  6bff81:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  6bff88:	48 89 c7             	mov    rdi,rax
  6bff8b:	e8 b6 ab df ff       	call   0x4bab46
  6bff90:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6bff93:	48 83 c2 50          	add    rdx,0x50
  6bff97:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  6bff9a:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6bff9d:	83 c2 02             	add    edx,0x2
  6bffa0:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  6bffa3:	8d 71 02             	lea    esi,[rcx+0x2]
  6bffa6:	48 8d 8d 18 ff ff ff 	lea    rcx,[rbp-0xe8]
  6bffad:	49 89 c8             	mov    r8,rcx
  6bffb0:	b9 00 00 00 00       	mov    ecx,0x0
  6bffb5:	48 89 c7             	mov    rdi,rax
  6bffb8:	ff d3                	call   rbx
  6bffba:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6bffbd:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  6bffc0:	8b 8d 18 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe8]
  6bffc6:	89 cb                	mov    ebx,ecx
  6bffc8:	48 8b 0d 61 e1 7c 01 	mov    rcx,QWORD PTR [rip+0x17ce161]        # 0x1e8e130
  6bffcf:	48 63 f2             	movsxd rsi,edx
  6bffd2:	48 63 d0             	movsxd rdx,eax
  6bffd5:	48 89 d0             	mov    rax,rdx
  6bffd8:	48 01 c0             	add    rax,rax
  6bffdb:	48 01 d0             	add    rax,rdx
  6bffde:	48 01 c0             	add    rax,rax
  6bffe1:	48 01 f0             	add    rax,rsi
  6bffe4:	66 89 1c 41          	mov    WORD PTR [rcx+rax*2],bx
  6bffe8:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  6bffec:	83 7d dc 05          	cmp    DWORD PTR [rbp-0x24],0x5
  6bfff0:	0f 9e c0             	setle  al
  6bfff3:	84 c0                	test   al,al
  6bfff5:	75 8a                	jne    0x6bff81
  6bfff7:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  6bfffb:	81 7d d8 a3 00 00 00 	cmp    DWORD PTR [rbp-0x28],0xa3
  6c0002:	0f 9e c0             	setle  al
  6c0005:	84 c0                	test   al,al
  6c0007:	0f 85 6b ff ff ff    	jne    0x6bff78
