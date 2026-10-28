
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005bbd96:
  5bbd96:	55                   	push   rbp
  5bbd97:	48 89 e5             	mov    rbp,rsp
  5bbd9a:	53                   	push   rbx
  5bbd9b:	48 83 ec 28          	sub    rsp,0x28
  5bbd9f:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5bbda3:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5bbda6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbdaa:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5bbdb0:	83 f8 07             	cmp    eax,0x7
  5bbdb3:	75 29                	jne    5bbdde
  5bbdb5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbdb9:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bbdc0:	98                   	cwde
  5bbdc1:	89 c6                	mov    esi,eax
  5bbdc3:	48 8b 05 56 1b 8d 01 	mov    rax,QWORD PTR [rip+0x18d1b56]        # 1e8d920
  5bbdca:	48 89 c7             	mov    rdi,rax
  5bbdcd:	e8 7e b4 01 00       	call   5d7250
  5bbdd2:	83 f8 17             	cmp    eax,0x17
  5bbdd5:	75 07                	jne    5bbdde
  5bbdd7:	b8 01 00 00 00       	mov    eax,0x1
  5bbddc:	eb 05                	jmp    5bbde3
  5bbdde:	b8 00 00 00 00       	mov    eax,0x0
  5bbde3:	0f b6 c0             	movzx  eax,al
  5bbde6:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bbde9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbded:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbdf3:	be 77 01 00 00       	mov    esi,0x177
  5bbdf8:	48 89 c7             	mov    rdi,rax
  5bbdfb:	e8 3a 8a f1 ff       	call   4d483a
  5bbe00:	85 c0                	test   eax,eax
  5bbe02:	75 0d                	jne    5bbe11
  5bbe04:	83 7d d4 20          	cmp    DWORD PTR [rbp-0x2c],0x20
  5bbe08:	7e 07                	jle    5bbe11
  5bbe0a:	b8 01 00 00 00       	mov    eax,0x1
  5bbe0f:	eb 05                	jmp    5bbe16
  5bbe11:	b8 00 00 00 00       	mov    eax,0x0
  5bbe16:	84 c0                	test   al,al
  5bbe18:	74 07                	je     5bbe21
  5bbe1a:	c7 45 d4 1f 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x1f
  5bbe21:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  5bbe28:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbe2b:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbe30:	89 c8                	mov    eax,ecx
  5bbe32:	f7 ea                	imul   edx
  5bbe34:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbe37:	89 c2                	mov    edx,eax
  5bbe39:	c1 fa 04             	sar    edx,0x4
  5bbe3c:	89 c8                	mov    eax,ecx
  5bbe3e:	c1 f8 1f             	sar    eax,0x1f
  5bbe41:	89 d1                	mov    ecx,edx
  5bbe43:	29 c1                	sub    ecx,eax
  5bbe45:	89 c8                	mov    eax,ecx
  5bbe47:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bbe4a:	e9 a0 00 00 00       	jmp    5bbeef
  5bbe4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe53:	8b 88 f8 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f8]
  5bbe59:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe5d:	8b 90 f4 12 00 00    	mov    edx,DWORD PTR [rax+0x12f4]
  5bbe63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe67:	be 1f 00 00 00       	mov    esi,0x1f
  5bbe6c:	48 89 c7             	mov    rdi,rax
  5bbe6f:	e8 20 3f 04 00       	call   5ffd94
  5bbe74:	85 c0                	test   eax,eax
  5bbe76:	0f 95 c0             	setne  al
  5bbe79:	84 c0                	test   al,al
  5bbe7b:	74 57                	je     5bbed4
  5bbe7d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbe81:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbe87:	be b9 00 00 00       	mov    esi,0xb9
  5bbe8c:	48 89 c7             	mov    rdi,rax
  5bbe8f:	e8 a6 89 f1 ff       	call   4d483a
  5bbe94:	85 c0                	test   eax,eax
  5bbe96:	0f 9f c0             	setg   al
  5bbe99:	84 c0                	test   al,al
  5bbe9b:	74 17                	je     5bbeb4
  5bbe9d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbea1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbea7:	be 74 00 00 00       	mov    esi,0x74
  5bbeac:	48 89 c7             	mov    rdi,rax
  5bbeaf:	e8 e0 28 05 00       	call   60e794
  5bbeb4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbeb8:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5bbebf:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbec3:	48 89 c6             	mov    rsi,rax
  5bbec6:	48 89 d7             	mov    rdi,rdx
  5bbec9:	e8 0c 4a 03 00       	call   5f08da
  5bbece:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  5bbed2:	eb 1b                	jmp    5bbeef
  5bbed4:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbed8:	0f 85 42 01 00 00    	jne    5bc020
  5bbede:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbee2:	48 89 c7             	mov    rdi,rax
  5bbee5:	e8 8c a3 ff ff       	call   5b6276
  5bbeea:	e9 35 01 00 00       	jmp    5bc024
  5bbeef:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5bbef2:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5bbef5:	0f 9c c0             	setl   al
  5bbef8:	84 c0                	test   al,al
  5bbefa:	0f 85 4f ff ff ff    	jne    5bbe4f
  5bbf00:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbf03:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbf08:	89 c8                	mov    eax,ecx
  5bbf0a:	f7 ea                	imul   edx
  5bbf0c:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbf0f:	89 c2                	mov    edx,eax
  5bbf11:	c1 fa 04             	sar    edx,0x4
  5bbf14:	89 c8                	mov    eax,ecx
  5bbf16:	c1 f8 1f             	sar    eax,0x1f
  5bbf19:	29 c2                	sub    edx,eax
  5bbf1b:	89 d0                	mov    eax,edx
  5bbf1d:	c1 e0 05             	shl    eax,0x5
  5bbf20:	29 d0                	sub    eax,edx
  5bbf22:	89 ca                	mov    edx,ecx
  5bbf24:	29 c2                	sub    edx,eax
  5bbf26:	85 d2                	test   edx,edx
  5bbf28:	0f 84 be 00 00 00    	je     5bbfec
  5bbf2e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf32:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5bbf38:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf3c:	8b b0 f4 12 00 00    	mov    esi,DWORD PTR [rax+0x12f4]
  5bbf42:	8b 4d d4             	mov    ecx,DWORD PTR [rbp-0x2c]
  5bbf45:	ba 43 08 21 84       	mov    edx,0x84210843
  5bbf4a:	89 c8                	mov    eax,ecx
  5bbf4c:	f7 ea                	imul   edx
  5bbf4e:	8d 04 0a             	lea    eax,[rdx+rcx*1]
  5bbf51:	89 c2                	mov    edx,eax
  5bbf53:	c1 fa 04             	sar    edx,0x4
  5bbf56:	89 c8                	mov    eax,ecx
  5bbf58:	c1 f8 1f             	sar    eax,0x1f
  5bbf5b:	89 d3                	mov    ebx,edx
  5bbf5d:	29 c3                	sub    ebx,eax
  5bbf5f:	89 d8                	mov    eax,ebx
  5bbf61:	c1 e0 05             	shl    eax,0x5
  5bbf64:	29 d8                	sub    eax,ebx
  5bbf66:	89 cb                	mov    ebx,ecx
  5bbf68:	29 c3                	sub    ebx,eax
  5bbf6a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf6e:	89 f9                	mov    ecx,edi
  5bbf70:	89 f2                	mov    edx,esi
  5bbf72:	89 de                	mov    esi,ebx
  5bbf74:	48 89 c7             	mov    rdi,rax
  5bbf77:	e8 18 3e 04 00       	call   5ffd94
  5bbf7c:	85 c0                	test   eax,eax
  5bbf7e:	0f 95 c0             	setne  al
  5bbf81:	84 c0                	test   al,al
  5bbf83:	74 53                	je     5bbfd8
  5bbf85:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbf89:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbf8f:	be b9 00 00 00       	mov    esi,0xb9
  5bbf94:	48 89 c7             	mov    rdi,rax
  5bbf97:	e8 9e 88 f1 ff       	call   4d483a
  5bbf9c:	85 c0                	test   eax,eax
  5bbf9e:	0f 9f c0             	setg   al
  5bbfa1:	84 c0                	test   al,al
  5bbfa3:	74 17                	je     5bbfbc
  5bbfa5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfa9:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bbfaf:	be 74 00 00 00       	mov    esi,0x74
  5bbfb4:	48 89 c7             	mov    rdi,rax
  5bbfb7:	e8 d8 27 05 00       	call   60e794
  5bbfbc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfc0:	48 8d 90 58 10 00 00 	lea    rdx,[rax+0x1058]
  5bbfc7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfcb:	48 89 c6             	mov    rsi,rax
  5bbfce:	48 89 d7             	mov    rdi,rdx
  5bbfd1:	e8 04 49 03 00       	call   5f08da
  5bbfd6:	eb 14                	jmp    5bbfec
  5bbfd8:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bbfdc:	75 45                	jne    5bc023
  5bbfde:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbfe2:	48 89 c7             	mov    rdi,rax
  5bbfe5:	e8 8c a2 ff ff       	call   5b6276
  5bbfea:	eb 38                	jmp    5bc024
  5bbfec:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bbff0:	ba 01 00 00 00       	mov    edx,0x1
  5bbff5:	be 00 00 00 01       	mov    esi,0x1000000
  5bbffa:	48 89 c7             	mov    rdi,rax
  5bbffd:	e8 96 d3 fe ff       	call   5a9398
  5bc002:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bc006:	75 1c                	jne    5bc024
  5bc008:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5bc00c:	ba 00 00 00 00       	mov    edx,0x0
  5bc011:	be 00 04 00 00       	mov    esi,0x400
  5bc016:	48 89 c7             	mov    rdi,rax
  5bc019:	e8 7a d3 fe ff       	call   5a9398
  5bc01e:	eb 04                	jmp    5bc024
  5bc020:	90                   	nop
  5bc021:	eb 01                	jmp    5bc024
  5bc023:	90                   	nop
  5bc024:	48 83 c4 28          	add    rsp,0x28
  5bc028:	5b                   	pop    rbx
  5bc029:	c9                   	leave
  5bc02a:	c3                   	ret
