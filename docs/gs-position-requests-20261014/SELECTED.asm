# Selected source-byte-verified ASM. Omitted ranges are not represented as full functions.

# [0x66383c, 0x66385d) from original function/slice 0x66383c
  66383c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663840:	48 8b 15 21 88 82 01 	mov    rdx,QWORD PTR [rip+0x1828821]        # 1e8c068 <_ZN16KProtocolProcess18C2S_QueryPlayerPosEiPhi@@Base+0x1820720>
  663847:	48 89 90 f0 05 00 00 	mov    QWORD PTR [rax+0x5f0],rdx
  66384e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663852:	48 c7 80 f8 05 00 00 	mov    QWORD PTR [rax+0x5f8],0x0
  663859:	00 00 00 00 

# [0x663965, 0x663986) from original function/slice 0x663965
  663965:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  663969:	48 8b 15 f8 6b 82 01 	mov    rdx,QWORD PTR [rip+0x1826bf8]        # 1e8a568 <_ZN16KProtocolProcess16C2S_Sync_RequireEiPhi@@Base+0x181e6f6>
  663970:	48 89 90 60 06 00 00 	mov    QWORD PTR [rax+0x660],rdx
  663977:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66397b:	48 c7 80 68 06 00 00 	mov    QWORD PTR [rax+0x668],0x0
  663982:	00 00 00 00 

# [0x66be72, 0x66bf75) from original function/slice 0x66be72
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

# [0x66b948, 0x66b9d1) from original function/slice 0x66b948
  66b948:	55                   	push   rbp
  66b949:	48 89 e5             	mov    rbp,rsp
  66b94c:	48 83 ec 30          	sub    rsp,0x30
  66b950:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  66b954:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  66b957:	48 89 55 d8          	mov    QWORD PTR [rbp-0x28],rdx
  66b95b:	89 4d d4             	mov    DWORD PTR [rbp-0x2c],ecx
  66b95e:	48 8b 05 63 2b 82 01 	mov    rax,QWORD PTR [rip+0x1822b63]        # 1e8e4c8
  66b965:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  66b96c:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  66b96f:	89 d6                	mov    esi,edx
  66b971:	48 89 c7             	mov    rdi,rax
  66b974:	e8 c3 95 e6 ff       	call   4d4f3c
  66b979:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  66b97d:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  66b982:	74 1d                	je     66b9a1
  66b984:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66b988:	48 05 e0 71 08 00    	add    rax,0x871e0
  66b98e:	48 89 c7             	mov    rdi,rax
  66b991:	e8 28 87 fb ff       	call   6240be
  66b996:	85 c0                	test   eax,eax
  66b998:	74 07                	je     66b9a1
  66b99a:	b8 01 00 00 00       	mov    eax,0x1
  66b99f:	eb 05                	jmp    66b9a6
  66b9a1:	b8 00 00 00 00       	mov    eax,0x0
  66b9a6:	84 c0                	test   al,al
  66b9a8:	74 25                	je     66b9cf
  66b9aa:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  66b9ae:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  66b9b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  66b9b6:	48 8d 50 01          	lea    rdx,[rax+0x1]
  66b9ba:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  66b9be:	48 05 e0 71 08 00    	add    rax,0x871e0
  66b9c4:	48 89 d6             	mov    rsi,rdx
  66b9c7:	48 89 c7             	mov    rdi,rax
  66b9ca:	e8 9b 87 fb ff       	call   62416a
  66b9cf:	c9                   	leave
  66b9d0:	c3                   	ret

