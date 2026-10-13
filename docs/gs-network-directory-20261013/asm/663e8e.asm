
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000663e8e:
  663e8e:	55                   	push   rbp
  663e8f:	48 89 e5             	mov    rbp,rsp
  663e92:	41 55                	push   r13
  663e94:	41 54                	push   r12
  663e96:	53                   	push   rbx
  663e97:	48 81 ec 08 02 00 00 	sub    rsp,0x208
  663e9e:	48 89 bd 18 fe ff ff 	mov    QWORD PTR [rbp-0x1e8],rdi
  663ea5:	89 b5 14 fe ff ff    	mov    DWORD PTR [rbp-0x1ec],esi
  663eab:	48 89 95 08 fe ff ff 	mov    QWORD PTR [rbp-0x1f8],rdx
  663eb2:	89 8d 04 fe ff ff    	mov    DWORD PTR [rbp-0x1fc],ecx
  663eb8:	48 8b 85 08 fe ff ff 	mov    rax,QWORD PTR [rbp-0x1f8]
  663ebf:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  663ec6:	48 8b 05 fb a5 82 01 	mov    rax,QWORD PTR [rip+0x182a5fb]        # 1e8e4c8
  663ecd:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  663ed4:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  663eda:	89 d6                	mov    esi,edx
  663edc:	48 89 c7             	mov    rdi,rax
  663edf:	e8 58 10 e7 ff       	call   4d4f3c
  663ee4:	48 89 85 68 ff ff ff 	mov    QWORD PTR [rbp-0x98],rax
  663eeb:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  663ef2:	00 
  663ef3:	0f 84 d5 09 00 00    	je     6648ce
  663ef9:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  663f00:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  663f06:	48 8b 05 bb a5 82 01 	mov    rax,QWORD PTR [rip+0x182a5bb]        # 1e8e4c8
  663f0d:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  663f14:	89 d6                	mov    esi,edx
  663f16:	48 89 c7             	mov    rdi,rax
  663f19:	e8 10 75 e5 ff       	call   4bb42e
  663f1e:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  663f25:	48 83 bd 70 ff ff ff 	cmp    QWORD PTR [rbp-0x90],0x0
  663f2c:	00 
  663f2d:	0f 84 9e 09 00 00    	je     6648d1
  663f33:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  663f3a:	0f b6 40 01          	movzx  eax,BYTE PTR [rax+0x1]
  663f3e:	0f b6 c0             	movzx  eax,al
  663f41:	83 f8 09             	cmp    eax,0x9
  663f44:	0f 87 29 09 00 00    	ja     664873
  663f4a:	89 c0                	mov    eax,eax
  663f4c:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  663f53:	00 
  663f54:	48 8d 05 79 6a d4 00 	lea    rax,[rip+0xd46a79]        # 13aa9d4
  663f5b:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  663f5e:	48 63 d0             	movsxd rdx,eax
  663f61:	48 8d 05 6c 6a d4 00 	lea    rax,[rip+0xd46a6c]        # 13aa9d4
  663f68:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  663f6c:	ff e0                	jmp    rax
  663f6e:	48 8b 05 53 a5 82 01 	mov    rax,QWORD PTR [rip+0x182a553]        # 1e8e4c8
  663f75:	0f b6 80 da 09 13 00 	movzx  eax,BYTE PTR [rax+0x1309da]
  663f7c:	84 c0                	test   al,al
  663f7e:	0f 84 50 09 00 00    	je     6648d4
  663f84:	bf 00 00 00 00       	mov    edi,0x0
  663f89:	e8 4a 7a de ff       	call   44b9d8
  663f8e:	48 89 85 38 ff ff ff 	mov    QWORD PTR [rbp-0xc8],rax
  663f95:	48 8d 85 38 ff ff ff 	lea    rax,[rbp-0xc8]
  663f9c:	48 89 c7             	mov    rdi,rax
  663f9f:	e8 c4 78 de ff       	call   44b868
  663fa4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  663fa7:	48 89 95 a0 fe ff ff 	mov    QWORD PTR [rbp-0x160],rdx
  663fae:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  663fb2:	48 89 95 a8 fe ff ff 	mov    QWORD PTR [rbp-0x158],rdx
  663fb9:	48 8b 50 10          	mov    rdx,QWORD PTR [rax+0x10]
  663fbd:	48 89 95 b0 fe ff ff 	mov    QWORD PTR [rbp-0x150],rdx
  663fc4:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  663fc8:	48 89 95 b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rdx
  663fcf:	48 8b 50 20          	mov    rdx,QWORD PTR [rax+0x20]
  663fd3:	48 89 95 c0 fe ff ff 	mov    QWORD PTR [rbp-0x140],rdx
  663fda:	48 8b 50 28          	mov    rdx,QWORD PTR [rax+0x28]
  663fde:	48 89 95 c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rdx
  663fe5:	48 8b 40 30          	mov    rax,QWORD PTR [rax+0x30]
  663fe9:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  663ff0:	48 8b 05 d1 a4 82 01 	mov    rax,QWORD PTR [rip+0x182a4d1]        # 1e8e4c8
  663ff7:	48 8d b8 28 2f 1a 00 	lea    rdi,[rax+0x1a2f28]
  663ffe:	e8 f3 6f ee ff       	call   54aff6
  664003:	48 83 f8 11          	cmp    rax,0x11
  664007:	0f 97 c0             	seta   al
  66400a:	84 c0                	test   al,al
  66400c:	74 59                	je     664067
  66400e:	48 8b 05 ab 91 82 01 	mov    rax,QWORD PTR [rip+0x18291ab]        # 1e8d1c0
  664015:	48 8d 80 00 96 09 00 	lea    rax,[rax+0x99600]
  66401c:	48 89 c7             	mov    rdi,rax
  66401f:	e8 b4 73 de ff       	call   44b3d8
  664024:	41 89 c5             	mov    r13d,eax
  664027:	48 8b 05 92 91 82 01 	mov    rax,QWORD PTR [rip+0x1829192]        # 1e8d1c0
  66402e:	4c 8d a0 00 96 09 00 	lea    r12,[rax+0x99600]
  664035:	48 8b 05 84 91 82 01 	mov    rax,QWORD PTR [rip+0x1829184]        # 1e8d1c0
  66403c:	48 8d 98 00 c4 05 00 	lea    rbx,[rax+0x5c400]
  664043:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66404a:	48 89 c7             	mov    rdi,rax
  66404d:	e8 a2 8e e7 ff       	call   4dcef4
  664052:	44 89 e9             	mov    ecx,r13d
  664055:	4c 89 e2             	mov    rdx,r12
  664058:	48 89 de             	mov    rsi,rbx
  66405b:	89 c7                	mov    edi,eax
  66405d:	e8 0a fd 09 00       	call   703d6c
  664062:	e9 83 08 00 00       	jmp    6648ea
  664067:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66406e:	8b 80 d8 02 00 00    	mov    eax,DWORD PTR [rax+0x2d8]
  664074:	85 c0                	test   eax,eax
  664076:	75 1a                	jne    664092
  664078:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66407f:	48 05 e0 02 00 00    	add    rax,0x2e0
  664085:	48 89 c7             	mov    rdi,rax
  664088:	e8 7d e9 00 00       	call   672a0a
  66408d:	48 85 c0             	test   rax,rax
  664090:	74 07                	je     664099
  664092:	b8 01 00 00 00       	mov    eax,0x1
  664097:	eb 05                	jmp    66409e
  664099:	b8 00 00 00 00       	mov    eax,0x0
  66409e:	84 c0                	test   al,al
  6640a0:	74 25                	je     6640c7
  6640a2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6640a9:	48 8d 90 e0 02 00 00 	lea    rdx,[rax+0x2e0]
  6640b0:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6640b7:	48 89 c6             	mov    rsi,rax
  6640ba:	48 89 d7             	mov    rdi,rdx
  6640bd:	e8 82 e9 00 00       	call   672a44
  6640c2:	e9 23 08 00 00       	jmp    6648ea
  6640c7:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6640ce:	0f b6 40 02          	movzx  eax,BYTE PTR [rax+0x2]
  6640d2:	0f b6 c0             	movzx  eax,al
  6640d5:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  6640db:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6640e2:	0f b6 40 03          	movzx  eax,BYTE PTR [rax+0x3]
  6640e6:	0f b6 c0             	movzx  eax,al
  6640e9:	89 45 80             	mov    DWORD PTR [rbp-0x80],eax
  6640ec:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6640f3:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  6640f7:	0f b7 c0             	movzx  eax,ax
  6640fa:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  6640fd:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664104:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  664107:	89 45 88             	mov    DWORD PTR [rbp-0x78],eax
  66410a:	8b 75 88             	mov    esi,DWORD PTR [rbp-0x78]
  66410d:	8b 5d 84             	mov    ebx,DWORD PTR [rbp-0x7c]
  664110:	8b 4d 80             	mov    ecx,DWORD PTR [rbp-0x80]
  664113:	8b 95 7c ff ff ff    	mov    edx,DWORD PTR [rbp-0x84]
  664119:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  664120:	41 89 f1             	mov    r9d,esi
  664123:	41 89 d8             	mov    r8d,ebx
  664126:	48 89 c6             	mov    rsi,rax
  664129:	48 8b 05 98 a3 82 01 	mov    rax,QWORD PTR [rip+0x182a398]        # 1e8e4c8
  664130:	48 8d b8 e8 09 13 00 	lea    rdi,[rax+0x1309e8]
  664137:	e8 0e 6c 31 00       	call   97ad4a
  66413c:	e9 a9 07 00 00       	jmp    6648ea
  664141:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664148:	8b 48 06             	mov    ecx,DWORD PTR [rax+0x6]
  66414b:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664152:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  664155:	8b 95 14 fe ff ff    	mov    edx,DWORD PTR [rbp-0x1ec]
  66415b:	89 c6                	mov    esi,eax
  66415d:	48 8b 05 84 88 82 01 	mov    rax,QWORD PTR [rip+0x1828884]        # 1e8c9e8
  664164:	48 8d b8 24 34 00 00 	lea    rdi,[rax+0x3424]
  66416b:	e8 d0 9c 0d 00       	call   73de40
  664170:	e9 75 07 00 00       	jmp    6648ea
  664175:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66417c:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66417f:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  664186:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  66418d:	89 c6                	mov    esi,eax
  66418f:	48 89 d7             	mov    rdi,rdx
  664192:	e8 7f 1c 10 00       	call   765e16
  664197:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  66419a:	83 7d 8c 00          	cmp    DWORD PTR [rbp-0x74],0x0
  66419e:	0f 8e 33 07 00 00    	jle    6648d7
  6641a4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6641ab:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6641ae:	c1 e8 18             	shr    eax,0x18
  6641b1:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  6641b4:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6641bb:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6641be:	c1 e8 10             	shr    eax,0x10
  6641c1:	25 ff 00 00 00       	and    eax,0xff
  6641c6:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  6641c9:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6641d0:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6641d3:	25 ff ff 00 00       	and    eax,0xffff
  6641d8:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  6641db:	8b 45 8c             	mov    eax,DWORD PTR [rbp-0x74]
  6641de:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  6641e5:	48 63 d0             	movsxd rdx,eax
  6641e8:	48 89 d0             	mov    rax,rdx
  6641eb:	48 c1 e0 02          	shl    rax,0x2
  6641ef:	48 01 d0             	add    rax,rdx
  6641f2:	48 c1 e0 02          	shl    rax,0x2
  6641f6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6641fa:	48 05 40 06 00 00    	add    rax,0x640
  664200:	8b 58 10             	mov    ebx,DWORD PTR [rax+0x10]
  664203:	8b 75 98             	mov    esi,DWORD PTR [rbp-0x68]
  664206:	8b 4d 94             	mov    ecx,DWORD PTR [rbp-0x6c]
  664209:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  66420c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  664213:	41 89 f0             	mov    r8d,esi
  664216:	89 de                	mov    esi,ebx
  664218:	48 89 c7             	mov    rdi,rax
  66421b:	e8 d8 b0 4c 00       	call   b2f2f8
  664220:	e9 c5 06 00 00       	jmp    6648ea
  664225:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66422c:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66422f:	c1 e8 14             	shr    eax,0x14
  664232:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  664235:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66423c:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66423f:	25 ff ff 0f 00       	and    eax,0xfffff
  664244:	89 85 34 ff ff ff    	mov    DWORD PTR [rbp-0xcc],eax
  66424a:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664251:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  664254:	25 ff ff 00 00       	and    eax,0xffff
  664259:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  66425c:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664263:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  664266:	c1 e8 10             	shr    eax,0x10
  664269:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  66426c:	e8 b3 2b 51 00       	call   b76e24
  664271:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  664274:	89 d6                	mov    esi,edx
  664276:	48 89 c7             	mov    rdi,rax
  664279:	e8 d8 3f 51 00       	call   b78256
  66427e:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  664282:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  664287:	74 54                	je     6642dd
  664289:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  66428d:	48 89 c7             	mov    rdi,rax
  664290:	e8 4f e8 00 00       	call   672ae4
  664295:	48 89 85 40 ff ff ff 	mov    QWORD PTR [rbp-0xc0],rax
  66429c:	48 8d 95 34 ff ff ff 	lea    rdx,[rbp-0xcc]
  6642a3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  6642a7:	48 89 d6             	mov    rsi,rdx
  6642aa:	48 89 c7             	mov    rdi,rax
  6642ad:	e8 0c e8 00 00       	call   672abe
  6642b2:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  6642b9:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6642c0:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  6642c7:	48 89 d6             	mov    rsi,rdx
  6642ca:	48 89 c7             	mov    rdi,rax
  6642cd:	e8 2c e8 00 00       	call   672afe
  6642d2:	84 c0                	test   al,al
  6642d4:	74 07                	je     6642dd
  6642d6:	b8 01 00 00 00       	mov    eax,0x1
  6642db:	eb 05                	jmp    6642e2
  6642dd:	b8 00 00 00 00       	mov    eax,0x0
  6642e2:	84 c0                	test   al,al
  6642e4:	74 63                	je     664349
  6642e6:	8b 9d 34 ff ff ff    	mov    ebx,DWORD PTR [rbp-0xcc]
  6642ec:	48 8d 3d 1d 65 d4 00 	lea    rdi,[rip+0xd4651d]        # 13aa810
  6642f3:	e8 13 25 8f 00       	call   f5680b
  6642f8:	89 c2                	mov    edx,eax
  6642fa:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  664301:	8b 4d a4             	mov    ecx,DWORD PTR [rbp-0x5c]
  664304:	89 4c 24 18          	mov    DWORD PTR [rsp+0x18],ecx
  664308:	8b 4d a0             	mov    ecx,DWORD PTR [rbp-0x60]
  66430b:	89 4c 24 10          	mov    DWORD PTR [rsp+0x10],ecx
  66430f:	89 5c 24 08          	mov    DWORD PTR [rsp+0x8],ebx
  664313:	8b 4d 9c             	mov    ecx,DWORD PTR [rbp-0x64]
  664316:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  664319:	4c 8d 0d 12 65 d4 00 	lea    r9,[rip+0xd46512]        # 13aa832
  664320:	41 b8 00 00 00 00    	mov    r8d,0x0
  664326:	48 8d 0d 0a 65 d4 00 	lea    rcx,[rip+0xd4650a]        # 13aa837
  66432d:	48 89 c6             	mov    rsi,rax
  664330:	48 8b 05 b1 86 82 01 	mov    rax,QWORD PTR [rip+0x18286b1]        # 1e8c9e8
  664337:	48 89 c7             	mov    rdi,rax
  66433a:	b8 00 00 00 00       	mov    eax,0x0
  66433f:	e8 f6 de e4 ff       	call   4b223a
  664344:	e9 a1 05 00 00       	jmp    6648ea
  664349:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  66434c:	69 d0 a0 86 01 00    	imul   edx,eax,0x186a0
  664352:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  664358:	8d 04 02             	lea    eax,[rdx+rax*1]
  66435b:	89 45 b4             	mov    DWORD PTR [rbp-0x4c],eax
  66435e:	e8 e5 95 62 00       	call   c8d948
  664363:	8b 4d b4             	mov    ecx,DWORD PTR [rbp-0x4c]
  664366:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  66436d:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  664374:	00 
  664375:	48 c7 04 24 00 00 00 	mov    QWORD PTR [rsp],0x0
  66437c:	00 
  66437d:	41 b9 00 00 00 00    	mov    r9d,0x0
  664383:	41 89 c8             	mov    r8d,ecx
  664386:	48 89 d1             	mov    rcx,rdx
  664389:	48 8d 15 b2 64 d4 00 	lea    rdx,[rip+0xd464b2]        # 13aa842
  664390:	be 0e 00 00 00       	mov    esi,0xe
  664395:	48 89 c7             	mov    rdi,rax
  664398:	e8 8d 96 62 00       	call   c8da2a
  66439d:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  6643a4:	00 
  6643a5:	0f 84 2f 05 00 00    	je     6648da
  6643ab:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6643b2:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6643b8:	85 c0                	test   eax,eax
  6643ba:	0f 88 1d 05 00 00    	js     6648dd
  6643c0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6643c7:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6643cd:	b9 00 00 00 00       	mov    ecx,0x0
  6643d2:	ba 20 00 00 00       	mov    edx,0x20
  6643d7:	89 c6                	mov    esi,eax
  6643d9:	48 8b 05 08 86 82 01 	mov    rax,QWORD PTR [rip+0x1828608]        # 1e8c9e8
  6643e0:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6643e7:	e8 8e b3 fe ff       	call   64f77a
  6643ec:	e9 f9 04 00 00       	jmp    6648ea
  6643f1:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6643f8:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6643fb:	89 c2                	mov    edx,eax
  6643fd:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664404:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  664407:	48 8b 8d 68 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x98]
  66440e:	48 81 c1 58 11 09 00 	add    rcx,0x91158
  664415:	89 c6                	mov    esi,eax
  664417:	48 89 cf             	mov    rdi,rcx
  66441a:	e8 41 93 52 00       	call   b8d760
  66441f:	e9 c6 04 00 00       	jmp    6648ea
  664424:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66442b:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  66442f:	0f b7 d8             	movzx  ebx,ax
  664432:	e8 9d 28 18 00       	call   7e6cd4
  664437:	89 de                	mov    esi,ebx
  664439:	48 89 c7             	mov    rdi,rax
  66443c:	e8 3b 2c 18 00       	call   7e707c
  664441:	85 c0                	test   eax,eax
  664443:	0f 95 c0             	setne  al
  664446:	84 c0                	test   al,al
  664448:	74 46                	je     664490
  66444a:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664451:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  664455:	0f b7 c8             	movzx  ecx,ax
  664458:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66445f:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  664462:	89 c2                	mov    edx,eax
  664464:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66446b:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  66446f:	0f b7 d8             	movzx  ebx,ax
  664472:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  664479:	41 89 c8             	mov    r8d,ecx
  66447c:	b9 00 00 00 00       	mov    ecx,0x0
  664481:	89 de                	mov    esi,ebx
  664483:	48 89 c7             	mov    rdi,rax
  664486:	e8 55 32 e8 ff       	call   4e76e0
  66448b:	e9 5a 04 00 00       	jmp    6648ea
  664490:	48 8d 9d a0 fe ff ff 	lea    rbx,[rbp-0x160]
  664497:	b8 00 00 00 00       	mov    eax,0x0
  66449c:	ba 10 00 00 00       	mov    edx,0x10
  6644a1:	48 89 df             	mov    rdi,rbx
  6644a4:	48 89 d1             	mov    rcx,rdx
  6644a7:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  6644aa:	48 8d 9d 20 fe ff ff 	lea    rbx,[rbp-0x1e0]
  6644b1:	b8 00 00 00 00       	mov    eax,0x0
  6644b6:	ba 10 00 00 00       	mov    edx,0x10
  6644bb:	48 89 df             	mov    rdi,rbx
  6644be:	48 89 d1             	mov    rcx,rdx
  6644c1:	f3 48 ab             	rep stos QWORD PTR es:[rdi],rax
  6644c4:	48 83 bd 68 ff ff ff 	cmp    QWORD PTR [rbp-0x98],0x0
  6644cb:	00 
  6644cc:	74 6f                	je     66453d
  6644ce:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6644d5:	48 8d 88 80 03 00 00 	lea    rcx,[rax+0x380]
  6644dc:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6644e3:	ba 80 00 00 00       	mov    edx,0x80
  6644e8:	48 89 ce             	mov    rsi,rcx
  6644eb:	48 89 c7             	mov    rdi,rax
  6644ee:	e8 15 6b de ff       	call   44b008
  6644f3:	c6 85 1f ff ff ff 00 	mov    BYTE PTR [rbp-0xe1],0x0
  6644fa:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  664501:	48 89 c7             	mov    rdi,rax
  664504:	e8 49 ef e7 ff       	call   4e3452
  664509:	48 89 45 b8          	mov    QWORD PTR [rbp-0x48],rax
  66450d:	48 83 7d b8 00       	cmp    QWORD PTR [rbp-0x48],0x0
  664512:	74 29                	je     66453d
  664514:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  664518:	48 8d 88 ac 00 00 00 	lea    rcx,[rax+0xac]
  66451f:	48 8d 85 20 fe ff ff 	lea    rax,[rbp-0x1e0]
  664526:	ba 80 00 00 00       	mov    edx,0x80
  66452b:	48 89 ce             	mov    rsi,rcx
  66452e:	48 89 c7             	mov    rdi,rax
  664531:	e8 d2 6a de ff       	call   44b008
  664536:	c6 85 9f fe ff ff 00 	mov    BYTE PTR [rbp-0x161],0x0
  66453d:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664544:	0f b7 40 04          	movzx  eax,WORD PTR [rax+0x4]
  664548:	0f b7 d8             	movzx  ebx,ax
  66454b:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664552:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  664556:	0f b7 c8             	movzx  ecx,ax
  664559:	48 8d 95 20 fe ff ff 	lea    rdx,[rbp-0x1e0]
  664560:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  664567:	41 89 d9             	mov    r9d,ebx
  66456a:	41 89 c8             	mov    r8d,ecx
  66456d:	48 89 d1             	mov    rcx,rdx
  664570:	48 89 c2             	mov    rdx,rax
  664573:	48 8d 35 de 62 d4 00 	lea    rsi,[rip+0xd462de]        # 13aa858
  66457a:	bf 06 00 00 00       	mov    edi,0x6
  66457f:	b8 00 00 00 00       	mov    eax,0x0
  664584:	e8 13 bd 8f 00       	call   f6029c
  664589:	e9 5c 03 00 00       	jmp    6648ea
  66458e:	48 8b 05 33 9f 82 01 	mov    rax,QWORD PTR [rip+0x1829f33]        # 1e8e4c8
  664595:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  664598:	85 c0                	test   eax,eax
  66459a:	0f 85 40 03 00 00    	jne    6648e0
  6645a0:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6645a7:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  6645aa:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  6645ad:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6645b4:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6645b7:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  6645ba:	bf 00 00 00 00       	mov    edi,0x0
  6645bf:	e8 14 74 de ff       	call   44b9d8
  6645c4:	89 c0                	mov    eax,eax
  6645c6:	48 89 85 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rax
  6645cd:	48 8d 85 28 ff ff ff 	lea    rax,[rbp-0xd8]
  6645d4:	48 89 c7             	mov    rdi,rax
  6645d7:	e8 8c 72 de ff       	call   44b868
  6645dc:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6645e0:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6645e4:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6645e7:	3b 45 c4             	cmp    eax,DWORD PTR [rbp-0x3c]
  6645ea:	0f 85 f3 02 00 00    	jne    6648e3
  6645f0:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6645f7:	48 05 f8 68 00 00    	add    rax,0x68f8
  6645fd:	be 9e 0c 00 00       	mov    esi,0xc9e
  664602:	48 89 c7             	mov    rdi,rax
  664605:	e8 d8 1b 18 00       	call   7e61e2
  66460a:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  66460d:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  664610:	83 e8 01             	sub    eax,0x1
  664613:	8b 55 d4             	mov    edx,DWORD PTR [rbp-0x2c]
  664616:	89 d3                	mov    ebx,edx
  664618:	89 c1                	mov    ecx,eax
  66461a:	d3 fb                	sar    ebx,cl
  66461c:	89 d8                	mov    eax,ebx
  66461e:	83 e0 01             	and    eax,0x1
  664621:	84 c0                	test   al,al
  664623:	0f 85 bd 02 00 00    	jne    6648e6
  664629:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  66462c:	83 e8 01             	sub    eax,0x1
  66462f:	ba 01 00 00 00       	mov    edx,0x1
  664634:	89 d3                	mov    ebx,edx
  664636:	89 c1                	mov    ecx,eax
  664638:	d3 e3                	shl    ebx,cl
  66463a:	89 d8                	mov    eax,ebx
  66463c:	0b 45 d4             	or     eax,DWORD PTR [rbp-0x2c]
  66463f:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  664642:	0f 85 a1 02 00 00    	jne    6648e9
  664648:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66464f:	48 8d 98 f8 68 00 00 	lea    rbx,[rax+0x68f8]
  664656:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  664659:	41 b8 17 00 00 00    	mov    r8d,0x17
  66465f:	b9 01 00 00 00       	mov    ecx,0x1
  664664:	89 c2                	mov    edx,eax
  664666:	be 9e 0c 00 00       	mov    esi,0xc9e
  66466b:	48 89 df             	mov    rdi,rbx
  66466e:	e8 9f 1b 18 00       	call   7e6212
  664673:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66467a:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  664680:	b9 00 00 00 00       	mov    ecx,0x0
  664685:	ba 47 00 00 00       	mov    edx,0x47
  66468a:	89 c6                	mov    esi,eax
  66468c:	48 8b 05 55 83 82 01 	mov    rax,QWORD PTR [rip+0x1828355]        # 1e8c9e8
  664693:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66469a:	e8 db b0 fe ff       	call   64f77a
  66469f:	48 8d 3d 0a 62 d4 00 	lea    rdi,[rip+0xd4620a]        # 13aa8b0
  6646a6:	e8 60 21 8f 00       	call   f5680b
  6646ab:	89 c2                	mov    edx,eax
  6646ad:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6646b4:	8b 4d c4             	mov    ecx,DWORD PTR [rbp-0x3c]
  6646b7:	89 0c 24             	mov    DWORD PTR [rsp],ecx
  6646ba:	4c 8d 0d 22 62 d4 00 	lea    r9,[rip+0xd46222]        # 13aa8e3
  6646c1:	41 b8 00 00 00 00    	mov    r8d,0x0
  6646c7:	48 8d 0d 17 62 d4 00 	lea    rcx,[rip+0xd46217]        # 13aa8e5
  6646ce:	48 89 c6             	mov    rsi,rax
  6646d1:	48 8b 05 10 83 82 01 	mov    rax,QWORD PTR [rip+0x1828310]        # 1e8c9e8
  6646d8:	48 89 c7             	mov    rdi,rax
  6646db:	b8 00 00 00 00       	mov    eax,0x0
  6646e0:	e8 55 db e4 ff       	call   4b223a
  6646e5:	e9 00 02 00 00       	jmp    6648ea
  6646ea:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6646f1:	8b 58 02             	mov    ebx,DWORD PTR [rax+0x2]
  6646f4:	e8 a3 d9 54 00       	call   bb209c
  6646f9:	89 de                	mov    esi,ebx
  6646fb:	48 89 c7             	mov    rdi,rax
  6646fe:	e8 81 df 54 00       	call   bb2684
  664703:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  664707:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  66470c:	74 30                	je     66473e
  66470e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  664712:	48 8b 00             	mov    rax,QWORD PTR [rax]
  664715:	48 83 c0 20          	add    rax,0x20
  664719:	48 8b 00             	mov    rax,QWORD PTR [rax]
  66471c:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  664723:	8b 52 06             	mov    edx,DWORD PTR [rdx+0x6]
  664726:	48 8b 9d 68 ff ff ff 	mov    rbx,QWORD PTR [rbp-0x98]
  66472d:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  664731:	48 89 de             	mov    rsi,rbx
  664734:	48 89 cf             	mov    rdi,rcx
  664737:	ff d0                	call   rax
  664739:	e9 ac 01 00 00       	jmp    6648ea
  66473e:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664745:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  664748:	89 c2                	mov    edx,eax
  66474a:	48 8d 35 a7 61 d4 00 	lea    rsi,[rip+0xd461a7]        # 13aa8f8
  664751:	bf 03 00 00 00       	mov    edi,0x3
  664756:	b8 00 00 00 00       	mov    eax,0x0
  66475b:	e8 3c bb 8f 00       	call   f6029c
  664760:	e9 85 01 00 00       	jmp    6648ea
  664765:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66476c:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66476f:	41 89 c4             	mov    r12d,eax
  664772:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664779:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  66477c:	89 c3                	mov    ebx,eax
  66477e:	48 8d 3d 93 61 d4 00 	lea    rdi,[rip+0xd46193]        # 13aa918
  664785:	e8 81 20 8f 00       	call   f5680b
  66478a:	89 c2                	mov    edx,eax
  66478c:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  664793:	44 89 64 24 08       	mov    DWORD PTR [rsp+0x8],r12d
  664798:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  66479b:	4c 8d 0d 9f 61 d4 00 	lea    r9,[rip+0xd4619f]        # 13aa941
  6647a2:	41 b8 00 00 00 00    	mov    r8d,0x0
  6647a8:	48 8d 0d 95 61 d4 00 	lea    rcx,[rip+0xd46195]        # 13aa944
  6647af:	48 89 c6             	mov    rsi,rax
  6647b2:	48 8b 05 2f 82 82 01 	mov    rax,QWORD PTR [rip+0x182822f]        # 1e8c9e8
  6647b9:	48 89 c7             	mov    rdi,rax
  6647bc:	b8 00 00 00 00       	mov    eax,0x0
  6647c1:	e8 74 da e4 ff       	call   4b223a
  6647c6:	e9 1f 01 00 00       	jmp    6648ea
  6647cb:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6647d2:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  6647d5:	41 89 c4             	mov    r12d,eax
  6647d8:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  6647df:	8b 40 02             	mov    eax,DWORD PTR [rax+0x2]
  6647e2:	89 c3                	mov    ebx,eax
  6647e4:	48 8d 3d 6d 61 d4 00 	lea    rdi,[rip+0xd4616d]        # 13aa958
  6647eb:	e8 1b 20 8f 00       	call   f5680b
  6647f0:	89 c2                	mov    edx,eax
  6647f2:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  6647f9:	44 89 64 24 08       	mov    DWORD PTR [rsp+0x8],r12d
  6647fe:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  664801:	4c 8d 0d 39 61 d4 00 	lea    r9,[rip+0xd46139]        # 13aa941
  664808:	41 b8 01 00 00 00    	mov    r8d,0x1
  66480e:	48 8d 0d 7e 61 d4 00 	lea    rcx,[rip+0xd4617e]        # 13aa993
  664815:	48 89 c6             	mov    rsi,rax
  664818:	48 8b 05 c9 81 82 01 	mov    rax,QWORD PTR [rip+0x18281c9]        # 1e8c9e8
  66481f:	48 89 c7             	mov    rdi,rax
  664822:	b8 00 00 00 00       	mov    eax,0x0
  664827:	e8 0e da e4 ff       	call   4b223a
  66482c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  664833:	8b 80 10 11 00 00    	mov    eax,DWORD PTR [rax+0x1110]
  664839:	89 c1                	mov    ecx,eax
  66483b:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  664842:	8b 50 02             	mov    edx,DWORD PTR [rax+0x2]
  664845:	48 8b 85 68 ff ff ff 	mov    rax,QWORD PTR [rbp-0x98]
  66484c:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  664852:	41 89 c8             	mov    r8d,ecx
  664855:	89 d1                	mov    ecx,edx
  664857:	ba 1e 00 00 00       	mov    edx,0x1e
  66485c:	89 c6                	mov    esi,eax
  66485e:	48 8b 05 83 81 82 01 	mov    rax,QWORD PTR [rip+0x1828183]        # 1e8c9e8
  664865:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  66486c:	e8 6d af fe ff       	call   64f7de
  664871:	eb 77                	jmp    6648ea
  664873:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  66487a:	8b 40 06             	mov    eax,DWORD PTR [rax+0x6]
  66487d:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  664884:	8b 5a 02             	mov    ebx,DWORD PTR [rdx+0x2]
  664887:	48 8b 95 60 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xa0]
  66488e:	0f b6 52 01          	movzx  edx,BYTE PTR [rdx+0x1]
  664892:	0f b6 ca             	movzx  ecx,dl
  664895:	48 8b 95 68 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x98]
  66489c:	48 81 c2 80 03 00 00 	add    rdx,0x380
  6648a3:	89 04 24             	mov    DWORD PTR [rsp],eax
  6648a6:	41 89 d9             	mov    r9d,ebx
  6648a9:	41 89 c8             	mov    r8d,ecx
  6648ac:	48 89 d1             	mov    rcx,rdx
  6648af:	48 8d 15 c5 86 d4 00 	lea    rdx,[rip+0xd486c5]        # 13acf7b
  6648b6:	48 8d 35 eb 60 d4 00 	lea    rsi,[rip+0xd460eb]        # 13aa9a8
  6648bd:	bf 03 00 00 01       	mov    edi,0x1000003
  6648c2:	b8 00 00 00 00       	mov    eax,0x0
  6648c7:	e8 d0 b9 8f 00       	call   f6029c
  6648cc:	eb 1c                	jmp    6648ea
  6648ce:	90                   	nop
  6648cf:	eb 19                	jmp    6648ea
  6648d1:	90                   	nop
  6648d2:	eb 16                	jmp    6648ea
  6648d4:	90                   	nop
  6648d5:	eb 13                	jmp    6648ea
  6648d7:	90                   	nop
  6648d8:	eb 10                	jmp    6648ea
  6648da:	90                   	nop
  6648db:	eb 0d                	jmp    6648ea
  6648dd:	90                   	nop
  6648de:	eb 0a                	jmp    6648ea
  6648e0:	90                   	nop
  6648e1:	eb 07                	jmp    6648ea
  6648e3:	90                   	nop
  6648e4:	eb 04                	jmp    6648ea
  6648e6:	90                   	nop
  6648e7:	eb 01                	jmp    6648ea
  6648e9:	90                   	nop
  6648ea:	48 81 c4 08 02 00 00 	add    rsp,0x208
  6648f1:	5b                   	pop    rbx
  6648f2:	41 5c                	pop    r12
  6648f4:	41 5d                	pop    r13
  6648f6:	c9                   	leave
  6648f7:	c3                   	ret
