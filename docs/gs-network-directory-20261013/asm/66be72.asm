
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066be72:
  66be72:	55                   	push   rbp
  66be73:	48 89 e5             	mov    rbp,rsp
  66be76:	53                   	push   rbx
  66be77:	48 83 ec 58          	sub    rsp,0x58
  66be7b:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  66be7f:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  66be82:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  66be86:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  66be89:	48 8b 05 38 26 82 01 	mov    rax,QWORD PTR [rip+0x1822638]        # 1e8e4c8
  66be90:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66be97:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  66be9a:	89 d6                	mov    esi,edx
  66be9c:	48 89 c7             	mov    rdi,rax
  66be9f:	e8 98 90 e6 ff       	call   4d4f3c
  66bea4:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  66bea8:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  66bead:	0f 84 b4 00 00 00    	je     66bf67
  66beb3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  66beb7:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66bebb:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66bebf:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66bec2:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  66bec5:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  66bec8:	89 c7                	mov    edi,eax
  66beca:	e8 4d eb 5c 00       	call   c3aa1c
  66becf:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66bed3:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66bed8:	0f 84 8c 00 00 00    	je     66bf6a
  66bede:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  66bee2:	48 89 c7             	mov    rdi,rax
  66bee5:	e8 e0 df e4 ff       	call   4b9eca
  66beea:	89 c2                	mov    edx,eax
  66beec:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bef0:	89 d6                	mov    esi,edx
  66bef2:	48 89 c7             	mov    rdi,rax
  66bef5:	e8 12 ea 5c 00       	call   c3a90c
  66befa:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66befe:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  66bf03:	74 68                	je     66bf6d
  66bf05:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bf09:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf0c:	48 83 c0 18          	add    rax,0x18
  66bf10:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf13:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  66bf16:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  66bf1a:	48 8d 79 0e          	lea    rdi,[rcx+0xe]
  66bf1e:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  66bf22:	8b 49 0a             	mov    ecx,DWORD PTR [rcx+0xa]
  66bf25:	89 ce                	mov    esi,ecx
  66bf27:	48 8b 5d e8          	mov    rbx,QWORD PTR [rbp-0x18]
  66bf2b:	89 d1                	mov    ecx,edx
  66bf2d:	48 89 fa             	mov    rdx,rdi
  66bf30:	48 89 df             	mov    rdi,rbx
  66bf33:	ff d0                	call   rax
  66bf35:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bf39:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf3c:	48 83 c0 28          	add    rax,0x28
  66bf40:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66bf43:	8b 7d a4             	mov    edi,DWORD PTR [rbp-0x5c]
  66bf46:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  66bf4a:	48 8d 4a 0e          	lea    rcx,[rdx+0xe]
  66bf4e:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  66bf52:	8b 52 0a             	mov    edx,DWORD PTR [rdx+0xa]
  66bf55:	48 8b 75 c8          	mov    rsi,QWORD PTR [rbp-0x38]
  66bf59:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  66bf5d:	41 89 f8             	mov    r8d,edi
  66bf60:	48 89 df             	mov    rdi,rbx
  66bf63:	ff d0                	call   rax
  66bf65:	eb 07                	jmp    66bf6e
  66bf67:	90                   	nop
  66bf68:	eb 04                	jmp    66bf6e
  66bf6a:	90                   	nop
  66bf6b:	eb 01                	jmp    66bf6e
  66bf6d:	90                   	nop
  66bf6e:	48 83 c4 58          	add    rsp,0x58
  66bf72:	5b                   	pop    rbx
  66bf73:	c9                   	leave
  66bf74:	c3                   	ret
