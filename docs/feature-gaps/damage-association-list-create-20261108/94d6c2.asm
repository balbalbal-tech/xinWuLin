  94d6c2:	55                   	push   rbp
  94d6c3:	48 89 e5             	mov    rbp,rsp
  94d6c6:	41 54                	push   r12
  94d6c8:	53                   	push   rbx
  94d6c9:	48 81 ec 90 01 00 00 	sub    rsp,0x190
  94d6d0:	48 89 bd 98 fe ff ff 	mov    QWORD PTR [rbp-0x168],rdi
  94d6d7:	89 b5 94 fe ff ff    	mov    DWORD PTR [rbp-0x16c],esi
  94d6dd:	48 89 95 88 fe ff ff 	mov    QWORD PTR [rbp-0x178],rdx
  94d6e4:	89 c8                	mov    eax,ecx
  94d6e6:	44 89 c2             	mov    edx,r8d
  94d6e9:	4c 89 8d 78 fe ff ff 	mov    QWORD PTR [rbp-0x188],r9
  94d6f0:	66 89 85 84 fe ff ff 	mov    WORD PTR [rbp-0x17c],ax
  94d6f7:	88 95 80 fe ff ff    	mov    BYTE PTR [rbp-0x180],dl
  94d6fd:	8b 95 94 fe ff ff    	mov    edx,DWORD PTR [rbp-0x16c]
  94d703:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  94d70a:	89 d6                	mov    esi,edx
  94d70c:	48 89 c7             	mov    rdi,rax
  94d70f:	e8 c6 ef bd ff       	call   52c6da
  94d714:	85 c0                	test   eax,eax
  94d716:	0f 94 c0             	sete   al
  94d719:	84 c0                	test   al,al
  94d71b:	74 0a                	je     94d727
  94d71d:	b8 00 00 00 00       	mov    eax,0x0
  94d722:	e9 2e 1f 00 00       	jmp    94f655
  94d727:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  94d72e:	48 8d 95 94 fe ff ff 	lea    rdx,[rbp-0x16c]
  94d735:	48 89 d6             	mov    rsi,rdx
  94d738:	48 89 c7             	mov    rdi,rax
  94d73b:	e8 f2 f3 bd ff       	call   52cb32
  94d740:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  94d747:	48 83 bd 88 fe ff ff 	cmp    QWORD PTR [rbp-0x178],0x0
  94d74e:	00
  94d74f:	75 0a                	jne    94d75b
  94d751:	b8 00 00 00 00       	mov    eax,0x0
  94d756:	e9 fa 1e 00 00       	jmp    94f655
  94d75b:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94d762:	48 89 c7             	mov    rdi,rax
  94d765:	e8 e8 5c b9 ff       	call   4e3452
  94d76a:	48 89 85 78 ff ff ff 	mov    QWORD PTR [rbp-0x88],rax
  94d771:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  94d778:	00
  94d779:	75 0a                	jne    94d785
  94d77b:	b8 00 00 00 00       	mov    eax,0x0
  94d780:	e9 d0 1e 00 00       	jmp    94f655
  94d785:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94d78c:	0f b7 85 84 fe ff ff 	movzx  eax,WORD PTR [rbp-0x17c]
  94d793:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  94d799:	b9 00 00 00 00       	mov    ecx,0x0
  94d79e:	89 c6                	mov    esi,eax
  94d7a0:	48 8b 05 79 01 54 01 	mov    rax,QWORD PTR [rip+0x1540179]        # 1e8d920
  94d7a7:	48 89 c7             	mov    rdi,rax
  94d7aa:	e8 91 29 d7 ff       	call   6c0140
  94d7af:	48 89 45 80          	mov    QWORD PTR [rbp-0x80],rax
  94d7b3:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  94d7b8:	75 0a                	jne    94d7c4
  94d7ba:	b8 00 00 00 00       	mov    eax,0x0
  94d7bf:	e9 91 1e 00 00       	jmp    94f655
  94d7c4:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94d7cb:	48 05 c8 68 00 00    	add    rax,0x68c8
  94d7d1:	48 89 c7             	mov    rdi,rax
  94d7d4:	e8 a9 f7 bd ff       	call   52cf82
  94d7d9:	48 83 f8 04          	cmp    rax,0x4
  94d7dd:	0f 97 c0             	seta   al
  94d7e0:	84 c0                	test   al,al
  94d7e2:	74 69                	je     94d84d
  94d7e4:	48 8b 05 9f ef af 00 	mov    rax,QWORD PTR [rip+0xafef9f]        # 144c78a
  94d7eb:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  94d7f2:	48 8d 85 60 ff ff ff 	lea    rax,[rbp-0xa0]
  94d7f9:	ba 05 00 00 00       	mov    edx,0x5
  94d7fe:	48 8d 35 7d ef af 00 	lea    rsi,[rip+0xafef7d]        # 144c782
  94d805:	48 89 c7             	mov    rdi,rax
  94d808:	b8 00 00 00 00       	mov    eax,0x0
  94d80d:	e8 a6 e7 af ff       	call   44bfb8
  94d812:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94d819:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  94d81f:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  94d826:	48 89 d1             	mov    rcx,rdx
  94d829:	ba 30 00 00 00       	mov    edx,0x30
  94d82e:	89 c6                	mov    esi,eax
  94d830:	48 8b 05 b1 f1 53 01 	mov    rax,QWORD PTR [rip+0x153f1b1]        # 1e8c9e8
  94d837:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  94d83e:	e8 17 0a d0 ff       	call   64e25a
  94d843:	b8 00 00 00 00       	mov    eax,0x0
  94d848:	e9 08 1e 00 00       	jmp    94f655
  94d84d:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  94d851:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d854:	48 83 c0 18          	add    rax,0x18
  94d858:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94d85b:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94d862:	48 8b 4d 80          	mov    rcx,QWORD PTR [rbp-0x80]
  94d866:	be 26 00 00 00       	mov    esi,0x26
  94d86b:	48 89 cf             	mov    rdi,rcx
  94d86e:	ff d0                	call   rax
  94d870:	89 45 8c             	mov    DWORD PTR [rbp-0x74],eax
  94d873:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94d87a:	8b 80 e0 68 00 00    	mov    eax,DWORD PTR [rax+0x68e0]
  94d880:	3b 45 8c             	cmp    eax,DWORD PTR [rbp-0x74]
  94d883:	7d 7b                	jge    94d900
  94d885:	48 8b 05 fe ee af 00 	mov    rax,QWORD PTR [rip+0xafeefe]        # 144c78a
  94d88c:	48 89 85 50 ff ff ff 	mov    QWORD PTR [rbp-0xb0],rax
  94d893:	f3 0f 2a 45 8c       	cvtsi2ss xmm0,DWORD PTR [rbp-0x74]
  94d898:	f3 0f 10 0d 60 07 b0 	movss  xmm1,DWORD PTR [rip+0xb00760]        # 144e000
  94d89f:	00
  94d8a0:	f3 0f 5e c1          	divss  xmm0,xmm1
  94d8a4:	0f 14 c0             	unpcklps xmm0,xmm0
  94d8a7:	0f 5a c0             	cvtps2pd xmm0,xmm0
  94d8aa:	48 8d 85 50 ff ff ff 	lea    rax,[rbp-0xb0]
  94d8b1:	48 8d 35 cd ee af 00 	lea    rsi,[rip+0xafeecd]        # 144c785
  94d8b8:	48 89 c7             	mov    rdi,rax
  94d8bb:	b8 01 00 00 00       	mov    eax,0x1
  94d8c0:	e8 f3 e6 af ff       	call   44bfb8
  94d8c5:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94d8cc:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  94d8d2:	48 8d 95 50 ff ff ff 	lea    rdx,[rbp-0xb0]
  94d8d9:	48 89 d1             	mov    rcx,rdx
  94d8dc:	ba 31 00 00 00       	mov    edx,0x31
  94d8e1:	89 c6                	mov    esi,eax
  94d8e3:	48 8b 05 fe f0 53 01 	mov    rax,QWORD PTR [rip+0x153f0fe]        # 1e8c9e8
  94d8ea:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  94d8f1:	e8 64 09 d0 ff       	call   64e25a
  94d8f6:	b8 00 00 00 00       	mov    eax,0x0
  94d8fb:	e9 55 1d 00 00       	jmp    94f655
  94d900:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94d907:	48 8d 95 68 ff ff ff 	lea    rdx,[rbp-0x98]
  94d90e:	48 8d 8d 6c ff ff ff 	lea    rcx,[rbp-0x94]
  94d915:	48 89 ce             	mov    rsi,rcx
  94d918:	48 89 c7             	mov    rdi,rax
  94d91b:	e8 6a 23 cb ff       	call   5ffc8a
  94d920:	8b 9d 68 ff ff ff    	mov    ebx,DWORD PTR [rbp-0x98]
  94d926:	8b 8d 6c ff ff ff    	mov    ecx,DWORD PTR [rbp-0x94]
  94d92c:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94d933:	8b 50 74             	mov    edx,DWORD PTR [rax+0x74]
  94d936:	8b 85 94 fe ff ff    	mov    eax,DWORD PTR [rbp-0x16c]
  94d93c:	41 b9 0d 00 00 00    	mov    r9d,0xd
  94d942:	41 89 d8             	mov    r8d,ebx
  94d945:	89 c6                	mov    esi,eax
  94d947:	48 8b 05 7a 0b 54 01 	mov    rax,QWORD PTR [rip+0x1540b7a]        # 1e8e4c8
  94d94e:	48 8d 78 28          	lea    rdi,[rax+0x28]
  94d952:	e8 eb d8 b7 ff       	call   4cb242
  94d957:	48 89 45 90          	mov    QWORD PTR [rbp-0x70],rax
  94d95b:	48 83 7d 90 00       	cmp    QWORD PTR [rbp-0x70],0x0
  94d960:	75 0a                	jne    94d96c
  94d962:	b8 00 00 00 00       	mov    eax,0x0
  94d967:	e9 e9 1c 00 00       	jmp    94f655
  94d96c:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94d973:	48 8d 90 2c 01 00 00 	lea    rdx,[rax+0x12c]
  94d97a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94d97e:	48 05 ac 00 00 00    	add    rax,0xac
  94d984:	48 89 d6             	mov    rsi,rdx
  94d987:	48 89 c7             	mov    rdi,rax
  94d98a:	e8 59 da af ff       	call   44b3e8
  94d98f:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94d996:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  94d999:	89 c2                	mov    edx,eax
  94d99b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94d99f:	66 89 90 d6 00 00 00 	mov    WORD PTR [rax+0xd6],dx
  94d9a6:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94d9ad:	8b 90 4c 01 00 00    	mov    edx,DWORD PTR [rax+0x14c]
  94d9b3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94d9b7:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  94d9bd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94d9c1:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  94d9c7:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94d9cb:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94d9d2:	b9 00 00 00 00       	mov    ecx,0x0
  94d9d7:	89 c2                	mov    edx,eax
  94d9d9:	be 01 00 00 00       	mov    esi,0x1
  94d9de:	48 89 df             	mov    rdi,rbx
  94d9e1:	e8 fa d1 cb ff       	call   60abe0
  94d9e6:	c7 45 9c 00 00 00 00 	mov    DWORD PTR [rbp-0x64],0x0
  94d9ed:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94d9f4:	48 05 c0 01 00 00    	add    rax,0x1c0
  94d9fa:	be ca 01 00 00       	mov    esi,0x1ca
  94d9ff:	48 89 c7             	mov    rdi,rax
  94da02:	e8 33 6e b8 ff       	call   4d483a
  94da07:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  94da0e:	8b 92 a4 01 00 00    	mov    edx,DWORD PTR [rdx+0x1a4]
  94da14:	89 c1                	mov    ecx,eax
  94da16:	0f af ca             	imul   ecx,edx
  94da19:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94da1e:	89 c8                	mov    eax,ecx
  94da20:	f7 ea                	imul   edx
  94da22:	c1 fa 05             	sar    edx,0x5
  94da25:	89 c8                	mov    eax,ecx
  94da27:	c1 f8 1f             	sar    eax,0x1f
  94da2a:	89 d1                	mov    ecx,edx
  94da2c:	29 c1                	sub    ecx,eax
  94da2e:	89 c8                	mov    eax,ecx
  94da30:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94da33:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94da37:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94da3e:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94da41:	b9 00 00 00 00       	mov    ecx,0x0
  94da46:	89 c2                	mov    edx,eax
  94da48:	be ca 01 00 00       	mov    esi,0x1ca
  94da4d:	48 89 df             	mov    rdi,rbx
  94da50:	e8 8b d1 cb ff       	call   60abe0
  94da55:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94da5c:	48 05 c0 01 00 00    	add    rax,0x1c0
  94da62:	be cd 01 00 00       	mov    esi,0x1cd
  94da67:	48 89 c7             	mov    rdi,rax
  94da6a:	e8 cb 6d b8 ff       	call   4d483a
  94da6f:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  94da76:	8b 92 a8 01 00 00    	mov    edx,DWORD PTR [rdx+0x1a8]
  94da7c:	89 c1                	mov    ecx,eax
  94da7e:	0f af ca             	imul   ecx,edx
  94da81:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94da86:	89 c8                	mov    eax,ecx
  94da88:	f7 ea                	imul   edx
  94da8a:	c1 fa 05             	sar    edx,0x5
  94da8d:	89 c8                	mov    eax,ecx
  94da8f:	c1 f8 1f             	sar    eax,0x1f
  94da92:	89 d1                	mov    ecx,edx
  94da94:	29 c1                	sub    ecx,eax
  94da96:	89 c8                	mov    eax,ecx
  94da98:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94da9b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94da9f:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94daa6:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94daa9:	b9 00 00 00 00       	mov    ecx,0x0
  94daae:	89 c2                	mov    edx,eax
  94dab0:	be cd 01 00 00       	mov    esi,0x1cd
  94dab5:	48 89 df             	mov    rdi,rbx
  94dab8:	e8 23 d1 cb ff       	call   60abe0
  94dabd:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94dac4:	48 05 c0 01 00 00    	add    rax,0x1c0
  94daca:	be cb 01 00 00       	mov    esi,0x1cb
  94dacf:	48 89 c7             	mov    rdi,rax
  94dad2:	e8 63 6d b8 ff       	call   4d483a
  94dad7:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  94dade:	8b 92 ac 01 00 00    	mov    edx,DWORD PTR [rdx+0x1ac]
  94dae4:	89 c1                	mov    ecx,eax
  94dae6:	0f af ca             	imul   ecx,edx
  94dae9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94daee:	89 c8                	mov    eax,ecx
  94daf0:	f7 ea                	imul   edx
  94daf2:	c1 fa 05             	sar    edx,0x5
  94daf5:	89 c8                	mov    eax,ecx
  94daf7:	c1 f8 1f             	sar    eax,0x1f
  94dafa:	89 d1                	mov    ecx,edx
  94dafc:	29 c1                	sub    ecx,eax
  94dafe:	89 c8                	mov    eax,ecx
  94db00:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94db03:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94db07:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94db0e:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94db11:	b9 00 00 00 00       	mov    ecx,0x0
  94db16:	89 c2                	mov    edx,eax
  94db18:	be cb 01 00 00       	mov    esi,0x1cb
  94db1d:	48 89 df             	mov    rdi,rbx
  94db20:	e8 bb d0 cb ff       	call   60abe0
  94db25:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94db2c:	48 05 c0 01 00 00    	add    rax,0x1c0
  94db32:	be ce 01 00 00       	mov    esi,0x1ce
  94db37:	48 89 c7             	mov    rdi,rax
  94db3a:	e8 fb 6c b8 ff       	call   4d483a
  94db3f:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  94db46:	8b 92 b0 01 00 00    	mov    edx,DWORD PTR [rdx+0x1b0]
  94db4c:	89 c1                	mov    ecx,eax
  94db4e:	0f af ca             	imul   ecx,edx
  94db51:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94db56:	89 c8                	mov    eax,ecx
  94db58:	f7 ea                	imul   edx
  94db5a:	c1 fa 05             	sar    edx,0x5
  94db5d:	89 c8                	mov    eax,ecx
  94db5f:	c1 f8 1f             	sar    eax,0x1f
  94db62:	89 d1                	mov    ecx,edx
  94db64:	29 c1                	sub    ecx,eax
  94db66:	89 c8                	mov    eax,ecx
  94db68:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94db6b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94db6f:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94db76:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94db79:	b9 00 00 00 00       	mov    ecx,0x0
  94db7e:	89 c2                	mov    edx,eax
  94db80:	be ce 01 00 00       	mov    esi,0x1ce
  94db85:	48 89 df             	mov    rdi,rbx
  94db88:	e8 53 d0 cb ff       	call   60abe0
  94db8d:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94db94:	48 05 c0 01 00 00    	add    rax,0x1c0
  94db9a:	be db 01 00 00       	mov    esi,0x1db
  94db9f:	48 89 c7             	mov    rdi,rax
  94dba2:	e8 93 6c b8 ff       	call   4d483a
  94dba7:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94dbaa:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dbae:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94dbb5:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94dbb8:	b9 00 00 00 00       	mov    ecx,0x0
  94dbbd:	89 c2                	mov    edx,eax
  94dbbf:	be db 01 00 00       	mov    esi,0x1db
  94dbc4:	48 89 df             	mov    rdi,rbx
  94dbc7:	e8 14 d0 cb ff       	call   60abe0
  94dbcc:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94dbd3:	48 05 c0 01 00 00    	add    rax,0x1c0
  94dbd9:	be dc 01 00 00       	mov    esi,0x1dc
  94dbde:	48 89 c7             	mov    rdi,rax
  94dbe1:	e8 54 6c b8 ff       	call   4d483a
  94dbe6:	89 45 9c             	mov    DWORD PTR [rbp-0x64],eax
  94dbe9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dbed:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94dbf4:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  94dbf7:	b9 00 00 00 00       	mov    ecx,0x0
  94dbfc:	89 c2                	mov    edx,eax
  94dbfe:	be dc 01 00 00       	mov    esi,0x1dc
  94dc03:	48 89 df             	mov    rdi,rbx
  94dc06:	e8 d5 cf cb ff       	call   60abe0
  94dc0b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dc12:	0f b6 90 50 01 00 00 	movzx  edx,BYTE PTR [rax+0x150]
  94dc19:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dc1d:	88 90 d5 00 00 00    	mov    BYTE PTR [rax+0xd5],dl
  94dc23:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dc27:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  94dc2e:	0f be c0             	movsx  eax,al
  94dc31:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dc35:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dc3c:	b9 00 00 00 00       	mov    ecx,0x0
  94dc41:	89 c2                	mov    edx,eax
  94dc43:	be 99 00 00 00       	mov    esi,0x99
  94dc48:	48 89 df             	mov    rdi,rbx
  94dc4b:	e8 90 cf cb ff       	call   60abe0
  94dc50:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dc54:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  94dc5b:	0f be c0             	movsx  eax,al
  94dc5e:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dc62:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dc69:	b9 00 00 00 00       	mov    ecx,0x0
  94dc6e:	89 c2                	mov    edx,eax
  94dc70:	be 9a 00 00 00       	mov    esi,0x9a
  94dc75:	48 89 df             	mov    rdi,rbx
  94dc78:	e8 63 cf cb ff       	call   60abe0
  94dc7d:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dc84:	0f b7 80 58 01 00 00 	movzx  eax,WORD PTR [rax+0x158]
  94dc8b:	0f bf d0             	movsx  edx,ax
  94dc8e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dc92:	89 90 18 0f 00 00    	mov    DWORD PTR [rax+0xf18],edx
  94dc98:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dc9c:	8b 80 18 0f 00 00    	mov    eax,DWORD PTR [rax+0xf18]
  94dca2:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dca6:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dcad:	b9 00 00 00 00       	mov    ecx,0x0
  94dcb2:	89 c2                	mov    edx,eax
  94dcb4:	be 2d 00 00 00       	mov    esi,0x2d
  94dcb9:	48 89 df             	mov    rdi,rbx
  94dcbc:	e8 1f cf cb ff       	call   60abe0
  94dcc1:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dcc8:	0f b6 80 51 01 00 00 	movzx  eax,BYTE PTR [rax+0x151]
  94dccf:	0f be c0             	movsx  eax,al
  94dcd2:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dcd6:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dcdd:	b9 00 00 00 00       	mov    ecx,0x0
  94dce2:	89 c2                	mov    edx,eax
  94dce4:	be 9c 00 00 00       	mov    esi,0x9c
  94dce9:	48 89 df             	mov    rdi,rbx
  94dcec:	e8 ef ce cb ff       	call   60abe0
  94dcf1:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dcf8:	0f b6 80 52 01 00 00 	movzx  eax,BYTE PTR [rax+0x152]
  94dcff:	0f be c0             	movsx  eax,al
  94dd02:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dd06:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dd0d:	b9 00 00 00 00       	mov    ecx,0x0
  94dd12:	89 c2                	mov    edx,eax
  94dd14:	be 9b 00 00 00       	mov    esi,0x9b
  94dd19:	48 89 df             	mov    rdi,rbx
  94dd1c:	e8 bf ce cb ff       	call   60abe0
  94dd21:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dd28:	0f b7 80 54 01 00 00 	movzx  eax,WORD PTR [rax+0x154]
  94dd2f:	98                   	cwde
  94dd30:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dd34:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dd3b:	b9 00 00 00 00       	mov    ecx,0x0
  94dd40:	89 c2                	mov    edx,eax
  94dd42:	be 2a 00 00 00       	mov    esi,0x2a
  94dd47:	48 89 df             	mov    rdi,rbx
  94dd4a:	e8 91 ce cb ff       	call   60abe0
  94dd4f:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dd56:	0f b7 80 56 01 00 00 	movzx  eax,WORD PTR [rax+0x156]
  94dd5d:	98                   	cwde
  94dd5e:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dd62:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dd69:	b9 00 00 00 00       	mov    ecx,0x0
  94dd6e:	89 c2                	mov    edx,eax
  94dd70:	be 30 00 00 00       	mov    esi,0x30
  94dd75:	48 89 df             	mov    rdi,rbx
  94dd78:	e8 63 ce cb ff       	call   60abe0
  94dd7d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dd81:	c6 80 d0 00 00 00 00 	mov    BYTE PTR [rax+0xd0],0x0
  94dd88:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dd8c:	ba 00 00 00 00       	mov    edx,0x0
  94dd91:	be 00 40 00 00       	mov    esi,0x4000
  94dd96:	48 89 c7             	mov    rdi,rax
  94dd99:	e8 fa b5 c5 ff       	call   5a9398
  94dd9e:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dda5:	0f b7 90 66 01 00 00 	movzx  edx,WORD PTR [rax+0x166]
  94ddac:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ddb0:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  94ddb7:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ddbb:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  94ddc2:	98                   	cwde
  94ddc3:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ddc7:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ddce:	b9 00 00 00 00       	mov    ecx,0x0
  94ddd3:	89 c2                	mov    edx,eax
  94ddd5:	be 1b 00 00 00       	mov    esi,0x1b
  94ddda:	48 89 df             	mov    rdi,rbx
  94dddd:	e8 fe cd cb ff       	call   60abe0
  94dde2:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dde9:	0f b7 80 72 01 00 00 	movzx  eax,WORD PTR [rax+0x172]
  94ddf0:	0f bf d0             	movsx  edx,ax
  94ddf3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ddf7:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  94ddfd:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94de01:	8b 80 1c 18 00 00    	mov    eax,DWORD PTR [rax+0x181c]
  94de07:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94de0b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94de12:	b9 00 00 00 00       	mov    ecx,0x0
  94de17:	89 c2                	mov    edx,eax
  94de19:	be 1a 00 00 00       	mov    esi,0x1a
  94de1e:	48 89 df             	mov    rdi,rbx
  94de21:	e8 ba cd cb ff       	call   60abe0
  94de26:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94de2d:	0f b7 80 64 01 00 00 	movzx  eax,WORD PTR [rax+0x164]
  94de34:	98                   	cwde
  94de35:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  94de38:	81 7d a0 ff 00 00 00 	cmp    DWORD PTR [rbp-0x60],0xff
  94de3f:	7e 09                	jle    94de4a
  94de41:	c7 45 a0 ff 00 00 00 	mov    DWORD PTR [rbp-0x60],0xff
  94de48:	eb 0d                	jmp    94de57
  94de4a:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  94de4e:	79 07                	jns    94de57
  94de50:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  94de57:	81 65 a0 ff 00 00 00 	and    DWORD PTR [rbp-0x60],0xff
  94de5e:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94de65:	0f b7 80 70 01 00 00 	movzx  eax,WORD PTR [rax+0x170]
  94de6c:	98                   	cwde
  94de6d:	89 45 a4             	mov    DWORD PTR [rbp-0x5c],eax
  94de70:	81 7d a4 ff 00 00 00 	cmp    DWORD PTR [rbp-0x5c],0xff
  94de77:	7e 09                	jle    94de82
  94de79:	c7 45 a4 ff 00 00 00 	mov    DWORD PTR [rbp-0x5c],0xff
  94de80:	eb 0d                	jmp    94de8f
  94de82:	83 7d a4 00          	cmp    DWORD PTR [rbp-0x5c],0x0
  94de86:	79 07                	jns    94de8f
  94de88:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  94de8f:	81 65 a4 ff 00 00 00 	and    DWORD PTR [rbp-0x5c],0xff
  94de96:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  94de99:	89 c2                	mov    edx,eax
  94de9b:	c1 e2 08             	shl    edx,0x8
  94de9e:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  94dea1:	8d 04 02             	lea    eax,[rdx+rax*1]
  94dea4:	89 c2                	mov    edx,eax
  94dea6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94deaa:	66 89 90 22 18 00 00 	mov    WORD PTR [rax+0x1822],dx
  94deb1:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94deb5:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94debc:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  94debf:	b9 00 00 00 00       	mov    ecx,0x0
  94dec4:	89 c2                	mov    edx,eax
  94dec6:	be 9e 00 00 00       	mov    esi,0x9e
  94decb:	48 89 df             	mov    rdi,rbx
  94dece:	e8 0d cd cb ff       	call   60abe0
  94ded3:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ded7:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94dede:	8b 45 a4             	mov    eax,DWORD PTR [rbp-0x5c]
  94dee1:	b9 00 00 00 00       	mov    ecx,0x0
  94dee6:	89 c2                	mov    edx,eax
  94dee8:	be 9d 00 00 00       	mov    esi,0x9d
  94deed:	48 89 df             	mov    rdi,rbx
  94def0:	e8 eb cc cb ff       	call   60abe0
  94def5:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94defc:	8b 90 5c 01 00 00    	mov    edx,DWORD PTR [rax+0x15c]
  94df02:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df06:	89 90 10 18 00 00    	mov    DWORD PTR [rax+0x1810],edx
  94df0c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df10:	8b 80 10 18 00 00    	mov    eax,DWORD PTR [rax+0x1810]
  94df16:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94df1a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94df21:	b9 00 00 00 00       	mov    ecx,0x0
  94df26:	89 c2                	mov    edx,eax
  94df28:	be 1e 00 00 00       	mov    esi,0x1e
  94df2d:	48 89 df             	mov    rdi,rbx
  94df30:	e8 ab cc cb ff       	call   60abe0
  94df35:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94df3c:	8b 90 60 01 00 00    	mov    edx,DWORD PTR [rax+0x160]
  94df42:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df46:	89 90 14 18 00 00    	mov    DWORD PTR [rax+0x1814],edx
  94df4c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df50:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  94df56:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94df5a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94df61:	b9 00 00 00 00       	mov    ecx,0x0
  94df66:	89 c2                	mov    edx,eax
  94df68:	be 1f 00 00 00       	mov    esi,0x1f
  94df6d:	48 89 df             	mov    rdi,rbx
  94df70:	e8 6b cc cb ff       	call   60abe0
  94df75:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94df7c:	8b 90 68 01 00 00    	mov    edx,DWORD PTR [rax+0x168]
  94df82:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df86:	89 90 24 18 00 00    	mov    DWORD PTR [rax+0x1824],edx
  94df8c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94df90:	8b 80 24 18 00 00    	mov    eax,DWORD PTR [rax+0x1824]
  94df96:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94df9a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dfa1:	b9 00 00 00 00       	mov    ecx,0x0
  94dfa6:	89 c2                	mov    edx,eax
  94dfa8:	be 20 00 00 00       	mov    esi,0x20
  94dfad:	48 89 df             	mov    rdi,rbx
  94dfb0:	e8 2b cc cb ff       	call   60abe0
  94dfb5:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94dfbc:	8b 90 6c 01 00 00    	mov    edx,DWORD PTR [rax+0x16c]
  94dfc2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dfc6:	89 90 0c 18 00 00    	mov    DWORD PTR [rax+0x180c],edx
  94dfcc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dfd0:	8b 80 0c 18 00 00    	mov    eax,DWORD PTR [rax+0x180c]
  94dfd6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94dfda:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94dfe1:	b9 00 00 00 00       	mov    ecx,0x0
  94dfe6:	89 c2                	mov    edx,eax
  94dfe8:	be 21 00 00 00       	mov    esi,0x21
  94dfed:	48 89 df             	mov    rdi,rbx
  94dff0:	e8 eb cb cb ff       	call   60abe0
  94dff5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94dff9:	48 05 40 12 00 00    	add    rax,0x1240
  94dfff:	be 00 00 00 00       	mov    esi,0x0
  94e004:	48 89 c7             	mov    rdi,rax
  94e007:	e8 30 37 c9 ff       	call   5e173c
  94e00c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e010:	48 c7 80 18 12 00 00 	mov    QWORD PTR [rax+0x1218],0x0
  94e017:	00 00 00 00
  94e01b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e01f:	c7 80 20 12 00 00 00 	mov    DWORD PTR [rax+0x1220],0x0
  94e026:	00 00 00
  94e029:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e02d:	c7 80 10 0f 00 00 00 	mov    DWORD PTR [rax+0xf10],0x0
  94e034:	00 00 00
  94e037:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e03e:	0f b7 80 76 01 00 00 	movzx  eax,WORD PTR [rax+0x176]
  94e045:	0f bf d0             	movsx  edx,ax
  94e048:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e04c:	89 90 14 0f 00 00    	mov    DWORD PTR [rax+0xf14],edx
  94e052:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e059:	0f b7 80 74 01 00 00 	movzx  eax,WORD PTR [rax+0x174]
  94e060:	98                   	cwde
  94e061:	89 45 a8             	mov    DWORD PTR [rbp-0x58],eax
  94e064:	8b 45 a8             	mov    eax,DWORD PTR [rbp-0x58]
  94e067:	83 f8 01             	cmp    eax,0x1
  94e06a:	74 0a                	je     94e076
  94e06c:	83 f8 02             	cmp    eax,0x2
  94e06f:	74 3d                	je     94e0ae
  94e071:	e9 36 01 00 00       	jmp    94e1ac
  94e076:	be 0e 00 00 00       	mov    esi,0xe
  94e07b:	48 8b 05 46 04 54 01 	mov    rax,QWORD PTR [rip+0x1540446]        # 1e8e4c8
  94e082:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  94e089:	e8 60 4e ba ff       	call   4f2eee
  94e08e:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94e092:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  94e099:	ba 01 00 00 00       	mov    edx,0x1
  94e09e:	48 89 c6             	mov    rsi,rax
  94e0a1:	48 89 cf             	mov    rdi,rcx
  94e0a4:	e8 13 d1 c3 ff       	call   58b1bc
  94e0a9:	e9 fe 00 00 00       	jmp    94e1ac
  94e0ae:	be 0f 00 00 00       	mov    esi,0xf
  94e0b3:	48 8b 05 0e 04 54 01 	mov    rax,QWORD PTR [rip+0x154040e]        # 1e8e4c8
  94e0ba:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  94e0c1:	e8 28 4e ba ff       	call   4f2eee
  94e0c6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94e0ca:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  94e0d1:	ba 01 00 00 00       	mov    edx,0x1
  94e0d6:	48 89 c6             	mov    rsi,rax
  94e0d9:	48 89 cf             	mov    rdi,rcx
  94e0dc:	e8 db d0 c3 ff       	call   58b1bc
  94e0e1:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e0e8:	48 05 78 01 00 00    	add    rax,0x178
  94e0ee:	48 89 c7             	mov    rdi,rax
  94e0f1:	e8 c2 6c b8 ff       	call   4d4db8
  94e0f6:	48 83 f8 03          	cmp    rax,0x3
  94e0fa:	0f 97 c0             	seta   al
  94e0fd:	84 c0                	test   al,al
  94e0ff:	0f 84 a7 00 00 00    	je     94e1ac
  94e105:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e10c:	48 05 78 01 00 00    	add    rax,0x178
  94e112:	be 00 00 00 00       	mov    esi,0x0
  94e117:	48 89 c7             	mov    rdi,rax
  94e11a:	e8 bd 7d 00 00       	call   955edc
  94e11f:	8b 10                	mov    edx,DWORD PTR [rax]
  94e121:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e125:	89 90 10 0f 00 00    	mov    DWORD PTR [rax+0xf10],edx
  94e12b:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e132:	48 05 78 01 00 00    	add    rax,0x178
  94e138:	be 01 00 00 00       	mov    esi,0x1
  94e13d:	48 89 c7             	mov    rdi,rax
  94e140:	e8 97 7d 00 00       	call   955edc
  94e145:	8b 10                	mov    edx,DWORD PTR [rax]
  94e147:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e14b:	89 90 88 0f 00 00    	mov    DWORD PTR [rax+0xf88],edx
  94e151:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e158:	48 05 78 01 00 00    	add    rax,0x178
  94e15e:	be 02 00 00 00       	mov    esi,0x2
  94e163:	48 89 c7             	mov    rdi,rax
  94e166:	e8 71 7d 00 00       	call   955edc
  94e16b:	8b 10                	mov    edx,DWORD PTR [rax]
  94e16d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e171:	89 90 90 0f 00 00    	mov    DWORD PTR [rax+0xf90],edx
  94e177:	48 8b 05 4a 03 54 01 	mov    rax,QWORD PTR [rip+0x154034a]        # 1e8e4c8
  94e17e:	8b 58 1c             	mov    ebx,DWORD PTR [rax+0x1c]
  94e181:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e188:	48 05 78 01 00 00    	add    rax,0x178
  94e18e:	be 03 00 00 00       	mov    esi,0x3
  94e193:	48 89 c7             	mov    rdi,rax
  94e196:	e8 41 7d 00 00       	call   955edc
  94e19b:	8b 00                	mov    eax,DWORD PTR [rax]
  94e19d:	8d 04 03             	lea    eax,[rbx+rax*1]
  94e1a0:	89 c2                	mov    edx,eax
  94e1a2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e1a6:	89 90 98 0f 00 00    	mov    DWORD PTR [rax+0xf98],edx
  94e1ac:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  94e1b3:	e9 55 01 00 00       	jmp    94e30d
  94e1b8:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e1bb:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e1c2:	48 63 d2             	movsxd rdx,edx
  94e1c5:	48 81 c2 c8 00 00 00 	add    rdx,0xc8
  94e1cc:	0f b7 04 50          	movzx  eax,WORD PTR [rax+rdx*2]
  94e1d0:	98                   	cwde
  94e1d1:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  94e1d4:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e1d7:	48 8b 85 70 ff ff ff 	mov    rax,QWORD PTR [rbp-0x90]
  94e1de:	48 63 d2             	movsxd rdx,edx
  94e1e1:	48 81 c2 c8 00 00 00 	add    rdx,0xc8
  94e1e8:	0f b7 44 50 08       	movzx  eax,WORD PTR [rax+rdx*2+0x8]
  94e1ed:	98                   	cwde
  94e1ee:	89 45 c4             	mov    DWORD PTR [rbp-0x3c],eax
  94e1f1:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e1f4:	48 8b 95 70 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x90]
  94e1fb:	48 98                	cdqe
  94e1fd:	0f b6 84 02 a0 01 00 	movzx  eax,BYTE PTR [rdx+rax*1+0x1a0]
  94e204:	00
  94e205:	0f be c0             	movsx  eax,al
  94e208:	89 45 c8             	mov    DWORD PTR [rbp-0x38],eax
  94e20b:	83 7d c0 00          	cmp    DWORD PTR [rbp-0x40],0x0
  94e20f:	74 2d                	je     94e23e
  94e211:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  94e215:	74 27                	je     94e23e
  94e217:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  94e21a:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  94e21d:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  94e223:	b9 00 00 00 00       	mov    ecx,0x0
  94e228:	89 c6                	mov    esi,eax
  94e22a:	48 8b 05 ef f6 53 01 	mov    rax,QWORD PTR [rip+0x153f6ef]        # 1e8d920
  94e231:	48 89 c7             	mov    rdi,rax
  94e234:	e8 07 1f d7 ff       	call   6c0140
  94e239:	48 85 c0             	test   rax,rax
  94e23c:	75 07                	jne    94e245
  94e23e:	b8 01 00 00 00       	mov    eax,0x1
  94e243:	eb 05                	jmp    94e24a
  94e245:	b8 00 00 00 00       	mov    eax,0x0
  94e24a:	84 c0                	test   al,al
  94e24c:	74 4d                	je     94e29b
  94e24e:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e251:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e255:	48 63 d2             	movsxd rdx,edx
  94e258:	48 81 c2 c8 03 00 00 	add    rdx,0x3c8
  94e25f:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  94e266:	00
  94e267:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e26a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e26e:	48 63 d2             	movsxd rdx,edx
  94e271:	48 81 c2 cc 03 00 00 	add    rdx,0x3cc
  94e278:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  94e27f:	00
  94e280:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e283:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e287:	48 63 d2             	movsxd rdx,edx
  94e28a:	48 81 c2 d0 03 00 00 	add    rdx,0x3d0
  94e291:	c7 44 90 0c 00 00 00 	mov    DWORD PTR [rax+rdx*4+0xc],0x0
  94e298:	00
  94e299:	eb 6e                	jmp    94e309
  94e29b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e29f:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  94e2a6:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  94e2a9:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  94e2ac:	41 b8 00 00 00 00    	mov    r8d,0x0
  94e2b2:	b9 01 00 00 00       	mov    ecx,0x1
  94e2b7:	89 c6                	mov    esi,eax
  94e2b9:	48 89 df             	mov    rdi,rbx
  94e2bc:	e8 8b 4b d6 ff       	call   6b2e4c
  94e2c1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e2c4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e2c8:	48 63 d2             	movsxd rdx,edx
  94e2cb:	48 8d 8a c8 03 00 00 	lea    rcx,[rdx+0x3c8]
  94e2d2:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  94e2d5:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  94e2d9:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e2dc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e2e0:	48 63 d2             	movsxd rdx,edx
  94e2e3:	48 8d 8a cc 03 00 00 	lea    rcx,[rdx+0x3cc]
  94e2ea:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  94e2ed:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  94e2f1:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  94e2f4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94e2f8:	48 63 d2             	movsxd rdx,edx
  94e2fb:	48 8d 8a d0 03 00 00 	lea    rcx,[rdx+0x3d0]
  94e302:	8b 55 c8             	mov    edx,DWORD PTR [rbp-0x38]
  94e305:	89 54 88 0c          	mov    DWORD PTR [rax+rcx*4+0xc],edx
  94e309:	83 45 ac 01          	add    DWORD PTR [rbp-0x54],0x1
  94e30d:	83 7d ac 03          	cmp    DWORD PTR [rbp-0x54],0x3
  94e311:	0f 9e c0             	setle  al
  94e314:	84 c0                	test   al,al
  94e316:	0f 85 9c fe ff ff    	jne    94e1b8
  94e31c:	48 83 bd 78 fe ff ff 	cmp    QWORD PTR [rbp-0x188],0x0
  94e323:	00
  94e324:	0f 84 b2 00 00 00    	je     94e3dc
  94e32a:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e331:	8b 00                	mov    eax,DWORD PTR [rax]
  94e333:	89 85 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],eax
  94e339:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e340:	8b 40 04             	mov    eax,DWORD PTR [rax+0x4]
  94e343:	89 85 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],eax
  94e349:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e350:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  94e353:	89 85 08 ff ff ff    	mov    DWORD PTR [rbp-0xf8],eax
  94e359:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e360:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  94e363:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  94e369:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e370:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  94e373:	89 85 10 ff ff ff    	mov    DWORD PTR [rbp-0xf0],eax
  94e379:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e380:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  94e383:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  94e389:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e390:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  94e393:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  94e399:	c7 45 cc 00 00 00 00 	mov    DWORD PTR [rbp-0x34],0x0
  94e3a0:	eb 2a                	jmp    94e3cc
  94e3a2:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  94e3a5:	8b 4d cc             	mov    ecx,DWORD PTR [rbp-0x34]
  94e3a8:	48 8b 85 78 fe ff ff 	mov    rax,QWORD PTR [rbp-0x188]
  94e3af:	48 63 c9             	movsxd rcx,ecx
  94e3b2:	48 83 c1 04          	add    rcx,0x4
  94e3b6:	8b 44 88 0c          	mov    eax,DWORD PTR [rax+rcx*4+0xc]
  94e3ba:	48 63 d2             	movsxd rdx,edx
  94e3bd:	48 83 c2 04          	add    rdx,0x4
  94e3c1:	89 84 95 0c ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0xf4],eax
  94e3c8:	83 45 cc 01          	add    DWORD PTR [rbp-0x34],0x1
  94e3cc:	83 7d cc 09          	cmp    DWORD PTR [rbp-0x34],0x9
  94e3d0:	0f 9e c0             	setle  al
  94e3d3:	84 c0                	test   al,al
  94e3d5:	75 cb                	jne    94e3a2
  94e3d7:	e9 49 01 00 00       	jmp    94e525
  94e3dc:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  94e3e0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94e3e3:	48 83 c0 10          	add    rax,0x10
  94e3e7:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94e3ea:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  94e3ee:	be 08 00 00 00       	mov    esi,0x8
  94e3f3:	48 89 d7             	mov    rdi,rdx
  94e3f6:	ff d0                	call   rax
  94e3f8:	89 c3                	mov    ebx,eax
  94e3fa:	48 8d 8d 48 ff ff ff 	lea    rcx,[rbp-0xb8]
  94e401:	48 8d 95 4c ff ff ff 	lea    rdx,[rbp-0xb4]
  94e408:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e40f:	41 b8 03 00 00 00    	mov    r8d,0x3
  94e415:	89 de                	mov    esi,ebx
  94e417:	48 89 c7             	mov    rdi,rax
  94e41a:	e8 0b 53 c7 ff       	call   5c372a
  94e41f:	8b 85 4c ff ff ff    	mov    eax,DWORD PTR [rbp-0xb4]
  94e425:	89 85 00 ff ff ff    	mov    DWORD PTR [rbp-0x100],eax
  94e42b:	8b 85 48 ff ff ff    	mov    eax,DWORD PTR [rbp-0xb8]
  94e431:	89 85 04 ff ff ff    	mov    DWORD PTR [rbp-0xfc],eax
  94e437:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e43e:	48 05 c0 01 00 00    	add    rax,0x1c0
  94e444:	be 12 00 00 00       	mov    esi,0x12
  94e449:	48 89 c7             	mov    rdi,rax
  94e44c:	e8 e9 63 b8 ff       	call   4d483a
  94e451:	89 85 08 ff ff ff    	mov    DWORD PTR [rbp-0xf8],eax
  94e457:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e45e:	48 05 c0 01 00 00    	add    rax,0x1c0
  94e464:	be 15 00 00 00       	mov    esi,0x15
  94e469:	48 89 c7             	mov    rdi,rax
  94e46c:	e8 c9 63 b8 ff       	call   4d483a
  94e471:	89 85 0c ff ff ff    	mov    DWORD PTR [rbp-0xf4],eax
  94e477:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e47e:	48 05 c0 01 00 00    	add    rax,0x1c0
  94e484:	be 13 00 00 00       	mov    esi,0x13
  94e489:	48 89 c7             	mov    rdi,rax
  94e48c:	e8 a9 63 b8 ff       	call   4d483a
  94e491:	89 85 10 ff ff ff    	mov    DWORD PTR [rbp-0xf0],eax
  94e497:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e49e:	48 05 c0 01 00 00    	add    rax,0x1c0
  94e4a4:	be 14 00 00 00       	mov    esi,0x14
  94e4a9:	48 89 c7             	mov    rdi,rax
  94e4ac:	e8 89 63 b8 ff       	call   4d483a
  94e4b1:	89 85 14 ff ff ff    	mov    DWORD PTR [rbp-0xec],eax
  94e4b7:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94e4be:	48 05 c0 01 00 00    	add    rax,0x1c0
  94e4c4:	be 16 00 00 00       	mov    esi,0x16
  94e4c9:	48 89 c7             	mov    rdi,rax
  94e4cc:	e8 69 63 b8 ff       	call   4d483a
  94e4d1:	89 85 18 ff ff ff    	mov    DWORD PTR [rbp-0xe8],eax
  94e4d7:	c7 45 d0 00 00 00 00 	mov    DWORD PTR [rbp-0x30],0x0
  94e4de:	eb 3a                	jmp    94e51a
  94e4e0:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  94e4e3:	05 91 01 00 00       	add    eax,0x191
  94e4e8:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  94e4ef:	48 81 c2 c0 01 00 00 	add    rdx,0x1c0
  94e4f6:	89 c6                	mov    esi,eax
  94e4f8:	48 89 d7             	mov    rdi,rdx
  94e4fb:	e8 3a 63 b8 ff       	call   4d483a
  94e500:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  94e503:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  94e506:	48 98                	cdqe
  94e508:	48 8d 50 04          	lea    rdx,[rax+0x4]
  94e50c:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  94e50f:	89 84 95 0c ff ff ff 	mov    DWORD PTR [rbp+rdx*4-0xf4],eax
  94e516:	83 45 d0 01          	add    DWORD PTR [rbp-0x30],0x1
  94e51a:	83 7d d0 09          	cmp    DWORD PTR [rbp-0x30],0x9
  94e51e:	0f 9e c0             	setle  al
  94e521:	84 c0                	test   al,al
  94e523:	75 bb                	jne    94e4e0
  94e525:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94e52c:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  94e530:	b9 00 00 00 00       	mov    ecx,0x0
  94e535:	be 02 00 00 00       	mov    esi,0x2
  94e53a:	48 89 c7             	mov    rdi,rax
  94e53d:	e8 6a 8a c8 ff       	call   5d6fac
  94e542:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  94e546:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94e54d:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  94e551:	be 02 00 00 00       	mov    esi,0x2
  94e556:	48 89 c7             	mov    rdi,rax
  94e559:	e8 ee 89 c8 ff       	call   5d6f4c
  94e55e:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  94e561:	c7 45 ac 00 00 00 00 	mov    DWORD PTR [rbp-0x54],0x0
  94e568:	e9 f2 0d 00 00       	jmp    94f35f
  94e56d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e570:	48 63 d0             	movsxd rdx,eax
  94e573:	48 89 d0             	mov    rax,rdx
  94e576:	48 c1 e0 03          	shl    rax,0x3
  94e57a:	48 01 d0             	add    rax,rdx
  94e57d:	48 c1 e0 03          	shl    rax,0x3
  94e581:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e585:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e588:	3d 62 02 00 00       	cmp    eax,0x262
  94e58d:	0f 84 bc 01 00 00    	je     94e74f
  94e593:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e596:	48 63 d0             	movsxd rdx,eax
  94e599:	48 89 d0             	mov    rax,rdx
  94e59c:	48 c1 e0 03          	shl    rax,0x3
  94e5a0:	48 01 d0             	add    rax,rdx
  94e5a3:	48 c1 e0 03          	shl    rax,0x3
  94e5a7:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e5ab:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e5ae:	3d 63 02 00 00       	cmp    eax,0x263
  94e5b3:	0f 84 96 01 00 00    	je     94e74f
  94e5b9:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e5bc:	48 63 d0             	movsxd rdx,eax
  94e5bf:	48 89 d0             	mov    rax,rdx
  94e5c2:	48 c1 e0 03          	shl    rax,0x3
  94e5c6:	48 01 d0             	add    rax,rdx
  94e5c9:	48 c1 e0 03          	shl    rax,0x3
  94e5cd:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e5d1:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e5d4:	3d 64 02 00 00       	cmp    eax,0x264
  94e5d9:	0f 84 70 01 00 00    	je     94e74f
  94e5df:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e5e2:	48 63 d0             	movsxd rdx,eax
  94e5e5:	48 89 d0             	mov    rax,rdx
  94e5e8:	48 c1 e0 03          	shl    rax,0x3
  94e5ec:	48 01 d0             	add    rax,rdx
  94e5ef:	48 c1 e0 03          	shl    rax,0x3
  94e5f3:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e5f7:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e5fa:	3d 65 02 00 00       	cmp    eax,0x265
  94e5ff:	0f 84 4a 01 00 00    	je     94e74f
  94e605:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e608:	48 63 d0             	movsxd rdx,eax
  94e60b:	48 89 d0             	mov    rax,rdx
  94e60e:	48 c1 e0 03          	shl    rax,0x3
  94e612:	48 01 d0             	add    rax,rdx
  94e615:	48 c1 e0 03          	shl    rax,0x3
  94e619:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e61d:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e620:	3d 66 02 00 00       	cmp    eax,0x266
  94e625:	0f 84 24 01 00 00    	je     94e74f
  94e62b:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e62e:	48 63 d0             	movsxd rdx,eax
  94e631:	48 89 d0             	mov    rax,rdx
  94e634:	48 c1 e0 03          	shl    rax,0x3
  94e638:	48 01 d0             	add    rax,rdx
  94e63b:	48 c1 e0 03          	shl    rax,0x3
  94e63f:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e643:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e646:	3d 67 02 00 00       	cmp    eax,0x267
  94e64b:	0f 84 fe 00 00 00    	je     94e74f
  94e651:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e654:	48 63 d0             	movsxd rdx,eax
  94e657:	48 89 d0             	mov    rax,rdx
  94e65a:	48 c1 e0 03          	shl    rax,0x3
  94e65e:	48 01 d0             	add    rax,rdx
  94e661:	48 c1 e0 03          	shl    rax,0x3
  94e665:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e669:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e66c:	3d 68 02 00 00       	cmp    eax,0x268
  94e671:	0f 84 d8 00 00 00    	je     94e74f
  94e677:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e67a:	48 63 d0             	movsxd rdx,eax
  94e67d:	48 89 d0             	mov    rax,rdx
  94e680:	48 c1 e0 03          	shl    rax,0x3
  94e684:	48 01 d0             	add    rax,rdx
  94e687:	48 c1 e0 03          	shl    rax,0x3
  94e68b:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e68f:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e692:	3d 69 02 00 00       	cmp    eax,0x269
  94e697:	0f 84 b2 00 00 00    	je     94e74f
  94e69d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e6a0:	48 63 d0             	movsxd rdx,eax
  94e6a3:	48 89 d0             	mov    rax,rdx
  94e6a6:	48 c1 e0 03          	shl    rax,0x3
  94e6aa:	48 01 d0             	add    rax,rdx
  94e6ad:	48 c1 e0 03          	shl    rax,0x3
  94e6b1:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e6b5:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e6b8:	3d 6a 02 00 00       	cmp    eax,0x26a
  94e6bd:	0f 84 8c 00 00 00    	je     94e74f
  94e6c3:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e6c6:	48 63 d0             	movsxd rdx,eax
  94e6c9:	48 89 d0             	mov    rax,rdx
  94e6cc:	48 c1 e0 03          	shl    rax,0x3
  94e6d0:	48 01 d0             	add    rax,rdx
  94e6d3:	48 c1 e0 03          	shl    rax,0x3
  94e6d7:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e6db:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e6de:	3d 6b 02 00 00       	cmp    eax,0x26b
  94e6e3:	74 6a                	je     94e74f
  94e6e5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e6e8:	48 63 d0             	movsxd rdx,eax
  94e6eb:	48 89 d0             	mov    rax,rdx
  94e6ee:	48 c1 e0 03          	shl    rax,0x3
  94e6f2:	48 01 d0             	add    rax,rdx
  94e6f5:	48 c1 e0 03          	shl    rax,0x3
  94e6f9:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e6fd:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e700:	3d 6c 02 00 00       	cmp    eax,0x26c
  94e705:	74 48                	je     94e74f
  94e707:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e70a:	48 63 d0             	movsxd rdx,eax
  94e70d:	48 89 d0             	mov    rax,rdx
  94e710:	48 c1 e0 03          	shl    rax,0x3
  94e714:	48 01 d0             	add    rax,rdx
  94e717:	48 c1 e0 03          	shl    rax,0x3
  94e71b:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e71f:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e722:	3d 6d 02 00 00       	cmp    eax,0x26d
  94e727:	74 26                	je     94e74f
  94e729:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e72c:	48 63 d0             	movsxd rdx,eax
  94e72f:	48 89 d0             	mov    rax,rdx
  94e732:	48 c1 e0 03          	shl    rax,0x3
  94e736:	48 01 d0             	add    rax,rdx
  94e739:	48 c1 e0 03          	shl    rax,0x3
  94e73d:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e741:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94e744:	3d 6e 02 00 00       	cmp    eax,0x26e
  94e749:	0f 85 02 0c 00 00    	jne    94f351
  94e74f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e752:	48 63 d0             	movsxd rdx,eax
  94e755:	48 89 d0             	mov    rax,rdx
  94e758:	48 c1 e0 03          	shl    rax,0x3
  94e75c:	48 01 d0             	add    rax,rdx
  94e75f:	48 c1 e0 03          	shl    rax,0x3
  94e763:	48 89 c3             	mov    rbx,rax
  94e766:	48 03 5d b0          	add    rbx,QWORD PTR [rbp-0x50]
  94e76a:	8b 8d 00 ff ff ff    	mov    ecx,DWORD PTR [rbp-0x100]
  94e770:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e773:	48 63 d0             	movsxd rdx,eax
  94e776:	48 89 d0             	mov    rax,rdx
  94e779:	48 c1 e0 03          	shl    rax,0x3
  94e77d:	48 01 d0             	add    rax,rdx
  94e780:	48 c1 e0 03          	shl    rax,0x3
  94e784:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e788:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  94e78b:	0f af c8             	imul   ecx,eax
  94e78e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e793:	89 c8                	mov    eax,ecx
  94e795:	f7 ea                	imul   edx
  94e797:	c1 fa 05             	sar    edx,0x5
  94e79a:	89 c8                	mov    eax,ecx
  94e79c:	c1 f8 1f             	sar    eax,0x1f
  94e79f:	89 d1                	mov    ecx,edx
  94e7a1:	29 c1                	sub    ecx,eax
  94e7a3:	89 c8                	mov    eax,ecx
  94e7a5:	f3 0f 2a c8          	cvtsi2ss xmm1,eax
  94e7a9:	0f be 85 80 fe ff ff 	movsx  eax,BYTE PTR [rbp-0x180]
  94e7b0:	f3 0f 2a d0          	cvtsi2ss xmm2,eax
  94e7b4:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e7b7:	48 63 d0             	movsxd rdx,eax
  94e7ba:	48 89 d0             	mov    rax,rdx
  94e7bd:	48 c1 e0 03          	shl    rax,0x3
  94e7c1:	48 01 d0             	add    rax,rdx
  94e7c4:	48 c1 e0 03          	shl    rax,0x3
  94e7c8:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e7cc:	8b 40 34             	mov    eax,DWORD PTR [rax+0x34]
  94e7cf:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94e7d3:	f3 0f 59 c2          	mulss  xmm0,xmm2
  94e7d7:	f3 0f 10 15 21 f8 af 	movss  xmm2,DWORD PTR [rip+0xaff821]        # 144e000
  94e7de:	00
  94e7df:	f3 0f 5e c2          	divss  xmm0,xmm2
  94e7e3:	f3 0f 10 15 19 f8 af 	movss  xmm2,DWORD PTR [rip+0xaff819]        # 144e004
  94e7ea:	00
  94e7eb:	f3 0f 58 d0          	addss  xmm2,xmm0
  94e7ef:	8b 8d 08 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xf8]
  94e7f5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e7f8:	48 63 d0             	movsxd rdx,eax
  94e7fb:	48 89 d0             	mov    rax,rdx
  94e7fe:	48 c1 e0 03          	shl    rax,0x3
  94e802:	48 01 d0             	add    rax,rdx
  94e805:	48 c1 e0 03          	shl    rax,0x3
  94e809:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e80d:	8b 40 14             	mov    eax,DWORD PTR [rax+0x14]
  94e810:	0f af c8             	imul   ecx,eax
  94e813:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e818:	89 c8                	mov    eax,ecx
  94e81a:	f7 ea                	imul   edx
  94e81c:	c1 fa 05             	sar    edx,0x5
  94e81f:	89 c8                	mov    eax,ecx
  94e821:	c1 f8 1f             	sar    eax,0x1f
  94e824:	89 d6                	mov    esi,edx
  94e826:	29 c6                	sub    esi,eax
  94e828:	8b 8d 0c ff ff ff    	mov    ecx,DWORD PTR [rbp-0xf4]
  94e82e:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e831:	48 63 d0             	movsxd rdx,eax
  94e834:	48 89 d0             	mov    rax,rdx
  94e837:	48 c1 e0 03          	shl    rax,0x3
  94e83b:	48 01 d0             	add    rax,rdx
  94e83e:	48 c1 e0 03          	shl    rax,0x3
  94e842:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e846:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  94e849:	0f af c8             	imul   ecx,eax
  94e84c:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e851:	89 c8                	mov    eax,ecx
  94e853:	f7 ea                	imul   edx
  94e855:	c1 fa 05             	sar    edx,0x5
  94e858:	89 c8                	mov    eax,ecx
  94e85a:	c1 f8 1f             	sar    eax,0x1f
  94e85d:	89 d1                	mov    ecx,edx
  94e85f:	29 c1                	sub    ecx,eax
  94e861:	89 c8                	mov    eax,ecx
  94e863:	01 c6                	add    esi,eax
  94e865:	8b 8d 10 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xf0]
  94e86b:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e86e:	48 63 d0             	movsxd rdx,eax
  94e871:	48 89 d0             	mov    rax,rdx
  94e874:	48 c1 e0 03          	shl    rax,0x3
  94e878:	48 01 d0             	add    rax,rdx
  94e87b:	48 c1 e0 03          	shl    rax,0x3
  94e87f:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e883:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  94e886:	0f af c8             	imul   ecx,eax
  94e889:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e88e:	89 c8                	mov    eax,ecx
  94e890:	f7 ea                	imul   edx
  94e892:	c1 fa 05             	sar    edx,0x5
  94e895:	89 c8                	mov    eax,ecx
  94e897:	c1 f8 1f             	sar    eax,0x1f
  94e89a:	89 d1                	mov    ecx,edx
  94e89c:	29 c1                	sub    ecx,eax
  94e89e:	89 c8                	mov    eax,ecx
  94e8a0:	01 c6                	add    esi,eax
  94e8a2:	8b 8d 14 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xec]
  94e8a8:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e8ab:	48 63 d0             	movsxd rdx,eax
  94e8ae:	48 89 d0             	mov    rax,rdx
  94e8b1:	48 c1 e0 03          	shl    rax,0x3
  94e8b5:	48 01 d0             	add    rax,rdx
  94e8b8:	48 c1 e0 03          	shl    rax,0x3
  94e8bc:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e8c0:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  94e8c3:	0f af c8             	imul   ecx,eax
  94e8c6:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e8cb:	89 c8                	mov    eax,ecx
  94e8cd:	f7 ea                	imul   edx
  94e8cf:	c1 fa 05             	sar    edx,0x5
  94e8d2:	89 c8                	mov    eax,ecx
  94e8d4:	c1 f8 1f             	sar    eax,0x1f
  94e8d7:	89 d1                	mov    ecx,edx
  94e8d9:	29 c1                	sub    ecx,eax
  94e8db:	89 c8                	mov    eax,ecx
  94e8dd:	01 c6                	add    esi,eax
  94e8df:	8b 8d 18 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xe8]
  94e8e5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e8e8:	48 63 d0             	movsxd rdx,eax
  94e8eb:	48 89 d0             	mov    rax,rdx
  94e8ee:	48 c1 e0 03          	shl    rax,0x3
  94e8f2:	48 01 d0             	add    rax,rdx
  94e8f5:	48 c1 e0 03          	shl    rax,0x3
  94e8f9:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e8fd:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  94e900:	0f af c8             	imul   ecx,eax
  94e903:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e908:	89 c8                	mov    eax,ecx
  94e90a:	f7 ea                	imul   edx
  94e90c:	c1 fa 05             	sar    edx,0x5
  94e90f:	89 c8                	mov    eax,ecx
  94e911:	c1 f8 1f             	sar    eax,0x1f
  94e914:	89 d1                	mov    ecx,edx
  94e916:	29 c1                	sub    ecx,eax
  94e918:	89 c8                	mov    eax,ecx
  94e91a:	8d 04 06             	lea    eax,[rsi+rax*1]
  94e91d:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94e921:	f3 0f 59 c2          	mulss  xmm0,xmm2
  94e925:	f3 0f 58 c8          	addss  xmm1,xmm0
  94e929:	8b 8d 04 ff ff ff    	mov    ecx,DWORD PTR [rbp-0xfc]
  94e92f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e932:	48 63 d0             	movsxd rdx,eax
  94e935:	48 89 d0             	mov    rax,rdx
  94e938:	48 c1 e0 03          	shl    rax,0x3
  94e93c:	48 01 d0             	add    rax,rdx
  94e93f:	48 c1 e0 03          	shl    rax,0x3
  94e943:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e947:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  94e94a:	0f af c8             	imul   ecx,eax
  94e94d:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94e952:	89 c8                	mov    eax,ecx
  94e954:	f7 ea                	imul   edx
  94e956:	c1 fa 05             	sar    edx,0x5
  94e959:	89 c8                	mov    eax,ecx
  94e95b:	c1 f8 1f             	sar    eax,0x1f
  94e95e:	89 d1                	mov    ecx,edx
  94e960:	29 c1                	sub    ecx,eax
  94e962:	89 c8                	mov    eax,ecx
  94e964:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94e968:	f3 0f 58 c8          	addss  xmm1,xmm0
  94e96c:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e96f:	48 63 d0             	movsxd rdx,eax
  94e972:	48 89 d0             	mov    rax,rdx
  94e975:	48 c1 e0 03          	shl    rax,0x3
  94e979:	48 01 d0             	add    rax,rdx
  94e97c:	48 c1 e0 03          	shl    rax,0x3
  94e980:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e984:	8b 40 38             	mov    eax,DWORD PTR [rax+0x38]
  94e987:	f3 0f 2a c0          	cvtsi2ss xmm0,eax
  94e98b:	f3 0f 58 c1          	addss  xmm0,xmm1
  94e98f:	f3 0f 2c c0          	cvttss2si eax,xmm0
  94e993:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  94e996:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e999:	48 63 d0             	movsxd rdx,eax
  94e99c:	48 89 d0             	mov    rax,rdx
  94e99f:	48 c1 e0 03          	shl    rax,0x3
  94e9a3:	48 01 d0             	add    rax,rdx
  94e9a6:	48 c1 e0 03          	shl    rax,0x3
  94e9aa:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e9ae:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  94e9b1:	85 c0                	test   eax,eax
  94e9b3:	7e 63                	jle    94ea18
  94e9b5:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e9b8:	48 63 d0             	movsxd rdx,eax
  94e9bb:	48 89 d0             	mov    rax,rdx
  94e9be:	48 c1 e0 03          	shl    rax,0x3
  94e9c2:	48 01 d0             	add    rax,rdx
  94e9c5:	48 c1 e0 03          	shl    rax,0x3
  94e9c9:	48 89 c3             	mov    rbx,rax
  94e9cc:	48 03 5d b0          	add    rbx,QWORD PTR [rbp-0x50]
  94e9d0:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e9d3:	48 63 d0             	movsxd rdx,eax
  94e9d6:	48 89 d0             	mov    rax,rdx
  94e9d9:	48 c1 e0 03          	shl    rax,0x3
  94e9dd:	48 01 d0             	add    rax,rdx
  94e9e0:	48 c1 e0 03          	shl    rax,0x3
  94e9e4:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94e9e8:	48 8d 48 2c          	lea    rcx,[rax+0x2c]
  94e9ec:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94e9ef:	48 63 d0             	movsxd rdx,eax
  94e9f2:	48 89 d0             	mov    rax,rdx
  94e9f5:	48 c1 e0 03          	shl    rax,0x3
  94e9f9:	48 01 d0             	add    rax,rdx
  94e9fc:	48 c1 e0 03          	shl    rax,0x3
  94ea00:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ea04:	48 83 c0 44          	add    rax,0x44
  94ea08:	48 89 ce             	mov    rsi,rcx
  94ea0b:	48 89 c7             	mov    rdi,rax
  94ea0e:	e8 58 97 c8 ff       	call   5d816b
  94ea13:	8b 00                	mov    eax,DWORD PTR [rax]
  94ea15:	89 43 44             	mov    DWORD PTR [rbx+0x44],eax
  94ea18:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ea1b:	48 63 d0             	movsxd rdx,eax
  94ea1e:	48 89 d0             	mov    rax,rdx
  94ea21:	48 c1 e0 03          	shl    rax,0x3
  94ea25:	48 01 d0             	add    rax,rdx
  94ea28:	48 c1 e0 03          	shl    rax,0x3
  94ea2c:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ea30:	8b 40 3c             	mov    eax,DWORD PTR [rax+0x3c]
  94ea33:	2d 62 02 00 00       	sub    eax,0x262
  94ea38:	83 f8 1f             	cmp    eax,0x1f
  94ea3b:	0f 87 1a 09 00 00    	ja     94f35b
  94ea41:	89 c0                	mov    eax,eax
  94ea43:	48 8d 14 85 00 00 00 	lea    rdx,[rax*4+0x0]
  94ea4a:	00
  94ea4b:	48 8d 05 42 dd af 00 	lea    rax,[rip+0xafdd42]        # 144c794
  94ea52:	8b 04 02             	mov    eax,DWORD PTR [rdx+rax*1]
  94ea55:	48 63 d0             	movsxd rdx,eax
  94ea58:	48 8d 05 35 dd af 00 	lea    rax,[rip+0xafdd35]        # 144c794
  94ea5f:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  94ea63:	ff e0                	jmp    rax
  94ea65:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ea69:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  94ea6f:	3d 40 0d 03 00       	cmp    eax,0x30d40
  94ea74:	7e 4e                	jle    94eac4
  94ea76:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ea7a:	8b 88 08 18 00 00    	mov    ecx,DWORD PTR [rax+0x1808]
  94ea80:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ea85:	89 c8                	mov    eax,ecx
  94ea87:	f7 ea                	imul   edx
  94ea89:	c1 fa 05             	sar    edx,0x5
  94ea8c:	89 c8                	mov    eax,ecx
  94ea8e:	c1 f8 1f             	sar    eax,0x1f
  94ea91:	89 d1                	mov    ecx,edx
  94ea93:	29 c1                	sub    ecx,eax
  94ea95:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ea98:	48 63 d0             	movsxd rdx,eax
  94ea9b:	48 89 d0             	mov    rax,rdx
  94ea9e:	48 c1 e0 03          	shl    rax,0x3
  94eaa2:	48 01 d0             	add    rax,rdx
  94eaa5:	48 c1 e0 03          	shl    rax,0x3
  94eaa9:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94eaad:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94eab0:	83 c0 64             	add    eax,0x64
  94eab3:	89 ca                	mov    edx,ecx
  94eab5:	0f af d0             	imul   edx,eax
  94eab8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eabc:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  94eac2:	eb 48                	jmp    94eb0c
  94eac4:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eac8:	8b 88 08 18 00 00    	mov    ecx,DWORD PTR [rax+0x1808]
  94eace:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ead1:	48 63 d0             	movsxd rdx,eax
  94ead4:	48 89 d0             	mov    rax,rdx
  94ead7:	48 c1 e0 03          	shl    rax,0x3
  94eadb:	48 01 d0             	add    rax,rdx
  94eade:	48 c1 e0 03          	shl    rax,0x3
  94eae2:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94eae6:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94eae9:	83 c0 64             	add    eax,0x64
  94eaec:	0f af c8             	imul   ecx,eax
  94eaef:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94eaf4:	89 c8                	mov    eax,ecx
  94eaf6:	f7 ea                	imul   edx
  94eaf8:	c1 fa 05             	sar    edx,0x5
  94eafb:	89 c8                	mov    eax,ecx
  94eafd:	c1 f8 1f             	sar    eax,0x1f
  94eb00:	29 c2                	sub    edx,eax
  94eb02:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eb06:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  94eb0c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eb10:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  94eb16:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94eb1a:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94eb21:	b9 00 00 00 00       	mov    ecx,0x0
  94eb26:	89 c2                	mov    edx,eax
  94eb28:	be 01 00 00 00       	mov    esi,0x1
  94eb2d:	48 89 df             	mov    rdi,rbx
  94eb30:	e8 ab c0 cb ff       	call   60abe0
  94eb35:	e9 21 08 00 00       	jmp    94f35b
  94eb3a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eb3e:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  94eb45:	0f be c8             	movsx  ecx,al
  94eb48:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94eb4b:	48 63 d0             	movsxd rdx,eax
  94eb4e:	48 89 d0             	mov    rax,rdx
  94eb51:	48 c1 e0 03          	shl    rax,0x3
  94eb55:	48 01 d0             	add    rax,rdx
  94eb58:	48 c1 e0 03          	shl    rax,0x3
  94eb5c:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94eb60:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94eb63:	83 c0 64             	add    eax,0x64
  94eb66:	0f af c8             	imul   ecx,eax
  94eb69:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94eb6e:	89 c8                	mov    eax,ecx
  94eb70:	f7 ea                	imul   edx
  94eb72:	c1 fa 05             	sar    edx,0x5
  94eb75:	89 c8                	mov    eax,ecx
  94eb77:	c1 f8 1f             	sar    eax,0x1f
  94eb7a:	89 d1                	mov    ecx,edx
  94eb7c:	29 c1                	sub    ecx,eax
  94eb7e:	89 c8                	mov    eax,ecx
  94eb80:	89 c2                	mov    edx,eax
  94eb82:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eb86:	88 90 d5 00 00 00    	mov    BYTE PTR [rax+0xd5],dl
  94eb8c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eb90:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  94eb97:	0f be c0             	movsx  eax,al
  94eb9a:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94eb9e:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94eba5:	b9 00 00 00 00       	mov    ecx,0x0
  94ebaa:	89 c2                	mov    edx,eax
  94ebac:	be 99 00 00 00       	mov    esi,0x99
  94ebb1:	48 89 df             	mov    rdi,rbx
  94ebb4:	e8 27 c0 cb ff       	call   60abe0
  94ebb9:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ebbd:	0f b6 80 d5 00 00 00 	movzx  eax,BYTE PTR [rax+0xd5]
  94ebc4:	0f be c0             	movsx  eax,al
  94ebc7:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ebcb:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ebd2:	b9 00 00 00 00       	mov    ecx,0x0
  94ebd7:	89 c2                	mov    edx,eax
  94ebd9:	be 9a 00 00 00       	mov    esi,0x9a
  94ebde:	48 89 df             	mov    rdi,rbx
  94ebe1:	e8 fa bf cb ff       	call   60abe0
  94ebe6:	e9 70 07 00 00       	jmp    94f35b
  94ebeb:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ebee:	48 63 d0             	movsxd rdx,eax
  94ebf1:	48 89 d0             	mov    rax,rdx
  94ebf4:	48 c1 e0 03          	shl    rax,0x3
  94ebf8:	48 01 d0             	add    rax,rdx
  94ebfb:	48 c1 e0 03          	shl    rax,0x3
  94ebff:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ec03:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94ec06:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  94ec09:	48 83 bd 78 ff ff ff 	cmp    QWORD PTR [rbp-0x88],0x0
  94ec10:	00
  94ec11:	74 32                	je     94ec45
  94ec13:	0f b7 85 84 fe ff ff 	movzx  eax,WORD PTR [rbp-0x17c]
  94ec1a:	48 8b 95 78 ff ff ff 	mov    rdx,QWORD PTR [rbp-0x88]
  94ec21:	48 8d 9a 28 19 00 00 	lea    rbx,[rdx+0x1928]
  94ec28:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  94ec2b:	41 89 d0             	mov    r8d,edx
  94ec2e:	b9 64 02 00 00       	mov    ecx,0x264
  94ec33:	ba 00 00 00 00       	mov    edx,0x0
  94ec38:	89 c6                	mov    esi,eax
  94ec3a:	48 89 df             	mov    rdi,rbx
  94ec3d:	e8 0c 35 37 00       	call   cc214e
  94ec42:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  94ec45:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ec49:	8b 80 10 18 00 00    	mov    eax,DWORD PTR [rax+0x1810]
  94ec4f:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  94ec52:	83 c2 64             	add    edx,0x64
  94ec55:	89 c1                	mov    ecx,eax
  94ec57:	0f af ca             	imul   ecx,edx
  94ec5a:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ec5f:	89 c8                	mov    eax,ecx
  94ec61:	f7 ea                	imul   edx
  94ec63:	c1 fa 05             	sar    edx,0x5
  94ec66:	89 c8                	mov    eax,ecx
  94ec68:	c1 f8 1f             	sar    eax,0x1f
  94ec6b:	29 c2                	sub    edx,eax
  94ec6d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ec71:	89 90 10 18 00 00    	mov    DWORD PTR [rax+0x1810],edx
  94ec77:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ec7b:	8b 80 10 18 00 00    	mov    eax,DWORD PTR [rax+0x1810]
  94ec81:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ec85:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ec8c:	b9 00 00 00 00       	mov    ecx,0x0
  94ec91:	89 c2                	mov    edx,eax
  94ec93:	be 1e 00 00 00       	mov    esi,0x1e
  94ec98:	48 89 df             	mov    rdi,rbx
  94ec9b:	e8 40 bf cb ff       	call   60abe0
  94eca0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eca4:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  94ecaa:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  94ecad:	83 c2 64             	add    edx,0x64
  94ecb0:	89 c1                	mov    ecx,eax
  94ecb2:	0f af ca             	imul   ecx,edx
  94ecb5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ecba:	89 c8                	mov    eax,ecx
  94ecbc:	f7 ea                	imul   edx
  94ecbe:	c1 fa 05             	sar    edx,0x5
  94ecc1:	89 c8                	mov    eax,ecx
  94ecc3:	c1 f8 1f             	sar    eax,0x1f
  94ecc6:	29 c2                	sub    edx,eax
  94ecc8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94eccc:	89 90 14 18 00 00    	mov    DWORD PTR [rax+0x1814],edx
  94ecd2:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ecd6:	8b 80 14 18 00 00    	mov    eax,DWORD PTR [rax+0x1814]
  94ecdc:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ece0:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ece7:	b9 00 00 00 00       	mov    ecx,0x0
  94ecec:	89 c2                	mov    edx,eax
  94ecee:	be 1f 00 00 00       	mov    esi,0x1f
  94ecf3:	48 89 df             	mov    rdi,rbx
  94ecf6:	e8 e5 be cb ff       	call   60abe0
  94ecfb:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ecff:	8b 80 24 18 00 00    	mov    eax,DWORD PTR [rax+0x1824]
  94ed05:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  94ed08:	83 c2 64             	add    edx,0x64
  94ed0b:	89 c1                	mov    ecx,eax
  94ed0d:	0f af ca             	imul   ecx,edx
  94ed10:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ed15:	89 c8                	mov    eax,ecx
  94ed17:	f7 ea                	imul   edx
  94ed19:	c1 fa 05             	sar    edx,0x5
  94ed1c:	89 c8                	mov    eax,ecx
  94ed1e:	c1 f8 1f             	sar    eax,0x1f
  94ed21:	29 c2                	sub    edx,eax
  94ed23:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ed27:	89 90 24 18 00 00    	mov    DWORD PTR [rax+0x1824],edx
  94ed2d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ed31:	8b 80 24 18 00 00    	mov    eax,DWORD PTR [rax+0x1824]
  94ed37:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ed3b:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ed42:	b9 00 00 00 00       	mov    ecx,0x0
  94ed47:	89 c2                	mov    edx,eax
  94ed49:	be 20 00 00 00       	mov    esi,0x20
  94ed4e:	48 89 df             	mov    rdi,rbx
  94ed51:	e8 8a be cb ff       	call   60abe0
  94ed56:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ed5a:	8b 80 0c 18 00 00    	mov    eax,DWORD PTR [rax+0x180c]
  94ed60:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  94ed63:	83 c2 64             	add    edx,0x64
  94ed66:	89 c1                	mov    ecx,eax
  94ed68:	0f af ca             	imul   ecx,edx
  94ed6b:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ed70:	89 c8                	mov    eax,ecx
  94ed72:	f7 ea                	imul   edx
  94ed74:	c1 fa 05             	sar    edx,0x5
  94ed77:	89 c8                	mov    eax,ecx
  94ed79:	c1 f8 1f             	sar    eax,0x1f
  94ed7c:	29 c2                	sub    edx,eax
  94ed7e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ed82:	89 90 0c 18 00 00    	mov    DWORD PTR [rax+0x180c],edx
  94ed88:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ed8c:	8b 80 0c 18 00 00    	mov    eax,DWORD PTR [rax+0x180c]
  94ed92:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94ed96:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94ed9d:	b9 00 00 00 00       	mov    ecx,0x0
  94eda2:	89 c2                	mov    edx,eax
  94eda4:	be 21 00 00 00       	mov    esi,0x21
  94eda9:	48 89 df             	mov    rdi,rbx
  94edac:	e8 2f be cb ff       	call   60abe0
  94edb1:	e9 a5 05 00 00       	jmp    94f35b
  94edb6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94edba:	48 05 c0 01 00 00    	add    rax,0x1c0
  94edc0:	be 2a 00 00 00       	mov    esi,0x2a
  94edc5:	48 89 c7             	mov    rdi,rax
  94edc8:	e8 6d 5a b8 ff       	call   4d483a
  94edcd:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  94edd0:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94edd3:	48 63 d0             	movsxd rdx,eax
  94edd6:	48 89 d0             	mov    rax,rdx
  94edd9:	48 c1 e0 03          	shl    rax,0x3
  94eddd:	48 01 d0             	add    rax,rdx
  94ede0:	48 c1 e0 03          	shl    rax,0x3
  94ede4:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ede8:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94edeb:	83 c0 64             	add    eax,0x64
  94edee:	89 c1                	mov    ecx,eax
  94edf0:	0f af 4d dc          	imul   ecx,DWORD PTR [rbp-0x24]
  94edf4:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94edf9:	89 c8                	mov    eax,ecx
  94edfb:	f7 ea                	imul   edx
  94edfd:	c1 fa 05             	sar    edx,0x5
  94ee00:	89 c8                	mov    eax,ecx
  94ee02:	c1 f8 1f             	sar    eax,0x1f
  94ee05:	29 c2                	sub    edx,eax
  94ee07:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ee0b:	48 05 c0 01 00 00    	add    rax,0x1c0
  94ee11:	b9 00 00 00 00       	mov    ecx,0x0
  94ee16:	be 2a 00 00 00       	mov    esi,0x2a
  94ee1b:	48 89 c7             	mov    rdi,rax
  94ee1e:	e8 bd bd cb ff       	call   60abe0
  94ee23:	e9 33 05 00 00       	jmp    94f35b
  94ee28:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ee2c:	48 05 c0 01 00 00    	add    rax,0x1c0
  94ee32:	be 30 00 00 00       	mov    esi,0x30
  94ee37:	48 89 c7             	mov    rdi,rax
  94ee3a:	e8 fb 59 b8 ff       	call   4d483a
  94ee3f:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  94ee42:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ee45:	48 63 d0             	movsxd rdx,eax
  94ee48:	48 89 d0             	mov    rax,rdx
  94ee4b:	48 c1 e0 03          	shl    rax,0x3
  94ee4f:	48 01 d0             	add    rax,rdx
  94ee52:	48 c1 e0 03          	shl    rax,0x3
  94ee56:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ee5a:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94ee5d:	83 c0 64             	add    eax,0x64
  94ee60:	89 c1                	mov    ecx,eax
  94ee62:	0f af 4d e0          	imul   ecx,DWORD PTR [rbp-0x20]
  94ee66:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ee6b:	89 c8                	mov    eax,ecx
  94ee6d:	f7 ea                	imul   edx
  94ee6f:	c1 fa 05             	sar    edx,0x5
  94ee72:	89 c8                	mov    eax,ecx
  94ee74:	c1 f8 1f             	sar    eax,0x1f
  94ee77:	29 c2                	sub    edx,eax
  94ee79:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ee7d:	48 05 c0 01 00 00    	add    rax,0x1c0
  94ee83:	b9 00 00 00 00       	mov    ecx,0x0
  94ee88:	be 30 00 00 00       	mov    esi,0x30
  94ee8d:	48 89 c7             	mov    rdi,rax
  94ee90:	e8 4b bd cb ff       	call   60abe0
  94ee95:	e9 c1 04 00 00       	jmp    94f35b
  94ee9a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ee9e:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  94eea5:	98                   	cwde
  94eea6:	c1 f8 08             	sar    eax,0x8
  94eea9:	25 ff 00 00 00       	and    eax,0xff
  94eeae:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  94eeb1:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94eeb4:	48 63 d0             	movsxd rdx,eax
  94eeb7:	48 89 d0             	mov    rax,rdx
  94eeba:	48 c1 e0 03          	shl    rax,0x3
  94eebe:	48 01 d0             	add    rax,rdx
  94eec1:	48 c1 e0 03          	shl    rax,0x3
  94eec5:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94eec9:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94eecc:	83 c0 64             	add    eax,0x64
  94eecf:	89 c1                	mov    ecx,eax
  94eed1:	0f af 4d e4          	imul   ecx,DWORD PTR [rbp-0x1c]
  94eed5:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94eeda:	89 c8                	mov    eax,ecx
  94eedc:	f7 ea                	imul   edx
  94eede:	c1 fa 05             	sar    edx,0x5
  94eee1:	89 c8                	mov    eax,ecx
  94eee3:	c1 f8 1f             	sar    eax,0x1f
  94eee6:	89 d1                	mov    ecx,edx
  94eee8:	29 c1                	sub    ecx,eax
  94eeea:	89 c8                	mov    eax,ecx
  94eeec:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  94eeef:	81 7d e4 ff 00 00 00 	cmp    DWORD PTR [rbp-0x1c],0xff
  94eef6:	7e 09                	jle    94ef01
  94eef8:	c7 45 e4 ff 00 00 00 	mov    DWORD PTR [rbp-0x1c],0xff
  94eeff:	eb 0d                	jmp    94ef0e
  94ef01:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  94ef05:	79 07                	jns    94ef0e
  94ef07:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  94ef0e:	81 65 e4 ff 00 00 00 	and    DWORD PTR [rbp-0x1c],0xff
  94ef15:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  94ef18:	89 c2                	mov    edx,eax
  94ef1a:	c1 e2 08             	shl    edx,0x8
  94ef1d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ef21:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  94ef28:	66 25 ff 00          	and    ax,0xff
  94ef2c:	8d 04 02             	lea    eax,[rdx+rax*1]
  94ef2f:	89 c2                	mov    edx,eax
  94ef31:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ef35:	66 89 90 22 18 00 00 	mov    WORD PTR [rax+0x1822],dx
  94ef3c:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ef40:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94ef47:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  94ef4a:	b9 00 00 00 00       	mov    ecx,0x0
  94ef4f:	89 c2                	mov    edx,eax
  94ef51:	be 9e 00 00 00       	mov    esi,0x9e
  94ef56:	48 89 df             	mov    rdi,rbx
  94ef59:	e8 82 bc cb ff       	call   60abe0
  94ef5e:	e9 f8 03 00 00       	jmp    94f35b
  94ef63:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94ef67:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  94ef6e:	0f bf c8             	movsx  ecx,ax
  94ef71:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94ef74:	48 63 d0             	movsxd rdx,eax
  94ef77:	48 89 d0             	mov    rax,rdx
  94ef7a:	48 c1 e0 03          	shl    rax,0x3
  94ef7e:	48 01 d0             	add    rax,rdx
  94ef81:	48 c1 e0 03          	shl    rax,0x3
  94ef85:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94ef89:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94ef8c:	83 c0 64             	add    eax,0x64
  94ef8f:	0f af c8             	imul   ecx,eax
  94ef92:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94ef97:	89 c8                	mov    eax,ecx
  94ef99:	f7 ea                	imul   edx
  94ef9b:	c1 fa 05             	sar    edx,0x5
  94ef9e:	89 c8                	mov    eax,ecx
  94efa0:	c1 f8 1f             	sar    eax,0x1f
  94efa3:	89 d1                	mov    ecx,edx
  94efa5:	29 c1                	sub    ecx,eax
  94efa7:	89 c8                	mov    eax,ecx
  94efa9:	89 c2                	mov    edx,eax
  94efab:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94efaf:	66 89 90 20 18 00 00 	mov    WORD PTR [rax+0x1820],dx
  94efb6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94efba:	0f b7 80 20 18 00 00 	movzx  eax,WORD PTR [rax+0x1820]
  94efc1:	98                   	cwde
  94efc2:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94efc6:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94efcd:	b9 00 00 00 00       	mov    ecx,0x0
  94efd2:	89 c2                	mov    edx,eax
  94efd4:	be 1b 00 00 00       	mov    esi,0x1b
  94efd9:	48 89 df             	mov    rdi,rbx
  94efdc:	e8 ff bb cb ff       	call   60abe0
  94efe1:	e9 75 03 00 00       	jmp    94f35b
  94efe6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94efea:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  94eff1:	98                   	cwde
  94eff2:	25 ff 00 00 00       	and    eax,0xff
  94eff7:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  94effa:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94effd:	48 63 d0             	movsxd rdx,eax
  94f000:	48 89 d0             	mov    rax,rdx
  94f003:	48 c1 e0 03          	shl    rax,0x3
  94f007:	48 01 d0             	add    rax,rdx
  94f00a:	48 c1 e0 03          	shl    rax,0x3
  94f00e:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f012:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f015:	83 c0 64             	add    eax,0x64
  94f018:	89 c1                	mov    ecx,eax
  94f01a:	0f af 4d e8          	imul   ecx,DWORD PTR [rbp-0x18]
  94f01e:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94f023:	89 c8                	mov    eax,ecx
  94f025:	f7 ea                	imul   edx
  94f027:	c1 fa 05             	sar    edx,0x5
  94f02a:	89 c8                	mov    eax,ecx
  94f02c:	c1 f8 1f             	sar    eax,0x1f
  94f02f:	89 d1                	mov    ecx,edx
  94f031:	29 c1                	sub    ecx,eax
  94f033:	89 c8                	mov    eax,ecx
  94f035:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  94f038:	81 7d e8 ff 00 00 00 	cmp    DWORD PTR [rbp-0x18],0xff
  94f03f:	7e 09                	jle    94f04a
  94f041:	c7 45 e8 ff 00 00 00 	mov    DWORD PTR [rbp-0x18],0xff
  94f048:	eb 0d                	jmp    94f057
  94f04a:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  94f04e:	79 07                	jns    94f057
  94f050:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  94f057:	81 65 e8 ff 00 00 00 	and    DWORD PTR [rbp-0x18],0xff
  94f05e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f062:	0f b7 80 22 18 00 00 	movzx  eax,WORD PTR [rax+0x1822]
  94f069:	89 c2                	mov    edx,eax
  94f06b:	b2 00                	mov    dl,0x0
  94f06d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  94f070:	8d 04 02             	lea    eax,[rdx+rax*1]
  94f073:	89 c2                	mov    edx,eax
  94f075:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f079:	66 89 90 22 18 00 00 	mov    WORD PTR [rax+0x1822],dx
  94f080:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f084:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  94f08b:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  94f08e:	b9 00 00 00 00       	mov    ecx,0x0
  94f093:	89 c2                	mov    edx,eax
  94f095:	be 9d 00 00 00       	mov    esi,0x9d
  94f09a:	48 89 df             	mov    rdi,rbx
  94f09d:	e8 3e bb cb ff       	call   60abe0
  94f0a2:	e9 b4 02 00 00       	jmp    94f35b
  94f0a7:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f0ab:	8b 88 1c 18 00 00    	mov    ecx,DWORD PTR [rax+0x181c]
  94f0b1:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f0b4:	48 63 d0             	movsxd rdx,eax
  94f0b7:	48 89 d0             	mov    rax,rdx
  94f0ba:	48 c1 e0 03          	shl    rax,0x3
  94f0be:	48 01 d0             	add    rax,rdx
  94f0c1:	48 c1 e0 03          	shl    rax,0x3
  94f0c5:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f0c9:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f0cc:	83 c0 64             	add    eax,0x64
  94f0cf:	0f af c8             	imul   ecx,eax
  94f0d2:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  94f0d7:	89 c8                	mov    eax,ecx
  94f0d9:	f7 ea                	imul   edx
  94f0db:	c1 fa 05             	sar    edx,0x5
  94f0de:	89 c8                	mov    eax,ecx
  94f0e0:	c1 f8 1f             	sar    eax,0x1f
  94f0e3:	29 c2                	sub    edx,eax
  94f0e5:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f0e9:	89 90 1c 18 00 00    	mov    DWORD PTR [rax+0x181c],edx
  94f0ef:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f0f3:	8b 80 1c 18 00 00    	mov    eax,DWORD PTR [rax+0x181c]
  94f0f9:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f0fd:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f104:	b9 00 00 00 00       	mov    ecx,0x0
  94f109:	89 c2                	mov    edx,eax
  94f10b:	be 1a 00 00 00       	mov    esi,0x1a
  94f110:	48 89 df             	mov    rdi,rbx
  94f113:	e8 c8 ba cb ff       	call   60abe0
  94f118:	e9 3e 02 00 00       	jmp    94f35b
  94f11d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f120:	48 63 d0             	movsxd rdx,eax
  94f123:	48 89 d0             	mov    rax,rdx
  94f126:	48 c1 e0 03          	shl    rax,0x3
  94f12a:	48 01 d0             	add    rax,rdx
  94f12d:	48 c1 e0 03          	shl    rax,0x3
  94f131:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f135:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f138:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f13c:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f143:	b9 01 00 00 00       	mov    ecx,0x1
  94f148:	89 c2                	mov    edx,eax
  94f14a:	be 92 01 00 00       	mov    esi,0x192
  94f14f:	48 89 df             	mov    rdi,rbx
  94f152:	e8 89 ba cb ff       	call   60abe0
  94f157:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f15a:	48 63 d0             	movsxd rdx,eax
  94f15d:	48 89 d0             	mov    rax,rdx
  94f160:	48 c1 e0 03          	shl    rax,0x3
  94f164:	48 01 d0             	add    rax,rdx
  94f167:	48 c1 e0 03          	shl    rax,0x3
  94f16b:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f16f:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f172:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f176:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f17d:	b9 01 00 00 00       	mov    ecx,0x1
  94f182:	89 c2                	mov    edx,eax
  94f184:	be 94 01 00 00       	mov    esi,0x194
  94f189:	48 89 df             	mov    rdi,rbx
  94f18c:	e8 4f ba cb ff       	call   60abe0
  94f191:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f194:	48 63 d0             	movsxd rdx,eax
  94f197:	48 89 d0             	mov    rax,rdx
  94f19a:	48 c1 e0 03          	shl    rax,0x3
  94f19e:	48 01 d0             	add    rax,rdx
  94f1a1:	48 c1 e0 03          	shl    rax,0x3
  94f1a5:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f1a9:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f1ac:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f1b0:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f1b7:	b9 01 00 00 00       	mov    ecx,0x1
  94f1bc:	89 c2                	mov    edx,eax
  94f1be:	be 96 01 00 00       	mov    esi,0x196
  94f1c3:	48 89 df             	mov    rdi,rbx
  94f1c6:	e8 15 ba cb ff       	call   60abe0
  94f1cb:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f1ce:	48 63 d0             	movsxd rdx,eax
  94f1d1:	48 89 d0             	mov    rax,rdx
  94f1d4:	48 c1 e0 03          	shl    rax,0x3
  94f1d8:	48 01 d0             	add    rax,rdx
  94f1db:	48 c1 e0 03          	shl    rax,0x3
  94f1df:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f1e3:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f1e6:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f1ea:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f1f1:	b9 01 00 00 00       	mov    ecx,0x1
  94f1f6:	89 c2                	mov    edx,eax
  94f1f8:	be 98 01 00 00       	mov    esi,0x198
  94f1fd:	48 89 df             	mov    rdi,rbx
  94f200:	e8 db b9 cb ff       	call   60abe0
  94f205:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f208:	48 63 d0             	movsxd rdx,eax
  94f20b:	48 89 d0             	mov    rax,rdx
  94f20e:	48 c1 e0 03          	shl    rax,0x3
  94f212:	48 01 d0             	add    rax,rdx
  94f215:	48 c1 e0 03          	shl    rax,0x3
  94f219:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f21d:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f220:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f224:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f22b:	b9 01 00 00 00       	mov    ecx,0x1
  94f230:	89 c2                	mov    edx,eax
  94f232:	be 9a 01 00 00       	mov    esi,0x19a
  94f237:	48 89 df             	mov    rdi,rbx
  94f23a:	e8 a1 b9 cb ff       	call   60abe0
  94f23f:	e9 17 01 00 00       	jmp    94f35b
  94f244:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f247:	48 63 d0             	movsxd rdx,eax
  94f24a:	48 89 d0             	mov    rax,rdx
  94f24d:	48 c1 e0 03          	shl    rax,0x3
  94f251:	48 01 d0             	add    rax,rdx
  94f254:	48 c1 e0 03          	shl    rax,0x3
  94f258:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f25c:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f25f:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f263:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f26a:	b9 01 00 00 00       	mov    ecx,0x1
  94f26f:	89 c2                	mov    edx,eax
  94f271:	be cb 01 00 00       	mov    esi,0x1cb
  94f276:	48 89 df             	mov    rdi,rbx
  94f279:	e8 62 b9 cb ff       	call   60abe0
  94f27e:	e9 d8 00 00 00       	jmp    94f35b
  94f283:	83 7d a8 02          	cmp    DWORD PTR [rbp-0x58],0x2
  94f287:	0f 85 c7 00 00 00    	jne    94f354
  94f28d:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f290:	48 63 d0             	movsxd rdx,eax
  94f293:	48 89 d0             	mov    rax,rdx
  94f296:	48 c1 e0 03          	shl    rax,0x3
  94f29a:	48 01 d0             	add    rax,rdx
  94f29d:	48 c1 e0 03          	shl    rax,0x3
  94f2a1:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f2a5:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  94f2a8:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f2ac:	89 90 10 0f 00 00    	mov    DWORD PTR [rax+0xf10],edx
  94f2b2:	e9 a4 00 00 00       	jmp    94f35b
  94f2b7:	83 7d a8 02          	cmp    DWORD PTR [rbp-0x58],0x2
  94f2bb:	0f 85 96 00 00 00    	jne    94f357
  94f2c1:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f2c4:	48 63 d0             	movsxd rdx,eax
  94f2c7:	48 89 d0             	mov    rax,rdx
  94f2ca:	48 c1 e0 03          	shl    rax,0x3
  94f2ce:	48 01 d0             	add    rax,rdx
  94f2d1:	48 c1 e0 03          	shl    rax,0x3
  94f2d5:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f2d9:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  94f2dc:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f2e0:	89 90 88 0f 00 00    	mov    DWORD PTR [rax+0xf88],edx
  94f2e6:	eb 73                	jmp    94f35b
  94f2e8:	83 7d a8 02          	cmp    DWORD PTR [rbp-0x58],0x2
  94f2ec:	75 6c                	jne    94f35a
  94f2ee:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f2f1:	48 63 d0             	movsxd rdx,eax
  94f2f4:	48 89 d0             	mov    rax,rdx
  94f2f7:	48 c1 e0 03          	shl    rax,0x3
  94f2fb:	48 01 d0             	add    rax,rdx
  94f2fe:	48 c1 e0 03          	shl    rax,0x3
  94f302:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f306:	8b 50 44             	mov    edx,DWORD PTR [rax+0x44]
  94f309:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f30d:	89 90 90 0f 00 00    	mov    DWORD PTR [rax+0xf90],edx
  94f313:	eb 46                	jmp    94f35b
  94f315:	83 7d a8 02          	cmp    DWORD PTR [rbp-0x58],0x2
  94f319:	75 40                	jne    94f35b
  94f31b:	48 8b 05 a6 f1 53 01 	mov    rax,QWORD PTR [rip+0x153f1a6]        # 1e8e4c8
  94f322:	8b 48 1c             	mov    ecx,DWORD PTR [rax+0x1c]
  94f325:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f328:	48 63 d0             	movsxd rdx,eax
  94f32b:	48 89 d0             	mov    rax,rdx
  94f32e:	48 c1 e0 03          	shl    rax,0x3
  94f332:	48 01 d0             	add    rax,rdx
  94f335:	48 c1 e0 03          	shl    rax,0x3
  94f339:	48 03 45 b0          	add    rax,QWORD PTR [rbp-0x50]
  94f33d:	8b 40 44             	mov    eax,DWORD PTR [rax+0x44]
  94f340:	8d 04 01             	lea    eax,[rcx+rax*1]
  94f343:	89 c2                	mov    edx,eax
  94f345:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f349:	89 90 98 0f 00 00    	mov    DWORD PTR [rax+0xf98],edx
  94f34f:	eb 0a                	jmp    94f35b
  94f351:	90                   	nop
  94f352:	eb 07                	jmp    94f35b
  94f354:	90                   	nop
  94f355:	eb 04                	jmp    94f35b
  94f357:	90                   	nop
  94f358:	eb 01                	jmp    94f35b
  94f35a:	90                   	nop
  94f35b:	83 45 ac 01          	add    DWORD PTR [rbp-0x54],0x1
  94f35f:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  94f362:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  94f365:	0f 9c c0             	setl   al
  94f368:	84 c0                	test   al,al
  94f36a:	0f 85 fd f1 ff ff    	jne    94e56d
  94f370:	83 7d 10 00          	cmp    DWORD PTR [rbp+0x10],0x0
  94f374:	7e 30                	jle    94f3a6
  94f376:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f37a:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  94f380:	3b 45 10             	cmp    eax,DWORD PTR [rbp+0x10]
  94f383:	7c 21                	jl     94f3a6
  94f385:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f389:	48 05 c0 01 00 00    	add    rax,0x1c0
  94f38f:	b9 00 00 00 00       	mov    ecx,0x0
  94f394:	8b 55 10             	mov    edx,DWORD PTR [rbp+0x10]
  94f397:	be 02 00 00 00       	mov    esi,0x2
  94f39c:	48 89 c7             	mov    rdi,rax
  94f39f:	e8 3c b8 cb ff       	call   60abe0
  94f3a4:	eb 29                	jmp    94f3cf
  94f3a6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f3aa:	8b 80 08 18 00 00    	mov    eax,DWORD PTR [rax+0x1808]
  94f3b0:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f3b4:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  94f3bb:	b9 00 00 00 00       	mov    ecx,0x0
  94f3c0:	89 c2                	mov    edx,eax
  94f3c2:	be 02 00 00 00       	mov    esi,0x2
  94f3c7:	48 89 df             	mov    rdi,rbx
  94f3ca:	e8 11 b8 cb ff       	call   60abe0
  94f3cf:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  94f3d3:	75 50                	jne    94f425
  94f3d5:	48 8b 05 ec f0 53 01 	mov    rax,QWORD PTR [rip+0x153f0ec]        # 1e8e4c8
  94f3dc:	44 8b 60 1c          	mov    r12d,DWORD PTR [rax+0x1c]
  94f3e0:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  94f3e4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94f3e7:	48 83 c0 20          	add    rax,0x20
  94f3eb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  94f3ee:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94f3f5:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  94f3fc:	48 8b 5d 80          	mov    rbx,QWORD PTR [rbp-0x80]
  94f400:	be 14 00 00 00       	mov    esi,0x14
  94f405:	48 89 df             	mov    rdi,rbx
  94f408:	ff d0                	call   rax
  94f40a:	89 c2                	mov    edx,eax
  94f40c:	89 d0                	mov    eax,edx
  94f40e:	c1 e0 03             	shl    eax,0x3
  94f411:	01 d0                	add    eax,edx
  94f413:	01 c0                	add    eax,eax
  94f415:	41 8d 14 04          	lea    edx,[r12+rax*1]
  94f419:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f41d:	89 90 40 18 00 00    	mov    DWORD PTR [rax+0x1840],edx
  94f423:	eb 2f                	jmp    94f454
  94f425:	83 7d 18 00          	cmp    DWORD PTR [rbp+0x18],0x0
  94f429:	79 10                	jns    94f43b
  94f42b:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f42f:	c7 80 40 18 00 00 ff 	mov    DWORD PTR [rax+0x1840],0xffffffff
  94f436:	ff ff ff
  94f439:	eb 19                	jmp    94f454
  94f43b:	48 8b 05 86 f0 53 01 	mov    rax,QWORD PTR [rip+0x153f086]        # 1e8e4c8
  94f442:	8b 40 1c             	mov    eax,DWORD PTR [rax+0x1c]
  94f445:	89 c2                	mov    edx,eax
  94f447:	03 55 18             	add    edx,DWORD PTR [rbp+0x18]
  94f44a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f44e:	89 90 40 18 00 00    	mov    DWORD PTR [rax+0x1840],edx
  94f454:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  94f45b:	eb 36                	jmp    94f493
  94f45d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94f460:	48 98                	cdqe
  94f462:	48 83 c0 04          	add    rax,0x4
  94f466:	8b 94 85 0c ff ff ff 	mov    edx,DWORD PTR [rbp+rax*4-0xf4]
  94f46d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  94f470:	05 91 01 00 00       	add    eax,0x191
  94f475:	48 8b 4d 90          	mov    rcx,QWORD PTR [rbp-0x70]
  94f479:	48 8d 99 c0 01 00 00 	lea    rbx,[rcx+0x1c0]
  94f480:	b9 01 00 00 00       	mov    ecx,0x1
  94f485:	89 c6                	mov    esi,eax
  94f487:	48 89 df             	mov    rdi,rbx
  94f48a:	e8 51 b7 cb ff       	call   60abe0
  94f48f:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  94f493:	83 7d ec 09          	cmp    DWORD PTR [rbp-0x14],0x9
  94f497:	0f 9e c0             	setle  al
  94f49a:	84 c0                	test   al,al
  94f49c:	75 bf                	jne    94f45d
  94f49e:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f4a2:	48 89 c7             	mov    rdi,rax
  94f4a5:	e8 12 54 b8 ff       	call   4d48bc
  94f4aa:	89 85 a0 fe ff ff    	mov    DWORD PTR [rbp-0x160],eax
  94f4b0:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f4b4:	48 89 c7             	mov    rdi,rax
  94f4b7:	e8 0e aa b6 ff       	call   4b9eca
  94f4bc:	89 85 a4 fe ff ff    	mov    DWORD PTR [rbp-0x15c],eax
  94f4c2:	8b 85 94 fe ff ff    	mov    eax,DWORD PTR [rbp-0x16c]
  94f4c8:	89 85 a8 fe ff ff    	mov    DWORD PTR [rbp-0x158],eax
  94f4ce:	0f b7 85 84 fe ff ff 	movzx  eax,WORD PTR [rbp-0x17c]
  94f4d5:	66 89 85 ac fe ff ff 	mov    WORD PTR [rbp-0x154],ax
  94f4dc:	0f b6 85 80 fe ff ff 	movzx  eax,BYTE PTR [rbp-0x180]
  94f4e3:	88 85 ae fe ff ff    	mov    BYTE PTR [rbp-0x152],al
  94f4e9:	48 8b 85 00 ff ff ff 	mov    rax,QWORD PTR [rbp-0x100]
  94f4f0:	48 89 85 b0 fe ff ff 	mov    QWORD PTR [rbp-0x150],rax
  94f4f7:	48 8b 85 08 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf8]
  94f4fe:	48 89 85 b8 fe ff ff 	mov    QWORD PTR [rbp-0x148],rax
  94f505:	48 8b 85 10 ff ff ff 	mov    rax,QWORD PTR [rbp-0xf0]
  94f50c:	48 89 85 c0 fe ff ff 	mov    QWORD PTR [rbp-0x140],rax
  94f513:	48 8b 85 18 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe8]
  94f51a:	48 89 85 c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rax
  94f521:	48 8b 85 20 ff ff ff 	mov    rax,QWORD PTR [rbp-0xe0]
  94f528:	48 89 85 d0 fe ff ff 	mov    QWORD PTR [rbp-0x130],rax
  94f52f:	48 8b 85 28 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd8]
  94f536:	48 89 85 d8 fe ff ff 	mov    QWORD PTR [rbp-0x128],rax
  94f53d:	48 8b 85 30 ff ff ff 	mov    rax,QWORD PTR [rbp-0xd0]
  94f544:	48 89 85 e0 fe ff ff 	mov    QWORD PTR [rbp-0x120],rax
  94f54b:	48 8b 85 38 ff ff ff 	mov    rax,QWORD PTR [rbp-0xc8]
  94f552:	48 89 85 e8 fe ff ff 	mov    QWORD PTR [rbp-0x118],rax
  94f559:	8b 85 40 ff ff ff    	mov    eax,DWORD PTR [rbp-0xc0]
  94f55f:	89 85 f0 fe ff ff    	mov    DWORD PTR [rbp-0x110],eax
  94f565:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f56c:	48 8d 90 c8 68 00 00 	lea    rdx,[rax+0x68c8]
  94f573:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  94f57a:	48 89 c6             	mov    rsi,rax
  94f57d:	48 89 d7             	mov    rdi,rdx
  94f580:	e8 77 69 00 00       	call   955efc
  94f585:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94f58c:	48 89 c7             	mov    rdi,rax
  94f58f:	e8 28 53 b8 ff       	call   4d48bc
  94f594:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f598:	89 82 e8 00 00 00    	mov    DWORD PTR [rdx+0xe8],eax
  94f59e:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  94f5a5:	48 89 c7             	mov    rdi,rax
  94f5a8:	e8 1d a9 b6 ff       	call   4b9eca
  94f5ad:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  94f5b1:	89 82 ec 00 00 00    	mov    DWORD PTR [rdx+0xec],eax
  94f5b7:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  94f5bb:	ba ff ff ff ff       	mov    edx,0xffffffff
  94f5c0:	48 89 c6             	mov    rsi,rax
  94f5c3:	48 8b 05 1e d4 53 01 	mov    rax,QWORD PTR [rip+0x153d41e]        # 1e8c9e8
  94f5ca:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  94f5d1:	e8 d8 ab cf ff       	call   64a1ae
  94f5d6:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f5dd:	8b 80 e0 68 00 00    	mov    eax,DWORD PTR [rax+0x68e0]
  94f5e3:	89 c2                	mov    edx,eax
  94f5e5:	2b 55 8c             	sub    edx,DWORD PTR [rbp-0x74]
  94f5e8:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f5ef:	89 90 e0 68 00 00    	mov    DWORD PTR [rax+0x68e0],edx
  94f5f5:	48 8b 95 88 fe ff ff 	mov    rdx,QWORD PTR [rbp-0x178]
  94f5fc:	48 8b 85 98 fe ff ff 	mov    rax,QWORD PTR [rbp-0x168]
  94f603:	48 89 d6             	mov    rsi,rdx
  94f606:	48 89 c7             	mov    rdi,rax
  94f609:	e8 0c 04 00 00       	call   94fa1a
  94f60e:	0f be 95 80 fe ff ff 	movsx  edx,BYTE PTR [rbp-0x180]
  94f615:	0f b7 9d 84 fe ff ff 	movzx  ebx,WORD PTR [rbp-0x17c]
  94f61c:	48 8b 75 90          	mov    rsi,QWORD PTR [rbp-0x70]
  94f620:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  94f627:	48 8b 85 88 fe ff ff 	mov    rax,QWORD PTR [rbp-0x178]
  94f62e:	c7 44 24 08 ff ff ff 	mov    DWORD PTR [rsp+0x8],0xffffffff
  94f635:	ff
  94f636:	c7 04 24 ff ff ff ff 	mov    DWORD PTR [rsp],0xffffffff
  94f63d:	41 b9 0a 00 00 00    	mov    r9d,0xa
  94f643:	49 89 f0             	mov    r8,rsi
  94f646:	89 de                	mov    esi,ebx
  94f648:	48 89 c7             	mov    rdi,rax
  94f64b:	e8 62 0d b9 ff       	call   4e03b2
  94f650:	b8 01 00 00 00       	mov    eax,0x1
  94f655:	48 81 c4 90 01 00 00 	add    rsp,0x190
  94f65c:	5b                   	pop    rbx
  94f65d:	41 5c                	pop    r12
  94f65f:	c9                   	leave
  94f660:	c3                   	ret
