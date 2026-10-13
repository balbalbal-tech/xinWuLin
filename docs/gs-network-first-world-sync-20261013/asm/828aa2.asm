
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000828aa2:
  828aa2:	55                   	push   rbp
  828aa3:	48 89 e5             	mov    rbp,rsp
  828aa6:	53                   	push   rbx
  828aa7:	48 81 ec d8 00 00 00 	sub    rsp,0xd8
  828aae:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  828ab5:	89 b5 24 ff ff ff    	mov    DWORD PTR [rbp-0xdc],esi
  828abb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828ac2:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  828ac9:	48 85 c0             	test   rax,rax
  828acc:	0f 84 c8 02 00 00    	je     828d9a
  828ad2:	c6 45 a0 65          	mov    BYTE PTR [rbp-0x60],0x65
  828ad6:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828add:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  828ae4:	48 89 c7             	mov    rdi,rax
  828ae7:	e8 de 13 c9 ff       	call   4b9eca
  828aec:	89 45 a1             	mov    DWORD PTR [rbp-0x5f],eax
  828aef:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828af6:	48 89 c7             	mov    rdi,rax
  828af9:	e8 20 3e d0 ff       	call   52c91e
  828afe:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  828b02:	48 8d 4a 0e          	lea    rcx,[rdx+0xe]
  828b06:	ba 20 00 00 00       	mov    edx,0x20
  828b0b:	48 89 c6             	mov    rsi,rax
  828b0e:	48 89 cf             	mov    rdi,rcx
  828b11:	e8 f2 24 c2 ff       	call   44b008
  828b16:	c6 45 cd 00          	mov    BYTE PTR [rbp-0x33],0x0
  828b1a:	0f b6 45 ae          	movzx  eax,BYTE PTR [rbp-0x52]
  828b1e:	84 c0                	test   al,al
  828b20:	74 12                	je     828b34
  828b22:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  828b26:	48 83 c0 0e          	add    rax,0xe
  828b2a:	48 89 c7             	mov    rdi,rax
  828b2d:	e8 b7 db 72 00       	call   f566e9
  828b32:	eb 05                	jmp    828b39
  828b34:	b8 00 00 00 00       	mov    eax,0x0
  828b39:	89 45 a9             	mov    DWORD PTR [rbp-0x57],eax
  828b3c:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828b43:	48 89 c7             	mov    rdi,rax
  828b46:	e8 61 03 e3 ff       	call   658eac
  828b4b:	48 85 c0             	test   rax,rax
  828b4e:	0f 95 c0             	setne  al
  828b51:	84 c0                	test   al,al
  828b53:	74 29                	je     828b7e
  828b55:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828b5c:	48 89 c7             	mov    rdi,rax
  828b5f:	e8 48 03 e3 ff       	call   658eac
  828b64:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  828b68:	48 8d 4a 2e          	lea    rcx,[rdx+0x2e]
  828b6c:	ba 20 00 00 00       	mov    edx,0x20
  828b71:	48 89 c6             	mov    rsi,rax
  828b74:	48 89 cf             	mov    rdi,rcx
  828b77:	e8 8c 24 c2 ff       	call   44b008
  828b7c:	eb 1c                	jmp    828b9a
  828b7e:	48 8d 45 a0          	lea    rax,[rbp-0x60]
  828b82:	48 83 c0 2e          	add    rax,0x2e
  828b86:	ba 20 00 00 00       	mov    edx,0x20
  828b8b:	48 8d 35 ae 85 be 00 	lea    rsi,[rip+0xbe85ae]        # 1411140
  828b92:	48 89 c7             	mov    rdi,rax
  828b95:	e8 6e 24 c2 ff       	call   44b008
  828b9a:	c6 45 ed 00          	mov    BYTE PTR [rbp-0x13],0x0
  828b9e:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828ba5:	48 89 c7             	mov    rdi,rax
  828ba8:	e8 b7 02 e3 ff       	call   658e64
  828bad:	89 45 a5             	mov    DWORD PTR [rbp-0x5b],eax
  828bb0:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828bb7:	48 89 c7             	mov    rdi,rax
  828bba:	e8 93 02 e3 ff       	call   658e52
  828bbf:	88 45 ad             	mov    BYTE PTR [rbp-0x53],al
  828bc2:	8b 45 a5             	mov    eax,DWORD PTR [rbp-0x5b]
  828bc5:	85 c0                	test   eax,eax
  828bc7:	75 09                	jne    828bd2
  828bc9:	83 bd 24 ff ff ff 00 	cmp    DWORD PTR [rbp-0xdc],0x0
  828bd0:	74 33                	je     828c05
  828bd2:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828bd9:	48 8b 80 c0 00 00 00 	mov    rax,QWORD PTR [rax+0xc0]
  828be0:	48 8d 55 a0          	lea    rdx,[rbp-0x60]
  828be4:	41 b8 64 00 00 00    	mov    r8d,0x64
  828bea:	b9 4e 00 00 00       	mov    ecx,0x4e
  828bef:	48 89 c6             	mov    rsi,rax
  828bf2:	48 8b 05 ef 3d 66 01 	mov    rax,QWORD PTR [rip+0x1663def]        # 1e8c9e8
  828bf9:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  828c00:	e8 45 f8 e1 ff       	call   64844a
  828c05:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c0c:	48 89 c7             	mov    rdi,rax
  828c0f:	e8 de 5f 00 00       	call   82ebf2
  828c14:	89 85 76 ff ff ff    	mov    DWORD PTR [rbp-0x8a],eax
  828c1a:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c21:	48 89 c7             	mov    rdi,rax
  828c24:	e8 ed 5f 00 00       	call   82ec16
  828c29:	89 85 7e ff ff ff    	mov    DWORD PTR [rbp-0x82],eax
  828c2f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c36:	48 89 c7             	mov    rdi,rax
  828c39:	e8 c6 5f 00 00       	call   82ec04
  828c3e:	89 85 7a ff ff ff    	mov    DWORD PTR [rbp-0x86],eax
  828c44:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c4b:	48 89 c7             	mov    rdi,rax
  828c4e:	e8 dd 3c d0 ff       	call   52c930
  828c53:	89 45 83             	mov    DWORD PTR [rbp-0x7d],eax
  828c56:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c5d:	48 89 c7             	mov    rdi,rax
  828c60:	e8 ff 01 e3 ff       	call   658e64
  828c65:	89 45 87             	mov    DWORD PTR [rbp-0x79],eax
  828c68:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c6f:	8b 40 65             	mov    eax,DWORD PTR [rax+0x65]
  828c72:	89 45 8b             	mov    DWORD PTR [rbp-0x75],eax
  828c75:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c7c:	8b 40 69             	mov    eax,DWORD PTR [rax+0x69]
  828c7f:	89 45 8f             	mov    DWORD PTR [rbp-0x71],eax
  828c82:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c89:	8b 40 6d             	mov    eax,DWORD PTR [rax+0x6d]
  828c8c:	89 45 93             	mov    DWORD PTR [rbp-0x6d],eax
  828c8f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828c96:	48 89 c7             	mov    rdi,rax
  828c99:	e8 b4 01 e3 ff       	call   658e52
  828c9e:	88 45 82             	mov    BYTE PTR [rbp-0x7e],al
  828ca1:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828ca8:	48 89 c7             	mov    rdi,rax
  828cab:	e8 6e 3c d0 ff       	call   52c91e
  828cb0:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  828cb7:	48 8d 4a 06          	lea    rcx,[rdx+0x6]
  828cbb:	ba 20 00 00 00       	mov    edx,0x20
  828cc0:	48 89 c6             	mov    rsi,rax
  828cc3:	48 89 cf             	mov    rdi,rcx
  828cc6:	e8 3d 23 c2 ff       	call   44b008
  828ccb:	c6 85 55 ff ff ff 00 	mov    BYTE PTR [rbp-0xab],0x0
  828cd2:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828cd9:	48 89 c7             	mov    rdi,rax
  828cdc:	e8 cb 01 e3 ff       	call   658eac
  828ce1:	48 85 c0             	test   rax,rax
  828ce4:	0f 95 c0             	setne  al
  828ce7:	84 c0                	test   al,al
  828ce9:	74 2c                	je     828d17
  828ceb:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  828cf2:	48 89 c7             	mov    rdi,rax
  828cf5:	e8 b2 01 e3 ff       	call   658eac
  828cfa:	48 8d 95 30 ff ff ff 	lea    rdx,[rbp-0xd0]
  828d01:	48 8d 4a 26          	lea    rcx,[rdx+0x26]
  828d05:	ba 20 00 00 00       	mov    edx,0x20
  828d0a:	48 89 c6             	mov    rsi,rax
  828d0d:	48 89 cf             	mov    rdi,rcx
  828d10:	e8 f3 22 c2 ff       	call   44b008
  828d15:	eb 1f                	jmp    828d36
  828d17:	48 8d 85 30 ff ff ff 	lea    rax,[rbp-0xd0]
  828d1e:	48 83 c0 26          	add    rax,0x26
  828d22:	ba 20 00 00 00       	mov    edx,0x20
  828d27:	48 8d 35 12 84 be 00 	lea    rsi,[rip+0xbe8412]        # 1411140
  828d2e:	48 89 c7             	mov    rdi,rax
  828d31:	e8 d2 22 c2 ff       	call   44b008
  828d36:	c6 85 75 ff ff ff 00 	mov    BYTE PTR [rbp-0x8b],0x0
  828d3d:	c6 85 30 ff ff ff 62 	mov    BYTE PTR [rbp-0xd0],0x62
  828d44:	c6 85 35 ff ff ff 28 	mov    BYTE PTR [rbp-0xcb],0x28
  828d4b:	c7 85 31 ff ff ff 6a 	mov    DWORD PTR [rbp-0xcf],0x6a
  828d52:	00 00 00 
  828d55:	8b 45 87             	mov    eax,DWORD PTR [rbp-0x79]
  828d58:	85 c0                	test   eax,eax
  828d5a:	75 09                	jne    828d65
  828d5c:	83 bd 24 ff ff ff 00 	cmp    DWORD PTR [rbp-0xdc],0x0
  828d63:	74 35                	je     828d9a
  828d65:	48 8b 05 5c 57 66 01 	mov    rax,QWORD PTR [rip+0x166575c]        # 1e8e4c8
  828d6c:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  828d73:	48 8b 95 28 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xd8]
  828d7a:	48 8b 92 c0 00 00 00 	mov    rdx,QWORD PTR [rdx+0xc0]
  828d81:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  828d87:	48 8d 9d 30 ff ff ff 	lea    rbx,[rbp-0xd0]
  828d8e:	ba 6b 00 00 00       	mov    edx,0x6b
  828d93:	48 89 de             	mov    rsi,rbx
  828d96:	89 cf                	mov    edi,ecx
  828d98:	ff d0                	call   rax
  828d9a:	48 81 c4 d8 00 00 00 	add    rsp,0xd8
  828da1:	5b                   	pop    rbx
  828da2:	c9                   	leave
  828da3:	c3                   	ret
