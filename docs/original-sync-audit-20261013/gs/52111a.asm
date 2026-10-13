
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

000000000052111a:
  52111a:	55                   	push   rbp
  52111b:	48 89 e5             	mov    rbp,rsp
  52111e:	53                   	push   rbx
  52111f:	48 83 ec 78          	sub    rsp,0x78
  521123:	48 89 7d 98          	mov    QWORD PTR [rbp-0x68],rdi
  521127:	48 89 75 90          	mov    QWORD PTR [rbp-0x70],rsi
  52112b:	48 89 55 88          	mov    QWORD PTR [rbp-0x78],rdx
  52112f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  521133:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  521137:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  52113b:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  52113e:	85 c0                	test   eax,eax
  521140:	75 0a                	jne    52114c
  521142:	b8 01 00 00 00       	mov    eax,0x1
  521147:	e9 ae 01 00 00       	jmp    5212fa
  52114c:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  521150:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  521154:	8b 40 0e             	mov    eax,DWORD PTR [rax+0xe]
  521157:	48 98                	cdqe
  521159:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  52115d:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  521161:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  521165:	8b 00                	mov    eax,DWORD PTR [rax]
  521167:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  52116a:	83 7d bc 00          	cmp    DWORD PTR [rbp-0x44],0x0
  52116e:	0f 8e 81 01 00 00    	jle    5212f5
  521174:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  521178:	48 83 c0 04          	add    rax,0x4
  52117c:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  521180:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  521184:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  52118b:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  521191:	48 8b 05 30 d3 96 01 	mov    rax,QWORD PTR [rip+0x196d330]        # 1e8e4c8
  521198:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  52119f:	89 d6                	mov    esi,edx
  5211a1:	48 89 c7             	mov    rdi,rax
  5211a4:	e8 85 a2 f9 ff       	call   4bb42e
  5211a9:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  5211ad:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  5211b2:	0f 84 3d 01 00 00    	je     5212f5
  5211b8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5211bc:	48 05 d8 14 00 00    	add    rax,0x14d8
  5211c2:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  5211c6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5211cd:	e9 12 01 00 00       	jmp    5212e4
  5211d2:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5211d6:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  5211da:	0f bf d0             	movsx  edx,ax
  5211dd:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5211e1:	0f b7 00             	movzx  eax,WORD PTR [rax]
  5211e4:	98                   	cwde
  5211e5:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  5211eb:	b9 00 00 00 00       	mov    ecx,0x0
  5211f0:	89 c6                	mov    esi,eax
  5211f2:	48 8b 05 27 c7 96 01 	mov    rax,QWORD PTR [rip+0x196c727]        # 1e8d920
  5211f9:	48 89 c7             	mov    rdi,rax
  5211fc:	e8 3f ef 19 00       	call   6c0140
  521201:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  521205:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  52120a:	0f 84 c7 00 00 00    	je     5212d7
  521210:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  521214:	48 8b 00             	mov    rax,QWORD PTR [rax]
  521217:	48 83 c0 10          	add    rax,0x10
  52121b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  52121e:	48 8b 55 e0          	mov    rdx,QWORD PTR [rbp-0x20]
  521222:	be 06 00 00 00       	mov    esi,0x6
  521227:	48 89 d7             	mov    rdi,rdx
  52122a:	ff d0                	call   rax
  52122c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  52122f:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  521233:	0f b7 00             	movzx  eax,WORD PTR [rax]
  521236:	98                   	cwde
  521237:	89 c6                	mov    esi,eax
  521239:	48 8b 05 e0 c6 96 01 	mov    rax,QWORD PTR [rip+0x196c6e0]        # 1e8d920
  521240:	48 89 c7             	mov    rdi,rax
  521243:	e8 2e b5 00 00       	call   52c776
  521248:	85 c0                	test   eax,eax
  52124a:	74 13                	je     52125f
  52124c:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  521250:	74 0d                	je     52125f
  521252:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  521256:	74 07                	je     52125f
  521258:	b8 01 00 00 00       	mov    eax,0x1
  52125d:	eb 05                	jmp    521264
  52125f:	b8 00 00 00 00       	mov    eax,0x0
  521264:	84 c0                	test   al,al
  521266:	75 72                	jne    5212da
  521268:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  52126c:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  521270:	0f bf d0             	movsx  edx,ax
  521273:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  521277:	0f b7 00             	movzx  eax,WORD PTR [rax]
  52127a:	0f bf d8             	movsx  ebx,ax
  52127d:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  521281:	41 b8 01 00 00 00    	mov    r8d,0x1
  521287:	b9 01 00 00 00       	mov    ecx,0x1
  52128c:	89 de                	mov    esi,ebx
  52128e:	48 89 c7             	mov    rdi,rax
  521291:	e8 b6 1b 19 00       	call   6b2e4c
  521296:	84 c0                	test   al,al
  521298:	74 41                	je     5212db
  52129a:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  52129e:	0f b7 40 02          	movzx  eax,WORD PTR [rax+0x2]
  5212a2:	0f bf c8             	movsx  ecx,ax
  5212a5:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5212a9:	0f b7 00             	movzx  eax,WORD PTR [rax]
  5212ac:	0f bf d0             	movsx  edx,ax
  5212af:	48 8b 45 98          	mov    rax,QWORD PTR [rbp-0x68]
  5212b3:	48 8b 80 10 00 04 00 	mov    rax,QWORD PTR [rax+0x40010]
  5212ba:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  5212c0:	89 c6                	mov    esi,eax
  5212c2:	48 8b 05 1f b7 96 01 	mov    rax,QWORD PTR [rip+0x196b71f]        # 1e8c9e8
  5212c9:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5212d0:	e8 15 b4 12 00       	call   64c6ea
  5212d5:	eb 04                	jmp    5212db
  5212d7:	90                   	nop
  5212d8:	eb 01                	jmp    5212db
  5212da:	90                   	nop
  5212db:	83 45 dc 01          	add    DWORD PTR [rbp-0x24],0x1
  5212df:	48 83 45 c0 04       	add    QWORD PTR [rbp-0x40],0x4
  5212e4:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5212e7:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  5212ea:	0f 9c c0             	setl   al
  5212ed:	84 c0                	test   al,al
  5212ef:	0f 85 dd fe ff ff    	jne    5211d2
  5212f5:	b8 01 00 00 00       	mov    eax,0x1
  5212fa:	48 83 c4 78          	add    rsp,0x78
  5212fe:	5b                   	pop    rbx
  5212ff:	c9                   	leave
  521300:	c3                   	ret
