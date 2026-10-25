
bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f7962:
  5f7962:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7969:	48 89 c7             	mov    rdi,rax
  5f796c:	e8 d5 31 ec ff       	call   4bab46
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
  5f79b7:	e8 ac 38 e5 ff       	call   44b268
  5f79bc:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f79c3:	48 89 c7             	mov    rdi,rax
  5f79c6:	e8 7b 31 ec ff       	call   4bab46
  5f79cb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f79ce:	48 83 c2 38          	add    rdx,0x38
  5f79d2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f79d5:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f79dc:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f79df:	41 b9 40 00 00 00    	mov    r9d,0x40
  5f79e5:	49 89 d0             	mov    r8,rdx
  5f79e8:	48 8d 0d 29 20 da 00 	lea    rcx,[rip+0xda2029]        # 1399a18
  5f79ef:	ba 2f 00 00 00       	mov    edx,0x2f
  5f79f4:	48 89 c7             	mov    rdi,rax
  5f79f7:	ff d3                	call   rbx
  5f79f9:	0f b6 85 9a fa ff ff 	movzx  eax,BYTE PTR [rbp-0x566]
  5f7a00:	84 c0                	test   al,al
  5f7a02:	7e 29                	jle    5f7a2d
  5f7a04:	0f b6 85 80 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x380]
  5f7a0b:	84 c0                	test   al,al
  5f7a0d:	74 1e                	je     5f7a2d
  5f7a0f:	8b 85 dc fc ff ff    	mov    eax,DWORD PTR [rbp-0x324]
  5f7a15:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f7a1c:	89 c6                	mov    esi,eax
  5f7a1e:	48 8b 05 ab 23 89 01 	mov    rax,QWORD PTR [rip+0x18923ab]        # 1e89dd0
  5f7a25:	48 89 c7             	mov    rdi,rax
  5f7a28:	e8 37 c9 33 00       	call   934364
  5f7a2d:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7a34:	48 89 c7             	mov    rdi,rax
  5f7a37:	e8 0a 31 ec ff       	call   4bab46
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
  5f7a82:	e8 e1 37 e5 ff       	call   44b268
  5f7a87:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f7a8e:	48 89 c7             	mov    rdi,rax
  5f7a91:	e8 b0 30 ec ff       	call   4bab46
  5f7a96:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f7a99:	48 83 c2 38          	add    rdx,0x38
  5f7a9d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f7aa0:	48 8d 95 30 fc ff ff 	lea    rdx,[rbp-0x3d0]
  5f7aa7:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f7aaa:	41 b9 50 00 00 00    	mov    r9d,0x50
  5f7ab0:	49 89 d0             	mov    r8,rdx
  5f7ab3:	48 8d 0d 5e 1f da 00 	lea    rcx,[rip+0xda1f5e]        # 1399a18
  5f7aba:	ba 30 00 00 00       	mov    edx,0x30
  5f7abf:	48 89 c7             	mov    rdi,rax
  5f7ac2:	ff d3                	call   rbx
  5f7ac4:	48 8d 85 30 fc ff ff 	lea    rax,[rbp-0x3d0]
  5f7acb:	48 8d 95 40 fa ff ff 	lea    rdx,[rbp-0x5c0]
  5f7ad2:	48 8d 8a f4 00 00 00 	lea    rcx,[rdx+0xf4]
  5f7ad9:	ba 50 00 00 00       	mov    edx,0x50
  5f7ade:	48 89 c6             	mov    rsi,rax
  5f7ae1:	48 89 cf             	mov    rdi,rcx
  5f7ae4:	e8 1f 35 e5 ff       	call   44b008
  5f7ae9:	c6 85 83 fb ff ff 00 	mov    BYTE PTR [rbp-0x47d],0x0


