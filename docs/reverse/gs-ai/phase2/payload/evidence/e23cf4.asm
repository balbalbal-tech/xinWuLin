
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e23cf4:
  e23cf4:	55                   	push   rbp
  e23cf5:	48 89 e5             	mov    rbp,rsp
  e23cf8:	53                   	push   rbx
  e23cf9:	48 83 ec 68          	sub    rsp,0x68
  e23cfd:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  e23d01:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23d05:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e23d08:	48 8b 05 b9 a7 06 01 	mov    rax,QWORD PTR [rip+0x106a7b9]        # 1e8e4c8
  e23d0f:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e23d16:	89 d6                	mov    esi,edx
  e23d18:	48 89 c7             	mov    rdi,rax
  e23d1b:	e8 0e 77 69 ff       	call   4bb42e
  e23d20:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  e23d24:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e23d29:	75 0a                	jne    e23d35
  e23d2b:	b8 00 00 00 00       	mov    eax,0x0
  e23d30:	e9 49 07 00 00       	jmp    e2447e
  e23d35:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23d39:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e23d3d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23d40:	48 83 c0 10          	add    rax,0x10
  e23d44:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23d47:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e23d4b:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e23d4f:	be 1d 00 00 00       	mov    esi,0x1d
  e23d54:	48 89 d7             	mov    rdi,rdx
  e23d57:	ff d0                	call   rax
  e23d59:	83 f8 03             	cmp    eax,0x3
  e23d5c:	0f 94 c0             	sete   al
  e23d5f:	84 c0                	test   al,al
  e23d61:	0f 84 eb 00 00 00    	je     e23e52
  e23d67:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23d6b:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  e23d6e:	85 c0                	test   eax,eax
  e23d70:	0f 8e 85 00 00 00    	jle    e23dfb
  e23d76:	48 8b 05 83 a2 06 01 	mov    rax,QWORD PTR [rip+0x106a283]        # 1e8e000
  e23d7d:	48 89 c7             	mov    rdi,rax
  e23d80:	e8 4d 3b 7b ff       	call   5d78d2
  e23d85:	48 89 c1             	mov    rcx,rax
  e23d88:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23d8c:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  e23d8f:	48 63 d0             	movsxd rdx,eax
  e23d92:	48 89 d0             	mov    rax,rdx
  e23d95:	48 c1 e0 03          	shl    rax,0x3
  e23d99:	48 01 d0             	add    rax,rdx
  e23d9c:	48 c1 e0 05          	shl    rax,0x5
  e23da0:	48 01 c1             	add    rcx,rax
  e23da3:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
  e23da7:	48 8d 45 cc          	lea    rax,[rbp-0x34]
  e23dab:	48 89 c6             	mov    rsi,rax
  e23dae:	48 89 cf             	mov    rdi,rcx
  e23db1:	e8 fe 3c 7b ff       	call   5d7ab4
  e23db6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23dba:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  e23dbd:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  e23dc0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23dc4:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  e23dc7:	89 cb                	mov    ebx,ecx
  e23dc9:	29 c3                	sub    ebx,eax
  e23dcb:	89 d8                	mov    eax,ebx
  e23dcd:	01 c2                	add    edx,eax
  e23dcf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23dd3:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  e23dd6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23dda:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e23ddd:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e23de0:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23de4:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  e23dea:	89 cb                	mov    ebx,ecx
  e23dec:	29 c3                	sub    ebx,eax
  e23dee:	89 d8                	mov    eax,ebx
  e23df0:	01 c2                	add    edx,eax
  e23df2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23df6:	89 50 44             	mov    DWORD PTR [rax+0x44],edx
  e23df9:	eb 57                	jmp    e23e52
  e23dfb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e23dff:	48 8d 55 c8          	lea    rdx,[rbp-0x38]
  e23e03:	48 8d 4d cc          	lea    rcx,[rbp-0x34]
  e23e07:	48 89 ce             	mov    rsi,rcx
  e23e0a:	48 89 c7             	mov    rdi,rax
  e23e0d:	e8 78 be 7d ff       	call   5ffc8a
  e23e12:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e16:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  e23e19:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  e23e1c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e20:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e23e23:	89 cb                	mov    ebx,ecx
  e23e25:	29 c3                	sub    ebx,eax
  e23e27:	89 d8                	mov    eax,ebx
  e23e29:	01 c2                	add    edx,eax
  e23e2b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e2f:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  e23e32:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e36:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e23e39:	8b 4d c8             	mov    ecx,DWORD PTR [rbp-0x38]
  e23e3c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e40:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  e23e43:	89 cb                	mov    ebx,ecx
  e23e45:	29 c3                	sub    ebx,eax
  e23e47:	89 d8                	mov    eax,ebx
  e23e49:	01 c2                	add    edx,eax
  e23e4b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e4f:	89 50 44             	mov    DWORD PTR [rax+0x44],edx
  e23e52:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e56:	4c 8d 80 a0 00 00 00 	lea    r8,[rax+0xa0]
  e23e5d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e61:	48 8d b8 9c 00 00 00 	lea    rdi,[rax+0x9c]
  e23e68:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e6c:	4c 8d 88 98 00 00 00 	lea    r9,[rax+0x98]
  e23e73:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e77:	4c 8d 90 94 00 00 00 	lea    r10,[rax+0x94]
  e23e7e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e82:	48 8d b0 90 00 00 00 	lea    rsi,[rax+0x90]
  e23e89:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e8d:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e23e90:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23e94:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  e23e97:	48 8b 0d ca a0 06 01 	mov    rcx,QWORD PTR [rip+0x106a0ca]        # 1e8df68
  e23e9e:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  e23ea1:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e23ea5:	8b 49 3c             	mov    ecx,DWORD PTR [rcx+0x3c]
  e23ea8:	48 63 c9             	movsxd rcx,ecx
  e23eab:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  e23eb2:	48 01 cb             	add    rbx,rcx
  e23eb5:	4c 89 44 24 08       	mov    QWORD PTR [rsp+0x8],r8
  e23eba:	48 89 3c 24          	mov    QWORD PTR [rsp],rdi
  e23ebe:	4d 89 d0             	mov    r8,r10
  e23ec1:	48 89 f1             	mov    rcx,rsi
  e23ec4:	89 c6                	mov    esi,eax
  e23ec6:	48 89 df             	mov    rdi,rbx
  e23ec9:	e8 10 5c 8b ff       	call   6d9ade
  e23ece:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23ed2:	8b 40 54             	mov    eax,DWORD PTR [rax+0x54]
  e23ed5:	85 c0                	test   eax,eax
  e23ed7:	0f 8e 3f 02 00 00    	jle    e2411c
  e23edd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23ee1:	8b 50 54             	mov    edx,DWORD PTR [rax+0x54]
  e23ee4:	48 8b 05 dd a5 06 01 	mov    rax,QWORD PTR [rip+0x106a5dd]        # 1e8e4c8
  e23eeb:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e23ef2:	89 d6                	mov    esi,edx
  e23ef4:	48 89 c7             	mov    rdi,rax
  e23ef7:	e8 32 75 69 ff       	call   4bb42e
  e23efc:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  e23f00:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  e23f05:	74 29                	je     e23f30
  e23f07:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23f0b:	48 89 c7             	mov    rdi,rax
  e23f0e:	e8 b7 5f 69 ff       	call   4b9eca
  e23f13:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e23f17:	8b 52 58             	mov    edx,DWORD PTR [rdx+0x58]
  e23f1a:	39 d0                	cmp    eax,edx
  e23f1c:	75 12                	jne    e23f30
  e23f1e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23f22:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  e23f25:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23f29:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e23f2c:	39 c2                	cmp    edx,eax
  e23f2e:	74 07                	je     e23f37
  e23f30:	b8 01 00 00 00       	mov    eax,0x1
  e23f35:	eb 05                	jmp    e23f3c
  e23f37:	b8 00 00 00 00       	mov    eax,0x0
  e23f3c:	84 c0                	test   al,al
  e23f3e:	74 0a                	je     e23f4a
  e23f40:	b8 00 00 00 00       	mov    eax,0x0
  e23f45:	e9 34 05 00 00       	jmp    e2447e
  e23f4a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23f4e:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  e23f52:	48 8d 4d c4          	lea    rcx,[rbp-0x3c]
  e23f56:	48 89 ce             	mov    rsi,rcx
  e23f59:	48 89 c7             	mov    rdi,rax
  e23f5c:	e8 29 bd 7d ff       	call   5ffc8a
  e23f61:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23f65:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e23f69:	0f be c0             	movsx  eax,al
  e23f6c:	83 f8 01             	cmp    eax,0x1
  e23f6f:	0f 84 8a 00 00 00    	je     e23fff
  e23f75:	83 f8 03             	cmp    eax,0x3
  e23f78:	0f 84 81 00 00 00    	je     e23fff
  e23f7e:	85 c0                	test   eax,eax
  e23f80:	0f 85 ca 02 00 00    	jne    e24250
  e23f86:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23f8a:	4c 8d 80 a0 00 00 00 	lea    r8,[rax+0xa0]
  e23f91:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23f95:	48 8d b8 9c 00 00 00 	lea    rdi,[rax+0x9c]
  e23f9c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23fa0:	4c 8d 88 98 00 00 00 	lea    r9,[rax+0x98]
  e23fa7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23fab:	4c 8d 90 94 00 00 00 	lea    r10,[rax+0x94]
  e23fb2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e23fb6:	48 8d b0 90 00 00 00 	lea    rsi,[rax+0x90]
  e23fbd:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  e23fc0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e23fc3:	48 8b 0d 9e 9f 06 01 	mov    rcx,QWORD PTR [rip+0x1069f9e]        # 1e8df68
  e23fca:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  e23fcd:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e23fd1:	8b 49 3c             	mov    ecx,DWORD PTR [rcx+0x3c]
  e23fd4:	48 63 c9             	movsxd rcx,ecx
  e23fd7:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  e23fde:	48 01 cb             	add    rbx,rcx
  e23fe1:	4c 89 44 24 08       	mov    QWORD PTR [rsp+0x8],r8
  e23fe6:	48 89 3c 24          	mov    QWORD PTR [rsp],rdi
  e23fea:	4d 89 d0             	mov    r8,r10
  e23fed:	48 89 f1             	mov    rcx,rsi
  e23ff0:	89 c6                	mov    esi,eax
  e23ff2:	48 89 df             	mov    rdi,rbx
  e23ff5:	e8 e4 5a 8b ff       	call   6d9ade
  e23ffa:	e9 55 02 00 00       	jmp    e24254
  e23fff:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24003:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  e24006:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  e24009:	39 c2                	cmp    edx,eax
  e2400b:	75 29                	jne    e24036
  e2400d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24011:	8b 50 78             	mov    edx,DWORD PTR [rax+0x78]
  e24014:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e24017:	39 c2                	cmp    edx,eax
  e24019:	75 1b                	jne    e24036
  e2401b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2401f:	48 89 c7             	mov    rdi,rax
  e24022:	e8 6f c5 7d ff       	call   600596
  e24027:	89 c2                	mov    edx,eax
  e24029:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2402d:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e24030:	90                   	nop
  e24031:	e9 1e 02 00 00       	jmp    e24254
  e24036:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  e24039:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  e2403c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24040:	8b 58 44             	mov    ebx,DWORD PTR [rax+0x44]
  e24043:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24047:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  e2404a:	89 de                	mov    esi,ebx
  e2404c:	89 c7                	mov    edi,eax
  e2404e:	e8 2e 2d 6f ff       	call   516d81
  e24053:	be 40 00 00 00       	mov    esi,0x40
  e24058:	89 c7                	mov    edi,eax
  e2405a:	e8 7c 2e 6f ff       	call   516edb
  e2405f:	89 c2                	mov    edx,eax
  e24061:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24065:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e24068:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e2406c:	48 89 c7             	mov    rdi,rax
  e2406f:	e8 7a 5e 69 ff       	call   4b9eee
  e24074:	85 c0                	test   eax,eax
  e24076:	0f 95 c0             	setne  al
  e24079:	84 c0                	test   al,al
  e2407b:	0f 84 d2 01 00 00    	je     e24253
  e24081:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  e24084:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  e24087:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2408b:	8b 58 78             	mov    ebx,DWORD PTR [rax+0x78]
  e2408e:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24092:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e24095:	89 de                	mov    esi,ebx
  e24097:	89 c7                	mov    edi,eax
  e24099:	e8 e3 2c 6f ff       	call   516d81
  e2409e:	be 40 00 00 00       	mov    esi,0x40
  e240a3:	89 c7                	mov    edi,eax
  e240a5:	e8 31 2e 6f ff       	call   516edb
  e240aa:	88 45 e2             	mov    BYTE PTR [rbp-0x1e],al
  e240ad:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e240b1:	48 89 c7             	mov    rdi,rax
  e240b4:	e8 dd c4 7d ff       	call   600596
  e240b9:	88 45 e3             	mov    BYTE PTR [rbp-0x1d],al
  e240bc:	0f be 55 e2          	movsx  edx,BYTE PTR [rbp-0x1e]
  e240c0:	0f be 45 e3          	movsx  eax,BYTE PTR [rbp-0x1d]
  e240c4:	89 d1                	mov    ecx,edx
  e240c6:	29 c1                	sub    ecx,eax
  e240c8:	89 c8                	mov    eax,ecx
  e240ca:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e240cd:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  e240d1:	79 11                	jns    e240e4
  e240d3:	0f be 55 e3          	movsx  edx,BYTE PTR [rbp-0x1d]
  e240d7:	0f be 45 e2          	movsx  eax,BYTE PTR [rbp-0x1e]
  e240db:	89 d3                	mov    ebx,edx
  e240dd:	29 c3                	sub    ebx,eax
  e240df:	89 d8                	mov    eax,ebx
  e240e1:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e240e4:	83 7d e4 20          	cmp    DWORD PTR [rbp-0x1c],0x20
  e240e8:	7e 0b                	jle    e240f5
  e240ea:	b8 40 00 00 00       	mov    eax,0x40
  e240ef:	2b 45 e4             	sub    eax,DWORD PTR [rbp-0x1c]
  e240f2:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e240f5:	83 7d e4 10          	cmp    DWORD PTR [rbp-0x1c],0x10
  e240f9:	7f 17                	jg     e24112
  e240fb:	0f be 55 e2          	movsx  edx,BYTE PTR [rbp-0x1e]
  e240ff:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24103:	89 d6                	mov    esi,edx
  e24105:	48 89 c7             	mov    rdi,rax
  e24108:	e8 a1 c4 7d ff       	call   6005ae
  e2410d:	e9 42 01 00 00       	jmp    e24254
  e24112:	b8 00 00 00 00       	mov    eax,0x0
  e24117:	e9 62 03 00 00       	jmp    e2447e
  e2411c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24120:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24124:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24127:	48 83 c0 10          	add    rax,0x10
  e2412b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2412e:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e24132:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e24136:	be 09 00 00 00       	mov    esi,0x9
  e2413b:	48 89 d7             	mov    rdi,rdx
  e2413e:	ff d0                	call   rax
  e24140:	85 c0                	test   eax,eax
  e24142:	0f 95 c0             	setne  al
  e24145:	84 c0                	test   al,al
  e24147:	0f 84 07 01 00 00    	je     e24254
  e2414d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24151:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e24154:	48 8b 05 6d a3 06 01 	mov    rax,QWORD PTR [rip+0x106a36d]        # 1e8e4c8
  e2415b:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e24162:	89 d6                	mov    esi,edx
  e24164:	48 89 c7             	mov    rdi,rax
  e24167:	e8 c2 72 69 ff       	call   4bb42e
  e2416c:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e24170:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e24175:	0f 84 d9 00 00 00    	je     e24254
  e2417b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e2417f:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  e24183:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  e24187:	48 89 ce             	mov    rsi,rcx
  e2418a:	48 89 c7             	mov    rdi,rax
  e2418d:	e8 f8 ba 7d ff       	call   5ffc8a
  e24192:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24196:	8b 50 40             	mov    edx,DWORD PTR [rax+0x40]
  e24199:	8b 4d bc             	mov    ecx,DWORD PTR [rbp-0x44]
  e2419c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241a0:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  e241a3:	89 cb                	mov    ebx,ecx
  e241a5:	29 c3                	sub    ebx,eax
  e241a7:	89 d8                	mov    eax,ebx
  e241a9:	01 c2                	add    edx,eax
  e241ab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241af:	89 50 40             	mov    DWORD PTR [rax+0x40],edx
  e241b2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241b6:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e241b9:	8b 4d b8             	mov    ecx,DWORD PTR [rbp-0x48]
  e241bc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241c0:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  e241c3:	89 cb                	mov    ebx,ecx
  e241c5:	29 c3                	sub    ebx,eax
  e241c7:	89 d8                	mov    eax,ebx
  e241c9:	01 c2                	add    edx,eax
  e241cb:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241cf:	89 50 44             	mov    DWORD PTR [rax+0x44],edx
  e241d2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241d6:	4c 8d 80 a0 00 00 00 	lea    r8,[rax+0xa0]
  e241dd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241e1:	48 8d b8 9c 00 00 00 	lea    rdi,[rax+0x9c]
  e241e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241ec:	4c 8d 88 98 00 00 00 	lea    r9,[rax+0x98]
  e241f3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e241f7:	4c 8d 90 94 00 00 00 	lea    r10,[rax+0x94]
  e241fe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24202:	48 8d b0 90 00 00 00 	lea    rsi,[rax+0x90]
  e24209:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2420d:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  e24210:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24214:	8b 40 40             	mov    eax,DWORD PTR [rax+0x40]
  e24217:	48 8b 0d 4a 9d 06 01 	mov    rcx,QWORD PTR [rip+0x1069d4a]        # 1e8df68
  e2421e:	48 8b 19             	mov    rbx,QWORD PTR [rcx]
  e24221:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e24225:	8b 49 3c             	mov    ecx,DWORD PTR [rcx+0x3c]
  e24228:	48 63 c9             	movsxd rcx,ecx
  e2422b:	48 69 c9 70 0c 00 00 	imul   rcx,rcx,0xc70
  e24232:	48 01 cb             	add    rbx,rcx
  e24235:	4c 89 44 24 08       	mov    QWORD PTR [rsp+0x8],r8
  e2423a:	48 89 3c 24          	mov    QWORD PTR [rsp],rdi
  e2423e:	4d 89 d0             	mov    r8,r10
  e24241:	48 89 f1             	mov    rcx,rsi
  e24244:	89 c6                	mov    esi,eax
  e24246:	48 89 df             	mov    rdi,rbx
  e24249:	e8 90 58 8b ff       	call   6d9ade
  e2424e:	eb 04                	jmp    e24254
  e24250:	90                   	nop
  e24251:	eb 01                	jmp    e24254
  e24253:	90                   	nop
  e24254:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24258:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e2425c:	3c 02                	cmp    al,0x2
  e2425e:	75 2a                	jne    e2428a
  e24260:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24264:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e24268:	0f be c0             	movsx  eax,al
  e2426b:	8d 50 20             	lea    edx,[rax+0x20]
  e2426e:	89 d0                	mov    eax,edx
  e24270:	c1 f8 1f             	sar    eax,0x1f
  e24273:	c1 e8 1a             	shr    eax,0x1a
  e24276:	01 c2                	add    edx,eax
  e24278:	83 e2 3f             	and    edx,0x3f
  e2427b:	89 d1                	mov    ecx,edx
  e2427d:	29 c1                	sub    ecx,eax
  e2427f:	89 c8                	mov    eax,ecx
  e24281:	89 c2                	mov    edx,eax
  e24283:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24287:	88 50 48             	mov    BYTE PTR [rax+0x48],dl
  e2428a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2428e:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e24292:	0f be c0             	movsx  eax,al
  e24295:	be 40 00 00 00       	mov    esi,0x40
  e2429a:	89 c7                	mov    edi,eax
  e2429c:	e8 b3 35 7b ff       	call   5d7854
  e242a1:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e242a5:	89 82 a4 00 00 00    	mov    DWORD PTR [rdx+0xa4],eax
  e242ab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e242af:	0f b6 40 48          	movzx  eax,BYTE PTR [rax+0x48]
  e242b3:	0f be c0             	movsx  eax,al
  e242b6:	be 40 00 00 00       	mov    esi,0x40
  e242bb:	89 c7                	mov    edi,eax
  e242bd:	e8 bc 35 7b ff       	call   5d787e
  e242c2:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e242c6:	89 82 a8 00 00 00    	mov    DWORD PTR [rdx+0xa8],eax
  e242cc:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e242d0:	c7 80 ac 00 00 00 00 	mov    DWORD PTR [rax+0xac],0x0
  e242d7:	00 00 00 
  e242da:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e242de:	c7 80 b0 00 00 00 00 	mov    DWORD PTR [rax+0xb0],0x0
  e242e5:	00 00 00 
  e242e8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e242ec:	c7 80 b4 00 00 00 00 	mov    DWORD PTR [rax+0xb4],0x0
  e242f3:	00 00 00 
  e242f6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e242fa:	c6 80 b8 00 00 00 00 	mov    BYTE PTR [rax+0xb8],0x0
  e24301:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24305:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  e24308:	85 c0                	test   eax,eax
  e2430a:	79 1f                	jns    e2432b
  e2430c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24310:	c6 80 b9 00 00 00 01 	mov    BYTE PTR [rax+0xb9],0x1
  e24317:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2431b:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  e2431e:	89 c2                	mov    edx,eax
  e24320:	f7 da                	neg    edx
  e24322:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24326:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  e24329:	eb 0b                	jmp    e24336
  e2432b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2432f:	c6 80 b9 00 00 00 00 	mov    BYTE PTR [rax+0xb9],0x0
  e24336:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2433a:	c7 80 bc 00 00 00 ff 	mov    DWORD PTR [rax+0xbc],0xffffffff
  e24341:	ff ff ff 
  e24344:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24348:	c7 80 c0 00 00 00 ff 	mov    DWORD PTR [rax+0xc0],0xffffffff
  e2434f:	ff ff ff 
  e24352:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24356:	c7 80 c4 00 00 00 ff 	mov    DWORD PTR [rax+0xc4],0xffffffff
  e2435d:	ff ff ff 
  e24360:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24364:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24368:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e2436b:	48 83 c0 20          	add    rax,0x20
  e2436f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24372:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e24376:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e2437a:	0f be d2             	movsx  edx,dl
  e2437d:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e24381:	48 8b 59 30          	mov    rbx,QWORD PTR [rcx+0x30]
  e24385:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  e24389:	be 46 00 00 00       	mov    esi,0x46
  e2438e:	48 89 df             	mov    rdi,rbx
  e24391:	ff d0                	call   rax
  e24393:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e24397:	89 82 c8 00 00 00    	mov    DWORD PTR [rdx+0xc8],eax
  e2439d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243a1:	c7 80 cc 00 00 00 00 	mov    DWORD PTR [rax+0xcc],0x0
  e243a8:	00 00 00 
  e243ab:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243af:	48 05 d0 00 00 00    	add    rax,0xd0
  e243b5:	ba 14 00 00 00       	mov    edx,0x14
  e243ba:	be 00 00 00 00       	mov    esi,0x0
  e243bf:	48 89 c7             	mov    rdi,rax
  e243c2:	e8 a1 6e 62 ff       	call   44b268
  e243c7:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243cb:	c7 80 e4 00 00 00 00 	mov    DWORD PTR [rax+0xe4],0x0
  e243d2:	00 00 00 
  e243d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243d9:	c7 80 e8 00 00 00 00 	mov    DWORD PTR [rax+0xe8],0x0
  e243e0:	00 00 00 
  e243e3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243e7:	c7 80 ec 00 00 00 00 	mov    DWORD PTR [rax+0xec],0x0
  e243ee:	00 00 00 
  e243f1:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e243f5:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e243f9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e243fc:	48 83 c0 18          	add    rax,0x18
  e24400:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24403:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e24407:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e2440b:	0f be d2             	movsx  edx,dl
  e2440e:	48 8b 4d a8          	mov    rcx,QWORD PTR [rbp-0x58]
  e24412:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e24416:	be 4b 00 00 00       	mov    esi,0x4b
  e2441b:	48 89 cf             	mov    rdi,rcx
  e2441e:	ff d0                	call   rax
  e24420:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  e24424:	89 82 f0 00 00 00    	mov    DWORD PTR [rdx+0xf0],eax
  e2442a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2442e:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e24431:	89 c6                	mov    esi,eax
  e24433:	48 8b 05 c6 51 06 01 	mov    rax,QWORD PTR [rip+0x10651c6]        # 1e89600
  e2443a:	48 89 c7             	mov    rdi,rax
  e2443d:	e8 de 75 87 ff       	call   69ba20
  e24442:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e24445:	85 c0                	test   eax,eax
  e24447:	0f 94 c0             	sete   al
  e2444a:	84 c0                	test   al,al
  e2444c:	74 2b                	je     e24479
  e2444e:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e24452:	be 02 00 00 00       	mov    esi,0x2
  e24457:	48 89 c7             	mov    rdi,rax
  e2445a:	e8 83 04 6b ff       	call   4d48e2
  e2445f:	85 c0                	test   eax,eax
  e24461:	0f 95 c0             	setne  al
  e24464:	84 c0                	test   al,al
  e24466:	74 11                	je     e24479
  e24468:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e2446c:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  e2446f:	8d 50 23             	lea    edx,[rax+0x23]
  e24472:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  e24476:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  e24479:	b8 01 00 00 00       	mov    eax,0x1
  e2447e:	48 83 c4 68          	add    rsp,0x68
  e24482:	5b                   	pop    rbx
  e24483:	c9                   	leave
  e24484:	c3                   	ret
