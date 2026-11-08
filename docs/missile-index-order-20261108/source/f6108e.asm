Static disassembly from verified derived ELF; nearest-symbol annotations removed.

  f6108e:	55                   	push   rbp
  f6108f:	48 89 e5             	mov    rbp,rsp
  f61092:	48 83 ec 20          	sub    rsp,0x20
  f61096:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  f6109a:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  f6109d:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  f610a1:	0f 8e f5 00 00 00    	jle    f6119c
  f610a7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f610ab:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  f610ae:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  f610b1:	0f 8e e5 00 00 00    	jle    f6119c
  f610b7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f610bb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f610be:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f610c1:	48 63 d2             	movsxd rdx,edx
  f610c4:	48 c1 e2 03          	shl    rdx,0x3
  f610c8:	48 01 d0             	add    rax,rdx
  f610cb:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  f610ce:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  f610d1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f610d5:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f610d8:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f610db:	0f 8c da 00 00 00    	jl     f611bb
  f610e1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f610e5:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f610e8:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  f610eb:	0f 84 98 00 00 00    	je     f61189
  f610f1:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f610f5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f610f8:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  f610fb:	48 63 d2             	movsxd rdx,edx
  f610fe:	48 c1 e2 03          	shl    rdx,0x3
  f61102:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61106:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6110a:	48 8b 08             	mov    rcx,QWORD PTR [rax]
  f6110d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61111:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61114:	48 98                	cdqe
  f61116:	48 c1 e0 03          	shl    rax,0x3
  f6111a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  f6111e:	8b 00                	mov    eax,DWORD PTR [rax]
  f61120:	89 02                	mov    DWORD PTR [rdx],eax
  f61122:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61126:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f61129:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6112d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61130:	48 98                	cdqe
  f61132:	48 c1 e0 03          	shl    rax,0x3
  f61136:	48 01 c2             	add    rdx,rax
  f61139:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f6113c:	89 02                	mov    DWORD PTR [rdx],eax
  f6113e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61142:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f61145:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  f61148:	48 63 d2             	movsxd rdx,edx
  f6114b:	48 c1 e2 03          	shl    rdx,0x3
  f6114f:	48 8d 14 10          	lea    rdx,[rax+rdx*1]
  f61153:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61157:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f6115a:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f6115d:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61161:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  f61164:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61168:	48 8b 00             	mov    rax,QWORD PTR [rax]
  f6116b:	8b 4d fc             	mov    ecx,DWORD PTR [rbp-0x4]
  f6116e:	48 63 c9             	movsxd rcx,ecx
  f61171:	48 c1 e1 03          	shl    rcx,0x3
  f61175:	48 01 c8             	add    rax,rcx
  f61178:	8b 00                	mov    eax,DWORD PTR [rax]
  f6117a:	48 98                	cdqe
  f6117c:	48 c1 e0 03          	shl    rax,0x3
  f61180:	48 01 c2             	add    rdx,rax
  f61183:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  f61186:	89 42 04             	mov    DWORD PTR [rdx+0x4],eax
  f61189:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f6118d:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  f61190:	8d 50 ff             	lea    edx,[rax-0x1]
  f61193:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f61197:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  f6119a:	eb 20                	jmp    f611bc
  f6119c:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  f611a0:	8b 50 08             	mov    edx,DWORD PTR [rax+0x8]
  f611a3:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  f611a6:	89 c6                	mov    esi,eax
  f611a8:	48 8d 3d b1 b1 61 00 	lea    rdi,[rip+0x61b1b1]        # 157c360
  f611af:	b8 00 00 00 00       	mov    eax,0x0
  f611b4:	e8 ab dd ff ff       	call   f5ef64
  f611b9:	eb 01                	jmp    f611bc
  f611bb:	90                   	nop
  f611bc:	c9                   	leave
  f611bd:	c3                   	ret
