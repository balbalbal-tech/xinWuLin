; Static decoded ELF only: <input>/SO2GameSvrD.decoder-verified.elf
; SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
; Nearest-symbol offsets do not identify these function names.

; parent reduction complete [0xf55cd4,0xf55dc7)
  f55cd4:	55                   	push   rbp
  f55cd5:	48 89 e5             	mov    rbp,rsp
  f55cd8:	53                   	push   rbx
  f55cd9:	48 83 ec 38          	sub    rsp,0x38
  f55cdd:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f55ce1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  f55ce4:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f55ceb:	48 8d 05 ce 61 62 00 	lea    rax,[rip+0x6261ce]        # 157bec0
  f55cf2:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f55cf6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f55cfa:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f55cfe:	48 89 d6             	mov    rsi,rdx
  f55d01:	48 89 c7             	mov    rdi,rax
  f55d04:	e8 df 57 4f ff       	call   44b4e8
  f55d09:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f55d0d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f55d12:	0f 84 9c 00 00 00    	je     f55db4
  f55d18:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d1c:	48 83 c0 03          	add    rax,0x3
  f55d20:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f55d24:	eb 1b                	jmp    f55d41
  f55d26:	48 83 6d e0 01       	sub    QWORD PTR [rbp-0x20],0x1
  f55d2b:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d2f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55d32:	3c 5c                	cmp    al,0x5c
  f55d34:	74 1c                	je     f55d52
  f55d36:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d3a:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55d3d:	3c 2f                	cmp    al,0x2f
  f55d3f:	74 14                	je     f55d55
  f55d41:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d45:	48 3b 45 c8          	cmp    rax,QWORD PTR [rbp-0x38]
  f55d49:	0f 97 c0             	seta   al
  f55d4c:	84 c0                	test   al,al
  f55d4e:	75 d6                	jne    f55d26
  f55d50:	eb 04                	jmp    f55d56
  f55d52:	90                   	nop
  f55d53:	eb 01                	jmp    f55d56
  f55d55:	90                   	nop
  f55d56:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  f55d59:	48 98                	cdqe
  f55d5b:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  f55d5f:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f55d63:	48 89 cb             	mov    rbx,rcx
  f55d66:	48 29 d3             	sub    rbx,rdx
  f55d69:	48 89 da             	mov    rdx,rbx
  f55d6c:	48 01 d0             	add    rax,rdx
  f55d6f:	48 83 c0 01          	add    rax,0x1
  f55d73:	48 89 c2             	mov    rdx,rax
  f55d76:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f55d7a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d7e:	48 89 ce             	mov    rsi,rcx
  f55d81:	48 89 c7             	mov    rdi,rax
  f55d84:	e8 9f 52 4f ff       	call   44b028
  f55d89:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55d8d:	89 c2                	mov    edx,eax
  f55d8f:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55d93:	89 d1                	mov    ecx,edx
  f55d95:	29 c1                	sub    ecx,eax
  f55d97:	89 c8                	mov    eax,ecx
  f55d99:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  f55d9c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f55d9f:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  f55da2:	29 c2                	sub    edx,eax
  f55da4:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f55da8:	89 d6                	mov    esi,edx
  f55daa:	48 89 c7             	mov    rdi,rax
  f55dad:	e8 22 ff ff ff       	call   f55cd4
  f55db2:	eb 0c                	jmp    f55dc0
  f55db4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f55db7:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  f55dba:	89 d3                	mov    ebx,edx
  f55dbc:	29 c3                	sub    ebx,eax
  f55dbe:	89 d8                	mov    eax,ebx
  f55dc0:	48 83 c4 38          	add    rsp,0x38
  f55dc4:	5b                   	pop    rbx
  f55dc5:	c9                   	leave
  f55dc6:	c3                   	ret

