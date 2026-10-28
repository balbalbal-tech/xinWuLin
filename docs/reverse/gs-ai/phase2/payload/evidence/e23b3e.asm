
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e23b3e:
  e23b3e:	55                   	push   rbp
  e23b3f:	48 89 e5             	mov    rbp,rsp
  e23b42:	53                   	push   rbx
  e23b43:	48 83 ec 28          	sub    rsp,0x28
  e23b47:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  e23b4b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23b4f:	8b 50 4c             	mov    edx,DWORD PTR [rax+0x4c]
  e23b52:	48 8b 05 6f a9 06 01 	mov    rax,QWORD PTR [rip+0x106a96f]        # 1e8e4c8
  e23b59:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e23b60:	89 d6                	mov    esi,edx
  e23b62:	48 89 c7             	mov    rdi,rax
  e23b65:	e8 c4 78 69 ff       	call   4bb42e
  e23b6a:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e23b6e:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  e23b73:	75 1b                	jne    e23b90
  e23b75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23b79:	ba 00 00 00 00       	mov    edx,0x0
  e23b7e:	be 01 00 00 00       	mov    esi,0x1
  e23b83:	48 89 c7             	mov    rdi,rax
  e23b86:	e8 39 3a 00 00       	call   e275c4
  e23b8b:	e9 5d 01 00 00       	jmp    e23ced
  e23b90:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23b94:	8b 40 64             	mov    eax,DWORD PTR [rax+0x64]
  e23b97:	85 c0                	test   eax,eax
  e23b99:	0f 89 e1 00 00 00    	jns    e23c80
  e23b9f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23ba3:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e23ba6:	89 c6                	mov    esi,eax
  e23ba8:	48 8b 05 51 5a 06 01 	mov    rax,QWORD PTR [rip+0x1065a51]        # 1e89600
  e23baf:	48 89 c7             	mov    rdi,rax
  e23bb2:	e8 69 7e 87 ff       	call   69ba20
  e23bb7:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e23bba:	83 f8 02             	cmp    eax,0x2
  e23bbd:	0f 84 bd 00 00 00    	je     e23c80
  e23bc3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23bc7:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  e23bca:	89 c6                	mov    esi,eax
  e23bcc:	48 8b 05 2d 5a 06 01 	mov    rax,QWORD PTR [rip+0x1065a2d]        # 1e89600
  e23bd3:	48 89 c7             	mov    rdi,rax
  e23bd6:	e8 45 7e 87 ff       	call   69ba20
  e23bdb:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  e23bde:	83 f8 03             	cmp    eax,0x3
  e23be1:	0f 84 99 00 00 00    	je     e23c80
  e23be7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23beb:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e23bf1:	83 f8 04             	cmp    eax,0x4
  e23bf4:	0f 84 86 00 00 00    	je     e23c80
  e23bfa:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23bfe:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e23c04:	83 f8 0e             	cmp    eax,0xe
  e23c07:	74 77                	je     e23c80
  e23c09:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23c0d:	be 07 00 00 00       	mov    esi,0x7
  e23c12:	48 89 c7             	mov    rdi,rax
  e23c15:	e8 ec 0c 6b ff       	call   4d4906
  e23c1a:	85 c0                	test   eax,eax
  e23c1c:	74 5b                	je     e23c79
  e23c1e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23c22:	48 89 c7             	mov    rdi,rax
  e23c25:	e8 ce 38 7b ff       	call   5d74f8
  e23c2a:	48 85 c0             	test   rax,rax
  e23c2d:	74 4a                	je     e23c79
  e23c2f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e23c33:	48 89 c7             	mov    rdi,rax
  e23c36:	e8 bd 38 7b ff       	call   5d74f8
  e23c3b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  e23c3e:	48 83 c2 10          	add    rdx,0x10
  e23c42:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  e23c45:	be 00 00 00 00       	mov    esi,0x0
  e23c4a:	48 89 c7             	mov    rdi,rax
  e23c4d:	ff d2                	call   rdx
  e23c4f:	89 c3                	mov    ebx,eax
  e23c51:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23c55:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  e23c59:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23c5c:	48 83 c0 10          	add    rax,0x10
  e23c60:	48 8b 00             	mov    rax,QWORD PTR [rax]
  e23c63:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  e23c67:	48 8b 52 30          	mov    rdx,QWORD PTR [rdx+0x30]
  e23c6b:	be 13 00 00 00       	mov    esi,0x13
  e23c70:	48 89 d7             	mov    rdi,rdx
  e23c73:	ff d0                	call   rax
  e23c75:	39 c3                	cmp    ebx,eax
  e23c77:	75 07                	jne    e23c80
  e23c79:	b8 01 00 00 00       	mov    eax,0x1
  e23c7e:	eb 05                	jmp    e23c85
  e23c80:	b8 00 00 00 00       	mov    eax,0x0
  e23c85:	84 c0                	test   al,al
  e23c87:	74 18                	je     e23ca1
  e23c89:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23c8d:	ba 00 00 00 00       	mov    edx,0x0
  e23c92:	be 01 00 00 00       	mov    esi,0x1
  e23c97:	48 89 c7             	mov    rdi,rax
  e23c9a:	e8 25 39 00 00       	call   e275c4
  e23c9f:	eb 4c                	jmp    e23ced
  e23ca1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23ca5:	8b 90 88 00 00 00    	mov    edx,DWORD PTR [rax+0x88]
  e23cab:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23caf:	8b 40 68             	mov    eax,DWORD PTR [rax+0x68]
  e23cb2:	39 c2                	cmp    edx,eax
  e23cb4:	7c 36                	jl     e23cec
  e23cb6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23cba:	48 89 c7             	mov    rdi,rax
  e23cbd:	e8 32 00 00 00       	call   e23cf4
  e23cc2:	84 c0                	test   al,al
  e23cc4:	74 0e                	je     e23cd4
  e23cc6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23cca:	48 89 c7             	mov    rdi,rax
  e23ccd:	e8 b4 07 00 00       	call   e24486
  e23cd2:	eb 19                	jmp    e23ced
  e23cd4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  e23cd8:	ba 00 00 00 00       	mov    edx,0x0
  e23cdd:	be 01 00 00 00       	mov    esi,0x1
  e23ce2:	48 89 c7             	mov    rdi,rax
  e23ce5:	e8 da 38 00 00       	call   e275c4
  e23cea:	eb 01                	jmp    e23ced
  e23cec:	90                   	nop
  e23ced:	48 83 c4 28          	add    rsp,0x28
  e23cf1:	5b                   	pop    rbx
  e23cf2:	c9                   	leave
  e23cf3:	c3                   	ret
