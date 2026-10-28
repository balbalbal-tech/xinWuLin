
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005bea98:
  5bea98:	55                   	push   rbp
  5bea99:	48 89 e5             	mov    rbp,rsp
  5bea9c:	41 54                	push   r12
  5bea9e:	53                   	push   rbx
  5bea9f:	48 81 ec a0 00 00 00 	sub    rsp,0xa0
  5beaa6:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  5beaaa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beaae:	48 89 c7             	mov    rdi,rax
  5beab1:	e8 42 8a 01 00       	call   5d74f8
  5beab6:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  5beaba:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  5beabf:	75 29                	jne    5beaea
  5beac1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beac5:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5beacc:	00 00 
  5beace:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bead2:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5bead9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beadd:	48 89 c7             	mov    rdi,rax
  5beae0:	e8 91 77 ff ff       	call   5b6276
  5beae5:	e9 5f 05 00 00       	jmp    5bf049
  5beaea:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5beaee:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5beaf1:	48 83 c0 10          	add    rax,0x10
  5beaf5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5beaf8:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5beafc:	be 04 00 00 00       	mov    esi,0x4
  5beb01:	48 89 d7             	mov    rdi,rdx
  5beb04:	ff d0                	call   rax
  5beb06:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  5beb09:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb0d:	48 89 c7             	mov    rdi,rax
  5beb10:	e8 a1 6a ff ff       	call   5b55b6
  5beb15:	85 c0                	test   eax,eax
  5beb17:	0f 95 c0             	setne  al
  5beb1a:	84 c0                	test   al,al
  5beb1c:	0f 84 cd 03 00 00    	je     5beeef
  5beb22:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb26:	48 89 c7             	mov    rdi,rax
  5beb29:	e8 48 77 ff ff       	call   5b6276
  5beb2e:	83 7d bc 0a          	cmp    DWORD PTR [rbp-0x44],0xa
  5beb32:	75 21                	jne    5beb55
  5beb34:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb38:	48 05 d8 14 00 00    	add    rax,0x14d8
  5beb3e:	b9 00 00 00 00       	mov    ecx,0x0
  5beb43:	ba 00 00 00 00       	mov    edx,0x0
  5beb48:	be 03 00 00 00       	mov    esi,0x3
  5beb4d:	48 89 c7             	mov    rdi,rax
  5beb50:	e8 bf 50 0f 00       	call   6b3c14
  5beb55:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb59:	48 89 c7             	mov    rdi,rax
  5beb5c:	e8 33 10 04 00       	call   5ffb94
  5beb61:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  5beb65:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5beb6a:	74 21                	je     5beb8d
  5beb6c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb70:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5beb77:	98                   	cwde
  5beb78:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5beb7c:	48 81 c2 d8 14 00 00 	add    rdx,0x14d8
  5beb83:	89 c6                	mov    esi,eax
  5beb85:	48 89 d7             	mov    rdi,rdx
  5beb88:	e8 43 62 0f 00       	call   6b4dd0
  5beb8d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb91:	0f b7 90 88 13 00 00 	movzx  edx,WORD PTR [rax+0x1388]
  5beb98:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beb9c:	66 89 90 a2 13 00 00 	mov    WORD PTR [rax+0x13a2],dx
  5beba3:	c6 45 cf 00          	mov    BYTE PTR [rbp-0x31],0x0
  5beba7:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5bebac:	74 4d                	je     5bebfb
  5bebae:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bebb2:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bebb9:	0f bf d0             	movsx  edx,ax
  5bebbc:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5bebc0:	89 d6                	mov    esi,edx
  5bebc2:	48 89 c7             	mov    rdi,rax
  5bebc5:	e8 48 7c f2 ff       	call   4e6812
  5bebca:	48 89 c1             	mov    rcx,rax
  5bebcd:	48 89 d0             	mov    rax,rdx
  5bebd0:	48 89 8d 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rcx
  5bebd7:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  5bebde:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  5bebe5:	48 89 45 a0          	mov    QWORD PTR [rbp-0x60],rax
  5bebe9:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  5bebf0:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  5bebf4:	0f b6 45 a8          	movzx  eax,BYTE PTR [rbp-0x58]
  5bebf8:	88 45 cf             	mov    BYTE PTR [rbp-0x31],al
  5bebfb:	48 8b 05 c6 f8 8c 01 	mov    rax,QWORD PTR [rip+0x18cf8c6]        # 1e8e4c8
  5bec02:	44 8b 60 1c          	mov    r12d,DWORD PTR [rax+0x1c]
  5bec06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bec0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bec0d:	48 83 c0 18          	add    rax,0x18
  5bec11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bec14:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5bec18:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5bec1f:	0f be d2             	movsx  edx,dl
  5bec22:	48 8b 4d b0          	mov    rcx,QWORD PTR [rbp-0x50]
  5bec26:	be 13 00 00 00       	mov    esi,0x13
  5bec2b:	48 89 cf             	mov    rdi,rcx
  5bec2e:	ff d0                	call   rax
  5bec30:	89 c3                	mov    ebx,eax
  5bec32:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec36:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bec3c:	be 10 01 00 00       	mov    esi,0x110
  5bec41:	48 89 c7             	mov    rdi,rax
  5bec44:	e8 f1 5b f1 ff       	call   4d483a
  5bec49:	8d 14 03             	lea    edx,[rbx+rax*1]
  5bec4c:	0f be 45 cf          	movsx  eax,BYTE PTR [rbp-0x31]
  5bec50:	01 c2                	add    edx,eax
  5bec52:	48 8b 05 6f f8 8c 01 	mov    rax,QWORD PTR [rip+0x18cf86f]        # 1e8e4c8
  5bec59:	8b 80 08 ef 12 00    	mov    eax,DWORD PTR [rax+0x12ef08]
  5bec5f:	0f af c2             	imul   eax,edx
  5bec62:	41 8d 04 04          	lea    eax,[r12+rax*1]
  5bec66:	89 c2                	mov    edx,eax
  5bec68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec6c:	89 90 a4 13 00 00    	mov    DWORD PTR [rax+0x13a4],edx
  5bec72:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  5bec77:	75 0e                	jne    5bec87
  5bec79:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec7d:	48 89 c7             	mov    rdi,rax
  5bec80:	e8 77 fa 00 00       	call   5ce6fc
  5bec85:	eb 04                	jmp    5bec8b
  5bec87:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5bec8b:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5bec8f:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  5bec94:	0f 84 ce 00 00 00    	je     5bed68
  5bec9a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bec9e:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5beca5:	98                   	cwde
  5beca6:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5beca9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5becad:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5becb4:	3c 01                	cmp    al,0x1
  5becb6:	75 21                	jne    5becd9
  5becb8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5becbc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becbf:	48 83 c0 10          	add    rax,0x10
  5becc3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becc6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5becca:	be 16 00 00 00       	mov    esi,0x16
  5beccf:	48 89 d7             	mov    rdi,rdx
  5becd2:	ff d0                	call   rax
  5becd4:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5becd7:	eb 2e                	jmp    5bed07
  5becd9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5becdd:	0f b6 80 a0 13 00 00 	movzx  eax,BYTE PTR [rax+0x13a0]
  5bece4:	3c 02                	cmp    al,0x2
  5bece6:	75 1f                	jne    5bed07
  5bece8:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5becec:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becef:	48 83 c0 10          	add    rax,0x10
  5becf3:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5becf6:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5becfa:	be 17 00 00 00       	mov    esi,0x17
  5becff:	48 89 d7             	mov    rdi,rdx
  5bed02:	ff d0                	call   rax
  5bed04:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5bed07:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed0b:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bed12:	0f be d0             	movsx  edx,al
  5bed15:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  5bed19:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  5bed1c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bed20:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  5bed27:	ff 
  5bed28:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  5bed2f:	41 b9 02 00 00 00    	mov    r9d,0x2
  5bed35:	41 b8 00 00 00 00    	mov    r8d,0x0
  5bed3b:	89 de                	mov    esi,ebx
  5bed3d:	48 89 c7             	mov    rdi,rax
  5bed40:	e8 6d 16 f2 ff       	call   4e03b2
  5bed45:	48 8b 5d 88          	mov    rbx,QWORD PTR [rbp-0x78]
  5bed49:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  5bed4d:	41 b8 0c 00 00 00    	mov    r8d,0xc
  5bed53:	b9 00 00 00 00       	mov    ecx,0x0
  5bed58:	ba 00 00 00 00       	mov    edx,0x0
  5bed5d:	48 89 de             	mov    rsi,rbx
  5bed60:	48 89 c7             	mov    rdi,rax
  5bed63:	e8 ee 16 f2 ff       	call   4e0456
  5bed68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed6c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bed73:	0f be c8             	movsx  ecx,al
  5bed76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed7a:	0f b7 80 88 13 00 00 	movzx  eax,WORD PTR [rax+0x1388]
  5bed81:	0f bf d0             	movsx  edx,ax
  5bed84:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bed88:	41 b9 03 00 00 00    	mov    r9d,0x3
  5bed8e:	f3 0f 10 05 0e 4c dd 	movss  xmm0,DWORD PTR [rip+0xdd4c0e]        # 13939a4
  5bed95:	00 
  5bed96:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5bed9c:	48 89 c6             	mov    rsi,rax
  5bed9f:	48 8b 05 7a eb 8c 01 	mov    rax,QWORD PTR [rip+0x18ceb7a]        # 1e8d920
  5beda6:	48 89 c7             	mov    rdi,rax
  5beda9:	e8 9c 24 10 00       	call   6c124a
  5bedae:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bedb2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedb5:	48 83 c0 10          	add    rax,0x10
  5bedb9:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedbc:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bedc0:	be 13 00 00 00       	mov    esi,0x13
  5bedc5:	48 89 d7             	mov    rdi,rdx
  5bedc8:	ff d0                	call   rax
  5bedca:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5bedcd:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  5bedd1:	0f 8e fb 00 00 00    	jle    5beed2
  5bedd7:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5beddb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bedde:	48 83 c0 10          	add    rax,0x10
  5bede2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bede5:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bede9:	be 14 00 00 00       	mov    esi,0x14
  5bedee:	48 89 d7             	mov    rdi,rdx
  5bedf1:	ff d0                	call   rax
  5bedf3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  5bedf6:	83 7d e0 00          	cmp    DWORD PTR [rbp-0x20],0x0
  5bedfa:	74 0a                	je     5bee06
  5bedfc:	83 7d e0 01          	cmp    DWORD PTR [rbp-0x20],0x1
  5bee00:	0f 85 cc 00 00 00    	jne    5beed2
  5bee06:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bee0a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bee0d:	48 83 c0 10          	add    rax,0x10
  5bee11:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5bee14:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  5bee18:	be 15 00 00 00       	mov    esi,0x15
  5bee1d:	48 89 d7             	mov    rdi,rdx
  5bee20:	ff d0                	call   rax
  5bee22:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5bee25:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  5bee29:	75 31                	jne    5bee5c
  5bee2b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee2f:	48 8d 55 98          	lea    rdx,[rbp-0x68]
  5bee33:	48 8d 4d 9c          	lea    rcx,[rbp-0x64]
  5bee37:	48 89 ce             	mov    rsi,rcx
  5bee3a:	48 89 c7             	mov    rdi,rax
  5bee3d:	e8 48 0e 04 00       	call   5ffc8a
  5bee42:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  5bee45:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee49:	89 90 f4 12 00 00    	mov    DWORD PTR [rax+0x12f4],edx
  5bee4f:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  5bee52:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee56:	89 90 f8 12 00 00    	mov    DWORD PTR [rax+0x12f8],edx
  5bee5c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee60:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bee67:	0f be c0             	movsx  eax,al
  5bee6a:	c1 e0 10             	shl    eax,0x10
  5bee6d:	89 c2                	mov    edx,eax
  5bee6f:	03 55 d8             	add    edx,DWORD PTR [rbp-0x28]
  5bee72:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee76:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5bee7c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee80:	0f b6 80 40 14 00 00 	movzx  eax,BYTE PTR [rax+0x1440]
  5bee87:	0f be c0             	movsx  eax,al
  5bee8a:	0f b6 d0             	movzx  edx,al
  5bee8d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bee91:	0f b6 80 41 14 00 00 	movzx  eax,BYTE PTR [rax+0x1441]
  5bee98:	0f b6 c0             	movzx  eax,al
  5bee9b:	c1 e0 08             	shl    eax,0x8
  5bee9e:	01 c2                	add    edx,eax
  5beea0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beea4:	89 90 00 13 00 00    	mov    DWORD PTR [rax+0x1300],edx
  5beeaa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beeae:	48 89 c7             	mov    rdi,rax
  5beeb1:	e8 56 99 ff ff       	call   5b880c
  5beeb6:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beeba:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5beec0:	8d 50 ff             	lea    edx,[rax-0x1]
  5beec3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beec7:	89 90 b0 18 00 00    	mov    DWORD PTR [rax+0x18b0],edx
  5beecd:	e9 77 01 00 00       	jmp    5bf049
  5beed2:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beed6:	66 c7 80 88 13 00 00 	mov    WORD PTR [rax+0x1388],0x0
  5beedd:	00 00 
  5beedf:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beee3:	c6 80 8a 13 00 00 00 	mov    BYTE PTR [rax+0x138a],0x0
  5beeea:	e9 5a 01 00 00       	jmp    5bf049
  5beeef:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beef3:	4c 8d 80 c4 13 00 00 	lea    r8,[rax+0x13c4]
  5beefa:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beefe:	8b b8 b0 18 00 00    	mov    edi,DWORD PTR [rax+0x18b0]
  5bef04:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef08:	8b b0 f8 12 00 00    	mov    esi,DWORD PTR [rax+0x12f8]
  5bef0e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef12:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5bef18:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef1c:	0f b6 80 8a 13 00 00 	movzx  eax,BYTE PTR [rax+0x138a]
  5bef23:	0f be d0             	movsx  edx,al
  5bef26:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef2a:	8b 58 0c             	mov    ebx,DWORD PTR [rax+0xc]
  5bef2d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5bef31:	4c 89 04 24          	mov    QWORD PTR [rsp],r8
  5bef35:	41 89 f9             	mov    r9d,edi
  5bef38:	41 89 f0             	mov    r8d,esi
  5bef3b:	89 de                	mov    esi,ebx
  5bef3d:	48 89 c7             	mov    rdi,rax
  5bef40:	e8 d3 d8 0d 00       	call   69c818
  5bef45:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef49:	8b 80 40 01 00 00    	mov    eax,DWORD PTR [rax+0x140]
  5bef4f:	83 f8 07             	cmp    eax,0x7
  5bef52:	75 2e                	jne    5bef82
  5bef54:	83 7d bc 11          	cmp    DWORD PTR [rbp-0x44],0x11
  5bef58:	75 28                	jne    5bef82
  5bef5a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef5e:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5bef64:	85 c0                	test   eax,eax
  5bef66:	75 0e                	jne    5bef76
  5bef68:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef6c:	c7 80 c8 18 00 00 00 	mov    DWORD PTR [rax+0x18c8],0x0
  5bef73:	00 00 00 
  5bef76:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef7a:	48 89 c7             	mov    rdi,rax
  5bef7d:	e8 82 de ff ff       	call   5bce04
  5bef82:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bef86:	48 05 c0 01 00 00    	add    rax,0x1c0
  5bef8c:	be 2d 01 00 00       	mov    esi,0x12d
  5bef91:	48 89 c7             	mov    rdi,rax
  5bef94:	e8 a1 58 f1 ff       	call   4d483a
  5bef99:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5bef9c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5befa0:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5befa6:	85 c0                	test   eax,eax
  5befa8:	75 18                	jne    5befc2
  5befaa:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  5befae:	7e 12                	jle    5befc2
  5befb0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5befb4:	48 05 c0 01 00 00    	add    rax,0x1c0
  5befba:	48 89 c7             	mov    rdi,rax
  5befbd:	e8 bc ab 04 00       	call   609b7e
  5befc2:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5befc6:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5befc9:	48 83 c0 20          	add    rax,0x20
  5befcd:	48 8b 00             	mov    rax,QWORD PTR [rax]
  5befd0:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5befd4:	0f b6 92 8a 13 00 00 	movzx  edx,BYTE PTR [rdx+0x138a]
  5befdb:	0f be d2             	movsx  edx,dl
  5befde:	48 8b 4d 88          	mov    rcx,QWORD PTR [rbp-0x78]
  5befe2:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  5befe6:	be 10 00 00 00       	mov    esi,0x10
  5befeb:	48 89 df             	mov    rdi,rbx
  5befee:	ff d0                	call   rax
  5beff0:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5beff3:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5beff7:	8b 80 98 13 00 00    	mov    eax,DWORD PTR [rax+0x1398]
  5beffd:	85 c0                	test   eax,eax
  5befff:	7e 26                	jle    5bf027
  5bf001:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5bf004:	6b c0 64             	imul   eax,eax,0x64
  5bf007:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  5bf00b:	8b 92 98 13 00 00    	mov    edx,DWORD PTR [rdx+0x1398]
  5bf011:	89 95 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],edx
  5bf017:	89 c2                	mov    edx,eax
  5bf019:	c1 fa 1f             	sar    edx,0x1f
  5bf01c:	f7 bd 6c ff ff ff    	idiv   DWORD PTR [rbp-0x94]
  5bf022:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5bf025:	eb 07                	jmp    5bf02e
  5bf027:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5bf02e:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bf032:	8b 80 b0 18 00 00    	mov    eax,DWORD PTR [rax+0x18b0]
  5bf038:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  5bf03b:	75 0c                	jne    5bf049
  5bf03d:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  5bf041:	48 89 c7             	mov    rdi,rax
  5bf044:	e8 6f af ff ff       	call   5b9fb8
  5bf049:	48 81 c4 a0 00 00 00 	add    rsp,0xa0
  5bf050:	5b                   	pop    rbx
  5bf051:	41 5c                	pop    r12
  5bf053:	c9                   	leave
  5bf054:	c3                   	ret