; dot reduction complete [0xf55dc7,0xf55e84)
  f55dc7:	55                   	push   rbp
  f55dc8:	48 89 e5             	mov    rbp,rsp
  f55dcb:	53                   	push   rbx
  f55dcc:	48 83 ec 38          	sub    rsp,0x38
  f55dd0:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f55dd4:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  f55dd7:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  f55dde:	48 8d 05 e0 60 62 00 	lea    rax,[rip+0x6260e0]        # 157bec5
  f55de5:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f55de9:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  f55ded:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f55df1:	48 89 d6             	mov    rsi,rdx
  f55df4:	48 89 c7             	mov    rdi,rax
  f55df7:	e8 ec 56 4f ff       	call   44b4e8
  f55dfc:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  f55e00:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  f55e05:	74 6a                	je     f55e71
  f55e07:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55e0b:	48 83 c0 02          	add    rax,0x2
  f55e0f:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f55e13:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  f55e16:	48 98                	cdqe
  f55e18:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  f55e1c:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  f55e20:	48 89 cb             	mov    rbx,rcx
  f55e23:	48 29 d3             	sub    rbx,rdx
  f55e26:	48 89 da             	mov    rdx,rbx
  f55e29:	48 01 d0             	add    rax,rdx
  f55e2c:	48 83 c0 01          	add    rax,0x1
  f55e30:	48 89 c2             	mov    rdx,rax
  f55e33:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f55e37:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55e3b:	48 89 ce             	mov    rsi,rcx
  f55e3e:	48 89 c7             	mov    rdi,rax
  f55e41:	e8 e2 51 4f ff       	call   44b028
  f55e46:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55e4a:	89 c2                	mov    edx,eax
  f55e4c:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f55e50:	89 d1                	mov    ecx,edx
  f55e52:	29 c1                	sub    ecx,eax
  f55e54:	89 c8                	mov    eax,ecx
  f55e56:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  f55e59:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f55e5c:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  f55e5f:	29 c2                	sub    edx,eax
  f55e61:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f55e65:	89 d6                	mov    esi,edx
  f55e67:	48 89 c7             	mov    rdi,rax
  f55e6a:	e8 58 ff ff ff       	call   f55dc7
  f55e6f:	eb 0c                	jmp    f55e7d
  f55e71:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  f55e74:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  f55e77:	89 d3                	mov    ebx,edx
  f55e79:	29 c3                	sub    ebx,eax
  f55e7b:	89 d8                	mov    eax,ebx
  f55e7d:	48 83 c4 38          	add    rsp,0x38
  f55e81:	5b                   	pop    rbx
  f55e82:	c9                   	leave
  f55e83:	c3                   	ret

; reduction wrapper complete [0xf55e84,0xf55eb6)
  f55e84:	55                   	push   rbp
  f55e85:	48 89 e5             	mov    rbp,rsp
  f55e88:	48 83 ec 10          	sub    rsp,0x10
  f55e8c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f55e90:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f55e93:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f55e96:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f55e9a:	89 d6                	mov    esi,edx
  f55e9c:	48 89 c7             	mov    rdi,rax
  f55e9f:	e8 30 fe ff ff       	call   f55cd4
  f55ea4:	89 c2                	mov    edx,eax
  f55ea6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f55eaa:	89 d6                	mov    esi,edx
  f55eac:	48 89 c7             	mov    rdi,rax
  f55eaf:	e8 13 ff ff ff       	call   f55dc7
  f55eb4:	c9                   	leave
  f55eb5:	c3                   	ret