# [0xc3a95a, 0xc3a98d) from original function/slice 0xc3a95a
  c3a95a:	55                   	push   rbp
  c3a95b:	48 89 e5             	mov    rbp,rsp
  c3a95e:	48 83 ec 10          	sub    rsp,0x10
  c3a962:	89 7d fc             	mov    DWORD PTR [rbp-0x4],edi
  c3a965:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  c3a969:	48 8d 45 fc          	lea    rax,[rbp-0x4]
  c3a96d:	48 89 c6             	mov    rsi,rax
  c3a970:	48 8b 05 b9 02 25 01 	mov    rax,QWORD PTR [rip+0x12502b9]        # 1e8ac30
  c3a977:	48 89 c7             	mov    rdi,rax
  c3a97a:	e8 83 0d 00 00       	call   c3b702
  c3a97f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  c3a983:	48 89 10             	mov    QWORD PTR [rax],rdx
  c3a986:	b8 01 00 00 00       	mov    eax,0x1
  c3a98b:	c9                   	leave
  c3a98c:	c3                   	ret

# [0xc3aa1c, 0xc3aa84) from original function/slice 0xc3aa1c
  c3aa1c:	55                   	push   rbp
  c3aa1d:	48 89 e5             	mov    rbp,rsp
  c3aa20:	48 83 ec 30          	sub    rsp,0x30
  c3aa24:	89 7d dc             	mov    DWORD PTR [rbp-0x24],edi
  c3aa27:	48 8d 45 dc          	lea    rax,[rbp-0x24]
  c3aa2b:	48 89 c6             	mov    rsi,rax
  c3aa2e:	48 8b 05 fb 01 25 01 	mov    rax,QWORD PTR [rip+0x12501fb]        # 1e8ac30
  c3aa35:	48 89 c7             	mov    rdi,rax
  c3aa38:	e8 ad 0d 00 00       	call   c3b7ea
  c3aa3d:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  c3aa41:	48 8b 05 e8 01 25 01 	mov    rax,QWORD PTR [rip+0x12501e8]        # 1e8ac30
  c3aa48:	48 89 c7             	mov    rdi,rax
  c3aa4b:	e8 c0 0d 00 00       	call   c3b810
  c3aa50:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  c3aa54:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  c3aa58:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3aa5c:	48 89 d6             	mov    rsi,rdx
  c3aa5f:	48 89 c7             	mov    rdi,rax
  c3aa62:	e8 c3 0d 00 00       	call   c3b82a
  c3aa67:	84 c0                	test   al,al
  c3aa69:	74 07                	je     c3aa72
  c3aa6b:	b8 00 00 00 00       	mov    eax,0x0
  c3aa70:	eb 10                	jmp    c3aa82
  c3aa72:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3aa76:	48 89 c7             	mov    rdi,rax
  c3aa79:	e8 ce 0d 00 00       	call   c3b84c
  c3aa7e:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  c3aa82:	c9                   	leave
  c3aa83:	c3                   	ret

# [0xf44e6c, 0xf44ee8) from original function/slice 0xf44e6c
  f44e6c:	55                   	push   rbp
  f44e6d:	48 89 e5             	mov    rbp,rsp
  f44e70:	41 55                	push   r13
  f44e72:	41 54                	push   r12
  f44e74:	53                   	push   rbx
  f44e75:	48 83 ec 18          	sub    rsp,0x18
  f44e79:	bf 01 00 00 00       	mov    edi,0x1
  f44e7e:	e8 99 5b cf ff       	call   c3aa1c
  f44e83:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  f44e87:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  f44e8c:	75 4b                	jne    f44ed9
  f44e8e:	bf 68 9a 03 00       	mov    edi,0x39a68
  f44e93:	e8 68 01 41 00       	call   1355000
  f44e98:	48 89 c3             	mov    rbx,rax
  f44e9b:	48 89 d8             	mov    rax,rbx
  f44e9e:	48 89 c7             	mov    rdi,rax
  f44ea1:	e8 9e ee ff ff       	call   f43d44
  f44ea6:	eb 1c                	jmp    f44ec4
  f44ea8:	41 89 d4             	mov    r12d,edx
  f44eab:	49 89 c5             	mov    r13,rax
  f44eae:	48 89 df             	mov    rdi,rbx
  f44eb1:	e8 0a f5 40 00       	call   13543c0
  f44eb6:	4c 89 e8             	mov    rax,r13
  f44eb9:	49 63 d4             	movsxd rdx,r12d
  f44ebc:	48 89 c7             	mov    rdi,rax
  f44ebf:	e8 64 69 50 ff       	call   44b828
  f44ec4:	48 89 5d d8          	mov    QWORD PTR [rbp-0x28],rbx
  f44ec8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f44ecc:	48 89 c6             	mov    rsi,rax
  f44ecf:	bf 01 00 00 00       	mov    edi,0x1
  f44ed4:	e8 81 5a cf ff       	call   c3a95a
  f44ed9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f44edd:	48 83 c4 18          	add    rsp,0x18
  f44ee1:	5b                   	pop    rbx
  f44ee2:	41 5c                	pop    r12
  f44ee4:	41 5d                	pop    r13
  f44ee6:	c9                   	leave
  f44ee7:	c3                   	ret

