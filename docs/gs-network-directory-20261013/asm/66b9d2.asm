
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066b9d2:
  66b9d2:	55                   	push   rbp
  66b9d3:	48 89 e5             	mov    rbp,rsp
  66b9d6:	41 54                	push   r12
  66b9d8:	53                   	push   rbx
  66b9d9:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  66b9e0:	48 89 bd 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rdi
  66b9e7:	89 b5 64 ff ff ff    	mov    DWORD PTR [rbp-0x9c],esi
  66b9ed:	48 89 95 58 ff ff ff 	mov    QWORD PTR [rbp-0xa8],rdx
  66b9f4:	89 8d 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],ecx
  66b9fa:	48 8b 05 c7 2a 82 01 	mov    rax,QWORD PTR [rip+0x1822ac7]        # 1e8e4c8
  66ba01:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66ba08:	8b 95 64 ff ff ff    	mov    edx,DWORD PTR [rbp-0x9c]
  66ba0e:	89 d6                	mov    esi,edx
  66ba10:	48 89 c7             	mov    rdi,rax
  66ba13:	e8 24 95 e6 ff       	call   4d4f3c
  66ba18:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  66ba1c:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66ba23:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  66ba27:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  66ba2c:	0f 84 52 03 00 00    	je     66bd84
  66ba32:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  66ba37:	0f 84 4a 03 00 00    	je     66bd87
  66ba3d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66ba41:	0f b6 40 05          	movzx  eax,BYTE PTR [rax+0x5]
  66ba45:	0f b6 c0             	movzx  eax,al
  66ba48:	83 f8 09             	cmp    eax,0x9
  66ba4b:	0f 87 37 03 00 00    	ja     66bd88
  66ba51:	89 c0                	mov    eax,eax
  66ba53:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  66ba5a:	00 
  66ba5b:	48 8d 05 fe fa d3 00 	lea    rax,[rip+0xd3fafe]        # 13ab560
  66ba62:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  66ba65:	48 63 d0             	movsxd rdx,eax
  66ba68:	48 8d 05 f1 fa d3 00 	lea    rax,[rip+0xd3faf1]        # 13ab560
  66ba6f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  66ba73:	ff e0                	jmp    rax
  66ba75:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66ba7c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  66ba80:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  66ba84:	48 83 c0 06          	add    rax,0x6
  66ba88:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  66ba8c:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  66ba90:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  66ba94:	48 89 c6             	mov    rsi,rax
  66ba97:	48 8b 05 2a 2a 82 01 	mov    rax,QWORD PTR [rip+0x1822a2a]        # 1e8e4c8
  66ba9e:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  66baa5:	e8 58 4d 5c 00       	call   c30802
  66baaa:	e9 d9 02 00 00       	jmp    66bd88
  66baaf:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66bab6:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  66baba:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66babe:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  66bac2:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  66bac9:	48 89 c7             	mov    rdi,rax
  66bacc:	e8 97 03 de ff       	call   44be68
  66bad1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  66bad5:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66bad9:	48 8d 95 7f ff ff ff 	lea    rdx,[rbp-0x81]
  66bae0:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  66bae7:	48 89 ce             	mov    rsi,rcx
  66baea:	48 89 c7             	mov    rdi,rax
  66baed:	e8 d6 06 de ff       	call   44c1c8
  66baf2:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  66baf9:	48 89 da             	mov    rdx,rbx
  66bafc:	48 89 c6             	mov    rsi,rax
  66baff:	48 8b 05 c2 29 82 01 	mov    rax,QWORD PTR [rip+0x18229c2]        # 1e8e4c8
  66bb06:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  66bb0d:	e8 c4 58 5c 00       	call   c313d6
  66bb12:	eb 1c                	jmp    66bb30
  66bb14:	89 d3                	mov    ebx,edx
  66bb16:	49 89 c4             	mov    r12,rax
  66bb19:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  66bb20:	48 89 c7             	mov    rdi,rax
  66bb23:	e8 80 06 de ff       	call   44c1a8
  66bb28:	4c 89 e0             	mov    rax,r12
  66bb2b:	48 63 d3             	movsxd rdx,ebx
  66bb2e:	eb 11                	jmp    66bb41
  66bb30:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  66bb37:	48 89 c7             	mov    rdi,rax
  66bb3a:	e8 69 06 de ff       	call   44c1a8
  66bb3f:	eb 22                	jmp    66bb63
  66bb41:	89 d3                	mov    ebx,edx
  66bb43:	49 89 c4             	mov    r12,rax
  66bb46:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  66bb4d:	48 89 c7             	mov    rdi,rax
  66bb50:	e8 83 07 de ff       	call   44c2d8
  66bb55:	4c 89 e0             	mov    rax,r12
  66bb58:	48 63 d3             	movsxd rdx,ebx
  66bb5b:	48 89 c7             	mov    rdi,rax
  66bb5e:	e8 c5 fc dd ff       	call   44b828
  66bb63:	48 8d 85 7f ff ff ff 	lea    rax,[rbp-0x81]
  66bb6a:	48 89 c7             	mov    rdi,rax
  66bb6d:	e8 66 07 de ff       	call   44c2d8
  66bb72:	e9 11 02 00 00       	jmp    66bd88
  66bb77:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66bb7e:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66bb82:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66bb86:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  66bb8a:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  66bb8e:	48 89 c7             	mov    rdi,rax
  66bb91:	e8 d2 02 de ff       	call   44be68
  66bb96:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66bb9a:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66bb9e:	48 8d 55 8f          	lea    rdx,[rbp-0x71]
  66bba2:	48 8d 45 80          	lea    rax,[rbp-0x80]
  66bba6:	48 89 ce             	mov    rsi,rcx
  66bba9:	48 89 c7             	mov    rdi,rax
  66bbac:	e8 17 06 de ff       	call   44c1c8
  66bbb1:	48 8d 45 80          	lea    rax,[rbp-0x80]
  66bbb5:	48 89 da             	mov    rdx,rbx
  66bbb8:	48 89 c6             	mov    rsi,rax
  66bbbb:	48 8b 05 06 29 82 01 	mov    rax,QWORD PTR [rip+0x1822906]        # 1e8e4c8
  66bbc2:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  66bbc9:	e8 98 56 5c 00       	call   c31266
  66bbce:	eb 19                	jmp    66bbe9
  66bbd0:	89 d3                	mov    ebx,edx
  66bbd2:	49 89 c4             	mov    r12,rax
  66bbd5:	48 8d 45 80          	lea    rax,[rbp-0x80]
  66bbd9:	48 89 c7             	mov    rdi,rax
  66bbdc:	e8 c7 05 de ff       	call   44c1a8
  66bbe1:	4c 89 e0             	mov    rax,r12
  66bbe4:	48 63 d3             	movsxd rdx,ebx
  66bbe7:	eb 0e                	jmp    66bbf7
  66bbe9:	48 8d 45 80          	lea    rax,[rbp-0x80]
  66bbed:	48 89 c7             	mov    rdi,rax
  66bbf0:	e8 b3 05 de ff       	call   44c1a8
  66bbf5:	eb 1f                	jmp    66bc16
  66bbf7:	89 d3                	mov    ebx,edx
  66bbf9:	49 89 c4             	mov    r12,rax
  66bbfc:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  66bc00:	48 89 c7             	mov    rdi,rax
  66bc03:	e8 d0 06 de ff       	call   44c2d8
  66bc08:	4c 89 e0             	mov    rax,r12
  66bc0b:	48 63 d3             	movsxd rdx,ebx
  66bc0e:	48 89 c7             	mov    rdi,rax
  66bc11:	e8 12 fc dd ff       	call   44b828
  66bc16:	48 8d 45 8f          	lea    rax,[rbp-0x71]
  66bc1a:	48 89 c7             	mov    rdi,rax
  66bc1d:	e8 b6 06 de ff       	call   44c2d8
  66bc22:	e9 61 01 00 00       	jmp    66bd88
  66bc27:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66bc2e:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66bc32:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bc36:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  66bc3a:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  66bc3e:	48 89 c7             	mov    rdi,rax
  66bc41:	e8 22 02 de ff       	call   44be68
  66bc46:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  66bc4a:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66bc4e:	48 8d 55 9f          	lea    rdx,[rbp-0x61]
  66bc52:	48 8d 45 90          	lea    rax,[rbp-0x70]
  66bc56:	48 89 ce             	mov    rsi,rcx
  66bc59:	48 89 c7             	mov    rdi,rax
  66bc5c:	e8 67 05 de ff       	call   44c1c8
  66bc61:	48 8d 45 90          	lea    rax,[rbp-0x70]
  66bc65:	48 89 da             	mov    rdx,rbx
  66bc68:	48 89 c6             	mov    rsi,rax
  66bc6b:	48 8b 05 56 28 82 01 	mov    rax,QWORD PTR [rip+0x1822856]        # 1e8e4c8
  66bc72:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  66bc79:	e8 3e 5a 5c 00       	call   c316bc
  66bc7e:	eb 19                	jmp    66bc99
  66bc80:	89 d3                	mov    ebx,edx
  66bc82:	49 89 c4             	mov    r12,rax
  66bc85:	48 8d 45 90          	lea    rax,[rbp-0x70]
  66bc89:	48 89 c7             	mov    rdi,rax
  66bc8c:	e8 17 05 de ff       	call   44c1a8
  66bc91:	4c 89 e0             	mov    rax,r12
  66bc94:	48 63 d3             	movsxd rdx,ebx
  66bc97:	eb 0e                	jmp    66bca7
  66bc99:	48 8d 45 90          	lea    rax,[rbp-0x70]
  66bc9d:	48 89 c7             	mov    rdi,rax
  66bca0:	e8 03 05 de ff       	call   44c1a8
  66bca5:	eb 1f                	jmp    66bcc6
  66bca7:	89 d3                	mov    ebx,edx
  66bca9:	49 89 c4             	mov    r12,rax
  66bcac:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  66bcb0:	48 89 c7             	mov    rdi,rax
  66bcb3:	e8 20 06 de ff       	call   44c2d8
  66bcb8:	4c 89 e0             	mov    rax,r12
  66bcbb:	48 63 d3             	movsxd rdx,ebx
  66bcbe:	48 89 c7             	mov    rdi,rax
  66bcc1:	e8 62 fb dd ff       	call   44b828
  66bcc6:	48 8d 45 9f          	lea    rax,[rbp-0x61]
  66bcca:	48 89 c7             	mov    rdi,rax
  66bccd:	e8 06 06 de ff       	call   44c2d8
  66bcd2:	e9 b1 00 00 00       	jmp    66bd88
  66bcd7:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  66bcde:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66bce2:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bce6:	48 8b 58 26          	mov    rbx,QWORD PTR [rax+0x26]
  66bcea:	48 8d 45 af          	lea    rax,[rbp-0x51]
  66bcee:	48 89 c7             	mov    rdi,rax
  66bcf1:	e8 72 01 de ff       	call   44be68
  66bcf6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66bcfa:	48 8d 48 06          	lea    rcx,[rax+0x6]
  66bcfe:	48 8d 55 af          	lea    rdx,[rbp-0x51]
  66bd02:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  66bd06:	48 89 ce             	mov    rsi,rcx
  66bd09:	48 89 c7             	mov    rdi,rax
  66bd0c:	e8 b7 04 de ff       	call   44c1c8
  66bd11:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  66bd15:	48 89 da             	mov    rdx,rbx
  66bd18:	48 89 c6             	mov    rsi,rax
  66bd1b:	48 8b 05 a6 27 82 01 	mov    rax,QWORD PTR [rip+0x18227a6]        # 1e8e4c8
  66bd22:	48 8d b8 28 0a 13 00 	lea    rdi,[rax+0x130a28]
  66bd29:	e8 34 5e 5c 00       	call   c31b62
  66bd2e:	eb 19                	jmp    66bd49
  66bd30:	89 d3                	mov    ebx,edx
  66bd32:	49 89 c4             	mov    r12,rax
  66bd35:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  66bd39:	48 89 c7             	mov    rdi,rax
  66bd3c:	e8 67 04 de ff       	call   44c1a8
  66bd41:	4c 89 e0             	mov    rax,r12
  66bd44:	48 63 d3             	movsxd rdx,ebx
  66bd47:	eb 0e                	jmp    66bd57
  66bd49:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  66bd4d:	48 89 c7             	mov    rdi,rax
  66bd50:	e8 53 04 de ff       	call   44c1a8
  66bd55:	eb 1f                	jmp    66bd76
  66bd57:	89 d3                	mov    ebx,edx
  66bd59:	49 89 c4             	mov    r12,rax
  66bd5c:	48 8d 45 af          	lea    rax,[rbp-0x51]
  66bd60:	48 89 c7             	mov    rdi,rax
  66bd63:	e8 70 05 de ff       	call   44c2d8
  66bd68:	4c 89 e0             	mov    rax,r12
  66bd6b:	48 63 d3             	movsxd rdx,ebx
  66bd6e:	48 89 c7             	mov    rdi,rax
  66bd71:	e8 b2 fa dd ff       	call   44b828
  66bd76:	48 8d 45 af          	lea    rax,[rbp-0x51]
  66bd7a:	48 89 c7             	mov    rdi,rax
  66bd7d:	e8 56 05 de ff       	call   44c2d8
  66bd82:	eb 04                	jmp    66bd88
  66bd84:	90                   	nop
  66bd85:	eb 01                	jmp    66bd88
  66bd87:	90                   	nop
  66bd88:	48 81 c4 a0 00 00 00 	add    rsp,0xa0
  66bd8f:	5b                   	pop    rbx
  66bd90:	41 5c                	pop    r12
  66bd92:	c9                   	leave
  66bd93:	c3                   	ret
