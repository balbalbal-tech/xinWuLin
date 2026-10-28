
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005bcb1e:
  5bcb1e:	55                   	push   rbp
  5bcb1f:	48 89 e5             	mov    rbp,rsp
  5bcb22:	53                   	push   rbx
  5bcb23:	48 83 ec 38          	sub    rsp,0x38
  5bcb27:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5bcb2b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb2f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcb35:	be a8 00 00 00       	mov    esi,0xa8
  5bcb3a:	48 89 c7             	mov    rdi,rax
  5bcb3d:	e8 f8 7c f1 ff       	call   4d483a
  5bcb42:	83 e0 02             	and    eax,0x2
  5bcb45:	85 c0                	test   eax,eax
  5bcb47:	0f 95 c0             	setne  al
  5bcb4a:	84 c0                	test   al,al
  5bcb4c:	74 11                	je     5bcb5f
  5bcb4e:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb52:	48 89 c7             	mov    rdi,rax
  5bcb55:	e8 1c 97 ff ff       	call   5b6276
  5bcb5a:	e9 9d 02 00 00       	jmp    5bcdfc
  5bcb5f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb63:	0f b7 80 cc 14 00 00 	movzx  eax,WORD PTR [rax+0x14cc]
  5bcb6a:	66 83 f8 64          	cmp    ax,0x64
  5bcb6e:	7e 18                	jle    5bcb88
  5bcb70:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb74:	ba 00 00 00 00       	mov    edx,0x0
  5bcb79:	be 00 00 00 02       	mov    esi,0x2000000
  5bcb7e:	48 89 c7             	mov    rdi,rax
  5bcb81:	e8 12 c8 fe ff       	call   5a9398
  5bcb86:	eb 24                	jmp    5bcbac
  5bcb88:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb8c:	be 00 01 00 00       	mov    esi,0x100
  5bcb91:	48 89 c7             	mov    rdi,rax
  5bcb94:	e8 49 7d f1 ff       	call   4d48e2
  5bcb99:	89 c2                	mov    edx,eax
  5bcb9b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcb9f:	be 00 00 00 02       	mov    esi,0x2000000
  5bcba4:	48 89 c7             	mov    rdi,rax
  5bcba7:	e8 ec c7 fe ff       	call   5a9398
  5bcbac:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbb0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcbb6:	be 77 01 00 00       	mov    esi,0x177
  5bcbbb:	48 89 c7             	mov    rdi,rax
  5bcbbe:	e8 77 7c f1 ff       	call   4d483a
  5bcbc3:	85 c0                	test   eax,eax
  5bcbc5:	0f 9f c0             	setg   al
  5bcbc8:	84 c0                	test   al,al
  5bcbca:	0f 84 bd 01 00 00    	je     5bcd8d
  5bcbd0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbd4:	48 89 c7             	mov    rdi,rax
  5bcbd7:	e8 12 d3 ef ff       	call   4b9eee
  5bcbdc:	85 c0                	test   eax,eax
  5bcbde:	74 15                	je     5bcbf5
  5bcbe0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcbe4:	be 00 00 00 02       	mov    esi,0x2000000
  5bcbe9:	48 89 c7             	mov    rdi,rax
  5bcbec:	e8 f1 7c f1 ff       	call   4d48e2
  5bcbf1:	85 c0                	test   eax,eax
  5bcbf3:	74 07                	je     5bcbfc
  5bcbf5:	b8 01 00 00 00       	mov    eax,0x1
  5bcbfa:	eb 05                	jmp    5bcc01
  5bcbfc:	b8 00 00 00 00       	mov    eax,0x0
  5bcc01:	84 c0                	test   al,al
  5bcc03:	0f 84 76 01 00 00    	je     5bcd7f
  5bcc09:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc0d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcc13:	be 79 01 00 00       	mov    esi,0x179
  5bcc18:	48 89 c7             	mov    rdi,rax
  5bcc1b:	e8 1a 7c f1 ff       	call   4d483a
  5bcc20:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bcc23:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bcc27:	0f 94 c0             	sete   al
  5bcc2a:	84 c0                	test   al,al
  5bcc2c:	74 07                	je     5bcc35
  5bcc2e:	c7 45 e4 12 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x12
  5bcc35:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc39:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcc3f:	89 c2                	mov    edx,eax
  5bcc41:	c1 fa 1f             	sar    edx,0x1f
  5bcc44:	f7 7d e4             	idiv   DWORD PTR [rbp-0x1c]
  5bcc47:	89 d0                	mov    eax,edx
  5bcc49:	85 c0                	test   eax,eax
  5bcc4b:	0f 85 15 01 00 00    	jne    5bcd66
  5bcc51:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc55:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcc5b:	be 77 01 00 00       	mov    esi,0x177
  5bcc60:	48 89 c7             	mov    rdi,rax
  5bcc63:	e8 d2 7b f1 ff       	call   4d483a
  5bcc68:	89 c1                	mov    ecx,eax
  5bcc6a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcc6e:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcc74:	89 c2                	mov    edx,eax
  5bcc76:	c1 fa 1f             	sar    edx,0x1f
  5bcc79:	f7 7d e4             	idiv   DWORD PTR [rbp-0x1c]
  5bcc7c:	83 c0 01             	add    eax,0x1
  5bcc7f:	0f af c1             	imul   eax,ecx
  5bcc82:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcc86:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5bcc8d:	b9 00 00 00 00       	mov    ecx,0x0
  5bcc92:	89 c2                	mov    edx,eax
  5bcc94:	be 7a 01 00 00       	mov    esi,0x17a
  5bcc99:	48 89 df             	mov    rdi,rbx
  5bcc9c:	e8 3f df 04 00       	call   60abe0
  5bcca1:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcca5:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccab:	be 9a 00 00 00       	mov    esi,0x9a
  5bccb0:	48 89 c7             	mov    rdi,rax
  5bccb3:	e8 82 7b f1 ff       	call   4d483a
  5bccb8:	89 c3                	mov    ebx,eax
  5bccba:	c1 e3 08             	shl    ebx,0x8
  5bccbd:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccc1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccc7:	be 99 00 00 00       	mov    esi,0x99
  5bcccc:	48 89 c7             	mov    rdi,rax
  5bcccf:	e8 66 7b f1 ff       	call   4d483a
  5bccd4:	8d 04 03             	lea    eax,[rbx+rax*1]
  5bccd7:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5bccda:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccde:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcce4:	48 89 c7             	mov    rdi,rax
  5bcce7:	e8 38 db 04 00       	call   60a824
  5bccec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bccf0:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bccf6:	be 9a 00 00 00       	mov    esi,0x9a
  5bccfb:	48 89 c7             	mov    rdi,rax
  5bccfe:	e8 37 7b f1 ff       	call   4d483a
  5bcd03:	89 c3                	mov    ebx,eax
  5bcd05:	c1 e3 08             	shl    ebx,0x8
  5bcd08:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd0c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bcd12:	be 99 00 00 00       	mov    esi,0x99
  5bcd17:	48 89 c7             	mov    rdi,rax
  5bcd1a:	e8 1b 7b f1 ff       	call   4d483a
  5bcd1f:	8d 04 03             	lea    eax,[rbx+rax*1]
  5bcd22:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bcd25:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bcd28:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  5bcd2b:	74 39                	je     5bcd66
  5bcd2d:	66 c7 45 d0 2c 00    	mov    WORD PTR [rbp-0x30],0x2c
  5bcd33:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bcd36:	66 89 45 d2          	mov    WORD PTR [rbp-0x2e],ax
  5bcd3a:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcd3e:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  5bcd42:	41 b8 01 00 00 00    	mov    r8d,0x1
  5bcd48:	48 89 d1             	mov    rcx,rdx
  5bcd4b:	ba 01 00 00 00       	mov    edx,0x1
  5bcd50:	48 89 c6             	mov    rsi,rax
  5bcd53:	48 8b 05 8e fc 8c 01 	mov    rax,QWORD PTR [rip+0x18cfc8e]        # 1e8c9e8
  5bcd5a:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5bcd61:	e8 fc f4 08 00       	call   64c262
  5bcd66:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd6a:	8b 80 cc 18 00 00    	mov    eax,DWORD PTR [rax+0x18cc]
  5bcd70:	8d 50 01             	lea    edx,[rax+0x1]
  5bcd73:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd77:	89 90 cc 18 00 00    	mov    DWORD PTR [rax+0x18cc],edx
  5bcd7d:	eb 0e                	jmp    5bcd8d
  5bcd7f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd83:	c7 80 cc 18 00 00 00 	mov    DWORD PTR [rax+0x18cc],0x0
  5bcd8a:	00 00 00 
  5bcd8d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcd91:	8b 80 fc 12 00 00    	mov    eax,DWORD PTR [rax+0x12fc]
  5bcd97:	c1 e8 10             	shr    eax,0x10
  5bcd9a:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bcd9d:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5bcda1:	7e 13                	jle    5bcdb6
  5bcda3:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5bcda6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdaa:	89 d6                	mov    esi,edx
  5bcdac:	48 89 c7             	mov    rdi,rax
  5bcdaf:	e8 e2 ef ff ff       	call   5bbd96
  5bcdb4:	eb 46                	jmp    5bcdfc
  5bcdb6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdba:	be 00 00 00 02       	mov    esi,0x2000000
  5bcdbf:	48 89 c7             	mov    rdi,rax
  5bcdc2:	e8 1b 7b f1 ff       	call   4d48e2
  5bcdc7:	85 c0                	test   eax,eax
  5bcdc9:	74 07                	je     5bcdd2
  5bcdcb:	b8 9a 00 00 00       	mov    eax,0x9a
  5bcdd0:	eb 05                	jmp    5bcdd7
  5bcdd2:	b8 99 00 00 00       	mov    eax,0x99
  5bcdd7:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  5bcddb:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  5bcde2:	89 c6                	mov    esi,eax
  5bcde4:	48 89 d7             	mov    rdi,rdx
  5bcde7:	e8 4e 7a f1 ff       	call   4d483a
  5bcdec:	89 c2                	mov    edx,eax
  5bcdee:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5bcdf2:	89 d6                	mov    esi,edx
  5bcdf4:	48 89 c7             	mov    rdi,rax
  5bcdf7:	e8 9a ef ff ff       	call   5bbd96
  5bcdfc:	48 83 c4 38          	add    rsp,0x38
  5bce00:	5b                   	pop    rbx
  5bce01:	c9                   	leave
  5bce02:	c3                   	ret
