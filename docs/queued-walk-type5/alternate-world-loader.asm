
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006e7c58 <_ZN12KSubWorldSetD1Ev@@Base+0xf42>:
  6e7c58:	c9                   	leave
  6e7c59:	c3                   	ret
  6e7c5a:	55                   	push   rbp
  6e7c5b:	48 89 e5             	mov    rbp,rsp
  6e7c5e:	48 83 ec 20          	sub    rsp,0x20
  6e7c62:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6e7c66:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6e7c69:	c7 45 f4 ff ff ff ff 	mov    DWORD PTR [rbp-0xc],0xffffffff
  6e7c70:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7c74:	48 05 10 2d 00 00    	add    rax,0x2d10
  6e7c7a:	be 01 00 00 00       	mov    esi,0x1
  6e7c7f:	48 89 c7             	mov    rdi,rax
  6e7c82:	e8 ff 96 87 00       	call   f61386 <_ZN8KMemListD1Ev@@Base+0x744>
  6e7c87:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  6e7c8a:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6e7c8d:	8d 90 00 00 01 00    	lea    edx,[rax+0x10000]
  6e7c93:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  6e7c96:	89 d1                	mov    ecx,edx
  6e7c98:	89 c2                	mov    edx,eax
  6e7c9a:	48 8d 35 9a 9b ce 00 	lea    rsi,[rip+0xce9b9a]        # 13d183b <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xfbdb>
  6e7ca1:	bf 06 00 00 00       	mov    edi,0x6
  6e7ca6:	b8 00 00 00 00       	mov    eax,0x0
  6e7cab:	e8 ec 85 87 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6e7cb0:	83 7d f8 00          	cmp    DWORD PTR [rbp-0x8],0x0
  6e7cb4:	0f 8e 0b 01 00 00    	jle    6e7dc5 <_ZN12KSubWorldSetD1Ev@@Base+0x10af>
  6e7cba:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  6e7cc1:	eb 23                	jmp    6e7ce6 <_ZN12KSubWorldSetD1Ev@@Base+0xfd0>
  6e7cc3:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7cc7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7cca:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7ccd:	48 98                	cdqe
  6e7ccf:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7cd6:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6e7cda:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6e7cdd:	83 f8 ff             	cmp    eax,0xffffffff
  6e7ce0:	74 19                	je     6e7cfb <_ZN12KSubWorldSetD1Ev@@Base+0xfe5>
  6e7ce2:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  6e7ce6:	48 8b 05 63 35 7a 01 	mov    rax,QWORD PTR [rip+0x17a3563]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7ced:	8b 00                	mov    eax,DWORD PTR [rax]
  6e7cef:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6e7cf2:	0f 9f c0             	setg   al
  6e7cf5:	84 c0                	test   al,al
  6e7cf7:	75 ca                	jne    6e7cc3 <_ZN12KSubWorldSetD1Ev@@Base+0xfad>
  6e7cf9:	eb 01                	jmp    6e7cfc <_ZN12KSubWorldSetD1Ev@@Base+0xfe6>
  6e7cfb:	90                   	nop
  6e7cfc:	48 8b 05 4d 35 7a 01 	mov    rax,QWORD PTR [rip+0x17a354d]        # 1e8b250 <g_GlobalValue@@Base-0xfce350>
  6e7d03:	8b 00                	mov    eax,DWORD PTR [rax]
  6e7d05:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  6e7d08:	0f 8e 9f 00 00 00    	jle    6e7dad <_ZN12KSubWorldSetD1Ev@@Base+0x1097>
  6e7d0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d12:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7d15:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d18:	48 98                	cdqe
  6e7d1a:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7d21:	48 01 c2             	add    rdx,rax
  6e7d24:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d27:	89 42 08             	mov    DWORD PTR [rdx+0x8],eax
  6e7d2a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d2e:	48 83 c0 10          	add    rax,0x10
  6e7d32:	48 89 c7             	mov    rdi,rax
  6e7d35:	e8 32 6d 00 00       	call   6eea6c <_ZN12KSubWorldSetD1Ev@@Base+0x7d56>
  6e7d3a:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6e7d3e:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  6e7d41:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  6e7d44:	48 63 d2             	movsxd rdx,edx
  6e7d47:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  6e7d4e:	48 01 d1             	add    rcx,rdx
  6e7d51:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  6e7d54:	48 89 c6             	mov    rsi,rax
  6e7d57:	48 89 cf             	mov    rdi,rcx
  6e7d5a:	e8 3d 30 ff ff       	call   6dad9c <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10a92>
  6e7d5f:	85 c0                	test   eax,eax
  6e7d61:	0f 95 c0             	setne  al
  6e7d64:	84 c0                	test   al,al
  6e7d66:	74 2b                	je     6e7d93 <_ZN12KSubWorldSetD1Ev@@Base+0x107d>
  6e7d68:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d6c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  6e7d6f:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d72:	48 98                	cdqe
  6e7d74:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  6e7d7b:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6e7d7f:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  6e7d82:	81 c2 00 00 01 00    	add    edx,0x10000
  6e7d88:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  6e7d8b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  6e7d8e:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  6e7d91:	eb 32                	jmp    6e7dc5 <_ZN12KSubWorldSetD1Ev@@Base+0x10af>
  6e7d93:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7d97:	48 8d 90 10 2d 00 00 	lea    rdx,[rax+0x2d10]
  6e7d9e:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6e7da1:	89 c6                	mov    esi,eax
  6e7da3:	48 89 d7             	mov    rdi,rdx
  6e7da6:	e8 e3 92 87 00       	call   f6108e <_ZN8KMemListD1Ev@@Base+0x44c>
  6e7dab:	eb 18                	jmp    6e7dc5 <_ZN12KSubWorldSetD1Ev@@Base+0x10af>
  6e7dad:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6e7db1:	48 8d 90 10 2d 00 00 	lea    rdx,[rax+0x2d10]
  6e7db8:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  6e7dbb:	89 c6                	mov    esi,eax
  6e7dbd:	48 89 d7             	mov    rdi,rdx
  6e7dc0:	e8 c9 92 87 00       	call   f6108e <_ZN8KMemListD1Ev@@Base+0x44c>
  6e7dc5:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  6e7dc8:	c9                   	leave
  6e7dc9:	c3                   	ret
  6e7dca:	55                   	push   rbp
  6e7dcb:	48 89 e5             	mov    rbp,rsp
  6e7dce:	48 83 ec 20          	sub    rsp,0x20
  6e7dd2:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6e7dd6:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  6e7dd9:	89 55 e0             	mov    DWORD PTR [rbp-0x20],edx
  6e7ddc:	c7 45 fc 01 00 00 00 	mov    DWORD PTR [rbp-0x4],0x1
  6e7de3:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  6e7de7:	0f 88 02 01 00 00    	js     6e7eef <_ZN12KSubWorldSetD1Ev@@Base+0x11d9>
  6e7ded:	48                   	rex.W
  6e7dee:	8b                   	.byte 0x8b
  6e7def:	05                   	.byte 0x5
