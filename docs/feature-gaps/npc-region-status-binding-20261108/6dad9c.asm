  6dad9c:	55                   	push   rbp
  6dad9d:	48 89 e5             	mov    rbp,rsp
  6dada0:	41 57                	push   r15
  6dada2:	41 56                	push   r14
  6dada4:	41 55                	push   r13
  6dada6:	41 54                	push   r12
  6dada8:	53                   	push   rbx
  6dada9:	48 81 ec 68 02 00 00 	sub    rsp,0x268
  6dadb0:	48 89 bd 88 fd ff ff 	mov    QWORD PTR [rbp-0x278],rdi
  6dadb7:	48 89 b5 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rsi
  6dadbe:	89 95 7c fd ff ff    	mov    DWORD PTR [rbp-0x284],edx
  6dadc4:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadcb:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6dadce:	85 c0                	test   eax,eax
  6dadd0:	75 18                	jne    6dadea
  6dadd2:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadd9:	c7 40 0c ff ff ff ff 	mov    DWORD PTR [rax+0xc],0xffffffff
  6dade0:	b8 00 00 00 00       	mov    eax,0x0
  6dade5:	e9 c5 07 00 00       	jmp    6db5af
  6dadea:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadf1:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dadf7:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  6dadfa:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dae00:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6dae07:	48 8d 35 5d 4c cf 00 	lea    rsi,[rip+0xcf4c5d]        # 13cfa6b
  6dae0e:	48 89 c7             	mov    rdi,rax
  6dae11:	b8 00 00 00 00       	mov    eax,0x0
  6dae16:	e8 9d 11 d7 ff       	call   44bfb8
  6dae1b:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6dae22:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae25:	48 83 c0 48          	add    rax,0x48
  6dae29:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae2c:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  6dae33:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6dae3a:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6dae41:	41 b9 50 00 00 00    	mov    r9d,0x50
  6dae47:	49 89 c8             	mov    r8,rcx
  6dae4a:	48 8d 0d df 4b cf 00 	lea    rcx,[rip+0xcf4bdf]        # 13cfa30
  6dae51:	48 8d 35 16 4c cf 00 	lea    rsi,[rip+0xcf4c16]        # 13cfa6e
  6dae58:	48 89 df             	mov    rdi,rbx
  6dae5b:	ff d0                	call   rax
  6dae5d:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6dae64:	48 8d 35 08 4c cf 00 	lea    rsi,[rip+0xcf4c08]        # 13cfa73
  6dae6b:	48 89 c7             	mov    rdi,rax
  6dae6e:	e8 95 0a d7 ff       	call   44b908
  6dae73:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6dae7a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae7d:	48 83 c0 50          	add    rax,0x50
  6dae81:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae84:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6dae8b:	48 8d 8a d0 0a 00 00 	lea    rcx,[rdx+0xad0]
  6dae92:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6dae99:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6daea0:	49 89 c8             	mov    r8,rcx
  6daea3:	b9 00 00 00 00       	mov    ecx,0x0
  6daea8:	48 8d 35 bf 4b cf 00 	lea    rsi,[rip+0xcf4bbf]        # 13cfa6e
  6daeaf:	48 89 df             	mov    rdi,rbx
  6daeb2:	ff d0                	call   rax
  6daeb4:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6daebb:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daec2:	48 8d 35 b0 4b cf 00 	lea    rsi,[rip+0xcf4bb0]        # 13cfa79
  6daec9:	48 89 c7             	mov    rdi,rax
  6daecc:	b8 00 00 00 00       	mov    eax,0x0
  6daed1:	e8 e2 10 d7 ff       	call   44bfb8
  6daed6:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daedd:	ba 00 00 00 00       	mov    edx,0x0
  6daee2:	be 00 00 00 00       	mov    esi,0x0
  6daee7:	48 89 c7             	mov    rdi,rax
  6daeea:	e8 39 bc 87 00       	call   f56b28
  6daeef:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6daef3:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6daef8:	75 31                	jne    6daf2b
  6daefa:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daf01:	48 89 c1             	mov    rcx,rax
  6daf04:	48 8d 15 87 65 cf 00 	lea    rdx,[rip+0xcf6587]        # 13d1492
  6daf0b:	48 8d 35 74 4b cf 00 	lea    rsi,[rip+0xcf4b74]        # 13cfa86
  6daf12:	bf 03 00 00 01       	mov    edi,0x1000003
  6daf17:	b8 00 00 00 00       	mov    eax,0x0
  6daf1c:	e8 7b 53 88 00       	call   f6029c
  6daf21:	b8 00 00 00 00       	mov    eax,0x0
  6daf26:	e9 84 06 00 00       	jmp    6db5af
  6daf2b:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6daf31:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6daf38:	48 8d 35 60 4b cf 00 	lea    rsi,[rip+0xcf4b60]        # 13cfa9f
  6daf3f:	48 89 c7             	mov    rdi,rax
  6daf42:	b8 00 00 00 00       	mov    eax,0x0
  6daf47:	e8 6c 10 d7 ff       	call   44bfb8
  6daf4c:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6daf53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf56:	48 83 c0 48          	add    rax,0x48
  6daf5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf5d:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6daf64:	48 8d 8a 38 0b 00 00 	lea    rcx,[rdx+0xb38]
  6daf6b:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6daf72:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6daf79:	41 b9 04 01 00 00    	mov    r9d,0x104
  6daf7f:	49 89 c8             	mov    r8,rcx
  6daf82:	48 8d 0d a7 4a cf 00 	lea    rcx,[rip+0xcf4aa7]        # 13cfa30
  6daf89:	48 8d 35 de 4a cf 00 	lea    rsi,[rip+0xcf4ade]        # 13cfa6e
  6daf90:	48 89 df             	mov    rdi,rbx
  6daf93:	ff d0                	call   rax
  6daf95:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6daf99:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf9c:	48 83 c0 50          	add    rax,0x50
  6dafa0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dafa3:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  6dafa7:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6dafab:	49 89 d0             	mov    r8,rdx
  6dafae:	b9 00 00 00 00       	mov    ecx,0x0
  6dafb3:	48 8d 15 f0 4a cf 00 	lea    rdx,[rip+0xcf4af0]        # 13cfaaa
  6dafba:	48 8d 35 f2 4a cf 00 	lea    rsi,[rip+0xcf4af2]        # 13cfab3
  6dafc1:	48 89 df             	mov    rdi,rbx
  6dafc4:	ff d0                	call   rax
  6dafc6:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6dafc9:	85 c0                	test   eax,eax
  6dafcb:	75 64                	jne    6db031
  6dafcd:	bf 64 00 00 00       	mov    edi,0x64
  6dafd2:	e8 29 a0 c7 00       	call   1355000
  6dafd7:	48 89 c3             	mov    rbx,rax
  6dafda:	48 89 d8             	mov    rax,rbx
  6dafdd:	48 89 c7             	mov    rdi,rax
  6dafe0:	e8 cb e9 1e 00       	call   8c99b0
  6dafe5:	eb 1c                	jmp    6db003
  6dafe7:	41 89 d4             	mov    r12d,edx
  6dafea:	49 89 c5             	mov    r13,rax
  6dafed:	48 89 df             	mov    rdi,rbx
  6daff0:	e8 cb 93 c7 00       	call   13543c0
  6daff5:	4c 89 e8             	mov    rax,r13
  6daff8:	49 63 d4             	movsxd rdx,r12d
  6daffb:	48 89 c7             	mov    rdi,rax
  6daffe:	e8 25 08 d7 ff       	call   44b828
  6db003:	48 89 da             	mov    rdx,rbx
  6db006:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db00d:	48 89 90 c8 0a 00 00 	mov    QWORD PTR [rax+0xac8],rdx
  6db014:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db01b:	48 8b 80 c8 0a 00 00 	mov    rax,QWORD PTR [rax+0xac8]
  6db022:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6db026:	48 89 d6             	mov    rsi,rdx
  6db029:	48 89 c7             	mov    rdi,rax
  6db02c:	e8 01 ea 1e 00       	call   8c9a32
  6db031:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6db035:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db038:	48 83 e8 80          	sub    rax,0xffffffffffffff80
  6db03c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db03f:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6db043:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6db047:	41 b8 04 00 00 00    	mov    r8d,0x4
  6db04d:	48 89 d1             	mov    rcx,rdx
  6db050:	48 8d 15 61 4a cf 00 	lea    rdx,[rip+0xcf4a61]        # 13cfab8
  6db057:	48 8d 35 55 4a cf 00 	lea    rsi,[rip+0xcf4a55]        # 13cfab3
  6db05e:	48 89 df             	mov    rdi,rbx
  6db061:	ff d0                	call   rax
  6db063:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6db066:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db06d:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  6db070:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6db073:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db07a:	89 50 30             	mov    DWORD PTR [rax+0x30],edx
  6db07d:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  6db080:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  6db083:	89 d1                	mov    ecx,edx
  6db085:	29 c1                	sub    ecx,eax
  6db087:	89 c8                	mov    eax,ecx
  6db089:	8d 50 01             	lea    edx,[rax+0x1]
  6db08c:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db093:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  6db096:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  6db099:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6db09c:	89 d1                	mov    ecx,edx
  6db09e:	29 c1                	sub    ecx,eax
  6db0a0:	89 c8                	mov    eax,ecx
  6db0a2:	8d 50 01             	lea    edx,[rax+0x1]
  6db0a5:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0ac:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  6db0af:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0b6:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  6db0b9:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0c0:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db0c3:	0f af d0             	imul   edx,eax
  6db0c6:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0cd:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  6db0d0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0d7:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6db0da:	85 c0                	test   eax,eax
  6db0dc:	7e 1c                	jle    6db0fa
  6db0de:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0e5:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db0e8:	85 c0                	test   eax,eax
  6db0ea:	7e 0e                	jle    6db0fa
  6db0ec:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db0f3:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db0f6:	85 c0                	test   eax,eax
  6db0f8:	7f 0a                	jg     6db104
  6db0fa:	b8 00 00 00 00       	mov    eax,0x0
  6db0ff:	e9 ab 04 00 00       	jmp    6db5af
  6db104:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db10b:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6db10e:	48 63 d8             	movsxd rbx,eax
  6db111:	48 89 d8             	mov    rax,rbx
  6db114:	48 c1 e0 04          	shl    rax,0x4
  6db118:	48 89 c2             	mov    rdx,rax
  6db11b:	48 c1 e2 06          	shl    rdx,0x6
  6db11f:	48 29 c2             	sub    rdx,rax
  6db122:	48 8d 04 1a          	lea    rax,[rdx+rbx*1]
  6db126:	48 83 c0 01          	add    rax,0x1
  6db12a:	48 c1 e0 03          	shl    rax,0x3
  6db12e:	48 89 c7             	mov    rdi,rax
  6db131:	e8 ca 9e c7 00       	call   1355000
  6db136:	49 89 c4             	mov    r12,rax
  6db139:	4c 89 e0             	mov    rax,r12
  6db13c:	48 89 18             	mov    QWORD PTR [rax],rbx
  6db13f:	4c 89 e0             	mov    rax,r12
  6db142:	4c 8d 68 08          	lea    r13,[rax+0x8]
  6db146:	4d 89 ef             	mov    r15,r13
  6db149:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6db14d:	49 89 c6             	mov    r14,rax
  6db150:	eb 13                	jmp    6db165
  6db152:	4c 89 ff             	mov    rdi,r15
  6db155:	e8 a2 2a ff ff       	call   6cdbfc
  6db15a:	49 81 c7 88 1f 00 00 	add    r15,0x1f88
  6db161:	49 83 ee 01          	sub    r14,0x1
  6db165:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  6db169:	0f 95 c0             	setne  al
  6db16c:	84 c0                	test   al,al
  6db16e:	75 e2                	jne    6db152
  6db170:	eb 5d                	jmp    6db1cf
  6db172:	41 89 d7             	mov    r15d,edx
  6db175:	48 89 85 70 fd ff ff 	mov    QWORD PTR [rbp-0x290],rax
  6db17c:	4d 85 ed             	test   r13,r13
  6db17f:	74 29                	je     6db1aa
  6db181:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6db185:	4c 29 f0             	sub    rax,r14
  6db188:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db18f:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  6db194:	4c 39 eb             	cmp    rbx,r13
  6db197:	74 11                	je     6db1aa
  6db199:	48 81 eb 88 1f 00 00 	sub    rbx,0x1f88
  6db1a0:	48 89 df             	mov    rdi,rbx
  6db1a3:	e8 cc 93 00 00       	call   6e4574
  6db1a8:	eb ea                	jmp    6db194
  6db1aa:	48 8b 85 70 fd ff ff 	mov    rax,QWORD PTR [rbp-0x290]
  6db1b1:	49 63 d7             	movsxd rdx,r15d
  6db1b4:	89 d3                	mov    ebx,edx
  6db1b6:	49 89 c5             	mov    r13,rax
  6db1b9:	4c 89 e7             	mov    rdi,r12
  6db1bc:	e8 ff 91 c7 00       	call   13543c0
  6db1c1:	4c 89 e8             	mov    rax,r13
  6db1c4:	48 63 d3             	movsxd rdx,ebx
  6db1c7:	48 89 c7             	mov    rdi,rax
  6db1ca:	e8 59 06 d7 ff       	call   44b828
  6db1cf:	4c 89 e0             	mov    rax,r12
  6db1d2:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6db1d6:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db1dd:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  6db1e1:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6db1e8:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6db1ef:	48 8d 35 c7 48 cf 00 	lea    rsi,[rip+0xcf48c7]        # 13cfabd
  6db1f6:	48 89 c7             	mov    rdi,rax
  6db1f9:	b8 00 00 00 00       	mov    eax,0x0
  6db1fe:	e8 b5 0d d7 ff       	call   44bfb8
  6db203:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6db20a:	e9 24 02 00 00       	jmp    6db433
  6db20f:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  6db216:	e9 fc 01 00 00       	jmp    6db417
  6db21b:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6db222:	48 89 c7             	mov    rdi,rax
  6db225:	e8 79 ad 87 00       	call   f55fa3
  6db22a:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db231:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db234:	0f af 45 bc          	imul   eax,DWORD PTR [rbp-0x44]
  6db238:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6db23b:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  6db23e:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db245:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6db248:	89 c2                	mov    edx,eax
  6db24a:	03 55 bc             	add    edx,DWORD PTR [rbp-0x44]
  6db24d:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db254:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6db257:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6db25a:	48 8b 8d 88 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x278]
  6db261:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  6db265:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6db268:	48 63 c9             	movsxd rcx,ecx
  6db26b:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  6db272:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6db276:	89 c6                	mov    esi,eax
  6db278:	48 89 cf             	mov    rdi,rcx
  6db27b:	e8 80 2b ff ff       	call   6cde00
  6db280:	85 c0                	test   eax,eax
  6db282:	0f 95 c0             	setne  al
  6db285:	84 c0                	test   al,al
  6db287:	74 42                	je     6db2cb
  6db289:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db290:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db294:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db297:	48 98                	cdqe
  6db299:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db2a0:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6db2a4:	48 89 c7             	mov    rdi,rax
  6db2a7:	e8 c8 2a ff ff       	call   6cdd74
  6db2ac:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db2b3:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db2b7:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db2ba:	48 98                	cdqe
  6db2bc:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db2c3:	48 01 c2             	add    rdx,rax
  6db2c6:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db2c9:	89 02                	mov    DWORD PTR [rdx],eax
  6db2cb:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  6db2d2:	e9 2d 01 00 00       	jmp    6db404
  6db2d7:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db2de:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db2e2:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db2e5:	48 98                	cdqe
  6db2e7:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db2ee:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6db2f2:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6db2f5:	48 63 d2             	movsxd rdx,edx
  6db2f8:	48 83 c2 50          	add    rdx,0x50
  6db2fc:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6db300:	89 c2                	mov    edx,eax
  6db302:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db309:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6db30c:	89 d1                	mov    ecx,edx
  6db30e:	66 29 c1             	sub    cx,ax
  6db311:	89 c8                	mov    eax,ecx
  6db313:	66 89 45 c8          	mov    WORD PTR [rbp-0x38],ax
  6db317:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db31e:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db322:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db325:	48 98                	cdqe
  6db327:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db32e:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6db332:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6db335:	48 63 d2             	movsxd rdx,edx
  6db338:	48 83 c2 50          	add    rdx,0x50
  6db33c:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6db340:	c1 e8 10             	shr    eax,0x10
  6db343:	89 c2                	mov    edx,eax
  6db345:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db34c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6db34f:	89 d1                	mov    ecx,edx
  6db351:	66 29 c1             	sub    cx,ax
  6db354:	89 c8                	mov    eax,ecx
  6db356:	66 89 45 ca          	mov    WORD PTR [rbp-0x36],ax
  6db35a:	66 83 7d c8 00       	cmp    WORD PTR [rbp-0x38],0x0
  6db35f:	78 2b                	js     6db38c
  6db361:	66 83 7d ca 00       	cmp    WORD PTR [rbp-0x36],0x0
  6db366:	78 24                	js     6db38c
  6db368:	0f bf 55 c8          	movsx  edx,WORD PTR [rbp-0x38]
  6db36c:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db373:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db376:	39 c2                	cmp    edx,eax
  6db378:	7d 12                	jge    6db38c
  6db37a:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6db37e:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db385:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db388:	39 c2                	cmp    edx,eax
  6db38a:	7c 2f                	jl     6db3bb
  6db38c:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db393:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db397:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db39a:	48 98                	cdqe
  6db39c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db3a3:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6db3a7:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6db3aa:	48 63 d2             	movsxd rdx,edx
  6db3ad:	48 83 c2 48          	add    rdx,0x48
  6db3b1:	c7 44 90 08 ff ff ff 	mov    DWORD PTR [rax+rdx*4+0x8],0xffffffff
  6db3b8:	ff
  6db3b9:	eb 45                	jmp    6db400
  6db3bb:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6db3bf:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db3c6:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db3c9:	0f af d0             	imul   edx,eax
  6db3cc:	0f bf 45 c8          	movsx  eax,WORD PTR [rbp-0x38]
  6db3d0:	8d 04 02             	lea    eax,[rdx+rax*1]
  6db3d3:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6db3d6:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db3dd:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6db3e1:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6db3e4:	48 98                	cdqe
  6db3e6:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6db3ed:	48 01 c2             	add    rdx,rax
  6db3f0:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6db3f3:	48 98                	cdqe
  6db3f5:	48 8d 48 48          	lea    rcx,[rax+0x48]
  6db3f9:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6db3fc:	89 44 8a 08          	mov    DWORD PTR [rdx+rcx*4+0x8],eax
  6db400:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  6db404:	83 7d c4 07          	cmp    DWORD PTR [rbp-0x3c],0x7
  6db408:	0f 9e c0             	setle  al
  6db40b:	84 c0                	test   al,al
  6db40d:	0f 85 c4 fe ff ff    	jne    6db2d7
  6db413:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6db417:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db41e:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db421:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6db424:	0f 9f c0             	setg   al
  6db427:	84 c0                	test   al,al
  6db429:	0f 85 ec fd ff ff    	jne    6db21b
  6db42f:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6db433:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db43a:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db43d:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6db440:	0f 9f c0             	setg   al
  6db443:	84 c0                	test   al,al
  6db445:	0f 85 c4 fd ff ff    	jne    6db20f
  6db44b:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6db452:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6db459:	48 8d 35 5d 46 cf 00 	lea    rsi,[rip+0xcf465d]        # 13cfabd
  6db460:	48 89 c7             	mov    rdi,rax
  6db463:	b8 00 00 00 00       	mov    eax,0x0
  6db468:	e8 4b 0b d7 ff       	call   44bfb8
  6db46d:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6db474:	e9 94 00 00 00       	jmp    6db50d
  6db479:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  6db480:	eb 6f                	jmp    6db4f1
  6db482:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6db489:	48 89 c7             	mov    rdi,rax
  6db48c:	e8 12 ab 87 00       	call   f55fa3
  6db491:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db498:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6db49b:	89 c1                	mov    ecx,eax
  6db49d:	03 4d bc             	add    ecx,DWORD PTR [rbp-0x44]
  6db4a0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db4a7:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6db4aa:	89 c2                	mov    edx,eax
  6db4ac:	03 55 b8             	add    edx,DWORD PTR [rbp-0x48]
  6db4af:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db4b6:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6db4b9:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6db4c0:	48 8b 73 18          	mov    rsi,QWORD PTR [rbx+0x18]
  6db4c4:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6db4cb:	8b 5b 20             	mov    ebx,DWORD PTR [rbx+0x20]
  6db4ce:	0f af 5d bc          	imul   ebx,DWORD PTR [rbp-0x44]
  6db4d2:	03 5d b8             	add    ebx,DWORD PTR [rbp-0x48]
  6db4d5:	48 63 db             	movsxd rbx,ebx
  6db4d8:	48 69 db 88 1f 00 00 	imul   rbx,rbx,0x1f88
  6db4df:	48 8d 1c 1e          	lea    rbx,[rsi+rbx*1]
  6db4e3:	89 c6                	mov    esi,eax
  6db4e5:	48 89 df             	mov    rdi,rbx
  6db4e8:	e8 57 2a ff ff       	call   6cdf44
  6db4ed:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6db4f1:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db4f8:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6db4fb:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6db4fe:	0f 9f c0             	setg   al
  6db501:	84 c0                	test   al,al
  6db503:	0f 85 79 ff ff ff    	jne    6db482
  6db509:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6db50d:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db514:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db517:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6db51a:	0f 9f c0             	setg   al
  6db51d:	84 c0                	test   al,al
  6db51f:	0f 85 54 ff ff ff    	jne    6db479
  6db525:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6db52b:	48 8b 8d 80 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x280]
  6db532:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db539:	48 89 ce             	mov    rsi,rcx
  6db53c:	48 89 c7             	mov    rdi,rax
  6db53f:	e8 7e 00 00 00       	call   6db5c2
  6db544:	85 c0                	test   eax,eax
  6db546:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db54d:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  6db550:	89 c6                	mov    esi,eax
  6db552:	48 8b 05 6f 2f 7b 01 	mov    rax,QWORD PTR [rip+0x17b2f6f]        # 1e8e4c8
  6db559:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  6db560:	e8 83 6b 18 00       	call   8620e8
  6db565:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6db56c:	89 82 00 0b 00 00    	mov    DWORD PTR [rdx+0xb00],eax
  6db572:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6db577:	74 17                	je     6db590
  6db579:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6db57d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db580:	48 83 c0 10          	add    rax,0x10
  6db584:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6db587:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6db58b:	48 89 d7             	mov    rdi,rdx
  6db58e:	ff d0                	call   rax
  6db590:	48 8b 05 31 2f 7b 01 	mov    rax,QWORD PTR [rip+0x17b2f31]        # 1e8e4c8
  6db597:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6db59a:	8d 50 01             	lea    edx,[rax+0x1]
  6db59d:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6db5a4:	89 90 bc 0a 00 00    	mov    DWORD PTR [rax+0xabc],edx
  6db5aa:	b8 01 00 00 00       	mov    eax,0x1
  6db5af:	48 81 c4 68 02 00 00 	add    rsp,0x268
  6db5b6:	5b                   	pop    rbx
  6db5b7:	41 5c                	pop    r12
  6db5b9:	41 5d                	pop    r13
  6db5bb:	41 5e                	pop    r14
  6db5bd:	41 5f                	pop    r15
  6db5bf:	c9                   	leave
  6db5c0:	c3                   	ret