; prefix setter complete [0xf55fa3,0xf560be)
  f55fa3:	55                   	push   rbp
  f55fa4:	48 89 e5             	mov    rbp,rsp
  f55fa7:	48 83 ec 20          	sub    rsp,0x20
  f55fab:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f55faf:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fb3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55fb6:	3c 5c                	cmp    al,0x5c
  f55fb8:	74 0b                	je     f55fc5
  f55fba:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fbe:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f55fc1:	3c 2f                	cmp    al,0x2f
  f55fc3:	75 19                	jne    f55fde
  f55fc5:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fc9:	48 83 c0 01          	add    rax,0x1
  f55fcd:	48 89 c6             	mov    rsi,rax
  f55fd0:	48 8d 3d 69 6c f4 00 	lea    rdi,[rip+0xf46c69]        # 1e9cc40
  f55fd7:	e8 0c 54 4f ff       	call   44b3e8
  f55fdc:	eb 13                	jmp    f55ff1
  f55fde:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f55fe2:	48 89 c6             	mov    rsi,rax
  f55fe5:	48 8d 3d 54 6c f4 00 	lea    rdi,[rip+0xf46c54]        # 1e9cc40
  f55fec:	e8 f7 53 4f ff       	call   44b3e8
  f55ff1:	48 8d 3d 48 6c f4 00 	lea    rdi,[rip+0xf46c48]        # 1e9cc40
  f55ff8:	e8 db 53 4f ff       	call   44b3d8
  f55ffd:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f56000:	83 7d fc 00          	cmp    DWORD PTR [rbp-0x4],0x0
  f56004:	7e 55                	jle    f5605b
  f56006:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56009:	83 e8 01             	sub    eax,0x1
  f5600c:	48 63 d0             	movsxd rdx,eax
  f5600f:	48 8d 05 2a 6c f4 00 	lea    rax,[rip+0xf46c2a]        # 1e9cc40
  f56016:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f5601a:	3c 5c                	cmp    al,0x5c
  f5601c:	74 3d                	je     f5605b
  f5601e:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56021:	83 e8 01             	sub    eax,0x1
  f56024:	48 63 d0             	movsxd rdx,eax
  f56027:	48 8d 05 12 6c f4 00 	lea    rax,[rip+0xf46c12]        # 1e9cc40
  f5602e:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f56032:	3c 2f                	cmp    al,0x2f
  f56034:	74 25                	je     f5605b
  f56036:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56039:	48 63 d0             	movsxd rdx,eax
  f5603c:	48 8d 05 fd 6b f4 00 	lea    rax,[rip+0xf46bfd]        # 1e9cc40
  f56043:	c6 04 02 2f          	mov    BYTE PTR [rdx+rax*1],0x2f
  f56047:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5604a:	83 c0 01             	add    eax,0x1
  f5604d:	48 63 d0             	movsxd rdx,eax
  f56050:	48 8d 05 e9 6b f4 00 	lea    rax,[rip+0xf46be9]        # 1e9cc40
  f56057:	c6 04 02 00          	mov    BYTE PTR [rdx+rax*1],0x0
  f5605b:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5605e:	83 c0 01             	add    eax,0x1
  f56061:	89 c6                	mov    esi,eax
  f56063:	48 8d 3d d6 6b f4 00 	lea    rdi,[rip+0xf46bd6]        # 1e9cc40
  f5606a:	e8 15 fe ff ff       	call   f55e84
  f5606f:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  f56076:	eb 2a                	jmp    f560a2
  f56078:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f5607b:	48 63 d0             	movsxd rdx,eax
  f5607e:	48 8d 05 bb 6b f4 00 	lea    rax,[rip+0xf46bbb]        # 1e9cc40
  f56085:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f56089:	3c 5c                	cmp    al,0x5c
  f5608b:	75 11                	jne    f5609e
  f5608d:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56090:	48 63 d0             	movsxd rdx,eax
  f56093:	48 8d 05 a6 6b f4 00 	lea    rax,[rip+0xf46ba6]        # 1e9cc40
  f5609a:	c6 04 02 2f          	mov    BYTE PTR [rdx+rax*1],0x2f
  f5609e:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  f560a2:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f560a5:	48 63 d0             	movsxd rdx,eax
  f560a8:	48 8d 05 91 6b f4 00 	lea    rax,[rip+0xf46b91]        # 1e9cc40
  f560af:	0f b6 04 02          	movzx  eax,BYTE PTR [rdx+rax*1]
  f560b3:	84 c0                	test   al,al
  f560b5:	0f 95 c0             	setne  al
  f560b8:	84 c0                	test   al,al
  f560ba:	75 bc                	jne    f56078
  f560bc:	c9                   	leave
  f560bd:	c3                   	ret

