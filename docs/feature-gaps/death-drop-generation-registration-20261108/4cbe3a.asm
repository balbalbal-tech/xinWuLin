  4cbe3a:	55                   	push   rbp
  4cbe3b:	48 89 e5             	mov    rbp,rsp
  4cbe3e:	41 55                	push   r13
  4cbe40:	41 54                	push   r12
  4cbe42:	53                   	push   rbx
  4cbe43:	48 81 ec f8 00 00 00 	sub    rsp,0xf8
  4cbe4a:	48 89 bd 28 ff ff ff 	mov    QWORD PTR [rbp-0xd8],rdi
  4cbe51:	48 89 b5 20 ff ff ff 	mov    QWORD PTR [rbp-0xe0],rsi
  4cbe58:	89 95 1c ff ff ff    	mov    DWORD PTR [rbp-0xe4],edx
  4cbe5e:	89 8d 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],ecx
  4cbe64:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbe6b:	48 89 c7             	mov    rdi,rax
  4cbe6e:	e8 7b e0 fe ff       	call   4b9eee
  4cbe73:	85 c0                	test   eax,eax
  4cbe75:	0f 95 c0             	setne  al
  4cbe78:	84 c0                	test   al,al
  4cbe7a:	0f 84 2b 09 00 00    	je     4cc7ab
  4cbe80:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbe87:	48 89 c7             	mov    rdi,rax
  4cbe8a:	e8 79 e0 fe ff       	call   4b9f08
  4cbe8f:	89 c2                	mov    edx,eax
  4cbe91:	48 8b 05 30 26 9c 01 	mov    rax,QWORD PTR [rip+0x19c2630]        # 1e8e4c8
  4cbe98:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cbe9f:	89 d6                	mov    esi,edx
  4cbea1:	48 89 c7             	mov    rdi,rax
  4cbea4:	e8 93 90 00 00       	call   4d4f3c
  4cbea9:	48 89 85 48 ff ff ff 	mov    QWORD PTR [rbp-0xb8],rax
  4cbeb0:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cbeb7:	48 05 d0 5f 00 00    	add    rax,0x5fd0
  4cbebd:	48 89 c7             	mov    rdi,rax
  4cbec0:	e8 f5 c9 04 00       	call   5188ba
  4cbec5:	89 85 54 ff ff ff    	mov    DWORD PTR [rbp-0xac],eax
  4cbecb:	c7 85 64 ff ff ff 00 	mov    DWORD PTR [rbp-0x9c],0x0
  4cbed2:	00 00 00
  4cbed5:	c7 85 68 ff ff ff 00 	mov    DWORD PTR [rbp-0x98],0x0
  4cbedc:	00 00 00
  4cbedf:	bf 64 00 00 00       	mov    edi,0x64
  4cbee4:	e8 dd 69 a9 00       	call   f628c6
  4cbee9:	89 85 6c ff ff ff    	mov    DWORD PTR [rbp-0x94],eax
  4cbeef:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cbef6:	48 89 c7             	mov    rdi,rax
  4cbef9:	e8 26 76 01 00       	call   4e3524
  4cbefe:	85 c0                	test   eax,eax
  4cbf00:	0f 94 c0             	sete   al
  4cbf03:	84 c0                	test   al,al
  4cbf05:	0f 85 b5 0c 00 00    	jne    4ccbc0
  4cbf0b:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbf12:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cbf19:	66 83 f8 14          	cmp    ax,0x14
  4cbf1d:	7e 25                	jle    4cbf44
  4cbf1f:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbf26:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cbf2c:	be 01 00 00 00       	mov    esi,0x1
  4cbf31:	48 89 c7             	mov    rdi,rax
  4cbf34:	e8 01 89 00 00       	call   4d483a
  4cbf39:	85 c0                	test   eax,eax
  4cbf3b:	7e 07                	jle    4cbf44
  4cbf3d:	b8 01 00 00 00       	mov    eax,0x1
  4cbf42:	eb 05                	jmp    4cbf49
  4cbf44:	b8 00 00 00 00       	mov    eax,0x0
  4cbf49:	84 c0                	test   al,al
  4cbf4b:	0f 84 85 02 00 00    	je     4cc1d6
  4cbf51:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbf58:	8b 90 48 12 00 00    	mov    edx,DWORD PTR [rax+0x1248]
  4cbf5e:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbf65:	8b 80 4c 12 00 00    	mov    eax,DWORD PTR [rax+0x124c]
  4cbf6b:	89 d1                	mov    ecx,edx
  4cbf6d:	29 c1                	sub    ecx,eax
  4cbf6f:	89 c8                	mov    eax,ecx
  4cbf71:	6b d8 64             	imul   ebx,eax,0x64
  4cbf74:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cbf7b:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cbf81:	be 01 00 00 00       	mov    esi,0x1
  4cbf86:	48 89 c7             	mov    rdi,rax
  4cbf89:	e8 ac 88 00 00       	call   4d483a
  4cbf8e:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  4cbf94:	89 da                	mov    edx,ebx
  4cbf96:	89 d0                	mov    eax,edx
  4cbf98:	c1 fa 1f             	sar    edx,0x1f
  4cbf9b:	f7 bd 0c ff ff ff    	idiv   DWORD PTR [rbp-0xf4]
  4cbfa1:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  4cbfa4:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  4cbfab:	83 7d 9c 04          	cmp    DWORD PTR [rbp-0x64],0x4
  4cbfaf:	7f 09                	jg     4cbfba
  4cbfb1:	c7 45 a0 01 00 00 00 	mov    DWORD PTR [rbp-0x60],0x1
  4cbfb8:	eb 34                	jmp    4cbfee
  4cbfba:	83 7d 9c 0e          	cmp    DWORD PTR [rbp-0x64],0xe
  4cbfbe:	7f 09                	jg     4cbfc9
  4cbfc0:	c7 45 a0 02 00 00 00 	mov    DWORD PTR [rbp-0x60],0x2
  4cbfc7:	eb 25                	jmp    4cbfee
  4cbfc9:	83 7d 9c 1d          	cmp    DWORD PTR [rbp-0x64],0x1d
  4cbfcd:	7f 09                	jg     4cbfd8
  4cbfcf:	c7 45 a0 03 00 00 00 	mov    DWORD PTR [rbp-0x60],0x3
  4cbfd6:	eb 16                	jmp    4cbfee
  4cbfd8:	83 7d 9c 31          	cmp    DWORD PTR [rbp-0x64],0x31
  4cbfdc:	7f 09                	jg     4cbfe7
  4cbfde:	c7 45 a0 04 00 00 00 	mov    DWORD PTR [rbp-0x60],0x4
  4cbfe5:	eb 07                	jmp    4cbfee
  4cbfe7:	c7 45 a0 05 00 00 00 	mov    DWORD PTR [rbp-0x60],0x5
  4cbfee:	83 7d a0 05          	cmp    DWORD PTR [rbp-0x60],0x5
  4cbff2:	0f 87 a7 00 00 00    	ja     4cc09f
  4cbff8:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  4cbffb:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  4cc002:	00
  4cc003:	48 8d 05 e2 5b e9 00 	lea    rax,[rip+0xe95be2]        # 1361bec
  4cc00a:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  4cc00d:	48 63 d0             	movsxd rdx,eax
  4cc010:	48 8d 05 d5 5b e9 00 	lea    rax,[rip+0xe95bd5]        # 1361bec
  4cc017:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4cc01b:	ff e0                	jmp    rax
  4cc01d:	c7 45 a0 05 00 00 00 	mov    DWORD PTR [rbp-0x60],0x5
  4cc024:	bf 1e 00 00 00       	mov    edi,0x1e
  4cc029:	e8 d2 89 00 00       	call   4d4a00
  4cc02e:	85 c0                	test   eax,eax
  4cc030:	0f 95 c0             	setne  al
  4cc033:	84 c0                	test   al,al
  4cc035:	75 71                	jne    4cc0a8
  4cc037:	c7 45 a0 04 00 00 00 	mov    DWORD PTR [rbp-0x60],0x4
  4cc03e:	bf 1e 00 00 00       	mov    edi,0x1e
  4cc043:	e8 b8 89 00 00       	call   4d4a00
  4cc048:	85 c0                	test   eax,eax
  4cc04a:	0f 95 c0             	setne  al
  4cc04d:	84 c0                	test   al,al
  4cc04f:	75 5a                	jne    4cc0ab
  4cc051:	c7 45 a0 03 00 00 00 	mov    DWORD PTR [rbp-0x60],0x3
  4cc058:	bf 1e 00 00 00       	mov    edi,0x1e
  4cc05d:	e8 9e 89 00 00       	call   4d4a00
  4cc062:	85 c0                	test   eax,eax
  4cc064:	0f 95 c0             	setne  al
  4cc067:	84 c0                	test   al,al
  4cc069:	75 43                	jne    4cc0ae
  4cc06b:	c7 45 a0 02 00 00 00 	mov    DWORD PTR [rbp-0x60],0x2
  4cc072:	bf 28 00 00 00       	mov    edi,0x28
  4cc077:	e8 84 89 00 00       	call   4d4a00
  4cc07c:	85 c0                	test   eax,eax
  4cc07e:	0f 95 c0             	setne  al
  4cc081:	84 c0                	test   al,al
  4cc083:	75 2c                	jne    4cc0b1
  4cc085:	c7 45 a0 01 00 00 00 	mov    DWORD PTR [rbp-0x60],0x1
  4cc08c:	bf 32 00 00 00       	mov    edi,0x32
  4cc091:	e8 6a 89 00 00       	call   4d4a00
  4cc096:	85 c0                	test   eax,eax
  4cc098:	0f 95 c0             	setne  al
  4cc09b:	84 c0                	test   al,al
  4cc09d:	75 15                	jne    4cc0b4
  4cc09f:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  4cc0a6:	eb 0d                	jmp    4cc0b5
  4cc0a8:	90                   	nop
  4cc0a9:	eb 0a                	jmp    4cc0b5
  4cc0ab:	90                   	nop
  4cc0ac:	eb 07                	jmp    4cc0b5
  4cc0ae:	90                   	nop
  4cc0af:	eb 04                	jmp    4cc0b5
  4cc0b1:	90                   	nop
  4cc0b2:	eb 01                	jmp    4cc0b5
  4cc0b4:	90                   	nop
  4cc0b5:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4cc0b9:	0f 8e 17 01 00 00    	jle    4cc1d6
  4cc0bf:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc0c6:	0f b6 80 50 12 00 00 	movzx  eax,BYTE PTR [rax+0x1250]
  4cc0cd:	84 c0                	test   al,al
  4cc0cf:	74 7b                	je     4cc14c
  4cc0d1:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  4cc0d4:	69 c0 e0 2e 00 00    	imul   eax,eax,0x2ee0
  4cc0da:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  4cc0e1:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  4cc0e8:	b9 01 00 00 00       	mov    ecx,0x1
  4cc0ed:	89 c2                	mov    edx,eax
  4cc0ef:	be 03 00 00 00       	mov    esi,0x3
  4cc0f4:	48 89 df             	mov    rdi,rbx
  4cc0f7:	e8 e4 ea 13 00       	call   60abe0
  4cc0fc:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc103:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cc109:	be 03 00 00 00       	mov    esi,0x3
  4cc10e:	48 89 c7             	mov    rdi,rax
  4cc111:	e8 24 87 00 00       	call   4d483a
  4cc116:	3d 5f ea 00 00       	cmp    eax,0xea5f
  4cc11b:	0f 9f c0             	setg   al
  4cc11e:	84 c0                	test   al,al
  4cc120:	0f 84 9b 00 00 00    	je     4cc1c1
  4cc126:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc12d:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cc133:	b9 00 00 00 00       	mov    ecx,0x0
  4cc138:	ba 60 ea 00 00       	mov    edx,0xea60
  4cc13d:	be 03 00 00 00       	mov    esi,0x3
  4cc142:	48 89 c7             	mov    rdi,rax
  4cc145:	e8 96 ea 13 00       	call   60abe0
  4cc14a:	eb 75                	jmp    4cc1c1
  4cc14c:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  4cc14f:	69 c0 e0 2e 00 00    	imul   eax,eax,0x2ee0
  4cc155:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  4cc15c:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  4cc163:	b9 01 00 00 00       	mov    ecx,0x1
  4cc168:	89 c2                	mov    edx,eax
  4cc16a:	be 04 00 00 00       	mov    esi,0x4
  4cc16f:	48 89 df             	mov    rdi,rbx
  4cc172:	e8 69 ea 13 00       	call   60abe0
  4cc177:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc17e:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cc184:	be 04 00 00 00       	mov    esi,0x4
  4cc189:	48 89 c7             	mov    rdi,rax
  4cc18c:	e8 a9 86 00 00       	call   4d483a
  4cc191:	3d 5f ea 00 00       	cmp    eax,0xea5f
  4cc196:	0f 9f c0             	setg   al
  4cc199:	84 c0                	test   al,al
  4cc19b:	74 24                	je     4cc1c1
  4cc19d:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc1a4:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cc1aa:	b9 00 00 00 00       	mov    ecx,0x0
  4cc1af:	ba 60 ea 00 00       	mov    edx,0xea60
  4cc1b4:	be 04 00 00 00       	mov    esi,0x4
  4cc1b9:	48 89 c7             	mov    rdi,rax
  4cc1bc:	e8 1f ea 13 00       	call   60abe0
  4cc1c1:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc1c8:	48 05 c0 01 00 00    	add    rax,0x1c0
  4cc1ce:	48 89 c7             	mov    rdi,rax
  4cc1d1:	e8 46 b1 13 00       	call   60731c
  4cc1d6:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc1dd:	0f b6 80 d2 00 00 00 	movzx  eax,BYTE PTR [rax+0xd2]
  4cc1e4:	84 c0                	test   al,al
  4cc1e6:	0f 84 cf 00 00 00    	je     4cc2bb
  4cc1ec:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  4cc1f2:	48 8b 8d 28 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd8]
  4cc1f9:	48 63 d0             	movsxd rdx,eax
  4cc1fc:	48 89 d0             	mov    rax,rdx
  4cc1ff:	48 c1 e0 02          	shl    rax,0x2
  4cc203:	48 01 d0             	add    rax,rdx
  4cc206:	48 c1 e0 02          	shl    rax,0x2
  4cc20a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cc20e:	48 05 b0 a8 12 00    	add    rax,0x12a8b0
  4cc214:	8b 00                	mov    eax,DWORD PTR [rax]
  4cc216:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  4cc21c:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc223:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cc22a:	66 83 f8 1d          	cmp    ax,0x1d
  4cc22e:	7f 6a                	jg     4cc29a
  4cc230:	83 bd 54 ff ff ff 03 	cmp    DWORD PTR [rbp-0xac],0x3
  4cc237:	7f 61                	jg     4cc29a
  4cc239:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc240:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  4cc246:	85 c0                	test   eax,eax
  4cc248:	7e 6d                	jle    4cc2b7
  4cc24a:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  4cc250:	89 c2                	mov    edx,eax
  4cc252:	f7 da                	neg    edx
  4cc254:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc25b:	89 d6                	mov    esi,edx
  4cc25d:	48 89 c7             	mov    rdi,rax
  4cc260:	e8 19 5a 01 00       	call   4e1c7e
  4cc265:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc26c:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  4cc272:	85 c0                	test   eax,eax
  4cc274:	79 44                	jns    4cc2ba
  4cc276:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc27d:	8b 80 20 68 00 00    	mov    eax,DWORD PTR [rax+0x6820]
  4cc283:	89 c2                	mov    edx,eax
  4cc285:	f7 da                	neg    edx
  4cc287:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc28e:	89 d6                	mov    esi,edx
  4cc290:	48 89 c7             	mov    rdi,rax
  4cc293:	e8 e6 59 01 00       	call   4e1c7e
  4cc298:	eb 21                	jmp    4cc2bb
  4cc29a:	8b 85 60 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa0]
  4cc2a0:	89 c2                	mov    edx,eax
  4cc2a2:	f7 da                	neg    edx
  4cc2a4:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc2ab:	89 d6                	mov    esi,edx
  4cc2ad:	48 89 c7             	mov    rdi,rax
  4cc2b0:	e8 c9 59 01 00       	call   4e1c7e
  4cc2b5:	eb 04                	jmp    4cc2bb
  4cc2b7:	90                   	nop
  4cc2b8:	eb 01                	jmp    4cc2bb
  4cc2ba:	90                   	nop
  4cc2bb:	48 c7 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],0x0
  4cc2c2:	00 00 00 00
  4cc2c6:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc2cd:	8b 80 40 12 00 00    	mov    eax,DWORD PTR [rax+0x1240]
  4cc2d3:	85 c0                	test   eax,eax
  4cc2d5:	7e 2c                	jle    4cc303
  4cc2d7:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc2de:	8b 90 40 12 00 00    	mov    edx,DWORD PTR [rax+0x1240]
  4cc2e4:	48 8b 05 dd 21 9c 01 	mov    rax,QWORD PTR [rip+0x19c21dd]        # 1e8e4c8
  4cc2eb:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  4cc2f2:	89 d6                	mov    esi,edx
  4cc2f4:	48 89 c7             	mov    rdi,rax
  4cc2f7:	e8 32 f1 fe ff       	call   4bb42e
  4cc2fc:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  4cc303:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4cc30a:	48 8d 88 3c 81 06 00 	lea    rcx,[rax+0x6813c]
  4cc311:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  4cc318:	48 8b 9d 48 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xb8]
  4cc31f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4cc326:	48 89 de             	mov    rsi,rbx
  4cc329:	48 89 c7             	mov    rdi,rax
  4cc32c:	e8 69 24 00 00       	call   4ce79a
  4cc331:	89 85 7c ff ff ff    	mov    DWORD PTR [rbp-0x84],eax
  4cc337:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  4cc33e:	00
  4cc33f:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc346:	0f b6 80 68 02 00 00 	movzx  eax,BYTE PTR [rax+0x268]
  4cc34d:	0f b6 c0             	movzx  eax,al
  4cc350:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  4cc353:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc35a:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cc361:	66 83 f8 4f          	cmp    ax,0x4f
  4cc365:	7f 28                	jg     4cc38f
  4cc367:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc36e:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cc375:	98                   	cwde
  4cc376:	8d 48 01             	lea    ecx,[rax+0x1]
  4cc379:	8b 55 8c             	mov    edx,DWORD PTR [rbp-0x74]
  4cc37c:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4cc383:	89 ce                	mov    esi,ecx
  4cc385:	48 89 c7             	mov    rdi,rax
  4cc388:	e8 8d 08 00 00       	call   4ccc1a
  4cc38d:	eb 05                	jmp    4cc394
  4cc38f:	b8 00 95 ba 0a       	mov    eax,0xaba9500
  4cc394:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  4cc398:	48 81 7d 90 a0 86 01 	cmp    QWORD PTR [rbp-0x70],0x186a0
  4cc39f:	00
  4cc3a0:	7e 34                	jle    4cc3d6
  4cc3a2:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  4cc3a6:	48 ba 4b 59 86 38 d6 	movabs rdx,0x346dc5d63886594b
  4cc3ad:	c5 6d 34
  4cc3b0:	48 89 c8             	mov    rax,rcx
  4cc3b3:	48 f7 ea             	imul   rdx
  4cc3b6:	48 c1 fa 0b          	sar    rdx,0xb
  4cc3ba:	48 89 c8             	mov    rax,rcx
  4cc3bd:	48 c1 f8 3f          	sar    rax,0x3f
  4cc3c1:	48 29 c2             	sub    rdx,rax
  4cc3c4:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  4cc3ca:	48 98                	cdqe
  4cc3cc:	48 0f af c2          	imul   rax,rdx
  4cc3d0:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  4cc3d4:	eb 38                	jmp    4cc40e
  4cc3d6:	8b 85 7c ff ff ff    	mov    eax,DWORD PTR [rbp-0x84]
  4cc3dc:	48 98                	cdqe
  4cc3de:	48 89 c1             	mov    rcx,rax
  4cc3e1:	48 0f af 4d 90       	imul   rcx,QWORD PTR [rbp-0x70]
  4cc3e6:	48 ba 4b 59 86 38 d6 	movabs rdx,0x346dc5d63886594b
  4cc3ed:	c5 6d 34
  4cc3f0:	48 89 c8             	mov    rax,rcx
  4cc3f3:	48 f7 ea             	imul   rdx
  4cc3f6:	48 c1 fa 0b          	sar    rdx,0xb
  4cc3fa:	48 89 c8             	mov    rax,rcx
  4cc3fd:	48 c1 f8 3f          	sar    rax,0x3f
  4cc401:	48 89 d1             	mov    rcx,rdx
  4cc404:	48 29 c1             	sub    rcx,rax
  4cc407:	48 89 c8             	mov    rax,rcx
  4cc40a:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  4cc40e:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc415:	48 8b 80 00 18 00 00 	mov    rax,QWORD PTR [rax+0x1800]
  4cc41c:	48 89 c2             	mov    rdx,rax
  4cc41f:	48 2b 55 80          	sub    rdx,QWORD PTR [rbp-0x80]
  4cc423:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc42a:	48 89 90 00 18 00 00 	mov    QWORD PTR [rax+0x1800],rdx
  4cc431:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc438:	48 8b 90 00 18 00 00 	mov    rdx,QWORD PTR [rax+0x1800]
  4cc43f:	48 b8 00 6c ca 52 9a 	movabs rax,0x3b9a52ca6c00
  4cc446:	3b 00 00
  4cc449:	48 39 c2             	cmp    rdx,rax
  4cc44c:	7e 4d                	jle    4cc49b
  4cc44e:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc455:	c7 80 00 18 00 00 00 	mov    DWORD PTR [rax+0x1800],0x52ca6c00
  4cc45c:	6c ca 52
  4cc45f:	c7 80 04 18 00 00 9a 	mov    DWORD PTR [rax+0x1804],0x3b9a
  4cc466:	3b 00 00
  4cc469:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc470:	48 05 ac 00 00 00    	add    rax,0xac
  4cc476:	48 89 c1             	mov    rcx,rax
  4cc479:	48 8d 15 f8 56 e9 00 	lea    rdx,[rip+0xe956f8]        # 1361b78
  4cc480:	be 01 00 00 00       	mov    esi,0x1
  4cc485:	48 8b 05 b4 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1cb4]        # 1e8e140
  4cc48c:	48 89 c7             	mov    rdi,rax
  4cc48f:	b8 00 00 00 00       	mov    eax,0x0
  4cc494:	e8 bd 32 a9 00       	call   f5f756
  4cc499:	eb 68                	jmp    4cc503
  4cc49b:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc4a2:	48 8b 90 00 18 00 00 	mov    rdx,QWORD PTR [rax+0x1800]
  4cc4a9:	48 b8 00 94 35 ad 65 	movabs rax,0xffffc465ad359400
  4cc4b0:	c4 ff ff
  4cc4b3:	48 39 c2             	cmp    rdx,rax
  4cc4b6:	7d 4b                	jge    4cc503
  4cc4b8:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc4bf:	c7 80 00 18 00 00 00 	mov    DWORD PTR [rax+0x1800],0xad359400
  4cc4c6:	94 35 ad
  4cc4c9:	c7 80 04 18 00 00 65 	mov    DWORD PTR [rax+0x1804],0xffffc465
  4cc4d0:	c4 ff ff
  4cc4d3:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc4da:	48 05 ac 00 00 00    	add    rax,0xac
  4cc4e0:	48 89 c1             	mov    rcx,rax
  4cc4e3:	48 8d 15 b6 56 e9 00 	lea    rdx,[rip+0xe956b6]        # 1361ba0
  4cc4ea:	be 01 00 00 00       	mov    esi,0x1
  4cc4ef:	48 8b 05 4a 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1c4a]        # 1e8e140
  4cc4f6:	48 89 c7             	mov    rdi,rax
  4cc4f9:	b8 00 00 00 00       	mov    eax,0x0
  4cc4fe:	e8 53 32 a9 00       	call   f5f756
  4cc503:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc50a:	48 8b 88 00 18 00 00 	mov    rcx,QWORD PTR [rax+0x1800]
  4cc511:	48 8b 05 a8 0c 9c 01 	mov    rax,QWORD PTR [rip+0x19c0ca8]        # 1e8d1c0
  4cc518:	48 8d 90 00 1c 06 00 	lea    rdx,[rax+0x61c00]
  4cc51f:	48 8b 05 9a 0c 9c 01 	mov    rax,QWORD PTR [rip+0x19c0c9a]        # 1e8d1c0
  4cc526:	48 8d b8 00 1b 06 00 	lea    rdi,[rax+0x61b00]
  4cc52d:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc534:	48 8d b0 ac 00 00 00 	lea    rsi,[rax+0xac]
  4cc53b:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc542:	48 8d 98 80 03 00 00 	lea    rbx,[rax+0x380]
  4cc549:	48 8b 05 70 0c 9c 01 	mov    rax,QWORD PTR [rip+0x19c0c70]        # 1e8d1c0
  4cc550:	48 8d 80 00 f0 05 00 	lea    rax,[rax+0x5f000]
  4cc557:	4c 8b 45 80          	mov    r8,QWORD PTR [rbp-0x80]
  4cc55b:	48 89 4c 24 08       	mov    QWORD PTR [rsp+0x8],rcx
  4cc560:	48 89 14 24          	mov    QWORD PTR [rsp],rdx
  4cc564:	4d 89 c1             	mov    r9,r8
  4cc567:	49 89 f8             	mov    r8,rdi
  4cc56a:	48 8d 0d 51 56 e9 00 	lea    rcx,[rip+0xe95651]        # 1361bc2
  4cc571:	48 89 f2             	mov    rdx,rsi
  4cc574:	48 89 de             	mov    rsi,rbx
  4cc577:	48 89 c7             	mov    rdi,rax
  4cc57a:	b8 00 00 00 00       	mov    eax,0x0
  4cc57f:	e8 9c d5 59 00       	call   a69b20
  4cc584:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4cc58b:	48 8d 88 8c 80 06 00 	lea    rcx,[rax+0x6808c]
  4cc592:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  4cc599:	48 8b 9d 48 ff ff ff 	mov    rbx,QWORD PTR [rbp-0xb8]
  4cc5a0:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  4cc5a7:	48 89 de             	mov    rsi,rbx
  4cc5aa:	48 89 c7             	mov    rdi,rax
  4cc5ad:	e8 e8 21 00 00       	call   4ce79a
  4cc5b2:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  4cc5b5:	8b 4d 98             	mov    ecx,DWORD PTR [rbp-0x68]
  4cc5b8:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  4cc5bd:	89 c8                	mov    eax,ecx
  4cc5bf:	f7 ea                	imul   edx
  4cc5c1:	c1 fa 05             	sar    edx,0x5
  4cc5c4:	89 c8                	mov    eax,ecx
  4cc5c6:	c1 f8 1f             	sar    eax,0x1f
  4cc5c9:	29 c2                	sub    edx,eax
  4cc5cb:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc5d2:	48 05 a8 03 00 00    	add    rax,0x3a8
  4cc5d8:	89 d6                	mov    esi,edx
  4cc5da:	48 89 c7             	mov    rdi,rax
  4cc5dd:	e8 8e c3 29 00       	call   768970
  4cc5e2:	8b 85 54 ff ff ff    	mov    eax,DWORD PTR [rbp-0xac]
  4cc5e8:	48 8b 8d 28 ff ff ff 	mov    rcx,QWORD PTR [rbp-0xd8]
  4cc5ef:	48 63 d0             	movsxd rdx,eax
  4cc5f2:	48 89 d0             	mov    rax,rdx
  4cc5f5:	48 c1 e0 02          	shl    rax,0x2
  4cc5f9:	48 01 d0             	add    rax,rdx
  4cc5fc:	48 c1 e0 02          	shl    rax,0x2
  4cc600:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  4cc604:	48 05 b0 a8 12 00    	add    rax,0x12a8b0
  4cc60a:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  4cc60d:	89 85 60 ff ff ff    	mov    DWORD PTR [rbp-0xa0],eax
  4cc613:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc61a:	48 05 a8 03 00 00    	add    rax,0x3a8
  4cc620:	be 02 00 00 00       	mov    esi,0x2
  4cc625:	48 89 c7             	mov    rdi,rax
  4cc628:	e8 57 83 00 00       	call   4d4984
  4cc62d:	89 85 58 ff ff ff    	mov    DWORD PTR [rbp-0xa8],eax
  4cc633:	c7 85 5c ff ff ff 00 	mov    DWORD PTR [rbp-0xa4],0x0
  4cc63a:	00 00 00
  4cc63d:	81 bd 58 ff ff ff 40 	cmp    DWORD PTR [rbp-0xa8],0xf4240
  4cc644:	42 0f 00
  4cc647:	7e 2c                	jle    4cc675
  4cc649:	8b 8d 58 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xa8]
  4cc64f:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  4cc654:	89 c8                	mov    eax,ecx
  4cc656:	f7 ea                	imul   edx
  4cc658:	c1 fa 05             	sar    edx,0x5
  4cc65b:	89 c8                	mov    eax,ecx
  4cc65d:	c1 f8 1f             	sar    eax,0x1f
  4cc660:	89 d1                	mov    ecx,edx
  4cc662:	29 c1                	sub    ecx,eax
  4cc664:	89 c8                	mov    eax,ecx
  4cc666:	0f af 85 60 ff ff ff 	imul   eax,DWORD PTR [rbp-0xa0]
  4cc66d:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  4cc673:	eb 2c                	jmp    4cc6a1
  4cc675:	8b 85 58 ff ff ff    	mov    eax,DWORD PTR [rbp-0xa8]
  4cc67b:	89 c1                	mov    ecx,eax
  4cc67d:	0f af 8d 60 ff ff ff 	imul   ecx,DWORD PTR [rbp-0xa0]
  4cc684:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  4cc689:	89 c8                	mov    eax,ecx
  4cc68b:	f7 ea                	imul   edx
  4cc68d:	c1 fa 05             	sar    edx,0x5
  4cc690:	89 c8                	mov    eax,ecx
  4cc692:	c1 f8 1f             	sar    eax,0x1f
  4cc695:	89 d1                	mov    ecx,edx
  4cc697:	29 c1                	sub    ecx,eax
  4cc699:	89 c8                	mov    eax,ecx
  4cc69b:	89 85 5c ff ff ff    	mov    DWORD PTR [rbp-0xa4],eax
  4cc6a1:	8b 9d 5c ff ff ff    	mov    ebx,DWORD PTR [rbp-0xa4]
  4cc6a7:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc6ae:	48 8d 0d 22 55 e9 00 	lea    rcx,[rip+0xe95522]        # 1361bd7
  4cc6b5:	ba 01 00 00 00       	mov    edx,0x1
  4cc6ba:	89 de                	mov    esi,ebx
  4cc6bc:	48 89 c7             	mov    rdi,rax
  4cc6bf:	e8 ba 20 01 00       	call   4de77e
  4cc6c4:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc6cb:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  4cc6d2:	48 8d 8d 44 ff ff ff 	lea    rcx,[rbp-0xbc]
  4cc6d9:	48 89 ce             	mov    rsi,rcx
  4cc6dc:	48 89 c7             	mov    rdi,rax
  4cc6df:	e8 a6 35 13 00       	call   5ffc8a
  4cc6e4:	8b 8d 40 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc0]
  4cc6ea:	8b 95 44 ff ff ff    	mov    edx,DWORD PTR [rbp-0xbc]
  4cc6f0:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc6f7:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4cc6fa:	8b 9d 5c ff ff ff    	mov    ebx,DWORD PTR [rbp-0xa4]
  4cc700:	41 b9 00 00 00 00    	mov    r9d,0x0
  4cc706:	41 89 d8             	mov    r8d,ebx
  4cc709:	89 c6                	mov    esi,eax
  4cc70b:	48 8b 05 b6 1d 9c 01 	mov    rax,QWORD PTR [rip+0x19c1db6]        # 1e8e4c8
  4cc712:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4cc719:	e8 fa e5 2a 00       	call   77ad18
  4cc71e:	48 8b 05 9b 0a 9c 01 	mov    rax,QWORD PTR [rip+0x19c0a9b]        # 1e8d1c0
  4cc725:	48 8d 88 00 1d 06 00 	lea    rcx,[rax+0x61d00]
  4cc72c:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc733:	48 8d 90 ac 00 00 00 	lea    rdx,[rax+0xac]
  4cc73a:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc741:	48 8d 98 80 03 00 00 	lea    rbx,[rax+0x380]
  4cc748:	48 8b 05 71 0a 9c 01 	mov    rax,QWORD PTR [rip+0x19c0a71]        # 1e8d1c0
  4cc74f:	48 8d 80 00 f1 05 00 	lea    rax,[rax+0x5f100]
  4cc756:	8b b5 5c ff ff ff    	mov    esi,DWORD PTR [rbp-0xa4]
  4cc75c:	41 89 f1             	mov    r9d,esi
  4cc75f:	49 89 c8             	mov    r8,rcx
  4cc762:	48 8d 0d 7a 54 e9 00 	lea    rcx,[rip+0xe9547a]        # 1361be3
  4cc769:	48 89 de             	mov    rsi,rbx
  4cc76c:	48 89 c7             	mov    rdi,rax
  4cc76f:	b8 00 00 00 00       	mov    eax,0x0
  4cc774:	e8 a7 d3 59 00       	call   a69b20
  4cc779:	48 8b 85 48 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb8]
  4cc780:	48 05 a8 03 00 00    	add    rax,0x3a8
  4cc786:	48 89 c7             	mov    rdi,rax
  4cc789:	e8 e4 81 00 00       	call   4d4972
  4cc78e:	89 c1                	mov    ecx,eax
  4cc790:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc797:	ba 01 00 00 00       	mov    edx,0x1
  4cc79c:	89 ce                	mov    esi,ecx
  4cc79e:	48 89 c7             	mov    rdi,rax
  4cc7a1:	e8 56 74 0f 00       	call   5c3bfc
  4cc7a6:	e9 16 04 00 00       	jmp    4ccbc1
  4cc7ab:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc7b2:	48 8d 95 38 ff ff ff 	lea    rdx,[rbp-0xc8]
  4cc7b9:	48 8d 8d 3c ff ff ff 	lea    rcx,[rbp-0xc4]
  4cc7c0:	48 89 ce             	mov    rsi,rcx
  4cc7c3:	48 89 c7             	mov    rdi,rax
  4cc7c6:	e8 bf 34 13 00       	call   5ffc8a
  4cc7cb:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  4cc7d1:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc7d4:	48 8b 05 ed 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1ced]        # 1e8e4c8
  4cc7db:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cc7e2:	8b 95 18 ff ff ff    	mov    edx,DWORD PTR [rbp-0xe8]
  4cc7e8:	89 d6                	mov    esi,edx
  4cc7ea:	48 89 c7             	mov    rdi,rax
  4cc7ed:	e8 4a 87 00 00       	call   4d4f3c
  4cc7f2:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4cc7f6:	48 83 7d a8 00       	cmp    QWORD PTR [rbp-0x58],0x0
  4cc7fb:	74 32                	je     4cc82f
  4cc7fd:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4cc801:	8b 80 78 01 00 00    	mov    eax,DWORD PTR [rax+0x178]
  4cc807:	85 c0                	test   eax,eax
  4cc809:	7e 24                	jle    4cc82f
  4cc80b:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4cc80f:	48 05 28 5f 00 00    	add    rax,0x5f28
  4cc815:	48 89 c7             	mov    rdi,rax
  4cc818:	e8 9f ed 06 00       	call   53b5bc
  4cc81d:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc820:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  4cc824:	75 09                	jne    4cc82f
  4cc826:	8b 85 18 ff ff ff    	mov    eax,DWORD PTR [rbp-0xe8]
  4cc82c:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  4cc82f:	48 8b 05 92 1c 9c 01 	mov    rax,QWORD PTR [rip+0x19c1c92]        # 1e8e4c8
  4cc836:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cc83d:	8b 55 a4             	mov    edx,DWORD PTR [rbp-0x5c]
  4cc840:	89 d6                	mov    esi,edx
  4cc842:	48 89 c7             	mov    rdi,rax
  4cc845:	e8 f2 86 00 00       	call   4d4f3c
  4cc84a:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  4cc84e:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc855:	8b 80 20 12 00 00    	mov    eax,DWORD PTR [rax+0x1220]
  4cc85b:	25 ff ff 00 00       	and    eax,0xffff
  4cc860:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4cc863:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc86a:	8b 80 20 12 00 00    	mov    eax,DWORD PTR [rax+0x1220]
  4cc870:	c1 f8 10             	sar    eax,0x10
  4cc873:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4cc876:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4cc87d:	8b 45 bc             	mov    eax,DWORD PTR [rbp-0x44]
  4cc880:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  4cc883:	7e 1d                	jle    4cc8a2
  4cc885:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cc888:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4cc88b:	89 d1                	mov    ecx,edx
  4cc88d:	29 c1                	sub    ecx,eax
  4cc88f:	89 c8                	mov    eax,ecx
  4cc891:	89 c7                	mov    edi,eax
  4cc893:	e8 2e 60 a9 00       	call   f628c6
  4cc898:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4cc89b:	01 d0                	add    eax,edx
  4cc89d:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4cc8a0:	eb 06                	jmp    4cc8a8
  4cc8a2:	8b 45 b8             	mov    eax,DWORD PTR [rbp-0x48]
  4cc8a5:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  4cc8a8:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc8af:	48 8b 80 18 12 00 00 	mov    rax,QWORD PTR [rax+0x1218]
  4cc8b6:	48 85 c0             	test   rax,rax
  4cc8b9:	0f 84 89 00 00 00    	je     4cc948
  4cc8bf:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4cc8c6:	eb 73                	jmp    4cc93b
  4cc8c8:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4cc8cd:	74 1d                	je     4cc8ec
  4cc8cf:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4cc8d3:	48 05 38 68 00 00    	add    rax,0x6838
  4cc8d9:	48 89 c7             	mov    rdi,rax
  4cc8dc:	e8 07 d8 5d 00       	call   aaa0e8
  4cc8e1:	85 c0                	test   eax,eax
  4cc8e3:	75 07                	jne    4cc8ec
  4cc8e5:	b8 01 00 00 00       	mov    eax,0x1
  4cc8ea:	eb 05                	jmp    4cc8f1
  4cc8ec:	b8 00 00 00 00       	mov    eax,0x0
  4cc8f1:	84 c0                	test   al,al
  4cc8f3:	74 42                	je     4cc937
  4cc8f5:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc8fc:	48 8b 98 18 12 00 00 	mov    rbx,QWORD PTR [rax+0x1218]
  4cc903:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  4cc909:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  4cc90f:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc916:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4cc919:	8b 75 a4             	mov    esi,DWORD PTR [rbp-0x5c]
  4cc91c:	41 89 f1             	mov    r9d,esi
  4cc91f:	49 89 d8             	mov    r8,rbx
  4cc922:	89 c6                	mov    esi,eax
  4cc924:	48 8b 05 9d 1b 9c 01 	mov    rax,QWORD PTR [rip+0x19c1b9d]        # 1e8e4c8
  4cc92b:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4cc932:	e8 a5 db 2a 00       	call   77a4dc
  4cc937:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  4cc93b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  4cc93e:	3b 45 c0             	cmp    eax,DWORD PTR [rbp-0x40]
  4cc941:	0f 9c c0             	setl   al
  4cc944:	84 c0                	test   al,al
  4cc946:	75 80                	jne    4cc8c8
  4cc948:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc94f:	be 00 00 20 00       	mov    esi,0x200000
  4cc954:	48 89 c7             	mov    rdi,rax
  4cc957:	e8 86 7f 00 00       	call   4d48e2
  4cc95c:	85 c0                	test   eax,eax
  4cc95e:	0f 95 c0             	setne  al
  4cc961:	84 c0                	test   al,al
  4cc963:	0f 84 57 01 00 00    	je     4ccac0
  4cc969:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  4cc970:	eb 3f                	jmp    4cc9b1
  4cc972:	8b 5d d0             	mov    ebx,DWORD PTR [rbp-0x30]
  4cc975:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc97c:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cc983:	98                   	cwde
  4cc984:	8b 55 d0             	mov    edx,DWORD PTR [rbp-0x30]
  4cc987:	89 c6                	mov    esi,eax
  4cc989:	48 8b 05 c0 f4 9b 01 	mov    rax,QWORD PTR [rip+0x19bf4c0]        # 1e8be50
  4cc990:	48 89 c7             	mov    rdi,rax
  4cc993:	e8 d8 9e 43 00       	call   906870
  4cc998:	48 8b 15 29 1b 9c 01 	mov    rdx,QWORD PTR [rip+0x19c1b29]        # 1e8e4c8
  4cc99f:	48 63 cb             	movsxd rcx,ebx
  4cc9a2:	48 81 c1 d4 ba 04 00 	add    rcx,0x4bad4
  4cc9a9:	89 44 8a 04          	mov    DWORD PTR [rdx+rcx*4+0x4],eax
  4cc9ad:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  4cc9b1:	83 7d d0 02          	cmp    DWORD PTR [rbp-0x30],0x2
  4cc9b5:	0f 9e c0             	setle  al
  4cc9b8:	84 c0                	test   al,al
  4cc9ba:	75 b6                	jne    4cc972
  4cc9bc:	c7 85 34 ff ff ff 00 	mov    DWORD PTR [rbp-0xcc],0x0
  4cc9c3:	00 00 00
  4cc9c6:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cc9cd:	0f b7 80 d6 00 00 00 	movzx  eax,WORD PTR [rax+0xd6]
  4cc9d4:	98                   	cwde
  4cc9d5:	48 8d 95 34 ff ff ff 	lea    rdx,[rbp-0xcc]
  4cc9dc:	89 c6                	mov    esi,eax
  4cc9de:	48 8b 05 6b f4 9b 01 	mov    rax,QWORD PTR [rip+0x19bf46b]        # 1e8be50
  4cc9e5:	48 89 c7             	mov    rdi,rax
  4cc9e8:	e8 e9 9e 43 00       	call   9068d6
  4cc9ed:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4cc9f1:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  4cc9f6:	0f 84 90 00 00 00    	je     4cca8c
  4cc9fc:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  4cca02:	85 c0                	test   eax,eax
  4cca04:	0f 8e 82 00 00 00    	jle    4cca8c
  4cca0a:	c7 45 d4 00 00 00 00 	mov    DWORD PTR [rbp-0x2c],0x0
  4cca11:	eb 69                	jmp    4cca7c
  4cca13:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4cca18:	74 1d                	je     4cca37
  4cca1a:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4cca1e:	48 05 38 68 00 00    	add    rax,0x6838
  4cca24:	48 89 c7             	mov    rdi,rax
  4cca27:	e8 bc d6 5d 00       	call   aaa0e8
  4cca2c:	85 c0                	test   eax,eax
  4cca2e:	75 07                	jne    4cca37
  4cca30:	b8 01 00 00 00       	mov    eax,0x1
  4cca35:	eb 05                	jmp    4cca3c
  4cca37:	b8 00 00 00 00       	mov    eax,0x0
  4cca3c:	84 c0                	test   al,al
  4cca3e:	74 38                	je     4cca78
  4cca40:	8b 8d 38 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xc8]
  4cca46:	8b 95 3c ff ff ff    	mov    edx,DWORD PTR [rbp-0xc4]
  4cca4c:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4cca53:	8b 40 74             	mov    eax,DWORD PTR [rax+0x74]
  4cca56:	8b 75 a4             	mov    esi,DWORD PTR [rbp-0x5c]
  4cca59:	48 8b 5d c8          	mov    rbx,QWORD PTR [rbp-0x38]
  4cca5d:	41 89 f1             	mov    r9d,esi
  4cca60:	49 89 d8             	mov    r8,rbx
  4cca63:	89 c6                	mov    esi,eax
  4cca65:	48 8b 05 5c 1a 9c 01 	mov    rax,QWORD PTR [rip+0x19c1a5c]        # 1e8e4c8
  4cca6c:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4cca73:	e8 64 da 2a 00       	call   77a4dc
  4cca78:	83 45 d4 01          	add    DWORD PTR [rbp-0x2c],0x1
  4cca7c:	8b 85 34 ff ff ff    	mov    eax,DWORD PTR [rbp-0xcc]
  4cca82:	39 45 d4             	cmp    DWORD PTR [rbp-0x2c],eax
  4cca85:	0f 9c c0             	setl   al
  4cca88:	84 c0                	test   al,al
  4cca8a:	75 87                	jne    4cca13
  4cca8c:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4cca93:	eb 20                	jmp    4ccab5
  4cca95:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  4cca98:	48 8b 05 29 1a 9c 01 	mov    rax,QWORD PTR [rip+0x19c1a29]        # 1e8e4c8
  4cca9f:	48 63 d2             	movsxd rdx,edx
  4ccaa2:	48 81 c2 d4 ba 04 00 	add    rdx,0x4bad4
  4ccaa9:	c7 44 90 04 00 00 00 	mov    DWORD PTR [rax+rdx*4+0x4],0x0
  4ccab0:	00
  4ccab1:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  4ccab5:	83 7d d8 02          	cmp    DWORD PTR [rbp-0x28],0x2
  4ccab9:	0f 9e c0             	setle  al
  4ccabc:	84 c0                	test   al,al
  4ccabe:	75 d5                	jne    4cca95
  4ccac0:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  4ccac7:	e9 cc 00 00 00       	jmp    4ccb98
  4ccacc:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  4ccad1:	74 1d                	je     4ccaf0
  4ccad3:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  4ccad7:	48 05 38 68 00 00    	add    rax,0x6838
  4ccadd:	48 89 c7             	mov    rdi,rax
  4ccae0:	e8 03 d6 5d 00       	call   aaa0e8
  4ccae5:	85 c0                	test   eax,eax
  4ccae7:	75 07                	jne    4ccaf0
  4ccae9:	b8 01 00 00 00       	mov    eax,0x1
  4ccaee:	eb 05                	jmp    4ccaf5
  4ccaf0:	b8 00 00 00 00       	mov    eax,0x0
  4ccaf5:	84 c0                	test   al,al
  4ccaf7:	0f 84 97 00 00 00    	je     4ccb94
  4ccafd:	44 8b ad 38 ff ff ff 	mov    r13d,DWORD PTR [rbp-0xc8]
  4ccb04:	44 8b a5 3c ff ff ff 	mov    r12d,DWORD PTR [rbp-0xc4]
  4ccb0b:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4ccb12:	8b 58 74             	mov    ebx,DWORD PTR [rax+0x74]
  4ccb15:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4ccb18:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  4ccb1f:	48 81 c2 28 12 00 00 	add    rdx,0x1228
  4ccb26:	48 89 c6             	mov    rsi,rax
  4ccb29:	48 89 d7             	mov    rdi,rdx
  4ccb2c:	e8 b1 82 00 00       	call   4d4de2
  4ccb31:	8b 10                	mov    edx,DWORD PTR [rax]
  4ccb33:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  4ccb36:	45 89 e9             	mov    r9d,r13d
  4ccb39:	45 89 e0             	mov    r8d,r12d
  4ccb3c:	89 d9                	mov    ecx,ebx
  4ccb3e:	89 c6                	mov    esi,eax
  4ccb40:	48 8b 05 81 19 9c 01 	mov    rax,QWORD PTR [rip+0x19c1981]        # 1e8e4c8
  4ccb47:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4ccb4e:	e8 eb de 2a 00       	call   77aa3e
  4ccb53:	85 c0                	test   eax,eax
  4ccb55:	0f 94 c0             	sete   al
  4ccb58:	84 c0                	test   al,al
  4ccb5a:	74 38                	je     4ccb94
  4ccb5c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  4ccb5f:	48 8b 95 20 ff ff ff 	mov    rdx,QWORD PTR [rbp-0xe0]
  4ccb66:	48 81 c2 28 12 00 00 	add    rdx,0x1228
  4ccb6d:	48 89 c6             	mov    rsi,rax
  4ccb70:	48 89 d7             	mov    rdi,rdx
  4ccb73:	e8 6a 82 00 00       	call   4d4de2
  4ccb78:	8b 00                	mov    eax,DWORD PTR [rax]
  4ccb7a:	ba 00 00 00 00       	mov    edx,0x0
  4ccb7f:	89 c6                	mov    esi,eax
  4ccb81:	48 8b 05 40 19 9c 01 	mov    rax,QWORD PTR [rip+0x19c1940]        # 1e8e4c8
  4ccb88:	48 8d b8 00 aa 12 00 	lea    rdi,[rax+0x12aa00]
  4ccb8f:	e8 84 d2 2a 00       	call   779e18
  4ccb94:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  4ccb98:	8b 5d dc             	mov    ebx,DWORD PTR [rbp-0x24]
  4ccb9b:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  4ccba2:	48 05 28 12 00 00    	add    rax,0x1228
  4ccba8:	48 89 c7             	mov    rdi,rax
  4ccbab:	e8 08 82 00 00       	call   4d4db8
  4ccbb0:	48 39 c3             	cmp    rbx,rax
  4ccbb3:	0f 92 c0             	setb   al
  4ccbb6:	84 c0                	test   al,al
  4ccbb8:	0f 85 0e ff ff ff    	jne    4ccacc
  4ccbbe:	eb 01                	jmp    4ccbc1
  4ccbc0:	90                   	nop
  4ccbc1:	48 81 c4 f8 00 00 00 	add    rsp,0xf8
  4ccbc8:	5b                   	pop    rbx
  4ccbc9:	41 5c                	pop    r12
  4ccbcb:	41 5d                	pop    r13
  4ccbcd:	c9                   	leave
  4ccbce:	c3                   	ret
