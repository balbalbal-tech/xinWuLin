
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066aaa6:
  66aaa6:	55                   	push   rbp
  66aaa7:	48 89 e5             	mov    rbp,rsp
  66aaaa:	53                   	push   rbx
  66aaab:	48 83 ec 58          	sub    rsp,0x58
  66aaaf:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  66aab3:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  66aab6:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  66aaba:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  66aabd:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  66aac1:	0f 8e 67 02 00 00    	jle    66ad2e
  66aac7:	81 7d b4 07 07 00 00 	cmp    DWORD PTR [rbp-0x4c],0x707
  66aace:	0f 8f 5d 02 00 00    	jg     66ad31
  66aad4:	48 8b 05 ed 39 82 01 	mov    rax,QWORD PTR [rip+0x18239ed]        # 1e8e4c8
  66aadb:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66aae2:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  66aae5:	89 d6                	mov    esi,edx
  66aae7:	48 89 c7             	mov    rdi,rax
  66aaea:	e8 4d a4 e6 ff       	call   4d4f3c
  66aaef:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  66aaf3:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  66aaf8:	0f 84 36 02 00 00    	je     66ad34
  66aafe:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  66ab05:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  66ab09:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66ab0d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ab11:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66ab15:	0f b6 c0             	movzx  eax,al
  66ab18:	83 f8 0e             	cmp    eax,0xe
  66ab1b:	0f 87 ca 01 00 00    	ja     66aceb
  66ab21:	89 c0                	mov    eax,eax
  66ab23:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  66ab2a:	00 
  66ab2b:	48 8d 05 b6 08 d4 00 	lea    rax,[rip+0xd408b6]        # 13ab3e8
  66ab32:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  66ab35:	48 63 d0             	movsxd rdx,eax
  66ab38:	48 8d 05 a9 08 d4 00 	lea    rax,[rip+0xd408a9]        # 13ab3e8
  66ab3f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  66ab43:	ff e0                	jmp    rax
  66ab45:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ab49:	48 8d 50 02          	lea    rdx,[rax+0x2]
  66ab4d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ab51:	48 8d 88 f8 74 08 00 	lea    rcx,[rax+0x874f8]
  66ab58:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ab5c:	48 89 c6             	mov    rsi,rax
  66ab5f:	48 89 cf             	mov    rdi,rcx
  66ab62:	e8 7d a8 3b 00       	call   a253e4
  66ab67:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66ab6a:	e9 7c 01 00 00       	jmp    66aceb
  66ab6f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ab73:	48 8d 48 42          	lea    rcx,[rax+0x42]
  66ab77:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ab7b:	48 8d 50 02          	lea    rdx,[rax+0x2]
  66ab7f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ab83:	48 8d 98 f8 74 08 00 	lea    rbx,[rax+0x874f8]
  66ab8a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ab8e:	48 89 c6             	mov    rsi,rax
  66ab91:	48 89 df             	mov    rdi,rbx
  66ab94:	e8 f7 a8 3b 00       	call   a25490
  66ab99:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66ab9c:	e9 4a 01 00 00       	jmp    66aceb
  66aba1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66aba5:	48 8d 90 f8 74 08 00 	lea    rdx,[rax+0x874f8]
  66abac:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66abb0:	48 89 c6             	mov    rsi,rax
  66abb3:	48 89 d7             	mov    rdi,rdx
  66abb6:	e8 7f a9 3b 00       	call   a2553a
  66abbb:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66abbe:	e9 28 01 00 00       	jmp    66aceb
  66abc3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66abc7:	48 8d 90 f8 74 08 00 	lea    rdx,[rax+0x874f8]
  66abce:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66abd2:	48 89 c6             	mov    rsi,rax
  66abd5:	48 89 d7             	mov    rdi,rdx
  66abd8:	e8 ab a9 3b 00       	call   a25588
  66abdd:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66abe0:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66abe4:	48 89 c7             	mov    rdi,rax
  66abe7:	e8 66 88 e7 ff       	call   4e3452
  66abec:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66abf0:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66abf5:	0f 84 ef 00 00 00    	je     66acea
  66abfb:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66abff:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  66ac06:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac0a:	48 05 80 03 00 00    	add    rax,0x380
  66ac10:	49 89 d0             	mov    r8,rdx
  66ac13:	48 89 c1             	mov    rcx,rax
  66ac16:	48 8d 15 83 07 d4 00 	lea    rdx,[rip+0xd40783]        # 13ab3a0
  66ac1d:	be 01 00 00 00       	mov    esi,0x1
  66ac22:	48 8b 05 df 2e 82 01 	mov    rax,QWORD PTR [rip+0x1822edf]        # 1e8db08
  66ac29:	48 89 c7             	mov    rdi,rax
  66ac2c:	b8 00 00 00 00       	mov    eax,0x0
  66ac31:	e8 20 4b 8f 00       	call   f5f756
  66ac36:	e9 b0 00 00 00       	jmp    66aceb
  66ac3b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ac3f:	48 8d 50 02          	lea    rdx,[rax+0x2]
  66ac43:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac47:	48 8d 88 f8 74 08 00 	lea    rcx,[rax+0x874f8]
  66ac4e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac52:	48 89 c6             	mov    rsi,rax
  66ac55:	48 89 cf             	mov    rdi,rcx
  66ac58:	e8 67 ac 3b 00       	call   a258c4
  66ac5d:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66ac60:	e9 86 00 00 00       	jmp    66aceb
  66ac65:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66ac69:	48 8d 50 02          	lea    rdx,[rax+0x2]
  66ac6d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac71:	48 8d 88 f8 74 08 00 	lea    rcx,[rax+0x874f8]
  66ac78:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac7c:	48 89 c6             	mov    rsi,rax
  66ac7f:	48 89 cf             	mov    rdi,rcx
  66ac82:	e8 13 ae 3b 00       	call   a25a9a
  66ac87:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  66ac8a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ac8e:	48 05 f8 74 08 00    	add    rax,0x874f8
  66ac94:	48 89 c7             	mov    rdi,rax
  66ac97:	e8 0e ad 3b 00       	call   a259aa
  66ac9c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  66ac9f:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  66aca2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66aca6:	be 00 00 00 04       	mov    esi,0x4000000
  66acab:	48 89 c7             	mov    rdi,rax
  66acae:	e8 f5 21 e7 ff       	call   4dcea8
  66acb3:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  66acb6:	c1 e0 10             	shl    eax,0x10
  66acb9:	83 c8 07             	or     eax,0x7
  66acbc:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  66acbf:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66acc3:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66acc9:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  66accc:	89 d1                	mov    ecx,edx
  66acce:	ba 2b 00 00 00       	mov    edx,0x2b
  66acd3:	89 c6                	mov    esi,eax
  66acd5:	48 8b 05 0c 1d 82 01 	mov    rax,QWORD PTR [rip+0x1821d0c]        # 1e8c9e8
  66acdc:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66ace3:	e8 92 4a fe ff       	call   64f77a
  66ace8:	eb 01                	jmp    66aceb
  66acea:	90                   	nop
  66aceb:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  66acee:	89 c2                	mov    edx,eax
  66acf0:	c1 e2 10             	shl    edx,0x10
  66acf3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66acf7:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66acfb:	0f b6 c0             	movzx  eax,al
  66acfe:	09 d0                	or     eax,edx
  66ad00:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66ad03:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ad07:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  66ad0d:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  66ad10:	89 d1                	mov    ecx,edx
  66ad12:	ba 2b 00 00 00       	mov    edx,0x2b
  66ad17:	89 c6                	mov    esi,eax
  66ad19:	48 8b 05 c8 1c 82 01 	mov    rax,QWORD PTR [rip+0x1821cc8]        # 1e8c9e8
  66ad20:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66ad27:	e8 4e 4a fe ff       	call   64f77a
  66ad2c:	eb 07                	jmp    66ad35
  66ad2e:	90                   	nop
  66ad2f:	eb 04                	jmp    66ad35
  66ad31:	90                   	nop
  66ad32:	eb 01                	jmp    66ad35
  66ad34:	90                   	nop
  66ad35:	48 83 c4 58          	add    rsp,0x58
  66ad39:	5b                   	pop    rbx
  66ad3a:	c9                   	leave
  66ad3b:	c3                   	ret
