
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000066ad3c:
  66ad3c:	55                   	push   rbp
  66ad3d:	48 89 e5             	mov    rbp,rsp
  66ad40:	53                   	push   rbx
  66ad41:	48 83 ec 58          	sub    rsp,0x58
  66ad45:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  66ad49:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  66ad4c:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  66ad50:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  66ad53:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  66ad5a:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  66ad5e:	0f 8e 47 03 00 00    	jle    66b0ab
  66ad64:	81 7d c4 07 07 00 00 	cmp    DWORD PTR [rbp-0x3c],0x707
  66ad6b:	0f 8f 3d 03 00 00    	jg     66b0ae
  66ad71:	48 8b 05 50 37 82 01 	mov    rax,QWORD PTR [rip+0x1823750]        # 1e8e4c8
  66ad78:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66ad7f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  66ad82:	89 d6                	mov    esi,edx
  66ad84:	48 89 c7             	mov    rdi,rax
  66ad87:	e8 b0 a1 e6 ff       	call   4d4f3c
  66ad8c:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  66ad90:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66ad95:	0f 84 16 03 00 00    	je     66b0b1
  66ad9b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66ad9f:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  66ada5:	48 8b 05 1c 37 82 01 	mov    rax,QWORD PTR [rip+0x182371c]        # 1e8e4c8
  66adac:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  66adb3:	89 d6                	mov    esi,edx
  66adb5:	48 89 c7             	mov    rdi,rax
  66adb8:	e8 71 06 e5 ff       	call   4bb42e
  66adbd:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  66adc1:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  66adc6:	0f 84 e8 02 00 00    	je     66b0b4
  66adcc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  66add0:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  66add4:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66add8:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  66addc:	0f b6 c0             	movzx  eax,al
  66addf:	83 f8 0a             	cmp    eax,0xa
  66ade2:	0f 87 cd 02 00 00    	ja     66b0b5
  66ade8:	89 c0                	mov    eax,eax
  66adea:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  66adf1:	00 
  66adf2:	48 8d 05 77 06 d4 00 	lea    rax,[rip+0xd40677]        # 13ab470
  66adf9:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  66adfc:	48 63 d0             	movsxd rdx,eax
  66adff:	48 8d 05 6a 06 d4 00 	lea    rax,[rip+0xd4066a]        # 13ab470
  66ae06:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  66ae0a:	ff e0                	jmp    rax
  66ae0c:	48 8d 3d 15 06 d4 00 	lea    rdi,[rip+0xd40615]        # 13ab428
  66ae13:	e8 f3 b9 8e 00       	call   f5680b
  66ae18:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66ae1b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66ae1f:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66ae22:	c7 04 24 05 00 00 00 	mov    DWORD PTR [rsp],0x5
  66ae29:	4c 8d 0d b3 fa d3 00 	lea    r9,[rip+0xd3fab3]        # 13aa8e3
  66ae30:	41 b8 01 00 00 00    	mov    r8d,0x1
  66ae36:	48 8d 0d 1e 06 d4 00 	lea    rcx,[rip+0xd4061e]        # 13ab45b
  66ae3d:	48 89 c6             	mov    rsi,rax
  66ae40:	48 8b 05 a1 1b 82 01 	mov    rax,QWORD PTR [rip+0x1821ba1]        # 1e8c9e8
  66ae47:	48 89 c7             	mov    rdi,rax
  66ae4a:	b8 00 00 00 00       	mov    eax,0x0
  66ae4f:	e8 e6 73 e4 ff       	call   4b223a
  66ae54:	e9 5c 02 00 00       	jmp    66b0b5
  66ae59:	48 8d 3d c8 05 d4 00 	lea    rdi,[rip+0xd405c8]        # 13ab428
  66ae60:	e8 a6 b9 8e 00       	call   f5680b
  66ae65:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66ae68:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66ae6c:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66ae6f:	c7 04 24 04 00 00 00 	mov    DWORD PTR [rsp],0x4
  66ae76:	4c 8d 0d 66 fa d3 00 	lea    r9,[rip+0xd3fa66]        # 13aa8e3
  66ae7d:	41 b8 00 00 00 00    	mov    r8d,0x0
  66ae83:	48 8d 0d d1 05 d4 00 	lea    rcx,[rip+0xd405d1]        # 13ab45b
  66ae8a:	48 89 c6             	mov    rsi,rax
  66ae8d:	48 8b 05 54 1b 82 01 	mov    rax,QWORD PTR [rip+0x1821b54]        # 1e8c9e8
  66ae94:	48 89 c7             	mov    rdi,rax
  66ae97:	b8 00 00 00 00       	mov    eax,0x0
  66ae9c:	e8 99 73 e4 ff       	call   4b223a
  66aea1:	e9 0f 02 00 00       	jmp    66b0b5
  66aea6:	48 8d 3d 7b 05 d4 00 	lea    rdi,[rip+0xd4057b]        # 13ab428
  66aead:	e8 59 b9 8e 00       	call   f5680b
  66aeb2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66aeb5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66aeb9:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66aebc:	c7 04 24 02 00 00 00 	mov    DWORD PTR [rsp],0x2
  66aec3:	4c 8d 0d 19 fa d3 00 	lea    r9,[rip+0xd3fa19]        # 13aa8e3
  66aeca:	41 b8 01 00 00 00    	mov    r8d,0x1
  66aed0:	48 8d 0d 84 05 d4 00 	lea    rcx,[rip+0xd40584]        # 13ab45b
  66aed7:	48 89 c6             	mov    rsi,rax
  66aeda:	48 8b 05 07 1b 82 01 	mov    rax,QWORD PTR [rip+0x1821b07]        # 1e8c9e8
  66aee1:	48 89 c7             	mov    rdi,rax
  66aee4:	b8 00 00 00 00       	mov    eax,0x0
  66aee9:	e8 4c 73 e4 ff       	call   4b223a
  66aeee:	e9 c2 01 00 00       	jmp    66b0b5
  66aef3:	48 8d 3d 2e 05 d4 00 	lea    rdi,[rip+0xd4052e]        # 13ab428
  66aefa:	e8 0c b9 8e 00       	call   f5680b
  66aeff:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66af02:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66af06:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66af09:	c7 04 24 03 00 00 00 	mov    DWORD PTR [rsp],0x3
  66af10:	4c 8d 0d cc f9 d3 00 	lea    r9,[rip+0xd3f9cc]        # 13aa8e3
  66af17:	41 b8 01 00 00 00    	mov    r8d,0x1
  66af1d:	48 8d 0d 37 05 d4 00 	lea    rcx,[rip+0xd40537]        # 13ab45b
  66af24:	48 89 c6             	mov    rsi,rax
  66af27:	48 8b 05 ba 1a 82 01 	mov    rax,QWORD PTR [rip+0x1821aba]        # 1e8c9e8
  66af2e:	48 89 c7             	mov    rdi,rax
  66af31:	b8 00 00 00 00       	mov    eax,0x0
  66af36:	e8 ff 72 e4 ff       	call   4b223a
  66af3b:	e9 75 01 00 00       	jmp    66b0b5
  66af40:	48 8d 3d e1 04 d4 00 	lea    rdi,[rip+0xd404e1]        # 13ab428
  66af47:	e8 bf b8 8e 00       	call   f5680b
  66af4c:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66af4f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66af53:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66af56:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  66af5d:	4c 8d 0d 7f f9 d3 00 	lea    r9,[rip+0xd3f97f]        # 13aa8e3
  66af64:	41 b8 00 00 00 00    	mov    r8d,0x0
  66af6a:	48 8d 0d ea 04 d4 00 	lea    rcx,[rip+0xd404ea]        # 13ab45b
  66af71:	48 89 c6             	mov    rsi,rax
  66af74:	48 8b 05 6d 1a 82 01 	mov    rax,QWORD PTR [rip+0x1821a6d]        # 1e8c9e8
  66af7b:	48 89 c7             	mov    rdi,rax
  66af7e:	b8 00 00 00 00       	mov    eax,0x0
  66af83:	e8 b2 72 e4 ff       	call   4b223a
  66af88:	e9 28 01 00 00       	jmp    66b0b5
  66af8d:	48 8d 3d 94 04 d4 00 	lea    rdi,[rip+0xd40494]        # 13ab428
  66af94:	e8 72 b8 8e 00       	call   f5680b
  66af99:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66af9c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66afa0:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66afa3:	c7 04 24 06 00 00 00 	mov    DWORD PTR [rsp],0x6
  66afaa:	4c 8d 0d 32 f9 d3 00 	lea    r9,[rip+0xd3f932]        # 13aa8e3
  66afb1:	41 b8 00 00 00 00    	mov    r8d,0x0
  66afb7:	48 8d 0d 9d 04 d4 00 	lea    rcx,[rip+0xd4049d]        # 13ab45b
  66afbe:	48 89 c6             	mov    rsi,rax
  66afc1:	48 8b 05 20 1a 82 01 	mov    rax,QWORD PTR [rip+0x1821a20]        # 1e8c9e8
  66afc8:	48 89 c7             	mov    rdi,rax
  66afcb:	b8 00 00 00 00       	mov    eax,0x0
  66afd0:	e8 65 72 e4 ff       	call   4b223a
  66afd5:	e9 db 00 00 00       	jmp    66b0b5
  66afda:	48 8d 3d 47 04 d4 00 	lea    rdi,[rip+0xd40447]        # 13ab428
  66afe1:	e8 25 b8 8e 00       	call   f5680b
  66afe6:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66afe9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66afed:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66aff0:	c7 04 24 07 00 00 00 	mov    DWORD PTR [rsp],0x7
  66aff7:	4c 8d 0d e5 f8 d3 00 	lea    r9,[rip+0xd3f8e5]        # 13aa8e3
  66affe:	41 b8 00 00 00 00    	mov    r8d,0x0
  66b004:	48 8d 0d 50 04 d4 00 	lea    rcx,[rip+0xd40450]        # 13ab45b
  66b00b:	48 89 c6             	mov    rsi,rax
  66b00e:	48 8b 05 d3 19 82 01 	mov    rax,QWORD PTR [rip+0x18219d3]        # 1e8c9e8
  66b015:	48 89 c7             	mov    rdi,rax
  66b018:	b8 00 00 00 00       	mov    eax,0x0
  66b01d:	e8 18 72 e4 ff       	call   4b223a
  66b022:	e9 8e 00 00 00       	jmp    66b0b5
  66b027:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  66b02b:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66b02e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  66b032:	48 8d 9a f8 68 00 00 	lea    rbx,[rdx+0x68f8]
  66b039:	41 b8 00 00 00 00    	mov    r8d,0x0
  66b03f:	b9 01 00 00 00       	mov    ecx,0x1
  66b044:	89 c2                	mov    edx,eax
  66b046:	be a5 02 00 00       	mov    esi,0x2a5
  66b04b:	48 89 df             	mov    rdi,rbx
  66b04e:	e8 bf b1 17 00       	call   7e6212
  66b053:	eb 60                	jmp    66b0b5
  66b055:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66b059:	48 89 c6             	mov    rsi,rax
  66b05c:	48 8b 05 8d 0c 82 01 	mov    rax,QWORD PTR [rip+0x1820c8d]        # 1e8bcf0
  66b063:	48 89 c7             	mov    rdi,rax
  66b066:	e8 c1 f2 47 00       	call   aea32c
  66b06b:	eb 48                	jmp    66b0b5
  66b06d:	48 8d 3d b4 03 d4 00 	lea    rdi,[rip+0xd403b4]        # 13ab428
  66b074:	e8 92 b7 8e 00       	call   f5680b
  66b079:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66b07c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66b080:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  66b083:	41 b9 00 00 00 00    	mov    r9d,0x0
  66b089:	4c 8d 05 a4 02 d4 00 	lea    r8,[rip+0xd402a4]        # 13ab334
  66b090:	48 8d 0d cd 03 d4 00 	lea    rcx,[rip+0xd403cd]        # 13ab464
  66b097:	48 89 c6             	mov    rsi,rax
  66b09a:	48 8b 05 47 19 82 01 	mov    rax,QWORD PTR [rip+0x1821947]        # 1e8c9e8
  66b0a1:	48 89 c7             	mov    rdi,rax
  66b0a4:	e8 63 66 e4 ff       	call   4b170c
  66b0a9:	eb 0a                	jmp    66b0b5
  66b0ab:	90                   	nop
  66b0ac:	eb 07                	jmp    66b0b5
  66b0ae:	90                   	nop
  66b0af:	eb 04                	jmp    66b0b5
  66b0b1:	90                   	nop
  66b0b2:	eb 01                	jmp    66b0b5
  66b0b4:	90                   	nop
  66b0b5:	48 83 c4 58          	add    rsp,0x58
  66b0b9:	5b                   	pop    rbx
  66b0ba:	c9                   	leave
  66b0bb:	c3                   	ret