# [0xf43d57, 0xf43d75) from original function/slice 0xf43d44
  f43d57:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f43d5b:	48 89 c7             	mov    rdi,rax
  f43d5e:	e8 dd 70 00 00       	call   f4ae40
  f43d63:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f43d67:	48 8b 15 b2 7b f4 00 	mov    rdx,QWORD PTR [rip+0xf47bb2]        # 1e8b920
  f43d6e:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f43d72:	48 89 10             	mov    QWORD PTR [rax],rdx

# [0xf4411f, 0xf44162) from original function/slice 0xf440e2
  f4411f:	bf 18 00 00 00       	mov    edi,0x18
  f44124:	e8 d7 0e 41 00       	call   1355000
  f44129:	48 89 c3             	mov    rbx,rax
  f4412c:	48 89 d8             	mov    rax,rbx
  f4412f:	48 8b 4d d0          	mov    rcx,QWORD PTR [rbp-0x30]
  f44133:	ba 01 00 00 00       	mov    edx,0x1
  f44138:	48 89 ce             	mov    rsi,rcx
  f4413b:	48 89 c7             	mov    rdi,rax
  f4413e:	e8 bf 6d 00 00       	call   f4af02
  f44143:	48 89 d8             	mov    rax,rbx
  f44146:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  f4414a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  f4414e:	48 8b 4d e8          	mov    rcx,QWORD PTR [rbp-0x18]
  f44152:	ba ff ff ff ff       	mov    edx,0xffffffff
  f44157:	48 89 ce             	mov    rsi,rcx
  f4415a:	48 89 c7             	mov    rdi,rax
  f4415d:	e8 32 67 cf ff       	call   c3a894

# [0xf4ad86, 0xf4adbc) from original function/slice 0xf4ad86
  f4ad86:	55                   	push   rbp
  f4ad87:	48 89 e5             	mov    rbp,rsp
  f4ad8a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f4ad8e:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f4ad91:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  f4ad94:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4ad98:	48 8b 15 f1 0c f4 00 	mov    rdx,QWORD PTR [rip+0xf40cf1]        # 1e8ba90
  f4ad9f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f4ada3:	48 89 10             	mov    QWORD PTR [rax],rdx
  f4ada6:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4adaa:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  f4adad:	89 50 08             	mov    DWORD PTR [rax+0x8],edx
  f4adb0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4adb4:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  f4adb7:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f4adba:	c9                   	leave
  f4adbb:	c3                   	ret

# [0xf4af02, 0xf4af54) from original function/slice 0xf4af02
  f4af02:	55                   	push   rbp
  f4af03:	48 89 e5             	mov    rbp,rsp
  f4af06:	48 83 ec 20          	sub    rsp,0x20
  f4af0a:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f4af0e:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  f4af12:	89 55 ec             	mov    DWORD PTR [rbp-0x14],edx
  f4af15:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  f4af19:	48 89 c7             	mov    rdi,rax
  f4af1c:	e8 a9 ef 56 ff       	call   4b9eca
  f4af21:	89 c2                	mov    edx,eax
  f4af23:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4af27:	8b 4d ec             	mov    ecx,DWORD PTR [rbp-0x14]
  f4af2a:	89 ce                	mov    esi,ecx
  f4af2c:	48 89 c7             	mov    rdi,rax
  f4af2f:	e8 52 fe ff ff       	call   f4ad86
  f4af34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4af38:	48 8b 15 59 35 f4 00 	mov    rdx,QWORD PTR [rip+0xf43559]        # 1e8e498
  f4af3f:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  f4af43:	48 89 10             	mov    QWORD PTR [rax],rdx
  f4af46:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  f4af4a:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  f4af4e:	48 89 50 10          	mov    QWORD PTR [rax+0x10],rdx
  f4af52:	c9                   	leave
  f4af53:	c3                   	ret

