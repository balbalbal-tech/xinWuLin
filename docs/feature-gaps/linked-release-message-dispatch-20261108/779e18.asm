  779e18:	55                   	push   rbp
  779e19:	48 89 e5             	mov    rbp,rsp
  779e1c:	41 56                	push   r14
  779e1e:	41 55                	push   r13
  779e20:	41 54                	push   r12
  779e22:	53                   	push   rbx
  779e23:	48 83 ec 50          	sub    rsp,0x50
  779e27:	48 89 7d a8          	mov    QWORD PTR [rbp-0x58],rdi
  779e2b:	89 75 a4             	mov    DWORD PTR [rbp-0x5c],esi
  779e2e:	89 55 a0             	mov    DWORD PTR [rbp-0x60],edx
  779e31:	48 8b 05 90 46 71 01 	mov    rax,QWORD PTR [rip+0x1714690]        # 1e8e4c8
  779e38:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  779e3f:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  779e42:	89 d6                	mov    esi,edx
  779e44:	48 89 c7             	mov    rdi,rax
  779e47:	e8 34 a0 d7 ff       	call   4f3e80
  779e4c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  779e50:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  779e55:	0f 84 4a 03 00 00    	je     77a1a5
  779e5b:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  779e5f:	48 05 c0 05 00 00    	add    rax,0x5c0
  779e65:	48 89 c7             	mov    rdi,rax
  779e68:	e8 3b 85 d7 ff       	call   4f23a8
  779e6d:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  779e71:	e9 7f 01 00 00       	jmp    779ff5
  779e76:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  779e7a:	8b 50 18             	mov    edx,DWORD PTR [rax+0x18]
  779e7d:	48 8b 05 44 46 71 01 	mov    rax,QWORD PTR [rip+0x1714644]        # 1e8e4c8
  779e84:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  779e8b:	89 d6                	mov    esi,edx
  779e8d:	48 89 c7             	mov    rdi,rax
  779e90:	e8 eb 9f d7 ff       	call   4f3e80
  779e95:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  779e99:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  779e9d:	48 89 c7             	mov    rdi,rax
  779ea0:	e8 67 84 d7 ff       	call   4f230c
  779ea5:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  779ea9:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  779eae:	0f 84 40 01 00 00    	je     779ff4
  779eb4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779eb8:	48 8b 80 88 05 00 00 	mov    rax,QWORD PTR [rax+0x588]
  779ebf:	48 85 c0             	test   rax,rax
  779ec2:	74 32                	je     779ef6
  779ec4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779ec8:	48 89 c7             	mov    rdi,rax
  779ecb:	e8 0c 00 d4 ff       	call   4b9edc
  779ed0:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  779ed4:	48 8b 92 88 05 00 00 	mov    rdx,QWORD PTR [rdx+0x588]
  779edb:	48 8d 9a a8 03 00 00 	lea    rbx,[rdx+0x3a8]
  779ee2:	b9 01 00 00 00       	mov    ecx,0x1
  779ee7:	ba 01 00 00 00       	mov    edx,0x1
  779eec:	89 c6                	mov    esi,eax
  779eee:	48 89 df             	mov    rdi,rbx
  779ef1:	e8 5e 97 fe ff       	call   763654
  779ef6:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779efa:	48 8b 80 90 05 00 00 	mov    rax,QWORD PTR [rax+0x590]
  779f01:	48 85 c0             	test   rax,rax
  779f04:	74 5f                	je     779f65
  779f06:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  779f0a:	75 59                	jne    779f65
  779f0c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f10:	be 00 02 00 00       	mov    esi,0x200
  779f15:	48 89 c7             	mov    rdi,rax
  779f18:	e8 ff ff d3 ff       	call   4b9f1c
  779f1d:	85 c0                	test   eax,eax
  779f1f:	0f 95 c0             	setne  al
  779f22:	84 c0                	test   al,al
  779f24:	74 3f                	je     779f65
  779f26:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f2a:	be 00 01 00 00       	mov    esi,0x100
  779f2f:	48 89 c7             	mov    rdi,rax
  779f32:	e8 e5 ff d3 ff       	call   4b9f1c
  779f37:	85 c0                	test   eax,eax
  779f39:	0f 95 c0             	setne  al
  779f3c:	84 c0                	test   al,al
  779f3e:	74 25                	je     779f65
  779f40:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f44:	48 8b 80 90 05 00 00 	mov    rax,QWORD PTR [rax+0x590]
  779f4b:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  779f4f:	48 89 c6             	mov    rsi,rax
  779f52:	48 8b 05 8f 2a 71 01 	mov    rax,QWORD PTR [rip+0x1712a8f]        # 1e8c9e8
  779f59:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  779f60:	e8 51 68 ed ff       	call   6507b6
  779f65:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f69:	48 89 c7             	mov    rdi,rax
  779f6c:	e8 df 2f fd ff       	call   74cf50
  779f71:	85 c0                	test   eax,eax
  779f73:	75 36                	jne    779fab
  779f75:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f79:	48 89 c7             	mov    rdi,rax
  779f7c:	e8 05 30 fd ff       	call   74cf86
  779f81:	85 c0                	test   eax,eax
  779f83:	78 26                	js     779fab
  779f85:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f89:	48 89 c7             	mov    rdi,rax
  779f8c:	e8 f5 2f fd ff       	call   74cf86
  779f91:	83 f8 0e             	cmp    eax,0xe
  779f94:	7f 15                	jg     779fab
  779f96:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779f9a:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  779fa0:	85 c0                	test   eax,eax
  779fa2:	7e 07                	jle    779fab
  779fa4:	b8 01 00 00 00       	mov    eax,0x1
  779fa9:	eb 05                	jmp    779fb0
  779fab:	b8 00 00 00 00       	mov    eax,0x0
  779fb0:	84 c0                	test   al,al
  779fb2:	74 0c                	je     779fc0
  779fb4:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779fb8:	48 89 c7             	mov    rdi,rax
  779fbb:	e8 8e c6 33 00       	call   ab664e
  779fc0:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779fc4:	48 89 c7             	mov    rdi,rax
  779fc7:	e8 8e 0d fd ff       	call   74ad5a
  779fcc:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  779fd0:	48 89 c7             	mov    rdi,rax
  779fd3:	e8 04 ff d3 ff       	call   4b9edc
  779fd8:	89 c2                	mov    edx,eax
  779fda:	48 8b 05 e7 44 71 01 	mov    rax,QWORD PTR [rip+0x17144e7]        # 1e8e4c8
  779fe1:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  779fe8:	89 d6                	mov    esi,edx
  779fea:	48 89 c7             	mov    rdi,rax
  779fed:	e8 2e b5 00 00       	call   785520
  779ff2:	eb 01                	jmp    779ff5
  779ff4:	90                   	nop
  779ff5:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  779ffa:	0f 95 c0             	setne  al
  779ffd:	84 c0                	test   al,al
  779fff:	0f 85 71 fe ff ff    	jne    779e76
  77a005:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a009:	48 8b 80 88 05 00 00 	mov    rax,QWORD PTR [rax+0x588]
  77a010:	48 85 c0             	test   rax,rax
  77a013:	0f 84 9b 00 00 00    	je     77a0b4
  77a019:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a01d:	48 8b 80 88 05 00 00 	mov    rax,QWORD PTR [rax+0x588]
  77a024:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  77a02a:	48 8b 05 97 44 71 01 	mov    rax,QWORD PTR [rip+0x1714497]        # 1e8e4c8
  77a031:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  77a038:	89 d6                	mov    esi,edx
  77a03a:	48 89 c7             	mov    rdi,rax
  77a03d:	e8 ec 13 d4 ff       	call   4bb42e
  77a042:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  77a046:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  77a04b:	74 67                	je     77a0b4
  77a04d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a051:	48 8d 55 b8          	lea    rdx,[rbp-0x48]
  77a055:	48 8d 4d bc          	lea    rcx,[rbp-0x44]
  77a059:	48 89 ce             	mov    rsi,rcx
  77a05c:	48 89 c7             	mov    rdi,rax
  77a05f:	e8 26 5c e8 ff       	call   5ffc8a
  77a064:	8b 5d b8             	mov    ebx,DWORD PTR [rbp-0x48]
  77a067:	44 8b 75 bc          	mov    r14d,DWORD PTR [rbp-0x44]
  77a06b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a06f:	44 8b 68 70          	mov    r13d,DWORD PTR [rax+0x70]
  77a073:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  77a077:	4c 8d a0 ac 00 00 00 	lea    r12,[rax+0xac]
  77a07e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a082:	48 89 c7             	mov    rdi,rax
  77a085:	e8 2c 30 fd ff       	call   74d0b6
  77a08a:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  77a08d:	45 89 f1             	mov    r9d,r14d
  77a090:	45 89 e8             	mov    r8d,r13d
  77a093:	4c 89 e1             	mov    rcx,r12
  77a096:	48 89 c2             	mov    rdx,rax
  77a099:	48 8d 35 98 34 c7 00 	lea    rsi,[rip+0xc73498]        # 13ed538
  77a0a0:	bf 04 00 00 00       	mov    edi,0x4
  77a0a5:	b8 00 00 00 00       	mov    eax,0x0
  77a0aa:	e8 ed 61 7e 00       	call   f6029c
  77a0af:	e9 f1 00 00 00       	jmp    77a1a5
  77a0b4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a0b8:	48 8b 80 90 05 00 00 	mov    rax,QWORD PTR [rax+0x590]
  77a0bf:	48 85 c0             	test   rax,rax
  77a0c2:	74 5f                	je     77a123
  77a0c4:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  77a0c8:	75 59                	jne    77a123
  77a0ca:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a0ce:	be 00 02 00 00       	mov    esi,0x200
  77a0d3:	48 89 c7             	mov    rdi,rax
  77a0d6:	e8 41 fe d3 ff       	call   4b9f1c
  77a0db:	85 c0                	test   eax,eax
  77a0dd:	0f 95 c0             	setne  al
  77a0e0:	84 c0                	test   al,al
  77a0e2:	74 3f                	je     77a123
  77a0e4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a0e8:	be 00 01 00 00       	mov    esi,0x100
  77a0ed:	48 89 c7             	mov    rdi,rax
  77a0f0:	e8 27 fe d3 ff       	call   4b9f1c
  77a0f5:	85 c0                	test   eax,eax
  77a0f7:	0f 95 c0             	setne  al
  77a0fa:	84 c0                	test   al,al
  77a0fc:	74 25                	je     77a123
  77a0fe:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a102:	48 8b 80 90 05 00 00 	mov    rax,QWORD PTR [rax+0x590]
  77a109:	48 8b 55 c0          	mov    rdx,QWORD PTR [rbp-0x40]
  77a10d:	48 89 c6             	mov    rsi,rax
  77a110:	48 8b 05 d1 28 71 01 	mov    rax,QWORD PTR [rip+0x17128d1]        # 1e8c9e8
  77a117:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  77a11e:	e8 93 66 ed ff       	call   6507b6
  77a123:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a127:	48 89 c7             	mov    rdi,rax
  77a12a:	e8 21 2e fd ff       	call   74cf50
  77a12f:	85 c0                	test   eax,eax
  77a131:	75 36                	jne    77a169
  77a133:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a137:	48 89 c7             	mov    rdi,rax
  77a13a:	e8 47 2e fd ff       	call   74cf86
  77a13f:	85 c0                	test   eax,eax
  77a141:	78 26                	js     77a169
  77a143:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a147:	48 89 c7             	mov    rdi,rax
  77a14a:	e8 37 2e fd ff       	call   74cf86
  77a14f:	83 f8 0e             	cmp    eax,0xe
  77a152:	7f 15                	jg     77a169
  77a154:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a158:	8b 80 a4 00 00 00    	mov    eax,DWORD PTR [rax+0xa4]
  77a15e:	85 c0                	test   eax,eax
  77a160:	7e 07                	jle    77a169
  77a162:	b8 01 00 00 00       	mov    eax,0x1
  77a167:	eb 05                	jmp    77a16e
  77a169:	b8 00 00 00 00       	mov    eax,0x0
  77a16e:	84 c0                	test   al,al
  77a170:	74 0c                	je     77a17e
  77a172:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a176:	48 89 c7             	mov    rdi,rax
  77a179:	e8 d0 c4 33 00       	call   ab664e
  77a17e:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  77a182:	48 89 c7             	mov    rdi,rax
  77a185:	e8 d0 0b fd ff       	call   74ad5a
  77a18a:	48 8b 05 37 43 71 01 	mov    rax,QWORD PTR [rip+0x1714337]        # 1e8e4c8
  77a191:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  77a198:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  77a19b:	89 d6                	mov    esi,edx
  77a19d:	48 89 c7             	mov    rdi,rax
  77a1a0:	e8 7b b3 00 00       	call   785520
  77a1a5:	48 83 c4 50          	add    rsp,0x50
  77a1a9:	5b                   	pop    rbx
  77a1aa:	41 5c                	pop    r12
  77a1ac:	41 5d                	pop    r13
  77a1ae:	41 5e                	pop    r14
  77a1b0:	c9                   	leave
  77a1b1:	c3                   	ret
