  95599e:	55                   	push   rbp
  95599f:	48 89 e5             	mov    rbp,rsp
  9559a2:	48 83 ec 10          	sub    rsp,0x10
  9559a6:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  9559aa:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  9559ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9559b2:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  9559b6:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  9559b9:	48 89 08             	mov    QWORD PTR [rax],rcx
  9559bc:	48 8b 4a 08          	mov    rcx,QWORD PTR [rdx+0x8]
  9559c0:	48 89 48 08          	mov    QWORD PTR [rax+0x8],rcx
  9559c4:	48 8b 4a 10          	mov    rcx,QWORD PTR [rdx+0x10]
  9559c8:	48 89 48 10          	mov    QWORD PTR [rax+0x10],rcx
  9559cc:	48 8b 52 18          	mov    rdx,QWORD PTR [rdx+0x18]
  9559d0:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  9559d4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9559d8:	0f b6 50 20          	movzx  edx,BYTE PTR [rax+0x20]
  9559dc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9559e0:	88 50 20             	mov    BYTE PTR [rax+0x20],dl
  9559e3:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9559e7:	8b 50 24             	mov    edx,DWORD PTR [rax+0x24]
  9559ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  9559ee:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  9559f1:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  9559f5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  9559f9:	48 83 c2 28          	add    rdx,0x28
  9559fd:	48 83 c0 28          	add    rax,0x28
  955a01:	b9 20 00 00 00       	mov    ecx,0x20
  955a06:	48 89 d7             	mov    rdi,rdx
  955a09:	48 89 c6             	mov    rsi,rax
  955a0c:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  955a0f:	48 89 f0             	mov    rax,rsi
  955a12:	48 89 fa             	mov    rdx,rdi
  955a15:	8b 08                	mov    ecx,DWORD PTR [rax]
  955a17:	89 0a                	mov    DWORD PTR [rdx],ecx
  955a19:	48 83 c2 04          	add    rdx,0x4
  955a1d:	48 83 c0 04          	add    rax,0x4
  955a21:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955a25:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955a29:	48 8b 8a 2c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x12c]
  955a30:	48 89 88 2c 01 00 00 	mov    QWORD PTR [rax+0x12c],rcx
  955a37:	48 8b 8a 34 01 00 00 	mov    rcx,QWORD PTR [rdx+0x134]
  955a3e:	48 89 88 34 01 00 00 	mov    QWORD PTR [rax+0x134],rcx
  955a45:	48 8b 8a 3c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x13c]
  955a4c:	48 89 88 3c 01 00 00 	mov    QWORD PTR [rax+0x13c],rcx
  955a53:	48 8b 92 44 01 00 00 	mov    rdx,QWORD PTR [rdx+0x144]
  955a5a:	48 89 90 44 01 00 00 	mov    QWORD PTR [rax+0x144],rdx
  955a61:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955a65:	8b 90 4c 01 00 00    	mov    edx,DWORD PTR [rax+0x14c]
  955a6b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955a6f:	89 90 4c 01 00 00    	mov    DWORD PTR [rax+0x14c],edx
  955a75:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955a79:	0f b6 90 50 01 00 00 	movzx  edx,BYTE PTR [rax+0x150]
  955a80:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955a84:	88 90 50 01 00 00    	mov    BYTE PTR [rax+0x150],dl
  955a8a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955a8e:	0f b6 90 51 01 00 00 	movzx  edx,BYTE PTR [rax+0x151]
  955a95:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955a99:	88 90 51 01 00 00    	mov    BYTE PTR [rax+0x151],dl
  955a9f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955aa3:	0f b6 90 52 01 00 00 	movzx  edx,BYTE PTR [rax+0x152]
  955aaa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955aae:	88 90 52 01 00 00    	mov    BYTE PTR [rax+0x152],dl
  955ab4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955ab8:	0f b7 90 54 01 00 00 	movzx  edx,WORD PTR [rax+0x154]
  955abf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955ac3:	66 89 90 54 01 00 00 	mov    WORD PTR [rax+0x154],dx
  955aca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955ace:	0f b7 90 56 01 00 00 	movzx  edx,WORD PTR [rax+0x156]
  955ad5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955ad9:	66 89 90 56 01 00 00 	mov    WORD PTR [rax+0x156],dx
  955ae0:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955ae4:	0f b7 90 58 01 00 00 	movzx  edx,WORD PTR [rax+0x158]
  955aeb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955aef:	66 89 90 58 01 00 00 	mov    WORD PTR [rax+0x158],dx
  955af6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955afa:	8b 90 5c 01 00 00    	mov    edx,DWORD PTR [rax+0x15c]
  955b00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b04:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  955b0a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b0e:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  955b14:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b18:	89 90 60 01 00 00    	mov    DWORD PTR [rax+0x160],edx
  955b1e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b22:	0f b7 90 64 01 00 00 	movzx  edx,WORD PTR [rax+0x164]
  955b29:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b2d:	66 89 90 64 01 00 00 	mov    WORD PTR [rax+0x164],dx
  955b34:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b38:	0f b7 90 66 01 00 00 	movzx  edx,WORD PTR [rax+0x166]
  955b3f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b43:	66 89 90 66 01 00 00 	mov    WORD PTR [rax+0x166],dx
  955b4a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b4e:	8b 90 68 01 00 00    	mov    edx,DWORD PTR [rax+0x168]
  955b54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b58:	89 90 68 01 00 00    	mov    DWORD PTR [rax+0x168],edx
  955b5e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b62:	8b 90 6c 01 00 00    	mov    edx,DWORD PTR [rax+0x16c]
  955b68:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b6c:	89 90 6c 01 00 00    	mov    DWORD PTR [rax+0x16c],edx
  955b72:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b76:	0f b7 90 70 01 00 00 	movzx  edx,WORD PTR [rax+0x170]
  955b7d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b81:	66 89 90 70 01 00 00 	mov    WORD PTR [rax+0x170],dx
  955b88:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955b8c:	0f b7 90 72 01 00 00 	movzx  edx,WORD PTR [rax+0x172]
  955b93:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955b97:	66 89 90 72 01 00 00 	mov    WORD PTR [rax+0x172],dx
  955b9e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955ba2:	0f b7 90 74 01 00 00 	movzx  edx,WORD PTR [rax+0x174]
  955ba9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955bad:	66 89 90 74 01 00 00 	mov    WORD PTR [rax+0x174],dx
  955bb4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955bb8:	0f b7 90 76 01 00 00 	movzx  edx,WORD PTR [rax+0x176]
  955bbf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955bc3:	66 89 90 76 01 00 00 	mov    WORD PTR [rax+0x176],dx
  955bca:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955bce:	48 8d 90 78 01 00 00 	lea    rdx,[rax+0x178]
  955bd5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955bd9:	48 05 78 01 00 00    	add    rax,0x178
  955bdf:	48 89 d6             	mov    rsi,rdx
  955be2:	48 89 c7             	mov    rdi,rax
  955be5:	e8 b0 00 00 00       	call   955c9a
  955bea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955bee:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955bf2:	48 8b 92 90 01 00 00 	mov    rdx,QWORD PTR [rdx+0x190]
  955bf9:	48 89 90 90 01 00 00 	mov    QWORD PTR [rax+0x190],rdx
  955c00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c04:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955c08:	48 8b 92 98 01 00 00 	mov    rdx,QWORD PTR [rdx+0x198]
  955c0f:	48 89 90 98 01 00 00 	mov    QWORD PTR [rax+0x198],rdx
  955c16:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c1a:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  955c1e:	8b 92 a0 01 00 00    	mov    edx,DWORD PTR [rdx+0x1a0]
  955c24:	89 90 a0 01 00 00    	mov    DWORD PTR [rax+0x1a0],edx
  955c2a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955c2e:	8b 90 a4 01 00 00    	mov    edx,DWORD PTR [rax+0x1a4]
  955c34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c38:	89 90 a4 01 00 00    	mov    DWORD PTR [rax+0x1a4],edx
  955c3e:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955c42:	8b 90 a8 01 00 00    	mov    edx,DWORD PTR [rax+0x1a8]
  955c48:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c4c:	89 90 a8 01 00 00    	mov    DWORD PTR [rax+0x1a8],edx
  955c52:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955c56:	8b 90 ac 01 00 00    	mov    edx,DWORD PTR [rax+0x1ac]
  955c5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c60:	89 90 ac 01 00 00    	mov    DWORD PTR [rax+0x1ac],edx
  955c66:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  955c6a:	8b 90 b0 01 00 00    	mov    edx,DWORD PTR [rax+0x1b0]
  955c70:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c74:	89 90 b0 01 00 00    	mov    DWORD PTR [rax+0x1b0],edx
  955c7a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  955c7e:	c9                   	leave
  955c7f:	c3                   	ret