# [0xc3a90c, 0xc3a932) from original function/slice 0xc3a90c
  c3a90c:	55                   	push   rbp
  c3a90d:	48 89 e5             	mov    rbp,rsp
  c3a910:	48 83 ec 10          	sub    rsp,0x10
  c3a914:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  c3a918:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  c3a91b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  c3a91f:	48 8d 50 18          	lea    rdx,[rax+0x18]
  c3a923:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  c3a926:	89 c6                	mov    esi,eax
  c3a928:	48 89 d7             	mov    rdi,rdx
  c3a92b:	e8 b6 05 00 00       	call   c3aee6
  c3a930:	c9                   	leave
  c3a931:	c3                   	ret

# [0xc3aee6, 0xc3af73) from original function/slice 0xc3aee6
  c3aee6:	55                   	push   rbp
  c3aee7:	48 89 e5             	mov    rbp,rsp
  c3aeea:	48 83 ec 30          	sub    rsp,0x30
  c3aeee:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  c3aef2:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  c3aef5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  c3aef9:	48 89 c7             	mov    rdi,rax
  c3aefc:	e8 29 0a 00 00       	call   c3b92a
  c3af01:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  c3af05:	eb 3e                	jmp    c3af45
  c3af07:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3af0b:	48 89 c7             	mov    rdi,rax
  c3af0e:	e8 a3 0a 00 00       	call   c3b9b6
  c3af13:	48 8b 00             	mov    rax,QWORD PTR [rax]
  c3af16:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  c3af19:	3b 45 d4             	cmp    eax,DWORD PTR [rbp-0x2c]
  c3af1c:	0f 94 c0             	sete   al
  c3af1f:	84 c0                	test   al,al
  c3af21:	74 11                	je     c3af34
  c3af23:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3af27:	48 89 c7             	mov    rdi,rax
  c3af2a:	e8 87 0a 00 00       	call   c3b9b6
  c3af2f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  c3af32:	eb 3d                	jmp    c3af71
  c3af34:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3af38:	be 00 00 00 00       	mov    esi,0x0
  c3af3d:	48 89 c7             	mov    rdi,rax
  c3af40:	e8 3b 0a 00 00       	call   c3b980
  c3af45:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  c3af49:	48 89 c7             	mov    rdi,rax
  c3af4c:	e8 f3 09 00 00       	call   c3b944
  c3af51:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  c3af55:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  c3af59:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  c3af5d:	48 89 d6             	mov    rsi,rdx
  c3af60:	48 89 c7             	mov    rdi,rax
  c3af63:	e8 f6 09 00 00       	call   c3b95e
  c3af68:	84 c0                	test   al,al
  c3af6a:	75 9b                	jne    c3af07
  c3af6c:	b8 00 00 00 00       	mov    eax,0x0
  c3af71:	c9                   	leave
  c3af72:	c3                   	ret

# [0xf44f52, 0xf44f66) from original function/slice 0xf44f52
  f44f52:	55                   	push   rbp
  f44f53:	48 89 e5             	mov    rbp,rsp
  f44f56:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  f44f5a:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  f44f5d:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  f44f61:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  f44f64:	c9                   	leave
  f44f65:	c3                   	ret

