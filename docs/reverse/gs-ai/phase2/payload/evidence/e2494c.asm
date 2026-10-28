
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e2494c:
  e2494c:	55                   	push   rbp
  e2494d:	48 89 e5             	mov    rbp,rsp
  e24950:	53                   	push   rbx
  e24951:	48 83 ec 78          	sub    rsp,0x78
  e24955:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  e24959:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e2495d:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24963:	85 c0                	test   eax,eax
  e24965:	79 1b                	jns    e24982
  e24967:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e2496b:	ba 00 00 00 00       	mov    edx,0x0
  e24970:	be 01 00 00 00       	mov    esi,0x1
  e24975:	48 89 c7             	mov    rdi,rax
  e24978:	e8 47 2c 00 00       	call   e275c4
  e2497d:	e9 31 07 00 00       	jmp    e250b3
  e24982:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24986:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e24989:	89 c6                	mov    esi,eax
  e2498b:	48 8b 05 6e 4c 06 01 	mov    rax,QWORD PTR [rip+0x1064c6e]        # 1e89600
  e24992:	48 89 c7             	mov    rdi,rax
  e24995:	e8 86 70 87 ff       	call   69ba20
  e2499a:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e2499d:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  e249a0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e249a4:	8b 90 88 00 00 00    	mov    edx,DWORD PTR [rax+0x88]
  e249aa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e249ae:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  e249b1:	39 c2                	cmp    edx,eax
  e249b3:	7d 17                	jge    e249cc
  e249b5:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e249b9:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  e249bc:	85 c0                	test   eax,eax
  e249be:	7f 5c                	jg     e24a1c
  e249c0:	83 7d b8 01          	cmp    DWORD PTR [rbp-0x48],0x1
  e249c4:	74 56                	je     e24a1c
  e249c6:	83 7d b8 02          	cmp    DWORD PTR [rbp-0x48],0x2
  e249ca:	74 50                	je     e24a1c
  e249cc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e249d0:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e249d3:	89 c6                	mov    esi,eax
  e249d5:	48 8b 05 24 4c 06 01 	mov    rax,QWORD PTR [rip+0x1064c24]        # 1e89600
  e249dc:	48 89 c7             	mov    rdi,rax
  e249df:	e8 3c 70 87 ff       	call   69ba20
  e249e4:	8b 40 50             	mov    eax,DWORD PTR [rax+0x50]
  e249e7:	85 c0                	test   eax,eax
  e249e9:	0f 95 c0             	setne  al
  e249ec:	84 c0                	test   al,al
  e249ee:	74 11                	je     e24a01
  e249f0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e249f4:	be 00 00 00 00       	mov    esi,0x0
  e249f9:	48 89 c7             	mov    rdi,rax
  e249fc:	e8 23 28 00 00       	call   e27224
  e24a01:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24a05:	ba 00 00 00 00       	mov    edx,0x0
  e24a0a:	be 00 00 00 00       	mov    esi,0x0
  e24a0f:	48 89 c7             	mov    rdi,rax
  e24a12:	e8 ad 2b 00 00       	call   e275c4
  e24a17:	e9 97 06 00 00       	jmp    e250b3
  e24a1c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24a20:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24a24:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24a27:	48 83 c0 10          	add    rax,0x10
  e24a2b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24a2e:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e24a32:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e24a36:	be 20 00 00 00       	mov    esi,0x20
  e24a3b:	48 89 d7             	mov    rdi,rdx
  e24a3e:	ff d0                	call   rax
  e24a40:	85 c0                	test   eax,eax
  e24a42:	74 2f                	je     e24a73
  e24a44:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24a48:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24a4c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24a4f:	48 83 c0 10          	add    rax,0x10
  e24a53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24a56:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e24a5a:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e24a5e:	be 09 00 00 00       	mov    esi,0x9
  e24a63:	48 89 d7             	mov    rdi,rdx
  e24a66:	ff d0                	call   rax
  e24a68:	85 c0                	test   eax,eax
  e24a6a:	75 07                	jne    e24a73
  e24a6c:	b8 01 00 00 00       	mov    eax,0x1
  e24a71:	eb 05                	jmp    e24a78
  e24a73:	b8 00 00 00 00       	mov    eax,0x0
  e24a78:	84 c0                	test   al,al
  e24a7a:	0f 84 93 00 00 00    	je     e24b13
  e24a80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24a84:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e24a87:	48 8b 05 3a 9a 06 01 	mov    rax,QWORD PTR [rip+0x1069a3a]        # 1e8e4c8
  e24a8e:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e24a95:	89 d6                	mov    esi,edx
  e24a97:	48 89 c7             	mov    rdi,rax
  e24a9a:	e8 8f 69 69 ff       	call   4bb42e
  e24a9f:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  e24aa3:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  e24aa8:	75 1b                	jne    e24ac5
  e24aaa:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24aae:	ba 00 00 00 00       	mov    edx,0x0
  e24ab3:	be 00 00 00 00       	mov    esi,0x0
  e24ab8:	48 89 c7             	mov    rdi,rax
  e24abb:	e8 04 2b 00 00       	call   e275c4
  e24ac0:	e9 ee 05 00 00       	jmp    e250b3
  e24ac5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e24ac9:	48 8d 55 b0          	lea    rdx,[rbp-0x50]
  e24acd:	48 8d 4d b4          	lea    rcx,[rbp-0x4c]
  e24ad1:	48 89 ce             	mov    rsi,rcx
  e24ad4:	48 89 c7             	mov    rdi,rax
  e24ad7:	e8 ae b1 7d ff       	call   5ffc8a
  e24adc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24ae0:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  e24ae3:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  e24ae6:	39 c2                	cmp    edx,eax
  e24ae8:	75 0e                	jne    e24af8
  e24aea:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24aee:	8b 50 78             	mov    edx,DWORD PTR [rax+0x78]
  e24af1:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  e24af4:	39 c2                	cmp    edx,eax
  e24af6:	74 1b                	je     e24b13
  e24af8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24afc:	ba 00 00 00 00       	mov    edx,0x0
  e24b01:	be 00 00 00 00       	mov    esi,0x0
  e24b06:	48 89 c7             	mov    rdi,rax
  e24b09:	e8 b6 2a 00 00       	call   e275c4
  e24b0e:	e9 a0 05 00 00       	jmp    e250b3
  e24b13:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b17:	0f b6 40 14          	movzx  eax,BYTE PTR [rax+0x14]
  e24b1b:	84 c0                	test   al,al
  e24b1d:	74 52                	je     e24b71
  e24b1f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b23:	8b 50 0c             	mov    edx,DWORD PTR [rax+0xc]
  e24b26:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b2a:	0f b6 40 14          	movzx  eax,BYTE PTR [rax+0x14]
  e24b2e:	0f be c0             	movsx  eax,al
  e24b31:	01 c2                	add    edx,eax
  e24b33:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b37:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  e24b3a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b3e:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  e24b41:	85 c0                	test   eax,eax
  e24b43:	79 0b                	jns    e24b50
  e24b45:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b49:	c7 40 0c 00 00 00 00 	mov    DWORD PTR [rax+0xc],0x0
  e24b50:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b54:	0f b6 40 14          	movzx  eax,BYTE PTR [rax+0x14]
  e24b58:	89 c2                	mov    edx,eax
  e24b5a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b5e:	0f b6 40 15          	movzx  eax,BYTE PTR [rax+0x15]
  e24b62:	89 d1                	mov    ecx,edx
  e24b64:	28 c1                	sub    cl,al
  e24b66:	89 c8                	mov    eax,ecx
  e24b68:	89 c2                	mov    edx,eax
  e24b6a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b6e:	88 50 14             	mov    BYTE PTR [rax+0x14],dl
  e24b71:	c6 45 bf 01          	mov    BYTE PTR [rbp-0x41],0x1
  e24b75:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b79:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24b7f:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  e24b82:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  e24b89:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b8d:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e24b91:	3c 01                	cmp    al,0x1
  e24b93:	74 1c                	je     e24bb1
  e24b95:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24b99:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e24b9d:	3c 02                	cmp    al,0x2
  e24b9f:	74 10                	je     e24bb1
  e24ba1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24ba5:	0f b6 40 24          	movzx  eax,BYTE PTR [rax+0x24]
  e24ba9:	3c 03                	cmp    al,0x3
  e24bab:	0f 85 a4 02 00 00    	jne    e24e55
  e24bb1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24bb5:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  e24bb8:	ba 67 66 66 66       	mov    edx,0x66666667
  e24bbd:	89 c8                	mov    eax,ecx
  e24bbf:	f7 ea                	imul   edx
  e24bc1:	c1 fa 02             	sar    edx,0x2
  e24bc4:	89 c8                	mov    eax,ecx
  e24bc6:	c1 f8 1f             	sar    eax,0x1f
  e24bc9:	89 d1                	mov    ecx,edx
  e24bcb:	29 c1                	sub    ecx,eax
  e24bcd:	89 c8                	mov    eax,ecx
  e24bcf:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  e24bd2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24bd6:	8b 90 bc 00 00 00    	mov    edx,DWORD PTR [rax+0xbc]
  e24bdc:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24be0:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24be6:	39 c2                	cmp    edx,eax
  e24be8:	75 30                	jne    e24c1a
  e24bea:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24bee:	8b 90 c0 00 00 00    	mov    edx,DWORD PTR [rax+0xc0]
  e24bf4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24bf8:	8b 80 94 00 00 00    	mov    eax,DWORD PTR [rax+0x94]
  e24bfe:	39 c2                	cmp    edx,eax
  e24c00:	75 18                	jne    e24c1a
  e24c02:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c06:	8b 90 c4 00 00 00    	mov    edx,DWORD PTR [rax+0xc4]
  e24c0c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c10:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e24c16:	39 c2                	cmp    edx,eax
  e24c18:	74 07                	je     e24c21
  e24c1a:	b8 01 00 00 00       	mov    eax,0x1
  e24c1f:	eb 05                	jmp    e24c26
  e24c21:	b8 00 00 00 00       	mov    eax,0x0
  e24c26:	88 45 db             	mov    BYTE PTR [rbp-0x25],al
  e24c29:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  e24c30:	e9 2d 01 00 00       	jmp    e24d62
  e24c35:	80 7d db 00          	cmp    BYTE PTR [rbp-0x25],0x0
  e24c39:	74 0d                	je     e24c48
  e24c3b:	80 7d bf 00          	cmp    BYTE PTR [rbp-0x41],0x0
  e24c3f:	74 07                	je     e24c48
  e24c41:	b8 01 00 00 00       	mov    eax,0x1
  e24c46:	eb 05                	jmp    e24c4d
  e24c48:	b8 00 00 00 00       	mov    eax,0x0
  e24c4d:	0f b6 d0             	movzx  edx,al
  e24c50:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c54:	be 0a 00 00 00       	mov    esi,0xa
  e24c59:	48 89 c7             	mov    rdi,rax
  e24c5c:	e8 59 04 00 00       	call   e250ba
  e24c61:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  e24c64:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c68:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24c6e:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  e24c71:	74 3b                	je     e24cae
  e24c73:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c77:	8b 48 2c             	mov    ecx,DWORD PTR [rax+0x2c]
  e24c7a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c7e:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  e24c84:	48 8b 05 dd 92 06 01 	mov    rax,QWORD PTR [rip+0x10692dd]        # 1e8df68
  e24c8b:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  e24c8e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24c92:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e24c95:	48 98                	cdqe
  e24c97:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e24c9e:	48 01 c3             	add    rbx,rax
  e24ca1:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e24ca4:	89 c6                	mov    esi,eax
  e24ca6:	48 89 df             	mov    rdi,rbx
  e24ca9:	e8 e6 86 8b ff       	call   6dd394
  e24cae:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24cb2:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24cb8:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  e24cbb:	83 7d c4 01          	cmp    DWORD PTR [rbp-0x3c],0x1
  e24cbf:	75 25                	jne    e24ce6
  e24cc1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24cc5:	be 00 00 00 00       	mov    esi,0x0
  e24cca:	48 89 c7             	mov    rdi,rax
  e24ccd:	e8 52 25 00 00       	call   e27224
  e24cd2:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24cd6:	0f b6 40 6c          	movzx  eax,BYTE PTR [rax+0x6c]
  e24cda:	83 f0 01             	xor    eax,0x1
  e24cdd:	84 c0                	test   al,al
  e24cdf:	74 26                	je     e24d07
  e24ce1:	e9 cd 03 00 00       	jmp    e250b3
  e24ce6:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  e24cea:	75 1b                	jne    e24d07
  e24cec:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24cf0:	ba 00 00 00 00       	mov    edx,0x0
  e24cf5:	be 00 00 00 00       	mov    esi,0x0
  e24cfa:	48 89 c7             	mov    rdi,rax
  e24cfd:	e8 c2 28 00 00       	call   e275c4
  e24d02:	e9 ac 03 00 00       	jmp    e250b3
  e24d07:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d0b:	8b 90 bc 00 00 00    	mov    edx,DWORD PTR [rax+0xbc]
  e24d11:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d15:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24d1b:	39 c2                	cmp    edx,eax
  e24d1d:	75 30                	jne    e24d4f
  e24d1f:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d23:	8b 90 c0 00 00 00    	mov    edx,DWORD PTR [rax+0xc0]
  e24d29:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d2d:	8b 80 94 00 00 00    	mov    eax,DWORD PTR [rax+0x94]
  e24d33:	39 c2                	cmp    edx,eax
  e24d35:	75 18                	jne    e24d4f
  e24d37:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d3b:	8b 90 c4 00 00 00    	mov    edx,DWORD PTR [rax+0xc4]
  e24d41:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d45:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  e24d4b:	39 c2                	cmp    edx,eax
  e24d4d:	74 07                	je     e24d56
  e24d4f:	b8 01 00 00 00       	mov    eax,0x1
  e24d54:	eb 05                	jmp    e24d5b
  e24d56:	b8 00 00 00 00       	mov    eax,0x0
  e24d5b:	88 45 db             	mov    BYTE PTR [rbp-0x25],al
  e24d5e:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  e24d62:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e24d65:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  e24d68:	0f 9c c0             	setl   al
  e24d6b:	84 c0                	test   al,al
  e24d6d:	0f 85 c2 fe ff ff    	jne    e24c35
  e24d73:	80 7d db 00          	cmp    BYTE PTR [rbp-0x25],0x0
  e24d77:	74 0d                	je     e24d86
  e24d79:	80 7d bf 00          	cmp    BYTE PTR [rbp-0x41],0x0
  e24d7d:	74 07                	je     e24d86
  e24d7f:	b8 01 00 00 00       	mov    eax,0x1
  e24d84:	eb 05                	jmp    e24d8b
  e24d86:	b8 00 00 00 00       	mov    eax,0x0
  e24d8b:	0f b6 f0             	movzx  esi,al
  e24d8e:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24d92:	8b 58 10             	mov    ebx,DWORD PTR [rax+0x10]
  e24d95:	ba 67 66 66 66       	mov    edx,0x66666667
  e24d9a:	89 d8                	mov    eax,ebx
  e24d9c:	f7 ea                	imul   edx
  e24d9e:	c1 fa 02             	sar    edx,0x2
  e24da1:	89 d8                	mov    eax,ebx
  e24da3:	c1 f8 1f             	sar    eax,0x1f
  e24da6:	89 d1                	mov    ecx,edx
  e24da8:	29 c1                	sub    ecx,eax
  e24daa:	89 c8                	mov    eax,ecx
  e24dac:	c1 e0 02             	shl    eax,0x2
  e24daf:	01 c8                	add    eax,ecx
  e24db1:	01 c0                	add    eax,eax
  e24db3:	89 d9                	mov    ecx,ebx
  e24db5:	29 c1                	sub    ecx,eax
  e24db7:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24dbb:	89 f2                	mov    edx,esi
  e24dbd:	89 ce                	mov    esi,ecx
  e24dbf:	48 89 c7             	mov    rdi,rax
  e24dc2:	e8 f3 02 00 00       	call   e250ba
  e24dc7:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  e24dca:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24dce:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24dd4:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  e24dd7:	74 3b                	je     e24e14
  e24dd9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24ddd:	8b 48 2c             	mov    ecx,DWORD PTR [rax+0x2c]
  e24de0:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24de4:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  e24dea:	48 8b 05 77 91 06 01 	mov    rax,QWORD PTR [rip+0x1069177]        # 1e8df68
  e24df1:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  e24df4:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24df8:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e24dfb:	48 98                	cdqe
  e24dfd:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e24e04:	48 01 c3             	add    rbx,rax
  e24e07:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e24e0a:	89 c6                	mov    esi,eax
  e24e0c:	48 89 df             	mov    rdi,rbx
  e24e0f:	e8 80 85 8b ff       	call   6dd394
  e24e14:	83 7d c4 01          	cmp    DWORD PTR [rbp-0x3c],0x1
  e24e18:	75 16                	jne    e24e30
  e24e1a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e1e:	be 00 00 00 00       	mov    esi,0x0
  e24e23:	48 89 c7             	mov    rdi,rax
  e24e26:	e8 f9 23 00 00       	call   e27224
  e24e2b:	e9 83 02 00 00       	jmp    e250b3
  e24e30:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  e24e34:	0f 85 be 00 00 00    	jne    e24ef8
  e24e3a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e3e:	ba 00 00 00 00       	mov    edx,0x0
  e24e43:	be 00 00 00 00       	mov    esi,0x0
  e24e48:	48 89 c7             	mov    rdi,rax
  e24e4b:	e8 74 27 00 00       	call   e275c4
  e24e50:	e9 5e 02 00 00       	jmp    e250b3
  e24e55:	0f b6 55 bf          	movzx  edx,BYTE PTR [rbp-0x41]
  e24e59:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e5d:	8b 48 10             	mov    ecx,DWORD PTR [rax+0x10]
  e24e60:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e64:	89 ce                	mov    esi,ecx
  e24e66:	48 89 c7             	mov    rdi,rax
  e24e69:	e8 4c 02 00 00       	call   e250ba
  e24e6e:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  e24e71:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e75:	8b 80 90 00 00 00    	mov    eax,DWORD PTR [rax+0x90]
  e24e7b:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  e24e7e:	74 3b                	je     e24ebb
  e24e80:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e84:	8b 48 2c             	mov    ecx,DWORD PTR [rax+0x2c]
  e24e87:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e8b:	8b 90 90 00 00 00    	mov    edx,DWORD PTR [rax+0x90]
  e24e91:	48 8b 05 d0 90 06 01 	mov    rax,QWORD PTR [rip+0x10690d0]        # 1e8df68
  e24e98:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  e24e9b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24e9f:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  e24ea2:	48 98                	cdqe
  e24ea4:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  e24eab:	48 01 c3             	add    rbx,rax
  e24eae:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  e24eb1:	89 c6                	mov    esi,eax
  e24eb3:	48 89 df             	mov    rdi,rbx
  e24eb6:	e8 d9 84 8b ff       	call   6dd394
  e24ebb:	83 7d c4 01          	cmp    DWORD PTR [rbp-0x3c],0x1
  e24ebf:	75 16                	jne    e24ed7
  e24ec1:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24ec5:	be 00 00 00 00       	mov    esi,0x0
  e24eca:	48 89 c7             	mov    rdi,rax
  e24ecd:	e8 52 23 00 00       	call   e27224
  e24ed2:	e9 dc 01 00 00       	jmp    e250b3
  e24ed7:	83 7d c4 02          	cmp    DWORD PTR [rbp-0x3c],0x2
  e24edb:	75 1c                	jne    e24ef9
  e24edd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24ee1:	ba 00 00 00 00       	mov    edx,0x0
  e24ee6:	be 00 00 00 00       	mov    esi,0x0
  e24eeb:	48 89 c7             	mov    rdi,rax
  e24eee:	e8 d1 26 00 00       	call   e275c4
  e24ef3:	e9 bb 01 00 00       	jmp    e250b3
  e24ef8:	90                   	nop
  e24ef9:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24efd:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24f01:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f04:	48 83 c0 18          	add    rax,0x18
  e24f08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f0b:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e24f0f:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e24f13:	0f be d2             	movsx  edx,dl
  e24f16:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  e24f1a:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e24f1e:	be 49 00 00 00       	mov    esi,0x49
  e24f23:	48 89 cf             	mov    rdi,rcx
  e24f26:	ff d0                	call   rax
  e24f28:	85 c0                	test   eax,eax
  e24f2a:	0f 8e 94 00 00 00    	jle    e24fc4
  e24f30:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24f34:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24f38:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f3b:	48 83 c0 18          	add    rax,0x18
  e24f3f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f42:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e24f46:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e24f4a:	0f be d2             	movsx  edx,dl
  e24f4d:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  e24f51:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e24f55:	be 4a 00 00 00       	mov    esi,0x4a
  e24f5a:	48 89 cf             	mov    rdi,rcx
  e24f5d:	ff d0                	call   rax
  e24f5f:	85 c0                	test   eax,eax
  e24f61:	7e 61                	jle    e24fc4
  e24f63:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24f67:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  e24f6d:	85 c0                	test   eax,eax
  e24f6f:	7e 53                	jle    e24fc4
  e24f71:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24f75:	8b 98 88 00 00 00    	mov    ebx,DWORD PTR [rax+0x88]
  e24f7b:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24f7f:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24f83:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f86:	48 83 c0 18          	add    rax,0x18
  e24f8a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e24f8d:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e24f91:	0f b6 52 38          	movzx  edx,BYTE PTR [rdx+0x38]
  e24f95:	0f be d2             	movsx  edx,dl
  e24f98:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  e24f9c:	48 8b 49 30          	mov    rcx,QWORD PTR [rcx+0x30]
  e24fa0:	be 4a 00 00 00       	mov    esi,0x4a
  e24fa5:	48 89 cf             	mov    rdi,rcx
  e24fa8:	ff d0                	call   rax
  e24faa:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  e24fad:	89 da                	mov    edx,ebx
  e24faf:	89 d0                	mov    eax,edx
  e24fb1:	c1 fa 1f             	sar    edx,0x1f
  e24fb4:	f7 7d 8c             	idiv   DWORD PTR [rbp-0x74]
  e24fb7:	89 d0                	mov    eax,edx
  e24fb9:	85 c0                	test   eax,eax
  e24fbb:	75 07                	jne    e24fc4
  e24fbd:	b8 01 00 00 00       	mov    eax,0x1
  e24fc2:	eb 05                	jmp    e24fc9
  e24fc4:	b8 00 00 00 00       	mov    eax,0x0
  e24fc9:	84 c0                	test   al,al
  e24fcb:	74 24                	je     e24ff1
  e24fcd:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24fd1:	0f b6 40 38          	movzx  eax,BYTE PTR [rax+0x38]
  e24fd5:	0f be d0             	movsx  edx,al
  e24fd8:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24fdc:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e24fe0:	48 8b 4d 98          	mov    rcx,QWORD PTR [rbp-0x68]
  e24fe4:	be 00 00 00 00       	mov    esi,0x0
  e24fe9:	48 89 c7             	mov    rdi,rax
  e24fec:	e8 6f e2 87 ff       	call   6a3260
  e24ff1:	83 7d b8 04          	cmp    DWORD PTR [rbp-0x48],0x4
  e24ff5:	0f 85 b8 00 00 00    	jne    e250b3
  e24ffb:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e24fff:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  e25002:	85 c0                	test   eax,eax
  e25004:	0f 8e a9 00 00 00    	jle    e250b3
  e2500a:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e2500e:	8b 80 88 00 00 00    	mov    eax,DWORD PTR [rax+0x88]
  e25014:	48 8b 55 98          	mov    rdx,QWORD PTR [rbp-0x68]
  e25018:	8b 4a 1c             	mov    ecx,DWORD PTR [rdx+0x1c]
  e2501b:	89 c2                	mov    edx,eax
  e2501d:	c1 fa 1f             	sar    edx,0x1f
  e25020:	f7 f9                	idiv   ecx
  e25022:	89 d0                	mov    eax,edx
  e25024:	85 c0                	test   eax,eax
  e25026:	0f 85 87 00 00 00    	jne    e250b3
  e2502c:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e25030:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e25033:	c1 e8 10             	shr    eax,0x10
  e25036:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e25039:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e2503d:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e25040:	25 ff ff 00 00       	and    eax,0xffff
  e25045:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e25048:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e2504b:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e2504e:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  e25054:	b9 00 00 00 00       	mov    ecx,0x0
  e25059:	89 c6                	mov    esi,eax
  e2505b:	48 8b 05 be 88 06 01 	mov    rax,QWORD PTR [rip+0x10688be]        # 1e8d920
  e25062:	48 89 c7             	mov    rdi,rax
  e25065:	e8 d6 b0 89 ff       	call   6c0140
  e2506a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e2506e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e25073:	74 3e                	je     e250b3
  e25075:	48 8d 55 a8          	lea    rdx,[rbp-0x58]
  e25079:	48 8d 4d ac          	lea    rcx,[rbp-0x54]
  e2507d:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e25081:	48 89 ce             	mov    rsi,rcx
  e25084:	48 89 c7             	mov    rdi,rax
  e25087:	e8 28 2a 7b ff       	call   5d7ab4
  e2508c:	8b 75 a8             	mov    esi,DWORD PTR [rbp-0x58]
  e2508f:	8b 4d ac             	mov    ecx,DWORD PTR [rbp-0x54]
  e25092:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  e25096:	8b 58 5c             	mov    ebx,DWORD PTR [rax+0x5c]
  e25099:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e2509c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e250a0:	41 b9 00 00 00 00    	mov    r9d,0x0
  e250a6:	41 89 f0             	mov    r8d,esi
  e250a9:	89 de                	mov    esi,ebx
  e250ab:	48 89 c7             	mov    rdi,rax
  e250ae:	e8 51 d7 87 ff       	call   6a2804
  e250b3:	48 83 c4 78          	add    rsp,0x78
  e250b7:	5b                   	pop    rbx
  e250b8:	c9                   	leave
  e250b9:	c3                   	ret
