  905e4a:	55                   	push   rbp
  905e4b:	48 89 e5             	mov    rbp,rsp
  905e4e:	53                   	push   rbx
  905e4f:	48 83 ec 48          	sub    rsp,0x48
  905e53:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  905e57:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  905e5a:	48 8b 05 67 86 58 01 	mov    rax,QWORD PTR [rip+0x1588667]        # 1e8e4c8
  905e61:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  905e68:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  905e6b:	89 d6                	mov    esi,edx
  905e6d:	48 89 c7             	mov    rdi,rax
  905e70:	e8 b9 55 bb ff       	call   4bb42e
  905e75:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  905e79:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  905e7e:	75 0a                	jne    905e8a
  905e80:	b8 00 00 00 00       	mov    eax,0x0
  905e85:	e9 57 02 00 00       	jmp    9060e1
  905e8a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905e8e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  905e94:	85 c0                	test   eax,eax
  905e96:	74 0a                	je     905ea2
  905e98:	b8 00 00 00 00       	mov    eax,0x0
  905e9d:	e9 3f 02 00 00       	jmp    9060e1
  905ea2:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905ea6:	be 00 40 00 00       	mov    esi,0x4000
  905eab:	48 89 c7             	mov    rdi,rax
  905eae:	e8 2f ea bc ff       	call   4d48e2
  905eb3:	85 c0                	test   eax,eax
  905eb5:	0f 95 c0             	setne  al
  905eb8:	84 c0                	test   al,al
  905eba:	74 0a                	je     905ec6
  905ebc:	b8 00 00 00 00       	mov    eax,0x0
  905ec1:	e9 1b 02 00 00       	jmp    9060e1
  905ec6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905eca:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  905ed1:	0f bf d0             	movsx  edx,ax
  905ed4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  905ed8:	89 d6                	mov    esi,edx
  905eda:	48 89 c7             	mov    rdi,rax
  905edd:	e8 06 02 00 00       	call   9060e8
  905ee2:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  905ee5:	83 7d d4 ff          	cmp    DWORD PTR [rbp-0x2c],0xffffffff
  905ee9:	75 0a                	jne    905ef5
  905eeb:	b8 00 00 00 00       	mov    eax,0x0
  905ef0:	e9 ec 01 00 00       	jmp    9060e1
  905ef5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905ef9:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  905efc:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  905eff:	48 8b 05 c2 85 58 01 	mov    rax,QWORD PTR [rip+0x15885c2]        # 1e8e4c8
  905f06:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  905f09:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  905f0c:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905f10:	48 89 c7             	mov    rdi,rax
  905f13:	e8 b6 e9 bc ff       	call   4d48ce
  905f18:	48 8b 15 49 80 58 01 	mov    rdx,QWORD PTR [rip+0x1588049]        # 1e8df68
  905f1f:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  905f22:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  905f25:	48 63 d2             	movsxd rdx,edx
  905f28:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  905f2f:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  905f33:	89 c6                	mov    esi,eax
  905f35:	48 89 d7             	mov    rdi,rdx
  905f38:	e8 97 67 00 00       	call   90c6d4
  905f3d:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  905f40:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  905f43:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  905f47:	48 63 d0             	movsxd rdx,eax
  905f4a:	48 89 d0             	mov    rax,rdx
  905f4d:	48 01 c0             	add    rax,rax
  905f50:	48 01 d0             	add    rax,rdx
  905f53:	48 c1 e0 04          	shl    rax,0x4
  905f57:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  905f5b:	48 83 c0 22          	add    rax,0x22
  905f5f:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  905f63:	0f b7 c0             	movzx  eax,ax
  905f66:	69 c0 38 04 00 00    	imul   eax,eax,0x438
  905f6c:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  905f6f:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  905f73:	7e 1b                	jle    905f90
  905f75:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  905f78:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  905f7b:	89 d1                	mov    ecx,edx
  905f7d:	29 c1                	sub    ecx,eax
  905f7f:	89 c8                	mov    eax,ecx
  905f81:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  905f84:	7d 0a                	jge    905f90
  905f86:	b8 00 00 00 00       	mov    eax,0x0
  905f8b:	e9 51 01 00 00       	jmp    9060e1
  905f90:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905f94:	48 89 c7             	mov    rdi,rax
  905f97:	e8 32 e9 bc ff       	call   4d48ce
  905f9c:	48 8b 15 c5 7f 58 01 	mov    rdx,QWORD PTR [rip+0x1587fc5]        # 1e8df68
  905fa3:	48 8b 0a             	mov    rcx,QWORD PTR [rdx]
  905fa6:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  905fa9:	48 63 d2             	movsxd rdx,edx
  905fac:	48 69 d2 70 0c 00 00 	imul   rdx,rdx,0xc70
  905fb3:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  905fb7:	89 c6                	mov    esi,eax
  905fb9:	48 89 d7             	mov    rdi,rdx
  905fbc:	e8 23 19 cd ff       	call   5d78e4
  905fc1:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  905fc4:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  905fc7:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  905fcb:	48 63 d0             	movsxd rdx,eax
  905fce:	48 89 d0             	mov    rax,rdx
  905fd1:	48 01 c0             	add    rax,rax
  905fd4:	48 01 d0             	add    rax,rdx
  905fd7:	48 c1 e0 04          	shl    rax,0x4
  905fdb:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  905fdf:	48 83 c0 1e          	add    rax,0x1e
  905fe3:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  905fe7:	0f b7 d8             	movzx  ebx,ax
  905fea:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  905fee:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  905ff5:	48 8b 05 6c 7f 58 01 	mov    rax,QWORD PTR [rip+0x1587f6c]        # 1e8df68
  905ffc:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  905fff:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  906002:	48 98                	cdqe
  906004:	48 69 c0 70 0c 00 00 	imul   rax,rax,0xc70
  90600b:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  90600f:	48 89 d6             	mov    rsi,rdx
  906012:	48 89 c7             	mov    rdi,rax
  906015:	e8 38 67 00 00       	call   90c752
  90601a:	89 d9                	mov    ecx,ebx
  90601c:	0f af c8             	imul   ecx,eax
  90601f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  906024:	89 c8                	mov    eax,ecx
  906026:	f7 ea                	imul   edx
  906028:	c1 fa 05             	sar    edx,0x5
  90602b:	89 c8                	mov    eax,ecx
  90602d:	c1 f8 1f             	sar    eax,0x1f
  906030:	89 d1                	mov    ecx,edx
  906032:	29 c1                	sub    ecx,eax
  906034:	89 c8                	mov    eax,ecx
  906036:	83 c0 01             	add    eax,0x1
  906039:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  90603c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  90603f:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  906043:	48 63 d0             	movsxd rdx,eax
  906046:	48 89 d0             	mov    rax,rdx
  906049:	48 01 c0             	add    rax,rax
  90604c:	48 01 d0             	add    rax,rdx
  90604f:	48 c1 e0 04          	shl    rax,0x4
  906053:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  906057:	48 83 c0 20          	add    rax,0x20
  90605b:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  90605f:	0f b7 c0             	movzx  eax,ax
  906062:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  906065:	7d 29                	jge    906090
  906067:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  90606a:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  90606e:	48 63 d0             	movsxd rdx,eax
  906071:	48 89 d0             	mov    rax,rdx
  906074:	48 01 c0             	add    rax,rax
  906077:	48 01 d0             	add    rax,rdx
  90607a:	48 c1 e0 04          	shl    rax,0x4
  90607e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  906082:	48 83 c0 20          	add    rax,0x20
  906086:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  90608a:	0f b7 c0             	movzx  eax,ax
  90608d:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  906090:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  906093:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  906096:	7c 07                	jl     90609f
  906098:	b8 00 00 00 00       	mov    eax,0x0
  90609d:	eb 42                	jmp    9060e1
  90609f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  9060a2:	48 8b 4d b8          	mov    rcx,QWORD PTR [rbp-0x48]
  9060a6:	48 63 d0             	movsxd rdx,eax
  9060a9:	48 89 d0             	mov    rax,rdx
  9060ac:	48 01 c0             	add    rax,rax
  9060af:	48 01 d0             	add    rax,rdx
  9060b2:	48 c1 e0 04          	shl    rax,0x4
  9060b6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  9060ba:	48 83 c0 1c          	add    rax,0x1c
  9060be:	0f b7 40 08          	movzx  eax,WORD PTR [rax+0x8]
  9060c2:	0f b7 c0             	movzx  eax,ax
  9060c5:	89 c7                	mov    edi,eax
  9060c7:	e8 34 e9 bc ff       	call   4d4a00
  9060cc:	85 c0                	test   eax,eax
  9060ce:	0f 95 c0             	setne  al
  9060d1:	84 c0                	test   al,al
  9060d3:	74 07                	je     9060dc
  9060d5:	b8 01 00 00 00       	mov    eax,0x1
  9060da:	eb 05                	jmp    9060e1
  9060dc:	b8 00 00 00 00       	mov    eax,0x0
  9060e1:	48 83 c4 48          	add    rsp,0x48
  9060e5:	5b                   	pop    rbx
  9060e6:	c9                   	leave
  9060e7:	c3                   	ret