# [0xf44401, 0xf44436) from original function/slice 0xf443c8
  f44401:	83 bd dc fe ff ff 07 	cmp    DWORD PTR [rbp-0x124],0x7
  f44408:	0f 87 50 04 00 00    	ja     f4485e
  f4440e:	8b 85 dc fe ff ff    	mov    eax,DWORD PTR [rbp-0x124]
  f44414:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  f4441b:	00 
  f4441c:	48 8d 05 45 44 63 00 	lea    rax,[rip+0x634445]        # 1578868
  f44423:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  f44426:	48 63 d0             	movsxd rdx,eax
  f44429:	48 8d 05 38 44 63 00 	lea    rax,[rip+0x634438]        # 1578868
  f44430:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  f44434:	ff e0                	jmp    rax

# [0x6240be, 0x624169) from original function/slice 0x6240be
  6240be:	55                   	push   rbp
  6240bf:	48 89 e5             	mov    rbp,rsp
  6240c2:	48 83 ec 20          	sub    rsp,0x20
  6240c6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6240ca:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6240ce:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6240d1:	48 85 c0             	test   rax,rax
  6240d4:	75 0a                	jne    6240e0
  6240d6:	b8 00 00 00 00       	mov    eax,0x0
  6240db:	e9 87 00 00 00       	jmp    624167
  6240e0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6240e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6240e7:	48 89 c7             	mov    rdi,rax
  6240ea:	e8 63 f3 eb ff       	call   4e3452
  6240ef:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  6240f3:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  6240f8:	75 07                	jne    624101
  6240fa:	b8 00 00 00 00       	mov    eax,0x0
  6240ff:	eb 66                	jmp    624167
  624101:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  624105:	be 00 00 00 00       	mov    esi,0x0
  62410a:	48 89 c7             	mov    rdi,rax
  62410d:	e8 94 fe ff ff       	call   623fa6
  624112:	89 c2                	mov    edx,eax
  624114:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  624118:	48 8b 00             	mov    rax,QWORD PTR [rax]
  62411b:	41 b9 01 00 00 00    	mov    r9d,0x1
  624121:	41 89 d0             	mov    r8d,edx
  624124:	48 8d 0d b5 b9 d7 00 	lea    rcx,[rip+0xd7b9b5]        # 139fae0
  62412b:	48 8d 15 c6 b9 d7 00 	lea    rdx,[rip+0xd7b9c6]        # 139faf8
  624132:	48 89 c6             	mov    rsi,rax
  624135:	48 8b 05 ac 88 86 01 	mov    rax,QWORD PTR [rip+0x18688ac]        # 1e8c9e8
  62413c:	48 89 c7             	mov    rdi,rax
  62413f:	e8 42 db e8 ff       	call   4b1c86
  624144:	85 c0                	test   eax,eax
  624146:	0f 95 c0             	setne  al
  624149:	84 c0                	test   al,al
  62414b:	74 15                	je     624162
  62414d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  624151:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  624157:	85 c0                	test   eax,eax
  624159:	75 07                	jne    624162
  62415b:	b8 00 00 00 00       	mov    eax,0x0
  624160:	eb 05                	jmp    624167
  624162:	b8 01 00 00 00       	mov    eax,0x1
  624167:	c9                   	leave
  624168:	c3                   	ret