bounded-byte-verified-cached-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ae2c4:
  5ae2c4:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2c8:	0f b6 80 f4 00 00 00 	movzx  eax,BYTE PTR [rax+0xf4]
  5ae2cf:	84 c0                	test   al,al
  5ae2d1:	0f 84 be 00 00 00    	je     5ae395
  5ae2d7:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2db:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ae2df:	3c 06                	cmp    al,0x6
  5ae2e1:	75 54                	jne    5ae337
  5ae2e3:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae2e7:	48 05 f4 00 00 00    	add    rax,0xf4
  5ae2ed:	48 89 c7             	mov    rdi,rax
  5ae2f0:	e8 16 85 9a 00       	call   f5680b
  5ae2f5:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5ae2f8:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae2fc:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5ae2ff:	89 90 f8 10 00 00    	mov    DWORD PTR [rax+0x10f8],edx
  5ae305:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae309:	48 8d 88 f4 00 00 00 	lea    rcx,[rax+0xf4]
  5ae310:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae314:	48 05 58 10 00 00    	add    rax,0x1058
  5ae31a:	ba 50 00 00 00       	mov    edx,0x50
  5ae31f:	48 89 ce             	mov    rsi,rcx
  5ae322:	48 89 c7             	mov    rdi,rax
  5ae325:	e8 de cc e9 ff       	call   44b008
  5ae32a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae32e:	c6 80 a7 10 00 00 00 	mov    BYTE PTR [rax+0x10a7],0x0
  5ae335:	eb 5e                	jmp    5ae395
  5ae337:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae33b:	0f b6 40 44          	movzx  eax,BYTE PTR [rax+0x44]
  5ae33f:	84 c0                	test   al,al
  5ae341:	75 52                	jne    5ae395
  5ae343:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae347:	48 05 f4 00 00 00    	add    rax,0xf4
  5ae34d:	48 89 c7             	mov    rdi,rax
  5ae350:	e8 b6 84 9a 00       	call   f5680b
  5ae355:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5ae358:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae35c:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5ae35f:	89 90 fc 10 00 00    	mov    DWORD PTR [rax+0x10fc],edx
  5ae365:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae369:	48 8d 88 f4 00 00 00 	lea    rcx,[rax+0xf4]
  5ae370:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae374:	48 05 58 10 00 00    	add    rax,0x1058
  5ae37a:	ba 50 00 00 00       	mov    edx,0x50
  5ae37f:	48 89 ce             	mov    rsi,rcx
  5ae382:	48 89 c7             	mov    rdi,rax
  5ae385:	e8 7e cc e9 ff       	call   44b008
  5ae38a:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae38e:	c6 80 a7 10 00 00 00 	mov    BYTE PTR [rax+0x10a7],0x0
  5ae395:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae399:	8b 80 54 01 00 00    	mov    eax,DWORD PTR [rax+0x154]
  5ae39f:	85 c0                	test   eax,eax
  5ae3a1:	74 3a                	je     5ae3dd
  5ae3a3:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ae3a7:	48 89 c7             	mov    rdi,rax
  5ae3aa:	e8 2d bb f0 ff       	call   4b9edc
  5ae3af:	89 c2                	mov    edx,eax
  5ae3b1:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ae3b5:	8b 80 54 01 00 00    	mov    eax,DWORD PTR [rax+0x154]
  5ae3bb:	41 b8 00 00 00 00    	mov    r8d,0x0
  5ae3c1:	89 d1                	mov    ecx,edx
  5ae3c3:	48 8d 15 1a 93 dd 00 	lea    rdx,[rip+0xdd931a]        # 13876e4
  5ae3ca:	48 8d 35 15 93 dd 00 	lea    rsi,[rip+0xdd9315]        # 13876e6
  5ae3d1:	89 c7                	mov    edi,eax
  5ae3d3:	b8 00 00 00 00       	mov    eax,0x0
  5ae3d8:	e8 38 f8 23 00       	call   7edc15
  5ae3dd:	b8 01 00 00 00       	mov    eax,0x1
  5ae3e2:	48 83 c4 58          	add    rsp,0x58
  5ae3e6:	5b                   	pop    rbx
  5ae3e7:	41 5c                	pop    r12
  5ae3e9:	41 5d                	pop    r13
  5ae3eb:	c9                   	leave
  5ae3ec:	c3                   	ret
