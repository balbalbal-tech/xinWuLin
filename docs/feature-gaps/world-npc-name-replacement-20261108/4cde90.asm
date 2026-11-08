  4cde90:	55                   	push   rbp
  4cde91:	48 89 e5             	mov    rbp,rsp
  4cde94:	41 54                	push   r12
  4cde96:	53                   	push   rbx
  4cde97:	48 83 ec 30          	sub    rsp,0x30
  4cde9b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  4cde9f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4cdea3:	c7 80 c0 39 06 00 00 	mov    DWORD PTR [rax+0x639c0],0x0
  4cdeaa:	00 00 00
  4cdead:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdeb1:	48 89 c7             	mov    rdi,rax
  4cdeb4:	e8 45 cc fe ff       	call   4baafe
  4cdeb9:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdebd:	48 89 c7             	mov    rdi,rax
  4cdec0:	e8 39 cc fe ff       	call   4baafe
  4cdec5:	ba 00 00 00 00       	mov    edx,0x0
  4cdeca:	be 00 00 00 00       	mov    esi,0x0
  4cdecf:	48 8d 3d fa 3d e9 00 	lea    rdi,[rip+0xe93dfa]        # 1361cd0
  4cded6:	e8 f9 c1 a8 00       	call   f5a0d4
  4cdedb:	48 89 c2             	mov    rdx,rax
  4cdede:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdee2:	48 89 d6             	mov    rsi,rdx
  4cdee5:	48 89 c7             	mov    rdi,rax
  4cdee8:	e8 e1 cb fe ff       	call   4baace
  4cdeed:	ba 00 00 00 00       	mov    edx,0x0
  4cdef2:	be 00 00 00 00       	mov    esi,0x0
  4cdef7:	48 8d 3d fa 3d e9 00 	lea    rdi,[rip+0xe93dfa]        # 1361cf8
  4cdefe:	e8 d1 c1 a8 00       	call   f5a0d4
  4cdf03:	48 89 c2             	mov    rdx,rax
  4cdf06:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf0a:	48 89 d6             	mov    rsi,rdx
  4cdf0d:	48 89 c7             	mov    rdi,rax
  4cdf10:	e8 b9 cb fe ff       	call   4baace
  4cdf15:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdf19:	48 89 c7             	mov    rdi,rax
  4cdf1c:	e8 0d cc fe ff       	call   4bab2e
  4cdf21:	83 f0 01             	xor    eax,0x1
  4cdf24:	84 c0                	test   al,al
  4cdf26:	75 13                	jne    4cdf3b
  4cdf28:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf2c:	48 89 c7             	mov    rdi,rax
  4cdf2f:	e8 fa cb fe ff       	call   4bab2e
  4cdf34:	83 f0 01             	xor    eax,0x1
  4cdf37:	84 c0                	test   al,al
  4cdf39:	74 07                	je     4cdf42
  4cdf3b:	b8 01 00 00 00       	mov    eax,0x1
  4cdf40:	eb 05                	jmp    4cdf47
  4cdf42:	b8 00 00 00 00       	mov    eax,0x0
  4cdf47:	84 c0                	test   al,al
  4cdf49:	74 0a                	je     4cdf55
  4cdf4b:	bb 00 00 00 00       	mov    ebx,0x0
  4cdf50:	e9 bd 02 00 00       	jmp    4ce212
  4cdf55:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdf59:	48 89 c7             	mov    rdi,rax
  4cdf5c:	e8 e5 cb fe ff       	call   4bab46
  4cdf61:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdf64:	48 83 c2 28          	add    rdx,0x28
  4cdf68:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdf6b:	48 89 c7             	mov    rdi,rax
  4cdf6e:	ff d2                	call   rdx
  4cdf70:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4cdf73:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf77:	48 89 c7             	mov    rdi,rax
  4cdf7a:	e8 c7 cb fe ff       	call   4bab46
  4cdf7f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdf82:	48 83 c2 28          	add    rdx,0x28
  4cdf86:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdf89:	48 89 c7             	mov    rdi,rax
  4cdf8c:	ff d2                	call   rdx
  4cdf8e:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  4cdf91:	0f 9c c0             	setl   al
  4cdf94:	84 c0                	test   al,al
  4cdf96:	74 1e                	je     4cdfb6
  4cdf98:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4cdf9c:	48 89 c7             	mov    rdi,rax
  4cdf9f:	e8 a2 cb fe ff       	call   4bab46
  4cdfa4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  4cdfa7:	48 83 c2 28          	add    rdx,0x28
  4cdfab:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  4cdfae:	48 89 c7             	mov    rdi,rax
  4cdfb1:	ff d2                	call   rdx
  4cdfb3:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  4cdfb6:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4cdfbd:	e9 19 02 00 00       	jmp    4ce1db
  4cdfc2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4cdfc6:	48 89 c7             	mov    rdi,rax
  4cdfc9:	e8 78 cb fe ff       	call   4bab46
  4cdfce:	48 89 c3             	mov    rbx,rax
  4cdfd1:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4cdfd4:	48 83 c0 38          	add    rax,0x38
  4cdfd8:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4cdfdb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4cdfde:	48 98                	cdqe
  4cdfe0:	48 c1 e0 03          	shl    rax,0x3
  4cdfe4:	48 89 c2             	mov    rdx,rax
  4cdfe7:	48 c1 e2 04          	shl    rdx,0x4
  4cdfeb:	48 01 d0             	add    rax,rdx
  4cdfee:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4cdff2:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4cdff6:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4cdff9:	83 c0 02             	add    eax,0x2
  4cdffc:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce002:	49 89 d0             	mov    r8,rdx
  4ce005:	48 8d 0d 13 3d e9 00 	lea    rcx,[rip+0xe93d13]        # 1361d1f
  4ce00c:	ba 01 00 00 00       	mov    edx,0x1
  4ce011:	89 c6                	mov    esi,eax
  4ce013:	48 89 df             	mov    rdi,rbx
  4ce016:	41 ff d2             	call   r10
  4ce019:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce01d:	48 89 c7             	mov    rdi,rax
  4ce020:	e8 21 cb fe ff       	call   4bab46
  4ce025:	48 89 c3             	mov    rbx,rax
  4ce028:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce02b:	48 83 c0 38          	add    rax,0x38
  4ce02f:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce032:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce035:	48 98                	cdqe
  4ce037:	48 c1 e0 03          	shl    rax,0x3
  4ce03b:	48 89 c2             	mov    rdx,rax
  4ce03e:	48 c1 e2 04          	shl    rdx,0x4
  4ce042:	48 01 d0             	add    rax,rdx
  4ce045:	48 83 c0 20          	add    rax,0x20
  4ce049:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce04d:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce051:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce054:	83 c0 02             	add    eax,0x2
  4ce057:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce05d:	49 89 d0             	mov    r8,rdx
  4ce060:	48 8d 0d b8 3c e9 00 	lea    rcx,[rip+0xe93cb8]        # 1361d1f
  4ce067:	ba 02 00 00 00       	mov    edx,0x2
  4ce06c:	89 c6                	mov    esi,eax
  4ce06e:	48 89 df             	mov    rdi,rbx
  4ce071:	41 ff d2             	call   r10
  4ce074:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce078:	48 89 c7             	mov    rdi,rax
  4ce07b:	e8 c6 ca fe ff       	call   4bab46
  4ce080:	48 89 c3             	mov    rbx,rax
  4ce083:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce086:	48 83 c0 38          	add    rax,0x38
  4ce08a:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce08d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce090:	48 98                	cdqe
  4ce092:	48 c1 e0 03          	shl    rax,0x3
  4ce096:	48 89 c2             	mov    rdx,rax
  4ce099:	48 c1 e2 04          	shl    rdx,0x4
  4ce09d:	48 01 d0             	add    rax,rdx
  4ce0a0:	48 83 c0 40          	add    rax,0x40
  4ce0a4:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce0a8:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce0ac:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce0af:	83 c0 02             	add    eax,0x2
  4ce0b2:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce0b8:	49 89 d0             	mov    r8,rdx
  4ce0bb:	48 8d 0d 5d 3c e9 00 	lea    rcx,[rip+0xe93c5d]        # 1361d1f
  4ce0c2:	ba 01 00 00 00       	mov    edx,0x1
  4ce0c7:	89 c6                	mov    esi,eax
  4ce0c9:	48 89 df             	mov    rdi,rbx
  4ce0cc:	41 ff d2             	call   r10
  4ce0cf:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce0d3:	48 89 c7             	mov    rdi,rax
  4ce0d6:	e8 6b ca fe ff       	call   4bab46
  4ce0db:	48 89 c3             	mov    rbx,rax
  4ce0de:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  4ce0e1:	48 83 c0 38          	add    rax,0x38
  4ce0e5:	4c 8b 10             	mov    r10,QWORD PTR [rax]
  4ce0e8:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce0eb:	48 98                	cdqe
  4ce0ed:	48 c1 e0 03          	shl    rax,0x3
  4ce0f1:	48 89 c2             	mov    rdx,rax
  4ce0f4:	48 c1 e2 04          	shl    rdx,0x4
  4ce0f8:	48 01 d0             	add    rax,rdx
  4ce0fb:	48 83 c0 60          	add    rax,0x60
  4ce0ff:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce103:	48 8d 50 08          	lea    rdx,[rax+0x8]
  4ce107:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce10a:	83 c0 02             	add    eax,0x2
  4ce10d:	41 b9 20 00 00 00    	mov    r9d,0x20
  4ce113:	49 89 d0             	mov    r8,rdx
  4ce116:	48 8d 0d 02 3c e9 00 	lea    rcx,[rip+0xe93c02]        # 1361d1f
  4ce11d:	ba 02 00 00 00       	mov    edx,0x2
  4ce122:	89 c6                	mov    esi,eax
  4ce124:	48 89 df             	mov    rdi,rbx
  4ce127:	41 ff d2             	call   r10
  4ce12a:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  4ce12d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce130:	48 98                	cdqe
  4ce132:	48 c1 e0 03          	shl    rax,0x3
  4ce136:	48 89 c2             	mov    rdx,rax
  4ce139:	48 c1 e2 04          	shl    rdx,0x4
  4ce13d:	48 01 d0             	add    rax,rdx
  4ce140:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce144:	48 83 c0 08          	add    rax,0x8
  4ce148:	48 89 c7             	mov    rdi,rax
  4ce14b:	e8 1f 86 a8 00       	call   f5676f
  4ce150:	89 c2                	mov    edx,eax
  4ce152:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4ce156:	48 63 c3             	movsxd rax,ebx
  4ce159:	48 c1 e0 03          	shl    rax,0x3
  4ce15d:	48 89 c3             	mov    rbx,rax
  4ce160:	48 c1 e3 04          	shl    rbx,0x4
  4ce164:	48 01 d8             	add    rax,rbx
  4ce167:	89 14 08             	mov    DWORD PTR [rax+rcx*1],edx
  4ce16a:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  4ce16d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  4ce170:	48 98                	cdqe
  4ce172:	48 c1 e0 03          	shl    rax,0x3
  4ce176:	48 89 c2             	mov    rdx,rax
  4ce179:	48 c1 e2 04          	shl    rdx,0x4
  4ce17d:	48 01 d0             	add    rax,rdx
  4ce180:	48 83 c0 20          	add    rax,0x20
  4ce184:	48 03 45 c8          	add    rax,QWORD PTR [rbp-0x38]
  4ce188:	48 83 c0 08          	add    rax,0x8
  4ce18c:	48 89 c7             	mov    rdi,rax
  4ce18f:	e8 db 85 a8 00       	call   f5676f
  4ce194:	89 c2                	mov    edx,eax
  4ce196:	48 8b 4d c8          	mov    rcx,QWORD PTR [rbp-0x38]
  4ce19a:	48 63 c3             	movsxd rax,ebx
  4ce19d:	48 c1 e0 03          	shl    rax,0x3
  4ce1a1:	48 89 c3             	mov    rbx,rax
  4ce1a4:	48 c1 e3 04          	shl    rbx,0x4
  4ce1a8:	48 01 d8             	add    rax,rbx
  4ce1ab:	89 54 08 04          	mov    DWORD PTR [rax+rcx*1+0x4],edx
  4ce1af:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1b3:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce1b9:	8d 50 01             	lea    edx,[rax+0x1]
  4ce1bc:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1c0:	89 90 c0 39 06 00    	mov    DWORD PTR [rax+0x639c0],edx
  4ce1c6:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4ce1ca:	8b 80 c0 39 06 00    	mov    eax,DWORD PTR [rax+0x639c0]
  4ce1d0:	3d b8 0b 00 00       	cmp    eax,0xbb8
  4ce1d5:	7f 1a                	jg     4ce1f1
  4ce1d7:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4ce1db:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4ce1de:	83 e8 01             	sub    eax,0x1
  4ce1e1:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  4ce1e4:	0f 9f c0             	setg   al
  4ce1e7:	84 c0                	test   al,al
  4ce1e9:	0f 85 d3 fd ff ff    	jne    4cdfc2
  4ce1ef:	eb 01                	jmp    4ce1f2
  4ce1f1:	90                   	nop
  4ce1f2:	bb 01 00 00 00       	mov    ebx,0x1
  4ce1f7:	eb 19                	jmp    4ce212
  4ce1f9:	89 d3                	mov    ebx,edx
  4ce1fb:	49 89 c4             	mov    r12,rax
  4ce1fe:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce202:	48 89 c7             	mov    rdi,rax
  4ce205:	e8 0a c9 fe ff       	call   4bab14
  4ce20a:	4c 89 e0             	mov    rax,r12
  4ce20d:	48 63 d3             	movsxd rdx,ebx
  4ce210:	eb 0e                	jmp    4ce220
  4ce212:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  4ce216:	48 89 c7             	mov    rdi,rax
  4ce219:	e8 f6 c8 fe ff       	call   4bab14
  4ce21e:	eb 1f                	jmp    4ce23f
  4ce220:	89 d3                	mov    ebx,edx
  4ce222:	49 89 c4             	mov    r12,rax
  4ce225:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce229:	48 89 c7             	mov    rdi,rax
  4ce22c:	e8 e3 c8 fe ff       	call   4bab14
  4ce231:	4c 89 e0             	mov    rax,r12
  4ce234:	48 63 d3             	movsxd rdx,ebx
  4ce237:	48 89 c7             	mov    rdi,rax
  4ce23a:	e8 e9 d5 f7 ff       	call   44b828
  4ce23f:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  4ce243:	48 89 c7             	mov    rdi,rax
  4ce246:	e8 c9 c8 fe ff       	call   4bab14
  4ce24b:	89 d8                	mov    eax,ebx
  4ce24d:	48 83 c4 30          	add    rsp,0x30
  4ce251:	5b                   	pop    rbx
  4ce252:	41 5c                	pop    r12
  4ce254:	c9                   	leave
  4ce255:	c3                   	ret