# [0x62416a, 0x6242a1) from original function/slice 0x62416a
  62416a:	55                   	push   rbp
  62416b:	48 89 e5             	mov    rbp,rsp
  62416e:	53                   	push   rbx
  62416f:	48 83 ec 48          	sub    rsp,0x48
  624173:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  624177:	48 89 75 b0          	mov    QWORD PTR [rbp-0x50],rsi
  62417b:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  624180:	74 0b                	je     62418d
  624182:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  624186:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  624189:	84 c0                	test   al,al
  62418b:	75 28                	jne    6241b5
  62418d:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  624191:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  624195:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  62419b:	b9 ff ff ff ff       	mov    ecx,0xffffffff
  6241a0:	ba ff ff ff ff       	mov    edx,0xffffffff
  6241a5:	48 89 de             	mov    rsi,rbx
  6241a8:	48 89 c7             	mov    rdi,rax
  6241ab:	e8 f2 00 00 00       	call   6242a2
  6241b0:	e9 e5 00 00 00       	jmp    62429a
  6241b5:	48 8d 55 d4          	lea    rdx,[rbp-0x2c]
  6241b9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6241bd:	48 89 d6             	mov    rsi,rdx
  6241c0:	48 89 c7             	mov    rdi,rax
  6241c3:	e8 de fd ff ff       	call   623fa6
  6241c8:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  6241cb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  6241cf:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6241d2:	41 b9 00 00 00 00    	mov    r9d,0x0
  6241d8:	41 89 d0             	mov    r8d,edx
  6241db:	48 8d 0d 33 b9 d7 00 	lea    rcx,[rip+0xd7b933]        # 139fb15
  6241e2:	48 8d 15 0f b9 d7 00 	lea    rdx,[rip+0xd7b90f]        # 139faf8
  6241e9:	48 89 c6             	mov    rsi,rax
  6241ec:	48 8b 05 f5 87 86 01 	mov    rax,QWORD PTR [rip+0x18687f5]        # 1e8c9e8
  6241f3:	48 89 c7             	mov    rdi,rax
  6241f6:	e8 8b da e8 ff       	call   4b1c86
  6241fb:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6241ff:	48 89 c6             	mov    rsi,rax
  624202:	48 8b 05 bf a2 86 01 	mov    rax,QWORD PTR [rip+0x186a2bf]        # 1e8e4c8
  624209:	48 8d 78 28          	lea    rdi,[rax+0x28]
  62420d:	e8 20 a4 ea ff       	call   4ce632
  624212:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  624216:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  62421b:	74 59                	je     624276
  62421d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  624221:	48 89 c7             	mov    rdi,rax
  624224:	e8 29 f2 eb ff       	call   4e3452
  624229:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  62422d:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  624232:	74 65                	je     624299
  624234:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  624238:	8b 40 70             	mov    eax,DWORD PTR [rax+0x70]
  62423b:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  62423e:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  624242:	48 8d 55 cc          	lea    rdx,[rbp-0x34]
  624246:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  62424a:	48 89 ce             	mov    rsi,rcx
  62424d:	48 89 c7             	mov    rdi,rax
  624250:	e8 35 ba fd ff       	call   5ffc8a
  624255:	8b 75 cc             	mov    esi,DWORD PTR [rbp-0x34]
  624258:	8b 4d d0             	mov    ecx,DWORD PTR [rbp-0x30]
  62425b:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  62425e:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  624262:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  624266:	41 89 f0             	mov    r8d,esi
  624269:	48 89 de             	mov    rsi,rbx
  62426c:	48 89 c7             	mov    rdi,rax
  62426f:	e8 2e 00 00 00       	call   6242a2
  624274:	eb 24                	jmp    62429a
  624276:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  62427a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  62427d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  624281:	48 89 c6             	mov    rsi,rax
  624284:	48 8b 05 5d 87 86 01 	mov    rax,QWORD PTR [rip+0x186875d]        # 1e8c9e8
  62428b:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  624292:	e8 99 d3 02 00       	call   651630
  624297:	eb 01                	jmp    62429a
  624299:	90                   	nop
  62429a:	48 83 c4 48          	add    rsp,0x48
  62429e:	5b                   	pop    rbx
  62429f:	c9                   	leave
  6242a0:	c3                   	ret

