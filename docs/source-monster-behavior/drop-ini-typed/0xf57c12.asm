
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f57c12:
  f57c12:	55                   	push   rbp
  f57c13:	48 89 e5             	mov    rbp,rsp
  f57c16:	48 81 ec 90 00 00 00 	sub    rsp,0x90
  f57c1d:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  f57c21:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  f57c25:	48 89 55 88          	mov    QWORD PTR [rbp-0x78],rdx
  f57c29:	48 89 4d 80          	mov    QWORD PTR [rbp-0x80],rcx
  f57c2d:	44 89 85 7c ff ff ff 	mov    DWORD PTR [rbp-0x84],r8d
  f57c34:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  f57c38:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f57c3b:	3c 5b                	cmp    al,0x5b
  f57c3d:	74 34                	je     f57c73
  f57c3f:	c6 45 a0 5b          	mov    BYTE PTR [rbp-0x60],0x5b
  f57c43:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  f57c47:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  f57c4b:	48 83 c2 01          	add    rdx,0x1
  f57c4f:	48 89 c6             	mov    rsi,rax
  f57c52:	48 89 d7             	mov    rdi,rdx
  f57c55:	e8 8e 37 4f ff       	call   44b3e8
  f57c5a:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f57c5e:	48 83 c0 01          	add    rax,0x1
  f57c62:	48 8d 35 75 42 62 00 	lea    rsi,[rip+0x624275]        # 157bede
  f57c69:	48 89 c7             	mov    rdi,rax
  f57c6c:	e8 97 3c 4f ff       	call   44b908
  f57c71:	eb 13                	jmp    f57c86
  f57c73:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  f57c77:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  f57c7b:	48 89 d6             	mov    rsi,rdx
  f57c7e:	48 89 c7             	mov    rdi,rax
  f57c81:	e8 62 37 4f ff       	call   44b3e8
  f57c86:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f57c8a:	48 8b 40 38          	mov    rax,QWORD PTR [rax+0x38]
  f57c8e:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f57c92:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  f57c96:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f57c9a:	48 89 d6             	mov    rsi,rdx
  f57c9d:	48 89 c7             	mov    rdi,rax
  f57ca0:	e8 a9 f7 ff ff       	call   f5744e
  f57ca5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f57ca8:	eb 17                	jmp    f57cc1
  f57caa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57cae:	8b 00                	mov    eax,DWORD PTR [rax]
  f57cb0:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f57cb3:	74 1a                	je     f57ccf
  f57cb5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57cb9:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  f57cbd:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f57cc1:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f57cc6:	0f 95 c0             	setne  al
  f57cc9:	84 c0                	test   al,al
  f57ccb:	75 dd                	jne    f57caa
  f57ccd:	eb 01                	jmp    f57cd0
  f57ccf:	90                   	nop
  f57cd0:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  f57cd5:	75 0a                	jne    f57ce1
  f57cd7:	b8 00 00 00 00       	mov    eax,0x0
  f57cdc:	e9 8c 00 00 00       	jmp    f57d6d
  f57ce1:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f57ce5:	48 8b 40 28          	mov    rax,QWORD PTR [rax+0x28]
  f57ce9:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57ced:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  f57cf1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  f57cf5:	48 89 d6             	mov    rsi,rdx
  f57cf8:	48 89 c7             	mov    rdi,rax
  f57cfb:	e8 4e f7 ff ff       	call   f5744e
  f57d00:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f57d03:	eb 17                	jmp    f57d1c
  f57d05:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57d09:	8b 00                	mov    eax,DWORD PTR [rax]
  f57d0b:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  f57d0e:	74 1a                	je     f57d2a
  f57d10:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57d14:	48 8b 40 18          	mov    rax,QWORD PTR [rax+0x18]
  f57d18:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f57d1c:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f57d21:	0f 95 c0             	setne  al
  f57d24:	84 c0                	test   al,al
  f57d26:	75 dd                	jne    f57d05
  f57d28:	eb 01                	jmp    f57d2b
  f57d2a:	90                   	nop
  f57d2b:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  f57d30:	75 07                	jne    f57d39
  f57d32:	b8 00 00 00 00       	mov    eax,0x0
  f57d37:	eb 34                	jmp    f57d6d
  f57d39:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  f57d3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f57d43:	48 8b 48 10          	mov    rcx,QWORD PTR [rax+0x10]
  f57d47:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  f57d4b:	48 89 ce             	mov    rsi,rcx
  f57d4e:	48 89 c7             	mov    rdi,rax
  f57d51:	e8 b2 32 4f ff       	call   44b008
  f57d56:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  f57d5c:	83 e8 01             	sub    eax,0x1
  f57d5f:	89 c0                	mov    eax,eax
  f57d61:	48 03 45 80          	add    rax,QWORD PTR [rbp-0x80]
  f57d65:	c6 00 00             	mov    BYTE PTR [rax],0x0
  f57d68:	b8 01 00 00 00       	mov    eax,0x1
  f57d6d:	c9                   	leave
  f57d6e:	c3                   	ret
