
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005f6eec <.data+0x1f6eec>:
  5f6eec:	55                   	push   rbp
  5f6eed:	48 89 e5             	mov    rbp,rsp
  5f6ef0:	41 54                	push   r12
  5f6ef2:	53                   	push   rbx
  5f6ef3:	48 81 ec f0 05 00 00 	sub    rsp,0x5f0
  5f6efa:	48 89 bd 38 fa ff ff 	mov    QWORD PTR [rbp-0x5c8],rdi
  5f6f01:	48 89 b5 30 fa ff ff 	mov    QWORD PTR [rbp-0x5d0],rsi
  5f6f08:	48 89 95 28 fa ff ff 	mov    QWORD PTR [rbp-0x5d8],rdx
  5f6f0f:	48 8b 95 28 fa ff ff 	mov    rdx,QWORD PTR [rbp-0x5d8]
  5f6f16:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f6f1d:	48 89 d6             	mov    rsi,rdx
  5f6f20:	48 89 c7             	mov    rdi,rax
  5f6f23:	e8 8a 0e 00 00       	call   0x5f7db2
  5f6f28:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f2f:	48 89 c7             	mov    rdi,rax
  5f6f32:	e8 c7 3b ec ff       	call   0x4baafe
  5f6f37:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f6f3e:	48 83 c0 60          	add    rax,0x60
  5f6f42:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6f47:	be 00 00 00 00       	mov    esi,0x0
  5f6f4c:	48 89 c7             	mov    rdi,rax
  5f6f4f:	e8 14 43 e5 ff       	call   0x44b268
  5f6f54:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f6f5b:	ba 00 00 00 00       	mov    edx,0x0
  5f6f60:	be 00 00 00 00       	mov    esi,0x0
  5f6f65:	48 89 c7             	mov    rdi,rax
  5f6f68:	e8 67 31 96 00       	call   0xf5a0d4
  5f6f6d:	48 89 c2             	mov    rdx,rax
  5f6f70:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f77:	48 89 d6             	mov    rsi,rdx
  5f6f7a:	48 89 c7             	mov    rdi,rax
  5f6f7d:	e8 4c 3b ec ff       	call   0x4baace
  5f6f82:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f89:	48 89 c7             	mov    rdi,rax
  5f6f8c:	e8 9d 3b ec ff       	call   0x4bab2e
  5f6f91:	84 c0                	test   al,al
  5f6f93:	0f 84 c7 0d 00 00    	je     0x5f7d60
  5f6f99:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fa0:	48 89 c7             	mov    rdi,rax
  5f6fa3:	e8 9e 3b ec ff       	call   0x4bab46
  5f6fa8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6fab:	48 83 c2 28          	add    rdx,0x28
  5f6faf:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  5f6fb2:	48 89 c7             	mov    rdi,rax
  5f6fb5:	ff d2                	call   rdx
  5f6fb7:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5f6fba:	c7 45 e0 02 00 00 00 	mov    DWORD PTR [rbp-0x20],0x2
  5f6fc1:	e9 89 0d 00 00       	jmp    0x5f7d4f
  5f6fc6:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f6fcd:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6fd2:	be 00 00 00 00       	mov    esi,0x0
  5f6fd7:	48 89 c7             	mov    rdi,rax
  5f6fda:	e8 89 42 e5 ff       	call   0x44b268
  5f6fdf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fe6:	48 89 c7             	mov    rdi,rax
  5f6fe9:	e8 58 3b ec ff       	call   0x4bab46
  5f6fee:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6ff1:	48 83 c2 38          	add    rdx,0x38
  5f6ff5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6ff8:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f6fff:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7002:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7008:	49 89 d0             	mov    r8,rdx
  5f700b:	48 8d 0d 06 2a da 00 	lea    rcx,[rip+0xda2a06]        # 0x1399a18
  5f7012:	ba 01 00 00 00       	mov    edx,0x1
  5f7017:	48 89 c7             	mov    rdi,rax
  5f701a:	ff d3                	call   rbx
  5f701c:	0f b6 85 b0 fb ff ff 	movzx  eax,BYTE PTR [rbp-0x450]
  5f7023:	84 c0                	test   al,al
  5f7025:	0f 84 1f 0d 00 00    	je     0x5f7d4a
  5f702b:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7032:	48 89 c7             	mov    rdi,rax
  5f7035:	e8 9e 43 e5 ff       	call   0x44b3d8
  5f703a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5f703d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5f7040:	83 f8 3f             	cmp    eax,0x3f
  5f7043:	76 42                	jbe    0x5f7087
  5f7045:	8b 5d e8             	mov    ebx,DWORD PTR [rbp-0x18]
  5f7048:	48 8d 8d b0 fb ff ff 	lea    rcx,[rbp-0x450]
  5f704f:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  5f7052:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f7059:	48 c7 04 24 40 00 00 	mov    QWORD PTR [rsp],0x40
  5f7060:	00 
  5f7061:	41 89 d9             	mov    r9d,ebx
  5f7064:	49 89 c8             	mov    r8,rcx
  5f7067:	89 d1                	mov    ecx,edx
  5f7069:	48 89 c2             	mov    rdx,rax
  5f706c:	48 8d 35 ad 29 da 00 	lea    rsi,[rip+0xda29ad]        # 0x1399a20
  5f7073:	bf 03 00 00 01       	mov    edi,0x1000003
  5f7078:	b8 00 00 00 00       	mov    eax,0x0
  5f707d:	e8 1a 92 96 00       	call   0xf6029c
  5f7082:	e9 c4 0c 00 00       	jmp    0x5f7d4b
  5f7087:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f708e:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7095:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  5f7099:	ba 40 00 00 00       	mov    edx,0x40
  5f709e:	48 89 c6             	mov    rsi,rax
  5f70a1:	48 89 cf             	mov    rdi,rcx
  5f70a4:	e8 5f 3f e5 ff       	call   0x44b008
  5f70a9:	c6 85 83 fa ff ff 00 	mov    BYTE PTR [rbp-0x57d],0x0
  5f70b0:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f70b7:	48 83 c0 04          	add    rax,0x4
  5f70bb:	ba 00 00 00 00       	mov    edx,0x0
  5f70c0:	48 89 c6             	mov    rsi,rax
  5f70c3:	48 8b 05 1e 59 89 01 	mov    rax,QWORD PTR [rip+0x189591e]        # 0x1e8c9e8
  5f70ca:	48 89 c7             	mov    rdi,rax
  5f70cd:	e8 98 bf eb ff       	call   0x4b306a
  5f70d2:	89 85 dc fc ff ff    	mov    DWORD PTR [rbp-0x324],eax
  5f70d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f70db:	89 85 40 fa ff ff    	mov    DWORD PTR [rbp-0x5c0],eax
  5f70e1:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f70e8:	48 89 c7             	mov    rdi,rax
  5f70eb:	e8 56 3a ec ff       	call   0x4bab46
  5f70f0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f70f3:	48 83 c2 50          	add    rdx,0x50
  5f70f7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f70fa:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7101:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7104:	49 89 d0             	mov    r8,rdx
  5f7107:	b9 00 00 00 00       	mov    ecx,0x0
  5f710c:	ba 02 00 00 00       	mov    edx,0x2
  5f7111:	48 89 c7             	mov    rdi,rax
  5f7114:	ff d3                	call   rbx
  5f7116:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f711c:	88 85 84 fa ff ff    	mov    BYTE PTR [rbp-0x57c],al
  5f7122:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7129:	48 89 c7             	mov    rdi,rax
  5f712c:	e8 15 3a ec ff       	call   0x4bab46
  5f7131:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7134:	48 83 c2 50          	add    rdx,0x50
  5f7138:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f713b:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7142:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7145:	49 89 d0             	mov    r8,rdx
  5f7148:	b9 00 00 00 00       	mov    ecx,0x0
  5f714d:	ba 03 00 00 00       	mov    edx,0x3
  5f7152:	48 89 c7             	mov    rdi,rax
  5f7155:	ff d3                	call   rbx
  5f7157:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f715d:	88 85 8c fa ff ff    	mov    BYTE PTR [rbp-0x574],al
  5f7163:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f716a:	48 89 c7             	mov    rdi,rax
  5f716d:	e8 d4 39 ec ff       	call   0x4bab46
  5f7172:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7175:	48 83 c2 50          	add    rdx,0x50
  5f7179:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f717c:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7183:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7186:	49 89 d0             	mov    r8,rdx
  5f7189:	b9 00 00 00 00       	mov    ecx,0x0
  5f718e:	ba 04 00 00 00       	mov    edx,0x4
  5f7193:	48 89 c7             	mov    rdi,rax
  5f7196:	ff d3                	call   rbx
  5f7198:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f719e:	88 85 8d fa ff ff    	mov    BYTE PTR [rbp-0x573],al
  5f71a4:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f71ab:	48 89 c7             	mov    rdi,rax
  5f71ae:	e8 93 39 ec ff       	call   0x4bab46
  5f71b3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f71b6:	48 83 c2 50          	add    rdx,0x50
  5f71ba:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f71bd:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f71c4:	48 83 c2 48          	add    rdx,0x48
  5f71c8:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f71cb:	49 89 d0             	mov    r8,rdx
  5f71ce:	b9 00 00 00 00       	mov    ecx,0x0
  5f71d3:	ba 05 00 00 00       	mov    edx,0x5
  5f71d8:	48 89 c7             	mov    rdi,rax
  5f71db:	ff d3                	call   rbx
  5f71dd:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f71e4:	48 89 c7             	mov    rdi,rax
  5f71e7:	e8 5a 39 ec ff       	call   0x4bab46
  5f71ec:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f71ef:	48 83 c2 50          	add    rdx,0x50
  5f71f3:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f71f6:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f71fd:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7200:	49 89 d0             	mov    r8,rdx
  5f7203:	b9 00 00 00 00       	mov    ecx,0x0
  5f7208:	ba 06 00 00 00       	mov    edx,0x6
  5f720d:	48 89 c7             	mov    rdi,rax
  5f7210:	ff d3                	call   rbx
  5f7212:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7218:	88 85 8e fa ff ff    	mov    BYTE PTR [rbp-0x572],al
  5f721e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7225:	48 89 c7             	mov    rdi,rax
  5f7228:	e8 19 39 ec ff       	call   0x4bab46
  5f722d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7230:	48 83 c2 50          	add    rdx,0x50
  5f7234:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7237:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f723e:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7241:	49 89 d0             	mov    r8,rdx
  5f7244:	b9 00 00 00 00       	mov    ecx,0x0
  5f7249:	ba 07 00 00 00       	mov    edx,0x7
  5f724e:	48 89 c7             	mov    rdi,rax
  5f7251:	ff d3                	call   rbx
  5f7253:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7259:	88 85 8f fa ff ff    	mov    BYTE PTR [rbp-0x571],al
  5f725f:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7266:	48 89 c7             	mov    rdi,rax
  5f7269:	e8 d8 38 ec ff       	call   0x4bab46
  5f726e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7271:	48 83 c2 50          	add    rdx,0x50
  5f7275:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7278:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f727f:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7282:	49 89 d0             	mov    r8,rdx
  5f7285:	b9 00 00 00 00       	mov    ecx,0x0
  5f728a:	ba 08 00 00 00       	mov    edx,0x8
  5f728f:	48 89 c7             	mov    rdi,rax
  5f7292:	ff d3                	call   rbx
  5f7294:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f729a:	88 85 90 fa ff ff    	mov    BYTE PTR [rbp-0x570],al
  5f72a0:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f72a7:	48 89 c7             	mov    rdi,rax
  5f72aa:	e8 97 38 ec ff       	call   0x4bab46
  5f72af:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f72b2:	48 83 c2 50          	add    rdx,0x50
  5f72b6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f72b9:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f72c0:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f72c3:	49 89 d0             	mov    r8,rdx
  5f72c6:	b9 00 00 00 00       	mov    ecx,0x0
  5f72cb:	ba 09 00 00 00       	mov    edx,0x9
  5f72d0:	48 89 c7             	mov    rdi,rax
  5f72d3:	ff d3                	call   rbx
  5f72d5:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f72db:	88 85 91 fa ff ff    	mov    BYTE PTR [rbp-0x56f],al
  5f72e1:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f72e8:	48 89 c7             	mov    rdi,rax
  5f72eb:	e8 56 38 ec ff       	call   0x4bab46
  5f72f0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f72f3:	48 83 c2 50          	add    rdx,0x50
  5f72f7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f72fa:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7301:	48 83 c2 54          	add    rdx,0x54
  5f7305:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7308:	49 89 d0             	mov    r8,rdx
  5f730b:	b9 00 00 00 00       	mov    ecx,0x0
  5f7310:	ba 0a 00 00 00       	mov    edx,0xa
  5f7315:	48 89 c7             	mov    rdi,rax
  5f7318:	ff d3                	call   rbx
  5f731a:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7321:	48 89 c7             	mov    rdi,rax
  5f7324:	e8 1d 38 ec ff       	call   0x4bab46
  5f7329:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f732c:	48 83 c2 50          	add    rdx,0x50
  5f7330:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7333:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f733a:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f733d:	49 89 d0             	mov    r8,rdx
  5f7340:	b9 00 00 00 00       	mov    ecx,0x0
  5f7345:	ba 0d 00 00 00       	mov    edx,0xd
  5f734a:	48 89 c7             	mov    rdi,rax
  5f734d:	ff d3                	call   rbx
  5f734f:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7355:	66 89 85 a0 fa ff ff 	mov    WORD PTR [rbp-0x560],ax
  5f735c:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7363:	48 89 c7             	mov    rdi,rax
  5f7366:	e8 db 37 ec ff       	call   0x4bab46
  5f736b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f736e:	48 83 c2 50          	add    rdx,0x50
  5f7372:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7375:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f737c:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f737f:	49 89 d0             	mov    r8,rdx
  5f7382:	b9 00 00 00 00       	mov    ecx,0x0
  5f7387:	ba 0e 00 00 00       	mov    edx,0xe
  5f738c:	48 89 c7             	mov    rdi,rax
  5f738f:	ff d3                	call   rbx
  5f7391:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7397:	66 89 85 a2 fa ff ff 	mov    WORD PTR [rbp-0x55e],ax
  5f739e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f73a5:	48 89 c7             	mov    rdi,rax
  5f73a8:	e8 99 37 ec ff       	call   0x4bab46
  5f73ad:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f73b0:	48 83 c2 50          	add    rdx,0x50
  5f73b4:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f73b7:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f73be:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f73c1:	49 89 d0             	mov    r8,rdx
  5f73c4:	b9 00 00 00 00       	mov    ecx,0x0
  5f73c9:	ba 0f 00 00 00       	mov    edx,0xf
  5f73ce:	48 89 c7             	mov    rdi,rax
  5f73d1:	ff d3                	call   rbx
  5f73d3:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f73d9:	66 89 85 a4 fa ff ff 	mov    WORD PTR [rbp-0x55c],ax
  5f73e0:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f73e7:	48 89 c7             	mov    rdi,rax
  5f73ea:	e8 57 37 ec ff       	call   0x4bab46
  5f73ef:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f73f2:	48 83 c2 38          	add    rdx,0x38
  5f73f6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f73f9:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f7400:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7403:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7409:	49 89 d0             	mov    r8,rdx
  5f740c:	48 8d 0d 49 26 da 00 	lea    rcx,[rip+0xda2649]        # 0x1399a5c
  5f7413:	ba 10 00 00 00       	mov    edx,0x10
  5f7418:	48 89 c7             	mov    rdi,rax
  5f741b:	ff d3                	call   rbx
  5f741d:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7424:	48 89 c6             	mov    rsi,rax
  5f7427:	48 8b 05 ba 55 89 01 	mov    rax,QWORD PTR [rip+0x18955ba]        # 0x1e8c9e8
  5f742e:	48 89 c7             	mov    rdi,rax
  5f7431:	e8 04 c6 eb ff       	call   0x4b3a3a
  5f7436:	89 85 a8 fa ff ff    	mov    DWORD PTR [rbp-0x558],eax
  5f743c:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7443:	48 89 c7             	mov    rdi,rax
  5f7446:	e8 fb 36 ec ff       	call   0x4bab46
  5f744b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f744e:	48 83 c2 38          	add    rdx,0x38
  5f7452:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7455:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f745c:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f745f:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7465:	49 89 d0             	mov    r8,rdx
  5f7468:	48 8d 0d ed 25 da 00 	lea    rcx,[rip+0xda25ed]        # 0x1399a5c
  5f746f:	ba 11 00 00 00       	mov    edx,0x11
  5f7474:	48 89 c7             	mov    rdi,rax
  5f7477:	ff d3                	call   rbx
  5f7479:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7480:	48 89 c6             	mov    rsi,rax
  5f7483:	48 8b 05 5e 55 89 01 	mov    rax,QWORD PTR [rip+0x189555e]        # 0x1e8c9e8
  5f748a:	48 89 c7             	mov    rdi,rax
  5f748d:	e8 a8 c5 eb ff       	call   0x4b3a3a
  5f7492:	89 85 ac fa ff ff    	mov    DWORD PTR [rbp-0x554],eax
  5f7498:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f749f:	48 89 c7             	mov    rdi,rax
  5f74a2:	e8 9f 36 ec ff       	call   0x4bab46
  5f74a7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f74aa:	48 83 c2 50          	add    rdx,0x50
  5f74ae:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f74b1:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f74b8:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f74bb:	49 89 d0             	mov    r8,rdx
  5f74be:	b9 00 00 00 00       	mov    ecx,0x0
  5f74c3:	ba 12 00 00 00       	mov    edx,0x12
  5f74c8:	48 89 c7             	mov    rdi,rax
  5f74cb:	ff d3                	call   rbx
  5f74cd:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f74d3:	66 89 85 b0 fa ff ff 	mov    WORD PTR [rbp-0x550],ax
  5f74da:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f74e1:	48 89 c7             	mov    rdi,rax
  5f74e4:	e8 5d 36 ec ff       	call   0x4bab46
  5f74e9:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f74ec:	48 83 c2 50          	add    rdx,0x50
  5f74f0:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f74f3:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f74fa:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f74fd:	49 89 d0             	mov    r8,rdx
  5f7500:	b9 00 00 00 00       	mov    ecx,0x0
  5f7505:	ba 13 00 00 00       	mov    edx,0x13
  5f750a:	48 89 c7             	mov    rdi,rax
  5f750d:	ff d3                	call   rbx
  5f750f:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7515:	66 89 85 b2 fa ff ff 	mov    WORD PTR [rbp-0x54e],ax
  5f751c:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7523:	48 89 c7             	mov    rdi,rax
  5f7526:	e8 1b 36 ec ff       	call   0x4bab46
  5f752b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f752e:	48 83 c2 50          	add    rdx,0x50
  5f7532:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7535:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f753c:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f753f:	49 89 d0             	mov    r8,rdx
  5f7542:	b9 00 00 00 00       	mov    ecx,0x0
  5f7547:	ba 14 00 00 00       	mov    edx,0x14
  5f754c:	48 89 c7             	mov    rdi,rax
  5f754f:	ff d3                	call   rbx
  5f7551:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7557:	66 89 85 b4 fa ff ff 	mov    WORD PTR [rbp-0x54c],ax
  5f755e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7565:	48 89 c7             	mov    rdi,rax
  5f7568:	e8 d9 35 ec ff       	call   0x4bab46
  5f756d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7570:	48 83 c2 50          	add    rdx,0x50
  5f7574:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7577:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f757e:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7581:	49 89 d0             	mov    r8,rdx
  5f7584:	b9 00 00 00 00       	mov    ecx,0x0
  5f7589:	ba 15 00 00 00       	mov    edx,0x15
  5f758e:	48 89 c7             	mov    rdi,rax
  5f7591:	ff d3                	call   rbx
  5f7593:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7599:	66 89 85 b6 fa ff ff 	mov    WORD PTR [rbp-0x54a],ax
  5f75a0:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f75a7:	48 89 c7             	mov    rdi,rax
  5f75aa:	e8 97 35 ec ff       	call   0x4bab46
  5f75af:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f75b2:	48 83 c2 50          	add    rdx,0x50
  5f75b6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f75b9:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f75c0:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f75c3:	49 89 d0             	mov    r8,rdx
  5f75c6:	b9 00 00 00 00       	mov    ecx,0x0
  5f75cb:	ba 16 00 00 00       	mov    edx,0x16
  5f75d0:	48 89 c7             	mov    rdi,rax
  5f75d3:	ff d3                	call   rbx
  5f75d5:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f75db:	66 89 85 b8 fa ff ff 	mov    WORD PTR [rbp-0x548],ax
  5f75e2:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f75e9:	48 89 c7             	mov    rdi,rax
  5f75ec:	e8 55 35 ec ff       	call   0x4bab46
  5f75f1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f75f4:	48 83 c2 50          	add    rdx,0x50
  5f75f8:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f75fb:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7602:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7605:	49 89 d0             	mov    r8,rdx
  5f7608:	b9 00 00 00 00       	mov    ecx,0x0
  5f760d:	ba 17 00 00 00       	mov    edx,0x17
  5f7612:	48 89 c7             	mov    rdi,rax
  5f7615:	ff d3                	call   rbx
  5f7617:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f761d:	66 89 85 ba fa ff ff 	mov    WORD PTR [rbp-0x546],ax
  5f7624:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f762b:	48 89 c7             	mov    rdi,rax
  5f762e:	e8 13 35 ec ff       	call   0x4bab46
  5f7633:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7636:	48 83 c2 50          	add    rdx,0x50
  5f763a:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f763d:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7644:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7647:	49 89 d0             	mov    r8,rdx
  5f764a:	b9 00 00 00 00       	mov    ecx,0x0
  5f764f:	ba 18 00 00 00       	mov    edx,0x18
  5f7654:	48 89 c7             	mov    rdi,rax
  5f7657:	ff d3                	call   rbx
  5f7659:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f765f:	66 89 85 bc fa ff ff 	mov    WORD PTR [rbp-0x544],ax
  5f7666:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f766d:	48 89 c7             	mov    rdi,rax
  5f7670:	e8 d1 34 ec ff       	call   0x4bab46
  5f7675:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7678:	48 83 c2 50          	add    rdx,0x50
  5f767c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f767f:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7686:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7689:	49 89 d0             	mov    r8,rdx
  5f768c:	b9 00 00 00 00       	mov    ecx,0x0
  5f7691:	ba 19 00 00 00       	mov    edx,0x19
  5f7696:	48 89 c7             	mov    rdi,rax
  5f7699:	ff d3                	call   rbx
  5f769b:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f76a1:	66 89 85 be fa ff ff 	mov    WORD PTR [rbp-0x542],ax
  5f76a8:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  5f76af:	e9 0c 01 00 00       	jmp    0x5f77c0
  5f76b4:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f76bb:	48 89 c7             	mov    rdi,rax
  5f76be:	e8 83 34 ec ff       	call   0x4bab46
  5f76c3:	48 89 c3             	mov    rbx,rax
  5f76c6:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f76c9:	48 83 c0 50          	add    rax,0x50
  5f76cd:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f76d0:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76d3:	89 d0                	mov    eax,edx
  5f76d5:	01 c0                	add    eax,eax
  5f76d7:	01 d0                	add    eax,edx
  5f76d9:	8d 50 1a             	lea    edx,[rax+0x1a]
  5f76dc:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f76e3:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f76e6:	49 89 c8             	mov    r8,rcx
  5f76e9:	b9 00 00 00 00       	mov    ecx,0x0
  5f76ee:	89 c6                	mov    esi,eax
  5f76f0:	48 89 df             	mov    rdi,rbx
  5f76f3:	41 ff d1             	call   r9
  5f76f6:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f76f9:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f76ff:	48 63 d2             	movsxd rdx,edx
  5f7702:	48 83 c2 40          	add    rdx,0x40
  5f7706:	66 89 84 55 40 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5c0],ax
  5f770d:	ff 
  5f770e:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7715:	48 89 c7             	mov    rdi,rax
  5f7718:	e8 29 34 ec ff       	call   0x4bab46
  5f771d:	48 89 c3             	mov    rbx,rax
  5f7720:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f7723:	48 83 c0 50          	add    rax,0x50
  5f7727:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f772a:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f772d:	89 d0                	mov    eax,edx
  5f772f:	01 c0                	add    eax,eax
  5f7731:	01 d0                	add    eax,edx
  5f7733:	8d 50 1b             	lea    edx,[rax+0x1b]
  5f7736:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f773d:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f7740:	49 89 c8             	mov    r8,rcx
  5f7743:	b9 00 00 00 00       	mov    ecx,0x0
  5f7748:	89 c6                	mov    esi,eax
  5f774a:	48 89 df             	mov    rdi,rbx
  5f774d:	41 ff d1             	call   r9
  5f7750:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7753:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7759:	48 63 d2             	movsxd rdx,edx
  5f775c:	48 83 c2 40          	add    rdx,0x40
  5f7760:	66 89 84 55 48 fa ff 	mov    WORD PTR [rbp+rdx*2-0x5b8],ax
  5f7767:	ff 
  5f7768:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f776f:	48 89 c7             	mov    rdi,rax
  5f7772:	e8 cf 33 ec ff       	call   0x4bab46
  5f7777:	48 89 c3             	mov    rbx,rax
  5f777a:	48 8b 03             	mov    rax,QWORD PTR [rbx]
  5f777d:	48 83 c0 50          	add    rax,0x50
  5f7781:	4c 8b 08             	mov    r9,QWORD PTR [rax]
  5f7784:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5f7787:	89 d0                	mov    eax,edx
  5f7789:	01 c0                	add    eax,eax
  5f778b:	01 d0                	add    eax,edx
  5f778d:	8d 50 1c             	lea    edx,[rax+0x1c]
  5f7790:	48 8d 8d d8 fc ff ff 	lea    rcx,[rbp-0x328]
  5f7797:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f779a:	49 89 c8             	mov    r8,rcx
  5f779d:	b9 00 00 00 00       	mov    ecx,0x0
  5f77a2:	89 c6                	mov    esi,eax
  5f77a4:	48 89 df             	mov    rdi,rbx
  5f77a7:	41 ff d1             	call   r9
  5f77aa:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  5f77ad:	8b 95 d8 fc ff ff    	mov    edx,DWORD PTR [rbp-0x328]
  5f77b3:	48 98                	cdqe
  5f77b5:	88 94 05 d0 fa ff ff 	mov    BYTE PTR [rbp+rax*1-0x530],dl
  5f77bc:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  5f77c0:	83 7d ec 03          	cmp    DWORD PTR [rbp-0x14],0x3
  5f77c4:	0f 9e c0             	setle  al
  5f77c7:	84 c0                	test   al,al
  5f77c9:	0f 85 e5 fe ff ff    	jne    0x5f76b4
  5f77cf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f77d6:	48 89 c7             	mov    rdi,rax
  5f77d9:	e8 68 33 ec ff       	call   0x4bab46
  5f77de:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f77e1:	48 83 c2 38          	add    rdx,0x38
  5f77e5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f77e8:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f77ef:	48 81 c2 94 00 00 00 	add    rdx,0x94
  5f77f6:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f77f9:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f77ff:	49 89 d0             	mov    r8,rdx
  5f7802:	48 8d 0d 0f 22 da 00 	lea    rcx,[rip+0xda220f]        # 0x1399a18
  5f7809:	ba 26 00 00 00       	mov    edx,0x26
  5f780e:	48 89 c7             	mov    rdi,rax
  5f7811:	ff d3                	call   rbx
  5f7813:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f781a:	48 89 c7             	mov    rdi,rax
  5f781d:	e8 24 33 ec ff       	call   0x4bab46
  5f7822:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7825:	48 83 c2 38          	add    rdx,0x38
  5f7829:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f782c:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f7833:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7836:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f783c:	49 89 d0             	mov    r8,rdx
  5f783f:	48 8d 0d 1a 22 da 00 	lea    rcx,[rip+0xda221a]        # 0x1399a60
  5f7846:	ba 27 00 00 00       	mov    edx,0x27
  5f784b:	48 89 c7             	mov    rdi,rax
  5f784e:	ff d3                	call   rbx
  5f7850:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7857:	48 89 c6             	mov    rsi,rax
  5f785a:	48 8b 05 87 51 89 01 	mov    rax,QWORD PTR [rip+0x1895187]        # 0x1e8c9e8
  5f7861:	48 89 c7             	mov    rdi,rax
  5f7864:	e8 d1 c1 eb ff       	call   0x4b3a3a
  5f7869:	89 85 24 fb ff ff    	mov    DWORD PTR [rbp-0x4dc],eax
  5f786f:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7876:	48 89 c7             	mov    rdi,rax
  5f7879:	e8 c8 32 ec ff       	call   0x4bab46
  5f787e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7881:	48 83 c2 50          	add    rdx,0x50
  5f7885:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7888:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f788f:	48 83 c2 5c          	add    rdx,0x5c
  5f7893:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7896:	49 89 d0             	mov    r8,rdx
  5f7899:	b9 00 00 00 00       	mov    ecx,0x0
  5f789e:	ba 28 00 00 00       	mov    edx,0x28
  5f78a3:	48 89 c7             	mov    rdi,rax
  5f78a6:	ff d3                	call   rbx
  5f78a8:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f78af:	48 89 c7             	mov    rdi,rax
  5f78b2:	e8 8f 32 ec ff       	call   0x4bab46
  5f78b7:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f78ba:	48 83 c2 50          	add    rdx,0x50
  5f78be:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f78c1:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f78c8:	48 81 c2 e8 00 00 00 	add    rdx,0xe8
  5f78cf:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f78d2:	49 89 d0             	mov    r8,rdx
  5f78d5:	b9 00 00 00 00       	mov    ecx,0x0
  5f78da:	ba 29 00 00 00       	mov    edx,0x29
  5f78df:	48 89 c7             	mov    rdi,rax
  5f78e2:	ff d3                	call   rbx
  5f78e4:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f78eb:	48 89 c7             	mov    rdi,rax
  5f78ee:	e8 53 32 ec ff       	call   0x4bab46
  5f78f3:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f78f6:	48 83 c2 50          	add    rdx,0x50
  5f78fa:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f78fd:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7904:	48 81 c2 ec 00 00 00 	add    rdx,0xec
  5f790b:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f790e:	49 89 d0             	mov    r8,rdx
  5f7911:	b9 00 00 00 00       	mov    ecx,0x0
  5f7916:	ba 2a 00 00 00       	mov    edx,0x2a
  5f791b:	48 89 c7             	mov    rdi,rax
  5f791e:	ff d3                	call   rbx
  5f7920:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7927:	48 89 c7             	mov    rdi,rax
  5f792a:	e8 17 32 ec ff       	call   0x4bab46
  5f792f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7932:	48 83 c2 50          	add    rdx,0x50
  5f7936:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7939:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7940:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7943:	49 89 d0             	mov    r8,rdx
  5f7946:	b9 00 00 00 00       	mov    ecx,0x0
  5f794b:	ba 2b 00 00 00       	mov    edx,0x2b
  5f7950:	48 89 c7             	mov    rdi,rax
  5f7953:	ff d3                	call   rbx
  5f7955:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f795b:	66 89 85 98 fa ff ff 	mov    WORD PTR [rbp-0x568],ax
  5f7962:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7969:	48 89 c7             	mov    rdi,rax
  5f796c:	e8 d5 31 ec ff       	call   0x4bab46
  5f7971:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7974:	48 83 c2 50          	add    rdx,0x50
  5f7978:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f797b:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7982:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7985:	49 89 d0             	mov    r8,rdx
  5f7988:	b9 00 00 00 00       	mov    ecx,0x0
  5f798d:	ba 2c 00 00 00       	mov    edx,0x2c
  5f7992:	48 89 c7             	mov    rdi,rax
  5f7995:	ff d3                	call   rbx
  5f7997:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f799d:	88 85 9a fa ff ff    	mov    BYTE PTR [rbp-0x566],al
  5f79a3:	48 8d 85 80 fc ff ff 	lea    rax,[rbp-0x380]
  5f79aa:	ba 40 00 00 00       	mov    edx,0x40
  5f79af:	be 00 00 00 00       	mov    esi,0x0
  5f79b4:	48 89 c7             	mov    rdi,rax
  5f79b7:	e8 ac 38 e5 ff       	call   0x44b268
  5f79bc:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f79c3:	48 89 c7             	mov    rdi,rax
  5f79c6:	e8 7b 31 ec ff       	call   0x4bab46
  5f79cb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f79ce:	48 83 c2 38          	add    rdx,0x38
  5f79d2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f79d5:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f79dc:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f79df:	41 b9 40 00 00 00    	mov    r9d,0x40
  5f79e5:	49 89 d0             	mov    r8,rdx
  5f79e8:	48 8d 0d 29 20 da 00 	lea    rcx,[rip+0xda2029]        # 0x1399a18
  5f79ef:	ba 2f 00 00 00       	mov    edx,0x2f
  5f79f4:	48 89 c7             	mov    rdi,rax
  5f79f7:	ff d3                	call   rbx
  5f79f9:	0f b6 85 9a fa ff ff 	movzx  eax,BYTE PTR [rbp-0x566]
  5f7a00:	84 c0                	test   al,al
  5f7a02:	7e 29                	jle    0x5f7a2d
  5f7a04:	0f b6 85 80 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x380]
  5f7a0b:	84 c0                	test   al,al
  5f7a0d:	74 1e                	je     0x5f7a2d
  5f7a0f:	8b 85 dc fc ff ff    	mov    eax,DWORD PTR [rbp-0x324]
  5f7a15:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f7a1c:	89 c6                	mov    esi,eax
  5f7a1e:	48 8b 05 ab 23 89 01 	mov    rax,QWORD PTR [rip+0x18923ab]        # 0x1e89dd0
  5f7a25:	48 89 c7             	mov    rdi,rax
  5f7a28:	e8 37 c9 33 00       	call   0x934364
  5f7a2d:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7a34:	48 89 c7             	mov    rdi,rax
  5f7a37:	e8 0a 31 ec ff       	call   0x4bab46
  5f7a3c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7a3f:	48 83 c2 50          	add    rdx,0x50
  5f7a43:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7a46:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7a4d:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7a50:	49 89 d0             	mov    r8,rdx
  5f7a53:	b9 01 00 00 00       	mov    ecx,0x1
  5f7a58:	ba 2e 00 00 00       	mov    edx,0x2e
  5f7a5d:	48 89 c7             	mov    rdi,rax
  5f7a60:	ff d3                	call   rbx
  5f7a62:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7a68:	89 85 30 fb ff ff    	mov    DWORD PTR [rbp-0x4d0],eax
  5f7a6e:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  5f7a75:	ba 50 00 00 00       	mov    edx,0x50
  5f7a7a:	be 00 00 00 00       	mov    esi,0x0
  5f7a7f:	48 89 c7             	mov    rdi,rax
  5f7a82:	e8 e1 37 e5 ff       	call   0x44b268
  5f7a87:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7a8e:	48 89 c7             	mov    rdi,rax
  5f7a91:	e8 b0 30 ec ff       	call   0x4bab46
  5f7a96:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7a99:	48 83 c2 38          	add    rdx,0x38
  5f7a9d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7aa0:	48 8d 95 30 fc ff ff 	lea    rdx,[rbp-0x3d0]
  5f7aa7:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7aaa:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f7ab0:	49 89 d0             	mov    r8,rdx
  5f7ab3:	48 8d 0d 5e 1f da 00 	lea    rcx,[rip+0xda1f5e]        # 0x1399a18
  5f7aba:	ba 30 00 00 00       	mov    edx,0x30
  5f7abf:	48 89 c7             	mov    rdi,rax
  5f7ac2:	ff d3                	call   rbx
  5f7ac4:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  5f7acb:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7ad2:	48 8d 8a f4 00 00 00 	lea    rcx,[rdx+0xf4]
  5f7ad9:	ba 50 00 00 00       	mov    edx,0x50
  5f7ade:	48 89 c6             	mov    rsi,rax
  5f7ae1:	48 89 cf             	mov    rdi,rcx
  5f7ae4:	e8 1f 35 e5 ff       	call   0x44b008
  5f7ae9:	c6 85 83 fb ff ff 00 	mov    BYTE PTR [rbp-0x47d],0x0
  5f7af0:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7af7:	48 89 c7             	mov    rdi,rax
  5f7afa:	e8 47 30 ec ff       	call   0x4bab46
  5f7aff:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7b02:	48 83 c2 50          	add    rdx,0x50
  5f7b06:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7b09:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7b10:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7b13:	49 89 d0             	mov    r8,rdx
  5f7b16:	b9 00 00 00 00       	mov    ecx,0x0
  5f7b1b:	ba 31 00 00 00       	mov    edx,0x31
  5f7b20:	48 89 c7             	mov    rdi,rax
  5f7b23:	ff d3                	call   rbx
  5f7b25:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7b2b:	89 85 84 fb ff ff    	mov    DWORD PTR [rbp-0x47c],eax
  5f7b31:	8b 95 dc fc ff ff    	mov    edx,DWORD PTR [rbp-0x324]
  5f7b37:	48 8d 85 c0 fc ff ff 	lea    rax,[rbp-0x340]
  5f7b3e:	48 8b 8d 38 fa ff ff 	mov    rcx,QWORD PTR [rbp-0x5c8]
  5f7b45:	48 89 ce             	mov    rsi,rcx
  5f7b48:	48 89 c7             	mov    rdi,rax
  5f7b4b:	e8 24 05 00 00       	call   0x5f8074
  5f7b50:	48 8d 85 c0 fc ff ff 	lea    rax,[rbp-0x340]
  5f7b57:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7b5e:	48 8d 8a 58 01 00 00 	lea    rcx,[rdx+0x158]
  5f7b65:	ba 0a 00 00 00       	mov    edx,0xa
  5f7b6a:	48 89 c6             	mov    rsi,rax
  5f7b6d:	48 89 cf             	mov    rdi,rcx
  5f7b70:	e8 53 44 e5 ff       	call   0x44bfc8
  5f7b75:	48 8d 85 c0 fc ff ff 	lea    rax,[rbp-0x340]
  5f7b7c:	48 8d 48 0a          	lea    rcx,[rax+0xa]
  5f7b80:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f7b87:	48 05 62 01 00 00    	add    rax,0x162
  5f7b8d:	ba 0a 00 00 00       	mov    edx,0xa
  5f7b92:	48 89 ce             	mov    rsi,rcx
  5f7b95:	48 89 c7             	mov    rdi,rax
  5f7b98:	e8 2b 44 e5 ff       	call   0x44bfc8
  5f7b9d:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7ba4:	48 89 c7             	mov    rdi,rax
  5f7ba7:	e8 9a 2f ec ff       	call   0x4bab46
  5f7bac:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7baf:	48 83 c2 50          	add    rdx,0x50
  5f7bb3:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7bb6:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7bbd:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7bc0:	49 89 d0             	mov    r8,rdx
  5f7bc3:	b9 00 00 00 00       	mov    ecx,0x0
  5f7bc8:	ba 32 00 00 00       	mov    edx,0x32
  5f7bcd:	48 89 c7             	mov    rdi,rax
  5f7bd0:	ff d3                	call   rbx
  5f7bd2:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7bd8:	89 85 88 fb ff ff    	mov    DWORD PTR [rbp-0x478],eax
  5f7bde:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7be5:	48 89 c7             	mov    rdi,rax
  5f7be8:	e8 59 2f ec ff       	call   0x4bab46
  5f7bed:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7bf0:	48 83 c2 50          	add    rdx,0x50
  5f7bf4:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7bf7:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7bfe:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7c01:	49 89 d0             	mov    r8,rdx
  5f7c04:	b9 00 00 00 00       	mov    ecx,0x0
  5f7c09:	ba 33 00 00 00       	mov    edx,0x33
  5f7c0e:	48 89 c7             	mov    rdi,rax
  5f7c11:	ff d3                	call   rbx
  5f7c13:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7c19:	89 85 8c fb ff ff    	mov    DWORD PTR [rbp-0x474],eax
  5f7c1f:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7c26:	48 89 c7             	mov    rdi,rax
  5f7c29:	e8 18 2f ec ff       	call   0x4bab46
  5f7c2e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7c31:	48 83 c2 50          	add    rdx,0x50
  5f7c35:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7c38:	48 8d 95 d8 fc ff ff 	lea    rdx,[rbp-0x328]
  5f7c3f:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7c42:	49 89 d0             	mov    r8,rdx
  5f7c45:	b9 00 00 00 00       	mov    ecx,0x0
  5f7c4a:	ba 34 00 00 00       	mov    edx,0x34
  5f7c4f:	48 89 c7             	mov    rdi,rax
  5f7c52:	ff d3                	call   rbx
  5f7c54:	8b 85 d8 fc ff ff    	mov    eax,DWORD PTR [rbp-0x328]
  5f7c5a:	89 85 90 fb ff ff    	mov    DWORD PTR [rbp-0x470],eax
  5f7c60:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7c67:	48 89 c7             	mov    rdi,rax
  5f7c6a:	e8 d7 2e ec ff       	call   0x4bab46
  5f7c6f:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7c72:	48 83 c2 38          	add    rdx,0x38
  5f7c76:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7c79:	48 8d 95 30 fc ff ff 	lea    rdx,[rbp-0x3d0]
  5f7c80:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7c83:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f7c89:	49 89 d0             	mov    r8,rdx
  5f7c8c:	48 8d 0d 85 1d da 00 	lea    rcx,[rip+0xda1d85]        # 0x1399a18
  5f7c93:	ba 35 00 00 00       	mov    edx,0x35
  5f7c98:	48 89 c7             	mov    rdi,rax
  5f7c9b:	ff d3                	call   rbx
  5f7c9d:	0f b6 85 30 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x3d0]
  5f7ca4:	84 c0                	test   al,al
  5f7ca6:	74 17                	je     0x5f7cbf
  5f7ca8:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  5f7caf:	48 89 c7             	mov    rdi,rax
  5f7cb2:	e8 54 eb 95 00       	call   0xf5680b
  5f7cb7:	89 85 94 fb ff ff    	mov    DWORD PTR [rbp-0x46c],eax
  5f7cbd:	eb 0a                	jmp    0x5f7cc9
  5f7cbf:	c7 85 94 fb ff ff 00 	mov    DWORD PTR [rbp-0x46c],0x0
  5f7cc6:	00 00 00 
  5f7cc9:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7cd0:	48 8d 8d dc fc ff ff 	lea    rcx,[rbp-0x324]
  5f7cd7:	48 8d 85 70 fe ff ff 	lea    rax,[rbp-0x190]
  5f7cde:	48 89 ce             	mov    rsi,rcx
  5f7ce1:	48 89 c7             	mov    rdi,rax
  5f7ce4:	e8 53 65 00 00       	call   0x5fe23c
  5f7ce9:	48 8d 95 70 fe ff ff 	lea    rdx,[rbp-0x190]
  5f7cf0:	48 8d 85 00 fd ff ff 	lea    rax,[rbp-0x300]
  5f7cf7:	48 89 d6             	mov    rsi,rdx
  5f7cfa:	48 89 c7             	mov    rdi,rax
  5f7cfd:	e8 e2 65 00 00       	call   0x5fe2e4
  5f7d02:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f7d09:	48 8d 95 00 fd ff ff 	lea    rdx,[rbp-0x300]
  5f7d10:	48 89 d6             	mov    rsi,rdx
  5f7d13:	48 89 c7             	mov    rdi,rax
  5f7d16:	e8 6f 66 00 00       	call   0x5fe38a
  5f7d1b:	48 89 c1             	mov    rcx,rax
  5f7d1e:	89 d0                	mov    eax,edx
  5f7d20:	48 89 8d 10 fa ff ff 	mov    QWORD PTR [rbp-0x5f0],rcx
  5f7d27:	89 85 18 fa ff ff    	mov    DWORD PTR [rbp-0x5e8],eax
  5f7d2d:	48 8b 85 10 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5f0]
  5f7d34:	48 89 85 f0 fc ff ff 	mov    QWORD PTR [rbp-0x310],rax
  5f7d3b:	0f b6 85 18 fa ff ff 	movzx  eax,BYTE PTR [rbp-0x5e8]
  5f7d42:	88 85 f8 fc ff ff    	mov    BYTE PTR [rbp-0x308],al
  5f7d48:	eb 01                	jmp    0x5f7d4b
  5f7d4a:	90                   	nop
  5f7d4b:	83 45 e0 01          	add    DWORD PTR [rbp-0x20],0x1
  5f7d4f:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f7d52:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5f7d55:	0f 9e c0             	setle  al
  5f7d58:	84 c0                	test   al,al
  5f7d5a:	0f 85 66 f2 ff ff    	jne    0x5f6fc6
  5f7d60:	48 8b 85 38 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5c8]
  5f7d67:	48 83 c0 30          	add    rax,0x30
  5f7d6b:	48 89 c7             	mov    rdi,rax
  5f7d6e:	e8 5f 66 00 00       	call   0x5fe3d2
  5f7d73:	eb 22                	jmp    0x5f7d97
  5f7d75:	89 d3                	mov    ebx,edx
  5f7d77:	49 89 c4             	mov    r12,rax
  5f7d7a:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7d81:	48 89 c7             	mov    rdi,rax
  5f7d84:	e8 8b 2d ec ff       	call   0x4bab14
  5f7d89:	4c 89 e0             	mov    rax,r12
  5f7d8c:	48 63 d3             	movsxd rdx,ebx
  5f7d8f:	48 89 c7             	mov    rdi,rax
  5f7d92:	e8 91 3a e5 ff       	call   0x44b828
  5f7d97:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7d9e:	48 89 c7             	mov    rdi,rax
  5f7da1:	e8 6e 2d ec ff       	call   0x4bab14
  5f7da6:	48 81 c4 f0 05 00 00 	add    rsp,0x5f0
  5f7dad:	5b                   	pop    rbx
  5f7dae:	41 5c                	pop    r12
  5f7db0:	c9                   	leave
  5f7db1:	c3                   	ret