# [0x6242a2, 0x6242f9) from original function/slice 0x6242a2
  6242a2:	55                   	push   rbp
  6242a3:	48 89 e5             	mov    rbp,rsp
  6242a6:	53                   	push   rbx
  6242a7:	48 83 ec 28          	sub    rsp,0x28
  6242ab:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  6242af:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  6242b3:	89 55 dc             	mov    DWORD PTR [rbp-0x24],edx
  6242b6:	89 4d d8             	mov    DWORD PTR [rbp-0x28],ecx
  6242b9:	44 89 45 d4          	mov    DWORD PTR [rbp-0x2c],r8d
  6242bd:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6242c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6242c4:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6242ca:	8b 75 d4             	mov    esi,DWORD PTR [rbp-0x2c]
  6242cd:	8b 5d d8             	mov    ebx,DWORD PTR [rbp-0x28]
  6242d0:	8b 4d dc             	mov    ecx,DWORD PTR [rbp-0x24]
  6242d3:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  6242d7:	41 89 f1             	mov    r9d,esi
  6242da:	41 89 d8             	mov    r8d,ebx
  6242dd:	89 c6                	mov    esi,eax
  6242df:	48 8b 05 02 87 86 01 	mov    rax,QWORD PTR [rip+0x1868702]        # 1e8c9e8
  6242e6:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6242ed:	e8 d2 d3 02 00       	call   6516c4
  6242f2:	48 83 c4 28          	add    rsp,0x28
  6242f6:	5b                   	pop    rbx
  6242f7:	c9                   	leave
  6242f8:	c3                   	ret

# [0x6516c4, 0x65176a) from original function/slice 0x6516c4
  6516c4:	55                   	push   rbp
  6516c5:	48 89 e5             	mov    rbp,rsp
  6516c8:	53                   	push   rbx
  6516c9:	48 83 ec 68          	sub    rsp,0x68
  6516cd:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  6516d1:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  6516d4:	48 89 55 a8          	mov    QWORD PTR [rbp-0x58],rdx
  6516d8:	89 4d a4             	mov    DWORD PTR [rbp-0x5c],ecx
  6516db:	44 89 45 a0          	mov    DWORD PTR [rbp-0x60],r8d
  6516df:	44 89 4d 9c          	mov    DWORD PTR [rbp-0x64],r9d
  6516e3:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  6516e7:	78 73                	js     65175c
  6516e9:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  6516ee:	74 6f                	je     65175f
  6516f0:	48 8b 05 d1 cd 83 01 	mov    rax,QWORD PTR [rip+0x183cdd1]        # 1e8e4c8
  6516f7:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  6516fe:	48 85 c0             	test   rax,rax
  651701:	74 5f                	je     651762
  651703:	c6 45 c0 8b          	mov    BYTE PTR [rbp-0x40],0x8b
  651707:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  65170a:	89 45 e1             	mov    DWORD PTR [rbp-0x1f],eax
  65170d:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  651710:	89 45 e5             	mov    DWORD PTR [rbp-0x1b],eax
  651713:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  651716:	89 45 e9             	mov    DWORD PTR [rbp-0x17],eax
  651719:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  65171d:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  651721:	48 8d 4a 01          	lea    rcx,[rdx+0x1]
  651725:	ba 20 00 00 00       	mov    edx,0x20
  65172a:	48 89 c6             	mov    rsi,rax
  65172d:	48 89 cf             	mov    rdi,rcx
  651730:	e8 d3 98 df ff       	call   44b008
  651735:	c6 45 e0 00          	mov    BYTE PTR [rbp-0x20],0x0
  651739:	48 8b 05 88 cd 83 01 	mov    rax,QWORD PTR [rip+0x183cd88]        # 1e8e4c8
  651740:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  651747:	48 8d 5d c0          	lea    rbx,[rbp-0x40]
  65174b:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  65174e:	ba 2d 00 00 00       	mov    edx,0x2d
  651753:	48 89 de             	mov    rsi,rbx
  651756:	89 cf                	mov    edi,ecx
  651758:	ff d0                	call   rax
  65175a:	eb 07                	jmp    651763
  65175c:	90                   	nop
  65175d:	eb 04                	jmp    651763
  65175f:	90                   	nop
  651760:	eb 01                	jmp    651763
  651762:	90                   	nop
  651763:	48 83 c4 68          	add    rsp,0x68
  651767:	5b                   	pop    rbx
  651768:	c9                   	leave
  651769:	c3                   	ret
