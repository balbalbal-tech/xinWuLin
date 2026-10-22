
gs-static-inputs/static/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005f6f40 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc5672>:
  5f6f40:	c0 60 ba 6c          	shl    BYTE PTR [rax-0x46],0x6c
  5f6f44:	01 00                	add    DWORD PTR [rax],eax
  5f6f46:	00 be 00 00 00 00    	add    BYTE PTR [rsi+0x0],bh
  5f6f4c:	48 89 c7             	mov    rdi,rax
  5f6f4f:	e8 14 43 e5 ff       	call   44b268 <memset@plt>
  5f6f54:	48 8b 85 30 fa ff ff 	mov    rax,QWORD PTR [rbp-0x5d0]
  5f6f5b:	ba 00 00 00 00       	mov    edx,0x0
  5f6f60:	be 00 00 00 00       	mov    esi,0x0
  5f6f65:	48 89 c7             	mov    rdi,rax
  5f6f68:	e8 67 31 96 00       	call   f5a0d4 <_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev@@Base+0x120>
  5f6f6d:	48 89 c2             	mov    rdx,rax
  5f6f70:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f77:	48 89 d6             	mov    rsi,rdx
  5f6f7a:	48 89 c7             	mov    rdi,rax
  5f6f7d:	e8 4c 3b ec ff       	call   4baace <Decrypt@@Base+0xd2ff>
  5f6f82:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6f89:	48 89 c7             	mov    rdi,rax
  5f6f8c:	e8 9d 3b ec ff       	call   4bab2e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x1a>
  5f6f91:	84 c0                	test   al,al
  5f6f93:	0f 84 c7 0d 00 00    	je     5f7d60 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc6492>
  5f6f99:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fa0:	48 89 c7             	mov    rdi,rax
  5f6fa3:	e8 9e 3b ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f6fa8:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6fab:	48 83 c2 28          	add    rdx,0x28
  5f6faf:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  5f6fb2:	48 89 c7             	mov    rdi,rax
  5f6fb5:	ff d2                	call   rdx
  5f6fb7:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  5f6fba:	c7 45 e0 02 00 00 00 	mov    DWORD PTR [rbp-0x20],0x2
  5f6fc1:	e9 89 0d 00 00       	jmp    5f7d4f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc6481>
  5f6fc6:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f6fcd:	ba 6c 01 00 00       	mov    edx,0x16c
  5f6fd2:	be 00 00 00 00       	mov    esi,0x0
  5f6fd7:	48 89 c7             	mov    rdi,rax
  5f6fda:	e8 89 42 e5 ff       	call   44b268 <memset@plt>
  5f6fdf:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f6fe6:	48 89 c7             	mov    rdi,rax
  5f6fe9:	e8 58 3b ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f6fee:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f6ff1:	48 83 c2 38          	add    rdx,0x38
  5f6ff5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f6ff8:	48 8d 95 b0 fb ff ff 	lea    rdx,[rbp-0x450]
  5f6fff:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7002:	41 b9 80 00 00 00    	mov    r9d,0x80
  5f7008:	49 89 d0             	mov    r8,rdx
  5f700b:	48 8d 0d 06 2a da 00 	lea    rcx,[rip+0xda2a06]        # 1399a18 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x36518>
  5f7012:	ba 01 00 00 00       	mov    edx,0x1
  5f7017:	48 89 c7             	mov    rdi,rax
  5f701a:	ff d3                	call   rbx
  5f701c:	0f b6 85 b0 fb ff ff 	movzx  eax,BYTE PTR [rbp-0x450]
  5f7023:	84 c0                	test   al,al
  5f7025:	0f 84 1f 0d 00 00    	je     5f7d4a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc647c>
  5f702b:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f7032:	48 89 c7             	mov    rdi,rax
  5f7035:	e8 9e 43 e5 ff       	call   44b3d8 <strlen@plt>
  5f703a:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  5f703d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  5f7040:	83 f8 3f             	cmp    eax,0x3f
  5f7043:	76 42                	jbe    5f7087 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc57b9>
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
  5f706c:	48 8d 35 ad 29 da 00 	lea    rsi,[rip+0xda29ad]        # 1399a20 <_ZN7KPlayer18ms_nDailyTaskGroupE@@Base+0x36520>
  5f7073:	bf 03 00 00 01       	mov    edi,0x1000003
  5f7078:	b8 00 00 00 00       	mov    eax,0x0
  5f707d:	e8 1a 92 96 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  5f7082:	e9 c4 0c 00 00       	jmp    5f7d4b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xc647d>
  5f7087:	48 8d 85 b0 fb ff ff 	lea    rax,[rbp-0x450]
  5f708e:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7095:	48 8d 4a 04          	lea    rcx,[rdx+0x4]
  5f7099:	ba 40 00 00 00       	mov    edx,0x40
  5f709e:	48 89 c6             	mov    rsi,rax
  5f70a1:	48 89 cf             	mov    rdi,rcx
  5f70a4:	e8 5f 3f e5 ff       	call   44b008 <strncpy@plt>
  5f70a9:	c6 85 83 fa ff ff 00 	mov    BYTE PTR [rbp-0x57d],0x0
  5f70b0:	48 8d 85 40 fa ff ff 	lea    rax,[rbp-0x5c0]
  5f70b7:	48 83 c0 04          	add    rax,0x4
  5f70bb:	ba 00 00 00 00       	mov    edx,0x0
  5f70c0:	48 89 c6             	mov    rsi,rax
  5f70c3:	48 8b 05 1e 59 89 01 	mov    rax,QWORD PTR [rip+0x189591e]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5f70ca:	48 89 c7             	mov    rdi,rax
  5f70cd:	e8 98 bf eb ff       	call   4b306a <Decrypt@@Base+0x589b>
  5f70d2:	89 85 dc fc ff ff    	mov    DWORD PTR [rbp-0x324],eax
  5f70d8:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  5f70db:	89 85 40 fa ff ff    	mov    DWORD PTR [rbp-0x5c0],eax
  5f70e1:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f70e8:	48 89 c7             	mov    rdi,rax
  5f70eb:	e8 56 3a ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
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
  5f712c:	e8 15 3a ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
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
  5f716d:	e8 d4 39 ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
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
  5f71ae:	e8 93 39 ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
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
  5f71e7:	e8 5a 39 ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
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
  5f7228:	e8 19 39 ec ff       	call   4bab46 <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x32>
  5f722d:	48 8b 10             	mov    rdx,QWORD PTR [rax]