; loose resolver complete [0xf560df,0xf56217)
  f560df:	55                   	push   rbp
  f560e0:	48 89 e5             	mov    rbp,rsp
  f560e3:	48 83 ec 10          	sub    rsp,0x10
  f560e7:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f560eb:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f560ef:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f560f3:	48 83 c0 01          	add    rax,0x1
  f560f7:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f560fa:	3c 3a                	cmp    al,0x3a
  f560fc:	74 1a                	je     f56118
  f560fe:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56102:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56105:	3c 5c                	cmp    al,0x5c
  f56107:	75 27                	jne    f56130
  f56109:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f5610d:	48 83 c0 01          	add    rax,0x1
  f56111:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56114:	3c 5c                	cmp    al,0x5c
  f56116:	75 18                	jne    f56130
  f56118:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f5611c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56120:	48 89 d6             	mov    rsi,rdx
  f56123:	48 89 c7             	mov    rdi,rax
  f56126:	e8 bd 52 4f ff       	call   44b3e8
  f5612b:	e9 e5 00 00 00       	jmp    f56215
  f56130:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f56134:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56137:	3c 5c                	cmp    al,0x5c
  f56139:	74 0b                	je     f56146
  f5613b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f5613f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f56142:	3c 2f                	cmp    al,0x2f
  f56144:	75 2b                	jne    f56171
  f56146:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5614a:	48 8d 35 cf 69 f4 00 	lea    rsi,[rip+0xf469cf]        # 1e9cb20
  f56151:	48 89 c7             	mov    rdi,rax
  f56154:	e8 8f 52 4f ff       	call   44b3e8
  f56159:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f5615d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56161:	48 89 d6             	mov    rsi,rdx
  f56164:	48 89 c7             	mov    rdi,rax
  f56167:	e8 9c 57 4f ff       	call   44b908
  f5616c:	e9 a4 00 00 00       	jmp    f56215
  f56171:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f56175:	48 8d 35 a4 69 f4 00 	lea    rsi,[rip+0xf469a4]        # 1e9cb20
  f5617c:	48 89 c7             	mov    rdi,rax
  f5617f:	e8 64 52 4f ff       	call   44b3e8
  f56184:	0f b6 05 b5 6a f4 00 	movzx  eax,BYTE PTR [rip+0xf46ab5]        # 1e9cc40
  f5618b:	3c 5c                	cmp    al,0x5c
  f5618d:	74 1e                	je     f561ad
  f5618f:	0f b6 05 aa 6a f4 00 	movzx  eax,BYTE PTR [rip+0xf46aaa]        # 1e9cc40
  f56196:	3c 2f                	cmp    al,0x2f
  f56198:	74 13                	je     f561ad
  f5619a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5619e:	48 8d 35 24 5d 62 00 	lea    rsi,[rip+0x625d24]        # 157bec9
  f561a5:	48 89 c7             	mov    rdi,rax
  f561a8:	e8 5b 57 4f ff       	call   44b908
  f561ad:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f561b1:	48 8d 35 88 6a f4 00 	lea    rsi,[rip+0xf46a88]        # 1e9cc40
  f561b8:	48 89 c7             	mov    rdi,rax
  f561bb:	e8 48 57 4f ff       	call   44b908
  f561c0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f561c4:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f561c7:	3c 2e                	cmp    al,0x2e
  f561c9:	75 37                	jne    f56202
  f561cb:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f561cf:	48 83 c0 01          	add    rax,0x1
  f561d3:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f561d6:	3c 5c                	cmp    al,0x5c
  f561d8:	74 0f                	je     f561e9
  f561da:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f561de:	48 83 c0 01          	add    rax,0x1
  f561e2:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f561e5:	3c 2f                	cmp    al,0x2f
  f561e7:	75 19                	jne    f56202
  f561e9:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f561ed:	48 8d 50 02          	lea    rdx,[rax+0x2]
  f561f1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f561f5:	48 89 d6             	mov    rsi,rdx
  f561f8:	48 89 c7             	mov    rdi,rax
  f561fb:	e8 08 57 4f ff       	call   44b908
  f56200:	eb 13                	jmp    f56215
  f56202:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f56206:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f5620a:	48 89 d6             	mov    rsi,rdx
  f5620d:	48 89 c7             	mov    rdi,rax
  f56210:	e8 f3 56 4f ff       	call   44b908
  f56215:	c9                   	leave
  f56216:	c3                   	ret

; package relative resolver complete [0xf56292,0xf56328)
  f56292:	55                   	push   rbp
  f56293:	48 89 e5             	mov    rbp,rsp
  f56296:	48 83 ec 20          	sub    rsp,0x20
  f5629a:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f5629e:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  f562a2:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f562a6:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f562a9:	3c 5c                	cmp    al,0x5c
  f562ab:	74 0b                	je     f562b8
  f562ad:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f562b1:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f562b4:	3c 2f                	cmp    al,0x2f
  f562b6:	75 19                	jne    f562d1
  f562b8:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  f562bc:	48 8d 50 01          	lea    rdx,[rax+0x1]
  f562c0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f562c4:	48 89 d6             	mov    rsi,rdx
  f562c7:	48 89 c7             	mov    rdi,rax
  f562ca:	e8 19 51 4f ff       	call   44b3e8
  f562cf:	eb 26                	jmp    f562f7
  f562d1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f562d5:	48 8d 35 64 69 f4 00 	lea    rsi,[rip+0xf46964]        # 1e9cc40
  f562dc:	48 89 c7             	mov    rdi,rax
  f562df:	e8 04 51 4f ff       	call   44b3e8
  f562e4:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  f562e8:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f562ec:	48 89 d6             	mov    rsi,rdx
  f562ef:	48 89 c7             	mov    rdi,rax
  f562f2:	e8 11 56 4f ff       	call   44b908
  f562f7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f562fb:	48 89 c7             	mov    rdi,rax
  f562fe:	e8 d5 50 4f ff       	call   44b3d8
  f56303:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f56306:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f56309:	8d 50 01             	lea    edx,[rax+0x1]
  f5630c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f56310:	89 d6                	mov    esi,edx
  f56312:	48 89 c7             	mov    rdi,rax
  f56315:	e8 6a fb ff ff       	call   f55e84
  f5631a:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f5631e:	48 89 c7             	mov    rdi,rax
  f56321:	e8 f6 e9 00 00       	call   f64d1c
  f56326:	c9                   	leave
  f56327:	c3                   	ret

; ASCII lowercase complete [0xf64d1c,0xf64d78)
  f64d1c:	55                   	push   rbp
  f64d1d:	48 89 e5             	mov    rbp,rsp
  f64d20:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f64d24:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  f64d29:	74 47                	je     f64d72
  f64d2b:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d2f:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  f64d33:	eb 2d                	jmp    f64d62
  f64d35:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d39:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d3c:	3c 40                	cmp    al,0x40
  f64d3e:	7e 1d                	jle    f64d5d
  f64d40:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d44:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d47:	3c 5a                	cmp    al,0x5a
  f64d49:	7f 12                	jg     f64d5d
  f64d4b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d4f:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d52:	83 c0 20             	add    eax,0x20
  f64d55:	89 c2                	mov    edx,eax
  f64d57:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d5b:	88 10                	mov    BYTE PTR [rax],dl
  f64d5d:	48 83 45 f8 01       	add    QWORD PTR [rbp-0x8],0x1
  f64d62:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f64d66:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f64d69:	84 c0                	test   al,al
  f64d6b:	0f 95 c0             	setne  al
  f64d6e:	84 c0                	test   al,al
  f64d70:	75 c3                	jne    f64d35
  f64d72:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f64d76:	c9                   	leave
  f64d77:	c3                   	ret

; package guarded path prefix plus downstream lookup boundary [0xf5e850,0xf5e8e8)
  f5e850:	55                   	push   rbp
  f5e851:	48 89 e5             	mov    rbp,rsp
  f5e854:	48 81 ec 30 01 00 00 	sub    rsp,0x130
  f5e85b:	48 89 bd e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rdi
  f5e862:	48 89 b5 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rsi
  f5e869:	48 89 95 d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rdx
  f5e870:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  f5e877:	48 83 bd e0 fe ff ff 	cmp    QWORD PTR [rbp-0x120],0x0
  f5e87e:	00 
  f5e87f:	74 62                	je     f5e8e3
  f5e881:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  f5e888:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f5e88b:	84 c0                	test   al,al
  f5e88d:	74 54                	je     f5e8e3
  f5e88f:	c6 85 f0 fe ff ff 2f 	mov    BYTE PTR [rbp-0x110],0x2f
  f5e896:	48 8b 85 e0 fe ff ff 	mov    rax,QWORD PTR [rbp-0x120]
  f5e89d:	48 8d 95 f0 fe ff ff 	lea    rdx,[rbp-0x110]
  f5e8a4:	48 83 c2 01          	add    rdx,0x1
  f5e8a8:	48 89 c6             	mov    rsi,rax
  f5e8ab:	48 89 d7             	mov    rdi,rdx
  f5e8ae:	e8 df 79 ff ff       	call   f56292
  f5e8b3:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  f5e8ba:	48 89 c7             	mov    rdi,rax
  f5e8bd:	e8 49 7f ff ff       	call   f5680b
  f5e8c2:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f5e8c5:	48 8b 95 d8 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x128]
  f5e8cc:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  f5e8cf:	48 8b 85 e8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x118]
  f5e8d6:	89 ce                	mov    esi,ecx
  f5e8d8:	48 89 c7             	mov    rdi,rax
  f5e8db:	e8 fe fe ff ff       	call   f5e7de
  f5e8e0:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  f5e8e3:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  f5e8e6:	c9                   	leave
  f5e8e7:	c3                   	ret

; loose open resolver and later slash normalization [0xf8100a,0xf81057)
  f8100a:	48 8b 95 d0 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x130]
  f81011:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f81018:	48 89 d6             	mov    rsi,rdx
  f8101b:	48 89 c7             	mov    rdi,rax
  f8101e:	e8 bc 50 fd ff       	call   f560df
  f81023:	48 8d 85 e0 fe ff ff 	lea    rax,[rbp-0x120]
  f8102a:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  f8102e:	eb 17                	jmp    f81047
  f81030:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f81034:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f81037:	3c 5c                	cmp    al,0x5c
  f81039:	75 07                	jne    f81042
  f8103b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8103f:	c6 00 2f             	mov    BYTE PTR [rax],0x2f
  f81042:	48 83 45 f0 01       	add    QWORD PTR [rbp-0x10],0x1
  f81047:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f8104b:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  f8104e:	84 c0                	test   al,al
  f81050:	0f 95 c0             	setne  al
  f81053:	84 c0                	test   al,al
  f81055:	75 d9                	jne    f81030

; world caller path context [0x6daa0f,0x6daa1e)
  6daa0f:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6daa16:	48 89 c7             	mov    rdi,rax
  6daa19:	e8 85 b5 87 00       	call   f55fa3
